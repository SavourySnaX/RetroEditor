/*******************************************************************************************
*
*   rlImGui integration for RetroEditor, built on the SavourySnaX.ImGuiNet wrapper
*   (NewImGuiWrapper) which targets the Dear ImGui 1.92/1.93 backend API.
*
*   Struct layouts come from the wrapper package (ABI-correct by construction);
*   the handful of cimgui entry points not exposed by the public facade are bound
*   locally in CimguiExports below.
*
********************************************************************************************/

using System.Numerics;
using System.Runtime.InteropServices;

using Raylib_cs.BleedingEdge;
using NewImGuiWrapper;
using System.Runtime.CompilerServices;

namespace rlImGui_cs
{
    /// <summary>
    /// Minimal cimgui entry points that the public NewImGuiWrapper.ImGui facade does not expose.
    /// Signatures are the stable cimgui export signatures.
    /// </summary>
    internal static unsafe class CimguiExports
    {
        [DllImport("cimgui", EntryPoint = "ImFontAtlas_AddFontDefaultBitmap")]
        internal static extern nint ImFontAtlas_AddFontDefaultBitmap(nint self, nint font_cfg);

        [DllImport("cimgui", EntryPoint = "ImFontAtlas_AddFontDefaultVector")]
        internal static extern nint ImFontAtlas_AddFontDefaultVector(nint self, nint font_cfg);

        [DllImport("cimgui", EntryPoint = "ImGuiIO_AddMousePosEvent")]
        internal static extern void ImGuiIO_AddMousePosEvent(nint io, float x, float y);

        [DllImport("cimgui", EntryPoint = "ImGuiIO_AddMouseButtonEvent")]
        internal static extern void ImGuiIO_AddMouseButtonEvent(nint io, int button, byte down);

        [DllImport("cimgui", EntryPoint = "ImGuiIO_AddMouseWheelEvent")]
        internal static extern void ImGuiIO_AddMouseWheelEvent(nint io, float wheelX, float wheelY);

        [DllImport("cimgui", EntryPoint = "ImGuiIO_AddFocusEvent")]
        internal static extern void ImGuiIO_AddFocusEvent(nint io, byte focused);

        [DllImport("cimgui", EntryPoint = "ImGuiIO_AddKeyEvent")]
        internal static extern void ImGuiIO_AddKeyEvent(nint io, ImGuiKey key, byte down);

        [DllImport("cimgui", EntryPoint = "ImGuiIO_AddKeyAnalogEvent")]
        internal static extern void ImGuiIO_AddKeyAnalogEvent(nint io, ImGuiKey key, byte down, float analogValue);

        [DllImport("cimgui", EntryPoint = "ImGuiIO_AddInputCharacter")]
        internal static extern void ImGuiIO_AddInputCharacter(nint io, uint c);

        [DllImport("cimgui", EntryPoint = "igGetMouseCursor")]
        internal static extern ImGuiMouseCursor igGetMouseCursor();
    }

    /// <summary>Input-event helpers that forward to the cimgui ImGuiIO_* entry points.</summary>
    internal static unsafe class ImGuiIOEvents
    {
        internal static void AddMousePosEvent(ref ImGuiIO io, float x, float y) =>
            CimguiExports.ImGuiIO_AddMousePosEvent((nint)Unsafe.AsPointer(ref io), x, y);
        internal static void AddMouseButtonEvent(ref ImGuiIO io, int button, bool down) =>
            CimguiExports.ImGuiIO_AddMouseButtonEvent((nint)Unsafe.AsPointer(ref io), button, (byte)(down ? 1 : 0));
        internal static void AddMouseWheelEvent(ref ImGuiIO io, float x, float y) =>
            CimguiExports.ImGuiIO_AddMouseWheelEvent((nint)Unsafe.AsPointer(ref io), x, y);
        internal static void AddFocusEvent(ref ImGuiIO io, bool focused) =>
            CimguiExports.ImGuiIO_AddFocusEvent((nint)Unsafe.AsPointer(ref io), (byte)(focused ? 1 : 0));
        internal static void AddKeyEvent(ref ImGuiIO io, ImGuiKey key, bool down) =>
            CimguiExports.ImGuiIO_AddKeyEvent((nint)Unsafe.AsPointer(ref io), key, (byte)(down ? 1 : 0));
        internal static void AddKeyAnalogEvent(ref ImGuiIO io, ImGuiKey key, bool down, float analog) =>
            CimguiExports.ImGuiIO_AddKeyAnalogEvent((nint)Unsafe.AsPointer(ref io), key, (byte)(down ? 1 : 0), analog);
        internal static void AddInputCharacter(ref ImGuiIO io, uint c) =>
            CimguiExports.ImGuiIO_AddInputCharacter((nint)Unsafe.AsPointer(ref io), c);
    }

    internal static unsafe class rlImGui
    {
        internal static nint ImGuiContext = default!;

        private static ImGuiMouseCursor CurrentMouseCursor = ImGuiMouseCursor.COUNT;
        private static Dictionary<ImGuiMouseCursor, MouseCursor> MouseCursorMap = new Dictionary<ImGuiMouseCursor, MouseCursor>();
        private static Dictionary<uint, Texture2D> imGuiTextureMap = new Dictionary<uint, Texture2D>();

        static Dictionary<KeyboardKey, ImGuiKey> RaylibKeyMap = new Dictionary<KeyboardKey, ImGuiKey>();

        internal static bool LastFrameFocused = false;

        internal static bool LastControlPressed = false;
        internal static bool LastShiftPressed = false;
        internal static bool LastAltPressed = false;
        internal static bool LastSuperPressed = false;
        internal static bool windowIsHighDPI = false;

        internal static bool rlImGuiIsControlDown() { return Raylib.IsKeyDown(KeyboardKey.RightControl) || Raylib.IsKeyDown(KeyboardKey.LeftControl); }
        internal static bool rlImGuiIsShiftDown() { return Raylib.IsKeyDown(KeyboardKey.RightShift) || Raylib.IsKeyDown(KeyboardKey.LeftShift); }
        internal static bool rlImGuiIsAltDown() { return Raylib.IsKeyDown(KeyboardKey.RightAlt) || Raylib.IsKeyDown(KeyboardKey.LeftAlt); }
        internal static bool rlImGuiIsSuperDown() { return Raylib.IsKeyDown(KeyboardKey.RightSuper) || Raylib.IsKeyDown(KeyboardKey.LeftSuper); }

        internal static void Setup(bool darkTheme = true, bool enableDocking = false)
        {
            windowIsHighDPI = Raylib.IsWindowState(ConfigFlags.WindowHighDpi) || RuntimeInformation.IsOSPlatform(OSPlatform.OSX);
            BeginInitImGui();

            if (darkTheme)
                ImGui.StyleColorsDark();
            else
                ImGui.StyleColorsLight();

            ref var io = ref GetIO();
            if (enableDocking)
                io.ConfigFlags |= ImGuiConfigFlags.DockingEnable | ImGuiConfigFlags.ViewportsEnable;

            io.ConfigWindowsMoveFromTitleBarOnly = true;
            io.ConfigDpiScaleFonts = true;
            io.ConfigDpiScaleViewports = true;

            EndInitImGui();
        }

        internal static void BeginInitImGui()
        {
            MouseCursorMap = new Dictionary<ImGuiMouseCursor, MouseCursor>();

            LastFrameFocused = Raylib.IsWindowFocused();
            LastControlPressed = false;
            LastShiftPressed = false;
            LastAltPressed = false;
            LastSuperPressed = false;

            SetupKeymap();

            ImGuiContext = ImGui.CreateContext();
        }

        internal static void SetupKeymap()
        {
            if (RaylibKeyMap.Count > 0)
                return;

            // build up a map of raylib keys to ImGuiKeys
            RaylibKeyMap[KeyboardKey.Apostrophe] = ImGuiKey.Apostrophe;
            RaylibKeyMap[KeyboardKey.Comma] = ImGuiKey.Comma;
            RaylibKeyMap[KeyboardKey.Minus] = ImGuiKey.Minus;
            RaylibKeyMap[KeyboardKey.Period] = ImGuiKey.Period;
            RaylibKeyMap[KeyboardKey.Slash] = ImGuiKey.Slash;
            RaylibKeyMap[KeyboardKey.Zero] = ImGuiKey.ImGuiKey_0;
            RaylibKeyMap[KeyboardKey.One] = ImGuiKey.ImGuiKey_1;
            RaylibKeyMap[KeyboardKey.Two] = ImGuiKey.ImGuiKey_2;
            RaylibKeyMap[KeyboardKey.Three] = ImGuiKey.ImGuiKey_3;
            RaylibKeyMap[KeyboardKey.Four] = ImGuiKey.ImGuiKey_4;
            RaylibKeyMap[KeyboardKey.Five] = ImGuiKey.ImGuiKey_5;
            RaylibKeyMap[KeyboardKey.Six] = ImGuiKey.ImGuiKey_6;
            RaylibKeyMap[KeyboardKey.Seven] = ImGuiKey.ImGuiKey_7;
            RaylibKeyMap[KeyboardKey.Eight] = ImGuiKey.ImGuiKey_8;
            RaylibKeyMap[KeyboardKey.Nine] = ImGuiKey.ImGuiKey_9;
            RaylibKeyMap[KeyboardKey.Semicolon] = ImGuiKey.Semicolon;
            RaylibKeyMap[KeyboardKey.Equal] = ImGuiKey.Equal;
            RaylibKeyMap[KeyboardKey.A] = ImGuiKey.A;
            RaylibKeyMap[KeyboardKey.B] = ImGuiKey.B;
            RaylibKeyMap[KeyboardKey.C] = ImGuiKey.C;
            RaylibKeyMap[KeyboardKey.D] = ImGuiKey.D;
            RaylibKeyMap[KeyboardKey.E] = ImGuiKey.E;
            RaylibKeyMap[KeyboardKey.F] = ImGuiKey.F;
            RaylibKeyMap[KeyboardKey.G] = ImGuiKey.G;
            RaylibKeyMap[KeyboardKey.H] = ImGuiKey.H;
            RaylibKeyMap[KeyboardKey.I] = ImGuiKey.I;
            RaylibKeyMap[KeyboardKey.J] = ImGuiKey.J;
            RaylibKeyMap[KeyboardKey.K] = ImGuiKey.K;
            RaylibKeyMap[KeyboardKey.L] = ImGuiKey.L;
            RaylibKeyMap[KeyboardKey.M] = ImGuiKey.M;
            RaylibKeyMap[KeyboardKey.N] = ImGuiKey.N;
            RaylibKeyMap[KeyboardKey.O] = ImGuiKey.O;
            RaylibKeyMap[KeyboardKey.P] = ImGuiKey.P;
            RaylibKeyMap[KeyboardKey.Q] = ImGuiKey.Q;
            RaylibKeyMap[KeyboardKey.R] = ImGuiKey.R;
            RaylibKeyMap[KeyboardKey.S] = ImGuiKey.S;
            RaylibKeyMap[KeyboardKey.T] = ImGuiKey.T;
            RaylibKeyMap[KeyboardKey.U] = ImGuiKey.U;
            RaylibKeyMap[KeyboardKey.V] = ImGuiKey.V;
            RaylibKeyMap[KeyboardKey.W] = ImGuiKey.W;
            RaylibKeyMap[KeyboardKey.X] = ImGuiKey.X;
            RaylibKeyMap[KeyboardKey.Y] = ImGuiKey.Y;
            RaylibKeyMap[KeyboardKey.Z] = ImGuiKey.Z;
            RaylibKeyMap[KeyboardKey.Space] = ImGuiKey.Space;
            RaylibKeyMap[KeyboardKey.Escape] = ImGuiKey.Escape;
            RaylibKeyMap[KeyboardKey.Enter] = ImGuiKey.Enter;
            RaylibKeyMap[KeyboardKey.Tab] = ImGuiKey.Tab;
            RaylibKeyMap[KeyboardKey.Backspace] = ImGuiKey.Backspace;
            RaylibKeyMap[KeyboardKey.Insert] = ImGuiKey.Insert;
            RaylibKeyMap[KeyboardKey.Delete] = ImGuiKey.Delete;
            RaylibKeyMap[KeyboardKey.Right] = ImGuiKey.RightArrow;
            RaylibKeyMap[KeyboardKey.Left] = ImGuiKey.LeftArrow;
            RaylibKeyMap[KeyboardKey.Down] = ImGuiKey.DownArrow;
            RaylibKeyMap[KeyboardKey.Up] = ImGuiKey.UpArrow;
            RaylibKeyMap[KeyboardKey.PageUp] = ImGuiKey.PageUp;
            RaylibKeyMap[KeyboardKey.PageDown] = ImGuiKey.PageDown;
            RaylibKeyMap[KeyboardKey.Home] = ImGuiKey.Home;
            RaylibKeyMap[KeyboardKey.End] = ImGuiKey.End;
            RaylibKeyMap[KeyboardKey.CapsLock] = ImGuiKey.CapsLock;
            RaylibKeyMap[KeyboardKey.ScrollLock] = ImGuiKey.ScrollLock;
            RaylibKeyMap[KeyboardKey.NumLock] = ImGuiKey.NumLock;
            RaylibKeyMap[KeyboardKey.PrintScreen] = ImGuiKey.PrintScreen;
            RaylibKeyMap[KeyboardKey.Pause] = ImGuiKey.Pause;
            RaylibKeyMap[KeyboardKey.F1] = ImGuiKey.F1;
            RaylibKeyMap[KeyboardKey.F2] = ImGuiKey.F2;
            RaylibKeyMap[KeyboardKey.F3] = ImGuiKey.F3;
            RaylibKeyMap[KeyboardKey.F4] = ImGuiKey.F4;
            RaylibKeyMap[KeyboardKey.F5] = ImGuiKey.F5;
            RaylibKeyMap[KeyboardKey.F6] = ImGuiKey.F6;
            RaylibKeyMap[KeyboardKey.F7] = ImGuiKey.F7;
            RaylibKeyMap[KeyboardKey.F8] = ImGuiKey.F8;
            RaylibKeyMap[KeyboardKey.F9] = ImGuiKey.F9;
            RaylibKeyMap[KeyboardKey.F10] = ImGuiKey.F10;
            RaylibKeyMap[KeyboardKey.F11] = ImGuiKey.F11;
            RaylibKeyMap[KeyboardKey.F12] = ImGuiKey.F12;
            RaylibKeyMap[KeyboardKey.LeftShift] = ImGuiKey.LeftShift;
            RaylibKeyMap[KeyboardKey.LeftControl] = ImGuiKey.LeftCtrl;
            RaylibKeyMap[KeyboardKey.LeftAlt] = ImGuiKey.LeftAlt;
            RaylibKeyMap[KeyboardKey.LeftSuper] = ImGuiKey.LeftSuper;
            RaylibKeyMap[KeyboardKey.RightShift] = ImGuiKey.RightShift;
            RaylibKeyMap[KeyboardKey.RightControl] = ImGuiKey.RightCtrl;
            RaylibKeyMap[KeyboardKey.RightAlt] = ImGuiKey.RightAlt;
            RaylibKeyMap[KeyboardKey.RightSuper] = ImGuiKey.RightSuper;
            RaylibKeyMap[KeyboardKey.KbMenu] = ImGuiKey.Menu;
            RaylibKeyMap[KeyboardKey.LeftBracket] = ImGuiKey.LeftBracket;
            RaylibKeyMap[KeyboardKey.Backslash] = ImGuiKey.Backslash;
            RaylibKeyMap[KeyboardKey.RightBracket] = ImGuiKey.RightBracket;
            RaylibKeyMap[KeyboardKey.Grave] = ImGuiKey.GraveAccent;
            RaylibKeyMap[KeyboardKey.Kp0] = ImGuiKey.Keypad0;
            RaylibKeyMap[KeyboardKey.Kp1] = ImGuiKey.Keypad1;
            RaylibKeyMap[KeyboardKey.Kp2] = ImGuiKey.Keypad2;
            RaylibKeyMap[KeyboardKey.Kp3] = ImGuiKey.Keypad3;
            RaylibKeyMap[KeyboardKey.Kp4] = ImGuiKey.Keypad4;
            RaylibKeyMap[KeyboardKey.Kp5] = ImGuiKey.Keypad5;
            RaylibKeyMap[KeyboardKey.Kp6] = ImGuiKey.Keypad6;
            RaylibKeyMap[KeyboardKey.Kp7] = ImGuiKey.Keypad7;
            RaylibKeyMap[KeyboardKey.Kp8] = ImGuiKey.Keypad8;
            RaylibKeyMap[KeyboardKey.Kp9] = ImGuiKey.Keypad9;
            RaylibKeyMap[KeyboardKey.KpDecimal] = ImGuiKey.KeypadDecimal;
            RaylibKeyMap[KeyboardKey.KpDivide] = ImGuiKey.KeypadDivide;
            RaylibKeyMap[KeyboardKey.KpMultiply] = ImGuiKey.KeypadMultiply;
            RaylibKeyMap[KeyboardKey.KpSubtract] = ImGuiKey.KeypadSubtract;
            RaylibKeyMap[KeyboardKey.KpAdd] = ImGuiKey.KeypadAdd;
            RaylibKeyMap[KeyboardKey.KpEnter] = ImGuiKey.KeypadEnter;
            RaylibKeyMap[KeyboardKey.KpEqual] = ImGuiKey.KeypadEqual;
        }

        private static void SetupMouseCursors()
        {
            MouseCursorMap.Clear();
            MouseCursorMap[ImGuiMouseCursor.Arrow] = MouseCursor.Arrow;
            MouseCursorMap[ImGuiMouseCursor.TextInput] = MouseCursor.IBeam;
            MouseCursorMap[ImGuiMouseCursor.Hand] = MouseCursor.PointingHand;
            MouseCursorMap[ImGuiMouseCursor.ResizeAll] = MouseCursor.ResizeAll;
            MouseCursorMap[ImGuiMouseCursor.ResizeEW] = MouseCursor.ResizeEw;
            MouseCursorMap[ImGuiMouseCursor.ResizeNESW] = MouseCursor.ResizeNesw;
            MouseCursorMap[ImGuiMouseCursor.ResizeNS] = MouseCursor.ResizeNs;
            MouseCursorMap[ImGuiMouseCursor.ResizeNWSE] = MouseCursor.ResizeNwse;
            MouseCursorMap[ImGuiMouseCursor.NotAllowed] = MouseCursor.NotAllowed;
        }

        [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
        unsafe internal static byte* rlImGuiGetClipText(nint userData)
        {
            return Raylib.GetClipboardText();
        }

        [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
        unsafe internal static void rlImGuiSetClipText(nint userData, byte* text)
        {
            Raylib.SetClipboardText(text);
        }

        [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })]
        unsafe internal static float rlImGuiGetWindowDpiScale(nint viewport)
        {
            return Raylib.GetWindowScaleDPI().X;
        }

        internal static void EndInitImGui()
        {
            SetupMouseCursors();

            ImGui.SetCurrentContext(ImGuiContext);

            ref var io = ref GetIO();
            nint defaultFont = io.Fonts;
            // 1.93+: load the default font explicitly. AddFontDefault() uses a DPI heuristic
            // that imgui re-validates against the first frames and errors out on high-DPI.
            float fbScale = windowIsHighDPI ? Raylib.GetWindowScaleDPI().X : 1.0f;
            if (13.0f * fbScale >= 15.0f)
                CimguiExports.ImFontAtlas_AddFontDefaultVector(defaultFont, nint.Zero);
            else
                CimguiExports.ImFontAtlas_AddFontDefaultBitmap(defaultFont, nint.Zero);

            ref var platformIO = ref GetPlatformIO();

            io.BackendFlags |= ImGuiBackendFlags.HasMouseCursors | ImGuiBackendFlags.HasSetMousePos | ImGuiBackendFlags.HasGamepad |
                              ImGuiBackendFlags.RendererHasTextures;

            io.MousePos.x = 0;
            io.MousePos.y = 0;

            // copy/paste callbacks + dpi scale (function pointers)
            platformIO.Platform_SetClipboardTextFn = (nint)_setClipTextFn;
            platformIO.Platform_GetClipboardTextFn = (nint)_getClipTextFn;
            platformIO.Platform_ClipboardUserData = nint.Zero;
            platformIO.Platform_GetWindowDpiScale = (nint)_dpiScaleFn;
        }

        private static void SetMouseEvent(ref ImGuiIO io, MouseButton rayMouse, ImGuiMouseButton imGuiMouse)
        {
            if (Raylib.IsMouseButtonPressed(rayMouse))
                ImGuiIOEvents.AddMouseButtonEvent(ref io, (int)imGuiMouse, true);
            else if (Raylib.IsMouseButtonReleased(rayMouse))
                ImGuiIOEvents.AddMouseButtonEvent(ref io, (int)imGuiMouse, false);
        }

        private static void NewFrame(float dt = -1)
        {
            ref ImGuiIO io = ref GetIO();

            if (Raylib.IsWindowFullscreen())
            {
                int monitor = Raylib.GetCurrentMonitor();
                io.DisplaySize = new ImVec2 { x = Raylib.GetMonitorWidth(monitor), y = Raylib.GetMonitorHeight(monitor) };
            }
            else
            {
                io.DisplaySize = new ImVec2 { x = Raylib.GetScreenWidth(), y = Raylib.GetScreenHeight() };
            }

            io.DisplayFramebufferScale = new ImVec2 { x = 1, y = 1 };

            if (windowIsHighDPI)
            {
                var scale = Raylib.GetWindowScaleDPI();
                io.DisplayFramebufferScale = new ImVec2 { x = scale.X, y = scale.Y };
            }

            io.DeltaTime = dt >= 0 ? dt : Raylib.GetFrameTime();

            if (io.WantSetMousePos)
            {
                Raylib.SetMousePosition((int)io.MousePos.x, (int)io.MousePos.y);
            }
            else
            {
                ImGuiIOEvents.AddMousePosEvent(ref io, Raylib.GetMouseX(), Raylib.GetMouseY());
            }

            SetMouseEvent(ref io, MouseButton.Left, ImGuiMouseButton.Left);
            SetMouseEvent(ref io, MouseButton.Right, ImGuiMouseButton.Right);
            SetMouseEvent(ref io, MouseButton.Middle, ImGuiMouseButton.Middle);
            SetMouseEvent(ref io, MouseButton.Forward, ImGuiMouseButton.Middle + 1);
            SetMouseEvent(ref io, MouseButton.Back, ImGuiMouseButton.Middle + 2);

            var wheelMove = Raylib.GetMouseWheelMoveV();
            ImGuiIOEvents.AddMouseWheelEvent(ref io, wheelMove.X, wheelMove.Y);

            if ((io.ConfigFlags & ImGuiConfigFlags.NoMouseCursorChange) == 0)
            {
                ImGuiMouseCursor imgui_cursor = CimguiExports.igGetMouseCursor();
                if (imgui_cursor != CurrentMouseCursor || io.MouseDrawCursor)
                {
                    CurrentMouseCursor = imgui_cursor;
                    if (io.MouseDrawCursor || imgui_cursor == ImGuiMouseCursor.None)
                    {
                        Raylib.HideCursor();
                    }
                    else
                    {
                        Raylib.ShowCursor();
                        if (!MouseCursorMap.ContainsKey(imgui_cursor))
                            Raylib.SetMouseCursor(MouseCursor.Default);
                        else
                            Raylib.SetMouseCursor(MouseCursorMap[imgui_cursor]);
                    }
                }
            }
        }

        private static void FrameEvents()
        {
            ref ImGuiIO io = ref GetIO();

            bool focused = Raylib.IsWindowFocused();
            if (focused != LastFrameFocused)
                ImGuiIOEvents.AddFocusEvent(ref io, focused);
            LastFrameFocused = focused;

            bool ctrlDown = rlImGuiIsControlDown();
            if (ctrlDown != LastControlPressed)
                ImGuiIOEvents.AddKeyEvent(ref io, ImGuiKey.ImGuiMod_Ctrl, ctrlDown);
            LastControlPressed = ctrlDown;

            bool shiftDown = rlImGuiIsShiftDown();
            if (shiftDown != LastShiftPressed)
                ImGuiIOEvents.AddKeyEvent(ref io, ImGuiKey.ImGuiMod_Shift, shiftDown);
            LastShiftPressed = shiftDown;

            bool altDown = rlImGuiIsAltDown();
            if (altDown != LastAltPressed)
                ImGuiIOEvents.AddKeyEvent(ref io, ImGuiKey.ImGuiMod_Alt, altDown);
            LastAltPressed = altDown;

            bool superDown = rlImGuiIsSuperDown();
            if (superDown != LastSuperPressed)
                ImGuiIOEvents.AddKeyEvent(ref io, ImGuiKey.ImGuiMod_Super, superDown);
            LastSuperPressed = superDown;

            var keyId = Raylib.GetKeyPressed();
            while (keyId != 0)
            {
                if (RaylibKeyMap.ContainsKey(keyId))
                    ImGuiIOEvents.AddKeyEvent(ref io, RaylibKeyMap[keyId], true);
                keyId = Raylib.GetKeyPressed();
            }

            foreach (var keyItr in RaylibKeyMap)
            {
                if (Raylib.IsKeyReleased(keyItr.Key))
                    ImGuiIOEvents.AddKeyEvent(ref io, keyItr.Value, false);
            }

            var pressed = Raylib.GetCharPressed();
            while (pressed != 0)
            {
                ImGuiIOEvents.AddInputCharacter(ref io, (uint)pressed);
                pressed = Raylib.GetCharPressed();
            }

            if ((io.ConfigFlags & ImGuiConfigFlags.NavEnableGamepad) != 0 && Raylib.IsGamepadAvailable(0))
            {
                HandleGamepadButtonEvent(ref io, GamepadButton.LeftFaceUp, ImGuiKey.GamepadDpadUp);
                HandleGamepadButtonEvent(ref io, GamepadButton.LeftFaceRight, ImGuiKey.GamepadDpadRight);
                HandleGamepadButtonEvent(ref io, GamepadButton.LeftFaceDown, ImGuiKey.GamepadDpadDown);
                HandleGamepadButtonEvent(ref io, GamepadButton.LeftFaceLeft, ImGuiKey.GamepadDpadLeft);

                HandleGamepadButtonEvent(ref io, GamepadButton.RightFaceUp, ImGuiKey.GamepadFaceUp);
                HandleGamepadButtonEvent(ref io, GamepadButton.RightFaceRight, ImGuiKey.GamepadDpadRight);
                HandleGamepadButtonEvent(ref io, GamepadButton.RightFaceDown, ImGuiKey.GamepadFaceDown);
                HandleGamepadButtonEvent(ref io, GamepadButton.RightFaceLeft, ImGuiKey.GamepadDpadLeft);

                HandleGamepadButtonEvent(ref io, GamepadButton.LeftTrigger1, ImGuiKey.GamepadL1);
                HandleGamepadButtonEvent(ref io, GamepadButton.LeftTrigger2, ImGuiKey.GamepadL2);
                HandleGamepadButtonEvent(ref io, GamepadButton.RightTrigger1, ImGuiKey.GamepadR1);
                HandleGamepadButtonEvent(ref io, GamepadButton.RightTrigger2, ImGuiKey.GamepadR2);
                HandleGamepadButtonEvent(ref io, GamepadButton.LeftThumb, ImGuiKey.GamepadL3);
                HandleGamepadButtonEvent(ref io, GamepadButton.RightThumb, ImGuiKey.GamepadR3);

                HandleGamepadButtonEvent(ref io, GamepadButton.MiddleLeft, ImGuiKey.GamepadStart);
                HandleGamepadButtonEvent(ref io, GamepadButton.MiddleRight, ImGuiKey.GamepadBack);

                HandleGamepadStickEvent(ref io, GamepadAxis.LeftX, ImGuiKey.GamepadLStickLeft, ImGuiKey.GamepadLStickRight);
                HandleGamepadStickEvent(ref io, GamepadAxis.LeftY, ImGuiKey.GamepadLStickUp, ImGuiKey.GamepadLStickDown);
                HandleGamepadStickEvent(ref io, GamepadAxis.RightX, ImGuiKey.GamepadRStickLeft, ImGuiKey.GamepadRStickRight);
                HandleGamepadStickEvent(ref io, GamepadAxis.RightY, ImGuiKey.GamepadRStickUp, ImGuiKey.GamepadRStickDown);
            }
        }

        private static void HandleGamepadButtonEvent(ref ImGuiIO io, GamepadButton button, ImGuiKey key)
        {
            if (Raylib.IsGamepadButtonPressed(0, button))
                ImGuiIOEvents.AddKeyEvent(ref io, key, true);
            else if (Raylib.IsGamepadButtonReleased(0, button))
                ImGuiIOEvents.AddKeyEvent(ref io, key, false);
        }

        private static void HandleGamepadStickEvent(ref ImGuiIO io, GamepadAxis axis, ImGuiKey negKey, ImGuiKey posKey)
        {
            const float deadZone = 0.20f;
            float axisValue = Raylib.GetGamepadAxisMovement(0, axis);
            ImGuiIOEvents.AddKeyAnalogEvent(ref io, negKey, axisValue < -deadZone, axisValue < -deadZone ? -axisValue : 0);
            ImGuiIOEvents.AddKeyAnalogEvent(ref io, posKey, axisValue > deadZone, axisValue > deadZone ? axisValue : 0);
        }

        internal static void Begin(float dt = -1)
        {
            ImGui.SetCurrentContext(ImGuiContext);

            NewFrame(dt);
            FrameEvents();
            ImGui.NewFrame();
        }

        private static void EnableScissor(float x, float y, float width, float height)
        {
            Rlgl.EnableScissorTest();
            ref ImGuiIO io = ref GetIO();

            ImVec2 scale = new ImVec2 { x = 1.0f, y = 1.0f };
            if (windowIsHighDPI)
                scale = io.DisplayFramebufferScale;

            Rlgl.Scissor(
                (int)(x * scale.x),
                (int)((io.DisplaySize.y - (int)(y + height)) * scale.y),
                (int)(width * scale.x),
                (int)(height * scale.y));
        }

        private static void TriangleVert(ImDrawVert idx_vert)
        {
            float r = ((idx_vert.col >> 0) & 0xFF) / 255.0f;
            float g = ((idx_vert.col >> 8) & 0xFF) / 255.0f;
            float b = ((idx_vert.col >> 16) & 0xFF) / 255.0f;
            float a = ((idx_vert.col >> 24) & 0xFF) / 255.0f;

            Rlgl.Color4f(r, g, b, a);
            Rlgl.TexCoord2f(idx_vert.uv.x, idx_vert.uv.y);
            Rlgl.Vertex2f(idx_vert.pos.x, idx_vert.pos.y);
        }

        private unsafe static void RenderTriangles(uint count, uint indexStart, ImVector indexBuffer, ImVector vertBuffer, uint textureId)
        {
            if (count < 3)
                return;

            Rlgl.Begin(RlglEnum.Triangles);
            Rlgl.SetTexture(textureId);

            var indexBufferPtr = (ushort*)indexBuffer.Data;
            var vertBufferPtr = (ImDrawVert*)vertBuffer.Data;
            for (int i = 0; i <= (count - 3); i += 3)
            {
                if (Rlgl.CheckRenderBatchLimit(3))
                {
                    Rlgl.Begin(RlglEnum.Triangles);
                    Rlgl.SetTexture(textureId);
                }

                ushort indexA = indexBufferPtr[(int)indexStart + i];
                ushort indexB = indexBufferPtr[(int)indexStart + i + 1];
                ushort indexC = indexBufferPtr[(int)indexStart + i + 2];

                ImDrawVert vertexA = vertBufferPtr[indexA];
                ImDrawVert vertexB = vertBufferPtr[indexB];
                ImDrawVert vertexC = vertBufferPtr[indexC];

                TriangleVert(vertexA);
                TriangleVert(vertexB);
                TriangleVert(vertexC);
            }
            Rlgl.End();
        }

        private static unsafe void UpdateTextureData(ImTextureData* tex)
        {
            if (tex->Status == ImTextureStatus.WantCreate)
            {
                if (tex->Format != ImTextureFormat.RGBA32)
                    throw new NotSupportedException("Only RGBA32 texture format is supported in this backend");

                Image image = new Image
                {
                    Data = (void*)tex->Pixels,
                    Width = tex->Width,
                    Height = tex->Height,
                    Mipmaps = 1,
                    Format = PixelFormat.UncompressedR8G8B8A8,
                };

                var texture2D = Raylib.LoadTextureFromImage(image);
                imGuiTextureMap.Add(texture2D.Id, texture2D);

                tex->TexID = texture2D.Id;
                tex->Status = ImTextureStatus.OK;
            }
            if (tex->Status == ImTextureStatus.WantUpdates)
            {
                if (tex->Format != ImTextureFormat.RGBA32)
                    throw new NotSupportedException("Only RGBA32 texture format is supported in this backend");

                var updateTexture = imGuiTextureMap[(uint)tex->TexID];
                Image image = new Image
                {
                    Data = (void*)tex->Pixels,
                    Width = tex->Width,
                    Height = tex->Height,
                    Mipmaps = 1,
                    Format = PixelFormat.UncompressedR8G8B8A8,
                };
                Raylib.UpdateTexture(updateTexture, image.Data);
                tex->Status = ImTextureStatus.OK;
            }
            if (tex->Status == ImTextureStatus.WantDestroy && tex->UnusedFrames > 0)
            {
                tex->TexID = 0;
                tex->Status = ImTextureStatus.Destroyed;
            }
        }

        private unsafe static void RenderData()
        {
            Rlgl.DrawRenderBatchActive();
            Rlgl.DisableBackfaceCulling();

            nint data = ImGui.GetDrawData();
            ImDrawData* dataPtr = (ImDrawData*)data;
            if (data != 0)
            {
                ImVector* texturesPtr = (ImVector*)dataPtr->Textures;
                for (int t = 0; t < texturesPtr->Size; t++)
                {
                    nint texturePtr = Marshal.ReadIntPtr(texturesPtr->Data, t * sizeof(nint));
                    var texture = (ImTextureData*)texturePtr;
                    if (texture->Status != ImTextureStatus.OK)
                    {
                        UpdateTextureData(texture);
                    }
                }
            }

            for (int l = 0; l < dataPtr->CmdLists.Size; l++)
            {
                nint cmdListPtr = Marshal.ReadIntPtr(dataPtr->CmdLists.Data, l * sizeof(nint));
                ImDrawList* commandList = (ImDrawList*)cmdListPtr;
                for (int cmdIndex = 0; cmdIndex < commandList->CmdBuffer.Size; cmdIndex++)
                {
                    var cmd = (ImDrawCmd*)(commandList->CmdBuffer.Data + cmdIndex * sizeof(ImDrawCmd));

                    EnableScissor(cmd->ClipRect.x - dataPtr->DisplayPos.x,
                                  cmd->ClipRect.y - dataPtr->DisplayPos.y,
                                  cmd->ClipRect.z - (cmd->ClipRect.x - dataPtr->DisplayPos.x),
                                  cmd->ClipRect.w - (cmd->ClipRect.y - dataPtr->DisplayPos.y));

                    var textureId = (uint)cmd->TexRef.GetTexID();
                    RenderTriangles(cmd->ElemCount, cmd->IdxOffset, commandList->IdxBuffer, commandList->VtxBuffer, textureId);
                    Rlgl.DrawRenderBatchActive();
                }
            }
            Rlgl.SetTexture(0);
            Rlgl.DisableScissorTest();
            Rlgl.EnableBackfaceCulling();
        }

        // ── Helper methods for the wrapper ──

        private static delegate* unmanaged[Cdecl]<nint, byte*, void> _setClipTextFn = &rlImGuiSetClipText;
        private static delegate* unmanaged[Cdecl]<nint, byte*> _getClipTextFn = &rlImGuiGetClipText;
        private static delegate* unmanaged[Cdecl]<nint, float> _dpiScaleFn = &rlImGuiGetWindowDpiScale;

        private static unsafe ref ImGuiIO GetIO()
        {
            return ref Unsafe.AsRef<ImGuiIO>((void*)ImGui.GetIO());
        }

        private static unsafe ref ImGuiPlatformIO GetPlatformIO()
        {
            return ref Unsafe.AsRef<ImGuiPlatformIO>((void*)ImGui.GetPlatformIO());
        }

        internal static void End()
        {
            ImGui.SetCurrentContext(ImGuiContext);
            ImGui.Render();
            RenderData();
        }

        internal static void Shutdown()
        {
            ImGui.DestroyContext(ImGuiContext);
        }

        // ── Texture drawing helpers (legacy surface used by RetroEditor widgets) ──

        internal static void Image(Texture2D image) =>
            ImGui.Image(new ImTextureRef { TexID = (ulong)image.Id }, new ImVec2 { x = image.Width, y = image.Height });

        internal static void ImageSize(Texture2D image, int width, int height) =>
            ImGui.Image(new ImTextureRef { TexID = (ulong)image.Id }, new ImVec2 { x = width, y = height });

        internal static void ImageSize(Texture2D image, ImVec2 size) =>
            ImGui.Image(new ImTextureRef { TexID = (ulong)image.Id }, size);

        internal static void ImageRect(Texture2D image, int destWidth, int destHeight, Rectangle sourceRect)
        {
            ImVec2 uv0 = new ImVec2();
            ImVec2 uv1 = new ImVec2();

            if (sourceRect.Width < 0)
            {
                uv0.x = -((float)sourceRect.X / image.Width);
                uv1.x = (uv0.x - (float)(Math.Abs(sourceRect.Width) / image.Width));
            }
            else
            {
                uv0.x = (float)sourceRect.X / image.Width;
                uv1.x = uv0.x + (float)(sourceRect.Width / image.Width);
            }

            if (sourceRect.Height < 0)
            {
                uv0.y = -((float)sourceRect.Y / image.Height);
                uv1.y = (uv0.y - (float)(Math.Abs(sourceRect.Height) / image.Height));
            }
            else
            {
                uv0.y = (float)sourceRect.Y / image.Height;
                uv1.y = uv0.y + (float)(sourceRect.Height / image.Height);
            }

            ImGui.Image(new ImTextureRef { TexID = (ulong)image.Id }, new ImVec2 { x = destWidth, y = destHeight }, uv0, uv1);
        }

        internal static void ImageRenderTexture(RenderTexture2D image) =>
            ImageRect(image.Texture, image.Texture.Width, image.Texture.Height, new Rectangle(0, 0, image.Texture.Width, -image.Texture.Height));
    }
}