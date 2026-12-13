using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompCustomizedCharacterBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompCustomizedCharacterBase, IGamePlayerComp, IGamePlayerCustomizedCharacterBase, IGamePlayerCustomizedCharacterBattleBase, IGameEventPipeListener
{
	private static List<GameEventIdDefine> _0024xjb = new List<GameEventIdDefine>
	{
		GameEventIdDefine.CharacterAdd,
		GameEventIdDefine.ItemRemove,
		GameEventIdDefine.CharacterLearnSkill
	};

	private Dictionary<long, int> _0024Xjb = new Dictionary<long, int>();

	private Dictionary<long, int> _0024yjb = new Dictionary<long, int>();

	protected Dictionary<int, IStaticActor> m_pvpActorCache = new Dictionary<int, IStaticActor>();

	private ICustomizedCharacterDataContainerBase _0024Yjb;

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
		_0024Yjb = _0024fQB()._0024gQd();
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compBagBase = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compGameFunBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		return true;
	}

	public bool _0024ePD()
	{
		if (_0024FPD(out var _))
		{
			return _0024Yjb._0024ywe();
		}
		return false;
	}

	public IStaticActor _0024EPD(int _1)
	{
		if (!_0024Yjb._0024ywe())
		{
			return null;
		}
		if (m_pvpActorCache.TryGetValue(_1, out var value))
		{
			return value;
		}
		CharInstanceInfo charInstanceInfo = _0024mQB(_1);
		if (charInstanceInfo == null)
		{
			return null;
		}
		value = StaticActor.Builder._0024PoB(charInstanceInfo);
		if (value == null)
		{
			return null;
		}
		m_pvpActorCache.set_Item(_1, value);
		return value;
	}

	public IEnumerable<IStaticActor> _0024fPD()
	{
		List<IStaticActor> list = new List<IStaticActor>();
		if (!_0024Yjb._0024ywe())
		{
			return list;
		}
		foreach (CustomizedCharacterInfo item in _0024Yjb._0024aWe())
		{
			IStaticActor staticActor = _0024EPD(item.CharId);
			if (staticActor != null)
			{
				list.Add(staticActor);
			}
		}
		return list;
	}

	public bool _0024FPD(out int _1)
	{
		return m_compGameFunBase._0024bUD(GameFunctionType.GameFunctionType_CustomizedCharacter, out _1);
	}

	public bool _0024gPD(out int _1)
	{
		_1 = 0;
		return _0024FPD(out _1);
	}

	public bool _0024GPD(int _1, int _1, bool _1, out int _1)
	{
		_1 = 0;
		if (!_0024Yjb._0024ywe())
		{
			_1 = 13701;
			return false;
		}
		IStaticActor staticActor = _0024EPD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		return staticActor._0024Mmd(_1, _1, out _1);
	}

	public bool _0024hPD(int _1, int _1, bool _1, out int _1)
	{
		_1 = 0;
		if (!_0024Yjb._0024ywe())
		{
			_1 = 13701;
			return false;
		}
		IStaticActor staticActor = _0024EPD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		return staticActor._0024omd(_1, _1, out _1);
	}

	public bool _0024HPD(int _1, long _1, out int _1)
	{
		_1 = 0;
		if (!_0024Yjb._0024ywe())
		{
			_1 = 13701;
			return false;
		}
		IStaticActor staticActor = _0024EPD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		InstanceBagItem instanceBagItem = m_compBagBase._0024JhD<InstanceBagItem>(_1);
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
		if (!staticActor._0024CLd(instanceBagItem, out _1))
		{
			return false;
		}
		if (!m_compBagBase._0024xhD(_1))
		{
			_1 = 3502;
			return false;
		}
		return true;
	}

	public bool _0024iPD(int _1, CharacterEquipType _1, out int _1)
	{
		_1 = 0;
		if (!_0024Yjb._0024ywe())
		{
			_1 = 13701;
			return false;
		}
		if (_0024EPD(_1) == null)
		{
			_1 = 3200;
			return false;
		}
		return _0024OQB(_1, _1, out _1);
	}

	public bool _0024IPD(int _1, long _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024Yjb._0024ywe())
		{
			_1 = 13701;
			return false;
		}
		IStaticActor staticActor = _0024EPD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		SoulItemInfo soulItemInfo = m_compBagBase._0024JhD<SoulItemInfo>(_1);
		if (soulItemInfo == null)
		{
			_1 = 3003;
			return false;
		}
		if (!staticActor._0024eMd(soulItemInfo, _1, out _1))
		{
			return false;
		}
		if (!staticActor._0024DMd(soulItemInfo, _1, out _1))
		{
			return false;
		}
		long num = staticActor._0024GMd(_1);
		if (_1 == num)
		{
			_1 = 3715;
			return false;
		}
		return true;
	}

	public bool _0024jPD(int _1, long _1, out int _1)
	{
		_1 = 0;
		if (!_0024Yjb._0024ywe())
		{
			_1 = 13701;
			return false;
		}
		IStaticActor staticActor = _0024EPD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024fMd(_1, out _1))
		{
			return false;
		}
		return true;
	}

	protected CharInstanceInfo _0024mQB(int _1)
	{
		IStaticActor staticActor = m_compCharacterBase._0024qmD(_1);
		if (staticActor == null)
		{
			return null;
		}
		CharInstanceInfo charInstanceInfo = staticActor._0024MLD();
		if (_0024Yjb._0024ywe())
		{
			CustomizedCharacterInfo customizedCharacterInfo = _0024Yjb._0024BWe(_1);
			if (customizedCharacterInfo != null)
			{
				_0024uQB(charInstanceInfo, customizedCharacterInfo);
			}
		}
		return charInstanceInfo;
	}

	protected bool _0024MQB(int _1, int _1, bool _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024EPD(_1);
		if (staticActor == null)
		{
			return false;
		}
		if (!staticActor._0024nmd(_1, _1, out _1))
		{
			return false;
		}
		_0024YQB(staticActor);
		return true;
	}

	protected bool _0024nQB(int _1, int _1, bool _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024EPD(_1);
		if (staticActor == null)
		{
			return false;
		}
		if (!staticActor._0024Omd(_1, _1, out _1))
		{
			return false;
		}
		_0024YQB(staticActor);
		return true;
	}

	protected bool _0024NQB(int _1, long _1, out int _1)
	{
		_1 = 0;
		InstanceBagItem instanceBagItem = m_compBagBase._0024JhD<InstanceBagItem>(_1);
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(instanceBagItem.m_itemId);
		int num = _0024xQB(_1);
		if (num > 0)
		{
			if (!_0024OQB(num, configDataEnchantmentScrollInfo.Equip, out _1))
			{
				return false;
			}
			_0024pQB(num, configDataEnchantmentScrollInfo.Equip);
		}
		IStaticActor staticActor = _0024EPD(_1);
		if (staticActor._0024ELd(configDataEnchantmentScrollInfo.Equip) != null)
		{
			if (!_0024OQB(_1, configDataEnchantmentScrollInfo.Equip, out _1))
			{
				return false;
			}
			_0024pQB(_1, configDataEnchantmentScrollInfo.Equip);
		}
		staticActor._0024dLd(instanceBagItem);
		_0024yQB(_1, _1);
		if (num > 0)
		{
			_0024zQB(num);
		}
		_0024YQB(staticActor);
		return true;
	}

	protected void _0024oQB(int _1, CharacterEquipType _1)
	{
		_0024pQB(_1, _1);
		_0024zQB(_1);
	}

	private bool _0024OQB(int _1, CharacterEquipType _1, out int _1)
	{
		IStaticActor staticActor = _0024EPD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024iLd(_1, out _1))
		{
			return false;
		}
		return true;
	}

	private void _0024pQB(int _1, CharacterEquipType _1)
	{
		IStaticActor staticActor = _0024EPD(_1);
		long scrollInstanceId = staticActor._0024DLd(_1).ScrollInstanceId;
		staticActor._0024ILd(_1);
		_0024XQB(scrollInstanceId);
	}

	protected bool _0024PQB(int _1, long _1, int _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024EPD(_1);
		int num = _0024VQB(_1);
		if (num > 0 && !_0024QQB(num, _1, out _1))
		{
			return false;
		}
		long num2 = staticActor._0024GMd(_1);
		if (num2 != 0L && num2 != long.MinValue && num2 != long.MaxValue && !_0024rQB(_1, num2, out _1))
		{
			return false;
		}
		if (num > 0 && !_0024rQB(num, _1, out _1))
		{
			return false;
		}
		SoulItemInfo soulItemInfo = m_compBagBase._0024JhD<SoulItemInfo>(_1);
		if (!staticActor._0024EMd(soulItemInfo, _1, out _1))
		{
			return false;
		}
		_0024wQB(_1, _1);
		if (num > 0)
		{
			_0024zQB(num);
		}
		_0024YQB(staticActor);
		return true;
	}

	protected bool _0024qQB(int _1, long _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024EPD(_1);
		if (!staticActor._0024FMd(_1, out _1))
		{
			return false;
		}
		_0024WQB(_1);
		_0024YQB(staticActor);
		return true;
	}

	private bool _0024QQB(int _1, long _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024EPD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024fMd(_1, out _1))
		{
			return false;
		}
		return true;
	}

	private bool _0024rQB(int _1, long _1, out int _1)
	{
		_1 = 0;
		if (!_0024QQB(_1, _1, out _1))
		{
			return false;
		}
		if (!_0024EPD(_1)._0024FMd(_1, out _1))
		{
			return false;
		}
		_0024WQB(_1);
		return true;
	}

	public IEnumerable<IStaticActor> _0024JPD()
	{
		List<IStaticActor> list = new List<IStaticActor>();
		if (!_0024Yjb._0024ywe())
		{
			return list;
		}
		m_pvpActorCache.Clear();
		foreach (CustomizedCharacterInfo item in _0024Yjb._0024aWe())
		{
			IStaticActor staticActor = _0024EPD(item.CharId);
			if (staticActor != null)
			{
				list.Add(staticActor);
			}
		}
		return list;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(_0024xjb);
	}

	public virtual List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024xjb;
	}

	public virtual void OnEvent(GameEvent _1)
	{
		switch (_1.m_eventId)
		{
		case GameEventIdDefine.CharacterAdd:
			if (_1 is GameEventDefault gameEventDefault2)
			{
				_0024sQB(gameEventDefault2.m_p1);
			}
			break;
		case GameEventIdDefine.ItemRemove:
			if (_1 is ObjectGameEvent objectGameEvent)
			{
				int num = objectGameEvent._0024Bhb<int>(0);
				int num2 = objectGameEvent._0024Bhb<int>(1);
				long num3 = objectGameEvent._0024Bhb<long>(2);
				if (num > 0 && num2 == 1 && num3 > 0)
				{
					_0024SQB(num3, num2, num);
				}
			}
			break;
		case GameEventIdDefine.CharacterLearnSkill:
			if (_1 is GameEventDefault gameEventDefault)
			{
				_0024RQB(gameEventDefault.m_p1, gameEventDefault.m_p2, gameEventDefault.m_p3 == 1);
			}
			break;
		}
	}

	protected void _0024RQB(int _1, int _1, bool _1)
	{
		if (!_0024Yjb._0024ywe() || !ConfigDataLoader.Instance.IsInnerForceArcaneSkill(_1))
		{
			return;
		}
		int innerForceArcaneSkillPreSkill = ConfigDataLoader.Instance.GetInnerForceArcaneSkillPreSkill(_1);
		if (!ConfigDataLoader.Instance.IsInnerForceArcaneSkill(innerForceArcaneSkillPreSkill))
		{
			return;
		}
		m_pvpActorCache.Remove(_1);
		IStaticActor staticActor = _0024EPD(_1);
		if (staticActor == null)
		{
			return;
		}
		bool flag = false;
		bool _2 = false;
		if (staticActor._0024imd(innerForceArcaneSkillPreSkill, out _2))
		{
			int _3 = 0;
			if (staticActor._0024omd(_2, innerForceArcaneSkillPreSkill, out _3) && staticActor._0024Omd(_2, innerForceArcaneSkillPreSkill, out _3))
			{
				flag = true;
			}
		}
		bool _4 = false;
		if (staticActor._0024imd(_1, out _4))
		{
			int _5 = 0;
			if (staticActor._0024Mmd(_4, _1, out _5) && staticActor._0024nmd(_4, _1, out _5))
			{
				flag = true;
			}
		}
		if (flag)
		{
			_0024YQB(staticActor);
		}
		m_pvpActorCache.Remove(_1);
	}

	protected void _0024sQB(int _1)
	{
		if (!_0024FPD(out var _) || !_0024Yjb._0024ywe())
		{
			return;
		}
		IStaticActor staticActor = m_compCharacterBase._0024qmD(_1);
		if (staticActor != null && !_0024Yjb._0024AWe(_1))
		{
			CharInstanceInfo charInstanceInfo = staticActor._0024MLD();
			CustomizedCharacterInfo customizedCharacterInfo = _0024tQB(charInstanceInfo);
			if (customizedCharacterInfo != null)
			{
				_0024Yjb._0024bWe(customizedCharacterInfo);
				_0024vQB(customizedCharacterInfo);
			}
		}
	}

	protected void _0024SQB(long _1, int _1, int _1)
	{
		if (!_0024Yjb._0024ywe())
		{
			return;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo == null || (configDataItemInfo.ItemType != ItemType.ItemType_Soul && configDataItemInfo.ItemType != ItemType.ItemType_EnchantmentScroll))
		{
			return;
		}
		_0024gQB("[CustomizedCharacter] OnSoulOrScrollRemovedNotify recv a removed notification. type:{0} instanceId:{1}", configDataItemInfo.ItemType, _1);
		if (configDataItemInfo.ItemType == ItemType.ItemType_Soul)
		{
			int num = _0024VQB(_1);
			if (num > 0)
			{
				_0024gQB("[CustomizedCharacter] OnSoulOrScrollRemovedNotify SoulInstanceId:{0} is removed from charId:{1}", _1, num);
				_0024Yjb._0024CWe(num, _1);
				_0024WQB(_1);
				m_pvpActorCache.Remove(num);
			}
		}
		else
		{
			int num2 = _0024xQB(_1);
			if (num2 > 0)
			{
				_0024gQB("[CustomizedCharacter] OnSoulOrScrollRemovedNotify ScrollInstanceId:{0} is removed from charId:{1}", _1, num2);
				_0024Yjb._0024dWe(num2, _1);
				_0024WQB(_1);
				m_pvpActorCache.Remove(num2);
			}
		}
	}

	protected CustomizedCharacterInfo _0024tQB(CharInstanceInfo _1)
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

	protected CustomizedCharacterInfo _0024TQB(IStaticActor _1)
	{
		if (_1 == null)
		{
			return null;
		}
		CharInstanceInfo charInstanceInfo = _1._0024MLD();
		return _0024tQB(charInstanceInfo);
	}

	protected void _0024uQB(CharInstanceInfo _1, CustomizedCharacterInfo _1)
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
					SoulItemInfo soulItemInfo = m_compBagBase._0024JhD<SoulItemInfo>(num);
					if (soulItemInfo != null)
					{
						SoulItemInfo soulItemInfo2 = (SoulItemInfo)soulItemInfo._0024dhd();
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
				InstanceBagItem instanceBagItem = m_compBagBase._0024JhD<InstanceBagItem>(value);
				if (instanceBagItem != null)
				{
					InstanceBagItem scrollInfo = (InstanceBagItem)instanceBagItem._0024dhd();
					characterEquipInstanceInfo.m_scrollInfo = scrollInfo;
				}
			}
		}
	}

	protected void _0024UQB()
	{
		_0024Xjb.Clear();
		_0024yjb.Clear();
		foreach (CustomizedCharacterInfo item in _0024Yjb._0024aWe())
		{
			_0024vQB(item);
		}
	}

	private void _0024vQB(CustomizedCharacterInfo _1)
	{
		for (int i = 0; i < _1.SoulStoneInstanceIds.Length; i++)
		{
			long num = _1.SoulStoneInstanceIds[i];
			if (num > 0)
			{
				if (m_compBagBase._0024JhD<SoulItemInfo>(num) == null)
				{
					_0024Yjb._0024DWe(_1.CharId, 0L, i);
				}
				else if (_0024Xjb.ContainsKey(num))
				{
					_0024Yjb._0024DWe(_1.CharId, 0L, i);
				}
				else
				{
					_0024Xjb.set_Item(num, _1.CharId);
				}
			}
		}
		foreach (KeyValuePair<CharacterEquipType, long> item in _1.EquipInfos.ToList())
		{
			long value = item.Value;
			if (value > 0)
			{
				if (m_compBagBase._0024JhD<InstanceBagItem>(value) == null)
				{
					_0024Yjb._0024eWe(_1.CharId, item.Key, 0L);
				}
				else if (_0024yjb.ContainsKey(value))
				{
					_0024Yjb._0024eWe(_1.CharId, item.Key, 0L);
				}
				else
				{
					_0024yjb.set_Item(value, _1.CharId);
				}
			}
		}
	}

	protected int _0024VQB(long _1)
	{
		int value = 0;
		if (!_0024Xjb.TryGetValue(_1, out value))
		{
			return 0;
		}
		return value;
	}

	protected void _0024wQB(long _1, int _1)
	{
		_0024Xjb.set_Item(_1, _1);
	}

	protected void _0024WQB(long _1)
	{
		if (_0024Xjb.TryGetValue(_1, out var _))
		{
			_0024Xjb.Remove(_1);
		}
	}

	protected int _0024xQB(long _1)
	{
		int value = 0;
		if (!_0024yjb.TryGetValue(_1, out value))
		{
			return 0;
		}
		return value;
	}

	protected void _0024XQB(long _1)
	{
		if (_0024yjb.TryGetValue(_1, out var _))
		{
			_0024yjb.Remove(_1);
		}
	}

	protected void _0024yQB(long _1, int _1)
	{
		_0024yjb.set_Item(_1, _1);
	}

	protected void _0024YQB(IStaticActor _1)
	{
		if (_1 != null)
		{
			CustomizedCharacterInfo customizedCharacterInfo = _0024TQB(_1);
			if (customizedCharacterInfo != null)
			{
				_0024Yjb._0024cWe(customizedCharacterInfo);
			}
		}
	}

	protected void _0024zQB(int _1)
	{
		IStaticActor staticActor = _0024EPD(_1);
		if (staticActor != null)
		{
			_0024YQB(staticActor);
		}
	}

	public void _0024kPD()
	{
		_0024Yjb._0024EWe();
		_0024Xjb.Clear();
		_0024yjb.Clear();
		m_pvpActorCache.Clear();
	}
}
