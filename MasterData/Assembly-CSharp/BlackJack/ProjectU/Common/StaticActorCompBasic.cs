using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class StaticActorCompBasic : StaticActorCompBase, IStaticActorCompBasic, ICommonActorComp, IStaticActorBasic
{
	private readonly IStaticActorBasicDataContainer _0024dzA;

	private ICommonActorCompBasic _0024DzA;

	private ConfigDataCharacterBaseInfo _0024ezA;

	private ConfigDataCharacterInfo _0024EzA;

	private ConfigDataCharacterStarGrowInfo _0024fzA;

	[CompilerGenerated]
	private Action<int, int> _0024FzA;

	public event Action<int, int> EventOnAddSkin
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = _0024FzA;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024FzA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = _0024FzA;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024FzA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public StaticActorCompBasic(IStaticActorCompOwner _1, IStaticActorBasicDataContainer _1)
		: base(_1)
	{
		_0024dzA = _1;
	}

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		_0024DzA = m_owner._0024SGd();
		_0024ezA = _0024DzA._0024zMC();
		_0024EzA = _0024DzA._0024ZMC();
		int num = _0024DzA._0024MIC();
		_0024fzA = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(num);
		return true;
	}

	public void _0024dld(int _1, GameFunctionType _1)
	{
		if (!_0024kld(out var _))
		{
			return;
		}
		int num = _0024dzA._0024PMd() + _1;
		ConfigDataCharacterLevelInfo configDataCharacterLevelInfo = ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(_0024DzA._0024bFC());
		if (configDataCharacterLevelInfo == null)
		{
			return;
		}
		int num2 = _0024DzA._0024bFC();
		while (num >= configDataCharacterLevelInfo.Exp)
		{
			if (_0024DzA._0024bFC() < _0024Jld())
			{
				_0024DzA._0024VMC();
				num -= configDataCharacterLevelInfo.Exp;
				configDataCharacterLevelInfo = ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(_0024DzA._0024bFC());
				GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharacterLevelUp, _0024DzA._0024MIC(), _0024DzA._0024bFC(), (int)_1);
				m_env._0024FNd(gameEventDefault);
				continue;
			}
			num = configDataCharacterLevelInfo.Exp;
			break;
		}
		_0024dzA._0024qMd(num);
		int num3 = _0024DzA._0024bFC();
		if (num2 != num3)
		{
			_0024TQb(_0024DzA._0024MIC(), num3, (int)_0024DzA._0024cFC(), (int)_1);
		}
	}

	public bool _0024ild(int _1)
	{
		int num = _0024DzA._0024MIC();
		if (ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(num).InitStar > _1)
		{
			return false;
		}
		ConfigDataCharacterStarGrowInfo configDataCharacterStarGrowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(num);
		if (_1 > configDataCharacterStarGrowInfo.FullStarCount)
		{
			return false;
		}
		_0024dzA._0024QMd(_1);
		return true;
	}

	public bool _0024Ild(List<BagItem> _1)
	{
		int num = _0024SQb(_1);
		return _0024sQb(num);
	}

	public bool _0024jld(ItemType _1, int _1, int _1)
	{
		int num = _0024tQb(_1, _1, _1);
		return _0024sQb(num);
	}

	private bool _0024sQb(int _1)
	{
		if (!_0024kld(out var _))
		{
			return false;
		}
		int num = _0024DzA._0024bFC();
		int num2 = _0024dzA._0024PMd();
		ConfigDataCharacterLevelInfo configDataCharacterLevelInfo = ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(num);
		int num3 = _0024Jld();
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

	private int _0024SQb(List<BagItem> _1)
	{
		int num = 0;
		foreach (BagItem item in _1)
		{
			num += _0024tQb(item.m_type, item.m_itemId, item.m_count);
		}
		return num;
	}

	private int _0024tQb(ItemType _1, int _1, int _1)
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

	public int _0024Jld()
	{
		int num = m_env._0024gNd() + 1;
		if (ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(num) != null)
		{
			return num;
		}
		return m_env._0024gNd();
	}

	public int _0024Dld()
	{
		return _0024dzA._0024PMd();
	}

	public void _0024eld(int _1)
	{
		_0024DzA._0024wMC(_1);
	}

	public void _0024Eld(GameFunctionType _1)
	{
		_0024DzA._0024VMC();
		int num = _0024DzA._0024bFC();
		int num2 = _0024DzA._0024MIC();
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharacterLevelUp, num2, num, (int)_1);
		m_env._0024FNd(gameEventDefault);
	}

	public void _0024fld(int _1, GameFunctionType _1)
	{
		int num = _0024DzA._0024bFC();
		while (_0024DzA._0024bFC() < _1 && _0024DzA._0024bFC() < _0024Jld())
		{
			_0024Eld(_1);
		}
		int num2 = _0024DzA._0024bFC();
		int num3 = _0024DzA._0024MIC();
		_0024Wrb("LevelUpToLevel: charId:{0} oldLevel:{1} newLevel:{2} causeId:{3}", num3, num, num2, (int)_1);
		if (num != num2)
		{
			_0024TQb(num3, num2, (int)_0024DzA._0024cFC(), (int)_1);
		}
	}

	private void _0024TQb(int _1, int _1, int _1, int _1)
	{
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharacterLevelUpToLevel, _1, _1, _1, _1);
		m_env._0024FNd(gameEventDefault);
	}

	private bool _0024uQb()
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
			_0024Xrb("英雄登记表无数据");
			return true;
		}
		int num = _0024DzA._0024bFC();
		if (_0024dzA._0024PMd() >= configDataCharacterLevelInfo.Exp)
		{
			return num == configDataCharacterLevelInfo.ID;
		}
		return false;
	}

	public bool _0024kld(out int _1)
	{
		int num = _0024DzA._0024bFC();
		ConfigDataCharacterLevelInfo configDataCharacterLevelInfo = ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(num);
		int num2 = _0024Jld();
		if (num == num2 && _0024dzA._0024PMd() >= configDataCharacterLevelInfo.Exp)
		{
			_1 = 2006;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024gld(out int _1)
	{
		if (_0024Fld())
		{
			_1 = 3201;
			return false;
		}
		_1 = 0;
		return true;
	}

	public ItemInfo _0024hld()
	{
		int num = _0024DzA._0024BFC();
		int count = _0024fzA.UpStarCounts.get_Item(num - 1);
		int composeAndUpStarItemId = _0024fzA.ComposeAndUpStarItemId;
		return new ItemInfo
		{
			ItemType = ItemType.ItemType_CharacterFragment,
			ItemId = composeAndUpStarItemId,
			Count = count
		};
	}

	public ItemInfo _0024Hld()
	{
		int num = _0024DzA._0024BFC();
		int num2 = 0;
		for (int i = num; i < _0024fzA.FullStarCount; i++)
		{
			num2 += _0024fzA.UpStarCounts.get_Item(i - 1);
		}
		int composeAndUpStarItemId = _0024fzA.ComposeAndUpStarItemId;
		return new ItemInfo
		{
			ItemType = ItemType.ItemType_CharacterFragment,
			ItemId = composeAndUpStarItemId,
			Count = num2
		};
	}

	public bool _0024Gld(out int _1)
	{
		if (!_0024gld(out _1))
		{
			return false;
		}
		_0024DzA._0024WMC();
		int num = _0024DzA._0024MIC();
		int num2 = _0024DzA._0024BFC();
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharacterStarUp, num, num2);
		m_env._0024FNd(gameEventDefault);
		return true;
	}

	public bool _0024Fld()
	{
		int num = _0024DzA._0024MIC();
		ConfigDataCharacterStarGrowInfo configDataCharacterStarGrowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(num);
		return _0024DzA._0024BFC() >= configDataCharacterStarGrowInfo.FullStarCount;
	}

	public void _0024qld()
	{
		_0024dzA._0024RMd();
	}

	public void _0024Qld(ConfigDataShenlinjindanInfo _1)
	{
		_0024fld(_1.CharLevel, GameFunctionType.GameFunctionType_Shenlinjindan);
	}

	public bool _0024Kld(int _1, out int _1)
	{
		if (!_0024ezA.AllSkin.Contains(_1))
		{
			_1 = 3228;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024lld(int _1, out int _1)
	{
		if (!_0024Kld(_1, out _1))
		{
			return false;
		}
		_0024dzA._0024sMd(_1);
		_1 = 0;
		return true;
	}

	public HashSet<int> _0024Lld()
	{
		return _0024dzA._0024tMd();
	}

	public void _0024mld(int _1)
	{
		_0024dzA._0024SMd(_1);
		int arg = _0024DzA._0024MIC();
		if (_0024FzA != null)
		{
			_0024FzA(arg, _1);
		}
	}

	public void _0024Mld(int _1)
	{
		_0024dzA._0024uMd(_1);
	}

	public HashSet<int> _0024nld()
	{
		return _0024dzA._0024UMd();
	}

	public int _0024UQb()
	{
		return _0024dzA._0024vMd().CurrentSkillEffectId;
	}

	public bool _0024Nld(int _1, out int _1)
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
		if (configDataCharacterSkillEffectInfo.CharId != _0024DzA._0024MIC())
		{
			_1 = 3246;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024old(int _1, out int _1)
	{
		if (!_0024Nld(_1, out _1))
		{
			return false;
		}
		_0024dzA._0024TMd(_1);
		_1 = 0;
		return true;
	}

	public ConfigDataCharacterInfo _0024Old()
	{
		return _0024EzA;
	}

	public CharacterInfo _0024Pld()
	{
		return _0024dzA._0024vMd();
	}

	public void _0024pld()
	{
		_0024dzA._0024rMd();
	}
}
