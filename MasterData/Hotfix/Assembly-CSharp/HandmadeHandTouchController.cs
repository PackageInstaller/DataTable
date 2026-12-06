using System;
using CommonFrameWork;
using DG.Tweening;
using UnityEngine;

public class HandmadeHandTouchController : MonoBehaviour
{
	[JDIMOFDFJIA]
	private Transform FOHPCLBKGJM;

	public Vector2 rotateSpeed = new Vector2(-0.2f, 0.1f);

	public float tweenRotateCancelDuration = 1.2f;

	private float DOPDDCGLEJD = 0.1f;

	private bool LJKFEBLOGLI;

	private Quaternion NOPAJIMLBBH;

	private Tweener MKLOAIKDPPN;

	private Action KJNEBBEAGCM;

	private Action ACFAOPNEGCO;

	public void CGEHPEKLBEI()
	{
		rotateSpeed.y = DOPDDCGLEJD;
	}

	private void LDDBBKJFOHK(Quaternion GOKLEPHMCJB)
	{
		FOHPCLBKGJM.localRotation = GOKLEPHMCJB;
	}

	private void JNIIADJLMGB(Vector2 CMHNBBFFCJL)
	{
		Vector2 vector = CMHNBBFFCJL;
		Quaternion quaternion = Quaternion.Euler(vector.y * rotateSpeed.y, vector.x * rotateSpeed.x, 0f);
		LDDBBKJFOHK(quaternion * FOHPCLBKGJM.localRotation);
	}

	private void LIHEPEOLCDH(Action EKKHGACDHMG)
	{
		KJNEBBEAGCM = EKKHGACDHMG;
	}

	private void FCLCCAONHEB(Quaternion GOKLEPHMCJB, float MKLGCENPBKL)
	{
		MKLOAIKDPPN = FOHPCLBKGJM.DOLocalRotateQuaternion(GOKLEPHMCJB, MKLGCENPBKL);
	}

	public void LJCEGMNMCOC(Action KJNEBBEAGCM, Action ACFAOPNEGCO)
	{
		if (!LJKFEBLOGLI)
		{
			Singleton<KCKFAOPPOGK>.Instance.FDMKNGNFHJC += NNLHDFNIOBC;
			Singleton<KCKFAOPPOGK>.Instance.IJCBFELFGGC += ALGHBLCHACN;
			Singleton<KCKFAOPPOGK>.Instance.NHFANPHGCOD += MPKFMMPFGBK;
			Singleton<KCKFAOPPOGK>.Instance.BOJPFIKEOBN += BFEFCBICKAE;
			LJKFEBLOGLI = true;
			LIHEPEOLCDH(KJNEBBEAGCM);
			ENOHOOMPAOA(ACFAOPNEGCO);
		}
	}

	public void BLJIEINFJHK()
	{
		DOPDDCGLEJD = rotateSpeed.y;
		rotateSpeed.y = 0f;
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
		_ = *(uint*)(nint)/*Error near IL_0018: Stack underflow*/;
		/*Error near IL_0018: Unknown opcode: 0xCA*/;
	}

	private void ALGHBLCHACN(Vector2 LBHAONMAHKF)
	{
		if (MKLOAIKDPPN != null)
		{
			MKLOAIKDPPN.Kill();
		}
		KJNEBBEAGCM?.Invoke();
	}

	private void DHMKLAHFEDD()
	{
		ACFAOPNEGCO = null;
	}

	public static HandmadeHandTouchController GMBACJEEACH(GameObject PJIBLJBPEAO)
	{
		HandmadeHandTouchController handmadeHandTouchController = PJIBLJBPEAO.GetComponent<HandmadeHandTouchController>();
		if (handmadeHandTouchController == null)
		{
			handmadeHandTouchController = PJIBLJBPEAO.AddComponent<HandmadeHandTouchController>();
		}
		return handmadeHandTouchController;
	}

	private void ENOHOOMPAOA(Action EKKHGACDHMG)
	{
		ACFAOPNEGCO = EKKHGACDHMG;
	}

	private void OnDestroy()
	{
		IFIMHCALEOC();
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
		_ = *(uint*)(nint)/*Error near IL_0018: Stack underflow*/;
		/*Error near IL_0018: Unknown opcode: 0xCA*/;
	}

	private void DLJCFKCDACF()
	{
		KJNEBBEAGCM = null;
	}

	public void HKCCGJCMOGA(Transform FOHPCLBKGJM)
	{
		this.FOHPCLBKGJM = FOHPCLBKGJM;
		NOPAJIMLBBH = Quaternion.identity;
		FOHPCLBKGJM.localRotation = NOPAJIMLBBH;
	}

	private void NNLHDFNIOBC(Vector2 IGMLPMEPABC, Vector2 CMHNBBFFCJL)
	{
		if (FOHPCLBKGJM != null)
		{
			JNIIADJLMGB(CMHNBBFFCJL);
		}
	}

	public void IFIMHCALEOC()
	{
		Singleton<KCKFAOPPOGK>.Instance.FDMKNGNFHJC -= NNLHDFNIOBC;
		Singleton<KCKFAOPPOGK>.Instance.IJCBFELFGGC -= ALGHBLCHACN;
		Singleton<KCKFAOPPOGK>.Instance.NHFANPHGCOD -= MPKFMMPFGBK;
		Singleton<KCKFAOPPOGK>.Instance.BOJPFIKEOBN -= BFEFCBICKAE;
		LJKFEBLOGLI = false;
		DLJCFKCDACF();
		DHMKLAHFEDD();
	}
}
