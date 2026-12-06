using System;
using System.Collections.Generic;

internal sealed class ACHLPHOJHJE
{
	private readonly Func<uint, string> PNOAIOJHFFL;

	private readonly Func<uint, uint> BNEEKOEKHLA;

	private readonly Func<uint, uint> LCBDBNNDPCJ;

	private readonly Func<uint, CFHKLIAJCDN> FDOCBJAOJGB;

	private readonly Dictionary<uint, CFHKLIAJCDN> OECOGAGJPMH = new Dictionary<uint, CFHKLIAJCDN>();

	private uint KPGOHHBCEOB;

	public DCCCLBHPGFL CPHAJOBJLKL(MCAGIBFCIKN OHOBGIGFMNL, DCCCLBHPGFL AEPJJGGOCLM, out string PGJKIKKCAPJ)
	{
		PGJKIKKCAPJ = null;
		if (OHOBGIGFMNL == null || OHOBGIGFMNL.IMEGMCKIAOD <= 0)
		{
			return null;
		}
		HashSet<uint> hashSet = new HashSet<uint>();
		List<uint> list = new List<uint>();
		for (int i = 0; i < OHOBGIGFMNL.OJBCICLPBKE.Count; i++)
		{
			uint num = OHOBGIGFMNL.OJBCICLPBKE[i];
			string iFBMJCBDLOC;
			if (num != 1)
			{
				if (num != 3)
				{
					if (num != 11)
					{
						continue;
					}
					iFBMJCBDLOC = "POIDepotID_List";
				}
				else
				{
					iFBMJCBDLOC = "Iobjid_List";
				}
			}
			else
			{
				iFBMJCBDLOC = "IobjId";
			}
			if (!MDKICHCENHE.HBCDDMPCHMC(OHOBGIGFMNL.OJBCICLPBKE, OHOBGIGFMNL.HMNKCKFMFCH, num, PNOAIOJHFFL(num), iFBMJCBDLOC, out var IMBDBDFDNLH, out PGJKIKKCAPJ) || !MDKICHCENHE.DGLNFLPOBGO(IMBDBDFDNLH, list, out PGJKIKKCAPJ))
			{
				return new DCCCLBHPGFL(0u, FDOCBJAOJGB, AEPJJGGOCLM);
			}
			for (int j = 0; j < list.Count; j++)
			{
				uint num2 = ((num == 11) ? BNEEKOEKHLA(list.get_Item(j)) : list.get_Item(j));
				if (num2 == 0)
				{
					PGJKIKKCAPJ = $"事件 {OHOBGIGFMNL.IHCHOJFOAAJ} 的效果 {num} 无法解析交互物: {list.get_Item(j)}";
					return new DCCCLBHPGFL(0u, FDOCBJAOJGB, AEPJJGGOCLM);
				}
				hashSet.Add(num2);
			}
		}
		uint num3 = 0u;
		foreach (uint item in hashSet)
		{
			uint num4 = LCBDBNNDPCJ(item);
			if (num4 == 0)
			{
				PGJKIKKCAPJ = $"事件 {OHOBGIGFMNL.IHCHOJFOAAJ} 找不到交互物 {item} 的初始状态";
				return new DCCCLBHPGFL(0u, FDOCBJAOJGB, AEPJJGGOCLM);
			}
			if (FDOCBJAOJGB(num4) != null)
			{
				if (num3 != 0)
				{
					PGJKIKKCAPJ = $"事件 {OHOBGIGFMNL.IHCHOJFOAAJ} 关联多个限时交互物: {num3}, {item}";
					return new DCCCLBHPGFL(0u, FDOCBJAOJGB, AEPJJGGOCLM);
				}
				num3 = item;
			}
		}
		if (num3 == 0)
		{
			return null;
		}
		return new DCCCLBHPGFL(num3, FDOCBJAOJGB, AEPJJGGOCLM);
	}

	internal ACHLPHOJHJE(Func<uint, string> MLNNIOMABOD, Func<uint, uint> AFOABOOHLOA, Func<uint, uint> FNGABBONPCG, Func<uint, CFHKLIAJCDN> AIKKOOIMFMN)
	{
		PNOAIOJHFFL = MLNNIOMABOD;
		BNEEKOEKHLA = AFOABOOHLOA;
		LCBDBNNDPCJ = FNGABBONPCG;
		FDOCBJAOJGB = AIKKOOIMFMN;
	}

	private CFHKLIAJCDN GDLKDAGJJIN(uint DCNCKLOKFJM)
	{
		uint num = ACICDLHOIDK.IAHMBKEDGPN;
		if (KPGOHHBCEOB != num)
		{
			KPGOHHBCEOB = num;
			OECOGAGJPMH.Clear();
		}
		if (OECOGAGJPMH.TryGetValue(DCNCKLOKFJM, out var value))
		{
			return value;
		}
		DNKPEHPHNDE dataById = LKPKEOCIFAI.GPBHDACJPDF.GetDataById(DCNCKLOKFJM);
		if (dataById == null)
		{
			return null;
		}
		CFHKLIAJCDN ADKOJCBHAGK = null;
		if (dataById.AEGGDELNILB)
		{
			KOGHHNJMGHO.LIAAIIDOJCC(dataById.DHCNOGBHEME, string.Empty).DFDGMMHKHGI.KICPMDMEJON<CFHKLIAJCDN>(out ADKOJCBHAGK);
		}
		OECOGAGJPMH.set_Item(DCNCKLOKFJM, ADKOJCBHAGK);
		return ADKOJCBHAGK;
	}

	public ACHLPHOJHJE()
	{
		PNOAIOJHFFL = (uint id) => LKPKEOCIFAI.EPLIPNBEBKF.GetDataById(id)?.OHONBAIHFMB;
		BNEEKOEKHLA = (uint id) =>
		{
			BKMDJICAOOE bKMDJICAOOE = DMAIBPDOCDD.PFHNHIIOKBJ?.ODCBCLAGCEA<BKMDJICAOOE>();
			POOIFAGGJFC DMLAAAJAFLL;
			return (bKMDJICAOOE != null && bKMDJICAOOE.DNENLBEBKHP(id, out DMLAAAJAFLL)) ? DMLAAAJAFLL.KIFFGOBMDIN : 0u;
		};
		LCBDBNNDPCJ = (uint id) =>
		{
			BKMDJICAOOE bKMDJICAOOE = DMAIBPDOCDD.PFHNHIIOKBJ?.ODCBCLAGCEA<BKMDJICAOOE>();
			PIIIMEHPPGB DMLAAAJAFLL;
			return (bKMDJICAOOE != null && bKMDJICAOOE.KEDIMNPNALH(id, out DMLAAAJAFLL)) ? (LKPKEOCIFAI.JGHEOKGBLBC.GetDataById(DMLAAAJAFLL.GLIHMAIJMIF)?.FGHJPIMJOJF ?? 0) : 0u;
		};
		FDOCBJAOJGB = GDLKDAGJJIN;
	}

	public void NIJCKENBIHJ()
	{
		OECOGAGJPMH.Clear();
	}
}
