using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EMFOCINJBFK : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	public uint OEILEEOHFNO = 109u;

	private LuaBindingNew EBPOFLJGDIC;

	private Button NLHEFBAELJH;

	private GFButton FCMNOBCFLKI;

	private RectTransform EBGDOPCBJEK;

	private Text IPKKMCNEFKN;

	private Text EGIKCFCIMBD;

	private RectTransform NKIPNGIMNAI;

	private RectTransform ENBLCMDFKPD;

	private RectTransform HCLKAEMHKOC;

	private ScrollRect HMDEBOJDEPN;

	protected override void HEIOIBOCHLK()
	{
		base.HEIOIBOCHLK();
		GJMBAKBNCOK();
	}

	protected virtual void GJMBAKBNCOK()
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	protected override void CADMIGPKNIM()
	{
		base.CADMIGPKNIM();
		GJMBAKBNCOK();
	}

	private void CABFAEFNFJI()
	{
		EBPOFLJGDIC = MLLNNPOCEDM.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		NLHEFBAELJH = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_BtnBack");
		FCMNOBCFLKI = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Check");
		EBGDOPCBJEK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_OnCheck");
		IPKKMCNEFKN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TimeOpen");
		EGIKCFCIMBD = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_TimeClose");
		NKIPNGIMNAI = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPointL");
		ENBLCMDFKPD = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_RedPointR");
		HCLKAEMHKOC = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpHint");
		HMDEBOJDEPN = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpContentList");
	}

	protected override void IMMBAAMFMKB(bool CEHPAIFMFEJ)
	{
		base.IMMBAAMFMKB(CEHPAIFMFEJ);
		GJMBAKBNCOK();
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		CABFAEFNFJI();
		MHCKECCEIAH.DCCGIKDBLPO(NLHEFBAELJH).onClick = (GameObject PJIBLJBPEAO) =>
		{
			Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
		};
		MHCKECCEIAH.DCCGIKDBLPO(FCMNOBCFLKI).onClick = (GameObject PJIBLJBPEAO) =>
		{
			EBGDOPCBJEK.gameObject.SetActive(!EBGDOPCBJEK.gameObject.activeSelf);
			PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "DailyAnniversary" + OEILEEOHFNO, EBGDOPCBJEK.gameObject.activeSelf ? 1 : 0);
		};
		EBGDOPCBJEK.gameObject.SetActive(PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "DailyAnniversary" + OEILEEOHFNO) == 1);
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "DailyAnniversary", (int)DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD());
		OLNBBCAONFF dataById = LKPKEOCIFAI.EGDBLNPADIB.GetDataById(OEILEEOHFNO);
		IPKKMCNEFKN.text = GMGEMDBJHBG.OOIIANCJLMP((uint)dataById.ACFFDNHHDGH);
		EGIKCFCIMBD.text = GMGEMDBJHBG.OOIIANCJLMP((uint)dataById.EIDLLAIHCCC);
		Singleton<MessageSystemEx>.Instance.AddListener(4009u, DKGLGKBNCFF);
	}

	protected override void HEKGDJBHLCE()
	{
		base.HEKGDJBHLCE();
		GJMBAKBNCOK();
	}

	public EMFOCINJBFK(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Panel;
		EIJFLKEIEOB = false;
	}

	private void DKGLGKBNCFF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		GJMBAKBNCOK();
	}

	protected override void LKOLLIOIEBI()
	{
		bool jLDANEKNAAH = false;
		bool flag = false;
		if (!EANLGNOHIBE || !EANLGNOHIBE.GetComponent<RectTransform>())
		{
			return;
		}
		RectTransform viewport = HMDEBOJDEPN.viewport;
		foreach (KeyValuePair<uint, GMGEMDBJHBG> item in KNCNMJPGKOJ())
		{
			GMGEMDBJHBG value = item.Value;
			if (!value.HIIEBPJCGFN())
			{
				continue;
			}
			GameObject gameObject = value.MGCOPDABNFO();
			if (!(gameObject == null))
			{
				Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(viewport, gameObject.transform);
				Rect rect = viewport.rect;
				if (bounds.min.x - rect.max.x > 0f)
				{
					flag = true;
				}
				if (bounds.max.x - rect.min.x < 0f)
				{
					jLDANEKNAAH = true;
				}
			}
		}
		NKIPNGIMNAI.KJKHOEOBEPE(jLDANEKNAAH);
		ENBLCMDFKPD.KJKHOEOBEPE(flag);
		HCLKAEMHKOC.KJKHOEOBEPE(HMDEBOJDEPN.horizontalNormalizedPosition < 0.98f && !flag);
		base.LKOLLIOIEBI();
	}

	[CompilerGenerated]
	private void CMJHBAFOFHF(GameObject PJIBLJBPEAO)
	{
		EBGDOPCBJEK.gameObject.SetActive(!EBGDOPCBJEK.gameObject.activeSelf);
		PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.GetUID() + "DailyAnniversary" + OEILEEOHFNO, EBGDOPCBJEK.gameObject.activeSelf ? 1 : 0);
	}

	public virtual Dictionary<uint, GMGEMDBJHBG> KNCNMJPGKOJ()
	{
		/*Error: Read out of bounds.*/;
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		Singleton<MessageSystemEx>.Instance.RemoveListener(4009u, DKGLGKBNCFF);
	}

	[CompilerGenerated]
	private void HGIAEHNKAIA(GameObject PJIBLJBPEAO)
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}
}
