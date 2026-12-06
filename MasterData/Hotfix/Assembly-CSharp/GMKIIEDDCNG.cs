using System.Collections.Generic;
using LogEngine;

public class GMKIIEDDCNG
{
	private uint ODILMPPAFDN;

	private Dictionary<uint, NJJIFINPNME> OOAHDLDOALH = new Dictionary<uint, NJJIFINPNME>();

	private Dictionary<uint, MIJGPIOECCC> BIPGMNKDJMN = new Dictionary<uint, MIJGPIOECCC>();

	private Dictionary<uint, INPHGBFBBLC> CJMNKOPNMGO = new Dictionary<uint, INPHGBFBBLC>();

	private uint JFOOKIFBABK;

	public NJJIFINPNME BCNIAJHIGMK(uint MAPBNAFHLBB)
	{
		if (OOAHDLDOALH.TryGetValue(MAPBNAFHLBB, out var value))
		{
			return value;
		}
		LoggerHelper.Error($"[GuildWar]不存在PointId为{MAPBNAFHLBB}的节点数据！");
		return null;
	}

	public void EFFBLGGDFFH()
	{
		foreach (KeyValuePair<uint, NJJIFINPNME> item in OOAHDLDOALH)
		{
			item.Value.GOJGAENJFJK();
		}
	}

	public void NIJCKENBIHJ()
	{
		JFOOKIFBABK = 0u;
		OOAHDLDOALH.Clear();
		BIPGMNKDJMN.Clear();
		CJMNKOPNMGO.Clear();
	}

	public void IKJCKCDNDAK(LHPPKDFDOLP BBPOOPBAIEB)
	{
		MPEICMOPJGG();
		MAJOAJHDFOP(BBPOOPBAIEB.FFAHJOPCPBL);
		foreach (KeyValuePair<uint, EGGDPBHKNPM> item in BBPOOPBAIEB.IHBBCFGAKCH)
		{
			ABAAMKMKPLE(item.Value);
		}
		foreach (KeyValuePair<uint, EDHAHGGNAJJ> item2 in BBPOOPBAIEB.ICACDIOPCIC)
		{
			LKCBHKKIPLI(item2.Value);
		}
	}

	public void GHLPFIHIDLK(EGGDPBHKNPM IOHGPCEDBGC)
	{
		if (CJMNKOPNMGO.TryGetValue(IOHGPCEDBGC.BJHIGAPDGBP, out var value))
		{
			value.BFGDLCJNHGK(IOHGPCEDBGC);
		}
		else
		{
			LoggerHelper.Error($"[GuildWar]刷新数据时没有初始化的敌方数据({IOHGPCEDBGC.BJHIGAPDGBP})，将创建新的敌方数据");
			value = new INPHGBFBBLC();
			value.LPGHBBNLIFA(IOHGPCEDBGC);
			CJMNKOPNMGO.Add(value.EEKPIJAHOFK, value);
		}
		if (value.IGIGMFBACPM)
		{
			if (OOAHDLDOALH.TryGetValue(IOHGPCEDBGC.HADINCFPJCC, out var value2) && value.AEDEGIPMMPG != value2)
			{
				value.AEDEGIPMMPG?.NJMLOGJIBJP(value);
				value2.JMIKMFGHCIJ(value);
				value.ODHNOBELGNM(value2);
			}
		}
		else
		{
			value.AEDEGIPMMPG?.NJMLOGJIBJP(value);
		}
	}

	private void MAJOAJHDFOP(MCKACCDGFAN PHOMAMCOKGC)
	{
		foreach (KeyValuePair<uint, MCKACCDGFAN.NKPJEFABGOO.GIELDAMBHKC> item in PHOMAMCOKGC.CONMKNPOAPA)
		{
			IDDILAPNNFD(item.Value);
		}
	}

	public List<NJJIFINPNME> ODBOLPHDKGD()
	{
		return new List<NJJIFINPNME>(OOAHDLDOALH.Values);
	}

	public List<MIJGPIOECCC> IFEDFCMOFHF(bool PIFHAPLJKHM = false)
	{
		List<MIJGPIOECCC> list = new List<MIJGPIOECCC>();
		foreach (KeyValuePair<uint, MIJGPIOECCC> item in BIPGMNKDJMN)
		{
			if (!PIFHAPLJKHM || item.Value.IGIGMFBACPM)
			{
				list.Add(item.Value);
			}
		}
		return list;
	}

	public void JJNJIDEDDEN(EDHAHGGNAJJ HMEBFOMHJON)
	{
		if (BIPGMNKDJMN.TryGetValue(HMEBFOMHJON.BJHIGAPDGBP, out var value))
		{
			value.BFGDLCJNHGK(HMEBFOMHJON);
		}
		else
		{
			value = new MIJGPIOECCC();
			value.LPGHBBNLIFA(HMEBFOMHJON);
			BIPGMNKDJMN.Add(HMEBFOMHJON.BJHIGAPDGBP, value);
		}
		if (value.IGIGMFBACPM)
		{
			if (OOAHDLDOALH.TryGetValue(HMEBFOMHJON.HADINCFPJCC, out var value2) && value.AEDEGIPMMPG != value2)
			{
				value.AEDEGIPMMPG?.EEHAHEKMKAH(value);
				value2.PPIBCDEGEOC(value);
				value.ODHNOBELGNM(value2);
			}
		}
		else
		{
			value.AEDEGIPMMPG?.EEHAHEKMKAH(value);
		}
	}

	public void ABAAMKMKPLE(EGGDPBHKNPM IOHGPCEDBGC)
	{
		if (!CJMNKOPNMGO.TryGetValue(IOHGPCEDBGC.BJHIGAPDGBP, out var value))
		{
			value = new INPHGBFBBLC();
			CJMNKOPNMGO.Add(IOHGPCEDBGC.BJHIGAPDGBP, value);
		}
		value.LPGHBBNLIFA(IOHGPCEDBGC);
		if (OOAHDLDOALH.TryGetValue(IOHGPCEDBGC.HADINCFPJCC, out var value2))
		{
			if (IOHGPCEDBGC.IGIGMFBACPM)
			{
				value2.JMIKMFGHCIJ(value);
			}
			value2.GOJGAENJFJK();
			value.ODHNOBELGNM(value2);
		}
	}

	public void JGBIDGBAEGK(uint DKLLFCAEDDL, uint AJPABMNHDIN)
	{
		if (OOAHDLDOALH.TryGetValue(AJPABMNHDIN, out var value))
		{
			value.POPEDNNBEOG(DKLLFCAEDDL);
		}
	}

	public int MHNHDMHHEJK()
	{
		return BIPGMNKDJMN.Count;
	}

	public void LKCBHKKIPLI(EDHAHGGNAJJ HMEBFOMHJON)
	{
		if (!BIPGMNKDJMN.TryGetValue(HMEBFOMHJON.BJHIGAPDGBP, out var value))
		{
			value = new MIJGPIOECCC();
			BIPGMNKDJMN.Add(HMEBFOMHJON.BJHIGAPDGBP, value);
		}
		value.LPGHBBNLIFA(HMEBFOMHJON);
		if (OOAHDLDOALH.TryGetValue(HMEBFOMHJON.HADINCFPJCC, out var value2))
		{
			value2.PPIBCDEGEOC(value);
			value.ODHNOBELGNM(value2);
		}
	}

	public void IDDILAPNNFD(MCKACCDGFAN.NKPJEFABGOO.GIELDAMBHKC GLJCEGGBFHC)
	{
		if (OOAHDLDOALH.TryGetValue(GLJCEGGBFHC.BJHIGAPDGBP, out var value))
		{
			value.GIBHPFNGLBD(GLJCEGGBFHC);
			if (value.IHAAMANEKNM == 30)
			{
				JFOOKIFBABK = value.OMLLHNECHED;
			}
		}
		else
		{
			LoggerHelper.Error($"[GuildWar]模板({ODILMPPAFDN})中不存在id为{GLJCEGGBFHC.BJHIGAPDGBP}的节点，请检查配表和服务器数据");
		}
	}

	public INPHGBFBBLC BCAMEMFLENF(uint MHNEDBJJAJC)
	{
		if (CJMNKOPNMGO.TryGetValue(MHNEDBJJAJC, out var value))
		{
			return value;
		}
		return null;
	}

	public uint NGKHLKJDINH()
	{
		return JFOOKIFBABK;
	}

	public int MJKJDENEOIL()
	{
		int num = 0;
		foreach (KeyValuePair<uint, MIJGPIOECCC> item in BIPGMNKDJMN)
		{
			if (item.Value.IGIGMFBACPM)
			{
				num++;
			}
		}
		return num;
	}

	public void MPEICMOPJGG()
	{
		foreach (KeyValuePair<uint, MIJGPIOECCC> item in BIPGMNKDJMN)
		{
			item.Value.AEDEGIPMMPG.EEHAHEKMKAH(item.Value);
		}
		BIPGMNKDJMN.Clear();
		foreach (KeyValuePair<uint, INPHGBFBBLC> item2 in CJMNKOPNMGO)
		{
			item2.Value.AEDEGIPMMPG.NJMLOGJIBJP(item2.Value);
		}
		CJMNKOPNMGO.Clear();
		EFFBLGGDFFH();
	}

	public List<INPHGBFBBLC> NEEBBDDAGLN()
	{
		return new List<INPHGBFBBLC>(CJMNKOPNMGO.Values);
	}

	public MIJGPIOECCC MKFFJFGCEEI(uint IKINDMLGBGA)
	{
		if (BIPGMNKDJMN.TryGetValue(IKINDMLGBGA, out var value))
		{
			return value;
		}
		return null;
	}

	public void LCDPGLOIAGK(uint ODILMPPAFDN)
	{
		NIJCKENBIHJ();
		this.ODILMPPAFDN = ODILMPPAFDN;
		HIOJPIHLJAD dataById = LKPKEOCIFAI.FHEENAPICLJ.GetDataById(ODILMPPAFDN);
		if (dataById == null)
		{
			LoggerHelper.Error($"[GuildWar]AreaId({ODILMPPAFDN})没有配置，请检查GuildwarMap表");
			return;
		}
		for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
		{
			ODOGLAAOEFG dataById2 = LKPKEOCIFAI.KLJGICDPMHH.GetDataById(dataById.BJHIGAPDGBP[i]);
			NJJIFINPNME nJJIFINPNME = new NJJIFINPNME();
			nJJIFINPNME.LPGHBBNLIFA(dataById2, this);
			for (int j = 0; j < dataById2.HDJGHIGNODI.Count; j++)
			{
				if (OOAHDLDOALH.TryGetValue(dataById2.HDJGHIGNODI[j], out var value))
				{
					nJJIFINPNME.GBNENJOCIDH(value);
					value.GBNENJOCIDH(nJJIFINPNME);
				}
			}
			OOAHDLDOALH.Add(nJJIFINPNME.OMLLHNECHED, nJJIFINPNME);
		}
	}
}
