using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBXiyouGame : IEventListener<XiyouEvent>
{
	private XiyouGameInfo _0024hRb;

	private IXiyouGameEnv _0024HRb;

	private readonly List<LBXiyouRelic> _0024iRb = new List<LBXiyouRelic>();

	public LBXiyouGame(XiyouGameInfo p1, IXiyouGameEnv p2)
	{
		_0024hRb = p1;
		_0024HRb = p2;
		_0024osc();
	}

	protected void _0024osc()
	{
		foreach (XiyouRelicInfo relicInfo in _0024hRb.RelicInfos)
		{
			_0024rsc(relicInfo);
		}
		_0024HRb._0024oRe(this);
	}

	public void _0024Osc(XiyouRelicInfo p1)
	{
		if (p1._0024XNb() != null)
		{
			LBXiyouRelic lBXiyouRelic = _0024rsc(p1);
			if (lBXiyouRelic._0024esc() == XiyouRelicsFuncType.XiyouRelicsFuncType_TriggerEffectImm)
			{
				(lBXiyouRelic as LBXiyouRelicTriggerEffectImm)._0024Jsc();
			}
			else if (lBXiyouRelic._0024esc() == XiyouRelicsFuncType.XiyouRelicsFuncType_FixHpMax)
			{
				_0024HRb._0024Ase(lBXiyouRelic._0024Csc().P1);
			}
		}
	}

	public LBXiyouRelic _0024psc(ulong p1)
	{
		LBXiyouRelic result = null;
		int num = _0024Rsc(p1);
		if (num >= 0)
		{
			result = _0024iRb.get_Item(num);
			_0024iRb.RemoveAt(num);
		}
		return result;
	}

	public LBXiyouRelic _0024Psc(ulong p1)
	{
		int num = _0024Rsc(p1);
		if (num >= 0)
		{
			return _0024iRb.get_Item(num);
		}
		return null;
	}

	public List<LBXiyouRelic> _0024qsc()
	{
		return _0024iRb;
	}

	public LBXiyouRelic _0024Qsc(XiyouRelicsFuncType p1)
	{
		foreach (LBXiyouRelic item in _0024iRb)
		{
			if (item._0024esc() == p1)
			{
				return item;
			}
		}
		return null;
	}

	public void _0024nId(XiyouEvent p1)
	{
		foreach (LBXiyouRelic item in new List<LBXiyouRelic>(_0024iRb))
		{
			if (item is IEventListener<XiyouEvent> eventListener)
			{
				eventListener._0024nId(p1);
			}
		}
	}

	private LBXiyouRelic _0024rsc(XiyouRelicInfo p1)
	{
		LBXiyouRelic lBXiyouRelic = XiyouRelicFactory._0024Bsc(p1, _0024HRb);
		_0024iRb.Add(lBXiyouRelic);
		return lBXiyouRelic;
	}

	private int _0024Rsc(ulong p1)
	{
		for (int i = 0; i < _0024iRb.Count; i++)
		{
			if (_0024iRb.get_Item(i)._0024Dsc() == p1)
			{
				return i;
			}
		}
		return -1;
	}

	public bool _0024ssc()
	{
		foreach (LBXiyouRelic item in _0024iRb)
		{
			if (item._0024esc() == XiyouRelicsFuncType.XiyouRelicsFuncType_LuckyOpenCardPackage && item is LBXiyouRelicLuckyOpenCardPackage lBXiyouRelicLuckyOpenCardPackage && lBXiyouRelicLuckyOpenCardPackage._0024Esc())
			{
				return true;
			}
		}
		return false;
	}

	public IEnumerable<int> _0024Ssc()
	{
		foreach (LBXiyouRelic item in _0024iRb)
		{
			if (item._0024esc() == XiyouRelicsFuncType.XiyouRelicsFuncType_UnlockStoreBuyPermissionForCardPack)
			{
				yield return item._0024Csc().P1;
			}
		}
	}

	public bool _0024tsc()
	{
		foreach (LBXiyouRelic item in _0024iRb)
		{
			if (item._0024esc() == XiyouRelicsFuncType.XiyouRelicsFuncType_CardPackCoinReplaceGold)
			{
				return true;
			}
		}
		return false;
	}

	public int _0024Tsc()
	{
		int num = 0;
		foreach (LBXiyouRelic item in _0024iRb)
		{
			if (item._0024esc() == XiyouRelicsFuncType.XiyouRelicsFuncType_LuckyOpenProbabilityFix)
			{
				num += item._0024Csc().P1;
			}
		}
		return num;
	}

	public int _0024usc()
	{
		int num = 0;
		foreach (LBXiyouRelic item in _0024iRb)
		{
			if (item._0024esc() == XiyouRelicsFuncType.XiyouRelicsFuncType_ShopItemPriceFix)
			{
				num += item._0024Csc().P1;
			}
		}
		return num;
	}

	public int _0024Usc()
	{
		int num = 0;
		foreach (LBXiyouRelic item in _0024iRb)
		{
			if (item._0024esc() == XiyouRelicsFuncType.XiyouRelicsFuncType_GoldGetFix)
			{
				num += item._0024Csc().P1;
			}
		}
		return num;
	}

	public int _0024vsc()
	{
		int num = 0;
		foreach (LBXiyouRelic item in _0024iRb)
		{
			if (item._0024esc() == XiyouRelicsFuncType.XiyouRelicsFuncType_MonsterRefinerRecoverFix)
			{
				num += item._0024Csc().P1;
			}
		}
		return num;
	}

	public void _0024Vsc(ref List<int> p1, ref List<int> p2)
	{
		foreach (LBXiyouRelic item in _0024iRb)
		{
			if (item._0024esc() == XiyouRelicsFuncType.XiyouRelicsFuncType_AddBattleAssist)
			{
				int p3 = item._0024Csc().P1;
				int p4 = item._0024Csc().P2;
				if (p4 == 0 || p4 == 2)
				{
					p1.Add(p3);
				}
				if (p4 == 1 || p4 == 2)
				{
					p2.Add(p3);
				}
			}
		}
	}
}
