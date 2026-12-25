using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using Google.Protobuf.Collections;

namespace BlackJack.ProjectU.Common;

public class CommonActorCompGodDemon : CommonActorCompBase, ICommonActorCompGodDemon, ICommonActorComp, ICommonActorGodDemon
{
	private ICommonActorGodDemonDataContainer _0024oJ;

	private ICommonActorCompBasic _0024OJ;

	[CompilerGenerated]
	private ConfigDataCharacterBaseGodDemonInfo _0024pJ;

	private ConfigDataCharacterBaseGodDemonInfo _0024a
	{
		[CompilerGenerated]
		get
		{
			return _0024pJ;
		}
		[CompilerGenerated]
		set
		{
			_0024pJ = value;
		}
	}

	public CommonActorCompGodDemon(ICommonActorCompOwner p1, ICommonActorGodDemonDataContainer p2)
		: base(p1)
	{
		_0024oJ = p2;
	}

	public override bool _0024BoC()
	{
		base._0024BoC();
		_0024OJ = m_owner._0024UHd();
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		return true;
	}

	public bool _0024QjC()
	{
		ActorSign actorSign = _0024OJ._0024XgC();
		if (actorSign != ActorSign.ActorSign_God)
		{
			return actorSign == ActorSign.ActorSign_Demon;
		}
		return true;
	}

	public CharInstanceGodDemonRefInfo _0024fpC()
	{
		return _0024oJ._0024jSC();
	}

	public ConfigDataCharacterBaseGodDemonInfo _0024rjC()
	{
		if (!_0024QjC())
		{
			return null;
		}
		if (_0024a == null)
		{
			_0024a = ConfigDataLoader.Instance.GetConfigDataCharacterBaseGodDemonInfo((int)_0024OJ._0024XgC());
		}
		return _0024a;
	}

	public bool _0024RjC(bool p1, int p2, out int p3)
	{
		p3 = 0;
		if (!_0024QjC())
		{
			p3 = 15151;
			return false;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = _0024rjC();
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			p3 = -111;
			return false;
		}
		RepeatedField<int> repeatedField = configDataCharacterBaseGodDemonInfo.DefendLinkSlotIds;
		if (p1)
		{
			repeatedField = configDataCharacterBaseGodDemonInfo.AttackLinkSlotIds;
		}
		if (!repeatedField.Contains(p2))
		{
			p3 = 15152;
			return false;
		}
		ConfigDataCharGodDemonLinkSlotInfo configDataCharGodDemonLinkSlotInfo = ConfigDataLoader.Instance.GetConfigDataCharGodDemonLinkSlotInfo(p2);
		if (configDataCharGodDemonLinkSlotInfo == null)
		{
			p3 = -111;
			return false;
		}
		if (_0024OJ._0024xgC() < configDataCharGodDemonLinkSlotInfo.UnLockStar)
		{
			p3 = 15153;
			return false;
		}
		return true;
	}

	public int _0024sjC(bool p1, int p2)
	{
		if (!_0024QjC())
		{
			return 0;
		}
		return _0024oJ._0024JSC(p1, p2);
	}

	public int _0024SjC(bool p1, int p2)
	{
		if (!_0024QjC())
		{
			return 0;
		}
		int p3 = _0024oJ._0024kSC(p1, p2);
		return ConfigDataLoader.Instance.GetConfigDataGodDemonLinkSlotRatioInfo(p3)?.Ratio ?? 0;
	}

	public Dictionary<ActorSign, int> _0024FpC(bool p1, List<int> p2)
	{
		Dictionary<ActorSign, int> dictionary = new Dictionary<ActorSign, int>(EqualityComparer.s_actorSignComparer);
		if (!_0024QjC())
		{
			return dictionary;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = _0024rjC();
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			return dictionary;
		}
		RepeatedField<int> repeatedField = configDataCharacterBaseGodDemonInfo.DefendLinkSlotIds;
		if (p1)
		{
			repeatedField = configDataCharacterBaseGodDemonInfo.AttackLinkSlotIds;
		}
		foreach (int item in repeatedField)
		{
			int num = _0024oJ._0024kSC(p1, item);
			int num2 = _0024oJ._0024JSC(p1, item);
			if (num != 0 && num2 != 0)
			{
				ConfigDataGodDemonLinkSlotRatioInfo configDataGodDemonLinkSlotRatioInfo = ConfigDataLoader.Instance.GetConfigDataGodDemonLinkSlotRatioInfo(num);
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num2);
				if (configDataGodDemonLinkSlotRatioInfo != null && configDataCharacterInfo != null && (p2 == null || !p2.Contains(num2)))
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

	public bool _0024tjC(bool p1, out ActorSign p2)
	{
		p2 = ActorSign.ActorSign_Fire;
		if (!_0024QjC())
		{
			return false;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = _0024rjC();
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			return false;
		}
		RepeatedField<int> repeatedField = configDataCharacterBaseGodDemonInfo.DefendLinkSlotIds;
		if (p1)
		{
			repeatedField = configDataCharacterBaseGodDemonInfo.AttackLinkSlotIds;
		}
		foreach (int item in repeatedField)
		{
			int num = _0024oJ._0024JSC(p1, item);
			if (num > 0)
			{
				ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(num);
				if (configDataCharacterInfo != null)
				{
					p2 = configDataCharacterInfo.ActorSign;
					return true;
				}
			}
		}
		return false;
	}

	public int _0024TjC(bool p1, List<int> p2 = null)
	{
		if (!_0024QjC())
		{
			return 0;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = _0024rjC();
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			return 0;
		}
		List<int> list = configDataCharacterBaseGodDemonInfo.DefendLinkSlotIds;
		if (p1)
		{
			list = configDataCharacterBaseGodDemonInfo.AttackLinkSlotIds;
		}
		int num = 0;
		foreach (int item in list)
		{
			int num2 = _0024oJ._0024JSC(p1, item);
			if (num2 > 0 && (p2 == null || !p2.Contains(num2)))
			{
				num++;
			}
		}
		return num;
	}

	public bool _0024gpC(bool p1, List<int> p2, out int p3)
	{
		p3 = 0;
		if (!_0024QjC())
		{
			return false;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = _0024rjC();
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			return false;
		}
		List<int> list = configDataCharacterBaseGodDemonInfo.DefendLinkSlotIds;
		if (p1)
		{
			list = configDataCharacterBaseGodDemonInfo.AttackLinkSlotIds;
		}
		foreach (int item in list)
		{
			int num = _0024oJ._0024JSC(p1, item);
			if (num <= 0)
			{
				return false;
			}
			if (p2 != null && p2.Contains(num))
			{
				return false;
			}
		}
		if (!_0024tjC(p1, out var p4))
		{
			return false;
		}
		List<LinkExtInfo> list2 = configDataCharacterBaseGodDemonInfo.DefendLinkExtRatioes;
		if (p1)
		{
			list2 = configDataCharacterBaseGodDemonInfo.AttackLinkExtRatioes;
		}
		if (list2 == null)
		{
			return false;
		}
		foreach (LinkExtInfo item2 in list2)
		{
			if (item2.Sign == p4)
			{
				p3 = item2.Ratio;
				return true;
			}
		}
		return false;
	}

	public int _0024ujC(bool p1, List<int> p2, ActorSign p3)
	{
		if (!_0024QjC())
		{
			return 0;
		}
		if (!_0024tjC(p1, out var p4))
		{
			return 0;
		}
		if (ActorSignMultHelper.GetActorSignRestraint(p4, p3) <= 0)
		{
			return 0;
		}
		int num = 0;
		foreach (KeyValuePair<ActorSign, int> item in _0024FpC(p1, p2))
		{
			num += item.Value;
		}
		if (num > 0 && _0024gpC(p1, p2, out var p5))
		{
			num += p5;
		}
		return num;
	}

	public bool _0024wjC(bool p1, int p2, int p3, int p4, out int p5)
	{
		if (!_0024RjC(p1, p2, out p5))
		{
			return false;
		}
		int num = _0024oJ._0024JSC(p1, p2);
		if (num == p3)
		{
			p5 = 15158;
			return false;
		}
		if (num > 0 && p3 > 0)
		{
			p5 = 15160;
			return false;
		}
		if (p3 > 0)
		{
			ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = _0024rjC();
			ConfigDataCharGodDemonLinkSlotInfo configDataCharGodDemonLinkSlotInfo = ConfigDataLoader.Instance.GetConfigDataCharGodDemonLinkSlotInfo(p2);
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p3);
			if (configDataCharacterInfo == null || configDataCharGodDemonLinkSlotInfo == null)
			{
				p5 = 3101;
				return false;
			}
			List<ActorSign> list = configDataCharacterBaseGodDemonInfo.DefendSign;
			if (p1)
			{
				list = configDataCharacterBaseGodDemonInfo.AttackSign;
			}
			if (!list.Contains(configDataCharacterInfo.ActorSign))
			{
				p5 = 15155;
				return false;
			}
			List<Rarity> list2 = configDataCharacterBaseGodDemonInfo.DefendRarity;
			if (p1)
			{
				list2 = configDataCharacterBaseGodDemonInfo.AttackRarity;
			}
			if (!list2.Contains(configDataCharacterInfo.GetRarity(p4)))
			{
				p5 = 15156;
				return false;
			}
			if (_0024tjC(p1, out var p6) && p6 != configDataCharacterInfo.ActorSign)
			{
				p5 = 15162;
				return false;
			}
			if (configDataCharGodDemonLinkSlotInfo.GetRatioByParam(configDataCharacterInfo.GetRarity(p4), p4) == null)
			{
				p5 = 15156;
				return false;
			}
		}
		return true;
	}

	public int _0024WjC(bool p1, int p2, int p3, int p4)
	{
		if (!_0024QjC())
		{
			return 0;
		}
		int num = 0;
		if (p3 > 0)
		{
			ConfigDataCharGodDemonLinkSlotInfo configDataCharGodDemonLinkSlotInfo = ConfigDataLoader.Instance.GetConfigDataCharGodDemonLinkSlotInfo(p2);
			ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p3);
			if (configDataCharacterInfo != null && configDataCharGodDemonLinkSlotInfo != null)
			{
				ConfigDataGodDemonLinkSlotRatioInfo ratioByParam = configDataCharGodDemonLinkSlotInfo.GetRatioByParam(configDataCharacterInfo.GetRarity(p4), p4);
				if (ratioByParam != null)
				{
					num = ratioByParam.ID;
				}
			}
			if (num == 0)
			{
				DebugUtility._0024WDb("CharacterGodDemonCharJoinSlot goddemon:{0} bAttackOrDefend:{1} slotId:{2} charId:{3} charStar:{4} not get ratioConf", _0024OJ._0024IJC(), p1, p2, p3, p4);
			}
		}
		return _0024oJ._0024lSC(p1, p2, p3, num);
	}

	public void _0024xjC(int p1)
	{
		if (_0024QjC() && p1 > 0)
		{
			_0024oJ._0024LSC(p1);
		}
	}

	public IEnumerable<int> _0024XjC()
	{
		if (!_0024QjC())
		{
			yield break;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = _0024rjC();
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			yield break;
		}
		foreach (int attackLinkSlotId in configDataCharacterBaseGodDemonInfo.AttackLinkSlotIds)
		{
			int num = _0024oJ._0024JSC(p1: true, attackLinkSlotId);
			if (num > 0)
			{
				yield return num;
			}
		}
		foreach (int defendLinkSlotId in configDataCharacterBaseGodDemonInfo.DefendLinkSlotIds)
		{
			int num2 = _0024oJ._0024JSC(p1: false, defendLinkSlotId);
			if (num2 > 0)
			{
				yield return num2;
			}
		}
	}

	public int _0024yjC(int p1, int p2, out int p3)
	{
		p3 = 0;
		if (!_0024QjC())
		{
			p3 = 15151;
			return 0;
		}
		if (!_0024oJ._0024mSC(p1, out var p4, out var p5, out var _))
		{
			p3 = 15161;
			return 0;
		}
		ConfigDataCharGodDemonLinkSlotInfo configDataCharGodDemonLinkSlotInfo = ConfigDataLoader.Instance.GetConfigDataCharGodDemonLinkSlotInfo(p5);
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1);
		if (configDataCharacterInfo != null && configDataCharGodDemonLinkSlotInfo != null)
		{
			ConfigDataGodDemonLinkSlotRatioInfo ratioByParam = configDataCharGodDemonLinkSlotInfo.GetRatioByParam(configDataCharacterInfo.GetRarity(p2), p2);
			if (ratioByParam != null)
			{
				_0024oJ._0024MSC(p4, p5, ratioByParam.ID);
				return ratioByParam.ID;
			}
		}
		p3 = 3101;
		return 0;
	}

	public List<int> _0024UjC(bool p1)
	{
		List<int> list = new List<int>();
		if (!_0024QjC())
		{
			return list;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = _0024rjC();
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			return list;
		}
		List<int> list2 = configDataCharacterBaseGodDemonInfo.DefendLinkSlotIds;
		if (p1)
		{
			list2 = configDataCharacterBaseGodDemonInfo.AttackLinkSlotIds;
		}
		List<int[]> list3 = new List<int[]>();
		List<int> list4 = new List<int>();
		foreach (int item in list2)
		{
			int num = _0024oJ._0024KSC(p1, item);
			if (num == int.MaxValue)
			{
				if (_0024RjC(p1, item, out var _))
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

	public List<int> _0024vjC(bool p1)
	{
		List<int> list = new List<int>();
		if (!_0024QjC())
		{
			return list;
		}
		ConfigDataCharacterBaseGodDemonInfo configDataCharacterBaseGodDemonInfo = _0024rjC();
		if (configDataCharacterBaseGodDemonInfo == null)
		{
			return list;
		}
		List<int> list2 = configDataCharacterBaseGodDemonInfo.DefendLinkSlotIds;
		if (p1)
		{
			list2 = configDataCharacterBaseGodDemonInfo.AttackLinkSlotIds;
		}
		foreach (int item in list2)
		{
			if (_0024oJ._0024JSC(p1, item) <= 0 && _0024RjC(p1, item, out var _))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public void _0024CIe(bool p1, ActorSign? p2, int? p3, Dictionary<ActorSign, int> p4 = null, int? p5 = null)
	{
	}
}
