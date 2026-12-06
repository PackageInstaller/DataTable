using System.Collections.Generic;
using CommonFrameWork;

public class INFPEFNEJMB
{
	public uint MJBLFKOOPJB;

	public PGHHLLCJJJH NAHEPDAHGII;

	public uint NGGNBCMPAHC;

	public uint KFONHAGKEMM;

	public bool CPJGDLIENFE;

	public MAALHDENBAG OGNKAADGDPK;

	public Dictionary<uint, AOCNCHBALPK> PIONPJLJMGI = new Dictionary<uint, AOCNCHBALPK>();

	public bool FHCNEMIIKKN
	{
		get
		{
			if (Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(100066) == 1 && Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyParty) && Singleton<ELCLECKEIGP>.Instance.DMGLKKFJDKI(MJBLFKOOPJB))
			{
				return Singleton<ELCLECKEIGP>.Instance.HJIIMBKNKAO(MJBLFKOOPJB);
			}
			return false;
		}
	}

	public bool PJAPBDKPKHC
	{
		get
		{
			if (Singleton<NCKLJKNEGLD>.Instance.DLDODDIOEEN(100066) == 1 && Singleton<AccountNetCmdHandler>.Instance.OIIGOCNEPFB(PIMBOIHDNAI.LobbyParty) && Singleton<ELCLECKEIGP>.Instance.DIKNPGBJHNM(MJBLFKOOPJB))
			{
				return Singleton<ELCLECKEIGP>.Instance.HJIIMBKNKAO(MJBLFKOOPJB);
			}
			return false;
		}
	}

	public long GLLPFMAIMAG
	{
		get
		{
			if (NAHEPDAHGII != null)
			{
				return LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(NAHEPDAHGII.OBEPKIONOOC)?.PJGLDKEOBNI ?? 0;
			}
			return 0L;
		}
	}

	public long OILMIAFPGAC
	{
		get
		{
			if (NAHEPDAHGII != null)
			{
				return LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(NAHEPDAHGII.OBEPKIONOOC)?.DPNEGCDHJHI ?? 0;
			}
			return 0L;
		}
	}

	public void NFIHCIFAGCA(AOCNCHBALPK PADGDNLDBBF)
	{
		PIONPJLJMGI.set_Item(PADGDNLDBBF.HLONONMPEDJ, PADGDNLDBBF);
	}

	public INFPEFNEJMB(uint PKKBGPMCCOA)
	{
		MJBLFKOOPJB = PKKBGPMCCOA;
		NAHEPDAHGII = LKPKEOCIFAI.EBBBJOHEIII.GetDataById(PKKBGPMCCOA);
		NGGNBCMPAHC = NAHEPDAHGII.NGGNBCMPAHC;
		KFONHAGKEMM = NAHEPDAHGII.KFONHAGKEMM;
	}

	public INFPEFNEJMB(uint HLOPDBPOJAI, bool CCFPDJBKFBM)
	{
		MJBLFKOOPJB = HLOPDBPOJAI;
		NAHEPDAHGII = null;
		CPJGDLIENFE = CCFPDJBKFBM;
		OGNKAADGDPK = LKPKEOCIFAI.FAHJHFHPKBJ.GetDataById(HLOPDBPOJAI);
		NGGNBCMPAHC = 0u;
		KFONHAGKEMM = 0u;
	}

	public bool DNGDKJONIMN()
	{
		foreach (KeyValuePair<uint, AOCNCHBALPK> item in PIONPJLJMGI)
		{
			if (item.Value.HKDJKMBBANP != AOCNCHBALPK.NNJBNKIHJJB.Completed)
			{
				return false;
			}
		}
		return true;
	}

	public void BBJIHDFJIDN(GBFJCKGNEJP HPGIOLDJHMG)
	{
		foreach (KeyValuePair<uint, HJBICEPFOKJ> item in HPGIOLDJHMG.IKBMFFOAHMC)
		{
			if (PIONPJLJMGI.ContainsKey(item.Key))
			{
				PIONPJLJMGI.get_Item(item.Key).LLCOFDPGIFE(AOCNCHBALPK.NNJBNKIHJJB.Completed, item.Value);
			}
		}
		if (HPGIOLDJHMG.JLJPHCCJFEG == null || !PIONPJLJMGI.ContainsKey(HPGIOLDJHMG.JLJPHCCJFEG.HLONONMPEDJ))
		{
			return;
		}
		AOCNCHBALPK aOCNCHBALPK = PIONPJLJMGI.get_Item(HPGIOLDJHMG.JLJPHCCJFEG.HLONONMPEDJ);
		bool flag = true;
		foreach (NDOLFDMGNHD item2 in HPGIOLDJHMG.JLJPHCCJFEG.HADINCFPJCC)
		{
			if (!aOCNCHBALPK.NCMEIHFIDKA.ContainsKey(item2.BJHIGAPDGBP))
			{
				continue;
			}
			if (aOCNCHBALPK.NCMEIHFIDKA.get_Item(item2.BJHIGAPDGBP).NFPHIGDBHBG && aOCNCHBALPK.NCMEIHFIDKA.get_Item(item2.BJHIGAPDGBP).CNLMPCFIHMD.MEOBLINMHAE == 3)
			{
				List<uint> list = aOCNCHBALPK.NCMEIHFIDKA.get_Item(item2.BJHIGAPDGBP).INNBNOIPPKJ.ICKBDJJLNEH;
				if (!Singleton<ELCLECKEIGP>.Instance.FGBMOCJPJBP.Contains(list.get_Item(1)))
				{
					flag = false;
					aOCNCHBALPK.LLCOFDPGIFE(AOCNCHBALPK.NNJBNKIHJJB.Locked, HPGIOLDJHMG.JLJPHCCJFEG);
				}
			}
			else if (aOCNCHBALPK.NCMEIHFIDKA.get_Item(item2.BJHIGAPDGBP).NFPHIGDBHBG)
			{
				flag = false;
				aOCNCHBALPK.LLCOFDPGIFE(AOCNCHBALPK.NNJBNKIHJJB.Locked, HPGIOLDJHMG.JLJPHCCJFEG);
			}
		}
		if (flag)
		{
			aOCNCHBALPK.LLCOFDPGIFE(AOCNCHBALPK.NNJBNKIHJJB.InProgress, HPGIOLDJHMG.JLJPHCCJFEG);
		}
	}

	public AOCNCHBALPK JGEPCCONAPJ(uint OFJABDAKEHP)
	{
		if (PIONPJLJMGI.ContainsKey(OFJABDAKEHP))
		{
			return PIONPJLJMGI.get_Item(OFJABDAKEHP);
		}
		return null;
	}
}
