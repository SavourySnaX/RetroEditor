using System.Runtime.InteropServices;
using W = NewImGuiWrapper;

namespace MyMGui;

/// <summary>Legacy ListClipper helper over the wrapper package's ImGuiListClipper struct.</summary>
public unsafe class ListClipper : IDisposable
{
    [DllImport("cimgui", EntryPoint = "ImGuiListClipper_ImGuiListClipper")]
    private static extern W.ImGuiListClipper* ClipperCtor();
    [DllImport("cimgui", EntryPoint = "ImGuiListClipper_Begin")]
    private static extern void ClipperBegin(W.ImGuiListClipper* self, int itemsCount, float itemsHeight);
    [DllImport("cimgui", EntryPoint = "ImGuiListClipper_Step")]
    private static extern byte ClipperStep(W.ImGuiListClipper* self);
    [DllImport("cimgui", EntryPoint = "ImGuiListClipper_End")]
    private static extern void ClipperEnd(W.ImGuiListClipper* self);
    [DllImport("cimgui", EntryPoint = "ImGuiListClipper_destroy")]
    private static extern void ClipperDestroy(W.ImGuiListClipper* self);

    private W.ImGuiListClipper* _clipper;

    public ListClipper(int itemsCount, float itemsHeight)
    {
        _itemsCount = itemsCount;
        _itemsHeight = itemsHeight;
        _clipper = ClipperCtor();
    }

    public void Begin() => ClipperBegin(_clipper, _itemsCount, _itemsHeight);
    public bool Step() => ClipperStep(_clipper) != 0;
    public void End() => ClipperEnd(_clipper);

    public void Dispose()
    {
        ClipperDestroy(_clipper);
        _clipper = null;
    }

    public int DisplayStart => _clipper->DisplayStart;
    public int DisplayEnd => _clipper->DisplayEnd;

    private int _itemsCount;
    private float _itemsHeight;
}