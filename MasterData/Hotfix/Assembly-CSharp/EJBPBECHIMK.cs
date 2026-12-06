using System.Collections.Generic;
using CommonFrameWork;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class EJBPBECHIMK
{
	public readonly GameObject LLJMDMEOLKJ;

	private Transform CGALHNDBCOK;

	private Text JPPOIJGICHL;

	private Text MEPBLFAMDDH;

	private Text CODKLNBBDHB;

	private ScrollRect BHIFKJAJKLK;

	private Text EAHEAOIDOEJ;

	private Text OOGJGKHIBBD;

	private Text IDNGKFAHEKA;

	private Text KCINANOCFCM;

	private Text NEBDMKGBLOM;

	private Text LCBLLJLIDNL;

	private Text ACBPHPMFDNP;

	private Transform CHKNIGLNLJA;

	private Image EKOOKPDFGON;

	private Transform HHADBMIKDGP;

	private GFButton NGKCNDINBCP;

	private Text EFOKGPINLHH;

	private Text EFLCABPOMFN;

	private GridLayout[] GBHCHCNIKPJ = new GridLayout[3];

	private uint GFAPAMANJPJ = 1u;

	private HOOKCBGHHLC LKALAAJENMF;

	private string IKPAHPEBIEN = "";

	private Animator IJKLMKIKJAM;

	private Image OBEBNCHOOLC;

	private Text NFLIIPPDIGL;

	private Text PNIGOAGPJEB;

	public List<GameObject> KIDBCBEBCOO = new List<GameObject>();

	private string[] CILDPFHNKHH = new string[5] { "f76b0c", "1f80e2", "f0af14", "cbe731", "4a4a4a" };

	private int[] CIPCGLMMJJH = new int[5] { 80202, 80203, 80204, 80205, 80049 };

	public void GAFICLJDAFO(OEDHFKOHAFO.GKEFFGMGNHM OAMIKBIBJNA, EOICOPLMKAL HFFBNOLPGEK, bool FLGPCCDCBPD = false, bool PAKENBFMBAL = true, IPJEBGDPLAL FHHHHHIMABG = IPJEBGDPLAL.BlankStage)
	{
		MEPBLFAMDDH.GetComponent<UIRichText>().EDGMLECEGOB(null);
		LLJMDMEOLKJ.SetActive(value: true);
		LKALAAJENMF = OAMIKBIBJNA.MDOEPDEILIN;
		HHADBMIKDGP.gameObject.SetActive(value: false);
		if (PAKENBFMBAL)
		{
			JPPOIJGICHL.text = JPKBLHJDOAI.MEKONCAOKFG(LKALAAJENMF.NFOHNMBCPAM(new HOOKCBGHHLC.EFINDNGGCDC((int)FHHHHHIMABG, (int)JJIHCAPFEHO.NJGGFEKFFDH(HFFBNOLPGEK.MFEDIPDEJIO)))) + " " + string.Format(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.FJHELPGOLFH(80057).NHIJNFCHPLL), LKALAAJENMF.ELDHIKJAECJ(new HOOKCBGHHLC.EFINDNGGCDC((int)FHHHHHIMABG, 0)));
		}
		else
		{
			JPPOIJGICHL.text = JPKBLHJDOAI.MEKONCAOKFG(LKALAAJENMF.NFOHNMBCPAM(new HOOKCBGHHLC.EFINDNGGCDC((int)FHHHHHIMABG, (int)JJIHCAPFEHO.NJGGFEKFFDH(HFFBNOLPGEK.MFEDIPDEJIO))));
		}
		EKOOKPDFGON.sprite = APCFNMEIDEM.CJBCCEIKJMB(LKALAAJENMF.OOIALDOLBOF(new HOOKCBGHHLC.EFINDNGGCDC((int)FHHHHHIMABG, (int)JJIHCAPFEHO.NJGGFEKFFDH(HFFBNOLPGEK.MFEDIPDEJIO))), 0u);
		int num = LKALAAJENMF.FHIAKEBHKHK;
		if (num == 0)
		{
			OBEBNCHOOLC.transform.parent.gameObject.SetActive(value: false);
		}
		else
		{
			OBEBNCHOOLC.transform.parent.gameObject.SetActive(value: true);
			MDMJDHJHNHF dataById = LKPKEOCIFAI.GJCANLMIECC.GetDataById(num);
			if (dataById != null)
			{
				OBEBNCHOOLC.sprite = APCFNMEIDEM.NBGFBKGKBJN(dataById.HJANMMINPGN);
			}
		}
		NFLIIPPDIGL.text = JPKBLHJDOAI.MEKONCAOKFG(LKALAAJENMF.CPMAFHKJNGC(new HOOKCBGHHLC.EFINDNGGCDC((int)FHHHHHIMABG, (int)JJIHCAPFEHO.NJGGFEKFFDH(HFFBNOLPGEK.MFEDIPDEJIO))));
		GEDOJPFMCMG kHHFBGICKCI = Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI;
		OOGJGKHIBBD.text = LKALAAJENMF.OIANFKMHNNL.ToString();
		OOGJGKHIBBD.transform.parent.gameObject.SetActive(LKALAAJENMF.OIANFKMHNNL != 0);
		IDNGKFAHEKA.transform.parent.gameObject.SetActive(LKALAAJENMF.FNCNCBJOBGL != 0);
		IDNGKFAHEKA.text = LKALAAJENMF.FNCNCBJOBGL.ToString();
		CHKNIGLNLJA.gameObject.SetActive(LKALAAJENMF.FNCNCBJOBGL != 0);
		BHIFKJAJKLK.verticalNormalizedPosition = 1f;
		EEEDIEHKNPC hEPFGNFKAMD = HFFBNOLPGEK.HHIIIPLDFID(HFFBNOLPGEK.LLAAIHEOMDD);
		string text = EOICOPLMKAL.JGDNDCLHBNO(LKALAAJENMF.IHCHOJFOAAJ, null, hEPFGNFKAMD);
		MEPBLFAMDDH.text = text;
		PNIGOAGPJEB.gameObject.SetActive(value: false);
		uint num2 = 0u;
		HOOKCBGHHLC lKALAAJENMF = LKALAAJENMF;
		if (Singleton<BAOMMGKLFOI>.Instance.LNPMKHJONMF != null)
		{
			HHKDFLPHHAJ lNPMKHJONMF = Singleton<BAOMMGKLFOI>.Instance.LNPMKHJONMF;
			num2 = lNPMKHJONMF.BJHIGAPDGBP;
			int num3 = FKMFKJHEBJL.CIKNAPGFBME(num2, LKALAAJENMF.IHCHOJFOAAJ);
			if (num3 != 0)
			{
				HOOKCBGHHLC dataById2 = LKPKEOCIFAI.LIHJCAMGELB.GetDataById(num3);
				if (dataById2 != null)
				{
					lKALAAJENMF = dataById2;
				}
			}
			string text2 = FKMFKJHEBJL.KBGHPMDONAK(lKALAAJENMF, lNPMKHJONMF.BJHIGAPDGBP, 2);
			if (!string.IsNullOrEmpty(text2))
			{
				uint result = uint.MaxValue;
				if (uint.TryParse(text2, out result) && result != 0)
				{
					PNIGOAGPJEB.text = HOMJKCMHFCE.OEFJKLGKDEC(80344) + text2;
					PNIGOAGPJEB.gameObject.SetActive(value: true);
				}
			}
			HHADBMIKDGP.gameObject.SetActive(OAMIKBIBJNA.HDIMCKIIKAJ);
		}
		FKMFKJHEBJL.HAPICFANANA(LCBLLJLIDNL, ACBPHPMFDNP, lKALAAJENMF, (int)FHHHHHIMABG, (int)HFFBNOLPGEK.MFEDIPDEJIO);
		int count = KIDBCBEBCOO.Count;
		for (int i = 0; i < count; i++)
		{
			Object.Destroy(KIDBCBEBCOO.get_Item(i));
		}
		KIDBCBEBCOO.Clear();
		AJGBDHKNDPM.BGLLNPAGHMF(GBHCHCNIKPJ, GFAPAMANJPJ, LKALAAJENMF, EFDIEAOEGJM: true, kHHFBGICKCI, num2);
		_ = Singleton<BAOMMGKLFOI>.Instance.OFDDANOOCGO;
		string iKPAHPEBIEN = text;
		IKPAHPEBIEN = iKPAHPEBIEN;
		NGKCNDINBCP.KJKHOEOBEPE(JLDANEKNAAH: false);
		EFLCABPOMFN.gameObject.SetActive(FLGPCCDCBPD);
		EFLCABPOMFN.text = HOMJKCMHFCE.OEFJKLGKDEC(180020);
		JIIJABOAFEK();
	}

	public void GCOIBHGFMOC()
	{
		NGKCNDINBCP.onClick.RemoveListener(MLPAADJLEPK);
	}

	public void NJJGCEIPKMG(uint MICLJJNHJEA)
	{
		GFAPAMANJPJ = MICLJJNHJEA;
	}

	private void MLPAADJLEPK()
	{
		OEDHFKOHAFO.DJAMJFNIMCG = !OEDHFKOHAFO.DJAMJFNIMCG;
		JIIJABOAFEK();
	}

	private void JIIJABOAFEK()
	{
		string iKPAHPEBIEN = IKPAHPEBIEN;
		MEPBLFAMDDH.text = iKPAHPEBIEN;
	}

	public EJBPBECHIMK(Transform PPJGFEAOAKE)
	{
		LLJMDMEOLKJ = PPJGFEAOAKE.gameObject;
		CGALHNDBCOK = PPJGFEAOAKE;
		LuaBindingNew component = PPJGFEAOAKE.GetComponent<LuaBindingNew>();
		JPPOIJGICHL = component.GMBACJEEACH<Text>("m_SkillNameText");
		EKOOKPDFGON = component.GMBACJEEACH<Image>("m_SkillIcon");
		HHADBMIKDGP = component.GMBACJEEACH<Transform>("mTrans_ExpandSkill");
		MEPBLFAMDDH = component.GMBACJEEACH<Text>("m_SkillDescribeText");
		LCBLLJLIDNL = component.GMBACJEEACH<Text>("m_SkillRangeText");
		BHIFKJAJKLK = component.GMBACJEEACH<ScrollRect>("m_ScrollRect");
		EAHEAOIDOEJ = component.GMBACJEEACH<Text>("m_SkillNeedConcentrationText");
		OOGJGKHIBBD = component.GMBACJEEACH<Text>("m_SkillCostConcentrationText");
		IDNGKFAHEKA = component.GMBACJEEACH<Text>("m_CDTotalText");
		NGKCNDINBCP = component.GMBACJEEACH<GFButton>("m_SkillDescriptionButton");
		EFOKGPINLHH = component.GMBACJEEACH<Text>("m_SkillDescriptionButtonText");
		IJKLMKIKJAM = component.GMBACJEEACH<Animator>("m_AnimatorBtn");
		EFLCABPOMFN = component.GMBACJEEACH<Text>("m_TalentUnlockText");
		CHKNIGLNLJA = component.GMBACJEEACH<Transform>("m_CdTrans");
		GBHCHCNIKPJ[0] = component.GMBACJEEACH<GridLayout>("Img_SkillDiagram_9x9");
		GBHCHCNIKPJ[1] = component.GMBACJEEACH<GridLayout>("Img_SkillDiagram_17x17");
		GBHCHCNIKPJ[2] = component.GMBACJEEACH<GridLayout>("Img_SkillDiagram_21x21");
		NGKCNDINBCP.onClick.AddListener(MLPAADJLEPK);
		NFLIIPPDIGL = component.GMBACJEEACH<Text>("mText_SkillElement");
		OBEBNCHOOLC = component.GMBACJEEACH<Image>("mImage_SkillElement");
		PNIGOAGPJEB = component.GMBACJEEACH<Text>("mText_Steady");
		ACBPHPMFDNP = component.GMBACJEEACH<Text>("m_SkillRangeEffectText");
	}
}
