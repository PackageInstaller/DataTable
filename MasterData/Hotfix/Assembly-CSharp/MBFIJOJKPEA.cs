using System;
using System.Collections.Generic;
using System.Linq;
using CommonFrameWork;
using Google.Protobuf.Collections;
using LogEngine;
using ProtoCsmsg;

public class MBFIJOJKPEA : Singleton<MBFIJOJKPEA>
{
	public uint FLCDAGPFKKM = 601u;

	public uint HFGINKFIAPO = 1001u;

	public Dictionary<uint, FPNOAJFOKGN> EFIJGHLLAMO = new Dictionary<uint, FPNOAJFOKGN>();

	public Dictionary<uint, uint> CBDDPCBOFIO = new Dictionary<uint, uint>();

	public List<FPNOAJFOKGN> HPKEGOBJAIP = new List<FPNOAJFOKGN>();

	public void IPDHMAJNGLC(uint LCHBIFICKIB, FPMEMJGMAJF JJKNCOLEFOO = null)
	{
		FDBKNELFOBL fDBKNELFOBL = new FDBKNELFOBL();
		fDBKNELFOBL.FHIJJKLFAHG = LCHBIFICKIB;
		Singleton<OLOPEGPBALI>.Instance.PJJDODHEOAJ(fDBKNELFOBL, JJKNCOLEFOO);
	}

	public void MGMELBMBGDH(uint JFELMEJOBHJ)
	{
		EFIJGHLLAMO.TryGetValue(JFELMEJOBHJ, out var value);
		if (value != null)
		{
			HNOIJIAPLAD hPOFMLPILJM = value.HPOFMLPILJM;
			OJKLJBHFLLF hBPIDIGCCAA = Singleton<APJIDFBGOHG>.Instance.DLAJGCFLCAK(hPOFMLPILJM.IHCHOJFOAAJ);
			StageOther stageOther = new StageOther();
			stageOther.Score = new FIDKAFHNDBM();
			stageOther.Score.FHIJJKLFAHG = FLCDAGPFKKM;
			stageOther.Score.NDCNCJIHOED = JFELMEJOBHJ;
			Singleton<FBMILMFLJFI>.Instance.DGDOAFKKHHD(hPOFMLPILJM, hBPIDIGCCAA, stageOther);
		}
	}

	private void MLCDIBLOCHE(uint BBADBPKMNDA, MapField<uint, uint> ENNKHAJLAKG)
	{
		EFIJGHLLAMO.Clear();
		HPKEGOBJAIP.Clear();
		foreach (uint item in LKPKEOCIFAI.FHFBPKPABJF.GetDataById(BBADBPKMNDA).BJHIGAPDGBP)
		{
			FPNOAJFOKGN fPNOAJFOKGN = new FPNOAJFOKGN(item);
			EFIJGHLLAMO.Add(fPNOAJFOKGN.NNOHILKBAPC.IHCHOJFOAAJ, fPNOAJFOKGN);
			HPKEGOBJAIP.Add(fPNOAJFOKGN);
		}
		HPKEGOBJAIP = ((IEnumerable<FPNOAJFOKGN>)HPKEGOBJAIP).OrderBy((Func<FPNOAJFOKGN, uint>)((FPNOAJFOKGN o) =>
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xCD*/;
		})).ToList();
		foreach (KeyValuePair<uint, uint> item2 in ENNKHAJLAKG)
		{
			uint key = item2.Key;
			EFIJGHLLAMO.TryGetValue(key, out var value);
			if (value != null)
			{
				value.EDIEEOPCNLN(item2.Value);
			}
			else
			{
				LoggerHelper.Error($"前后端数据不匹配{key}");
			}
		}
		foreach (KeyValuePair<uint, FPNOAJFOKGN> item3 in EFIJGHLLAMO)
		{
			CBDDPCBOFIO.set_Item(item3.Key, item3.Value.FMGBEOFMIDM);
		}
	}

	public void LPGHBBNLIFA()
	{
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<ONMHHBJAHMM>(AFKDMDMGOAJ.MsgScMultiWaveInfo, HAFJJNKOMLH);
		Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL<BHEMHKFNNOF>(AFKDMDMGOAJ.MsgScMultiWaveInfoUpdate, LKOPAFMLLLD);
	}

	private void LKOPAFMLLLD(BHEMHKFNNOF DCAPJGFNDFA)
	{
		if (DCAPJGFNDFA.FHIJJKLFAHG != FLCDAGPFKKM)
		{
			LoggerHelper.Error($"当前活动id不匹配,Net:{DCAPJGFNDFA.FHIJJKLFAHG} != Cur:{FLCDAGPFKKM}");
			return;
		}
		EFIJGHLLAMO.TryGetValue(DCAPJGFNDFA.GICFPAGICGE, out var value);
		if (value != null)
		{
			CBDDPCBOFIO.set_Item(DCAPJGFNDFA.GICFPAGICGE, value.FMGBEOFMIDM);
			value.EDIEEOPCNLN(DCAPJGFNDFA.FMGBEOFMIDM);
		}
	}

	public void CFLNEOFMDMC()
	{
		MapField<uint, uint> mapField = new MapField<uint, uint>();
		List<KANPPIMFNGK> list = LKPKEOCIFAI.KNKKICKJGDI.GetList();
		for (int i = 0; i < list.Count; i++)
		{
			KANPPIMFNGK kANPPIMFNGK = list.get_Item(i);
			mapField.Add(kANPPIMFNGK.IHCHOJFOAAJ, 0u);
		}
		mapField[10101u] = 51u;
		mapField[10102u] = 101u;
		mapField[10103u] = 161u;
		mapField[10104u] = 241u;
		MLCDIBLOCHE(1001u, mapField);
	}

	private void HAFJJNKOMLH(ONMHHBJAHMM DCAPJGFNDFA)
	{
		if (DCAPJGFNDFA.FHIJJKLFAHG != FLCDAGPFKKM)
		{
			LoggerHelper.Error($"当前活动id不匹配,Net:{DCAPJGFNDFA.FHIJJKLFAHG} != Cur:{FLCDAGPFKKM}");
		}
		else
		{
			MLCDIBLOCHE(HFGINKFIAPO, DCAPJGFNDFA.PECGDBFDAAN);
		}
	}

	public uint IBNMMGALMII(uint IHCHOJFOAAJ)
	{
		if (CBDDPCBOFIO.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			CBDDPCBOFIO.Remove(IHCHOJFOAAJ);
			return value;
		}
		LoggerHelper.Error($"GetMultiWaveHistoryHiScoreById, cannot get value of id:{IHCHOJFOAAJ}");
		EFIJGHLLAMO.TryGetValue(IHCHOJFOAAJ, out var value2);
		return value2?.FMGBEOFMIDM ?? 0;
	}

	public void HIEEPMPIBJD()
	{
		EFIJGHLLAMO.Clear();
		HPKEGOBJAIP.Clear();
	}

	public FPNOAJFOKGN ENFPOONEKIF(uint IHCHOJFOAAJ)
	{
		if (EFIJGHLLAMO.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return value;
		}
		return null;
	}

	public void BCFPBHNMAOC()
	{
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<ONMHHBJAHMM>(AFKDMDMGOAJ.MsgScMultiWaveInfo, HAFJJNKOMLH);
		Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH<BHEMHKFNNOF>(AFKDMDMGOAJ.MsgScMultiWaveInfoUpdate, LKOPAFMLLLD);
	}
}
