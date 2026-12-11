// MyMGui facade shim over the SavourySnaX.ImGuiNet wrapper (NewImGuiWrapper).
// Keeps RetroEditor's historical MyMGui.ImGui API surface; every call forwards to
// the wrapper's public facade (or the wrapper's public structs) with type conversions.
// Enum members come from MyMGui_Enums.cs (values synced to 1.93.1 from the wrapper).

using System.Runtime.InteropServices;
using System.Text;
using W = NewImGuiWrapper;

namespace MyMGui;

public static unsafe partial class ImGui
{
    // ── Context / misc ────────────────────────────────────────────────
    public static string GetVersion() => W.ImGui.GetVersion();
    public static ImGuiContextPtr CreateContext(ImFontAtlasPtr fontAtlas = default) => W.ImGui.CreateContext();
    public static void DestroyContext(ImGuiContextPtr ctx = default) => W.ImGui.DestroyContext(ctx);
    public static void SetCurrentContext(ImGuiContextPtr ctx) => W.ImGui.SetCurrentContext(ctx);
    public static ImDrawDataPtr GetDrawData() => new ImDrawDataPtr(W.ImGui.GetDrawData());
    public static ImDrawListPtr GetWindowDrawList() => new ImDrawListPtr(W.ImGui.GetWindowDrawList());
    public static ImGuiStylePtr GetStyle() => new ImGuiStylePtr(W.ImGui.GetStyle());
    public static void StyleColorsDark() => W.ImGui.StyleColorsDark();
    public static void StyleColorsLight() => W.ImGui.StyleColorsLight();
    public static void StyleColorsClassic() => W.ImGui.StyleColorsDark();
    public static ImGuiIOPtr GetIO() => new ImGuiIOPtr(W.ImGui.GetIO());
    public static void NewFrame() => W.ImGui.NewFrame();
    public static void Render() => W.ImGui.Render();

    // ── Colors ────────────────────────────────────────────────────────
    public static ImCol ColorConvert(ImVec4 col) => new ImCol(W.ImGui.ColorConvertFloat4ToU32(col));
    public static ImVec4 ColorConvert(ImCol col)
    {
        // inverse of ColorConvertFloat4ToU32 packing: (a<<24)|(b<<16)|(g<<8)|r
        uint v = col.underlying;
        return new ImVec4((v & 0xFF) / 255f, ((v >> 8) & 0xFF) / 255f, ((v >> 16) & 0xFF) / 255f, ((v >> 24) & 0xFF) / 255f);
    }
    public static ImCol GetColorU32(ImGuiCol idx, float alphaMul = 1.0f) => new ImCol(W.ImGui.GetColorU32((W.ImGuiCol)idx, alphaMul));

    // ── Metrics ───────────────────────────────────────────────────────
    public static float GetTextLineHeight() => W.ImGui.GetTextLineHeight();
    public static float GetTextLineHeightWithSpacing() => W.ImGui.GetTextLineHeightWithSpacing();
    public static float GetFrameHeight() => W.ImGui.GetFrameHeight();
    public static float GetFrameHeightWithSpacing() => W.ImGui.GetFrameHeightWithSpacing();
    public static ImVec2 CalcTextSize(ReadOnlySpan<char> text, bool hideTextAfterDoubleHash = false, float wrapWidth = -1.0f)
    {
        var v = W.ImGui.CalcTextSize(text, hideTextAfterDoubleHash, wrapWidth);
        return new ImVec2(v.x, v.y);
    }
    public static ImVec2 GetContentRegionAvail()
    {
        var v = W.ImGui.GetContentRegionAvail();
        return new ImVec2(v.x, v.y);
    }
    public static ImVec2 GetCursorScreenPos()
    {
        var v = W.ImGui.GetCursorScreenPos();
        return new ImVec2(v.x, v.y);
    }
    public static float GetCursorPosY() => W.ImGui.GetCursorPosY();
    public static void SetCursorPosY(float y) => W.ImGui.SetCursorPosY(y);
    public static ImVec2 GetMousePos()
    {
        var v = W.ImGui.GetMousePos();
        return new ImVec2(v.x, v.y);
    }
    public static float GetScrollY() => W.ImGui.GetScrollY();
    public static void SetScrollY(float y) => W.ImGui.SetScrollY(y);
    public static void SetScrollHereY(float centerRatio = 0.5f) => W.ImGui.SetScrollHereY(centerRatio);
    public static float GetScrollMaxY() => W.ImGui.GetScrollMaxY();
    public static ImVec2 GetWindowSize()
    {
        var v = W.ImGui.GetWindowSize();
        return new ImVec2(v.x, v.y);
    }
    public static ImGuiID DockSpaceOverViewport() => new ImGuiID(W.ImGui.DockSpaceOverViewport());
    public static ImGuiViewportPtr GetMainViewport() => new ImGuiViewportPtr(W.ImGui.GetMainViewport());
    public static bool BeginViewportSideBar(ReadOnlySpan<char> name, ImGuiViewportPtr viewport, ImGuiDir dir, float size, ImGuiWindowFlags windowFlags = ImGuiWindowFlags.None)
        => W.ImGui.BeginViewportSideBar(name, viewport, (W.ImGuiDir)dir, size, (W.ImGuiWindowFlags)windowFlags);

    // ── Windows / layouts ─────────────────────────────────────────────
    public static bool Begin(ReadOnlySpan<char> name, ref bool open, ImGuiWindowFlags flags = ImGuiWindowFlags.None)
        => W.ImGui.Begin(name, ref open, (W.ImGuiWindowFlags)flags);
    public static void End() => W.ImGui.End();
    public static bool BeginChild(ReadOnlySpan<char> strId, ImVec2 sizeArg = default, ImGuiChildFlags flags = ImGuiChildFlags.None, ImGuiWindowFlags extraFlags = ImGuiWindowFlags.None)
        => W.ImGui.BeginChild(strId, sizeArg, (W.ImGuiChildFlags)flags, (W.ImGuiWindowFlags)extraFlags);
    public static void EndChild() => W.ImGui.EndChild();
    public static bool BeginTooltip() => W.ImGui.BeginTooltip();
    public static void EndTooltip() => W.ImGui.EndTooltip();
    public static void PushID(ReadOnlySpan<char> strId) => W.ImGui.PushID(strId);
    public static void PushID(void* ptrId) => W.ImGui.PushID((nint)ptrId);
    public static void PushID(int intId) => W.ImGui.PushID(intId);
    public static void PopID() => W.ImGui.PopID();
    public static bool BeginMenuBar() => W.ImGui.BeginMenuBar();
    public static void EndMenuBar() => W.ImGui.EndMenuBar();
    public static bool BeginMainMenuBar() => W.ImGui.BeginMainMenuBar();
    public static void EndMainMenuBar() => W.ImGui.EndMainMenuBar();
    public static void SetNextWindowSize(ImVec2 size, ImGuiCond cond) => W.ImGui.SetNextWindowSize(size, (W.ImGuiCond)cond);
    public static void SetNextItemWidth(float w) => W.ImGui.SetNextItemWidth(w);
    public static void Separator() => W.ImGui.Separator();
    public static void SameLine(float offsetFromStartX = 0.0f, float spacingW = -1.0f) => W.ImGui.SameLine(offsetFromStartX, spacingW);
    public static void NewLine() => W.ImGui.NewLine();
    public static void Spacing() => W.ImGui.Spacing();
    public static void Dummy(ImVec2 size = default) => W.ImGui.Dummy(size);

    // ── Tabs ──────────────────────────────────────────────────────────
    public static bool BeginTabBar(ReadOnlySpan<char> strId, ImGuiTabBarFlags flags = ImGuiTabBarFlags.None)
        => W.ImGui.BeginTabBar(strId, (W.ImGuiTabBarFlags)flags);
    public static void EndTabBar() => W.ImGui.EndTabBar();
    public static bool BeginTabItem(ReadOnlySpan<char> label, ImGuiTabItemFlags flags = ImGuiTabItemFlags.None)
    {
        bool open = true;
        return W.ImGui.BeginTabItem(label, ref open, (W.ImGuiTabItemFlags)flags);
    }
    public static bool BeginTabItem(ReadOnlySpan<char> label, ref bool open, ImGuiTabItemFlags flags = ImGuiTabItemFlags.None)
        => W.ImGui.BeginTabItem(label, ref open, (W.ImGuiTabItemFlags)flags);
    public static void EndTabItem() => W.ImGui.EndTabItem();
    public static bool TabItemButton(ReadOnlySpan<char> label, ImGuiTabItemFlags flags = ImGuiTabItemFlags.None)
        => W.ImGui.TabItemButton(label, (W.ImGuiTabItemFlags)flags);
    public static void SetTabItemClosed(ReadOnlySpan<char> label) => W.ImGui.SetTabItemClosed(label);

    // ── Widgets ───────────────────────────────────────────────────────
    public static bool Button(ReadOnlySpan<char> label, ImVec2 sizeArg = default) => W.ImGui.Button(label, sizeArg);
    public static bool Checkbox(ReadOnlySpan<char> label, ref bool v) => W.ImGui.Checkbox(label, ref v);
    public static bool Selectable(ReadOnlySpan<char> label, bool selected = false, ImGuiSelectableFlags flags = ImGuiSelectableFlags.None, ImVec2 sizeArg = default)
        => W.ImGui.Selectable(label, selected, (W.ImGuiSelectableFlags)flags, sizeArg);

    public static bool InputText(ReadOnlySpan<char> label, ref string buf, int length, ImGuiInputTextFlags flags = ImGuiInputTextFlags.None)
    {
        var cur = buf ?? string.Empty;
        var curBytes = Encoding.UTF8.GetBytes(cur);
        var cap = length * 4 + 4;
        var buffer = new byte[cap];
        if (curBytes.Length > cap - 1) curBytes = curBytes[..(cap - 1)];
        Buffer.BlockCopy(curBytes, 0, buffer, 0, curBytes.Length);
        bool ret = W.ImGui.InputText(label, buffer, (W.ImGuiInputTextFlags)flags);
        int end = 0;
        while (end < buffer.Length && buffer[end] != 0) end++;
        buf = Encoding.UTF8.GetString(buffer, 0, end);
        return ret;
    }

    public static bool InputTextWithHint(ReadOnlySpan<char> label, ReadOnlySpan<char> hint, ref string buf, int length, ImGuiInputTextFlags flags = ImGuiInputTextFlags.None)
    {
        var cur = buf ?? string.Empty;
        var curBytes = Encoding.UTF8.GetBytes(cur);
        var cap = length * 4 + 4;
        var buffer = new byte[cap];
        if (curBytes.Length > cap - 1) curBytes = curBytes[..(cap - 1)];
        Buffer.BlockCopy(curBytes, 0, buffer, 0, curBytes.Length);
        bool ret = W.ImGui.InputTextWithHint(label, hint, buffer, (W.ImGuiInputTextFlags)flags);
        int end = 0;
        while (end < buffer.Length && buffer[end] != 0) end++;
        buf = Encoding.UTF8.GetString(buffer, 0, end);
        return ret;
    }

    public static bool Combo(ReadOnlySpan<char> label, ref int currentItem, string[] items, int popupMaxHeightInItems = -1)
    {
        // Note: imgui's legacy zero-separated string Combo (igCombo_Str) counts items by
        // scanning for '\0' terminators, so empty items (e.g. the leading "no plugin"
        // placeholder in the new-project dialog) silently truncate the whole list.
        // Marshal to a const char*[] instead (igCombo_Str_arr), as the pre-package
        // hand-written MyMGui did.
        int count = items.Length;
        if (count == 0)
            return W.ImGui.Combo(label, ref currentItem, (nint)0, 0, popupMaxHeightInItems);

        int totalBytes = 1;
        var lengths = new int[count];
        for (int i = 0; i < count; i++)
        {
            lengths[i] = Encoding.UTF8.GetByteCount(items[i] ?? string.Empty);
            totalBytes += lengths[i] + 1; // +1 for the null terminator
        }

        if (totalBytes <= 4096 && count <= 512)
        {
            byte* itemData = stackalloc byte[totalBytes];
            byte** itemPtrs = stackalloc byte*[count];
            FillComboItems(items, lengths, itemData, itemPtrs);
            return W.ImGui.Combo(label, ref currentItem, (nint)itemPtrs, count, popupMaxHeightInItems);
        }
        else
        {
            nint itemData = Marshal.AllocHGlobal(totalBytes);
            nint itemPtrsMem = Marshal.AllocHGlobal(count * sizeof(nint));
            try
            {
                FillComboItems(items, lengths, (byte*)itemData, (byte**)itemPtrsMem);
                return W.ImGui.Combo(label, ref currentItem, itemPtrsMem, count, popupMaxHeightInItems);
            }
            finally
            {
                Marshal.FreeHGlobal(itemData);
                Marshal.FreeHGlobal(itemPtrsMem);
            }
        }
    }

    private static unsafe void FillComboItems(string[] items, int[] lengths, byte* itemData, byte** itemPtrs)
    {
        byte* current = itemData;
        for (int i = 0; i < items.Length; i++)
        {
            itemPtrs[i] = current;
            int len = lengths[i];
            if (len > 0)
            {
                fixed (char* src = items[i])
                {
                    Encoding.UTF8.GetBytes(src, items[i].Length, current, len);
                }
            }
            current[len] = 0;
            current += len + 1;
        }
    }

    public static bool InputScalar<T>(ReadOnlySpan<char> label, ImGuiDataType dataType, ref T data, ReadOnlySpan<char> format = default, ImGuiInputTextFlags flags = ImGuiInputTextFlags.None) where T : unmanaged
        => InputScalar<T>(label, dataType, ref data, default, default, format, flags);

    public static bool InputScalar<T>(ReadOnlySpan<char> label, ImGuiDataType dataType, ref T data, T step = default, T stepFast = default, ReadOnlySpan<char> format = default, ImGuiInputTextFlags flags = ImGuiInputTextFlags.None) where T : unmanaged
    {
        nint pData = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref data);
        nint pStep = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref step);
        nint pStepFast = (nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref stepFast);
        return W.ImGui.InputScalar(label, (W.ImGuiDataType)dataType, ref pData, ref pStep, ref pStepFast, (W.ImGuiInputTextFlags)flags, format);
    }

    public static bool Slider(ReadOnlySpan<char> label, ref int v, int vMin, int vMax, ReadOnlySpan<char> format = default, ImGuiSliderFlags flags = ImGuiSliderFlags.None)
        => W.ImGui.SliderInt(label, ref v, vMin, vMax, (W.ImGuiSliderFlags)flags, format.Length == 0 ? "%d" : format);

    public static void Text(ReadOnlySpan<char> text) => W.ImGui.Text(text);
    public static void LabelText(ReadOnlySpan<char> label, ReadOnlySpan<char> text) => W.ImGui.LabelText(label, text);
    public static void Image(ImTextureRef texture, ImVec2 size) => W.ImGui.Image(texture, size);
    public static void Image(ImTextureRef texture, ImVec2 size, ImVec2 uv0, ImVec2 uv1) => W.ImGui.Image(texture, size, uv0, uv1);

    // ── Popups / menus ────────────────────────────────────────────────
    public static void OpenPopup(ReadOnlySpan<char> strId, ImGuiPopupFlags popupFlags = ImGuiPopupFlags.None)
        => W.ImGui.OpenPopup(strId, (W.ImGuiPopupFlags)popupFlags);
    public static bool BeginPopup(ReadOnlySpan<char> strId, ImGuiWindowFlags flags = ImGuiWindowFlags.None)
        => W.ImGui.BeginPopup(strId, (W.ImGuiWindowFlags)flags);
    public static bool BeginPopupModal(ReadOnlySpan<char> name, ref bool pOpen, ImGuiWindowFlags flags = ImGuiWindowFlags.None)
        => W.ImGui.BeginPopupModal(name, ref pOpen, (W.ImGuiWindowFlags)flags);
    public static void EndPopup() => W.ImGui.EndPopup();
    public static void CloseCurrentPopup() => W.ImGui.CloseCurrentPopup();
    public static void BeginDisabled(bool disabled = true) => W.ImGui.BeginDisabled(disabled);
    public static void EndDisabled() => W.ImGui.EndDisabled();
    public static bool BeginMenu(ReadOnlySpan<char> name, bool enabled = true) => W.ImGui.BeginMenu(name, enabled);
    public static void EndMenu() => W.ImGui.EndMenu();
    public static bool MenuItem(ReadOnlySpan<char> name, ReadOnlySpan<char> shortcut = default, bool selected = false, bool enabled = true)
        => W.ImGui.MenuItem(name, selected, enabled, shortcut);

    // ── Style stacks ──────────────────────────────────────────────────
    public static void PushStyleColor(ImGuiCol idx, ImCol col) => W.ImGui.PushStyleColor((W.ImGuiCol)idx, col.underlying);
    public static void PushStyleColor(ImGuiCol idx, ImVec4 col) => W.ImGui.PushStyleColor((W.ImGuiCol)idx, col);
    public static void PopStyleColor(int count = 1) => W.ImGui.PopStyleColor(count);
    public static void PushStyleVar(ImGuiStyleVar idx, float val) => W.ImGui.PushStyleVar((W.ImGuiStyleVar)idx, val);
    public static void PushStyleVar(ImGuiStyleVar idx, ImVec2 val) => W.ImGui.PushStyleVar((W.ImGuiStyleVar)idx, val);
    public static void PushStyleVarX(ImGuiStyleVar idx, float val) => W.ImGui.PushStyleVarX((W.ImGuiStyleVar)idx, val);
    public static void PushStyleVarY(ImGuiStyleVar idx, float val) => W.ImGui.PushStyleVarY((W.ImGuiStyleVar)idx, val);
    public static void PopStyleVar(int count = 1) => W.ImGui.PopStyleVar(count);

    // ── Mouse / cursors ───────────────────────────────────────────────
    public static ImGuiMouseCursor GetMouseCursor() => (ImGuiMouseCursor)W.ImGui.GetMouseCursor();
    public static void SetMouseCursor(ImGuiMouseCursor cursorType) => W.ImGui.SetMouseCursor((W.ImGuiMouseCursor)cursorType);
    public static bool IsMouseDown(ImGuiMouseButton button) => W.ImGui.IsMouseDown((W.ImGuiMouseButton)button);
    public static bool IsMouseDown(int button) => W.ImGui.IsMouseDown((W.ImGuiMouseButton)button);
    public static bool IsMouseClicked(ImGuiMouseButton button, bool repeat = false) => W.ImGui.IsMouseClicked((W.ImGuiMouseButton)button, repeat);
    public static bool IsMouseClicked(int button, bool repeat = false) => W.ImGui.IsMouseClicked((W.ImGuiMouseButton)button, repeat);
    public static bool IsMouseDoubleClicked(ImGuiMouseButton button) => W.ImGui.IsMouseDoubleClicked((W.ImGuiMouseButton)button);
    public static bool IsMouseReleased(ImGuiMouseButton button) => W.ImGui.IsMouseReleased((W.ImGuiMouseButton)button);
    public static bool IsKeyDown(ImGuiKey key) => W.ImGui.IsKeyDown((W.ImGuiKey)key);
    public static bool IsKeyPressed(ImGuiKey key, bool repeat = true) => W.ImGui.IsKeyPressed((W.ImGuiKey)key, repeat);
    public static bool IsKeyReleased(ImGuiKey key) => W.ImGui.IsKeyReleased((W.ImGuiKey)key);

    // ── Item state ────────────────────────────────────────────────────
    public static bool IsItemHovered() => W.ImGui.IsItemHovered();
    public static bool IsItemClicked() => W.ImGui.IsItemClicked();
    public static bool IsItemClicked(ImGuiMouseButton button) => W.ImGui.IsItemClicked((W.ImGuiMouseButton)button);
    public static bool IsItemActivated() => W.ImGui.IsItemActivated();
    public static bool IsItemDeactivated() => W.ImGui.IsItemDeactivated();
    public static bool IsItemDeactivatedAfterEdit() => W.ImGui.IsItemDeactivatedAfterEdit();
    public static bool IsItemActive() => W.ImGui.IsItemActive();
    public static bool IsWindowFocused() => W.ImGui.IsWindowFocused();
    public static void SetTooltip(string text) => W.ImGui.SetTooltip(text);

    // ── Columns ───────────────────────────────────────────────────────
    public static void Columns(int count, ReadOnlySpan<char> id = default, bool border = true) => W.ImGui.Columns(count, border, id);
    public static void NextColumn() => W.ImGui.NextColumn();
    public static int GetColumnIndex() => (int)W.ImGui.GetColumnIndex();
    public static float GetColumnWidth(int columnIndex) => W.ImGui.GetColumnWidth(columnIndex);
    public static void SetColumnWidth(int columnIndex, float width) => W.ImGui.SetColumnWidth(columnIndex, width);
    public static float GetColumnOffset(int columnIndex) => W.ImGui.GetColumnOffset(columnIndex);
    public static void SetColumnOffset(int columnIndex, float offsetX) => W.ImGui.SetColumnOffset(columnIndex, offsetX);
    public static int GetColumnsCount() => (int)W.ImGui.GetColumnsCount();

    // ── Tables ────────────────────────────────────────────────────────
    public static bool BeginTable(ReadOnlySpan<char> strId, int column, ImGuiTableFlags flags = ImGuiTableFlags.None, ImVec2 outerSize = default, float innerWidth = 0.0f)
        => W.ImGui.BeginTable(strId, column, (W.ImGuiTableFlags)flags, outerSize, innerWidth);
    public static void EndTable() => W.ImGui.EndTable();
    public static void TableSetupColumn(ReadOnlySpan<char> label = default, ImGuiTableColumnFlags flags = ImGuiTableColumnFlags.None, float initWidthOrWeight = 0.0f, ImGuiID userID = default)
        => W.ImGui.TableSetupColumn(label, (W.ImGuiTableColumnFlags)flags, initWidthOrWeight, userID.underlying);
    public static void TableNextRow(ImGuiTableRowFlags rowFlags = ImGuiTableRowFlags.None, float minRowHeight = 0.0f)
        => W.ImGui.TableNextRow((W.ImGuiTableRowFlags)rowFlags, minRowHeight);
    public static bool TableNextColumn() => W.ImGui.TableNextColumn();
    public static bool TableSetColumnIndex(int columnN) => W.ImGui.TableSetColumnIndex(columnN);
    public static void TableSetBgColor(ImGuiTableBgTarget target, ImCol color, int columnN = -1)
        => W.ImGui.TableSetBgColor((W.ImGuiTableBgTarget)target, color.underlying, columnN);
}