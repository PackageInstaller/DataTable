using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBXiyouGame : IEventListener<XiyouEvent>
{
	private XiyouGameInfo _0024oob;

	private IXiyouGameEnv _0024Oob;

	private readonly List<LBXiyouRelic> _0024pob = new List<LBXiyouRelic>();

	public LBXiyouGame(XiyouGameInfo _1, IXiyouGameEnv _1)
	{
		_0024oob = _1;
		_0024Oob = _1;
		_0024cNc();
	}

	protected void _0024cNc()
	{
		foreach (XiyouRelicInfo relicInfo in _0024oob.RelicInfos)
		{
			_0024fNc(relicInfo);
		}
		_0024Oob._0024fke(this);
	}

	public void _0024CNc(XiyouRelicInfo _1)
	{
		if (_1._0024onb() != null)
		{
			LBXiyouRelic lBXiyouRelic = _0024fNc(_1);
			if (lBXiyouRelic._0024snc() == XiyouRelicsFuncType.XiyouRelicsFuncType_TriggerEffectImm)
			{
				(lBXiyouRelic as LBXiyouRelicTriggerEffectImm)._0024Xnc();
			}
			else if (lBXiyouRelic._0024snc() == XiyouRelicsFuncType.XiyouRelicsFuncType_FixHpMax)
			{
				_0024Oob._0024Rke(lBXiyouRelic._0024Qnc().P1);
			}
		}
	}

	public LBXiyouRelic _0024dNc(ulong _1)
	{
		LBXiyouRelic result = null;
		int num = _0024FNc(_1);
		if (num >= 0)
		{
			result = _0024pob.get_Item(num);
			_0024pob.RemoveAt(num);
		}
		return result;
	}

	public LBXiyouRelic _0024DNc(ulong _1)
	{
		int num = _0024FNc(_1);
		if (num >= 0)
		{
			return _0024pob.get_Item(num);
		}
		return null;
	}

	public List<LBXiyouRelic> _0024eNc()
	{
		return _0024pob;
	}

	public LBXiyouRelic _0024ENc(XiyouRelicsFuncType _1)
	{
		foreach (LBXiyouRelic item in _0024pob)
		{
			if (item._0024snc() == _1)
			{
				return item;
			}
		}
		return null;
	}

	public void _0024jdd(XiyouEvent _1)
	{
		foreach (LBXiyouRelic item in new List<LBXiyouRelic>(_0024pob))
		{
			if (item is IEventListener<XiyouEvent> eventListener)
			{
				eventListener._0024jdd(_1);
			}
		}
	}

	private LBXiyouRelic _0024fNc(XiyouRelicInfo _1)
	{
		LBXiyouRelic lBXiyouRelic = XiyouRelicFactory._0024Pnc(_1, _0024Oob);
		_0024pob.Add(lBXiyouRelic);
		return lBXiyouRelic;
	}

	private int _0024FNc(ulong _1)
	{
		for (int i = 0; i < _0024pob.Count; i++)
		{
			if (_0024pob.get_Item(i)._0024Rnc() == _1)
			{
				return i;
			}
		}
		return -1;
	}

	public bool _0024gNc()
	{
		foreach (LBXiyouRelic item in _0024pob)
		{
			if (item._0024snc() == XiyouRelicsFuncType.XiyouRelicsFuncType_LuckyOpenCardPackage && item is LBXiyouRelicLuckyOpenCardPackage lBXiyouRelicLuckyOpenCardPackage && lBXiyouRelicLuckyOpenCardPackage._0024Snc())
			{
				return true;
			}
		}
		return false;
	}

	public IEnumerable<int> _0024GNc()
	{
		foreach (LBXiyouRelic item in _0024pob)
		{
			if (item._0024snc() == XiyouRelicsFuncType.XiyouRelicsFuncType_UnlockStoreBuyPermissionForCardPack)
			{
				yield return item._0024Qnc().P1;
			}
		}
	}

	public bool _0024hNc()
	{
		foreach (LBXiyouRelic item in _0024pob)
		{
			if (item._0024snc() == XiyouRelicsFuncType.XiyouRelicsFuncType_CardPackCoinReplaceGold)
			{
				return true;
			}
		}
		return false;
	}

	public int _0024HNc()
	{
		int num = 0;
		foreach (LBXiyouRelic item in _0024pob)
		{
			if (item._0024snc() == XiyouRelicsFuncType.XiyouRelicsFuncType_LuckyOpenProbabilityFix)
			{
				num += item._0024Qnc().P1;
			}
		}
		return num;
	}

	public int _0024iNc()
	{
		int num = 0;
		foreach (LBXiyouRelic item in _0024pob)
		{
			if (item._0024snc() == XiyouRelicsFuncType.XiyouRelicsFuncType_ShopItemPriceFix)
			{
				num += item._0024Qnc().P1;
			}
		}
		return num;
	}

	public int _0024INc()
	{
		int num = 0;
		foreach (LBXiyouRelic item in _0024pob)
		{
			if (item._0024snc() == XiyouRelicsFuncType.XiyouRelicsFuncType_GoldGetFix)
			{
				num += item._0024Qnc().P1;
			}
		}
		return num;
	}

	public int _0024jNc()
	{
		int num = 0;
		foreach (LBXiyouRelic item in _0024pob)
		{
			if (item._0024snc() == XiyouRelicsFuncType.XiyouRelicsFuncType_MonsterRefinerRecoverFix)
			{
				num += item._0024Qnc().P1;
			}
		}
		return num;
	}

	public void _0024JNc(ref List<int> _1, ref List<int> _1)
	{
		foreach (LBXiyouRelic item in _0024pob)
		{
			if (item._0024snc() == XiyouRelicsFuncType.XiyouRelicsFuncType_AddBattleAssist)
			{
				int p = item._0024Qnc().P1;
				int p2 = item._0024Qnc().P2;
				if (p2 == 0 || p2 == 2)
				{
					_1.Add(p);
				}
				if (p2 == 1 || p2 == 2)
				{
					_1.Add(p);
				}
			}
		}
	}
}
