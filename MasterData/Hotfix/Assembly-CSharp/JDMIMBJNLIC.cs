using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using LogEngine;

public class JDMIMBJNLIC : global::IDMLPJNFGGC<JDMIMBJNLIC>
{
	private Dictionary<uint, PACCHJCAPGC> NEOCFFNOFAE = new Dictionary<uint, PACCHJCAPGC>();

	private AJKNCHEJGEA DKMMIGFOINO;

	public void IAKDENPPMJK(PIGMFBHPEEB FJIJPJEHALB)
	{
		if (FJIJPJEHALB.IBNEOLOMHOO != null)
		{
			MDLFJBIADIC(FJIJPJEHALB.IBNEOLOMHOO, out var DMLAAAJAFLL);
			NEOCFFNOFAE.set_Item(FJIJPJEHALB.IBNEOLOMHOO.KPHCPDGPJBC, DMLAAAJAFLL);
			LPMJBJNIIGE();
		}
	}

	public override void PDMONGPIPCG()
	{
	}

	public override uint FIHBBJAHPIM(uint BBADBPKMNDA)
	{
		if (!NEOCFFNOFAE.ContainsKey(BBADBPKMNDA))
		{
			return 0u;
		}
		if (!NEOCFFNOFAE.get_Item(BBADBPKMNDA).LJCEALKDKJM)
		{
			return 0u;
		}
		if (EAGFAKDGFOP(BBADBPKMNDA).Count > 0)
		{
			return 1u;
		}
		return 0u;
	}

	public void IHCCKLIFPHB(HJPGDDPEJNC FJIJPJEHALB)
	{
		if (FJIJPJEHALB.IBNEOLOMHOO != null)
		{
			MDLFJBIADIC(FJIJPJEHALB.IBNEOLOMHOO, out var DMLAAAJAFLL);
			NEOCFFNOFAE.set_Item(FJIJPJEHALB.IBNEOLOMHOO.KPHCPDGPJBC, DMLAAAJAFLL);
			Singleton<MessageSystemEx>.Instance.SendMessage(41901u, DMLAAAJAFLL.JDOAEINPJFL);
			LPMJBJNIIGE();
		}
	}

	public void MDLFJBIADIC(KJDLJBOAOMB KGOOGNOKEMN, out PACCHJCAPGC DMLAAAJAFLL)
	{
		if (KGOOGNOKEMN == null)
		{
			DMLAAAJAFLL = default;
			return;
		}
		DMLAAAJAFLL = new PACCHJCAPGC
		{
			JDOAEINPJFL = KGOOGNOKEMN.KPHCPDGPJBC,
			LAIJEIBBCJJ = KGOOGNOKEMN.GLHNEJNJLLF,
			DCEJJCOJBAJ = KGOOGNOKEMN.FKJCJHLMCNN,
			LJCEALKDKJM = (KGOOGNOKEMN.ELJGMONODGL == PCJJHLAGAKH.Paid),
			MNNBHMEABKD = new HashSet<uint>()
		};
		for (int i = 0; i < KGOOGNOKEMN.LPAINCEDFNM.Count; i++)
		{
			if (KGOOGNOKEMN.LPAINCEDFNM[i].BFNMHCFDELN != KJJFHECEECF.NotClaimed)
			{
				DMLAAAJAFLL.MNNBHMEABKD.Add(KGOOGNOKEMN.LPAINCEDFNM[i].PCILPNCKCPP);
			}
		}
	}

	public override void NNMHNLKPCHP()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JFHABLNJCCO>(AFKDMDMGOAJ.MsgScActivityPaidSigninGetInfo, BLFKFDHDBIJ);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<HJPGDDPEJNC>(AFKDMDMGOAJ.MsgScActivityPaidSigninCheckin, IHCCKLIFPHB);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<JCDAAGDOBFL>(AFKDMDMGOAJ.MsgScActivityPaidSigninClaimReward, KNOJNDIEPFL);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<PIGMFBHPEEB>(AFKDMDMGOAJ.MsgScActivityPaidSigninClaimAllRewards, IAKDENPPMJK);
	}

	public uint AHGGPNEPCHM(uint JDOAEINPJFL)
	{
		if (!NEOCFFNOFAE.ContainsKey(JDOAEINPJFL))
		{
			return 0u;
		}
		return NEOCFFNOFAE.get_Item(JDOAEINPJFL).LAIJEIBBCJJ;
	}

	public override void PLHFJANIKPL()
	{
		if (DKMMIGFOINO != null)
		{
			DKMMIGFOINO.OFCHJEBIIKP();
			DKMMIGFOINO = null;
		}
		DKMMIGFOINO = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(3f, (object BPHHALPPCME) =>
		{
			FCJANODCMOJ();
		});
	}

	public override void HIEEPMPIBJD()
	{
		if (DKMMIGFOINO != null)
		{
			DKMMIGFOINO.OFCHJEBIIKP();
			DKMMIGFOINO = null;
		}
		NEOCFFNOFAE.Clear();
	}

	public override string JCMFDADMGFG()
	{
		return "Main/Activity/PaidSignIn";
	}

	public uint FFMEDEIAHCD(uint JDOAEINPJFL)
	{
		if (!NEOCFFNOFAE.ContainsKey(JDOAEINPJFL))
		{
			return 0u;
		}
		List<uint> list = EAGFAKDGFOP(JDOAEINPJFL);
		if (list != null && list.Count > 0)
		{
			return list.get_Item(0);
		}
		PACCHJCAPGC pACCHJCAPGC = NEOCFFNOFAE.get_Item(JDOAEINPJFL);
		if (pACCHJCAPGC.MNNBHMEABKD != null)
		{
			CEDFJMOJLMD dataById = LKPKEOCIFAI.PHALNOMHMDB.GetDataById(JDOAEINPJFL);
			for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
			{
				if (!pACCHJCAPGC.MNNBHMEABKD.Contains(dataById.BJHIGAPDGBP[i]))
				{
					return dataById.BJHIGAPDGBP[i];
				}
			}
		}
		return 0u;
	}

	public List<uint> EAGFAKDGFOP(uint JDOAEINPJFL)
	{
		List<uint> list = new List<uint>();
		if (!NEOCFFNOFAE.ContainsKey(JDOAEINPJFL))
		{
			return list;
		}
		PACCHJCAPGC pACCHJCAPGC = NEOCFFNOFAE.get_Item(JDOAEINPJFL);
		CEDFJMOJLMD dataById = LKPKEOCIFAI.PHALNOMHMDB.GetDataById(JDOAEINPJFL);
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			JHGBKJOPBEF dataById2 = LKPKEOCIFAI.FPKNMNACICG.GetDataById(dataById.BJHIGAPDGBP[i]);
			if (dataById2 != null && dataById2.EBBAPBKCNFJ <= pACCHJCAPGC.LAIJEIBBCJJ && !pACCHJCAPGC.MNNBHMEABKD.Contains(dataById2.IHCHOJFOAAJ))
			{
				list.Add(dataById2.IHCHOJFOAAJ);
			}
		}
		return list;
	}

	public bool OPMLAMAJBIF(uint JDOAEINPJFL)
	{
		if (!NEOCFFNOFAE.ContainsKey(JDOAEINPJFL))
		{
			return false;
		}
		return NEOCFFNOFAE.get_Item(JDOAEINPJFL).LJCEALKDKJM;
	}

	public bool DDKMAMOBOLC(uint JDOAEINPJFL, uint IKFDAONOKLM)
	{
		if (!NEOCFFNOFAE.ContainsKey(JDOAEINPJFL))
		{
			return false;
		}
		if (NEOCFFNOFAE.get_Item(JDOAEINPJFL).MNNBHMEABKD == null)
		{
			return false;
		}
		return NEOCFFNOFAE.get_Item(JDOAEINPJFL).MNNBHMEABKD.Contains(IKFDAONOKLM);
	}

	public void CJMIDGBLLDJ(uint JDOAEINPJFL)
	{
		if (JDOAEINPJFL != 0)
		{
			LALOPJINGJN dKMPBDOFJNA = new LALOPJINGJN
			{
				KPHCPDGPJBC = JDOAEINPJFL
			};
			LoggerHelper.Info($"actId {JDOAEINPJFL} not checked in today, try check in");
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA);
		}
	}

	public void NMHJPJGHAMH(uint JDOAEINPJFL, FPMEMJGMAJF LBMGENDDBAI)
	{
		if (JDOAEINPJFL != 0)
		{
			KDBAAAAOLDL dKMPBDOFJNA = new KDBAAAAOLDL
			{
				KPHCPDGPJBC = JDOAEINPJFL
			};
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, LBMGENDDBAI);
		}
	}

	public void KNOJNDIEPFL(JCDAAGDOBFL FJIJPJEHALB)
	{
		if (FJIJPJEHALB.IBNEOLOMHOO != null)
		{
			MDLFJBIADIC(FJIJPJEHALB.IBNEOLOMHOO, out var DMLAAAJAFLL);
			NEOCFFNOFAE.set_Item(FJIJPJEHALB.IBNEOLOMHOO.KPHCPDGPJBC, DMLAAAJAFLL);
			LPMJBJNIIGE();
		}
	}

	public override void COOBIHKCEOJ(uint JDOAEINPJFL)
	{
		BACLDCBLLNI bACLDCBLLNI = new BACLDCBLLNI();
		bACLDCBLLNI.INELHKGBGEE.Add(JDOAEINPJFL);
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(bACLDCBLLNI);
	}

	public uint ABIIAIHJPNL(uint JDOAEINPJFL)
	{
		if (!NEOCFFNOFAE.ContainsKey(JDOAEINPJFL))
		{
			return 0u;
		}
		uint num = 0u;
		CEDFJMOJLMD dataById = LKPKEOCIFAI.PHALNOMHMDB.GetDataById(JDOAEINPJFL);
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			JHGBKJOPBEF dataById2 = LKPKEOCIFAI.FPKNMNACICG.GetDataById(dataById.BJHIGAPDGBP[i]);
			if (dataById2 != null && dataById2.EBBAPBKCNFJ >= num)
			{
				num = dataById2.EBBAPBKCNFJ;
			}
		}
		return num;
	}

	public void BLFKFDHDBIJ(JFHABLNJCCO FJIJPJEHALB)
	{
		foreach (KJDLJBOAOMB item in FJIJPJEHALB.IBNEOLOMHOO)
		{
			if (item != null)
			{
				bool flag = NEOCFFNOFAE.ContainsKey(item.KPHCPDGPJBC);
				bool flag2 = true;
				if (flag)
				{
					flag2 = NEOCFFNOFAE.get_Item(item.KPHCPDGPJBC).LJCEALKDKJM;
				}
				MDLFJBIADIC(item, out var DMLAAAJAFLL);
				NEOCFFNOFAE.set_Item(item.KPHCPDGPJBC, DMLAAAJAFLL);
				if (!DMLAAAJAFLL.HMFLHLHIFFI && !KKEACBCCELD(item.KPHCPDGPJBC))
				{
					CJMIDGBLLDJ(item.KPHCPDGPJBC);
				}
				if (flag && !flag2 && DMLAAAJAFLL.LJCEALKDKJM)
				{
					LoggerHelper.Info($"act {item.KPHCPDGPJBC} paid!");
					Singleton<MessageSystemEx>.Instance.SendMessage(41900u, item.KPHCPDGPJBC);
					LPMJBJNIIGE();
				}
			}
		}
	}

	public override NKBNNLJBDCN BBEDDENLMAH()
	{
		return NKBNNLJBDCN.PaidSignIn;
	}

	public override void AFKBACPDFDO()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JFHABLNJCCO>(AFKDMDMGOAJ.MsgScActivityPaidSigninGetInfo, BLFKFDHDBIJ);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<HJPGDDPEJNC>(AFKDMDMGOAJ.MsgScActivityPaidSigninCheckin, IHCCKLIFPHB);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<JCDAAGDOBFL>(AFKDMDMGOAJ.MsgScActivityPaidSigninClaimReward, KNOJNDIEPFL);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<PIGMFBHPEEB>(AFKDMDMGOAJ.MsgScActivityPaidSigninClaimAllRewards, IAKDENPPMJK);
	}

	public override bool EAHDCDDPDIF(uint BBADBPKMNDA)
	{
		if (NEOCFFNOFAE.TryGetValue(BBADBPKMNDA, out var value))
		{
			CEDFJMOJLMD dataById = LKPKEOCIFAI.PHALNOMHMDB.GetDataById(BBADBPKMNDA);
			if (dataById == null || dataById.BJHIGAPDGBP == null || value.MNNBHMEABKD == null)
			{
				return false;
			}
			int count = dataById.BJHIGAPDGBP.Count;
			int count2 = value.MNNBHMEABKD.Count;
			bool flag = value.HMFLHLHIFFI;
			if (count2 >= count)
			{
				return !flag;
			}
			return false;
		}
		return false;
	}

	public override void FCJANODCMOJ()
	{
	}

	public void FPNCHPBEBLN(uint JDOAEINPJFL, uint IKFDAONOKLM, FPMEMJGMAJF LBMGENDDBAI)
	{
		if (JDOAEINPJFL != 0)
		{
			ANODCIEMKCL dKMPBDOFJNA = new ANODCIEMKCL
			{
				KPHCPDGPJBC = JDOAEINPJFL,
				PCILPNCKCPP = IKFDAONOKLM
			};
			Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(dKMPBDOFJNA, LBMGENDDBAI);
		}
	}

	public override bool KKEACBCCELD(uint BBADBPKMNDA)
	{
		if (NEOCFFNOFAE.TryGetValue(BBADBPKMNDA, out var value))
		{
			if (value.MNNBHMEABKD == null)
			{
				return false;
			}
			CEDFJMOJLMD dataById = LKPKEOCIFAI.PHALNOMHMDB.GetDataById(BBADBPKMNDA);
			if (dataById == null || dataById.BJHIGAPDGBP == null || value.MNNBHMEABKD == null)
			{
				return false;
			}
			for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
			{
				if (!value.MNNBHMEABKD.Contains(dataById.BJHIGAPDGBP[i]))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}

	[CompilerGenerated]
	private void IIKOPAOFGDJ(object BPHHALPPCME)
	{
		FCJANODCMOJ();
	}
}
