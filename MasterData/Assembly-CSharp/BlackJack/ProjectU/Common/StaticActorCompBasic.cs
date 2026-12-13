using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class StaticActorCompBasic : StaticActorCompBase, IStaticActorCompBasic, ICommonActorComp, IStaticActorBasic
{
	private readonly IStaticActorBasicDataContainer _0024mxA;

	private ICommonActorCompBasic _0024MxA;

	private ConfigDataCharacterBaseInfo _0024nxA;

	private ConfigDataCharacterInfo _0024NxA;

	private ConfigDataCharacterStarGrowInfo _0024oxA;

	[CompilerGenerated]
	private Action<int, int> _0024OxA;

	public event Action<int, int> EventOnAddSkin
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = _0024OxA;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024OxA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = _0024OxA;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024OxA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public StaticActorCompBasic(IStaticActorCompOwner _1, IStaticActorBasicDataContainer _1)
		: base(_1)
	{
		_0024mxA = _1;
	}

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		_0024MxA = m_owner._0024Qcd();
		_0024nxA = _0024MxA._0024CIC();
		_0024NxA = _0024MxA._0024dIC();
		int num = _0024MxA._0024QeC();
		_0024oxA = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(num);
		return true;
	}

	public void _0024AGd(int _1, GameFunctionType _1)
	{
		if (!_0024HGd(out var _))
		{
			return;
		}
		int num = _0024mxA._0024Mid() + _1;
		ConfigDataCharacterLevelInfo configDataCharacterLevelInfo = ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(_0024MxA._0024fbC());
		if (configDataCharacterLevelInfo == null)
		{
			return;
		}
		int num2 = _0024MxA._0024fbC();
		while (num >= configDataCharacterLevelInfo.Exp)
		{
			if (_0024MxA._0024fbC() < _0024hGd())
			{
				_0024MxA._0024ziC();
				num -= configDataCharacterLevelInfo.Exp;
				configDataCharacterLevelInfo = ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(_0024MxA._0024fbC());
				GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharacterLevelUp, _0024MxA._0024QeC(), _0024MxA._0024fbC(), (int)_1);
				m_env._0024Cjd(gameEventDefault);
				continue;
			}
			num = configDataCharacterLevelInfo.Exp;
			break;
		}
		_0024mxA._0024nid(num);
		int num3 = _0024MxA._0024fbC();
		if (num2 != num3)
		{
			_0024qQb(_0024MxA._0024QeC(), num3, (int)_0024MxA._0024gbC(), (int)_1);
		}
	}

	public bool _0024FGd(int _1)
	{
		int num = _0024MxA._0024QeC();
		if (ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(num).InitStar > _1)
		{
			return false;
		}
		ConfigDataCharacterStarGrowInfo configDataCharacterStarGrowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(num);
		if (_1 > configDataCharacterStarGrowInfo.FullStarCount)
		{
			return false;
		}
		_0024mxA._0024Nid(_1);
		return true;
	}

	public bool _0024gGd(List<BagItem> _1)
	{
		int num = _0024pQb(_1);
		return _0024OQb(num);
	}

	public bool _0024GGd(ItemType _1, int _1, int _1)
	{
		int num = _0024PQb(_1, _1, _1);
		return _0024OQb(num);
	}

	private bool _0024OQb(int _1)
	{
		if (!_0024HGd(out var _))
		{
			return false;
		}
		int num = _0024MxA._0024fbC();
		int num2 = _0024mxA._0024Mid();
		ConfigDataCharacterLevelInfo configDataCharacterLevelInfo = ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(num);
		int num3 = _0024hGd();
		if (num == num3 && num2 == configDataCharacterLevelInfo.Exp)
		{
			return false;
		}
		int num4 = num2 + _1;
		while (num4 >= configDataCharacterLevelInfo.Exp)
		{
			if (configDataCharacterLevelInfo.Exp == 0)
			{
				return num4 > 0;
			}
			num4 -= configDataCharacterLevelInfo.Exp;
			num++;
			configDataCharacterLevelInfo = ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(num);
			if (configDataCharacterLevelInfo == null || num > num3)
			{
				return num4 > 0;
			}
		}
		return false;
	}

	private int _0024pQb(List<BagItem> _1)
	{
		int num = 0;
		foreach (BagItem item in _1)
		{
			num += _0024PQb(item.m_type, item.m_itemId, item.m_count);
		}
		return num;
	}

	private int _0024PQb(ItemType _1, int _1, int _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo == null)
		{
			return 0;
		}
		if (configDataItemInfo.FunType != ItemFunType.ItemFunType_AddCharacterExp)
		{
			return 0;
		}
		if (configDataItemInfo.FunParams.Count < 1)
		{
			return 0;
		}
		return configDataItemInfo.FunParams.get_Item(0) * _1;
	}

	public int _0024hGd()
	{
		int num = m_env._0024djd() + 1;
		if (ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(num) != null)
		{
			return num;
		}
		return m_env._0024djd();
	}

	public int _0024bGd()
	{
		return _0024mxA._0024Mid();
	}

	public void _0024BGd(int _1)
	{
		_0024MxA._0024ZiC(_1);
	}

	public void _0024cGd(GameFunctionType _1)
	{
		_0024MxA._0024ziC();
		int num = _0024MxA._0024fbC();
		int num2 = _0024MxA._0024QeC();
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharacterLevelUp, num2, num, (int)_1);
		m_env._0024Cjd(gameEventDefault);
	}

	public void _0024CGd(int _1, GameFunctionType _1)
	{
		int num = _0024MxA._0024fbC();
		while (_0024MxA._0024fbC() < _1 && _0024MxA._0024fbC() < _0024hGd())
		{
			_0024cGd(_1);
		}
		int num2 = _0024MxA._0024fbC();
		int num3 = _0024MxA._0024QeC();
		_0024Trb("LevelUpToLevel: charId:{0} oldLevel:{1} newLevel:{2} causeId:{3}", num3, num, num2, (int)_1);
		if (num != num2)
		{
			_0024qQb(num3, num2, (int)_0024MxA._0024gbC(), (int)_1);
		}
	}

	private void _0024qQb(int _1, int _1, int _1, int _1)
	{
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharacterLevelUpToLevel, _1, _1, _1, _1);
		m_env._0024Cjd(gameEventDefault);
	}

	private bool _0024QQb()
	{
		ConfigDataCharacterLevelInfo configDataCharacterLevelInfo = null;
		foreach (KeyValuePair<int, ConfigDataCharacterLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterLevelInfo())
		{
			if (configDataCharacterLevelInfo == null || configDataCharacterLevelInfo.ID < item.Value.ID)
			{
				configDataCharacterLevelInfo = item.Value;
			}
		}
		if (configDataCharacterLevelInfo == null)
		{
			_0024Urb("英雄登记表无数据");
			return true;
		}
		int num = _0024MxA._0024fbC();
		if (_0024mxA._0024Mid() >= configDataCharacterLevelInfo.Exp)
		{
			return num == configDataCharacterLevelInfo.ID;
		}
		return false;
	}

	public bool _0024HGd(out int _1)
	{
		int num = _0024MxA._0024fbC();
		ConfigDataCharacterLevelInfo configDataCharacterLevelInfo = ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(num);
		int num2 = _0024hGd();
		if (num == num2 && _0024mxA._0024Mid() >= configDataCharacterLevelInfo.Exp)
		{
			_1 = 2006;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024DGd(out int _1)
	{
		if (_0024dGd())
		{
			_1 = 3201;
			return false;
		}
		_1 = 0;
		return true;
	}

	public ItemInfo _0024EGd()
	{
		int num = _0024MxA._0024FbC();
		int count = _0024oxA.UpStarCounts.get_Item(num - 1);
		int composeAndUpStarItemId = _0024oxA.ComposeAndUpStarItemId;
		return new ItemInfo
		{
			ItemType = ItemType.ItemType_CharacterFragment,
			ItemId = composeAndUpStarItemId,
			Count = count
		};
	}

	public ItemInfo _0024fGd()
	{
		int num = _0024MxA._0024FbC();
		int num2 = 0;
		for (int i = num; i < _0024oxA.FullStarCount; i++)
		{
			num2 += _0024oxA.UpStarCounts.get_Item(i - 1);
		}
		int composeAndUpStarItemId = _0024oxA.ComposeAndUpStarItemId;
		return new ItemInfo
		{
			ItemType = ItemType.ItemType_CharacterFragment,
			ItemId = composeAndUpStarItemId,
			Count = num2
		};
	}

	public bool _0024eGd(out int _1)
	{
		if (!_0024DGd(out _1))
		{
			return false;
		}
		_0024MxA._0024aIC();
		int num = _0024MxA._0024QeC();
		int num2 = _0024MxA._0024FbC();
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharacterStarUp, num, num2);
		m_env._0024Cjd(gameEventDefault);
		return true;
	}

	public bool _0024dGd()
	{
		int num = _0024MxA._0024QeC();
		ConfigDataCharacterStarGrowInfo configDataCharacterStarGrowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(num);
		return _0024MxA._0024FbC() >= configDataCharacterStarGrowInfo.FullStarCount;
	}

	public void _0024NGd()
	{
		_0024mxA._0024Oid();
	}

	public void _0024oGd(ConfigDataShenlinjindanInfo _1)
	{
		_0024CGd(_1.CharLevel, GameFunctionType.GameFunctionType_Shenlinjindan);
	}

	public bool _0024iGd(int _1, out int _1)
	{
		if (!_0024nxA.AllSkin.Contains(_1))
		{
			_1 = 3228;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024IGd(int _1, out int _1)
	{
		if (!_0024iGd(_1, out _1))
		{
			return false;
		}
		_0024mxA._0024pid(_1);
		_1 = 0;
		return true;
	}

	public HashSet<int> _0024jGd()
	{
		return _0024mxA._0024qid();
	}

	public void _0024JGd(int _1)
	{
		_0024mxA._0024Pid(_1);
		int arg = _0024MxA._0024QeC();
		if (_0024OxA != null)
		{
			_0024OxA(arg, _1);
		}
	}

	public void _0024kGd(int _1)
	{
		_0024mxA._0024rid(_1);
	}

	public HashSet<int> _0024KGd()
	{
		return _0024mxA._0024Rid();
	}

	public int _0024rQb()
	{
		return _0024mxA._0024sid().CurrentSkillEffectId;
	}

	public bool _0024lGd(int _1, out int _1)
	{
		if (_1 == 0)
		{
			_1 = 0;
			return true;
		}
		ConfigDataCharacterSkillEffectInfo configDataCharacterSkillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkillEffectInfo(_1);
		if (configDataCharacterSkillEffectInfo == null)
		{
			_1 = 3244;
			return false;
		}
		if (configDataCharacterSkillEffectInfo.CharId != _0024MxA._0024QeC())
		{
			_1 = 3246;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024LGd(int _1, out int _1)
	{
		if (!_0024lGd(_1, out _1))
		{
			return false;
		}
		_0024mxA._0024Qid(_1);
		_1 = 0;
		return true;
	}

	public ConfigDataCharacterInfo _0024mGd()
	{
		return _0024NxA;
	}

	public CharacterInfo _0024nGd()
	{
		return _0024mxA._0024sid();
	}

	public void _0024MGd()
	{
		_0024mxA._0024oid();
	}
}
