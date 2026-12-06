using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using GF2.FixedMath;
using GF2.Message;
using UnityEngine;

public class JEJJDLCBNIL : NPIAGJKKNOD, GEPNBLDKMLJ, PLMCIBMJPLP, AKJNACLOBKG, HAPEOMFIIPA, DAOMBDEIFKC
{
	public global::HDFDFFBGAEE<CKKFCMOLEHN, DzBehaviour, DzBehaviourPassType> DDACKONDGAP;

	private List<JIEEAGHKNAG> HJKPLHLIGFP;

	private List<JIEEAGHKNAG> KIACMCDLNKK;

	private NKLJOPLJCAC LPLADCIMEPG;

	[CompilerGenerated]
	private DzGamePadConfig AABNFAICNEF__BackingField;

	private float CDMGMHBAILK;

	private HashSet<int> HFELFJHAEHC = new HashSet<int>();

	private HashSet<int> NAONHAADGFG = new HashSet<int>();

	private HashSet<int> CMCMLOLABMD = new HashSet<int>();

	private HashSet<int> KPHONPBJGCE = new HashSet<int> { 1, 11239, 863, 648, 10060, 882, 889, 886, 887 };

	public DzGamePadConfig OBIOHJANFLF
	{
		[CompilerGenerated]
		get
		{
			return AABNFAICNEF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AABNFAICNEF__BackingField = value;
		}
	}

	public void EENAJAEDNCO(int NJLCHLGHLJM, bool FGKOBABLIJG)
	{
		if (FGKOBABLIJG)
		{
			CMCMLOLABMD.Add(NJLCHLGHLJM);
		}
		else
		{
			CMCMLOLABMD.Remove(NJLCHLGHLJM);
		}
	}

	public void BFAONBCJNCE(float PHLIBECGKMO)
	{
		if (CDMGMHBAILK > 0f)
		{
			CDMGMHBAILK -= PHLIBECGKMO;
		}
		if (KIACMCDLNKK == null || KIACMCDLNKK.Count <= 0)
		{
			return;
		}
		LPLADCIMEPG.LHMAEEGHHHI();
		foreach (JIEEAGHKNAG item in KIACMCDLNKK)
		{
			item.FMLOJIJGJJI();
			LPLADCIMEPG.AHFDAIKGOHE(item);
		}
		LPLADCIMEPG.AIBANLGPMHI();
		KIACMCDLNKK.Clear();
	}

	public bool MDIBANJHPJC()
	{
		if (KFPGBENBMNM.MNBPAODDDJG.FOBPJKHOMBP)
		{
			return false;
		}
		if (KFPGBENBMNM.MIJNGOJPJON.ACLMJIBMBNA())
		{
			return false;
		}
		if (BBAFIFJHDKH(DzBehaviour.UnderEnter))
		{
			return true;
		}
		return false;
	}

	public bool FOHCCFBBIOH()
	{
		if (KFPGBENBMNM.MIJNGOJPJON.ACLMJIBMBNA())
		{
			return false;
		}
		if (KFPGBENBMNM.MIJNGOJPJON.OHFLNFKACHP())
		{
			return true;
		}
		if (BBAFIFJHDKH(DzBehaviour.UnderExit))
		{
			return true;
		}
		return false;
	}

	public void ANKPFNPGEMI(int DCNCKLOKFJM, bool HFKKHNBNJFJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 38;
		/*Error near IL_0004: starg 56 (out-of-bounds)*/;
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	public string CMHFCBLMKEL()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append($"能否接收输入 = {HFELFJHAEHC.Count == 0} ");
		int num = 1;
		if (HFELFJHAEHC.Count > 0)
		{
			foreach (int item in HFELFJHAEHC)
			{
				stringBuilder.Append("( ");
				object arg = num;
				CPNPJMDIHLD cPNPJMDIHLD = (CPNPJMDIHLD)item;
				stringBuilder.Append($"{arg}.{cPNPJMDIHLD.ToString()}设置了不能接收输入 ");
				num++;
				stringBuilder.Append(" )");
				stringBuilder.Append("\n");
			}
		}
		stringBuilder.Append("\n");
		stringBuilder.Append($"是否有覆盖在主界面上响应快捷键且不影响移动的UI = {CMCMLOLABMD.Count > 0} ");
		num = 1;
		if (CMCMLOLABMD.Count > 0)
		{
			foreach (int item2 in CMCMLOLABMD)
			{
				stringBuilder.Append("( ");
				stringBuilder.Append($"{num}.PanelId:({item2}) 的UI ");
				num++;
				stringBuilder.Append(" )");
				stringBuilder.Append("\n");
			}
		}
		stringBuilder.Append("\n");
		stringBuilder.Append($"能否接收WASD移动输入 = {NAONHAADGFG.Count == 0} ");
		num = 1;
		if (NAONHAADGFG.Count > 0)
		{
			foreach (int item3 in NAONHAADGFG)
			{
				stringBuilder.Append("( ");
				object arg2 = num;
				CPNPJMDIHLD cPNPJMDIHLD = (CPNPJMDIHLD)item3;
				stringBuilder.Append($"{arg2}.{cPNPJMDIHLD.ToString()}设置了不能接收WASD移动输入 ");
				num++;
				stringBuilder.Append(" )");
				stringBuilder.Append("\n");
			}
		}
		return stringBuilder.ToString();
	}

	public bool CMJIHGGHIOB()
	{
		if (KFPGBENBMNM.MNBPAODDDJG.FOBPJKHOMBP)
		{
			return false;
		}
		if (KFPGBENBMNM.MIJNGOJPJON.ACLMJIBMBNA())
		{
			return false;
		}
		if (BBAFIFJHDKH(DzBehaviour.AimEnter))
		{
			return true;
		}
		return false;
	}

	public bool LJCCHJMLLJO()
	{
		if (KFPGBENBMNM.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Die))
		{
			return false;
		}
		if (KFPGBENBMNM.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Battling))
		{
			return false;
		}
		return true;
	}

	public bool FBPPMOPOAEK(int PAPJDGEPNMB)
	{
		return LPLADCIMEPG.CGPOKAFGDAF(PAPJDGEPNMB);
	}

	private bool PBOCJKODEML(uint KMHBKPDEKJK, params object[] PFCBMENNLMF)
	{
		switch (KMHBKPDEKJK)
		{
		case 1u:
		case 2u:
		case 3u:
		case 4u:
		case 5u:
		case 15u:
			return NKPLAAMBHFO();
		case 6u:
			if (CMJIHGGHIOB())
			{
				BADMHDJFNBB.NJDAHKKCOKB.MPPMOEOCGNC.AJILMIIFDIF();
			}
			break;
		case 7u:
		{
			bool flag = false;
			if ((!KFPGBENBMNM.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Undercover)) ? MDIBANJHPJC() : FOHCCFBBIOH())
			{
				KFPGBENBMNM.MIJNGOJPJON?.IGEAGIOJDGK();
			}
			break;
		}
		case 14u:
			return KGAIBFLFONA();
		case 92u:
		{
			if (!GHJAMLFPGLG())
			{
				return false;
			}
			Vector3 mAFGBGEHLBJ = (Vector3)PFCBMENNLMF[0];
			if (KFPGBENBMNM.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Moving))
			{
				KFPGBENBMNM.ILGJJCCMJOB?.JANDNEPHMMB(mAFGBGEHLBJ);
			}
			else if (KFPGBENBMNM.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Idle))
			{
				IBEPCIFPGHN.MIPEMLNGIOO.NIKIBBPPNGP(mAFGBGEHLBJ);
			}
			return true;
		}
		case 10001u:
			IBEPCIFPGHN.MIPEMLNGIOO?.FLOCMEHBKCJ();
			break;
		case 9u:
		{
			if (!DIHDHCMMCEP())
			{
				break;
			}
			JFDMGCFOLLO jFDMGCFOLLO = (JFDMGCFOLLO)PFCBMENNLMF[0];
			uint num = jFDMGCFOLLO.OMPKIALFHKL;
			if (num != FPBFKNMHPJF.HJDOGMMOIGF.NJPHIOHJBJJ)
			{
				if (jFDMGCFOLLO.NDLCNIDOGAJ > 0)
				{
					IBEPCIFPGHN.MIPEMLNGIOO.BMNBPLHEOAK(num);
					return true;
				}
				PDOCNHDPILG.DLPJCGHFIBL(JPKBLHJDOAI.MEKONCAOKFG(LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(903201L).NHIJNFCHPLL));
			}
			return false;
		}
		case 11u:
		{
			GOKOMKKHIMB iLMDPHKJLCP = (GOKOMKKHIMB)PFCBMENNLMF[0];
			if (LAGNNNABCNG())
			{
				BADMHDJFNBB.NJDAHKKCOKB.MIPEMLNGIOO.ONJFGDHLDOE(iLMDPHKJLCP);
			}
			break;
		}
		case 101u:
			if (FNGFABKCJOF())
			{
				BADMHDJFNBB.NJDAHKKCOKB.MPPMOEOCGNC.AJILMIIFDIF();
			}
			break;
		case 104u:
			if (FNGFABKCJOF())
			{
				BADMHDJFNBB.NJDAHKKCOKB.MPPMOEOCGNC.KPCIPJOEFLF();
			}
			break;
		case 102u:
			if (FNGFABKCJOF())
			{
				KFPGBENBMNM.DIMLPEDMIBI.EGKEKKJBGJJ?.GLCOGPBHEJL(-1);
			}
			break;
		case 103u:
			if (FNGFABKCJOF())
			{
				KFPGBENBMNM.DIMLPEDMIBI.EGKEKKJBGJJ?.GLCOGPBHEJL(1);
			}
			break;
		case 105u:
			if (FNGFABKCJOF())
			{
				BDMBBEEBBJP iEELGIJIDAL = (BDMBBEEBBJP)PFCBMENNLMF[0];
				KFPGBENBMNM.DIMLPEDMIBI.EGKEKKJBGJJ?.GLCOGPBHEJL(iEELGIJIDAL);
			}
			break;
		case 8u:
			return LJCCHJMLLJO();
		}
		return true;
	}

	private bool DIHDHCMMCEP()
	{
		if (CDMGMHBAILK > 0f)
		{
			return false;
		}
		if (KFPGBENBMNM.MIJNGOJPJON.ACLMJIBMBNA())
		{
			return false;
		}
		if (KFPGBENBMNM.MNBPAODDDJG.FOBPJKHOMBP)
		{
			return false;
		}
		if (KFPGBENBMNM.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Die) || KFPGBENBMNM.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Battling) || KFPGBENBMNM.PNPOIHHMNJD() || KFPGBENBMNM.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Retreated) || KFPGBENBMNM.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Aiming) || DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.DzSlgTimelinePlay))
		{
			return false;
		}
		return true;
	}

	private void GHOIMFHFKNO()
	{
		KIACMCDLNKK = new List<JIEEAGHKNAG>();
		LPLADCIMEPG = new NKLJOPLJCAC();
		HJKPLHLIGFP = new List<JIEEAGHKNAG>
		{
			new KKOEEMCOBDA(),
			new NMIIODGMPDN(),
			new IMGJDIKOIOM(),
			new BCPJDGLOOAC(),
			new GKLBPEALIED()
		};
		foreach (JIEEAGHKNAG item in HJKPLHLIGFP)
		{
			item.BKLNOBHICGJ();
			item.LPGHBBNLIFA();
		}
	}

	public void FOILFIGDNKA(uint OKGKBFHAJIE, uint JGLKDGCIIFO)
	{
		CDMGMHBAILK = 0.5f;
	}

	public bool NKPLAAMBHFO()
	{
		if (KFPGBENBMNM.MNBPAODDDJG.FOBPJKHOMBP)
		{
			return false;
		}
		if (KFPGBENBMNM.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Die))
		{
			return false;
		}
		if (KFPGBENBMNM.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Aiming))
		{
			return false;
		}
		if (KFPGBENBMNM.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Battling))
		{
			return false;
		}
		return true;
	}

	public bool MMFOJPGINHO(uint KMHBKPDEKJK, params object[] PFCBMENNLMF)
	{
		if (KMHBKPDEKJK > 10000)
		{
			return PBOCJKODEML(KMHBKPDEKJK, PFCBMENNLMF);
		}
		if (DMAIBPDOCDD.CNEGNMJOJDI.PJANHPOPIKE || !DMAIBPDOCDD.CNEGNMJOJDI.HEAKCNOGKAG)
		{
			return false;
		}
		if (HFELFJHAEHC.Count > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("cur flag: ");
			foreach (int item in HFELFJHAEHC)
			{
				stringBuilder.Append($"{item}, ");
			}
			return false;
		}
		return PBOCJKODEML(KMHBKPDEKJK, PFCBMENNLMF);
	}

	private void EPLJHELAKCH(DNJBEJGCEKM DKMPBDOFJNA)
	{
		bool flag = (bool)DKMPBDOFJNA.PGLIFEADPLM;
		int item = (int)(CPNPJMDIHLD)DKMPBDOFJNA.NGKDJOAJPGD;
		if (flag)
		{
			NAONHAADGFG.Remove(item);
		}
		else
		{
			NAONHAADGFG.Add(item);
		}
	}

	public void ADNPBMLOBBP(int NMLMBKMNBOF, int DFLCBDJOBMI, int MMOEDBACPKK, CCOKNHBKJJI PAPJDGEPNMB)
	{
		if (((HALJAIKBOBG)DFLCBDJOBMI).HasFlag(HALJAIKBOBG.NotAiming))
		{
			BADMHDJFNBB.NJDAHKKCOKB.MPPMOEOCGNC.KEOJLCGKEBB();
		}
		ODGKJNCLBDM(NMLMBKMNBOF);
	}

	private void JLPGDCGGBIB(DNJBEJGCEKM DKMPBDOFJNA)
	{
		int dCNCKLOKFJM = ((DKMPBDOFJNA.PGLIFEADPLM != null) ? ((int)DKMPBDOFJNA.PGLIFEADPLM) : (-1));
		ODGKJNCLBDM(dCNCKLOKFJM);
	}

	protected override void FAGHHFMMNLH()
	{
		OBIOHJANFLF = CKABOMNFOLJ.EOOJPPCBNLE<DzGamePadConfig>(Singleton<JIHMNDGPNMF>.Instance.JIFMMLMOBGI("BlendAsset/DzGamePadConfig"));
		DDACKONDGAP = OBIOHJANFLF.HCILKKLGIKO();
		GHOIMFHFKNO();
		Singleton<MessageSystemEx>.Instance.AddListener(1000088u, JLPGDCGGBIB);
		Singleton<MessageSystemEx>.Instance.AddListener(1000089u, IDNCKEOMHKP);
		Singleton<MessageSystemEx>.Instance.AddListener(1000047u, IJHNIDCCLGN);
		Singleton<MessageSystemEx>.Instance.AddListener(1101004u, MIHLBIBKNIK);
		Singleton<MessageSystemEx>.Instance.AddListener(1101006u, AHMMBCKJJPO);
		Singleton<MessageSystemEx>.Instance.AddListener(1000095u, JEFAIACIMEF);
		Singleton<MessageSystemEx>.Instance.AddListener(1000087u, EPLJHELAKCH);
	}

	public void AMMKJEMOPGE(float PHLIBECGKMO)
	{
	}

	private bool LAGNNNABCNG()
	{
		if (KFPGBENBMNM.MNBPAODDDJG.FOBPJKHOMBP)
		{
			return false;
		}
		if (KFPGBENBMNM.MIJNGOJPJON.ACLMJIBMBNA() || KFPGBENBMNM.MIJNGOJPJON.OHFLNFKACHP())
		{
			return false;
		}
		if (KFPGBENBMNM.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Die) || KFPGBENBMNM.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Aiming))
		{
			return false;
		}
		return true;
	}

	public bool FNGFABKCJOF()
	{
		if (BBAFIFJHDKH(DzBehaviour.AimExit))
		{
			return true;
		}
		return false;
	}

	public void JJOGKFNAFNM(JIEEAGHKNAG MHLLONGMHMM)
	{
		KIACMCDLNKK?.Add(MHLLONGMHMM);
	}

	private void AHMMBCKJJPO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MMFOJPGINHO(10001u);
	}

	public bool KGAIBFLFONA()
	{
		if (KFPGBENBMNM.MNBPAODDDJG.FOBPJKHOMBP)
		{
			return false;
		}
		if (KFPGBENBMNM.MIJNGOJPJON.ACLMJIBMBNA())
		{
			return false;
		}
		if (BBAFIFJHDKH(DzBehaviour.Interactive))
		{
			return true;
		}
		return false;
	}

	public void ECEHICEBJCD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 38;
		/*Error near IL_0004: starg 56 (out-of-bounds)*/;
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	private bool GHJAMLFPGLG()
	{
		if (NAONHAADGFG.Count > 0)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("cur flag: ");
			foreach (int item in NAONHAADGFG)
			{
				stringBuilder.Append($"{item}, ");
			}
			return false;
		}
		if (fix64.DPCKPIFHMEG(DMAIBPDOCDD.CNEGNMJOJDI.GJIOAGGGBPM, fix64.MEKONCAOKFG(0)))
		{
			return false;
		}
		if (KFPGBENBMNM.MNBPAODDDJG.FOBPJKHOMBP)
		{
			return false;
		}
		if (KFPGBENBMNM.MIJNGOJPJON.ACLMJIBMBNA() || KFPGBENBMNM.MIJNGOJPJON.OHFLNFKACHP())
		{
			return false;
		}
		if (KFPGBENBMNM.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Die) || KFPGBENBMNM.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Aiming) || KFPGBENBMNM.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Battling))
		{
			return false;
		}
		foreach (KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF item2 in Singleton<KOOODOBOGBA>.Instance.NKLIIDBBFEL(KOOODOBOGBA.OFPKOLFGBEM.Default).DBALCHDINCE())
		{
			if (KPHONPBJGCE.Contains(item2.LLODOHKONNJ.NHKPCEKHMKG))
			{
				return false;
			}
		}
		return true;
	}

	public void ANNAMAKHFOD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 38;
		/*Error near IL_0004: starg 56 (out-of-bounds)*/;
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	private void MIHLBIBKNIK(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MMFOJPGINHO(92u, DKMPBDOFJNA.PGLIFEADPLM);
	}

	private void IJHNIDCCLGN(DNJBEJGCEKM DKMPBDOFJNA)
	{
		LPLADCIMEPG.LILFPKDIDEO();
		JLPGDCGGBIB(DKMPBDOFJNA);
	}

	private void JEFAIACIMEF(DNJBEJGCEKM DKMPBDOFJNA)
	{
		bool flag = (bool)DKMPBDOFJNA.PGLIFEADPLM;
		int item = (int)(CPNPJMDIHLD)DKMPBDOFJNA.NGKDJOAJPGD;
		if (flag)
		{
			HFELFJHAEHC.Remove(item);
		}
		else
		{
			HFELFJHAEHC.Add(item);
		}
	}

	public void ODGKJNCLBDM(int DCNCKLOKFJM = -1)
	{
		if (HJKPLHLIGFP == null)
		{
			return;
		}
		foreach (JIEEAGHKNAG item in HJKPLHLIGFP)
		{
			if (DCNCKLOKFJM <= 0 || item.ICIFDJHPNMF(DCNCKLOKFJM))
			{
				item.EFNKABBDJLN();
			}
		}
	}

	public bool BBAFIFJHDKH(DzBehaviour OBOKGJHNOFP)
	{
		CKKFCMOLEHN key = (CKKFCMOLEHN)KFPGBENBMNM.LJLGPNJMHOH.GLEGEKDHFAO.DCNCKLOKFJM;
		if (DDACKONDGAP.TryGetValue(key, out var value))
		{
			DzBehaviourPassType dzBehaviourPassType = value.get_Item(OBOKGJHNOFP);
			if (dzBehaviourPassType == DzBehaviourPassType.Permit || dzBehaviourPassType == DzBehaviourPassType.Interrupt)
			{
				return true;
			}
		}
		return false;
	}

	protected override void OONPKLNIDAK()
	{
		foreach (JIEEAGHKNAG item in HJKPLHLIGFP)
		{
			item.MODICEEOPPK();
		}
		HJKPLHLIGFP.Clear();
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000088u, JLPGDCGGBIB);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000089u, IDNCKEOMHKP);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000047u, IJHNIDCCLGN);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1101004u, MIHLBIBKNIK);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1101006u, AHMMBCKJJPO);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000095u, JEFAIACIMEF);
		Singleton<MessageSystemEx>.Instance.RemoveListener(1000087u, EPLJHELAKCH);
	}

	public JEJJDLCBNIL(FCIFDACEPBE NMMILDIJDLE)
		: base(NMMILDIJDLE)
	{
	}

	public void IDNCKEOMHKP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		JLPGDCGGBIB(DKMPBDOFJNA);
		BFAONBCJNCE(0.1f);
	}

	public bool HEJKHGCECEJ()
	{
		if (DMAIBPDOCDD.DBHMFICPLEC.FPIOIHDBDNE.IJPBNGKKNBN(JDHFEOIGKOI.DzEnterFinishPerform))
		{
			return false;
		}
		if (KFPGBENBMNM.DIMLPEDMIBI.EGKEKKJBGJJ.OEPCPNGIPAF == null)
		{
			return false;
		}
		if (KFPGBENBMNM.MNBPAODDDJG.FOBPJKHOMBP)
		{
			return false;
		}
		if (KFPGBENBMNM.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Die) || KFPGBENBMNM.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Battling))
		{
			return false;
		}
		if (KFPGBENBMNM.KKKBKLLKJJN.PLMDNFIBIJF(HALJAIKBOBG.NotAiming))
		{
			return false;
		}
		if (IBEPCIFPGHN.MIPEMLNGIOO.HILGIOJPFDC())
		{
			return false;
		}
		return true;
	}

	public void DFOLBMNGCKI(int DCNCKLOKFJM, bool HFKKHNBNJFJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 38;
		/*Error near IL_0004: starg 56 (out-of-bounds)*/;
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	public bool PAEIADKPPKB()
	{
		if (KFPGBENBMNM.KKKBKLLKJJN.PLMDNFIBIJF(HALJAIKBOBG.NotUndercover))
		{
			return false;
		}
		return true;
	}
}
