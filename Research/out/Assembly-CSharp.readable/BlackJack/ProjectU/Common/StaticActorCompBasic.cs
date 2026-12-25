using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class StaticActorCompBasic : StaticActorCompBase, IStaticActorCompBasic, ICommonActorComp, IStaticActorBasic
{
	private readonly IStaticActorBasicDataContainer _0024AZA;

	private ICommonActorCompBasic _0024bZA;

	private ConfigDataCharacterBaseInfo _0024BZA;

	private ConfigDataCharacterInfo _0024cZA;

	private ConfigDataCharacterStarGrowInfo _0024CZA;

	[CompilerGenerated]
	private Action<int, int> _0024dZA;

	public event Action<int, int> EventOnAddSkin
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = _0024dZA;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024dZA, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = _0024dZA;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024dZA, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public StaticActorCompBasic(IStaticActorCompOwner p1, IStaticActorBasicDataContainer p2)
		: base(p1)
	{
		_0024AZA = p2;
	}

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		_0024bZA = m_owner._0024UHd();
		_0024BZA = _0024bZA._0024XNC();
		_0024cZA = _0024bZA._0024yNC();
		int p = _0024bZA._0024IJC();
		_0024CZA = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(p);
		return true;
	}

	public void _0024fmd(int p1, GameFunctionType p2)
	{
		if (!_0024mmd(out var _))
		{
			return;
		}
		int num = _0024AZA._0024RNd() + p1;
		ConfigDataCharacterLevelInfo configDataCharacterLevelInfo = ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(_0024bZA._0024WgC());
		if (configDataCharacterLevelInfo == null)
		{
			return;
		}
		int num2 = _0024bZA._0024WgC();
		while (num >= configDataCharacterLevelInfo.Exp)
		{
			if (_0024bZA._0024WgC() < _0024Lmd())
			{
				_0024bZA._0024uNC();
				num -= configDataCharacterLevelInfo.Exp;
				configDataCharacterLevelInfo = ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(_0024bZA._0024WgC());
				GameEventDefault p4 = new GameEventDefault(GameEventIdDefine.CharacterLevelUp, _0024bZA._0024IJC(), _0024bZA._0024WgC(), (int)p2);
				m_env._0024HOd(p4);
				continue;
			}
			num = configDataCharacterLevelInfo.Exp;
			break;
		}
		_0024AZA._0024sNd(num);
		int num3 = _0024bZA._0024WgC();
		if (num2 != num3)
		{
			_0024bRb(_0024bZA._0024IJC(), num3, (int)_0024bZA._0024XgC(), (int)p2);
		}
	}

	public bool _0024kmd(int p1)
	{
		int p2 = _0024bZA._0024IJC();
		if (ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p2).InitStar > p1)
		{
			return false;
		}
		ConfigDataCharacterStarGrowInfo configDataCharacterStarGrowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(p2);
		if (p1 > configDataCharacterStarGrowInfo.FullStarCount)
		{
			return false;
		}
		_0024AZA._0024SNd(p1);
		return true;
	}

	public bool _0024Kmd(List<BagItem> p1)
	{
		int p2 = _0024aRb(p1);
		return _0024Zrb(p2);
	}

	public bool _0024lmd(ItemType p1, int p2, int p3)
	{
		int p4 = _0024ARb(p1, p2, p3);
		return _0024Zrb(p4);
	}

	private bool _0024Zrb(int p1)
	{
		if (!_0024mmd(out var _))
		{
			return false;
		}
		int num = _0024bZA._0024WgC();
		int num2 = _0024AZA._0024RNd();
		ConfigDataCharacterLevelInfo configDataCharacterLevelInfo = ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(num);
		int num3 = _0024Lmd();
		if (num == num3 && num2 == configDataCharacterLevelInfo.Exp)
		{
			return false;
		}
		int num4 = num2 + p1;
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

	private int _0024aRb(List<BagItem> p1)
	{
		int num = 0;
		foreach (BagItem item in p1)
		{
			num += _0024ARb(item.m_type, item.m_itemId, item.m_count);
		}
		return num;
	}

	private int _0024ARb(ItemType p1, int p2, int p3)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p2);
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
		return configDataItemInfo.FunParams.get_Item(0) * p3;
	}

	public int _0024Lmd()
	{
		int num = m_env._0024iOd() + 1;
		if (ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(num) != null)
		{
			return num;
		}
		return m_env._0024iOd();
	}

	public int _0024Fmd()
	{
		return _0024AZA._0024RNd();
	}

	public void _0024gmd(int p1)
	{
		_0024bZA._0024UNC(p1);
	}

	public void _0024Gmd(GameFunctionType p1)
	{
		_0024bZA._0024uNC();
		int p2 = _0024bZA._0024WgC();
		int p3 = _0024bZA._0024IJC();
		GameEventDefault p4 = new GameEventDefault(GameEventIdDefine.CharacterLevelUp, p3, p2, (int)p1);
		m_env._0024HOd(p4);
	}

	public void _0024hmd(int p1, GameFunctionType p2)
	{
		int num = _0024bZA._0024WgC();
		while (_0024bZA._0024WgC() < p1 && _0024bZA._0024WgC() < _0024Lmd())
		{
			_0024Gmd(p2);
		}
		int num2 = _0024bZA._0024WgC();
		int num3 = _0024bZA._0024IJC();
		_0024esb("LevelUpToLevel: charId:{0} oldLevel:{1} newLevel:{2} causeId:{3}", num3, num, num2, (int)p2);
		if (num != num2)
		{
			_0024bRb(num3, num2, (int)_0024bZA._0024XgC(), (int)p2);
		}
	}

	private void _0024bRb(int p1, int p2, int p3, int p4)
	{
		GameEventDefault p5 = new GameEventDefault(GameEventIdDefine.CharacterLevelUpToLevel, p1, p2, p3, p4);
		m_env._0024HOd(p5);
	}

	private bool _0024BRb()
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
			_0024fsb("英雄登记表无数据");
			return true;
		}
		int num = _0024bZA._0024WgC();
		if (_0024AZA._0024RNd() >= configDataCharacterLevelInfo.Exp)
		{
			return num == configDataCharacterLevelInfo.ID;
		}
		return false;
	}

	public bool _0024mmd(out int p1)
	{
		int num = _0024bZA._0024WgC();
		ConfigDataCharacterLevelInfo configDataCharacterLevelInfo = ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(num);
		int num2 = _0024Lmd();
		if (num == num2 && _0024AZA._0024RNd() >= configDataCharacterLevelInfo.Exp)
		{
			p1 = 2006;
			return false;
		}
		p1 = 0;
		return true;
	}

	public bool _0024imd(out int p1)
	{
		if (_0024Hmd())
		{
			p1 = 3201;
			return false;
		}
		p1 = 0;
		return true;
	}

	public ItemInfo _0024jmd()
	{
		int num = _0024bZA._0024xgC();
		int count = _0024CZA.UpStarCounts.get_Item(num - 1);
		int composeAndUpStarItemId = _0024CZA.ComposeAndUpStarItemId;
		return new ItemInfo
		{
			ItemType = ItemType.ItemType_CharacterFragment,
			ItemId = composeAndUpStarItemId,
			Count = count
		};
	}

	public ItemInfo _0024Jmd()
	{
		int num = _0024bZA._0024xgC();
		int num2 = 0;
		for (int i = num; i < _0024CZA.FullStarCount; i++)
		{
			num2 += _0024CZA.UpStarCounts.get_Item(i - 1);
		}
		int composeAndUpStarItemId = _0024CZA.ComposeAndUpStarItemId;
		return new ItemInfo
		{
			ItemType = ItemType.ItemType_CharacterFragment,
			ItemId = composeAndUpStarItemId,
			Count = num2
		};
	}

	public bool _0024Imd(out int p1)
	{
		if (!_0024imd(out p1))
		{
			return false;
		}
		_0024bZA._0024vNC();
		int p2 = _0024bZA._0024IJC();
		int p3 = _0024bZA._0024xgC();
		GameEventDefault p4 = new GameEventDefault(GameEventIdDefine.CharacterStarUp, p2, p3);
		m_env._0024HOd(p4);
		return true;
	}

	public bool _0024Hmd()
	{
		int p = _0024bZA._0024IJC();
		ConfigDataCharacterStarGrowInfo configDataCharacterStarGrowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(p);
		return _0024bZA._0024xgC() >= configDataCharacterStarGrowInfo.FullStarCount;
	}

	public void _0024smd()
	{
		_0024AZA._0024TNd();
	}

	public void _0024Smd(ConfigDataShenlinjindanInfo p1)
	{
		_0024hmd(p1.CharLevel, GameFunctionType.GameFunctionType_Shenlinjindan);
	}

	public bool _0024Mmd(int p1, out int p2)
	{
		if (!_0024BZA.AllSkin.Contains(p1))
		{
			p2 = 3228;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024nmd(int p1, out int p2)
	{
		if (!_0024Mmd(p1, out p2))
		{
			return false;
		}
		_0024AZA._0024uNd(p1);
		p2 = 0;
		return true;
	}

	public HashSet<int> _0024Nmd()
	{
		return _0024AZA._0024vNd();
	}

	public void _0024omd(int p1)
	{
		_0024AZA._0024UNd(p1);
		int arg = _0024bZA._0024IJC();
		if (_0024dZA != null)
		{
			_0024dZA(arg, p1);
		}
	}

	public void _0024Omd(int p1)
	{
		_0024AZA._0024wNd(p1);
	}

	public HashSet<int> _0024pmd()
	{
		return _0024AZA._0024WNd();
	}

	public int _0024cRb()
	{
		return _0024AZA._0024xNd().CurrentSkillEffectId;
	}

	public bool _0024Pmd(int p1, out int p2)
	{
		if (p1 == 0)
		{
			p2 = 0;
			return true;
		}
		ConfigDataCharacterSkillEffectInfo configDataCharacterSkillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkillEffectInfo(p1);
		if (configDataCharacterSkillEffectInfo == null)
		{
			p2 = 3244;
			return false;
		}
		if (configDataCharacterSkillEffectInfo.CharId != _0024bZA._0024IJC())
		{
			p2 = 3246;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024qmd(int p1, out int p2)
	{
		if (!_0024Pmd(p1, out p2))
		{
			return false;
		}
		_0024AZA._0024VNd(p1);
		p2 = 0;
		return true;
	}

	public ConfigDataCharacterInfo _0024Qmd()
	{
		return _0024cZA;
	}

	public CharacterInfo _0024Rmd()
	{
		return _0024AZA._0024xNd();
	}

	public void _0024rmd()
	{
		_0024AZA._0024tNd();
	}
}
