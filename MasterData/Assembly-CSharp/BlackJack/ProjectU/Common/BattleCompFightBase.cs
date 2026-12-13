using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.Utils;
using FixMath.NET;
using ProjectU.LogicBase.Common;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public abstract class BattleCompFightBase : BattleCompBase, IBattleCompFightBase, IBattleCompBase, IBattleFightBase, IBattleEventProcessor, IBattleActorEventListener
{
	private readonly List<ActorBufCreateAreaBySelfLocation> _0024iT = new List<ActorBufCreateAreaBySelfLocation>();

	private bool _0024IT;

	[CompilerGenerated]
	private Action<bool> _0024jT;

	[CompilerGenerated]
	private Action<bool> _0024JT;

	public Action<BattleCamp, bool> EventOnBattleCampActionStarting;

	public Action<BattleTeamBase, bool> EventOnBattleTeamActiving;

	[CompilerGenerated]
	private Action<bool> _0024kT;

	public Action<BattleTeamBase, BattleTeamType, bool> EventOnTeamTurnStarting;

	public Action<BattleTeamBase, bool> EventOnTeamTurnEnding;

	[CompilerGenerated]
	private Action<BattleRecord, bool> _0024KT;

	[CompilerGenerated]
	private Action<BattleRecord> _0024lT;

	[CompilerGenerated]
	private Action _0024LT;

	public Action<BattleTeamBase> EventOnWaitInput;

	public Action<BattleTeamPlayer> EventOnTeamInputTimeOut;

	public Action<BattleTeamPlayer> EventOnTeamTrusteeshipStatusChange;

	public Action<int, SkillTypeEnum, int, bool> EventOnActorSkillChange;

	public Action<int, CharacterEquipType, int> EventOnActorTakeOnJewelry;

	public Action<int, CharacterEquipType> EventOnActorTakeDownJewelry;

	public Action<int> EventOnActorWeaponSoulUpdate;

	public Action<int, SkillTypeEnum, int, int, int> EventOnActorSwapSkill;

	public Action<BattleActorChar> EventOnActorEnterBattle;

	protected IBattleCompProcessQueue m_compProcessQueue;

	protected IBattleCompEventTrigger m_compEventTrigger;

	protected IBattleCompMap m_compMap;

	protected IBattleCompActorContainer m_compActorContainer;

	protected IBattleCompCutscene m_compCutscene;

	protected IBattleCompRecord m_compRecord;

	protected IBattleCompEventPipe m_compEventPipe;

	protected IBattleCompReferee m_battleCompReferee;

	protected IBattleCompFormationSetupBase m_compFormationSetup;

	protected IBattleCompRule m_compRule;

	protected IBattleCompSceneActionHandler m_compSceneActionHandler;

	protected TinyCorutineHelper m_corutineHelper = new TinyCorutineHelper();

	protected DelayExecHelper m_delayExecHelper = new DelayExecHelper();

	protected uint m_currTime;

	protected bool m_isWaitForViewProcessEnd;

	protected BattleTeamBase m_currInTurnTeam;

	protected BattleActorChar m_curActionActor;

	protected BattleActorChar m_curCooperateAttacker;

	protected BattleActorChar m_curCooperateDefender;

	protected FightCtx m_actionCtx = new FightCtx();

	protected MovePassThroughInfo m_movePassThroughInfo = new MovePassThroughInfo();

	protected BattleActorWeatherBuf m_curBattleActorWeatherBuf;

	protected BattleActorEnclosureBuf m_curBattleActorEnclosureBuf;

	protected BattleFightState m_state;

	protected int m_battleTurnCount;

	protected uint m_battleTurnStartTime;

	protected uint m_teamTurnStartTime;

	protected BattleActorChar m_currManualActionCtxActor;

	protected bool m_isWaitInput;

	protected Queue<FightCmd> m_fightCmdQueue = new Queue<FightCmd>();

	protected int m_mapDataVersion;

	protected int m_starCount;

	protected int m_starGainedMask;

	private bool _0024mT;

	private StringBuilder _0024MT = new StringBuilder();

	private ObjectPool<SkillCastPreview> _0024nT = new ObjectPool<SkillCastPreview>(400);

	protected int m_fightStep;

	protected uint m_playerTeamInputTimeout;

	protected uint m_playerTeamInputDuration;

	protected uint m_playerTeamInputDelayTime;

	protected int m_activeTeamIndex;

	protected int m_battleMode;

	protected Dictionary<ControllerId, int> m_summonHuanShouCoolDown = new Dictionary<ControllerId, int>();

	private readonly ListPool<BattleTeamBase> _0024NT = new ListPool<BattleTeamBase>();

	private Func<BattleActorChar, bool> _0024oT = (BattleActorChar battleActorChar) => battleActorChar != null && battleActorChar._0024DbC() == BattleActorSourceType.Formation;

	[CompilerGenerated]
	private Action<int> _0024OT;

	private int _0024pT;

	protected string m_command;

	protected readonly List<string> m_paramList = new List<string>();

	public event Action<bool> EventOnBattleStarting
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = _0024jT;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024jT, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = _0024jT;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024jT, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<bool> EventOnBattleTurnStarting
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = _0024JT;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024JT, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = _0024JT;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024JT, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<bool> EventOnBattleTurnEnding
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = _0024kT;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024kT, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = _0024kT;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024kT, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleRecord, bool> EventOnBattleEnding
	{
		[CompilerGenerated]
		add
		{
			Action<BattleRecord, bool> action = _0024KT;
			Action<BattleRecord, bool> action2;
			do
			{
				action2 = action;
				Action<BattleRecord, bool> value2 = (Action<BattleRecord, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024KT, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleRecord, bool> action = _0024KT;
			Action<BattleRecord, bool> action2;
			do
			{
				action2 = action;
				Action<BattleRecord, bool> value2 = (Action<BattleRecord, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024KT, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleRecord> EventOnBattleEnd
	{
		[CompilerGenerated]
		add
		{
			Action<BattleRecord> action = _0024lT;
			Action<BattleRecord> action2;
			do
			{
				action2 = action;
				Action<BattleRecord> value2 = (Action<BattleRecord>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024lT, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleRecord> action = _0024lT;
			Action<BattleRecord> action2;
			do
			{
				action2 = action;
				Action<BattleRecord> value2 = (Action<BattleRecord>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024lT, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnBattleCancel
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024LT;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024LT, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024LT;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024LT, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	private event Action<int> _0024a
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024OT;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024OT, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024OT;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024OT, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected BattleCompFightBase(IBattleCompOwner _1, uint _1)
		: base(_1)
	{
		m_playerTeamInputTimeout = _1;
		if (m_owner is BattleBase battleBase)
		{
			m_battleMode = battleBase._0024QZC();
		}
	}

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		m_compProcessQueue = m_owner._0024oyC();
		m_compMap = m_owner._0024OyC();
		m_compActorContainer = m_owner._0024pyC();
		m_compCutscene = m_owner._0024qyC();
		m_compRecord = m_owner._0024tyC();
		m_compEventTrigger = m_owner._0024QyC();
		m_compEventPipe = m_owner._0024ryC();
		m_battleCompReferee = m_owner._0024SyC();
		m_compFormationSetup = m_owner._0024PyC();
		m_compRule = m_owner._0024syC();
		m_compSceneActionHandler = m_owner._0024TyC();
		return true;
	}

	public override bool _0024FqC()
	{
		if (!base._0024FqC())
		{
			return false;
		}
		m_compEventPipe._0024LTC(() =>
		{
			foreach (BattleActorChar item in m_compActorContainer._0024NqC())
			{
				item._0024CDC();
			}
		});
		return true;
	}

	public virtual bool _0024QTC(ControllerId _1, GiveUpType _1, out int _1)
	{
		throw new NotImplementedException();
	}

	public void _0024eUC()
	{
		if (m_state == BattleFightState.Inited)
		{
			m_compRecord._0024VwC().m_battleState = 5;
			m_state = BattleFightState.Starting;
			m_isWaitForViewProcessEnd = true;
			m_compMap._0024DZc();
			_0024mQA((BattleTeamBase battleTeamBase) =>
			{
				battleTeamBase._0024tPC(this);
			});
			if (_0024jT != null)
			{
				_0024jT(m_isWaitForViewProcessEnd);
			}
		}
	}

	public bool _0024EUC()
	{
		return m_state == BattleFightState.BattleEnd;
	}

	public bool _0024fUC()
	{
		if (m_state >= BattleFightState.Starting)
		{
			return m_state < BattleFightState.BattleEnding;
		}
		return false;
	}

	public bool _0024FUC()
	{
		return m_isWaitInput;
	}

	public void _0024tqA(bool _1)
	{
		m_isWaitInput = _1;
	}

	public int _0024gUC()
	{
		return m_battleTurnCount;
	}

	public int _0024GUC()
	{
		return m_fightStep;
	}

	public int _0024hUC()
	{
		return m_starCount;
	}

	public int _0024HUC()
	{
		return m_starGainedMask;
	}

	public virtual int _0024IuC(BattleActorChar _1)
	{
		return 10000;
	}

	public virtual int _0024juC(BattleActorChar _1)
	{
		return 10000;
	}

	public virtual int _0024JuC(BattleActorChar _1, out List<int> _1)
	{
		_1 = new List<int>();
		return _0024juC(_1);
	}

	public virtual int _0024kuC(BattleActorChar _1, ActorSkillBase _1, BattleGrid _1, BattleGrid _1, out List<int> _1)
	{
		return _0024JuC(_1, out _1);
	}

	public virtual bool _0024nuC(BattleActorChar _1)
	{
		return false;
	}

	public virtual int _0024KuC()
	{
		return 0;
	}

	public virtual List<LingMaiDamageRateInfo> _0024luC()
	{
		return EnumerableEmptyRefs.EmptyLingMaiDamageRateInfoList;
	}

	public virtual List<int> _0024LuC()
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public virtual int _0024OuC(int _1)
	{
		bool _2;
		return _0024puC(_1, out _2);
	}

	public virtual int _0024puC(int _1, out bool _1)
	{
		_1 = false;
		return 0;
	}

	public bool _0024iUC(ControllerId _1, int _1, out int _1)
	{
		ConfigDataSBSectHuanShouBaseInfo configDataSBSectHuanShouBaseInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(_1);
		if (configDataSBSectHuanShouBaseInfo == null)
		{
			_1 = -111;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataSBSectHuanShouBaseInfo.CharId) == null)
		{
			_1 = -111;
			return false;
		}
		if (!m_compFormationSetup._0024ZtC(_1, _1))
		{
			_1 = 13652;
			return false;
		}
		if (_0024JUC(_1) > 0)
		{
			_1 = 13654;
			return false;
		}
		if (m_compActorContainer._0024wqC(_1))
		{
			_1 = 13653;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024IUC(ControllerId _1, int _1, Grid2D _1, out int _1)
	{
		if (!_0024iUC(_1, _1, out _1))
		{
			return false;
		}
		bool flag = false;
		foreach (BattleGrid item in _0024jUC(_1, _1))
		{
			if (Grid2D._0024ZEb(item._0024dH(), _1))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			_1 = 13655;
			return false;
		}
		_1 = 0;
		return true;
	}

	public IEnumerable<BattleGrid> _0024jUC(ControllerId _1, int _1)
	{
		ConfigDataSBSectHuanShouBaseInfo configDataSBSectHuanShouBaseInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(_1);
		if (configDataSBSectHuanShouBaseInfo == null)
		{
			yield break;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataSBSectHuanShouBaseInfo.CharId);
		if (configDataCharacterInfo == null)
		{
			yield break;
		}
		SkillFormType skillFormType;
		switch (configDataSBSectHuanShouBaseInfo.SummonRange)
		{
		case 1:
			skillFormType = SkillFormType.SkillFormType_Rhombus1;
			break;
		case 2:
			skillFormType = SkillFormType.SkillFormType_Rhombus2;
			break;
		case 3:
			skillFormType = SkillFormType.SkillFormType_Rhombus3;
			break;
		case 4:
			skillFormType = SkillFormType.SkillFormType_Rhombus4;
			break;
		case 5:
			skillFormType = SkillFormType.SkillFormType_Rhombus5;
			break;
		case 6:
			skillFormType = SkillFormType.SkillFormType_Rhombus6;
			break;
		case 7:
			skillFormType = SkillFormType.SkillFormType_Rhombus7;
			break;
		case 8:
			skillFormType = SkillFormType.SkillFormType_Rhombus8;
			break;
		case 9:
			skillFormType = SkillFormType.SkillFormType_Rhombus9;
			break;
		default:
			DebugUtility._0024pdb("GetHuanShouValidSummonGrids, huanShouId:{0} summon range:{1} error", _1, configDataSBSectHuanShouBaseInfo.SummonRange);
			yield break;
		}
		BattleTeamBase battleTeamBase = m_compActorContainer._0024IqC(_1);
		if (battleTeamBase == null)
		{
			yield break;
		}
		BattleBase battleBase = m_owner as BattleBase;
		foreach (BattleActorChar item in m_compActorContainer._0024MqC(battleTeamBase._0024kHA()))
		{
			ListUsePool<BattleGrid> listUsePool = SkillFormHelper._0024By(battleBase, item._0024xbC(), skillFormType);
			foreach (BattleGrid item2 in listUsePool)
			{
				if (item2 != null && item2._0024jH() == null && item2._0024FH(configDataCharacterInfo.MoveType))
				{
					yield return item2;
				}
			}
			listUsePool._0024Hf();
		}
	}

	public int _0024JUC(ControllerId _1)
	{
		if (m_summonHuanShouCoolDown.TryGetValue(_1, out var value))
		{
			return value;
		}
		return 0;
	}

	public virtual bool _0024RuC(ControllerId _1, int _1, out int _1, out List<Grid2D> _1)
	{
		_1 = 13851;
		_1 = EnumerableEmptyRefs.EmptyGrid2DList;
		return false;
	}

	public virtual bool _0024suC(ControllerId _1, int _1, Grid2D _1, out int _1, out List<Grid2D> _1)
	{
		_1 = 13851;
		_1 = EnumerableEmptyRefs.EmptyGrid2DList;
		return false;
	}

	public virtual IEnumerable<Grid2D> _0024SuC(ControllerId _1, int _1, Grid2D _1)
	{
		return EnumerableEmptyRefs.EmptyGrid2DList;
	}

	public virtual bool _0024tuC(ControllerId _1, out int _1, out List<Grid2D> _1)
	{
		_1 = 13851;
		_1 = EnumerableEmptyRefs.EmptyGrid2DList;
		return false;
	}

	public virtual bool _0024TuC(ControllerId _1, Grid2D _1, out int _1, out List<Grid2D> _1)
	{
		_1 = 13851;
		_1 = EnumerableEmptyRefs.EmptyGrid2DList;
		return false;
	}

	public virtual IEnumerable<Grid2D> _0024uuC(ControllerId _1, Grid2D _1)
	{
		return EnumerableEmptyRefs.EmptyGrid2DList;
	}

	public virtual bool _0024UuC(ControllerId _1, Grid2D _1, Grid2D _1, out int _1)
	{
		_1 = 13851;
		return false;
	}

	public virtual int _0024vuC(ControllerId _1, int _1)
	{
		return 0;
	}

	public virtual int _0024VuC(ControllerId _1)
	{
		return 0;
	}

	public virtual FightCmd _0024wuC(ControllerId _1, BattleActorChar _1)
	{
		return _1?._0024DDC();
	}

	public virtual bool _0024ZuC(ControllerId _1, Grid2D _1, Grid2D _1, out int _1)
	{
		_1 = 13851;
		return false;
	}

	public virtual DateTime _0024GuC()
	{
		return DateTime.MinValue;
	}

	public int _0024kUC()
	{
		return _0024pT;
	}

	private void _0024TqA()
	{
		if (m_summonHuanShouCoolDown.Count == 0)
		{
			return;
		}
		foreach (ControllerId item in m_summonHuanShouCoolDown.Keys.ToList())
		{
			int num = m_summonHuanShouCoolDown.get_Item(item);
			if (num > 0)
			{
				m_summonHuanShouCoolDown.set_Item(item, num - 1);
			}
		}
	}

	private void _0024uqA(ControllerId _1, int _1)
	{
		ConfigDataSBSectHuanShouBaseInfo configDataSBSectHuanShouBaseInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(_1);
		m_summonHuanShouCoolDown.set_Item(_1, configDataSBSectHuanShouBaseInfo.SummonCoolDown);
	}

	public BattleTeamBase _0024KUC()
	{
		return m_currInTurnTeam;
	}

	private ulong _0024UqA()
	{
		if (!(m_owner is BattleBase battleBase))
		{
			return 0uL;
		}
		return battleBase._0024FZC();
	}

	public BattleActorBase _0024lUC()
	{
		return m_curActionActor;
	}

	public void _0024LUC(BattleActorChar _1)
	{
		m_curActionActor = _1;
	}

	public virtual void _0024iuC(BattleActorChar _1, ActorSkillBase _1, DamageInfo _1, bool _1, bool _1)
	{
	}

	private BattleActorChar _0024mUC()
	{
		return m_curCooperateAttacker;
	}

	BattleActorChar IBattleCompFightBase._0024pwC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mUC
		return this._0024mUC();
	}

	private void _0024MUC(BattleActorChar _1)
	{
		m_curCooperateAttacker = _1;
	}

	void IBattleCompFightBase._0024PwC(BattleActorChar _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MUC
		this._0024MUC(_1);
	}

	private BattleActorChar _0024nUC()
	{
		return m_curCooperateDefender;
	}

	BattleActorChar IBattleCompFightBase._0024qwC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nUC
		return this._0024nUC();
	}

	private void _0024NUC(BattleActorChar _1)
	{
		m_curCooperateDefender = _1;
	}

	void IBattleCompFightBase._0024QwC(BattleActorChar _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NUC
		this._0024NUC(_1);
	}

	public FightCtx _0024oUC()
	{
		return m_actionCtx;
	}

	public MovePassThroughInfo _0024OUC()
	{
		return m_movePassThroughInfo;
	}

	public BattleActorWeatherBuf _0024pUC()
	{
		return m_curBattleActorWeatherBuf;
	}

	public void _0024PUC(BattleActorWeatherBuf _1)
	{
		m_curBattleActorWeatherBuf = _1;
	}

	public BattleActorEnclosureBuf _0024qUC()
	{
		return m_curBattleActorEnclosureBuf;
	}

	public void _0024QUC(BattleActorEnclosureBuf _1)
	{
		m_curBattleActorEnclosureBuf = _1;
	}

	public void _0024rUC(BattleActorChar _1)
	{
		if (m_battleCompReferee._0024nVC())
		{
			return;
		}
		_0024VUC();
		_0024xUC();
		m_compMap._0024mZc(_1, _1._0024WbC());
		_0024qQA(_1);
		m_compActorContainer._0024OqC(_1: true, (BattleActorChar battleActorChar) =>
		{
			if (battleActorChar != _1)
			{
				battleActorChar._0024TeC();
			}
		});
	}

	public void _0024RUC(BattleActorChar _1)
	{
		_0024QQA(_1);
		_0024bQA();
	}

	public void _0024sUC(BattleActorBase _1, SkillTypeEnum _1, int _1, bool _1)
	{
		if (EventOnActorSkillChange != null)
		{
			EventOnActorSkillChange(_1._0024EbC(), _1, _1, _1);
		}
	}

	public void _0024SUC(BattleActorBase _1, CharacterEquipType _1, int _1)
	{
		if (EventOnActorTakeOnJewelry != null)
		{
			EventOnActorTakeOnJewelry(_1._0024EbC(), _1, _1);
		}
	}

	public void _0024tUC(BattleActorBase _1, CharacterEquipType _1)
	{
		if (EventOnActorTakeDownJewelry != null)
		{
			EventOnActorTakeDownJewelry(_1._0024EbC(), _1);
		}
	}

	public void _0024TUC(BattleActorBase _1)
	{
		if (EventOnActorWeaponSoulUpdate != null)
		{
			EventOnActorWeaponSoulUpdate(_1._0024EbC());
		}
	}

	public void _0024uUC(BattleActorChar _1)
	{
		_1._0024KbC()?._0024lHA(_1);
		m_compActorContainer._0024bQC(_1);
		_0024YqA();
		if (_1._0024ECC())
		{
			_0024VUC();
		}
		_1._0024VI(null, null);
	}

	public virtual void _0024iqC(BattleEvent _1)
	{
		switch (_1._0024FYA())
		{
		case BattleEventType.BattleEventType_OnBattleStart:
			_0024FQA();
			break;
		case BattleEventType.BattleEventType_OnBattleCampStart:
		{
			BattleEventOnBattleCampStart battleEventOnBattleCampStart = _1 as BattleEventOnBattleCampStart;
			if (battleEventOnBattleCampStart.Camp == BattleCamp.Attack)
			{
				m_actionCtx.CurStage = BattleActionStage.AttackCampStart;
			}
			else if (battleEventOnBattleCampStart.Camp == BattleCamp.Defend)
			{
				m_actionCtx.CurStage = BattleActionStage.DefendCampStart;
			}
			_0024VqA(battleEventOnBattleCampStart.Camp);
			_0024aUC(battleEventOnBattleCampStart.Camp);
			break;
		}
		case BattleEventType.BattleEventType_TeamActive:
		{
			BattleEventTeamActive battleEventTeamActive = _1 as BattleEventTeamActive;
			_0024wqA(battleEventTeamActive.Team);
			break;
		}
		case BattleEventType.BattleEventType_DefaultActorActive:
		{
			BattleEventDefaultActorActive battleEventDefaultActorActive = _1 as BattleEventDefaultActorActive;
			_0024WqA(battleEventDefaultActorActive.Actor);
			break;
		}
		case BattleEventType.BattleEventType_AllActorActionEnd:
			_0024xqA();
			break;
		case BattleEventType.BattleEventType_ActorSwapSkill:
		{
			BattleEventActorSwapSkill battleEventActorSwapSkill = _1 as BattleEventActorSwapSkill;
			_0024XqA(battleEventActorSwapSkill.ActorId, battleEventActorSwapSkill.SkillType, battleEventActorSwapSkill.SrcSkillId, battleEventActorSwapSkill.SwapSkillId);
			break;
		}
		case BattleEventType.BattleEventType_OnActorOnEnterBattle:
		{
			BattleEventOnActorEnterBattle battleEventOnActorEnterBattle = _1 as BattleEventOnActorEnterBattle;
			_0024PuC(battleEventOnActorEnterBattle.Actor);
			break;
		}
		}
	}

	public void _0024vqA()
	{
		foreach (BattleActorChar item in m_compActorContainer._0024NqC())
		{
			item._0024CDC();
		}
	}

	private void _0024VqA(BattleCamp _1)
	{
		m_compProcessQueue._0024bab();
		m_compProcessQueue._0024lab(_1);
		m_compProcessQueue._0024bab();
		m_compProcessQueue._0024AZc();
	}

	private void _0024wqA(BattleTeamBase _1)
	{
		bool flag = false;
		if (m_currInTurnTeam != _1)
		{
			flag = true;
			string text = ((m_currInTurnTeam == null) ? ControllerId.ControllerId_None.ToString() : m_currInTurnTeam.ToString());
			string text2 = ((_1 == null) ? ControllerId.ControllerId_None.ToString() : _1.ToString());
			DebugUtility._0024Odb("OnTeamActive Active team change from: {0} to: {1}, sessionId:{2}, randomSeed:{3}, lastResult:{4}", text, text2, _0024UqA(), m_compBasicCtx._0024Lzc(), m_compBasicCtx._0024Jzc());
			m_currInTurnTeam = _1;
		}
		_0024tqA(_1: true);
		if (EventOnWaitInput != null)
		{
			EventOnWaitInput(m_currInTurnTeam);
			if (m_currInTurnTeam is BattleTeamPlayer)
			{
				_0024euC();
			}
		}
		if (flag)
		{
			m_compProcessQueue._0024bab();
			m_compProcessQueue._0024Lab(_1);
			m_compProcessQueue._0024bab();
			m_compProcessQueue._0024AZc();
		}
		m_activeTeamIndex++;
	}

	private void _0024WqA(BattleActorChar _1)
	{
		m_compProcessQueue._0024bab();
		m_compProcessQueue._0024mab(_1);
		m_compProcessQueue._0024bab();
		m_compProcessQueue._0024AZc();
		_0024AQA(_1);
		m_compProcessQueue._0024AZc();
	}

	private void _0024xqA()
	{
		_0024rvC();
	}

	private void _0024XqA(int _1, SkillTypeEnum _1, int _1, int _1)
	{
		if (EventOnActorSwapSkill != null)
		{
			int homologySkillParentIdByChildId = ConfigDataLoader.Instance.GetHomologySkillParentIdByChildId(_1);
			EventOnActorSwapSkill(_1, _1, _1, _1, homologySkillParentIdByChildId);
		}
	}

	protected virtual void _0024PuC(BattleActorChar _1)
	{
		if (EventOnActorEnterBattle != null)
		{
			EventOnActorEnterBattle(_1);
		}
	}

	public void _0024UUC()
	{
		foreach (BattleActorChar item in m_compActorContainer._0024oqC())
		{
			if (item._0024CCC())
			{
				item._0024eCC();
			}
		}
	}

	public void _0024vUC()
	{
		foreach (BattleGrid item in m_compMap._0024hZc())
		{
			item?._0024UH();
		}
		foreach (BattleActorChar item2 in m_compActorContainer._0024oqC())
		{
			if (item2 != null && item2._0024DcC())
			{
				item2._0024ecC(_1: false);
			}
		}
	}

	private void _0024yqA()
	{
		IBattleActorEnv battleActorEnv = m_owner as IBattleActorEnv;
		try
		{
			foreach (BattleActorChar item in m_compActorContainer._0024nqC())
			{
				battleActorEnv._0024wad(item);
			}
		}
		catch (Exception ex)
		{
			DebugUtility._0024Odb(ex.ToString());
		}
	}

	public void _0024VUC()
	{
		_0024YqA();
		_0024UUC();
		_0024vUC();
		_0024yqA();
	}

	public void _0024wUC(ActorBufCreateAreaBySelfLocation _1)
	{
		if (!_0024iT.Contains(_1))
		{
			_0024iT.Add(_1);
		}
	}

	public void _0024WUC(ActorBufCreateAreaBySelfLocation _1)
	{
		_0024iT.Remove(_1);
	}

	public void _0024YqA()
	{
		if (_0024IT || _0024iT.Count == 0)
		{
			return;
		}
		_0024IT = true;
		try
		{
			foreach (ActorBufCreateAreaBySelfLocation item in new List<ActorBufCreateAreaBySelfLocation>(_0024iT))
			{
				item._0024CM();
			}
		}
		finally
		{
			_0024IT = false;
		}
	}

	public void _0024xUC()
	{
		foreach (BattleActorChar item in m_compActorContainer._0024nqC())
		{
			item._0024GCC();
		}
	}

	public void _0024XUC(BattleGrid _1, BattleGrid _1)
	{
		List<BattleActorChar> list = m_compActorContainer._0024oqC();
		IBattleCompMap compMap = m_compMap;
		List<BattleGrid> list2 = (list2 = compMap._0024OZc().ToList());
		compMap._0024QZc(list, _0024gUC());
		List<BattleGrid> list3 = compMap._0024OZc();
		m_compProcessQueue._0024qab(list2, list3, (List<BattleGrid>)compMap._0024hZc(), _1: true, _1, _1);
		m_compProcessQueue._0024bab();
	}

	public void _0024yUC(int _1)
	{
		if (_1 == 1)
		{
			_0024XUC(null, null);
			return;
		}
		List<BattleGrid> list = (List<BattleGrid>)m_compMap._0024hZc();
		m_compProcessQueue._0024qab(EnumerableEmptyRefs.EmptyGridLst, list, list, _1: true, null, null);
		m_compProcessQueue._0024bab();
	}

	private bool _0024zqA(int _1, int _1, int _1, int _1)
	{
		foreach (BattleActorChar item in m_compActorContainer._0024NqC())
		{
			if (item._0024OaC() && item._0024KbC() != null && item._0024kbC()._0024GyA() && !item._0024QbC() && (item._0024pbC().m_y > _1 || item._0024pbC().m_y < _1 || item._0024pbC().m_x > _1 || item._0024pbC().m_x < _1))
			{
				return true;
			}
		}
		return false;
	}

	private void _0024ZqA(int _1, int _1, int _1, int _1)
	{
		List<BattleActorChar> list = null;
		foreach (BattleActorChar item in m_compActorContainer._0024NqC())
		{
			if (item._0024OaC() && item._0024KbC() != null && item._0024kbC()._0024GyA() && !item._0024QbC() && (item._0024pbC().m_y > _1 || item._0024pbC().m_y < _1 || item._0024pbC().m_x > _1 || item._0024pbC().m_x < _1))
			{
				if (list == null)
				{
					list = new List<BattleActorChar>();
				}
				list.Add(item);
			}
		}
		if (list == null)
		{
			return;
		}
		foreach (BattleActorChar item2 in list)
		{
			item2._0024tEC();
		}
	}

	private int _0024aQA()
	{
		List<BattleActorChar> list = m_compActorContainer._0024NqC();
		int num = int.MaxValue;
		foreach (BattleActorChar item in list)
		{
			if (item._0024OaC() && item._0024KbC() != null && item._0024kbC()._0024GyA() && item._0024pbC().m_y < num)
			{
				num = item._0024pbC().m_y;
			}
		}
		return num;
	}

	public void _0024YUC()
	{
		if (m_compBasicCtx._0024hzc().OnlyForwardBackward.Count != 0 && m_compBasicCtx._0024hzc().OnlyForwardBackward.get_Item(0) != 0)
		{
			int num = _0024aQA();
			int num2 = m_compBasicCtx._0024hzc().OnlyForwardBackward.get_Item(1);
			int num3 = m_compBasicCtx._0024hzc().OnlyForwardBackward.get_Item(2);
			int num4 = m_compBasicCtx._0024hzc().OnlyForwardBackward.get_Item(3);
			int num5 = num - (num3 - 1) / 2;
			int num6 = num + (num3 - 1) / 2;
			int num7 = num2 - (num4 - 1) / 2;
			int num8 = num2 + (num4 - 1) / 2;
			m_compProcessQueue._0024Qab(num2, num);
			while (_0024zqA(num5, num6, num7, num8))
			{
				_0024ZqA(num5, num6, num7, num8);
			}
		}
	}

	public void _0024AQA(BattleActorChar _1)
	{
		foreach (BattleActorChar item in m_compActorContainer._0024nqC())
		{
			foreach (ActorBufAttachBuf4SelfOnDefaultActorActive item2 in item._0024wBC<ActorBufAttachBuf4SelfOnDefaultActorActive>(BufFuncType.BufFuncType_AttachBuf4SelfOnDefaultActorActive))
			{
				if (item2._0024Ak() == 1 && BattleTeamTypeRelationship._0024FyA(item, _1))
				{
					item2._0024WFC();
				}
				else if (item2._0024Ak() == 0 && !BattleTeamTypeRelationship._0024FyA(item, _1))
				{
					item2._0024WFC();
				}
			}
		}
	}

	public string _0024zUC()
	{
		return "";
	}

	public void _0024ZUC(string _1)
	{
		if (BattleLogSetting._0024Ceb())
		{
			(m_owner as IBattleActorEnv)._0024jZC(_1);
		}
	}

	public bool _0024avC(int _1, int _1, int _1, int _1, int _1, int _1, int _1, Dictionary<PropertiesId, Fix64> _1, out BattleActorBase _1, out int _1, BattleActorBase _1 = null, bool _1 = false, int _1 = 0)
	{
		BattleTeamBase battleTeamBase = m_compActorContainer._0024DQC(_1, (BattleTeamType)_1);
		if (!_0024quC(battleTeamBase, 1, out _1))
		{
			_1 = null;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(_1) == null)
		{
			_1 = null;
			return false;
		}
		_1 = 0;
		_1 = m_compActorContainer._0024YqC(BattleActorSourceType.Summon, (BattleTeamType)_1, _1, _1, _1, _1, _1, new Grid2D(_1, _1), _1);
		if (_1 == null)
		{
			return false;
		}
		if (_1 != null)
		{
			_0024bvC(_1, _1, _1);
			BattleActorChar battleActorChar = _1 as BattleActorChar;
			BattleActorChar battleActorChar2 = _1 as BattleActorChar;
			if (battleActorChar != null && battleActorChar2 != null && !battleActorChar2._0024sEC())
			{
				battleActorChar._0024PI(battleActorChar2._0024OI());
			}
		}
		_1._0024IaC();
		return true;
	}

	public bool _0024AvC(CharInstanceInfo _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1, BattleActorBase _1 = null, Dictionary<PropertiesId, Fix64> _1 = null, bool _1 = false)
	{
		BattleTeamBase battleTeamBase = m_compActorContainer._0024DQC(_1, (BattleTeamType)_1);
		if (!_0024quC(battleTeamBase, 1, out _1))
		{
			_1 = null;
			return false;
		}
		_1 = 0;
		_1 = m_compActorContainer._0024zqC(BattleActorSourceType.Summon, (BattleTeamType)_1, _1, _1, _1, new Grid2D(_1, _1), 0, _1);
		if (_1 == null)
		{
			return false;
		}
		if (_1 != null)
		{
			_0024bvC(_1, _1, _1);
			BattleActorChar battleActorChar = _1 as BattleActorChar;
			BattleActorChar battleActorChar2 = _1 as BattleActorChar;
			if (battleActorChar != null && battleActorChar2 != null && !battleActorChar2._0024sEC())
			{
				battleActorChar._0024PI(battleActorChar2._0024OI());
			}
		}
		_1._0024IaC();
		return true;
	}

	protected virtual void _0024bvC(BattleActorBase _1, BattleActorBase _1, bool _1)
	{
		if (_1 is BattleActorChar battleActorChar)
		{
			if (!battleActorChar._0024sEC())
			{
				_1.MasterID = _1._0024EbC();
				_1.m_masterActor = battleActorChar;
			}
			_1._0024BI(battleActorChar._0024seC());
			_1._0024cI(battleActorChar._0024SeC());
			if (_1)
			{
				_1._0024DI(battleActorChar);
			}
		}
	}

	public bool _0024BvC(int _1, int _1, int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1, BattleActorChar _1, bool _1 = false, Dictionary<PropertiesId, Fix64> _1 = null)
	{
		_1 = 0;
		_1 = null;
		if (m_compMap._0024EZc(_1, _1) == null)
		{
			_1 = int.MinValue;
			return false;
		}
		_1 = m_compActorContainer._0024zPC(BattleActorSourceType.Summon, _1, _1, _1, new Grid2D(_1, _1), BattleDir.BattleDir_Up, _1, _1, _1, _1, _1);
		if (_1 == null)
		{
			return false;
		}
		_1._0024IaC();
		return true;
	}

	public bool _0024cvC(int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1, BattleActorBase _1)
	{
		_1 = 0;
		_1 = m_compActorContainer._0024ZPC(BattleActorSourceType.Summon, _1, _1, _1, new Grid2D(_1, _1), _1, -1, _1);
		if (_1 == null)
		{
			return false;
		}
		_1._0024IaC();
		return true;
	}

	public bool _0024CvC(BattleActorBase _1, int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1)
	{
		_1 = 0;
		_1 = m_compActorContainer._0024YPC(_1, BattleActorSourceType.Summon, _1, _1, _1, new Grid2D(_1, _1), _1);
		if (_1 == null)
		{
			return false;
		}
		_1._0024IaC();
		return true;
	}

	public bool _0024dvC(BattleActorBase _1, int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1)
	{
		_1 = 0;
		_1 = m_compActorContainer._0024fqC(_1, BattleActorSourceType.Summon, _1, _1, _1, new Grid2D(_1, _1), _1);
		if (_1 == null)
		{
			return false;
		}
		_1._0024IaC();
		return true;
	}

	public bool _0024DvC(int _1, BattleTeamBase _1, Grid2D _1, out BattleActorBase _1, out int _1)
	{
		_1 = m_compActorContainer._0024aQC(BattleActorSourceType.Summon, _1, _1, _1);
		if (_1 == null)
		{
			_1 = 13656;
			return false;
		}
		_1._0024IaC();
		_0024uqA(_1._0024rHA(), _1);
		_1 = 0;
		return true;
	}

	public virtual bool _0024quC(BattleTeamBase _1, int _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	public SkillCastPreview _0024evC()
	{
		return _0024nT._0024Rdb();
	}

	public void _0024EvC(SkillCastPreview _1)
	{
		_0024nT._0024sdb(_1);
	}

	public bool _0024fvC()
	{
		return _0024BQA();
	}

	public virtual bool _0024fuC()
	{
		return false;
	}

	public virtual bool _0024YuC()
	{
		return m_fightCmdQueue.Count > 0;
	}

	public ActorSkillBase _0024FvC()
	{
		ActorSkillBase actorSkillBase = _0024oUC().ActiveSkill;
		if (actorSkillBase == null)
		{
			return null;
		}
		if (_0024oUC().CurStage != BattleActionStage.BeforeCastSkill && _0024oUC().CooperateAttackStage == CooperateAttackStage.CooperateAttackStart)
		{
			ActorSkillBase actorSkillBase2 = actorSkillBase._0024reA();
			if (actorSkillBase2 == null)
			{
				return null;
			}
			actorSkillBase = actorSkillBase2;
		}
		if (_0024oUC().CooperateAttackStage == CooperateAttackStage.DamageByTargetLocation)
		{
			ActorSkillBase actorSkillBase3 = actorSkillBase._0024ReA();
			if (actorSkillBase3 != null)
			{
				actorSkillBase = actorSkillBase3;
			}
		}
		return actorSkillBase;
	}

	public virtual Grid2D _0024QuC(BattleActorSouShenMonsterRefiner _1, BattleSouShenCard _1, List<Grid2D> _1)
	{
		return Grid2D.Null;
	}

	public virtual Grid2D _0024ruC(BattleActorSouShenMonsterRefiner _1, IEnumerable<int> _1, List<Grid2D> _1)
	{
		return Grid2D.Null;
	}

	protected void _0024bQA()
	{
		m_curCooperateAttacker = null;
		m_curCooperateDefender = null;
	}

	public void _0024gvC(BattleViewProcessType _1)
	{
		m_isWaitForViewProcessEnd = false;
	}

	public override void _0024Gzc(uint _1)
	{
		m_currTime += _1;
		if (!m_battleCompReferee._0024mVC() && m_state != BattleFightState.Inited && !_0024BQA() && !_0024gQA())
		{
			_0024rTC(_1);
		}
	}

	protected bool _0024BQA()
	{
		if (m_isWaitForViewProcessEnd)
		{
			return true;
		}
		if (m_compCutscene._0024JTC())
		{
			return true;
		}
		if (m_compProcessQueue._0024BZc())
		{
			return true;
		}
		if (m_owner._0024TyC()._0024twC())
		{
			return true;
		}
		if (m_compEventPipe._0024KTC())
		{
			return true;
		}
		if (m_corutineHelper.Tick())
		{
			return true;
		}
		if (m_delayExecHelper._0024sRA())
		{
			return true;
		}
		return false;
	}

	protected virtual void _0024rTC(uint _1)
	{
	}

	public void _0024GvC(FightCmd _1)
	{
		m_fightCmdQueue.Enqueue(_1);
	}

	public void _0024hvC(int _1)
	{
		if (!m_compBasicCtx._0024izc())
		{
			DebugUtility._0024Odb("OnBattleCancel, code:{0}", _1);
			m_state = BattleFightState.BattleEnd;
			m_compBasicCtx._0024qh();
			if (_0024LT != null)
			{
				_0024LT();
			}
		}
	}

	private FightCmd _0024cQA(ControllerId _1, GiveUpType _1)
	{
		return new FightCmd
		{
			m_cmdType = FightCmdType.GiveUp,
			m_param1 = (int)_1,
			m_param2 = (int)_1,
			m_extraInfo = 
			{
				m_battleTeamType = ControllerIdHelper._0024Aeb(_1),
				m_curTurn = _0024gUC()
			}
		};
	}

	protected void _0024CQA(ControllerId _1, GiveUpType _1)
	{
		FightCmd fightCmd = _0024cQA(_1, _1);
		_0024GvC(fightCmd);
	}

	public void _0024dQA(ControllerId _1, GiveUpType _1)
	{
		FightCmd fightCmd = _0024cQA(_1, _1);
		m_compRecord._0024wwC(fightCmd);
	}

	public virtual void _0024FuC(int _1)
	{
	}

	public virtual int _0024guC(ControllerId _1)
	{
		return 0;
	}

	public BattleActorChar _0024HvC()
	{
		return m_currManualActionCtxActor;
	}

	public bool _0024ivC(ControllerId _1, int _1, out int _1)
	{
		if (m_state != BattleFightState.InCampAction)
		{
			DebugUtility._0024Odb("CheckManualActionCtxOpen state:{0}", m_state);
			_1 = 1009;
			return false;
		}
		if (m_currInTurnTeam == null)
		{
			DebugUtility._0024Odb("CheckManualActionCtxOpen cur team is null");
			_1 = 1009;
			return false;
		}
		if (m_currInTurnTeam._0024rHA() != _1)
		{
			DebugUtility._0024Odb("CheckManualActionCtxOpen error cur team:{0}, req controller:{1}", m_currInTurnTeam.ToString(), _1);
			_1 = 1009;
			return false;
		}
		BattleActorChar battleActorChar = (BattleActorChar)m_compActorContainer._0024LqC(_1);
		if (battleActorChar == null)
		{
			DebugUtility._0024Odb("CheckManualActionCtxOpen no actor for actorId:{0}", _1);
			_1 = 1009;
			return false;
		}
		if (m_currInTurnTeam._0024JHA() != battleActorChar._0024JbC())
		{
			DebugUtility._0024Odb("CheckManualActionCtxOpen error cur team:{0}, actor:{1}, teamId:{2}", m_currInTurnTeam._0024JHA(), _1, battleActorChar._0024JbC());
			_1 = 1009;
			return false;
		}
		if (battleActorChar._0024KbC()._0024oHA() && !battleActorChar._0024QEC())
		{
			DebugUtility._0024Odb("CheckManualActionCtxOpen actorId:{0} is not force action", _1);
			_1 = 1009;
			return false;
		}
		if (!battleActorChar._0024ufC())
		{
			DebugUtility._0024Odb("CheckManualActionCtxOpen actorId:{0} ManualActionCtxOpen failed", _1);
			_1 = 1009;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024IvC(ControllerId _1, int _1)
	{
		if (!_0024ivC(_1, _1, out var _2))
		{
			DebugUtility._0024Odb("ManualActionCtxOpen error: {0}", _2);
			return false;
		}
		if (m_currManualActionCtxActor != null && m_currManualActionCtxActor._0024EbC() != _1)
		{
			DebugUtility._0024Odb("ManualActionCtxOpen switch actor, cancel old context. controllerId:{0} oldActorId:{1} oldCurrGrid:{2} oldOrgGrid:{3} newActorId:{4}", _1, m_currManualActionCtxActor._0024EbC(), m_currManualActionCtxActor._0024WbC(), m_currManualActionCtxActor._0024xbC(), _1);
			if (!m_currManualActionCtxActor._0024UfC())
			{
				DebugUtility._0024Pdb("ManualActionCtxOpen cancel old context failed. controllerId:{0} oldActorId:{1} newActorId:{2}", _1, m_currManualActionCtxActor._0024EbC(), _1);
			}
			m_currManualActionCtxActor = null;
		}
		BattleActorChar currManualActionCtxActor = (BattleActorChar)m_compActorContainer._0024LqC(_1);
		m_currManualActionCtxActor = currManualActionCtxActor;
		return true;
	}

	public bool _0024jvC(ControllerId _1, int _1)
	{
		if (!(m_compActorContainer._0024LqC(_1) is BattleActorChar battleActorChar))
		{
			return false;
		}
		if (!_0024LQA(_1, battleActorChar))
		{
			return false;
		}
		if (!battleActorChar._0024UfC())
		{
			return false;
		}
		m_currManualActionCtxActor = null;
		return true;
	}

	public bool _0024JvC(ControllerId _1, int _1, Grid2D _1)
	{
		BattleActorChar battleActorChar = (BattleActorChar)m_compActorContainer._0024LqC(_1);
		if (battleActorChar == null)
		{
			return false;
		}
		if (!_0024LQA(_1, battleActorChar))
		{
			return false;
		}
		if (!battleActorChar._0024vfC(_1))
		{
			return false;
		}
		m_currManualActionCtxActor = battleActorChar;
		return true;
	}

	public bool _0024kvC(ControllerId _1, int _1, int _1, Grid2D _1, Grid2D _1, Grid2D _1, out int _1, List<int> _1 = null, bool _1 = false)
	{
		BattleActorChar battleActorChar = (BattleActorChar)m_compActorContainer._0024LqC(_1);
		if (battleActorChar == null)
		{
			_1 = 1026;
			return false;
		}
		if (!_0024LQA(_1, battleActorChar))
		{
			_1 = 1009;
			return false;
		}
		if (!battleActorChar._0024VfC(_1, _1, _1, _1, out _1, _1, _1))
		{
			return false;
		}
		m_currManualActionCtxActor = null;
		return true;
	}

	public bool _0024KvC(ControllerId _1, int _1, Grid2D _1, out int _1)
	{
		return _0024lvC(_1, _1, _1, _1: false, out _1);
	}

	public bool _0024lvC(ControllerId _1, int _1, Grid2D _1, bool _1, out int _1)
	{
		BattleActorChar battleActorChar = (BattleActorChar)m_compActorContainer._0024LqC(_1);
		if (battleActorChar == null)
		{
			_1 = 1026;
			return false;
		}
		if (!_0024LQA(_1, battleActorChar))
		{
			_1 = 1009;
			return false;
		}
		if (!battleActorChar._0024wfC(_1, _1, out _1))
		{
			return false;
		}
		m_currManualActionCtxActor = null;
		_1 = 0;
		return true;
	}

	public bool _0024LvC(ControllerId _1, int _1, int _1, Grid2D _1, Grid2D _1, out int _1)
	{
		BattleActorChar battleActorChar = (BattleActorChar)m_compActorContainer._0024LqC(_1);
		if (battleActorChar == null)
		{
			_1 = 1026;
			return false;
		}
		if (!_0024LQA(_1, battleActorChar))
		{
			_1 = 1009;
			return false;
		}
		if (!battleActorChar._0024OeC())
		{
			_1 = 1090;
			return false;
		}
		if (m_currInTurnTeam != null)
		{
			m_currInTurnTeam._0024BiA();
		}
		if (!battleActorChar._0024WfC(_1, _1, _1, out _1))
		{
			return false;
		}
		m_currManualActionCtxActor = null;
		return true;
	}

	public bool _0024mvC(ControllerId _1, out int _1)
	{
		foreach (BattleActorBase item in m_compActorContainer._0024kqC(_1)._0024MHA())
		{
			if (item is BattleActorChar battleActorChar && !battleActorChar._0024qeC() && battleActorChar._0024LbC() && !battleActorChar._0024XfC(battleActorChar._0024pbC(), out _1))
			{
				DebugUtility._0024pdb("ManualActionCtxMakeCompleteTeamTurn controllerId:{0} failed to wait actor:{1}, code:{2}", _1, battleActorChar._0024EbC(), _1);
			}
		}
		_1 = 0;
		return true;
	}

	public void _0024MvC(ControllerId _1, bool _1)
	{
		foreach (BattleTeamBase item in m_compActorContainer._0024KqC(_1))
		{
			if (item is BattleTeamPlayer battleTeamPlayer)
			{
				_0024EQA(battleTeamPlayer, _1);
			}
		}
	}

	public bool _0024nvC(ControllerId _1, int _1, Grid2D _1, out int _1)
	{
		if (!_0024LQA(_1, null))
		{
			_1 = 1009;
			return false;
		}
		if (!_0024DQA(_1, _1, _1, out _1))
		{
			DebugUtility._0024Pdb("CheckManualActionCtxMakeSummonHuanShou fail, code:{0}", _1);
			return false;
		}
		_0024eQA(_1, _1, _1);
		return true;
	}

	private bool _0024DQA(ControllerId _1, int _1, Grid2D _1, out int _1)
	{
		DebugUtility._0024Odb("CheckManualActionCtxMakeSummonHuanShou controllerId={0} huanShouId={1} pos={2}", _1, _1, _1);
		if (m_state != BattleFightState.InCampAction)
		{
			_1 = 1106;
			return false;
		}
		if (m_currManualActionCtxActor != null && !_0024jvC(_1, m_currManualActionCtxActor._0024EbC()))
		{
			_1 = 1107;
			return false;
		}
		if (m_currInTurnTeam._0024oHA())
		{
			_1 = 1108;
			return false;
		}
		if (_0024YuC())
		{
			_1 = 1056;
			return false;
		}
		if (!m_currInTurnTeam._0024ciA())
		{
			_1 = 1021;
			return false;
		}
		if (!_0024IUC(_1, _1, _1, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024eQA(ControllerId _1, int _1, Grid2D _1)
	{
		BattleTeamBase battleTeamBase = m_compActorContainer._0024kqC(_1);
		FightCmd fightCmd = new FightCmd
		{
			m_cmdType = FightCmdType.SummonHuanShou,
			m_param1 = battleTeamBase._0024JHA(),
			m_param2 = _1,
			m_param3 = _1._0024WEb()
		};
		IBattleActorEnv battleActorEnv = m_owner as IBattleActorEnv;
		fightCmd.m_extraInfo.m_curTurn = battleActorEnv._0024gUC();
		fightCmd.m_extraInfo.m_battleTeamType = battleTeamBase._0024kHA();
		battleActorEnv._0024SzC(battleTeamBase._0024JHA(), fightCmd);
	}

	public virtual bool _0024WuC(ControllerId _1, int _1, int _1, Grid2D _1, Grid2D _1, out int _1)
	{
		_1 = 13851;
		return false;
	}

	public virtual bool _0024xuC(ControllerId _1, int _1, out int _1)
	{
		_1 = 13851;
		return false;
	}

	public virtual bool _0024XuC(ControllerId _1, int _1, Grid2D _1, Grid2D _1, out int _1)
	{
		_1 = 13851;
		return false;
	}

	public virtual bool _0024yuC(ControllerId _1, int _1, out int _1)
	{
		_1 = 13851;
		return false;
	}

	public virtual bool _0024zuC(ControllerId _1, Grid2D _1, Grid2D _1, int _1, out int _1)
	{
		_1 = 13851;
		return false;
	}

	public void _0024EQA(BattleTeamPlayer _1, bool _1)
	{
		if (_1)
		{
			_1._0024oIA();
			m_compRecord._0024VwC().m_controlTypes.set_Item((int)_1._0024rHA(), BattleControlType.BattleControlType_Trusteeship);
		}
		else
		{
			_1._0024OIA();
			m_compRecord._0024VwC().m_controlTypes.set_Item((int)_1._0024rHA(), BattleControlType.BattleControlType_Manual);
		}
		if (EventOnTeamTrusteeshipStatusChange != null)
		{
			EventOnTeamTrusteeshipStatusChange(_1);
		}
	}

	private bool _0024NvC(int _1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = m_compBasicCtx._0024hzc();
		if (configDataBattleSceneInfo.Maps == null || _1 < 0 || _1 >= configDataBattleSceneInfo.Maps.Count)
		{
			return false;
		}
		if (_1 == _0024pT)
		{
			return false;
		}
		_0024pT = _1;
		int num = configDataBattleSceneInfo.Maps.get_Item(_1);
		ConfigDataBattleMapResInfo configDataBattleMapResInfo = ConfigDataLoader.Instance.GetConfigDataBattleMapResInfo(num);
		if (configDataBattleMapResInfo == null)
		{
			return false;
		}
		int battleMapId = configDataBattleMapResInfo.BattleMapId;
		m_compActorContainer._0024QqC(num);
		m_compMap._0024CaC(battleMapId);
		m_compActorContainer._0024rqC(num);
		_0024fQA(battleMapId);
		_0024VUC();
		_0024xUC();
		_0024YUC();
		m_compProcessQueue._0024cAb(_1, num);
		return true;
	}

	bool IBattleCompFightBase._0024rwC(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NvC
		return this._0024NvC(_1);
	}

	private void _0024fQA(int _1)
	{
		if (_0024OT != null)
		{
			_0024OT(_1);
		}
	}

	private void _0024ovC(IBattleMapChangeObserver _1)
	{
		_0024a += _1._0024HaC;
	}

	void IBattleCompFightBase._0024RwC(IBattleMapChangeObserver _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ovC
		this._0024ovC(_1);
	}

	private void _0024OvC(IBattleMapChangeObserver _1)
	{
		_0024a -= _1._0024HaC;
	}

	void IBattleCompFightBase._0024swC(IBattleMapChangeObserver _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $OvC
		this._0024OvC(_1);
	}

	protected virtual IEnumerator _0024pvC()
	{
		_0024qvC();
		_0024NQA();
		yield return null;
		yield return _0024PvC(_1: true);
	}

	protected virtual IEnumerator _0024PvC(bool _1 = false)
	{
		_0024huC();
		m_state = BattleFightState.BattleTurnStarting;
		m_isWaitForViewProcessEnd = true;
		m_battleTurnStartTime = m_currTime;
		if (!_1)
		{
			m_battleTurnCount++;
		}
		_0024TqA();
		if (_0024JT != null)
		{
			_0024JT(m_isWaitForViewProcessEnd);
		}
		yield return null;
	}

	protected virtual void _0024qvC()
	{
		m_compProcessQueue._0024Fab();
		_0024mQA((BattleTeamBase battleTeamBase) =>
		{
			battleTeamBase._0024zHA();
		});
		m_compProcessQueue._0024gab();
		m_compProcessQueue._0024AZc();
		_0024VUC();
		_0024XUC(null, null);
		_0024YUC();
		DebugUtility._0024Odb("Init4BattleStart, turn count:{0}", _0024gUC());
	}

	protected virtual void _0024aUC(BattleCamp _1)
	{
		_0024mQA((BattleTeamBase battleTeamBase) =>
		{
			if (battleTeamBase._0024QHA() == _1)
			{
				_0024tTC(battleTeamBase);
			}
		});
	}

	protected void _0024FQA()
	{
		_0024mQA((BattleTeamBase battleTeamBase) =>
		{
			battleTeamBase._0024uPC();
		});
	}

	protected virtual void _0024huC()
	{
		_0024oUC().CurStage = BattleActionStage.BattleTurnStart;
		_0024mQA((BattleTeamBase battleTeamBase) =>
		{
			battleTeamBase._0024aiA();
		});
		foreach (BattleActorBase item in m_compActorContainer._0024qqC())
		{
			item._0024LaC();
		}
		_0024qUC()?._0024oBA();
		_0024mQA((BattleTeamBase battleTeamBase) =>
		{
			battleTeamBase._0024AiA();
		});
		_0024VUC();
		m_currInTurnTeam = null;
		DebugUtility._0024Odb("OnBattleTurnStart, turn count:{0}, sessionId:{1}, randomSeed:{2}, lastResult:{3}", _0024gUC(), _0024UqA(), m_compBasicCtx._0024Lzc(), m_compBasicCtx._0024Jzc());
		if (BattleLogSetting._0024Ceb())
		{
			_0024ZUC(this._0024MYA());
		}
		_0024bQA();
	}

	protected virtual IEnumerator _0024RTC()
	{
		_0024oQA(m_battleTurnCount);
		yield return null;
	}

	protected virtual void _0024QvC(BattleTeamBase _1)
	{
		m_state = BattleFightState.TeamTurnStarting;
		m_isWaitForViewProcessEnd = true;
		m_currInTurnTeam = _1;
		if (EventOnTeamTurnStarting != null)
		{
			EventOnTeamTurnStarting(m_currInTurnTeam, BattleTeamType.TeamC, m_isWaitForViewProcessEnd);
		}
	}

	protected virtual void _0024rvC()
	{
		m_state = BattleFightState.BattleTurnEnding;
		m_isWaitForViewProcessEnd = true;
		m_compActorContainer._0024OqC(_1: true, (BattleActorChar battleActorChar) =>
		{
			battleActorChar._0024heC();
		});
		if (_0024kT != null)
		{
			_0024kT(m_isWaitForViewProcessEnd);
		}
	}

	protected virtual IEnumerator _0024RvC()
	{
		_0024oUC().CurStage = BattleActionStage.BattleTurnEnd;
		_0024mQA((BattleTeamBase battleTeamBase) =>
		{
			battleTeamBase._0024biA();
		});
		yield return null;
		BattleActorEnclosureBuf battleActorEnclosureBuf = _0024qUC();
		if (battleActorEnclosureBuf != null)
		{
			battleActorEnclosureBuf._0024OBA();
			yield return null;
		}
		DebugUtility._0024Odb("OnBattleTurnEndingEnd, turn count:{0}, sessionId:{1}, randomSeed:{2}, lastResult:{3}", _0024gUC(), _0024UqA(), m_compBasicCtx._0024Lzc(), m_compBasicCtx._0024Jzc());
		_0024OQA(m_battleTurnCount);
		yield return null;
		if (m_battleCompReferee._0024jVC())
		{
			m_state = BattleFightState.BattleEnding;
		}
		else
		{
			yield return _0024PvC();
		}
	}

	public bool _0024gQA()
	{
		if (m_state == BattleFightState.Inited)
		{
			return false;
		}
		if (m_battleCompReferee._0024jVC() && !_0024mT)
		{
			_0024mT = true;
			_0024TTC();
			return true;
		}
		return false;
	}

	public virtual void _0024TTC()
	{
		if (m_battleCompReferee._0024JVC() == BattleTeamType.TeamA)
		{
			_0024pQA();
		}
		else
		{
			_0024PQA();
		}
	}

	protected IEnumerator _0024GQA()
	{
		m_isWaitForViewProcessEnd = true;
		BattleRecord battleRecord = m_compRecord._0024VwC();
		battleRecord.m_winTeam = m_battleCompReferee._0024JVC();
		_0024hQA();
		battleRecord.m_star = m_starCount;
		battleRecord.m_battleTurnCount = m_battleTurnCount;
		if (_0024KT != null)
		{
			_0024KT(m_compRecord._0024VwC(), m_isWaitForViewProcessEnd);
		}
		yield return null;
		_0024EuC(m_battleCompReferee._0024JVC());
		yield return null;
	}

	protected virtual void _0024EuC(BattleTeamType? _1)
	{
		m_state = BattleFightState.BattleEnd;
		if (_0024lT != null)
		{
			_0024lT(m_compRecord._0024VwC());
		}
	}

	protected void _0024hQA()
	{
		if (m_compBasicCtx._0024hzc().IsNeedStarStat && m_battleCompReferee._0024JVC() == BattleTeamType.TeamA)
		{
			m_starCount++;
			m_starGainedMask |= 1;
			if (m_battleTurnCount < m_compBasicCtx._0024hzc().StarTurnMax)
			{
				m_starCount++;
				m_starGainedMask |= 2;
			}
			if (m_owner._0024XyC()._0024pBd(BattleTeamType.TeamA, false, false) <= m_compBasicCtx._0024hzc().StarDeadMax)
			{
				m_starCount++;
				m_starGainedMask |= 4;
			}
		}
	}

	protected virtual void _0024tTC(BattleTeamBase _1)
	{
		_1._0024TPC();
	}

	protected virtual void _0024svC(BattleTeamBase _1)
	{
		_1._0024uPC();
	}

	protected bool _0024HQA()
	{
		if (m_fightCmdQueue.Count == 0)
		{
			return false;
		}
		FightCmd fightCmd = m_fightCmdQueue.Peek();
		switch (fightCmd.m_cmdType)
		{
		case FightCmdType.GiveUp:
			return _0024JQA(fightCmd);
		case FightCmdType.SummonHuanShou:
			return _0024KQA(fightCmd);
		case FightCmdType.EndTurn:
			return _0024AUC(fightCmd);
		case FightCmdType.PlayCard:
			return _0024bUC(fightCmd);
		case FightCmdType.CastMonsterRefinerSpell:
			return _0024BUC(fightCmd);
		case FightCmdType.GMCmd:
			return _0024rQA(fightCmd);
		default:
		{
			BattleActorChar battleActorChar = _0024IQA(fightCmd);
			DebugUtility._0024Odb($"TickFightCmd ExecFightCmd cmd={fightCmd}, m_fightStep:{m_fightStep}");
			bool flag = battleActorChar._0024nEC(fightCmd);
			if (!flag)
			{
				string message = $"TickFightCmd Error cmd:{fightCmd}";
				DebugUtility._0024Pdb("TickFightCmd Error cmd:{0}", fightCmd);
				if (!BattleAutoCastSkillManager.IsInAutoPlaying())
				{
					throw new Exception(message);
				}
			}
			_0024jQA(fightCmd);
			if (battleActorChar._0024KbC() is BattleTeamPlayer)
			{
				_0024euC();
				m_playerTeamInputDelayTime = _0024HuC();
			}
			else
			{
				m_playerTeamInputDelayTime += _0024HuC();
			}
			return flag;
		}
		}
	}

	protected virtual uint _0024HuC()
	{
		return (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_MockActorActionTimeOut) * 1000);
	}

	protected void _0024iQA(FightCmd _1)
	{
		BattleActorChar obj = m_compActorContainer._0024LqC(_1.m_actorId) as BattleActorChar;
		if (obj == null)
		{
			string text = $"Cmd Exec Actor is null actorId:{_1.m_actorId} battleSceneId:{m_compBasicCtx._0024hzc().ID} cmd:{_1}";
			DebugUtility._0024Pdb(text);
			throw new Exception(text);
		}
		BattleTeamBase battleTeamBase = obj._0024KbC();
		if (battleTeamBase._0024JHA() != m_currInTurnTeam._0024JHA())
		{
			string text2 = $"Cmd Exec inputSrcTeam:{battleTeamBase} != curInTurnTeam:{m_currInTurnTeam._0024JHA()} cmd:{_1}";
			DebugUtility._0024Pdb(text2);
			throw new Exception(text2);
		}
	}

	protected BattleActorChar _0024IQA(FightCmd _1)
	{
		_0024iQA(_1);
		m_fightCmdQueue.Dequeue();
		BattleActorChar battleActorChar = (m_curActionActor = m_compActorContainer._0024LqC(_1.m_actorId) as BattleActorChar);
		if (battleActorChar != null)
		{
			battleActorChar._0024ndC();
			if (battleActorChar._0024MdC())
			{
				BattleActorBase battleActorBase = battleActorChar._0024KbC()._0024nHA();
				if (battleActorBase != null && battleActorBase != battleActorChar && battleActorBase._0024DCC())
				{
					DebugUtility._0024pdb("PreExecFightCmd wrong actor, actor:{0} IsInForceWeakAction, actor:{1} IsCanAction", battleActorChar._0024EbC(), battleActorBase._0024EbC());
				}
			}
		}
		return battleActorChar;
	}

	protected void _0024jQA(FightCmd _1)
	{
		m_compRecord._0024wwC(_1);
		m_fightStep++;
		_0024tqA(_1: false);
	}

	private bool _0024JQA(FightCmd _1)
	{
		m_fightCmdQueue.Dequeue();
		_0024kQA(_1);
		m_compRecord._0024wwC(_1);
		return true;
	}

	public void _0024kQA(FightCmd _1)
	{
		ControllerId param = (ControllerId)_1.m_param1;
		m_battleCompReferee._0024lVC(param, (GiveUpType)_1.m_param2, _1: false);
	}

	private bool _0024KQA(FightCmd _1)
	{
		int param = _1.m_param1;
		if (param != m_currInTurnTeam._0024JHA())
		{
			string text = $"ProcessCmdSummonHuanShou inputSrcTeamId:{param} != curInTurnTeam:{m_currInTurnTeam._0024JHA()} cmd:{_1}";
			DebugUtility._0024Pdb(text);
			throw new Exception(text);
		}
		m_fightCmdQueue.Dequeue();
		bool result = _0024lQA(_1, out var _2);
		_0024jQA(_1);
		if (_2 != null)
		{
			m_compProcessQueue._0024xZA(_2, 0, 0);
		}
		return result;
	}

	private bool _0024lQA(FightCmd _1, out BattleActorBase _1)
	{
		_1 = null;
		IBattleActorEnv battleActorEnv = m_owner as IBattleActorEnv;
		if (BattleLogSetting._0024Ceb())
		{
			battleActorEnv._0024jZC(battleActorEnv._0024NqC()._0024jYA(_1: true));
			battleActorEnv._0024jZC(battleActorEnv._0024GZC(), _1: true);
			battleActorEnv._0024jZC(_1._0024lYA());
		}
		BattleTeamBase battleTeamBase = m_compActorContainer._0024JqC(_1.m_param1);
		int param = _1.m_param2;
		Grid2D grid2D = new Grid2D(_1.m_param3);
		if (!_0024IUC(battleTeamBase._0024rHA(), param, grid2D, out var _2))
		{
			DebugUtility._0024Pdb("ExecSummonHuanShouCmd error:{0}", _2);
			return false;
		}
		battleActorEnv._0024bab();
		battleActorEnv._0024nab(null, ProcessType.ProcessType_SummonOnceStart);
		bool flag = _0024DvC(param, battleTeamBase, grid2D, out _1, out _2);
		if (flag)
		{
			battleActorEnv._0024Kab(null, _1);
			_1._0024nDC(_1 as BattleActorChar);
		}
		else
		{
			DebugUtility._0024Pdb("SummonHuanShou error:{0}", _2);
		}
		battleActorEnv._0024nab(null, ProcessType.ProcessType_SummonOnceEnd);
		battleActorEnv._0024bab();
		battleActorEnv._0024JAd();
		battleActorEnv._0024iZC();
		if (BattleLogSetting._0024Ceb())
		{
			battleActorEnv._0024jZC(battleActorEnv._0024NqC()._0024jYA(_1: false));
		}
		return flag;
	}

	protected virtual bool _0024AUC(FightCmd _1)
	{
		DebugUtility._0024Pdb("not support PlayCard cmd");
		return false;
	}

	protected virtual bool _0024bUC(FightCmd _1)
	{
		DebugUtility._0024Pdb("not support PlayCard cmd");
		return false;
	}

	protected virtual bool _0024BUC(FightCmd _1)
	{
		DebugUtility._0024Pdb("not support CastMonsterRefinerSpell cmd");
		return false;
	}

	protected virtual void _0024euC()
	{
		m_playerTeamInputDuration = 0u;
	}

	public void _0024sMC(BattleActorBase _1, List<ActionProcess> _1)
	{
		m_compProcessQueue._0024aZc(_1);
	}

	private void _0024SvC(IEnumerator _1)
	{
		m_corutineHelper.StartCorutine(_1);
	}

	void IBattleCompFightBase._0024OwC(IEnumerator _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $SvC
		this._0024SvC(_1);
	}

	protected bool _0024LQA(ControllerId _1, BattleActorBase _1)
	{
		if (m_currInTurnTeam == null || m_currInTurnTeam._0024rHA() != _1)
		{
			return false;
		}
		if (_1 != null && _1._0024KbC() != m_currInTurnTeam)
		{
			return false;
		}
		return true;
	}

	protected void _0024mQA(Action<BattleTeamBase> _1)
	{
		List<BattleTeamBase> list = m_compActorContainer._0024hqC();
		ListUsePool<BattleTeamBase> listUsePool = _0024NT._0024jf(list.Count);
		if (listUsePool == null)
		{
			return;
		}
		listUsePool.AddRange(list);
		foreach (BattleTeamBase item in listUsePool)
		{
			_1(item);
		}
		listUsePool._0024Hf();
	}

	public virtual void _0024cUC(BattleEvent _1)
	{
	}

	public void _0024tvC(BattleEvent _1)
	{
		if (m_compEventPipe != null)
		{
			_0024EyA(_1);
		}
	}

	private void _0024NQA()
	{
		BattleEventOnBattleStart battleEventOnBattleStart = new BattleEventOnBattleStart();
		_0024EyA(battleEventOnBattleStart);
	}

	protected void _0024oQA(int _1)
	{
		BattleEventOnBattleTurnStart battleEventOnBattleTurnStart = new BattleEventOnBattleTurnStart(_1);
		_0024EyA(battleEventOnBattleTurnStart);
	}

	protected void _0024OQA(int _1)
	{
		BattleEventOnBattleTurnEnd battleEventOnBattleTurnEnd = new BattleEventOnBattleTurnEnd(_1);
		_0024EyA(battleEventOnBattleTurnEnd);
	}

	protected void _0024pQA()
	{
		BattleEventOnWin battleEventOnWin = new BattleEventOnWin();
		_0024EyA(battleEventOnWin);
	}

	protected void _0024PQA()
	{
		BattleEventOnLose battleEventOnLose = new BattleEventOnLose();
		_0024EyA(battleEventOnLose);
	}

	private void _0024qQA(BattleActorChar _1)
	{
		BattleEventOnActorActionExec battleEventOnActorActionExec = new BattleEventOnActorActionExec(_1);
		_0024EyA(battleEventOnActorActionExec);
	}

	private void _0024QQA(BattleActorChar _1)
	{
		BattleEventOnActorActionEnd battleEventOnActorActionEnd = new BattleEventOnActorActionEnd(_1);
		_0024EyA(battleEventOnActorActionEnd);
	}

	public bool _0024TvC(ControllerId _1, string _1, out int _1)
	{
		BattleTeamBase battleTeamBase = m_compActorContainer._0024IqC(_1);
		if (m_currInTurnTeam == null || m_currInTurnTeam != battleTeamBase)
		{
			_1 = 1009;
			return false;
		}
		if (m_state != BattleFightState.InCampAction)
		{
			_1 = 1106;
			return false;
		}
		if (!_0024zQA(_1))
		{
			_1 = 4000;
			return false;
		}
		if (_0024YuC())
		{
			_1 = 1056;
			return false;
		}
		if (m_owner._0024wyC()._0024ebd())
		{
			_1 = 1009;
			return false;
		}
		FightCmd fightCmd = FightCmdGenerator._0024jHb(_1, battleTeamBase._0024kHA(), _0024gUC());
		_0024GvC(fightCmd);
		_1 = 0;
		return true;
	}

	private bool _0024rQA(FightCmd _1)
	{
		DebugUtility._0024Odb("ProcessGmCmd, cmd:{0}, m_fightStep:{1}", _1, m_fightStep);
		m_fightCmdQueue.Dequeue();
		IBattleActorEnv battleActorEnv = m_owner as IBattleActorEnv;
		if (BattleLogSetting._0024Ceb())
		{
			battleActorEnv._0024jZC(battleActorEnv._0024NqC()._0024jYA(_1: true));
			battleActorEnv._0024jZC(battleActorEnv._0024GZC(), _1: true);
			battleActorEnv._0024jZC(_1._0024lYA());
		}
		_0024RQA(_1.m_strParam);
		if (BattleLogSetting._0024Ceb())
		{
			battleActorEnv._0024jZC(battleActorEnv._0024NqC()._0024jYA(_1: false));
		}
		_0024jQA(_1);
		m_owner._0024oyC()._0024AZc();
		return true;
	}

	private void _0024RQA(string _1)
	{
		if (!_0024zQA(_1))
		{
			DebugUtility._0024Pdb("DoProcessGmCmd parse error, cmd:{0}", _1);
			return;
		}
		int _2 = 0;
		switch (m_command)
		{
		case "summon":
			_0024sQA(out _2);
			break;
		case "summonfacilitie":
			_0024SQA(out _2);
			break;
		case "summongroundbuf":
			_0024tQA(out _2);
			break;
		case "summongroundbufall":
			_0024TQA(out _2);
			break;
		case "kill":
			_0024uQA(out _2);
			break;
		case "attachbuf":
			_0024UQA(out _2);
			break;
		case "attachbufbycamp":
			_0024vQA(out _2);
			break;
		case "setactorhp":
			_0024VQA(out _2);
			break;
		case "setactorhppercent":
			_0024wQA(out _2);
			break;
		case "setactorshieldhp":
			_0024WQA(out _2);
			break;
		case "putcardintohand":
			_0024CUC(out _2);
			break;
		case "setmaxmana":
			_0024dUC(out _2);
			break;
		case "setcurmana":
			_0024DUC(out _2);
			break;
		case "changemaralepoint":
			_0024XQA(out _2);
			break;
		case "ctriditionalstyleselectbuf":
			_0024yQA(out _2);
			break;
		case "setextraactiontimesofeachturnforeachactor":
			_0024YQA(out _2);
			break;
		default:
			DebugUtility._0024Pdb("DoProcessGmCmd not support cmd error, cmd:{0}", m_command);
			break;
		}
		if (_2 != 0)
		{
			DebugUtility._0024Pdb("DoProcessGmCmd exec error, cmd:{0}, errCode={1}", _1, _2);
		}
	}

	private void _0024sQA(out int _1)
	{
		int num = _0024ZQA(0);
		int num2 = _0024ZQA(1);
		int num3 = _0024ZQA(2);
		int num4 = _0024ZQA(3, 1);
		int num5 = _0024ZQA(4, 0);
		if (_0024avC(num, (num5 > 0) ? num5 : m_compBasicCtx._0024hzc().DefaultNpcLevel, 0, num4, 0, num2, num3, null, out var _2, out _1))
		{
			_0024VUC();
			_0024xUC();
			m_compProcessQueue._0024Kab(null, _2);
			m_compProcessQueue._0024bab();
			m_compProcessQueue._0024AZc();
		}
	}

	private void _0024SQA(out int _1)
	{
		int num = _0024ZQA(0);
		int num2 = _0024ZQA(1);
		int num3 = _0024ZQA(2);
		int num4 = _0024ZQA(3, 1);
		int num5 = _0024ZQA(4, 0);
		if (_0024BvC(num, 0, 10000, 7, num4, num2, num3, num5, out var _2, out _1, null))
		{
			_0024VUC();
			_0024xUC();
			m_compProcessQueue._0024Kab(null, _2);
			m_compProcessQueue._0024bab();
			m_compProcessQueue._0024AZc();
		}
	}

	private void _0024tQA(out int _1)
	{
		int num = _0024ZQA(0);
		int num2 = _0024ZQA(1);
		int num3 = _0024ZQA(2);
		int num4 = _0024ZQA(3, 1);
		int num5 = _0024ZQA(4, 0);
		if (_0024cvC(num, 7, num4, num2, num3, num5, out var _2, out _1, null))
		{
			_0024VUC();
			_0024xUC();
			m_compProcessQueue._0024Kab(null, _2);
			m_compProcessQueue._0024bab();
			m_compProcessQueue._0024AZc();
		}
	}

	private void _0024TQA(out int _1)
	{
		_1 = 4000;
		m_paramList.RemoveAll(string.IsNullOrWhiteSpace);
		if (m_paramList.Count < 1 || m_paramList.Count > 3)
		{
			return;
		}
		foreach (string param in m_paramList)
		{
			if (!int.TryParse(param, out var _))
			{
				return;
			}
		}
		int num = _0024ZQA(0);
		int num2 = _0024ZQA(1, 1);
		int num3 = _0024ZQA(2, 0);
		ConfigDataGroundBufInfo configDataGroundBufInfo = ConfigDataLoader.Instance.GetConfigDataGroundBufInfo(num);
		if (configDataGroundBufInfo == null || ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataGroundBufInfo.CharacterID) == null)
		{
			return;
		}
		int num4 = 0;
		int num5 = 0;
		foreach (BattleGrid item in m_compMap._0024hZc())
		{
			Grid2D grid2D = item._0024dH();
			if (!_0024cvC(num, 7, num2, grid2D.m_x, grid2D.m_y, num3, out var _2, out _1, null))
			{
				num5++;
				continue;
			}
			m_compProcessQueue._0024Kab(null, _2);
			m_compProcessQueue._0024bab();
			num4++;
		}
		if (num4 > 0)
		{
			_0024VUC();
			_0024xUC();
			m_compProcessQueue._0024AZc();
		}
		DebugUtility._0024Odb("GMSummonGroundBufAll groundBufId:{0}, summoned:{1}, skipped:{2}", num, num4, num5);
		_1 = 0;
	}

	private void _0024uQA(out int _1)
	{
		int num = _0024ZQA(0);
		int num2 = _0024ZQA(1);
		BattleGrid battleGrid = m_compMap._0024EZc(num, num2);
		if (battleGrid == null)
		{
			_1 = 1031;
			return;
		}
		BattleActorChar battleActorChar = battleGrid._0024jH();
		if (battleActorChar == null)
		{
			_1 = 1031;
			return;
		}
		battleActorChar._0024tEC();
		_0024VUC();
		_0024xUC();
		_1 = 0;
	}

	private void _0024UQA(out int _1)
	{
		int num = _0024ZQA(0);
		int num2 = _0024ZQA(1);
		int num3 = _0024ZQA(2);
		int num4 = _0024ZQA(3, -1);
		int num5 = _0024ZQA(4, 1);
		BattleGrid battleGrid = m_compMap._0024EZc(num, num2);
		if (battleGrid == null)
		{
			_1 = 1031;
			return;
		}
		BattleActorChar battleActorChar = battleGrid._0024jH();
		if (battleActorChar == null)
		{
			battleActorChar = battleGrid._0024NH();
			if (battleActorChar == null)
			{
				_1 = 1031;
				return;
			}
		}
		battleActorChar._0024jcC(num3, num5, num4, BufSrcType.GM, battleActorChar, null, null, null);
		_1 = 0;
		m_compProcessQueue._0024bab();
	}

	private void _0024vQA(out int _1)
	{
		BattleCamp battleCamp = (BattleCamp)_0024ZQA(0);
		int num = _0024ZQA(1);
		int num2 = _0024ZQA(2, -1);
		int num3 = _0024ZQA(3, 1);
		if (!Enum.IsDefined(typeof(BattleCamp), battleCamp) || battleCamp == BattleCamp.Invalid)
		{
			_1 = 1031;
			return;
		}
		foreach (BattleTeamBase item in m_compActorContainer._0024hqC())
		{
			if (battleCamp != BattleCamp.All && item._0024QHA() != battleCamp)
			{
				continue;
			}
			foreach (BattleActorBase item2 in new List<BattleActorBase>(item._0024MHA()))
			{
				if (item2 is BattleActorChar battleActorChar)
				{
					battleActorChar._0024jcC(num, num3, num2, BufSrcType.GM, battleActorChar, null, null, null);
				}
			}
		}
		_1 = 0;
		m_compProcessQueue._0024bab();
	}

	private void _0024VQA(out int _1)
	{
		int num = _0024ZQA(0);
		int num2 = _0024ZQA(1);
		int num3 = _0024ZQA(2);
		BattleGrid battleGrid = m_compMap._0024EZc(num, num2);
		if (battleGrid == null)
		{
			_1 = 1031;
			return;
		}
		BattleActorChar battleActorChar = battleGrid._0024jH();
		if (battleActorChar == null)
		{
			_1 = 1031;
			return;
		}
		int currHp = battleActorChar.GetCurrHp();
		if (num3 <= 0)
		{
			num3 = 1;
		}
		else if (num3 > battleActorChar._0024dBC())
		{
			num3 = battleActorChar._0024dBC();
		}
		_0024xQA(num3, currHp, battleActorChar);
		_1 = 0;
	}

	private void _0024wQA(out int _1)
	{
		int num = _0024ZQA(0);
		int num2 = _0024ZQA(1);
		int num3 = _0024ZQA(2);
		BattleGrid battleGrid = m_compMap._0024EZc(num, num2);
		if (battleGrid == null)
		{
			_1 = 1031;
			return;
		}
		BattleActorChar battleActorChar = battleGrid._0024jH();
		if (battleActorChar == null)
		{
			_1 = 1031;
			return;
		}
		int currHp = battleActorChar.GetCurrHp();
		if (num3 <= 0)
		{
			num3 = 1;
		}
		else if (num3 > 100)
		{
			num3 = 100;
		}
		int num4 = (int)(long)Fix64.Floor(new Fix64(battleActorChar._0024dBC()) * new Fix64(num3) / Formula.Fix64_100);
		_0024xQA(num4, currHp, battleActorChar);
		_1 = 0;
	}

	private void _0024WQA(out int _1)
	{
		int num = _0024ZQA(0);
		int num2 = _0024ZQA(1);
		int num3 = _0024ZQA(2);
		BattleGrid battleGrid = m_compMap._0024EZc(num, num2);
		if (battleGrid == null)
		{
			_1 = 1031;
			return;
		}
		BattleActorChar battleActorChar = battleGrid._0024jH();
		if (battleActorChar == null)
		{
			_1 = 1031;
			return;
		}
		int num4 = battleActorChar._0024EBC();
		if (num3 <= 0)
		{
			num3 = 1;
		}
		else if (num3 > battleActorChar._0024dfC())
		{
			num3 = battleActorChar._0024dfC();
		}
		battleActorChar._0024CfC(num3);
		if (num3 > num4)
		{
			HealInfo healInfo = new HealInfo();
			healInfo.m_destActor = battleActorChar;
			healInfo.m_srcActor = battleActorChar;
			healInfo.m_shieldHeal = num3 - num4;
			healInfo.m_showShieldHeal = num3 - num4;
			healInfo.m_isHealSelf = true;
			m_compProcessQueue._0024VZA(battleActorChar, healInfo, 0, 0);
		}
		else
		{
			int num5 = num4 - num3;
			DamageInfo damageInfo = new DamageInfo(null, battleActorChar, DamageInfo.DamageType.Absolute, ActorSign.ActorSign_None, 0, num5, 0, num5, _1: false, _1: false, _1: false, null, 0, DamageSourceInfo.None);
			m_compProcessQueue._0024sZA(battleActorChar, damageInfo, 0, 0);
		}
		_1 = 0;
	}

	private void _0024xQA(int _1, int _1, BattleActorChar _1)
	{
		((IBattleActorUnsfae)_1)._0024NNC(_1);
		if (_1 > _1)
		{
			HealInfo healInfo = new HealInfo();
			healInfo.m_destActor = _1;
			healInfo.m_srcActor = _1;
			healInfo.m_heal = _1 - _1;
			healInfo.m_showHeal = _1 - _1;
			healInfo.m_isHealSelf = true;
			m_compProcessQueue._0024VZA(_1, healInfo, 0, 0);
		}
		else
		{
			int num = _1 - _1;
			DamageInfo damageInfo = new DamageInfo(null, _1, DamageInfo.DamageType.Absolute, ActorSign.ActorSign_None, 0, num, num, 0, false, false, false, null, 0, DamageSourceInfo.None, true);
			m_compProcessQueue._0024sZA(_1, damageInfo, 0, 0);
		}
	}

	protected virtual void _0024CUC(out int _1)
	{
		_1 = 1031;
		DebugUtility._0024Pdb("GMPutCardIntoHand not support, cmd:{0}", m_command);
	}

	protected virtual void _0024dUC(out int _1)
	{
		_1 = 1031;
		DebugUtility._0024Pdb("GMSetMaxMana not support, cmd:{0}", m_command);
	}

	protected virtual void _0024DUC(out int _1)
	{
		_1 = 1031;
		DebugUtility._0024Pdb("GMSetCurMana not support, cmd:{0}", m_command);
	}

	protected void _0024XQA(out int _1)
	{
		int num = _0024ZQA(0);
		m_owner._0024CYC()._0024ZZC(num);
		_1 = 0;
	}

	protected void _0024yQA(out int _1)
	{
		int num = _0024ZQA(0);
		m_owner._0024DYC()?._0024Mcd(num);
		_1 = 0;
	}

	protected void _0024YQA(out int _1)
	{
		int num = _0024ZQA(0);
		m_owner._0024OyC()._0024sZc(num);
		_1 = 0;
	}

	private bool _0024zQA(string _1)
	{
		m_paramList.Clear();
		if (string.IsNullOrEmpty(_1))
		{
			return false;
		}
		string[] array = _1.Split(' ');
		if (array.Length < 1)
		{
			return false;
		}
		m_command = array[0].Trim().ToLower();
		for (int i = 1; i < array.Length; i++)
		{
			m_paramList.Add(array[i].Trim().ToLower());
		}
		return true;
	}

	protected int _0024ZQA(int _1, int _1 = int.MinValue)
	{
		if (m_paramList.Count <= _1)
		{
			return _1;
		}
		if (int.TryParse(m_paramList.get_Item(_1).Trim(), out var result))
		{
			return result;
		}
		return _1;
	}

	protected string _0024arA(int _1)
	{
		if (m_paramList.Count > _1)
		{
			return m_paramList.get_Item(_1).Trim();
		}
		return string.Empty;
	}
}
