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

	public override bool _0024GIC()
	{
		base._0024GIC();
		_0024oJ = m_owner._0024Qcd();
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		return true;
	}

	public bool _0024zDC()
	{
		ActorSign actorSign = _0024oJ._0024gbC();
		if (actorSign != ActorSign.ActorSign_God)
		{
			return actorSign == ActorSign.ActorSign_Demon;
		}
		return true;
	}

	public CharInstanceGodDemonRefInfo _0024kJC()
	{
		return _0024NJ._0024NnC();
	}

	public ConfigDataCharacterBaseGodDemonInfo _0024ZDC()
	{
		if (!_0024zDC())
		{
			return null;
		}
		if (_0024a == null)
		{
			_0024a = ConfigDataLoader.Instance.GetConfigDataCharacterBaseGodDemonInfo((int)_0024oJ._0024gbC());
		}
		return _0024a;
	}

	public bool _0024aeC(bool _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024zDC())
		{
			_1 = 15151;
			return false;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = _0024ZDC();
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
		if (_0024oJ._0024FbC() < configDataCharGodDemonLinkSlotInfo.UnLockStar)
		{
			_1 = 15153;
			return false;
		}
		return true;
	}

	public int _0024AeC(bool _1, int _1)
	{
		if (!_0024zDC())
		{
			return 0;
		}
		return _0024NJ._0024onC(_1, _1);
	}

	public int _0024beC(bool _1, int _1)
	{
		if (!_0024zDC())
		{
			return 0;
		}
		int num = _0024NJ._0024OnC(_1, _1);
		return ConfigDataLoader.Instance.GetConfigDataGodDemonLinkSlotRatioInfo(num)?.Ratio ?? 0;
	}

	public Dictionary<ActorSign, int> _0024KJC(bool _1, List<int> _1)
	{
		Dictionary<ActorSign, int> dictionary = new Dictionary<ActorSign, int>(EqualityComparer.s_actorSignComparer);
		if (!_0024zDC())
		{
			return dictionary;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = _0024ZDC();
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
			int num = _0024NJ._0024OnC(_1, item);
			int num2 = _0024NJ._0024onC(_1, item);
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

	public bool _0024BeC(bool _1, out ActorSign _1)
	{
		_1 = ActorSign.ActorSign_Fire;
		if (!_0024zDC())
		{
			return false;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = _0024ZDC();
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
			int num = _0024NJ._0024onC(_1, item);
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

	public int _0024ceC(bool _1, List<int> _1 = null)
	{
		if (!_0024zDC())
		{
			return 0;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = _0024ZDC();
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
			int num2 = _0024NJ._0024onC(_1, item);
			if (num2 > 0 && (_1 == null || !_1.Contains(num2)))
			{
				num++;
			}
		}
		return num;
	}

	public bool _0024lJC(bool _1, List<int> _1, out int _1)
	{
		_1 = 0;
		if (!_0024zDC())
		{
			return false;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = _0024ZDC();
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
			int num = _0024NJ._0024onC(_1, item);
			if (num <= 0)
			{
				return false;
			}
			if (_1 != null && _1.Contains(num))
			{
				return false;
			}
		}
		if (!_0024BeC(_1, out var _2))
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

	public int _0024CeC(bool _1, List<int> _1, ActorSign _1)
	{
		if (!_0024zDC())
		{
			return 0;
		}
		if (!_0024BeC(_1, out var _2))
		{
			return 0;
		}
		if (ActorSignMultHelper.GetActorSignRestraint(_2, _1) <= 0)
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<ActorSign, int> item in _0024KJC(_1, _1))
		{
			num += item.Value;
		}
		if (num > 0 && _0024lJC(_1, _1, out var _3))
		{
			num += _3;
		}
		return num;
	}

	public bool _0024EeC(bool _1, int _1, int _1, int _1, out int _1)
	{
		if (!_0024aeC(_1, _1, out _1))
		{
			return false;
		}
		int num = _0024NJ._0024onC(_1, _1);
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
			ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = _0024ZDC();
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
			if (_0024BeC(_1, out var _2) && _2 != configDataCharacterInfo.ActorSign)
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

	public int _0024feC(bool _1, int _1, int _1, int _1)
	{
		if (!_0024zDC())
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
				DebugUtility._0024Pdb("CharacterGodDemonCharJoinSlot goddemon:{0} bAttackOrDefend:{1} slotId:{2} charId:{3} charStar:{4} not get ratioConf", _0024oJ._0024QeC(), _1, _1, _1, _1);
			}
		}
		return _0024NJ._0024PnC(_1, _1, _1, num);
	}

	public void _0024FeC(int _1)
	{
		if (_0024zDC() && _1 > 0)
		{
			_0024NJ._0024qnC(_1);
		}
	}

	public IEnumerable<int> _0024geC()
	{
		if (!_0024zDC())
		{
			yield break;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = _0024ZDC();
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			yield break;
		}
		foreach (int attackLinkSlotId in configDataCharacterBaseGodDemonInfo.AttackLinkSlotIds)
		{
			int num = _0024NJ._0024onC(_1: true, attackLinkSlotId);
			if (num > 0)
			{
				yield return num;
			}
		}
		foreach (int defendLinkSlotId in configDataCharacterBaseGodDemonInfo.DefendLinkSlotIds)
		{
			int num2 = _0024NJ._0024onC(_1: false, defendLinkSlotId);
			if (num2 > 0)
			{
				yield return num2;
			}
		}
	}

	public int _0024GeC(int _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024zDC())
		{
			_1 = 15151;
			return 0;
		}
		if (!_0024NJ._0024QnC(_1, out var _2, out var _3, out var _))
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
				_0024NJ._0024rnC(_2, _3, ratioByParam.ID);
				return ratioByParam.ID;
			}
		}
		_1 = 3101;
		return 0;
	}

	public List<int> _0024deC(bool _1)
	{
		List<int> list = new List<int>();
		if (!_0024zDC())
		{
			return list;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = _0024ZDC();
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
			int num = _0024NJ._0024pnC(_1, item);
			if (num == int.MaxValue)
			{
				if (_0024aeC(_1, item, out var _))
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

	public List<int> _0024DeC(bool _1)
	{
		List<int> list = new List<int>();
		if (!_0024zDC())
		{
			return list;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = _0024ZDC();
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
			if (_0024NJ._0024onC(_1, item) <= 0 && _0024aeC(_1, item, out var _))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public void _0024eeC(bool _1, ActorSign? _1, int? _1)
	{
	}
}
