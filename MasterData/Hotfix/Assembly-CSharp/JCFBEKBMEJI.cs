using System;
using System.Collections.Generic;
using CommonFrameWork;
using LogEngine;

public class JCFBEKBMEJI : Singleton<JCFBEKBMEJI>
{
	private readonly List<IDPDOJIPFOG> NILKFMIGKFL = new List<IDPDOJIPFOG>();

	private static LBOPJDDFCLA[] FNCGFLCDDIA = new LBOPJDDFCLA[15];

	private readonly List<MFMEGDJBOPC> CCIJIAIEPGK = new List<MFMEGDJBOPC>();

	private readonly List<MBDJBDCGFHJ> ONKLCOFGLKG = new List<MBDJBDCGFHJ>();

	private readonly List<ANBJENKDBBO> LFIKCCPLIJP = new List<ANBJENKDBBO>();

	public static DMLEPDHECDN BIMAHCBFMIL => GFFKFNJDPCD<DMLEPDHECDN>(FGBBDOKJAEC.DarKovEntranceProxy);

	public static OKPECGKGFLA COJFIDNGJNF => GFFKFNJDPCD<OKPECGKGFLA>(FGBBDOKJAEC.RogueV2Proxy);

	public static CBAMBAGDPDF NDIPGDGLMLO => GFFKFNJDPCD<CBAMBAGDPDF>(FGBBDOKJAEC.DzEntranceProxy);

	public static LJAOKMABFOB LBAKBOBBCCB => GFFKFNJDPCD<LJAOKMABFOB>(FGBBDOKJAEC.DzEthnicProxy);

	public static LIFDGPABCCL EABBIOIEMJC
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	public static KJJGHPPIPLJ KPKHBDFLNIG => GFFKFNJDPCD<KJJGHPPIPLJ>(FGBBDOKJAEC.DzSystemProxy);

	public static AMILEFMBHLB IBDMKILJJIA => GFFKFNJDPCD<AMILEFMBHLB>(FGBBDOKJAEC.DzTriggerProxy);

	public static MBPLLEIEHHA FHOBGFIKJAG => GFFKFNJDPCD<MBPLLEIEHHA>(FGBBDOKJAEC.DzMatchProxy);

	public static EHDMJGLOPOG OKBKDCDFEII => GFFKFNJDPCD<EHDMJGLOPOG>(FGBBDOKJAEC.DzQuestProxy);

	public static LKPOBDHKNKA DALEECININJ => GFFKFNJDPCD<LKPOBDHKNKA>(FGBBDOKJAEC.DarKovQuestProxy);

	public static PANLIJLPDPN KPCHLEACNCP => GFFKFNJDPCD<PANLIJLPDPN>(FGBBDOKJAEC.DarKovNpcDialogProxy);

	public static EFCOCGGDIFI AFHDFIAFOOI => GFFKFNJDPCD<EFCOCGGDIFI>(FGBBDOKJAEC.DarKovBagProxy);

	public static DOGIIFOGEPL OOLHEJBIILA => GFFKFNJDPCD<DOGIIFOGEPL>(FGBBDOKJAEC.DarKovMatchProxy);

	public static DAFFHBBDNDJ MPGEIDLHJKK => GFFKFNJDPCD<DAFFHBBDNDJ>(FGBBDOKJAEC.DarKovOperationProxy);

	public static MGDCILBNFIE LKCFPHANMLN => GFFKFNJDPCD<MGDCILBNFIE>(FGBBDOKJAEC.DarKovSystemProxy);

	public static LIFDGPABCCL MJPCBDEJIBN
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	private void MAGKHCLOIFE<T, TInterface, TArgs0>(List<T> OHBJJMNJNOP, Action<TInterface, TArgs0> EKKHGACDHMG, TArgs0 FJOHFBDLKDH) where T : LBOPJDDFCLA
	{
		if (OHBJJMNJNOP == null || OHBJJMNJNOP.Count <= 0)
		{
			return;
		}
		foreach (T item in OHBJJMNJNOP)
		{
			try
			{
				if (item is TInterface arg)
				{
					EKKHGACDHMG(arg, FJOHFBDLKDH);
				}
			}
			catch (Exception ex)
			{
				LoggerHelper.Error(ex.ToString());
			}
		}
	}

	public static T GFFKFNJDPCD<T>(FGBBDOKJAEC DKAEPOJLGIC) where T : LBOPJDDFCLA
	{
		return FNCGFLCDDIA[(int)DKAEPOJLGIC] as T;
	}

	public void JEMNLBGCMCD()
	{
		if (ONKLCOFGLKG.Count > 0)
		{
			LoggerHelper.Error("LoadGlobalProxy发现存在容器残留");
		}
		ONKLCOFGLKG.Clear();
		ONKLCOFGLKG.Add(DCPPBHMCCOF<CBAMBAGDPDF>());
		ONKLCOFGLKG.Add(DCPPBHMCCOF<DMLEPDHECDN>());
		ONKLCOFGLKG.Add(DCPPBHMCCOF<OKPECGKGFLA>());
		ONKLCOFGLKG.Add(DCPPBHMCCOF<MBPLLEIEHHA>());
		ONKLCOFGLKG.Add(DCPPBHMCCOF<LJAOKMABFOB>());
		ONKLCOFGLKG.Add(DCPPBHMCCOF<DOGIIFOGEPL>());
		MAGKHCLOIFE(ONKLCOFGLKG, (MBDJBDCGFHJ globalManager) =>
		{
			globalManager.LPGHBBNLIFA();
		});
	}

	public void LMMLHJJCAIA()
	{
		MAGKHCLOIFE(ONKLCOFGLKG, (MBDJBDCGFHJ element) =>
		{
			element.HALGMFLBNEP();
		});
		Singleton<PKCFEPLNLPL>.Instance.HIEEPMPIBJD();
	}

	public void ODNDNEEJIFH()
	{
		OFCFIDAILFO(NILKFMIGKFL);
		MAGKHCLOIFE(ONKLCOFGLKG, (EBJHONHIIDB element) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFE7B*/;
		});
	}

	public void GJMCPFPGJDC()
	{
		MAGKHCLOIFE(ONKLCOFGLKG, (MBDJBDCGFHJ element) =>
		{
			element.IJPODGDABOP();
		});
		Singleton<PKCFEPLNLPL>.Instance.HIEEPMPIBJD();
	}

	public void DPAMAIONCAB()
	{
		checked
		{
			MAGKHCLOIFE(ONKLCOFGLKG, (OGOOAPNGNEF element) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((uint)/*Error near IL_0003: Stack underflow*/ >= 7)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			});
			MAGKHCLOIFE(LFIKCCPLIJP, (OGOOAPNGNEF element) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((uint)/*Error near IL_0003: Stack underflow*/ >= 7)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			});
		}
	}

	public void HPOPOEBJACA()
	{
		OFCFIDAILFO(CCIJIAIEPGK);
		OFCFIDAILFO(LFIKCCPLIJP);
		OFCFIDAILFO(ONKLCOFGLKG);
	}

	public void FHHCFKKGLNE(string ANNFJEKLBOB)
	{
	}

	private void MAGKHCLOIFE<T, TInterface>(List<T> OHBJJMNJNOP, Action<TInterface> EKKHGACDHMG) where T : LBOPJDDFCLA
	{
		if (OHBJJMNJNOP == null || OHBJJMNJNOP.Count <= 0)
		{
			return;
		}
		foreach (T item in OHBJJMNJNOP)
		{
			try
			{
				if (item is TInterface obj)
				{
					EKKHGACDHMG(obj);
				}
			}
			catch (Exception ex)
			{
				LoggerHelper.Error(ex.ToString());
			}
		}
	}

	private void GIALMLNJPAB<T>(List<T> HMCPECJFGMC) where T : LBOPJDDFCLA
	{
		if (HMCPECJFGMC == null)
		{
			return;
		}
		foreach (T item in HMCPECJFGMC)
		{
			int num = item.MDHIIBJABHP;
			FNCGFLCDDIA[num] = null;
		}
		HMCPECJFGMC.Clear();
	}

	public void LLIEJAPGPHD()
	{
		if (LFIKCCPLIJP.Count > 0)
		{
			LoggerHelper.Error("初始化暗区Proxy 发现存在数据残留");
		}
		LFIKCCPLIJP.Clear();
		LFIKCCPLIJP.Add(DCPPBHMCCOF<KJJGHPPIPLJ>());
		LFIKCCPLIJP.Add(DCPPBHMCCOF<LIFDGPABCCL>());
		LFIKCCPLIJP.Add(DCPPBHMCCOF<EHDMJGLOPOG>());
		LFIKCCPLIJP.Add(DCPPBHMCCOF<AMILEFMBHLB>());
		checked
		{
			MAGKHCLOIFE(ONKLCOFGLKG, (OGOOAPNGNEF element) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((ulong)/*Error near IL_0003: Stack underflow*/ >= 7)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			});
			MAGKHCLOIFE(LFIKCCPLIJP, (OGOOAPNGNEF element) =>
			{
				if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((ulong)/*Error near IL_0003: Stack underflow*/ >= 7)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			});
		}
	}

	private void OFCFIDAILFO<T>(List<T> HMCPECJFGMC) where T : LBOPJDDFCLA
	{
		if (HMCPECJFGMC == null || HMCPECJFGMC.Count <= 0)
		{
			return;
		}
		for (int num = HMCPECJFGMC.Count - 1; num >= 0; num--)
		{
			try
			{
				HMCPECJFGMC.get_Item(num)?.BGEOHDGJPOC();
			}
			catch (Exception arg)
			{
				LoggerHelper.Error($"[PbProxyMgr] 代理销毁异常 name={HMCPECJFGMC.get_Item(num)?.MOLMKCBPIAH}\n{arg}");
			}
		}
		GIALMLNJPAB(HMCPECJFGMC);
	}

	public void CJOAMFMJELC()
	{
		if (NILKFMIGKFL.Count > 0)
		{
			LoggerHelper.Error("初始化DarKovGameProxy 发现存在数据残留");
		}
		NILKFMIGKFL.Clear();
		NILKFMIGKFL.Add(DCPPBHMCCOF<DAFFHBBDNDJ>());
		NILKFMIGKFL.Add(DCPPBHMCCOF<MGDCILBNFIE>());
		NILKFMIGKFL.Add(DCPPBHMCCOF<PANLIJLPDPN>());
		NILKFMIGKFL.Add(DCPPBHMCCOF<LKPOBDHKNKA>());
		NILKFMIGKFL.Add(DCPPBHMCCOF<EFCOCGGDIFI>());
		MAGKHCLOIFE(ONKLCOFGLKG, (EBJHONHIIDB element) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFC*/;
		});
		MAGKHCLOIFE(NILKFMIGKFL, (EBJHONHIIDB element) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFC*/;
		});
	}

	public T DCPPBHMCCOF<T>() where T : LBOPJDDFCLA, new()
	{
		DEDMMCPOGHD.EJFKOLNJNDA(typeof(T), out FGBBDOKJAEC DADOPOJBBPO);
		int num = Convert.ToInt32(DADOPOJBBPO);
		T val = new T
		{
			MOLMKCBPIAH = DADOPOJBBPO.ToString(),
			MDHIIBJABHP = num
		};
		FNCGFLCDDIA[num] = val;
		return val;
	}

	public void FLAHBBABOCM()
	{
		OFCFIDAILFO(LFIKCCPLIJP);
		MAGKHCLOIFE(ONKLCOFGLKG, (OGOOAPNGNEF element) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((uint)checked((ushort)/*Error near IL_0003: Stack underflow*/) >= 7u)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 4;
			/*Error: End of method reached without returning.*/;
		});
		Singleton<PKCFEPLNLPL>.Instance.HIEEPMPIBJD();
	}

	protected override void PPDFDNHBAIB()
	{
		HPOPOEBJACA();
	}

	public void JLDNOFOEEAP()
	{
		MAGKHCLOIFE(ONKLCOFGLKG, (EBJHONHIIDB element) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFD*/;
		});
		MAGKHCLOIFE(NILKFMIGKFL, (EBJHONHIIDB element) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xFD*/;
		});
	}
}
