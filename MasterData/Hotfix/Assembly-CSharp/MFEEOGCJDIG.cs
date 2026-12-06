using System;
using System.Collections.Generic;
using GF.DarKov.StoryRange;
using UnityEngine;

public static class MFEEOGCJDIG
{
	private sealed class HHPMKMHFPCM : KOBDBDHMMAP
	{
		public HashSet<GAOIAFMJJNA> NLNCLPNFFIP
		{
			get
			{
				/*Error: Read out of bounds.*/;
			}
		}

		public BNLDIHEGMIB FJABCJPEOOM()
		{
			/*Error: Read out of bounds.*/;
		}

		public void JFDNGNLAPGA(in List<NOIBENINIII> EFNMHDGBFLO)
		{
			if (!FPDDDPJFCOH)
			{
				JPDHHAOFAON.IMEHFOJFKKB.OKLKJLAPMGP(Time.deltaTime, POBIFGHFPIG());
			}
		}

		private void MDBDNPFCHJA(in List<NOIBENINIII> EFNMHDGBFLO)
		{
			JFDNGNLAPGA(in EFNMHDGBFLO);
		}

		void KOBDBDHMMAP.JFDNGNLAPGA(in List<NOIBENINIII> EFNMHDGBFLO)
		{
			//ILSpy generated this explicit interface implementation from .override directive in MDBDNPFCHJA
			this.MDBDNPFCHJA(in EFNMHDGBFLO);
		}

		public HHPMKMHFPCM()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private static readonly Dictionary<uint, OPCHFHAJDCI> PCGCBIFGDCF = new Dictionary<uint, OPCHFHAJDCI>(4);

	private static readonly List<uint> PCIFFJPHABN = new List<uint>(4);

	private static readonly HHPMKMHFPCM JCHMDFLIJAF = new HHPMKMHFPCM();

	private static PNFIPJOHGPC HFGFMGGLFJN;

	private static int JPIOINNGEMM;

	private static OIAIBIKPDDB DAKGGOMMBMA;

	internal static bool FPDDDPJFCOH;

	internal static OIAIBIKPDDB DKLPJMNLBPA => DAKGGOMMBMA ?? (DAKGGOMMBMA = new OIAIBIKPDDB());

	public static bool CPHCKPEJOIO
	{
		get
		{
			if (DAKGGOMMBMA != null)
			{
				return DAKGGOMMBMA.CPHCKPEJOIO;
			}
			return false;
		}
	}

	public static event Action<uint, bool> PBPDEONDEFH;

	private static JIBFEDKNCFB BGMHHENLJEA(float DBJCEEIGCEO, float DGCLBOMPMEE)
	{
		JIBFEDKNCFB result = JIBFEDKNCFB.EPBGECLOGCC();
		result.GJLIHAJEGHC = DBJCEEIGCEO;
		result.CPCMMLIGENA = ((DGCLBOMPMEE > 0f) ? DGCLBOMPMEE : (DBJCEEIGCEO * 0.6f));
		return result;
	}

	private static OPCHFHAJDCI GHBNPAECJPI(object AGFOOEIJDHF, uint JJHIEGJDPCP, in JIBFEDKNCFB ELNIHDCOLPJ)
	{
		if (!JLIHDOMFLJA(JJHIEGJDPCP, in ELNIHDCOLPJ))
		{
			return null;
		}
		if (!PCGCBIFGDCF.TryGetValue(JJHIEGJDPCP, out var value))
		{
			value = new OPCHFHAJDCI(AGFOOEIJDHF, JJHIEGJDPCP, in ELNIHDCOLPJ);
			PCGCBIFGDCF.Add(JJHIEGJDPCP, value);
		}
		else
		{
			value.NNJELAHPNIH = ELNIHDCOLPJ;
		}
		value.MNLECGOPEDO();
		MEEDOPHFFIA();
		DarKovStoryRangeWatchdog.NGHCOKBEAEJ();
		return value;
	}

	internal static bool ILLIIPANEOH(uint JJHIEGJDPCP)
	{
		if (!PCGCBIFGDCF.TryGetValue(JJHIEGJDPCP, out var value))
		{
			return false;
		}
		value.JEKKLONAJKK = false;
		bool num = PCIFFJPHABN.Count > 0 && PCIFFJPHABN.get_Item(PCIFFJPHABN.Count - 1) == JJHIEGJDPCP;
		PCIFFJPHABN.Remove(JJHIEGJDPCP);
		if (num)
		{
			OCPHEJFKGNA(value, POBIFGHFPIG());
		}
		else
		{
			value.LJKCEOMAKPP();
		}
		return true;
	}

	public static void NGGLAMKBOAJ()
	{
		JPDHHAOFAON.IMEHFOJFKKB.CMKIGLIABKK();
		HNIEMNKGGAO();
		ONNIAJEKIOP.EHFKFFCJLNO();
		KKEOKEBKONI.NIJCKENBIHJ();
		PBPDEONDEFH = null;
		HFGFMGGLFJN = null;
		JPIOINNGEMM = 0;
	}

	internal static bool JHPBPHNNDNB(uint JJHIEGJDPCP)
	{
		if (!PCGCBIFGDCF.TryGetValue(JJHIEGJDPCP, out var value))
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[StoryRange] enable unknown key={JJHIEGJDPCP}");
			return false;
		}
		if (PCIFFJPHABN.Count > 0 && PCIFFJPHABN.get_Item(PCIFFJPHABN.Count - 1) == JJHIEGJDPCP)
		{
			value.JEKKLONAJKK = true;
			value.GBAFNLNLGGD();
			return true;
		}
		OPCHFHAJDCI jAGKPAKOBMO = POBIFGHFPIG();
		PCIFFJPHABN.Remove(JJHIEGJDPCP);
		PCIFFJPHABN.Add(JJHIEGJDPCP);
		value.JEKKLONAJKK = true;
		OCPHEJFKGNA(jAGKPAKOBMO, value);
		return true;
	}

	public static bool HBADCEFODGB(object AGFOOEIJDHF, uint JJHIEGJDPCP, Vector3 OEKBDIEELED, in JIBFEDKNCFB ELNIHDCOLPJ)
	{
		OPCHFHAJDCI oPCHFHAJDCI = GHBNPAECJPI(AGFOOEIJDHF, JJHIEGJDPCP, in ELNIHDCOLPJ);
		if (oPCHFHAJDCI == null)
		{
			return false;
		}
		oPCHFHAJDCI.BCFDGEGLHOO(OEKBDIEELED);
		JHPBPHNNDNB(JJHIEGJDPCP);
		return true;
	}

	public static bool OHABDMHGPGM(object AGFOOEIJDHF, uint JJHIEGJDPCP, Vector3 OEKBDIEELED, Quaternion LLKOLAIIBDB, Vector3 MICLJJNHJEA, float CGLGEOEAIBH = 1f)
	{
		OPCHFHAJDCI oPCHFHAJDCI = MCFLECHKGAN(AGFOOEIJDHF, JJHIEGJDPCP, MICLJJNHJEA, CGLGEOEAIBH);
		if (oPCHFHAJDCI == null)
		{
			return false;
		}
		oPCHFHAJDCI.BCFDGEGLHOO(OEKBDIEELED);
		oPCHFHAJDCI.EEKPOKFMFIJ(MICLJJNHJEA, LLKOLAIIBDB, CGLGEOEAIBH);
		JHPBPHNNDNB(JJHIEGJDPCP);
		return true;
	}

	public static bool FPNPPHIPMGF(uint JJHIEGJDPCP, bool ECACABAAFDJ)
	{
		if (!ECACABAAFDJ)
		{
			return ILLIIPANEOH(JJHIEGJDPCP);
		}
		return JHPBPHNNDNB(JJHIEGJDPCP);
	}

	internal static void MEEDOPHFFIA()
	{
		if (PCGCBIFGDCF.Count == 0)
		{
			return;
		}
		PNFIPJOHGPC pNFIPJOHGPC = DMAIBPDOCDD.FDBKGLOJOMP?.OACLLBBOHCP<PNFIPJOHGPC>();
		if (pNFIPJOHGPC == null)
		{
			JPIOINNGEMM++;
			if (JPIOINNGEMM == 600)
			{
				ICGIBJMKKJL.HCACLDKOOCC("[StoryRange] host attach failed: AutoInteractionSystem unavailable (机制不会 tick)");
			}
		}
		else if (pNFIPJOHGPC != HFGFMGGLFJN)
		{
			pNFIPJOHGPC.PJOLDGINECL(JCHMDFLIJAF);
			if (HFGFMGGLFJN != null)
			{
				IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Story);
			}
			HFGFMGGLFJN = pNFIPJOHGPC;
			JPIOINNGEMM = 0;
		}
	}

	internal static bool EJLEKPLJLPD(uint JJHIEGJDPCP)
	{
		if (!PCGCBIFGDCF.TryGetValue(JJHIEGJDPCP, out var value))
		{
			return false;
		}
		value.HDGKINHCLNP = 0;
		value.LEIDNHDEHGJ = 0;
		value.AAMOKIDNHEK = 0f;
		return true;
	}

	public static void PDGGADDEDAF(object AGFOOEIJDHF)
	{
		if (AGFOOEIJDHF == null)
		{
			return;
		}
		List<uint> list = new List<uint>();
		foreach (KeyValuePair<uint, OPCHFHAJDCI> item in PCGCBIFGDCF)
		{
			if (item.Value.GIHKAGKCKEL == AGFOOEIJDHF)
			{
				list.Add(item.Key);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			GNCHLMIOCBK(list.get_Item(i));
		}
	}

	public static bool OHABDMHGPGM(object AGFOOEIJDHF, uint JJHIEGJDPCP, Vector3 OEKBDIEELED, Quaternion LLKOLAIIBDB, Vector3 MICLJJNHJEA, Vector3 FBEJPLDGOGK, float CGLGEOEAIBH = 1f)
	{
		OPCHFHAJDCI oPCHFHAJDCI = MCFLECHKGAN(AGFOOEIJDHF, JJHIEGJDPCP, MICLJJNHJEA, CGLGEOEAIBH);
		if (oPCHFHAJDCI == null)
		{
			return false;
		}
		oPCHFHAJDCI.BCFDGEGLHOO(OEKBDIEELED);
		oPCHFHAJDCI.EEKPOKFMFIJ(MICLJJNHJEA, LLKOLAIIBDB, CGLGEOEAIBH, FBEJPLDGOGK);
		JHPBPHNNDNB(JJHIEGJDPCP);
		return true;
	}

	public static bool MFNCJNIONEO(object AGFOOEIJDHF, uint JJHIEGJDPCP, uint OPKGGMEDAML, in JIBFEDKNCFB ELNIHDCOLPJ)
	{
		OPCHFHAJDCI oPCHFHAJDCI = GHBNPAECJPI(AGFOOEIJDHF, JJHIEGJDPCP, in ELNIHDCOLPJ);
		if (oPCHFHAJDCI == null)
		{
			return false;
		}
		oPCHFHAJDCI.IONMGKDACKH(OPKGGMEDAML);
		JHPBPHNNDNB(JJHIEGJDPCP);
		return true;
	}

	private static OPCHFHAJDCI POBIFGHFPIG()
	{
		for (int num = PCIFFJPHABN.Count - 1; num >= 0; num--)
		{
			if (PCGCBIFGDCF.TryGetValue(PCIFFJPHABN.get_Item(num), out var value) && value.JEKKLONAJKK)
			{
				return value;
			}
		}
		return null;
	}

	public static void HNIEMNKGGAO()
	{
		OPCHFHAJDCI oPCHFHAJDCI = POBIFGHFPIG();
		foreach (KeyValuePair<uint, OPCHFHAJDCI> item in PCGCBIFGDCF)
		{
			item.Value.JEKKLONAJKK = false;
			item.Value.LJKCEOMAKPP();
		}
		PCGCBIFGDCF.Clear();
		PCIFFJPHABN.Clear();
		if (oPCHFHAJDCI != null)
		{
			JPDHHAOFAON.IMEHFOJFKKB.CMDIPCEEPHO("session", NHKNMOJMJPP: false);
		}
		DAKGGOMMBMA?.KGMHJINBNED();
	}

	internal static void GCADDGHPOKF(List<OPCHFHAJDCI> PLDNADKNAIA)
	{
		if (PLDNADKNAIA == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, OPCHFHAJDCI> item in PCGCBIFGDCF)
		{
			PLDNADKNAIA.Add(item.Value);
		}
	}

	private static void OCPHEJFKGNA(OPCHFHAJDCI JAGKPAKOBMO, OPCHFHAJDCI EIAIOALIFPP)
	{
		JAGKPAKOBMO?.LJKCEOMAKPP();
		if (EIAIOALIFPP != null)
		{
			EIAIOALIFPP.LFNEFACOCFA();
			NOIBENINIII nOIBENINIII = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL;
			if (nOIBENINIII != null)
			{
				EIAIOALIFPP.GLGCEOLENGP(nOIBENINIII.COAJIAIFHLN.NNIKPDKALCI);
			}
		}
	}

	public static bool NFEDFLIPPJJ(object AGFOOEIJDHF, uint JJHIEGJDPCP, Vector3 OEKBDIEELED, Quaternion LLKOLAIIBDB, Vector3 MICLJJNHJEA, Vector3 CBPMPKEOGPA, float CGLGEOEAIBH = 1f)
	{
		OPCHFHAJDCI oPCHFHAJDCI = MCFLECHKGAN(AGFOOEIJDHF, JJHIEGJDPCP, MICLJJNHJEA, CGLGEOEAIBH);
		if (oPCHFHAJDCI == null)
		{
			return false;
		}
		Vector3 vector = Quaternion.Inverse(LLKOLAIIBDB) * (CBPMPKEOGPA - OEKBDIEELED);
		vector.y = 0f;
		Vector3 fBEJPLDGOGK;
		if (vector.sqrMagnitude <= 0.0001f)
		{
			fBEJPLDGOGK = -(LLKOLAIIBDB * Vector3.forward);
		}
		else
		{
			float num = Mathf.Max(Mathf.Abs(MICLJJNHJEA.x) * 0.5f, 0.0001f);
			float num2 = Mathf.Max(Mathf.Abs(MICLJJNHJEA.z) * 0.5f, 0.0001f);
			float num3 = Mathf.Abs(vector.x) / num;
			float num4 = Mathf.Abs(vector.z) / num2;
			Vector3 vector2;
			if (num3 >= num4)
			{
				vector2 = ((vector.x >= 0f) ? Vector3.right : Vector3.left);
			}
			else
			{
				vector2 = ((vector.z >= 0f) ? Vector3.forward : Vector3.back);
			}
			fBEJPLDGOGK = LLKOLAIIBDB * vector2;
		}
		fBEJPLDGOGK.y = 0f;
		oPCHFHAJDCI.BCFDGEGLHOO(OEKBDIEELED);
		oPCHFHAJDCI.EEKPOKFMFIJ(MICLJJNHJEA, LLKOLAIIBDB, CGLGEOEAIBH, fBEJPLDGOGK);
		JHPBPHNNDNB(JJHIEGJDPCP);
		return true;
	}

	public static void GNCHLMIOCBK(uint JJHIEGJDPCP)
	{
		ILLIIPANEOH(JJHIEGJDPCP);
		PCGCBIFGDCF.Remove(JJHIEGJDPCP);
	}

	public static bool FEGHMOABNDB(object AGFOOEIJDHF, uint JJHIEGJDPCP, Transform PAHPBBBPIBC, float DBJCEEIGCEO, float DGCLBOMPMEE = 0f)
	{
		return HBADCEFODGB(AGFOOEIJDHF, JJHIEGJDPCP, PAHPBBBPIBC, BGMHHENLJEA(DBJCEEIGCEO, DGCLBOMPMEE));
	}

	public static bool FEGHMOABNDB(object AGFOOEIJDHF, uint JJHIEGJDPCP, Vector3 OEKBDIEELED, float DBJCEEIGCEO, float DGCLBOMPMEE = 0f)
	{
		return HBADCEFODGB(AGFOOEIJDHF, JJHIEGJDPCP, OEKBDIEELED, BGMHHENLJEA(DBJCEEIGCEO, DGCLBOMPMEE));
	}

	internal static bool OPBBDIBIIOE(uint JJHIEGJDPCP, out string EFAOABPGIJN)
	{
		EFAOABPGIJN = string.Empty;
		if (!PCGCBIFGDCF.TryGetValue(JJHIEGJDPCP, out var value))
		{
			return false;
		}
		EFAOABPGIJN = value.EDCJICJLMJO(Time.unscaledTime);
		return true;
	}

	public static bool HBLBGNMHDND(uint JJHIEGJDPCP)
	{
		OPCHFHAJDCI oPCHFHAJDCI = JPDHHAOFAON.IMEHFOJFKKB.AKHAHPHLCPN;
		if (CPHCKPEJOIO && oPCHFHAJDCI != null)
		{
			return oPCHFHAJDCI.OMLJOLDNBOE == JJHIEGJDPCP;
		}
		return false;
	}

	internal static string DOIDMMLBOFG()
	{
		OPCHFHAJDCI oPCHFHAJDCI = POBIFGHFPIG();
		return string.Format("zones={0} stackTop={1} bypassAll={2}\n", PCGCBIFGDCF.Count, (oPCHFHAJDCI != null) ? oPCHFHAJDCI.OMLJOLDNBOE.ToString() : "-", FPDDDPJFCOH) + "zone: " + ((oPCHFHAJDCI != null) ? oPCHFHAJDCI.EDCJICJLMJO(Time.unscaledTime) : "-") + "\ntakeover: " + DKLPJMNLBPA.KBDOGMLBANG() + "\ndirector: " + JPDHHAOFAON.IMEHFOJFKKB.EDCJICJLMJO();
	}

	public static bool HBADCEFODGB(object AGFOOEIJDHF, uint JJHIEGJDPCP, Transform PAHPBBBPIBC, in JIBFEDKNCFB ELNIHDCOLPJ)
	{
		if (PAHPBBBPIBC == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[StoryRange] register key={JJHIEGJDPCP} follow transform is null");
			return false;
		}
		OPCHFHAJDCI oPCHFHAJDCI = GHBNPAECJPI(AGFOOEIJDHF, JJHIEGJDPCP, in ELNIHDCOLPJ);
		if (oPCHFHAJDCI == null)
		{
			return false;
		}
		oPCHFHAJDCI.BCFDGEGLHOO(PAHPBBBPIBC);
		JHPBPHNNDNB(JJHIEGJDPCP);
		return true;
	}

	private static OPCHFHAJDCI MCFLECHKGAN(object AGFOOEIJDHF, uint JJHIEGJDPCP, Vector3 MICLJJNHJEA, float CGLGEOEAIBH)
	{
		if (MICLJJNHJEA.x <= 0.1f || MICLJJNHJEA.y <= 0.1f || MICLJJNHJEA.z <= 0.1f || MICLJJNHJEA.x > 2000f || MICLJJNHJEA.z > 2000f)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[StoryRange] registerBox key={JJHIEGJDPCP} 尺寸非法({MICLJJNHJEA.x}x{MICLJJNHJEA.y}x{MICLJJNHJEA.z}),单位一律米");
			return null;
		}
		if (CGLGEOEAIBH <= 0.3f || CGLGEOEAIBH > 50f)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[StoryRange] registerBox key={JJHIEGJDPCP} returnMargin 非法({CGLGEOEAIBH})," + $"须 >{0.3f} 且 <=50");
			return null;
		}
		if (!PCGCBIFGDCF.TryGetValue(JJHIEGJDPCP, out var value))
		{
			value = new OPCHFHAJDCI(AGFOOEIJDHF, JJHIEGJDPCP, JIBFEDKNCFB.EPBGECLOGCC());
			PCGCBIFGDCF.Add(JJHIEGJDPCP, value);
		}
		MEEDOPHFFIA();
		DarKovStoryRangeWatchdog.NGHCOKBEAEJ();
		return value;
	}

	private static bool JLIHDOMFLJA(uint JJHIEGJDPCP, in JIBFEDKNCFB ELNIHDCOLPJ)
	{
		if (ELNIHDCOLPJ.GJLIHAJEGHC <= 0f)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[StoryRange] register key={JJHIEGJDPCP} 参数非法: 须 R1>0 (r1={ELNIHDCOLPJ.GJLIHAJEGHC})");
			return false;
		}
		if (ELNIHDCOLPJ.CPCMMLIGENA <= 0f || ELNIHDCOLPJ.CPCMMLIGENA > ELNIHDCOLPJ.GJLIHAJEGHC * 0.85f)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[StoryRange] register key={JJHIEGJDPCP} 参数非法: 须 0<ReturnRadius<={0.85f}×R1");
			return false;
		}
		if (ELNIHDCOLPJ.CPCMMLIGENA + 0.3f > ELNIHDCOLPJ.GJLIHAJEGHC - 0.5f)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[StoryRange] register key={JJHIEGJDPCP} 参数非法: 须 ReturnRadius+{0.3f}" + $" <= R1-{0.5f}(当前 r1={ELNIHDCOLPJ.GJLIHAJEGHC} ret={ELNIHDCOLPJ.CPCMMLIGENA},会导致到位后仍判在圈外)");
			return false;
		}
		if (ELNIHDCOLPJ.GJLIHAJEGHC > 2000f)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[StoryRange] register key={JJHIEGJDPCP} 半径量级异常({ELNIHDCOLPJ.GJLIHAJEGHC}), 疑似传了厘米(机制层一律米)");
			return false;
		}
		return true;
	}

	public static bool OHABDMHGPGM(object AGFOOEIJDHF, uint JJHIEGJDPCP, Transform PAHPBBBPIBC, Vector3 MICLJJNHJEA, float CGLGEOEAIBH = 1f)
	{
		if (PAHPBBBPIBC == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC($"[StoryRange] registerBox key={JJHIEGJDPCP} follow transform is null");
			return false;
		}
		OPCHFHAJDCI oPCHFHAJDCI = MCFLECHKGAN(AGFOOEIJDHF, JJHIEGJDPCP, MICLJJNHJEA, CGLGEOEAIBH);
		if (oPCHFHAJDCI == null)
		{
			return false;
		}
		oPCHFHAJDCI.BCFDGEGLHOO(PAHPBBBPIBC);
		oPCHFHAJDCI.EEKPOKFMFIJ(MICLJJNHJEA, PAHPBBBPIBC.rotation, CGLGEOEAIBH);
		JHPBPHNNDNB(JJHIEGJDPCP);
		return true;
	}

	public static bool JCDDKADLIDL(object AGFOOEIJDHF, uint JJHIEGJDPCP, uint OPKGGMEDAML, float DBJCEEIGCEO, float DGCLBOMPMEE = 0f)
	{
		return MFNCJNIONEO(AGFOOEIJDHF, JJHIEGJDPCP, OPKGGMEDAML, BGMHHENLJEA(DBJCEEIGCEO, DGCLBOMPMEE));
	}

	internal static void PAHJAKLLHAL(uint JJHIEGJDPCP, bool DMABCFMOFHP)
	{
		try
		{
			PBPDEONDEFH?.Invoke(JJHIEGJDPCP, DMABCFMOFHP);
		}
		catch (Exception ex)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[StoryRange] ReturnFinished handler exception: " + ex.Message);
		}
	}
}
