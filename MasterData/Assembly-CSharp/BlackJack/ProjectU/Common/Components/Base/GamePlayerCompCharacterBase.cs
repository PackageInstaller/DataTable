using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common.OperatorLog;
using BlackJack.UtilityTools;
using Google.Protobuf.Collections;
using ProjectU.LogicComp.Comp.Base.ClimbTower;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common.Components.Base;

public class GamePlayerCompCharacterBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompCharacterBase, IGamePlayerCharacterBase, IGamePlayerComp, IGameEventPipeListener, IGamePlayerActorEnv
{
	private class ExpItemInfo
	{
		[CompilerGenerated]
		private int _0024sIb;

		[CompilerGenerated]
		private int _0024SIb;

		[CompilerGenerated]
		private int _0024tIb;

		[CompilerGenerated]
		private Rarity _0024TIb;

		public int ItemId
		{
			[CompilerGenerated]
			get
			{
				return _0024sIb;
			}
			[CompilerGenerated]
			set
			{
				_0024sIb = value;
			}
		}

		public int ExpPerItem
		{
			[CompilerGenerated]
			get
			{
				return _0024SIb;
			}
			[CompilerGenerated]
			set
			{
				_0024SIb = value;
			}
		}

		public int Count
		{
			[CompilerGenerated]
			get
			{
				return _0024tIb;
			}
			[CompilerGenerated]
			set
			{
				_0024tIb = value;
			}
		}

		public Rarity Rarity
		{
			[CompilerGenerated]
			get
			{
				return _0024TIb;
			}
			[CompilerGenerated]
			set
			{
				_0024TIb = value;
			}
		}
	}

	protected ICharacterDataContainerBase m_dcBase;

	protected IGamePlayerCompEventPipeBase m_compPipeBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicBase;

	protected IGamePlayerCompDataStatisticsBase m_compDataStatisticsBase;

	protected IGamePlayerCompClimbTowerBase m_compClimbTowerBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompConditionBase m_compConditionBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompYunShanBase m_compYunShanBase;

	protected IGamePlayerCompCustomizedCharacterBase m_compCustomizedCharacterBase;

	protected IGamePlayerCompSelfBuildSectBase m_compSelfBuildSectBase;

	protected IGamePlayerCompSouShenBase m_compSouShenBase;

	private IGamePlayerCompPeakArenaBase _0024NIb;

	private IGamePlayerCompEquipSeparatorBase _0024oIb;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	private IGamePlayerCompFengShenBase _0024OIb;

	private IGamePlayerCompBotGameBase _0024pIb;

	protected IOperateLog m_operatorLog;

	protected Dictionary<int, IStaticActor> m_charId2Actors = new Dictionary<int, IStaticActor>();

	private readonly Dictionary<int, List<IStaticActor>> _0024qIb = new Dictionary<int, List<IStaticActor>>();

	protected readonly Dictionary<int, HashSet<int>> m_killEffectId2CharIdSet = new Dictionary<int, HashSet<int>>();

	[CompilerGenerated]
	private Action<int, int, int> _0024QIb;

	protected readonly Dictionary<int, int> m_joinCharToGodDemonChar = new Dictionary<int, int>();

	protected static Dictionary<int, int> s_refinedCountWeights;

	protected static int s_slotCount;

	[CompilerGenerated]
	private Action<int, int, int> _0024rIb;

	[CompilerGenerated]
	private Action<int, int> _0024RIb;

	protected static Dictionary<int, int> RefinedCountWeights
	{
		get
		{
			if (s_refinedCountWeights == null)
			{
				s_refinedCountWeights = new Dictionary<int, int>();
				foreach (KeyValuePair<int, ConfigDataInnerForceRefinedCountInfo> item in ConfigDataLoader.Instance.GetAllConfigDataInnerForceRefinedCountInfo())
				{
					s_refinedCountWeights.Add(item.Value.Count, item.Value.Weight);
				}
			}
			return s_refinedCountWeights;
		}
	}

	protected static int SlotCount
	{
		get
		{
			if (s_slotCount == 0)
			{
				s_slotCount = Enumerable.Count(ConfigDataLoader.Instance.GetAllConfigDataInnerForceRefinedSlotInfo());
			}
			return s_slotCount;
		}
	}

	public event Action<int, int, int> EventOnDivineWeaponSkillLevelChange
	{
		[CompilerGenerated]
		add
		{
			Action<int, int, int> action = _0024QIb;
			Action<int, int, int> action2;
			do
			{
				action2 = action;
				Action<int, int, int> value2 = (Action<int, int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024QIb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int, int> action = _0024QIb;
			Action<int, int, int> action2;
			do
			{
				action2 = action;
				Action<int, int, int> value2 = (Action<int, int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024QIb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int, int, int> EventOnStargazingStepLevelUp
	{
		[CompilerGenerated]
		add
		{
			Action<int, int, int> action = _0024rIb;
			Action<int, int, int> action2;
			do
			{
				action2 = action;
				Action<int, int, int> value2 = (Action<int, int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024rIb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int, int> action = _0024rIb;
			Action<int, int, int> action2;
			do
			{
				action2 = action;
				Action<int, int, int> value2 = (Action<int, int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024rIb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int, int> EventOnStargazingStepUnlock
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = _0024RIb;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024RIb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = _0024RIb;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024RIb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public override void _0024ZVd()
	{
		base._0024ZVd();
		if (m_compOperationalActivityBase == null)
		{
			return;
		}
		m_compOperationalActivityBase.EventOnAddNewOperationActivity -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_CharacterExclusiveMaterialExchange)
			{
				_0024gQB("GamePlayerCompCharacterBase OnAddNewOperationActivity userId={0} ClearCharacterExclusiveMaterialExchangeInfo", m_compBasicBase._0024ojD());
				m_dcBase._0024kve();
			}
		};
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024fQB()._0024VPd();
		m_compBagBase = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBasicBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compDataStatisticsBase = _0024fQB()._0024ypD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		m_compClimbTowerBase = _0024fQB()._0024ypD<IGamePlayerCompClimbTowerBase>("ClimbTower");
		m_compBattleBase = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		m_compConditionBase = _0024fQB()._0024ypD<IGamePlayerCompConditionBase>("Condition");
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compYunShanBase = _0024fQB()._0024ypD<IGamePlayerCompYunShanBase>("YunShan");
		m_compCustomizedCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCustomizedCharacterBase>("CustomizedCharacter");
		m_compSelfBuildSectBase = _0024fQB()._0024ypD<IGamePlayerCompSelfBuildSectBase>("SelfBuildSect");
		m_compSouShenBase = _0024fQB()._0024ypD<IGamePlayerCompSouShenBase>("SouShen");
		_0024NIb = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		_0024oIb = _0024fQB()._0024ypD<IGamePlayerCompEquipSeparatorBase>("EquipSeparator");
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024OIb = _0024fQB()._0024ypD<IGamePlayerCompFengShenBase>("FengShen");
		_0024pIb = _0024fQB()._0024ypD<IGamePlayerCompBotGameBase>("BotGame");
		m_operatorLog = _0024fQB()._0024zpD().GetOperateLog();
		m_compPipeBase._0024PsD(this);
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		_0024FOB();
		_0024gOB();
		_0024SoB();
		_0024WoB();
		_0024xoB();
		_0024XoB();
		_0024GOB();
		_0024toB();
		_0024gpB();
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024qIe() == OperationalActivityType.OperationalActivityType_CharacterExclusiveMaterialExchange)
			{
				_0024gQB("GamePlayerCompCharacterBase OnAddNewOperationActivity userId={0} ClearCharacterExclusiveMaterialExchangeInfo", m_compBasicBase._0024ojD());
				m_dcBase._0024kve();
			}
		};
		return true;
	}

	private void _0024roB(ILBOperationalActivityBase _1)
	{
		if (_1._0024qIe() == OperationalActivityType.OperationalActivityType_CharacterExclusiveMaterialExchange)
		{
			_0024gQB("GamePlayerCompCharacterBase OnAddNewOperationActivity userId={0} ClearCharacterExclusiveMaterialExchangeInfo", m_compBasicBase._0024ojD());
			m_dcBase._0024kve();
		}
	}

	public override string GetName()
	{
		return "Character";
	}

	public CharacterInfo _0024omD(int _1)
	{
		return m_dcBase._0024vUe(_1);
	}

	protected virtual IStaticActorCharacterDCProvider _0024OmD(CharacterInfo _1, SoulItemInfo[] _1, Dictionary<CharacterEquipType, InstanceBagItem> _1)
	{
		StaticActorCharacterDataContainer staticActorCharacterDataContainer = new StaticActorCharacterDataContainer(_1, _1, _1);
		staticActorCharacterDataContainer._0024Prb((CharacterInfo characterInfo) =>
		{
			if (characterInfo != null)
			{
				int charId = characterInfo.CharId;
				GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharacterUpdate, charId);
				m_compPipeBase._0024QsD(gameEventDefault);
				m_dcBase._0024XUe(characterInfo);
			}
		});
		return new StaticActorCharacterDCProvider(staticActorCharacterDataContainer);
	}

	protected virtual void _0024pmD(IStaticActor _1)
	{
		_1._0024LLd(_0024rIb);
		_1._0024MLd(_0024RIb);
		_1._0024OLd(delegate
		{
		});
		_1._0024NLd(delegate
		{
		});
		_1._0024PLd((int num) =>
		{
			_0024DOB(num);
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharacterBattlePowerUp, num);
			m_compPipeBase._0024QsD(gameEventDefault);
		});
		_1._0024SLd((int num, int num2, int num3) =>
		{
			_0024ROB(num, num2, num3);
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.DivineWeaponSkillLevelChange, num, num2, num3);
			m_compEventPipeBase._0024QsD(gameEventDefault);
		});
		_1._0024TLd((int num, int num2) =>
		{
			m_compPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.CharAddSkin, num, num2));
		});
	}

	protected virtual IStaticActor _0024PmD(int _1)
	{
		IStaticActor staticActor = null;
		CharacterInfo characterInfo = _0024omD(_1);
		if (characterInfo != null)
		{
			SoulItemInfo[] array = new SoulItemInfo[3];
			for (int i = 0; i < characterInfo.Weapon.SoulStoneInstanceIds.Length; i++)
			{
				long num = characterInfo.Weapon.SoulStoneInstanceIds[i];
				SoulItemInfo soulItemInfo = (array[i] = m_compBagBase._0024JhD<SoulItemInfo>(num));
				if (num > 0 && num != int.MaxValue && soulItemInfo == null)
				{
					_0024HQB("{0} find soul failed soul:{1}", m_compBasicBase._0024ojD(), num);
				}
			}
			Dictionary<CharacterEquipType, InstanceBagItem> dictionary = new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer);
			foreach (KeyValuePair<CharacterEquipType, CharacterEquipInfo> equipInfo in characterInfo.EquipInfos)
			{
				long scrollInstanceId = equipInfo.Value.ScrollInstanceId;
				if (scrollInstanceId != 0L)
				{
					InstanceBagItem instanceBagItem = m_compBagBase._0024JhD<InstanceBagItem>(scrollInstanceId);
					if (instanceBagItem == null)
					{
						_0024HQB("{0} don not find scroll instanceId:{1}", m_compBasicBase._0024ojD(), scrollInstanceId);
					}
					else
					{
						dictionary.set_Item(equipInfo.Key, instanceBagItem);
					}
				}
			}
			List<CharacterFetterInfo> list = _0024lMD();
			if (list != null)
			{
				characterInfo.m_fetterInfos.Clear();
				characterInfo.m_fetterInfos.AddRange(list);
			}
			IStaticActorCharacterDCProvider staticActorCharacterDCProvider = _0024OmD(characterInfo, array, dictionary);
			staticActor = StaticActor.Builder._0024noB(characterInfo, this, staticActorCharacterDCProvider, PropertiesCalculaterPoolManager.Instance._0024Rw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, _1: true));
			if (staticActor != null)
			{
				_0024pmD(staticActor);
			}
			else
			{
				_0024HQB("GamePlayerCompCharacterBase::CreateStaticActor actor init fail charId:{0}", _1);
			}
		}
		else
		{
			_0024HQB("CreateStaticActor Failed, UserId={0} CharId={1}", m_compBasicBase._0024ojD(), _1);
		}
		return staticActor;
	}

	public IStaticActor _0024qmD(int _1)
	{
		m_charId2Actors.TryGetValue(_1, out var value);
		return value;
	}

	private bool _0024RoB(int _1, out IStaticActor _1, out int _1)
	{
		_1 = _0024qmD(_1);
		if (_1 == null)
		{
			_1 = 3200;
			return false;
		}
		_1 = 0;
		return true;
	}

	private int _0024soB(int _1, int _1)
	{
		IStaticActor staticActor = _0024qmD(_1);
		ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(_1);
		int result = 0;
		if (configDataCharacterStargazingStepInfo.StepType == StargazingStepType.StargazingStepType_Normal)
		{
			result = staticActor._0024uKd(_1);
		}
		else if (configDataCharacterStargazingStepInfo.StepType == StargazingStepType.StargazingStepType_BigStar)
		{
			result = staticActor._0024Ald(_1);
		}
		return result;
	}

	public IEnumerable<IStaticActor> _0024QmD()
	{
		return m_charId2Actors.Values;
	}

	public IEnumerable<IStaticActor> _0024rmD(IEnumerable<int> _1)
	{
		foreach (int item in _1)
		{
			IStaticActor staticActor = _0024qmD(item);
			if (staticActor != null)
			{
				yield return staticActor;
			}
		}
	}

	public bool _0024RmD(Predicate<IStaticActor> _1, out List<IStaticActor> _1, bool _1 = false, IEnumerable<int> _1 = null)
	{
		_1 = new List<IStaticActor>();
		if (_1 != null)
		{
			foreach (int item in _1)
			{
				IStaticActor staticActor = _0024qmD(item);
				if (staticActor != null && _1(staticActor))
				{
					_1.Add(staticActor);
					if (_1)
					{
						break;
					}
				}
			}
		}
		else
		{
			foreach (IStaticActor item2 in _0024QmD())
			{
				if (item2 != null && _1(item2))
				{
					_1.Add(item2);
					if (_1)
					{
						break;
					}
				}
			}
		}
		return _1.Count > 0;
	}

	protected void _0024SoB()
	{
		m_charId2Actors.Clear();
		_0024qIb.Clear();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		List<int> list = new List<int>();
		foreach (CharacterInfo item in _0024SmD())
		{
			list.Add(item.CharId);
			dictionary.set_Item(item.CharId, item.BattlePower);
		}
		int num = 0;
		foreach (int item2 in list)
		{
			IStaticActor staticActor = _0024PmD(item2);
			if (staticActor != null)
			{
				m_charId2Actors.Add(item2, staticActor);
				_0024LOB(staticActor);
				int num2 = staticActor._0024dJC();
				num += num2;
			}
		}
		if (num != _0024gMD())
		{
			m_dcBase._0024Bve(num);
		}
		foreach (KeyValuePair<int, int> item3 in dictionary)
		{
			IStaticActor staticActor2 = _0024qmD(item3.Key);
			if (staticActor2 != null && item3.Value != staticActor2._0024dJC())
			{
				_0024ZoB(item3.Key);
			}
		}
	}

	private void _0024toB()
	{
		m_killEffectId2CharIdSet.Clear();
		foreach (IStaticActor item in _0024QmD())
		{
			int num = item._0024oIC();
			if (num != 0)
			{
				if (m_killEffectId2CharIdSet.ContainsKey(num))
				{
					m_killEffectId2CharIdSet.get_Item(num).Add(item._0024MIC());
					continue;
				}
				m_killEffectId2CharIdSet.set_Item(num, new HashSet<int> { item._0024MIC() });
			}
		}
	}

	public bool _0024ToB(int _1, List<BagItem> _1, out int _1)
	{
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024kld(out _1))
		{
			return false;
		}
		if (_1 == null || _1.Count == 0)
		{
			_1 = 3233;
			return false;
		}
		_1 = BagItemHelper._0024MLB(_1);
		foreach (BagItem item in _1)
		{
			if (item.m_count <= 0)
			{
				_1 = -33;
				return false;
			}
			if (item.ItemConfig.FunType != ItemFunType.ItemFunType_AddCharacterExp)
			{
				_1 = 3004;
				return false;
			}
			if (!m_compBagBase._0024WhD(item.m_type, item.m_itemId, item.m_count))
			{
				_1 = 3002;
				return false;
			}
		}
		return true;
	}

	public void _0024smD(int _1, int _1, GameFunctionType _1)
	{
		_0024qmD(_1)?._0024dld(_1, _1);
	}

	public IEnumerable<CharacterInfo> _0024SmD()
	{
		return m_dcBase._0024xUe();
	}

	public bool _0024tmD(int _1, out int _1)
	{
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024gld(out _1))
		{
			return false;
		}
		IEnumerable<ItemInfo> enumerable = _0024uoB(_1);
		if (!m_compBagBase._0024ShD(enumerable))
		{
			_1 = 3203;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024TmD(int _1, out int _1)
	{
		if (!_0024tmD(_1, out _1))
		{
			return false;
		}
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		IEnumerable<ItemInfo> enumerable = _0024uoB(_1);
		List<CharacterFetterInfo> list = _0024AOB(_1);
		if (!staticActor._0024Gld(out _1))
		{
			return false;
		}
		m_compBagBase._0024PhD(enumerable, GameFunctionType.GameFunctionType_CharacterStarUp);
		List<CharacterFetterInfo> list2 = _0024AOB(_1);
		_0024BOB(_1, list, list2);
		return true;
	}

	protected IEnumerable<ItemInfo> _0024uoB(int _1)
	{
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			return EnumerableEmptyRefs.EmptyItemInfos;
		}
		List<ItemInfo> list = new List<ItemInfo>();
		ItemInfo itemInfo = staticActor._0024hld();
		list.Add(itemInfo);
		if (m_compBagBase._0024thD(itemInfo))
		{
			return list;
		}
		if (staticActor._0024nIC() != Rarity.Rarity_SSR)
		{
			return list;
		}
		if (ComponentConstDefine.Character.LeadingRole.Contains(staticActor._0024MIC()))
		{
			return list;
		}
		int num = 0;
		int count = itemInfo.Count;
		BagItem bagItem = m_compBagBase._0024jhD<BagItem>(itemInfo.ItemType, itemInfo.ItemId);
		if (bagItem != null)
		{
			num = bagItem.m_count;
		}
		itemInfo.Count = num;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_CommonCharacterFragItemId);
		ItemInfo itemInfo2 = new ItemInfo
		{
			ItemType = ItemType.ItemType_CommonCharacterFrag,
			ItemId = configDataConfigableConstInt,
			Count = count - num
		};
		if (itemInfo.Count == 0)
		{
			list.Remove(itemInfo);
		}
		if (itemInfo2.Count > 0)
		{
			list.Add(itemInfo2);
		}
		return list;
	}

	public int _0024umD()
	{
		IEnumerable<BagItem> enumerable = m_compBagBase._0024LhD<BagItem>(ItemFunType.ItemFunType_InnerPowerPoint);
		if (!enumerable.Any())
		{
			return 0;
		}
		int num = 0;
		foreach (BagItem item in enumerable)
		{
			num += item.m_count;
		}
		return num;
	}

	public bool _0024UmD(int _1, InnerPowerBranch _1, out int _1)
	{
		if (!_0024RoB(_1, out var _2, out _1))
		{
			return false;
		}
		int num = _0024umD();
		int num2 = _2._0024YLd();
		int num3 = _2._0024yLd(_1);
		int num4 = m_compBagBase._0024DiD(_1);
		if (num + num2 + num4 < num3)
		{
			_1 = 3224;
			return false;
		}
		if (!_2._0024WLd(_1, out _1))
		{
			return false;
		}
		IEnumerable<ItemInfo> enumerable = _2._0024XLd(_1);
		if (!m_compBagBase._0024ShD(enumerable))
		{
			_1 = 3002;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024vmD(int _1, int _1, InnerPowerBranch _1, out int _1)
	{
		if (!_0024RoB(_1, out var actor, out _1))
		{
			return false;
		}
		ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = actor._0024wLd(_1);
		if (configDataInnerPowerUnitInfo == null)
		{
			_1 = int.MinValue;
			return false;
		}
		int iD = configDataInnerPowerUnitInfo.ID;
		List<int> list = actor._0024amd(_1, _1);
		if (!list.Any())
		{
			_1 = int.MinValue;
			return false;
		}
		int num = _0024umD();
		int num2 = actor._0024YLd();
		int needPointCount = 0;
		int num3 = m_compBagBase._0024DiD(_1);
		list.ForEach((int num4) =>
		{
			needPointCount += actor._0024ZLd(num4);
		});
		if (num + num2 + num3 < needPointCount)
		{
			_1 = 3224;
			return false;
		}
		foreach (int item in list)
		{
			if (!actor._0024WLd(_1, out _1, item))
			{
				return false;
			}
		}
		if ((from anon in _0024WmD(_1, _1, iD, _1).Select((KeyValuePair<int, int> keyValuePair2) =>
			{
				IConfigDataLoader instance = ConfigDataLoader.Instance;
				KeyValuePair<int, int> keyValuePair = keyValuePair2;
				return new
				{
					_1 = keyValuePair2,
					_1 = instance.GetConfigDataItemInfo(keyValuePair.Key)
				};
			})
			where !m_compBagBase._0024WhD(anon.itemConf.ItemType, anon.itemConf.ID, anon.pair.Value)
			select anon.pair).Any())
		{
			_1 = 3002;
			return false;
		}
		_1 = 0;
		return true;
	}

	public virtual bool _0024VmD(int _1, InnerPowerBranch _1, out int _1)
	{
		if (!_0024UmD(_1, _1, out _1))
		{
			return false;
		}
		return _0024hOB(_1, _1, out _1);
	}

	public void _0024wmD(int _1, InnerPowerBranch _1, int _1, bool _1 = false)
	{
		int unusedErrCode;
		_0024qmD(_1)._0024amd(_1, _1).ForEach(delegate
		{
			_0024hOB(_1, _1, out unusedErrCode, _1);
		});
	}

	public Dictionary<int, int> _0024WmD(int _1, InnerPowerBranch _1, int _1, int _1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		IStaticActor actor = _0024qmD(_1);
		List<int> source = actor._0024amd(_1, _1);
		List<ItemInfo> list = new List<ItemInfo>();
		foreach (IEnumerable<ItemInfo> item in source.Select((int num) => actor._0024XLd(_1, num)))
		{
			list.AddRange(item);
		}
		foreach (ItemInfo item2 in BagItemHelper._0024pLB(list))
		{
			m_compBagBase._0024ThD<BagItem>(item2.ItemType, item2.ItemId);
			dictionary.Add(item2.ItemId, item2.Count);
		}
		return dictionary;
	}

	public bool _0024xmD(int _1, int _1, out int _1)
	{
		if (!_0024RoB(_1, out var _2, out _1))
		{
			return false;
		}
		if (!_2._0024dhC(_1, out _1))
		{
			return false;
		}
		ConfigDataCharacterReInforceInfo configDataCharacterReInforceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(_1);
		int num = m_compBagBase._0024HiD();
		foreach (ItemInfo unlockNeedItem in configDataCharacterReInforceInfo.UnlockNeedItems)
		{
			if (unlockNeedItem.ItemId != num)
			{
				if (!m_compBagBase._0024thD(unlockNeedItem))
				{
					_1 = 3002;
					return false;
				}
				continue;
			}
			int num2 = m_compBagBase._0024hiD(_1);
			int num3 = m_compBagBase._0024jhD<BagItem>(unlockNeedItem.ItemType, unlockNeedItem.ItemId)?.m_count ?? 0;
			if (num2 + num3 < unlockNeedItem.Count)
			{
				_1 = 3002;
				return false;
			}
		}
		return true;
	}

	public bool _0024XmD(int _1, int _1, out int _1)
	{
		if (!_0024xmD(_1, _1, out _1))
		{
			return false;
		}
		_0024qmD(_1)._0024DhC(_1);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.ReInforceUnlock, _1, _1);
		m_compEventPipeBase._0024QsD(gameEventDefault);
		ConfigDataCharacterReInforceInfo configDataCharacterReInforceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(_1);
		if (configDataCharacterReInforceInfo != null)
		{
			int num = m_compBagBase._0024HiD();
			foreach (ItemInfo unlockNeedItem in configDataCharacterReInforceInfo.UnlockNeedItems)
			{
				string text = _1.ToString() ?? "";
				if (unlockNeedItem.ItemId != num)
				{
					m_compBagBase._0024OhD(unlockNeedItem, GameFunctionType.GameFunctionType_ReInforceSystem, text);
					continue;
				}
				int num2 = m_compBagBase._0024hiD(_1);
				if (unlockNeedItem.Count > num2)
				{
					m_compBagBase._0024iiD(_1, num2, GameFunctionType.GameFunctionType_ReInforceSystem, text);
					m_compBagBase._0024MhD(unlockNeedItem.ItemType, unlockNeedItem.ItemId, unlockNeedItem.Count - num2, GameFunctionType.GameFunctionType_ReInforceSystem, text);
					_0024jOB(_1, unlockNeedItem.Count - num2);
				}
				else
				{
					m_compBagBase._0024iiD(_1, unlockNeedItem.Count, GameFunctionType.GameFunctionType_ReInforceSystem, text);
				}
			}
		}
		return true;
	}

	public bool _0024ymD(int _1, int _1)
	{
		return _0024qmD(_1)?._0024ehC().Contains(_1) ?? false;
	}

	public bool _0024YmD(CharacterInfo _1, GameFunctionType _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (m_dcBase._0024vUe(_1.CharId) != null)
		{
			return false;
		}
		List<CharacterFetterInfo> list = _0024AOB(_1.CharId);
		m_dcBase._0024YUe(_1);
		if (!m_charId2Actors.TryGetValue(_1.CharId, out var value))
		{
			value = _0024PmD(_1.CharId);
			if (value == null)
			{
				_0024HQB("CreateStaticActor failed charId:" + _1.CharId);
				return false;
			}
			m_charId2Actors.Add(_1.CharId, value);
			_0024LOB(value);
		}
		_0024UoB(_1.CharId);
		_0024voB(_1.CharId);
		List<CharacterFetterInfo> list2 = _0024AOB(_1.CharId);
		_0024BOB(_1.CharId, list, list2);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharacterAdd, _1.CharId);
		m_compPipeBase._0024QsD(gameEventDefault);
		m_operatorLog.OutputCharLevelUp(_1.CharId, HeroLevelAction.HeroLevelAction_Get, _1, 1, 1);
		_0024EOB(_1.CharId, 1);
		return true;
	}

	private void _0024UoB(int _1)
	{
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			return;
		}
		IEnumerable<BagItem> enumerable = m_compBagBase._0024khD<BagItem>(ItemType.ItemType_CharacterSkin);
		if (enumerable == null || !enumerable.Any())
		{
			return;
		}
		foreach (BagItem item in enumerable)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.m_itemId);
			if (configDataItemInfo != null && configDataItemInfo.FunParams.Count >= 1)
			{
				ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(configDataItemInfo.FunParams.get_Item(0));
				if (configDataCharacterShowInfo != null && configDataCharacterShowInfo.OwnerCharId == _1)
				{
					staticActor._0024mld(configDataCharacterShowInfo.ID);
					m_compBagBase._0024phD(item, GameFunctionType.GameFunctionType_None);
				}
			}
		}
	}

	private void _0024voB(int _1)
	{
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			return;
		}
		IEnumerable<BagItem> enumerable = m_compBagBase._0024khD<BagItem>(ItemType.ItemType_SkillEffect);
		if (enumerable == null || !enumerable.Any())
		{
			return;
		}
		foreach (BagItem item in enumerable)
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.m_itemId);
			if (configDataItemInfo != null && configDataItemInfo.FunParams.Count >= 1)
			{
				ConfigDataCharacterSkillEffectInfo configDataCharacterSkillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkillEffectInfo(configDataItemInfo.FunParams.get_Item(0));
				if (configDataCharacterSkillEffectInfo != null && configDataCharacterSkillEffectInfo.CharId == _1)
				{
					staticActor._0024Mld(configDataCharacterSkillEffectInfo.ID);
					m_compBagBase._0024phD(item, GameFunctionType.GameFunctionType_None);
				}
			}
		}
	}

	private void _0024VoB(CharacterInfo _1)
	{
		if (_1 != null)
		{
			int charId = _1.CharId;
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharacterUpdate, charId);
			m_compPipeBase._0024QsD(gameEventDefault);
			m_dcBase._0024XUe(_1);
		}
	}

	public List<IStaticActor> _0024zmD(int _1)
	{
		return _0024COB((IStaticActor staticActor, IStaticActor staticActor2) => (staticActor._0024bFC() > staticActor2._0024bFC()) ? 1 : (-1), _1);
	}

	public int _0024ZmD(int _1)
	{
		ConfigDataCharacterStarGrowInfo configDataCharacterStarGrowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(_1);
		if (configDataCharacterStarGrowInfo == null)
		{
			return int.MaxValue;
		}
		int num = 1;
		int num2 = 0;
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1);
			if (configDataCharacterBaseInfo == null)
			{
				return int.MaxValue;
			}
			num2 = configDataCharacterStarGrowInfo.ComposeCount;
			num = configDataCharacterBaseInfo.InitStar;
		}
		else
		{
			num = staticActor._0024BFC();
		}
		if (num <= 0)
		{
			_0024HQB("user:{0} character:{1} star less zero!", m_compBasicBase._0024ojD(), _1);
			return int.MaxValue;
		}
		for (int i = num - 1; i < configDataCharacterStarGrowInfo.UpStarCounts.Count; i++)
		{
			num2 += configDataCharacterStarGrowInfo.UpStarCounts.get_Item(i);
		}
		return num2;
	}

	public bool _0024aMD(int _1, int _1, out int _1)
	{
		_1 = 0;
		ConfigDataShenlinjindanInfo configDataShenlinjindanInfo = ConfigDataLoader.Instance.GetConfigDataShenlinjindanInfo(_1);
		if (configDataShenlinjindanInfo == null)
		{
			_1 = 3022;
			return false;
		}
		if (!_0024RoB(_1, out var _2, out _1))
		{
			return false;
		}
		if (!_2._0024Lmd(configDataShenlinjindanInfo, out _1))
		{
			return false;
		}
		if (!_2._0024mmd(configDataShenlinjindanInfo))
		{
			_1 = 3025;
			return false;
		}
		return true;
	}

	public bool _0024AMD(int _1, ConfigDataShenlinjindanInfo _1, out int _1)
	{
		_1 = 0;
		if (!_0024RoB(_1, out var _2, out _1))
		{
			_0024HQB("UseShenlinjindan failed, StaticActor not found, CharId={0}", _1);
			return false;
		}
		_2._0024lmd(_1);
		return true;
	}

	public bool _0024bMD(int _1, out int _1)
	{
		_1 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(_1) == null)
		{
			_1 = 3619;
			return false;
		}
		if (!m_dcBase._0024gve(_1))
		{
			_1 = 3622;
			return false;
		}
		return true;
	}

	public bool _0024BMD(int _1, out int _1)
	{
		_1 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(_1) == null)
		{
			_1 = 3619;
			return false;
		}
		if (!m_dcBase._0024Gve(_1))
		{
			_1 = 3621;
			return false;
		}
		return true;
	}

	public IEnumerable<int> _0024cMD()
	{
		return m_dcBase._0024hve();
	}

	public bool _0024CMD(int _1)
	{
		IEnumerable<IStaticActor> enumerable = _0024QmD();
		if (enumerable != null)
		{
			foreach (IStaticActor item in enumerable)
			{
				if (item != null && item._0024Lld().Contains(_1))
				{
					return true;
				}
			}
		}
		IEnumerable<BagItem> enumerable2 = m_compBagBase._0024khD<BagItem>(ItemType.ItemType_CharacterSkin);
		if (enumerable2 != null)
		{
			foreach (BagItem item2 in enumerable2)
			{
				if (item2.ItemConfig.FunParams.Count > 0 && item2.ItemConfig.FunParams.get_Item(0) == _1)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool _0024dMD(int _1)
	{
		return _0024QmD().Any((IStaticActor staticActor) => staticActor._0024Lld().Contains(_1));
	}

	public bool _0024DMD(int _1, int _1, out int _1)
	{
		if (_0024qmD(_1) == null)
		{
			_1 = 3200;
			return false;
		}
		if (_0024dMD(_1))
		{
			_1 = 3237;
			return false;
		}
		int num = _0024NIb._0024OZD();
		if (num <= 0)
		{
			_1 = 8923;
			return false;
		}
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(num);
		if (configDataPeakArenaSeasonInfo == null)
		{
			_1 = -111;
			return false;
		}
		ConfigDataCharacterSkinInfo configDataCharacterSkinInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(_1);
		if (configDataCharacterSkinInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (configDataCharacterSkinInfo.UnlockItemId == 0)
		{
			_1 = 3238;
			return false;
		}
		if (configDataCharacterSkinInfo.UnlockItemId != configDataPeakArenaSeasonInfo.SkinUnlockItemId)
		{
			_1 = 3239;
			return false;
		}
		if (!m_compBagBase._0024WhD(ItemType.ItemType_Item, configDataCharacterSkinInfo.UnlockItemId, 1))
		{
			_1 = 3002;
			return false;
		}
		int mainSkinIdInGroup = ConfigDataLoader.Instance.GetMainSkinIdInGroup(_1);
		if (!_0024dMD(mainSkinIdInGroup))
		{
			_1 = 3240;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024eMD(int _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		ConfigDataCharacterSkinInfo configDataCharacterSkinInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(_1);
		if (configDataCharacterSkinInfo == null)
		{
			return;
		}
		_1 = configDataCharacterSkinInfo.UnlockItemId;
		if (_1 != 0)
		{
			BagItem bagItem = m_compBagBase._0024jhD<BagItem>(ItemType.ItemType_Item, _1);
			if (bagItem != null)
			{
				_1 = bagItem.m_count;
			}
		}
	}

	public IStaticActorPool _0024EMD(int _1, int _1, BattleType _1 = BattleType.BattleType_None)
	{
		if (BattleStaticVar.mainBattle != null && BattleStaticVar.mainBattle._0024MDC() == BattleType.BattleType_GMTest)
		{
			BattleTeamBase hostTeam = BattleStaticVar.hostTeam;
			if (hostTeam != null)
			{
				EquipSeparatorType equipSeparatorType = EquipSeparatorType.EquipSeparatorType_Unknow;
				if (hostTeam._0024NHA() == BattleCamp.Attack)
				{
					equipSeparatorType = EquipSeparatorType.EquipSeparatorType_PVPTestAttack;
				}
				else if (hostTeam._0024NHA() == BattleCamp.Defend)
				{
					equipSeparatorType = EquipSeparatorType.EquipSeparatorType_PVPTestDefend;
				}
				List<int> list = (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataCharacterBaseInfo()
					select keyValuePair.Key).ToList();
				EquipSeparatorStaticActorPool equipSeparatorStaticActorPool = new EquipSeparatorStaticActorPool(_0024oIb, this, equipSeparatorType, list);
				if (equipSeparatorStaticActorPool._0024OPd().Count() > 0)
				{
					return equipSeparatorStaticActorPool;
				}
			}
		}
		if (_1 == BattleType.BattleType_None)
		{
			_1 = m_compBattleBase._0024iJd();
		}
		ConfigDataStaticActorPoolInfo staticActorPoolInfo = ConfigDataLoader.Instance.GetConfigDataStaticActorPoolInfo(_1);
		switch (staticActorPoolInfo.PoolType)
		{
		case StaticActorPoolType.StaticActorPoolType_Player:
			if (staticActorPoolInfo.FilterType == StaticActorPoolFilterType.StaticActorPoolFilterType_IncludeCharIds)
			{
				return new PlayerStaticActorPool(this, null, staticActorPoolInfo.FilterParams);
			}
			if (staticActorPoolInfo.FilterType == StaticActorPoolFilterType.StaticActorPoolFilterType_ExcludeCharIds)
			{
				return new PlayerStaticActorPool(this, staticActorPoolInfo.FilterParams, null);
			}
			return new PlayerStaticActorPool(this, null, null);
		case StaticActorPoolType.StaticActorPoolType_PresetLevel:
		{
			List<int> list5 = null;
			if (staticActorPoolInfo.FilterType == StaticActorPoolFilterType.StaticActorPoolFilterType_Default)
			{
				list5 = (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataCharacterBaseInfo()
					select keyValuePair.Key).ToList();
			}
			else if (staticActorPoolInfo.FilterType == StaticActorPoolFilterType.StaticActorPoolFilterType_IncludeCharIds)
			{
				list5 = staticActorPoolInfo.FilterParams;
			}
			else if (staticActorPoolInfo.FilterType == StaticActorPoolFilterType.StaticActorPoolFilterType_ExcludeCharIds)
			{
				list5 = (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataCharacterBaseInfo()
					select keyValuePair.Key into item
					where !staticActorPoolInfo.FilterParams.Contains(item)
					select item).ToList();
			}
			if (list5 != null)
			{
				return new PresetStaticActorPool(list5, staticActorPoolInfo.Param1);
			}
			break;
		}
		case StaticActorPoolType.StaticActorPoolType_Maxed:
		{
			List<int> list3 = null;
			if (staticActorPoolInfo.FilterType == StaticActorPoolFilterType.StaticActorPoolFilterType_Default)
			{
				list3 = (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataCharacterBaseInfo()
					select keyValuePair.Key).ToList();
			}
			else if (staticActorPoolInfo.FilterType == StaticActorPoolFilterType.StaticActorPoolFilterType_IncludeCharIds)
			{
				list3 = staticActorPoolInfo.FilterParams;
			}
			else if (staticActorPoolInfo.FilterType == StaticActorPoolFilterType.StaticActorPoolFilterType_ExcludeCharIds)
			{
				list3 = (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataCharacterBaseInfo()
					select keyValuePair.Key into item
					where !staticActorPoolInfo.FilterParams.Contains(item)
					select item).ToList();
			}
			if (list3 != null)
			{
				return new MaxedStaticActorPool(list3);
			}
			break;
		}
		case StaticActorPoolType.StaticActorPoolType_ClimbTower:
		{
			ConfigDataClimbTowerGameInfo value = ConfigDataLoader.Instance.GetAllConfigDataClimbTowerGameInfo().FirstOrDefault((KeyValuePair<int, ConfigDataClimbTowerGameInfo> keyValuePair) => keyValuePair.Value.ActorPool == _1).Value;
			IClimbTowerGame climbTowerGame = m_compClimbTowerBase._0024EoD(value.ID);
			if (climbTowerGame != null)
			{
				return new ClimbTowerStaticActorPool(climbTowerGame);
			}
			break;
		}
		case StaticActorPoolType.StaticActorPoolType_YunShan:
			return new YunShanStaticActorPool(m_compYunShanBase, staticActorPoolInfo.Param1);
		case StaticActorPoolType.StaticActorPoolType_CustomizedCharacter:
			return new CustomizedCharacterStaticActorPool(m_compCustomizedCharacterBase, this);
		case StaticActorPoolType.StaticActorPoolType_SelfBuildSect:
			return new SelfBuildSectStaticActorPool(m_compSelfBuildSectBase, this);
		case StaticActorPoolType.StaticActorPoolType_EquipSeparator:
		{
			List<int> list4 = null;
			if (staticActorPoolInfo.FilterType == StaticActorPoolFilterType.StaticActorPoolFilterType_Default)
			{
				list4 = (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataCharacterBaseInfo()
					select keyValuePair.Key).ToList();
			}
			else if (staticActorPoolInfo.FilterType == StaticActorPoolFilterType.StaticActorPoolFilterType_IncludeCharIds)
			{
				list4 = staticActorPoolInfo.FilterParams;
			}
			else if (staticActorPoolInfo.FilterType == StaticActorPoolFilterType.StaticActorPoolFilterType_ExcludeCharIds)
			{
				list4 = (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataCharacterBaseInfo()
					select keyValuePair.Key into item
					where !staticActorPoolInfo.FilterParams.Contains(item)
					select item).ToList();
			}
			if (list4 != null)
			{
				EquipSeparatorType param = (EquipSeparatorType)staticActorPoolInfo.Param1;
				return new EquipSeparatorStaticActorPool(_0024oIb, this, param, list4);
			}
			break;
		}
		case StaticActorPoolType.StaticActorPoolType_PVP:
		{
			List<int> list2 = null;
			if (staticActorPoolInfo.FilterType == StaticActorPoolFilterType.StaticActorPoolFilterType_Default)
			{
				list2 = (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataCharacterBaseInfo()
					select keyValuePair.Key).ToList();
			}
			else if (staticActorPoolInfo.FilterType == StaticActorPoolFilterType.StaticActorPoolFilterType_IncludeCharIds)
			{
				list2 = staticActorPoolInfo.FilterParams;
			}
			else if (staticActorPoolInfo.FilterType == StaticActorPoolFilterType.StaticActorPoolFilterType_ExcludeCharIds)
			{
				list2 = (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataCharacterBaseInfo()
					select keyValuePair.Key into item
					where !staticActorPoolInfo.FilterParams.Contains(item)
					select item).ToList();
			}
			if (list2 != null)
			{
				return new PVPStaticActorPool(_0024oIb, this, _1, list2);
			}
			break;
		}
		case StaticActorPoolType.StaticActorPoolType_Mercenary:
		{
			int num2 = _0024gNd();
			if (_1 > 0)
			{
				num2 = _1;
			}
			return new MercenaryStaticActorPool(num2, staticActorPoolInfo.FilterParams);
		}
		case StaticActorPoolType.StaticActorPoolType_Union:
			return new UnionStaticActorPool(this, staticActorPoolInfo.FilterParams, _1);
		case StaticActorPoolType.StaticActorPoolType_FengShen:
			return new FengShenStaticActorPool(_0024OIb);
		case StaticActorPoolType.StaticActorPoolType_RiftLevelMercenary:
		{
			int num5 = 0;
			if (m_compBattleBase._0024iJd() == BattleType.BattleType_Rift)
			{
				num5 = m_compBattleBase._0024IJd(2);
			}
			int num6 = _0024gNd();
			if (_1 > 0)
			{
				num6 = _1;
			}
			return new RiftLevelMercenaryStaticActorPool(num6, num5);
		}
		case StaticActorPoolType.StaticActorPoolType_BotGame:
			return new BotGameStaticActorPool(_0024pIb, staticActorPoolInfo.Param1);
		case StaticActorPoolType.StaticActorPoolType_BotGameReward:
			return new BotGameRewardStaticActorPool(this, _0024pIb, staticActorPoolInfo.Param1);
		case StaticActorPoolType.StaticActorPoolType_SwordCompetitionMercenary:
		{
			int num3 = 0;
			if (m_compBattleBase._0024iJd() == BattleType.BattleType_YiJianLu)
			{
				num3 = m_compBattleBase._0024IJd(2);
			}
			int num4 = _0024gNd();
			if (_1 > 0)
			{
				num4 = _1;
			}
			return new SwordLevelMercenaryStaticActorPool(num4, num3);
		}
		case StaticActorPoolType.StaticActorPoolType_SkillEffectMercenary:
		{
			int num = _0024gNd();
			if (_1 > 0)
			{
				num = _1;
			}
			return new SkillEffectMercenaryStaticActorPool(_0024fQB(), num, staticActorPoolInfo.FilterParams);
		}
		default:
			throw new ArgumentOutOfRangeException();
		}
		throw new NotImplementedException();
	}

	public bool _0024fMD(int _1)
	{
		IStaticActorPool staticActorPool = _0024EMD(_1, 0);
		if (staticActorPool != null)
		{
			if (!staticActorPool._0024pPd(StaticActorPoolType.StaticActorPoolType_RiftLevelMercenary) && !staticActorPool._0024pPd(StaticActorPoolType.StaticActorPoolType_SwordCompetitionMercenary))
			{
				return staticActorPool._0024pPd(StaticActorPoolType.StaticActorPoolType_Mercenary);
			}
			return true;
		}
		return false;
	}

	public int _0024FMD(int _1)
	{
		return m_dcBase._0024vUe(_1).BattlePower;
	}

	public int _0024gMD()
	{
		return m_dcBase._0024bve();
	}

	public int _0024GMD()
	{
		return m_dcBase._0024Cve();
	}

	public int _0024hMD()
	{
		return m_dcBase._0024Dve();
	}

	public int _0024HMD()
	{
		return m_dcBase._0024Eve();
	}

	public int _0024iMD()
	{
		return m_dcBase._0024Fve();
	}

	public List<IStaticActor> _0024IMD(int _1)
	{
		return _0024COB((IStaticActor staticActor, IStaticActor staticActor2) => staticActor._0024dJC() - staticActor2._0024dJC(), _1);
	}

	public bool _0024jMD(int _1, int _1, out int _1)
	{
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024Lld().Contains(_1))
		{
			_1 = 3227;
			return false;
		}
		int num = staticActor._0024NIC();
		if (!staticActor._0024lld(_1, out _1))
		{
			return false;
		}
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharSkinChange, _1, _1);
		m_compPipeBase._0024QsD(gameEventDefault);
		m_operatorLog.OutputHeroSkinOperateLog(_1, num, staticActor._0024NIC());
		_1 = 0;
		return true;
	}

	public bool _0024JMD(int _1, int _1, out int _1)
	{
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (_1 != 0 && !staticActor._0024nld().Contains(_1))
		{
			_1 = 3245;
			return false;
		}
		staticActor._0024OIC();
		if (!staticActor._0024old(_1, out _1))
		{
			return false;
		}
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharSkillEffectChange, _1, _1);
		m_compPipeBase._0024QsD(gameEventDefault);
		_1 = 0;
		return true;
	}

	public HashSet<int> _0024kMD(int _1)
	{
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			return new HashSet<int>();
		}
		return staticActor._0024nld();
	}

	private int _0024woB(int _1)
	{
		List<IStaticActor> list = _0024IMD(_1);
		int battlePower = 0;
		list.ForEach((IStaticActor staticActor) =>
		{
			battlePower += staticActor._0024dJC();
		});
		return battlePower;
	}

	private void _0024WoB()
	{
		if (_0024yoB())
		{
			int num = _0024woB(5);
			m_dcBase._0024cve(num);
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.TopFiveBattlePowerUpdate);
			m_compPipeBase._0024QsD(gameEventDefault);
		}
	}

	private void _0024xoB()
	{
		if (_0024YoB())
		{
			int num = _0024woB(15);
			m_dcBase._0024dve(num);
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.TopFifteenBattlePowerUpdate);
			m_compPipeBase._0024QsD(gameEventDefault);
		}
	}

	private void _0024XoB()
	{
		if (_0024zoB())
		{
			IStaticActor staticActor = _0024IMD(1).FirstOrDefault();
			if (staticActor != null)
			{
				int num = staticActor._0024MIC();
				int num2 = _0024woB(1);
				m_dcBase._0024fve(num2);
				m_dcBase._0024eve(num);
				GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.ChampionCharBattlePowerUpdate);
				m_compPipeBase._0024QsD(gameEventDefault);
			}
		}
	}

	private bool _0024yoB()
	{
		int num = _0024GMD();
		return _0024woB(5) != num;
	}

	private bool _0024YoB()
	{
		int num = _0024hMD();
		return _0024woB(15) != num;
	}

	private bool _0024zoB()
	{
		int num = _0024iMD();
		return _0024woB(1) != num;
	}

	private void _0024ZoB(int _1)
	{
		_0024DOB(_1);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharacterBattlePowerUp, _1);
		m_compPipeBase._0024QsD(gameEventDefault);
	}

	private void _0024aOB(int _1, int _1)
	{
		m_compPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.CharAddSkin, _1, _1));
	}

	public CharacterFetterInfo _0024KMD(int _1)
	{
		ConfigDataCharacterFettersGroupInfo configDataCharacterFettersGroupInfo = ConfigDataLoader.Instance.GetConfigDataCharacterFettersGroupInfo(_1);
		if (configDataCharacterFettersGroupInfo == null)
		{
			return null;
		}
		CharacterFetterInfo characterFetterInfo = new CharacterFetterInfo
		{
			FetterGroupId = configDataCharacterFettersGroupInfo.ID
		};
		for (int i = 0; i < configDataCharacterFettersGroupInfo.ConditionInfo.Count; i++)
		{
			FettersConditionInfo fettersConditionInfo = configDataCharacterFettersGroupInfo.ConditionInfo.get_Item(i);
			int p = fettersConditionInfo.P1;
			switch (fettersConditionInfo.ConditionType)
			{
			case FettersConditionType.FettersConditionType_Star:
			{
				int num2 = 0;
				foreach (int character in configDataCharacterFettersGroupInfo.Characters)
				{
					CharacterInfo characterInfo2 = _0024omD(character);
					if (characterInfo2 != null)
					{
						num2 += characterInfo2.Star;
					}
				}
				if (num2 >= p)
				{
					characterFetterInfo.StarIndex = i;
				}
				break;
			}
			case FettersConditionType.FettersConditionType_StargazingLevel:
			{
				int num = 0;
				foreach (int character2 in configDataCharacterFettersGroupInfo.Characters)
				{
					CharacterInfo characterInfo = _0024omD(character2);
					if (characterInfo == null)
					{
						continue;
					}
					foreach (CharacterStargazingStepInfo stargazingInfo in characterInfo.m_listStarInfo.StargazingInfos)
					{
						if (stargazingInfo.Level > 0)
						{
							num += stargazingInfo.Level;
						}
					}
				}
				if (num >= fettersConditionInfo.P1)
				{
					characterFetterInfo.StargazingIndex = i;
				}
				break;
			}
			default:
				throw new ArgumentOutOfRangeException();
			}
		}
		return characterFetterInfo;
	}

	public List<CharacterFetterInfo> _0024lMD()
	{
		List<CharacterFetterInfo> list = new List<CharacterFetterInfo>();
		foreach (KeyValuePair<int, ConfigDataCharacterFettersGroupInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterFettersGroupInfo())
		{
			int iD = item.Value.ID;
			CharacterFetterInfo characterFetterInfo = _0024KMD(iD);
			if (characterFetterInfo.StarIndex >= 0 || characterFetterInfo.StargazingIndex >= 0)
			{
				list.Add(characterFetterInfo);
			}
		}
		return list;
	}

	protected List<CharacterFetterInfo> _0024AOB(int _1)
	{
		List<CharacterFetterInfo> list = new List<CharacterFetterInfo>();
		foreach (ConfigDataCharacterFettersGroupInfo characterFetterGroup in ConfigDataLoader.Instance.GetCharacterFetterGroups(_1))
		{
			CharacterFetterInfo characterFetterInfo = _0024KMD(characterFetterGroup.ID);
			if (characterFetterInfo.StarIndex >= 0 || characterFetterInfo.StargazingIndex >= 0)
			{
				list.Add(characterFetterInfo);
			}
		}
		return list;
	}

	protected void _0024bOB(int _1)
	{
		foreach (CharacterFetterInfo item in _0024AOB(_1))
		{
			if (item.StarIndex >= 0)
			{
				foreach (IStaticActor item2 in _0024QmD())
				{
					item2._0024ULd(item.FetterGroupId, FettersConditionType.FettersConditionType_Star, item.StarIndex);
				}
			}
			if (item.StargazingIndex < 0)
			{
				continue;
			}
			foreach (IStaticActor item3 in _0024QmD())
			{
				item3._0024ULd(item.FetterGroupId, FettersConditionType.FettersConditionType_StargazingLevel, item.StargazingIndex);
			}
		}
	}

	protected void _0024BOB(int _1, List<CharacterFetterInfo> _1, List<CharacterFetterInfo> _1)
	{
		foreach (CharacterFetterInfo item in _1)
		{
			int fetterGroupId = item.FetterGroupId;
			CharacterFetterInfo characterFetterInfo = _1.Find((CharacterFetterInfo characterFetterInfo2) => characterFetterInfo2.FetterGroupId == fetterGroupId);
			if (characterFetterInfo == null)
			{
				if (item.StarIndex >= 0)
				{
					_0024cOB(fetterGroupId, FettersConditionType.FettersConditionType_Star, -1, item.StarIndex);
				}
				if (item.StargazingIndex >= 0)
				{
					_0024cOB(fetterGroupId, FettersConditionType.FettersConditionType_StargazingLevel, -1, item.StargazingIndex);
				}
			}
			else
			{
				if (item.StarIndex > characterFetterInfo.StarIndex)
				{
					_0024cOB(fetterGroupId, FettersConditionType.FettersConditionType_Star, characterFetterInfo.StarIndex, item.StarIndex);
				}
				if (item.StargazingIndex > characterFetterInfo.StargazingIndex)
				{
					_0024cOB(fetterGroupId, FettersConditionType.FettersConditionType_StargazingLevel, characterFetterInfo.StargazingIndex, item.StargazingIndex);
				}
			}
		}
	}

	protected void _0024cOB(int _1, FettersConditionType _1, int _1, int _1)
	{
		foreach (IStaticActor item in _0024QmD())
		{
			item._0024ULd(_1, _1, _1);
		}
		m_compPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.CharacterFetterGroupUp, _1, (int)_1, _1, _1));
		_0024gQB($"OnFetterGroupChange,FetterGroupId:{_1} ConditionType:{_1} OldIndex:{_1} NewIndex:{_1}");
	}

	protected List<IStaticActor> _0024COB(Comparison<IStaticActor> _1, int _1)
	{
		List<IStaticActor> list = _0024dOB(_1);
		if (list.Count <= _1)
		{
			return list;
		}
		return list.GetRange(0, _1);
	}

	protected List<IStaticActor> _0024dOB(Comparison<IStaticActor> _1)
	{
		List<IStaticActor> list = new List<IStaticActor>(100);
		foreach (KeyValuePair<int, IStaticActor> charId2Actor in m_charId2Actors)
		{
			bool flag = false;
			for (int num = list.Count - 1; num >= 0; num--)
			{
				if (_1(list.get_Item(num), charId2Actor.Value) > 0)
				{
					list.Insert(num + 1, charId2Actor.Value);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				list.Insert(0, charId2Actor.Value);
			}
		}
		return list;
	}

	public bool _0024LMD(int _1, out int _1)
	{
		if (m_dcBase._0024vUe(_1) != null)
		{
			_1 = 3205;
			return false;
		}
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1);
		if (configDataCharacterBaseInfo == null || configDataCharacterBaseInfo.WeaponId == 0 || configDataCharacterBaseInfo.EquipIds.Count == 0)
		{
			_1 = 3101;
			return false;
		}
		ConfigDataCharacterStarGrowInfo configDataCharacterStarGrowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(_1);
		if (configDataCharacterStarGrowInfo == null)
		{
			_1 = 3101;
			return false;
		}
		if (!m_compBagBase._0024WhD(ItemType.ItemType_CharacterFragment, configDataCharacterStarGrowInfo.ComposeAndUpStarItemId, configDataCharacterStarGrowInfo.ComposeCount))
		{
			_1 = 3204;
			return false;
		}
		_1 = 0;
		return true;
	}

	public virtual bool _0024mMD(int _1, out int _1)
	{
		if (!_0024LMD(_1, out _1))
		{
			return false;
		}
		ConfigDataCharacterStarGrowInfo configDataCharacterStarGrowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(_1);
		m_compBagBase._0024MhD(ItemType.ItemType_CharacterFragment, configDataCharacterStarGrowInfo.ComposeAndUpStarItemId, configDataCharacterStarGrowInfo.ComposeCount, GameFunctionType.GameFunctionType_CharacterCompose);
		CharacterInfo characterInfo = CharacterInfo._0024lgb(configDataCharacterStarGrowInfo.ID);
		_0024YmD(characterInfo, GameFunctionType.GameFunctionType_CharacterCompose);
		return true;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
	}

	public virtual List<GameEventIdDefine> GetSupportEventIds()
	{
		return new List<GameEventIdDefine>
		{
			GameEventIdDefine.CharacterAdd,
			GameEventIdDefine.CharacterLevelUp,
			GameEventIdDefine.StarShiftCharacterLevelUp,
			GameEventIdDefine.CharacterStarUp
		};
	}

	public virtual void OnEvent(GameEvent _1)
	{
		switch (_1.m_eventId)
		{
		case GameEventIdDefine.CharacterAdd:
		{
			GameEventDefault gameEventDefault3 = _1 as GameEventDefault;
			if (!_0024eOB(gameEventDefault3))
			{
				_0024DOB(gameEventDefault3.m_p1);
			}
			break;
		}
		case GameEventIdDefine.CharacterLevelUp:
		{
			GameEventDefault gameEventDefault2 = _1 as GameEventDefault;
			if (!_0024eOB(gameEventDefault2))
			{
				_0024mud(gameEventDefault2.m_p1, gameEventDefault2.m_p2);
			}
			break;
		}
		case GameEventIdDefine.StarShiftCharacterLevelUp:
			_0024mOB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.BattleStatistics:
			_0024MOB(_1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.CharacterStarUp:
		{
			GameEventDefault gameEventDefault = _1 as GameEventDefault;
			_0024GpB(gameEventDefault.m_p1);
			break;
		}
		}
	}

	private void _0024DOB(int _1)
	{
		if (_0024qmD(_1) == null)
		{
			return;
		}
		int num = 0;
		foreach (IStaticActor item in _0024QmD())
		{
			num += item._0024dJC();
		}
		m_dcBase._0024Bve(num);
		_0024WoB();
		_0024xoB();
		_0024XoB();
	}

	protected bool _0024eOB(GameEvent _1)
	{
		if (_1 == null)
		{
			_0024HQB("事件类型不是GameEventDefault类型");
			return true;
		}
		return false;
	}

	protected virtual void _0024mud(int _1, int _1)
	{
		_0024EOB(_1, _1);
	}

	protected void _0024EOB(int _1, int _1)
	{
		int num = ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(_1 - 1)?.InnerPowerPoint ?? 0;
		ConfigDataCharacterLevelInfo configDataCharacterLevelInfo = ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(_1);
		int num2 = configDataCharacterLevelInfo.InnerPowerPoint - num;
		if (num2 > 0)
		{
			m_operatorLog.OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_InnerPowerPoint, num2, configDataCharacterLevelInfo.InnerPowerPoint, GameFunctionType.GameFunctionType_CharacterLevelUp, _1.ToString());
		}
	}

	protected bool _0024fOB(int _1, int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GiveWeaponRecipeWhenCharLevelUp_Exception) == _1)
		{
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GiveWeaponRecipeWhenCharLevelUp);
		if (_1 != configDataConfigableConstInt)
		{
			return false;
		}
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			return false;
		}
		int startGradeId = staticActor._0024HMd().Config.StartGradeId;
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = ConfigDataLoader.Instance.GetConfigDataWeaponGradeInfo(startGradeId);
		if (configDataWeaponGradeInfo == null || configDataWeaponGradeInfo.NeedRecipeId == 0)
		{
			return false;
		}
		BagItem bagItem = m_compBagBase._0024jhD<BagItem>(ItemType.ItemType_WeaponRecipe, configDataWeaponGradeInfo.NeedRecipeId);
		if (bagItem != null && bagItem.m_count >= 1)
		{
			return false;
		}
		if (staticActor._0024RiC() > 1)
		{
			return false;
		}
		return true;
	}

	private void _0024FOB()
	{
		m_compBagBase._0024AHD();
		foreach (CharacterInfo item in m_dcBase._0024xUe())
		{
			if (item.Weapon == null)
			{
				continue;
			}
			long[] soulStoneInstanceIds = item.Weapon.SoulStoneInstanceIds;
			foreach (long num in soulStoneInstanceIds)
			{
				if (num != 0L)
				{
					m_compBagBase._0024wHD(num, item.CharId);
				}
			}
		}
	}

	private void _0024gOB()
	{
		m_compBagBase._0024bHD();
		foreach (CharacterInfo item in m_dcBase._0024xUe())
		{
			if (item.EquipInfos == null)
			{
				continue;
			}
			foreach (KeyValuePair<CharacterEquipType, CharacterEquipInfo> equipInfo in item.EquipInfos)
			{
				if (equipInfo.Value != null && equipInfo.Value.ScrollInstanceId != 0L)
				{
					m_compBagBase._0024UhD(equipInfo.Value.ScrollInstanceId, item.CharId);
				}
			}
		}
	}

	private void _0024GOB()
	{
		foreach (KeyValuePair<int, ConfigDataCharacterSkinInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterSkinInfo())
		{
			if (item.Value.IsAssetReplace)
			{
				int key = item.Key;
				if (!_0024CMD(key))
				{
					_0024bMD(key, out var _);
				}
			}
		}
	}

	private bool _0024hOB(int _1, InnerPowerBranch _1, out int _1, bool _1 = false)
	{
		IStaticActor staticActor = _0024qmD(_1);
		int num = staticActor._0024VLd(_1) + 1;
		int num2 = 0;
		int num3 = 0;
		if (!_1)
		{
			int num4 = staticActor._0024YLd();
			num3 = staticActor._0024yLd(_1);
			IEnumerable<ItemInfo> enumerable = staticActor._0024XLd(_1);
			m_compBagBase._0024PhD(enumerable, GameFunctionType.GameFunctionType_InnerPower);
			num2 = num3 - num4;
			if (num2 > 0)
			{
				string text = $"{_1}_{(int)_1}_{num}";
				int num5 = m_compBagBase._0024DiD(_1);
				int num6 = 0;
				if (num3 > num4 && num5 > 0)
				{
					num6 = Math.Min(num3 - num4, num5);
					m_compBagBase._0024eiD(_1, num6, GameFunctionType.GameFunctionType_InnerPower, text);
				}
				int num7 = num2 - num6;
				if (num7 > 0)
				{
					_0024HOB(_1, num7);
					foreach (BagItem item in m_compBagBase._0024LhD<BagItem>(ItemFunType.ItemFunType_InnerPowerPoint))
					{
						int num8 = Math.Min(num7, item.m_count);
						m_compBagBase._0024MhD(item.m_type, item.m_itemId, num8, GameFunctionType.GameFunctionType_InnerPower, text);
						num7 -= num8;
						if (num7 <= 0)
						{
							break;
						}
					}
				}
			}
		}
		if (!staticActor._0024xLd(_1, out _1))
		{
			return false;
		}
		m_operatorLog.OutputCharInnerPower(_1, staticActor._0024bFC(), staticActor._0024BFC(), _1, num);
		if (!_1)
		{
			int num9 = Math.Max(0, num2);
			int num10 = num3 - num9;
			if (num10 > 0)
			{
				m_operatorLog.OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_InnerPowerPoint, -num10, staticActor._0024YLd(), GameFunctionType.GameFunctionType_InnerPower, _1.ToString());
			}
		}
		return true;
	}

	public IEnumerable<int> _0024MMD()
	{
		return m_dcBase._0024Hve();
	}

	public bool _0024nMD(int _1)
	{
		return m_dcBase._0024ive(_1);
	}

	public bool _0024NMD(int _1)
	{
		return m_dcBase._0024Ive(_1);
	}

	public bool _0024oMD(int _1, int _1, bool _1, out int _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		_1 = 0;
		if ((m_compOperationalActivityBase._0024uYD(OperationalActivityType.OperationalActivityType_CharacterExclusiveMaterialExchange, ActivtyOpenLimitFlag.InOperation) == null) & _1)
		{
			_1 = 6907;
			return false;
		}
		if (_0024qmD(_1) == null)
		{
			_1 = int.MinValue;
			return false;
		}
		CharacterExclusiveMaterialExchangeInfo characterExclusiveMaterialExchangeInfo = m_dcBase._0024jve(_1);
		if (characterExclusiveMaterialExchangeInfo == null)
		{
			return true;
		}
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(_1);
		if (configDataCharacterExclusiveMaterialInfo == null || _1 <= 0)
		{
			_1 = int.MinValue;
			return false;
		}
		if (configDataCharacterExclusiveMaterialInfo.InnerPowerMaterialId.Contains(_1))
		{
			_1 = characterExclusiveMaterialExchangeInfo.InnerPowerMaterialExchangeCount;
		}
		if (configDataCharacterExclusiveMaterialInfo.DivineWeaponMaterialId.Contains(_1))
		{
			_1 = characterExclusiveMaterialExchangeInfo.DivineWeaponMaterialExchangeCount;
		}
		if (configDataCharacterExclusiveMaterialInfo.InnerForceMaterialId.Contains(_1))
		{
			_1 = characterExclusiveMaterialExchangeInfo.InnerForceMaterialExchangeCount;
		}
		if (configDataCharacterExclusiveMaterialInfo.ArcaneSkillMaterialId.Contains(_1))
		{
			_1 = characterExclusiveMaterialExchangeInfo.ArcaneSkillMaterialExchangeCount;
		}
		if (configDataCharacterExclusiveMaterialInfo.StarCrystalAttackSSR.Contains(_1))
		{
			_1 = characterExclusiveMaterialExchangeInfo.StarCrystalAttackExchangeCount;
		}
		if (configDataCharacterExclusiveMaterialInfo.StarCrystalDefendSSR.Contains(_1))
		{
			_1 = characterExclusiveMaterialExchangeInfo.StarCrystalDefendExchangeCount;
		}
		if (configDataCharacterExclusiveMaterialInfo.StarCrystalHpSSR.Contains(_1))
		{
			_1 = characterExclusiveMaterialExchangeInfo.StarCrystalHpExchangeCount;
		}
		BagItem bagItem = m_compBagBase._0024jhD<BagItem>(ItemType.ItemType_Material, _1);
		if (bagItem == null || bagItem.m_count <= 0)
		{
			_1 = 3002;
			return false;
		}
		if (configDataCharacterExclusiveMaterialInfo.InnerPowerMaterialId.Contains(_1))
		{
			_1 = Math.Min(bagItem.m_count, characterExclusiveMaterialExchangeInfo.InnerPowerMaterialExchangeCount);
		}
		if (configDataCharacterExclusiveMaterialInfo.DivineWeaponMaterialId.Contains(_1))
		{
			_1 = Math.Min(bagItem.m_count, characterExclusiveMaterialExchangeInfo.DivineWeaponMaterialExchangeCount);
		}
		if (configDataCharacterExclusiveMaterialInfo.InnerForceMaterialId.Contains(_1))
		{
			_1 = Math.Min(bagItem.m_count, characterExclusiveMaterialExchangeInfo.InnerForceMaterialExchangeCount);
		}
		if (configDataCharacterExclusiveMaterialInfo.ArcaneSkillMaterialId.Contains(_1))
		{
			_1 = Math.Min(bagItem.m_count, characterExclusiveMaterialExchangeInfo.ArcaneSkillMaterialExchangeCount);
		}
		if (configDataCharacterExclusiveMaterialInfo.StarCrystalAttackSSR.Contains(_1))
		{
			_1 = Math.Min(bagItem.m_count, characterExclusiveMaterialExchangeInfo.StarCrystalAttackExchangeCount);
		}
		if (configDataCharacterExclusiveMaterialInfo.StarCrystalDefendSSR.Contains(_1))
		{
			_1 = Math.Min(bagItem.m_count, characterExclusiveMaterialExchangeInfo.StarCrystalDefendExchangeCount);
		}
		if (configDataCharacterExclusiveMaterialInfo.StarCrystalHpSSR.Contains(_1))
		{
			_1 = Math.Min(bagItem.m_count, characterExclusiveMaterialExchangeInfo.StarCrystalHpExchangeCount);
		}
		return true;
	}

	public void _0024OMD(int _1, int _1, int _1)
	{
		if (_1 <= 0)
		{
			return;
		}
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(_1);
		if (m_dcBase._0024jve(_1) != null)
		{
			GameFunctionType gameFunctionType = GameFunctionType.GameFunctionType_CharacterExclusiveMaterialExchange;
			m_compBagBase._0024MhD(ItemType.ItemType_Material, _1, _1, gameFunctionType);
			if (configDataCharacterExclusiveMaterialInfo.InnerPowerMaterialId.Contains(_1))
			{
				int num = m_compBagBase._0024kTd();
				m_compBagBase._0024mhD(ItemType.ItemType_Item, num, _1, gameFunctionType);
				_0024HOB(_1, -_1);
			}
			if (configDataCharacterExclusiveMaterialInfo.DivineWeaponMaterialId.Contains(_1))
			{
				int num2 = m_compBagBase._0024fiD();
				m_compBagBase._0024mhD(ItemType.ItemType_Material, num2, _1, gameFunctionType);
				_0024iOB(_1, -_1);
			}
			if (configDataCharacterExclusiveMaterialInfo.InnerForceMaterialId.Contains(_1))
			{
				int num3 = m_compBagBase._0024giD();
				m_compBagBase._0024mhD(ItemType.ItemType_Material, num3, _1, gameFunctionType);
				_0024IOB(_1, -_1);
			}
			if (configDataCharacterExclusiveMaterialInfo.ArcaneSkillMaterialId.Contains(_1))
			{
				int num4 = m_compBagBase._0024HiD();
				m_compBagBase._0024mhD(ItemType.ItemType_Material, num4, _1, gameFunctionType);
				_0024jOB(_1, -_1);
			}
			if (configDataCharacterExclusiveMaterialInfo.StarCrystalAttackSSR.Contains(_1))
			{
				int num5 = m_compBagBase._0024kiD();
				m_compBagBase._0024mhD(ItemType.ItemType_Material, num5, _1, gameFunctionType);
				_0024kOB(_1, -_1);
			}
			if (configDataCharacterExclusiveMaterialInfo.StarCrystalDefendSSR.Contains(_1))
			{
				int num6 = m_compBagBase._0024KiD();
				m_compBagBase._0024mhD(ItemType.ItemType_Material, num6, _1, gameFunctionType);
				_0024KOB(_1, -_1);
			}
			if (configDataCharacterExclusiveMaterialInfo.StarCrystalHpSSR.Contains(_1))
			{
				int num7 = m_compBagBase._0024liD();
				m_compBagBase._0024mhD(ItemType.ItemType_Material, num7, _1, gameFunctionType);
				_0024lOB(_1, -_1);
			}
		}
	}

	private void _0024HOB(int _1, int _1)
	{
		CharacterExclusiveMaterialExchangeInfo characterExclusiveMaterialExchangeInfo = m_dcBase._0024jve(_1);
		if (characterExclusiveMaterialExchangeInfo == null)
		{
			characterExclusiveMaterialExchangeInfo = new CharacterExclusiveMaterialExchangeInfo();
			characterExclusiveMaterialExchangeInfo.CharId = _1;
		}
		characterExclusiveMaterialExchangeInfo.InnerPowerMaterialExchangeCount += _1;
		m_dcBase._0024Jve(characterExclusiveMaterialExchangeInfo);
	}

	private void _0024iOB(int _1, int _1)
	{
		CharacterExclusiveMaterialExchangeInfo characterExclusiveMaterialExchangeInfo = m_dcBase._0024jve(_1);
		if (characterExclusiveMaterialExchangeInfo == null)
		{
			characterExclusiveMaterialExchangeInfo = new CharacterExclusiveMaterialExchangeInfo();
			characterExclusiveMaterialExchangeInfo.CharId = _1;
		}
		characterExclusiveMaterialExchangeInfo.DivineWeaponMaterialExchangeCount += _1;
		m_dcBase._0024Jve(characterExclusiveMaterialExchangeInfo);
	}

	private void _0024IOB(int _1, int _1)
	{
		CharacterExclusiveMaterialExchangeInfo characterExclusiveMaterialExchangeInfo = m_dcBase._0024jve(_1);
		if (characterExclusiveMaterialExchangeInfo == null)
		{
			characterExclusiveMaterialExchangeInfo = new CharacterExclusiveMaterialExchangeInfo();
			characterExclusiveMaterialExchangeInfo.CharId = _1;
		}
		characterExclusiveMaterialExchangeInfo.InnerForceMaterialExchangeCount += _1;
		m_dcBase._0024Jve(characterExclusiveMaterialExchangeInfo);
	}

	private void _0024jOB(int _1, int _1)
	{
		CharacterExclusiveMaterialExchangeInfo characterExclusiveMaterialExchangeInfo = m_dcBase._0024jve(_1);
		if (characterExclusiveMaterialExchangeInfo == null)
		{
			characterExclusiveMaterialExchangeInfo = new CharacterExclusiveMaterialExchangeInfo();
			characterExclusiveMaterialExchangeInfo.CharId = _1;
		}
		characterExclusiveMaterialExchangeInfo.ArcaneSkillMaterialExchangeCount += _1;
		m_dcBase._0024Jve(characterExclusiveMaterialExchangeInfo);
	}

	protected void _0024JOB(int _1, StarCrystalSlotType _1, int _1)
	{
		switch (_1)
		{
		case StarCrystalSlotType.StarCrystalSlotType_AttackPhysic:
		case StarCrystalSlotType.StarCrystalSlotType_AttackMagic:
			_0024kOB(_1, _1);
			break;
		case StarCrystalSlotType.StarCrystalSlotType_DefendPhysic:
		case StarCrystalSlotType.StarCrystalSlotType_DefendMagic:
			_0024KOB(_1, _1);
			break;
		case StarCrystalSlotType.StarCrystalSlotType_HpPhysic:
		case StarCrystalSlotType.StarCrystalSlotType_HpMagic:
			_0024lOB(_1, _1);
			break;
		}
	}

	private void _0024kOB(int _1, int _1)
	{
		CharacterExclusiveMaterialExchangeInfo characterExclusiveMaterialExchangeInfo = m_dcBase._0024jve(_1);
		if (characterExclusiveMaterialExchangeInfo == null)
		{
			characterExclusiveMaterialExchangeInfo = new CharacterExclusiveMaterialExchangeInfo();
			characterExclusiveMaterialExchangeInfo.CharId = _1;
		}
		characterExclusiveMaterialExchangeInfo.StarCrystalAttackExchangeCount += _1;
		m_dcBase._0024Jve(characterExclusiveMaterialExchangeInfo);
	}

	private void _0024KOB(int _1, int _1)
	{
		CharacterExclusiveMaterialExchangeInfo characterExclusiveMaterialExchangeInfo = m_dcBase._0024jve(_1);
		if (characterExclusiveMaterialExchangeInfo == null)
		{
			characterExclusiveMaterialExchangeInfo = new CharacterExclusiveMaterialExchangeInfo();
			characterExclusiveMaterialExchangeInfo.CharId = _1;
		}
		characterExclusiveMaterialExchangeInfo.StarCrystalDefendExchangeCount += _1;
		m_dcBase._0024Jve(characterExclusiveMaterialExchangeInfo);
	}

	private void _0024lOB(int _1, int _1)
	{
		CharacterExclusiveMaterialExchangeInfo characterExclusiveMaterialExchangeInfo = m_dcBase._0024jve(_1);
		if (characterExclusiveMaterialExchangeInfo == null)
		{
			characterExclusiveMaterialExchangeInfo = new CharacterExclusiveMaterialExchangeInfo();
			characterExclusiveMaterialExchangeInfo.CharId = _1;
		}
		characterExclusiveMaterialExchangeInfo.StarCrystalHpExchangeCount += _1;
		m_dcBase._0024Jve(characterExclusiveMaterialExchangeInfo);
	}

	private void _0024LOB(IStaticActor _1)
	{
	}

	private void _0024mOB(GameEventDefault _1)
	{
		if (_1 == null)
		{
			return;
		}
		int p = _1.m_p1;
		int p2 = _1.m_p2;
		int p3 = _1.m_p3;
		if (!_0024qIb.TryGetValue(p, out var value))
		{
			return;
		}
		foreach (IStaticActor item in value)
		{
			if (item._0024MIC() != p3)
			{
				item._0024fld(p2, GameFunctionType.GameFunctionType_StarShift);
			}
		}
	}

	private void _0024MOB(ObjectGameEvent _1)
	{
		BattleType battleType = _1._0024Bhb<BattleType>(0);
		BattleStatisticsInfo battleStatisticsInfo = _1._0024Bhb<BattleStatisticsInfo>(1);
		if (!battleType._0024geb())
		{
			return;
		}
		PlayerBattleStatistics playerBattleStatistics = battleStatisticsInfo._0024Ueb(m_compBasicBase._0024ojD());
		if (playerBattleStatistics == null)
		{
			return;
		}
		foreach (CharacterBattleStatistics chacterBattleStatisticsInfo in playerBattleStatistics.ChacterBattleStatisticsInfos)
		{
			IStaticActor staticActor = _0024qmD(chacterBattleStatisticsInfo.CharId);
			if (staticActor != null)
			{
				int num = staticActor._0024oIC();
				if (num != 0)
				{
					int killEnemies = chacterBattleStatisticsInfo.KillEnemies;
					m_dcBase._0024mve(num, killEnemies);
				}
			}
		}
	}

	public bool _0024pMD(int _1, int _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(_1) == null)
		{
			_1 = -33;
			return false;
		}
		ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = staticActor._0024kKd(_1);
		if (iLBStaticActorProcessingAchievement == null)
		{
			_1 = 4405;
			return false;
		}
		if (!iLBStaticActorProcessingAchievement._0024EKd())
		{
			_1 = 4403;
			return false;
		}
		if (iLBStaticActorProcessingAchievement._0024fKd())
		{
			_1 = 4404;
			return false;
		}
		if (m_compBagBase._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		return true;
	}

	public bool _0024PMD(int _1, int _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(_1);
		if (configDataCharacterAchievementInfo == null)
		{
			_1 = -33;
			return false;
		}
		ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = staticActor._0024kKd(_1);
		if (iLBStaticActorProcessingAchievement == null)
		{
			_1 = 4405;
			return false;
		}
		if (iLBStaticActorProcessingAchievement._0024EKd())
		{
			_1 = 4416;
			return false;
		}
		if (iLBStaticActorProcessingAchievement._0024fKd())
		{
			_1 = 4404;
			return false;
		}
		if (configDataCharacterAchievementInfo.SkipTicketNum <= 0)
		{
			_1 = 4417;
			return false;
		}
		if (m_compBagBase._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_StarArchTicketId);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataConfigableConstInt);
		if (configDataItemInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (!m_compBagBase._0024WhD(configDataItemInfo.ItemType, configDataItemInfo.ID, configDataCharacterAchievementInfo.SkipTicketNum))
		{
			_1 = 4418;
			return false;
		}
		return true;
	}

	protected void _0024nOB(int _1, int _1)
	{
		IStaticActor staticActor = _0024qmD(_1);
		staticActor._0024lKd(_1);
		staticActor._0024IKd(_1);
		ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(_1);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_StarArchTicketId);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataConfigableConstInt);
		string text = $"{_1}_{_1}";
		m_compBagBase._0024MhD(configDataItemInfo.ItemType, configDataItemInfo.ID, configDataCharacterAchievementInfo.SkipTicketNum, GameFunctionType.GameFunctionType_CharacterStargazing, text);
	}

	public bool _0024NOB(int _1, int _1, out int _1)
	{
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!_0024pMD(_1, _1, out _1))
		{
			return false;
		}
		staticActor._0024IKd(_1);
		return true;
	}

	protected virtual void _0024qMD(int _1, int _1)
	{
	}

	protected virtual void _0024QMD(int _1, int _1)
	{
	}

	public bool _0024rMD(int _1, DivineWeaponEnhanceGroupType _1, int _1, out int _1)
	{
		if (!_0024RoB(_1, out var _2, out _1))
		{
			return false;
		}
		if (!_2._0024sld(_1, _1, out _1))
		{
			return false;
		}
		ConfigDataDivineWeaponEnhanceUnitLevelInfo configDataDivineWeaponEnhanceUnitLevelInfo = _2._0024Uld(_1, _1);
		if (!_0024qOB(_1, configDataDivineWeaponEnhanceUnitLevelInfo.NeedItems, out _1))
		{
			return false;
		}
		return true;
	}

	public bool _0024RMD(int _1, DivineWeaponEnhanceGroupType _1, int _1, out int _1)
	{
		if (!_0024rMD(_1, _1, _1, out _1))
		{
			return false;
		}
		IStaticActor staticActor = _0024qmD(_1);
		ConfigDataDivineWeaponEnhanceUnitLevelInfo configDataDivineWeaponEnhanceUnitLevelInfo = staticActor._0024Uld(_1, _1);
		string text = $"{_1}_{configDataDivineWeaponEnhanceUnitLevelInfo.ID}";
		_0024QOB(_1, configDataDivineWeaponEnhanceUnitLevelInfo.NeedItems, text);
		staticActor._0024Sld(_1, _1, out _1);
		return true;
	}

	public bool _0024sMD(int _1, int _1, out int _1)
	{
		if (!_0024RoB(_1, out var _2, out _1))
		{
			return false;
		}
		if (!_2._0024vld(_1, out _1))
		{
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024aae())
		{
			_1 = 8946;
			return false;
		}
		ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(_1);
		switch (configDataCharacterAchievementInfo.CompleteType)
		{
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DivineWeaponDialogComplete:
			_2._0024lKd(_1);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DivineWeaponBattlerComplete:
		{
			ConfigDataDivineWeaponBattleInfo configDataDivineWeaponBattleInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponBattleInfo(configDataCharacterAchievementInfo.P1);
			if (!m_compBasicBase._0024ZiD(configDataDivineWeaponBattleInfo.EnergySuccess))
			{
				_1 = 2005;
				return false;
			}
			m_compBattleBase._0024JJd(BattleType.BattleType_DivineWeapon, _1, _1, configDataCharacterAchievementInfo.P1);
			m_operatorLog.OutputFightOperateLog(configDataCharacterAchievementInfo.P1, BattleType.BattleType_DivineWeapon, BattleControlType.BattleControlType_Mone, BattleResult.Start);
			break;
		}
		default:
			_1 = int.MinValue;
			return false;
		}
		return true;
	}

	public void _0024SMD(int _1, int _1, List<int> _1, bool _1)
	{
		ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(_1);
		if (configDataCharacterAchievementInfo == null)
		{
			return;
		}
		ConfigDataDivineWeaponBattleInfo configDataDivineWeaponBattleInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponBattleInfo(configDataCharacterAchievementInfo.P1);
		if (configDataDivineWeaponBattleInfo == null)
		{
			return;
		}
		if (_1)
		{
			m_compBasicBase._0024BjD(-configDataDivineWeaponBattleInfo.EnergySuccess, GameFunctionType.GameFunctionType_DivineWeapon, _1: true, configDataDivineWeaponBattleInfo.ID.ToString());
			m_compBasicBase._0024bjD(configDataDivineWeaponBattleInfo.PlayerExpReward, GameFunctionType.GameFunctionType_DivineWeapon, configDataDivineWeaponBattleInfo.ID.ToString());
			if (_1 != null && _1.Count > 0)
			{
				foreach (int item in _1)
				{
					_0024smD(item, configDataDivineWeaponBattleInfo.CharExpReward, GameFunctionType.GameFunctionType_DivineWeapon);
				}
			}
			m_compPipeBase._0024QsD(new EnumableGameEvent(GameEventIdDefine.DivineWeaponAchievementBattleFinished, _1, configDataCharacterAchievementInfo.P1));
		}
		m_compBattleBase._0024pJd();
	}

	public void _0024tMD(int _1, int _1)
	{
		if (_1 == 0)
		{
			foreach (IStaticActor item in _0024QmD())
			{
				_0024tMD(_1, item._0024MIC());
			}
			return;
		}
		_0024qmD(_1)?._0024ALd(_1);
	}

	public bool _0024TMD(int _1, DivineWeaponEnhanceGroupType _1, int _1, int _1, out int _1)
	{
		if (!_0024RoB(_1, out var _2, out _1))
		{
			return false;
		}
		if (!_2._0024sld(_1, _1, out _1, _1: false))
		{
			return false;
		}
		List<ItemInfo> list = _0024UMD(_1, _1, _1, _1);
		if (!_0024qOB(_1, list, out _1))
		{
			return false;
		}
		return true;
	}

	public void _0024uMD(int _1, DivineWeaponEnhanceGroupType _1, int _1, int _1)
	{
		IStaticActor staticActor = _0024qmD(_1);
		List<ItemInfo> list = _0024UMD(_1, _1, _1, _1);
		_0024QOB(_1, list);
		foreach (ConfigDataDivineWeaponEnhanceUnitLevelInfo item in _0024oOB(staticActor._0024yld(), _1, _1, _1).ToList())
		{
			staticActor._0024tld(item.UnitId, item.Level);
		}
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.DivineWeaponEnhanceUpgrade, _1, (int)_1, _1, _1);
		m_compEventPipeBase._0024QsD(gameEventDefault);
	}

	public List<ItemInfo> _0024UMD(int _1, DivineWeaponEnhanceGroupType _1, int _1, int _1)
	{
		if (!_0024RoB(_1, out var _2, out var _))
		{
			return EnumerableEmptyRefs.EmptyItemInfos;
		}
		List<ItemInfo> list = new List<ItemInfo>();
		CharacterDivineWeaponInfo characterDivineWeaponInfo = _2._0024yld();
		foreach (ConfigDataDivineWeaponEnhanceUnitLevelInfo item in _0024oOB(characterDivineWeaponInfo, _1, _1, _1))
		{
			list.AddRange(item.NeedItems);
		}
		return BagItemHelper._0024pLB(list);
	}

	protected IEnumerable<ConfigDataDivineWeaponEnhanceUnitLevelInfo> _0024oOB(CharacterDivineWeaponInfo _1, DivineWeaponEnhanceGroupType _1, int _1, int _1)
	{
		if (!_1.HaveDivineWeapon())
		{
			yield break;
		}
		if (_1 != DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill)
		{
			foreach (ConfigDataDivineWeaponEnhanceUnitLevelInfo item in _0024pOB(_1, _1, _1, _1))
			{
				yield return item;
			}
			yield break;
		}
		List<CharacterDivineWeaponEnhanceUnitInfo> value = null;
		if (!_1.GroupTypeUnitInfosDict.TryGetValue(_1, out value) || value.Count == 0)
		{
			yield break;
		}
		CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = value.get_Item(0);
		if (characterDivineWeaponEnhanceUnitInfo.Level > 0)
		{
			yield break;
		}
		foreach (DivineWeaponEnhanceUnitUnlockCond unlockCondition in characterDivineWeaponEnhanceUnitInfo.Config.UnlockConditions)
		{
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(unlockCondition.UnitId);
			foreach (ConfigDataDivineWeaponEnhanceUnitLevelInfo item2 in _0024POB(_1, configDataDivineWeaponEnhanceUnitInfo.GroupType, unlockCondition.UnitId, unlockCondition.Level))
			{
				yield return item2;
			}
		}
		foreach (ConfigDataDivineWeaponEnhanceUnitLevelInfo item3 in _0024POB(_1, _1, characterDivineWeaponEnhanceUnitInfo.UnitId, 1))
		{
			yield return item3;
		}
	}

	private IEnumerable<ConfigDataDivineWeaponEnhanceUnitLevelInfo> _0024OOB(CharacterDivineWeaponInfo _1, DivineWeaponEnhanceGroupType _1, Func<int, CharacterDivineWeaponEnhanceUnitInfo, int, bool> _1)
	{
		if (!_1.HaveDivineWeapon())
		{
			yield break;
		}
		List<CharacterDivineWeaponEnhanceUnitInfo> value = null;
		if (!_1.GroupTypeUnitInfosDict.TryGetValue(_1, out value))
		{
			yield break;
		}
		for (int i = 0; i < value.Count; i++)
		{
			CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = value.get_Item(i);
			int num = characterDivineWeaponEnhanceUnitInfo.Level;
			while (true)
			{
				int num2 = num + 1;
				num = num2;
				if (_1 != null && _1(i, characterDivineWeaponEnhanceUnitInfo, num))
				{
					yield break;
				}
				ConfigDataDivineWeaponEnhanceUnitLevelInfo levelConf = characterDivineWeaponEnhanceUnitInfo.GetLevelConf(num);
				if (levelConf == null)
				{
					break;
				}
				yield return levelConf;
			}
		}
	}

	private IEnumerable<ConfigDataDivineWeaponEnhanceUnitLevelInfo> _0024pOB(CharacterDivineWeaponInfo _1, DivineWeaponEnhanceGroupType _1, int _1, int _1)
	{
		return _0024OOB(_1, _1, (int num, CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo, int num2) =>
		{
			if (num > _1)
			{
				return true;
			}
			return (num == _1 && num2 > _1) ? true : false;
		});
	}

	private IEnumerable<ConfigDataDivineWeaponEnhanceUnitLevelInfo> _0024POB(CharacterDivineWeaponInfo _1, DivineWeaponEnhanceGroupType _1, int _1, int _1)
	{
		return _0024OOB(_1, _1, (int num2, CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo, int num) => (characterDivineWeaponEnhanceUnitInfo.UnitId == _1 && num > _1) ? true : false);
	}

	private bool _0024qOB(int _1, List<ItemInfo> _1, out int _1)
	{
		int num = m_compBagBase._0024fiD();
		foreach (ItemInfo item in _1)
		{
			if (item.ItemId != num)
			{
				if (!m_compBagBase._0024thD(item))
				{
					_1 = 10305;
					return false;
				}
				continue;
			}
			int num2 = m_compBagBase._0024EiD(_1);
			int num3 = m_compBagBase._0024jhD<BagItem>(item.ItemType, item.ItemId)?.m_count ?? 0;
			if (num2 + num3 < item.Count)
			{
				_1 = 10305;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	private void _0024QOB(int _1, List<ItemInfo> _1, string _1 = null)
	{
		GameFunctionType gameFunctionType = GameFunctionType.GameFunctionType_DivineWeapon;
		int num = m_compBagBase._0024fiD();
		foreach (ItemInfo item in _1)
		{
			if (item.ItemId != num)
			{
				m_compBagBase._0024OhD(item, gameFunctionType, _1);
				continue;
			}
			int num2 = m_compBagBase._0024EiD(_1);
			if (item.Count > num2)
			{
				m_compBagBase._0024FiD(_1, num2, gameFunctionType, _1);
				m_compBagBase._0024MhD(item.ItemType, item.ItemId, item.Count - num2, gameFunctionType, _1);
				_0024iOB(_1, item.Count - num2);
			}
			else
			{
				m_compBagBase._0024FiD(_1, item.Count, gameFunctionType, _1);
			}
		}
	}

	private void _0024rOB(int _1, int _1, int _1)
	{
		_0024ROB(_1, _1, _1);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.DivineWeaponSkillLevelChange, _1, _1, _1);
		m_compEventPipeBase._0024QsD(gameEventDefault);
	}

	public void _0024ROB(int _1, int _1, int _1)
	{
		if (_0024QIb != null)
		{
			_0024QIb(_1, _1, _1);
		}
	}

	public void _0024ENd(IGameEventPipeListener _1)
	{
		_0024fQB()._0024YpD()._0024ZwD(_1);
	}

	public void _0024fNd(IGameEventPipeListener _1)
	{
		_0024fQB()._0024YpD()._0024aWD(_1);
	}

	public void _0024FNd(GameEvent _1)
	{
		_0024fQB()._0024YpD()._0024AWD(_1);
	}

	public int _0024gNd()
	{
		return _0024fQB()._0024YpD()._0024uiD();
	}

	public long _0024GNd(int _1, CharStatisticalDataType _1)
	{
		return m_compDataStatisticsBase._0024pPD(_1, _1);
	}

	public long _0024hNd(int _1, CharStatisticalDataType _1, int _1)
	{
		return m_compDataStatisticsBase._0024PPD(_1, _1, _1);
	}

	public long _0024HNd(StatisticalDataType _1)
	{
		return m_compDataStatisticsBase._0024mPD(_1);
	}

	public long _0024iNd(StatisticalDataType _1, int _1)
	{
		return m_compDataStatisticsBase._0024MPD(_1, _1);
	}

	public void _0024INd(StatisticalDataType _1, long _1)
	{
		m_compDataStatisticsBase._0024nPD(_1, _1);
	}

	public void _0024jNd(StatisticalDataType _1, int _1, long _1)
	{
		m_compDataStatisticsBase._0024NPD(_1, _1, _1);
	}

	public void _0024JNd(int _1, CharStatisticalDataType _1, long _1)
	{
		m_compDataStatisticsBase._0024qPD(_1, _1, _1);
	}

	public void _0024kNd(int _1, CharStatisticalDataType _1, int _1, long _1)
	{
		m_compDataStatisticsBase._0024QPD(_1, _1, _1, _1);
	}

	public void _0024KNd(int _1)
	{
		m_compDataStatisticsBase._0024rPD(_1);
	}

	public void _0024lNd(Action<int> _1)
	{
		m_compBasicBase.EventOnPlayerLevelUp += _1;
	}

	public IOperateLog _0024LNd()
	{
		return _0024fQB()._0024zpD().GetOperateLog();
	}

	public string _0024mNd()
	{
		return m_compBasicBase._0024ojD();
	}

	public bool _0024MNd(int _1, int _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo != null)
		{
			return m_compBagBase._0024WhD(configDataItemInfo.ItemType, _1, _1);
		}
		return false;
	}

	private void _0024vMD(string _1, params object[] _1)
	{
		_0024gQB(_1, _1);
	}

	void IGamePlayerActorEnv._0024nNd(string _1, params object[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $vMD
		this._0024vMD(_1, _1);
	}

	private void _0024VMD(string _1, params object[] _1)
	{
		_0024hQB(_1, _1);
	}

	void IGamePlayerActorEnv._0024NNd(string _1, params object[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $VMD
		this._0024VMD(_1, _1);
	}

	private void _0024wMD(string _1, params object[] _1)
	{
		_0024HQB(_1, _1);
	}

	void IGamePlayerActorEnv._0024oNd(string _1, params object[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wMD
		this._0024wMD(_1, _1);
	}

	public bool _0024WMD(int _1, CharacterEquipType _1, out int _1)
	{
		if (!_0024RoB(_1, out var _2, out _1))
		{
			return false;
		}
		if (!_2._0024BLd(_1, out _1))
		{
			return false;
		}
		ConfigDataCharacterEquipEnhanceInfo configDataCharacterEquipEnhanceInfo = _2._0024FLd(_1);
		if (!m_compBagBase._0024ShD(configDataCharacterEquipEnhanceInfo.NeedItems))
		{
			_1 = 3501;
			return false;
		}
		if (!m_compBasicBase._0024PjD(CurrencyType.CurrencyType_Gold, configDataCharacterEquipEnhanceInfo.MoneyCost))
		{
			_1 = 2007;
			return false;
		}
		return true;
	}

	public bool _0024xMD(int _1, CharacterEquipType _1, out int _1)
	{
		if (!_0024WMD(_1, _1, out _1))
		{
			return false;
		}
		return _0024sOB(_1, _1, out _1);
	}

	public bool _0024XMD(int _1, long _1, bool _1, out int _1)
	{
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
		if (!_0024RoB(_1, out var _2, out _1))
		{
			return false;
		}
		if (!_2._0024CLd(instanceBagItem, out _1))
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

	public bool _0024yMD(int _1, long _1, bool _1, out int _1)
	{
		if (!_0024XMD(_1, _1, _1, out _1))
		{
			return false;
		}
		InstanceBagItem instanceBagItem = m_compBagBase._0024JhD<InstanceBagItem>(_1);
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(instanceBagItem.m_itemId);
		string text = $"{_1}_{(int)configDataEnchantmentScrollInfo.Equip}";
		m_compBasicBase._0024eID(CurrencyType.CurrencyType_Gold, -configDataEnchantmentScrollInfo.MoneyCost, GameFunctionType.GameFunctionType_EquipEnhantment, text);
		int num = m_compBagBase._0024aHD(_1);
		if (num > 0)
		{
			if (!_0024YMD(num, configDataEnchantmentScrollInfo.Equip, out _1))
			{
				return false;
			}
			_0024zMD(num, configDataEnchantmentScrollInfo.Equip);
		}
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor._0024ELd(configDataEnchantmentScrollInfo.Equip) != null)
		{
			if (!_0024YMD(_1, configDataEnchantmentScrollInfo.Equip, out _1))
			{
				return false;
			}
			_0024zMD(_1, configDataEnchantmentScrollInfo.Equip);
		}
		staticActor._0024dLd(instanceBagItem);
		m_compBagBase._0024UhD(_1, _1);
		m_operatorLog.OutputWebActivityDevelop(WebActivityEventId.WebActivityEventId_EquipEnhantment);
		return true;
	}

	public bool _0024YMD(int _1, CharacterEquipType _1, out int _1)
	{
		IStaticActor staticActor = _0024qmD(_1);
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

	public void _0024zMD(int _1, CharacterEquipType _1)
	{
		IStaticActor staticActor = _0024qmD(_1);
		long scrollInstanceId = staticActor._0024DLd(_1).ScrollInstanceId;
		staticActor._0024ILd(_1);
		m_compBagBase._0024vhD(scrollInstanceId);
	}

	public bool _0024ZMD(int _1, CharacterEquipType _1, int _1, out int _1)
	{
		if (!_0024RoB(_1, out var _2, out _1))
		{
			return false;
		}
		if (_1 <= 0)
		{
			_1 = -41;
			return false;
		}
		if (_2._0024DLd(_1).Section >= _1)
		{
			_1 = -41;
			return false;
		}
		if (_2._0024hLd(_1) < _1)
		{
			_1 = 3500;
			return false;
		}
		if (_2._0024HLd(_1, _2._0024bFC()) < _1)
		{
			_1 = 3212;
			return false;
		}
		if ((from anon in _0024AnD(_1, _1, _1).Select((KeyValuePair<int, int> keyValuePair2) =>
			{
				IConfigDataLoader instance = ConfigDataLoader.Instance;
				KeyValuePair<int, int> keyValuePair = keyValuePair2;
				return new
				{
					_1 = keyValuePair2,
					_1 = instance.GetConfigDataItemInfo(keyValuePair.Key)
				};
			})
			where !m_compBagBase._0024WhD(anon.itemConf.ItemType, anon.pair.Key, anon.pair.Value)
			select anon.pair).Any())
		{
			_1 = 3002;
			return false;
		}
		int _3 = 0;
		if (!_0024bnD(_1, _1, _1, out _3))
		{
			_1 = 2007;
			return false;
		}
		if (!m_compBasicBase._0024PjD(CurrencyType.CurrencyType_Gold, _3))
		{
			_1 = 2007;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024anD(int _1, CharacterEquipType _1, int _1)
	{
		for (int i = _0024qmD(_1)._0024DLd(_1).Section; i < _1; i++)
		{
			_0024sOB(_1, _1, out var _);
		}
	}

	public Dictionary<int, int> _0024AnD(int _1, CharacterEquipType _1, int _1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (!_0024RoB(_1, out var _2, out var _))
		{
			return dictionary;
		}
		CharacterEquipInfo characterEquipInfo = _2._0024DLd(_1);
		if (_2._0024GLd(_1))
		{
			return dictionary;
		}
		int section = characterEquipInfo.Section;
		if (section >= _1)
		{
			return dictionary;
		}
		List<ItemInfo> list = new List<ItemInfo>();
		for (int i = section; i < _1; i++)
		{
			ConfigDataCharacterEquipEnhanceInfo configDataCharacterEquipEnhanceInfo = _2._0024gLd(i, _1);
			list.AddRange(configDataCharacterEquipEnhanceInfo.NeedItems.Select((ItemInfo itemInfo) => itemInfo.Copy()));
		}
		foreach (ItemInfo item in BagItemHelper._0024pLB(list))
		{
			int itemId = item.ItemId;
			dictionary.Add(itemId, item.Count);
		}
		return dictionary;
	}

	public bool _0024bnD(int _1, CharacterEquipType _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024RoB(_1, out var _2, out var _))
		{
			return false;
		}
		CharacterEquipInfo characterEquipInfo = _2._0024DLd(_1);
		if (_2._0024GLd(_1))
		{
			return false;
		}
		int section = characterEquipInfo.Section;
		if (section >= _1)
		{
			return false;
		}
		for (int i = section; i < _1; i++)
		{
			ConfigDataCharacterEquipEnhanceInfo configDataCharacterEquipEnhanceInfo = _2._0024gLd(i, _1);
			_1 += configDataCharacterEquipEnhanceInfo.MoneyCost;
		}
		return true;
	}

	private bool _0024sOB(int _1, CharacterEquipType _1, out int _1)
	{
		IStaticActor staticActor = _0024qmD(_1);
		ConfigDataCharacterEquipEnhanceInfo configDataCharacterEquipEnhanceInfo = staticActor._0024FLd(_1);
		string text = $"{_1}_{(int)_1}";
		m_compBagBase._0024PhD(configDataCharacterEquipEnhanceInfo.NeedItems, GameFunctionType.GameFunctionType_EquipEnhance, text);
		m_compBasicBase._0024eID(CurrencyType.CurrencyType_Gold, -configDataCharacterEquipEnhanceInfo.MoneyCost, GameFunctionType.GameFunctionType_EquipEnhance, text);
		int section = staticActor._0024DLd(_1).Section;
		if (!staticActor._0024cLd(_1, out _1))
		{
			return false;
		}
		int section2 = staticActor._0024DLd(_1).Section;
		m_operatorLog.OutputCharEquipLog(_1, staticActor._0024bFC(), staticActor._0024BFC(), _1, section, section2);
		m_operatorLog.OutputWebActivityDevelop(WebActivityEventId.WebActivityEventId_EquipEnhance);
		return true;
	}

	public bool _0024BnD(int _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			return false;
		}
		int num = m_compBasicBase._0024uiD() + 1;
		if (num > ConfigDataPlayerLevelInfo.GetPlayerLevelMax())
		{
			num = ConfigDataPlayerLevelInfo.GetPlayerLevelMax();
		}
		_1 = num / 10 + 1;
		if (_1 > ConfigDataCharacterFastUpgradeInfo.GetMaxLevelGroup())
		{
			_1 = ConfigDataCharacterFastUpgradeInfo.GetMaxLevelGroup();
		}
		int num2 = staticActor._0024bFC();
		_1 = num2 / 10;
		if (_1 == 0)
		{
			_1 = 1;
		}
		return true;
	}

	public List<CharacterFastUpgradeInfo> _0024cnD(int _1)
	{
		List<CharacterFastUpgradeInfo> list = new List<CharacterFastUpgradeInfo>();
		if (!_0024BnD(_1, out var _2, out var _3))
		{
			return list;
		}
		IStaticActor staticActor = _0024qmD(_1);
		bool flag = false;
		for (int num = _2; num > 0; num--)
		{
			int maxCharTargetLevel = ConfigDataCharacterFastUpgradeInfo.GetMaxCharTargetLevel(_0024gNd(), num);
			CharacterFastUpgradeInfo characterFastUpgradeInfo = CharacterFastUpgradeInfo._0024hgb(_1, staticActor._0024bFC(), maxCharTargetLevel, num);
			_0024SOB(characterFastUpgradeInfo, staticActor);
			_0024tOB(characterFastUpgradeInfo, staticActor);
			if (!characterFastUpgradeInfo._0024Hgb())
			{
				if (flag)
				{
					break;
				}
				flag = true;
			}
			list.Insert(0, characterFastUpgradeInfo);
		}
		for (int i = _2 + 1; i <= _3; i++)
		{
			int maxCharTargetLevel2 = ConfigDataCharacterFastUpgradeInfo.GetMaxCharTargetLevel(_0024gNd(), i);
			CharacterFastUpgradeInfo characterFastUpgradeInfo2 = CharacterFastUpgradeInfo._0024hgb(_1, staticActor._0024bFC(), maxCharTargetLevel2, i);
			_0024SOB(characterFastUpgradeInfo2, staticActor);
			_0024tOB(characterFastUpgradeInfo2, staticActor);
			list.Add(characterFastUpgradeInfo2);
		}
		return list;
	}

	public bool _0024CnD(int _1, int _1, out CharacterFastUpgradeInfo _1)
	{
		_1 = null;
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			return false;
		}
		if (_1 < 1)
		{
			return false;
		}
		if (!_0024BnD(_1, out var _, out var _3) || _1 > _3)
		{
			return false;
		}
		int num = staticActor._0024bFC();
		int maxCharTargetLevel = ConfigDataCharacterFastUpgradeInfo.GetMaxCharTargetLevel(_0024gNd(), _1);
		_1 = CharacterFastUpgradeInfo._0024hgb(_1, num, maxCharTargetLevel, _1);
		_0024SOB(_1, staticActor);
		_0024tOB(_1, staticActor);
		return true;
	}

	private void _0024SOB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		_1.LevelUnitInfo.CurLevel = _1._0024bFC();
		_1.MainInnerUnitInfo.CurLevel = _1._0024VLd(InnerPowerBranch.InnerPowerBranch_Main);
		_1.WeaponUnitInfo.CurLevel = _1._0024QiC();
		_1.WeaponGradeUnitInfo.CurLevel = _1._0024RiC();
		foreach (CharacterEquipInfo item in _1._0024eLd())
		{
			if (_1.EquipSectionUnitInfo.CurSectionLevels.ContainsKey(item.EquipType))
			{
				_1.EquipSectionUnitInfo.CurSectionLevels.set_Item(item.EquipType, item.Section);
			}
		}
		foreach (int item2 in _1.StargazingUnitInfo.CurBigStarInfos.Keys.ToList())
		{
			_1.StargazingUnitInfo.CurBigStarInfos.set_Item(item2, _1._0024Ald(item2));
		}
		foreach (int item3 in _1.StargazingUnitInfo.CurSmallStarInfos.Keys.ToList())
		{
			_1.StargazingUnitInfo.CurSmallStarInfos.set_Item(item3, _1._0024uKd(item3));
		}
		_1.DivineWeaponUnitInfo.CurSkillLearned = _1._0024coC() > 0;
		foreach (int item4 in _1.DivineWeaponUnitInfo.CurEnhanceUnitLevel.Keys.ToList())
		{
			CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = _1._0024Tld(item4);
			_1.DivineWeaponUnitInfo.CurEnhanceUnitLevel.set_Item(item4, characterDivineWeaponEnhanceUnitInfo?.Level ?? 0);
		}
		_1.InnerForceRefineUnitInfo.CurRemainCount = _1._0024Dmd();
	}

	private void _0024tOB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		if (_1 != null && _1 != null)
		{
			_0024uOB(_1, _1);
			_0024wOB(_1, _1);
			_0024XOB(_1, _1);
			_0024YOB(_1, _1);
			_0024ZOB(_1, _1);
			_0024ApB(_1, _1);
			_0024BpB(_1, _1);
			_0024CpB(_1, _1);
		}
	}

	public bool _0024dnD(int _1, int _1, out CharacterFastUpgradeInfo _1, out int _1)
	{
		_1 = 0;
		if (!_0024CnD(_1, _1, out _1))
		{
			_1 = -33;
			return false;
		}
		if (!_1._0024Hgb())
		{
			_1 = 15651;
			return false;
		}
		IStaticActor staticActor = _0024qmD(_1);
		if (_1.InnerForceRefineUnitInfo._0024Qhd())
		{
			InnerForceRefinedInfo innerForceRefinedInfo = staticActor._0024bmd();
			if (innerForceRefinedInfo != null && !innerForceRefinedInfo._0024ejb())
			{
				_1 = 11100;
				return false;
			}
		}
		if (!_0024enD(_1, staticActor, out var _, out var _3) || _3.Count > 0)
		{
			_1 = 3002;
			return false;
		}
		return true;
	}

	public bool _0024DnD(int _1, int _1, CharacterFastUpgradeInfo _1 = null)
	{
		if (_1 == null && !_0024CnD(_1, _1, out _1))
		{
			return false;
		}
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			return false;
		}
		_0024VOB(_1, staticActor);
		_0024xOB(_1, staticActor);
		_0024yOB(_1, staticActor);
		_0024zOB(_1, staticActor);
		_0024apB(_1, staticActor);
		_0024bpB(_1, staticActor);
		_0024cpB(_1, staticActor);
		_0024EpB(_1, staticActor);
		foreach (KeyValuePair<int, int> item in _1._0024igb())
		{
			int key = item.Key;
			int num = item.Value;
			if (num <= 0)
			{
				continue;
			}
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(key);
			if (configDataItemInfo == null)
			{
				continue;
			}
			int _2 = 0;
			int num2 = _0024TOB(key, staticActor, out _2);
			if (num2 > 0)
			{
				ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(num2);
				if (configDataItemInfo2 != null)
				{
					int num3 = (int)m_compBagBase._0024eHD(num2);
					if (num3 > 0)
					{
						int num4 = ((num >= num3) ? num3 : num);
						m_compBagBase._0024MhD(configDataItemInfo2.ItemType, configDataItemInfo2.ID, num4, GameFunctionType.GameFunctionType_CharacterFastUpgrage, _1.ToString() ?? "");
						num -= num4;
					}
				}
			}
			if (num > 0)
			{
				m_compBagBase._0024MhD(configDataItemInfo.ItemType, configDataItemInfo.ID, num, GameFunctionType.GameFunctionType_CharacterFastUpgrage, _1.ToString() ?? "");
				switch (_2)
				{
				case 1:
					_0024HOB(_1, num);
					break;
				case 2:
					_0024iOB(_1, num);
					break;
				case 3:
					_0024IOB(_1, num);
					break;
				}
			}
		}
		if (_1.LevelUnitInfo.NeedNormalMats.Count > 0)
		{
			m_compPipeBase._0024QsD(new GameEventDefault(GameEventIdDefine.CharacterUseAddExpItem, _1, _1.LevelUnitInfo.NeedExps));
		}
		return true;
	}

	public bool _0024enD(CharacterFastUpgradeInfo _1, IStaticActor _1, out Dictionary<int, int> _1, out Dictionary<int, int> _1)
	{
		_1 = new Dictionary<int, int>();
		_1 = new Dictionary<int, int>();
		foreach (KeyValuePair<int, int> item in _1._0024igb())
		{
			int key = item.Key;
			int value = item.Value;
			int num = (int)m_compBagBase._0024eHD(key);
			int num2 = _0024TOB(key, _1, out var _);
			if (num2 > 0)
			{
				int num3 = (int)m_compBagBase._0024eHD(num2);
				num += num3;
			}
			_1.set_Item(key, num);
			int num4 = value - num;
			if (num4 > 0)
			{
				_1.set_Item(key, num4);
			}
		}
		return true;
	}

	private int _0024TOB(int _1, IStaticActor _1, out int _1)
	{
		_1 = 0;
		if (_1 <= 0)
		{
			return 0;
		}
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(_1._0024MIC());
		if (configDataCharacterExclusiveMaterialInfo == null)
		{
			return 0;
		}
		ConfigDataExclusiveMaterialReplaceInfo value = ConfigDataLoader.Instance.GetAllConfigDataExclusiveMaterialReplaceInfo().FirstOrDefault().Value;
		if (value.InnerPowerMaterialId == _1)
		{
			_1 = 1;
			return configDataCharacterExclusiveMaterialInfo.InnerPowerMaterialId.Last();
		}
		if (value.DivineWeaponMaterialId == _1)
		{
			_1 = 2;
			return configDataCharacterExclusiveMaterialInfo.DivineWeaponMaterialId.Last();
		}
		if (value.InnerForceMaterialId == _1)
		{
			_1 = 3;
			return configDataCharacterExclusiveMaterialInfo.InnerForceMaterialId.Last();
		}
		return 0;
	}

	private void _0024uOB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		if (!_1.LevelUnitInfo._0024Qhd())
		{
			return;
		}
		int curLevel = _1.LevelUnitInfo.CurLevel;
		int targetLevel = _1.LevelUnitInfo.TargetLevel;
		int num = 0;
		for (int i = curLevel; i < targetLevel; i++)
		{
			ConfigDataCharacterLevelInfo configDataCharacterLevelInfo = ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(i);
			if (configDataCharacterLevelInfo != null)
			{
				num += configDataCharacterLevelInfo.Exp;
			}
		}
		_1.LevelUnitInfo.NeedExps = num;
		if (num <= 0)
		{
			return;
		}
		List<ExpItemInfo> list = _0024UOB();
		if (list.Count == 0)
		{
			ExpItemInfo expItemInfo = _0024vOB();
			if (expItemInfo != null)
			{
				int value = (num + expItemInfo.ExpPerItem - 1) / expItemInfo.ExpPerItem;
				_1.LevelUnitInfo.NeedNormalMats.set_Item(expItemInfo.ItemId, value);
			}
			return;
		}
		List<ExpItemInfo> source = (from expItemInfo3 in list
			orderby expItemInfo3.Rarity descending, expItemInfo3.ExpPerItem descending
			select expItemInfo3).ToList();
		int num2 = num;
		Rarity[] array = new Rarity[4]
		{
			Rarity.Rarity_N,
			Rarity.Rarity_R,
			Rarity.Rarity_SR,
			Rarity.Rarity_SSR
		};
		foreach (Rarity rarity in array)
		{
			if (num2 <= 0)
			{
				break;
			}
			foreach (ExpItemInfo item in source.Where((ExpItemInfo expItemInfo3) => expItemInfo3.Rarity == rarity).ToList())
			{
				if (num2 <= 0)
				{
					break;
				}
				int expPerItem = item.ExpPerItem;
				int count = item.Count;
				int num4 = (num2 + expPerItem - 1) / expPerItem;
				if (num4 > count)
				{
					num4 = count;
				}
				int num5 = num4 * expPerItem;
				int value2 = 0;
				_1.LevelUnitInfo.NeedNormalMats.TryGetValue(item.ItemId, out value2);
				_1.LevelUnitInfo.NeedNormalMats.set_Item(item.ItemId, value2 + num4);
				num2 -= num5;
			}
		}
		if (num2 > 0)
		{
			ExpItemInfo expItemInfo2 = _0024vOB();
			if (expItemInfo2 != null)
			{
				int num6 = (num2 + expItemInfo2.ExpPerItem - 1) / expItemInfo2.ExpPerItem;
				int value3 = 0;
				_1.LevelUnitInfo.NeedNormalMats.TryGetValue(expItemInfo2.ItemId, out value3);
				_1.LevelUnitInfo.NeedNormalMats.set_Item(expItemInfo2.ItemId, value3 + num6);
			}
		}
	}

	private List<ExpItemInfo> _0024UOB()
	{
		List<ExpItemInfo> list = new List<ExpItemInfo>();
		foreach (BagItem item in m_compBagBase._0024LhD<BagItem>(ItemFunType.ItemFunType_AddCharacterExp))
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.m_itemId);
			if (configDataItemInfo != null && configDataItemInfo.FunParams.Count != 0)
			{
				int num = configDataItemInfo.FunParams.get_Item(0);
				if (num > 0)
				{
					list.Add(new ExpItemInfo
					{
						ItemId = item.m_itemId,
						ExpPerItem = num,
						Count = item.m_count,
						Rarity = configDataItemInfo.Rarity
					});
				}
			}
		}
		return list;
	}

	private ExpItemInfo _0024vOB()
	{
		foreach (KeyValuePair<int, ConfigDataItemInfo> item in ConfigDataLoader.Instance.GetAllConfigDataItemInfo())
		{
			ConfigDataItemInfo value = item.Value;
			if (value.FunType == ItemFunType.ItemFunType_AddCharacterExp && value.Rarity == Rarity.Rarity_SSR && value.FunParams.Count > 0)
			{
				return new ExpItemInfo
				{
					ItemId = value.ID,
					ExpPerItem = value.FunParams.get_Item(0),
					Count = 0,
					Rarity = value.Rarity
				};
			}
		}
		return null;
	}

	private void _0024VOB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		if (_1.LevelUnitInfo._0024Qhd())
		{
			int targetLevel = _1.LevelUnitInfo.TargetLevel;
			_1._0024fld(targetLevel, GameFunctionType.GameFunctionType_CharacterFastUpgrage);
		}
	}

	private void _0024wOB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		if (!_1.MainInnerUnitInfo._0024Qhd())
		{
			return;
		}
		int targetLevel = _1.MainInnerUnitInfo.TargetLevel;
		InnerPowerBranch innerPowerBranch = InnerPowerBranch.InnerPowerBranch_Main;
		int num = _0024WOB(_1, innerPowerBranch, targetLevel);
		if (num <= 0)
		{
			return;
		}
		foreach (int item in _1._0024amd(innerPowerBranch, num))
		{
			foreach (ItemInfo item2 in _1._0024XLd(innerPowerBranch, item))
			{
				int value = 0;
				_1.MainInnerUnitInfo.NeedNormalMats.TryGetValue(item2.ItemId, out value);
				_1.MainInnerUnitInfo.NeedNormalMats.set_Item(item2.ItemId, value + item2.Count);
			}
		}
	}

	private int _0024WOB(IStaticActor _1, InnerPowerBranch _1, int _1)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_1._0024MIC());
		if (configDataInnerPowerInfo == null || !configDataInnerPowerInfo.Branch2Units.ContainsKey(_1))
		{
			return 0;
		}
		List<ConfigDataInnerPowerUnitInfo> list = configDataInnerPowerInfo.Branch2Units.get_Item(_1);
		int num = _1 - 1;
		if (num < 0 || num >= list.Count)
		{
			return 0;
		}
		return list.get_Item(num).ID;
	}

	private void _0024xOB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		if (_1.MainInnerUnitInfo._0024Qhd())
		{
			int targetLevel = _1.MainInnerUnitInfo.TargetLevel;
			InnerPowerBranch innerPowerBranch = InnerPowerBranch.InnerPowerBranch_Main;
			int charId = _1.CharId;
			int num = _0024WOB(_1, innerPowerBranch, targetLevel);
			if (num > 0)
			{
				_0024wmD(charId, innerPowerBranch, num, _1: true);
			}
		}
	}

	private void _0024XOB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		if (!_1.InnerForceRefineUnitInfo._0024Qhd())
		{
			return;
		}
		int curRemainCount = _1.InnerForceRefineUnitInfo.CurRemainCount;
		int targetLevel = _1.InnerForceRefineUnitInfo.TargetLevel;
		int num = curRemainCount - targetLevel;
		if (num <= 0)
		{
			return;
		}
		foreach (ItemInfo item in _1._0024Emd(num))
		{
			int value = 0;
			_1.InnerForceRefineUnitInfo.NeedNormalMats.TryGetValue(item.ItemId, out value);
			_1.InnerForceRefineUnitInfo.NeedNormalMats.set_Item(item.ItemId, value + item.Count);
		}
	}

	private void _0024yOB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		if (_1.InnerForceRefineUnitInfo._0024Qhd())
		{
			int curRemainCount = _1.InnerForceRefineUnitInfo.CurRemainCount;
			int targetLevel = _1.InnerForceRefineUnitInfo.TargetLevel;
			int num = curRemainCount - targetLevel;
			if (num > 0)
			{
				_1._0024fmd(num);
			}
		}
	}

	private void _0024YOB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		if (!_1.WeaponUnitInfo._0024Qhd())
		{
			return;
		}
		int curLevel = _1.WeaponUnitInfo.CurLevel;
		int targetLevel = _1.WeaponUnitInfo.TargetLevel;
		for (int i = curLevel; i < targetLevel; i++)
		{
			foreach (ItemInfo item in _1._0024IMd(i))
			{
				int value = 0;
				_1.WeaponUnitInfo.NeedNormalMats.TryGetValue(item.ItemId, out value);
				_1.WeaponUnitInfo.NeedNormalMats.set_Item(item.ItemId, value + item.Count);
			}
		}
	}

	private void _0024zOB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		if (_1.WeaponUnitInfo._0024Qhd())
		{
			int targetLevel = _1.WeaponUnitInfo.TargetLevel;
			int _2 = 0;
			_1._0024bMd(targetLevel, ref _2, out var _);
		}
	}

	private void _0024ZOB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		if (!_1.WeaponGradeUnitInfo._0024Qhd())
		{
			return;
		}
		int curLevel = _1.WeaponGradeUnitInfo.CurLevel;
		int targetLevel = _1.WeaponGradeUnitInfo.TargetLevel;
		for (int i = curLevel; i < targetLevel; i++)
		{
			ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = _1._0024SiC(i);
			if (configDataWeaponGradeInfo == null)
			{
				continue;
			}
			foreach (ItemInfo needItem in configDataWeaponGradeInfo.NeedItems)
			{
				int value = 0;
				_1.WeaponGradeUnitInfo.NeedNormalMats.TryGetValue(needItem.ItemId, out value);
				_1.WeaponGradeUnitInfo.NeedNormalMats.set_Item(needItem.ItemId, value + needItem.Count);
			}
		}
	}

	private void _0024apB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		if (!_1.WeaponGradeUnitInfo._0024Qhd())
		{
			return;
		}
		int targetLevel = _1.WeaponGradeUnitInfo.TargetLevel;
		int num = 0;
		while (_1._0024RiC() < targetLevel)
		{
			_1._0024dMd();
			num++;
			if (num >= 100)
			{
				_0024HQB("WeaponGradeUp death loop, force break");
				break;
			}
		}
	}

	private void _0024ApB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		if (!_1.EquipSectionUnitInfo._0024Qhd())
		{
			return;
		}
		int targetLevel = _1.EquipSectionUnitInfo.TargetLevel;
		foreach (KeyValuePair<CharacterEquipType, int> curSectionLevel in _1.EquipSectionUnitInfo.CurSectionLevels)
		{
			CharacterEquipType key = curSectionLevel.Key;
			int value = curSectionLevel.Value;
			int num = 0;
			for (int i = value; i < targetLevel; i++)
			{
				ConfigDataCharacterEquipEnhanceInfo configDataCharacterEquipEnhanceInfo = _1._0024gLd(i, key);
				if (configDataCharacterEquipEnhanceInfo == null)
				{
					continue;
				}
				foreach (ItemInfo needItem in configDataCharacterEquipEnhanceInfo.NeedItems)
				{
					int value2 = 0;
					_1.EquipSectionUnitInfo.NeedNormalMats.TryGetValue(needItem.ItemId, out value2);
					_1.EquipSectionUnitInfo.NeedNormalMats.set_Item(needItem.ItemId, value2 + needItem.Count);
				}
				num += configDataCharacterEquipEnhanceInfo.MoneyCost;
			}
			if (num > 0)
			{
				int value3 = 0;
				_1.EquipSectionUnitInfo.NeedNormalMats.TryGetValue(1, out value3);
				_1.EquipSectionUnitInfo.NeedNormalMats.set_Item(1, value3 + num);
			}
		}
	}

	private void _0024bpB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		if (!_1.EquipSectionUnitInfo._0024Qhd())
		{
			return;
		}
		int targetLevel = _1.EquipSectionUnitInfo.TargetLevel;
		foreach (KeyValuePair<CharacterEquipType, int> curSectionLevel in _1.EquipSectionUnitInfo.CurSectionLevels)
		{
			CharacterEquipType key = curSectionLevel.Key;
			for (int i = curSectionLevel.Value; i < targetLevel; i++)
			{
				if (!_1._0024cLd(key, out var _))
				{
					break;
				}
			}
		}
	}

	private void _0024BpB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		if (!_1.StargazingUnitInfo._0024Qhd())
		{
			return;
		}
		Dictionary<int, int> curSmallStarInfos = _1.StargazingUnitInfo.CurSmallStarInfos;
		foreach (KeyValuePair<int, int> item in _1.StargazingUnitInfo._0024Egb())
		{
			int key = item.Key;
			int value = item.Value;
			int value2 = 0;
			curSmallStarInfos.TryGetValue(key, out value2);
			if (value2 < 0)
			{
				value2 = 0;
			}
			for (int i = value2; i < value; i++)
			{
				ConfigDataCharacterStargazingLevelInfo configDataCharacterStargazingLevelInfo = _1._0024TKd(key, i + 1);
				if (configDataCharacterStargazingLevelInfo == null)
				{
					continue;
				}
				foreach (ItemInfo material in configDataCharacterStargazingLevelInfo.Materials)
				{
					int value3 = 0;
					_1.StargazingUnitInfo.NeedNormalMats.TryGetValue(material.ItemId, out value3);
					_1.StargazingUnitInfo.NeedNormalMats.set_Item(material.ItemId, value3 + material.Count);
				}
			}
		}
		Dictionary<int, int> curBigStarInfos = _1.StargazingUnitInfo.CurBigStarInfos;
		foreach (KeyValuePair<int, int> item2 in _1.StargazingUnitInfo._0024Dgb())
		{
			int key2 = item2.Key;
			int value4 = item2.Value;
			int value5 = 0;
			curBigStarInfos.TryGetValue(key2, out value5);
			if (value5 < 0)
			{
				value5 = 0;
			}
			for (int j = value5; j < value4; j++)
			{
				ConfigDataCharacterStargazingLevelInfo configDataCharacterStargazingLevelInfo2 = _1._0024TKd(key2, j + 1);
				if (configDataCharacterStargazingLevelInfo2 == null)
				{
					continue;
				}
				foreach (ItemInfo material2 in configDataCharacterStargazingLevelInfo2.Materials)
				{
					int value6 = 0;
					_1.StargazingUnitInfo.NeedNormalMats.TryGetValue(material2.ItemId, out value6);
					_1.StargazingUnitInfo.NeedNormalMats.set_Item(material2.ItemId, value6 + material2.Count);
				}
			}
		}
	}

	private void _0024cpB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		if (!_1.StargazingUnitInfo._0024Qhd())
		{
			return;
		}
		foreach (KeyValuePair<int, int> item in _1.StargazingUnitInfo._0024Egb())
		{
			int key = item.Key;
			int value = item.Value;
			int i = _1._0024uKd(key);
			if (i < 0)
			{
				i = 0;
			}
			for (; i < value; i++)
			{
				_1._0024sKd(key, _1: true);
			}
		}
		Dictionary<int, int> dictionary = _1.StargazingUnitInfo._0024Dgb();
		_ = _1.StargazingUnitInfo.CurBigStarInfos;
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			int key2 = item2.Key;
			int value2 = item2.Value;
			int j = _1._0024Ald(key2);
			if (j < 0)
			{
				j = 0;
			}
			for (; j < value2; j++)
			{
				_1._0024zKd(key2, _1: true);
			}
		}
		if (_1.TargetLevelConf.CurBigStar < 0)
		{
			return;
		}
		ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(_1._0024MIC());
		if (configDataCharacterStargazingInfo != null && configDataCharacterStargazingInfo.StarStepKey.Count > _1.TargetLevelConf.CurBigStar)
		{
			int num = configDataCharacterStargazingInfo.StarStepKey.get_Item(_1.TargetLevelConf.CurBigStar);
			if (_1._0024gNC() != num)
			{
				_1._0024ZKd(num);
			}
		}
	}

	private void _0024CpB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		if (!_1.DivineWeaponUnitInfo._0024Qhd())
		{
			return;
		}
		ConfigDataCharacterFastUpgradeInfo targetLevelConf = _1.TargetLevelConf;
		Dictionary<int, int> curEnhanceUnitLevel = _1.DivineWeaponUnitInfo.CurEnhanceUnitLevel;
		ConfigDataDivineWeaponInfo divineWeaponInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1.CharId).Weapon.DivineWeaponInfo;
		if (divineWeaponInfo == null)
		{
			return;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (DivineWeaponProcessInfo item in targetLevelConf.DivineWeapon)
		{
			DivineWeaponEnhanceGroupType enhanceType = item.EnhanceType;
			int process = item.Process;
			if (!divineWeaponInfo.EnhanceGroupInfoDic.ContainsKey(enhanceType))
			{
				continue;
			}
			List<ConfigDataDivineWeaponEnhanceUnitInfo> list = divineWeaponInfo.EnhanceGroupInfoDic.get_Item(enhanceType);
			for (int i = 0; i < list.Count && i < process; i++)
			{
				ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = list.get_Item(i);
				int num = 0;
				if (configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.Count > 0)
				{
					num = configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.get_Item(configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.Count - 1).Level;
				}
				if (!dictionary.TryGetValue(configDataDivineWeaponEnhanceUnitInfo.ID, out var value) || num > value)
				{
					dictionary.set_Item(configDataDivineWeaponEnhanceUnitInfo.ID, num);
				}
				_0024dpB(configDataDivineWeaponEnhanceUnitInfo, dictionary);
			}
		}
		if (targetLevelConf.DivineWeaponLevel > 0 && !_1.DivineWeaponUnitInfo.CurSkillLearned && divineWeaponInfo.SkillUnitInfo != null)
		{
			_0024DpB(divineWeaponInfo.SkillUnitInfo, dictionary);
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo2 = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(item2.Key);
			if (configDataDivineWeaponEnhanceUnitInfo2 != null)
			{
				_0024epB(_1, _1, curEnhanceUnitLevel, configDataDivineWeaponEnhanceUnitInfo2, item2.Value, hashSet);
			}
		}
	}

	private void _0024dpB(ConfigDataDivineWeaponEnhanceUnitInfo _1, Dictionary<int, int> _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (DivineWeaponEnhanceUnitUnlockCond unlockCondition in _1.UnlockConditions)
		{
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(unlockCondition.UnitId);
			if (configDataDivineWeaponEnhanceUnitInfo != null)
			{
				if (!_1.TryGetValue(configDataDivineWeaponEnhanceUnitInfo.ID, out var value) || unlockCondition.Level > value)
				{
					_1.set_Item(configDataDivineWeaponEnhanceUnitInfo.ID, unlockCondition.Level);
				}
				_0024dpB(configDataDivineWeaponEnhanceUnitInfo, _1);
			}
		}
	}

	private void _0024DpB(ConfigDataDivineWeaponEnhanceUnitInfo _1, Dictionary<int, int> _1)
	{
		if (_1 == null)
		{
			return;
		}
		foreach (DivineWeaponEnhanceUnitUnlockCond unlockCondition in _1.UnlockConditions)
		{
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(unlockCondition.UnitId);
			if (configDataDivineWeaponEnhanceUnitInfo != null)
			{
				if (!_1.TryGetValue(configDataDivineWeaponEnhanceUnitInfo.ID, out var value) || unlockCondition.Level > value)
				{
					_1.set_Item(configDataDivineWeaponEnhanceUnitInfo.ID, unlockCondition.Level);
				}
				_0024dpB(configDataDivineWeaponEnhanceUnitInfo, _1);
			}
		}
		if (!_1.TryGetValue(_1.ID, out var value2) || 1 > value2)
		{
			_1.set_Item(_1.ID, 1);
		}
	}

	private void _0024epB(IStaticActor _1, CharacterFastUpgradeInfo _1, Dictionary<int, int> _1, ConfigDataDivineWeaponEnhanceUnitInfo _1, int _1, HashSet<int> _1)
	{
		if (_1 == null || _1.Contains(_1.ID))
		{
			return;
		}
		foreach (DivineWeaponEnhanceUnitUnlockCond unlockCondition in _1.UnlockConditions)
		{
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(unlockCondition.UnitId);
			if (configDataDivineWeaponEnhanceUnitInfo != null)
			{
				_0024epB(_1, _1, _1, configDataDivineWeaponEnhanceUnitInfo, unlockCondition.Level, _1);
			}
		}
		int value = 0;
		_1.TryGetValue(_1.ID, out value);
		int num = _1;
		if (num <= 0 && _1.UnitLevelInfos.Count > 0)
		{
			num = _1.UnitLevelInfos.get_Item(_1.UnitLevelInfos.Count - 1).Level;
		}
		int level;
		for (level = value + 1; level <= num; level++)
		{
			ConfigDataDivineWeaponEnhanceUnitLevelInfo configDataDivineWeaponEnhanceUnitLevelInfo = _1.UnitLevelInfos.FirstOrDefault((ConfigDataDivineWeaponEnhanceUnitLevelInfo configDataDivineWeaponEnhanceUnitLevelInfo2) => configDataDivineWeaponEnhanceUnitLevelInfo2.Level == level);
			if (configDataDivineWeaponEnhanceUnitLevelInfo == null)
			{
				continue;
			}
			foreach (ItemInfo needItem in configDataDivineWeaponEnhanceUnitLevelInfo.NeedItems)
			{
				int value2 = 0;
				_1.DivineWeaponUnitInfo.NeedNormalMats.TryGetValue(needItem.ItemId, out value2);
				_1.DivineWeaponUnitInfo.NeedNormalMats.set_Item(needItem.ItemId, value2 + needItem.Count);
			}
		}
		_1.Add(_1.ID);
	}

	private void _0024EpB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		if (!_1.DivineWeaponUnitInfo._0024Qhd())
		{
			return;
		}
		ConfigDataCharacterFastUpgradeInfo targetLevelConf = _1.TargetLevelConf;
		Dictionary<int, int> curEnhanceUnitLevel = _1.DivineWeaponUnitInfo.CurEnhanceUnitLevel;
		ConfigDataDivineWeaponInfo divineWeaponInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(_1.CharId).Weapon.DivineWeaponInfo;
		if (divineWeaponInfo == null)
		{
			return;
		}
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (DivineWeaponProcessInfo item in targetLevelConf.DivineWeapon)
		{
			DivineWeaponEnhanceGroupType enhanceType = item.EnhanceType;
			int process = item.Process;
			if (!divineWeaponInfo.EnhanceGroupInfoDic.ContainsKey(enhanceType))
			{
				continue;
			}
			List<ConfigDataDivineWeaponEnhanceUnitInfo> list = divineWeaponInfo.EnhanceGroupInfoDic.get_Item(enhanceType);
			for (int i = 0; i < list.Count && i < process; i++)
			{
				ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = list.get_Item(i);
				int num = 0;
				if (configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.Count > 0)
				{
					num = configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.get_Item(configDataDivineWeaponEnhanceUnitInfo.UnitLevelInfos.Count - 1).Level;
				}
				if (!dictionary.TryGetValue(configDataDivineWeaponEnhanceUnitInfo.ID, out var value) || num > value)
				{
					dictionary.set_Item(configDataDivineWeaponEnhanceUnitInfo.ID, num);
				}
				_0024dpB(configDataDivineWeaponEnhanceUnitInfo, dictionary);
			}
		}
		if (targetLevelConf.DivineWeaponLevel > 0 && !_1.DivineWeaponUnitInfo.CurSkillLearned && divineWeaponInfo.SkillUnitInfo != null)
		{
			_0024DpB(divineWeaponInfo.SkillUnitInfo, dictionary);
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo2 = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(item2.Key);
			if (configDataDivineWeaponEnhanceUnitInfo2 != null)
			{
				_0024fpB(_1, _1, curEnhanceUnitLevel, configDataDivineWeaponEnhanceUnitInfo2, item2.Value, hashSet);
			}
		}
		if (!_1.DivineWeaponUnitInfo.CurSkillLearned)
		{
			foreach (int achievement in divineWeaponInfo.Achievements)
			{
				_1._0024MKd(achievement);
				_1._0024lKd(achievement);
			}
		}
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.DivineWeaponEnhanceUpgrade, _1.CharId);
		m_compEventPipeBase._0024QsD(gameEventDefault);
	}

	private void _0024fpB(CharacterFastUpgradeInfo _1, IStaticActor _1, Dictionary<int, int> _1, ConfigDataDivineWeaponEnhanceUnitInfo _1, int _1, HashSet<int> _1)
	{
		if (_1 == null || _1.Contains(_1.ID))
		{
			return;
		}
		foreach (DivineWeaponEnhanceUnitUnlockCond unlockCondition in _1.UnlockConditions)
		{
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(unlockCondition.UnitId);
			if (configDataDivineWeaponEnhanceUnitInfo != null)
			{
				_0024fpB(_1, _1, _1, configDataDivineWeaponEnhanceUnitInfo, unlockCondition.Level, _1);
			}
		}
		int value = 0;
		_1.TryGetValue(_1.ID, out value);
		for (int i = value + 1; i <= _1; i++)
		{
			_1._0024tld(_1.ID, i);
		}
		_1.Add(_1.ID);
	}

	public int _0024EnD(int _1)
	{
		if (m_joinCharToGodDemonChar.TryGetValue(_1, out var value))
		{
			return value;
		}
		return 0;
	}

	public bool _0024fnD(int _1, bool _1, ref int _1, int _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null || !staticActor._0024UiC())
		{
			_1 = 15151;
			return false;
		}
		int num = 0;
		if (_1 > 0)
		{
			IStaticActor staticActor2 = _0024qmD(_1);
			if (staticActor2 == null || staticActor2._0024UiC())
			{
				_1 = 15157;
				return false;
			}
			num = staticActor2._0024BFC();
			if (m_joinCharToGodDemonChar.TryGetValue(_1, out var value) && value == _1)
			{
				_1 = 15159;
				return false;
			}
			List<int> list = staticActor._0024ziC(_1);
			if (list.Count == 0)
			{
				_1 = 15152;
				return false;
			}
			_1 = list.get_Item(0);
		}
		if (!staticActor._0024aIC(_1, _1, _1, num, out _1))
		{
			return false;
		}
		return true;
	}

	protected void _0024FpB(int _1, bool _1, int _1, int _1, out int _1)
	{
		IStaticActor staticActor = _0024qmD(_1);
		_1 = 0;
		int num = 0;
		if (_1 > 0)
		{
			num = _0024qmD(_1)._0024BFC();
			if (m_joinCharToGodDemonChar.TryGetValue(_1, out _1) && _1 > 0)
			{
				IStaticActor staticActor2 = _0024qmD(_1);
				if (staticActor2 != null)
				{
					staticActor2._0024bIC(_1);
				}
				else
				{
					_0024HQB("[GodDemon] CharacterGodDemonCharJoinSlot joinCharId:{0} oldOwnerGodDemonL{1} not find", _1, _1);
				}
				m_joinCharToGodDemonChar.Remove(_1);
			}
		}
		int num2 = staticActor._0024AIC(_1, _1, _1, num);
		if (num2 > 0)
		{
			m_joinCharToGodDemonChar.Remove(num2);
		}
		if (_1 > 0)
		{
			m_joinCharToGodDemonChar.set_Item(_1, _1);
		}
		_0024gQB("[GodDemon] GodDemonId:{0} bAttackOrDefend:{1} slotId:{2} joinCharId:{3} joinCharStar:{4} oldGodDemonId:{5} oldJoinCharId:{6}", _1, _1, _1, _1, num, _1, num2);
	}

	protected void _0024gpB()
	{
		m_joinCharToGodDemonChar.Clear();
		new List<IStaticActor>();
		foreach (IStaticActor item in _0024QmD())
		{
			if (!item._0024UiC())
			{
				continue;
			}
			foreach (int item2 in item._0024BIC())
			{
				if (_0024qmD(item2) == null)
				{
					_0024HQB("[GodDemon] godDemon:{0} joinCharId:{1} error, fix it", item._0024MIC(), item2);
					item._0024bIC(item2);
				}
				else
				{
					m_joinCharToGodDemonChar.set_Item(item2, item._0024MIC());
				}
			}
		}
	}

	private void _0024GpB(int _1)
	{
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			return;
		}
		int value = 0;
		if (m_joinCharToGodDemonChar.TryGetValue(_1, out value) && value != 0)
		{
			IStaticActor staticActor2 = _0024qmD(value);
			if (staticActor2 == null || !staticActor2._0024UiC())
			{
				_0024HQB("[GodDemon] OnCharacterStarUp godDemon:{0} is null or isnot goddemon", value);
				return;
			}
			int num = staticActor2._0024cIC(_1, staticActor._0024BFC(), out var _2);
			_0024gQB("[GodDemon] charId:{0} starup trigger godDemonId:{1} update ratio:{2} result:{3}", _1, value, num, _2);
		}
	}

	public bool _0024FnD(int _1, out int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(_1) == null)
		{
			_1 = 3101;
			return false;
		}
		if (!_0024RoB(_1, out var _2, out _1))
		{
			return false;
		}
		if (!_2._0024Bmd(out _1))
		{
			return false;
		}
		ConfigDataInnerForceRefinedTemplateStageInfo configDataInnerForceRefinedTemplateStageInfo = _0024ipB(_1);
		int num = m_compBagBase._0024giD();
		foreach (ItemInfo material in configDataInnerForceRefinedTemplateStageInfo.Materials)
		{
			if (material.ItemId != num)
			{
				if (!m_compBagBase._0024thD(material))
				{
					_1 = 3002;
					return false;
				}
				continue;
			}
			int num2 = m_compBagBase._0024KTd(_1);
			int num3 = m_compBagBase._0024jhD<BagItem>(material.ItemType, material.ItemId)?.m_count ?? 0;
			if (num2 + num3 < material.Count)
			{
				_1 = 3002;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public void _0024gnD(int _1, InnerForceRefinedInfo _1)
	{
		ConfigDataInnerForceRefinedTemplateStageInfo configDataInnerForceRefinedTemplateStageInfo = _0024ipB(_1);
		GameFunctionType gameFunctionType = GameFunctionType.GameFunctionType_InnerPower;
		int num = m_compBagBase._0024giD();
		foreach (ItemInfo material in configDataInnerForceRefinedTemplateStageInfo.Materials)
		{
			if (material.ItemId != num)
			{
				m_compBagBase._0024OhD(material, gameFunctionType);
				continue;
			}
			int num2 = m_compBagBase._0024KTd(_1);
			if (material.Count > num2)
			{
				m_compBagBase._0024GiD(_1, num2, gameFunctionType);
				m_compBagBase._0024MhD(material.ItemType, material.ItemId, material.Count - num2, gameFunctionType);
				_0024IOB(_1, material.Count - num2);
			}
			else
			{
				m_compBagBase._0024GiD(_1, material.Count, gameFunctionType);
			}
		}
		IStaticActor staticActor = _0024qmD(_1);
		staticActor._0024cmd(_1);
		m_operatorLog.OutputTratumrefineOperateLog(_1, staticActor._0024bFC(), staticActor._0024BFC(), 1, _1.InstanceId, staticActor._0024Amd().Point, 0, 0, null, 0, _1.CurrCount, staticActor._0024Amd().TotalProperties);
	}

	public bool _0024GnD(int _1, int _1, out int _1)
	{
		if (!_0024RoB(_1, out var _2, out _1))
		{
			return false;
		}
		if (!_2._0024Cmd(_1, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024hnD(int _1, int _1, bool _1)
	{
		IStaticActor staticActor = _0024qmD(_1);
		InnerForceRefinedInfo innerForceRefinedInfo = staticActor._0024bmd();
		InnerForceRefinedUnitInfo innerForceRefinedUnitInfo = innerForceRefinedInfo.UnitInfos.get_Item(_1);
		int successPercentage = innerForceRefinedUnitInfo.SuccessPercentage;
		staticActor._0024dmd(_1, _1);
		CharacterInnerForceInfo characterInnerForceInfo = staticActor._0024Amd();
		m_operatorLog.OutputTratumrefineOperateLog(_1, staticActor._0024bFC(), staticActor._0024BFC(), 2, innerForceRefinedInfo.InstanceId, characterInnerForceInfo.Point, _1, innerForceRefinedUnitInfo.Id, _1, successPercentage, innerForceRefinedInfo.CurrCount, characterInnerForceInfo.TotalProperties);
		if (innerForceRefinedInfo._0024ejb())
		{
			m_operatorLog.OutputTratumrefineOperateLog(_1, staticActor._0024bFC(), staticActor._0024BFC(), 3, innerForceRefinedInfo.InstanceId, characterInnerForceInfo.Point, 0, 0, null, 0, innerForceRefinedInfo.CurrCount, characterInnerForceInfo.TotalProperties);
		}
	}

	public bool _0024HnD(int _1, int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_InnerForce, out _1))
		{
			return false;
		}
		if (!_0024RoB(_1, out var _2, out _1))
		{
			return false;
		}
		if (!_2._0024emd(_1, out _1))
		{
			return false;
		}
		if (!_0024IpB())
		{
			_1 = 11120;
			return false;
		}
		int num = m_compBagBase._0024giD();
		foreach (ItemInfo item in _2._0024Emd(_1))
		{
			if (item.ItemId != num)
			{
				if (!m_compBagBase._0024thD(item))
				{
					_1 = 3002;
					return false;
				}
				continue;
			}
			int num2 = m_compBagBase._0024KTd(_1);
			int num3 = m_compBagBase._0024jhD<BagItem>(item.ItemType, item.ItemId)?.m_count ?? 0;
			if (num2 + num3 < item.Count)
			{
				_1 = 3002;
				return false;
			}
		}
		return true;
	}

	public bool _0024inD(int _1, int _1, out int _1)
	{
		if (!_0024RoB(_1, out var _2, out _1))
		{
			return false;
		}
		if (!_2._0024gmd(_1, out _1))
		{
			return false;
		}
		ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = _2._0024yJC(_1);
		RepeatedField<ItemInfo> repeatedField = ((configDataInnerForceArcaneSkillInfo.Skill1 == _1) ? configDataInnerForceArcaneSkillInfo.SkillMaterials1 : configDataInnerForceArcaneSkillInfo.SkillMaterials2);
		int num = m_compBagBase._0024HiD();
		foreach (ItemInfo item in repeatedField)
		{
			if (item.ItemId != num)
			{
				if (!m_compBagBase._0024thD(item))
				{
					_1 = 3002;
					return false;
				}
				continue;
			}
			int num2 = m_compBagBase._0024hiD(_1);
			int num3 = m_compBagBase._0024jhD<BagItem>(item.ItemType, item.ItemId)?.m_count ?? 0;
			if (num2 + num3 < item.Count)
			{
				_1 = 3002;
				return false;
			}
		}
		return true;
	}

	public void _0024InD(int _1, int _1)
	{
		IStaticActor staticActor = _0024qmD(_1);
		ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = staticActor._0024yJC(_1);
		RepeatedField<ItemInfo> repeatedField = ((configDataInnerForceArcaneSkillInfo.Skill1 == _1) ? configDataInnerForceArcaneSkillInfo.SkillMaterials1 : configDataInnerForceArcaneSkillInfo.SkillMaterials2);
		GameFunctionType gameFunctionType = GameFunctionType.GameFunctionType_InnerPower;
		int num = m_compBagBase._0024HiD();
		foreach (ItemInfo item in repeatedField)
		{
			if (item.ItemId != num)
			{
				m_compBagBase._0024OhD(item, gameFunctionType);
				continue;
			}
			int num2 = m_compBagBase._0024hiD(_1);
			if (item.Count > num2)
			{
				m_compBagBase._0024iiD(_1, num2, gameFunctionType);
				m_compBagBase._0024MhD(item.ItemType, item.ItemId, item.Count - num2, gameFunctionType);
				_0024jOB(_1, item.Count - num2);
			}
			else
			{
				m_compBagBase._0024iiD(_1, item.Count, gameFunctionType);
			}
		}
		staticActor._0024Gmd(_1);
		m_operatorLog.OutputLearnInnerForceArcaneSkillOperateLog(_1, staticActor._0024bFC(), staticActor._0024BFC(), staticActor._0024Amd().Point, _1);
	}

	protected InnerForceRefinedUnitInfo _0024hpB(int _1, int _1)
	{
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			return null;
		}
		InnerForceRefinedInfo innerForceRefinedInfo = staticActor._0024bmd();
		if (innerForceRefinedInfo == null)
		{
			return null;
		}
		if (_1 >= innerForceRefinedInfo.UnitInfos.Count)
		{
			return null;
		}
		return innerForceRefinedInfo.UnitInfos.get_Item(_1);
	}

	protected void _0024HpB(int _1, int _1)
	{
		IStaticActor staticActor = _0024qmD(_1);
		List<ItemInfo> list = staticActor._0024Emd(_1);
		GameFunctionType gameFunctionType = GameFunctionType.GameFunctionType_InnerPower;
		int num = m_compBagBase._0024giD();
		foreach (ItemInfo item in list)
		{
			if (item.ItemId != num)
			{
				m_compBagBase._0024OhD(item, gameFunctionType);
				continue;
			}
			int num2 = m_compBagBase._0024KTd(_1);
			if (item.Count > num2)
			{
				m_compBagBase._0024GiD(_1, num2, gameFunctionType);
				m_compBagBase._0024MhD(item.ItemType, item.ItemId, item.Count - num2, gameFunctionType);
				_0024IOB(_1, item.Count - num2);
			}
			else
			{
				m_compBagBase._0024GiD(_1, item.Count, gameFunctionType);
			}
		}
		staticActor._0024fmd(_1);
	}

	protected ConfigDataInnerForceRefinedTemplateStageInfo _0024ipB(int _1)
	{
		return _0024qmD(_1)?._0024Hmd();
	}

	public bool _0024IpB()
	{
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_NextInnerForceUnlockHeroCount);
		if (configDataConfigableConstInt <= 0)
		{
			return true;
		}
		int num = 0;
		foreach (KeyValuePair<int, IStaticActor> charId2Actor in m_charId2Actors)
		{
			IStaticActor value = charId2Actor.Value;
			if (value != null && value._0024XJC())
			{
				num++;
				if (num >= configDataConfigableConstInt)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void _0024jnD(int _1, int _1)
	{
		int num = m_compBasicBase._0024UiD();
		m_compBasicBase._0024NjD(num);
		if (_1 == 0)
		{
			foreach (IStaticActor item in _0024QmD())
			{
				item._0024jmd(_1 != 0);
				item._0024fld(num, GameFunctionType.GameFunctionType_GM);
			}
			return;
		}
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor != null)
		{
			staticActor._0024jmd(_1 != 0);
			staticActor._0024fld(num, GameFunctionType.GameFunctionType_GM);
		}
	}

	public void _0024JnD(int _1, int _1, int _1, int _1)
	{
		if (_1 == 0)
		{
			foreach (IStaticActor item in _0024QmD())
			{
				item._0024Jmd(_1, _1, _1);
			}
			return;
		}
		_0024qmD(_1)?._0024Jmd(_1, _1, _1);
	}

	public void _0024knD(int _1, int _1, int _1)
	{
		if (_1 == 0)
		{
			foreach (IStaticActor item in _0024QmD())
			{
				item._0024kmd(_1 != 0, _1);
			}
			return;
		}
		_0024qmD(_1)?._0024kmd(_1 != 0, _1);
	}

	public void _0024KnD(int _1)
	{
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<int, ConfigDataCharacterShowInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterShowInfo())
		{
			ConfigDataCharacterShowInfo value = item.Value;
			if (value.OwnerCharId == _1)
			{
				hashSet.Add(value.ID);
			}
		}
		foreach (int item2 in hashSet)
		{
			staticActor._0024mld(item2);
		}
	}

	public bool _0024lnD(int _1, out int _1)
	{
		ConfigDataCharacterKillEffectInfo configDataCharacterKillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterKillEffectInfo(_1);
		if (configDataCharacterKillEffectInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (_0024jpB(_1, out var _2, out _1) && _2.SlotCount >= configDataCharacterKillEffectInfo.MaxSlotCount)
		{
			_1 = 14707;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024LnD(int _1, int _1, int _1, out int _1)
	{
		ConfigDataCharacterKillEffectInfo configDataCharacterKillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterKillEffectInfo(_1);
		if (configDataCharacterKillEffectInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (!_0024RoB(_1, out var _2, out _1))
		{
			return false;
		}
		if (!_0024jpB(_1, out var _3, out _1))
		{
			return false;
		}
		if (_1 != 0)
		{
			if (!_0024RoB(_1, out var _4, out _1))
			{
				return false;
			}
			if (_4._0024oIC() != _1)
			{
				_1 = 14702;
				return false;
			}
		}
		else if (_0024JpB(_1) >= _3.SlotCount)
		{
			_1 = 14706;
			return false;
		}
		if (_2._0024oIC() == _1)
		{
			_1 = 14701;
			return false;
		}
		if (configDataCharacterKillEffectInfo.KillEffectType == KillEffectType.KillEffectType_Privilege && !configDataCharacterKillEffectInfo.OwnerCharIdList.Contains(_1))
		{
			_1 = 14705;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024mnD(int _1, int _1, out int _1)
	{
		if (!_0024RoB(_1, out var _2, out _1))
		{
			return false;
		}
		if (!_0024jpB(_1, out var _, out _1))
		{
			return false;
		}
		if (_2._0024oIC() != _1)
		{
			_1 = 14702;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024MnD(int _1, int _1, int _1)
	{
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor != null)
		{
			if (m_killEffectId2CharIdSet.ContainsKey(_1) && m_killEffectId2CharIdSet.get_Item(_1).Contains(_1))
			{
				_0024nnD(_1, _1);
			}
			int num = staticActor._0024oIC();
			_0024kpB(num, _1);
			_0024KpB(_1, _1);
			_0024OnD(_1, _1);
		}
	}

	public void _0024nnD(int _1, int _1)
	{
		_0024OnD(_1, 0);
		_0024kpB(_1, _1);
	}

	public IEnumerable<KillEffectInfo> _0024NnD()
	{
		return m_dcBase._0024Mve();
	}

	public KillEffectInfo _0024onD(int _1)
	{
		return m_dcBase._0024nve(_1);
	}

	public void _0024OnD(int _1, int _1)
	{
		m_dcBase._0024lve(_1, _1);
	}

	public void _0024pnD(int _1, int _1)
	{
		m_dcBase._0024Lve(_1, _1);
	}

	public void _0024PnD(int _1)
	{
		m_dcBase._0024Kve(_1);
		_0024gQB("UnlockKillEffectSkin success, killEffectId={0}", _1);
	}

	public void _0024qnD(int _1)
	{
		if (_1 == 0)
		{
			foreach (IStaticActor item in _0024QmD())
			{
				if (item._0024ChC())
				{
					foreach (int reInforceId in item._0024Old().ReInforceIds)
					{
						item._0024DhC(reInforceId);
					}
				}
			}
			return;
		}
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null || !staticActor._0024ChC())
		{
			return;
		}
		foreach (int reInforceId2 in staticActor._0024Old().ReInforceIds)
		{
			staticActor._0024DhC(reInforceId2);
		}
	}

	protected bool _0024jpB(int _1, out KillEffectInfo _1, out int _1)
	{
		_1 = _0024onD(_1);
		if (_1 == null)
		{
			_1 = 14704;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected int _0024JpB(int _1)
	{
		if (!m_killEffectId2CharIdSet.ContainsKey(_1))
		{
			return 0;
		}
		return m_killEffectId2CharIdSet.get_Item(_1).Count;
	}

	protected void _0024kpB(int _1, int _1)
	{
		if (m_killEffectId2CharIdSet.ContainsKey(_1))
		{
			m_killEffectId2CharIdSet.get_Item(_1).Remove(_1);
			if (m_killEffectId2CharIdSet.get_Item(_1).Count == 0)
			{
				m_killEffectId2CharIdSet.Remove(_1);
			}
		}
	}

	protected void _0024KpB(int _1, int _1)
	{
		if (m_killEffectId2CharIdSet.ContainsKey(_1))
		{
			m_killEffectId2CharIdSet.get_Item(_1).Add(_1);
			return;
		}
		m_killEffectId2CharIdSet.set_Item(_1, new HashSet<int> { _1 });
	}

	public bool _0024QnD(int _1, bool _1, int _1, out int _1)
	{
		if (!_0024RoB(_1, out var _2, out _1))
		{
			return false;
		}
		return _2._0024Mmd(_1, _1, out _1);
	}

	public virtual bool _0024rnD(int _1, bool _1, int _1, out int _1)
	{
		if (!_0024RoB(_1, out var _2, out _1))
		{
			return false;
		}
		if (!_2._0024Mmd(_1, _1, out _1))
		{
			return false;
		}
		return _2._0024nmd(_1, _1, out _1);
	}

	public bool _0024RnD(int _1, bool _1, int _1, out int _1)
	{
		if (!_0024RoB(_1, out var _2, out _1))
		{
			return false;
		}
		return _2._0024omd(_1, _1, out _1);
	}

	public virtual bool _0024snD(int _1, bool _1, int _1, out int _1)
	{
		if (!_0024RnD(_1, _1, _1, out _1))
		{
			return false;
		}
		return _0024qmD(_1)._0024Omd(_1, _1, out _1);
	}

	public bool _0024SnD(int _1, int _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024tmd(_1, out _1))
		{
			return false;
		}
		return true;
	}

	public bool _0024tnD(int _1, int _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		staticActor._0024Tmd(_1, out _1, out _1);
		CharacterStarCrystalCondenseLog characterStarCrystalCondenseLog = staticActor._0024aMd(_1);
		staticActor._0024Zmd(_1, new CharacterStarCrystalCondenseLog(), out _1);
		m_operatorLog.OutputCharStarCrystalLog(_1, _1, characterStarCrystalCondenseLog, 1);
		return true;
	}

	public bool _0024TnD(int _1, int _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024Umd(_1, out _1))
		{
			return false;
		}
		return true;
	}

	public bool _0024unD(int _1, int _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		int _2 = 0;
		if (!staticActor._0024vmd(_1, out _2, out _1))
		{
			return false;
		}
		CharacterStarCrystalCondenseLog characterStarCrystalCondenseLog = staticActor._0024aMd(_1);
		staticActor._0024Zmd(_1, new CharacterStarCrystalCondenseLog(), out _1);
		m_operatorLog.OutputCharStarCrystalLog(_1, _1, characterStarCrystalCondenseLog, 0);
		return true;
	}

	public bool _0024UnD(int _1, int _1, int _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024umd(_1, _1, out _1))
		{
			return false;
		}
		StarCrystalSlotType _2 = StarCrystalSlotType.StarCrystalSlotType_None;
		if (!ConfigDataLoader.Instance.GetStarCrystalSlotTypeByCharIdAndSlotId(_1, _1, out _2))
		{
			_0024HQB("CanStarCrystalCondense this char has no config . slotId：{0}, charId:{1}", _1, _1);
			_1 = -33;
			return false;
		}
		List<ItemInfo> list = _0024lpB(_1, _2, _1);
		if (list == null)
		{
			_0024HQB("CanStarCrystalCondense can not find config ConfigDataStarCrystalCondense by slotType & consumeItemId . slotId：{0}, charId:{1}, consumeItemId:{2}, slotType:{3}", _1, _1, _1, (int)_2);
			_1 = -33;
			return false;
		}
		if (list.Count > 0 && !m_compBagBase._0024ShD(list))
		{
			foreach (ItemInfo item in list)
			{
				if (!m_compBagBase._0024thD(item))
				{
					if (item.ItemType == ItemType.ItemType_Currency)
					{
						_1 = 2007;
					}
					else
					{
						_1 = 3002;
					}
					break;
				}
			}
			return false;
		}
		return true;
	}

	public bool _0024vnD(int _1, int _1, int _1, IEnumerable<BagItem> _1, out int _1)
	{
		_1 = 0;
		if (!m_compFuncOpenBase._0024bUD(GameFunctionType.GameFunctionType_StarCrystal, out _1))
		{
			_0024HQB("GameFunctionType_StarCrystal is not open ErrCode:{0}", _1);
			return false;
		}
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024umd(_1, _1, out _1))
		{
			return false;
		}
		StarCrystalSlotType _2 = StarCrystalSlotType.StarCrystalSlotType_None;
		if (!ConfigDataLoader.Instance.GetStarCrystalSlotTypeByCharIdAndSlotId(_1, _1, out _2))
		{
			_0024HQB("CanStarCrystalCondense this char has no config . slotId：{0}, charId:{1}", _1, _1);
			_1 = -33;
			return false;
		}
		int num = 0;
		List<ItemInfo> list = new List<ItemInfo>();
		ConfigDataStarCrystalCondense configDataStarCrystalCondense = _0024wnD(_1, _2, _1);
		if (configDataStarCrystalCondense == null)
		{
			_0024HQB("CanStarCrystalCondense can not find config ConfigDataStarCrystalCondense by slotType & consumeItemId . slotId：{0}, charId:{1}, consumeItemId:{2}, slotType:{3}", _1, _1, _1, (int)_2);
			_1 = -33;
			return false;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataStarCrystalCondense.ConsumeItemID);
		if (_1 == null || configDataItemInfo == null || configDataStarCrystalCondense.SparkleAdd <= 0 || (configDataItemInfo.Rarity != Rarity.Rarity_R && configDataItemInfo.Rarity != Rarity.Rarity_SR && configDataItemInfo.Rarity != Rarity.Rarity_SSR))
		{
			_1 = -33;
			return false;
		}
		int value = ConfigDataLoader.Instance.GetConfigDataConfigableConst(573).Value;
		int num2 = staticActor._0024Xmd((int)_2);
		num += configDataStarCrystalCondense.SparkleAdd;
		list.AddRange(_0024lpB(_1, _2, _1));
		foreach (BagItem item in _1)
		{
			if (item == null || item.m_count <= 0 || item.m_type != ItemType.ItemType_Material)
			{
				_1 = -33;
				return false;
			}
			ConfigDataStarCrystalCondense configDataStarCrystalCondense2 = _0024wnD(_1, _2, item.m_itemId);
			if (configDataStarCrystalCondense2 == null)
			{
				_0024HQB("CanStarCrystalCondense can not find config ConfigDataStarCrystalCondense by slotType & consumeItemId . slotId：{0}, charId:{1}, consumeItemId:{2}, slotType:{3}", _1, _1, item.m_itemId, (int)_2);
				_1 = -33;
				return false;
			}
			ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataStarCrystalCondense2.ConsumeItemID);
			long num3 = num + (long)configDataStarCrystalCondense2.SparkleAdd * (long)item.m_count;
			if (configDataItemInfo2 == null || configDataStarCrystalCondense2.SparkleAdd <= 0 || (configDataItemInfo2.Rarity != Rarity.Rarity_R && configDataItemInfo2.Rarity != Rarity.Rarity_SR) || num2 + num3 - configDataStarCrystalCondense.SparkleAdd >= value)
			{
				_1 = -33;
				return false;
			}
			for (int i = 0; i < item.m_count; i++)
			{
				list.AddRange(_0024lpB(_1, _2, item.m_itemId));
			}
			num = (int)num3;
		}
		List<ItemInfo> list2 = BagItemHelper._0024pLB(list);
		if (list.Count > 0 && !m_compBagBase._0024ShD(list2))
		{
			foreach (ItemInfo item2 in list2)
			{
				if (!m_compBagBase._0024thD(item2))
				{
					if (item2.ItemType == ItemType.ItemType_Currency)
					{
						_1 = 2007;
					}
					else
					{
						_1 = 3002;
					}
					break;
				}
			}
			return false;
		}
		if (num2 + num < value)
		{
			_0024HQB("CanStarCrystalCondense can not levelup. slotId：{0}, charId:{1}, consumeItemId:{2}, consumeItemIds:{3}", _1, _1, _1, _1);
			_1 = 10403;
			return false;
		}
		return true;
	}

	public List<int> _0024VnD(int _1, int _1, int _1)
	{
		List<int> list = new List<int>();
		Random random = m_compBasicBase._0024WID();
		StarCrystalSlotType _2 = StarCrystalSlotType.StarCrystalSlotType_None;
		if (!ConfigDataLoader.Instance.GetStarCrystalSlotTypeByCharIdAndSlotId(_1, _1, out _2))
		{
			_0024HQB("StarCrystalCondense this char has no config . slotId：{0}, charId:{1}", _1, _1);
			return list;
		}
		ConfigDataStarCrystalCondense configDataStarCrystalCondense = _0024wnD(_1, _2, _1);
		if (configDataStarCrystalCondense == null)
		{
			_0024HQB("StarCrystalCondense can not find config ConfigDataStarCrystalCondense by slotType & consumeItemId . slotId：{0}, charId:{1}, consumeItemId:{2}, slotType:{3}", _1, _1, _1, (int)_2);
			return list;
		}
		List<int> allStarCrystalId = new List<int>();
		configDataStarCrystalCondense.RandomPool.ForEach((StarCrystalWeight starCrystalWeight) =>
		{
			allStarCrystalId.Add(starCrystalWeight.StarCrystalID);
		});
		int num = 9;
		if (allStarCrystalId.Count < num)
		{
			num = allStarCrystalId.Count;
		}
		List<int> randomNums = random.GetRandomNums(allStarCrystalId, num);
		list.AddRange(randomNums);
		return list;
	}

	public ConfigDataStarCrystalCondense _0024wnD(int _1, StarCrystalSlotType _1, int _1)
	{
		bool flag = m_compBagBase._0024jiD(_1, _1).Contains(_1);
		ConfigDataStarCrystalCondense configDataStarCrystalCondense = null;
		if (flag)
		{
			int num = m_compBagBase._0024JiD(_1);
			return ConfigDataLoader.Instance.GetStarCrystalCondenseBySlotTypeAndConsumeItemId(_1, num);
		}
		return ConfigDataLoader.Instance.GetStarCrystalCondenseBySlotTypeAndConsumeItemId(_1, _1);
	}

	protected List<ItemInfo> _0024lpB(int _1, StarCrystalSlotType _1, int _1)
	{
		bool flag = m_compBagBase._0024jiD(_1, _1).Contains(_1);
		ConfigDataStarCrystalCondense configDataStarCrystalCondense = _0024wnD(_1, _1, _1);
		if (configDataStarCrystalCondense == null)
		{
			return null;
		}
		int consumeItemID = configDataStarCrystalCondense.ConsumeItemID;
		List<ItemInfo> list = new List<ItemInfo>();
		foreach (ItemInfo needItem in configDataStarCrystalCondense.NeedItems)
		{
			ItemInfo itemInfo = needItem.Copy();
			if (flag && needItem.ItemId == consumeItemID)
			{
				itemInfo.ItemId = _1;
				list.Add(itemInfo);
			}
			else
			{
				list.Add(itemInfo);
			}
		}
		return list;
	}

	public List<int> _0024WnD(int _1, int _1)
	{
		ConfigDataStarCrystalReforgeInfo value = ConfigDataLoader.Instance.GetAllConfigDataStarCrystalReforgeInfo().FirstOrDefault().Value;
		List<int> list = new List<int>();
		if (value == null || !ConfigDataLoader.Instance.GetStarCrystalSlotTypeByCharIdAndSlotId(_1, _1, out var slotType))
		{
			return list;
		}
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			return list;
		}
		int num = staticActor._0024eOC(_1);
		StarCrystalReforgeLinkInfo starCrystalReforgeLinkInfo = value.ReforgeInfos.FirstOrDefault((StarCrystalReforgeLinkInfo starCrystalReforgeLinkInfo2) => starCrystalReforgeLinkInfo2.SlotType == slotType);
		ConfigDataStarCrystalCondense configDataStarCrystalCondense = ((starCrystalReforgeLinkInfo == null) ? null : ConfigDataLoader.Instance.GetConfigDataStarCrystalCondense(starCrystalReforgeLinkInfo.PoolId));
		if (configDataStarCrystalCondense == null || configDataStarCrystalCondense.SlotType != slotType)
		{
			return list;
		}
		foreach (StarCrystalWeight item in configDataStarCrystalCondense.RandomPool)
		{
			ConfigDataStarCrystalInfo configDataStarCrystalInfo = ConfigDataLoader.Instance.GetConfigDataStarCrystalInfo(item.StarCrystalID);
			if (configDataStarCrystalInfo != null && configDataStarCrystalInfo.Level == 12 && configDataStarCrystalInfo.ID != num && !list.Contains(configDataStarCrystalInfo.ID))
			{
				list.Add(configDataStarCrystalInfo.ID);
			}
		}
		return list;
	}

	public bool _0024xnD(int _1, int _1, int _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!ConfigDataLoader.Instance.GetStarCrystalSlotTypeByCharIdAndSlotId(_1, _1, out var _))
		{
			_1 = -33;
			return false;
		}
		if (staticActor._0024Wmd(_1) != 0)
		{
			_1 = 10401;
			return false;
		}
		CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = staticActor._0024Tld(_1);
		if (characterDivineWeaponEnhanceUnitInfo == null || characterDivineWeaponEnhanceUnitInfo.Level <= 0)
		{
			_1 = 10402;
			return false;
		}
		ConfigDataStarCrystalReforgeInfo value = ConfigDataLoader.Instance.GetAllConfigDataStarCrystalReforgeInfo().FirstOrDefault().Value;
		ConfigDataStarCrystalInfo configDataStarCrystalInfo = ConfigDataLoader.Instance.GetConfigDataStarCrystalInfo(staticActor._0024eOC(_1));
		if (value == null || configDataStarCrystalInfo == null || !value.SupportLevels.Contains(configDataStarCrystalInfo.Level) || !_0024WnD(_1, _1).Contains(_1))
		{
			_1 = -33;
			return false;
		}
		ConfigDataItemInfo configDataItemInfo = ((value == null) ? null : ConfigDataLoader.Instance.GetConfigDataItemInfo(value.ConsumeItemID));
		if (configDataItemInfo == null || value.ConsumeItemNum <= 0)
		{
			_1 = -33;
			return false;
		}
		ItemInfo itemInfo = new ItemInfo
		{
			ItemType = configDataItemInfo.ItemType,
			ItemId = value.ConsumeItemID,
			Count = value.ConsumeItemNum
		};
		if (!m_compBagBase._0024thD(itemInfo))
		{
			_1 = 3002;
			return false;
		}
		return true;
	}

	protected void _0024LpB(int _1, int _1, int _1)
	{
		IStaticActor staticActor = _0024qmD(_1);
		ConfigDataStarCrystalReforgeInfo value = ConfigDataLoader.Instance.GetAllConfigDataStarCrystalReforgeInfo().FirstOrDefault().Value;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(value.ConsumeItemID);
		m_compBagBase._0024MhD(configDataItemInfo.ItemType, value.ConsumeItemID, value.ConsumeItemNum, GameFunctionType.GameFunctionType_StarCrystal, "StarCrystalReforge:" + _1 + ":" + _1);
		staticActor._0024Ymd(_1, _1, out var _);
	}

	public bool _0024XnD(int _1, int _1, out int _1)
	{
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024RKd(_1, out _1))
		{
			return false;
		}
		int num = staticActor._0024uKd(_1) + 1;
		ConfigDataCharacterStargazingLevelInfo configDataCharacterStargazingLevelInfo = staticActor._0024TKd(_1, num);
		if (configDataCharacterStargazingLevelInfo == null)
		{
			_1 = -33;
			return false;
		}
		if (configDataCharacterStargazingLevelInfo.Footprint > 0 && staticActor._0024LKd() < configDataCharacterStargazingLevelInfo.Footprint)
		{
			_1 = 4409;
			return false;
		}
		if (configDataCharacterStargazingLevelInfo.Materials.Count > 0 && !m_compBagBase._0024ShD(configDataCharacterStargazingLevelInfo.Materials))
		{
			_1 = 3002;
			return false;
		}
		return true;
	}

	public void _0024ynD(int _1, int _1)
	{
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			return;
		}
		int num = staticActor._0024uKd(_1);
		List<CharacterFetterInfo> list = _0024AOB(_1);
		staticActor._0024sKd(_1);
		int num2 = num + 1;
		ConfigDataCharacterStargazingLevelInfo configDataCharacterStargazingLevelInfo = staticActor._0024TKd(_1, num2);
		if (configDataCharacterStargazingLevelInfo != null)
		{
			foreach (ItemInfo material in configDataCharacterStargazingLevelInfo.Materials)
			{
				m_compBagBase._0024MhD(material.ItemType, material.ItemId, material.Count, GameFunctionType.GameFunctionType_CharacterStargazingLevelUp);
			}
		}
		if (num > 0)
		{
			List<CharacterFetterInfo> list2 = _0024AOB(_1);
			_0024BOB(_1, list, list2);
		}
		int num3 = ((num <= 0) ? 1 : 2);
		m_operatorLog.OutputCharDestinyLog(_1, staticActor._0024bFC(), staticActor._0024BFC(), num3, _1, staticActor._0024uKd(_1));
		m_operatorLog.OutputWebActivityDevelop(WebActivityEventId.WebActivityEventId_StargazingStepLevelUp);
	}

	public IEnumerable<CharacterStargazingStepInfo> _0024YnD(int _1)
	{
		return _0024qmD(_1)?._0024DNC();
	}

	public bool _0024znD(int _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024UKd(out _1))
		{
			return false;
		}
		if (m_compBagBase._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		return true;
	}

	public void _0024ZnD(int _1)
	{
		_0024qmD(_1)?._0024vKd();
	}

	public bool _0024aND(int _1, int _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024WKd(_1, out _1))
		{
			return false;
		}
		if (m_compBagBase._0024RhD())
		{
			_1 = 3001;
			return false;
		}
		return true;
	}

	public void _0024AND(int _1, int _1)
	{
		_0024qmD(_1)?._0024XKd(_1);
	}

	public bool _0024bND(int _1, out int _1)
	{
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		return staticActor._0024yKd(out _1);
	}

	public bool _0024BND(int _1, int _1, out int _1)
	{
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024YKd(_1, out _1))
		{
			return false;
		}
		int num = staticActor._0024fNC(_1).Level + 1;
		ConfigDataCharacterStargazingLevelInfo configDataCharacterStargazingLevelInfo = staticActor._0024TKd(_1, num);
		if (configDataCharacterStargazingLevelInfo.Materials.Count > 0 && !m_compBagBase._0024ShD(configDataCharacterStargazingLevelInfo.Materials))
		{
			_1 = 3002;
			return false;
		}
		return true;
	}

	public bool _0024cND(int _1, int _1, out int _1)
	{
		if (!_0024BND(_1, _1, out _1))
		{
			return false;
		}
		IStaticActor staticActor = _0024qmD(_1);
		staticActor._0024zKd(_1);
		int level = staticActor._0024fNC(_1).Level;
		foreach (ItemInfo material in staticActor._0024TKd(_1, level).Materials)
		{
			m_compBagBase._0024MhD(material.ItemType, material.ItemId, material.Count, GameFunctionType.GameFunctionType_FetterBigStar);
		}
		int num = ((level <= 1) ? 1 : 2);
		m_operatorLog.OutputCharDestinyLog(_1, staticActor._0024bFC(), staticActor._0024BFC(), num, _1, level);
		return true;
	}

	public bool _0024CND(int _1, int _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024qmD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		CharacterStargazingStepInfo characterStargazingStepInfo = staticActor._0024fNC(_1);
		if (characterStargazingStepInfo == null || characterStargazingStepInfo.Level < 0)
		{
			_1 = -33;
			return false;
		}
		return true;
	}

	public bool _0024dND(int _1, int _1, out int _1)
	{
		if (!_0024CND(_1, _1, out _1))
		{
			return false;
		}
		_0024qmD(_1)._0024ZKd(_1);
		return true;
	}

	public int _0024DND(int _1)
	{
		return _0024QmD().Count((IStaticActor staticActor) => staticActor._0024VKd() >= _1);
	}

	public int _0024eND(int _1)
	{
		return _0024QmD().Count((IStaticActor staticActor) => staticActor._0024GNC() >= _1);
	}

	public int _0024END()
	{
		return m_charId2Actors.Count;
	}

	public bool _0024fND(int _1, int _1, int _1, out int _1)
	{
		if (_1 < 0)
		{
			_1 = 3200;
			return false;
		}
		if (_1 < 0)
		{
			_1 = 12851;
			return false;
		}
		if (_1 < 0)
		{
			_1 = 12852;
			return false;
		}
		if (!_0024RoB(_1, out var _2, out _1))
		{
			return false;
		}
		ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(_1);
		if (configDataCharacterStargazingStepInfo == null)
		{
			_1 = 12851;
			return false;
		}
		if (!configDataCharacterStargazingStepInfo.IsOneGrade)
		{
			_1 = 12854;
			return false;
		}
		int characterStarMaxLevelByStepId = ConfigDataLoader.Instance.GetCharacterStarMaxLevelByStepId(_1);
		if (_1 > characterStarMaxLevelByStepId)
		{
			_1 = 12852;
			return false;
		}
		if (_0024soB(_1, _1) >= _1)
		{
			_1 = 12853;
			return false;
		}
		if (_0024FND(_1, _1, _1) > _2._0024LKd())
		{
			_1 = 4409;
			return false;
		}
		IList<ItemInfo> list = _0024gND(_1, _1, _1);
		if (!m_compBagBase._0024ShD(list))
		{
			_1 = 3002;
			return false;
		}
		_1 = 0;
		return true;
	}

	public int _0024FND(int _1, int _1, int _1)
	{
		int actorStepLevel = _0024soB(_1, _1);
		return ConfigDataLoader.Instance.GetAllConfigDataCharacterStargazingLevelInfo().Where((KeyValuePair<int, ConfigDataCharacterStargazingLevelInfo> keyValuePair2) =>
		{
			KeyValuePair<int, ConfigDataCharacterStargazingLevelInfo> keyValuePair = keyValuePair2;
			return keyValuePair.Value.StepId == _1;
		}).Where((KeyValuePair<int, ConfigDataCharacterStargazingLevelInfo> keyValuePair2) =>
		{
			KeyValuePair<int, ConfigDataCharacterStargazingLevelInfo> keyValuePair = keyValuePair2;
			if (keyValuePair.Value.Level > actorStepLevel)
			{
				keyValuePair = keyValuePair2;
				return keyValuePair.Value.Level <= _1;
			}
			return false;
		})
			.Select((KeyValuePair<int, ConfigDataCharacterStargazingLevelInfo> keyValuePair2) =>
			{
				KeyValuePair<int, ConfigDataCharacterStargazingLevelInfo> keyValuePair = keyValuePair2;
				return keyValuePair.Value.Footprint;
			})
			.Sum();
	}

	public IList<ItemInfo> _0024gND(int _1, int _1, int _1)
	{
		int num = _0024soB(_1, _1);
		List<ItemInfo> list = new List<ItemInfo>();
		foreach (KeyValuePair<int, ConfigDataCharacterStargazingLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterStargazingLevelInfo())
		{
			if (item.Value.StepId == _1 && item.Value.Level > num && item.Value.Level <= _1)
			{
				list.AddRange(item.Value.Materials);
			}
		}
		return BagItemHelper._0024pLB(list);
	}

	public void _0024GND(int _1, int _1, int _1)
	{
		IList<ItemInfo> list = _0024gND(_1, _1, _1);
		m_compBagBase._0024PhD(list, GameFunctionType.GameFunctionType_GrazingLevelUpOneClick);
		IStaticActor staticActor = _0024qmD(_1);
		ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(_1);
		int num = _0024soB(_1, _1);
		if (configDataCharacterStargazingStepInfo.StepType == StargazingStepType.StargazingStepType_Normal)
		{
			for (int i = num; i < _1; i++)
			{
				staticActor._0024sKd(_1);
			}
		}
		else
		{
			for (int j = num; j < _1; j++)
			{
				staticActor._0024zKd(_1);
			}
		}
	}

	public bool _0024hND(int _1, int _1, out int _1)
	{
		if (!_0024RoB(_1, out var _2, out _1))
		{
			return false;
		}
		if (!_2._0024AMd(_1, out _1))
		{
			return false;
		}
		List<ItemInfo> list = new List<ItemInfo>();
		for (int i = _2._0024QiC(); i < _1; i++)
		{
			list.AddRange(_2._0024IMd(i));
		}
		if (!m_compBagBase._0024ShD(list))
		{
			_1 = 3002;
			return false;
		}
		return true;
	}

	public bool _0024HND(int _1, int _1, ref int _1, out int _1)
	{
		if (!_0024hND(_1, _1, out _1))
		{
			return false;
		}
		IStaticActor staticActor = _0024qmD(_1);
		List<ItemInfo> list = new List<ItemInfo>();
		for (int i = staticActor._0024QiC(); i < _1; i++)
		{
			list.AddRange(staticActor._0024IMd(i));
		}
		m_compBagBase._0024PhD(list, GameFunctionType.GameFunctionType_WeaponEnhance);
		int num = staticActor._0024QiC();
		if (!staticActor._0024bMd(_1, ref _1, out _1))
		{
			return false;
		}
		int num2 = staticActor._0024QiC();
		if (num != num2)
		{
			m_operatorLog.OutputCharWeaponLevelUpLog(_1, staticActor._0024bFC(), staticActor._0024BFC(), num, num2);
			m_operatorLog.OutputWebActivityDevelop(WebActivityEventId.WebActivityEventId_WeaponEnhance);
		}
		return true;
	}

	public bool _0024iND(int _1, out int _1)
	{
		if (!_0024RoB(_1, out var _2, out _1))
		{
			return false;
		}
		if (!_2._0024CMd(out _1))
		{
			return false;
		}
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = _2._0024siC();
		if (!m_compBagBase._0024ShD(configDataWeaponGradeInfo.NeedItems))
		{
			_1 = 3002;
			return false;
		}
		if (configDataWeaponGradeInfo.NeedRecipeId != 0 && !m_compBagBase._0024WhD(ItemType.ItemType_WeaponRecipe, configDataWeaponGradeInfo.NeedRecipeId, 1))
		{
			_1 = 3002;
			return false;
		}
		return true;
	}

	public bool _0024IND(int _1, out int _1)
	{
		if (!_0024iND(_1, out _1))
		{
			return false;
		}
		IStaticActor staticActor = _0024qmD(_1);
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = staticActor._0024siC();
		string text = configDataWeaponGradeInfo.NeedRecipeId.ToString();
		m_compBagBase._0024PhD(configDataWeaponGradeInfo.NeedItems, GameFunctionType.GameFunctionType_WeaponGradeUp, text);
		if (configDataWeaponGradeInfo.NeedRecipeId != 0)
		{
			m_compBagBase._0024MhD(ItemType.ItemType_WeaponRecipe, configDataWeaponGradeInfo.NeedRecipeId, 1, GameFunctionType.GameFunctionType_WeaponGradeUp, text);
		}
		staticActor._0024dMd();
		return true;
	}

	public bool _0024jND(int _1, long _1, int _1, out int _1)
	{
		if (!_0024JND(_1, _1, _1, out _1, out var _2, out var _3))
		{
			return false;
		}
		if (!_2._0024DMd(_3, _1, out _1))
		{
			return false;
		}
		long num = _2._0024GMd(_1);
		if (_1 == num)
		{
			_1 = 3715;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024JND(int _1, long _1, int _1, out int _1, out IStaticActor _1, out SoulItemInfo _1)
	{
		_1 = null;
		_1 = null;
		if (!_0024RoB(_1, out _1, out _1))
		{
			return false;
		}
		_1 = m_compBagBase._0024JhD<SoulItemInfo>(_1);
		if (_1 == null)
		{
			_1 = 3003;
			return false;
		}
		if (!_1._0024eMd(_1, _1, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024kND(int _1, long _1, int _1, out int _1)
	{
		if (!_0024jND(_1, _1, _1, out _1))
		{
			return false;
		}
		IStaticActor staticActor = _0024qmD(_1);
		int num = m_compBagBase._0024yHD(_1);
		if (num > 0 && !_0024KND(num, _1, out _1))
		{
			return false;
		}
		long num2 = staticActor._0024GMd(_1);
		if (num2 != 0L && num2 != long.MinValue && num2 != long.MaxValue && !_0024lND(_1, num2, out _1))
		{
			return false;
		}
		if (num > 0 && !_0024lND(num, _1, out _1))
		{
			return false;
		}
		SoulItemInfo soulItemInfo = m_compBagBase._0024JhD<SoulItemInfo>(_1);
		if (!staticActor._0024EMd(soulItemInfo, _1, out _1))
		{
			return false;
		}
		m_compBagBase._0024wHD(_1, staticActor._0024MIC());
		GameEvent gameEvent = new GameEventDefault(GameEventIdDefine.CharacterInlaySoul, _1);
		m_compPipeBase._0024QsD(gameEvent);
		m_operatorLog.OutputCharSoulLog(_1, staticActor._0024bFC(), staticActor._0024BFC(), HeroSoulAction.HeroSoulAction_Inlay, _1, soulItemInfo.m_itemId, _1, soulItemInfo.Level);
		return true;
	}

	public bool _0024KND(int _1, long _1, out int _1)
	{
		if (!_0024RoB(_1, out var _2, out _1))
		{
			return false;
		}
		if (!_2._0024fMd(_1, out _1))
		{
			return false;
		}
		return true;
	}

	public bool _0024lND(int _1, long _1, out int _1)
	{
		if (!_0024KND(_1, _1, out _1))
		{
			return false;
		}
		IStaticActor staticActor = _0024qmD(_1);
		if (!staticActor._0024FMd(_1, out _1))
		{
			return false;
		}
		m_compBagBase._0024WHD(_1);
		GameEvent gameEvent = new GameEventDefault(GameEventIdDefine.CharacterTakeDownSoul, _1);
		m_compPipeBase._0024QsD(gameEvent);
		int num = staticActor._0024iMd(_1);
		SoulItemInfo soulItemInfo = m_compBagBase._0024JhD<SoulItemInfo>(_1);
		m_operatorLog.OutputCharSoulLog(_1, staticActor._0024bFC(), staticActor._0024BFC(), HeroSoulAction.HeroSoulAction_TakeDown, num, soulItemInfo.m_itemId, _1, soulItemInfo.Level);
		_1 = 0;
		return true;
	}
}
