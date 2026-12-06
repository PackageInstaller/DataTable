using CommonFrameWork;
using GF2.Message;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class TransitionPoint : MonoBehaviour
{
	[Header("Transition Info")]
	public string sceneName;

	public int currentLevelIndex;

	private void OnTriggerEnter2D(Collider2D FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO.CompareTag("Player"))
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(GMFEMMMMMKG.hocoldFinishLevel, true, null);
		}
	}

	public TransitionPoint()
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
