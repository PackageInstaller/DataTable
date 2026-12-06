using UnityEngine;
using XLua.LuaUiBind;

public class JNOJKLHMDCC
{
	private static readonly int MCHCBNJDIDL = Animator.StringToHash("FadeIn");

	private static readonly int LECKKOBJBPK = Animator.StringToHash("FadeOut");

	private static float ECLIIIIKLLD = -0.05f;

	private static float PLAOCGFHAEB = 1.05f;

	private static float BJAOICNFLME = -0.05f;

	private static float FCLKFGHONHJ = 1.05f;

	private float LAEGKBFMFMM = 0.3f;

	private float GJIHMDEHEHK = 0.8f;

	private float KFMLACJFDOH = 0.3f;

	private float MJKLNGPHJJK = 0.7f;

	private bool PLPOHJPFCAG;

	private Canvas JDJADBLNEDH;

	private Rect ODHEBIHJFJG;

	private RectTransform POJPFGOOGIB;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private RectTransform CJFGBEHPGAK;

	private Animator OJIDOHBGJMC;

	private static Camera CHDILGJOOFN
	{
		get
		{
			//IL_0002: Invalid comparison between Unknown and I8
			if ((long)/*Error near IL_0004: Stack underflow*/ >= 3L)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ > /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000b: Stack underflow*/ >= /*Error near IL_000b: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public void MHEEICBDOEE()
	{
		Object.Destroy(IIOABMACGMK.gameObject);
	}

	public JNOJKLHMDCC(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		if (PLPOHJPFCAG != IDJOLHPECMD)
		{
			PLPOHJPFCAG = IDJOLHPECMD;
			if (PLPOHJPFCAG)
			{
				IIOABMACGMK.gameObject.JMHGAPHAOEO(ECACABAAFDJ: true);
				OJIDOHBGJMC.ResetTrigger(LECKKOBJBPK);
				OJIDOHBGJMC.SetTrigger(MCHCBNJDIDL);
			}
			else
			{
				OJIDOHBGJMC.ResetTrigger(MCHCBNJDIDL);
				OJIDOHBGJMC.SetTrigger(LECKKOBJBPK);
			}
		}
	}

	public void OFNKIHNFOCO(Vector3 MPFMIBDLCEG)
	{
		Vector3 vector = CHDILGJOOFN.WorldToScreenPoint(MPFMIBDLCEG);
		float num = vector.x / (float)Screen.width;
		float num2 = vector.y / (float)Screen.height;
		bool iDJOLHPECMD = num < BJAOICNFLME || num > FCLKFGHONHJ || num2 < ECLIIIIKLLD || num2 > PLAOCGFHAEB;
		AGHHMENBCAK(iDJOLHPECMD);
		if (PLPOHJPFCAG)
		{
			if (num < BJAOICNFLME)
			{
				vector.x = KFMLACJFDOH * (float)Screen.width;
				PIJLCMOFLKE(Vector2.left);
			}
			else if (num > FCLKFGHONHJ)
			{
				vector.x = MJKLNGPHJJK * (float)Screen.width;
				PIJLCMOFLKE(Vector2.right);
			}
			if (num2 < ECLIIIIKLLD)
			{
				vector.y = LAEGKBFMFMM * (float)Screen.height;
				PIJLCMOFLKE(Vector2.down);
			}
			else if (num2 > PLAOCGFHAEB)
			{
				vector.y = GJIHMDEHEHK * (float)Screen.height;
				PIJLCMOFLKE(Vector2.up);
			}
			RectTransformUtility.ScreenPointToLocalPointInRectangle(JDJADBLNEDH.transform as RectTransform, vector, JDJADBLNEDH.worldCamera, out var localPoint);
			POJPFGOOGIB.anchoredPosition = localPoint;
		}
	}

	private void PIJLCMOFLKE(Vector2 ACCPPFCJFKG)
	{
		float z = Vector2.SignedAngle(Vector2.right, ACCPPFCJFKG);
		CJFGBEHPGAK.localRotation = Quaternion.Euler(0f, 0f, z);
	}

	public void LPGHBBNLIFA(Canvas EHBHDNHOFCD, Rect OMFGIGNKLFL)
	{
		POJPFGOOGIB = IIOABMACGMK.GetComponent<RectTransform>();
		JDJADBLNEDH = EHBHDNHOFCD;
		ODHEBIHJFJG = OMFGIGNKLFL;
		PLPOHJPFCAG = false;
		IIOABMACGMK.gameObject.JMHGAPHAOEO(PLPOHJPFCAG);
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		CJFGBEHPGAK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpArrow");
		OJIDOHBGJMC = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_DirectionItem");
	}
}
