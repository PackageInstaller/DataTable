using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompCustomizedCharacterBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompCustomizedCharacterBase, IGamePlayerComp, IGamePlayerCustomizedCharacterBase, IGamePlayerCustomizedCharacterBattleBase, IGameEventPipeListener
{
	private static List<GameEventIdDefine> _0024xhb = new List<GameEventIdDefine>
	{
		GameEventIdDefine.CharacterAdd,
		GameEventIdDefine.ItemRemove,
		GameEventIdDefine.CharacterLearnSkill
	};

	private Dictionary<long, int> _0024Xhb = new Dictionary<long, int>();

	private Dictionary<long, int> _0024yhb = new Dictionary<long, int>();

	protected Dictionary<int, IStaticActor> m_pvpActorCache = new Dictionary<int, IStaticActor>();

	private ICustomizedCharacterDataContainerBase _0024Yhb;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerFuncOpenBase m_compGameFunBase;

	protected IGamePlayerCompEventPipeBase m_compPipeBase;

	public override string GetName()
	{
		return "CustomizedCharacter";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024Yhb = _0024kPB()._0024dmd();
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compBagBase = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compGameFunBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		return true;
	}

	public bool _0024okD()
	{
		if (_0024PkD(out var _))
		{
			return _0024Yhb._0024eqe();
		}
		return false;
	}

	public IStaticActor _0024OkD(int _1)
	{
		if (!_0024Yhb._0024eqe())
		{
			return null;
		}
		if (m_pvpActorCache.TryGetValue(_1, out var value))
		{
			return value;
		}
		CharInstanceInfo charInstanceInfo = _0024rPB(_1);
		if (charInstanceInfo == null)
		{
			return null;
		}
		value = StaticActor.Builder._0024UnB(charInstanceInfo);
		if (value == null)
		{
			return null;
		}
		m_pvpActorCache.set_Item(_1, value);
		return value;
	}

	public IEnumerable<IStaticActor> _0024pkD()
	{
		List<IStaticActor> list = new List<IStaticActor>();
		if (!_0024Yhb._0024eqe())
		{
			return list;
		}
		foreach (CustomizedCharacterInfo item in _0024Yhb._0024gqe())
		{
			IStaticActor staticActor = _0024OkD(item.CharId);
			if (staticActor != null)
			{
				list.Add(staticActor);
			}
		}
		return list;
	}

	public bool _0024PkD(out int _1)
	{
		return m_compGameFunBase._0024lpD(GameFunctionType.GameFunctionType_CustomizedCharacter, out _1);
	}

	public bool _0024qkD(out int _1)
	{
		_1 = 0;
		return _0024PkD(out _1);
	}

	public bool _0024QkD(int _1, int _1, bool _1, out int _1)
	{
		_1 = 0;
		if (!_0024Yhb._0024eqe())
		{
			_1 = 13701;
			return false;
		}
		IStaticActor staticActor = _0024OkD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		return staticActor._0024kHd(_1, _1, out _1);
	}

	public bool _0024rkD(int _1, int _1, bool _1, out int _1)
	{
		_1 = 0;
		if (!_0024Yhb._0024eqe())
		{
			_1 = 13701;
			return false;
		}
		IStaticActor staticActor = _0024OkD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		return staticActor._0024LHd(_1, _1, out _1);
	}

	public bool _0024RkD(int _1, long _1, out int _1)
	{
		_1 = 0;
		if (!_0024Yhb._0024eqe())
		{
			_1 = 13701;
			return false;
		}
		IStaticActor staticActor = _0024OkD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		InstanceBagItem instanceBagItem = m_compBagBase._0024lcD<InstanceBagItem>(_1);
		if (instanceBagItem == null)
		{
			_1 = 3504;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(instanceBagItem.m_itemId) == null)
		{
			_1 = 3504;
			return false;
		}
		if (!staticActor._0024ahd(instanceBagItem, out _1))
		{
			return false;
		}
		if (!m_compBagBase._0024YcD(_1))
		{
			_1 = 3502;
			return false;
		}
		return true;
	}

	public bool _0024skD(int _1, CharacterEquipType _1, out int _1)
	{
		_1 = 0;
		if (!_0024Yhb._0024eqe())
		{
			_1 = 13701;
			return false;
		}
		if (_0024OkD(_1) == null)
		{
			_1 = 3200;
			return false;
		}
		return _0024TPB(_1, _1, out _1);
	}

	public bool _0024SkD(int _1, long _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024Yhb._0024eqe())
		{
			_1 = 13701;
			return false;
		}
		IStaticActor staticActor = _0024OkD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		SoulItemInfo soulItemInfo = m_compBagBase._0024lcD<SoulItemInfo>(_1);
		if (soulItemInfo == null)
		{
			_1 = 3003;
			return false;
		}
		if (!staticActor._0024Bid(soulItemInfo, _1, out _1))
		{
			return false;
		}
		if (!staticActor._0024bid(soulItemInfo, _1, out _1))
		{
			return false;
		}
		long num = staticActor._0024eid(_1);
		if (_1 == num)
		{
			_1 = 3715;
			return false;
		}
		return true;
	}

	public bool _0024tkD(int _1, long _1, out int _1)
	{
		_1 = 0;
		if (!_0024Yhb._0024eqe())
		{
			_1 = 13701;
			return false;
		}
		IStaticActor staticActor = _0024OkD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024Cid(_1, out _1))
		{
			return false;
		}
		return true;
	}

	protected CharInstanceInfo _0024rPB(int _1)
	{
		IStaticActor staticActor = m_compCharacterBase._0024ahD(_1);
		if (staticActor == null)
		{
			return null;
		}
		CharInstanceInfo charInstanceInfo = staticActor._0024oGD();
		if (_0024Yhb._0024eqe())
		{
			CustomizedCharacterInfo customizedCharacterInfo = _0024Yhb._0024Hqe(_1);
			if (customizedCharacterInfo != null)
			{
				_0024zPB(charInstanceInfo, customizedCharacterInfo);
			}
		}
		return charInstanceInfo;
	}

	protected bool _0024RPB(int _1, int _1, bool _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024OkD(_1);
		if (staticActor == null)
		{
			return false;
		}
		if (!staticActor._0024KHd(_1, _1, out _1))
		{
			return false;
		}
		_0024DqB(staticActor);
		return true;
	}

	protected bool _0024sPB(int _1, int _1, bool _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024OkD(_1);
		if (staticActor == null)
		{
			return false;
		}
		if (!staticActor._0024mHd(_1, _1, out _1))
		{
			return false;
		}
		_0024DqB(staticActor);
		return true;
	}

	protected bool _0024SPB(int _1, long _1, out int _1)
	{
		_1 = 0;
		InstanceBagItem instanceBagItem = m_compBagBase._0024lcD<InstanceBagItem>(_1);
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(instanceBagItem.m_itemId);
		int num = _0024cqB(_1);
		if (num > 0)
		{
			if (!_0024TPB(num, configDataEnchantmentScrollInfo.Equip, out _1))
			{
				return false;
			}
			_0024uPB(num, configDataEnchantmentScrollInfo.Equip);
		}
		IStaticActor staticActor = _0024OkD(_1);
		if (staticActor._0024chd(configDataEnchantmentScrollInfo.Equip) != null)
		{
			if (!_0024TPB(_1, configDataEnchantmentScrollInfo.Equip, out _1))
			{
				return false;
			}
			_0024uPB(_1, configDataEnchantmentScrollInfo.Equip);
		}
		staticActor._0024Ahd(instanceBagItem);
		_0024dqB(_1, _1);
		if (num > 0)
		{
			_0024eqB(num);
		}
		_0024DqB(staticActor);
		return true;
	}

	protected void _0024tPB(int _1, CharacterEquipType _1)
	{
		_0024uPB(_1, _1);
		_0024eqB(_1);
	}

	private bool _0024TPB(int _1, CharacterEquipType _1, out int _1)
	{
		IStaticActor staticActor = _0024OkD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024Fhd(_1, out _1))
		{
			return false;
		}
		return true;
	}

	private void _0024uPB(int _1, CharacterEquipType _1)
	{
		IStaticActor staticActor = _0024OkD(_1);
		long scrollInstanceId = staticActor._0024bhd(_1).ScrollInstanceId;
		staticActor._0024ghd(_1);
		_0024CqB(scrollInstanceId);
	}

	protected bool _0024UPB(int _1, long _1, int _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024OkD(_1);
		int num = _0024AqB(_1);
		if (num > 0 && !_0024VPB(num, _1, out _1))
		{
			return false;
		}
		long num2 = staticActor._0024eid(_1);
		if (num2 != 0L && num2 != long.MinValue && num2 != long.MaxValue && !_0024wPB(_1, num2, out _1))
		{
			return false;
		}
		if (num > 0 && !_0024wPB(num, _1, out _1))
		{
			return false;
		}
		SoulItemInfo soulItemInfo = m_compBagBase._0024lcD<SoulItemInfo>(_1);
		if (!staticActor._0024cid(soulItemInfo, _1, out _1))
		{
			return false;
		}
		_0024bqB(_1, _1);
		if (num > 0)
		{
			_0024eqB(num);
		}
		_0024DqB(staticActor);
		return true;
	}

	protected bool _0024vPB(int _1, long _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024OkD(_1);
		if (!staticActor._0024did(_1, out _1))
		{
			return false;
		}
		_0024BqB(_1);
		_0024DqB(staticActor);
		return true;
	}

	private bool _0024VPB(int _1, long _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024OkD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024Cid(_1, out _1))
		{
			return false;
		}
		return true;
	}

	private bool _0024wPB(int _1, long _1, out int _1)
	{
		_1 = 0;
		if (!_0024VPB(_1, _1, out _1))
		{
			return false;
		}
		if (!_0024OkD(_1)._0024did(_1, out _1))
		{
			return false;
		}
		_0024BqB(_1);
		return true;
	}

	public IEnumerable<IStaticActor> _0024TkD()
	{
		List<IStaticActor> list = new List<IStaticActor>();
		if (!_0024Yhb._0024eqe())
		{
			return list;
		}
		m_pvpActorCache.Clear();
		foreach (CustomizedCharacterInfo item in _0024Yhb._0024gqe())
		{
			IStaticActor staticActor = _0024OkD(item.CharId);
			if (staticActor != null)
			{
				list.Add(staticActor);
			}
		}
		return list;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(_0024xhb);
	}

	public virtual List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024xhb;
	}

	public virtual void OnEvent(GameEvent _1)
	{
		switch (_1.m_eventId)
		{
		case GameEventIdDefine.CharacterAdd:
			if (_1 is GameEventDefault gameEventDefault2)
			{
				_0024xPB(gameEventDefault2.m_p1);
			}
			break;
		case GameEventIdDefine.ItemRemove:
			if (_1 is ObjectGameEvent objectGameEvent)
			{
				int num = objectGameEvent._0024zGb<int>(0);
				int num2 = objectGameEvent._0024zGb<int>(1);
				long num3 = objectGameEvent._0024zGb<long>(2);
				if (num > 0 && num2 == 1 && num3 > 0)
				{
					_0024XPB(num3, num2, num);
				}
			}
			break;
		case GameEventIdDefine.CharacterLearnSkill:
			if (_1 is GameEventDefault gameEventDefault)
			{
				_0024WPB(gameEventDefault.m_p1, gameEventDefault.m_p2, gameEventDefault.m_p3 == 1);
			}
			break;
		}
	}

	protected void _0024WPB(int _1, int _1, bool _1)
	{
		if (!_0024Yhb._0024eqe() || !ConfigDataLoader.Instance.IsInnerForceArcaneSkill(_1))
		{
			return;
		}
		int innerForceArcaneSkillPreSkill = ConfigDataLoader.Instance.GetInnerForceArcaneSkillPreSkill(_1);
		if (!ConfigDataLoader.Instance.IsInnerForceArcaneSkill(innerForceArcaneSkillPreSkill))
		{
			return;
		}
		m_pvpActorCache.Remove(_1);
		IStaticActor staticActor = _0024OkD(_1);
		if (staticActor == null)
		{
			return;
		}
		bool flag = false;
		bool _2 = false;
		if (staticActor._0024FHd(innerForceArcaneSkillPreSkill, out _2))
		{
			int _3 = 0;
			if (staticActor._0024LHd(_2, innerForceArcaneSkillPreSkill, out _3) && staticActor._0024mHd(_2, innerForceArcaneSkillPreSkill, out _3))
			{
				flag = true;
			}
		}
		bool _4 = false;
		if (staticActor._0024FHd(_1, out _4))
		{
			int _5 = 0;
			if (staticActor._0024kHd(_4, _1, out _5) && staticActor._0024KHd(_4, _1, out _5))
			{
				flag = true;
			}
		}
		if (flag)
		{
			_0024DqB(staticActor);
		}
		m_pvpActorCache.Remove(_1);
	}

	protected void _0024xPB(int _1)
	{
		if (!_0024PkD(out var _) || !_0024Yhb._0024eqe())
		{
			return;
		}
		IStaticActor staticActor = m_compCharacterBase._0024ahD(_1);
		if (staticActor != null && !_0024Yhb._0024Gqe(_1))
		{
			CharInstanceInfo charInstanceInfo = staticActor._0024oGD();
			CustomizedCharacterInfo customizedCharacterInfo = _0024yPB(charInstanceInfo);
			if (customizedCharacterInfo != null)
			{
				_0024Yhb._0024hqe(customizedCharacterInfo);
				_0024aqB(customizedCharacterInfo);
			}
		}
	}

	protected void _0024XPB(long _1, int _1, int _1)
	{
		if (!_0024Yhb._0024eqe())
		{
			return;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo == null || (configDataItemInfo.ItemType != ItemType.ItemType_Soul && configDataItemInfo.ItemType != ItemType.ItemType_EnchantmentScroll))
		{
			return;
		}
		_0024lPB("[CustomizedCharacter] OnSoulOrScrollRemovedNotify recv a removed notification. type:{0} instanceId:{1}", configDataItemInfo.ItemType, _1);
		if (configDataItemInfo.ItemType == ItemType.ItemType_Soul)
		{
			int num = _0024AqB(_1);
			if (num > 0)
			{
				_0024lPB("[CustomizedCharacter] OnSoulOrScrollRemovedNotify SoulInstanceId:{0} is removed from charId:{1}", _1, num);
				_0024Yhb._0024Iqe(num, _1);
				_0024BqB(_1);
				m_pvpActorCache.Remove(num);
			}
		}
		else
		{
			int num2 = _0024cqB(_1);
			if (num2 > 0)
			{
				_0024lPB("[CustomizedCharacter] OnSoulOrScrollRemovedNotify ScrollInstanceId:{0} is removed from charId:{1}", _1, num2);
				_0024Yhb._0024jqe(num2, _1);
				_0024BqB(_1);
				m_pvpActorCache.Remove(num2);
			}
		}
	}

	protected CustomizedCharacterInfo _0024yPB(CharInstanceInfo _1)
	{
		if (_1 == null)
		{
			return null;
		}
		CustomizedCharacterInfo customizedCharacterInfo = new CustomizedCharacterInfo();
		customizedCharacterInfo.CharId = _1.m_charId;
		if (_1.m_selectedSkillIds.Count > 0)
		{
			customizedCharacterInfo.SelectedActiveSkillIds.AddRange(_1.m_selectedSkillIds);
		}
		if (_1.m_selectedPassiveSkillIds.Count > 0)
		{
			customizedCharacterInfo.SelectedPassiveSkillIds.AddRange(_1.m_selectedPassiveSkillIds);
		}
		if (_1.m_weapon != null)
		{
			for (int i = 0; i < customizedCharacterInfo.SoulStoneInstanceIds.Length; i++)
			{
				if (i < _1.m_weapon.SoulItemInfos.Length && _1.m_weapon.SoulItemInfos[i] != null)
				{
					customizedCharacterInfo.SoulStoneInstanceIds[i] = _1.m_weapon.SoulItemInfos[i].InstanceId;
				}
			}
		}
		foreach (CharacterEquipInstanceInfo equip in _1.m_equips)
		{
			long value = 0L;
			if (equip.m_scrollInfo != null)
			{
				value = equip.m_scrollInfo.InstanceId;
			}
			customizedCharacterInfo.EquipInfos.set_Item(equip.m_equipType, value);
		}
		return customizedCharacterInfo;
	}

	protected CustomizedCharacterInfo _0024YPB(IStaticActor _1)
	{
		if (_1 == null)
		{
			return null;
		}
		CharInstanceInfo charInstanceInfo = _1._0024oGD();
		return _0024yPB(charInstanceInfo);
	}

	protected void _0024zPB(CharInstanceInfo _1, CustomizedCharacterInfo _1)
	{
		if (_1 == null || _1 == null || _1.GetCharacterId() != _1.CharId)
		{
			return;
		}
		_1.m_selectedSkillIds.Clear();
		if (_1.SelectedActiveSkillIds.Count > 0)
		{
			_1.m_selectedSkillIds.AddRange(_1.SelectedActiveSkillIds);
		}
		_1.m_selectedPassiveSkillIds.Clear();
		if (_1.SelectedPassiveSkillIds.Count > 0)
		{
			_1.m_selectedPassiveSkillIds.AddRange(_1.SelectedPassiveSkillIds);
		}
		if (_1.m_weapon != null)
		{
			for (int i = 0; i < _1.m_weapon.SoulItemInfos.Length; i++)
			{
				_1.m_weapon.SoulItemInfos[i] = null;
				if (i >= _1.SoulStoneInstanceIds.Length)
				{
					continue;
				}
				long num = _1.SoulStoneInstanceIds[i];
				if (num > 0)
				{
					SoulItemInfo soulItemInfo = m_compBagBase._0024lcD<SoulItemInfo>(num);
					if (soulItemInfo != null)
					{
						SoulItemInfo soulItemInfo2 = (SoulItemInfo)soulItemInfo._0024bCd();
						_1.m_weapon.SoulItemInfos[i] = soulItemInfo2;
					}
				}
			}
		}
		for (int j = 0; j < _1.m_equips.Count; j++)
		{
			CharacterEquipInstanceInfo characterEquipInstanceInfo = _1.m_equips.get_Item(j);
			if (characterEquipInstanceInfo == null)
			{
				continue;
			}
			characterEquipInstanceInfo.m_scrollInfo = null;
			if (_1.EquipInfos.TryGetValue(characterEquipInstanceInfo.m_equipType, out var value) && value > 0)
			{
				InstanceBagItem instanceBagItem = m_compBagBase._0024lcD<InstanceBagItem>(value);
				if (instanceBagItem != null)
				{
					InstanceBagItem scrollInfo = (InstanceBagItem)instanceBagItem._0024bCd();
					characterEquipInstanceInfo.m_scrollInfo = scrollInfo;
				}
			}
		}
	}

	protected void _0024ZPB()
	{
		_0024Xhb.Clear();
		_0024yhb.Clear();
		foreach (CustomizedCharacterInfo item in _0024Yhb._0024gqe())
		{
			_0024aqB(item);
		}
	}

	private void _0024aqB(CustomizedCharacterInfo _1)
	{
		for (int i = 0; i < _1.SoulStoneInstanceIds.Length; i++)
		{
			long num = _1.SoulStoneInstanceIds[i];
			if (num > 0)
			{
				if (m_compBagBase._0024lcD<SoulItemInfo>(num) == null)
				{
					_0024Yhb._0024Jqe(_1.CharId, 0L, i);
				}
				else if (_0024Xhb.ContainsKey(num))
				{
					_0024Yhb._0024Jqe(_1.CharId, 0L, i);
				}
				else
				{
					_0024Xhb.set_Item(num, _1.CharId);
				}
			}
		}
		foreach (KeyValuePair<CharacterEquipType, long> item in _1.EquipInfos.ToList())
		{
			long value = item.Value;
			if (value > 0)
			{
				if (m_compBagBase._0024lcD<InstanceBagItem>(value) == null)
				{
					_0024Yhb._0024kqe(_1.CharId, item.Key, 0L);
				}
				else if (_0024yhb.ContainsKey(value))
				{
					_0024Yhb._0024kqe(_1.CharId, item.Key, 0L);
				}
				else
				{
					_0024yhb.set_Item(value, _1.CharId);
				}
			}
		}
	}

	protected int _0024AqB(long _1)
	{
		int value = 0;
		if (!_0024Xhb.TryGetValue(_1, out value))
		{
			return 0;
		}
		return value;
	}

	protected void _0024bqB(long _1, int _1)
	{
		_0024Xhb.set_Item(_1, _1);
	}

	protected void _0024BqB(long _1)
	{
		if (_0024Xhb.TryGetValue(_1, out var _))
		{
			_0024Xhb.Remove(_1);
		}
	}

	protected int _0024cqB(long _1)
	{
		int value = 0;
		if (!_0024yhb.TryGetValue(_1, out value))
		{
			return 0;
		}
		return value;
	}

	protected void _0024CqB(long _1)
	{
		if (_0024yhb.TryGetValue(_1, out var _))
		{
			_0024yhb.Remove(_1);
		}
	}

	protected void _0024dqB(long _1, int _1)
	{
		_0024yhb.set_Item(_1, _1);
	}

	protected void _0024DqB(IStaticActor _1)
	{
		if (_1 != null)
		{
			CustomizedCharacterInfo customizedCharacterInfo = _0024YPB(_1);
			if (customizedCharacterInfo != null)
			{
				_0024Yhb._0024iqe(customizedCharacterInfo);
			}
		}
	}

	protected void _0024eqB(int _1)
	{
		IStaticActor staticActor = _0024OkD(_1);
		if (staticActor != null)
		{
			_0024DqB(staticActor);
		}
	}

	public void _0024ukD()
	{
		_0024Yhb._0024Kqe();
		_0024Xhb.Clear();
		_0024yhb.Clear();
		m_pvpActorCache.Clear();
	}
}
