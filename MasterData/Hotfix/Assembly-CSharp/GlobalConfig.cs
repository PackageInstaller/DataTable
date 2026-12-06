using UnityEngine;

public class GlobalConfig : MonoBehaviour
{
	public static GlobalConfig Instance;

	public bool enabledInEditorMode;

	public int screenEdgeSize = 20;

	public AnimationCurve translationStartCurve;

	public AnimationCurve translationEndCurve;

	public float translationMaxSpeed = 10f;

	public float translationEasingStartDuration = 0.5f;

	public float translationEasingEndDuration = 0.5f;

	public bool translationHotKeyEnabled = true;

	public KeyCode forwardKeyCode = KeyCode.W;

	public KeyCode backKeyCode = KeyCode.S;

	public KeyCode leftKeyCode = KeyCode.A;

	public KeyCode rightKeyCode = KeyCode.D;

	public GlobalConfig()
	{
		Instance = this;
	}

	private void OnEnable()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid field token*/;
	}
}
