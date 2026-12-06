using System;
using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;

public static class HKKFOKILNDE
{
	private static Dictionary<NIBCPFBPOKA, NFECNCMMLNB> JILHKJEKLKK;

	public static void LIMLPLBENDJ(uint LBDGPDDJFGL, uint ODKBAMLOAGJ, Action NJLCLGLAEBM = null)
	{
		GJGFLHPKHMM.NOHOJLIKHEF lCHDHKPOFMB = new GJGFLHPKHMM.NOHOJLIKHEF
		{
			PIKMNGBLEDI = LBDGPDDJFGL,
			ODKBAMLOAGJ = ODKBAMLOAGJ,
			EIFKMDOCDCP = NJLCLGLAEBM
		};
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreDetachableFurnitureBuyHintDialog, lCHDHKPOFMB);
	}

	public static bool ECBLHHENBHI(PBLCBBPBEGJ OHOBGIGFMNL)
	{
		if (OHOBGIGFMNL == null)
		{
			return false;
		}
		if (BLCPNBFGHJL((NIBCPFBPOKA)OHOBGIGFMNL.DHGNJLHHIJN, out var BJNGHCLFJAL))
		{
			return BJNGHCLFJAL.ECBLHHENBHI(OHOBGIGFMNL);
		}
		return false;
	}

	static HKKFOKILNDE()
	{
		JILHKJEKLKK = new Dictionary<NIBCPFBPOKA, NFECNCMMLNB>
		{
			{
				NIBCPFBPOKA.Clothpartpush1,
				new KJMHFEOJLLN()
			},
			{
				NIBCPFBPOKA.Clothpartpush2,
				new ILHFNHFJBNH()
			},
			{
				NIBCPFBPOKA.Gachapush,
				new KKPNKOGPBCK()
			},
			{
				NIBCPFBPOKA.Exchangepush,
				new NJGFCJJGILN()
			},
			{
				NIBCPFBPOKA.Clothpartpush3,
				new EGBIDHIFBJE()
			},
			{
				NIBCPFBPOKA.Diyfurniture,
				new COKHMIPNHAN()
			}
		};
	}

	private static uint LONKJLFGMPD(uint LBDGPDDJFGL)
	{
		LDLDDKKCPLH lDLDDKKCPLH = Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(LBDGPDDJFGL);
		if (lDLDDKKCPLH == null)
		{
			return 0u;
		}
		if (lDLDDKKCPLH.HNBNOGKEIIL == null || lDLDDKKCPLH.HNBNOGKEIIL.Count != 1)
		{
			return 0u;
		}
		OIJFLKHENML oIJFLKHENML = HOMJKCMHFCE.OMFPOKKFHHO((uint)lDLDDKKCPLH.HNBNOGKEIIL.get_Item(0).IMJMMNPMIEH);
		if (oIJFLKHENML == null)
		{
			return 0u;
		}
		if ((long)oIJFLKHENML.PAPJDGEPNMB == 13)
		{
			return PLNOKHGIEKN.HFKGKBDACPP(LGKMAACCKOO.Costume, oIJFLKHENML.IHCHOJFOAAJ);
		}
		if ((long)oIJFLKHENML.PAPJDGEPNMB == 14)
		{
			uint num = PLNOKHGIEKN.HFKGKBDACPP(LGKMAACCKOO.ClothesPart, oIJFLKHENML.IHCHOJFOAAJ);
			HPFJCIFGOAF dataById = LKPKEOCIFAI.BBIJIEEAMLI.GetDataById(num);
			if (dataById == null)
			{
				return 0u;
			}
			return LKPKEOCIFAI.DCCJMOKCKND.GetDataById(dataById.KMCKMINCOFJ)?.KPADBLELODA ?? 0;
		}
		return 0u;
	}

	public static void HAJOGOCPIGE(uint LBDGPDDJFGL, Action NJLCLGLAEBM = null)
	{
		List<uint> list = new List<uint>();
		BKPINDMPNFA dataById = LKPKEOCIFAI.GHCBMHHGLJA.GetDataById(LBDGPDDJFGL, ignoreEmpty: true);
		if (dataById != null)
		{
			for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
			{
				PBLCBBPBEGJ dataById2 = LKPKEOCIFAI.PAIIPMKGOMA.GetDataById(dataById.BJHIGAPDGBP[i]);
				if (ECBLHHENBHI(dataById2))
				{
					list.Add(dataById2.IHCHOJFOAAJ);
				}
			}
		}
		if (list.Count != 0)
		{
			JKDHDBEMMLE.JIHPGFGGHOD lCHDHKPOFMB = new JKDHDBEMMLE.JIHPGFGGHOD
			{
				NPALODKAPKK = list,
				EIFKMDOCDCP = NJLCLGLAEBM
			};
			Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIStoreAppearancePartBuyHintDialog, lCHDHKPOFMB);
		}
	}

	public static bool IKKGEFPPECE(uint LBDGPDDJFGL)
	{
		if (LBDGPDDJFGL != 0)
		{
			int oNMNBCGFDLA = PGCDLFJOLEL.OOCOIBFDPPE($"GoodsRecommendTodayPush_{LBDGPDDJFGL}", 0);
			if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() <= DKPKAKAEJLO.EIJPPNMLCKK(oNMNBCGFDLA, 5, 0))
			{
				return false;
			}
		}
		return true;
	}

	public static bool FCJOMMBEOLL(uint LBDGPDDJFGL)
	{
		int oNMNBCGFDLA = PGCDLFJOLEL.OOCOIBFDPPE($"GoodsFurnitureRecommendToday_{LBDGPDDJFGL}", 0);
		if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() <= DKPKAKAEJLO.EIJPPNMLCKK(oNMNBCGFDLA, 5, 0))
		{
			return false;
		}
		return Singleton<OILGONAIODM>.Instance.ELPNKPBEDFN(LBDGPDDJFGL).JFJCAGEAKFK == 0;
	}

	private static bool BLCPNBFGHJL(NIBCPFBPOKA PAPJDGEPNMB, out NFECNCMMLNB BJNGHCLFJAL)
	{
		if (JILHKJEKLKK.TryGetValue(PAPJDGEPNMB, out BJNGHCLFJAL))
		{
			return true;
		}
		LoggerHelper.Error($"商品推荐类型（{PAPJDGEPNMB}）尚未实现！");
		return false;
	}

	public static void FPABOIDGCBN(uint LBDGPDDJFGL)
	{
		uint num = LONKJLFGMPD(LBDGPDDJFGL);
		if (num != 0)
		{
			uint iMBDBDFDNLH = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			PGCDLFJOLEL.JLMFMPLFJFL($"GoodsRecommendToday_{num}", (int)iMBDBDFDNLH);
		}
	}

	public static bool KPAENLPKAOF(uint LBDGPDDJFGL)
	{
		uint num = LONKJLFGMPD(LBDGPDDJFGL);
		if (num != 0)
		{
			int oNMNBCGFDLA = PGCDLFJOLEL.OOCOIBFDPPE($"GoodsRecommendToday_{num}", 0);
			if (DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD() <= DKPKAKAEJLO.EIJPPNMLCKK(oNMNBCGFDLA, 5, 0))
			{
				return false;
			}
		}
		BKPINDMPNFA dataById = LKPKEOCIFAI.GHCBMHHGLJA.GetDataById(LBDGPDDJFGL, ignoreEmpty: true);
		if (dataById != null)
		{
			for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
			{
				if (ECBLHHENBHI(LKPKEOCIFAI.PAIIPMKGOMA.GetDataById(dataById.BJHIGAPDGBP[i])))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static void AIOOENCEBAH(uint LBDGPDDJFGL)
	{
		if (LBDGPDDJFGL != 0)
		{
			uint iMBDBDFDNLH = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			PGCDLFJOLEL.JLMFMPLFJFL($"GoodsRecommendTodayPush_{LBDGPDDJFGL}", (int)iMBDBDFDNLH);
		}
	}

	public static void LHKHOGBANLM(uint LBDGPDDJFGL)
	{
		if (LBDGPDDJFGL != 0)
		{
			uint iMBDBDFDNLH = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
			PGCDLFJOLEL.JLMFMPLFJFL($"GoodsFurnitureRecommendToday_{LBDGPDDJFGL}", (int)iMBDBDFDNLH);
		}
	}

	public static void KKGLEBGLMLO(PBLCBBPBEGJ OHOBGIGFMNL)
	{
		if (OHOBGIGFMNL != null && BLCPNBFGHJL((NIBCPFBPOKA)OHOBGIGFMNL.DHGNJLHHIJN, out var BJNGHCLFJAL))
		{
			BJNGHCLFJAL.KKGLEBGLMLO(OHOBGIGFMNL);
		}
	}
}
