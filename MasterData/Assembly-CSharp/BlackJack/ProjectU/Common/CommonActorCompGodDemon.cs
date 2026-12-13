using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompGodDemon : CommonActorCompBase, ICommonActorCompGodDemon, ICommonActorComp, ICommonActorGodDemon
{
	private ICommonActorGodDemonDataContainer _0024NJ;

	private ICommonActorCompBasic _0024oJ;

	[CompilerGenerated]
	private ConfigDataCharacterBaseGodDemonInfo _0024OJ;

	private ConfigDataCharacterBaseGodDemonInfo _0024a
	{
		[CompilerGenerated]
		get
		{
			return _0024OJ;
		}
		[CompilerGenerated]
		set
		{
			_0024OJ = value;
		}
	}

	public CommonActorCompGodDemon(ICommonActorCompOwner _1, ICommonActorGodDemonDataContainer _1)
		: base(_1)
	{
		_0024NJ = _1;
	}

	public override bool _0024dnC()
	{
		base._0024dnC();
		_0024oJ = m_owner._0024SGd();
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		return true;
	}

	public bool _0024UiC()
	{
		ActorSign actorSign = _0024oJ._0024cFC();
		if (actorSign != ActorSign.ActorSign_God)
		{
			return actorSign == ActorSign.ActorSign_Demon;
		}
		return true;
	}

	public CharInstanceGodDemonRefInfo _0024GoC()
	{
		return _0024NJ._0024KRC();
	}

	public ConfigDataCharacterBaseGodDemonInfo _0024viC()
	{
		if (!_0024UiC())
		{
			return null;
		}
		if (_0024a == null)
		{
			_0024a = ConfigDataLoader.Instance.GetConfigDataCharacterBaseGodDemonInfo((int)_0024oJ._0024cFC());
		}
		return _0024a;
	}

	public bool _0024ViC(bool _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024UiC())
		{
			_1 = 15151;
			return false;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = _0024viC();
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			_1 = -111;
			return false;
		}
		RepeatedField<int> repeatedField = configDataCharacterBaseGodDemonInfo.DefendLinkSlotIds;
		if (_1)
		{
			repeatedField = configDataCharacterBaseGodDemonInfo.AttackLinkSlotIds;
		}
		if (!repeatedField.Contains(_1))
		{
			_1 = 15152;
			return false;
		}
		ConfigDataCharGodDemonLinkSlotInfo configDataCharGodDemonLinkSlotInfo = ConfigDataLoader.Instance.GetConfigDataCharGodDemonLinkSlotInfo(_1);
		if (configDataCharGodDemonLinkSlotInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (_0024oJ._0024BFC() < configDataCharGodDemonLinkSlotInfo.UnLockStar)
		{
			_1 = 15153;
			return false;
		}
		return true;
	}

	public int _0024wiC(bool _1, int _1)
	{
		if (!_0024UiC())
		{
			return 0;
		}
		return _0024NJ._0024lRC(_1, _1);
	}

	public int _0024WiC(bool _1, int _1)
	{
		if (!_0024UiC())
		{
			return 0;
		}
		int num = _0024NJ._0024LRC(_1, _1);
		return ConfigDataLoader.Instance.GetConfigDataGodDemonLinkSlotRatioInfo(num)?.Ratio ?? 0;
	}

	public Dictionary<ActorSign, int> _0024hoC(bool _1, List<int> _1)
	{
		Dictionary<ActorSign, int> dictionary = new Dictionary<ActorSign, int>(EqualityComparer.s_actorSignComparer);
		if (!_0024UiC())
		{
			return dictionary;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = _0024viC();
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			return dictionary;
		}
		RepeatedField<int> repeatedField = configDataCharacterBaseGodDemonInfo.DefendLinkSlotIds;
		if (_1)
		{
			repeatedField = configDataCharacterBaseGodDemonInfo.AttackLinkSlotIds;
		}
		foreach (int item in repeatedField)
		{
			int num = _0024NJ._0024LRC(_1, item);
			int num2 = _0024NJ._0024lRC(_1, item);
			if (num != 0 && num2 != 0)
			{
				ConfigDataGodDemonLinkSlotRatioInfo configDataGodDemonLinkSlotRatioInfo = ConfigDataLoader.Instance.GetConfigDataGodDemonLinkSlotRatioInfo(num);
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num2);
				if (configDataGodDemonLinkSlotRatioInfo != null && configDataCharacterInfo != null && (_1 == null || !_1.Contains(num2)))
				{
					int value = 0;
					dictionary.TryGetValue(configDataCharacterInfo.ActorSign, out value);
					value += configDataGodDemonLinkSlotRatioInfo.Ratio;
					dictionary.set_Item(configDataCharacterInfo.ActorSign, value);
				}
			}
		}
		return dictionary;
	}

	public bool _0024xiC(bool _1, out ActorSign _1)
	{
		_1 = ActorSign.ActorSign_Fire;
		if (!_0024UiC())
		{
			return false;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = _0024viC();
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			return false;
		}
		RepeatedField<int> repeatedField = configDataCharacterBaseGodDemonInfo.DefendLinkSlotIds;
		if (_1)
		{
			repeatedField = configDataCharacterBaseGodDemonInfo.AttackLinkSlotIds;
		}
		foreach (int item in repeatedField)
		{
			int num = _0024NJ._0024lRC(_1, item);
			if (num > 0)
			{
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
				if (configDataCharacterInfo != null)
				{
					_1 = configDataCharacterInfo.ActorSign;
					return true;
				}
			}
		}
		return false;
	}

	public int _0024XiC(bool _1, List<int> _1 = null)
	{
		if (!_0024UiC())
		{
			return 0;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = _0024viC();
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			return 0;
		}
		List<int> list = configDataCharacterBaseGodDemonInfo.DefendLinkSlotIds;
		if (_1)
		{
			list = configDataCharacterBaseGodDemonInfo.AttackLinkSlotIds;
		}
		int num = 0;
		foreach (int item in list)
		{
			int num2 = _0024NJ._0024lRC(_1, item);
			if (num2 > 0 && (_1 == null || !_1.Contains(num2)))
			{
				num++;
			}
		}
		return num;
	}

	public bool _0024HoC(bool _1, List<int> _1, out int _1)
	{
		_1 = 0;
		if (!_0024UiC())
		{
			return false;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = _0024viC();
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			return false;
		}
		List<int> list = configDataCharacterBaseGodDemonInfo.DefendLinkSlotIds;
		if (_1)
		{
			list = configDataCharacterBaseGodDemonInfo.AttackLinkSlotIds;
		}
		foreach (int item in list)
		{
			int num = _0024NJ._0024lRC(_1, item);
			if (num <= 0)
			{
				return false;
			}
			if (_1 != null && _1.Contains(num))
			{
				return false;
			}
		}
		if (!_0024xiC(_1, out var _2))
		{
			return false;
		}
		List<LinkExtInfo> list2 = configDataCharacterBaseGodDemonInfo.DefendLinkExtRatioes;
		if (_1)
		{
			list2 = configDataCharacterBaseGodDemonInfo.AttackLinkExtRatioes;
		}
		if (list2 == null)
		{
			return false;
		}
		foreach (LinkExtInfo item2 in list2)
		{
			if (item2.Sign == _2)
			{
				_1 = item2.Ratio;
				return true;
			}
		}
		return false;
	}

	public int _0024yiC(bool _1, List<int> _1, ActorSign _1)
	{
		if (!_0024UiC())
		{
			return 0;
		}
		if (!_0024xiC(_1, out var _2))
		{
			return 0;
		}
		if (ActorSignMultHelper.GetActorSignRestraint(_2, _1) <= 0)
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<ActorSign, int> item in _0024hoC(_1, _1))
		{
			num += item.Value;
		}
		if (num > 0 && _0024HoC(_1, _1, out var _3))
		{
			num += _3;
		}
		return num;
	}

	public bool _0024aIC(bool _1, int _1, int _1, int _1, out int _1)
	{
		if (!_0024ViC(_1, _1, out _1))
		{
			return false;
		}
		int num = _0024NJ._0024lRC(_1, _1);
		if (num == _1)
		{
			_1 = 15158;
			return false;
		}
		if (num > 0 && _1 > 0)
		{
			_1 = 15160;
			return false;
		}
		if (_1 > 0)
		{
			ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = _0024viC();
			ConfigDataCharGodDemonLinkSlotInfo configDataCharGodDemonLinkSlotInfo = ConfigDataLoader.Instance.GetConfigDataCharGodDemonLinkSlotInfo(_1);
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
			if (configDataCharacterInfo == null || configDataCharGodDemonLinkSlotInfo == null)
			{
				_1 = 3101;
				return false;
			}
			List<ActorSign> list = configDataCharacterBaseGodDemonInfo.DefendSign;
			if (_1)
			{
				list = configDataCharacterBaseGodDemonInfo.AttackSign;
			}
			if (!list.Contains(configDataCharacterInfo.ActorSign))
			{
				_1 = 15155;
				return false;
			}
			List<Rarity> list2 = configDataCharacterBaseGodDemonInfo.DefendRarity;
			if (_1)
			{
				list2 = configDataCharacterBaseGodDemonInfo.AttackRarity;
			}
			if (!list2.Contains(configDataCharacterInfo.GetRarity(_1)))
			{
				_1 = 15156;
				return false;
			}
			if (_0024xiC(_1, out var _2) && _2 != configDataCharacterInfo.ActorSign)
			{
				_1 = 15162;
				return false;
			}
			if (configDataCharGodDemonLinkSlotInfo.GetRatioByParam(configDataCharacterInfo.GetRarity(_1), _1) == null)
			{
				_1 = 15156;
				return false;
			}
		}
		return true;
	}

	public int _0024AIC(bool _1, int _1, int _1, int _1)
	{
		if (!_0024UiC())
		{
			return 0;
		}
		int num = 0;
		if (_1 > 0)
		{
			ConfigDataCharGodDemonLinkSlotInfo configDataCharGodDemonLinkSlotInfo = ConfigDataLoader.Instance.GetConfigDataCharGodDemonLinkSlotInfo(_1);
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
			if (configDataCharacterInfo != null && configDataCharGodDemonLinkSlotInfo != null)
			{
				ConfigDataGodDemonLinkSlotRatioInfo ratioByParam = configDataCharGodDemonLinkSlotInfo.GetRatioByParam(configDataCharacterInfo.GetRarity(_1), _1);
				if (ratioByParam != null)
				{
					num = ratioByParam.ID;
				}
			}
			if (num == 0)
			{
				DebugUtility._0024rdb("CharacterGodDemonCharJoinSlot goddemon:{0} bAttackOrDefend:{1} slotId:{2} charId:{3} charStar:{4} not get ratioConf", _0024oJ._0024MIC(), _1, _1, _1, _1);
			}
		}
		return _0024NJ._0024MRC(_1, _1, _1, num);
	}

	public void _0024bIC(int _1)
	{
		if (_0024UiC() && _1 > 0)
		{
			_0024NJ._0024nRC(_1);
		}
	}

	public IEnumerable<int> _0024BIC()
	{
		if (!_0024UiC())
		{
			yield break;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = _0024viC();
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			yield break;
		}
		foreach (int attackLinkSlotId in configDataCharacterBaseGodDemonInfo.AttackLinkSlotIds)
		{
			int num = _0024NJ._0024lRC(_1: true, attackLinkSlotId);
			if (num > 0)
			{
				yield return num;
			}
		}
		foreach (int defendLinkSlotId in configDataCharacterBaseGodDemonInfo.DefendLinkSlotIds)
		{
			int num2 = _0024NJ._0024lRC(_1: false, defendLinkSlotId);
			if (num2 > 0)
			{
				yield return num2;
			}
		}
	}

	public int _0024cIC(int _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024UiC())
		{
			_1 = 15151;
			return 0;
		}
		if (!_0024NJ._0024NRC(_1, out var _2, out var _3, out var _))
		{
			_1 = 15161;
			return 0;
		}
		ConfigDataCharGodDemonLinkSlotInfo configDataCharGodDemonLinkSlotInfo = ConfigDataLoader.Instance.GetConfigDataCharGodDemonLinkSlotInfo(_3);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1);
		if (configDataCharacterInfo != null && configDataCharGodDemonLinkSlotInfo != null)
		{
			ConfigDataGodDemonLinkSlotRatioInfo ratioByParam = configDataCharGodDemonLinkSlotInfo.GetRatioByParam(configDataCharacterInfo.GetRarity(_1), _1);
			if (ratioByParam != null)
			{
				_0024NJ._0024oRC(_2, _3, ratioByParam.ID);
				return ratioByParam.ID;
			}
		}
		_1 = 3101;
		return 0;
	}

	public List<int> _0024YiC(bool _1)
	{
		List<int> list = new List<int>();
		if (!_0024UiC())
		{
			return list;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = _0024viC();
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			return list;
		}
		List<int> list2 = configDataCharacterBaseGodDemonInfo.DefendLinkSlotIds;
		if (_1)
		{
			list2 = configDataCharacterBaseGodDemonInfo.AttackLinkSlotIds;
		}
		List<int[]> list3 = new List<int[]>();
		List<int> list4 = new List<int>();
		foreach (int item in list2)
		{
			int num = _0024NJ._0024mRC(_1, item);
			if (num == int.MaxValue)
			{
				if (_0024ViC(_1, item, out var _))
				{
					list3.Add(new int[2] { item, num });
				}
				else
				{
					list4.Add(item);
				}
			}
			else
			{
				list3.Add(new int[2] { item, num });
			}
		}
		list3.Sort((int[] array, int[] array2) => array[1] - array2[1]);
		foreach (int[] item2 in list3)
		{
			list.Add(item2[0]);
		}
		list.AddRange(list4);
		return list;
	}

	public List<int> _0024ziC(bool _1)
	{
		List<int> list = new List<int>();
		if (!_0024UiC())
		{
			return list;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = _0024viC();
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			return list;
		}
		List<int> list2 = configDataCharacterBaseGodDemonInfo.DefendLinkSlotIds;
		if (_1)
		{
			list2 = configDataCharacterBaseGodDemonInfo.AttackLinkSlotIds;
		}
		foreach (int item in list2)
		{
			if (_0024NJ._0024lRC(_1, item) <= 0 && _0024ViC(_1, item, out var _))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public void _0024ZiC(bool _1, ActorSign? _1, int? _1)
	{
	}
}
