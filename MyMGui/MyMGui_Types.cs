// MyMGui compatibility layer on top of the SavourySnaX.ImGuiNet wrapper package.
//
// The wrapper (NewImGuiWrapper) provides the ABI-correct struct layouts, enums and
// low-level bindings for Dear ImGui 1.93. MyMGui keeps RetroEditor's historical
// public surface (X/Y-style ImVec2, `_0`-style enum members, ref-string InputText,
// Ptr-style accessors) as a thin shim that converts to the wrapper types at the
// boundary. All struct layouts therefore come from the published wrapper package.

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using W = NewImGuiWrapper;

namespace MyMGui;

public readonly record struct ImCol(uint underlying)
{
    public static implicit operator uint(ImCol c) => c.underlying;
    public static implicit operator ImCol(uint c) => new ImCol(c);
}

public readonly record struct ImTextureID(UInt64 underlying)
{
    public static implicit operator UInt64(ImTextureID t) => t.underlying;
    public static implicit operator ImTextureID(UInt64 t) => new ImTextureID(t);
}

public static class ImGuiCompat
{
    public static ImCol InvertColor(this ImCol col) => new ImCol(0xFFFFFF00 ^ col.underlying);
    public static readonly ImTextureID ImTextureID_Invalid = new ImTextureID(0);
}

public struct ImVec2 : IEquatable<ImVec2>
{
    public float X, Y;
    public float x { get => X; set => X = value; }
    public float y { get => Y; set => Y = value; }
    public ImVec2() { X = Y = 0; }
    public ImVec2(float x, float y) { X = x; Y = y; }
    public static ImVec2 operator +(ImVec2 a, ImVec2 b) => new(a.X + b.X, a.Y + b.Y);
    public static ImVec2 operator -(ImVec2 a, ImVec2 b) => new(a.X - b.X, a.Y - b.Y);
    public static ImVec2 operator *(ImVec2 a, ImVec2 b) => new(a.X * b.X, a.Y * b.Y);
    public static bool operator ==(ImVec2 a, ImVec2 b) => a.X == b.X && a.Y == b.Y;
    public static bool operator !=(ImVec2 a, ImVec2 b) => !(a == b);
    public bool Equals(ImVec2 other) => this == other;
    public override bool Equals(object? obj) => obj is ImVec2 other && this == other;
    // Normalising -0.0 keeps GetHashCode consistent with operator==, which considers
    // 0.0 and -0.0 equal (float comparison semantics).
    public override int GetHashCode() => HashCode.Combine(NormalisedZero(X), NormalisedZero(Y));
    private static float NormalisedZero(float f) => f == 0.0f ? 0.0f : f;
    public static implicit operator W.ImVec2(ImVec2 v) => new W.ImVec2 { x = v.X, y = v.Y };
    public static implicit operator ImVec2(System.Numerics.Vector2 v) => new ImVec2(v.X, v.Y);
    public static implicit operator System.Numerics.Vector2(ImVec2 v) => new System.Numerics.Vector2(v.X, v.Y);
    public override string ToString() => $"({X}, {Y})";
}

public struct ImVec4
{
    public float X, Y, Z, W;
    public float x { get => X; set => X = value; }
    public float y { get => Y; set => Y = value; }
    public float z { get => Z; set => Z = value; }
    public float w { get => W; set => W = value; }
    public ImVec4() { X = Y = Z = W = 0; }
    public ImVec4(float x, float y, float z, float w) { X = x; Y = y; Z = z; W = w; }
    public static implicit operator W.ImVec4(ImVec4 v) => new W.ImVec4 { x = v.X, y = v.Y, z = v.Z, w = v.W };
    public static implicit operator ImVec4(System.Numerics.Vector4 v) => new ImVec4(v.X, v.Y, v.Z, v.W);
    public static implicit operator System.Numerics.Vector4(ImVec4 v) => new System.Numerics.Vector4(v.X, v.Y, v.Z, v.W);
}

public readonly record struct ImGuiID(uint underlying)
{
    public static implicit operator uint(ImGuiID id) => id.underlying;
}

/// <summary>Shim texture reference; converts to the wrapper's ImTextureRef at the boundary.</summary>
public readonly struct ImTextureRef
{
    private readonly W.ImTextureRef _inner;
    public ImTextureRef(ImTextureID id) { _inner = new W.ImTextureRef { TexID = id.underlying }; }
    public ImTextureRef(UInt64 id) { _inner = new W.ImTextureRef { TexID = id }; }
    public static implicit operator W.ImTextureRef(ImTextureRef r) => r._inner;
    public readonly ulong GetTexID() => _inner.GetTexID();
}

/// <summary>Pointer wrapper over the wrapper package's ImGuiViewport struct.</summary>
public unsafe struct ImGuiViewportPtr
{
    public readonly nint Ptr;
    public ImGuiViewportPtr(nint p) { Ptr = p; }
    private ref W.ImGuiViewport Viewport => ref Unsafe.AsRef<W.ImGuiViewport>((void*)Ptr);

    public ImVec2 Pos { get => new ImVec2(Viewport.Pos.x, Viewport.Pos.y); set => Viewport.Pos = value; }
    public ImVec2 Size { get => new ImVec2(Viewport.Size.x, Viewport.Size.y); set => Viewport.Size = value; }
    public static implicit operator nint(ImGuiViewportPtr p) => p.Ptr;
}

/// <summary>Opaque font atlas handle (native ImFontAtlas*).</summary>
public readonly struct ImFontAtlasPtr
{
    public readonly nint Value;
    public ImFontAtlasPtr(nint v) { Value = v; }
    public static implicit operator nint(ImFontAtlasPtr p) => p.Value;
}

/// <summary>Opaque context handle (native ImGuiContext*).</summary>
public readonly struct ImGuiContextPtr
{
    public readonly nint Value;
    public ImGuiContextPtr(nint v) { Value = v; }
    public static implicit operator nint(ImGuiContextPtr p) => p.Value;
    public static implicit operator ImGuiContextPtr(nint p) => new ImGuiContextPtr(p);
}

/// <summary>Pointer wrapper over the wrapper package's ImGuiIO struct.</summary>
public unsafe struct ImGuiIOPtr
{
    public readonly nint Ptr;
    public ImGuiIOPtr(nint p) { Ptr = p; }
    private ref W.ImGuiIO IO => ref Unsafe.AsRef<W.ImGuiIO>((void*)Ptr);

    public ImVec2 DisplaySize { get => new ImVec2(IO.DisplaySize.x, IO.DisplaySize.y); set => IO.DisplaySize = value; }
    public ImVec2 DisplayFramebufferScale { get => new ImVec2(IO.DisplayFramebufferScale.x, IO.DisplayFramebufferScale.y); set => IO.DisplayFramebufferScale = value; }
    public ImVec2 MousePos { get => new ImVec2(IO.MousePos.x, IO.MousePos.y); set => IO.MousePos = value; }
    public float DeltaTime { get => IO.DeltaTime; set => IO.DeltaTime = value; }
    public uint ConfigFlags { get => (uint)IO.ConfigFlags; set => IO.ConfigFlags = (W.ImGuiConfigFlags)value; }
    public uint BackendFlags { get => (uint)IO.BackendFlags; set => IO.BackendFlags = (W.ImGuiBackendFlags)value; }
    public nint Fonts { get => IO.Fonts; set => IO.Fonts = value; }
    public nint FontDefault { get => IO.FontDefault; set => IO.FontDefault = value; }
}

/// <summary>Pointer wrapper over the wrapper package's ImGuiStyle struct.</summary>
public unsafe struct ImGuiStylePtr
{
    public readonly nint Ptr;
    public ImGuiStylePtr(nint p) { Ptr = p; }
    private ref W.ImGuiStyle Style => ref Unsafe.AsRef<W.ImGuiStyle>((void*)Ptr);

    public ImVec2 ItemSpacing { get => new ImVec2(Style.ItemSpacing.x, Style.ItemSpacing.y); set => Style.ItemSpacing = value; }
    public ImVec2 WindowPadding { get => new ImVec2(Style.WindowPadding.x, Style.WindowPadding.y); set => Style.WindowPadding = value; }
    public ImVec2 FramePadding { get => new ImVec2(Style.FramePadding.x, Style.FramePadding.y); set => Style.FramePadding = value; }
    public ImVec2 CellPadding { get => new ImVec2(Style.CellPadding.x, Style.CellPadding.y); set => Style.CellPadding = value; }
    public ImVec2 ItemInnerSpacing { get => new ImVec2(Style.ItemInnerSpacing.x, Style.ItemInnerSpacing.y); set => Style.ItemInnerSpacing = value; }
    public float IndentSpacing { get => Style.IndentSpacing; set => Style.IndentSpacing = value; }
    public float ScrollbarSize { get => Style.ScrollbarSize; set => Style.ScrollbarSize = value; }
    public float GrabMinSize { get => Style.GrabMinSize; set => Style.GrabMinSize = value; }
}

/// <summary>Pointer wrapper exposing the ImDrawList drawing API used by RetroEditor widgets,
/// forwarding to the wrapper package's public ImDrawList instance methods.</summary>
public unsafe struct ImDrawListPtr
{
    public readonly nint Ptr;
    public ImDrawListPtr(nint p) { Ptr = p; }
    private ref W.ImDrawList List => ref Unsafe.AsRef<W.ImDrawList>((void*)Ptr);

    public void AddLine(ImVec2 a, ImVec2 b, uint col, float thickness = 1.0f) =>
        List.AddLine(a, b, col, thickness, W.ImDrawFlags.None);
    public void AddRect(ImVec2 a, ImVec2 b, uint col, float rounding = 0f, W.ImDrawFlags flags = W.ImDrawFlags.None, float thickness = 1.0f) =>
        List.AddRect(a, b, col, rounding, thickness, flags);
    public void AddRectFilled(ImVec2 a, ImVec2 b, uint col, float rounding = 0f, W.ImDrawFlags flags = W.ImDrawFlags.None) =>
        List.AddRectFilled(a, b, col, rounding, flags);
    public void AddImage(ImTextureRef tex, ImVec2 a, ImVec2 b, ImVec2 uv0 = default, ImVec2 uv1 = default) =>
        List.AddImage(tex, a, b, uv0, uv1 == default ? new W.ImVec2 { x = 1, y = 1 } : uv1, 0xFFFFFFFF);
    public void AddTriangleFilled(ImVec2 a, ImVec2 b, ImVec2 c, uint col) =>
        List.AddTriangleFilled(a, b, c, col);
    public void AddText(ImVec2 pos, uint col, string text)
    {
        var bytes = System.Text.Encoding.UTF8.GetBytes(text);
        fixed (byte* p = bytes) List.AddText(pos, col, (nint)p, (nint)(p + bytes.Length));
    }
    public void AddCircle(ImVec2 center, float radius, uint col, int numSegments = 12, float thickness = 1.0f) =>
        List.AddCircle(center, radius, col, numSegments, thickness, W.ImDrawFlags.None);
    public void PushClipRect(ImVec2 rectMin, ImVec2 rectMax, bool intersectWithClipRect = true) =>
        List.PushClipRect(rectMin, rectMax, intersectWithClipRect);
    public void PopClipRect() => List.PopClipRect();
    public void PathClear() => List.PathClear();
    public void PathLineTo(ImVec2 p) => List.PathLineTo(p);
    public void PathFillConvex(uint col, W.ImDrawFlags flags = W.ImDrawFlags.None) => List.PathFillConvex(col, flags);
    public void PathStroke(uint col, float thickness = 1.0f, W.ImDrawFlags flags = W.ImDrawFlags.None) =>
        List.PathStroke(col, thickness, flags);
}

/// <summary>Minimal draw-data accessor (legacy surface kept for compatibility).</summary>
public unsafe readonly struct ImDrawDataPtr
{
    public readonly nint Ptr;
    public ImDrawDataPtr(nint p) { Ptr = p; }
    private ref W.ImDrawData Data => ref Unsafe.AsRef<W.ImDrawData>((void*)Ptr);
    public ImVec2 DisplayPos { get => new ImVec2(Data.DisplayPos.x, Data.DisplayPos.y); }
    public ImVec2 DisplaySize { get => new ImVec2(Data.DisplaySize.x, Data.DisplaySize.y); }
}