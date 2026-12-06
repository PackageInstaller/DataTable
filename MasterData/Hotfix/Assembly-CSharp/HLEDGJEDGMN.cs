using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class HLEDGJEDGMN
{
	private ENFOKJHHGFG LFGABHCDJDD;

	private Transform MFGEOPOHPHA;

	private RectTransform EDOGGLLBNCF;

	private Vector2 MKEMAJFGGCH = new Vector2(100f, 100f);

	public int BMKMDADLLKC;

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private GFButton BHMBNPHKLKN;

	private RectTransform JKOHDPMFACP;

	private Image BKIONMAOIGH;

	private Image GCLAMIDCKEG;

	private RectTransform DLABECIBKKA;

	private RectTransform ADMAIOOGIOD;

	private RectTransform BGMNKNKJPGP;

	private RectTransform CJFGBEHPGAK;

	public void Update()
	{
		Vector3 vector = EDOGGLLBNCF.InverseTransformPoint(MFGEOPOHPHA.transform.position);
		Vector2 vector2 = new Vector2(EDOGGLLBNCF.rect.width * 0.5f, EDOGGLLBNCF.rect.height * 0.5f);
		if (Mathf.Abs(vector.x) > vector2.x || Mathf.Abs(vector.y) > vector2.y)
		{
			vector2 -= MKEMAJFGGCH;
			Vector2 vector3 = new Vector2(Mathf.Clamp(vector.x, 0f - vector2.x, vector2.x), Mathf.Clamp(vector.y, 0f - vector2.y, vector2.y));
			float num = Mathf.Min(vector2.x / Mathf.Abs(vector.x), vector2.y / Mathf.Abs(vector.y));
			vector3 = vector * num;
			Vector3 vector4 = EDOGGLLBNCF.TransformPoint(vector3);
			IIOABMACGMK.transform.position = vector4;
			if (CJFGBEHPGAK.gameObject.activeSelf)
			{
				CJFGBEHPGAK.up = (vector4 - MFGEOPOHPHA.transform.position).normalized;
				CJFGBEHPGAK.eulerAngles = Vector3.forward * CJFGBEHPGAK.eulerAngles.z;
			}
			AGHHMENBCAK(IDJOLHPECMD: true);
		}
		else
		{
			AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	public void OACAMGBIFNI(ENFOKJHHGFG LFGABHCDJDD, Transform JCJFICJKCOO, RectTransform EDOGGLLBNCF)
	{
		BMKMDADLLKC = 0;
		DLABECIBKKA.KJKHOEOBEPE(JLDANEKNAAH: false);
		ADMAIOOGIOD.KJKHOEOBEPE(JLDANEKNAAH: false);
		BGMNKNKJPGP.KJKHOEOBEPE(JLDANEKNAAH: true);
		BKIONMAOIGH.sprite = APCFNMEIDEM.DJGMDMENJDO("Img_LobbyMap_Mark_Type_Event");
		this.LFGABHCDJDD = LFGABHCDJDD;
		MFGEOPOHPHA = JCJFICJKCOO;
		this.EDOGGLLBNCF = EDOGGLLBNCF;
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	public HLEDGJEDGMN(Transform IIHMKDNGOAA)
	{
		CABFAEFNFJI(IIHMKDNGOAA);
		ButtonEventTriggerListener.GMBACJEEACH(BHMBNPHKLKN).onClick = CJCNLDHHCFA;
	}

	public void MHEEICBDOEE()
	{
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		BHMBNPHKLKN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Self");
		JKOHDPMFACP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Arrow");
		BKIONMAOIGH = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Arrow");
		GCLAMIDCKEG = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_Icon");
		DLABECIBKKA = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_Icon");
		ADMAIOOGIOD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_PointIcon");
		BGMNKNKJPGP = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_NewIcon");
		CJFGBEHPGAK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpArrow");
	}

	private void CJCNLDHHCFA(GameObject PJIBLJBPEAO)
	{
		if (MFGEOPOHPHA != null)
		{
			LFGABHCDJDD.ADLAJLJCGCF(MFGEOPOHPHA);
		}
	}

	public void FNHOIPPPNIL(ENFOKJHHGFG LFGABHCDJDD, Transform JCJFICJKCOO, RectTransform EDOGGLLBNCF)
	{
		BMKMDADLLKC = 1;
		DLABECIBKKA.KJKHOEOBEPE(JLDANEKNAAH: false);
		ADMAIOOGIOD.KJKHOEOBEPE(JLDANEKNAAH: true);
		BGMNKNKJPGP.KJKHOEOBEPE(JLDANEKNAAH: false);
		BKIONMAOIGH.sprite = APCFNMEIDEM.DJGMDMENJDO("Img_LobbyMap_Mark_Type_Point");
		this.LFGABHCDJDD = LFGABHCDJDD;
		MFGEOPOHPHA = JCJFICJKCOO;
		this.EDOGGLLBNCF = EDOGGLLBNCF;
	}

	public void OOPBFHBFKGP(ENFOKJHHGFG LFGABHCDJDD, IPPECBNHDCD ONEGLCDHFAP, RectTransform EDOGGLLBNCF, bool NADKBGPEAKL)
	{
		BMKMDADLLKC = (NADKBGPEAKL ? 3 : 2);
		DLABECIBKKA.KJKHOEOBEPE(JLDANEKNAAH: true);
		ADMAIOOGIOD.KJKHOEOBEPE(JLDANEKNAAH: false);
		BGMNKNKJPGP.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (NADKBGPEAKL)
		{
			BKIONMAOIGH.sprite = APCFNMEIDEM.DJGMDMENJDO("Img_LobbyMap_Mark_Type_Party");
		}
		else
		{
			BKIONMAOIGH.sprite = APCFNMEIDEM.DJGMDMENJDO("Img_LobbyMap_Mark_Type_Event");
		}
		GCLAMIDCKEG.sprite = ENFOKJHHGFG.IKAHLLCBEIK(ONEGLCDHFAP.FJLCJIEGCKC);
		this.LFGABHCDJDD = LFGABHCDJDD;
		MFGEOPOHPHA = ONEGLCDHFAP.IIOABMACGMK.transform;
		this.EDOGGLLBNCF = EDOGGLLBNCF;
	}

	public void AGDCHPFNJDO(ENFOKJHHGFG LFGABHCDJDD, Transform JCJFICJKCOO, RectTransform EDOGGLLBNCF)
	{
		BMKMDADLLKC = 4;
		DLABECIBKKA.KJKHOEOBEPE(JLDANEKNAAH: true);
		ADMAIOOGIOD.KJKHOEOBEPE(JLDANEKNAAH: false);
		BGMNKNKJPGP.KJKHOEOBEPE(JLDANEKNAAH: false);
		BKIONMAOIGH.sprite = APCFNMEIDEM.DJGMDMENJDO("Img_LobbyMap_Mark_Type_Player");
		GCLAMIDCKEG.sprite = APCFNMEIDEM.PLFANNNABBO("Icon_Lobby_Player");
		this.LFGABHCDJDD = LFGABHCDJDD;
		MFGEOPOHPHA = JCJFICJKCOO;
		this.EDOGGLLBNCF = EDOGGLLBNCF;
	}
}
