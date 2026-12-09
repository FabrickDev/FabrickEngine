using System.Numerics;
using Fabrick.ENGINE.CORE;
using Fabrick.ENGINE.MATH;
using SDL3;

namespace Fabrick.ENGINE.RENDERER
{
    public partial class FABRICK_WINDOW
    {
        internal static nint Renderer;
        internal static nint Window;
        internal static int Width;
        internal static int Height;
        internal static int LogicalWidth;
        internal static int LogicalHeight;
        internal static bool RenderingFullScreen = false;
        internal static bool RenderingVSync = false;

        internal static bool WaitOtherToExit = false;

        // Color "3F1E11"
        internal static FABRICK_COLOR DefaultBackgroundColor = new FABRICK_COLOR(0x3F, 0x1E, 0x11, 0xFF);
        // Color FFF3D1
        internal static FABRICK_COLOR DefaultLogicalBackgroundColor = new FABRICK_COLOR(0xFF, 0xF3, 0xD1, 0xFF);

        internal static void Initialize(FABRICK_ENGINE ENGINE)
        {
            Window = ENGINE.GetWindow();
            Renderer = ENGINE.GetRenderer();
        }
        internal static void Update(FABRICK_ENGINE ENGINE)
        {
            Window = ENGINE.GetWindow();
            Renderer = ENGINE.GetRenderer();
        }
        public static void SetWindowSize(int Width, int Height)
        {
            SDL.SetWindowSize(Window, Width, Height);
        }
        public static Vector2 GetWindowSize()
        {
            SDL.GetWindowSize(Window, out int Width, out int Height);
            return new Vector2(Width, Height);
        }
        public static void SetWindowTitle(string Title)
        {
            SDL.SetWindowTitle(Window, Title);
        }
        public static void SetWindowTransparency(float Opacity)
        {
            SDL.SetWindowOpacity(Window, Opacity);
        }
        public static void SetWindowFlags(SDL.WindowFlags Flags)
        {
            SDL.SetWindowBordered(Window, (Flags & SDL.WindowFlags.Borderless) == 0);
            SDL.SetWindowResizable(Window, (Flags & SDL.WindowFlags.Resizable) != 0);
            SDL.SetWindowFullscreen(Window, (Flags & SDL.WindowFlags.Fullscreen) != 0);
            SDL.SetWindowAlwaysOnTop(Window, (Flags & SDL.WindowFlags.AlwaysOnTop) != 0);
        }
        public static void SetWindowPosition(int X, int Y)
        {
            SDL.SetWindowPosition(Window, X, Y);
        }
        public static Vector2 GetWindowPosition()
        {
            SDL.GetWindowPosition(Window, out int X, out int Y);
            return new Vector2(X, Y);
        }
        public static Vector2 GetScreenSize()
        {
            Vector2 screenSize = Vector2.Zero;
            if (SDL.GetCurrentDisplayMode(SDL.GetPrimaryDisplay()) is not null)
            {
                SDL.DisplayMode? DisplayMode = SDL.GetCurrentDisplayMode(SDL.GetPrimaryDisplay());
                if (DisplayMode.HasValue)
                {
                    screenSize.X = DisplayMode.Value.W;
                    screenSize.Y = DisplayMode.Value.H;
                }
            }
            return screenSize;
        }
        
        public static void SetResizeableWindow(bool state)
        {
            SDL.SetWindowResizable(Window, state);
        }

        // Get/Set Rendering Feature
        public static void SetFullScreen(bool state)
        {
            RenderingFullScreen = state;
            SDL.SetWindowFullscreen(Window, state);
        }
        public static bool IsFullScreen()
        {
            return RenderingFullScreen;
        }
        public static void SetVSync(bool state)
        {
            int state_i = 0;
            if (state)
            {
                state_i = 1;
            }
            else
            {
                state_i = 0;
            }
            RenderingVSync = state;
            SDL.SetRenderVSync(Renderer, state_i);
        }
        public static bool IsVSync()
        {
            return RenderingVSync;
        }
        public static bool IsWindowFocused()
        {
            return SDL.GetWindowFlags(Window).HasFlag(SDL.WindowFlags.InputFocus);
        }
        public static void SetBGColor(FABRICK_COLOR Color)
        {
            DefaultBackgroundColor = Color;
        }
        public static void SetLogicalBGColor(FABRICK_COLOR Color)
        {
            DefaultLogicalBackgroundColor = Color;
        }
        public static void WaitOtherExitState(bool State)
        {
            WaitOtherToExit = State;
        }
    }
}