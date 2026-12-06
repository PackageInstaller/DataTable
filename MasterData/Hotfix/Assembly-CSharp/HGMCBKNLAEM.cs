using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using Sirenix.Utilities;

public class HGMCBKNLAEM
{
	[CompilerGenerated]
	private uint GJEBKDCFHKN__BackingField;

	private uint EMAIKFJIFEG;

	[CompilerGenerated]
	private List<uint> CEBENPGLNDB__BackingField;

	[CompilerGenerated]
	private bool BCPGGPJOBFL__BackingField;

	private List<uint> FPLLMKBINHB;

	private List<uint> IDKHLPFOKPP;

	[CompilerGenerated]
	private uint CNAPIAFODPA__BackingField;

	private EJNIMGOPKGL LKMKOFHHHBD;

	private uint[] BIODBHDHBBF;

	[CompilerGenerated]
	private RepeatedField<uint> NKMCILFMCLH__BackingField;

	[CompilerGenerated]
	private uint BKNPMDJGFKL__BackingField;

	[CompilerGenerated]
	private uint PBDFNALJEJB__BackingField;

	[CompilerGenerated]
	private uint KBJKMABMGCE__BackingField;

	public uint HOHEFNPLCLH
	{
		[CompilerGenerated]
		get
		{
			return GJEBKDCFHKN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			GJEBKDCFHKN__BackingField = value;
		}
	}

	public uint JKCGCFFHCAE => EMAIKFJIFEG;

	public uint BJBBGOFLBJE
	{
		get
		{
			if (!OLEDCHBCNBE)
			{
				return 0u;
			}
			return EMAIKFJIFEG;
		}
		set
		{
			EMAIKFJIFEG = value;
		}
	}

	public List<uint> PCKGGIMNNOC
	{
		[CompilerGenerated]
		get
		{
			return CEBENPGLNDB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CEBENPGLNDB__BackingField = value;
		}
	}

	public List<uint> IBPBDPBPJGM
	{
		get
		{
			if (OLEDCHBCNBE)
			{
				List<uint> list = new List<uint>();
				{
					foreach (uint item in PCKGGIMNNOC)
					{
						if (item != 0)
						{
							list.Add(0u);
						}
					}
					return list;
				}
			}
			return PCKGGIMNNOC;
		}
	}

	public bool OLEDCHBCNBE
	{
		[CompilerGenerated]
		get
		{
			return BCPGGPJOBFL__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BCPGGPJOBFL__BackingField = value;
		}
	}

	public List<uint> BJEFOHKCIFK => IDKHLPFOKPP;

	public List<uint> HGKMKCNNNAO
	{
		get
		{
			if (OLEDCHBCNBE)
			{
				return IDKHLPFOKPP;
			}
			return FPLLMKBINHB;
		}
	}

	public uint FLIBLCGJDEE
	{
		[CompilerGenerated]
		get
		{
			return CNAPIAFODPA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CNAPIAFODPA__BackingField = value;
		}
	}

	public EJNIMGOPKGL JKBFIAPPDKF => LKMKOFHHHBD;

	public RepeatedField<uint> MFEGEGDKFFH
	{
		[CompilerGenerated]
		get
		{
			return NKMCILFMCLH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			NKMCILFMCLH__BackingField = value;
		}
	}

	public uint CBLHHMLLKCE
	{
		[CompilerGenerated]
		get
		{
			return BKNPMDJGFKL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BKNPMDJGFKL__BackingField = value;
		}
	}

	public uint ABNCCEFKMDP
	{
		[CompilerGenerated]
		get
		{
			return PBDFNALJEJB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PBDFNALJEJB__BackingField = value;
		}
	}

	public uint OMPKIALFHKL
	{
		[CompilerGenerated]
		get
		{
			return KBJKMABMGCE__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KBJKMABMGCE__BackingField = value;
		}
	}

	public static string OMBLFGPLBPG(uint EICKOKPLAJM, uint CJJKMPMJOGB)
	{
		return WeaponAssembler.DCKPDOMNDNO(EICKOKPLAJM, CJJKMPMJOGB).IPFDFCDNOGE;
	}

	private void JCBGDJPAFKM(RepeatedField<uint> MLFBHHKGKJP)
	{
		List<uint> mLFBHHKGKJP = MLFBHHKGKJP.ToList();
		JCBGDJPAFKM(mLFBHHKGKJP);
	}

	public uint CMEJFJACKBJ(int JFDBEBMJNEE)
	{
		uint num = HGKMKCNNNAO.get_Item(JFDBEBMJNEE);
		if (num == 0)
		{
			if (BJBBGOFLBJE == 0)
			{
				return NMLEGKBMGAF(JFDBEBMJNEE);
			}
			return 0u;
		}
		IPLKCKKPEBM dataById = LKPKEOCIFAI.CIIMGBJJPDD.GetDataById(num);
		if (dataById == null)
		{
			if (BJBBGOFLBJE == 0)
			{
				return NMLEGKBMGAF(JFDBEBMJNEE);
			}
			return 0u;
		}
		if (dataById.KDFAOOPHBDJ != 0)
		{
			return dataById.KDFAOOPHBDJ;
		}
		if (BJBBGOFLBJE == 0)
		{
			return NMLEGKBMGAF(JFDBEBMJNEE);
		}
		return 0u;
	}

	private void JCBGDJPAFKM(IList<uint> MLFBHHKGKJP)
	{
		FPLLMKBINHB = new List<uint>();
		if (LKMKOFHHHBD == null)
		{
			return;
		}
		FPLLMKBINHB.SetLength(LKMKOFHHHBD.CMNJFIHAGBM.Count);
		IDKHLPFOKPP = new List<uint>();
		IDKHLPFOKPP.SetLength(LKMKOFHHHBD.CMNJFIHAGBM.Count);
		if (MLFBHHKGKJP != null && MLFBHHKGKJP.Count > 0)
		{
			for (int i = 0; i < MLFBHHKGKJP.Count; i++)
			{
				uint value = MLFBHHKGKJP.get_Item(i);
				IDKHLPFOKPP.set_Item(i, value);
			}
		}
	}

	public HGMCBKNLAEM(HGMCBKNLAEM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO.HOHEFNPLCLH != 0)
		{
			LKMKOFHHHBD = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(FAGMGGJEEDO.HOHEFNPLCLH);
		}
		if (FAGMGGJEEDO.PCKGGIMNNOC != null && FAGMGGJEEDO.PCKGGIMNNOC.Count > 0)
		{
			PCKGGIMNNOC = new List<uint>(FAGMGGJEEDO.PCKGGIMNNOC);
		}
		else
		{
			PCKGGIMNNOC = new List<uint>(new uint[(LKMKOFHHHBD != null) ? LKMKOFHHHBD.CMNJFIHAGBM.Count : 4]);
		}
		MPCNKJNKGOL(FAGMGGJEEDO.HOHEFNPLCLH);
		OLEDCHBCNBE = FAGMGGJEEDO.OLEDCHBCNBE;
		KPFDEGHBNHB(FAGMGGJEEDO.JKCGCFFHCAE);
		JCBGDJPAFKM(FAGMGGJEEDO.BJEFOHKCIFK);
	}

	public static uint KMNGLHEABGD(uint EAKNKPOCPAC)
	{
		return EAKNKPOCPAC / 1000;
	}

	private int PAMBLIIOMHM(uint HCGEJEPKDIK)
	{
		IPLKCKKPEBM dataById = LKPKEOCIFAI.CIIMGBJJPDD.GetDataById(HCGEJEPKDIK, ignoreEmpty: true);
		if (dataById == null || LKMKOFHHHBD == null)
		{
			return -1;
		}
		for (int i = 0; i < LKMKOFHHHBD.CMNJFIHAGBM.Count; i++)
		{
			if (LKMKOFHHHBD.CMNJFIHAGBM[i] == dataById.PAPJDGEPNMB)
			{
				return i;
			}
		}
		return -1;
	}

	public override int GetHashCode()
	{
		int hashCode = FLIBLCGJDEE.GetHashCode();
		int hashCode2 = PCKGGIMNNOC.Count.GetHashCode();
		return HOHEFNPLCLH.GetHashCode() ^ (hashCode << 4) ^ (hashCode >> 28) ^ (hashCode2 >> 4) ^ (hashCode2 << 28);
	}

	public static string PCDIBLEBLAF(uint EICKOKPLAJM, uint CJJKMPMJOGB, uint HCGEJEPKDIK)
	{
		IPLKCKKPEBM dataById = LKPKEOCIFAI.CIIMGBJJPDD.GetDataById(HCGEJEPKDIK);
		if (dataById == null)
		{
			return OMBLFGPLBPG(EICKOKPLAJM, CJJKMPMJOGB);
		}
		if (dataById.KDFAOOPHBDJ != 0)
		{
			return OMBLFGPLBPG(EICKOKPLAJM, dataById.KDFAOOPHBDJ);
		}
		if (MFOJJCADFLK.FNGCCMMKDEK(dataById.DMLMEKCKICG))
		{
			return OMBLFGPLBPG(EICKOKPLAJM, CJJKMPMJOGB);
		}
		return dataById.DMLMEKCKICG;
	}

	public HGMCBKNLAEM(PBFKEBDAPEC PLMLOFBGANH, IList<KJJMGKGAOAK> EKMJMNDJLJF, bool HOLJOACHMPG = false)
	{
		if (PLMLOFBGANH.MCGAGLHLLPG != 0)
		{
			LKMKOFHHHBD = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(PLMLOFBGANH.MCGAGLHLLPG);
		}
		if (EKMJMNDJLJF != null && EKMJMNDJLJF.Count > 0)
		{
			PCKGGIMNNOC = new List<uint>(EKMJMNDJLJF.Count);
			for (int i = 0; i < EKMJMNDJLJF.Count; i++)
			{
				PCKGGIMNNOC.Add(EKMJMNDJLJF.get_Item(i).MCGAGLHLLPG);
			}
		}
		else
		{
			PCKGGIMNNOC = new List<uint>(new uint[(LKMKOFHHHBD != null) ? LKMKOFHHHBD.CMNJFIHAGBM.Count : 4]);
		}
		MPCNKJNKGOL(PLMLOFBGANH.MCGAGLHLLPG);
		OLEDCHBCNBE = HOLJOACHMPG || CCLIEPEBJPB.HCOPEFAKIHL(PLMLOFBGANH.NOIONHMEMJM, 2);
		KPFDEGHBNHB(PLMLOFBGANH.PPELAJBDGDG);
		JCBGDJPAFKM(PLMLOFBGANH.PLHMNEKFHDG());
	}

	public uint[] DECHNIFBANJ()
	{
		return BIODBHDHBBF;
	}

	public bool LKPJHLEGCEH(uint BJHIGAPDGBP)
	{
		if (BJHIGAPDGBP != 0)
		{
			LKPKEOCIFAI.MHDHLOHPKGO.GetDataById(BJHIGAPDGBP);
			int bHKDNMIMMFI = (int)Singleton<IDIKFEAIMIJ>.Instance.IHLLGOMCGOJ(BJHIGAPDGBP);
			if (WeaponAssembler.ABMKHAKMGHF((uint)bHKDNMIMMFI))
			{
				FLIBLCGJDEE = BJHIGAPDGBP;
				return false;
			}
			if (!WeaponAssembler.HLGCBICLPGL((uint)bHKDNMIMMFI))
			{
				return false;
			}
			return true;
		}
		return false;
	}

	private uint NMLEGKBMGAF(int JFDBEBMJNEE)
	{
		foreach (uint item in PCKGGIMNNOC)
		{
			if (item == 0)
			{
				continue;
			}
			BKJPKCHIDKA dataById = LKPKEOCIFAI.MHDHLOHPKGO.GetDataById(item);
			if (dataById != null)
			{
				KOJGIONEDJJ dataById2 = LKPKEOCIFAI.KNBKFEHBNCA.GetDataById(dataById.OCKCHDNPAEP);
				if (dataById2 != null && dataById2.PAPJDGEPNMB == LKMKOFHHHBD.CMNJFIHAGBM[JFDBEBMJNEE])
				{
					return item;
				}
			}
		}
		return 0u;
	}

	public string AGBMLGIJPOO()
	{
		string text = ADKHNIMFJMC();
		int num = text.LastIndexOf('/');
		if (num != -1)
		{
			return text.Substring(num + 1).Trim();
		}
		return text;
	}

	public void KPFDEGHBNHB(uint LCNCFIPHIMH)
	{
		BJBBGOFLBJE = LCNCFIPHIMH;
	}

	public uint LIAKJDDNDCD()
	{
		return LIAKJDDNDCD(BJBBGOFLBJE, LKMKOFHHHBD?.JMJAFMEFGBD ?? 1);
	}

	public void NAELCPOPKPC(List<uint> AICNIFIOIBJ)
	{
		if (AICNIFIOIBJ == null || BJBBGOFLBJE == 0)
		{
			return;
		}
		KMNNAKMEPGJ dataById = LKPKEOCIFAI.MGADKEJCHOL.GetDataById(BJBBGOFLBJE, ignoreEmpty: true);
		if (dataById == null || dataById.DDIAMMLPDGA == null || dataById.DDIAMMLPDGA.Count == 0)
		{
			return;
		}
		for (int i = 0; i < dataById.DDIAMMLPDGA.Count; i++)
		{
			uint num = dataById.DDIAMMLPDGA[i];
			if (num == 0 || AICNIFIOIBJ.Contains(num))
			{
				continue;
			}
			int num2 = PAMBLIIOMHM(num);
			if (num2 >= 0)
			{
				while (AICNIFIOIBJ.Count <= num2)
				{
					AICNIFIOIBJ.Add(0u);
				}
				AICNIFIOIBJ.set_Item(num2, num);
			}
			else
			{
				AICNIFIOIBJ.Add(num);
			}
		}
	}

	public string ADKHNIMFJMC()
	{
		if (BJBBGOFLBJE == 0)
		{
			return HFLIDFBMMOM(HOHEFNPLCLH);
		}
		MKMOGDHAEGO dataById = LKPKEOCIFAI.HOPDEKKEICI.GetDataById(BJBBGOFLBJE);
		if (dataById == null)
		{
			return HFLIDFBMMOM(HOHEFNPLCLH);
		}
		if (dataById.CHNGIMPJNKH != 0)
		{
			return HFLIDFBMMOM(dataById.CHNGIMPJNKH);
		}
		if (MFOJJCADFLK.FNGCCMMKDEK(dataById.DMLMEKCKICG))
		{
			return HFLIDFBMMOM(HOHEFNPLCLH);
		}
		return dataById.DMLMEKCKICG;
	}

	private void MPCNKJNKGOL(uint CAPNJJLGAAK)
	{
		HOHEFNPLCLH = CAPNJJLGAAK;
		if (HOHEFNPLCLH == 0)
		{
			return;
		}
		LKMKOFHHHBD = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(CAPNJJLGAAK);
		for (int num = PCKGGIMNNOC.Count - 1; num >= 0; num--)
		{
			if (PCKGGIMNNOC.get_Item(num) != 0)
			{
				LKPKEOCIFAI.MHDHLOHPKGO.GetDataById(PCKGGIMNNOC.get_Item(num));
				if (WeaponAssembler.ABMKHAKMGHF(Singleton<IDIKFEAIMIJ>.Instance.IHLLGOMCGOJ(PCKGGIMNNOC.get_Item(num))))
				{
					FLIBLCGJDEE = PCKGGIMNNOC.get_Item(num);
					PCKGGIMNNOC.RemoveAt(num);
				}
			}
		}
		List<uint> list = new List<uint>();
		for (int i = 0; i < PCKGGIMNNOC.Count; i++)
		{
			if (PCKGGIMNNOC.get_Item(i) != 0)
			{
				list.Add(KMNGLHEABGD(PCKGGIMNNOC.get_Item(i)));
			}
		}
		BIODBHDHBBF = list.ToArray();
	}

	public void CBGGMHABBJD(uint NBILAPPPOIN, int MFKPKHGPOCK)
	{
		if (IDKHLPFOKPP != null && MFKPKHGPOCK < IDKHLPFOKPP.Count)
		{
			IDKHLPFOKPP.set_Item(MFKPKHGPOCK, NBILAPPPOIN);
		}
	}

	public uint KKMHHJBOLMF()
	{
		if (LKMKOFHHHBD == null)
		{
			return 0u;
		}
		return LKMKOFHHHBD.GAOLLCBEAPP;
	}

	public List<uint> FHEPNMNJANI()
	{
		return HGKMKCNNNAO;
	}

	public string JFKNILFLKAF(int JFDBEBMJNEE)
	{
		uint num = HGKMKCNNNAO.get_Item(JFDBEBMJNEE);
		uint eICKOKPLAJM = HOHEFNPLCLH;
		if (BJBBGOFLBJE != 0)
		{
			MKMOGDHAEGO dataById = LKPKEOCIFAI.HOPDEKKEICI.GetDataById(BJBBGOFLBJE);
			if (dataById != null && dataById.CHNGIMPJNKH != 0)
			{
				eICKOKPLAJM = dataById.CHNGIMPJNKH;
			}
		}
		if (num == 0)
		{
			return OMBLFGPLBPG(eICKOKPLAJM, NMLEGKBMGAF(JFDBEBMJNEE));
		}
		IPLKCKKPEBM dataById2 = LKPKEOCIFAI.CIIMGBJJPDD.GetDataById(num);
		if (dataById2 == null)
		{
			return OMBLFGPLBPG(eICKOKPLAJM, NMLEGKBMGAF(JFDBEBMJNEE));
		}
		if (dataById2.KDFAOOPHBDJ != 0)
		{
			return OMBLFGPLBPG(eICKOKPLAJM, dataById2.KDFAOOPHBDJ);
		}
		if (MFOJJCADFLK.FNGCCMMKDEK(dataById2.DMLMEKCKICG))
		{
			return OMBLFGPLBPG(eICKOKPLAJM, NMLEGKBMGAF(JFDBEBMJNEE));
		}
		return dataById2.DMLMEKCKICG;
	}

	[CompilerGenerated]
	internal static string HFLIDFBMMOM(uint EICKOKPLAJM)
	{
		return LKPKEOCIFAI.DGINJBPBGEM.GetDataById(EICKOKPLAJM).GCHBLPNDOLC;
	}

	public static uint LIAKJDDNDCD(uint JCLIANGLPBP, uint ILCDJPJKMIA)
	{
		if (JCLIANGLPBP == 0)
		{
			return ILCDJPJKMIA;
		}
		MKMOGDHAEGO dataById = LKPKEOCIFAI.HOPDEKKEICI.GetDataById(JCLIANGLPBP);
		if (dataById == null)
		{
			return ILCDJPJKMIA;
		}
		if (dataById.CHNGIMPJNKH != 0)
		{
			return LKPKEOCIFAI.DGINJBPBGEM.GetDataById(dataById.CHNGIMPJNKH)?.JMJAFMEFGBD ?? 1;
		}
		if (MFOJJCADFLK.FNGCCMMKDEK(dataById.DMLMEKCKICG))
		{
			return ILCDJPJKMIA;
		}
		return dataById.AHCNJPPPHFH;
	}

	public HGMCBKNLAEM(KEGNMFOBOKH JPEAMCBKFNF)
	{
		PCKGGIMNNOC = new List<uint>();
		foreach (uint item in JPEAMCBKFNF.PPBLDKLONID)
		{
			if (item != 0)
			{
				PCKGGIMNNOC.Add(item);
			}
		}
		if (PCKGGIMNNOC.Count == 0)
		{
			PCKGGIMNNOC.AddRange(JPEAMCBKFNF.PPBLDKLONID);
		}
		MPCNKJNKGOL(JPEAMCBKFNF.CDKBAECEPIN);
		if (PCKGGIMNNOC.Count == 0)
		{
			PCKGGIMNNOC = new List<uint>(new uint[(LKMKOFHHHBD != null) ? LKMKOFHHHBD.CMNJFIHAGBM.Count : 4]);
		}
		OLEDCHBCNBE = JPEAMCBKFNF.KMNBBJDOEHN;
		KPFDEGHBNHB(JPEAMCBKFNF.PPELAJBDGDG);
		JCBGDJPAFKM(JPEAMCBKFNF.NDKENKKMGNK);
		MFEGEGDKFFH = new RepeatedField<uint>();
		MFEGEGDKFFH.AddRange(JPEAMCBKFNF.BKKNLGFFHJB);
		CBLHHMLLKCE = JPEAMCBKFNF.AJBKNKILCPL;
		ABNCCEFKMDP = JPEAMCBKFNF.HOCDBFJEJJO;
		OMPKIALFHKL = JPEAMCBKFNF.OMPKIALFHKL;
	}

	public HGMCBKNLAEM(uint CAPNJJLGAAK, IList<uint> EKMJMNDJLJF = null, IList<uint> HDIIMCLPDEI = null, bool HOLJOACHMPG = false, uint PLKBOOMIBFG = 0u)
	{
		if (CAPNJJLGAAK != 0)
		{
			LKMKOFHHHBD = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(CAPNJJLGAAK);
		}
		if (EKMJMNDJLJF != null && EKMJMNDJLJF.Count > 0)
		{
			PCKGGIMNNOC = new List<uint>(EKMJMNDJLJF);
		}
		else
		{
			PCKGGIMNNOC = new List<uint>(new uint[(LKMKOFHHHBD != null) ? LKMKOFHHHBD.CMNJFIHAGBM.Count : 4]);
		}
		EMAIKFJIFEG = PLKBOOMIBFG;
		MPCNKJNKGOL(CAPNJJLGAAK);
		OLEDCHBCNBE = HOLJOACHMPG;
		JCBGDJPAFKM(HDIIMCLPDEI);
	}

	public override bool Equals(object BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ != null && BPNAMLNEDMJ is HGMCBKNLAEM hGMCBKNLAEM)
		{
			bool flag = HOHEFNPLCLH == hGMCBKNLAEM.HOHEFNPLCLH;
			bool flag2 = BJBBGOFLBJE == hGMCBKNLAEM.BJBBGOFLBJE && JKCGCFFHCAE == hGMCBKNLAEM.JKCGCFFHCAE;
			bool flag3 = IBPBDPBPJGM.SequenceEqual(hGMCBKNLAEM.IBPBDPBPJGM);
			bool flag4 = HGKMKCNNNAO.SequenceEqual(hGMCBKNLAEM.HGKMKCNNNAO);
			bool flag5 = OLEDCHBCNBE == hGMCBKNLAEM.OLEDCHBCNBE;
			bool flag6 = PCKGGIMNNOC.SequenceEqual(hGMCBKNLAEM.PCKGGIMNNOC);
			bool flag7 = hGMCBKNLAEM.FLIBLCGJDEE == FLIBLCGJDEE;
			return flag & flag2 & flag3 & flag4 & flag5 & flag6 & flag7;
		}
		return false;
	}
}
