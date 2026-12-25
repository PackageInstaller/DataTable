using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompCustomizedCharacterBase(IGamePlayerCompOwner p1) : GamePlayerCompBase(p1), IGamePlayerCompCustomizedCharacterBase, IGamePlayerComp, IGamePlayerCustomizedCharacterBase, IGamePlayerCustomizedCharacterBattleBase, IGameEventPipeListener
{
	private static List<GameEventIdDefine> _0024UJb = new List<GameEventIdDefine>
	{
		GameEventIdDefine.CharacterAdd,
		GameEventIdDefine.ItemRemove,
		GameEventIdDefine.CharacterLearnSkill
	};

	private Dictionary<long, int> _0024vJb = new Dictionary<long, int>();

	private Dictionary<long, int> _0024VJb = new Dictionary<long, int>();

	protected Dictionary<int, IStaticActor> m_pvpActorCache = new Dictionary<int, IStaticActor>();

	private ICustomizedCharacterDataContainerBase _0024wJb;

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
		_0024wJb = _0024NrB()._0024iRd();
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compGameFunBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		return true;
	}

	public bool _0024gQD()
	{
		if (_0024HQD(out var _))
		{
			return _0024wJb._0024nXe();
		}
		return false;
	}

	public IStaticActor _0024GQD(int p1)
	{
		if (!_0024wJb._0024nXe())
		{
			return null;
		}
		if (m_pvpActorCache.TryGetValue(p1, out var value))
		{
			return value;
		}
		CharInstanceInfo charInstanceInfo = _0024UrB(p1);
		if (charInstanceInfo == null)
		{
			return null;
		}
		value = StaticActor.Builder._0024yOB(charInstanceInfo);
		if (value == null)
		{
			return null;
		}
		m_pvpActorCache.set_Item(p1, value);
		return value;
	}

	public IEnumerable<IStaticActor> _0024hQD()
	{
		List<IStaticActor> list = new List<IStaticActor>();
		if (!_0024wJb._0024nXe())
		{
			return list;
		}
		foreach (CustomizedCharacterInfo item in _0024wJb._0024pXe())
		{
			IStaticActor staticActor = _0024GQD(item.CharId);
			if (staticActor != null)
			{
				list.Add(staticActor);
			}
		}
		return list;
	}

	public bool _0024HQD(out int p1)
	{
		return m_compGameFunBase._0024dVD(GameFunctionType.GameFunctionType_CustomizedCharacter, out p1);
	}

	public bool _0024iQD(out int p1)
	{
		p1 = 0;
		return _0024HQD(out p1);
	}

	public bool _0024IQD(int p1, int p2, bool p3, out int p4)
	{
		p4 = 0;
		if (!_0024wJb._0024nXe())
		{
			p4 = 13701;
			return false;
		}
		IStaticActor staticActor = _0024GQD(p1);
		if (staticActor == null)
		{
			p4 = 3200;
			return false;
		}
		return staticActor._0024Ond(p3, p2, out p4);
	}

	public bool _0024jQD(int p1, int p2, bool p3, out int p4)
	{
		p4 = 0;
		if (!_0024wJb._0024nXe())
		{
			p4 = 13701;
			return false;
		}
		IStaticActor staticActor = _0024GQD(p1);
		if (staticActor == null)
		{
			p4 = 3200;
			return false;
		}
		return staticActor._0024qnd(p3, p2, out p4);
	}

	public bool _0024JQD(int p1, long p2, out int p3)
	{
		p3 = 0;
		if (!_0024wJb._0024nXe())
		{
			p3 = 13701;
			return false;
		}
		IStaticActor staticActor = _0024GQD(p1);
		if (staticActor == null)
		{
			p3 = 3200;
			return false;
		}
		InstanceBagItem instanceBagItem = m_compBagBase._0024LiD<InstanceBagItem>(p2);
		if (instanceBagItem == null)
		{
			p3 = 3504;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(instanceBagItem.m_itemId) == null)
		{
			p3 = 3504;
			return false;
		}
		if (!staticActor._0024EMd(instanceBagItem, out p3))
		{
			return false;
		}
		if (!m_compBagBase._0024ziD(p2))
		{
			p3 = 3502;
			return false;
		}
		return true;
	}

	public bool _0024kQD(int p1, CharacterEquipType p2, out int p3)
	{
		p3 = 0;
		if (!_0024wJb._0024nXe())
		{
			p3 = 13701;
			return false;
		}
		if (_0024GQD(p1) == null)
		{
			p3 = 3200;
			return false;
		}
		return _0024xrB(p1, p2, out p3);
	}

	public bool _0024KQD(int p1, long p2, int p3, out int p4)
	{
		p4 = 0;
		if (!_0024wJb._0024nXe())
		{
			p4 = 13701;
			return false;
		}
		IStaticActor staticActor = _0024GQD(p1);
		if (staticActor == null)
		{
			p4 = 3200;
			return false;
		}
		SoulItemInfo soulItemInfo = m_compBagBase._0024LiD<SoulItemInfo>(p2);
		if (soulItemInfo == null)
		{
			p4 = 3003;
			return false;
		}
		if (!staticActor._0024gNd(soulItemInfo, p3, out p4))
		{
			return false;
		}
		if (!staticActor._0024FNd(soulItemInfo, p3, out p4))
		{
			return false;
		}
		long num = staticActor._0024INd(p3);
		if (p2 == num)
		{
			p4 = 3715;
			return false;
		}
		return true;
	}

	public bool _0024lQD(int p1, long p2, out int p3)
	{
		p3 = 0;
		if (!_0024wJb._0024nXe())
		{
			p3 = 13701;
			return false;
		}
		IStaticActor staticActor = _0024GQD(p1);
		if (staticActor == null)
		{
			p3 = 3200;
			return false;
		}
		if (!staticActor._0024hNd(p2, out p3))
		{
			return false;
		}
		return true;
	}

	protected CharInstanceInfo _0024UrB(int p1)
	{
		IStaticActor staticActor = m_compCharacterBase._0024snD(p1);
		if (staticActor == null)
		{
			return null;
		}
		CharInstanceInfo charInstanceInfo = staticActor._0024OMD();
		if (_0024wJb._0024nXe())
		{
			CustomizedCharacterInfo customizedCharacterInfo = _0024wJb._0024QXe(p1);
			if (customizedCharacterInfo != null)
			{
				_0024CRB(charInstanceInfo, customizedCharacterInfo);
			}
		}
		return charInstanceInfo;
	}

	protected bool _0024vrB(int p1, int p2, bool p3, out int p4)
	{
		p4 = 0;
		IStaticActor staticActor = _0024GQD(p1);
		if (staticActor == null)
		{
			return false;
		}
		if (!staticActor._0024pnd(p3, p2, out p4))
		{
			return false;
		}
		_0024hRB(staticActor);
		return true;
	}

	protected bool _0024VrB(int p1, int p2, bool p3, out int p4)
	{
		p4 = 0;
		IStaticActor staticActor = _0024GQD(p1);
		if (staticActor == null)
		{
			return false;
		}
		if (!staticActor._0024Qnd(p3, p2, out p4))
		{
			return false;
		}
		_0024hRB(staticActor);
		return true;
	}

	protected bool _0024wrB(int p1, long p2, out int p3)
	{
		p3 = 0;
		InstanceBagItem instanceBagItem = m_compBagBase._0024LiD<InstanceBagItem>(p2);
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(instanceBagItem.m_itemId);
		int num = _0024FRB(p2);
		if (num > 0)
		{
			if (!_0024xrB(num, configDataEnchantmentScrollInfo.Equip, out p3))
			{
				return false;
			}
			_0024XrB(num, configDataEnchantmentScrollInfo.Equip);
		}
		IStaticActor staticActor = _0024GQD(p1);
		if (staticActor._0024GMd(configDataEnchantmentScrollInfo.Equip) != null)
		{
			if (!_0024xrB(p1, configDataEnchantmentScrollInfo.Equip, out p3))
			{
				return false;
			}
			_0024XrB(p1, configDataEnchantmentScrollInfo.Equip);
		}
		staticActor._0024fMd(instanceBagItem);
		_0024GRB(p2, p1);
		if (num > 0)
		{
			_0024HRB(num);
		}
		_0024hRB(staticActor);
		return true;
	}

	protected void _0024WrB(int p1, CharacterEquipType p2)
	{
		_0024XrB(p1, p2);
		_0024HRB(p1);
	}

	private bool _0024xrB(int p1, CharacterEquipType p2, out int p3)
	{
		IStaticActor staticActor = _0024GQD(p1);
		if (staticActor == null)
		{
			p3 = 3200;
			return false;
		}
		if (!staticActor._0024kMd(p2, out p3))
		{
			return false;
		}
		return true;
	}

	private void _0024XrB(int p1, CharacterEquipType p2)
	{
		IStaticActor staticActor = _0024GQD(p1);
		long scrollInstanceId = staticActor._0024FMd(p2).ScrollInstanceId;
		staticActor._0024KMd(p2);
		_0024gRB(scrollInstanceId);
	}

	protected bool _0024yrB(int p1, long p2, int p3, out int p4)
	{
		p4 = 0;
		IStaticActor staticActor = _0024GQD(p1);
		int num = _0024eRB(p2);
		if (num > 0 && !_0024zrB(num, p2, out p4))
		{
			return false;
		}
		long num2 = staticActor._0024INd(p3);
		if (num2 != 0L && num2 != long.MinValue && num2 != long.MaxValue && !_0024ZrB(p1, num2, out p4))
		{
			return false;
		}
		if (num > 0 && !_0024ZrB(num, p2, out p4))
		{
			return false;
		}
		SoulItemInfo p5 = m_compBagBase._0024LiD<SoulItemInfo>(p2);
		if (!staticActor._0024GNd(p5, p3, out p4))
		{
			return false;
		}
		_0024ERB(p2, p1);
		if (num > 0)
		{
			_0024HRB(num);
		}
		_0024hRB(staticActor);
		return true;
	}

	protected bool _0024YrB(int p1, long p2, out int p3)
	{
		p3 = 0;
		IStaticActor staticActor = _0024GQD(p1);
		if (!staticActor._0024HNd(p2, out p3))
		{
			return false;
		}
		_0024fRB(p2);
		_0024hRB(staticActor);
		return true;
	}

	private bool _0024zrB(int p1, long p2, out int p3)
	{
		p3 = 0;
		IStaticActor staticActor = _0024GQD(p1);
		if (staticActor == null)
		{
			p3 = 3200;
			return false;
		}
		if (!staticActor._0024hNd(p2, out p3))
		{
			return false;
		}
		return true;
	}

	private bool _0024ZrB(int p1, long p2, out int p3)
	{
		p3 = 0;
		if (!_0024zrB(p1, p2, out p3))
		{
			return false;
		}
		if (!_0024GQD(p1)._0024HNd(p2, out p3))
		{
			return false;
		}
		_0024fRB(p2);
		return true;
	}

	public IEnumerable<IStaticActor> _0024LQD()
	{
		List<IStaticActor> list = new List<IStaticActor>();
		if (!_0024wJb._0024nXe())
		{
			return list;
		}
		m_pvpActorCache.Clear();
		foreach (CustomizedCharacterInfo item in _0024wJb._0024pXe())
		{
			IStaticActor staticActor = _0024GQD(item.CharId);
			if (staticActor != null)
			{
				list.Add(staticActor);
			}
		}
		return list;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(_0024UJb);
	}

	public virtual List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024UJb;
	}

	public virtual void OnEvent(GameEvent p1)
	{
		switch (p1.m_eventId)
		{
		case GameEventIdDefine.CharacterAdd:
			if (p1 is GameEventDefault gameEventDefault2)
			{
				_0024ARB(gameEventDefault2.m_p1);
			}
			break;
		case GameEventIdDefine.ItemRemove:
			if (p1 is ObjectGameEvent objectGameEvent)
			{
				int num = objectGameEvent._0024HHb<int>(0);
				int num2 = objectGameEvent._0024HHb<int>(1);
				long num3 = objectGameEvent._0024HHb<long>(2);
				if (num > 0 && num2 == 1 && num3 > 0)
				{
					_0024bRB(num3, num2, num);
				}
			}
			break;
		case GameEventIdDefine.CharacterLearnSkill:
			if (p1 is GameEventDefault gameEventDefault)
			{
				_0024aRB(gameEventDefault.m_p1, gameEventDefault.m_p2, gameEventDefault.m_p3 == 1);
			}
			break;
		}
	}

	protected void _0024aRB(int p1, int p2, bool p3)
	{
		if (!_0024wJb._0024nXe() || !ConfigDataLoader.Instance.IsInnerForceArcaneSkill(p2))
		{
			return;
		}
		int innerForceArcaneSkillPreSkill = ConfigDataLoader.Instance.GetInnerForceArcaneSkillPreSkill(p2);
		if (!ConfigDataLoader.Instance.IsInnerForceArcaneSkill(innerForceArcaneSkillPreSkill))
		{
			return;
		}
		m_pvpActorCache.Remove(p1);
		IStaticActor staticActor = _0024GQD(p1);
		if (staticActor == null)
		{
			return;
		}
		bool flag = false;
		bool p4 = false;
		if (staticActor._0024knd(innerForceArcaneSkillPreSkill, out p4))
		{
			int p5 = 0;
			if (staticActor._0024qnd(p4, innerForceArcaneSkillPreSkill, out p5) && staticActor._0024Qnd(p4, innerForceArcaneSkillPreSkill, out p5))
			{
				flag = true;
			}
		}
		bool p6 = false;
		if (staticActor._0024knd(p2, out p6))
		{
			int p7 = 0;
			if (staticActor._0024Ond(p6, p2, out p7) && staticActor._0024pnd(p6, p2, out p7))
			{
				flag = true;
			}
		}
		if (flag)
		{
			_0024hRB(staticActor);
		}
		m_pvpActorCache.Remove(p1);
	}

	protected void _0024ARB(int p1)
	{
		if (!_0024HQD(out var _) || !_0024wJb._0024nXe())
		{
			return;
		}
		IStaticActor staticActor = m_compCharacterBase._0024snD(p1);
		if (staticActor != null && !_0024wJb._0024PXe(p1))
		{
			CharInstanceInfo p3 = staticActor._0024OMD();
			CustomizedCharacterInfo customizedCharacterInfo = _0024BRB(p3);
			if (customizedCharacterInfo != null)
			{
				_0024wJb._0024qXe(customizedCharacterInfo);
				_0024DRB(customizedCharacterInfo);
			}
		}
	}

	protected void _0024bRB(long p1, int p2, int p3)
	{
		if (!_0024wJb._0024nXe())
		{
			return;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p3);
		if (configDataItemInfo == null || (configDataItemInfo.ItemType != ItemType.ItemType_Soul && configDataItemInfo.ItemType != ItemType.ItemType_EnchantmentScroll))
		{
			return;
		}
		_0024OrB("[CustomizedCharacter] OnSoulOrScrollRemovedNotify recv a removed notification. type:{0} instanceId:{1}", configDataItemInfo.ItemType, p1);
		if (configDataItemInfo.ItemType == ItemType.ItemType_Soul)
		{
			int num = _0024eRB(p1);
			if (num > 0)
			{
				_0024OrB("[CustomizedCharacter] OnSoulOrScrollRemovedNotify SoulInstanceId:{0} is removed from charId:{1}", p1, num);
				_0024wJb._0024RXe(num, p1);
				_0024fRB(p1);
				m_pvpActorCache.Remove(num);
			}
		}
		else
		{
			int num2 = _0024FRB(p1);
			if (num2 > 0)
			{
				_0024OrB("[CustomizedCharacter] OnSoulOrScrollRemovedNotify ScrollInstanceId:{0} is removed from charId:{1}", p1, num2);
				_0024wJb._0024sXe(num2, p1);
				_0024fRB(p1);
				m_pvpActorCache.Remove(num2);
			}
		}
	}

	protected CustomizedCharacterInfo _0024BRB(CharInstanceInfo p1)
	{
		if (p1 == null)
		{
			return null;
		}
		CustomizedCharacterInfo customizedCharacterInfo = new CustomizedCharacterInfo();
		customizedCharacterInfo.CharId = p1.m_charId;
		if (p1.m_selectedSkillIds.Count > 0)
		{
			customizedCharacterInfo.SelectedActiveSkillIds.AddRange(p1.m_selectedSkillIds);
		}
		if (p1.m_selectedPassiveSkillIds.Count > 0)
		{
			customizedCharacterInfo.SelectedPassiveSkillIds.AddRange(p1.m_selectedPassiveSkillIds);
		}
		if (p1.m_weapon != null)
		{
			for (int i = 0; i < customizedCharacterInfo.SoulStoneInstanceIds.Length; i++)
			{
				if (i < p1.m_weapon.SoulItemInfos.Length && p1.m_weapon.SoulItemInfos[i] != null)
				{
					customizedCharacterInfo.SoulStoneInstanceIds[i] = p1.m_weapon.SoulItemInfos[i].InstanceId;
				}
			}
		}
		foreach (CharacterEquipInstanceInfo equip in p1.m_equips)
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

	protected CustomizedCharacterInfo _0024cRB(IStaticActor p1)
	{
		if (p1 == null)
		{
			return null;
		}
		CharInstanceInfo p2 = p1._0024OMD();
		return _0024BRB(p2);
	}

	protected void _0024CRB(CharInstanceInfo p1, CustomizedCharacterInfo p2)
	{
		if (p1 == null || p2 == null || p1.GetCharacterId() != p2.CharId)
		{
			return;
		}
		p1.m_selectedSkillIds.Clear();
		if (p2.SelectedActiveSkillIds.Count > 0)
		{
			p1.m_selectedSkillIds.AddRange(p2.SelectedActiveSkillIds);
		}
		p1.m_selectedPassiveSkillIds.Clear();
		if (p2.SelectedPassiveSkillIds.Count > 0)
		{
			p1.m_selectedPassiveSkillIds.AddRange(p2.SelectedPassiveSkillIds);
		}
		if (p1.m_weapon != null)
		{
			for (int i = 0; i < p1.m_weapon.SoulItemInfos.Length; i++)
			{
				p1.m_weapon.SoulItemInfos[i] = null;
				if (i >= p2.SoulStoneInstanceIds.Length)
				{
					continue;
				}
				long num = p2.SoulStoneInstanceIds[i];
				if (num > 0)
				{
					SoulItemInfo soulItemInfo = m_compBagBase._0024LiD<SoulItemInfo>(num);
					if (soulItemInfo != null)
					{
						SoulItemInfo soulItemInfo2 = (SoulItemInfo)soulItemInfo._0024fid();
						p1.m_weapon.SoulItemInfos[i] = soulItemInfo2;
					}
				}
			}
		}
		for (int j = 0; j < p1.m_equips.Count; j++)
		{
			CharacterEquipInstanceInfo characterEquipInstanceInfo = p1.m_equips.get_Item(j);
			if (characterEquipInstanceInfo == null)
			{
				continue;
			}
			characterEquipInstanceInfo.m_scrollInfo = null;
			if (p2.EquipInfos.TryGetValue(characterEquipInstanceInfo.m_equipType, out var value) && value > 0)
			{
				InstanceBagItem instanceBagItem = m_compBagBase._0024LiD<InstanceBagItem>(value);
				if (instanceBagItem != null)
				{
					InstanceBagItem scrollInfo = (InstanceBagItem)instanceBagItem._0024fid();
					characterEquipInstanceInfo.m_scrollInfo = scrollInfo;
				}
			}
		}
	}

	protected void _0024dRB()
	{
		_0024vJb.Clear();
		_0024VJb.Clear();
		foreach (CustomizedCharacterInfo item in _0024wJb._0024pXe())
		{
			_0024DRB(item);
		}
	}

	private void _0024DRB(CustomizedCharacterInfo p1)
	{
		for (int i = 0; i < p1.SoulStoneInstanceIds.Length; i++)
		{
			long num = p1.SoulStoneInstanceIds[i];
			if (num > 0)
			{
				if (m_compBagBase._0024LiD<SoulItemInfo>(num) == null)
				{
					_0024wJb._0024SXe(p1.CharId, 0L, i);
				}
				else if (_0024vJb.ContainsKey(num))
				{
					_0024wJb._0024SXe(p1.CharId, 0L, i);
				}
				else
				{
					_0024vJb.set_Item(num, p1.CharId);
				}
			}
		}
		foreach (KeyValuePair<CharacterEquipType, long> item in p1.EquipInfos.ToList())
		{
			long value = item.Value;
			if (value > 0)
			{
				if (m_compBagBase._0024LiD<InstanceBagItem>(value) == null)
				{
					_0024wJb._0024tXe(p1.CharId, item.Key, 0L);
				}
				else if (_0024VJb.ContainsKey(value))
				{
					_0024wJb._0024tXe(p1.CharId, item.Key, 0L);
				}
				else
				{
					_0024VJb.set_Item(value, p1.CharId);
				}
			}
		}
	}

	protected int _0024eRB(long p1)
	{
		int value = 0;
		if (!_0024vJb.TryGetValue(p1, out value))
		{
			return 0;
		}
		return value;
	}

	protected void _0024ERB(long p1, int p2)
	{
		_0024vJb.set_Item(p1, p2);
	}

	protected void _0024fRB(long p1)
	{
		if (_0024vJb.TryGetValue(p1, out var _))
		{
			_0024vJb.Remove(p1);
		}
	}

	protected int _0024FRB(long p1)
	{
		int value = 0;
		if (!_0024VJb.TryGetValue(p1, out value))
		{
			return 0;
		}
		return value;
	}

	protected void _0024gRB(long p1)
	{
		if (_0024VJb.TryGetValue(p1, out var _))
		{
			_0024VJb.Remove(p1);
		}
	}

	protected void _0024GRB(long p1, int p2)
	{
		_0024VJb.set_Item(p1, p2);
	}

	protected void _0024hRB(IStaticActor p1)
	{
		if (p1 != null)
		{
			CustomizedCharacterInfo customizedCharacterInfo = _0024cRB(p1);
			if (customizedCharacterInfo != null)
			{
				_0024wJb._0024rXe(customizedCharacterInfo);
			}
		}
	}

	protected void _0024HRB(int p1)
	{
		IStaticActor staticActor = _0024GQD(p1);
		if (staticActor != null)
		{
			_0024hRB(staticActor);
		}
	}

	public void _0024mQD()
	{
		_0024wJb._0024TXe();
		_0024vJb.Clear();
		_0024VJb.Clear();
		m_pvpActorCache.Clear();
	}
}
