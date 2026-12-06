using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FAHNMJOFKAG : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
{
	private Button GDAFPBPJKPG;

	private Image GCLAMIDCKEG;

	private Text DCLHIBHKHKB;

	private Text BJCLPGBEALG;

	private Text BALPIFAECBK;

	private Animator EOBHELMIIEL;

	private uint MBPFIFMBLHB;

	public FAHNMJOFKAG(KOOODOBOGBA.CEPFGOGEGON NLNIODAMACF, KOOODOBOGBA.GMLPMNKCHCO BCKBCLNABKG, KOOODOBOGBA.CEPFGOGEGON.BMHIBLOJGNF BLBAOLKJKLI)
		: base(NLNIODAMACF, BCKBCLNABKG, BLBAOLKJKLI)
	{
		NLCEOGLCJCH = DBINMACLOFB.Dialog;
		if (BLBAOLKJKLI.CEGOMBCLFEM != null && BLBAOLKJKLI.CEGOMBCLFEM is uint mBPFIFMBLHB)
		{
			MBPFIFMBLHB = mBPFIFMBLHB;
		}
	}

	private void PMFPKGHKKNI()
	{
		Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(this);
	}

	protected override void KHFKMDGIENM(string LJOKKHADJFE, object PDPDNNHGBML, object KFGMKBJHBGB, bool GGFGOGAMPAF)
	{
		base.KHFKMDGIENM(LJOKKHADJFE, PDPDNNHGBML, KFGMKBJHBGB, GGFGOGAMPAF);
		LuaBindingNew component = MLLNNPOCEDM.GetComponent<LuaBindingNew>();
		component.DEEGNNPPAOH<Button>("mBtn_Close", out GDAFPBPJKPG);
		component.DEEGNNPPAOH<Image>("mImg_Icon", out GCLAMIDCKEG);
		component.DEEGNNPPAOH<Text>("mText_Name", out DCLHIBHKHKB);
		component.DEEGNNPPAOH<Text>("mText_State", out BJCLPGBEALG);
		component.DEEGNNPPAOH<Text>("mText_Des", out BALPIFAECBK);
		component.DEEGNNPPAOH<Animator>("mAnimator", out EOBHELMIIEL);
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		GDAFPBPJKPG.onClick.AddListener(PMFPKGHKKNI);
		if (MBPFIFMBLHB != 0)
		{
			LMAKDPECGDF dataById = LKPKEOCIFAI.EJPIJJLLGAF.GetDataById(MBPFIFMBLHB);
			if (dataById != null)
			{
				BAKDEEOMEOF dataById2 = LKPKEOCIFAI.GJMONLLDCOE.GetDataById(dataById.MFCEICGKLFP);
				DCLHIBHKHKB.text = $"<color=#e4ddb8>{dataById2.LOFOELMBDBM.EFBNCCHMFCE}</color> <color=#d6a52f>【{dataById.INBEPFFJIJG}/{dataById.INBEPFFJIJG}】</color>";
				GCLAMIDCKEG.sprite = APCFNMEIDEM.LGJEJJEGPKH(dataById.HJANMMINPGN);
				BALPIFAECBK.text = FKMFKJHEBJL.GCFGFDPMHFF(dataById.PAICNDDONKG);
			}
		}
	}

	protected override void FALCDMCOLAO()
	{
		base.FALCDMCOLAO();
		GDAFPBPJKPG.onClick.RemoveListener(PMFPKGHKKNI);
	}
}
