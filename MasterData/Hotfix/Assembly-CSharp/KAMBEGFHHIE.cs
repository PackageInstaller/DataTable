using System;
using CommonFrameWork;
using GF2.Data;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;

public class KAMBEGFHHIE
{
	private Text LJNDEGDAKMN;

	private Text CFJJFDEBLGF;

	private GEDOJPFMCMG MEPGNAHLAMK;

	private GameObject HKHNLOMKDMN;

	private Transform NBDCJEFOPML;

	private BOJFGPGNBNC GGADCJEKGEP;

	private Transform GDPLGHKIPGI;

	private RectTransform CCLGGJGMFPJ;

	private RectTransform LCKDCMCAAKE;

	private RectTransform AMLMKFIKBPO;

	private Transform NJJHKACIAJA;

	private Transform AIKFNOCIPBD;

	private Transform FCOIBHCBKDN;

	private Animator DDGHPCGAMCD;

	private Image JDJMIDKLKCE;

	private Image MNBBFADHGDO;

	private bool MPLEMOLEAPP = true;

	private Transform AKOHNLAANCE;

	private Transform EJJDKNBHFDH;

	private Transform CAAFDLNBBOC;

	private Transform DNMMNGDKDIM;

	private Transform JOGCHNADADG;

	private Text NIOKMOCFNNB;

	private Text AGEACHNLNDG;

	private Text DMANMELOKJB;

	private Text NDNOFFKEMBM;

	private Image BBCINIDINFP;

	private CMNMBFLLOEL DKIPLFLIFMA;

	private CMNMBFLLOEL DIKIPBNBMPC;

	private void BKLNOBHICGJ()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1117u, EIBCOFEKKEF);
		Singleton<MessageSystemEx>.Instance.AddListener(101059u, KFKPIJODJPN);
	}

	public void NIJCKENBIHJ()
	{
		DKIPLFLIFMA.AKPGFBCHOBE();
		DIKIPBNBMPC.AKPGFBCHOBE();
		GGADCJEKGEP = null;
	}

	public void Update(Camera NKAPEHMHMDB, Camera CHDILGJOOFN)
	{
		if (NKAPEHMHMDB == null || GGADCJEKGEP == null)
		{
			return;
		}
		PNKNHPBGGFG pNKNHPBGGFG = GGADCJEKGEP.MPJKALMKEDE(PIMILFHPNJI.ChestNode);
		if (pNKNHPBGGFG == null)
		{
			return;
		}
		HNPDKPBBNJF.JBILCBECIBG(CHDILGJOOFN, pNKNHPBGGFG.OPADFCOKLIM, LCKDCMCAAKE, CCLGGJGMFPJ, NKAPEHMHMDB, new Vector2(0f, 0f));
		if (!MPLEMOLEAPP)
		{
			NBDCJEFOPML.localScale = Vector3.one * 1.3f;
			return;
		}
		float num = Math.Abs(pNKNHPBGGFG.OPADFCOKLIM.y - NKAPEHMHMDB.transform.position.y);
		if (num < 1f)
		{
			num = 1f;
		}
		float num2 = 12f / num;
		if (num2 > 1.1f)
		{
			num2 = 1.1f;
		}
		if (num2 < 0.6f)
		{
			num2 = 0.6f;
		}
		NBDCJEFOPML.localScale = Vector3.one * num2;
	}

	private void ALFCODKNEDA()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1117u, EIBCOFEKKEF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(101059u, KFKPIJODJPN);
	}

	private void EIBCOFEKKEF(DNJBEJGCEKM IHIJNGMLPPK)
	{
		MPLEMOLEAPP = !(bool)IHIJNGMLPPK.NGKDJOAJPGD;
	}

	public void PKBKGFGNFBL(GEDOJPFMCMG EEOOMCEPCNB, GEDOJPFMCMG APIIKFJDKKJ, LGKCHFJHBCM PLDNADKNAIA, BHJKFCLIGPC PPGAIENCJIM)
	{
		GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.FCEHIPINJJN(APIIKFJDKKJ.GPNEDNDNELJ);
		if (gEDOJPFMCMG == null)
		{
			return;
		}
		MEPGNAHLAMK = APIIKFJDKKJ;
		if (Singleton<INKLJKHHPFJ>.Instance.GLAKPLBCGHD != null && Singleton<INKLJKHHPFJ>.Instance.GLAKPLBCGHD.BMOHNLOHOBM() == gEDOJPFMCMG.GPNEDNDNELJ)
		{
			GGADCJEKGEP = Singleton<INKLJKHHPFJ>.Instance.GLAKPLBCGHD.JEMOHMDKCNI;
		}
		else
		{
			GGADCJEKGEP = gEDOJPFMCMG.AEMIODFJKKJ as BOJFGPGNBNC;
		}
		DIKIPBNBMPC.FJCKNDEFDKB();
		if ((PLDNADKNAIA.COCDDNACICJ != 0f || PLDNADKNAIA.FLLOMKBBOEK != 0f) && DOIAAKIFOEE.GBHNNEPCAEG)
		{
			DIKIPBNBMPC.FJCKNDEFDKB();
			CAAFDLNBBOC.gameObject.SetActive(PLDNADKNAIA.COCDDNACICJ != 0f);
			EJJDKNBHFDH.gameObject.SetActive(PLDNADKNAIA.FLLOMKBBOEK != 0f);
			if (PLDNADKNAIA.COCDDNACICJ > 0f)
			{
				AGEACHNLNDG.text = $"{(PLDNADKNAIA.COCDDNACICJ / 10f).ToString()}%";
			}
			if (PLDNADKNAIA.FLLOMKBBOEK > 0f)
			{
				NIOKMOCFNNB.text = $"{(PLDNADKNAIA.FLLOMKBBOEK / 10f).ToString()}%";
			}
		}
		else
		{
			CAAFDLNBBOC.gameObject.SetActive(value: false);
			EJJDKNBHFDH.gameObject.SetActive(value: false);
		}
		bool flag = FEIGEFKHBMM.OOGGGLJHJKG(Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE.HPMLIOLJFFH, gEDOJPFMCMG.HPMLIOLJFFH);
		bool flag2 = (PPGAIENCJIM.AMOOGBFOCCJ.OHJJNCNJCCN.LCHEENAAGGA & 1) != 0;
		if ((flag & flag2) && DOIAAKIFOEE.GBHNNEPCAEG)
		{
			int oEDJHNMOJEC = PLDNADKNAIA.OEDJHNMOJEC;
			string text = oEDJHNMOJEC.ToString();
			bool flag3 = text.Length > 4;
			if (Mathf.Approximately(oEDJHNMOJEC, Mathf.Round(oEDJHNMOJEC)))
			{
				if (flag3)
				{
					DMANMELOKJB.text = string.Format("{0}%", oEDJHNMOJEC.ToString("F1"));
				}
				else
				{
					DMANMELOKJB.text = $"{text}%";
				}
			}
			else
			{
				DMANMELOKJB.text = string.Format("{0}%", oEDJHNMOJEC.ToString("F1"));
			}
		}
		DNMMNGDKDIM.gameObject.SetActive((flag & flag2) && DOIAAKIFOEE.GBHNNEPCAEG);
		int num = APIIKFJDKKJ.JMJGDAGECHD(DevelopProperty.ShieldArmor);
		int num2 = APIIKFJDKKJ.JMJGDAGECHD(DevelopProperty.ShieldArmor, GMBJCDEDILC: true);
		int num3 = num;
		num3 = PLDNADKNAIA.AFJHDLGKBHG;
		bool flag4 = false;
		int num4 = 0;
		if (num2 != 0)
		{
			num4 = 100 - num3 / num2;
			flag4 = (num4 > 0 && !Mathf.Approximately(num4, 0f) && DOIAAKIFOEE.GBHNNEPCAEG) & flag & flag2;
		}
		JOGCHNADADG.KJKHOEOBEPE(flag4);
		if (flag4)
		{
			string text2 = $"{num4}%";
			if (num4 > 100)
			{
				BBCINIDINFP.color = BJELBPNBMGF.JPDCCPKBBJJ("FF5E41");
				text2 = $"<color=#FF5E41>{text2}</color>";
			}
			else
			{
				BBCINIDINFP.color = Color.white;
			}
			NDNOFFKEMBM.text = text2;
		}
	}

	private void KFKPIJODJPN(DNJBEJGCEKM IHIJNGMLPPK)
	{
		bool flag = (bool)IHIJNGMLPPK.PGLIFEADPLM;
		if (!(IHIJNGMLPPK.NGKDJOAJPGD is CIEPPHHPGIP cIEPPHHPGIP) || cIEPPHHPGIP.BMOHNLOHOBM() != MEPGNAHLAMK.GPNEDNDNELJ)
		{
			return;
		}
		if (flag && Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE.GPNEDNDNELJ == MEPGNAHLAMK.GPNEDNDNELJ && Singleton<INKLJKHHPFJ>.Instance.GLAKPLBCGHD != null)
		{
			GGADCJEKGEP = Singleton<INKLJKHHPFJ>.Instance.GLAKPLBCGHD.JEMOHMDKCNI;
			return;
		}
		HCMEGELGGDA hCMEGELGGDA = Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.EPNMLFLMPJF(MEPGNAHLAMK.GPNEDNDNELJ);
		if (hCMEGELGGDA != null)
		{
			GGADCJEKGEP = hCMEGELGGDA.JEMOHMDKCNI;
		}
	}

	public void LPGHBBNLIFA(Transform CIKOMNEDFOD)
	{
		HKHNLOMKDMN = Singleton<KACKDCBAFGE>.Instance.LPDINHOOIPE<GameObject>("Combat/CombatSkillEstimate.prefab");
		HKHNLOMKDMN.transform.SetParent(CIKOMNEDFOD, worldPositionStays: false);
		NBDCJEFOPML = HKHNLOMKDMN.transform;
		LCKDCMCAAKE = CIKOMNEDFOD.GetComponent<RectTransform>();
		CCLGGJGMFPJ = HKHNLOMKDMN.GetComponent<RectTransform>();
		NJJHKACIAJA = NBDCJEFOPML.Find("Root/Trans_GrpKinetic");
		if (NJJHKACIAJA != null && DDGHPCGAMCD == null)
		{
			DDGHPCGAMCD = NJJHKACIAJA.GetComponent<Animator>();
		}
		if (DKIPLFLIFMA == null)
		{
			DKIPLFLIFMA = new CMNMBFLLOEL(NJJHKACIAJA.gameObject, BNNFHJFCMOF: false);
		}
		AIKFNOCIPBD = NBDCJEFOPML.Find("Root/Trans_GrpIon");
		FCOIBHCBKDN = NBDCJEFOPML.Find("Root/Trans_GrpNone");
		AKOHNLAANCE = NBDCJEFOPML.Find("Root/Trans_ReduceNum");
		EJJDKNBHFDH = NBDCJEFOPML.Find("Root/Trans_ReduceNum/Trans_Steady");
		CAAFDLNBBOC = NBDCJEFOPML.Find("Root/Trans_ReduceNum/Trans_Cover");
		DNMMNGDKDIM = NBDCJEFOPML.Find("Root/Trans_ReduceNum/Trans_Crit");
		JOGCHNADADG = NBDCJEFOPML.Find("Root/Trans_ReduceNum/Trans_BreakDefence");
		NIOKMOCFNNB = EJJDKNBHFDH.Find("Text_Num").GetComponent<Text>();
		AGEACHNLNDG = CAAFDLNBBOC.Find("Text_Num").GetComponent<Text>();
		DMANMELOKJB = DNMMNGDKDIM.Find("Text_Num").GetComponent<Text>();
		NDNOFFKEMBM = JOGCHNADADG.Find("Text_Num").GetComponent<Text>();
		BBCINIDINFP = JOGCHNADADG.Find("GrpIcon/ImgIcon").GetComponent<Image>();
		if (DIKIPBNBMPC == null)
		{
			DIKIPBNBMPC = new CMNMBFLLOEL(AKOHNLAANCE.gameObject, BNNFHJFCMOF: false);
		}
		BKLNOBHICGJ();
	}

	public void GGMBBFPLMHH(Transform CIKOMNEDFOD)
	{
		NBDCJEFOPML.gameObject.SetActive(value: true);
		DKIPLFLIFMA.FJCKNDEFDKB();
	}

	public void GCOIBHGFMOC()
	{
		ALFCODKNEDA();
		UnityEngine.Object.Destroy(HKHNLOMKDMN);
		NBDCJEFOPML = null;
	}
}
