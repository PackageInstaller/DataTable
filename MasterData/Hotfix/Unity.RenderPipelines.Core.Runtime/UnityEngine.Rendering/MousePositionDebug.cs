namespace UnityEngine.Rendering;

public class MousePositionDebug
{
	private static MousePositionDebug s_Instance;

	public static MousePositionDebug instance
	{
		get
		{
			if (s_Instance == null)
			{
				s_Instance = new MousePositionDebug();
			}
			return s_Instance;
		}
	}

	public void Build()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public void Cleanup()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}

	public Vector2 GetMousePosition(float ScreenHeight, bool sceneView)
	{
		return Input.mousePosition;
	}

	public Vector2 GetMouseClickPosition(float ScreenHeight)
	{
		return Vector2.zero;
	}

	public MousePositionDebug()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0x77*/;
	}

	static MousePositionDebug()
	{
		_ = 5;
		/*Error: End of method reached without returning.*/;
	}
}
