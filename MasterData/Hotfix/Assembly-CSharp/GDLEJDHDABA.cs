using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class GDLEJDHDABA : global::IEHFMHJIOKH<FBGCLIOMHED>
{
	private Text DCLHIBHKHKB;

	private Text ALECGJNLLNK;

	private GFButton LKOCLLANNLM;

	private ScrollListChild IKLOPAMNBPF;

	private Image GEIMLLHGDCC;

	private Image JBOALMDMKFM;

	private uint HIHOPLBLHGM;

	private void BGCBJPOBDEJ(Transform AFPGKIHLHCP)
	{
		FBGCLIOMHED jPCDKDEOKMG = JPCDKDEOKMG;
		LuaBindingNew componentInChildren = AFPGKIHLHCP.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		Text text = componentInChildren.GMBACJEEACH<Text>("mText_Num");
		Transform transform = componentInChildren.GMBACJEEACH<Transform>("mTrans_None");
		uint num = jPCDKDEOKMG.FFILLFGDAOE;
		bool flag = num != 0;
		if (flag)
		{
			text.text = num.ToString();
		}
		text.gameObject.SetActive(flag);
		transform.gameObject.SetActive(!flag);
	}

	public GDLEJDHDABA(RectTransform IIHMKDNGOAA)
		: base(IIHMKDNGOAA)
	{
		LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		DCLHIBHKHKB = componentInChildren.GMBACJEEACH<Text>("mText_Name");
		ALECGJNLLNK = componentInChildren.GMBACJEEACH<Text>("mText_Num");
		LKOCLLANNLM = componentInChildren.GMBACJEEACH<GFButton>("mBtn_RogueSettlementChrItem");
		IKLOPAMNBPF = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpStage");
		GEIMLLHGDCC = componentInChildren.GMBACJEEACH<Image>("mImage_Char");
		JBOALMDMKFM = componentInChildren.GMBACJEEACH<Image>("mImage_Line");
		MHCKECCEIAH.DCCGIKDBLPO(LKOCLLANNLM).onClick = PHKMMPGAKNC;
	}

	private void PHKMMPGAKNC(GameObject PJIBLJBPEAO)
	{
		Singleton<BAOMMGKLFOI>.Instance.HIIIEHMKNEK(HIHOPLBLHGM, JPCDKDEOKMG.OKKOOLHAJIJ);
	}

	public override void OOBMAFNFHCM()
	{
		FBGCLIOMHED jPCDKDEOKMG = JPCDKDEOKMG;
		uint num = jPCDKDEOKMG.OMPKIALFHKL;
		uint num2 = jPCDKDEOKMG.FFILLFGDAOE;
		if (!IHNMOEOLPGL.NBALAEIFIEO().GDFMBHJDOPB(num, num2, out HIHOPLBLHGM))
		{
			ICGIBJMKKJL.HCACLDKOOCC("not find preset, gunId:{0}, grade:{1}", num, num2);
			return;
		}
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(num);
		if (jPCDKDEOKMG.OKKOOLHAJIJ != 0)
		{
			OOEDOMCFFAM dataById2 = LKPKEOCIFAI.CJPJOENAHLN.GetDataById(jPCDKDEOKMG.OKKOOLHAJIJ);
			GEIMLLHGDCC.DMDCAAIMKDO(APCFNMEIDEM.MGDHICNJGFG("Avatar", dataById2.CLPIBAHMDDP));
		}
		else
		{
			GEIMLLHGDCC.DMDCAAIMKDO(APCFNMEIDEM.MGDHICNJGFG("Avatar", dataById.CLPIBAHMDDP));
		}
		DCLHIBHKHKB.text = dataById.LOFOELMBDBM.EFBNCCHMFCE;
		ALECGJNLLNK.text = Singleton<JPNCPBHPNLA>.Instance.GLOAPAPKPAK((int)HIHOPLBLHGM).ToString();
		RectTransform aFPGKIHLHCP = IKLOPAMNBPF.AGKMMNILDEP();
		JBOALMDMKFM.color = HOMJKCMHFCE.BNKHNBLJLLJ(dataById.LLHOLOLDGHL);
		BGCBJPOBDEJ(aFPGKIHLHCP);
		Animator component = LKOCLLANNLM.GetComponent<Animator>();
		if (component != null)
		{
			component.SetBool("Leave", jPCDKDEOKMG.PDEJHGJAKKO);
		}
	}

	protected override void IBFLLHDMMKE()
	{
		Object.Destroy(OCJJGAOBAFC.gameObject);
	}
}
