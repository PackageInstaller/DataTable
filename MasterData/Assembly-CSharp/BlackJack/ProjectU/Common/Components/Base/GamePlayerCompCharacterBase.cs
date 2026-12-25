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

public class GamePlayerCompCharacterBase : GamePlayerCompBase, IGamePlayerCompCharacterBase, IGamePlayerCharacterBase, IGamePlayerComp, IGameEventPipeListener, IGamePlayerActorEnv
{
	private class ExpItemInfo
	{
		[CompilerGenerated]
		private int _0024Pjb;

		[CompilerGenerated]
		private int _0024qjb;

		[CompilerGenerated]
		private int _0024Qjb;

		[CompilerGenerated]
		private Rarity _0024rjb;

		public int ItemId
		{
			[CompilerGenerated]
			get
			{
				return _0024Pjb;
			}
			[CompilerGenerated]
			set
			{
				_0024Pjb = value;
			}
		}

		public int ExpPerItem
		{
			[CompilerGenerated]
			get
			{
				return _0024qjb;
			}
			[CompilerGenerated]
			set
			{
				_0024qjb = value;
			}
		}

		public int Count
		{
			[CompilerGenerated]
			get
			{
				return _0024Qjb;
			}
			[CompilerGenerated]
			set
			{
				_0024Qjb = value;
			}
		}

		public Rarity Rarity
		{
			[CompilerGenerated]
			get
			{
				return _0024rjb;
			}
			[CompilerGenerated]
			set
			{
				_0024rjb = value;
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

	private IGamePlayerCompPeakArenaBase _0024ljb;

	private IGamePlayerCompEquipSeparatorBase _0024Ljb;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	private IGamePlayerCompFengShenBase _0024mjb;

	private IGamePlayerCompBotGameBase _0024Mjb;

	protected IOperateLog m_operatorLog;

	protected Dictionary<int, IStaticActor> m_charId2Actors = new Dictionary<int, IStaticActor>();

	private readonly Dictionary<int, List<IStaticActor>> _0024Njb = new Dictionary<int, List<IStaticActor>>();

	protected readonly Dictionary<int, HashSet<int>> m_killEffectId2CharIdSet = new Dictionary<int, HashSet<int>>();

	[CompilerGenerated]
	private Action<int, int, int> _0024ojb;

	protected readonly Dictionary<int, int> m_joinCharToGodDemonChar = new Dictionary<int, int>();

	protected static Dictionary<int, int> s_refinedCountWeights;

	protected static int s_slotCount;

	[CompilerGenerated]
	private Action<int, int, int> _0024Ojb;

	[CompilerGenerated]
	private Action<int, int> _0024pjb;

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
			Action<int, int, int> action = _0024ojb;
			Action<int, int, int> action2;
			do
			{
				action2 = action;
				Action<int, int, int> value2 = (Action<int, int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024ojb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int, int> action = _0024ojb;
			Action<int, int, int> action2;
			do
			{
				action2 = action;
				Action<int, int, int> value2 = (Action<int, int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024ojb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int, int, int> EventOnStargazingStepLevelUp
	{
		[CompilerGenerated]
		add
		{
			Action<int, int, int> action = _0024Ojb;
			Action<int, int, int> action2;
			do
			{
				action2 = action;
				Action<int, int, int> value2 = (Action<int, int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Ojb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int, int> action = _0024Ojb;
			Action<int, int, int> action2;
			do
			{
				action2 = action;
				Action<int, int, int> value2 = (Action<int, int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Ojb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<int, int> EventOnStargazingStepUnlock
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = _0024pjb;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024pjb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = _0024pjb;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024pjb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public bool _0024ZQe(int p1, int p2)
	{
		return m_dcBase._0024bpE(p1, p2);
	}

	public void _0024are(Dictionary<int, List<int>> p1)
	{
		m_dcBase._0024ApE(p1);
	}

	public GamePlayerCompCharacterBase(IGamePlayerCompOwner p1)
		: base(p1)
	{
	}

	public override void _0024Bxd()
	{
		base._0024Bxd();
		if (m_compOperationalActivityBase == null)
		{
			return;
		}
		m_compOperationalActivityBase.EventOnAddNewOperationActivity -= (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_CharacterExclusiveMaterialExchange)
			{
				_0024OrB("GamePlayerCompCharacterBase OnAddNewOperationActivity userId={0} ClearCharacterExclusiveMaterialExchangeInfo", m_compBasicBase._0024qkD());
				m_dcBase._0024zwe();
			}
		};
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024NrB()._0024XQd();
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compBasicBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compDataStatisticsBase = _0024NrB()._0024aQD<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		m_compClimbTowerBase = _0024NrB()._0024aQD<IGamePlayerCompClimbTowerBase>("ClimbTower");
		m_compBattleBase = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		m_compConditionBase = _0024NrB()._0024aQD<IGamePlayerCompConditionBase>("Condition");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compYunShanBase = _0024NrB()._0024aQD<IGamePlayerCompYunShanBase>("YunShan");
		m_compCustomizedCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCustomizedCharacterBase>("CustomizedCharacter");
		m_compSelfBuildSectBase = _0024NrB()._0024aQD<IGamePlayerCompSelfBuildSectBase>("SelfBuildSect");
		m_compSouShenBase = _0024NrB()._0024aQD<IGamePlayerCompSouShenBase>("SouShen");
		_0024ljb = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		_0024Ljb = _0024NrB()._0024aQD<IGamePlayerCompEquipSeparatorBase>("EquipSeparator");
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024mjb = _0024NrB()._0024aQD<IGamePlayerCompFengShenBase>("FengShen");
		_0024Mjb = _0024NrB()._0024aQD<IGamePlayerCompBotGameBase>("BotGame");
		m_operatorLog = _0024NrB()._0024bQD().GetOperateLog();
		m_compPipeBase._0024RtD(this);
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		_0024opB();
		_0024OpB();
		_0024bpB();
		_0024fpB();
		_0024FpB();
		_0024gpB();
		_0024ppB();
		_0024BpB();
		_0024OPB();
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			if (p1._0024fke() == OperationalActivityType.OperationalActivityType_CharacterExclusiveMaterialExchange)
			{
				_0024OrB("GamePlayerCompCharacterBase OnAddNewOperationActivity userId={0} ClearCharacterExclusiveMaterialExchangeInfo", m_compBasicBase._0024qkD());
				m_dcBase._0024zwe();
			}
		};
		return true;
	}

	private void _0024ZOB(ILBOperationalActivityBase p1)
	{
		if (p1._0024fke() == OperationalActivityType.OperationalActivityType_CharacterExclusiveMaterialExchange)
		{
			_0024OrB("GamePlayerCompCharacterBase OnAddNewOperationActivity userId={0} ClearCharacterExclusiveMaterialExchangeInfo", m_compBasicBase._0024qkD());
			m_dcBase._0024zwe();
		}
	}

	public override string GetName()
	{
		return "Character";
	}

	public CharacterInfo _0024qnD(int p1)
	{
		return m_dcBase._0024kwe(p1);
	}

	protected virtual IStaticActorCharacterDCProvider _0024QnD(CharacterInfo p1, SoulItemInfo[] p2, Dictionary<CharacterEquipType, InstanceBagItem> p3)
	{
		StaticActorCharacterDataContainer staticActorCharacterDataContainer = new StaticActorCharacterDataContainer(p1, p2, p3);
		staticActorCharacterDataContainer._0024xRb((CharacterInfo characterInfo) =>
		{
			if (characterInfo != null)
			{
				int charId = characterInfo.CharId;
				GameEventDefault p4 = new GameEventDefault(GameEventIdDefine.CharacterUpdate, charId);
				m_compPipeBase._0024StD(p4);
				m_dcBase._0024Mwe(characterInfo);
			}
		});
		return new StaticActorCharacterDCProvider(staticActorCharacterDataContainer);
	}

	protected virtual void _0024rnD(IStaticActor p1)
	{
		p1._0024NMd(_0024Ojb);
		p1._0024OMd(_0024pjb);
		p1._0024QMd((int num2, int num) =>
		{
		});
		p1._0024PMd((int num2, int num) =>
		{
		});
		p1._0024RMd((int num) =>
		{
			_0024mpB(num);
			GameEventDefault p2 = new GameEventDefault(GameEventIdDefine.CharacterBattlePowerUp, num);
			m_compPipeBase._0024StD(p2);
		});
		p1._0024UMd((int num, int num2, int num3) =>
		{
			_0024aPB(num, num2, num3);
			GameEventDefault p2 = new GameEventDefault(GameEventIdDefine.DivineWeaponSkillLevelChange, num, num2, num3);
			m_compEventPipeBase._0024StD(p2);
		});
		p1._0024VMd((int p2, int p3) =>
		{
			m_compPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.CharAddSkin, p2, p3));
		});
	}

	protected virtual IStaticActor _0024RnD(int p1)
	{
		IStaticActor staticActor = null;
		CharacterInfo characterInfo = _0024qnD(p1);
		if (characterInfo != null)
		{
			SoulItemInfo[] array = new SoulItemInfo[3];
			for (int i = 0; i < characterInfo.Weapon.SoulStoneInstanceIds.Length; i++)
			{
				long num = characterInfo.Weapon.SoulStoneInstanceIds[i];
				SoulItemInfo soulItemInfo = (array[i] = m_compBagBase._0024LiD<SoulItemInfo>(num));
				if (num > 0 && num != int.MaxValue && soulItemInfo == null)
				{
					_0024qrB("{0} find soul failed soul:{1}", m_compBasicBase._0024qkD(), num);
				}
			}
			Dictionary<CharacterEquipType, InstanceBagItem> dictionary = new Dictionary<CharacterEquipType, InstanceBagItem>(EqualityComparer.m_characterEquipTypeComparer);
			foreach (KeyValuePair<CharacterEquipType, CharacterEquipInfo> equipInfo in characterInfo.EquipInfos)
			{
				long scrollInstanceId = equipInfo.Value.ScrollInstanceId;
				if (scrollInstanceId != 0L)
				{
					InstanceBagItem instanceBagItem = m_compBagBase._0024LiD<InstanceBagItem>(scrollInstanceId);
					if (instanceBagItem == null)
					{
						_0024qrB("{0} don not find scroll instanceId:{1}", m_compBasicBase._0024qkD(), scrollInstanceId);
					}
					else
					{
						dictionary.set_Item(equipInfo.Key, instanceBagItem);
					}
				}
			}
			List<CharacterFetterInfo> list = _0024nND();
			if (list != null)
			{
				characterInfo.m_fetterInfos.Clear();
				characterInfo.m_fetterInfos.AddRange(list);
			}
			IStaticActorCharacterDCProvider p2 = _0024QnD(characterInfo, array, dictionary);
			staticActor = StaticActor.Builder._0024VOB(characterInfo, this, p2, PropertiesCalculaterPoolManager.Instance._0024tw(PropertiesCalculaterType.PropertiesCalculaterType_NoCache, p2: true));
			if (staticActor != null)
			{
				_0024rnD(staticActor);
			}
			else
			{
				_0024qrB("GamePlayerCompCharacterBase::CreateStaticActor actor init fail charId:{0}", p1);
			}
		}
		else
		{
			_0024qrB("CreateStaticActor Failed, UserId={0} CharId={1}", m_compBasicBase._0024qkD(), p1);
		}
		return staticActor;
	}

	public IStaticActor _0024snD(int p1)
	{
		m_charId2Actors.TryGetValue(p1, out var value);
		return value;
	}

	private bool _0024apB(int p1, out IStaticActor p2, out int p3)
	{
		p2 = _0024snD(p1);
		if (p2 == null)
		{
			p3 = 3200;
			return false;
		}
		p3 = 0;
		return true;
	}

	private int _0024ApB(int p1, int p2)
	{
		IStaticActor staticActor = _0024snD(p1);
		ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(p2);
		int result = 0;
		if (configDataCharacterStargazingStepInfo.StepType == StargazingStepType.StargazingStepType_Normal)
		{
			result = staticActor._0024wLd(p2);
		}
		else if (configDataCharacterStargazingStepInfo.StepType == StargazingStepType.StargazingStepType_BigStar)
		{
			result = staticActor._0024Cmd(p2);
		}
		return result;
	}

	public IEnumerable<IStaticActor> _0024SnD()
	{
		return m_charId2Actors.Values;
	}

	public IEnumerable<IStaticActor> _0024tnD(IEnumerable<int> p1)
	{
		foreach (int item in p1)
		{
			IStaticActor staticActor = _0024snD(item);
			if (staticActor != null)
			{
				yield return staticActor;
			}
		}
	}

	public bool _0024TnD(Predicate<IStaticActor> p1, out List<IStaticActor> p2, bool p3 = false, IEnumerable<int> p4 = null)
	{
		p2 = new List<IStaticActor>();
		if (p4 != null)
		{
			foreach (int item in p4)
			{
				IStaticActor staticActor = _0024snD(item);
				if (staticActor != null && p1(staticActor))
				{
					p2.Add(staticActor);
					if (p3)
					{
						break;
					}
				}
			}
		}
		else
		{
			foreach (IStaticActor item2 in _0024SnD())
			{
				if (item2 != null && p1(item2))
				{
					p2.Add(item2);
					if (p3)
					{
						break;
					}
				}
			}
		}
		return p2.Count > 0;
	}

	protected void _0024bpB()
	{
		m_charId2Actors.Clear();
		_0024Njb.Clear();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		List<int> list = new List<int>();
		foreach (CharacterInfo item in _0024UnD())
		{
			list.Add(item.CharId);
			dictionary.set_Item(item.CharId, item.BattlePower);
		}
		int num = 0;
		foreach (int item2 in list)
		{
			IStaticActor staticActor = _0024RnD(item2);
			if (staticActor != null)
			{
				m_charId2Actors.Add(item2, staticActor);
				_0024upB(staticActor);
				int num2 = staticActor._0024AKC();
				num += num2;
			}
		}
		if (num != _0024iND())
		{
			m_dcBase._0024Qwe(num);
		}
		foreach (KeyValuePair<int, int> item3 in dictionary)
		{
			IStaticActor staticActor2 = _0024snD(item3.Key);
			if (staticActor2 != null && item3.Value != staticActor2._0024AKC())
			{
				_0024ipB(item3.Key);
			}
		}
	}

	private void _0024BpB()
	{
		m_killEffectId2CharIdSet.Clear();
		foreach (IStaticActor item in _0024SnD())
		{
			int num = item._0024kJC();
			if (num != 0)
			{
				if (m_killEffectId2CharIdSet.ContainsKey(num))
				{
					m_killEffectId2CharIdSet.get_Item(num).Add(item._0024IJC());
					continue;
				}
				m_killEffectId2CharIdSet.set_Item(num, new HashSet<int> { item._0024IJC() });
			}
		}
	}

	public bool _0024cpB(int p1, List<BagItem> p2, out int p3)
	{
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			p3 = 3200;
			return false;
		}
		if (!staticActor._0024mmd(out p3))
		{
			return false;
		}
		if (p2 == null || p2.Count == 0)
		{
			p3 = 3233;
			return false;
		}
		p2 = BagItemHelper._0024vmB(p2);
		foreach (BagItem item in p2)
		{
			if (item.m_count <= 0)
			{
				p3 = -33;
				return false;
			}
			if (item.ItemConfig.FunType != ItemFunType.ItemFunType_AddCharacterExp)
			{
				p3 = 3004;
				return false;
			}
			if (!m_compBagBase._0024YiD(item.m_type, item.m_itemId, item.m_count))
			{
				p3 = 3002;
				return false;
			}
		}
		return true;
	}

	public void _0024unD(int p1, int p2, GameFunctionType p3)
	{
		_0024snD(p1)?._0024fmd(p2, p3);
	}

	public IEnumerable<CharacterInfo> _0024UnD()
	{
		return m_dcBase._0024mwe();
	}

	public bool _0024vnD(int p1, out int p2)
	{
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			p2 = 3200;
			return false;
		}
		if (!staticActor._0024imd(out p2))
		{
			return false;
		}
		IEnumerable<ItemInfo> p3 = _0024CpB(p1);
		if (!m_compBagBase._0024UiD(p3))
		{
			p2 = 3203;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024VnD(int p1, out int p2)
	{
		if (!_0024vnD(p1, out p2))
		{
			return false;
		}
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			p2 = 3200;
			return false;
		}
		IEnumerable<ItemInfo> p3 = _0024CpB(p1);
		List<CharacterFetterInfo> p4 = _0024jpB(p1);
		if (!staticActor._0024Imd(out p2))
		{
			return false;
		}
		m_compBagBase._0024RiD(p3, GameFunctionType.GameFunctionType_CharacterStarUp);
		List<CharacterFetterInfo> p5 = _0024jpB(p1);
		_0024kpB(p1, p4, p5);
		return true;
	}

	protected IEnumerable<ItemInfo> _0024CpB(int p1)
	{
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			return EnumerableEmptyRefs.EmptyItemInfos;
		}
		List<ItemInfo> list = new List<ItemInfo>();
		ItemInfo itemInfo = staticActor._0024jmd();
		list.Add(itemInfo);
		if (m_compBagBase._0024viD(itemInfo))
		{
			return list;
		}
		if (staticActor._0024jJC() != Rarity.Rarity_SSR)
		{
			return list;
		}
		if (ComponentConstDefine.Character.LeadingRole.Contains(staticActor._0024IJC()))
		{
			return list;
		}
		int num = 0;
		int count = itemInfo.Count;
		BagItem bagItem = m_compBagBase._0024liD<BagItem>(itemInfo.ItemType, itemInfo.ItemId);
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

	public int _0024wnD()
	{
		IEnumerable<BagItem> enumerable = m_compBagBase._0024NiD<BagItem>(ItemFunType.ItemFunType_InnerPowerPoint);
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

	public bool _0024WnD(int p1, InnerPowerBranch p2, out int p3)
	{
		if (!_0024apB(p1, out var p4, out p3))
		{
			return false;
		}
		int num = _0024wnD();
		int num2 = p4._0024And();
		int num3 = p4._0024and(p2);
		int num4 = m_compBagBase._0024FjD(p1);
		if (num + num2 + num4 < num3)
		{
			p3 = 3224;
			return false;
		}
		if (!p4._0024YMd(p2, out p3))
		{
			return false;
		}
		IEnumerable<ItemInfo> p5 = p4._0024ZMd(p2);
		if (!m_compBagBase._0024UiD(p5))
		{
			p3 = 3002;
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024xnD(int p1, int p2, InnerPowerBranch p3, out int p4)
	{
		if (!_0024apB(p1, out var actor, out p4))
		{
			return false;
		}
		ConfigDataInnerPowerUnitInfo configDataInnerPowerUnitInfo = actor._0024yMd(p3);
		if (configDataInnerPowerUnitInfo == null)
		{
			p4 = int.MinValue;
			return false;
		}
		int iD = configDataInnerPowerUnitInfo.ID;
		List<int> list = actor._0024cnd(p3, p2);
		if (!list.Any())
		{
			p4 = int.MinValue;
			return false;
		}
		int num = _0024wnD();
		int num2 = actor._0024And();
		int needPointCount = 0;
		int num3 = m_compBagBase._0024FjD(p1);
		list.ForEach((int p5) =>
		{
			needPointCount += actor._0024Bnd(p5);
		});
		if (num + num2 + num3 < needPointCount)
		{
			p4 = 3224;
			return false;
		}
		foreach (int item in list)
		{
			if (!actor._0024YMd(p3, out p4, item))
			{
				return false;
			}
		}
		if ((from anon in _0024YnD(p1, p3, iD, p2).Select((KeyValuePair<int, int> keyValuePair2) =>
			{
				IConfigDataLoader instance = ConfigDataLoader.Instance;
				KeyValuePair<int, int> keyValuePair = keyValuePair2;
				return new
				{
					p1 = keyValuePair2,
					p2 = instance.GetConfigDataItemInfo(keyValuePair.Key)
				};
			})
			where !m_compBagBase._0024YiD(anon.itemConf.ItemType, anon.itemConf.ID, anon.pair.Value)
			select anon.pair).Any())
		{
			p4 = 3002;
			return false;
		}
		p4 = 0;
		return true;
	}

	public virtual bool _0024XnD(int p1, InnerPowerBranch p2, out int p3)
	{
		if (!_0024WnD(p1, p2, out p3))
		{
			return false;
		}
		return _0024PpB(p1, p2, out p3);
	}

	public void _0024ynD(int p1, InnerPowerBranch p2, int p3, bool p4 = false)
	{
		int unusedErrCode;
		_0024snD(p1)._0024cnd(p2, p3).ForEach((int num) =>
		{
			_0024PpB(p1, p2, out unusedErrCode, p4);
		});
	}

	public Dictionary<int, int> _0024YnD(int p1, InnerPowerBranch p2, int p3, int p4)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		IStaticActor actor = _0024snD(p1);
		List<int> source = actor._0024cnd(p2, p4);
		List<ItemInfo> list = new List<ItemInfo>();
		foreach (IEnumerable<ItemInfo> item in source.Select((int p5) => actor._0024ZMd(p2, p5)))
		{
			list.AddRange(item);
		}
		foreach (ItemInfo item2 in BagItemHelper._0024XmB(list))
		{
			m_compBagBase._0024ViD<BagItem>(item2.ItemType, item2.ItemId);
			dictionary.Add(item2.ItemId, item2.Count);
		}
		return dictionary;
	}

	public bool _0024znD(int p1, int p2, out int p3)
	{
		if (!_0024apB(p1, out var p4, out p3))
		{
			return false;
		}
		if (!p4._0024zHC(p2, out p3))
		{
			return false;
		}
		ConfigDataCharacterReInforceInfo configDataCharacterReInforceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(p2);
		int num = m_compBagBase._0024JjD();
		foreach (ItemInfo unlockNeedItem in configDataCharacterReInforceInfo.UnlockNeedItems)
		{
			if (unlockNeedItem.ItemId != num)
			{
				if (!m_compBagBase._0024viD(unlockNeedItem))
				{
					p3 = 3002;
					return false;
				}
				continue;
			}
			int num2 = m_compBagBase._0024jjD(p1);
			int num3 = m_compBagBase._0024liD<BagItem>(unlockNeedItem.ItemType, unlockNeedItem.ItemId)?.m_count ?? 0;
			if (num2 + num3 < unlockNeedItem.Count)
			{
				p3 = 3002;
				return false;
			}
		}
		return true;
	}

	public bool _0024ZnD(int p1, int p2, out int p3)
	{
		if (!_0024znD(p1, p2, out p3))
		{
			return false;
		}
		_0024snD(p1)._0024ZHC(p2);
		GameEventDefault p4 = new GameEventDefault(GameEventIdDefine.ReInforceUnlock, p1, p2);
		m_compEventPipeBase._0024StD(p4);
		ConfigDataCharacterReInforceInfo configDataCharacterReInforceInfo = ConfigDataLoader.Instance.GetConfigDataCharacterReInforceInfo(p2);
		if (configDataCharacterReInforceInfo != null)
		{
			int num = m_compBagBase._0024JjD();
			foreach (ItemInfo unlockNeedItem in configDataCharacterReInforceInfo.UnlockNeedItems)
			{
				string text = p1.ToString() ?? "";
				if (unlockNeedItem.ItemId != num)
				{
					m_compBagBase._0024QiD(unlockNeedItem, GameFunctionType.GameFunctionType_ReInforceSystem, text);
					continue;
				}
				int num2 = m_compBagBase._0024jjD(p1);
				if (unlockNeedItem.Count > num2)
				{
					m_compBagBase._0024kjD(p1, num2, GameFunctionType.GameFunctionType_ReInforceSystem, text);
					m_compBagBase._0024OiD(unlockNeedItem.ItemType, unlockNeedItem.ItemId, unlockNeedItem.Count - num2, GameFunctionType.GameFunctionType_ReInforceSystem, text);
					_0024RpB(p1, unlockNeedItem.Count - num2);
				}
				else
				{
					m_compBagBase._0024kjD(p1, unlockNeedItem.Count, GameFunctionType.GameFunctionType_ReInforceSystem, text);
				}
			}
		}
		return true;
	}

	public bool _0024aND(int p1, int p2)
	{
		return _0024snD(p1)?._0024aiC().Contains(p2) ?? false;
	}

	public bool _0024AND(CharacterInfo p1, GameFunctionType p2)
	{
		if (p1 == null)
		{
			return false;
		}
		if (m_dcBase._0024kwe(p1.CharId) != null)
		{
			return false;
		}
		List<CharacterFetterInfo> p3 = _0024jpB(p1.CharId);
		m_dcBase._0024Nwe(p1);
		if (!m_charId2Actors.TryGetValue(p1.CharId, out var value))
		{
			value = _0024RnD(p1.CharId);
			if (value == null)
			{
				_0024qrB("CreateStaticActor failed charId:" + p1.CharId);
				return false;
			}
			m_charId2Actors.Add(p1.CharId, value);
			_0024upB(value);
		}
		_0024dpB(p1.CharId);
		_0024DpB(p1.CharId);
		List<CharacterFetterInfo> p4 = _0024jpB(p1.CharId);
		_0024kpB(p1.CharId, p3, p4);
		GameEventDefault p5 = new GameEventDefault(GameEventIdDefine.CharacterAdd, p1.CharId);
		m_compPipeBase._0024StD(p5);
		m_operatorLog.OutputCharLevelUp(p1.CharId, HeroLevelAction.HeroLevelAction_Get, p2, 1, 1);
		_0024npB(p1.CharId, 1);
		return true;
	}

	private void _0024dpB(int p1)
	{
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			return;
		}
		IEnumerable<BagItem> enumerable = m_compBagBase._0024miD<BagItem>(ItemType.ItemType_CharacterSkin);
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
				if (configDataCharacterShowInfo != null && configDataCharacterShowInfo.OwnerCharId == p1)
				{
					staticActor._0024omd(configDataCharacterShowInfo.ID);
					m_compBagBase._0024riD(item, GameFunctionType.GameFunctionType_None);
				}
			}
		}
	}

	private void _0024DpB(int p1)
	{
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			return;
		}
		IEnumerable<BagItem> enumerable = m_compBagBase._0024miD<BagItem>(ItemType.ItemType_SkillEffect);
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
				if (configDataCharacterSkillEffectInfo != null && configDataCharacterSkillEffectInfo.CharId == p1)
				{
					staticActor._0024Omd(configDataCharacterSkillEffectInfo.ID);
					m_compBagBase._0024riD(item, GameFunctionType.GameFunctionType_None);
				}
			}
		}
	}

	private void _0024epB(CharacterInfo p1)
	{
		if (p1 != null)
		{
			int charId = p1.CharId;
			GameEventDefault p2 = new GameEventDefault(GameEventIdDefine.CharacterUpdate, charId);
			m_compPipeBase._0024StD(p2);
			m_dcBase._0024Mwe(p1);
		}
	}

	public List<IStaticActor> _0024bND(int p1)
	{
		return _0024lpB((IStaticActor staticActor, IStaticActor staticActor2) => (staticActor._0024WgC() > staticActor2._0024WgC()) ? 1 : (-1), p1);
	}

	public int _0024BND(int p1)
	{
		ConfigDataCharacterStarGrowInfo configDataCharacterStarGrowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(p1);
		if (configDataCharacterStarGrowInfo == null)
		{
			return int.MaxValue;
		}
		int num = 1;
		int num2 = 0;
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1);
			if (configDataCharacterBaseInfo == null)
			{
				return int.MaxValue;
			}
			num2 = configDataCharacterStarGrowInfo.ComposeCount;
			num = configDataCharacterBaseInfo.InitStar;
		}
		else
		{
			num = staticActor._0024xgC();
		}
		if (num <= 0)
		{
			_0024qrB("user:{0} character:{1} star less zero!", m_compBasicBase._0024qkD(), p1);
			return int.MaxValue;
		}
		for (int i = num - 1; i < configDataCharacterStarGrowInfo.UpStarCounts.Count; i++)
		{
			num2 += configDataCharacterStarGrowInfo.UpStarCounts.get_Item(i);
		}
		return num2;
	}

	public bool _0024cND(int p1, int p2, out int p3)
	{
		p3 = 0;
		ConfigDataShenlinjindanInfo configDataShenlinjindanInfo = ConfigDataLoader.Instance.GetConfigDataShenlinjindanInfo(p2);
		if (configDataShenlinjindanInfo == null)
		{
			p3 = 3022;
			return false;
		}
		if (!_0024apB(p1, out var p4, out p3))
		{
			return false;
		}
		if (!p4._0024Nnd(configDataShenlinjindanInfo, out p3))
		{
			return false;
		}
		if (!p4._0024ond(configDataShenlinjindanInfo))
		{
			p3 = 3025;
			return false;
		}
		return true;
	}

	public bool _0024CND(int p1, ConfigDataShenlinjindanInfo p2, out int p3)
	{
		p3 = 0;
		if (!_0024apB(p1, out var p4, out p3))
		{
			_0024qrB("UseShenlinjindan failed, StaticActor not found, CharId={0}", p1);
			return false;
		}
		p4._0024nnd(p2);
		return true;
	}

	public bool _0024dND(int p1, out int p2)
	{
		p2 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(p1) == null)
		{
			p2 = 3619;
			return false;
		}
		if (!m_dcBase._0024vwe(p1))
		{
			p2 = 3622;
			return false;
		}
		return true;
	}

	public bool _0024DND(int p1, out int p2)
	{
		p2 = 0;
		if (ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(p1) == null)
		{
			p2 = 3619;
			return false;
		}
		if (!m_dcBase._0024Vwe(p1))
		{
			p2 = 3621;
			return false;
		}
		return true;
	}

	public IEnumerable<int> _0024eND()
	{
		return m_dcBase._0024wwe();
	}

	public bool _0024END(int p1)
	{
		IEnumerable<IStaticActor> enumerable = _0024SnD();
		if (enumerable != null)
		{
			foreach (IStaticActor item in enumerable)
			{
				if (item != null && item._0024Nmd().Contains(p1))
				{
					return true;
				}
			}
		}
		IEnumerable<BagItem> enumerable2 = m_compBagBase._0024miD<BagItem>(ItemType.ItemType_CharacterSkin);
		if (enumerable2 != null)
		{
			foreach (BagItem item2 in enumerable2)
			{
				if (item2.ItemConfig.FunParams.Count > 0 && item2.ItemConfig.FunParams.get_Item(0) == p1)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool _0024fND(int p1)
	{
		return _0024SnD().Any((IStaticActor staticActor) => staticActor._0024Nmd().Contains(p1));
	}

	public bool _0024FND(int p1, int p2, out int p3)
	{
		if (_0024snD(p1) == null)
		{
			p3 = 3200;
			return false;
		}
		if (_0024fND(p2))
		{
			p3 = 3237;
			return false;
		}
		int num = _0024ljb._0024QAe();
		if (num <= 0)
		{
			p3 = 8923;
			return false;
		}
		ConfigDataPeakArenaSeasonInfo configDataPeakArenaSeasonInfo = ConfigDataLoader.Instance.GetConfigDataPeakArenaSeasonInfo(num);
		if (configDataPeakArenaSeasonInfo == null)
		{
			p3 = -111;
			return false;
		}
		ConfigDataCharacterSkinInfo configDataCharacterSkinInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(p2);
		if (configDataCharacterSkinInfo == null)
		{
			p3 = -111;
			return false;
		}
		if (configDataCharacterSkinInfo.UnlockItemId == 0)
		{
			p3 = 3238;
			return false;
		}
		if (configDataCharacterSkinInfo.UnlockItemId != configDataPeakArenaSeasonInfo.SkinUnlockItemId)
		{
			p3 = 3239;
			return false;
		}
		if (!m_compBagBase._0024YiD(ItemType.ItemType_Item, configDataCharacterSkinInfo.UnlockItemId, 1))
		{
			p3 = 3002;
			return false;
		}
		int mainSkinIdInGroup = ConfigDataLoader.Instance.GetMainSkinIdInGroup(p2);
		if (!_0024fND(mainSkinIdInGroup))
		{
			p3 = 3240;
			return false;
		}
		p3 = 0;
		return true;
	}

	public void _0024gND(int p1, out int p2, out int p3)
	{
		p2 = 0;
		p3 = 0;
		ConfigDataCharacterSkinInfo configDataCharacterSkinInfo = ConfigDataLoader.Instance.GetConfigDataCharacterSkinInfo(p1);
		if (configDataCharacterSkinInfo == null)
		{
			return;
		}
		p2 = configDataCharacterSkinInfo.UnlockItemId;
		if (p2 != 0)
		{
			BagItem bagItem = m_compBagBase._0024liD<BagItem>(ItemType.ItemType_Item, p2);
			if (bagItem != null)
			{
				p3 = bagItem.m_count;
			}
		}
	}

	public IStaticActorPool _0024GND(int p1, int p2, BattleType p3 = BattleType.BattleType_None)
	{
		if (BattleStaticVar.mainBattle != null && BattleStaticVar.mainBattle._0024HEC() == BattleType.BattleType_GMTest)
		{
			BattleTeamBase hostTeam = BattleStaticVar.hostTeam;
			if (hostTeam != null)
			{
				EquipSeparatorType p4 = EquipSeparatorType.EquipSeparatorType_Unknow;
				if (hostTeam._0024ciA() == BattleCamp.Attack)
				{
					p4 = EquipSeparatorType.EquipSeparatorType_PVPTestAttack;
				}
				else if (hostTeam._0024ciA() == BattleCamp.Defend)
				{
					p4 = EquipSeparatorType.EquipSeparatorType_PVPTestDefend;
				}
				List<int> p5 = (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataCharacterBaseInfo()
					select keyValuePair.Key).ToList();
				EquipSeparatorStaticActorPool equipSeparatorStaticActorPool = new EquipSeparatorStaticActorPool(_0024Ljb, this, p4, p5);
				if (equipSeparatorStaticActorPool._0024QQd().Count() > 0)
				{
					return equipSeparatorStaticActorPool;
				}
			}
		}
		if (p3 == BattleType.BattleType_None)
		{
			p3 = m_compBattleBase._0024kKd();
		}
		ConfigDataStaticActorPoolInfo staticActorPoolInfo = ConfigDataLoader.Instance.GetConfigDataStaticActorPoolInfo(p1);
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
			List<int> list = null;
			if (staticActorPoolInfo.FilterType == StaticActorPoolFilterType.StaticActorPoolFilterType_Default)
			{
				list = (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataCharacterBaseInfo()
					select keyValuePair.Key).ToList();
			}
			else if (staticActorPoolInfo.FilterType == StaticActorPoolFilterType.StaticActorPoolFilterType_IncludeCharIds)
			{
				list = staticActorPoolInfo.FilterParams;
			}
			else if (staticActorPoolInfo.FilterType == StaticActorPoolFilterType.StaticActorPoolFilterType_ExcludeCharIds)
			{
				list = (from keyValuePair in ConfigDataLoader.Instance.GetAllConfigDataCharacterBaseInfo()
					select keyValuePair.Key into item
					where !staticActorPoolInfo.FilterParams.Contains(item)
					select item).ToList();
			}
			if (list != null)
			{
				return new PresetStaticActorPool(list, staticActorPoolInfo.Param1);
			}
			break;
		}
		case StaticActorPoolType.StaticActorPoolType_Maxed:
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
				return new MaxedStaticActorPool(list2);
			}
			break;
		}
		case StaticActorPoolType.StaticActorPoolType_ClimbTower:
		{
			ConfigDataClimbTowerGameInfo value = ConfigDataLoader.Instance.GetAllConfigDataClimbTowerGameInfo().FirstOrDefault((KeyValuePair<int, ConfigDataClimbTowerGameInfo> keyValuePair) => keyValuePair.Value.ActorPool == p1).Value;
			IClimbTowerGame climbTowerGame = m_compClimbTowerBase._0024GpD(value.ID);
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
		case StaticActorPoolType.StaticActorPoolType_MajorBattleField:
		{
			if (m_compBattleBase._0024kKd() != BattleType.BattleType_MajorBattleField)
			{
				return null;
			}
			IGamePlayerCompMajorBattleFieldBase gamePlayerCompMajorBattleFieldBase = _0024NrB()._0024aQD<IGamePlayerCompMajorBattleFieldBase>("MajorBattleField");
			if (gamePlayerCompMajorBattleFieldBase == null)
			{
				return null;
			}
			int p11 = m_compBattleBase._0024KKd(0);
			int p12 = m_compBattleBase._0024KKd(1);
			return new MajorBattleFieldStaticActorPool(gamePlayerCompMajorBattleFieldBase, p11, p12);
		}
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
				return new EquipSeparatorStaticActorPool(_0024Ljb, this, param, list4);
			}
			break;
		}
		case StaticActorPoolType.StaticActorPoolType_PVP:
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
				return new PVPStaticActorPool(_0024Ljb, this, p3, list3);
			}
			break;
		}
		case StaticActorPoolType.StaticActorPoolType_Mercenary:
		{
			int p13 = _0024iOd();
			if (p2 > 0)
			{
				p13 = p2;
			}
			return new MercenaryStaticActorPool(p13, staticActorPoolInfo.FilterParams);
		}
		case StaticActorPoolType.StaticActorPoolType_Union:
			return new UnionStaticActorPool(this, staticActorPoolInfo.FilterParams, p2);
		case StaticActorPoolType.StaticActorPoolType_FengShen:
			return new FengShenStaticActorPool(_0024mjb);
		case StaticActorPoolType.StaticActorPoolType_RiftLevelMercenary:
		{
			int p9 = 0;
			if (m_compBattleBase._0024kKd() == BattleType.BattleType_Rift)
			{
				p9 = m_compBattleBase._0024KKd(2);
			}
			int p10 = _0024iOd();
			if (p2 > 0)
			{
				p10 = p2;
			}
			return new RiftLevelMercenaryStaticActorPool(p10, p9);
		}
		case StaticActorPoolType.StaticActorPoolType_BotGame:
			return new BotGameStaticActorPool(_0024Mjb, staticActorPoolInfo.Param1);
		case StaticActorPoolType.StaticActorPoolType_BotGameReward:
			return new BotGameRewardStaticActorPool(this, _0024Mjb, staticActorPoolInfo.Param1);
		case StaticActorPoolType.StaticActorPoolType_SwordCompetitionMercenary:
		{
			int p7 = 0;
			if (m_compBattleBase._0024kKd() == BattleType.BattleType_YiJianLu)
			{
				p7 = m_compBattleBase._0024KKd(2);
			}
			int p8 = _0024iOd();
			if (p2 > 0)
			{
				p8 = p2;
			}
			return new SwordLevelMercenaryStaticActorPool(p8, p7);
		}
		case StaticActorPoolType.StaticActorPoolType_SkillEffectMercenary:
		{
			int p6 = _0024iOd();
			if (p2 > 0)
			{
				p6 = p2;
			}
			return new SkillEffectMercenaryStaticActorPool(_0024NrB(), p6, staticActorPoolInfo.FilterParams);
		}
		default:
			throw new ArgumentOutOfRangeException();
		}
		throw new NotImplementedException();
	}

	public bool _0024hND(int p1)
	{
		IStaticActorPool staticActorPool = _0024GND(p1, 0);
		if (staticActorPool != null)
		{
			if (!staticActorPool._0024rQd(StaticActorPoolType.StaticActorPoolType_RiftLevelMercenary) && !staticActorPool._0024rQd(StaticActorPoolType.StaticActorPoolType_SwordCompetitionMercenary))
			{
				return staticActorPool._0024rQd(StaticActorPoolType.StaticActorPoolType_Mercenary);
			}
			return true;
		}
		return false;
	}

	public int _0024HND(int p1)
	{
		return m_dcBase._0024kwe(p1).BattlePower;
	}

	public int _0024iND()
	{
		return m_dcBase._0024qwe();
	}

	public int _0024IND()
	{
		return m_dcBase._0024Rwe();
	}

	public int _0024jND()
	{
		return m_dcBase._0024Swe();
	}

	public int _0024JND()
	{
		return m_dcBase._0024Twe();
	}

	public int _0024kND()
	{
		return m_dcBase._0024Uwe();
	}

	public List<IStaticActor> _0024KND(int p1)
	{
		return _0024lpB((IStaticActor staticActor, IStaticActor staticActor2) => staticActor._0024AKC() - staticActor2._0024AKC(), p1);
	}

	public bool _0024lND(int p1, int p2, out int p3)
	{
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			p3 = 3200;
			return false;
		}
		if (!staticActor._0024Nmd().Contains(p2))
		{
			p3 = 3227;
			return false;
		}
		int p4 = staticActor._0024JJC();
		if (!staticActor._0024nmd(p2, out p3))
		{
			return false;
		}
		GameEventDefault p5 = new GameEventDefault(GameEventIdDefine.CharSkinChange, p1, p2);
		m_compPipeBase._0024StD(p5);
		m_operatorLog.OutputHeroSkinOperateLog(p1, p4, staticActor._0024JJC());
		p3 = 0;
		return true;
	}

	public bool _0024LND(int p1, int p2, out int p3)
	{
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			p3 = 3200;
			return false;
		}
		if (p2 != 0 && !staticActor._0024pmd().Contains(p2))
		{
			p3 = 3245;
			return false;
		}
		staticActor._0024KJC();
		if (!staticActor._0024qmd(p2, out p3))
		{
			return false;
		}
		GameEventDefault p4 = new GameEventDefault(GameEventIdDefine.CharSkillEffectChange, p1, p2);
		m_compPipeBase._0024StD(p4);
		p3 = 0;
		return true;
	}

	public HashSet<int> _0024mND(int p1)
	{
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			return new HashSet<int>();
		}
		return staticActor._0024pmd();
	}

	private int _0024EpB(int p1)
	{
		List<IStaticActor> list = _0024KND(p1);
		int battlePower = 0;
		list.ForEach((IStaticActor staticActor) =>
		{
			battlePower += staticActor._0024AKC();
		});
		return battlePower;
	}

	private void _0024fpB()
	{
		if (_0024GpB())
		{
			int p = _0024EpB(5);
			m_dcBase._0024rwe(p);
			GameEventDefault p2 = new GameEventDefault(GameEventIdDefine.TopFiveBattlePowerUpdate);
			m_compPipeBase._0024StD(p2);
		}
	}

	private void _0024FpB()
	{
		if (_0024hpB())
		{
			int p = _0024EpB(15);
			m_dcBase._0024swe(p);
			GameEventDefault p2 = new GameEventDefault(GameEventIdDefine.TopFifteenBattlePowerUpdate);
			m_compPipeBase._0024StD(p2);
		}
	}

	private void _0024gpB()
	{
		if (_0024HpB())
		{
			IStaticActor staticActor = _0024KND(1).FirstOrDefault();
			if (staticActor != null)
			{
				int p = staticActor._0024IJC();
				int p2 = _0024EpB(1);
				m_dcBase._0024uwe(p2);
				m_dcBase._0024twe(p);
				GameEventDefault p3 = new GameEventDefault(GameEventIdDefine.ChampionCharBattlePowerUpdate);
				m_compPipeBase._0024StD(p3);
			}
		}
	}

	private bool _0024GpB()
	{
		int num = _0024IND();
		return _0024EpB(5) != num;
	}

	private bool _0024hpB()
	{
		int num = _0024jND();
		return _0024EpB(15) != num;
	}

	private bool _0024HpB()
	{
		int num = _0024kND();
		return _0024EpB(1) != num;
	}

	private void _0024ipB(int p1)
	{
		_0024mpB(p1);
		GameEventDefault p2 = new GameEventDefault(GameEventIdDefine.CharacterBattlePowerUp, p1);
		m_compPipeBase._0024StD(p2);
	}

	private void _0024IpB(int p1, int p2)
	{
		m_compPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.CharAddSkin, p1, p2));
	}

	public CharacterFetterInfo _0024MND(int p1)
	{
		ConfigDataCharacterFettersGroupInfo configDataCharacterFettersGroupInfo = ConfigDataLoader.Instance.GetConfigDataCharacterFettersGroupInfo(p1);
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
			int p2 = fettersConditionInfo.P1;
			switch (fettersConditionInfo.ConditionType)
			{
			case FettersConditionType.FettersConditionType_Star:
			{
				int num2 = 0;
				foreach (int character in configDataCharacterFettersGroupInfo.Characters)
				{
					CharacterInfo characterInfo2 = _0024qnD(character);
					if (characterInfo2 != null)
					{
						num2 += characterInfo2.Star;
					}
				}
				if (num2 >= p2)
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
					CharacterInfo characterInfo = _0024qnD(character2);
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

	public List<CharacterFetterInfo> _0024nND()
	{
		List<CharacterFetterInfo> list = new List<CharacterFetterInfo>();
		foreach (KeyValuePair<int, ConfigDataCharacterFettersGroupInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterFettersGroupInfo())
		{
			int iD = item.Value.ID;
			CharacterFetterInfo characterFetterInfo = _0024MND(iD);
			if (characterFetterInfo.StarIndex >= 0 || characterFetterInfo.StargazingIndex >= 0)
			{
				list.Add(characterFetterInfo);
			}
		}
		return list;
	}

	protected List<CharacterFetterInfo> _0024jpB(int p1)
	{
		List<CharacterFetterInfo> list = new List<CharacterFetterInfo>();
		foreach (ConfigDataCharacterFettersGroupInfo characterFetterGroup in ConfigDataLoader.Instance.GetCharacterFetterGroups(p1))
		{
			CharacterFetterInfo characterFetterInfo = _0024MND(characterFetterGroup.ID);
			if (characterFetterInfo.StarIndex >= 0 || characterFetterInfo.StargazingIndex >= 0)
			{
				list.Add(characterFetterInfo);
			}
		}
		return list;
	}

	protected void _0024JpB(int p1)
	{
		foreach (CharacterFetterInfo item in _0024jpB(p1))
		{
			if (item.StarIndex >= 0)
			{
				foreach (IStaticActor item2 in _0024SnD())
				{
					item2._0024WMd(item.FetterGroupId, FettersConditionType.FettersConditionType_Star, item.StarIndex);
				}
			}
			if (item.StargazingIndex < 0)
			{
				continue;
			}
			foreach (IStaticActor item3 in _0024SnD())
			{
				item3._0024WMd(item.FetterGroupId, FettersConditionType.FettersConditionType_StargazingLevel, item.StargazingIndex);
			}
		}
	}

	protected void _0024kpB(int p1, List<CharacterFetterInfo> p2, List<CharacterFetterInfo> p3)
	{
		foreach (CharacterFetterInfo item in p3)
		{
			int fetterGroupId = item.FetterGroupId;
			CharacterFetterInfo characterFetterInfo = p2.Find((CharacterFetterInfo characterFetterInfo2) => characterFetterInfo2.FetterGroupId == fetterGroupId);
			if (characterFetterInfo == null)
			{
				if (item.StarIndex >= 0)
				{
					_0024KpB(fetterGroupId, FettersConditionType.FettersConditionType_Star, -1, item.StarIndex);
				}
				if (item.StargazingIndex >= 0)
				{
					_0024KpB(fetterGroupId, FettersConditionType.FettersConditionType_StargazingLevel, -1, item.StargazingIndex);
				}
			}
			else
			{
				if (item.StarIndex > characterFetterInfo.StarIndex)
				{
					_0024KpB(fetterGroupId, FettersConditionType.FettersConditionType_Star, characterFetterInfo.StarIndex, item.StarIndex);
				}
				if (item.StargazingIndex > characterFetterInfo.StargazingIndex)
				{
					_0024KpB(fetterGroupId, FettersConditionType.FettersConditionType_StargazingLevel, characterFetterInfo.StargazingIndex, item.StargazingIndex);
				}
			}
		}
	}

	protected void _0024KpB(int p1, FettersConditionType p2, int p3, int p4)
	{
		foreach (IStaticActor item in _0024SnD())
		{
			item._0024WMd(p1, p2, p4);
		}
		m_compPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.CharacterFetterGroupUp, p1, (int)p2, p3, p4));
		_0024OrB($"OnFetterGroupChange,FetterGroupId:{p1} ConditionType:{p2} OldIndex:{p3} NewIndex:{p4}");
	}

	protected List<IStaticActor> _0024lpB(Comparison<IStaticActor> p1, int p2)
	{
		List<IStaticActor> list = _0024LpB(p1);
		if (list.Count <= p2)
		{
			return list;
		}
		return list.GetRange(0, p2);
	}

	protected List<IStaticActor> _0024LpB(Comparison<IStaticActor> p1)
	{
		List<IStaticActor> list = new List<IStaticActor>(100);
		foreach (KeyValuePair<int, IStaticActor> charId2Actor in m_charId2Actors)
		{
			bool flag = false;
			for (int num = list.Count - 1; num >= 0; num--)
			{
				if (p1(list.get_Item(num), charId2Actor.Value) > 0)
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

	public bool _0024NND(int p1, out int p2)
	{
		if (m_dcBase._0024kwe(p1) != null)
		{
			p2 = 3205;
			return false;
		}
		ConfigDataCharacterBaseInfo configDataCharacterBaseInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1);
		if (configDataCharacterBaseInfo == null || configDataCharacterBaseInfo.WeaponId == 0 || configDataCharacterBaseInfo.EquipIds.Count == 0)
		{
			p2 = 3101;
			return false;
		}
		ConfigDataCharacterStarGrowInfo configDataCharacterStarGrowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(p1);
		if (configDataCharacterStarGrowInfo == null)
		{
			p2 = 3101;
			return false;
		}
		if (!m_compBagBase._0024YiD(ItemType.ItemType_CharacterFragment, configDataCharacterStarGrowInfo.ComposeAndUpStarItemId, configDataCharacterStarGrowInfo.ComposeCount))
		{
			p2 = 3204;
			return false;
		}
		p2 = 0;
		return true;
	}

	public virtual bool _0024oND(int p1, out int p2)
	{
		if (!_0024NND(p1, out p2))
		{
			return false;
		}
		ConfigDataCharacterStarGrowInfo configDataCharacterStarGrowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStarGrowInfo(p1);
		m_compBagBase._0024OiD(ItemType.ItemType_CharacterFragment, configDataCharacterStarGrowInfo.ComposeAndUpStarItemId, configDataCharacterStarGrowInfo.ComposeCount, GameFunctionType.GameFunctionType_CharacterCompose);
		CharacterInfo p3 = CharacterInfo._0024rGb(configDataCharacterStarGrowInfo.ID);
		_0024AND(p3, GameFunctionType.GameFunctionType_CharacterCompose);
		return true;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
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

	public virtual void OnEvent(GameEvent p1)
	{
		switch (p1.m_eventId)
		{
		case GameEventIdDefine.CharacterAdd:
		{
			GameEventDefault gameEventDefault3 = p1 as GameEventDefault;
			if (!_0024MpB(gameEventDefault3))
			{
				_0024mpB(gameEventDefault3.m_p1);
			}
			break;
		}
		case GameEventIdDefine.CharacterLevelUp:
		{
			GameEventDefault gameEventDefault2 = p1 as GameEventDefault;
			if (!_0024MpB(gameEventDefault2))
			{
				_0024ovd(gameEventDefault2.m_p1, gameEventDefault2.m_p2);
			}
			break;
		}
		case GameEventIdDefine.StarShiftCharacterLevelUp:
			_0024UpB(p1 as GameEventDefault);
			break;
		case GameEventIdDefine.BattleStatistics:
			_0024vpB(p1 as ObjectGameEvent);
			break;
		case GameEventIdDefine.CharacterStarUp:
		{
			GameEventDefault gameEventDefault = p1 as GameEventDefault;
			_0024pPB(gameEventDefault.m_p1);
			break;
		}
		}
	}

	private void _0024mpB(int p1)
	{
		if (_0024snD(p1) == null)
		{
			return;
		}
		int num = 0;
		foreach (IStaticActor item in _0024SnD())
		{
			num += item._0024AKC();
		}
		m_dcBase._0024Qwe(num);
		_0024fpB();
		_0024FpB();
		_0024gpB();
	}

	protected bool _0024MpB(GameEvent p1)
	{
		if (p1 == null)
		{
			_0024qrB("事件类型不是GameEventDefault类型");
			return true;
		}
		return false;
	}

	protected virtual void _0024ovd(int p1, int p2)
	{
		_0024npB(p1, p2);
	}

	protected void _0024npB(int p1, int p2)
	{
		int num = ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(p2 - 1)?.InnerPowerPoint ?? 0;
		ConfigDataCharacterLevelInfo configDataCharacterLevelInfo = ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(p2);
		int num2 = configDataCharacterLevelInfo.InnerPowerPoint - num;
		if (num2 > 0)
		{
			m_operatorLog.OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_InnerPowerPoint, num2, configDataCharacterLevelInfo.InnerPowerPoint, GameFunctionType.GameFunctionType_CharacterLevelUp, p1.ToString());
		}
	}

	protected bool _0024NpB(int p1, int p2)
	{
		if (ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GiveWeaponRecipeWhenCharLevelUp_Exception) == p1)
		{
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_GiveWeaponRecipeWhenCharLevelUp);
		if (p2 != configDataConfigableConstInt)
		{
			return false;
		}
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			return false;
		}
		int startGradeId = staticActor._0024JNd().Config.StartGradeId;
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = ConfigDataLoader.Instance.GetConfigDataWeaponGradeInfo(startGradeId);
		if (configDataWeaponGradeInfo == null || configDataWeaponGradeInfo.NeedRecipeId == 0)
		{
			return false;
		}
		BagItem bagItem = m_compBagBase._0024liD<BagItem>(ItemType.ItemType_WeaponRecipe, configDataWeaponGradeInfo.NeedRecipeId);
		if (bagItem != null && bagItem.m_count >= 1)
		{
			return false;
		}
		if (staticActor._0024NjC() > 1)
		{
			return false;
		}
		return true;
	}

	private void _0024opB()
	{
		m_compBagBase._0024CID();
		foreach (CharacterInfo item in m_dcBase._0024mwe())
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
					m_compBagBase._0024yID(num, item.CharId);
				}
			}
		}
	}

	private void _0024OpB()
	{
		m_compBagBase._0024dID();
		foreach (CharacterInfo item in m_dcBase._0024mwe())
		{
			if (item.EquipInfos == null)
			{
				continue;
			}
			foreach (KeyValuePair<CharacterEquipType, CharacterEquipInfo> equipInfo in item.EquipInfos)
			{
				if (equipInfo.Value != null && equipInfo.Value.ScrollInstanceId != 0L)
				{
					m_compBagBase._0024WiD(equipInfo.Value.ScrollInstanceId, item.CharId);
				}
			}
		}
	}

	private void _0024ppB()
	{
		foreach (KeyValuePair<int, ConfigDataCharacterSkinInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterSkinInfo())
		{
			if (item.Value.IsAssetReplace)
			{
				int key = item.Key;
				if (!_0024END(key))
				{
					_0024dND(key, out var _);
				}
			}
		}
	}

	private bool _0024PpB(int p1, InnerPowerBranch p2, out int p3, bool p4 = false)
	{
		IStaticActor staticActor = _0024snD(p1);
		int num = staticActor._0024XMd(p2) + 1;
		int num2 = 0;
		int num3 = 0;
		if (!p4)
		{
			int num4 = staticActor._0024And();
			num3 = staticActor._0024and(p2);
			IEnumerable<ItemInfo> p5 = staticActor._0024ZMd(p2);
			m_compBagBase._0024RiD(p5, GameFunctionType.GameFunctionType_InnerPower);
			num2 = num3 - num4;
			if (num2 > 0)
			{
				string text = $"{p1}_{(int)p2}_{num}";
				int num5 = m_compBagBase._0024FjD(p1);
				int num6 = 0;
				if (num3 > num4 && num5 > 0)
				{
					num6 = Math.Min(num3 - num4, num5);
					m_compBagBase._0024gjD(p1, num6, GameFunctionType.GameFunctionType_InnerPower, text);
				}
				int num7 = num2 - num6;
				if (num7 > 0)
				{
					_0024qpB(p1, num7);
					foreach (BagItem item in m_compBagBase._0024NiD<BagItem>(ItemFunType.ItemFunType_InnerPowerPoint))
					{
						int num8 = Math.Min(num7, item.m_count);
						m_compBagBase._0024OiD(item.m_type, item.m_itemId, num8, GameFunctionType.GameFunctionType_InnerPower, text);
						num7 -= num8;
						if (num7 <= 0)
						{
							break;
						}
					}
				}
			}
		}
		if (!staticActor._0024zMd(p2, out p3))
		{
			return false;
		}
		m_operatorLog.OutputCharInnerPower(p1, staticActor._0024WgC(), staticActor._0024xgC(), p2, num);
		if (!p4)
		{
			int num9 = Math.Max(0, num2);
			int num10 = num3 - num9;
			if (num10 > 0)
			{
				m_operatorLog.OutputMockMoneyOperateLog(MockCurrencyType.MockCurrencyType_InnerPowerPoint, -num10, staticActor._0024And(), GameFunctionType.GameFunctionType_InnerPower, p1.ToString());
			}
		}
		return true;
	}

	public IEnumerable<int> _0024OND()
	{
		return m_dcBase._0024Wwe();
	}

	public bool _0024pND(int p1)
	{
		return m_dcBase._0024xwe(p1);
	}

	public bool _0024PND(int p1)
	{
		return m_dcBase._0024Xwe(p1);
	}

	public bool _0024qND(int p1, int p2, bool p3, out int p4, out int p5, out int p6)
	{
		p4 = 0;
		p5 = 0;
		p6 = 0;
		if ((m_compOperationalActivityBase._0024wZD(OperationalActivityType.OperationalActivityType_CharacterExclusiveMaterialExchange, ActivtyOpenLimitFlag.InOperation) == null) & p3)
		{
			p6 = 6907;
			return false;
		}
		if (_0024snD(p1) == null)
		{
			p6 = int.MinValue;
			return false;
		}
		CharacterExclusiveMaterialExchangeInfo characterExclusiveMaterialExchangeInfo = m_dcBase._0024ywe(p1);
		if (characterExclusiveMaterialExchangeInfo == null)
		{
			return true;
		}
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(p1);
		if (configDataCharacterExclusiveMaterialInfo == null || p2 <= 0)
		{
			p6 = int.MinValue;
			return false;
		}
		if (configDataCharacterExclusiveMaterialInfo.InnerPowerMaterialId.Contains(p2))
		{
			p5 = characterExclusiveMaterialExchangeInfo.InnerPowerMaterialExchangeCount;
		}
		if (configDataCharacterExclusiveMaterialInfo.DivineWeaponMaterialId.Contains(p2))
		{
			p5 = characterExclusiveMaterialExchangeInfo.DivineWeaponMaterialExchangeCount;
		}
		if (configDataCharacterExclusiveMaterialInfo.InnerForceMaterialId.Contains(p2))
		{
			p5 = characterExclusiveMaterialExchangeInfo.InnerForceMaterialExchangeCount;
		}
		if (configDataCharacterExclusiveMaterialInfo.ArcaneSkillMaterialId.Contains(p2))
		{
			p5 = characterExclusiveMaterialExchangeInfo.ArcaneSkillMaterialExchangeCount;
		}
		if (configDataCharacterExclusiveMaterialInfo.StarCrystalAttackSSR.Contains(p2))
		{
			p5 = characterExclusiveMaterialExchangeInfo.StarCrystalAttackExchangeCount;
		}
		if (configDataCharacterExclusiveMaterialInfo.StarCrystalDefendSSR.Contains(p2))
		{
			p5 = characterExclusiveMaterialExchangeInfo.StarCrystalDefendExchangeCount;
		}
		if (configDataCharacterExclusiveMaterialInfo.StarCrystalHpSSR.Contains(p2))
		{
			p5 = characterExclusiveMaterialExchangeInfo.StarCrystalHpExchangeCount;
		}
		BagItem bagItem = m_compBagBase._0024liD<BagItem>(ItemType.ItemType_Material, p2);
		if (bagItem == null || bagItem.m_count <= 0)
		{
			p6 = 3002;
			return false;
		}
		if (configDataCharacterExclusiveMaterialInfo.InnerPowerMaterialId.Contains(p2))
		{
			p4 = Math.Min(bagItem.m_count, characterExclusiveMaterialExchangeInfo.InnerPowerMaterialExchangeCount);
		}
		if (configDataCharacterExclusiveMaterialInfo.DivineWeaponMaterialId.Contains(p2))
		{
			p4 = Math.Min(bagItem.m_count, characterExclusiveMaterialExchangeInfo.DivineWeaponMaterialExchangeCount);
		}
		if (configDataCharacterExclusiveMaterialInfo.InnerForceMaterialId.Contains(p2))
		{
			p4 = Math.Min(bagItem.m_count, characterExclusiveMaterialExchangeInfo.InnerForceMaterialExchangeCount);
		}
		if (configDataCharacterExclusiveMaterialInfo.ArcaneSkillMaterialId.Contains(p2))
		{
			p4 = Math.Min(bagItem.m_count, characterExclusiveMaterialExchangeInfo.ArcaneSkillMaterialExchangeCount);
		}
		if (configDataCharacterExclusiveMaterialInfo.StarCrystalAttackSSR.Contains(p2))
		{
			p4 = Math.Min(bagItem.m_count, characterExclusiveMaterialExchangeInfo.StarCrystalAttackExchangeCount);
		}
		if (configDataCharacterExclusiveMaterialInfo.StarCrystalDefendSSR.Contains(p2))
		{
			p4 = Math.Min(bagItem.m_count, characterExclusiveMaterialExchangeInfo.StarCrystalDefendExchangeCount);
		}
		if (configDataCharacterExclusiveMaterialInfo.StarCrystalHpSSR.Contains(p2))
		{
			p4 = Math.Min(bagItem.m_count, characterExclusiveMaterialExchangeInfo.StarCrystalHpExchangeCount);
		}
		return true;
	}

	public void _0024QND(int p1, int p2, int p3)
	{
		if (p3 <= 0)
		{
			return;
		}
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(p1);
		if (m_dcBase._0024ywe(p1) != null)
		{
			GameFunctionType p4 = GameFunctionType.GameFunctionType_CharacterExclusiveMaterialExchange;
			m_compBagBase._0024OiD(ItemType.ItemType_Material, p2, p3, p4);
			if (configDataCharacterExclusiveMaterialInfo.InnerPowerMaterialId.Contains(p2))
			{
				int p5 = m_compBagBase._0024mUd();
				m_compBagBase._0024oiD(ItemType.ItemType_Item, p5, p3, p4);
				_0024qpB(p1, -p3);
			}
			if (configDataCharacterExclusiveMaterialInfo.DivineWeaponMaterialId.Contains(p2))
			{
				int p6 = m_compBagBase._0024hjD();
				m_compBagBase._0024oiD(ItemType.ItemType_Material, p6, p3, p4);
				_0024QpB(p1, -p3);
			}
			if (configDataCharacterExclusiveMaterialInfo.InnerForceMaterialId.Contains(p2))
			{
				int p7 = m_compBagBase._0024ijD();
				m_compBagBase._0024oiD(ItemType.ItemType_Material, p7, p3, p4);
				_0024rpB(p1, -p3);
			}
			if (configDataCharacterExclusiveMaterialInfo.ArcaneSkillMaterialId.Contains(p2))
			{
				int p8 = m_compBagBase._0024JjD();
				m_compBagBase._0024oiD(ItemType.ItemType_Material, p8, p3, p4);
				_0024RpB(p1, -p3);
			}
			if (configDataCharacterExclusiveMaterialInfo.StarCrystalAttackSSR.Contains(p2))
			{
				int p9 = m_compBagBase._0024mjD();
				m_compBagBase._0024oiD(ItemType.ItemType_Material, p9, p3, p4);
				_0024SpB(p1, -p3);
			}
			if (configDataCharacterExclusiveMaterialInfo.StarCrystalDefendSSR.Contains(p2))
			{
				int p10 = m_compBagBase._0024MjD();
				m_compBagBase._0024oiD(ItemType.ItemType_Material, p10, p3, p4);
				_0024tpB(p1, -p3);
			}
			if (configDataCharacterExclusiveMaterialInfo.StarCrystalHpSSR.Contains(p2))
			{
				int p11 = m_compBagBase._0024njD();
				m_compBagBase._0024oiD(ItemType.ItemType_Material, p11, p3, p4);
				_0024TpB(p1, -p3);
			}
		}
	}

	private void _0024qpB(int p1, int p2)
	{
		CharacterExclusiveMaterialExchangeInfo characterExclusiveMaterialExchangeInfo = m_dcBase._0024ywe(p1);
		if (characterExclusiveMaterialExchangeInfo == null)
		{
			characterExclusiveMaterialExchangeInfo = new CharacterExclusiveMaterialExchangeInfo();
			characterExclusiveMaterialExchangeInfo.CharId = p1;
		}
		characterExclusiveMaterialExchangeInfo.InnerPowerMaterialExchangeCount += p2;
		m_dcBase._0024Ywe(characterExclusiveMaterialExchangeInfo);
	}

	private void _0024QpB(int p1, int p2)
	{
		CharacterExclusiveMaterialExchangeInfo characterExclusiveMaterialExchangeInfo = m_dcBase._0024ywe(p1);
		if (characterExclusiveMaterialExchangeInfo == null)
		{
			characterExclusiveMaterialExchangeInfo = new CharacterExclusiveMaterialExchangeInfo();
			characterExclusiveMaterialExchangeInfo.CharId = p1;
		}
		characterExclusiveMaterialExchangeInfo.DivineWeaponMaterialExchangeCount += p2;
		m_dcBase._0024Ywe(characterExclusiveMaterialExchangeInfo);
	}

	private void _0024rpB(int p1, int p2)
	{
		CharacterExclusiveMaterialExchangeInfo characterExclusiveMaterialExchangeInfo = m_dcBase._0024ywe(p1);
		if (characterExclusiveMaterialExchangeInfo == null)
		{
			characterExclusiveMaterialExchangeInfo = new CharacterExclusiveMaterialExchangeInfo();
			characterExclusiveMaterialExchangeInfo.CharId = p1;
		}
		characterExclusiveMaterialExchangeInfo.InnerForceMaterialExchangeCount += p2;
		m_dcBase._0024Ywe(characterExclusiveMaterialExchangeInfo);
	}

	private void _0024RpB(int p1, int p2)
	{
		CharacterExclusiveMaterialExchangeInfo characterExclusiveMaterialExchangeInfo = m_dcBase._0024ywe(p1);
		if (characterExclusiveMaterialExchangeInfo == null)
		{
			characterExclusiveMaterialExchangeInfo = new CharacterExclusiveMaterialExchangeInfo();
			characterExclusiveMaterialExchangeInfo.CharId = p1;
		}
		characterExclusiveMaterialExchangeInfo.ArcaneSkillMaterialExchangeCount += p2;
		m_dcBase._0024Ywe(characterExclusiveMaterialExchangeInfo);
	}

	protected void _0024spB(int p1, StarCrystalSlotType p2, int p3)
	{
		switch (p2)
		{
		case StarCrystalSlotType.StarCrystalSlotType_AttackPhysic:
		case StarCrystalSlotType.StarCrystalSlotType_AttackMagic:
			_0024SpB(p1, p3);
			break;
		case StarCrystalSlotType.StarCrystalSlotType_DefendPhysic:
		case StarCrystalSlotType.StarCrystalSlotType_DefendMagic:
			_0024tpB(p1, p3);
			break;
		case StarCrystalSlotType.StarCrystalSlotType_HpPhysic:
		case StarCrystalSlotType.StarCrystalSlotType_HpMagic:
			_0024TpB(p1, p3);
			break;
		}
	}

	private void _0024SpB(int p1, int p2)
	{
		CharacterExclusiveMaterialExchangeInfo characterExclusiveMaterialExchangeInfo = m_dcBase._0024ywe(p1);
		if (characterExclusiveMaterialExchangeInfo == null)
		{
			characterExclusiveMaterialExchangeInfo = new CharacterExclusiveMaterialExchangeInfo();
			characterExclusiveMaterialExchangeInfo.CharId = p1;
		}
		characterExclusiveMaterialExchangeInfo.StarCrystalAttackExchangeCount += p2;
		m_dcBase._0024Ywe(characterExclusiveMaterialExchangeInfo);
	}

	private void _0024tpB(int p1, int p2)
	{
		CharacterExclusiveMaterialExchangeInfo characterExclusiveMaterialExchangeInfo = m_dcBase._0024ywe(p1);
		if (characterExclusiveMaterialExchangeInfo == null)
		{
			characterExclusiveMaterialExchangeInfo = new CharacterExclusiveMaterialExchangeInfo();
			characterExclusiveMaterialExchangeInfo.CharId = p1;
		}
		characterExclusiveMaterialExchangeInfo.StarCrystalDefendExchangeCount += p2;
		m_dcBase._0024Ywe(characterExclusiveMaterialExchangeInfo);
	}

	private void _0024TpB(int p1, int p2)
	{
		CharacterExclusiveMaterialExchangeInfo characterExclusiveMaterialExchangeInfo = m_dcBase._0024ywe(p1);
		if (characterExclusiveMaterialExchangeInfo == null)
		{
			characterExclusiveMaterialExchangeInfo = new CharacterExclusiveMaterialExchangeInfo();
			characterExclusiveMaterialExchangeInfo.CharId = p1;
		}
		characterExclusiveMaterialExchangeInfo.StarCrystalHpExchangeCount += p2;
		m_dcBase._0024Ywe(characterExclusiveMaterialExchangeInfo);
	}

	private void _0024upB(IStaticActor p1)
	{
	}

	private void _0024UpB(GameEventDefault p1)
	{
		if (p1 == null)
		{
			return;
		}
		int p2 = p1.m_p1;
		int p3 = p1.m_p2;
		int p4 = p1.m_p3;
		if (!_0024Njb.TryGetValue(p2, out var value))
		{
			return;
		}
		foreach (IStaticActor item in value)
		{
			if (item._0024IJC() != p4)
			{
				item._0024hmd(p3, GameFunctionType.GameFunctionType_StarShift);
			}
		}
	}

	private void _0024vpB(ObjectGameEvent p1)
	{
		BattleType p2 = p1._0024HHb<BattleType>(0);
		BattleStatisticsInfo battleStatisticsInfo = p1._0024HHb<BattleStatisticsInfo>(1);
		if (!p2._0024LEb())
		{
			return;
		}
		PlayerBattleStatistics playerBattleStatistics = battleStatisticsInfo._0024Afb(m_compBasicBase._0024qkD());
		if (playerBattleStatistics == null)
		{
			return;
		}
		foreach (CharacterBattleStatistics chacterBattleStatisticsInfo in playerBattleStatistics.ChacterBattleStatisticsInfos)
		{
			IStaticActor staticActor = _0024snD(chacterBattleStatisticsInfo.CharId);
			if (staticActor != null)
			{
				int num = staticActor._0024kJC();
				if (num != 0)
				{
					int killEnemies = chacterBattleStatisticsInfo.KillEnemies;
					m_dcBase._0024bWe(num, killEnemies);
				}
			}
		}
	}

	public bool _0024rND(int p1, int p2, out int p3)
	{
		p3 = 0;
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			p3 = 3200;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(p2) == null)
		{
			p3 = -33;
			return false;
		}
		ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = staticActor._0024mLd(p2);
		if (iLBStaticActorProcessingAchievement == null)
		{
			p3 = 4405;
			return false;
		}
		if (!iLBStaticActorProcessingAchievement._0024GLd())
		{
			p3 = 4403;
			return false;
		}
		if (iLBStaticActorProcessingAchievement._0024hLd())
		{
			p3 = 4404;
			return false;
		}
		if (m_compBagBase._0024TiD())
		{
			p3 = 3001;
			return false;
		}
		return true;
	}

	public bool _0024RND(int p1, int p2, out int p3)
	{
		p3 = 0;
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			p3 = 3200;
			return false;
		}
		ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(p2);
		if (configDataCharacterAchievementInfo == null)
		{
			p3 = -33;
			return false;
		}
		ILBStaticActorProcessingAchievement iLBStaticActorProcessingAchievement = staticActor._0024mLd(p2);
		if (iLBStaticActorProcessingAchievement == null)
		{
			p3 = 4405;
			return false;
		}
		if (iLBStaticActorProcessingAchievement._0024GLd())
		{
			p3 = 4416;
			return false;
		}
		if (iLBStaticActorProcessingAchievement._0024hLd())
		{
			p3 = 4404;
			return false;
		}
		if (configDataCharacterAchievementInfo.SkipTicketNum <= 0)
		{
			p3 = 4417;
			return false;
		}
		if (m_compBagBase._0024TiD())
		{
			p3 = 3001;
			return false;
		}
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_StarArchTicketId);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataConfigableConstInt);
		if (configDataItemInfo == null)
		{
			p3 = -111;
			return false;
		}
		if (!m_compBagBase._0024YiD(configDataItemInfo.ItemType, configDataItemInfo.ID, configDataCharacterAchievementInfo.SkipTicketNum))
		{
			p3 = 4418;
			return false;
		}
		return true;
	}

	protected void _0024VpB(int p1, int p2)
	{
		IStaticActor staticActor = _0024snD(p1);
		staticActor._0024nLd(p2);
		staticActor._0024KLd(p2);
		ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(p2);
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_StarArchTicketId);
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataConfigableConstInt);
		string p3 = $"{p1}_{p2}";
		m_compBagBase._0024OiD(configDataItemInfo.ItemType, configDataItemInfo.ID, configDataCharacterAchievementInfo.SkipTicketNum, GameFunctionType.GameFunctionType_CharacterStargazing, p3);
	}

	public bool _0024wpB(int p1, int p2, out int p3)
	{
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			p3 = 3200;
			return false;
		}
		if (!_0024rND(p1, p2, out p3))
		{
			return false;
		}
		staticActor._0024KLd(p2);
		return true;
	}

	protected virtual void _0024sND(int p1, int p2)
	{
	}

	protected virtual void _0024SND(int p1, int p2)
	{
	}

	public bool _0024tND(int p1, DivineWeaponEnhanceGroupType p2, int p3, out int p4)
	{
		if (!_0024apB(p1, out var p5, out p4))
		{
			return false;
		}
		if (!p5._0024umd(p2, p3, out p4))
		{
			return false;
		}
		ConfigDataDivineWeaponEnhanceUnitLevelInfo configDataDivineWeaponEnhanceUnitLevelInfo = p5._0024Wmd(p2, p3);
		if (!_0024YpB(p1, configDataDivineWeaponEnhanceUnitLevelInfo.NeedItems, out p4))
		{
			return false;
		}
		return true;
	}

	public bool _0024TND(int p1, DivineWeaponEnhanceGroupType p2, int p3, out int p4)
	{
		if (!_0024tND(p1, p2, p3, out p4))
		{
			return false;
		}
		IStaticActor staticActor = _0024snD(p1);
		ConfigDataDivineWeaponEnhanceUnitLevelInfo configDataDivineWeaponEnhanceUnitLevelInfo = staticActor._0024Wmd(p2, p3);
		_0024zpB(p3: $"{p1}_{configDataDivineWeaponEnhanceUnitLevelInfo.ID}", p1: p1, p2: configDataDivineWeaponEnhanceUnitLevelInfo.NeedItems);
		staticActor._0024Umd(p2, p3, out p4);
		return true;
	}

	public bool _0024uND(int p1, int p2, out int p3)
	{
		if (!_0024apB(p1, out var p4, out p3))
		{
			return false;
		}
		if (!p4._0024xmd(p2, out p3))
		{
			return false;
		}
		IGamePlayerCompPeakArenaBase gamePlayerCompPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		if (gamePlayerCompPeakArenaBase != null && gamePlayerCompPeakArenaBase._0024cbe())
		{
			p3 = 8946;
			return false;
		}
		ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(p2);
		switch (configDataCharacterAchievementInfo.CompleteType)
		{
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DivineWeaponDialogComplete:
			p4._0024nLd(p2);
			break;
		case CharacterAchievementCompleteType.CharacterAchievementCompleteType_DivineWeaponBattlerComplete:
		{
			ConfigDataDivineWeaponBattleInfo configDataDivineWeaponBattleInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponBattleInfo(configDataCharacterAchievementInfo.P1);
			if (!m_compBasicBase._0024BJD(configDataDivineWeaponBattleInfo.EnergySuccess))
			{
				p3 = 2005;
				return false;
			}
			m_compBattleBase._0024LKd(BattleType.BattleType_DivineWeapon, p1, p2, configDataCharacterAchievementInfo.P1);
			m_operatorLog.OutputFightOperateLog(configDataCharacterAchievementInfo.P1, BattleType.BattleType_DivineWeapon, BattleControlType.BattleControlType_Mone, BattleResult.Start);
			break;
		}
		default:
			p3 = int.MinValue;
			return false;
		}
		return true;
	}

	public void _0024UND(int p1, int p2, List<int> p3, bool p4)
	{
		ConfigDataCharacterAchievementInfo configDataCharacterAchievementInfo = ConfigDataLoader.Instance.GetConfigDataCharacterAchievementInfo(p2);
		if (configDataCharacterAchievementInfo == null)
		{
			return;
		}
		ConfigDataDivineWeaponBattleInfo configDataDivineWeaponBattleInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponBattleInfo(configDataCharacterAchievementInfo.P1);
		if (configDataDivineWeaponBattleInfo == null)
		{
			return;
		}
		if (p4)
		{
			m_compBasicBase._0024DkD(-configDataDivineWeaponBattleInfo.EnergySuccess, GameFunctionType.GameFunctionType_DivineWeapon, p3: true, configDataDivineWeaponBattleInfo.ID.ToString());
			m_compBasicBase._0024dkD(configDataDivineWeaponBattleInfo.PlayerExpReward, GameFunctionType.GameFunctionType_DivineWeapon, configDataDivineWeaponBattleInfo.ID.ToString());
			if (p3 != null && p3.Count > 0)
			{
				foreach (int item in p3)
				{
					_0024unD(item, configDataDivineWeaponBattleInfo.CharExpReward, GameFunctionType.GameFunctionType_DivineWeapon);
				}
			}
			m_compPipeBase._0024StD(new EnumableGameEvent(GameEventIdDefine.DivineWeaponAchievementBattleFinished, p1, configDataCharacterAchievementInfo.P1));
		}
		m_compBattleBase._0024rKd();
	}

	public void _0024vND(int p1, int p2)
	{
		if (p2 == 0)
		{
			foreach (IStaticActor item in _0024SnD())
			{
				_0024vND(p1, item._0024IJC());
			}
			return;
		}
		_0024snD(p2)?._0024CMd(p1);
	}

	public bool _0024VND(int p1, DivineWeaponEnhanceGroupType p2, int p3, int p4, out int p5)
	{
		if (!_0024apB(p1, out var p6, out p5))
		{
			return false;
		}
		if (!p6._0024umd(p2, p3, out p5, p4: false))
		{
			return false;
		}
		List<ItemInfo> p7 = _0024WND(p1, p2, p3, p4);
		if (!_0024YpB(p1, p7, out p5))
		{
			return false;
		}
		return true;
	}

	public void _0024wND(int p1, DivineWeaponEnhanceGroupType p2, int p3, int p4)
	{
		IStaticActor staticActor = _0024snD(p1);
		List<ItemInfo> p5 = _0024WND(p1, p2, p3, p4);
		_0024zpB(p1, p5);
		foreach (ConfigDataDivineWeaponEnhanceUnitLevelInfo item in _0024WpB(staticActor._0024aMd(), p2, p3, p4).ToList())
		{
			staticActor._0024vmd(item.UnitId, item.Level);
		}
		GameEventDefault p6 = new GameEventDefault(GameEventIdDefine.DivineWeaponEnhanceUpgrade, p1, (int)p2, p3, p4);
		m_compEventPipeBase._0024StD(p6);
	}

	public List<ItemInfo> _0024WND(int p1, DivineWeaponEnhanceGroupType p2, int p3, int p4)
	{
		if (!_0024apB(p1, out var p5, out var _))
		{
			return EnumerableEmptyRefs.EmptyItemInfos;
		}
		List<ItemInfo> list = new List<ItemInfo>();
		CharacterDivineWeaponInfo p7 = p5._0024aMd();
		foreach (ConfigDataDivineWeaponEnhanceUnitLevelInfo item in _0024WpB(p7, p2, p3, p4))
		{
			list.AddRange(item.NeedItems);
		}
		return BagItemHelper._0024XmB(list);
	}

	protected IEnumerable<ConfigDataDivineWeaponEnhanceUnitLevelInfo> _0024WpB(CharacterDivineWeaponInfo p1, DivineWeaponEnhanceGroupType p2, int p3, int p4)
	{
		if (!p1.HaveDivineWeapon())
		{
			yield break;
		}
		if (p2 != DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill)
		{
			foreach (ConfigDataDivineWeaponEnhanceUnitLevelInfo item in _0024XpB(p1, p2, p3, p4))
			{
				yield return item;
			}
			yield break;
		}
		List<CharacterDivineWeaponEnhanceUnitInfo> value = null;
		if (!p1.GroupTypeUnitInfosDict.TryGetValue(p2, out value) || value.Count == 0)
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
			foreach (ConfigDataDivineWeaponEnhanceUnitLevelInfo item2 in _0024ypB(p1, configDataDivineWeaponEnhanceUnitInfo.GroupType, unlockCondition.UnitId, unlockCondition.Level))
			{
				yield return item2;
			}
		}
		foreach (ConfigDataDivineWeaponEnhanceUnitLevelInfo item3 in _0024ypB(p1, p2, characterDivineWeaponEnhanceUnitInfo.UnitId, 1))
		{
			yield return item3;
		}
	}

	private IEnumerable<ConfigDataDivineWeaponEnhanceUnitLevelInfo> _0024xpB(CharacterDivineWeaponInfo p1, DivineWeaponEnhanceGroupType p2, Func<int, CharacterDivineWeaponEnhanceUnitInfo, int, bool> p3)
	{
		if (!p1.HaveDivineWeapon())
		{
			yield break;
		}
		List<CharacterDivineWeaponEnhanceUnitInfo> value = null;
		if (!p1.GroupTypeUnitInfosDict.TryGetValue(p2, out value))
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
				if (p3 != null && p3(i, characterDivineWeaponEnhanceUnitInfo, num))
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

	private IEnumerable<ConfigDataDivineWeaponEnhanceUnitLevelInfo> _0024XpB(CharacterDivineWeaponInfo p1, DivineWeaponEnhanceGroupType p2, int p3, int p4)
	{
		return _0024xpB(p1, p2, (int num, CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo, int num2) =>
		{
			if (num > p3)
			{
				return true;
			}
			return (num == p3 && num2 > p4) ? true : false;
		});
	}

	private IEnumerable<ConfigDataDivineWeaponEnhanceUnitLevelInfo> _0024ypB(CharacterDivineWeaponInfo p1, DivineWeaponEnhanceGroupType p2, int p3, int p4)
	{
		return _0024xpB(p1, p2, (int num2, CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo, int num) => (characterDivineWeaponEnhanceUnitInfo.UnitId == p3 && num > p4) ? true : false);
	}

	private bool _0024YpB(int p1, List<ItemInfo> p2, out int p3)
	{
		int num = m_compBagBase._0024hjD();
		foreach (ItemInfo item in p2)
		{
			if (item.ItemId != num)
			{
				if (!m_compBagBase._0024viD(item))
				{
					p3 = 10305;
					return false;
				}
				continue;
			}
			int num2 = m_compBagBase._0024GjD(p1);
			int num3 = m_compBagBase._0024liD<BagItem>(item.ItemType, item.ItemId)?.m_count ?? 0;
			if (num2 + num3 < item.Count)
			{
				p3 = 10305;
				return false;
			}
		}
		p3 = 0;
		return true;
	}

	private void _0024zpB(int p1, List<ItemInfo> p2, string p3 = null)
	{
		GameFunctionType gameFunctionType = GameFunctionType.GameFunctionType_DivineWeapon;
		int num = m_compBagBase._0024hjD();
		foreach (ItemInfo item in p2)
		{
			if (item.ItemId != num)
			{
				m_compBagBase._0024QiD(item, gameFunctionType, p3);
				continue;
			}
			int num2 = m_compBagBase._0024GjD(p1);
			if (item.Count > num2)
			{
				m_compBagBase._0024HjD(p1, num2, gameFunctionType, p3);
				m_compBagBase._0024OiD(item.ItemType, item.ItemId, item.Count - num2, gameFunctionType, p3);
				_0024QpB(p1, item.Count - num2);
			}
			else
			{
				m_compBagBase._0024HjD(p1, item.Count, gameFunctionType, p3);
			}
		}
	}

	private void _0024ZpB(int p1, int p2, int p3)
	{
		_0024aPB(p1, p2, p3);
		GameEventDefault p4 = new GameEventDefault(GameEventIdDefine.DivineWeaponSkillLevelChange, p1, p2, p3);
		m_compEventPipeBase._0024StD(p4);
	}

	public void _0024aPB(int p1, int p2, int p3)
	{
		if (_0024ojb != null)
		{
			_0024ojb(p1, p2, p3);
		}
	}

	public void _0024GOd(IGameEventPipeListener p1)
	{
		_0024NrB()._0024AQD()._0024BXD(p1);
	}

	public void _0024hOd(IGameEventPipeListener p1)
	{
		_0024NrB()._0024AQD()._0024cXD(p1);
	}

	public void _0024HOd(GameEvent p1)
	{
		_0024NrB()._0024AQD()._0024CXD(p1);
	}

	public int _0024iOd()
	{
		return _0024NrB()._0024AQD()._0024wjD();
	}

	public long _0024IOd(int p1, CharStatisticalDataType p2)
	{
		return m_compDataStatisticsBase._0024rQD(p1, p2);
	}

	public long _0024jOd(int p1, CharStatisticalDataType p2, int p3)
	{
		return m_compDataStatisticsBase._0024RQD(p1, p2, p3);
	}

	public long _0024JOd(StatisticalDataType p1)
	{
		return m_compDataStatisticsBase._0024oQD(p1);
	}

	public long _0024kOd(StatisticalDataType p1, int p2)
	{
		return m_compDataStatisticsBase._0024OQD(p1, p2);
	}

	public void _0024KOd(StatisticalDataType p1, long p2)
	{
		m_compDataStatisticsBase._0024pQD(p1, p2);
	}

	public void _0024lOd(StatisticalDataType p1, int p2, long p3)
	{
		m_compDataStatisticsBase._0024PQD(p1, p2, p3);
	}

	public void _0024LOd(int p1, CharStatisticalDataType p2, long p3)
	{
		m_compDataStatisticsBase._0024sQD(p1, p2, p3);
	}

	public void _0024mOd(int p1, CharStatisticalDataType p2, int p3, long p4)
	{
		m_compDataStatisticsBase._0024SQD(p1, p2, p3, p4);
	}

	public void _0024MOd(int p1)
	{
		m_compDataStatisticsBase._0024tQD(p1);
	}

	public void _0024nOd(Action<int> p1)
	{
		m_compBasicBase.EventOnPlayerLevelUp += p1;
	}

	public IOperateLog _0024NOd()
	{
		return _0024NrB()._0024bQD().GetOperateLog();
	}

	public string _0024oOd()
	{
		return m_compBasicBase._0024qkD();
	}

	public bool _0024OOd(int p1, int p2)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (configDataItemInfo != null)
		{
			return m_compBagBase._0024YiD(configDataItemInfo.ItemType, p1, p2);
		}
		return false;
	}

	private void _0024xND(string p1, params object[] p2)
	{
		_0024OrB(p1, p2);
	}

	void IGamePlayerActorEnv._0024pOd(string p1, params object[] p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xND
		this._0024xND(p1, p2);
	}

	private void _0024XND(string p1, params object[] p2)
	{
		_0024PrB(p1, p2);
	}

	void IGamePlayerActorEnv._0024POd(string p1, params object[] p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $XND
		this._0024XND(p1, p2);
	}

	private void _0024yND(string p1, params object[] p2)
	{
		_0024qrB(p1, p2);
	}

	void IGamePlayerActorEnv._0024qOd(string p1, params object[] p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $yND
		this._0024yND(p1, p2);
	}

	public bool _0024YND(int p1, CharacterEquipType p2, out int p3)
	{
		if (!_0024apB(p1, out var p4, out p3))
		{
			return false;
		}
		if (!p4._0024DMd(p2, out p3))
		{
			return false;
		}
		ConfigDataCharacterEquipEnhanceInfo configDataCharacterEquipEnhanceInfo = p4._0024HMd(p2);
		if (!m_compBagBase._0024UiD(configDataCharacterEquipEnhanceInfo.NeedItems))
		{
			p3 = 3501;
			return false;
		}
		if (!m_compBasicBase._0024RkD(CurrencyType.CurrencyType_Gold, configDataCharacterEquipEnhanceInfo.MoneyCost))
		{
			p3 = 2007;
			return false;
		}
		return true;
	}

	public bool _0024zND(int p1, CharacterEquipType p2, out int p3)
	{
		if (!_0024YND(p1, p2, out p3))
		{
			return false;
		}
		return _0024APB(p1, p2, out p3);
	}

	public bool _0024ZND(int p1, long p2, bool p3, out int p4)
	{
		InstanceBagItem instanceBagItem = m_compBagBase._0024LiD<InstanceBagItem>(p2);
		if (instanceBagItem == null)
		{
			p4 = 3504;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(instanceBagItem.m_itemId) == null)
		{
			p4 = 3504;
			return false;
		}
		if (!_0024apB(p1, out var p5, out p4))
		{
			return false;
		}
		if (!p5._0024EMd(instanceBagItem, out p4))
		{
			return false;
		}
		if (!m_compBagBase._0024ziD(p2))
		{
			p4 = 3502;
			return false;
		}
		return true;
	}

	public bool _0024aoD(int p1, long p2, bool p3, out int p4)
	{
		if (!_0024ZND(p1, p2, p3, out p4))
		{
			return false;
		}
		InstanceBagItem instanceBagItem = m_compBagBase._0024LiD<InstanceBagItem>(p2);
		ConfigDataEnchantmentScrollInfo configDataEnchantmentScrollInfo = ConfigDataLoader.Instance.GetConfigDataEnchantmentScrollInfo(instanceBagItem.m_itemId);
		string p5 = $"{p1}_{(int)configDataEnchantmentScrollInfo.Equip}";
		m_compBasicBase._0024gJD(CurrencyType.CurrencyType_Gold, -configDataEnchantmentScrollInfo.MoneyCost, GameFunctionType.GameFunctionType_EquipEnhantment, p5);
		int num = m_compBagBase._0024cID(p2);
		if (num > 0)
		{
			if (!_0024AoD(num, configDataEnchantmentScrollInfo.Equip, out p4))
			{
				return false;
			}
			_0024boD(num, configDataEnchantmentScrollInfo.Equip);
		}
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor._0024GMd(configDataEnchantmentScrollInfo.Equip) != null)
		{
			if (!_0024AoD(p1, configDataEnchantmentScrollInfo.Equip, out p4))
			{
				return false;
			}
			_0024boD(p1, configDataEnchantmentScrollInfo.Equip);
		}
		staticActor._0024fMd(instanceBagItem);
		m_compBagBase._0024WiD(p2, p1);
		m_operatorLog.OutputWebActivityDevelop(WebActivityEventId.WebActivityEventId_EquipEnhantment);
		return true;
	}

	public bool _0024AoD(int p1, CharacterEquipType p2, out int p3)
	{
		IStaticActor staticActor = _0024snD(p1);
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

	public void _0024boD(int p1, CharacterEquipType p2)
	{
		IStaticActor staticActor = _0024snD(p1);
		long scrollInstanceId = staticActor._0024FMd(p2).ScrollInstanceId;
		staticActor._0024KMd(p2);
		m_compBagBase._0024xiD(scrollInstanceId);
	}

	public bool _0024BoD(int p1, CharacterEquipType p2, int p3, out int p4)
	{
		if (!_0024apB(p1, out var p5, out p4))
		{
			return false;
		}
		if (p3 <= 0)
		{
			p4 = -41;
			return false;
		}
		if (p5._0024FMd(p2).Section >= p3)
		{
			p4 = -41;
			return false;
		}
		if (p5._0024jMd(p2) < p3)
		{
			p4 = 3500;
			return false;
		}
		if (p5._0024JMd(p2, p5._0024WgC()) < p3)
		{
			p4 = 3212;
			return false;
		}
		if ((from anon in _0024CoD(p1, p2, p3).Select((KeyValuePair<int, int> keyValuePair2) =>
			{
				IConfigDataLoader instance = ConfigDataLoader.Instance;
				KeyValuePair<int, int> keyValuePair = keyValuePair2;
				return new
				{
					p1 = keyValuePair2,
					p2 = instance.GetConfigDataItemInfo(keyValuePair.Key)
				};
			})
			where !m_compBagBase._0024YiD(anon.itemConf.ItemType, anon.pair.Key, anon.pair.Value)
			select anon.pair).Any())
		{
			p4 = 3002;
			return false;
		}
		int p6 = 0;
		if (!_0024doD(p1, p2, p3, out p6))
		{
			p4 = 2007;
			return false;
		}
		if (!m_compBasicBase._0024RkD(CurrencyType.CurrencyType_Gold, p6))
		{
			p4 = 2007;
			return false;
		}
		p4 = 0;
		return true;
	}

	public void _0024coD(int p1, CharacterEquipType p2, int p3)
	{
		for (int i = _0024snD(p1)._0024FMd(p2).Section; i < p3; i++)
		{
			_0024APB(p1, p2, out var _);
		}
	}

	public Dictionary<int, int> _0024CoD(int p1, CharacterEquipType p2, int p3)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		if (!_0024apB(p1, out var p4, out var _))
		{
			return dictionary;
		}
		CharacterEquipInfo characterEquipInfo = p4._0024FMd(p2);
		if (p4._0024IMd(p2))
		{
			return dictionary;
		}
		int section = characterEquipInfo.Section;
		if (section >= p3)
		{
			return dictionary;
		}
		List<ItemInfo> list = new List<ItemInfo>();
		for (int i = section; i < p3; i++)
		{
			ConfigDataCharacterEquipEnhanceInfo configDataCharacterEquipEnhanceInfo = p4._0024iMd(i, p2);
			list.AddRange(configDataCharacterEquipEnhanceInfo.NeedItems.Select((ItemInfo p6) => p6.Copy()));
		}
		foreach (ItemInfo item in BagItemHelper._0024XmB(list))
		{
			int itemId = item.ItemId;
			dictionary.Add(itemId, item.Count);
		}
		return dictionary;
	}

	public bool _0024doD(int p1, CharacterEquipType p2, int p3, out int p4)
	{
		p4 = 0;
		if (!_0024apB(p1, out var p5, out var _))
		{
			return false;
		}
		CharacterEquipInfo characterEquipInfo = p5._0024FMd(p2);
		if (p5._0024IMd(p2))
		{
			return false;
		}
		int section = characterEquipInfo.Section;
		if (section >= p3)
		{
			return false;
		}
		for (int i = section; i < p3; i++)
		{
			ConfigDataCharacterEquipEnhanceInfo configDataCharacterEquipEnhanceInfo = p5._0024iMd(i, p2);
			p4 += configDataCharacterEquipEnhanceInfo.MoneyCost;
		}
		return true;
	}

	private bool _0024APB(int p1, CharacterEquipType p2, out int p3)
	{
		IStaticActor staticActor = _0024snD(p1);
		ConfigDataCharacterEquipEnhanceInfo configDataCharacterEquipEnhanceInfo = staticActor._0024HMd(p2);
		string text = $"{p1}_{(int)p2}";
		m_compBagBase._0024RiD(configDataCharacterEquipEnhanceInfo.NeedItems, GameFunctionType.GameFunctionType_EquipEnhance, text);
		m_compBasicBase._0024gJD(CurrencyType.CurrencyType_Gold, -configDataCharacterEquipEnhanceInfo.MoneyCost, GameFunctionType.GameFunctionType_EquipEnhance, text);
		int section = staticActor._0024FMd(p2).Section;
		if (!staticActor._0024eMd(p2, out p3))
		{
			return false;
		}
		int section2 = staticActor._0024FMd(p2).Section;
		m_operatorLog.OutputCharEquipLog(p1, staticActor._0024WgC(), staticActor._0024xgC(), p2, section, section2);
		m_operatorLog.OutputWebActivityDevelop(WebActivityEventId.WebActivityEventId_EquipEnhance);
		return true;
	}

	public bool _0024DoD(int p1, out int p2, out int p3)
	{
		p2 = 0;
		p3 = 0;
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			return false;
		}
		int num = m_compBasicBase._0024wjD() + 1;
		if (num > ConfigDataPlayerLevelInfo.GetPlayerLevelMax())
		{
			num = ConfigDataPlayerLevelInfo.GetPlayerLevelMax();
		}
		p3 = num / 10 + 1;
		if (p3 > ConfigDataCharacterFastUpgradeInfo.GetMaxLevelGroup())
		{
			p3 = ConfigDataCharacterFastUpgradeInfo.GetMaxLevelGroup();
		}
		int num2 = staticActor._0024WgC();
		p2 = num2 / 10;
		if (p2 == 0)
		{
			p2 = 1;
		}
		return true;
	}

	public List<CharacterFastUpgradeInfo> _0024eoD(int p1)
	{
		List<CharacterFastUpgradeInfo> list = new List<CharacterFastUpgradeInfo>();
		if (!_0024DoD(p1, out var p2, out var p3))
		{
			return list;
		}
		IStaticActor staticActor = _0024snD(p1);
		bool flag = false;
		for (int num = p2; num > 0; num--)
		{
			int maxCharTargetLevel = ConfigDataCharacterFastUpgradeInfo.GetMaxCharTargetLevel(_0024iOd(), num);
			CharacterFastUpgradeInfo characterFastUpgradeInfo = CharacterFastUpgradeInfo._0024nGb(p1, staticActor._0024WgC(), maxCharTargetLevel, num);
			_0024bPB(characterFastUpgradeInfo, staticActor);
			_0024BPB(characterFastUpgradeInfo, staticActor);
			if (!characterFastUpgradeInfo._0024NGb())
			{
				if (flag)
				{
					break;
				}
				flag = true;
			}
			list.Insert(0, characterFastUpgradeInfo);
		}
		for (int i = p2 + 1; i <= p3; i++)
		{
			int maxCharTargetLevel2 = ConfigDataCharacterFastUpgradeInfo.GetMaxCharTargetLevel(_0024iOd(), i);
			CharacterFastUpgradeInfo characterFastUpgradeInfo2 = CharacterFastUpgradeInfo._0024nGb(p1, staticActor._0024WgC(), maxCharTargetLevel2, i);
			_0024bPB(characterFastUpgradeInfo2, staticActor);
			_0024BPB(characterFastUpgradeInfo2, staticActor);
			list.Add(characterFastUpgradeInfo2);
		}
		return list;
	}

	public bool _0024EoD(int p1, int p2, out CharacterFastUpgradeInfo p3)
	{
		p3 = null;
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			return false;
		}
		if (p2 < 1)
		{
			return false;
		}
		if (!_0024DoD(p1, out var _, out var p5) || p2 > p5)
		{
			return false;
		}
		int p6 = staticActor._0024WgC();
		int maxCharTargetLevel = ConfigDataCharacterFastUpgradeInfo.GetMaxCharTargetLevel(_0024iOd(), p2);
		p3 = CharacterFastUpgradeInfo._0024nGb(p1, p6, maxCharTargetLevel, p2);
		_0024bPB(p3, staticActor);
		_0024BPB(p3, staticActor);
		return true;
	}

	private void _0024bPB(CharacterFastUpgradeInfo p1, IStaticActor p2)
	{
		p1.LevelUnitInfo.CurLevel = p2._0024WgC();
		p1.MainInnerUnitInfo.CurLevel = p2._0024XMd(InnerPowerBranch.InnerPowerBranch_Main);
		p1.WeaponUnitInfo.CurLevel = p2._0024MjC();
		p1.WeaponGradeUnitInfo.CurLevel = p2._0024NjC();
		foreach (CharacterEquipInfo item in p2._0024gMd())
		{
			if (p1.EquipSectionUnitInfo.CurSectionLevels.ContainsKey(item.EquipType))
			{
				p1.EquipSectionUnitInfo.CurSectionLevels.set_Item(item.EquipType, item.Section);
			}
		}
		foreach (int item2 in p1.StargazingUnitInfo.CurBigStarInfos.Keys.ToList())
		{
			p1.StargazingUnitInfo.CurBigStarInfos.set_Item(item2, p2._0024Cmd(item2));
		}
		foreach (int item3 in p1.StargazingUnitInfo.CurSmallStarInfos.Keys.ToList())
		{
			p1.StargazingUnitInfo.CurSmallStarInfos.set_Item(item3, p2._0024wLd(item3));
		}
		p1.DivineWeaponUnitInfo.CurSkillLearned = p2._0024ApC() > 0;
		foreach (int item4 in p1.DivineWeaponUnitInfo.CurEnhanceUnitLevel.Keys.ToList())
		{
			CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = p2._0024Vmd(item4);
			p1.DivineWeaponUnitInfo.CurEnhanceUnitLevel.set_Item(item4, characterDivineWeaponEnhanceUnitInfo?.Level ?? 0);
		}
		p1.InnerForceRefineUnitInfo.CurRemainCount = p2._0024Fnd();
	}

	private void _0024BPB(CharacterFastUpgradeInfo p1, IStaticActor p2)
	{
		if (p1 != null && p2 != null)
		{
			_0024CPB(p1, p2);
			_0024EPB(p1, p2);
			_0024gPB(p1, p2);
			_0024hPB(p1, p2);
			_0024iPB(p1, p2);
			_0024jPB(p1, p2);
			_0024kPB(p1, p2);
			_0024lPB(p1, p2);
		}
	}

	public bool _0024foD(int p1, int p2, out CharacterFastUpgradeInfo p3, out int p4)
	{
		p4 = 0;
		if (!_0024EoD(p1, p2, out p3))
		{
			p4 = -33;
			return false;
		}
		if (!p3._0024NGb())
		{
			p4 = 15651;
			return false;
		}
		IStaticActor staticActor = _0024snD(p1);
		if (p3.InnerForceRefineUnitInfo._0024Sid())
		{
			InnerForceRefinedInfo innerForceRefinedInfo = staticActor._0024dnd();
			if (innerForceRefinedInfo != null && !innerForceRefinedInfo._0024kJb())
			{
				p4 = 11100;
				return false;
			}
		}
		if (!_0024goD(p3, staticActor, out var _, out var p6) || p6.Count > 0)
		{
			p4 = 3002;
			return false;
		}
		return true;
	}

	public bool _0024FoD(int p1, int p2, CharacterFastUpgradeInfo p3 = null)
	{
		if (p3 == null && !_0024EoD(p1, p2, out p3))
		{
			return false;
		}
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			return false;
		}
		_0024ePB(p3, staticActor);
		_0024FPB(p3, staticActor);
		_0024GPB(p3, staticActor);
		_0024HPB(p3, staticActor);
		_0024IPB(p3, staticActor);
		_0024JPB(p3, staticActor);
		_0024KPB(p3, staticActor);
		_0024nPB(p3, staticActor);
		foreach (KeyValuePair<int, int> item in p3._0024oGb())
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
			int p4 = 0;
			int num2 = _0024cPB(key, staticActor, out p4);
			if (num2 > 0)
			{
				ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(num2);
				if (configDataItemInfo2 != null)
				{
					int num3 = (int)m_compBagBase._0024gID(num2);
					if (num3 > 0)
					{
						int num4 = ((num >= num3) ? num3 : num);
						m_compBagBase._0024OiD(configDataItemInfo2.ItemType, configDataItemInfo2.ID, num4, GameFunctionType.GameFunctionType_CharacterFastUpgrage, p1.ToString() ?? "");
						num -= num4;
					}
				}
			}
			if (num > 0)
			{
				m_compBagBase._0024OiD(configDataItemInfo.ItemType, configDataItemInfo.ID, num, GameFunctionType.GameFunctionType_CharacterFastUpgrage, p1.ToString() ?? "");
				switch (p4)
				{
				case 1:
					_0024qpB(p1, num);
					break;
				case 2:
					_0024QpB(p1, num);
					break;
				case 3:
					_0024rpB(p1, num);
					break;
				}
			}
		}
		if (p3.LevelUnitInfo.NeedNormalMats.Count > 0)
		{
			m_compPipeBase._0024StD(new GameEventDefault(GameEventIdDefine.CharacterUseAddExpItem, p1, p3.LevelUnitInfo.NeedExps));
		}
		return true;
	}

	public bool _0024goD(CharacterFastUpgradeInfo p1, IStaticActor p2, out Dictionary<int, int> p3, out Dictionary<int, int> p4)
	{
		p3 = new Dictionary<int, int>();
		p4 = new Dictionary<int, int>();
		foreach (KeyValuePair<int, int> item in p1._0024oGb())
		{
			int key = item.Key;
			int value = item.Value;
			int num = (int)m_compBagBase._0024gID(key);
			int num2 = _0024cPB(key, p2, out var _);
			if (num2 > 0)
			{
				int num3 = (int)m_compBagBase._0024gID(num2);
				num += num3;
			}
			p3.set_Item(key, num);
			int num4 = value - num;
			if (num4 > 0)
			{
				p4.set_Item(key, num4);
			}
		}
		return true;
	}

	private int _0024cPB(int p1, IStaticActor p2, out int p3)
	{
		p3 = 0;
		if (p1 <= 0)
		{
			return 0;
		}
		ConfigDataCharacterExclusiveMaterialInfo configDataCharacterExclusiveMaterialInfo = ConfigDataLoader.Instance.GetConfigDataCharacterExclusiveMaterialInfo(p2._0024IJC());
		if (configDataCharacterExclusiveMaterialInfo == null)
		{
			return 0;
		}
		ConfigDataExclusiveMaterialReplaceInfo value = ConfigDataLoader.Instance.GetAllConfigDataExclusiveMaterialReplaceInfo().FirstOrDefault().Value;
		if (value.InnerPowerMaterialId == p1)
		{
			p3 = 1;
			return configDataCharacterExclusiveMaterialInfo.InnerPowerMaterialId.Last();
		}
		if (value.DivineWeaponMaterialId == p1)
		{
			p3 = 2;
			return configDataCharacterExclusiveMaterialInfo.DivineWeaponMaterialId.Last();
		}
		if (value.InnerForceMaterialId == p1)
		{
			p3 = 3;
			return configDataCharacterExclusiveMaterialInfo.InnerForceMaterialId.Last();
		}
		return 0;
	}

	private void _0024CPB(CharacterFastUpgradeInfo p1, IStaticActor p2)
	{
		if (!p1.LevelUnitInfo._0024Sid())
		{
			return;
		}
		int curLevel = p1.LevelUnitInfo.CurLevel;
		int targetLevel = p1.LevelUnitInfo.TargetLevel;
		int num = 0;
		for (int i = curLevel; i < targetLevel; i++)
		{
			ConfigDataCharacterLevelInfo configDataCharacterLevelInfo = ConfigDataLoader.Instance.GetConfigDataCharacterLevelInfo(i);
			if (configDataCharacterLevelInfo != null)
			{
				num += configDataCharacterLevelInfo.Exp;
			}
		}
		p1.LevelUnitInfo.NeedExps = num;
		if (num <= 0)
		{
			return;
		}
		List<ExpItemInfo> list = _0024dPB();
		if (list.Count == 0)
		{
			ExpItemInfo expItemInfo = _0024DPB();
			if (expItemInfo != null)
			{
				int value = (num + expItemInfo.ExpPerItem - 1) / expItemInfo.ExpPerItem;
				p1.LevelUnitInfo.NeedNormalMats.set_Item(expItemInfo.ItemId, value);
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
				p1.LevelUnitInfo.NeedNormalMats.TryGetValue(item.ItemId, out value2);
				p1.LevelUnitInfo.NeedNormalMats.set_Item(item.ItemId, value2 + num4);
				num2 -= num5;
			}
		}
		if (num2 > 0)
		{
			ExpItemInfo expItemInfo2 = _0024DPB();
			if (expItemInfo2 != null)
			{
				int num6 = (num2 + expItemInfo2.ExpPerItem - 1) / expItemInfo2.ExpPerItem;
				int value3 = 0;
				p1.LevelUnitInfo.NeedNormalMats.TryGetValue(expItemInfo2.ItemId, out value3);
				p1.LevelUnitInfo.NeedNormalMats.set_Item(expItemInfo2.ItemId, value3 + num6);
			}
		}
	}

	private List<ExpItemInfo> _0024dPB()
	{
		List<ExpItemInfo> list = new List<ExpItemInfo>();
		foreach (BagItem item in m_compBagBase._0024NiD<BagItem>(ItemFunType.ItemFunType_AddCharacterExp))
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

	private ExpItemInfo _0024DPB()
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

	private void _0024ePB(CharacterFastUpgradeInfo p1, IStaticActor p2)
	{
		if (p1.LevelUnitInfo._0024Sid())
		{
			int targetLevel = p1.LevelUnitInfo.TargetLevel;
			p2._0024hmd(targetLevel, GameFunctionType.GameFunctionType_CharacterFastUpgrage);
		}
	}

	private void _0024EPB(CharacterFastUpgradeInfo p1, IStaticActor p2)
	{
		if (!p1.MainInnerUnitInfo._0024Sid())
		{
			return;
		}
		int targetLevel = p1.MainInnerUnitInfo.TargetLevel;
		InnerPowerBranch innerPowerBranch = InnerPowerBranch.InnerPowerBranch_Main;
		int num = _0024fPB(p2, innerPowerBranch, targetLevel);
		if (num <= 0)
		{
			return;
		}
		foreach (int item in p2._0024cnd(innerPowerBranch, num))
		{
			foreach (ItemInfo item2 in p2._0024ZMd(innerPowerBranch, item))
			{
				int value = 0;
				p1.MainInnerUnitInfo.NeedNormalMats.TryGetValue(item2.ItemId, out value);
				p1.MainInnerUnitInfo.NeedNormalMats.set_Item(item2.ItemId, value + item2.Count);
			}
		}
	}

	private int _0024fPB(IStaticActor p1, InnerPowerBranch p2, int p3)
	{
		ConfigDataInnerPowerInfo configDataInnerPowerInfo = ConfigDataLoader.Instance.GetConfigDataInnerPowerInfo(p1._0024IJC());
		if (configDataInnerPowerInfo == null || !configDataInnerPowerInfo.Branch2Units.ContainsKey(p2))
		{
			return 0;
		}
		List<ConfigDataInnerPowerUnitInfo> list = configDataInnerPowerInfo.Branch2Units.get_Item(p2);
		int num = p3 - 1;
		if (num < 0 || num >= list.Count)
		{
			return 0;
		}
		return list.get_Item(num).ID;
	}

	private void _0024FPB(CharacterFastUpgradeInfo p1, IStaticActor p2)
	{
		if (p1.MainInnerUnitInfo._0024Sid())
		{
			int targetLevel = p1.MainInnerUnitInfo.TargetLevel;
			InnerPowerBranch p3 = InnerPowerBranch.InnerPowerBranch_Main;
			int charId = p1.CharId;
			int num = _0024fPB(p2, p3, targetLevel);
			if (num > 0)
			{
				_0024ynD(charId, p3, num, p4: true);
			}
		}
	}

	private void _0024gPB(CharacterFastUpgradeInfo p1, IStaticActor p2)
	{
		if (!p1.InnerForceRefineUnitInfo._0024Sid())
		{
			return;
		}
		int curRemainCount = p1.InnerForceRefineUnitInfo.CurRemainCount;
		int targetLevel = p1.InnerForceRefineUnitInfo.TargetLevel;
		int num = curRemainCount - targetLevel;
		if (num <= 0)
		{
			return;
		}
		foreach (ItemInfo item in p2._0024Gnd(num))
		{
			int value = 0;
			p1.InnerForceRefineUnitInfo.NeedNormalMats.TryGetValue(item.ItemId, out value);
			p1.InnerForceRefineUnitInfo.NeedNormalMats.set_Item(item.ItemId, value + item.Count);
		}
	}

	private void _0024GPB(CharacterFastUpgradeInfo p1, IStaticActor p2)
	{
		if (p1.InnerForceRefineUnitInfo._0024Sid())
		{
			int curRemainCount = p1.InnerForceRefineUnitInfo.CurRemainCount;
			int targetLevel = p1.InnerForceRefineUnitInfo.TargetLevel;
			int num = curRemainCount - targetLevel;
			if (num > 0)
			{
				p2._0024hnd(num);
			}
		}
	}

	private void _0024hPB(CharacterFastUpgradeInfo p1, IStaticActor p2)
	{
		if (!p1.WeaponUnitInfo._0024Sid())
		{
			return;
		}
		int curLevel = p1.WeaponUnitInfo.CurLevel;
		int targetLevel = p1.WeaponUnitInfo.TargetLevel;
		for (int i = curLevel; i < targetLevel; i++)
		{
			foreach (ItemInfo item in p2._0024KNd(i))
			{
				int value = 0;
				p1.WeaponUnitInfo.NeedNormalMats.TryGetValue(item.ItemId, out value);
				p1.WeaponUnitInfo.NeedNormalMats.set_Item(item.ItemId, value + item.Count);
			}
		}
	}

	private void _0024HPB(CharacterFastUpgradeInfo p1, IStaticActor p2)
	{
		if (p1.WeaponUnitInfo._0024Sid())
		{
			int targetLevel = p1.WeaponUnitInfo.TargetLevel;
			int p3 = 0;
			p2._0024dNd(targetLevel, ref p3, out var _);
		}
	}

	private void _0024iPB(CharacterFastUpgradeInfo p1, IStaticActor p2)
	{
		if (!p1.WeaponGradeUnitInfo._0024Sid())
		{
			return;
		}
		int curLevel = p1.WeaponGradeUnitInfo.CurLevel;
		int targetLevel = p1.WeaponGradeUnitInfo.TargetLevel;
		for (int i = curLevel; i < targetLevel; i++)
		{
			ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = p2._0024OjC(i);
			if (configDataWeaponGradeInfo == null)
			{
				continue;
			}
			foreach (ItemInfo needItem in configDataWeaponGradeInfo.NeedItems)
			{
				int value = 0;
				p1.WeaponGradeUnitInfo.NeedNormalMats.TryGetValue(needItem.ItemId, out value);
				p1.WeaponGradeUnitInfo.NeedNormalMats.set_Item(needItem.ItemId, value + needItem.Count);
			}
		}
	}

	private void _0024IPB(CharacterFastUpgradeInfo p1, IStaticActor p2)
	{
		if (!p1.WeaponGradeUnitInfo._0024Sid())
		{
			return;
		}
		int targetLevel = p1.WeaponGradeUnitInfo.TargetLevel;
		int num = 0;
		while (p2._0024NjC() < targetLevel)
		{
			p2._0024fNd();
			num++;
			if (num >= 100)
			{
				_0024qrB("WeaponGradeUp death loop, force break");
				break;
			}
		}
	}

	private void _0024jPB(CharacterFastUpgradeInfo p1, IStaticActor p2)
	{
		if (!p1.EquipSectionUnitInfo._0024Sid())
		{
			return;
		}
		int targetLevel = p1.EquipSectionUnitInfo.TargetLevel;
		foreach (KeyValuePair<CharacterEquipType, int> curSectionLevel in p1.EquipSectionUnitInfo.CurSectionLevels)
		{
			CharacterEquipType key = curSectionLevel.Key;
			int value = curSectionLevel.Value;
			int num = 0;
			for (int i = value; i < targetLevel; i++)
			{
				ConfigDataCharacterEquipEnhanceInfo configDataCharacterEquipEnhanceInfo = p2._0024iMd(i, key);
				if (configDataCharacterEquipEnhanceInfo == null)
				{
					continue;
				}
				foreach (ItemInfo needItem in configDataCharacterEquipEnhanceInfo.NeedItems)
				{
					int value2 = 0;
					p1.EquipSectionUnitInfo.NeedNormalMats.TryGetValue(needItem.ItemId, out value2);
					p1.EquipSectionUnitInfo.NeedNormalMats.set_Item(needItem.ItemId, value2 + needItem.Count);
				}
				num += configDataCharacterEquipEnhanceInfo.MoneyCost;
			}
			if (num > 0)
			{
				int value3 = 0;
				p1.EquipSectionUnitInfo.NeedNormalMats.TryGetValue(1, out value3);
				p1.EquipSectionUnitInfo.NeedNormalMats.set_Item(1, value3 + num);
			}
		}
	}

	private void _0024JPB(CharacterFastUpgradeInfo p1, IStaticActor p2)
	{
		if (!p1.EquipSectionUnitInfo._0024Sid())
		{
			return;
		}
		int targetLevel = p1.EquipSectionUnitInfo.TargetLevel;
		foreach (KeyValuePair<CharacterEquipType, int> curSectionLevel in p1.EquipSectionUnitInfo.CurSectionLevels)
		{
			CharacterEquipType key = curSectionLevel.Key;
			for (int i = curSectionLevel.Value; i < targetLevel; i++)
			{
				if (!p2._0024eMd(key, out var _))
				{
					break;
				}
			}
		}
	}

	private void _0024kPB(CharacterFastUpgradeInfo p1, IStaticActor p2)
	{
		if (!p1.StargazingUnitInfo._0024Sid())
		{
			return;
		}
		Dictionary<int, int> curSmallStarInfos = p1.StargazingUnitInfo.CurSmallStarInfos;
		foreach (KeyValuePair<int, int> item in p1.StargazingUnitInfo._0024KGb())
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
				ConfigDataCharacterStargazingLevelInfo configDataCharacterStargazingLevelInfo = p2._0024VLd(key, i + 1);
				if (configDataCharacterStargazingLevelInfo == null)
				{
					continue;
				}
				foreach (ItemInfo material in configDataCharacterStargazingLevelInfo.Materials)
				{
					int value3 = 0;
					p1.StargazingUnitInfo.NeedNormalMats.TryGetValue(material.ItemId, out value3);
					p1.StargazingUnitInfo.NeedNormalMats.set_Item(material.ItemId, value3 + material.Count);
				}
			}
		}
		Dictionary<int, int> curBigStarInfos = p1.StargazingUnitInfo.CurBigStarInfos;
		foreach (KeyValuePair<int, int> item2 in p1.StargazingUnitInfo._0024JGb())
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
				ConfigDataCharacterStargazingLevelInfo configDataCharacterStargazingLevelInfo2 = p2._0024VLd(key2, j + 1);
				if (configDataCharacterStargazingLevelInfo2 == null)
				{
					continue;
				}
				foreach (ItemInfo material2 in configDataCharacterStargazingLevelInfo2.Materials)
				{
					int value6 = 0;
					p1.StargazingUnitInfo.NeedNormalMats.TryGetValue(material2.ItemId, out value6);
					p1.StargazingUnitInfo.NeedNormalMats.set_Item(material2.ItemId, value6 + material2.Count);
				}
			}
		}
	}

	private void _0024KPB(CharacterFastUpgradeInfo p1, IStaticActor p2)
	{
		if (!p1.StargazingUnitInfo._0024Sid())
		{
			return;
		}
		foreach (KeyValuePair<int, int> item in p1.StargazingUnitInfo._0024KGb())
		{
			int key = item.Key;
			int value = item.Value;
			int i = p2._0024wLd(key);
			if (i < 0)
			{
				i = 0;
			}
			for (; i < value; i++)
			{
				p2._0024uLd(key, p2: true);
			}
		}
		Dictionary<int, int> dictionary = p1.StargazingUnitInfo._0024JGb();
		_ = p1.StargazingUnitInfo.CurBigStarInfos;
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			int key2 = item2.Key;
			int value2 = item2.Value;
			int j = p2._0024Cmd(key2);
			if (j < 0)
			{
				j = 0;
			}
			for (; j < value2; j++)
			{
				p2._0024bmd(key2, p2: true);
			}
		}
		if (p1.TargetLevelConf.CurBigStar < 0)
		{
			return;
		}
		ConfigDataCharacterStargazingInfo configDataCharacterStargazingInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingInfo(p2._0024IJC());
		if (configDataCharacterStargazingInfo != null && configDataCharacterStargazingInfo.StarStepKey.Count > p1.TargetLevelConf.CurBigStar)
		{
			int num = configDataCharacterStargazingInfo.StarStepKey.get_Item(p1.TargetLevelConf.CurBigStar);
			if (p2._0024EOC() != num)
			{
				p2._0024Bmd(num);
			}
		}
	}

	private void _0024lPB(CharacterFastUpgradeInfo p1, IStaticActor p2)
	{
		if (!p1.DivineWeaponUnitInfo._0024Sid())
		{
			return;
		}
		ConfigDataCharacterFastUpgradeInfo targetLevelConf = p1.TargetLevelConf;
		Dictionary<int, int> curEnhanceUnitLevel = p1.DivineWeaponUnitInfo.CurEnhanceUnitLevel;
		ConfigDataDivineWeaponInfo divineWeaponInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1.CharId).Weapon.DivineWeaponInfo;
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
				_0024LPB(configDataDivineWeaponEnhanceUnitInfo, dictionary);
			}
		}
		if (targetLevelConf.DivineWeaponLevel > 0 && !p1.DivineWeaponUnitInfo.CurSkillLearned && divineWeaponInfo.SkillUnitInfo != null)
		{
			_0024mPB(divineWeaponInfo.SkillUnitInfo, dictionary);
		}
		HashSet<int> p3 = new HashSet<int>();
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo2 = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(item2.Key);
			if (configDataDivineWeaponEnhanceUnitInfo2 != null)
			{
				_0024MPB(p2, p1, curEnhanceUnitLevel, configDataDivineWeaponEnhanceUnitInfo2, item2.Value, p3);
			}
		}
	}

	private void _0024LPB(ConfigDataDivineWeaponEnhanceUnitInfo p1, Dictionary<int, int> p2)
	{
		if (p1 == null)
		{
			return;
		}
		foreach (DivineWeaponEnhanceUnitUnlockCond unlockCondition in p1.UnlockConditions)
		{
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(unlockCondition.UnitId);
			if (configDataDivineWeaponEnhanceUnitInfo != null)
			{
				if (!p2.TryGetValue(configDataDivineWeaponEnhanceUnitInfo.ID, out var value) || unlockCondition.Level > value)
				{
					p2.set_Item(configDataDivineWeaponEnhanceUnitInfo.ID, unlockCondition.Level);
				}
				_0024LPB(configDataDivineWeaponEnhanceUnitInfo, p2);
			}
		}
	}

	private void _0024mPB(ConfigDataDivineWeaponEnhanceUnitInfo p1, Dictionary<int, int> p2)
	{
		if (p1 == null)
		{
			return;
		}
		foreach (DivineWeaponEnhanceUnitUnlockCond unlockCondition in p1.UnlockConditions)
		{
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(unlockCondition.UnitId);
			if (configDataDivineWeaponEnhanceUnitInfo != null)
			{
				if (!p2.TryGetValue(configDataDivineWeaponEnhanceUnitInfo.ID, out var value) || unlockCondition.Level > value)
				{
					p2.set_Item(configDataDivineWeaponEnhanceUnitInfo.ID, unlockCondition.Level);
				}
				_0024LPB(configDataDivineWeaponEnhanceUnitInfo, p2);
			}
		}
		if (!p2.TryGetValue(p1.ID, out var value2) || 1 > value2)
		{
			p2.set_Item(p1.ID, 1);
		}
	}

	private void _0024MPB(IStaticActor p1, CharacterFastUpgradeInfo p2, Dictionary<int, int> p3, ConfigDataDivineWeaponEnhanceUnitInfo p4, int p5, HashSet<int> p6)
	{
		if (p4 == null || p6.Contains(p4.ID))
		{
			return;
		}
		foreach (DivineWeaponEnhanceUnitUnlockCond unlockCondition in p4.UnlockConditions)
		{
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(unlockCondition.UnitId);
			if (configDataDivineWeaponEnhanceUnitInfo != null)
			{
				_0024MPB(p1, p2, p3, configDataDivineWeaponEnhanceUnitInfo, unlockCondition.Level, p6);
			}
		}
		int value = 0;
		p3.TryGetValue(p4.ID, out value);
		int num = p5;
		if (num <= 0 && p4.UnitLevelInfos.Count > 0)
		{
			num = p4.UnitLevelInfos.get_Item(p4.UnitLevelInfos.Count - 1).Level;
		}
		int level;
		for (level = value + 1; level <= num; level++)
		{
			ConfigDataDivineWeaponEnhanceUnitLevelInfo configDataDivineWeaponEnhanceUnitLevelInfo = p4.UnitLevelInfos.FirstOrDefault((ConfigDataDivineWeaponEnhanceUnitLevelInfo configDataDivineWeaponEnhanceUnitLevelInfo2) => configDataDivineWeaponEnhanceUnitLevelInfo2.Level == level);
			if (configDataDivineWeaponEnhanceUnitLevelInfo == null)
			{
				continue;
			}
			foreach (ItemInfo needItem in configDataDivineWeaponEnhanceUnitLevelInfo.NeedItems)
			{
				int value2 = 0;
				p2.DivineWeaponUnitInfo.NeedNormalMats.TryGetValue(needItem.ItemId, out value2);
				p2.DivineWeaponUnitInfo.NeedNormalMats.set_Item(needItem.ItemId, value2 + needItem.Count);
			}
		}
		p6.Add(p4.ID);
	}

	private void _0024nPB(CharacterFastUpgradeInfo p1, IStaticActor p2)
	{
		if (!p1.DivineWeaponUnitInfo._0024Sid())
		{
			return;
		}
		ConfigDataCharacterFastUpgradeInfo targetLevelConf = p1.TargetLevelConf;
		Dictionary<int, int> curEnhanceUnitLevel = p1.DivineWeaponUnitInfo.CurEnhanceUnitLevel;
		ConfigDataDivineWeaponInfo divineWeaponInfo = ConfigDataLoader.Instance.GetConfigDataCharacterBaseInfo(p1.CharId).Weapon.DivineWeaponInfo;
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
				_0024LPB(configDataDivineWeaponEnhanceUnitInfo, dictionary);
			}
		}
		if (targetLevelConf.DivineWeaponLevel > 0 && !p1.DivineWeaponUnitInfo.CurSkillLearned && divineWeaponInfo.SkillUnitInfo != null)
		{
			_0024mPB(divineWeaponInfo.SkillUnitInfo, dictionary);
		}
		HashSet<int> p3 = new HashSet<int>();
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo2 = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(item2.Key);
			if (configDataDivineWeaponEnhanceUnitInfo2 != null)
			{
				_0024NPB(p1, p2, curEnhanceUnitLevel, configDataDivineWeaponEnhanceUnitInfo2, item2.Value, p3);
			}
		}
		if (!p1.DivineWeaponUnitInfo.CurSkillLearned)
		{
			foreach (int achievement in divineWeaponInfo.Achievements)
			{
				p2._0024OLd(achievement);
				p2._0024nLd(achievement);
			}
		}
		GameEventDefault p4 = new GameEventDefault(GameEventIdDefine.DivineWeaponEnhanceUpgrade, p1.CharId);
		m_compEventPipeBase._0024StD(p4);
	}

	private void _0024NPB(CharacterFastUpgradeInfo p1, IStaticActor p2, Dictionary<int, int> p3, ConfigDataDivineWeaponEnhanceUnitInfo p4, int p5, HashSet<int> p6)
	{
		if (p4 == null || p6.Contains(p4.ID))
		{
			return;
		}
		foreach (DivineWeaponEnhanceUnitUnlockCond unlockCondition in p4.UnlockConditions)
		{
			ConfigDataDivineWeaponEnhanceUnitInfo configDataDivineWeaponEnhanceUnitInfo = ConfigDataLoader.Instance.GetConfigDataDivineWeaponEnhanceUnitInfo(unlockCondition.UnitId);
			if (configDataDivineWeaponEnhanceUnitInfo != null)
			{
				_0024NPB(p1, p2, p3, configDataDivineWeaponEnhanceUnitInfo, unlockCondition.Level, p6);
			}
		}
		int value = 0;
		p3.TryGetValue(p4.ID, out value);
		for (int i = value + 1; i <= p5; i++)
		{
			p2._0024vmd(p4.ID, i);
		}
		p6.Add(p4.ID);
	}

	public int _0024GoD(int p1)
	{
		if (m_joinCharToGodDemonChar.TryGetValue(p1, out var value))
		{
			return value;
		}
		return 0;
	}

	public bool _0024hoD(int p1, bool p2, ref int p3, int p4, out int p5)
	{
		p5 = 0;
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null || !staticActor._0024QjC())
		{
			p5 = 15151;
			return false;
		}
		int p6 = 0;
		if (p4 > 0)
		{
			IStaticActor staticActor2 = _0024snD(p4);
			if (staticActor2 == null || staticActor2._0024QjC())
			{
				p5 = 15157;
				return false;
			}
			p6 = staticActor2._0024xgC();
			if (m_joinCharToGodDemonChar.TryGetValue(p4, out var value) && value == p1)
			{
				p5 = 15159;
				return false;
			}
			List<int> list = staticActor._0024vjC(p2);
			if (list.Count == 0)
			{
				p5 = 15152;
				return false;
			}
			p3 = list.get_Item(0);
		}
		if (!staticActor._0024wjC(p2, p3, p4, p6, out p5))
		{
			return false;
		}
		return true;
	}

	protected void _0024oPB(int p1, bool p2, int p3, int p4, out int p5)
	{
		IStaticActor staticActor = _0024snD(p1);
		p5 = 0;
		int num = 0;
		if (p4 > 0)
		{
			num = _0024snD(p4)._0024xgC();
			if (m_joinCharToGodDemonChar.TryGetValue(p4, out p5) && p5 > 0)
			{
				IStaticActor staticActor2 = _0024snD(p5);
				if (staticActor2 != null)
				{
					staticActor2._0024xjC(p4);
				}
				else
				{
					_0024qrB("[GodDemon] CharacterGodDemonCharJoinSlot joinCharId:{0} oldOwnerGodDemonL{1} not find", p4, p5);
				}
				m_joinCharToGodDemonChar.Remove(p4);
			}
		}
		int num2 = staticActor._0024WjC(p2, p3, p4, num);
		if (num2 > 0)
		{
			m_joinCharToGodDemonChar.Remove(num2);
		}
		if (p4 > 0)
		{
			m_joinCharToGodDemonChar.set_Item(p4, p1);
		}
		_0024OrB("[GodDemon] GodDemonId:{0} bAttackOrDefend:{1} slotId:{2} joinCharId:{3} joinCharStar:{4} oldGodDemonId:{5} oldJoinCharId:{6}", p1, p2, p3, p4, num, p5, num2);
	}

	protected void _0024OPB()
	{
		m_joinCharToGodDemonChar.Clear();
		new List<IStaticActor>();
		foreach (IStaticActor item in _0024SnD())
		{
			if (!item._0024QjC())
			{
				continue;
			}
			foreach (int item2 in item._0024XjC())
			{
				if (_0024snD(item2) == null)
				{
					_0024qrB("[GodDemon] godDemon:{0} joinCharId:{1} error, fix it", item._0024IJC(), item2);
					item._0024xjC(item2);
				}
				else
				{
					m_joinCharToGodDemonChar.set_Item(item2, item._0024IJC());
				}
			}
		}
	}

	private void _0024pPB(int p1)
	{
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			return;
		}
		int value = 0;
		if (m_joinCharToGodDemonChar.TryGetValue(p1, out value) && value != 0)
		{
			IStaticActor staticActor2 = _0024snD(value);
			if (staticActor2 == null || !staticActor2._0024QjC())
			{
				_0024qrB("[GodDemon] OnCharacterStarUp godDemon:{0} is null or isnot goddemon", value);
				return;
			}
			int num = staticActor2._0024yjC(p1, staticActor._0024xgC(), out var p2);
			_0024OrB("[GodDemon] charId:{0} starup trigger godDemonId:{1} update ratio:{2} result:{3}", p1, value, num, p2);
		}
	}

	public bool _0024HoD(int p1, out int p2)
	{
		if (ConfigDataLoader.Instance.GetConfigDataInnerForceCharacterInfo(p1) == null)
		{
			p2 = 3101;
			return false;
		}
		if (!_0024apB(p1, out var p3, out p2))
		{
			return false;
		}
		if (!p3._0024Dnd(out p2))
		{
			return false;
		}
		ConfigDataInnerForceRefinedTemplateStageInfo configDataInnerForceRefinedTemplateStageInfo = _0024QPB(p1);
		int num = m_compBagBase._0024ijD();
		foreach (ItemInfo material in configDataInnerForceRefinedTemplateStageInfo.Materials)
		{
			if (material.ItemId != num)
			{
				if (!m_compBagBase._0024viD(material))
				{
					p2 = 3002;
					return false;
				}
				continue;
			}
			int num2 = m_compBagBase._0024MUd(p1);
			int num3 = m_compBagBase._0024liD<BagItem>(material.ItemType, material.ItemId)?.m_count ?? 0;
			if (num2 + num3 < material.Count)
			{
				p2 = 3002;
				return false;
			}
		}
		p2 = 0;
		return true;
	}

	public void _0024ioD(int p1, InnerForceRefinedInfo p2)
	{
		ConfigDataInnerForceRefinedTemplateStageInfo configDataInnerForceRefinedTemplateStageInfo = _0024QPB(p1);
		GameFunctionType gameFunctionType = GameFunctionType.GameFunctionType_InnerPower;
		int num = m_compBagBase._0024ijD();
		foreach (ItemInfo material in configDataInnerForceRefinedTemplateStageInfo.Materials)
		{
			if (material.ItemId != num)
			{
				m_compBagBase._0024QiD(material, gameFunctionType);
				continue;
			}
			int num2 = m_compBagBase._0024MUd(p1);
			if (material.Count > num2)
			{
				m_compBagBase._0024IjD(p1, num2, gameFunctionType);
				m_compBagBase._0024OiD(material.ItemType, material.ItemId, material.Count - num2, gameFunctionType);
				_0024rpB(p1, material.Count - num2);
			}
			else
			{
				m_compBagBase._0024IjD(p1, material.Count, gameFunctionType);
			}
		}
		IStaticActor staticActor = _0024snD(p1);
		staticActor._0024end(p2);
		m_operatorLog.OutputTratumrefineOperateLog(p1, staticActor._0024WgC(), staticActor._0024xgC(), 1, p2.InstanceId, staticActor._0024Cnd().Point, 0, 0, null, 0, p2.CurrCount, staticActor._0024Cnd().TotalProperties);
	}

	public bool _0024IoD(int p1, int p2, out int p3)
	{
		if (!_0024apB(p1, out var p4, out p3))
		{
			return false;
		}
		if (!p4._0024End(p2, out p3))
		{
			return false;
		}
		p3 = 0;
		return true;
	}

	public void _0024joD(int p1, int p2, bool p3)
	{
		IStaticActor staticActor = _0024snD(p1);
		InnerForceRefinedInfo innerForceRefinedInfo = staticActor._0024dnd();
		InnerForceRefinedUnitInfo innerForceRefinedUnitInfo = innerForceRefinedInfo.UnitInfos.get_Item(p2);
		int successPercentage = innerForceRefinedUnitInfo.SuccessPercentage;
		staticActor._0024fnd(p2, p3);
		CharacterInnerForceInfo characterInnerForceInfo = staticActor._0024Cnd();
		m_operatorLog.OutputTratumrefineOperateLog(p1, staticActor._0024WgC(), staticActor._0024xgC(), 2, innerForceRefinedInfo.InstanceId, characterInnerForceInfo.Point, p2, innerForceRefinedUnitInfo.Id, p3, successPercentage, innerForceRefinedInfo.CurrCount, characterInnerForceInfo.TotalProperties);
		if (innerForceRefinedInfo._0024kJb())
		{
			m_operatorLog.OutputTratumrefineOperateLog(p1, staticActor._0024WgC(), staticActor._0024xgC(), 3, innerForceRefinedInfo.InstanceId, characterInnerForceInfo.Point, 0, 0, null, 0, innerForceRefinedInfo.CurrCount, characterInnerForceInfo.TotalProperties);
		}
	}

	public bool _0024JoD(int p1, int p2, out int p3)
	{
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_InnerForce, out p3))
		{
			return false;
		}
		if (!_0024apB(p1, out var p4, out p3))
		{
			return false;
		}
		if (!p4._0024gnd(p2, out p3))
		{
			return false;
		}
		if (!_0024rPB())
		{
			p3 = 11120;
			return false;
		}
		int num = m_compBagBase._0024ijD();
		foreach (ItemInfo item in p4._0024Gnd(p2))
		{
			if (item.ItemId != num)
			{
				if (!m_compBagBase._0024viD(item))
				{
					p3 = 3002;
					return false;
				}
				continue;
			}
			int num2 = m_compBagBase._0024MUd(p1);
			int num3 = m_compBagBase._0024liD<BagItem>(item.ItemType, item.ItemId)?.m_count ?? 0;
			if (num2 + num3 < item.Count)
			{
				p3 = 3002;
				return false;
			}
		}
		return true;
	}

	public bool _0024koD(int p1, int p2, out int p3)
	{
		if (!_0024apB(p1, out var p4, out p3))
		{
			return false;
		}
		if (!p4._0024ind(p2, out p3))
		{
			return false;
		}
		ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = p4._0024VKC(p2);
		RepeatedField<ItemInfo> repeatedField = ((configDataInnerForceArcaneSkillInfo.Skill1 == p2) ? configDataInnerForceArcaneSkillInfo.SkillMaterials1 : configDataInnerForceArcaneSkillInfo.SkillMaterials2);
		int num = m_compBagBase._0024JjD();
		foreach (ItemInfo item in repeatedField)
		{
			if (item.ItemId != num)
			{
				if (!m_compBagBase._0024viD(item))
				{
					p3 = 3002;
					return false;
				}
				continue;
			}
			int num2 = m_compBagBase._0024jjD(p1);
			int num3 = m_compBagBase._0024liD<BagItem>(item.ItemType, item.ItemId)?.m_count ?? 0;
			if (num2 + num3 < item.Count)
			{
				p3 = 3002;
				return false;
			}
		}
		return true;
	}

	public void _0024KoD(int p1, int p2)
	{
		IStaticActor staticActor = _0024snD(p1);
		ConfigDataInnerForceArcaneSkillInfo configDataInnerForceArcaneSkillInfo = staticActor._0024VKC(p2);
		RepeatedField<ItemInfo> repeatedField = ((configDataInnerForceArcaneSkillInfo.Skill1 == p2) ? configDataInnerForceArcaneSkillInfo.SkillMaterials1 : configDataInnerForceArcaneSkillInfo.SkillMaterials2);
		GameFunctionType gameFunctionType = GameFunctionType.GameFunctionType_InnerPower;
		int num = m_compBagBase._0024JjD();
		foreach (ItemInfo item in repeatedField)
		{
			if (item.ItemId != num)
			{
				m_compBagBase._0024QiD(item, gameFunctionType);
				continue;
			}
			int num2 = m_compBagBase._0024jjD(p1);
			if (item.Count > num2)
			{
				m_compBagBase._0024kjD(p1, num2, gameFunctionType);
				m_compBagBase._0024OiD(item.ItemType, item.ItemId, item.Count - num2, gameFunctionType);
				_0024RpB(p1, item.Count - num2);
			}
			else
			{
				m_compBagBase._0024kjD(p1, item.Count, gameFunctionType);
			}
		}
		staticActor._0024Ind(p2);
		m_operatorLog.OutputLearnInnerForceArcaneSkillOperateLog(p1, staticActor._0024WgC(), staticActor._0024xgC(), staticActor._0024Cnd().Point, p2);
	}

	protected InnerForceRefinedUnitInfo _0024PPB(int p1, int p2)
	{
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			return null;
		}
		InnerForceRefinedInfo innerForceRefinedInfo = staticActor._0024dnd();
		if (innerForceRefinedInfo == null)
		{
			return null;
		}
		if (p2 >= innerForceRefinedInfo.UnitInfos.Count)
		{
			return null;
		}
		return innerForceRefinedInfo.UnitInfos.get_Item(p2);
	}

	protected void _0024qPB(int p1, int p2)
	{
		IStaticActor staticActor = _0024snD(p1);
		List<ItemInfo> list = staticActor._0024Gnd(p2);
		GameFunctionType gameFunctionType = GameFunctionType.GameFunctionType_InnerPower;
		int num = m_compBagBase._0024ijD();
		foreach (ItemInfo item in list)
		{
			if (item.ItemId != num)
			{
				m_compBagBase._0024QiD(item, gameFunctionType);
				continue;
			}
			int num2 = m_compBagBase._0024MUd(p1);
			if (item.Count > num2)
			{
				m_compBagBase._0024IjD(p1, num2, gameFunctionType);
				m_compBagBase._0024OiD(item.ItemType, item.ItemId, item.Count - num2, gameFunctionType);
				_0024rpB(p1, item.Count - num2);
			}
			else
			{
				m_compBagBase._0024IjD(p1, item.Count, gameFunctionType);
			}
		}
		staticActor._0024hnd(p2);
	}

	protected ConfigDataInnerForceRefinedTemplateStageInfo _0024QPB(int p1)
	{
		return _0024snD(p1)?._0024Jnd();
	}

	public bool _0024rPB()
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
			if (value != null && value._0024vKC())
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

	public void _0024loD(int p1, int p2)
	{
		int p3 = m_compBasicBase._0024WjD();
		m_compBasicBase._0024PkD(p3);
		if (p1 == 0)
		{
			foreach (IStaticActor item in _0024SnD())
			{
				item._0024lnd(p2 != 0);
				item._0024hmd(p3, GameFunctionType.GameFunctionType_GM);
			}
			return;
		}
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor != null)
		{
			staticActor._0024lnd(p2 != 0);
			staticActor._0024hmd(p3, GameFunctionType.GameFunctionType_GM);
		}
	}

	public void _0024LoD(int p1, int p2, int p3, int p4)
	{
		if (p1 == 0)
		{
			foreach (IStaticActor item in _0024SnD())
			{
				item._0024Lnd(p2, p3, p4);
			}
			return;
		}
		_0024snD(p1)?._0024Lnd(p2, p3, p4);
	}

	public void _0024moD(int p1, int p2, int p3)
	{
		if (p1 == 0)
		{
			foreach (IStaticActor item in _0024SnD())
			{
				item._0024mnd(p2 != 0, p3);
			}
			return;
		}
		_0024snD(p1)?._0024mnd(p2 != 0, p3);
	}

	public void _0024MoD(int p1)
	{
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (KeyValuePair<int, ConfigDataCharacterShowInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterShowInfo())
		{
			ConfigDataCharacterShowInfo value = item.Value;
			if (value.OwnerCharId == p1)
			{
				hashSet.Add(value.ID);
			}
		}
		foreach (int item2 in hashSet)
		{
			staticActor._0024omd(item2);
		}
	}

	public bool _0024noD(int p1, out int p2)
	{
		ConfigDataCharacterKillEffectInfo configDataCharacterKillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterKillEffectInfo(p1);
		if (configDataCharacterKillEffectInfo == null)
		{
			p2 = -111;
			return false;
		}
		if (_0024RPB(p1, out var p3, out p2) && p3.SlotCount >= configDataCharacterKillEffectInfo.MaxSlotCount)
		{
			p2 = 14707;
			return false;
		}
		p2 = 0;
		return true;
	}

	public bool _0024NoD(int p1, int p2, int p3, out int p4)
	{
		ConfigDataCharacterKillEffectInfo configDataCharacterKillEffectInfo = ConfigDataLoader.Instance.GetConfigDataCharacterKillEffectInfo(p2);
		if (configDataCharacterKillEffectInfo == null)
		{
			p4 = -111;
			return false;
		}
		if (!_0024apB(p1, out var p5, out p4))
		{
			return false;
		}
		if (!_0024RPB(p2, out var p6, out p4))
		{
			return false;
		}
		if (p3 != 0)
		{
			if (!_0024apB(p3, out var p7, out p4))
			{
				return false;
			}
			if (p7._0024kJC() != p2)
			{
				p4 = 14702;
				return false;
			}
		}
		else if (_0024sPB(p2) >= p6.SlotCount)
		{
			p4 = 14706;
			return false;
		}
		if (p5._0024kJC() == p2)
		{
			p4 = 14701;
			return false;
		}
		if (configDataCharacterKillEffectInfo.KillEffectType == KillEffectType.KillEffectType_Privilege && !configDataCharacterKillEffectInfo.OwnerCharIdList.Contains(p1))
		{
			p4 = 14705;
			return false;
		}
		p4 = 0;
		return true;
	}

	public bool _0024ooD(int p1, int p2, out int p3)
	{
		if (!_0024apB(p1, out var p4, out p3))
		{
			return false;
		}
		if (!_0024RPB(p2, out var _, out p3))
		{
			return false;
		}
		if (p4._0024kJC() != p2)
		{
			p3 = 14702;
			return false;
		}
		p3 = 0;
		return true;
	}

	public void _0024OoD(int p1, int p2, int p3)
	{
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor != null)
		{
			if (m_killEffectId2CharIdSet.ContainsKey(p2) && m_killEffectId2CharIdSet.get_Item(p2).Contains(p3))
			{
				_0024poD(p3, p2);
			}
			int p4 = staticActor._0024kJC();
			_0024SPB(p4, p1);
			_0024tPB(p2, p1);
			_0024QoD(p1, p2);
		}
	}

	public void _0024poD(int p1, int p2)
	{
		_0024QoD(p1, 0);
		_0024SPB(p2, p1);
	}

	public IEnumerable<KillEffectInfo> _0024PoD()
	{
		return m_dcBase._0024BWe();
	}

	public KillEffectInfo _0024qoD(int p1)
	{
		return m_dcBase._0024cWe(p1);
	}

	public void _0024QoD(int p1, int p2)
	{
		m_dcBase._0024aWe(p1, p2);
	}

	public void _0024roD(int p1, int p2)
	{
		m_dcBase._0024AWe(p1, p2);
	}

	public void _0024RoD(int p1)
	{
		m_dcBase._0024Zwe(p1);
		_0024OrB("UnlockKillEffectSkin success, killEffectId={0}", p1);
	}

	public void _0024soD(int p1)
	{
		if (p1 == 0)
		{
			foreach (IStaticActor item in _0024SnD())
			{
				if (item._0024YHC())
				{
					foreach (int reInforceId in item._0024Qmd().ReInforceIds)
					{
						item._0024ZHC(reInforceId);
					}
				}
			}
			return;
		}
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null || !staticActor._0024YHC())
		{
			return;
		}
		foreach (int reInforceId2 in staticActor._0024Qmd().ReInforceIds)
		{
			staticActor._0024ZHC(reInforceId2);
		}
	}

	protected bool _0024RPB(int p1, out KillEffectInfo p2, out int p3)
	{
		p2 = _0024qoD(p1);
		if (p2 == null)
		{
			p3 = 14704;
			return false;
		}
		p3 = 0;
		return true;
	}

	protected int _0024sPB(int p1)
	{
		if (!m_killEffectId2CharIdSet.ContainsKey(p1))
		{
			return 0;
		}
		return m_killEffectId2CharIdSet.get_Item(p1).Count;
	}

	protected void _0024SPB(int p1, int p2)
	{
		if (m_killEffectId2CharIdSet.ContainsKey(p1))
		{
			m_killEffectId2CharIdSet.get_Item(p1).Remove(p2);
			if (m_killEffectId2CharIdSet.get_Item(p1).Count == 0)
			{
				m_killEffectId2CharIdSet.Remove(p1);
			}
		}
	}

	protected void _0024tPB(int p1, int p2)
	{
		if (m_killEffectId2CharIdSet.ContainsKey(p1))
		{
			m_killEffectId2CharIdSet.get_Item(p1).Add(p2);
			return;
		}
		m_killEffectId2CharIdSet.set_Item(p1, new HashSet<int> { p2 });
	}

	public bool _0024SoD(int p1, bool p2, int p3, out int p4)
	{
		if (!_0024apB(p1, out var p5, out p4))
		{
			return false;
		}
		return p5._0024Ond(p2, p3, out p4);
	}

	public virtual bool _0024toD(int p1, bool p2, int p3, out int p4)
	{
		if (!_0024apB(p1, out var p5, out p4))
		{
			return false;
		}
		if (!p5._0024Ond(p2, p3, out p4))
		{
			return false;
		}
		return p5._0024pnd(p2, p3, out p4);
	}

	public bool _0024ToD(int p1, bool p2, int p3, out int p4)
	{
		if (!_0024apB(p1, out var p5, out p4))
		{
			return false;
		}
		return p5._0024qnd(p2, p3, out p4);
	}

	public virtual bool _0024uoD(int p1, bool p2, int p3, out int p4)
	{
		if (!_0024ToD(p1, p2, p3, out p4))
		{
			return false;
		}
		return _0024snD(p1)._0024Qnd(p2, p3, out p4);
	}

	public bool _0024UoD(int p1, int p2, out int p3)
	{
		p3 = 0;
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			p3 = 3200;
			return false;
		}
		if (!staticActor._0024vnd(p2, out p3))
		{
			return false;
		}
		return true;
	}

	public bool _0024voD(int p1, int p2, out int p3, out int p4)
	{
		p4 = 0;
		p3 = 0;
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			p4 = 3200;
			return false;
		}
		staticActor._0024Vnd(p2, out p3, out p4);
		CharacterStarCrystalCondenseLog p5 = staticActor._0024cNd(p2);
		staticActor._0024BNd(p2, new CharacterStarCrystalCondenseLog(), out p4);
		m_operatorLog.OutputCharStarCrystalLog(p1, p2, p5, 1);
		return true;
	}

	public bool _0024VoD(int p1, int p2, out int p3)
	{
		p3 = 0;
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			p3 = 3200;
			return false;
		}
		if (!staticActor._0024Wnd(p2, out p3))
		{
			return false;
		}
		return true;
	}

	public bool _0024woD(int p1, int p2, out int p3)
	{
		p3 = 0;
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			p3 = 3200;
			return false;
		}
		int p4 = 0;
		if (!staticActor._0024xnd(p2, out p4, out p3))
		{
			return false;
		}
		CharacterStarCrystalCondenseLog p5 = staticActor._0024cNd(p2);
		staticActor._0024BNd(p2, new CharacterStarCrystalCondenseLog(), out p3);
		m_operatorLog.OutputCharStarCrystalLog(p1, p2, p5, 0);
		return true;
	}

	public bool _0024WoD(int p1, int p2, int p3, out int p4)
	{
		p4 = 0;
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			p4 = 3200;
			return false;
		}
		if (!staticActor._0024wnd(p2, p3, out p4))
		{
			return false;
		}
		StarCrystalSlotType p5 = StarCrystalSlotType.StarCrystalSlotType_None;
		if (!ConfigDataLoader.Instance.GetStarCrystalSlotTypeByCharIdAndSlotId(p1, p2, out p5))
		{
			_0024qrB("CanStarCrystalCondense this char has no config . slotId：{0}, charId:{1}", p2, p1);
			p4 = -33;
			return false;
		}
		List<ItemInfo> list = _0024TPB(p1, p5, p3);
		if (list == null)
		{
			_0024qrB("CanStarCrystalCondense can not find config ConfigDataStarCrystalCondense by slotType & consumeItemId . slotId：{0}, charId:{1}, consumeItemId:{2}, slotType:{3}", p2, p1, p3, (int)p5);
			p4 = -33;
			return false;
		}
		if (list.Count > 0 && !m_compBagBase._0024UiD(list))
		{
			foreach (ItemInfo item in list)
			{
				if (!m_compBagBase._0024viD(item))
				{
					if (item.ItemType == ItemType.ItemType_Currency)
					{
						p4 = 2007;
					}
					else
					{
						p4 = 3002;
					}
					break;
				}
			}
			return false;
		}
		return true;
	}

	public bool _0024xoD(int p1, int p2, int p3, IEnumerable<BagItem> p4, out int p5)
	{
		p5 = 0;
		if (!m_compFuncOpenBase._0024dVD(GameFunctionType.GameFunctionType_StarCrystal, out p5))
		{
			_0024qrB("GameFunctionType_StarCrystal is not open ErrCode:{0}", p5);
			return false;
		}
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			p5 = 3200;
			return false;
		}
		if (!staticActor._0024wnd(p2, p3, out p5))
		{
			return false;
		}
		StarCrystalSlotType p6 = StarCrystalSlotType.StarCrystalSlotType_None;
		if (!ConfigDataLoader.Instance.GetStarCrystalSlotTypeByCharIdAndSlotId(p1, p2, out p6))
		{
			_0024qrB("CanStarCrystalCondense this char has no config . slotId：{0}, charId:{1}", p2, p1);
			p5 = -33;
			return false;
		}
		int num = 0;
		List<ItemInfo> list = new List<ItemInfo>();
		ConfigDataStarCrystalCondense configDataStarCrystalCondense = _0024yoD(p1, p6, p3);
		if (configDataStarCrystalCondense == null)
		{
			_0024qrB("CanStarCrystalCondense can not find config ConfigDataStarCrystalCondense by slotType & consumeItemId . slotId：{0}, charId:{1}, consumeItemId:{2}, slotType:{3}", p2, p1, p3, (int)p6);
			p5 = -33;
			return false;
		}
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataStarCrystalCondense.ConsumeItemID);
		if (p4 == null || configDataItemInfo == null || configDataStarCrystalCondense.SparkleAdd <= 0 || (configDataItemInfo.Rarity != Rarity.Rarity_R && configDataItemInfo.Rarity != Rarity.Rarity_SR && configDataItemInfo.Rarity != Rarity.Rarity_SSR))
		{
			p5 = -33;
			return false;
		}
		int value = ConfigDataLoader.Instance.GetConfigDataConfigableConst(573).Value;
		int num2 = staticActor._0024Znd((int)p6);
		num += configDataStarCrystalCondense.SparkleAdd;
		list.AddRange(_0024TPB(p1, p6, p3));
		foreach (BagItem item in p4)
		{
			if (item == null || item.m_count <= 0 || item.m_type != ItemType.ItemType_Material)
			{
				p5 = -33;
				return false;
			}
			ConfigDataStarCrystalCondense configDataStarCrystalCondense2 = _0024yoD(p1, p6, item.m_itemId);
			if (configDataStarCrystalCondense2 == null)
			{
				_0024qrB("CanStarCrystalCondense can not find config ConfigDataStarCrystalCondense by slotType & consumeItemId . slotId：{0}, charId:{1}, consumeItemId:{2}, slotType:{3}", p2, p1, item.m_itemId, (int)p6);
				p5 = -33;
				return false;
			}
			ConfigDataItemInfo configDataItemInfo2 = ConfigDataLoader.Instance.GetConfigDataItemInfo(configDataStarCrystalCondense2.ConsumeItemID);
			long num3 = num + (long)configDataStarCrystalCondense2.SparkleAdd * (long)item.m_count;
			if (configDataItemInfo2 == null || configDataStarCrystalCondense2.SparkleAdd <= 0 || (configDataItemInfo2.Rarity != Rarity.Rarity_R && configDataItemInfo2.Rarity != Rarity.Rarity_SR) || num2 + num3 - configDataStarCrystalCondense.SparkleAdd >= value)
			{
				p5 = -33;
				return false;
			}
			for (int i = 0; i < item.m_count; i++)
			{
				list.AddRange(_0024TPB(p1, p6, item.m_itemId));
			}
			num = (int)num3;
		}
		List<ItemInfo> list2 = BagItemHelper._0024XmB(list);
		if (list.Count > 0 && !m_compBagBase._0024UiD(list2))
		{
			foreach (ItemInfo item2 in list2)
			{
				if (!m_compBagBase._0024viD(item2))
				{
					if (item2.ItemType == ItemType.ItemType_Currency)
					{
						p5 = 2007;
					}
					else
					{
						p5 = 3002;
					}
					break;
				}
			}
			return false;
		}
		if (num2 + num < value)
		{
			_0024qrB("CanStarCrystalCondense can not levelup. slotId：{0}, charId:{1}, consumeItemId:{2}, consumeItemIds:{3}", p2, p1, p3, p4);
			p5 = 10403;
			return false;
		}
		return true;
	}

	public List<int> _0024XoD(int p1, int p2, int p3)
	{
		List<int> list = new List<int>();
		Random p4 = m_compBasicBase._0024YJD();
		StarCrystalSlotType p5 = StarCrystalSlotType.StarCrystalSlotType_None;
		if (!ConfigDataLoader.Instance.GetStarCrystalSlotTypeByCharIdAndSlotId(p1, p2, out p5))
		{
			_0024qrB("StarCrystalCondense this char has no config . slotId：{0}, charId:{1}", p2, p1);
			return list;
		}
		ConfigDataStarCrystalCondense configDataStarCrystalCondense = _0024yoD(p1, p5, p3);
		if (configDataStarCrystalCondense == null)
		{
			_0024qrB("StarCrystalCondense can not find config ConfigDataStarCrystalCondense by slotType & consumeItemId . slotId：{0}, charId:{1}, consumeItemId:{2}, slotType:{3}", p2, p1, p3, (int)p5);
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
		List<int> randomNums = p4.GetRandomNums(allStarCrystalId, num);
		list.AddRange(randomNums);
		return list;
	}

	public ConfigDataStarCrystalCondense _0024yoD(int p1, StarCrystalSlotType p2, int p3)
	{
		bool flag = m_compBagBase._0024ljD(p1, p2).Contains(p3);
		ConfigDataStarCrystalCondense configDataStarCrystalCondense = null;
		if (flag)
		{
			int p4 = m_compBagBase._0024LjD(p2);
			return ConfigDataLoader.Instance.GetStarCrystalCondenseBySlotTypeAndConsumeItemId(p2, p4);
		}
		return ConfigDataLoader.Instance.GetStarCrystalCondenseBySlotTypeAndConsumeItemId(p2, p3);
	}

	protected List<ItemInfo> _0024TPB(int p1, StarCrystalSlotType p2, int p3)
	{
		bool flag = m_compBagBase._0024ljD(p1, p2).Contains(p3);
		ConfigDataStarCrystalCondense configDataStarCrystalCondense = _0024yoD(p1, p2, p3);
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
				itemInfo.ItemId = p3;
				list.Add(itemInfo);
			}
			else
			{
				list.Add(itemInfo);
			}
		}
		return list;
	}

	public List<int> _0024YoD(int p1, int p2)
	{
		ConfigDataStarCrystalReforgeInfo value = ConfigDataLoader.Instance.GetAllConfigDataStarCrystalReforgeInfo().FirstOrDefault().Value;
		List<int> list = new List<int>();
		if (value == null || !ConfigDataLoader.Instance.GetStarCrystalSlotTypeByCharIdAndSlotId(p1, p2, out var slotType))
		{
			return list;
		}
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			return list;
		}
		int num = staticActor._0024CPC(p2);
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

	public bool _0024zoD(int p1, int p2, int p3, out int p4)
	{
		p4 = 0;
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			p4 = 3200;
			return false;
		}
		if (!ConfigDataLoader.Instance.GetStarCrystalSlotTypeByCharIdAndSlotId(p1, p2, out var _))
		{
			p4 = -33;
			return false;
		}
		if (staticActor._0024Ynd(p2) != 0)
		{
			p4 = 10401;
			return false;
		}
		CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = staticActor._0024Vmd(p2);
		if (characterDivineWeaponEnhanceUnitInfo == null || characterDivineWeaponEnhanceUnitInfo.Level <= 0)
		{
			p4 = 10402;
			return false;
		}
		ConfigDataStarCrystalReforgeInfo value = ConfigDataLoader.Instance.GetAllConfigDataStarCrystalReforgeInfo().FirstOrDefault().Value;
		ConfigDataStarCrystalInfo configDataStarCrystalInfo = ConfigDataLoader.Instance.GetConfigDataStarCrystalInfo(staticActor._0024CPC(p2));
		if (value == null || configDataStarCrystalInfo == null || !value.SupportLevels.Contains(configDataStarCrystalInfo.Level) || !_0024YoD(p1, p2).Contains(p3))
		{
			p4 = -33;
			return false;
		}
		ConfigDataItemInfo configDataItemInfo = ((value == null) ? null : ConfigDataLoader.Instance.GetConfigDataItemInfo(value.ConsumeItemID));
		if (configDataItemInfo == null || value.ConsumeItemNum <= 0)
		{
			p4 = -33;
			return false;
		}
		ItemInfo p6 = new ItemInfo
		{
			ItemType = configDataItemInfo.ItemType,
			ItemId = value.ConsumeItemID,
			Count = value.ConsumeItemNum
		};
		if (!m_compBagBase._0024viD(p6))
		{
			p4 = 3002;
			return false;
		}
		return true;
	}

	protected void _0024uPB(int p1, int p2, int p3)
	{
		IStaticActor staticActor = _0024snD(p1);
		ConfigDataStarCrystalReforgeInfo value = ConfigDataLoader.Instance.GetAllConfigDataStarCrystalReforgeInfo().FirstOrDefault().Value;
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(value.ConsumeItemID);
		m_compBagBase._0024OiD(configDataItemInfo.ItemType, value.ConsumeItemID, value.ConsumeItemNum, GameFunctionType.GameFunctionType_StarCrystal, "StarCrystalReforge:" + p1 + ":" + p2);
		staticActor._0024ANd(p2, p3, out var _);
	}

	public bool _0024ZoD(int p1, int p2, out int p3)
	{
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			p3 = 3200;
			return false;
		}
		if (!staticActor._0024TLd(p2, out p3))
		{
			return false;
		}
		int p4 = staticActor._0024wLd(p2) + 1;
		ConfigDataCharacterStargazingLevelInfo configDataCharacterStargazingLevelInfo = staticActor._0024VLd(p2, p4);
		if (configDataCharacterStargazingLevelInfo == null)
		{
			p3 = -33;
			return false;
		}
		if (configDataCharacterStargazingLevelInfo.Footprint > 0 && staticActor._0024NLd() < configDataCharacterStargazingLevelInfo.Footprint)
		{
			p3 = 4409;
			return false;
		}
		if (configDataCharacterStargazingLevelInfo.Materials.Count > 0 && !m_compBagBase._0024UiD(configDataCharacterStargazingLevelInfo.Materials))
		{
			p3 = 3002;
			return false;
		}
		return true;
	}

	public void _0024aOD(int p1, int p2)
	{
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			return;
		}
		int num = staticActor._0024wLd(p2);
		List<CharacterFetterInfo> p3 = _0024jpB(p1);
		staticActor._0024uLd(p2);
		int p4 = num + 1;
		ConfigDataCharacterStargazingLevelInfo configDataCharacterStargazingLevelInfo = staticActor._0024VLd(p2, p4);
		if (configDataCharacterStargazingLevelInfo != null)
		{
			foreach (ItemInfo material in configDataCharacterStargazingLevelInfo.Materials)
			{
				m_compBagBase._0024OiD(material.ItemType, material.ItemId, material.Count, GameFunctionType.GameFunctionType_CharacterStargazingLevelUp);
			}
		}
		if (num > 0)
		{
			List<CharacterFetterInfo> p5 = _0024jpB(p1);
			_0024kpB(p1, p3, p5);
		}
		int p6 = ((num <= 0) ? 1 : 2);
		m_operatorLog.OutputCharDestinyLog(p1, staticActor._0024WgC(), staticActor._0024xgC(), p6, p2, staticActor._0024wLd(p2));
		m_operatorLog.OutputWebActivityDevelop(WebActivityEventId.WebActivityEventId_StargazingStepLevelUp);
	}

	public IEnumerable<CharacterStargazingStepInfo> _0024AOD(int p1)
	{
		return _0024snD(p1)?._0024cOC();
	}

	public bool _0024bOD(int p1, out int p2)
	{
		p2 = 0;
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			p2 = 3200;
			return false;
		}
		if (!staticActor._0024WLd(out p2))
		{
			return false;
		}
		if (m_compBagBase._0024TiD())
		{
			p2 = 3001;
			return false;
		}
		return true;
	}

	public void _0024BOD(int p1)
	{
		_0024snD(p1)?._0024xLd();
	}

	public bool _0024cOD(int p1, int p2, out int p3)
	{
		p3 = 0;
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			p3 = 3200;
			return false;
		}
		if (!staticActor._0024YLd(p2, out p3))
		{
			return false;
		}
		if (m_compBagBase._0024TiD())
		{
			p3 = 3001;
			return false;
		}
		return true;
	}

	public void _0024COD(int p1, int p2)
	{
		_0024snD(p1)?._0024ZLd(p2);
	}

	public bool _0024dOD(int p1, out int p2)
	{
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			p2 = 3200;
			return false;
		}
		return staticActor._0024amd(out p2);
	}

	public bool _0024DOD(int p1, int p2, out int p3)
	{
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			p3 = 3200;
			return false;
		}
		if (!staticActor._0024Amd(p2, out p3))
		{
			return false;
		}
		int p4 = staticActor._0024DOC(p2).Level + 1;
		ConfigDataCharacterStargazingLevelInfo configDataCharacterStargazingLevelInfo = staticActor._0024VLd(p2, p4);
		if (configDataCharacterStargazingLevelInfo.Materials.Count > 0 && !m_compBagBase._0024UiD(configDataCharacterStargazingLevelInfo.Materials))
		{
			p3 = 3002;
			return false;
		}
		return true;
	}

	public bool _0024eOD(int p1, int p2, out int p3)
	{
		if (!_0024DOD(p1, p2, out p3))
		{
			return false;
		}
		IStaticActor staticActor = _0024snD(p1);
		staticActor._0024bmd(p2);
		int level = staticActor._0024DOC(p2).Level;
		foreach (ItemInfo material in staticActor._0024VLd(p2, level).Materials)
		{
			m_compBagBase._0024OiD(material.ItemType, material.ItemId, material.Count, GameFunctionType.GameFunctionType_FetterBigStar);
		}
		int p4 = ((level <= 1) ? 1 : 2);
		m_operatorLog.OutputCharDestinyLog(p1, staticActor._0024WgC(), staticActor._0024xgC(), p4, p2, level);
		return true;
	}

	public bool _0024EOD(int p1, int p2, out int p3)
	{
		p3 = 0;
		IStaticActor staticActor = _0024snD(p1);
		if (staticActor == null)
		{
			p3 = 3200;
			return false;
		}
		CharacterStargazingStepInfo characterStargazingStepInfo = staticActor._0024DOC(p2);
		if (characterStargazingStepInfo == null || characterStargazingStepInfo.Level < 0)
		{
			p3 = -33;
			return false;
		}
		return true;
	}

	public bool _0024fOD(int p1, int p2, out int p3)
	{
		if (!_0024EOD(p1, p2, out p3))
		{
			return false;
		}
		_0024snD(p1)._0024Bmd(p2);
		return true;
	}

	public int _0024FOD(int p1)
	{
		return _0024SnD().Count((IStaticActor staticActor) => staticActor._0024XLd() >= p1);
	}

	public int _0024gOD(int p1)
	{
		return _0024SnD().Count((IStaticActor staticActor) => staticActor._0024fOC() >= p1);
	}

	public int _0024GOD()
	{
		return m_charId2Actors.Count;
	}

	public bool _0024hOD(int p1, int p2, int p3, out int p4)
	{
		if (p1 < 0)
		{
			p4 = 3200;
			return false;
		}
		if (p2 < 0)
		{
			p4 = 12851;
			return false;
		}
		if (p3 < 0)
		{
			p4 = 12852;
			return false;
		}
		if (!_0024apB(p1, out var p5, out p4))
		{
			return false;
		}
		ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(p2);
		if (configDataCharacterStargazingStepInfo == null)
		{
			p4 = 12851;
			return false;
		}
		if (!configDataCharacterStargazingStepInfo.IsOneGrade)
		{
			p4 = 12854;
			return false;
		}
		int characterStarMaxLevelByStepId = ConfigDataLoader.Instance.GetCharacterStarMaxLevelByStepId(p2);
		if (p3 > characterStarMaxLevelByStepId)
		{
			p4 = 12852;
			return false;
		}
		if (_0024ApB(p1, p2) >= p3)
		{
			p4 = 12853;
			return false;
		}
		if (_0024HOD(p1, p2, p3) > p5._0024NLd())
		{
			p4 = 4409;
			return false;
		}
		IList<ItemInfo> p6 = _0024iOD(p1, p2, p3);
		if (!m_compBagBase._0024UiD(p6))
		{
			p4 = 3002;
			return false;
		}
		p4 = 0;
		return true;
	}

	public int _0024HOD(int p1, int p2, int p3)
	{
		int actorStepLevel = _0024ApB(p1, p2);
		return ConfigDataLoader.Instance.GetAllConfigDataCharacterStargazingLevelInfo().Where((KeyValuePair<int, ConfigDataCharacterStargazingLevelInfo> keyValuePair2) =>
		{
			KeyValuePair<int, ConfigDataCharacterStargazingLevelInfo> keyValuePair = keyValuePair2;
			return keyValuePair.Value.StepId == p2;
		}).Where((KeyValuePair<int, ConfigDataCharacterStargazingLevelInfo> keyValuePair2) =>
		{
			KeyValuePair<int, ConfigDataCharacterStargazingLevelInfo> keyValuePair = keyValuePair2;
			if (keyValuePair.Value.Level > actorStepLevel)
			{
				keyValuePair = keyValuePair2;
				return keyValuePair.Value.Level <= p3;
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

	public IList<ItemInfo> _0024iOD(int p1, int p2, int p3)
	{
		int num = _0024ApB(p1, p2);
		List<ItemInfo> list = new List<ItemInfo>();
		foreach (KeyValuePair<int, ConfigDataCharacterStargazingLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCharacterStargazingLevelInfo())
		{
			if (item.Value.StepId == p2 && item.Value.Level > num && item.Value.Level <= p3)
			{
				list.AddRange(item.Value.Materials);
			}
		}
		return BagItemHelper._0024XmB(list);
	}

	public void _0024IOD(int p1, int p2, int p3)
	{
		IList<ItemInfo> p4 = _0024iOD(p1, p2, p3);
		m_compBagBase._0024RiD(p4, GameFunctionType.GameFunctionType_GrazingLevelUpOneClick);
		IStaticActor staticActor = _0024snD(p1);
		ConfigDataCharacterStargazingStepInfo configDataCharacterStargazingStepInfo = ConfigDataLoader.Instance.GetConfigDataCharacterStargazingStepInfo(p2);
		int num = _0024ApB(p1, p2);
		if (configDataCharacterStargazingStepInfo.StepType == StargazingStepType.StargazingStepType_Normal)
		{
			for (int i = num; i < p3; i++)
			{
				staticActor._0024uLd(p2);
			}
		}
		else
		{
			for (int j = num; j < p3; j++)
			{
				staticActor._0024bmd(p2);
			}
		}
	}

	public bool _0024jOD(int p1, int p2, out int p3)
	{
		if (!_0024apB(p1, out var p4, out p3))
		{
			return false;
		}
		if (!p4._0024CNd(p2, out p3))
		{
			return false;
		}
		List<ItemInfo> list = new List<ItemInfo>();
		for (int i = p4._0024MjC(); i < p2; i++)
		{
			list.AddRange(p4._0024KNd(i));
		}
		if (!m_compBagBase._0024UiD(list))
		{
			p3 = 3002;
			return false;
		}
		return true;
	}

	public bool _0024JOD(int p1, int p2, ref int p3, out int p4)
	{
		if (!_0024jOD(p1, p2, out p4))
		{
			return false;
		}
		IStaticActor staticActor = _0024snD(p1);
		List<ItemInfo> list = new List<ItemInfo>();
		for (int i = staticActor._0024MjC(); i < p2; i++)
		{
			list.AddRange(staticActor._0024KNd(i));
		}
		m_compBagBase._0024RiD(list, GameFunctionType.GameFunctionType_WeaponEnhance);
		int num = staticActor._0024MjC();
		if (!staticActor._0024dNd(p2, ref p3, out p4))
		{
			return false;
		}
		int num2 = staticActor._0024MjC();
		if (num != num2)
		{
			m_operatorLog.OutputCharWeaponLevelUpLog(p1, staticActor._0024WgC(), staticActor._0024xgC(), num, num2);
			m_operatorLog.OutputWebActivityDevelop(WebActivityEventId.WebActivityEventId_WeaponEnhance);
		}
		return true;
	}

	public bool _0024kOD(int p1, out int p2)
	{
		if (!_0024apB(p1, out var p3, out p2))
		{
			return false;
		}
		if (!p3._0024ENd(out p2))
		{
			return false;
		}
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = p3._0024ojC();
		if (!m_compBagBase._0024UiD(configDataWeaponGradeInfo.NeedItems))
		{
			p2 = 3002;
			return false;
		}
		if (configDataWeaponGradeInfo.NeedRecipeId != 0 && !m_compBagBase._0024YiD(ItemType.ItemType_WeaponRecipe, configDataWeaponGradeInfo.NeedRecipeId, 1))
		{
			p2 = 3002;
			return false;
		}
		return true;
	}

	public bool _0024KOD(int p1, out int p2)
	{
		if (!_0024kOD(p1, out p2))
		{
			return false;
		}
		IStaticActor staticActor = _0024snD(p1);
		ConfigDataWeaponGradeInfo configDataWeaponGradeInfo = staticActor._0024ojC();
		string text = configDataWeaponGradeInfo.NeedRecipeId.ToString();
		m_compBagBase._0024RiD(configDataWeaponGradeInfo.NeedItems, GameFunctionType.GameFunctionType_WeaponGradeUp, text);
		if (configDataWeaponGradeInfo.NeedRecipeId != 0)
		{
			m_compBagBase._0024OiD(ItemType.ItemType_WeaponRecipe, configDataWeaponGradeInfo.NeedRecipeId, 1, GameFunctionType.GameFunctionType_WeaponGradeUp, text);
		}
		staticActor._0024fNd();
		return true;
	}

	public bool _0024lOD(int p1, long p2, int p3, out int p4)
	{
		if (!_0024LOD(p1, p2, p3, out p4, out var p5, out var p6))
		{
			return false;
		}
		if (!p5._0024FNd(p6, p3, out p4))
		{
			return false;
		}
		long num = p5._0024INd(p3);
		if (p2 == num)
		{
			p4 = 3715;
			return false;
		}
		p4 = 0;
		return true;
	}

	public bool _0024LOD(int p1, long p2, int p3, out int p4, out IStaticActor p5, out SoulItemInfo p6)
	{
		p5 = null;
		p6 = null;
		if (!_0024apB(p1, out p5, out p4))
		{
			return false;
		}
		p6 = m_compBagBase._0024LiD<SoulItemInfo>(p2);
		if (p6 == null)
		{
			p4 = 3003;
			return false;
		}
		if (!p5._0024gNd(p6, p3, out p4))
		{
			return false;
		}
		p4 = 0;
		return true;
	}

	public bool _0024mOD(int p1, long p2, int p3, out int p4)
	{
		if (!_0024lOD(p1, p2, p3, out p4))
		{
			return false;
		}
		IStaticActor staticActor = _0024snD(p1);
		int num = m_compBagBase._0024ajD(p2);
		if (num > 0 && !_0024MOD(num, p2, out p4))
		{
			return false;
		}
		long num2 = staticActor._0024INd(p3);
		if (num2 != 0L && num2 != long.MinValue && num2 != long.MaxValue && !_0024nOD(p1, num2, out p4))
		{
			return false;
		}
		if (num > 0 && !_0024nOD(num, p2, out p4))
		{
			return false;
		}
		SoulItemInfo soulItemInfo = m_compBagBase._0024LiD<SoulItemInfo>(p2);
		if (!staticActor._0024GNd(soulItemInfo, p3, out p4))
		{
			return false;
		}
		m_compBagBase._0024yID(p2, staticActor._0024IJC());
		GameEvent p5 = new GameEventDefault(GameEventIdDefine.CharacterInlaySoul, p1);
		m_compPipeBase._0024StD(p5);
		m_operatorLog.OutputCharSoulLog(p1, staticActor._0024WgC(), staticActor._0024xgC(), HeroSoulAction.HeroSoulAction_Inlay, p3, soulItemInfo.m_itemId, p2, soulItemInfo.Level);
		return true;
	}

	public bool _0024MOD(int p1, long p2, out int p3)
	{
		if (!_0024apB(p1, out var p4, out p3))
		{
			return false;
		}
		if (!p4._0024hNd(p2, out p3))
		{
			return false;
		}
		return true;
	}

	public bool _0024nOD(int p1, long p2, out int p3)
	{
		if (!_0024MOD(p1, p2, out p3))
		{
			return false;
		}
		IStaticActor staticActor = _0024snD(p1);
		if (!staticActor._0024HNd(p2, out p3))
		{
			return false;
		}
		m_compBagBase._0024YID(p2);
		GameEvent p4 = new GameEventDefault(GameEventIdDefine.CharacterTakeDownSoul, p1);
		m_compPipeBase._0024StD(p4);
		int p5 = staticActor._0024kNd(p2);
		SoulItemInfo soulItemInfo = m_compBagBase._0024LiD<SoulItemInfo>(p2);
		m_operatorLog.OutputCharSoulLog(p1, staticActor._0024WgC(), staticActor._0024xgC(), HeroSoulAction.HeroSoulAction_TakeDown, p5, soulItemInfo.m_itemId, p2, soulItemInfo.Level);
		p3 = 0;
		return true;
	}
}
