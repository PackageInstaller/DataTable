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
		private int _0024sGb;

		[CompilerGenerated]
		private int _0024SGb;

		[CompilerGenerated]
		private int _0024tGb;

		[CompilerGenerated]
		private Rarity _0024TGb;

		public int ItemId
		{
			[CompilerGenerated]
			get
			{
				return _0024sGb;
			}
			[CompilerGenerated]
			set
			{
				_0024sGb = value;
			}
		}

		public int ExpPerItem
		{
			[CompilerGenerated]
			get
			{
				return _0024SGb;
			}
			[CompilerGenerated]
			set
			{
				_0024SGb = value;
			}
		}

		public int Count
		{
			[CompilerGenerated]
			get
			{
				return _0024tGb;
			}
			[CompilerGenerated]
			set
			{
				_0024tGb = value;
			}
		}

		public Rarity Rarity
		{
			[CompilerGenerated]
			get
			{
				return _0024TGb;
			}
			[CompilerGenerated]
			set
			{
				_0024TGb = value;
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

	private IGamePlayerCompPeakArenaBase _0024oGb;

	private IGamePlayerCompEquipSeparatorBase _0024OGb;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	private IGamePlayerCompFengShenBase _0024pGb;

	private IGamePlayerCompBotGameBase _0024PGb;

	protected IOperateLog m_operatorLog;

	protected Dictionary<int, IStaticActor> m_charId2Actors = new Dictionary<int, IStaticActor>();

	private readonly Dictionary<int, List<IStaticActor>> _0024qGb = new Dictionary<int, List<IStaticActor>>();

	protected readonly Dictionary<int, HashSet<int>> m_killEffectId2CharIdSet = new Dictionary<int, HashSet<int>>();

	[CompilerGenerated]
	private Action<int, int, int> _0024QGb;

	protected readonly Dictionary<int, int> m_joinCharToGodDemonChar = new Dictionary<int, int>();

	protected static Dictionary<int, int> s_refinedCountWeights;

	protected static int s_slotCount;

	[CompilerGenerated]
	private Action<int, int, int> _0024rGb;

	[CompilerGenerated]
	private Action<int, int> _0024RGb;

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
			Action<int, int, int> action = _0024QGb;
			Action<int, int, int> action2;
			do
			{
				action2 = action;
				Action<int, int, int> value2 = (Action<int, int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024QGb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int, int> action = _0024QGb;
			Action<int, int, int> action2;
			do
			{
				action2 = action;
				Action<int, int, int> value2 = (Action<int, int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024QGb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int, int, int> EventOnStargazingStepLevelUp
	{
		[CompilerGenerated]
		add
		{
			Action<int, int, int> action = _0024rGb;
			Action<int, int, int> action2;
			do
			{
				action2 = action;
				Action<int, int, int> value2 = (Action<int, int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024rGb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int, int> action = _0024rGb;
			Action<int, int, int> action2;
			do
			{
				action2 = action;
				Action<int, int, int> value2 = (Action<int, int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024rGb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int, int> EventOnStargazingStepUnlock
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = _0024RGb;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024RGb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = _0024RGb;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024RGb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public override void _0024Vrd()
	{
		base._0024Vrd();
		if (m_compOperationalActivityBase == null)
		{
			return;
		}
		m_compOperationalActivityBase.EventOnAddNewOperationActivity -= (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_CharacterExclusiveMaterialExchange)
			{
				_0024lPB("GamePlayerCompCharacterBase OnAddNewOperationActivity userId={0} ClearCharacterExclusiveMaterialExchangeInfo", m_compBasicBase._0024PeD());
				m_dcBase._0024qOe();
			}
		};
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024kPB()._0024Sld();
		m_compBagBase = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBasicBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compDataStatisticsBase = _0024kPB()._0024ikD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		m_compClimbTowerBase = _0024kPB()._0024ikD<IGamePlayerCompClimbTowerBase>("ClimbTower");
		m_compBattleBase = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		m_compConditionBase = _0024kPB()._0024ikD<IGamePlayerCompConditionBase>("Condition");
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compYunShanBase = _0024kPB()._0024ikD<IGamePlayerCompYunShanBase>("YunShan");
		m_compCustomizedCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCustomizedCharacterBase>("CustomizedCharacter");
		m_compSelfBuildSectBase = _0024kPB()._0024ikD<IGamePlayerCompSelfBuildSectBase>("SelfBuildSect");
		m_compSouShenBase = _0024kPB()._0024ikD<IGamePlayerCompSouShenBase>("SouShen");
		_0024oGb = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		_0024OGb = _0024kPB()._0024ikD<IGamePlayerCompEquipSeparatorBase>("EquipSeparator");
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024pGb = _0024kPB()._0024ikD<IGamePlayerCompFengShenBase>("FengShen");
		_0024PGb = _0024kPB()._0024ikD<IGamePlayerCompBotGameBase>("BotGame");
		m_operatorLog = _0024kPB()._0024jkD().GetOperateLog();
		m_compPipeBase._0024ZMD(this);
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		_0024KNB();
		_0024lNB();
		_0024XnB();
		_0024BNB();
		_0024cNB();
		_0024CNB();
		_0024LNB();
		_0024ynB();
		_0024loB();
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (iLBOperationalActivityBase._0024eCe() == OperationalActivityType.OperationalActivityType_CharacterExclusiveMaterialExchange)
			{
				_0024lPB("GamePlayerCompCharacterBase OnAddNewOperationActivity userId={0} ClearCharacterExclusiveMaterialExchangeInfo", m_compBasicBase._0024PeD());
				m_dcBase._0024qOe();
			}
		};
		return true;
	}

	private void _0024wnB(ILBOperationalActivityBase _1)
	{
		if (_1._0024eCe() == OperationalActivityType.OperationalActivityType_CharacterExclusiveMaterialExchange)
		{
			_0024lPB("GamePlayerCompCharacterBase OnAddNewOperationActivity userId={0} ClearCharacterExclusiveMaterialExchangeInfo", m_compBasicBase._0024PeD());
			m_dcBase._0024qOe();
		}
	}

	public override string GetName()
	{
		return "Character";
	}

	public CharacterInfo _0024yGD(int _1)
	{
		return m_dcBase._0024bOe(_1);
	}

	protected virtual IStaticActorCharacterDCProvider _0024YGD(CharacterInfo _1, SoulItemInfo[] _1, Dictionary<CharacterEquipType, InstanceBagItem> _1)
	{
		StaticActorCharacterDataContainer staticActorCharacterDataContainer = new StaticActorCharacterDataContainer(_1, _1, _1);
		staticActorCharacterDataContainer._0024Mrb((CharacterInfo characterInfo) =>
		{
			if (characterInfo != null)
			{
				int charId = characterInfo.CharId;
				GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharacterUpdate, charId);
				m_compPipeBase._0024AnD(gameEventDefault);
				m_dcBase._0024DOe(characterInfo);
			}
		});
		return new StaticActorCharacterDCProvider(staticActorCharacterDataContainer);
	}

	protected virtual void _0024zGD(IStaticActor _1)
	{
		_1._0024jhd(_0024rGb);
		_1._0024khd(_0024RGb);
		_1._0024mhd(delegate
		{
		});
		_1._0024lhd(delegate
		{
		});
		_1._0024nhd((int num) =>
		{
			_0024INB(num);
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharacterBattlePowerUp, num);
			m_compPipeBase._0024AnD(gameEventDefault);
		});
		_1._0024qhd((int num, int num2, int num3) =>
		{
			_0024WNB(num, num2, num3);
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.DivineWeaponSkillLevelChange, num, num2, num3);
			m_compEventPipeBase._0024AnD(gameEventDefault);
		});
		_1._0024rhd((int num, int num2) =>
		{
			m_compPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.CharAddSkin, num, num2));
		});
	}

	protected virtual IStaticActor _0024ZGD(int _1)
	{
		IStaticActor staticActor = null;
		CharacterInfo characterInfo = _0024yGD(_1);
		if (characterInfo != null)
		{
			SoulItemInfo[] array = new SoulItemInfo[3];
			for (int i = 0; i < characterInfo.Weapon.SoulStoneInstanceIds.Length; i++)
			{
				long num = characterInfo.Weapon.SoulStoneInstanceIds[i];
				SoulItemInfo soulItemInfo = (array[i] = m_compBagBase._0024lcD<SoulItemInfo>(num));
				if (num > 0 && num != int.MaxValue && soulItemInfo == null)
				{
					_0024MPB("{0} find soul failed soul:{1}", m_compBasicBase._0024PeD(), num);
				}
			}
			Dictionary<CharacterEquipType, InstanceBagItem> dictionary = new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer);
			foreach (KeyValuePair<CharacterEquipType, CharacterEquipInfo> equipInfo in characterInfo.EquipInfos)
			{
				long scrollInstanceId = equipInfo.Value.ScrollInstanceId;
				if (scrollInstanceId != 0L)
				{
					InstanceBagItem instanceBagItem = m_compBagBase._0024lcD<InstanceBagItem>(scrollInstanceId);
					if (instanceBagItem == null)
					{
						_0024MPB("{0} don not find scroll instanceId:{1}", m_compBasicBase._0024PeD(), scrollInstanceId);
					}
					else
					{
						dictionary.set_Item(equipInfo.Key, instanceBagItem);
					}
				}
			}
			List<CharacterFetterInfo> list = _0024vhD();
			if (list != null)
			{
				characterInfo.m_fetterInfos.Clear();
				characterInfo.m_fetterInfos.AddRange(list);
			}
			IStaticActorCharacterDCProvider staticActorCharacterDCProvider = _0024YGD(characterInfo, array, dictionary);
			staticActor = StaticActor.Builder._0024snB(characterInfo, this, staticActorCharacterDCProvider, PropertiesCalculaterPoolManager.Instance._0024sw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, _1: true));
			if (staticActor != null)
			{
				_0024zGD(staticActor);
			}
			else
			{
				_0024MPB("GamePlayerCompCharacterBase::CreateStaticActor actor init fail charId:{0}", _1);
			}
		}
		else
		{
			_0024MPB("CreateStaticActor Failed, UserId={0} CharId={1}", m_compBasicBase._0024PeD(), _1);
		}
		return staticActor;
	}

	public IStaticActor _0024ahD(int _1)
	{
		m_charId2Actors.TryGetValue(_1, out var value);
		return value;
	}

	private bool _0024WnB(int _1, out IStaticActor _1, out int _1)
	{
		_1 = _0024ahD(_1);
		if (_1 == null)
		{
			_1 = 3200;
			return false;
		}
		_1 = 0;
		return true;
	}

	private int _0024xnB(int _1, int _1)
	{
		IStaticActor staticActor = _0024ahD(_1);
		ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(_1);
		int result = 0;
		if (configDataCharacterStargazingStepInfo.StepType == StargazingStepType.StargazingStepType_Normal)
		{
			result = staticActor._0024Rgd(_1);
		}
		else if (configDataCharacterStargazingStepInfo.StepType == StargazingStepType.StargazingStepType_BigStar)
		{
			result = staticActor._0024ygd(_1);
		}
		return result;
	}

	public IEnumerable<IStaticActor> _0024AhD()
	{
		return m_charId2Actors.Values;
	}

	public IEnumerable<IStaticActor> _0024bhD(IEnumerable<int> _1)
	{
		foreach (int item in _1)
		{
			IStaticActor staticActor = _0024ahD(item);
			if (staticActor != null)
			{
				yield return staticActor;
			}
		}
	}

	public bool _0024BhD(Predicate<IStaticActor> _1, out List<IStaticActor> _1, bool _1 = false, IEnumerable<int> _1 = null)
	{
		_1 = new List<IStaticActor>();
		if (_1 != null)
		{
			foreach (int item in _1)
			{
				IStaticActor staticActor = _0024ahD(item);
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
			foreach (IStaticActor item2 in _0024AhD())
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

	protected void _0024XnB()
	{
		m_charId2Actors.Clear();
		_0024qGb.Clear();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		List<int> list = new List<int>();
		foreach (CharacterInfo item in _0024ChD())
		{
			list.Add(item.CharId);
			dictionary.set_Item(item.CharId, item.BattlePower);
		}
		int num = 0;
		foreach (int item2 in list)
		{
			IStaticActor staticActor = _0024ZGD(item2);
			if (staticActor != null)
			{
				m_charId2Actors.Add(item2, staticActor);
				_0024QNB(staticActor);
				int num2 = staticActor._0024GfC();
				num += num2;
			}
		}
		if (num != _0024qhD())
		{
			m_dcBase._0024HOe(num);
		}
		foreach (KeyValuePair<int, int> item3 in dictionary)
		{
			IStaticActor staticActor2 = _0024ahD(item3.Key);
			if (staticActor2 != null && item3.Value != staticActor2._0024GfC())
			{
				_0024ENB(item3.Key);
			}
		}
	}

	private void _0024ynB()
	{
		m_killEffectId2CharIdSet.Clear();
		foreach (IStaticActor item in _0024AhD())
		{
			int num = item._0024seC();
			if (num != 0)
			{
				if (m_killEffectId2CharIdSet.ContainsKey(num))
				{
					m_killEffectId2CharIdSet.get_Item(num).Add(item._0024QeC());
					continue;
				}
				m_killEffectId2CharIdSet.set_Item(num, new HashSet<int> { item._0024QeC() });
			}
		}
	}

	public bool _0024YnB(int _1, List<BagItem> _1, out int _1)
	{
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024HGd(out _1))
		{
			return false;
		}
		if (_1 == null || _1.Count == 0)
		{
			_1 = 3233;
			return false;
		}
		_1 = BagItemHelper._0024NKB(_1);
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
			if (!m_compBagBase._0024ycD(item.m_type, item.m_itemId, item.m_count))
			{
				_1 = 3002;
				return false;
			}
		}
		return true;
	}

	public void _0024chD(int _1, int _1, GameFunctionType _1)
	{
		_0024ahD(_1)?._0024AGd(_1, _1);
	}

	public IEnumerable<CharacterInfo> _0024ChD()
	{
		return m_dcBase._0024dOe();
	}

	public bool _0024dhD(int _1, out int _1)
	{
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024DGd(out _1))
		{
			return false;
		}
		IEnumerable<ItemInfo> enumerable = _0024znB(_1);
		if (!m_compBagBase._0024ucD(enumerable))
		{
			_1 = 3203;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024DhD(int _1, out int _1)
	{
		if (!_0024dhD(_1, out _1))
		{
			return false;
		}
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		IEnumerable<ItemInfo> enumerable = _0024znB(_1);
		List<CharacterFetterInfo> list = _0024FNB(_1);
		if (!staticActor._0024eGd(out _1))
		{
			return false;
		}
		m_compBagBase._0024rcD(enumerable, GameFunctionType.GameFunctionType_CharacterStarUp);
		List<CharacterFetterInfo> list2 = _0024FNB(_1);
		_0024GNB(_1, list, list2);
		return true;
	}

	protected IEnumerable<ItemInfo> _0024znB(int _1)
	{
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor == null)
		{
			return EnumerableEmptyRefs.EmptyItemInfos;
		}
		List<ItemInfo> list = new List<ItemInfo>();
		ItemInfo itemInfo = staticActor._0024EGd();
		list.Add(itemInfo);
		if (m_compBagBase._0024UcD(itemInfo))
		{
			return list;
		}
		if (staticActor._0024reC() != Rarity.Rarity_SSR)
		{
			return list;
		}
		if (ComponentConstDefine.Character.LeadingRole.Contains(staticActor._0024QeC()))
		{
			return list;
		}
		int num = 0;
		int count = itemInfo.Count;
		BagItem bagItem = m_compBagBase._0024KcD<BagItem>(itemInfo.ItemType, itemInfo.ItemId);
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

	public int _0024ehD()
	{
		IEnumerable<BagItem> enumerable = m_compBagBase._0024ncD<BagItem>(ItemFunType.ItemFunType_InnerPowerPoint);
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

	public bool _0024EhD(int _1, InnerPowerBranch _1, out int _1)
	{
		if (!_0024WnB(_1, out var _2, out _1))
		{
			return false;
		}
		int num = _0024ehD();
		int num2 = _2._0024whd();
		int num3 = _2._0024Vhd(_1);
		int num4 = m_compBagBase._0024fdD(_1);
		if (num + num2 + num4 < num3)
		{
			_1 = 3224;
			return false;
		}
		if (!_2._0024uhd(_1, out _1))
		{
			return false;
		}
		IEnumerable<ItemInfo> enumerable = _2._0024vhd(_1);
		if (!m_compBagBase._0024ucD(enumerable))
		{
			_1 = 3002;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024fhD(int _1, int _1, InnerPowerBranch _1, out int _1)
	{
		if (!_0024WnB(_1, out var actor, out _1))
		{
			return false;
		}
		ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = actor._0024Thd(_1);
		if (configDataInnerPowerUnitInfo == null)
		{
			_1 = int.MinValue;
			return false;
		}
		int iD = configDataInnerPowerUnitInfo.ID;
		List<int> list = actor._0024Xhd(_1, _1);
		if (!list.Any())
		{
			_1 = int.MinValue;
			return false;
		}
		int num = _0024ehD();
		int num2 = actor._0024whd();
		int needPointCount = 0;
		int num3 = m_compBagBase._0024fdD(_1);
		list.ForEach((int num4) =>
		{
			needPointCount += actor._0024xhd(num4);
		});
		if (num + num2 + num3 < needPointCount)
		{
			_1 = 3224;
			return false;
		}
		foreach (int item in list)
		{
			if (!actor._0024uhd(_1, out _1, item))
			{
				return false;
			}
		}
		if ((from anon in _0024GhD(_1, _1, iD, _1).Select((KeyValuePair<int, int> keyValuePair2) =>
			{
				IConfigDataLoader instance = ConfigDataLoader.Instance;
				KeyValuePair<int, int> keyValuePair = keyValuePair2;
				return new
				{
					_1 = keyValuePair2,
					_1 = instance.GetConfigDataItemInfo(keyValuePair.Key)
				};
			})
			where !m_compBagBase._0024ycD(anon.itemConf.ItemType, anon.itemConf.ID, anon.pair.Value)
			select anon.pair).Any())
		{
			_1 = 3002;
			return false;
		}
		_1 = 0;
		return true;
	}

	public virtual bool _0024FhD(int _1, InnerPowerBranch _1, out int _1)
	{
		if (!_0024EhD(_1, _1, out _1))
		{
			return false;
		}
		return _0024mNB(_1, _1, out _1);
	}

	public void _0024ghD(int _1, InnerPowerBranch _1, int _1, bool _1 = false)
	{
		int unusedErrCode;
		_0024ahD(_1)._0024Xhd(_1, _1).ForEach(delegate
		{
			_0024mNB(_1, _1, out unusedErrCode, _1);
		});
	}

	public Dictionary<int, int> _0024GhD(int _1, InnerPowerBranch _1, int _1, int _1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		IStaticActor actor = _0024ahD(_1);
		List<int> source = actor._0024Xhd(_1, _1);
		List<ItemInfo> list = new List<ItemInfo>();
		foreach (IEnumerable<ItemInfo> item in source.Select((int num) => actor._0024vhd(_1, num)))
		{
			list.AddRange(item);
		}
		foreach (ItemInfo item2 in BagItemHelper._0024qKB(list))
		{
			m_compBagBase._0024vcD<BagItem>(item2.ItemType, item2.ItemId);
			dictionary.Add(item2.ItemId, item2.Count);
		}
		return dictionary;
	}

	public bool _0024hhD(int _1, int _1, out int _1)
	{
		if (!_0024WnB(_1, out var _2, out _1))
		{
			return false;
		}
		if (!_2._0024HCC(_1, out _1))
		{
			return false;
		}
		ConfigDataCharacterReInforceInfo configDataCharacterReInforceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(_1);
		int num = m_compBagBase._0024jdD();
		foreach (ItemInfo unlockNeedItem in configDataCharacterReInforceInfo.UnlockNeedItems)
		{
			if (unlockNeedItem.ItemId != num)
			{
				if (!m_compBagBase._0024UcD(unlockNeedItem))
				{
					_1 = 3002;
					return false;
				}
				continue;
			}
			int num2 = m_compBagBase._0024IdD(_1);
			int num3 = m_compBagBase._0024KcD<BagItem>(unlockNeedItem.ItemType, unlockNeedItem.ItemId)?.m_count ?? 0;
			if (num2 + num3 < unlockNeedItem.Count)
			{
				_1 = 3002;
				return false;
			}
		}
		return true;
	}

	public bool _0024HhD(int _1, int _1, out int _1)
	{
		if (!_0024hhD(_1, _1, out _1))
		{
			return false;
		}
		_0024ahD(_1)._0024iCC(_1);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.ReInforceUnlock, _1, _1);
		m_compEventPipeBase._0024AnD(gameEventDefault);
		ConfigDataCharacterReInforceInfo configDataCharacterReInforceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(_1);
		if (configDataCharacterReInforceInfo != null)
		{
			int num = m_compBagBase._0024jdD();
			foreach (ItemInfo unlockNeedItem in configDataCharacterReInforceInfo.UnlockNeedItems)
			{
				string text = _1.ToString() ?? "";
				if (unlockNeedItem.ItemId != num)
				{
					m_compBagBase._0024qcD(unlockNeedItem, GameFunctionType.GameFunctionType_ReInforceSystem, text);
					continue;
				}
				int num2 = m_compBagBase._0024IdD(_1);
				if (unlockNeedItem.Count > num2)
				{
					m_compBagBase._0024JdD(_1, num2, GameFunctionType.GameFunctionType_ReInforceSystem, text);
					m_compBagBase._0024ocD(unlockNeedItem.ItemType, unlockNeedItem.ItemId, unlockNeedItem.Count - num2, GameFunctionType.GameFunctionType_ReInforceSystem, text);
					_0024oNB(_1, unlockNeedItem.Count - num2);
				}
				else
				{
					m_compBagBase._0024JdD(_1, unlockNeedItem.Count, GameFunctionType.GameFunctionType_ReInforceSystem, text);
				}
			}
		}
		return true;
	}

	public bool _0024ihD(int _1, int _1)
	{
		return _0024ahD(_1)?._0024ICC().Contains(_1) ?? false;
	}

	public bool _0024IhD(CharacterInfo _1, GameFunctionType _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (m_dcBase._0024bOe(_1.CharId) != null)
		{
			return false;
		}
		List<CharacterFetterInfo> list = _0024FNB(_1.CharId);
		m_dcBase._0024EOe(_1);
		if (!m_charId2Actors.TryGetValue(_1.CharId, out var value))
		{
			value = _0024ZGD(_1.CharId);
			if (value == null)
			{
				_0024MPB("CreateStaticActor failed charId:" + _1.CharId);
				return false;
			}
			m_charId2Actors.Add(_1.CharId, value);
			_0024QNB(value);
		}
		_0024ZnB(_1.CharId);
		_0024aNB(_1.CharId);
		List<CharacterFetterInfo> list2 = _0024FNB(_1.CharId);
		_0024GNB(_1.CharId, list, list2);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharacterAdd, _1.CharId);
		m_compPipeBase._0024AnD(gameEventDefault);
		m_operatorLog.OutputCharLevelUp(_1.CharId, HeroLevelAction.HeroLevelAction_Get, _1, 1, 1);
		_0024JNB(_1.CharId, 1);
		return true;
	}

	private void _0024ZnB(int _1)
	{
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor == null)
		{
			return;
		}
		IEnumerable<BagItem> enumerable = m_compBagBase._0024LcD<BagItem>(ItemType.ItemType_CharacterSkin);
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
					staticActor._0024JGd(configDataCharacterShowInfo.ID);
					m_compBagBase._0024QcD(item, GameFunctionType.GameFunctionType_None);
				}
			}
		}
	}

	private void _0024aNB(int _1)
	{
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor == null)
		{
			return;
		}
		IEnumerable<BagItem> enumerable = m_compBagBase._0024LcD<BagItem>(ItemType.ItemType_SkillEffect);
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
					staticActor._0024kGd(configDataCharacterSkillEffectInfo.ID);
					m_compBagBase._0024QcD(item, GameFunctionType.GameFunctionType_None);
				}
			}
		}
	}

	private void _0024ANB(CharacterInfo _1)
	{
		if (_1 != null)
		{
			int charId = _1.CharId;
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharacterUpdate, charId);
			m_compPipeBase._0024AnD(gameEventDefault);
			m_dcBase._0024DOe(_1);
		}
	}

	public List<IStaticActor> _0024jhD(int _1)
	{
		return _0024HNB((IStaticActor staticActor, IStaticActor staticActor2) => (staticActor._0024fbC() > staticActor2._0024fbC()) ? 1 : (-1), _1);
	}

	public int _0024JhD(int _1)
	{
		ConfigDataCharacterStarGrowInfo configDataCharacterStarGrowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(_1);
		if (configDataCharacterStarGrowInfo == null)
		{
			return int.MaxValue;
		}
		int num = 1;
		int num2 = 0;
		IStaticActor staticActor = _0024ahD(_1);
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
			num = staticActor._0024FbC();
		}
		if (num <= 0)
		{
			_0024MPB("user:{0} character:{1} star less zero!", m_compBasicBase._0024PeD(), _1);
			return int.MaxValue;
		}
		for (int i = num - 1; i < configDataCharacterStarGrowInfo.UpStarCounts.Count; i++)
		{
			num2 += configDataCharacterStarGrowInfo.UpStarCounts.get_Item(i);
		}
		return num2;
	}

	public bool _0024khD(int _1, int _1, out int _1)
	{
		_1 = 0;
		ConfigDataShenlinjindanInfo configDataShenlinjindanInfo = ConfigDataLoader.Instance.GetConfigDataShenlinjindanInfo(_1);
		if (configDataShenlinjindanInfo == null)
		{
			_1 = 3022;
			return false;
		}
		if (!_0024WnB(_1, out var _2, out _1))
		{
			return false;
		}
		if (!_2._0024jHd(configDataShenlinjindanInfo, out _1))
		{
			return false;
		}
		if (!_2._0024JHd(configDataShenlinjindanInfo))
		{
			_1 = 3025;
			return false;
		}
		return true;
	}

	public bool _0024KhD(int _1, ConfigDataShenlinjindanInfo _1, out int _1)
	{
		_1 = 0;
		if (!_0024WnB(_1, out var _2, out _1))
		{
			_0024MPB("UseShenlinjindan failed, StaticActor not found, CharId={0}", _1);
			return false;
		}
		_2._0024IHd(_1);
		return true;
	}

	public bool _0024lhD(int _1, out int _1)
	{
		_1 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(_1) == null)
		{
			_1 = 3619;
			return false;
		}
		if (!m_dcBase._0024mOe(_1))
		{
			_1 = 3622;
			return false;
		}
		return true;
	}

	public bool _0024LhD(int _1, out int _1)
	{
		_1 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(_1) == null)
		{
			_1 = 3619;
			return false;
		}
		if (!m_dcBase._0024MOe(_1))
		{
			_1 = 3621;
			return false;
		}
		return true;
	}

	public IEnumerable<int> _0024mhD()
	{
		return m_dcBase._0024nOe();
	}

	public bool _0024MhD(int _1)
	{
		IEnumerable<IStaticActor> enumerable = _0024AhD();
		if (enumerable != null)
		{
			foreach (IStaticActor item in enumerable)
			{
				if (item != null && item._0024jGd().Contains(_1))
				{
					return true;
				}
			}
		}
		IEnumerable<BagItem> enumerable2 = m_compBagBase._0024LcD<BagItem>(ItemType.ItemType_CharacterSkin);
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

	public bool _0024nhD(int _1)
	{
		return _0024AhD().Any((IStaticActor staticActor) => staticActor._0024jGd().Contains(_1));
	}

	public bool _0024NhD(int _1, int _1, out int _1)
	{
		if (_0024ahD(_1) == null)
		{
			_1 = 3200;
			return false;
		}
		if (_0024nhD(_1))
		{
			_1 = 3237;
			return false;
		}
		int num = _0024oGb._0024xuD();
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
		if (!m_compBagBase._0024ycD(ItemType.ItemType_Item, configDataCharacterSkinInfo.UnlockItemId, 1))
		{
			_1 = 3002;
			return false;
		}
		int mainSkinIdInGroup = ConfigDataLoader.Instance.GetMainSkinIdInGroup(_1);
		if (!_0024nhD(mainSkinIdInGroup))
		{
			_1 = 3240;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024ohD(int _1, out int _1, out int _1)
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
			BagItem bagItem = m_compBagBase._0024KcD<BagItem>(ItemType.ItemType_Item, _1);
			if (bagItem != null)
			{
				_1 = bagItem.m_count;
			}
		}
	}

	public IStaticActorPool _0024OhD(int _1, int _1, BattleType _1 = BattleType.BattleType_None)
	{
		if (BattleStaticVar.mainBattle != null && BattleStaticVar.mainBattle._0024Qzc() == BattleType.BattleType_GMTest)
		{
			BattleTeamBase hostTeam = BattleStaticVar.hostTeam;
			if (hostTeam != null)
			{
				EquipSeparatorType equipSeparatorType = EquipSeparatorType.EquipSeparatorType_Unknow;
				if (hostTeam._0024QHA() == BattleCamp.Attack)
				{
					equipSeparatorType = EquipSeparatorType.EquipSeparatorType_PVPTestAttack;
				}
				else if (hostTeam._0024QHA() == BattleCamp.Defend)
				{
					equipSeparatorType = EquipSeparatorType.EquipSeparatorType_PVPTestDefend;
				}
				List<int> list = (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataCharacterBaseInfo()
					select keyValuePair.Key).ToList();
				EquipSeparatorStaticActorPool equipSeparatorStaticActorPool = new EquipSeparatorStaticActorPool(_0024OGb, this, equipSeparatorType, list);
				if (equipSeparatorStaticActorPool._0024Lld().Count() > 0)
				{
					return equipSeparatorStaticActorPool;
				}
			}
		}
		if (_1 == BattleType.BattleType_None)
		{
			_1 = m_compBattleBase._0024gfd();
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
			IClimbTowerGame climbTowerGame = m_compClimbTowerBase._0024OID(value.ID);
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
				return new EquipSeparatorStaticActorPool(_0024OGb, this, param, list4);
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
				return new PVPStaticActorPool(_0024OGb, this, _1, list2);
			}
			break;
		}
		case StaticActorPoolType.StaticActorPoolType_Mercenary:
		{
			int num2 = _0024djd();
			if (_1 > 0)
			{
				num2 = _1;
			}
			return new MercenaryStaticActorPool(num2, staticActorPoolInfo.FilterParams);
		}
		case StaticActorPoolType.StaticActorPoolType_Union:
			return new UnionStaticActorPool(this, staticActorPoolInfo.FilterParams, _1);
		case StaticActorPoolType.StaticActorPoolType_FengShen:
			return new FengShenStaticActorPool(_0024pGb);
		case StaticActorPoolType.StaticActorPoolType_RiftLevelMercenary:
		{
			int num5 = 0;
			if (m_compBattleBase._0024gfd() == BattleType.BattleType_Rift)
			{
				num5 = m_compBattleBase._0024Gfd(2);
			}
			int num6 = _0024djd();
			if (_1 > 0)
			{
				num6 = _1;
			}
			return new RiftLevelMercenaryStaticActorPool(num6, num5);
		}
		case StaticActorPoolType.StaticActorPoolType_BotGame:
			return new BotGameStaticActorPool(_0024PGb, staticActorPoolInfo.Param1);
		case StaticActorPoolType.StaticActorPoolType_BotGameReward:
			return new BotGameRewardStaticActorPool(this, _0024PGb, staticActorPoolInfo.Param1);
		case StaticActorPoolType.StaticActorPoolType_SwordCompetitionMercenary:
		{
			int num3 = 0;
			if (m_compBattleBase._0024gfd() == BattleType.BattleType_YiJianLu)
			{
				num3 = m_compBattleBase._0024Gfd(2);
			}
			int num4 = _0024djd();
			if (_1 > 0)
			{
				num4 = _1;
			}
			return new SwordLevelMercenaryStaticActorPool(num4, num3);
		}
		case StaticActorPoolType.StaticActorPoolType_SkillEffectMercenary:
		{
			int num = _0024djd();
			if (_1 > 0)
			{
				num = _1;
			}
			return new SkillEffectMercenaryStaticActorPool(_0024kPB(), num, staticActorPoolInfo.FilterParams);
		}
		default:
			throw new ArgumentOutOfRangeException();
		}
		throw new NotImplementedException();
	}

	public bool _0024phD(int _1)
	{
		IStaticActorPool staticActorPool = _0024OhD(_1, 0);
		if (staticActorPool != null)
		{
			if (!staticActorPool._0024mld(StaticActorPoolType.StaticActorPoolType_RiftLevelMercenary) && !staticActorPool._0024mld(StaticActorPoolType.StaticActorPoolType_SwordCompetitionMercenary))
			{
				return staticActorPool._0024mld(StaticActorPoolType.StaticActorPoolType_Mercenary);
			}
			return true;
		}
		return false;
	}

	public int _0024PhD(int _1)
	{
		return m_dcBase._0024bOe(_1).BattlePower;
	}

	public int _0024qhD()
	{
		return m_dcBase._0024hOe();
	}

	public int _0024QhD()
	{
		return m_dcBase._0024IOe();
	}

	public int _0024rhD()
	{
		return m_dcBase._0024JOe();
	}

	public int _0024RhD()
	{
		return m_dcBase._0024KOe();
	}

	public int _0024shD()
	{
		return m_dcBase._0024LOe();
	}

	public List<IStaticActor> _0024ShD(int _1)
	{
		return _0024HNB((IStaticActor staticActor, IStaticActor staticActor2) => staticActor._0024GfC() - staticActor2._0024GfC(), _1);
	}

	public bool _0024thD(int _1, int _1, out int _1)
	{
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024jGd().Contains(_1))
		{
			_1 = 3227;
			return false;
		}
		int num = staticActor._0024ReC();
		if (!staticActor._0024IGd(_1, out _1))
		{
			return false;
		}
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharSkinChange, _1, _1);
		m_compPipeBase._0024AnD(gameEventDefault);
		m_operatorLog.OutputHeroSkinOperateLog(_1, num, staticActor._0024ReC());
		_1 = 0;
		return true;
	}

	public bool _0024ThD(int _1, int _1, out int _1)
	{
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (_1 != 0 && !staticActor._0024KGd().Contains(_1))
		{
			_1 = 3245;
			return false;
		}
		staticActor._0024SeC();
		if (!staticActor._0024LGd(_1, out _1))
		{
			return false;
		}
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharSkillEffectChange, _1, _1);
		m_compPipeBase._0024AnD(gameEventDefault);
		_1 = 0;
		return true;
	}

	public HashSet<int> _0024uhD(int _1)
	{
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor == null)
		{
			return new HashSet<int>();
		}
		return staticActor._0024KGd();
	}

	private int _0024bNB(int _1)
	{
		List<IStaticActor> list = _0024ShD(_1);
		int battlePower = 0;
		list.ForEach((IStaticActor staticActor) =>
		{
			battlePower += staticActor._0024GfC();
		});
		return battlePower;
	}

	private void _0024BNB()
	{
		if (_0024dNB())
		{
			int num = _0024bNB(5);
			m_dcBase._0024iOe(num);
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.TopFiveBattlePowerUpdate);
			m_compPipeBase._0024AnD(gameEventDefault);
		}
	}

	private void _0024cNB()
	{
		if (_0024DNB())
		{
			int num = _0024bNB(15);
			m_dcBase._0024jOe(num);
			GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.TopFifteenBattlePowerUpdate);
			m_compPipeBase._0024AnD(gameEventDefault);
		}
	}

	private void _0024CNB()
	{
		if (_0024eNB())
		{
			IStaticActor staticActor = _0024ShD(1).FirstOrDefault();
			if (staticActor != null)
			{
				int num = staticActor._0024QeC();
				int num2 = _0024bNB(1);
				m_dcBase._0024lOe(num2);
				m_dcBase._0024kOe(num);
				GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.ChampionCharBattlePowerUpdate);
				m_compPipeBase._0024AnD(gameEventDefault);
			}
		}
	}

	private bool _0024dNB()
	{
		int num = _0024QhD();
		return _0024bNB(5) != num;
	}

	private bool _0024DNB()
	{
		int num = _0024rhD();
		return _0024bNB(15) != num;
	}

	private bool _0024eNB()
	{
		int num = _0024shD();
		return _0024bNB(1) != num;
	}

	private void _0024ENB(int _1)
	{
		_0024INB(_1);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.CharacterBattlePowerUp, _1);
		m_compPipeBase._0024AnD(gameEventDefault);
	}

	private void _0024fNB(int _1, int _1)
	{
		m_compPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.CharAddSkin, _1, _1));
	}

	public CharacterFetterInfo _0024UhD(int _1)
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
					CharacterInfo characterInfo2 = _0024yGD(character);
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
					CharacterInfo characterInfo = _0024yGD(character2);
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

	public List<CharacterFetterInfo> _0024vhD()
	{
		List<CharacterFetterInfo> list = new List<CharacterFetterInfo>();
		foreach (KeyValuePair<int, ConfigDataCharacterFettersGroupInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterFettersGroupInfo())
		{
			int iD = item.Value.ID;
			CharacterFetterInfo characterFetterInfo = _0024UhD(iD);
			if (characterFetterInfo.StarIndex >= 0 || characterFetterInfo.StargazingIndex >= 0)
			{
				list.Add(characterFetterInfo);
			}
		}
		return list;
	}

	protected List<CharacterFetterInfo> _0024FNB(int _1)
	{
		List<CharacterFetterInfo> list = new List<CharacterFetterInfo>();
		foreach (ConfigDataCharacterFettersGroupInfo characterFetterGroup in ConfigDataLoader.Instance.GetCharacterFetterGroups(_1))
		{
			CharacterFetterInfo characterFetterInfo = _0024UhD(characterFetterGroup.ID);
			if (characterFetterInfo.StarIndex >= 0 || characterFetterInfo.StargazingIndex >= 0)
			{
				list.Add(characterFetterInfo);
			}
		}
		return list;
	}

	protected void _0024gNB(int _1)
	{
		foreach (CharacterFetterInfo item in _0024FNB(_1))
		{
			if (item.StarIndex >= 0)
			{
				foreach (IStaticActor item2 in _0024AhD())
				{
					item2._0024shd(item.FetterGroupId, FettersConditionType.FettersConditionType_Star, item.StarIndex);
				}
			}
			if (item.StargazingIndex < 0)
			{
				continue;
			}
			foreach (IStaticActor item3 in _0024AhD())
			{
				item3._0024shd(item.FetterGroupId, FettersConditionType.FettersConditionType_StargazingLevel, item.StargazingIndex);
			}
		}
	}

	protected void _0024GNB(int _1, List<CharacterFetterInfo> _1, List<CharacterFetterInfo> _1)
	{
		foreach (CharacterFetterInfo item in _1)
		{
			int fetterGroupId = item.FetterGroupId;
			CharacterFetterInfo characterFetterInfo = _1.Find((CharacterFetterInfo characterFetterInfo2) => characterFetterInfo2.FetterGroupId == fetterGroupId);
			if (characterFetterInfo == null)
			{
				if (item.StarIndex >= 0)
				{
					_0024hNB(fetterGroupId, FettersConditionType.FettersConditionType_Star, -1, item.StarIndex);
				}
				if (item.StargazingIndex >= 0)
				{
					_0024hNB(fetterGroupId, FettersConditionType.FettersConditionType_StargazingLevel, -1, item.StargazingIndex);
				}
			}
			else
			{
				if (item.StarIndex > characterFetterInfo.StarIndex)
				{
					_0024hNB(fetterGroupId, FettersConditionType.FettersConditionType_Star, characterFetterInfo.StarIndex, item.StarIndex);
				}
				if (item.StargazingIndex > characterFetterInfo.StargazingIndex)
				{
					_0024hNB(fetterGroupId, FettersConditionType.FettersConditionType_StargazingLevel, characterFetterInfo.StargazingIndex, item.StargazingIndex);
				}
			}
		}
	}

	protected void _0024hNB(int _1, FettersConditionType _1, int _1, int _1)
	{
		foreach (IStaticActor item in _0024AhD())
		{
			item._0024shd(_1, _1, _1);
		}
		m_compPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.CharacterFetterGroupUp, _1, (int)_1, _1, _1));
		_0024lPB($"OnFetterGroupChange,FetterGroupId:{_1} ConditionType:{_1} OldIndex:{_1} NewIndex:{_1}");
	}

	protected List<IStaticActor> _0024HNB(Comparison<IStaticActor> _1, int _1)
	{
		List<IStaticActor> list = _0024iNB(_1);
		if (list.Count <= _1)
		{
			return list;
		}
		return list.GetRange(0, _1);
	}

	protected List<IStaticActor> _0024iNB(Comparison<IStaticActor> _1)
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

	public bool _0024VhD(int _1, out int _1)
	{
		if (m_dcBase._0024bOe(_1) != null)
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
		if (!m_compBagBase._0024ycD(ItemType.ItemType_CharacterFragment, configDataCharacterStarGrowInfo.ComposeAndUpStarItemId, configDataCharacterStarGrowInfo.ComposeCount))
		{
			_1 = 3204;
			return false;
		}
		_1 = 0;
		return true;
	}

	public virtual bool _0024whD(int _1, out int _1)
	{
		if (!_0024VhD(_1, out _1))
		{
			return false;
		}
		ConfigDataCharacterStarGrowInfo configDataCharacterStarGrowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(_1);
		m_compBagBase._0024ocD(ItemType.ItemType_CharacterFragment, configDataCharacterStarGrowInfo.ComposeAndUpStarItemId, configDataCharacterStarGrowInfo.ComposeCount, GameFunctionType.GameFunctionType_CharacterCompose);
		CharacterInfo characterInfo = CharacterInfo._0024Igb(configDataCharacterStarGrowInfo.ID);
		_0024IhD(characterInfo, GameFunctionType.GameFunctionType_CharacterCompose);
		return true;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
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
			if (!_0024jNB(gameEventDefault3))
			{
				_0024INB(gameEventDefault3.m_p1);
			}
			break;
		}
		case GameEventIdDefine.CharacterLevelUp:
		{
			GameEventDefault gameEventDefault2 = _1 as GameEventDefault;
			if (!_0024jNB(gameEventDefault2))
			{
				_0024iPd(gameEventDefault2.m_p1, gameEventDefault2.m_p2);
			}
			break;
		}
		case GameEventIdDefine.StarShiftCharacterLevelUp:
			_0024rNB(_1 as GameEventDefault);
			break;
		case GameEventIdDefine.BattleStatistics:
			_0024RNB(_1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.CharacterStarUp:
		{
			GameEventDefault gameEventDefault = _1 as GameEventDefault;
			_0024LoB(gameEventDefault.m_p1);
			break;
		}
		}
	}

	private void _0024INB(int _1)
	{
		if (_0024ahD(_1) == null)
		{
			return;
		}
		int num = 0;
		foreach (IStaticActor item in _0024AhD())
		{
			num += item._0024GfC();
		}
		m_dcBase._0024HOe(num);
		_0024BNB();
		_0024cNB();
		_0024CNB();
	}

	protected bool _0024jNB(GameEvent _1)
	{
		if (_1 == null)
		{
			_0024MPB("事件类型不是GameEventDefault类型");
			return true;
		}
		return false;
	}

	protected virtual void _0024iPd(int _1, int _1)
	{
		_0024JNB(_1, _1);
	}

	protected void _0024JNB(int _1, int _1)
	{
		int num = ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(_1 - 1)?.InnerPowerPoint ?? 0;
		ConfigDataCharacterLevelInfo configDataCharacterLevelInfo = ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(_1);
		int num2 = configDataCharacterLevelInfo.InnerPowerPoint - num;
		if (num2 > 0)
		{
			m_operatorLog.OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_InnerPowerPoint, num2, configDataCharacterLevelInfo.InnerPowerPoint, GameFunctionType.GameFunctionType_CharacterLevelUp, _1.ToString());
		}
	}

	protected bool _0024kNB(int _1, int _1)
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
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor == null)
		{
			return false;
		}
		int startGradeId = staticActor._0024fid().Config.StartGradeId;
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = ConfigDataLoader.Instance.GetConfigDataWeaponGradeInfo(startGradeId);
		if (configDataWeaponGradeInfo == null || configDataWeaponGradeInfo.NeedRecipeId == 0)
		{
			return false;
		}
		BagItem bagItem = m_compBagBase._0024KcD<BagItem>(ItemType.ItemType_WeaponRecipe, configDataWeaponGradeInfo.NeedRecipeId);
		if (bagItem != null && bagItem.m_count >= 1)
		{
			return false;
		}
		if (staticActor._0024wDC() > 1)
		{
			return false;
		}
		return true;
	}

	private void _0024KNB()
	{
		m_compBagBase._0024cCD();
		foreach (CharacterInfo item in m_dcBase._0024dOe())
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
					m_compBagBase._0024XCD(num, item.CharId);
				}
			}
		}
	}

	private void _0024lNB()
	{
		m_compBagBase._0024CCD();
		foreach (CharacterInfo item in m_dcBase._0024dOe())
		{
			if (item.EquipInfos == null)
			{
				continue;
			}
			foreach (KeyValuePair<CharacterEquipType, CharacterEquipInfo> equipInfo in item.EquipInfos)
			{
				if (equipInfo.Value != null && equipInfo.Value.ScrollInstanceId != 0L)
				{
					m_compBagBase._0024wcD(equipInfo.Value.ScrollInstanceId, item.CharId);
				}
			}
		}
	}

	private void _0024LNB()
	{
		foreach (KeyValuePair<int, ConfigDataCharacterSkinInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterSkinInfo())
		{
			if (item.Value.IsAssetReplace)
			{
				int key = item.Key;
				if (!_0024MhD(key))
				{
					_0024lhD(key, out var _);
				}
			}
		}
	}

	private bool _0024mNB(int _1, InnerPowerBranch _1, out int _1, bool _1 = false)
	{
		IStaticActor staticActor = _0024ahD(_1);
		int num = staticActor._0024thd(_1) + 1;
		int num2 = 0;
		int num3 = 0;
		if (!_1)
		{
			int num4 = staticActor._0024whd();
			num3 = staticActor._0024Vhd(_1);
			IEnumerable<ItemInfo> enumerable = staticActor._0024vhd(_1);
			m_compBagBase._0024rcD(enumerable, GameFunctionType.GameFunctionType_InnerPower);
			num2 = num3 - num4;
			if (num2 > 0)
			{
				string text = $"{_1}_{(int)_1}_{num}";
				int num5 = m_compBagBase._0024fdD(_1);
				int num6 = 0;
				if (num3 > num4 && num5 > 0)
				{
					num6 = Math.Min(num3 - num4, num5);
					m_compBagBase._0024FdD(_1, num6, GameFunctionType.GameFunctionType_InnerPower, text);
				}
				int num7 = num2 - num6;
				if (num7 > 0)
				{
					_0024MNB(_1, num7);
					foreach (BagItem item in m_compBagBase._0024ncD<BagItem>(ItemFunType.ItemFunType_InnerPowerPoint))
					{
						int num8 = Math.Min(num7, item.m_count);
						m_compBagBase._0024ocD(item.m_type, item.m_itemId, num8, GameFunctionType.GameFunctionType_InnerPower, text);
						num7 -= num8;
						if (num7 <= 0)
						{
							break;
						}
					}
				}
			}
		}
		if (!staticActor._0024Uhd(_1, out _1))
		{
			return false;
		}
		m_operatorLog.OutputCharInnerPower(_1, staticActor._0024fbC(), staticActor._0024FbC(), _1, num);
		if (!_1)
		{
			int num9 = Math.Max(0, num2);
			int num10 = num3 - num9;
			if (num10 > 0)
			{
				m_operatorLog.OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_InnerPowerPoint, -num10, staticActor._0024whd(), GameFunctionType.GameFunctionType_InnerPower, _1.ToString());
			}
		}
		return true;
	}

	public IEnumerable<int> _0024WhD()
	{
		return m_dcBase._0024NOe();
	}

	public bool _0024xhD(int _1)
	{
		return m_dcBase._0024oOe(_1);
	}

	public bool _0024XhD(int _1)
	{
		return m_dcBase._0024OOe(_1);
	}

	public bool _0024yhD(int _1, int _1, bool _1, out int _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		_1 = 0;
		if ((m_compOperationalActivityBase._0024CTD(OperationalActivityType.OperationalActivityType_CharacterExclusiveMaterialExchange, ActivtyOpenLimitFlag.InOperation) == null) & _1)
		{
			_1 = 6907;
			return false;
		}
		if (_0024ahD(_1) == null)
		{
			_1 = int.MinValue;
			return false;
		}
		CharacterExclusiveMaterialExchangeInfo characterExclusiveMaterialExchangeInfo = m_dcBase._0024pOe(_1);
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
		BagItem bagItem = m_compBagBase._0024KcD<BagItem>(ItemType.ItemType_Material, _1);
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

	public void _0024YhD(int _1, int _1, int _1)
	{
		if (_1 <= 0)
		{
			return;
		}
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(_1);
		if (m_dcBase._0024pOe(_1) != null)
		{
			GameFunctionType gameFunctionType = GameFunctionType.GameFunctionType_CharacterExclusiveMaterialExchange;
			m_compBagBase._0024ocD(ItemType.ItemType_Material, _1, _1, gameFunctionType);
			if (configDataCharacterExclusiveMaterialInfo.InnerPowerMaterialId.Contains(_1))
			{
				int num = m_compBagBase._0024gpd();
				m_compBagBase._0024NcD(ItemType.ItemType_Item, num, _1, gameFunctionType);
				_0024MNB(_1, -_1);
			}
			if (configDataCharacterExclusiveMaterialInfo.DivineWeaponMaterialId.Contains(_1))
			{
				int num2 = m_compBagBase._0024GdD();
				m_compBagBase._0024NcD(ItemType.ItemType_Material, num2, _1, gameFunctionType);
				_0024nNB(_1, -_1);
			}
			if (configDataCharacterExclusiveMaterialInfo.InnerForceMaterialId.Contains(_1))
			{
				int num3 = m_compBagBase._0024HdD();
				m_compBagBase._0024NcD(ItemType.ItemType_Material, num3, _1, gameFunctionType);
				_0024NNB(_1, -_1);
			}
			if (configDataCharacterExclusiveMaterialInfo.ArcaneSkillMaterialId.Contains(_1))
			{
				int num4 = m_compBagBase._0024jdD();
				m_compBagBase._0024NcD(ItemType.ItemType_Material, num4, _1, gameFunctionType);
				_0024oNB(_1, -_1);
			}
			if (configDataCharacterExclusiveMaterialInfo.StarCrystalAttackSSR.Contains(_1))
			{
				int num5 = m_compBagBase._0024LdD();
				m_compBagBase._0024NcD(ItemType.ItemType_Material, num5, _1, gameFunctionType);
				_0024pNB(_1, -_1);
			}
			if (configDataCharacterExclusiveMaterialInfo.StarCrystalDefendSSR.Contains(_1))
			{
				int num6 = m_compBagBase._0024mdD();
				m_compBagBase._0024NcD(ItemType.ItemType_Material, num6, _1, gameFunctionType);
				_0024PNB(_1, -_1);
			}
			if (configDataCharacterExclusiveMaterialInfo.StarCrystalHpSSR.Contains(_1))
			{
				int num7 = m_compBagBase._0024MdD();
				m_compBagBase._0024NcD(ItemType.ItemType_Material, num7, _1, gameFunctionType);
				_0024qNB(_1, -_1);
			}
		}
	}

	private void _0024MNB(int _1, int _1)
	{
		CharacterExclusiveMaterialExchangeInfo characterExclusiveMaterialExchangeInfo = m_dcBase._0024pOe(_1);
		if (characterExclusiveMaterialExchangeInfo == null)
		{
			characterExclusiveMaterialExchangeInfo = new CharacterExclusiveMaterialExchangeInfo();
			characterExclusiveMaterialExchangeInfo.CharId = _1;
		}
		characterExclusiveMaterialExchangeInfo.InnerPowerMaterialExchangeCount += _1;
		m_dcBase._0024POe(characterExclusiveMaterialExchangeInfo);
	}

	private void _0024nNB(int _1, int _1)
	{
		CharacterExclusiveMaterialExchangeInfo characterExclusiveMaterialExchangeInfo = m_dcBase._0024pOe(_1);
		if (characterExclusiveMaterialExchangeInfo == null)
		{
			characterExclusiveMaterialExchangeInfo = new CharacterExclusiveMaterialExchangeInfo();
			characterExclusiveMaterialExchangeInfo.CharId = _1;
		}
		characterExclusiveMaterialExchangeInfo.DivineWeaponMaterialExchangeCount += _1;
		m_dcBase._0024POe(characterExclusiveMaterialExchangeInfo);
	}

	private void _0024NNB(int _1, int _1)
	{
		CharacterExclusiveMaterialExchangeInfo characterExclusiveMaterialExchangeInfo = m_dcBase._0024pOe(_1);
		if (characterExclusiveMaterialExchangeInfo == null)
		{
			characterExclusiveMaterialExchangeInfo = new CharacterExclusiveMaterialExchangeInfo();
			characterExclusiveMaterialExchangeInfo.CharId = _1;
		}
		characterExclusiveMaterialExchangeInfo.InnerForceMaterialExchangeCount += _1;
		m_dcBase._0024POe(characterExclusiveMaterialExchangeInfo);
	}

	private void _0024oNB(int _1, int _1)
	{
		CharacterExclusiveMaterialExchangeInfo characterExclusiveMaterialExchangeInfo = m_dcBase._0024pOe(_1);
		if (characterExclusiveMaterialExchangeInfo == null)
		{
			characterExclusiveMaterialExchangeInfo = new CharacterExclusiveMaterialExchangeInfo();
			characterExclusiveMaterialExchangeInfo.CharId = _1;
		}
		characterExclusiveMaterialExchangeInfo.ArcaneSkillMaterialExchangeCount += _1;
		m_dcBase._0024POe(characterExclusiveMaterialExchangeInfo);
	}

	protected void _0024ONB(int _1, StarCrystalSlotType _1, int _1)
	{
		switch (_1)
		{
		case StarCrystalSlotType.StarCrystalSlotType_AttackPhysic:
		case StarCrystalSlotType.StarCrystalSlotType_AttackMagic:
			_0024pNB(_1, _1);
			break;
		case StarCrystalSlotType.StarCrystalSlotType_DefendPhysic:
		case StarCrystalSlotType.StarCrystalSlotType_DefendMagic:
			_0024PNB(_1, _1);
			break;
		case StarCrystalSlotType.StarCrystalSlotType_HpPhysic:
		case StarCrystalSlotType.StarCrystalSlotType_HpMagic:
			_0024qNB(_1, _1);
			break;
		}
	}

	private void _0024pNB(int _1, int _1)
	{
		CharacterExclusiveMaterialExchangeInfo characterExclusiveMaterialExchangeInfo = m_dcBase._0024pOe(_1);
		if (characterExclusiveMaterialExchangeInfo == null)
		{
			characterExclusiveMaterialExchangeInfo = new CharacterExclusiveMaterialExchangeInfo();
			characterExclusiveMaterialExchangeInfo.CharId = _1;
		}
		characterExclusiveMaterialExchangeInfo.StarCrystalAttackExchangeCount += _1;
		m_dcBase._0024POe(characterExclusiveMaterialExchangeInfo);
	}

	private void _0024PNB(int _1, int _1)
	{
		CharacterExclusiveMaterialExchangeInfo characterExclusiveMaterialExchangeInfo = m_dcBase._0024pOe(_1);
		if (characterExclusiveMaterialExchangeInfo == null)
		{
			characterExclusiveMaterialExchangeInfo = new CharacterExclusiveMaterialExchangeInfo();
			characterExclusiveMaterialExchangeInfo.CharId = _1;
		}
		characterExclusiveMaterialExchangeInfo.StarCrystalDefendExchangeCount += _1;
		m_dcBase._0024POe(characterExclusiveMaterialExchangeInfo);
	}

	private void _0024qNB(int _1, int _1)
	{
		CharacterExclusiveMaterialExchangeInfo characterExclusiveMaterialExchangeInfo = m_dcBase._0024pOe(_1);
		if (characterExclusiveMaterialExchangeInfo == null)
		{
			characterExclusiveMaterialExchangeInfo = new CharacterExclusiveMaterialExchangeInfo();
			characterExclusiveMaterialExchangeInfo.CharId = _1;
		}
		characterExclusiveMaterialExchangeInfo.StarCrystalHpExchangeCount += _1;
		m_dcBase._0024POe(characterExclusiveMaterialExchangeInfo);
	}

	private void _0024QNB(IStaticActor _1)
	{
	}

	private void _0024rNB(GameEventDefault _1)
	{
		if (_1 == null)
		{
			return;
		}
		int p = _1.m_p1;
		int p2 = _1.m_p2;
		int p3 = _1.m_p3;
		if (!_0024qGb.TryGetValue(p, out var value))
		{
			return;
		}
		foreach (IStaticActor item in value)
		{
			if (item._0024QeC() != p3)
			{
				item._0024CGd(p2, GameFunctionType.GameFunctionType_StarShift);
			}
		}
	}

	private void _0024RNB(ObjectGameEvent _1)
	{
		BattleType battleType = _1._0024zGb<BattleType>(0);
		BattleStatisticsInfo battleStatisticsInfo = _1._0024zGb<BattleStatisticsInfo>(1);
		if (!battleType._0024Eeb())
		{
			return;
		}
		PlayerBattleStatistics playerBattleStatistics = battleStatisticsInfo._0024teb(m_compBasicBase._0024PeD());
		if (playerBattleStatistics == null)
		{
			return;
		}
		foreach (CharacterBattleStatistics chacterBattleStatisticsInfo in playerBattleStatistics.ChacterBattleStatisticsInfos)
		{
			IStaticActor staticActor = _0024ahD(chacterBattleStatisticsInfo.CharId);
			if (staticActor != null)
			{
				int num = staticActor._0024seC();
				if (num != 0)
				{
					int killEnemies = chacterBattleStatisticsInfo.KillEnemies;
					m_dcBase._0024sOe(num, killEnemies);
				}
			}
		}
	}

	public bool _0024zhD(int _1, int _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024ahD(_1);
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
		ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = staticActor._0024Hgd(_1);
		if (iLBStaticActorProcessingAchievement == null)
		{
			_1 = 4405;
			return false;
		}
		if (!iLBStaticActorProcessingAchievement._0024cgd())
		{
			_1 = 4403;
			return false;
		}
		if (iLBStaticActorProcessingAchievement._0024Cgd())
		{
			_1 = 4404;
			return false;
		}
		if (m_compBagBase._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		return true;
	}

	public bool _0024ZhD(int _1, int _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024ahD(_1);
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
		ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = staticActor._0024Hgd(_1);
		if (iLBStaticActorProcessingAchievement == null)
		{
			_1 = 4405;
			return false;
		}
		if (iLBStaticActorProcessingAchievement._0024cgd())
		{
			_1 = 4416;
			return false;
		}
		if (iLBStaticActorProcessingAchievement._0024Cgd())
		{
			_1 = 4404;
			return false;
		}
		if (configDataCharacterAchievementInfo.SkipTicketNum <= 0)
		{
			_1 = 4417;
			return false;
		}
		if (m_compBagBase._0024tcD())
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
		if (!m_compBagBase._0024ycD(configDataItemInfo.ItemType, configDataItemInfo.ID, configDataCharacterAchievementInfo.SkipTicketNum))
		{
			_1 = 4418;
			return false;
		}
		return true;
	}

	protected void _0024sNB(int _1, int _1)
	{
		IStaticActor staticActor = _0024ahD(_1);
		staticActor._0024Igd(_1);
		staticActor._0024ggd(_1);
		ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(_1);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_StarArchTicketId);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataConfigableConstInt);
		string text = $"{_1}_{_1}";
		m_compBagBase._0024ocD(configDataItemInfo.ItemType, configDataItemInfo.ID, configDataCharacterAchievementInfo.SkipTicketNum, GameFunctionType.GameFunctionType_CharacterStargazing, text);
	}

	public bool _0024SNB(int _1, int _1, out int _1)
	{
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!_0024zhD(_1, _1, out _1))
		{
			return false;
		}
		staticActor._0024ggd(_1);
		return true;
	}

	protected virtual void _0024aHD(int _1, int _1)
	{
	}

	protected virtual void _0024AHD(int _1, int _1)
	{
	}

	public bool _0024bHD(int _1, DivineWeaponEnhanceGroupType _1, int _1, out int _1)
	{
		if (!_0024WnB(_1, out var _2, out _1))
		{
			return false;
		}
		if (!_2._0024PGd(_1, _1, out _1))
		{
			return false;
		}
		ConfigDataDivineWeaponEnhanceUnitLevelInfo configDataDivineWeaponEnhanceUnitLevelInfo = _2._0024sGd(_1, _1);
		if (!_0024vNB(_1, configDataDivineWeaponEnhanceUnitLevelInfo.NeedItems, out _1))
		{
			return false;
		}
		return true;
	}

	public bool _0024BHD(int _1, DivineWeaponEnhanceGroupType _1, int _1, out int _1)
	{
		if (!_0024bHD(_1, _1, _1, out _1))
		{
			return false;
		}
		IStaticActor staticActor = _0024ahD(_1);
		ConfigDataDivineWeaponEnhanceUnitLevelInfo configDataDivineWeaponEnhanceUnitLevelInfo = staticActor._0024sGd(_1, _1);
		string text = $"{_1}_{configDataDivineWeaponEnhanceUnitLevelInfo.ID}";
		_0024VNB(_1, configDataDivineWeaponEnhanceUnitLevelInfo.NeedItems, text);
		staticActor._0024qGd(_1, _1, out _1);
		return true;
	}

	public bool _0024cHD(int _1, int _1, out int _1)
	{
		if (!_0024WnB(_1, out var _2, out _1))
		{
			return false;
		}
		if (!_2._0024SGd(_1, out _1))
		{
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024IUD())
		{
			_1 = 8946;
			return false;
		}
		ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(_1);
		switch (configDataCharacterAchievementInfo.CompleteType)
		{
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DivineWeaponDialogComplete:
			_2._0024Igd(_1);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DivineWeaponBattlerComplete:
		{
			ConfigDataDivineWeaponBattleInfo configDataDivineWeaponBattleInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponBattleInfo(configDataCharacterAchievementInfo.P1);
			if (!m_compBasicBase._0024bDD(configDataDivineWeaponBattleInfo.EnergySuccess))
			{
				_1 = 2005;
				return false;
			}
			m_compBattleBase._0024Hfd(BattleType.BattleType_DivineWeapon, _1, _1, configDataCharacterAchievementInfo.P1);
			m_operatorLog.OutputFightOperateLog(configDataCharacterAchievementInfo.P1, BattleType.BattleType_DivineWeapon, BattleControlType.BattleControlType_Mone, BattleResult.Start);
			break;
		}
		default:
			_1 = int.MinValue;
			return false;
		}
		return true;
	}

	public void _0024CHD(int _1, int _1, List<int> _1, bool _1)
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
			m_compBasicBase._0024deD(-configDataDivineWeaponBattleInfo.EnergySuccess, GameFunctionType.GameFunctionType_DivineWeapon, _1: true, configDataDivineWeaponBattleInfo.ID.ToString());
			m_compBasicBase._0024CeD(configDataDivineWeaponBattleInfo.PlayerExpReward, GameFunctionType.GameFunctionType_DivineWeapon, configDataDivineWeaponBattleInfo.ID.ToString());
			if (_1 != null && _1.Count > 0)
			{
				foreach (int item in _1)
				{
					_0024chD(item, configDataDivineWeaponBattleInfo.CharExpReward, GameFunctionType.GameFunctionType_DivineWeapon);
				}
			}
			m_compPipeBase._0024AnD(new EnumableGameEvent(GameEventIdDefine.DivineWeaponAchievementBattleFinished, _1, configDataCharacterAchievementInfo.P1));
		}
		m_compBattleBase._0024nfd();
	}

	public void _0024dHD(int _1, int _1)
	{
		if (_1 == 0)
		{
			foreach (IStaticActor item in _0024AhD())
			{
				_0024dHD(_1, item._0024QeC());
			}
			return;
		}
		_0024ahD(_1)?._0024yGd(_1);
	}

	public bool _0024DHD(int _1, DivineWeaponEnhanceGroupType _1, int _1, int _1, out int _1)
	{
		if (!_0024WnB(_1, out var _2, out _1))
		{
			return false;
		}
		if (!_2._0024PGd(_1, _1, out _1, _1: false))
		{
			return false;
		}
		List<ItemInfo> list = _0024EHD(_1, _1, _1, _1);
		if (!_0024vNB(_1, list, out _1))
		{
			return false;
		}
		return true;
	}

	public void _0024eHD(int _1, DivineWeaponEnhanceGroupType _1, int _1, int _1)
	{
		IStaticActor staticActor = _0024ahD(_1);
		List<ItemInfo> list = _0024EHD(_1, _1, _1, _1);
		_0024VNB(_1, list);
		foreach (ConfigDataDivineWeaponEnhanceUnitLevelInfo item in _0024tNB(staticActor._0024VGd(), _1, _1, _1).ToList())
		{
			staticActor._0024QGd(item.UnitId, item.Level);
		}
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.DivineWeaponEnhanceUpgrade, _1, (int)_1, _1, _1);
		m_compEventPipeBase._0024AnD(gameEventDefault);
	}

	public List<ItemInfo> _0024EHD(int _1, DivineWeaponEnhanceGroupType _1, int _1, int _1)
	{
		if (!_0024WnB(_1, out var _2, out var _))
		{
			return EnumerableEmptyRefs.EmptyItemInfos;
		}
		List<ItemInfo> list = new List<ItemInfo>();
		CharacterDivineWeaponInfo characterDivineWeaponInfo = _2._0024VGd();
		foreach (ConfigDataDivineWeaponEnhanceUnitLevelInfo item in _0024tNB(characterDivineWeaponInfo, _1, _1, _1))
		{
			list.AddRange(item.NeedItems);
		}
		return BagItemHelper._0024qKB(list);
	}

	protected IEnumerable<ConfigDataDivineWeaponEnhanceUnitLevelInfo> _0024tNB(CharacterDivineWeaponInfo _1, DivineWeaponEnhanceGroupType _1, int _1, int _1)
	{
		if (!_1.HaveDivineWeapon())
		{
			yield break;
		}
		if (_1 != DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill)
		{
			foreach (ConfigDataDivineWeaponEnhanceUnitLevelInfo item in _0024uNB(_1, _1, _1, _1))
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
			foreach (ConfigDataDivineWeaponEnhanceUnitLevelInfo item2 in _0024UNB(_1, configDataDivineWeaponEnhanceUnitInfo.GroupType, unlockCondition.UnitId, unlockCondition.Level))
			{
				yield return item2;
			}
		}
		foreach (ConfigDataDivineWeaponEnhanceUnitLevelInfo item3 in _0024UNB(_1, _1, characterDivineWeaponEnhanceUnitInfo.UnitId, 1))
		{
			yield return item3;
		}
	}

	private IEnumerable<ConfigDataDivineWeaponEnhanceUnitLevelInfo> _0024TNB(CharacterDivineWeaponInfo _1, DivineWeaponEnhanceGroupType _1, Func<int, CharacterDivineWeaponEnhanceUnitInfo, int, bool> _1)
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

	private IEnumerable<ConfigDataDivineWeaponEnhanceUnitLevelInfo> _0024uNB(CharacterDivineWeaponInfo _1, DivineWeaponEnhanceGroupType _1, int _1, int _1)
	{
		return _0024TNB(_1, _1, (int num, CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo, int num2) =>
		{
			if (num > _1)
			{
				return true;
			}
			return (num == _1 && num2 > _1) ? true : false;
		});
	}

	private IEnumerable<ConfigDataDivineWeaponEnhanceUnitLevelInfo> _0024UNB(CharacterDivineWeaponInfo _1, DivineWeaponEnhanceGroupType _1, int _1, int _1)
	{
		return _0024TNB(_1, _1, (int num2, CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo, int num) => (characterDivineWeaponEnhanceUnitInfo.UnitId == _1 && num > _1) ? true : false);
	}

	private bool _0024vNB(int _1, List<ItemInfo> _1, out int _1)
	{
		int num = m_compBagBase._0024GdD();
		foreach (ItemInfo item in _1)
		{
			if (item.ItemId != num)
			{
				if (!m_compBagBase._0024UcD(item))
				{
					_1 = 10305;
					return false;
				}
				continue;
			}
			int num2 = m_compBagBase._0024gdD(_1);
			int num3 = m_compBagBase._0024KcD<BagItem>(item.ItemType, item.ItemId)?.m_count ?? 0;
			if (num2 + num3 < item.Count)
			{
				_1 = 10305;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	private void _0024VNB(int _1, List<ItemInfo> _1, string _1 = null)
	{
		GameFunctionType gameFunctionType = GameFunctionType.GameFunctionType_DivineWeapon;
		int num = m_compBagBase._0024GdD();
		foreach (ItemInfo item in _1)
		{
			if (item.ItemId != num)
			{
				m_compBagBase._0024qcD(item, gameFunctionType, _1);
				continue;
			}
			int num2 = m_compBagBase._0024gdD(_1);
			if (item.Count > num2)
			{
				m_compBagBase._0024hdD(_1, num2, gameFunctionType, _1);
				m_compBagBase._0024ocD(item.ItemType, item.ItemId, item.Count - num2, gameFunctionType, _1);
				_0024nNB(_1, item.Count - num2);
			}
			else
			{
				m_compBagBase._0024hdD(_1, item.Count, gameFunctionType, _1);
			}
		}
	}

	private void _0024wNB(int _1, int _1, int _1)
	{
		_0024WNB(_1, _1, _1);
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.DivineWeaponSkillLevelChange, _1, _1, _1);
		m_compEventPipeBase._0024AnD(gameEventDefault);
	}

	public void _0024WNB(int _1, int _1, int _1)
	{
		if (_0024QGb != null)
		{
			_0024QGb(_1, _1, _1);
		}
	}

	public void _0024Bjd(IGameEventPipeListener _1)
	{
		_0024kPB()._0024IkD()._0024irD(_1);
	}

	public void _0024cjd(IGameEventPipeListener _1)
	{
		_0024kPB()._0024IkD()._0024IrD(_1);
	}

	public void _0024Cjd(GameEvent _1)
	{
		_0024kPB()._0024IkD()._0024jrD(_1);
	}

	public int _0024djd()
	{
		return _0024kPB()._0024IkD()._0024VdD();
	}

	public long _0024Djd(int _1, CharStatisticalDataType _1)
	{
		return m_compDataStatisticsBase._0024zkD(_1, _1);
	}

	public long _0024ejd(int _1, CharStatisticalDataType _1, int _1)
	{
		return m_compDataStatisticsBase._0024ZkD(_1, _1, _1);
	}

	public long _0024Ejd(StatisticalDataType _1)
	{
		return m_compDataStatisticsBase._0024wkD(_1);
	}

	public long _0024fjd(StatisticalDataType _1, int _1)
	{
		return m_compDataStatisticsBase._0024WkD(_1, _1);
	}

	public void _0024Fjd(StatisticalDataType _1, long _1)
	{
		m_compDataStatisticsBase._0024xkD(_1, _1);
	}

	public void _0024gjd(StatisticalDataType _1, int _1, long _1)
	{
		m_compDataStatisticsBase._0024XkD(_1, _1, _1);
	}

	public void _0024Gjd(int _1, CharStatisticalDataType _1, long _1)
	{
		m_compDataStatisticsBase._0024aKD(_1, _1, _1);
	}

	public void _0024hjd(int _1, CharStatisticalDataType _1, int _1, long _1)
	{
		m_compDataStatisticsBase._0024AKD(_1, _1, _1, _1);
	}

	public void _0024Hjd(int _1)
	{
		m_compDataStatisticsBase._0024bKD(_1);
	}

	public void _0024ijd(Action<int> _1)
	{
		m_compBasicBase.EventOnPlayerLevelUp += _1;
	}

	public IOperateLog _0024Ijd()
	{
		return _0024kPB()._0024jkD().GetOperateLog();
	}

	public string _0024jjd()
	{
		return m_compBasicBase._0024PeD();
	}

	public bool _0024Jjd(int _1, int _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo != null)
		{
			return m_compBagBase._0024ycD(configDataItemInfo.ItemType, _1, _1);
		}
		return false;
	}

	private void _0024fHD(string _1, params object[] _1)
	{
		_0024lPB(_1, _1);
	}

	void IGamePlayerActorEnv._0024kjd(string _1, params object[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fHD
		this._0024fHD(_1, _1);
	}

	private void _0024FHD(string _1, params object[] _1)
	{
		_0024mPB(_1, _1);
	}

	void IGamePlayerActorEnv._0024Kjd(string _1, params object[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FHD
		this._0024FHD(_1, _1);
	}

	private void _0024gHD(string _1, params object[] _1)
	{
		_0024MPB(_1, _1);
	}

	void IGamePlayerActorEnv._0024ljd(string _1, params object[] _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gHD
		this._0024gHD(_1, _1);
	}

	public bool _0024GHD(int _1, CharacterEquipType _1, out int _1)
	{
		if (!_0024WnB(_1, out var _2, out _1))
		{
			return false;
		}
		if (!_2._0024zGd(_1, out _1))
		{
			return false;
		}
		ConfigDataCharacterEquipEnhanceInfo configDataCharacterEquipEnhanceInfo = _2._0024dhd(_1);
		if (!m_compBagBase._0024ucD(configDataCharacterEquipEnhanceInfo.NeedItems))
		{
			_1 = 3501;
			return false;
		}
		if (!m_compBasicBase._0024reD(CurrencyType.CurrencyType_Gold, configDataCharacterEquipEnhanceInfo.MoneyCost))
		{
			_1 = 2007;
			return false;
		}
		return true;
	}

	public bool _0024hHD(int _1, CharacterEquipType _1, out int _1)
	{
		if (!_0024GHD(_1, _1, out _1))
		{
			return false;
		}
		return _0024xNB(_1, _1, out _1);
	}

	public bool _0024HHD(int _1, long _1, bool _1, out int _1)
	{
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
		if (!_0024WnB(_1, out var _2, out _1))
		{
			return false;
		}
		if (!_2._0024ahd(instanceBagItem, out _1))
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

	public bool _0024iHD(int _1, long _1, bool _1, out int _1)
	{
		if (!_0024HHD(_1, _1, _1, out _1))
		{
			return false;
		}
		InstanceBagItem instanceBagItem = m_compBagBase._0024lcD<InstanceBagItem>(_1);
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(instanceBagItem.m_itemId);
		string text = $"{_1}_{(int)configDataEnchantmentScrollInfo.Equip}";
		m_compBasicBase._0024FDD(CurrencyType.CurrencyType_Gold, -configDataEnchantmentScrollInfo.MoneyCost, GameFunctionType.GameFunctionType_EquipEnhantment, text);
		int num = m_compBagBase._0024BCD(_1);
		if (num > 0)
		{
			if (!_0024IHD(num, configDataEnchantmentScrollInfo.Equip, out _1))
			{
				return false;
			}
			_0024jHD(num, configDataEnchantmentScrollInfo.Equip);
		}
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor._0024chd(configDataEnchantmentScrollInfo.Equip) != null)
		{
			if (!_0024IHD(_1, configDataEnchantmentScrollInfo.Equip, out _1))
			{
				return false;
			}
			_0024jHD(_1, configDataEnchantmentScrollInfo.Equip);
		}
		staticActor._0024Ahd(instanceBagItem);
		m_compBagBase._0024wcD(_1, _1);
		m_operatorLog.OutputWebActivityDevelop(WebActivityEventId.WebActivityEventId_EquipEnhantment);
		return true;
	}

	public bool _0024IHD(int _1, CharacterEquipType _1, out int _1)
	{
		IStaticActor staticActor = _0024ahD(_1);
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

	public void _0024jHD(int _1, CharacterEquipType _1)
	{
		IStaticActor staticActor = _0024ahD(_1);
		long scrollInstanceId = staticActor._0024bhd(_1).ScrollInstanceId;
		staticActor._0024ghd(_1);
		m_compBagBase._0024WcD(scrollInstanceId);
	}

	public bool _0024JHD(int _1, CharacterEquipType _1, int _1, out int _1)
	{
		if (!_0024WnB(_1, out var _2, out _1))
		{
			return false;
		}
		if (_1 <= 0)
		{
			_1 = -41;
			return false;
		}
		if (_2._0024bhd(_1).Section >= _1)
		{
			_1 = -41;
			return false;
		}
		if (_2._0024Ehd(_1) < _1)
		{
			_1 = 3500;
			return false;
		}
		if (_2._0024fhd(_1, _2._0024fbC()) < _1)
		{
			_1 = 3212;
			return false;
		}
		if ((from anon in _0024KHD(_1, _1, _1).Select((KeyValuePair<int, int> keyValuePair2) =>
			{
				IConfigDataLoader instance = ConfigDataLoader.Instance;
				KeyValuePair<int, int> keyValuePair = keyValuePair2;
				return new
				{
					_1 = keyValuePair2,
					_1 = instance.GetConfigDataItemInfo(keyValuePair.Key)
				};
			})
			where !m_compBagBase._0024ycD(anon.itemConf.ItemType, anon.pair.Key, anon.pair.Value)
			select anon.pair).Any())
		{
			_1 = 3002;
			return false;
		}
		int _3 = 0;
		if (!_0024lHD(_1, _1, _1, out _3))
		{
			_1 = 2007;
			return false;
		}
		if (!m_compBasicBase._0024reD(CurrencyType.CurrencyType_Gold, _3))
		{
			_1 = 2007;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024kHD(int _1, CharacterEquipType _1, int _1)
	{
		for (int i = _0024ahD(_1)._0024bhd(_1).Section; i < _1; i++)
		{
			_0024xNB(_1, _1, out var _);
		}
	}

	public Dictionary<int, int> _0024KHD(int _1, CharacterEquipType _1, int _1)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (!_0024WnB(_1, out var _2, out var _))
		{
			return dictionary;
		}
		CharacterEquipInfo characterEquipInfo = _2._0024bhd(_1);
		if (_2._0024ehd(_1))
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
			ConfigDataCharacterEquipEnhanceInfo configDataCharacterEquipEnhanceInfo = _2._0024Dhd(i, _1);
			list.AddRange(configDataCharacterEquipEnhanceInfo.NeedItems.Select((ItemInfo itemInfo) => itemInfo.Copy()));
		}
		foreach (ItemInfo item in BagItemHelper._0024qKB(list))
		{
			int itemId = item.ItemId;
			dictionary.Add(itemId, item.Count);
		}
		return dictionary;
	}

	public bool _0024lHD(int _1, CharacterEquipType _1, int _1, out int _1)
	{
		_1 = 0;
		if (!_0024WnB(_1, out var _2, out var _))
		{
			return false;
		}
		CharacterEquipInfo characterEquipInfo = _2._0024bhd(_1);
		if (_2._0024ehd(_1))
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
			ConfigDataCharacterEquipEnhanceInfo configDataCharacterEquipEnhanceInfo = _2._0024Dhd(i, _1);
			_1 += configDataCharacterEquipEnhanceInfo.MoneyCost;
		}
		return true;
	}

	private bool _0024xNB(int _1, CharacterEquipType _1, out int _1)
	{
		IStaticActor staticActor = _0024ahD(_1);
		ConfigDataCharacterEquipEnhanceInfo configDataCharacterEquipEnhanceInfo = staticActor._0024dhd(_1);
		string text = $"{_1}_{(int)_1}";
		m_compBagBase._0024rcD(configDataCharacterEquipEnhanceInfo.NeedItems, GameFunctionType.GameFunctionType_EquipEnhance, text);
		m_compBasicBase._0024FDD(CurrencyType.CurrencyType_Gold, -configDataCharacterEquipEnhanceInfo.MoneyCost, GameFunctionType.GameFunctionType_EquipEnhance, text);
		int section = staticActor._0024bhd(_1).Section;
		if (!staticActor._0024ZGd(_1, out _1))
		{
			return false;
		}
		int section2 = staticActor._0024bhd(_1).Section;
		m_operatorLog.OutputCharEquipLog(_1, staticActor._0024fbC(), staticActor._0024FbC(), _1, section, section2);
		m_operatorLog.OutputWebActivityDevelop(WebActivityEventId.WebActivityEventId_EquipEnhance);
		return true;
	}

	public bool _0024LHD(int _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor == null)
		{
			return false;
		}
		int num = m_compBasicBase._0024VdD() + 1;
		if (num > ConfigDataPlayerLevelInfo.GetPlayerLevelMax())
		{
			num = ConfigDataPlayerLevelInfo.GetPlayerLevelMax();
		}
		_1 = num / 10 + 1;
		if (_1 > ConfigDataCharacterFastUpgradeInfo.GetMaxLevelGroup())
		{
			_1 = ConfigDataCharacterFastUpgradeInfo.GetMaxLevelGroup();
		}
		int num2 = staticActor._0024fbC();
		_1 = num2 / 10;
		if (_1 == 0)
		{
			_1 = 1;
		}
		return true;
	}

	public List<CharacterFastUpgradeInfo> _0024mHD(int _1)
	{
		List<CharacterFastUpgradeInfo> list = new List<CharacterFastUpgradeInfo>();
		if (!_0024LHD(_1, out var _2, out var _3))
		{
			return list;
		}
		IStaticActor staticActor = _0024ahD(_1);
		bool flag = false;
		for (int num = _2; num > 0; num--)
		{
			int maxCharTargetLevel = ConfigDataCharacterFastUpgradeInfo.GetMaxCharTargetLevel(_0024djd(), num);
			CharacterFastUpgradeInfo characterFastUpgradeInfo = CharacterFastUpgradeInfo._0024Egb(_1, staticActor._0024fbC(), maxCharTargetLevel, num);
			_0024XNB(characterFastUpgradeInfo, staticActor);
			_0024yNB(characterFastUpgradeInfo, staticActor);
			if (!characterFastUpgradeInfo._0024fgb())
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
			int maxCharTargetLevel2 = ConfigDataCharacterFastUpgradeInfo.GetMaxCharTargetLevel(_0024djd(), i);
			CharacterFastUpgradeInfo characterFastUpgradeInfo2 = CharacterFastUpgradeInfo._0024Egb(_1, staticActor._0024fbC(), maxCharTargetLevel2, i);
			_0024XNB(characterFastUpgradeInfo2, staticActor);
			_0024yNB(characterFastUpgradeInfo2, staticActor);
			list.Add(characterFastUpgradeInfo2);
		}
		return list;
	}

	public bool _0024MHD(int _1, int _1, out CharacterFastUpgradeInfo _1)
	{
		_1 = null;
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor == null)
		{
			return false;
		}
		if (_1 < 1)
		{
			return false;
		}
		if (!_0024LHD(_1, out var _, out var _3) || _1 > _3)
		{
			return false;
		}
		int num = staticActor._0024fbC();
		int maxCharTargetLevel = ConfigDataCharacterFastUpgradeInfo.GetMaxCharTargetLevel(_0024djd(), _1);
		_1 = CharacterFastUpgradeInfo._0024Egb(_1, num, maxCharTargetLevel, _1);
		_0024XNB(_1, staticActor);
		_0024yNB(_1, staticActor);
		return true;
	}

	private void _0024XNB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		_1.LevelUnitInfo.CurLevel = _1._0024fbC();
		_1.MainInnerUnitInfo.CurLevel = _1._0024thd(InnerPowerBranch.InnerPowerBranch_Main);
		_1.WeaponUnitInfo.CurLevel = _1._0024vDC();
		_1.WeaponGradeUnitInfo.CurLevel = _1._0024wDC();
		foreach (CharacterEquipInfo item in _1._0024Bhd())
		{
			if (_1.EquipSectionUnitInfo.CurSectionLevels.ContainsKey(item.EquipType))
			{
				_1.EquipSectionUnitInfo.CurSectionLevels.set_Item(item.EquipType, item.Section);
			}
		}
		foreach (int item2 in _1.StargazingUnitInfo.CurBigStarInfos.Keys.ToList())
		{
			_1.StargazingUnitInfo.CurBigStarInfos.set_Item(item2, _1._0024ygd(item2));
		}
		foreach (int item3 in _1.StargazingUnitInfo.CurSmallStarInfos.Keys.ToList())
		{
			_1.StargazingUnitInfo.CurSmallStarInfos.set_Item(item3, _1._0024Rgd(item3));
		}
		_1.DivineWeaponUnitInfo.CurSkillLearned = _1._0024FJC() > 0;
		foreach (int item4 in _1.DivineWeaponUnitInfo.CurEnhanceUnitLevel.Keys.ToList())
		{
			CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = _1._0024rGd(item4);
			_1.DivineWeaponUnitInfo.CurEnhanceUnitLevel.set_Item(item4, characterDivineWeaponEnhanceUnitInfo?.Level ?? 0);
		}
		_1.InnerForceRefineUnitInfo.CurRemainCount = _1._0024bHd();
	}

	private void _0024yNB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		if (_1 != null && _1 != null)
		{
			_0024zNB(_1, _1);
			_0024boB(_1, _1);
			_0024CoB(_1, _1);
			_0024DoB(_1, _1);
			_0024EoB(_1, _1);
			_0024FoB(_1, _1);
			_0024GoB(_1, _1);
			_0024HoB(_1, _1);
		}
	}

	public bool _0024nHD(int _1, int _1, out CharacterFastUpgradeInfo _1, out int _1)
	{
		_1 = 0;
		if (!_0024MHD(_1, _1, out _1))
		{
			_1 = -33;
			return false;
		}
		if (!_1._0024fgb())
		{
			_1 = 15651;
			return false;
		}
		IStaticActor staticActor = _0024ahD(_1);
		if (_1.InnerForceRefineUnitInfo._0024OCd())
		{
			InnerForceRefinedInfo innerForceRefinedInfo = staticActor._0024Yhd();
			if (innerForceRefinedInfo != null && !innerForceRefinedInfo._0024Bjb())
			{
				_1 = 11100;
				return false;
			}
		}
		if (!_0024oHD(_1, staticActor, out var _, out var _3) || _3.Count > 0)
		{
			_1 = 3002;
			return false;
		}
		return true;
	}

	public bool _0024NHD(int _1, int _1, CharacterFastUpgradeInfo _1 = null)
	{
		if (_1 == null && !_0024MHD(_1, _1, out _1))
		{
			return false;
		}
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor == null)
		{
			return false;
		}
		_0024AoB(_1, staticActor);
		_0024coB(_1, staticActor);
		_0024doB(_1, staticActor);
		_0024eoB(_1, staticActor);
		_0024foB(_1, staticActor);
		_0024goB(_1, staticActor);
		_0024hoB(_1, staticActor);
		_0024JoB(_1, staticActor);
		foreach (KeyValuePair<int, int> item in _1._0024Fgb())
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
			int num2 = _0024YNB(key, staticActor, out _2);
			if (num2 > 0)
			{
				ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(num2);
				if (configDataItemInfo2 != null)
				{
					int num3 = (int)m_compBagBase._0024FCD(num2);
					if (num3 > 0)
					{
						int num4 = ((num >= num3) ? num3 : num);
						m_compBagBase._0024ocD(configDataItemInfo2.ItemType, configDataItemInfo2.ID, num4, GameFunctionType.GameFunctionType_CharacterFastUpgrage, _1.ToString() ?? "");
						num -= num4;
					}
				}
			}
			if (num > 0)
			{
				m_compBagBase._0024ocD(configDataItemInfo.ItemType, configDataItemInfo.ID, num, GameFunctionType.GameFunctionType_CharacterFastUpgrage, _1.ToString() ?? "");
				switch (_2)
				{
				case 1:
					_0024MNB(_1, num);
					break;
				case 2:
					_0024nNB(_1, num);
					break;
				case 3:
					_0024NNB(_1, num);
					break;
				}
			}
		}
		if (_1.LevelUnitInfo.NeedNormalMats.Count > 0)
		{
			m_compPipeBase._0024AnD(new GameEventDefault(GameEventIdDefine.CharacterUseAddExpItem, _1, _1.LevelUnitInfo.NeedExps));
		}
		return true;
	}

	public bool _0024oHD(CharacterFastUpgradeInfo _1, IStaticActor _1, out Dictionary<int, int> _1, out Dictionary<int, int> _1)
	{
		_1 = new Dictionary<int, int>();
		_1 = new Dictionary<int, int>();
		foreach (KeyValuePair<int, int> item in _1._0024Fgb())
		{
			int key = item.Key;
			int value = item.Value;
			int num = (int)m_compBagBase._0024FCD(key);
			int num2 = _0024YNB(key, _1, out var _);
			if (num2 > 0)
			{
				int num3 = (int)m_compBagBase._0024FCD(num2);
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

	private int _0024YNB(int _1, IStaticActor _1, out int _1)
	{
		_1 = 0;
		if (_1 <= 0)
		{
			return 0;
		}
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(_1._0024QeC());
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

	private void _0024zNB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		if (!_1.LevelUnitInfo._0024OCd())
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
		List<ExpItemInfo> list = _0024ZNB();
		if (list.Count == 0)
		{
			ExpItemInfo expItemInfo = _0024aoB();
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
			ExpItemInfo expItemInfo2 = _0024aoB();
			if (expItemInfo2 != null)
			{
				int num6 = (num2 + expItemInfo2.ExpPerItem - 1) / expItemInfo2.ExpPerItem;
				int value3 = 0;
				_1.LevelUnitInfo.NeedNormalMats.TryGetValue(expItemInfo2.ItemId, out value3);
				_1.LevelUnitInfo.NeedNormalMats.set_Item(expItemInfo2.ItemId, value3 + num6);
			}
		}
	}

	private List<ExpItemInfo> _0024ZNB()
	{
		List<ExpItemInfo> list = new List<ExpItemInfo>();
		foreach (BagItem item in m_compBagBase._0024ncD<BagItem>(ItemFunType.ItemFunType_AddCharacterExp))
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

	private ExpItemInfo _0024aoB()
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

	private void _0024AoB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		if (_1.LevelUnitInfo._0024OCd())
		{
			int targetLevel = _1.LevelUnitInfo.TargetLevel;
			_1._0024CGd(targetLevel, GameFunctionType.GameFunctionType_CharacterFastUpgrage);
		}
	}

	private void _0024boB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		if (!_1.MainInnerUnitInfo._0024OCd())
		{
			return;
		}
		int targetLevel = _1.MainInnerUnitInfo.TargetLevel;
		InnerPowerBranch innerPowerBranch = InnerPowerBranch.InnerPowerBranch_Main;
		int num = _0024BoB(_1, innerPowerBranch, targetLevel);
		if (num <= 0)
		{
			return;
		}
		foreach (int item in _1._0024Xhd(innerPowerBranch, num))
		{
			foreach (ItemInfo item2 in _1._0024vhd(innerPowerBranch, item))
			{
				int value = 0;
				_1.MainInnerUnitInfo.NeedNormalMats.TryGetValue(item2.ItemId, out value);
				_1.MainInnerUnitInfo.NeedNormalMats.set_Item(item2.ItemId, value + item2.Count);
			}
		}
	}

	private int _0024BoB(IStaticActor _1, InnerPowerBranch _1, int _1)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(_1._0024QeC());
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

	private void _0024coB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		if (_1.MainInnerUnitInfo._0024OCd())
		{
			int targetLevel = _1.MainInnerUnitInfo.TargetLevel;
			InnerPowerBranch innerPowerBranch = InnerPowerBranch.InnerPowerBranch_Main;
			int charId = _1.CharId;
			int num = _0024BoB(_1, innerPowerBranch, targetLevel);
			if (num > 0)
			{
				_0024ghD(charId, innerPowerBranch, num, _1: true);
			}
		}
	}

	private void _0024CoB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		if (!_1.InnerForceRefineUnitInfo._0024OCd())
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
		foreach (ItemInfo item in _1._0024cHd(num))
		{
			int value = 0;
			_1.InnerForceRefineUnitInfo.NeedNormalMats.TryGetValue(item.ItemId, out value);
			_1.InnerForceRefineUnitInfo.NeedNormalMats.set_Item(item.ItemId, value + item.Count);
		}
	}

	private void _0024doB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		if (_1.InnerForceRefineUnitInfo._0024OCd())
		{
			int curRemainCount = _1.InnerForceRefineUnitInfo.CurRemainCount;
			int targetLevel = _1.InnerForceRefineUnitInfo.TargetLevel;
			int num = curRemainCount - targetLevel;
			if (num > 0)
			{
				_1._0024CHd(num);
			}
		}
	}

	private void _0024DoB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		if (!_1.WeaponUnitInfo._0024OCd())
		{
			return;
		}
		int curLevel = _1.WeaponUnitInfo.CurLevel;
		int targetLevel = _1.WeaponUnitInfo.TargetLevel;
		for (int i = curLevel; i < targetLevel; i++)
		{
			foreach (ItemInfo item in _1._0024gid(i))
			{
				int value = 0;
				_1.WeaponUnitInfo.NeedNormalMats.TryGetValue(item.ItemId, out value);
				_1.WeaponUnitInfo.NeedNormalMats.set_Item(item.ItemId, value + item.Count);
			}
		}
	}

	private void _0024eoB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		if (_1.WeaponUnitInfo._0024OCd())
		{
			int targetLevel = _1.WeaponUnitInfo.TargetLevel;
			int _2 = 0;
			_1._0024YHd(targetLevel, ref _2, out var _);
		}
	}

	private void _0024EoB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		if (!_1.WeaponGradeUnitInfo._0024OCd())
		{
			return;
		}
		int curLevel = _1.WeaponGradeUnitInfo.CurLevel;
		int targetLevel = _1.WeaponGradeUnitInfo.TargetLevel;
		for (int i = curLevel; i < targetLevel; i++)
		{
			ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = _1._0024xDC(i);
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

	private void _0024foB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		if (!_1.WeaponGradeUnitInfo._0024OCd())
		{
			return;
		}
		int targetLevel = _1.WeaponGradeUnitInfo.TargetLevel;
		int num = 0;
		while (_1._0024wDC() < targetLevel)
		{
			_1._0024Aid();
			num++;
			if (num >= 100)
			{
				_0024MPB("WeaponGradeUp death loop, force break");
				break;
			}
		}
	}

	private void _0024FoB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		if (!_1.EquipSectionUnitInfo._0024OCd())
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
				ConfigDataCharacterEquipEnhanceInfo configDataCharacterEquipEnhanceInfo = _1._0024Dhd(i, key);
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

	private void _0024goB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		if (!_1.EquipSectionUnitInfo._0024OCd())
		{
			return;
		}
		int targetLevel = _1.EquipSectionUnitInfo.TargetLevel;
		foreach (KeyValuePair<CharacterEquipType, int> curSectionLevel in _1.EquipSectionUnitInfo.CurSectionLevels)
		{
			CharacterEquipType key = curSectionLevel.Key;
			for (int i = curSectionLevel.Value; i < targetLevel; i++)
			{
				if (!_1._0024ZGd(key, out var _))
				{
					break;
				}
			}
		}
	}

	private void _0024GoB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		if (!_1.StargazingUnitInfo._0024OCd())
		{
			return;
		}
		Dictionary<int, int> curSmallStarInfos = _1.StargazingUnitInfo.CurSmallStarInfos;
		foreach (KeyValuePair<int, int> item in _1.StargazingUnitInfo._0024cgb())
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
				ConfigDataCharacterStargazingLevelInfo configDataCharacterStargazingLevelInfo = _1._0024rgd(key, i + 1);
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
		foreach (KeyValuePair<int, int> item2 in _1.StargazingUnitInfo._0024bgb())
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
				ConfigDataCharacterStargazingLevelInfo configDataCharacterStargazingLevelInfo2 = _1._0024rgd(key2, j + 1);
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

	private void _0024hoB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		if (!_1.StargazingUnitInfo._0024OCd())
		{
			return;
		}
		foreach (KeyValuePair<int, int> item in _1.StargazingUnitInfo._0024cgb())
		{
			int key = item.Key;
			int value = item.Value;
			int i = _1._0024Rgd(key);
			if (i < 0)
			{
				i = 0;
			}
			for (; i < value; i++)
			{
				_1._0024Pgd(key, _1: true);
			}
		}
		Dictionary<int, int> dictionary = _1.StargazingUnitInfo._0024bgb();
		_ = _1.StargazingUnitInfo.CurBigStarInfos;
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			int key2 = item2.Key;
			int value2 = item2.Value;
			int j = _1._0024ygd(key2);
			if (j < 0)
			{
				j = 0;
			}
			for (; j < value2; j++)
			{
				_1._0024Wgd(key2, _1: true);
			}
		}
		if (_1.TargetLevelConf.CurBigStar < 0)
		{
			return;
		}
		ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(_1._0024QeC());
		if (configDataCharacterStargazingInfo != null && configDataCharacterStargazingInfo.StarStepKey.Count > _1.TargetLevelConf.CurBigStar)
		{
			int num = configDataCharacterStargazingInfo.StarStepKey.get_Item(_1.TargetLevelConf.CurBigStar);
			if (_1._0024JjC() != num)
			{
				_1._0024xgd(num);
			}
		}
	}

	private void _0024HoB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		if (!_1.DivineWeaponUnitInfo._0024OCd())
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
				_0024ioB(configDataDivineWeaponEnhanceUnitInfo, dictionary);
			}
		}
		if (targetLevelConf.DivineWeaponLevel > 0 && !_1.DivineWeaponUnitInfo.CurSkillLearned && divineWeaponInfo.SkillUnitInfo != null)
		{
			_0024IoB(divineWeaponInfo.SkillUnitInfo, dictionary);
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo2 = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(item2.Key);
			if (configDataDivineWeaponEnhanceUnitInfo2 != null)
			{
				_0024joB(_1, _1, curEnhanceUnitLevel, configDataDivineWeaponEnhanceUnitInfo2, item2.Value, hashSet);
			}
		}
	}

	private void _0024ioB(ConfigDataDivineWeaponEnhanceUnitInfo _1, Dictionary<int, int> _1)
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
				_0024ioB(configDataDivineWeaponEnhanceUnitInfo, _1);
			}
		}
	}

	private void _0024IoB(ConfigDataDivineWeaponEnhanceUnitInfo _1, Dictionary<int, int> _1)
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
				_0024ioB(configDataDivineWeaponEnhanceUnitInfo, _1);
			}
		}
		if (!_1.TryGetValue(_1.ID, out var value2) || 1 > value2)
		{
			_1.set_Item(_1.ID, 1);
		}
	}

	private void _0024joB(IStaticActor _1, CharacterFastUpgradeInfo _1, Dictionary<int, int> _1, ConfigDataDivineWeaponEnhanceUnitInfo _1, int _1, HashSet<int> _1)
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
				_0024joB(_1, _1, _1, configDataDivineWeaponEnhanceUnitInfo, unlockCondition.Level, _1);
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

	private void _0024JoB(CharacterFastUpgradeInfo _1, IStaticActor _1)
	{
		if (!_1.DivineWeaponUnitInfo._0024OCd())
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
				_0024ioB(configDataDivineWeaponEnhanceUnitInfo, dictionary);
			}
		}
		if (targetLevelConf.DivineWeaponLevel > 0 && !_1.DivineWeaponUnitInfo.CurSkillLearned && divineWeaponInfo.SkillUnitInfo != null)
		{
			_0024IoB(divineWeaponInfo.SkillUnitInfo, dictionary);
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo2 = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(item2.Key);
			if (configDataDivineWeaponEnhanceUnitInfo2 != null)
			{
				_0024koB(_1, _1, curEnhanceUnitLevel, configDataDivineWeaponEnhanceUnitInfo2, item2.Value, hashSet);
			}
		}
		if (!_1.DivineWeaponUnitInfo.CurSkillLearned)
		{
			foreach (int achievement in divineWeaponInfo.Achievements)
			{
				_1._0024kgd(achievement);
				_1._0024Igd(achievement);
			}
		}
		GameEventDefault gameEventDefault = new GameEventDefault(GameEventIdDefine.DivineWeaponEnhanceUpgrade, _1.CharId);
		m_compEventPipeBase._0024AnD(gameEventDefault);
	}

	private void _0024koB(CharacterFastUpgradeInfo _1, IStaticActor _1, Dictionary<int, int> _1, ConfigDataDivineWeaponEnhanceUnitInfo _1, int _1, HashSet<int> _1)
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
				_0024koB(_1, _1, _1, configDataDivineWeaponEnhanceUnitInfo, unlockCondition.Level, _1);
			}
		}
		int value = 0;
		_1.TryGetValue(_1.ID, out value);
		for (int i = value + 1; i <= _1; i++)
		{
			_1._0024QGd(_1.ID, i);
		}
		_1.Add(_1.ID);
	}

	public int _0024OHD(int _1)
	{
		if (m_joinCharToGodDemonChar.TryGetValue(_1, out var value))
		{
			return value;
		}
		return 0;
	}

	public bool _0024pHD(int _1, bool _1, ref int _1, int _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor == null || !staticActor._0024zDC())
		{
			_1 = 15151;
			return false;
		}
		int num = 0;
		if (_1 > 0)
		{
			IStaticActor staticActor2 = _0024ahD(_1);
			if (staticActor2 == null || staticActor2._0024zDC())
			{
				_1 = 15157;
				return false;
			}
			num = staticActor2._0024FbC();
			if (m_joinCharToGodDemonChar.TryGetValue(_1, out var value) && value == _1)
			{
				_1 = 15159;
				return false;
			}
			List<int> list = staticActor._0024DeC(_1);
			if (list.Count == 0)
			{
				_1 = 15152;
				return false;
			}
			_1 = list.get_Item(0);
		}
		if (!staticActor._0024EeC(_1, _1, _1, num, out _1))
		{
			return false;
		}
		return true;
	}

	protected void _0024KoB(int _1, bool _1, int _1, int _1, out int _1)
	{
		IStaticActor staticActor = _0024ahD(_1);
		_1 = 0;
		int num = 0;
		if (_1 > 0)
		{
			num = _0024ahD(_1)._0024FbC();
			if (m_joinCharToGodDemonChar.TryGetValue(_1, out _1) && _1 > 0)
			{
				IStaticActor staticActor2 = _0024ahD(_1);
				if (staticActor2 != null)
				{
					staticActor2._0024FeC(_1);
				}
				else
				{
					_0024MPB("[GodDemon] CharacterGodDemonCharJoinSlot joinCharId:{0} oldOwnerGodDemonL{1} not find", _1, _1);
				}
				m_joinCharToGodDemonChar.Remove(_1);
			}
		}
		int num2 = staticActor._0024feC(_1, _1, _1, num);
		if (num2 > 0)
		{
			m_joinCharToGodDemonChar.Remove(num2);
		}
		if (_1 > 0)
		{
			m_joinCharToGodDemonChar.set_Item(_1, _1);
		}
		_0024lPB("[GodDemon] GodDemonId:{0} bAttackOrDefend:{1} slotId:{2} joinCharId:{3} joinCharStar:{4} oldGodDemonId:{5} oldJoinCharId:{6}", _1, _1, _1, _1, num, _1, num2);
	}

	protected void _0024loB()
	{
		m_joinCharToGodDemonChar.Clear();
		new List<IStaticActor>();
		foreach (IStaticActor item in _0024AhD())
		{
			if (!item._0024zDC())
			{
				continue;
			}
			foreach (int item2 in item._0024geC())
			{
				if (_0024ahD(item2) == null)
				{
					_0024MPB("[GodDemon] godDemon:{0} joinCharId:{1} error, fix it", item._0024QeC(), item2);
					item._0024FeC(item2);
				}
				else
				{
					m_joinCharToGodDemonChar.set_Item(item2, item._0024QeC());
				}
			}
		}
	}

	private void _0024LoB(int _1)
	{
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor == null)
		{
			return;
		}
		int value = 0;
		if (m_joinCharToGodDemonChar.TryGetValue(_1, out value) && value != 0)
		{
			IStaticActor staticActor2 = _0024ahD(value);
			if (staticActor2 == null || !staticActor2._0024zDC())
			{
				_0024MPB("[GodDemon] OnCharacterStarUp godDemon:{0} is null or isnot goddemon", value);
				return;
			}
			int num = staticActor2._0024GeC(_1, staticActor._0024FbC(), out var _2);
			_0024lPB("[GodDemon] charId:{0} starup trigger godDemonId:{1} update ratio:{2} result:{3}", _1, value, num, _2);
		}
	}

	public bool _0024PHD(int _1, out int _1)
	{
		if (ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(_1) == null)
		{
			_1 = 3101;
			return false;
		}
		if (!_0024WnB(_1, out var _2, out _1))
		{
			return false;
		}
		if (!_2._0024zhd(out _1))
		{
			return false;
		}
		ConfigDataInnerForceRefinedTemplateStageInfo configDataInnerForceRefinedTemplateStageInfo = _0024noB(_1);
		int num = m_compBagBase._0024HdD();
		foreach (ItemInfo material in configDataInnerForceRefinedTemplateStageInfo.Materials)
		{
			if (material.ItemId != num)
			{
				if (!m_compBagBase._0024UcD(material))
				{
					_1 = 3002;
					return false;
				}
				continue;
			}
			int num2 = m_compBagBase._0024Gpd(_1);
			int num3 = m_compBagBase._0024KcD<BagItem>(material.ItemType, material.ItemId)?.m_count ?? 0;
			if (num2 + num3 < material.Count)
			{
				_1 = 3002;
				return false;
			}
		}
		_1 = 0;
		return true;
	}

	public void _0024qHD(int _1, InnerForceRefinedInfo _1)
	{
		ConfigDataInnerForceRefinedTemplateStageInfo configDataInnerForceRefinedTemplateStageInfo = _0024noB(_1);
		GameFunctionType gameFunctionType = GameFunctionType.GameFunctionType_InnerPower;
		int num = m_compBagBase._0024HdD();
		foreach (ItemInfo material in configDataInnerForceRefinedTemplateStageInfo.Materials)
		{
			if (material.ItemId != num)
			{
				m_compBagBase._0024qcD(material, gameFunctionType);
				continue;
			}
			int num2 = m_compBagBase._0024Gpd(_1);
			if (material.Count > num2)
			{
				m_compBagBase._0024idD(_1, num2, gameFunctionType);
				m_compBagBase._0024ocD(material.ItemType, material.ItemId, material.Count - num2, gameFunctionType);
				_0024NNB(_1, material.Count - num2);
			}
			else
			{
				m_compBagBase._0024idD(_1, material.Count, gameFunctionType);
			}
		}
		IStaticActor staticActor = _0024ahD(_1);
		staticActor._0024Zhd(_1);
		m_operatorLog.OutputTratumrefineOperateLog(_1, staticActor._0024fbC(), staticActor._0024FbC(), 1, _1.InstanceId, staticActor._0024yhd().Point, 0, 0, null, 0, _1.CurrCount, staticActor._0024yhd().TotalProperties);
	}

	public bool _0024QHD(int _1, int _1, out int _1)
	{
		if (!_0024WnB(_1, out var _2, out _1))
		{
			return false;
		}
		if (!_2._0024aHd(_1, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024rHD(int _1, int _1, bool _1)
	{
		IStaticActor staticActor = _0024ahD(_1);
		InnerForceRefinedInfo innerForceRefinedInfo = staticActor._0024Yhd();
		InnerForceRefinedUnitInfo innerForceRefinedUnitInfo = innerForceRefinedInfo.UnitInfos.get_Item(_1);
		int successPercentage = innerForceRefinedUnitInfo.SuccessPercentage;
		staticActor._0024AHd(_1, _1);
		CharacterInnerForceInfo characterInnerForceInfo = staticActor._0024yhd();
		m_operatorLog.OutputTratumrefineOperateLog(_1, staticActor._0024fbC(), staticActor._0024FbC(), 2, innerForceRefinedInfo.InstanceId, characterInnerForceInfo.Point, _1, innerForceRefinedUnitInfo.Id, _1, successPercentage, innerForceRefinedInfo.CurrCount, characterInnerForceInfo.TotalProperties);
		if (innerForceRefinedInfo._0024Bjb())
		{
			m_operatorLog.OutputTratumrefineOperateLog(_1, staticActor._0024fbC(), staticActor._0024FbC(), 3, innerForceRefinedInfo.InstanceId, characterInnerForceInfo.Point, 0, 0, null, 0, innerForceRefinedInfo.CurrCount, characterInnerForceInfo.TotalProperties);
		}
	}

	public bool _0024RHD(int _1, int _1, out int _1)
	{
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_InnerForce, out _1))
		{
			return false;
		}
		if (!_0024WnB(_1, out var _2, out _1))
		{
			return false;
		}
		if (!_2._0024BHd(_1, out _1))
		{
			return false;
		}
		if (!_0024NoB())
		{
			_1 = 11120;
			return false;
		}
		int num = m_compBagBase._0024HdD();
		foreach (ItemInfo item in _2._0024cHd(_1))
		{
			if (item.ItemId != num)
			{
				if (!m_compBagBase._0024UcD(item))
				{
					_1 = 3002;
					return false;
				}
				continue;
			}
			int num2 = m_compBagBase._0024Gpd(_1);
			int num3 = m_compBagBase._0024KcD<BagItem>(item.ItemType, item.ItemId)?.m_count ?? 0;
			if (num2 + num3 < item.Count)
			{
				_1 = 3002;
				return false;
			}
		}
		return true;
	}

	public bool _0024sHD(int _1, int _1, out int _1)
	{
		if (!_0024WnB(_1, out var _2, out _1))
		{
			return false;
		}
		if (!_2._0024DHd(_1, out _1))
		{
			return false;
		}
		ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = _2._0024BFC(_1);
		RepeatedField<ItemInfo> repeatedField = ((configDataInnerForceArcaneSkillInfo.Skill1 == _1) ? configDataInnerForceArcaneSkillInfo.SkillMaterials1 : configDataInnerForceArcaneSkillInfo.SkillMaterials2);
		int num = m_compBagBase._0024jdD();
		foreach (ItemInfo item in repeatedField)
		{
			if (item.ItemId != num)
			{
				if (!m_compBagBase._0024UcD(item))
				{
					_1 = 3002;
					return false;
				}
				continue;
			}
			int num2 = m_compBagBase._0024IdD(_1);
			int num3 = m_compBagBase._0024KcD<BagItem>(item.ItemType, item.ItemId)?.m_count ?? 0;
			if (num2 + num3 < item.Count)
			{
				_1 = 3002;
				return false;
			}
		}
		return true;
	}

	public void _0024SHD(int _1, int _1)
	{
		IStaticActor staticActor = _0024ahD(_1);
		ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = staticActor._0024BFC(_1);
		RepeatedField<ItemInfo> repeatedField = ((configDataInnerForceArcaneSkillInfo.Skill1 == _1) ? configDataInnerForceArcaneSkillInfo.SkillMaterials1 : configDataInnerForceArcaneSkillInfo.SkillMaterials2);
		GameFunctionType gameFunctionType = GameFunctionType.GameFunctionType_InnerPower;
		int num = m_compBagBase._0024jdD();
		foreach (ItemInfo item in repeatedField)
		{
			if (item.ItemId != num)
			{
				m_compBagBase._0024qcD(item, gameFunctionType);
				continue;
			}
			int num2 = m_compBagBase._0024IdD(_1);
			if (item.Count > num2)
			{
				m_compBagBase._0024JdD(_1, num2, gameFunctionType);
				m_compBagBase._0024ocD(item.ItemType, item.ItemId, item.Count - num2, gameFunctionType);
				_0024oNB(_1, item.Count - num2);
			}
			else
			{
				m_compBagBase._0024JdD(_1, item.Count, gameFunctionType);
			}
		}
		staticActor._0024eHd(_1);
		m_operatorLog.OutputLearnInnerForceArcaneSkillOperateLog(_1, staticActor._0024fbC(), staticActor._0024FbC(), staticActor._0024yhd().Point, _1);
	}

	protected InnerForceRefinedUnitInfo _0024moB(int _1, int _1)
	{
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor == null)
		{
			return null;
		}
		InnerForceRefinedInfo innerForceRefinedInfo = staticActor._0024Yhd();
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

	protected void _0024MoB(int _1, int _1)
	{
		IStaticActor staticActor = _0024ahD(_1);
		List<ItemInfo> list = staticActor._0024cHd(_1);
		GameFunctionType gameFunctionType = GameFunctionType.GameFunctionType_InnerPower;
		int num = m_compBagBase._0024HdD();
		foreach (ItemInfo item in list)
		{
			if (item.ItemId != num)
			{
				m_compBagBase._0024qcD(item, gameFunctionType);
				continue;
			}
			int num2 = m_compBagBase._0024Gpd(_1);
			if (item.Count > num2)
			{
				m_compBagBase._0024idD(_1, num2, gameFunctionType);
				m_compBagBase._0024ocD(item.ItemType, item.ItemId, item.Count - num2, gameFunctionType);
				_0024NNB(_1, item.Count - num2);
			}
			else
			{
				m_compBagBase._0024idD(_1, item.Count, gameFunctionType);
			}
		}
		staticActor._0024CHd(_1);
	}

	protected ConfigDataInnerForceRefinedTemplateStageInfo _0024noB(int _1)
	{
		return _0024ahD(_1)?._0024fHd();
	}

	public bool _0024NoB()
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
			if (value != null && value._0024bFC())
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

	public void _0024tHD(int _1, int _1)
	{
		int num = m_compBasicBase._0024wdD();
		m_compBasicBase._0024peD(num);
		if (_1 == 0)
		{
			foreach (IStaticActor item in _0024AhD())
			{
				item._0024GHd(_1 != 0);
				item._0024CGd(num, GameFunctionType.GameFunctionType_GM);
			}
			return;
		}
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor != null)
		{
			staticActor._0024GHd(_1 != 0);
			staticActor._0024CGd(num, GameFunctionType.GameFunctionType_GM);
		}
	}

	public void _0024THD(int _1, int _1, int _1, int _1)
	{
		if (_1 == 0)
		{
			foreach (IStaticActor item in _0024AhD())
			{
				item._0024hHd(_1, _1, _1);
			}
			return;
		}
		_0024ahD(_1)?._0024hHd(_1, _1, _1);
	}

	public void _0024uHD(int _1, int _1, int _1)
	{
		if (_1 == 0)
		{
			foreach (IStaticActor item in _0024AhD())
			{
				item._0024HHd(_1 != 0, _1);
			}
			return;
		}
		_0024ahD(_1)?._0024HHd(_1 != 0, _1);
	}

	public void _0024UHD(int _1)
	{
		IStaticActor staticActor = _0024ahD(_1);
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
			staticActor._0024JGd(item2);
		}
	}

	public bool _0024vHD(int _1, out int _1)
	{
		ConfigDataCharacterKillEffectInfo configDataCharacterKillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterKillEffectInfo(_1);
		if (configDataCharacterKillEffectInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (_0024ooB(_1, out var _2, out _1) && _2.SlotCount >= configDataCharacterKillEffectInfo.MaxSlotCount)
		{
			_1 = 14707;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024VHD(int _1, int _1, int _1, out int _1)
	{
		ConfigDataCharacterKillEffectInfo configDataCharacterKillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterKillEffectInfo(_1);
		if (configDataCharacterKillEffectInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (!_0024WnB(_1, out var _2, out _1))
		{
			return false;
		}
		if (!_0024ooB(_1, out var _3, out _1))
		{
			return false;
		}
		if (_1 != 0)
		{
			if (!_0024WnB(_1, out var _4, out _1))
			{
				return false;
			}
			if (_4._0024seC() != _1)
			{
				_1 = 14702;
				return false;
			}
		}
		else if (_0024OoB(_1) >= _3.SlotCount)
		{
			_1 = 14706;
			return false;
		}
		if (_2._0024seC() == _1)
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

	public bool _0024wHD(int _1, int _1, out int _1)
	{
		if (!_0024WnB(_1, out var _2, out _1))
		{
			return false;
		}
		if (!_0024ooB(_1, out var _, out _1))
		{
			return false;
		}
		if (_2._0024seC() != _1)
		{
			_1 = 14702;
			return false;
		}
		_1 = 0;
		return true;
	}

	public void _0024WHD(int _1, int _1, int _1)
	{
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor != null)
		{
			if (m_killEffectId2CharIdSet.ContainsKey(_1) && m_killEffectId2CharIdSet.get_Item(_1).Contains(_1))
			{
				_0024xHD(_1, _1);
			}
			int num = staticActor._0024seC();
			_0024poB(num, _1);
			_0024PoB(_1, _1);
			_0024YHD(_1, _1);
		}
	}

	public void _0024xHD(int _1, int _1)
	{
		_0024YHD(_1, 0);
		_0024poB(_1, _1);
	}

	public IEnumerable<KillEffectInfo> _0024XHD()
	{
		return m_dcBase._0024SOe();
	}

	public KillEffectInfo _0024yHD(int _1)
	{
		return m_dcBase._0024tOe(_1);
	}

	public void _0024YHD(int _1, int _1)
	{
		m_dcBase._0024rOe(_1, _1);
	}

	public void _0024zHD(int _1, int _1)
	{
		m_dcBase._0024ROe(_1, _1);
	}

	public void _0024ZHD(int _1)
	{
		m_dcBase._0024QOe(_1);
		_0024lPB("UnlockKillEffectSkin success, killEffectId={0}", _1);
	}

	public void _0024aiD(int _1)
	{
		if (_1 == 0)
		{
			foreach (IStaticActor item in _0024AhD())
			{
				if (item._0024hCC())
				{
					foreach (int reInforceId in item._0024mGd().ReInforceIds)
					{
						item._0024iCC(reInforceId);
					}
				}
			}
			return;
		}
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor == null || !staticActor._0024hCC())
		{
			return;
		}
		foreach (int reInforceId2 in staticActor._0024mGd().ReInforceIds)
		{
			staticActor._0024iCC(reInforceId2);
		}
	}

	protected bool _0024ooB(int _1, out KillEffectInfo _1, out int _1)
	{
		_1 = _0024yHD(_1);
		if (_1 == null)
		{
			_1 = 14704;
			return false;
		}
		_1 = 0;
		return true;
	}

	protected int _0024OoB(int _1)
	{
		if (!m_killEffectId2CharIdSet.ContainsKey(_1))
		{
			return 0;
		}
		return m_killEffectId2CharIdSet.get_Item(_1).Count;
	}

	protected void _0024poB(int _1, int _1)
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

	protected void _0024PoB(int _1, int _1)
	{
		if (m_killEffectId2CharIdSet.ContainsKey(_1))
		{
			m_killEffectId2CharIdSet.get_Item(_1).Add(_1);
			return;
		}
		m_killEffectId2CharIdSet.set_Item(_1, new HashSet<int> { _1 });
	}

	public bool _0024AiD(int _1, bool _1, int _1, out int _1)
	{
		if (!_0024WnB(_1, out var _2, out _1))
		{
			return false;
		}
		return _2._0024kHd(_1, _1, out _1);
	}

	public virtual bool _0024biD(int _1, bool _1, int _1, out int _1)
	{
		if (!_0024WnB(_1, out var _2, out _1))
		{
			return false;
		}
		if (!_2._0024kHd(_1, _1, out _1))
		{
			return false;
		}
		return _2._0024KHd(_1, _1, out _1);
	}

	public bool _0024BiD(int _1, bool _1, int _1, out int _1)
	{
		if (!_0024WnB(_1, out var _2, out _1))
		{
			return false;
		}
		return _2._0024LHd(_1, _1, out _1);
	}

	public virtual bool _0024ciD(int _1, bool _1, int _1, out int _1)
	{
		if (!_0024BiD(_1, _1, _1, out _1))
		{
			return false;
		}
		return _0024ahD(_1)._0024mHd(_1, _1, out _1);
	}

	public bool _0024CiD(int _1, int _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024QHd(_1, out _1))
		{
			return false;
		}
		return true;
	}

	public bool _0024diD(int _1, int _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		staticActor._0024rHd(_1, out _1, out _1);
		CharacterStarCrystalCondenseLog characterStarCrystalCondenseLog = staticActor._0024XHd(_1);
		staticActor._0024xHd(_1, new CharacterStarCrystalCondenseLog(), out _1);
		m_operatorLog.OutputCharStarCrystalLog(_1, _1, characterStarCrystalCondenseLog, 1);
		return true;
	}

	public bool _0024DiD(int _1, int _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024sHd(_1, out _1))
		{
			return false;
		}
		return true;
	}

	public bool _0024eiD(int _1, int _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		int _2 = 0;
		if (!staticActor._0024SHd(_1, out _2, out _1))
		{
			return false;
		}
		CharacterStarCrystalCondenseLog characterStarCrystalCondenseLog = staticActor._0024XHd(_1);
		staticActor._0024xHd(_1, new CharacterStarCrystalCondenseLog(), out _1);
		m_operatorLog.OutputCharStarCrystalLog(_1, _1, characterStarCrystalCondenseLog, 0);
		return true;
	}

	public bool _0024EiD(int _1, int _1, int _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024RHd(_1, _1, out _1))
		{
			return false;
		}
		StarCrystalSlotType _2 = StarCrystalSlotType.StarCrystalSlotType_None;
		if (!ConfigDataLoader.Instance.GetStarCrystalSlotTypeByCharIdAndSlotId(_1, _1, out _2))
		{
			_0024MPB("CanStarCrystalCondense this char has no config . slotId：{0}, charId:{1}", _1, _1);
			_1 = -33;
			return false;
		}
		List<ItemInfo> list = _0024qoB(_1, _2, _1);
		if (list == null)
		{
			_0024MPB("CanStarCrystalCondense can not find config ConfigDataStarCrystalCondense by slotType & consumeItemId . slotId：{0}, charId:{1}, consumeItemId:{2}, slotType:{3}", _1, _1, _1, (int)_2);
			_1 = -33;
			return false;
		}
		if (list.Count > 0 && !m_compBagBase._0024ucD(list))
		{
			foreach (ItemInfo item in list)
			{
				if (!m_compBagBase._0024UcD(item))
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

	public bool _0024fiD(int _1, int _1, int _1, IEnumerable<BagItem> _1, out int _1)
	{
		_1 = 0;
		if (!m_compFuncOpenBase._0024lpD(GameFunctionType.GameFunctionType_StarCrystal, out _1))
		{
			_0024MPB("GameFunctionType_StarCrystal is not open ErrCode:{0}", _1);
			return false;
		}
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024RHd(_1, _1, out _1))
		{
			return false;
		}
		StarCrystalSlotType _2 = StarCrystalSlotType.StarCrystalSlotType_None;
		if (!ConfigDataLoader.Instance.GetStarCrystalSlotTypeByCharIdAndSlotId(_1, _1, out _2))
		{
			_0024MPB("CanStarCrystalCondense this char has no config . slotId：{0}, charId:{1}", _1, _1);
			_1 = -33;
			return false;
		}
		int num = 0;
		List<ItemInfo> list = new List<ItemInfo>();
		ConfigDataStarCrystalCondense configDataStarCrystalCondense = _0024giD(_1, _2, _1);
		if (configDataStarCrystalCondense == null)
		{
			_0024MPB("CanStarCrystalCondense can not find config ConfigDataStarCrystalCondense by slotType & consumeItemId . slotId：{0}, charId:{1}, consumeItemId:{2}, slotType:{3}", _1, _1, _1, (int)_2);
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
		int num2 = staticActor._0024vHd((int)_2);
		num += configDataStarCrystalCondense.SparkleAdd;
		list.AddRange(_0024qoB(_1, _2, _1));
		foreach (BagItem item in _1)
		{
			if (item == null || item.m_count <= 0 || item.m_type != ItemType.ItemType_Material)
			{
				_1 = -33;
				return false;
			}
			ConfigDataStarCrystalCondense configDataStarCrystalCondense2 = _0024giD(_1, _2, item.m_itemId);
			if (configDataStarCrystalCondense2 == null)
			{
				_0024MPB("CanStarCrystalCondense can not find config ConfigDataStarCrystalCondense by slotType & consumeItemId . slotId：{0}, charId:{1}, consumeItemId:{2}, slotType:{3}", _1, _1, item.m_itemId, (int)_2);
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
				list.AddRange(_0024qoB(_1, _2, item.m_itemId));
			}
			num = (int)num3;
		}
		List<ItemInfo> list2 = BagItemHelper._0024qKB(list);
		if (list.Count > 0 && !m_compBagBase._0024ucD(list2))
		{
			foreach (ItemInfo item2 in list2)
			{
				if (!m_compBagBase._0024UcD(item2))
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
			_0024MPB("CanStarCrystalCondense can not levelup. slotId：{0}, charId:{1}, consumeItemId:{2}, consumeItemIds:{3}", _1, _1, _1, _1);
			_1 = 10403;
			return false;
		}
		return true;
	}

	public List<int> _0024FiD(int _1, int _1, int _1)
	{
		List<int> list = new List<int>();
		Random random = m_compBasicBase._0024yDD();
		StarCrystalSlotType _2 = StarCrystalSlotType.StarCrystalSlotType_None;
		if (!ConfigDataLoader.Instance.GetStarCrystalSlotTypeByCharIdAndSlotId(_1, _1, out _2))
		{
			_0024MPB("StarCrystalCondense this char has no config . slotId：{0}, charId:{1}", _1, _1);
			return list;
		}
		ConfigDataStarCrystalCondense configDataStarCrystalCondense = _0024giD(_1, _2, _1);
		if (configDataStarCrystalCondense == null)
		{
			_0024MPB("StarCrystalCondense can not find config ConfigDataStarCrystalCondense by slotType & consumeItemId . slotId：{0}, charId:{1}, consumeItemId:{2}, slotType:{3}", _1, _1, _1, (int)_2);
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

	public ConfigDataStarCrystalCondense _0024giD(int _1, StarCrystalSlotType _1, int _1)
	{
		bool flag = m_compBagBase._0024KdD(_1, _1).Contains(_1);
		ConfigDataStarCrystalCondense configDataStarCrystalCondense = null;
		if (flag)
		{
			int num = m_compBagBase._0024ldD(_1);
			return ConfigDataLoader.Instance.GetStarCrystalCondenseBySlotTypeAndConsumeItemId(_1, num);
		}
		return ConfigDataLoader.Instance.GetStarCrystalCondenseBySlotTypeAndConsumeItemId(_1, _1);
	}

	protected List<ItemInfo> _0024qoB(int _1, StarCrystalSlotType _1, int _1)
	{
		bool flag = m_compBagBase._0024KdD(_1, _1).Contains(_1);
		ConfigDataStarCrystalCondense configDataStarCrystalCondense = _0024giD(_1, _1, _1);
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

	public List<int> _0024GiD(int _1, int _1)
	{
		ConfigDataStarCrystalReforgeInfo value = ConfigDataLoader.Instance.GetAllConfigDataStarCrystalReforgeInfo().FirstOrDefault().Value;
		List<int> list = new List<int>();
		if (value == null || !ConfigDataLoader.Instance.GetStarCrystalSlotTypeByCharIdAndSlotId(_1, _1, out var slotType))
		{
			return list;
		}
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor == null)
		{
			return list;
		}
		int num = staticActor._0024HkC(_1);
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

	public bool _0024hiD(int _1, int _1, int _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024ahD(_1);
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
		if (staticActor._0024uHd(_1) != 0)
		{
			_1 = 10401;
			return false;
		}
		CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = staticActor._0024rGd(_1);
		if (characterDivineWeaponEnhanceUnitInfo == null || characterDivineWeaponEnhanceUnitInfo.Level <= 0)
		{
			_1 = 10402;
			return false;
		}
		ConfigDataStarCrystalReforgeInfo value = ConfigDataLoader.Instance.GetAllConfigDataStarCrystalReforgeInfo().FirstOrDefault().Value;
		ConfigDataStarCrystalInfo configDataStarCrystalInfo = ConfigDataLoader.Instance.GetConfigDataStarCrystalInfo(staticActor._0024HkC(_1));
		if (value == null || configDataStarCrystalInfo == null || !value.SupportLevels.Contains(configDataStarCrystalInfo.Level) || !_0024GiD(_1, _1).Contains(_1))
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
		if (!m_compBagBase._0024UcD(itemInfo))
		{
			_1 = 3002;
			return false;
		}
		return true;
	}

	protected void _0024QoB(int _1, int _1, int _1)
	{
		IStaticActor staticActor = _0024ahD(_1);
		ConfigDataStarCrystalReforgeInfo value = ConfigDataLoader.Instance.GetAllConfigDataStarCrystalReforgeInfo().FirstOrDefault().Value;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(value.ConsumeItemID);
		m_compBagBase._0024ocD(configDataItemInfo.ItemType, value.ConsumeItemID, value.ConsumeItemNum, GameFunctionType.GameFunctionType_StarCrystal, "StarCrystalReforge:" + _1 + ":" + _1);
		staticActor._0024wHd(_1, _1, out var _);
	}

	public bool _0024HiD(int _1, int _1, out int _1)
	{
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024pgd(_1, out _1))
		{
			return false;
		}
		int num = staticActor._0024Rgd(_1) + 1;
		ConfigDataCharacterStargazingLevelInfo configDataCharacterStargazingLevelInfo = staticActor._0024rgd(_1, num);
		if (configDataCharacterStargazingLevelInfo == null)
		{
			_1 = -33;
			return false;
		}
		if (configDataCharacterStargazingLevelInfo.Footprint > 0 && staticActor._0024jgd() < configDataCharacterStargazingLevelInfo.Footprint)
		{
			_1 = 4409;
			return false;
		}
		if (configDataCharacterStargazingLevelInfo.Materials.Count > 0 && !m_compBagBase._0024ucD(configDataCharacterStargazingLevelInfo.Materials))
		{
			_1 = 3002;
			return false;
		}
		return true;
	}

	public void _0024iiD(int _1, int _1)
	{
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor == null)
		{
			return;
		}
		int num = staticActor._0024Rgd(_1);
		List<CharacterFetterInfo> list = _0024FNB(_1);
		staticActor._0024Pgd(_1);
		int num2 = num + 1;
		ConfigDataCharacterStargazingLevelInfo configDataCharacterStargazingLevelInfo = staticActor._0024rgd(_1, num2);
		if (configDataCharacterStargazingLevelInfo != null)
		{
			foreach (ItemInfo material in configDataCharacterStargazingLevelInfo.Materials)
			{
				m_compBagBase._0024ocD(material.ItemType, material.ItemId, material.Count, GameFunctionType.GameFunctionType_CharacterStargazingLevelUp);
			}
		}
		if (num > 0)
		{
			List<CharacterFetterInfo> list2 = _0024FNB(_1);
			_0024GNB(_1, list, list2);
		}
		int num3 = ((num <= 0) ? 1 : 2);
		m_operatorLog.OutputCharDestinyLog(_1, staticActor._0024fbC(), staticActor._0024FbC(), num3, _1, staticActor._0024Rgd(_1));
		m_operatorLog.OutputWebActivityDevelop(WebActivityEventId.WebActivityEventId_StargazingStepLevelUp);
	}

	public IEnumerable<CharacterStargazingStepInfo> _0024IiD(int _1)
	{
		return _0024ahD(_1)?._0024hjC();
	}

	public bool _0024jiD(int _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024sgd(out _1))
		{
			return false;
		}
		if (m_compBagBase._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		return true;
	}

	public void _0024JiD(int _1)
	{
		_0024ahD(_1)?._0024Sgd();
	}

	public bool _0024kiD(int _1, int _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024ugd(_1, out _1))
		{
			return false;
		}
		if (m_compBagBase._0024tcD())
		{
			_1 = 3001;
			return false;
		}
		return true;
	}

	public void _0024KiD(int _1, int _1)
	{
		_0024ahD(_1)?._0024vgd(_1);
	}

	public bool _0024liD(int _1, out int _1)
	{
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		return staticActor._0024Vgd(out _1);
	}

	public bool _0024LiD(int _1, int _1, out int _1)
	{
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		if (!staticActor._0024wgd(_1, out _1))
		{
			return false;
		}
		int num = staticActor._0024IjC(_1).Level + 1;
		ConfigDataCharacterStargazingLevelInfo configDataCharacterStargazingLevelInfo = staticActor._0024rgd(_1, num);
		if (configDataCharacterStargazingLevelInfo.Materials.Count > 0 && !m_compBagBase._0024ucD(configDataCharacterStargazingLevelInfo.Materials))
		{
			_1 = 3002;
			return false;
		}
		return true;
	}

	public bool _0024miD(int _1, int _1, out int _1)
	{
		if (!_0024LiD(_1, _1, out _1))
		{
			return false;
		}
		IStaticActor staticActor = _0024ahD(_1);
		staticActor._0024Wgd(_1);
		int level = staticActor._0024IjC(_1).Level;
		foreach (ItemInfo material in staticActor._0024rgd(_1, level).Materials)
		{
			m_compBagBase._0024ocD(material.ItemType, material.ItemId, material.Count, GameFunctionType.GameFunctionType_FetterBigStar);
		}
		int num = ((level <= 1) ? 1 : 2);
		m_operatorLog.OutputCharDestinyLog(_1, staticActor._0024fbC(), staticActor._0024FbC(), num, _1, level);
		return true;
	}

	public bool _0024MiD(int _1, int _1, out int _1)
	{
		_1 = 0;
		IStaticActor staticActor = _0024ahD(_1);
		if (staticActor == null)
		{
			_1 = 3200;
			return false;
		}
		CharacterStargazingStepInfo characterStargazingStepInfo = staticActor._0024IjC(_1);
		if (characterStargazingStepInfo == null || characterStargazingStepInfo.Level < 0)
		{
			_1 = -33;
			return false;
		}
		return true;
	}

	public bool _0024niD(int _1, int _1, out int _1)
	{
		if (!_0024MiD(_1, _1, out _1))
		{
			return false;
		}
		_0024ahD(_1)._0024xgd(_1);
		return true;
	}

	public int _0024NiD(int _1)
	{
		return _0024AhD().Count((IStaticActor staticActor) => staticActor._0024tgd() >= _1);
	}

	public int _0024oiD(int _1)
	{
		return _0024AhD().Count((IStaticActor staticActor) => staticActor._0024kjC() >= _1);
	}

	public int _0024OiD()
	{
		return m_charId2Actors.Count;
	}

	public bool _0024piD(int _1, int _1, int _1, out int _1)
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
		if (!_0024WnB(_1, out var _2, out _1))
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
		if (_0024xnB(_1, _1) >= _1)
		{
			_1 = 12853;
			return false;
		}
		if (_0024PiD(_1, _1, _1) > _2._0024jgd())
		{
			_1 = 4409;
			return false;
		}
		IList<ItemInfo> list = _0024qiD(_1, _1, _1);
		if (!m_compBagBase._0024ucD(list))
		{
			_1 = 3002;
			return false;
		}
		_1 = 0;
		return true;
	}

	public int _0024PiD(int _1, int _1, int _1)
	{
		int actorStepLevel = _0024xnB(_1, _1);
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

	public IList<ItemInfo> _0024qiD(int _1, int _1, int _1)
	{
		int num = _0024xnB(_1, _1);
		List<ItemInfo> list = new List<ItemInfo>();
		foreach (KeyValuePair<int, ConfigDataCharacterStargazingLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterStargazingLevelInfo())
		{
			if (item.Value.StepId == _1 && item.Value.Level > num && item.Value.Level <= _1)
			{
				list.AddRange(item.Value.Materials);
			}
		}
		return BagItemHelper._0024qKB(list);
	}

	public void _0024QiD(int _1, int _1, int _1)
	{
		IList<ItemInfo> list = _0024qiD(_1, _1, _1);
		m_compBagBase._0024rcD(list, GameFunctionType.GameFunctionType_GrazingLevelUpOneClick);
		IStaticActor staticActor = _0024ahD(_1);
		ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(_1);
		int num = _0024xnB(_1, _1);
		if (configDataCharacterStargazingStepInfo.StepType == StargazingStepType.StargazingStepType_Normal)
		{
			for (int i = num; i < _1; i++)
			{
				staticActor._0024Pgd(_1);
			}
		}
		else
		{
			for (int j = num; j < _1; j++)
			{
				staticActor._0024Wgd(_1);
			}
		}
	}

	public bool _0024riD(int _1, int _1, out int _1)
	{
		if (!_0024WnB(_1, out var _2, out _1))
		{
			return false;
		}
		if (!_2._0024yHd(_1, out _1))
		{
			return false;
		}
		List<ItemInfo> list = new List<ItemInfo>();
		for (int i = _2._0024vDC(); i < _1; i++)
		{
			list.AddRange(_2._0024gid(i));
		}
		if (!m_compBagBase._0024ucD(list))
		{
			_1 = 3002;
			return false;
		}
		return true;
	}

	public bool _0024RiD(int _1, int _1, ref int _1, out int _1)
	{
		if (!_0024riD(_1, _1, out _1))
		{
			return false;
		}
		IStaticActor staticActor = _0024ahD(_1);
		List<ItemInfo> list = new List<ItemInfo>();
		for (int i = staticActor._0024vDC(); i < _1; i++)
		{
			list.AddRange(staticActor._0024gid(i));
		}
		m_compBagBase._0024rcD(list, GameFunctionType.GameFunctionType_WeaponEnhance);
		int num = staticActor._0024vDC();
		if (!staticActor._0024YHd(_1, ref _1, out _1))
		{
			return false;
		}
		int num2 = staticActor._0024vDC();
		if (num != num2)
		{
			m_operatorLog.OutputCharWeaponLevelUpLog(_1, staticActor._0024fbC(), staticActor._0024FbC(), num, num2);
			m_operatorLog.OutputWebActivityDevelop(WebActivityEventId.WebActivityEventId_WeaponEnhance);
		}
		return true;
	}

	public bool _0024siD(int _1, out int _1)
	{
		if (!_0024WnB(_1, out var _2, out _1))
		{
			return false;
		}
		if (!_2._0024aid(out _1))
		{
			return false;
		}
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = _2._0024WDC();
		if (!m_compBagBase._0024ucD(configDataWeaponGradeInfo.NeedItems))
		{
			_1 = 3002;
			return false;
		}
		if (configDataWeaponGradeInfo.NeedRecipeId != 0 && !m_compBagBase._0024ycD(ItemType.ItemType_WeaponRecipe, configDataWeaponGradeInfo.NeedRecipeId, 1))
		{
			_1 = 3002;
			return false;
		}
		return true;
	}

	public bool _0024SiD(int _1, out int _1)
	{
		if (!_0024siD(_1, out _1))
		{
			return false;
		}
		IStaticActor staticActor = _0024ahD(_1);
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = staticActor._0024WDC();
		string text = configDataWeaponGradeInfo.NeedRecipeId.ToString();
		m_compBagBase._0024rcD(configDataWeaponGradeInfo.NeedItems, GameFunctionType.GameFunctionType_WeaponGradeUp, text);
		if (configDataWeaponGradeInfo.NeedRecipeId != 0)
		{
			m_compBagBase._0024ocD(ItemType.ItemType_WeaponRecipe, configDataWeaponGradeInfo.NeedRecipeId, 1, GameFunctionType.GameFunctionType_WeaponGradeUp, text);
		}
		staticActor._0024Aid();
		return true;
	}

	public bool _0024tiD(int _1, long _1, int _1, out int _1)
	{
		if (!_0024TiD(_1, _1, _1, out _1, out var _2, out var _3))
		{
			return false;
		}
		if (!_2._0024bid(_3, _1, out _1))
		{
			return false;
		}
		long num = _2._0024eid(_1);
		if (_1 == num)
		{
			_1 = 3715;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024TiD(int _1, long _1, int _1, out int _1, out IStaticActor _1, out SoulItemInfo _1)
	{
		_1 = null;
		_1 = null;
		if (!_0024WnB(_1, out _1, out _1))
		{
			return false;
		}
		_1 = m_compBagBase._0024lcD<SoulItemInfo>(_1);
		if (_1 == null)
		{
			_1 = 3003;
			return false;
		}
		if (!_1._0024Bid(_1, _1, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024uiD(int _1, long _1, int _1, out int _1)
	{
		if (!_0024tiD(_1, _1, _1, out _1))
		{
			return false;
		}
		IStaticActor staticActor = _0024ahD(_1);
		int num = m_compBagBase._0024ZCD(_1);
		if (num > 0 && !_0024UiD(num, _1, out _1))
		{
			return false;
		}
		long num2 = staticActor._0024eid(_1);
		if (num2 != 0L && num2 != long.MinValue && num2 != long.MaxValue && !_0024viD(_1, num2, out _1))
		{
			return false;
		}
		if (num > 0 && !_0024viD(num, _1, out _1))
		{
			return false;
		}
		SoulItemInfo soulItemInfo = m_compBagBase._0024lcD<SoulItemInfo>(_1);
		if (!staticActor._0024cid(soulItemInfo, _1, out _1))
		{
			return false;
		}
		m_compBagBase._0024XCD(_1, staticActor._0024QeC());
		GameEvent gameEvent = new GameEventDefault(GameEventIdDefine.CharacterInlaySoul, _1);
		m_compPipeBase._0024AnD(gameEvent);
		m_operatorLog.OutputCharSoulLog(_1, staticActor._0024fbC(), staticActor._0024FbC(), HeroSoulAction.HeroSoulAction_Inlay, _1, soulItemInfo.m_itemId, _1, soulItemInfo.Level);
		return true;
	}

	public bool _0024UiD(int _1, long _1, out int _1)
	{
		if (!_0024WnB(_1, out var _2, out _1))
		{
			return false;
		}
		if (!_2._0024Cid(_1, out _1))
		{
			return false;
		}
		return true;
	}

	public bool _0024viD(int _1, long _1, out int _1)
	{
		if (!_0024UiD(_1, _1, out _1))
		{
			return false;
		}
		IStaticActor staticActor = _0024ahD(_1);
		if (!staticActor._0024did(_1, out _1))
		{
			return false;
		}
		m_compBagBase._0024yCD(_1);
		GameEvent gameEvent = new GameEventDefault(GameEventIdDefine.CharacterTakeDownSoul, _1);
		m_compPipeBase._0024AnD(gameEvent);
		int num = staticActor._0024Fid(_1);
		SoulItemInfo soulItemInfo = m_compBagBase._0024lcD<SoulItemInfo>(_1);
		m_operatorLog.OutputCharSoulLog(_1, staticActor._0024fbC(), staticActor._0024FbC(), HeroSoulAction.HeroSoulAction_TakeDown, num, soulItemInfo.m_itemId, _1, soulItemInfo.Level);
		_1 = 0;
		return true;
	}
}
