using System.Runtime.CompilerServices;
using CommonFrameWork;
using Hocold;
using TarodevController;
using UnityEngine;

public class Env_Cake : HocoldSceneObjBase
{
	public bool isOn;

	private HocoldPlayerController FOKCCMBPPMC;

	public E_cake e_Cake;

	private Animator JODIKCJCEIP;

	private bool JLDANEKNAAH;

	private Vector3 OKHEJJMLHFA;

	public int IMJMMNPMIEH => e_Cake.index;

	protected override void HEDCNIKFCDC()
	{
		base.HEDCNIKFCDC();
		FOKCCMBPPMC = MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.player;
		JODIKCJCEIP = GetComponent<Animator>();
		JLDANEKNAAH = true;
		if (Singleton<JIMGANIOJPP>.Instance.NGMPPHJNGEC(IMJMMNPMIEH))
		{
			gameObject.SetActive(value: false);
			JLDANEKNAAH = false;
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (JLDANEKNAAH)
		{
			FEEJPOONKEC();
		}
	}

	private void DCGOPPEMOEJ()
	{
		Singleton<JIMGANIOJPP>.Instance.JPGFLFFGBDP(IMJMMNPMIEH);
		Singleton<BIBCPMMNDLB>.Instance.AMKNLFKIFDO("collect");
		FOKCCMBPPMC = null;
		Object.Destroy(gameObject);
	}

	protected override void MOGPIFJAKJG()
	{
		base.MOGPIFJAKJG();
		if (JLDANEKNAAH)
		{
			isOn = true;
		}
	}

	public override void HCMCIOCOFJI()
	{
		base.HCMCIOCOFJI();
		transform.position = OKHEJJMLHFA;
		isOn = false;
		CancelInvoke();
	}

	public unsafe Env_Cake()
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

	protected override void LPGHBBNLIFA()
	{
		base.LPGHBBNLIFA();
		OKHEJJMLHFA = transform.position;
	}

	private void FEEJPOONKEC()
	{
		if (isOn)
		{
			if ((!FOKCCMBPPMC.isDead && FOKCCMBPPMC._colDown && !MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.isReverse) || (FOKCCMBPPMC._colUp && MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.isReverse))
			{
				Invoke("DCGOPPEMOEJ", 0.8f);
				JODIKCJCEIP.SetTrigger("Die");
				isOn = false;
			}
			else
			{
				transform.position = Vector2.MoveTowards(transform.position, FOKCCMBPPMC.transform.position, 10f * Time.deltaTime);
			}
		}
	}
}
