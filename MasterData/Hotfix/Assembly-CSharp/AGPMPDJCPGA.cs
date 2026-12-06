using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public class AGPMPDJCPGA
{
	private Dictionary<uint, JPDGKEBIBIF> EGAIGOOFGAF = new Dictionary<uint, JPDGKEBIBIF>();

	private Dictionary<uint, bool> PGBOHKKFPBL = new Dictionary<uint, bool>();

	private bool HJKKMHAPLAN;

	private int KOBIBDLPDPG;

	private AJKNCHEJGEA NNPHKLFJIOC;

	public void IMPHIKGPAIN()
	{
		PGBOHKKFPBL.Clear();
		MGGLAEHOMCD dataById = LKPKEOCIFAI.JILIAMFKOBH.GetDataById(1L);
		if (dataById == null)
		{
			return;
		}
		List<uint> list = new List<uint>();
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			list.Clear();
			AJPIGLEMODD.LIKBPIJNBPP(dataById.BJHIGAPDGBP[i], list);
			foreach (uint item in list)
			{
				if (!PGBOHKKFPBL.ContainsKey(item))
				{
					PGBOHKKFPBL.Add(item, value: true);
				}
			}
		}
		HJKKMHAPLAN = true;
	}

	public bool LNHBGBEAHIP(uint LBDGPDDJFGL)
	{
		if (EGAIGOOFGAF.TryGetValue(LBDGPDDJFGL, out var value))
		{
			return value.JGOFOKFGDKI;
		}
		return false;
	}

	public void FKCFODHCLFA(uint LBDGPDDJFGL, bool BBIDFCCAKMM)
	{
		if (!EGAIGOOFGAF.TryGetValue(LBDGPDDJFGL, out var value))
		{
			value = new JPDGKEBIBIF
			{
				LBDGPDDJFGL = LBDGPDDJFGL,
				JGOFOKFGDKI = BBIDFCCAKMM
			};
			EGAIGOOFGAF.Add(LBDGPDDJFGL, value);
		}
		EGMGMDELJJN(LBDGPDDJFGL);
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Store/WishList");
	}

	public void DOHDINJABKO()
	{
		Singleton<EDKIFPKEJCF>.Instance.BPPPLLEIOLJ("Main/Store/WishList");
	}

	private int HOHMBMLJFGH(MFIGHDBBMCJ CBJNHMPKKCN)
	{
		foreach (KeyValuePair<uint, JPDGKEBIBIF> item in EGAIGOOFGAF)
		{
			if (JLPJOPBJMFJ(item.Value.LBDGPDDJFGL) && NFKHEHNIKDF(item.Key))
			{
				return 1;
			}
		}
		return 0;
	}

	public void DHANMJGGAFN()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1136u, KOCLFFMLJEA);
	}

	public void NIJCKENBIHJ()
	{
		PCIKKIOHMNI();
		HJKKMHAPLAN = false;
		EGAIGOOFGAF.Clear();
		PGBOHKKFPBL.Clear();
		Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Store/WishList");
	}

	private void EGMGMDELJJN()
	{
		int num = 0;
		foreach (KeyValuePair<uint, JPDGKEBIBIF> item in EGAIGOOFGAF)
		{
			int num2 = AJPIGLEMODD.LAIKHDFKOJI(item.Value.LBDGPDDJFGL);
			if (num2 > 0)
			{
				num = ((num > 0) ? Mathf.Min(num2, num) : num2);
			}
		}
		if (num > 0)
		{
			DEFEKKEHDBE(num);
		}
	}

	private void DEFEKKEHDBE(int MKIFCLNNKBI)
	{
		if (KOBIBDLPDPG > 0 && MKIFCLNNKBI >= KOBIBDLPDPG)
		{
			return;
		}
		int num = (int)DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		KOBIBDLPDPG = MKIFCLNNKBI;
		if (KOBIBDLPDPG > num)
		{
			if (NNPHKLFJIOC != null && !NNPHKLFJIOC.LLLONELJNAG)
			{
				NNPHKLFJIOC.ACKDNDALPJL(KOBIBDLPDPG - num);
			}
			else
			{
				NNPHKLFJIOC = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(KOBIBDLPDPG - num, MFFLBJADBFF);
			}
		}
	}

	private void EGMGMDELJJN(uint LBDGPDDJFGL)
	{
		int num = AJPIGLEMODD.LAIKHDFKOJI(LBDGPDDJFGL);
		if (num > 0)
		{
			DEFEKKEHDBE(num);
		}
	}

	public void JMFBCPBILII(uint LBDGPDDJFGL, int ONMNBCGFDLA)
	{
		if (Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(LBDGPDDJFGL) != null)
		{
			PGCDLFJOLEL.JLMFMPLFJFL("StoreWishList_Goods_{0}", ONMNBCGFDLA, LBDGPDDJFGL);
			Singleton<EDKIFPKEJCF>.Instance.EFNKABBDJLN("Main/Store/WishList");
		}
	}

	public void HALAJBJOJPG(uint LBDGPDDJFGL)
	{
		if (EGAIGOOFGAF.ContainsKey(LBDGPDDJFGL))
		{
			EGAIGOOFGAF.Remove(LBDGPDDJFGL);
			JMFBCPBILII(LBDGPDDJFGL, 0);
			EGMGMDELJJN();
		}
	}

	public void KLNGCBNGNEI(uint LBDGPDDJFGL, bool BBIDFCCAKMM)
	{
		if (EGAIGOOFGAF.TryGetValue(LBDGPDDJFGL, out var value))
		{
			value.JGOFOKFGDKI = BBIDFCCAKMM;
			EGAIGOOFGAF.set_Item(LBDGPDDJFGL, value);
		}
	}

	public bool MPCIEECNKCH(uint MGAFECDCLGH)
	{
		if (!HJKKMHAPLAN)
		{
			IMPHIKGPAIN();
		}
		return PGBOHKKFPBL.ContainsKey(MGAFECDCLGH);
	}

	public bool NDKHDOPPELK(uint LBDGPDDJFGL)
	{
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(LBDGPDDJFGL);
		if ((lDLDDKKCPLH.NGIAOPAAMNG() || lDLDDKKCPLH.NABCGPPIHOL()) && lDLDDKKCPLH.LIEJAKDPGMJ == 0)
		{
			return false;
		}
		if (!lDLDDKKCPLH.NHNONCOPGKP)
		{
			return false;
		}
		return EGAIGOOFGAF.ContainsKey(LBDGPDDJFGL);
	}

	private void MFFLBJADBFF(object NAPOICNDPCB)
	{
		PCIKKIOHMNI();
		LLPEHDIOHNN();
		EGMGMDELJJN();
	}

	public void PMLDIIGMKLI()
	{
		Singleton<EDKIFPKEJCF>.Instance.HBADCEFODGB("Main/Store/WishList", HOHMBMLJFGH);
	}

	public bool JLPJOPBJMFJ(uint LBDGPDDJFGL)
	{
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(LBDGPDDJFGL);
		if (lDLDDKKCPLH == null)
		{
			return false;
		}
		if (lDLDDKKCPLH.GENMNOEKGOE())
		{
			return false;
		}
		KHLHEMECDPM kHLHEMECDPM = lDLDDKKCPLH.MLJBDOFEPOG;
		if (!kHLHEMECDPM.LAGNDCAIEBK)
		{
			return false;
		}
		if ((lDLDDKKCPLH.NGIAOPAAMNG() || lDLDDKKCPLH.NABCGPPIHOL()) && lDLDDKKCPLH.LIEJAKDPGMJ == 0)
		{
			return false;
		}
		return MPCIEECNKCH(kHLHEMECDPM.LCHEENAAGGA);
	}

	public void LLPEHDIOHNN()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0007: Stack underflow*/ > checked(/*Error near IL_0002: Stack underflow*/ * 4))
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Invalid metadata token for ldtoken instruction.*/;
	}

	private void KOCLFFMLJEA(DNJBEJGCEKM IHIJNGMLPPK)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0007: Stack underflow*/ > checked(/*Error near IL_0002: Stack underflow*/ * 4))
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Invalid metadata token for ldtoken instruction.*/;
	}

	public bool NFKHEHNIKDF(uint LBDGPDDJFGL)
	{
		if (!EGAIGOOFGAF.ContainsKey(LBDGPDDJFGL))
		{
			return false;
		}
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(LBDGPDDJFGL);
		if (lDLDDKKCPLH == null)
		{
			return false;
		}
		if (lDLDDKKCPLH.NGIAOPAAMNG() || lDLDDKKCPLH.NABCGPPIHOL())
		{
			return false;
		}
		int num = PGCDLFJOLEL.OOCOIBFDPPE("StoreWishList_Goods_{0}", 0, LBDGPDDJFGL);
		int num2 = AJPIGLEMODD.FFCDIJCNADB(LBDGPDDJFGL, num);
		if (num2 <= 0)
		{
			return num <= 0;
		}
		return DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() >= num2;
	}

	public void LPGHBBNLIFA()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(1136u, KOCLFFMLJEA);
	}

	private void PCIKKIOHMNI()
	{
		if (NNPHKLFJIOC != null)
		{
			NNPHKLFJIOC.OFCHJEBIIKP();
			NNPHKLFJIOC = null;
		}
		KOBIBDLPDPG = 0;
	}
}
