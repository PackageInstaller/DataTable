using System.Runtime.CompilerServices;
using CommonFrameWork;
using Hocold;
using UnityEngine;

public class Env_4 : HocoldSceneObjBase
{
	public Rigidbody2D rig;

	private bool APIGPEMABDD;

	private void FAKKDEIPMGI()
	{
		rig.gravityScale = ((!MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.isReverse) ? Mathf.Abs(rig.gravityScale) : (Mathf.Abs(rig.gravityScale) * -1f));
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (APIGPEMABDD)
		{
			FAKKDEIPMGI();
		}
	}

	protected override void MOGPIFJAKJG()
	{
		base.MOGPIFJAKJG();
		MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.player.ICNEAHCIBDP();
	}

	protected override void LPGHBBNLIFA()
	{
		base.LPGHBBNLIFA();
		Invoke("GPIJEPMACPH", 0.5f);
		rig = GetComponent<Rigidbody2D>();
	}

	public unsafe Env_4()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		Unsafe.Write((void*)(nint)/*Error near IL_0003: Stack underflow*/, /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0003: ldloc 1 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void OnCollisionEnter2D(Collision2D BMALJDGNHOM)
	{
		if (BMALJDGNHOM.gameObject.tag == "Player")
		{
			MOGPIFJAKJG();
		}
	}

	private void GPIJEPMACPH()
	{
		APIGPEMABDD = true;
	}
}
