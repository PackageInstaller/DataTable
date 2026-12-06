using UnityEngine;

public class BattleSceneCanvasController : MonoBehaviour
{
	private Canvas GICPCKJGGMF;

	private void Start()
	{
		MNPJOAGLPFL();
	}

	private void Awake()
	{
		GICPCKJGGMF = gameObject.GetComponent<Canvas>();
	}

	public void MNPJOAGLPFL()
	{
		GameObject gameObject = GameObject.Find("UIMainCamera");
		if (gameObject != null)
		{
			GICPCKJGGMF.worldCamera = gameObject.GetComponent<Camera>();
			GICPCKJGGMF.renderMode = RenderMode.ScreenSpaceCamera;
			gameObject.transform.position = new Vector3(0f, 200f, 0f);
		}
		else
		{
			GICPCKJGGMF.renderMode = RenderMode.ScreenSpaceOverlay;
		}
		gameObject = GameObject.Find("3DUICamera");
		if (gameObject != null)
		{
			gameObject.SetActive(value: false);
		}
	}

	public BattleSceneCanvasController()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}
}
