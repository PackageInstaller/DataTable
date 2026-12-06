using System;
using CommonFrameWork;
using DG.Tweening;
using UnityEngine;

public class WeaponTouchController : MonoBehaviour
{
	[JDIMOFDFJIA]
	private Transform FOHPCLBKGJM;

	public Vector2 rotateSpeed = new Vector2(-0.2f, 0.1f);

	public float tweenRotateCancelDuration = 1.2f;

	private float DOPDDCGLEJD = 0.1f;

	private bool LJKFEBLOGLI;

	private Quaternion NOPAJIMLBBH;

	private Tweener MKLOAIKDPPN;

	public Action weaponToucherEventBeginCallback;

	public Action weaponToucherEventEndCallback;

	private OCJDOCKBMAA JHLCJMNMBDM;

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
		if ((int)(*(uint*)(nint)/*Error near IL_0018: Stack underflow*/) <= 4)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0020: Stack underflow*/ > /*Error near IL_0020: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0025: Stack underflow*/ < /*Error near IL_0025: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0027: Stack underflow*/ < /*Error near IL_0027: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (6 <= unchecked((nint)null))
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_002d: Not a type handle*/;
	}

	public void IFIMHCALEOC()
	{
		Singleton<KCKFAOPPOGK>.Instance.FDMKNGNFHJC -= NNLHDFNIOBC;
		Singleton<KCKFAOPPOGK>.Instance.IJCBFELFGGC -= ALGHBLCHACN;
		Singleton<KCKFAOPPOGK>.Instance.NHFANPHGCOD -= MPKFMMPFGBK;
		Singleton<KCKFAOPPOGK>.Instance.BOJPFIKEOBN -= BFEFCBICKAE;
		LJKFEBLOGLI = false;
	}

	public void BLJIEINFJHK()
	{
		DOPDDCGLEJD = rotateSpeed.y;
		rotateSpeed.y = 0f;
	}

	public void IBGPPGMAJCK(OCJDOCKBMAA NJLELAOLJLP)
	{
		if (NJLELAOLJLP != null)
		{
			JHLCJMNMBDM = NJLELAOLJLP;
			JHLCJMNMBDM.FDMKNGNFHJC += NNLHDFNIOBC;
			JHLCJMNMBDM.IJCBFELFGGC += ALGHBLCHACN;
			JHLCJMNMBDM.NHFANPHGCOD += MPKFMMPFGBK;
			JHLCJMNMBDM.JHPBPHNNDNB();
		}
		else if (JHLCJMNMBDM != null)
		{
			JHLCJMNMBDM.ILLIIPANEOH();
			JHLCJMNMBDM.FKBEHNIDJED();
			JHLCJMNMBDM = null;
		}
	}

	private void LDDBBKJFOHK(Quaternion GOKLEPHMCJB)
	{
		FOHPCLBKGJM.localRotation = GOKLEPHMCJB;
	}

	private void FCLCCAONHEB(Quaternion GOKLEPHMCJB, float MKLGCENPBKL)
	{
		MKLOAIKDPPN = FOHPCLBKGJM.DOLocalRotateQuaternion(GOKLEPHMCJB, MKLGCENPBKL);
	}

	private void JNIIADJLMGB(Vector2 CMHNBBFFCJL)
	{
		Vector2 vector = CMHNBBFFCJL;
		Quaternion quaternion = Quaternion.Euler(vector.y * rotateSpeed.y, vector.x * rotateSpeed.x, 0f);
		LDDBBKJFOHK(quaternion * FOHPCLBKGJM.localRotation);
	}

	public static WeaponTouchController GMBACJEEACH(GameObject PJIBLJBPEAO)
	{
		WeaponTouchController weaponTouchController = PJIBLJBPEAO.GetComponent<WeaponTouchController>();
		if (weaponTouchController == null)
		{
			weaponTouchController = PJIBLJBPEAO.AddComponent<WeaponTouchController>();
		}
		return weaponTouchController;
	}

	private void ALGHBLCHACN(Vector2 LBHAONMAHKF)
	{
		if (MKLOAIKDPPN != null)
		{
			MKLOAIKDPPN.Kill();
		}
		weaponToucherEventBeginCallback?.Invoke();
	}

	private void OnDestroy()
	{
		IFIMHCALEOC();
	}

	public void CGEHPEKLBEI()
	{
		rotateSpeed.y = DOPDDCGLEJD;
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

	private void NNLHDFNIOBC(Vector2 IGMLPMEPABC, Vector2 CMHNBBFFCJL)
	{
		if (FOHPCLBKGJM != null)
		{
			JNIIADJLMGB(CMHNBBFFCJL);
		}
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
		if ((int)(*(uint*)(nint)/*Error near IL_0018: Stack underflow*/) <= 4)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0020: Stack underflow*/ > /*Error near IL_0020: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0025: Stack underflow*/ < /*Error near IL_0025: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0027: Stack underflow*/ < /*Error near IL_0027: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (6 <= unchecked((nint)null))
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_002d: Not a type handle*/;
	}

	public void CKMKPIIDJEI(Transform FOHPCLBKGJM)
	{
		this.FOHPCLBKGJM = FOHPCLBKGJM;
		NOPAJIMLBBH = Quaternion.identity;
		FOHPCLBKGJM.localRotation = NOPAJIMLBBH;
	}
}
