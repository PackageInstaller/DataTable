using System;
using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class PMDOKAKIJJH : ECGDKMJNLOP, MLOCLDHOPAO, DDDODHLADEK
{
	private class HMEICAPPDPP
	{
		public readonly List<JGPNLMDIHPE> MPIOKFLCACJ = new List<JGPNLMDIHPE>();

		public uint DEKAGMPONBL;

		public uint JIEEKBMMAIF;
	}

	private struct KPCMNADIFOH
	{
		public uint HFECNFHCGGM;

		public int PLMDONKADHH;

		public int CPBCCELOMJJ;

		public int ECFJNJHLJDG;
	}

	[Flags]
	private enum KNBMHKKMBDA
	{
		None = 0,
		Attribute = 1,
		Weight = 2,
		Ammo = 4,
		Durability = 8
	}

	private Dictionary<uint, JGPNLMDIHPE> GPHIFONGMJF = new Dictionary<uint, JGPNLMDIHPE>();

	private readonly Dictionary<uint, HMEICAPPDPP> BGDFBHJDKMB = new Dictionary<uint, HMEICAPPDPP>();

	private HMEICAPPDPP CNMDPFELKLP;

	private HMEICAPPDPP POEFLMFKOAH;

	private readonly List<JGPNLMDIHPE> KJCGPGGCAPI = new List<JGPNLMDIHPE>();

	private readonly Dictionary<uint, KPCMNADIFOH> HOEJLNPGHED = new Dictionary<uint, KPCMNADIFOH>(8);

	private NOIBENINIII GIBNECADNKA;

	private float MOGEFEPBKNC;

	private KNBMHKKMBDA DDEJHIAABPM;

	private const int ENPAELKNCEG = 11;

	private const int ENEECAEBKAN = 12;

	private void EGIPPINICBN(JGPNLMDIHPE PBDLEPADONJ, string NNGMGGABAJP, string IPNFNHOJNCN = null)
	{
		if (FPJEKOGBNMM())
		{
			return;
		}
		if (!PBDLEPADONJ.DCJDNEILKJB)
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			if (realtimeSinceStartup - PBDLEPADONJ.DDCDDKNLOKG < 0.9f)
			{
				return;
			}
			PBDLEPADONJ.DDCDDKNLOKG = realtimeSinceStartup;
		}
		string text = PBDLEPADONJ.ODABMLGKIBL;
		if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(NNGMGGABAJP) && text.Contains("{0}"))
		{
			text = string.Format(text, NNGMGGABAJP);
		}
		PDOCNHDPILG.DDKFNNNCHPN(new KOFFBNHDFKM(new IDFCKGJCCBC
		{
			ENMNKBIPHDM = text,
			GPCAEFFCAME = (string.IsNullOrEmpty(IPNFNHOJNCN) ? PBDLEPADONJ.GPCAEFFCAME : IPNFNHOJNCN),
			JMINAJFPGHL = PBDLEPADONJ.JMINAJFPGHL,
			NAKFAGCFHAK = PBDLEPADONJ.NAKFAGCFHAK,
			BKFHMGGFCPB = PBDLEPADONJ.BKFHMGGFCPB
		}));
	}

	protected override void FAGHHFMMNLH()
	{
		base.FAGHHFMMNLH();
		FOLNLNJKBCA();
		Singleton<MessageSystemEx>.Instance.AddListener(1010002u, FFBGIKAHIIP);
	}

	private void FPNPPHIPMGF(HMEICAPPDPP NLNIODAMACF, JGPNLMDIHPE EGJOAKNJCJF, string NNGMGGABAJP, bool IIMNJEPCFAP)
	{
		uint num = EGJOAKNJCJF?.BJHIGAPDGBP ?? 0;
		if (num != NLNIODAMACF.DEKAGMPONBL)
		{
			uint num2 = EGJOAKNJCJF?.IEHIOEDNFAH ?? 0;
			bool flag = EGJOAKNJCJF != null && num2 > NLNIODAMACF.JIEEKBMMAIF;
			NLNIODAMACF.DEKAGMPONBL = num;
			NLNIODAMACF.JIEEKBMMAIF = num2;
			if (EGJOAKNJCJF != null && (!IIMNJEPCFAP | flag))
			{
				EGIPPINICBN(EGJOAKNJCJF, NNGMGGABAJP);
			}
		}
	}

	private void ONENHJODJED(int KJIHJJBIAOP, int JOCLPKEJGPM, int NHLLDNKMFMG)
	{
		DDEJHIAABPM |= KNBMHKKMBDA.Attribute;
	}

	private void EFEGNPKKEOE(NHEHEMEJFLN CJEEBPIAIHK)
	{
		if (CJEEBPIAIHK.LDDHHGFEBBI == LGKMAACCKOO.EsEquipment || CJEEBPIAIHK.LDDHHGFEBBI == LGKMAACCKOO.EsWeapon || CJEEBPIAIHK.LDDHHGFEBBI == LGKMAACCKOO.EsWeaponMod || CJEEBPIAIHK.LDDHHGFEBBI == LGKMAACCKOO.EsExclusiveWeapon || CJEEBPIAIHK.LDDHHGFEBBI == LGKMAACCKOO.EsExclusiveWeaponAttachmen)
		{
			KPCMNADIFOH value = new KPCMNADIFOH
			{
				HFECNFHCGGM = CJEEBPIAIHK.HFECNFHCGGM,
				CPBCCELOMJJ = CJEEBPIAIHK.FGJNLDPGLHB,
				ECFJNJHLJDG = CJEEBPIAIHK.ODKBLGEPPDD,
				PLMDONKADHH = CJEEBPIAIHK.BNODFADPOBA
			};
			uint hFECNFHCGGM = value.HFECNFHCGGM;
			HOEJLNPGHED.set_Item(hFECNFHCGGM, value);
			DDEJHIAABPM |= KNBMHKKMBDA.Durability;
		}
	}

	private bool FEHEEBJBAGO(JGPNLMDIHPE PBDLEPADONJ)
	{
		KKDIJOBHDDC kKDIJOBHDDC = KFPGBENBMNM?.GOOJKACKHMK?.NBMIGHOOAMB;
		if (kKDIJOBHDDC == null)
		{
			return false;
		}
		switch ((PBDLEPADONJ.KDJCJGALJNF != 0) ? PBDLEPADONJ.KDJCJGALJNF : PBDLEPADONJ.EIJHCFIFEOE)
		{
		case 2u:
		{
			if (kKDIJOBHDDC.EJDPDLJHBNN != 0)
			{
				return false;
			}
			uint num2 = kKDIJOBHDDC.NJDOHPDMNOG;
			if (num2 == 0)
			{
				return false;
			}
			EFCOCGGDIFI eFCOCGGDIFI2 = JCFBEKBMEJI.AFHDFIAFOOI;
			if (eFCOCGGDIFI2 == null)
			{
				return false;
			}
			if (eFCOCGGDIFI2.HPLADNICFDB(num2) > PBDLEPADONJ.MOMDNMIEKKE)
			{
				return false;
			}
			return true;
		}
		case 1u:
		{
			uint num = kKDIJOBHDDC.NJDOHPDMNOG;
			if (num == 0)
			{
				return false;
			}
			EFCOCGGDIFI eFCOCGGDIFI = JCFBEKBMEJI.AFHDFIAFOOI;
			if (eFCOCGGDIFI == null)
			{
				return false;
			}
			if (eFCOCGGDIFI.HPLADNICFDB(num) > PBDLEPADONJ.MOMDNMIEKKE)
			{
				return false;
			}
			return true;
		}
		default:
			return false;
		}
	}

	private void MFNKCOEEIFH(GLMNOCAOGNG MOCNOCHBIGD)
	{
		DDEJHIAABPM |= KNBMHKKMBDA.Ammo;
	}

	private void FFBGIKAHIIP(DNJBEJGCEKM DKMPBDOFJNA)
	{
		MOGEFEPBKNC = Time.realtimeSinceStartup + (float)LKPKEOCIFAI.PBKDJDIEMAG.BBGMBODFFFP;
	}

	protected override void DNPIGGOHBAF()
	{
		base.DNPIGGOHBAF();
		LMJEEKKJPBE(KFPGBENBMNM);
	}

	private unsafe void MELGBPOALBH(IFMPPNOEGIK CHKEMPKIOCP, int MFKPKHGPOCK, MEIPFEEBMBE ABPIIJDOEPO)
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ + checked((short)(*unchecked((long*)(nint)/*Error near IL_0003: Stack underflow*/))) == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000a: Unknown opcode: 0xB1*/;
	}

	private void HBPLJMIPLBI()
	{
		if (POEFLMFKOAH == null)
		{
			return;
		}
		JGPNLMDIHPE eGJOAKNJCJF = null;
		for (int i = 0; i < POEFLMFKOAH.MPIOKFLCACJ.Count; i++)
		{
			if (FEHEEBJBAGO(POEFLMFKOAH.MPIOKFLCACJ.get_Item(i)))
			{
				eGJOAKNJCJF = POEFLMFKOAH.MPIOKFLCACJ.get_Item(i);
				break;
			}
		}
		FPNPPHIPMGF(POEFLMFKOAH, eGJOAKNJCJF, null, IIMNJEPCFAP: true);
	}

	private void ALJNIJNIKFL()
	{
		DMKADGNKAHF dMKADGNKAHF = KFPGBENBMNM?.MFIOGNJJLCB;
		if (dMKADGNKAHF == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, HMEICAPPDPP> item in BGDFBHJDKMB)
		{
			HMEICAPPDPP value = item.Value;
			JGPNLMDIHPE eGJOAKNJCJF = null;
			for (int i = 0; i < value.MPIOKFLCACJ.Count; i++)
			{
				if (PNOBEFILMHH(dMKADGNKAHF, value.MPIOKFLCACJ.get_Item(i)))
				{
					eGJOAKNJCJF = value.MPIOKFLCACJ.get_Item(i);
					break;
				}
			}
			FPNPPHIPMGF(value, eGJOAKNJCJF, null, IIMNJEPCFAP: true);
		}
	}

	private void CIEOCHGBBEO(NOIBENINIII IEELGIJIDAL)
	{
		if (IEELGIJIDAL != null)
		{
			IEELGIJIDAL.MFIOGNJJLCB?.NHHMLMMACDK(ONENHJODJED);
			if (IEELGIJIDAL.GOOJKACKHMK != null)
			{
				IEELGIJIDAL.GOOJKACKHMK.MFNKCOEEIFH.MODICEEOPPK(MFNKCOEEIFH);
			}
		}
		BHFJEOOGDDK.PEMFMLEEJDL.MODICEEOPPK(AAIBMAJLOCK);
		BHFJEOOGDDK.GAANNDBMILB.MODICEEOPPK(MELGBPOALBH);
		BHFJEOOGDDK.DMFMPAGJLPK.MODICEEOPPK(EFEGNPKKEOE);
	}

	private void NJCPELMACBP()
	{
		if (KJCGPGGCAPI.Count == 0 || HOEJLNPGHED.Count == 0)
		{
			return;
		}
		foreach (KPCMNADIFOH value in HOEJLNPGHED.Values)
		{
			JGPNLMDIHPE jGPNLMDIHPE = null;
			for (int i = 0; i < KJCGPGGCAPI.Count; i++)
			{
				if (JPKDIKFKOPN(KJCGPGGCAPI.get_Item(i), value))
				{
					jGPNLMDIHPE = KJCGPGGCAPI.get_Item(i);
					break;
				}
			}
			if (jGPNLMDIHPE != null)
			{
				OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO(value.HFECNFHCGGM);
				string text = oIJFLKHENML?.LOFOELMBDBM?.EFBNCCHMFCE;
				if (!string.IsNullOrEmpty(text))
				{
					Color color = APCFNMEIDEM.DIEPFFBDJAJ(oIJFLKHENML.IILPPJKCLIO);
					text = "<color=#" + ColorUtility.ToHtmlStringRGBA(color) + ">" + text + "</color>";
				}
				EGIPPINICBN(jGPNLMDIHPE, text, MMEKMJPPIHE(jGPNLMDIHPE, value.HFECNFHCGGM));
			}
		}
		HOEJLNPGHED.Clear();
	}

	public void EGIPPINICBN(uint IHCHOJFOAAJ)
	{
		if (!GPHIFONGMJF.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			ICGIBJMKKJL.HCACLDKOOCC($"TriggerTipsRuleDeco.Emit: 未找到 id={IHCHOJFOAAJ} 的规则配置，请检查 attribute_floating 配置表。");
		}
		else
		{
			EGIPPINICBN(value, null);
		}
	}

	private static void IAFOKGPMPOI(List<JGPNLMDIHPE> GJNOEOFKJBL)
	{
		GJNOEOFKJBL.Sort((JGPNLMDIHPE a, JGPNLMDIHPE b) => b.IEHIOEDNFAH.CompareTo(a.IEHIOEDNFAH));
	}

	private static bool PNOBEFILMHH(DMKADGNKAHF JOAGHNNAEOK, JGPNLMDIHPE PBDLEPADONJ)
	{
		int num = JOAGHNNAEOK.JOKJKBCBJAG((int)PBDLEPADONJ.KDJCJGALJNF);
		if (PBDLEPADONJ.DFDGMMHKHGI == ILOAJNHMIAF.Ratio)
		{
			int num2 = JOAGHNNAEOK.JOKJKBCBJAG((int)PBDLEPADONJ.EIJHCFIFEOE);
			if (num2 <= 0)
			{
				return false;
			}
			return (float)num / (float)num2 < (float)PBDLEPADONJ.MOMDNMIEKKE / 1000f;
		}
		return num <= PBDLEPADONJ.MOMDNMIEKKE;
	}

	private bool FPJEKOGBNMM()
	{
		if (MOGEFEPBKNC == 0f)
		{
			return true;
		}
		return MOGEFEPBKNC > Time.realtimeSinceStartup;
	}

	private static string MMEKMJPPIHE(JGPNLMDIHPE FABAMKJKKBJ, uint KOKKEMABOMA)
	{
		if (FABAMKJKKBJ.BJHIGAPDGBP == 11 || FABAMKJKKBJ.BJHIGAPDGBP == 12)
		{
			return LKPKEOCIFAI.AAADHKPKHFM.GetDataById(KOKKEMABOMA).HJANMMINPGN;
		}
		return FABAMKJKKBJ.GPCAEFFCAME;
	}

	private void OCIEPONNEFA()
	{
		foreach (KeyValuePair<uint, HMEICAPPDPP> item in BGDFBHJDKMB)
		{
			item.Value.DEKAGMPONBL = 0u;
			item.Value.JIEEKBMMAIF = 0u;
		}
		if (CNMDPFELKLP != null)
		{
			CNMDPFELKLP.DEKAGMPONBL = 0u;
			CNMDPFELKLP.JIEEKBMMAIF = 0u;
		}
		if (POEFLMFKOAH != null)
		{
			POEFLMFKOAH.DEKAGMPONBL = 0u;
			POEFLMFKOAH.JIEEKBMMAIF = 0u;
		}
		HOEJLNPGHED.Clear();
		DDEJHIAABPM = KNBMHKKMBDA.None;
	}

	public void GICOAIFKGJM(in FNGGKNFPLFG JDNMKPCKAOB)
	{
		if (POEFLMFKOAH != null)
		{
			POEFLMFKOAH.DEKAGMPONBL = 0u;
			POEFLMFKOAH.JIEEKBMMAIF = 0u;
		}
		DDEJHIAABPM |= KNBMHKKMBDA.Ammo;
	}

	public void HIIHJLINEFP()
	{
		if (DDEJHIAABPM != KNBMHKKMBDA.None)
		{
			KNBMHKKMBDA dDEJHIAABPM = DDEJHIAABPM;
			DDEJHIAABPM = KNBMHKKMBDA.None;
			if ((dDEJHIAABPM & KNBMHKKMBDA.Attribute) != 0)
			{
				ALJNIJNIKFL();
			}
			if ((dDEJHIAABPM & KNBMHKKMBDA.Weight) != 0)
			{
				IKBKPCNCNJL();
			}
			if ((dDEJHIAABPM & KNBMHKKMBDA.Ammo) != 0)
			{
				HBPLJMIPLBI();
			}
			if ((dDEJHIAABPM & KNBMHKKMBDA.Durability) != 0)
			{
				NJCPELMACBP();
			}
		}
	}

	private void JMGGCFKOBCL()
	{
		ALJNIJNIKFL();
		IKBKPCNCNJL();
		HBPLJMIPLBI();
		NJCPELMACBP();
	}

	public PMDOKAKIJJH(PMNDGJJMIOH NMMILDIJDLE)
		: base(NMMILDIJDLE)
	{
	}

	private static bool JPKDIKFKOPN(JGPNLMDIHPE PBDLEPADONJ, KPCMNADIFOH OIAPNLFMIFI)
	{
		if (PBDLEPADONJ.DFDGMMHKHGI == ILOAJNHMIAF.Ratio)
		{
			if (OIAPNLFMIFI.ECFJNJHLJDG <= 0)
			{
				return false;
			}
			float num = (float)PBDLEPADONJ.MOMDNMIEKKE / 1000f;
			float num2 = (float)OIAPNLFMIFI.PLMDONKADHH / (float)OIAPNLFMIFI.ECFJNJHLJDG;
			float num3 = (float)OIAPNLFMIFI.CPBCCELOMJJ / (float)OIAPNLFMIFI.ECFJNJHLJDG;
			if (num2 > num && num3 <= num)
			{
				return true;
			}
			return false;
		}
		if (OIAPNLFMIFI.CPBCCELOMJJ <= PBDLEPADONJ.MOMDNMIEKKE)
		{
			return OIAPNLFMIFI.PLMDONKADHH > PBDLEPADONJ.MOMDNMIEKKE;
		}
		return false;
	}

	private unsafe void AAIBMAJLOCK()
	{
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0005: Stack underflow*/ + checked((short)(*unchecked((long*)(nint)/*Error near IL_0003: Stack underflow*/))) == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000a: Unknown opcode: 0xB1*/;
	}

	private void EEIPOPIDPGA(NOIBENINIII IEELGIJIDAL)
	{
		IEELGIJIDAL.MFIOGNJJLCB?.MODJBIPIJDB(ONENHJODJED);
		if (IEELGIJIDAL.GOOJKACKHMK != null)
		{
			IEELGIJIDAL.GOOJKACKHMK.MFNKCOEEIFH.BKLNOBHICGJ(MFNKCOEEIFH);
		}
		BHFJEOOGDDK.PEMFMLEEJDL.BKLNOBHICGJ(AAIBMAJLOCK);
		BHFJEOOGDDK.GAANNDBMILB.BKLNOBHICGJ(MELGBPOALBH);
		BHFJEOOGDDK.DMFMPAGJLPK.BKLNOBHICGJ(EFEGNPKKEOE);
	}

	private void IKBKPCNCNJL()
	{
		if (CNMDPFELKLP == null)
		{
			return;
		}
		EFCOCGGDIFI eFCOCGGDIFI = JCFBEKBMEJI.AFHDFIAFOOI;
		if (eFCOCGGDIFI == null)
		{
			return;
		}
		float num = eFCOCGGDIFI.FDCDBJIEFIC();
		float num2 = eFCOCGGDIFI.KIGKBFACHDD();
		if (num2 <= 0f)
		{
			return;
		}
		float num3 = num / num2 * 100f;
		JGPNLMDIHPE eGJOAKNJCJF = null;
		for (int i = 0; i < CNMDPFELKLP.MPIOKFLCACJ.Count; i++)
		{
			if (num3 >= (float)CNMDPFELKLP.MPIOKFLCACJ.get_Item(i).MOMDNMIEKKE)
			{
				eGJOAKNJCJF = CNMDPFELKLP.MPIOKFLCACJ.get_Item(i);
				break;
			}
		}
		FPNPPHIPMGF(CNMDPFELKLP, eGJOAKNJCJF, null, IIMNJEPCFAP: false);
	}

	public void AFJEJHEECGF(string EFAOABPGIJN)
	{
		if (!FPJEKOGBNMM())
		{
			uint num = 14u;
			if (!GPHIFONGMJF.TryGetValue(num, out var value))
			{
				ICGIBJMKKJL.HCACLDKOOCC($"TriggerTipsRuleDeco.Emit: 未找到 id={num} 的规则配置，请检查 attribute_floating 配置表。");
				return;
			}
			PDOCNHDPILG.DDKFNNNCHPN(new KOFFBNHDFKM(new IDFCKGJCCBC
			{
				ENMNKBIPHDM = EFAOABPGIJN,
				GPCAEFFCAME = value.GPCAEFFCAME,
				JMINAJFPGHL = value.JMINAJFPGHL,
				NAKFAGCFHAK = value.NAKFAGCFHAK,
				BKFHMGGFCPB = value.BKFHMGGFCPB
			}));
		}
	}

	private void MLOFCMCKPAO(in FNGGKNFPLFG JDNMKPCKAOB)
	{
		GICOAIFKGJM(in JDNMKPCKAOB);
	}

	void DDDODHLADEK.GICOAIFKGJM(in FNGGKNFPLFG JDNMKPCKAOB)
	{
		//ILSpy generated this explicit interface implementation from .override directive in MLOFCMCKPAO
		this.MLOFCMCKPAO(in JDNMKPCKAOB);
	}

	private void FOLNLNJKBCA()
	{
		BGDFBHJDKMB.Clear();
		CNMDPFELKLP = null;
		POEFLMFKOAH = null;
		KJCGPGGCAPI.Clear();
		IReadOnlyList<JGPNLMDIHPE> readOnlyList = FKIGOLJFLKC.MJBDNLBMIKG();
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			JGPNLMDIHPE jGPNLMDIHPE = readOnlyList.get_Item(i);
			switch (jGPNLMDIHPE.IJIHFAIJOJO)
			{
			case KGDNKGCFDBP.Attribute:
			{
				if (!BGDFBHJDKMB.TryGetValue(jGPNLMDIHPE.KDJCJGALJNF, out var value))
				{
					value = new HMEICAPPDPP();
					BGDFBHJDKMB.Add(jGPNLMDIHPE.KDJCJGALJNF, value);
				}
				value.MPIOKFLCACJ.Add(jGPNLMDIHPE);
				break;
			}
			case KGDNKGCFDBP.Weight:
				if (CNMDPFELKLP == null)
				{
					CNMDPFELKLP = new HMEICAPPDPP();
				}
				CNMDPFELKLP.MPIOKFLCACJ.Add(jGPNLMDIHPE);
				break;
			case KGDNKGCFDBP.Ammo:
				if (POEFLMFKOAH == null)
				{
					POEFLMFKOAH = new HMEICAPPDPP();
				}
				GPHIFONGMJF.Add(jGPNLMDIHPE.BJHIGAPDGBP, jGPNLMDIHPE);
				POEFLMFKOAH.MPIOKFLCACJ.Add(jGPNLMDIHPE);
				break;
			case KGDNKGCFDBP.Durability:
				KJCGPGGCAPI.Add(jGPNLMDIHPE);
				break;
			default:
				GPHIFONGMJF.Add(jGPNLMDIHPE.BJHIGAPDGBP, jGPNLMDIHPE);
				break;
			}
		}
		foreach (KeyValuePair<uint, HMEICAPPDPP> item in BGDFBHJDKMB)
		{
			IAFOKGPMPOI(item.Value.MPIOKFLCACJ);
		}
		if (POEFLMFKOAH != null)
		{
			IAFOKGPMPOI(POEFLMFKOAH.MPIOKFLCACJ);
		}
		IAFOKGPMPOI(KJCGPGGCAPI);
		if (CNMDPFELKLP != null)
		{
			CNMDPFELKLP.MPIOKFLCACJ.Sort((JGPNLMDIHPE a, JGPNLMDIHPE b) => b.MOMDNMIEKKE.CompareTo(a.MOMDNMIEKKE));
		}
	}

	private void LMJEEKKJPBE(NOIBENINIII IEELGIJIDAL)
	{
		if (GIBNECADNKA != IEELGIJIDAL)
		{
			CIEOCHGBBEO(GIBNECADNKA);
			GIBNECADNKA = IEELGIJIDAL;
			OCIEPONNEFA();
			if (IEELGIJIDAL != null)
			{
				EEIPOPIDPGA(IEELGIJIDAL);
				JMGGCFKOBCL();
			}
		}
	}

	protected override void OONPKLNIDAK()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1010002u, FFBGIKAHIIP);
		CIEOCHGBBEO(GIBNECADNKA);
		GIBNECADNKA = null;
		base.OONPKLNIDAK();
	}
}
