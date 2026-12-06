using System.Collections.Generic;
using CommonFrameWork;
using GF2.Message;

public class FOBFIBAIDJM : global::FOPNFGLPHPP<FOBFIBAIDJM>
{
	private bool KJLHHLOMPCL;

	private Dictionary<int, List<NDFEELKFOCD>> CLNAMHKANOB = new Dictionary<int, List<NDFEELKFOCD>>();

	public void DNJIGNFDDMK(NDFEELKFOCD OHOKMCJHPDP)
	{
		if (CLNAMHKANOB.TryGetValue(OHOKMCJHPDP.MCECGOJNAPA, out var value))
		{
			value.Remove(OHOKMCJHPDP);
		}
	}

	public void NIJCKENBIHJ(DNJBEJGCEKM IHIJNGMLPPK = null)
	{
		CLNAMHKANOB.Clear();
	}

	public void NPDMGKJOMDO()
	{
		if (!KJLHHLOMPCL)
		{
			KJLHHLOMPCL = true;
			Singleton<MessageSystemEx>.Instance.AddListener(FAHAJLEKHAM.OnStageFinished, NIJCKENBIHJ);
		}
	}

	public void GCOIBHGFMOC()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(FAHAJLEKHAM.OnStageFinished, NIJCKENBIHJ);
		KJLHHLOMPCL = false;
	}

	public void ODMOPHHJKIN()
	{
		foreach (KeyValuePair<int, List<NDFEELKFOCD>> item in CLNAMHKANOB)
		{
			foreach (NDFEELKFOCD item2 in item.Value)
			{
				if (item2.GIHKAGKCKEL is MIDCHPOCOAJ mIDCHPOCOAJ)
				{
					HashSet<uint> hashSet = new HashSet<uint>();
					DLPLGNHPJKE.MMCNLMIFAOE(mIDCHPOCOAJ.KPPMGLIFBPL, item2.IONAFDMJKEA, hashSet);
					foreach (uint item3 in hashSet)
					{
						AKJAHNFLLBL aKJAHNFLLBL = Singleton<CCIBFPNNJGO>.Instance.BINOMJMGJPN(item3);
						if (aKJAHNFLLBL.NMHPJGKAJGK != null)
						{
							item2.OJEJFKGGMHC(aKJAHNFLLBL.NMHPJGKAJGK);
						}
					}
				}
				else if (item2.GIHKAGKCKEL is AKJAHNFLLBL aKJAHNFLLBL2)
				{
					HashSet<uint> hashSet2 = new HashSet<uint>();
					DLPLGNHPJKE.MMCNLMIFAOE(aKJAHNFLLBL2.JJHIEGJDPCP, item2.IONAFDMJKEA, hashSet2);
					foreach (uint item4 in hashSet2)
					{
						AKJAHNFLLBL aKJAHNFLLBL3 = Singleton<CCIBFPNNJGO>.Instance.BINOMJMGJPN(item4);
						if (aKJAHNFLLBL3.NMHPJGKAJGK != null)
						{
							item2.OJEJFKGGMHC(aKJAHNFLLBL3.NMHPJGKAJGK);
						}
					}
				}
				item2.EDEHHCMDKBJ();
			}
		}
	}

	public void EABIJJGBEII(NDFEELKFOCD OHOKMCJHPDP)
	{
		if (!CLNAMHKANOB.TryGetValue(OHOKMCJHPDP.MCECGOJNAPA, out var value))
		{
			value = new List<NDFEELKFOCD>();
			CLNAMHKANOB.set_Item(OHOKMCJHPDP.MCECGOJNAPA, value);
		}
		value.Add(OHOKMCJHPDP);
	}
}
