using UnityEngine;

public class Animation_Event : MonoBehaviour
{
	public Animator anim;

	private int IEFCLFFEAFH;

	private void Awake()
	{
		anim = GetComponent<Animator>();
		IEFCLFFEAFH = anim.GetLayerIndex("Blue");
	}

	public Animation_Event()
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

	public void NDEBJLEGBBB()
	{
		anim.SetLayerWeight(IEFCLFFEAFH, 0f);
	}

	public void OHNHKHPEPGO()
	{
		anim.SetLayerWeight(IEFCLFFEAFH, 1f);
	}
}
