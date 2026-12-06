using System;
using CommonFrameWork;
using DG.Tweening;
using UnityEngine;

public class RobotTouchController : MonoBehaviour
{
	[JDIMOFDFJIA]
	private Transform MFDLGGJMCJI;

	public Vector2 rotateSpeed = new Vector2(-0.2f, 0.1f);

	public float tweenRotateCancelDuration = 1.2f;

	private bool LJKFEBLOGLI;

	private Quaternion NOPAJIMLBBH;

	private Tweener MKLOAIKDPPN;

	public Action robotToucherEventBeginCallback;

	public Action robotToucherEventEndCallback;

	public void IFIMHCALEOC()
	{
		Singleton<KCKFAOPPOGK>.Instance.FDMKNGNFHJC -= NNLHDFNIOBC;
		Singleton<KCKFAOPPOGK>.Instance.IJCBFELFGGC -= ALGHBLCHACN;
		Singleton<KCKFAOPPOGK>.Instance.NHFANPHGCOD -= MPKFMMPFGBK;
		Singleton<KCKFAOPPOGK>.Instance.BOJPFIKEOBN -= BFEFCBICKAE;
		LJKFEBLOGLI = false;
	}

	private void NNLHDFNIOBC(Vector2 IGMLPMEPABC, Vector2 CMHNBBFFCJL)
	{
		if (MFDLGGJMCJI != null)
		{
			JNIIADJLMGB(CMHNBBFFCJL);
		}
	}

	private void NBCKMFKCEGD(Quaternion GOKLEPHMCJB, float MKLGCENPBKL)
	{
		MKLOAIKDPPN = MFDLGGJMCJI.DOLocalRotateQuaternion(GOKLEPHMCJB, MKLGCENPBKL);
	}

	public void LJCEGMNMCOC()
	{
		if (!LJKFEBLOGLI)
		{
			Singleton<KCKFAOPPOGK>.Instance.FDMKNGNFHJC += NNLHDFNIOBC;
			Singleton<KCKFAOPPOGK>.Instance.IJCBFELFGGC += ALGHBLCHACN;
			Singleton<KCKFAOPPOGK>.Instance.NHFANPHGCOD += MPKFMMPFGBK;
			Singleton<KCKFAOPPOGK>.Instance.BOJPFIKEOBN += BFEFCBICKAE;
			LJKFEBLOGLI = true;
		}
	}

	public void HLDGDJAFJOH(Transform MFDLGGJMCJI)
	{
		this.MFDLGGJMCJI = MFDLGGJMCJI;
		NOPAJIMLBBH = MFDLGGJMCJI.localRotation;
	}

	private void CJOMGKFIEEI(Quaternion GOKLEPHMCJB)
	{
		MFDLGGJMCJI.localRotation = GOKLEPHMCJB;
	}

	public static RobotTouchController GMBACJEEACH(GameObject PJIBLJBPEAO)
	{
		RobotTouchController robotTouchController = PJIBLJBPEAO.GetComponent<RobotTouchController>();
		if (robotTouchController == null)
		{
			robotTouchController = PJIBLJBPEAO.AddComponent<RobotTouchController>();
		}
		return robotTouchController;
	}

	private unsafe void BFEFCBICKAE()
	{
		//IL_0009: Invalid comparison between Unknown and I8
		if ((int)/*Error near IL_0002: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_000b: Stack underflow*/ > 7L)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0010: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0015: Stack underflow*/ == /*Error near IL_0015: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0017: Stack underflow*/ > /*Error near IL_0017: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((object[])/*Error near IL_0019: Stack underflow*/)[*(uint*)(nint)/*Error near IL_0018: Stack underflow*/];
		/*Error near IL_0019: Unknown opcode: 0xC1*/;
	}

	private void JNIIADJLMGB(Vector2 CMHNBBFFCJL)
	{
		Vector2 vector = CMHNBBFFCJL;
		Quaternion quaternion = Quaternion.Euler(vector.y * rotateSpeed.y, vector.x * rotateSpeed.x, 0f);
		CJOMGKFIEEI(quaternion * MFDLGGJMCJI.localRotation);
	}

	private unsafe void MPKFMMPFGBK(Vector2 LBHAONMAHKF)
	{
		//IL_0009: Invalid comparison between Unknown and I8
		if ((int)/*Error near IL_0002: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ <= /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_000b: Stack underflow*/ > 7L)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0010: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0015: Stack underflow*/ == /*Error near IL_0015: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0017: Stack underflow*/ > /*Error near IL_0017: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = ((object[])/*Error near IL_0019: Stack underflow*/)[*(uint*)(nint)/*Error near IL_0018: Stack underflow*/];
		/*Error near IL_0019: Unknown opcode: 0xC1*/;
	}

	private void ALGHBLCHACN(Vector2 LBHAONMAHKF)
	{
		if (MKLOAIKDPPN != null)
		{
			MKLOAIKDPPN.Kill();
		}
		robotToucherEventBeginCallback?.Invoke();
	}

	private void OnDestroy()
	{
		IFIMHCALEOC();
	}
}
