using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public class LBXiyouGame : IEventListener<XiyouEvent>
{
	private XiyouGameInfo _0024Krb;

	private IXiyouGameEnv _0024lrb;

	private readonly List<LBXiyouRelic> _0024Lrb = new List<LBXiyouRelic>();

	public LBXiyouGame(XiyouGameInfo _1, IXiyouGameEnv _1)
	{
		_0024Krb = _1;
		_0024lrb = _1;
		_0024urc();
	}

	protected void _0024urc()
	{
		foreach (XiyouRelicInfo relicInfo in _0024Krb.RelicInfos)
		{
			_0024xrc(relicInfo);
		}
		_0024lrb._0024zqe(this);
	}

	public void _0024Urc(XiyouRelicInfo _1)
	{
		if (_1._0024Rnb() != null)
		{
			LBXiyouRelic lBXiyouRelic = _0024xrc(_1);
			if (lBXiyouRelic._0024krc() == XiyouRelicsFuncType.XiyouRelicsFuncType_TriggerEffectImm)
			{
				(lBXiyouRelic as LBXiyouRelicTriggerEffectImm)._0024Prc();
			}
			else if (lBXiyouRelic._0024krc() == XiyouRelicsFuncType.XiyouRelicsFuncType_FixHpMax)
			{
				_0024lrb._0024LQe(lBXiyouRelic._0024Irc().P1);
			}
		}
	}

	public LBXiyouRelic _0024vrc(ulong _1)
	{
		LBXiyouRelic result = null;
		int num = _0024Xrc(_1);
		if (num >= 0)
		{
			result = _0024Lrb.get_Item(num);
			_0024Lrb.RemoveAt(num);
		}
		return result;
	}

	public LBXiyouRelic _0024Vrc(ulong _1)
	{
		int num = _0024Xrc(_1);
		if (num >= 0)
		{
			return _0024Lrb.get_Item(num);
		}
		return null;
	}

	public List<LBXiyouRelic> _0024wrc()
	{
		return _0024Lrb;
	}

	public LBXiyouRelic _0024Wrc(XiyouRelicsFuncType _1)
	{
		foreach (LBXiyouRelic item in _0024Lrb)
		{
			if (item._0024krc() == _1)
			{
				return item;
			}
		}
		return null;
	}

	public void _0024lHd(XiyouEvent _1)
	{
		foreach (LBXiyouRelic item in new List<LBXiyouRelic>(_0024Lrb))
		{
			if (item is IEventListener<XiyouEvent> eventListener)
			{
				eventListener._0024lHd(_1);
			}
		}
	}

	private LBXiyouRelic _0024xrc(XiyouRelicInfo _1)
	{
		LBXiyouRelic lBXiyouRelic = XiyouRelicFactory._0024Hrc(_1, _0024lrb);
		_0024Lrb.Add(lBXiyouRelic);
		return lBXiyouRelic;
	}

	private int _0024Xrc(ulong _1)
	{
		for (int i = 0; i < _0024Lrb.Count; i++)
		{
			if (_0024Lrb.get_Item(i)._0024Jrc() == _1)
			{
				return i;
			}
		}
		return -1;
	}

	public bool _0024yrc()
	{
		foreach (LBXiyouRelic item in _0024Lrb)
		{
			if (item._0024krc() == XiyouRelicsFuncType.XiyouRelicsFuncType_LuckyOpenCardPackage && item is LBXiyouRelicLuckyOpenCardPackage lBXiyouRelicLuckyOpenCardPackage && lBXiyouRelicLuckyOpenCardPackage._0024Krc())
			{
				return true;
			}
		}
		return false;
	}

	public IEnumerable<int> _0024Yrc()
	{
		foreach (LBXiyouRelic item in _0024Lrb)
		{
			if (item._0024krc() == XiyouRelicsFuncType.XiyouRelicsFuncType_UnlockStoreBuyPermissionForCardPack)
			{
				yield return item._0024Irc().P1;
			}
		}
	}

	public bool _0024zrc()
	{
		foreach (LBXiyouRelic item in _0024Lrb)
		{
			if (item._0024krc() == XiyouRelicsFuncType.XiyouRelicsFuncType_CardPackCoinReplaceGold)
			{
				return true;
			}
		}
		return false;
	}

	public int _0024Zrc()
	{
		int num = 0;
		foreach (LBXiyouRelic item in _0024Lrb)
		{
			if (item._0024krc() == XiyouRelicsFuncType.XiyouRelicsFuncType_LuckyOpenProbabilityFix)
			{
				num += item._0024Irc().P1;
			}
		}
		return num;
	}

	public int _0024aRc()
	{
		int num = 0;
		foreach (LBXiyouRelic item in _0024Lrb)
		{
			if (item._0024krc() == XiyouRelicsFuncType.XiyouRelicsFuncType_ShopItemPriceFix)
			{
				num += item._0024Irc().P1;
			}
		}
		return num;
	}

	public int _0024ARc()
	{
		int num = 0;
		foreach (LBXiyouRelic item in _0024Lrb)
		{
			if (item._0024krc() == XiyouRelicsFuncType.XiyouRelicsFuncType_GoldGetFix)
			{
				num += item._0024Irc().P1;
			}
		}
		return num;
	}

	public int _0024bRc()
	{
		int num = 0;
		foreach (LBXiyouRelic item in _0024Lrb)
		{
			if (item._0024krc() == XiyouRelicsFuncType.XiyouRelicsFuncType_MonsterRefinerRecoverFix)
			{
				num += item._0024Irc().P1;
			}
		}
		return num;
	}

	public void _0024BRc(ref List<int> _1, ref List<int> _1)
	{
		foreach (LBXiyouRelic item in _0024Lrb)
		{
			if (item._0024krc() == XiyouRelicsFuncType.XiyouRelicsFuncType_AddBattleAssist)
			{
				int p = item._0024Irc().P1;
				int p2 = item._0024Irc().P2;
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
