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
	private readonly List<ActorBufCreateAreaBySelfLocation> _0024mT = new List<ActorBufCreateAreaBySelfLocation>();

	private bool _0024MT;

	[CompilerGenerated]
	private Action<bool> _0024nT;

	[CompilerGenerated]
	private Action<bool> _0024NT;

	public Action<BattleCamp, bool> EventOnBattleCampActionStarting;

	public Action<BattleTeamBase, bool> EventOnBattleTeamActiving;

	[CompilerGenerated]
	private Action<bool> _0024oT;

	public Action<BattleTeamBase, BattleTeamType, bool> EventOnTeamTurnStarting;

	public Action<BattleTeamBase, bool> EventOnTeamTurnEnding;

	[CompilerGenerated]
	private Action<BattleRecord, bool> _0024OT;

	[CompilerGenerated]
	private Action<BattleRecord> _0024pT;

	[CompilerGenerated]
	private Action _0024PT;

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

	private bool _0024qT;

	private StringBuilder _0024QT = new StringBuilder();

	private ObjectPool<SkillCastPreview> _0024rT = new ObjectPool<SkillCastPreview>(400);

	protected int m_fightStep;

	protected uint m_playerTeamInputTimeout;

	protected uint m_playerTeamInputDuration;

	protected uint m_playerTeamInputDelayTime;

	protected int m_activeTeamIndex;

	protected int m_battleMode;

	protected Dictionary<ControllerId, int> m_summonHuanShouCoolDown = new Dictionary<ControllerId, int>();

	private readonly ListPool<BattleTeamBase> _0024RT = new ListPool<BattleTeamBase>();

	private Func<BattleActorChar, bool> _0024sT = (BattleActorChar battleActorChar) => battleActorChar != null && battleActorChar._0024ZfC() == BattleActorSourceType.Formation;

	[CompilerGenerated]
	private Action<int> _0024ST;

	private int _0024tT;

	protected string m_command;

	protected readonly List<string> m_paramList = new List<string>();

	public event Action<bool> EventOnBattleStarting
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = _0024nT;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024nT, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = _0024nT;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024nT, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<bool> EventOnBattleTurnStarting
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = _0024NT;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024NT, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = _0024NT;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024NT, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<bool> EventOnBattleTurnEnding
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = _0024oT;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024oT, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = _0024oT;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024oT, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleRecord, bool> EventOnBattleEnding
	{
		[CompilerGenerated]
		add
		{
			Action<BattleRecord, bool> action = _0024OT;
			Action<BattleRecord, bool> action2;
			do
			{
				action2 = action;
				Action<BattleRecord, bool> value2 = (Action<BattleRecord, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024OT, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleRecord, bool> action = _0024OT;
			Action<BattleRecord, bool> action2;
			do
			{
				action2 = action;
				Action<BattleRecord, bool> value2 = (Action<BattleRecord, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024OT, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleRecord> EventOnBattleEnd
	{
		[CompilerGenerated]
		add
		{
			Action<BattleRecord> action = _0024pT;
			Action<BattleRecord> action2;
			do
			{
				action2 = action;
				Action<BattleRecord> value2 = (Action<BattleRecord>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024pT, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleRecord> action = _0024pT;
			Action<BattleRecord> action2;
			do
			{
				action2 = action;
				Action<BattleRecord> value2 = (Action<BattleRecord>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024pT, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnBattleCancel
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024PT;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024PT, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024PT;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024PT, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	private event Action<int> _0024a
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024ST;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024ST, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024ST;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024ST, value2, action2);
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
			m_battleMode = battleBase._0024Sed();
		}
	}

	public override bool _0024BDC()
	{
		if (!base._0024BDC())
		{
			return false;
		}
		m_compProcessQueue = m_owner._0024qCd();
		m_compMap = m_owner._0024QCd();
		m_compActorContainer = m_owner._0024rCd();
		m_compCutscene = m_owner._0024sCd();
		m_compRecord = m_owner._0024vCd();
		m_compEventTrigger = m_owner._0024SCd();
		m_compEventPipe = m_owner._0024tCd();
		m_battleCompReferee = m_owner._0024UCd();
		m_compFormationSetup = m_owner._0024RCd();
		m_compRule = m_owner._0024uCd();
		m_compSceneActionHandler = m_owner._0024VCd();
		return true;
	}

	public override bool _0024iUC()
	{
		if (!base._0024iUC())
		{
			return false;
		}
		m_compEventPipe._0024oyC(() =>
		{
			foreach (BattleActorChar item in m_compActorContainer._0024qUC())
			{
				item._0024yHC();
			}
		});
		return true;
	}

	public virtual bool _0024SyC(ControllerId _1, GiveUpType _1, out int _1)
	{
		throw new NotImplementedException();
	}

	public void _0024gzC()
	{
		if (m_state == BattleFightState.Inited)
		{
			m_compRecord._0024XAd().m_battleState = 5;
			m_state = BattleFightState.Starting;
			m_isWaitForViewProcessEnd = true;
			m_compMap._0024zDC();
			_0024OQA((BattleTeamBase battleTeamBase) =>
			{
				battleTeamBase._0024QuC(this);
			});
			if (_0024nT != null)
			{
				_0024nT(m_isWaitForViewProcessEnd);
			}
		}
	}

	public bool _0024GzC()
	{
		return m_state == BattleFightState.BattleEnd;
	}

	public bool _0024hzC()
	{
		if (m_state >= BattleFightState.Starting)
		{
			return m_state < BattleFightState.BattleEnding;
		}
		return false;
	}

	public bool _0024HzC()
	{
		return m_isWaitInput;
	}

	public void _0024VqA(bool _1)
	{
		m_isWaitInput = _1;
	}

	public int _0024izC()
	{
		return m_battleTurnCount;
	}

	public int _0024IzC()
	{
		return m_fightStep;
	}

	public int _0024jzC()
	{
		return m_starCount;
	}

	public int _0024JzC()
	{
		return m_starGainedMask;
	}

	public virtual int _0024KYC(BattleActorChar _1)
	{
		return 10000;
	}

	public virtual int _0024lYC(BattleActorChar _1)
	{
		return 10000;
	}

	public virtual int _0024LYC(BattleActorChar _1, out List<int> _1)
	{
		_1 = new List<int>();
		return _0024lYC(_1);
	}

	public virtual int _0024mYC(BattleActorChar _1, ActorSkillBase _1, BattleGrid _1, BattleGrid _1, out List<int> _1)
	{
		return _0024LYC(_1, out _1);
	}

	public virtual bool _0024pYC(BattleActorChar _1)
	{
		return false;
	}

	public virtual int _0024MYC()
	{
		return 0;
	}

	public virtual List<LingMaiDamageRateInfo> _0024nYC()
	{
		return EnumerableEmptyRefs.EmptyLingMaiDamageRateInfoList;
	}

	public virtual List<int> _0024NYC()
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public virtual int _0024QYC(int _1)
	{
		bool _2;
		return _0024rYC(_1, out _2);
	}

	public virtual int _0024rYC(int _1, out bool _1)
	{
		_1 = false;
		return 0;
	}

	public bool _0024kzC(ControllerId _1, int _1, out int _1)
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
		if (!m_compFormationSetup._0024cyC(_1, _1))
		{
			_1 = 13652;
			return false;
		}
		if (_0024LzC(_1) > 0)
		{
			_1 = 13654;
			return false;
		}
		if (m_compActorContainer._0024YUC(_1))
		{
			_1 = 13653;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024KzC(ControllerId _1, int _1, Grid2D _1, out int _1)
	{
		if (!_0024kzC(_1, _1, out _1))
		{
			return false;
		}
		bool flag = false;
		foreach (BattleGrid item in _0024lzC(_1, _1))
		{
			if (Grid2D._0024bfb(item._0024DH(), _1))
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

	public IEnumerable<BattleGrid> _0024lzC(ControllerId _1, int _1)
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
			DebugUtility._0024Qdb("GetHuanShouValidSummonGrids, huanShouId:{0} summon range:{1} error", _1, configDataSBSectHuanShouBaseInfo.SummonRange);
			yield break;
		}
		BattleTeamBase battleTeamBase = m_compActorContainer._0024lUC(_1);
		if (battleTeamBase == null)
		{
			yield break;
		}
		BattleBase battleBase = m_owner as BattleBase;
		foreach (BattleActorChar item in m_compActorContainer._0024pUC(battleTeamBase._0024hHA()))
		{
			ListUsePool<BattleGrid> listUsePool = SkillFormHelper._0024by(battleBase, item._0024tFC(), skillFormType);
			foreach (BattleGrid item2 in listUsePool)
			{
				if (item2 != null && item2._0024JH() == null && item2._0024gH(configDataCharacterInfo.MoveType))
				{
					yield return item2;
				}
			}
			listUsePool._0024if();
		}
	}

	public int _0024LzC(ControllerId _1)
	{
		if (m_summonHuanShouCoolDown.TryGetValue(_1, out var value))
		{
			return value;
		}
		return 0;
	}

	public virtual bool _0024TYC(ControllerId _1, int _1, out int _1, out List<Grid2D> _1)
	{
		_1 = 13851;
		_1 = EnumerableEmptyRefs.EmptyGrid2DList;
		return false;
	}

	public virtual bool _0024uYC(ControllerId _1, int _1, Grid2D _1, out int _1, out List<Grid2D> _1)
	{
		_1 = 13851;
		_1 = EnumerableEmptyRefs.EmptyGrid2DList;
		return false;
	}

	public virtual IEnumerable<Grid2D> _0024UYC(ControllerId _1, int _1, Grid2D _1)
	{
		return EnumerableEmptyRefs.EmptyGrid2DList;
	}

	public virtual bool _0024vYC(ControllerId _1, out int _1, out List<Grid2D> _1)
	{
		_1 = 13851;
		_1 = EnumerableEmptyRefs.EmptyGrid2DList;
		return false;
	}

	public virtual bool _0024VYC(ControllerId _1, Grid2D _1, out int _1, out List<Grid2D> _1)
	{
		_1 = 13851;
		_1 = EnumerableEmptyRefs.EmptyGrid2DList;
		return false;
	}

	public virtual IEnumerable<Grid2D> _0024wYC(ControllerId _1, Grid2D _1)
	{
		return EnumerableEmptyRefs.EmptyGrid2DList;
	}

	public virtual bool _0024WYC(ControllerId _1, Grid2D _1, Grid2D _1, out int _1)
	{
		_1 = 13851;
		return false;
	}

	public virtual int _0024xYC(ControllerId _1, int _1)
	{
		return 0;
	}

	public virtual int _0024XYC(ControllerId _1)
	{
		return 0;
	}

	public virtual FightCmd _0024yYC(ControllerId _1, BattleActorChar _1)
	{
		return _1?._0024zHC();
	}

	public virtual bool _0024BzC(ControllerId _1, Grid2D _1, Grid2D _1, out int _1)
	{
		_1 = 13851;
		return false;
	}

	public virtual DateTime _0024IYC()
	{
		return DateTime.MinValue;
	}

	public int _0024mzC()
	{
		return _0024tT;
	}

	private void _0024wqA()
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

	private void _0024WqA(ControllerId _1, int _1)
	{
		ConfigDataSBSectHuanShouBaseInfo configDataSBSectHuanShouBaseInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(_1);
		m_summonHuanShouCoolDown.set_Item(_1, configDataSBSectHuanShouBaseInfo.SummonCoolDown);
	}

	public BattleTeamBase _0024MzC()
	{
		return m_currInTurnTeam;
	}

	private ulong _0024xqA()
	{
		if (!(m_owner is BattleBase battleBase))
		{
			return 0uL;
		}
		return battleBase._0024Hed();
	}

	public BattleActorBase _0024nzC()
	{
		return m_curActionActor;
	}

	public void _0024NzC(BattleActorChar _1)
	{
		m_curActionActor = _1;
	}

	public virtual void _0024kYC(BattleActorChar _1, ActorSkillBase _1, DamageInfo _1, bool _1, bool _1)
	{
	}

	private BattleActorChar _0024ozC()
	{
		return m_curCooperateAttacker;
	}

	BattleActorChar IBattleCompFightBase._0024rAd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ozC
		return this._0024ozC();
	}

	private void _0024OzC(BattleActorChar _1)
	{
		m_curCooperateAttacker = _1;
	}

	void IBattleCompFightBase._0024RAd(BattleActorChar _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $OzC
		this._0024OzC(_1);
	}

	private BattleActorChar _0024pzC()
	{
		return m_curCooperateDefender;
	}

	BattleActorChar IBattleCompFightBase._0024sAd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pzC
		return this._0024pzC();
	}

	private void _0024PzC(BattleActorChar _1)
	{
		m_curCooperateDefender = _1;
	}

	void IBattleCompFightBase._0024SAd(BattleActorChar _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $PzC
		this._0024PzC(_1);
	}

	public FightCtx _0024qzC()
	{
		return m_actionCtx;
	}

	public MovePassThroughInfo _0024QzC()
	{
		return m_movePassThroughInfo;
	}

	public BattleActorWeatherBuf _0024rzC()
	{
		return m_curBattleActorWeatherBuf;
	}

	public void _0024RzC(BattleActorWeatherBuf _1)
	{
		m_curBattleActorWeatherBuf = _1;
	}

	public BattleActorEnclosureBuf _0024szC()
	{
		return m_curBattleActorEnclosureBuf;
	}

	public void _0024SzC(BattleActorEnclosureBuf _1)
	{
		m_curBattleActorEnclosureBuf = _1;
	}

	public void _0024tzC(BattleActorChar _1)
	{
		if (m_battleCompReferee._0024pad())
		{
			return;
		}
		_0024XzC();
		_0024zzC();
		m_compMap._0024HeC(_1, _1._0024SFC());
		_0024SQA(_1);
		m_compActorContainer._0024rUC(_1: true, (BattleActorChar battleActorChar) =>
		{
			if (battleActorChar != _1)
			{
				battleActorChar._0024PIC();
			}
		});
	}

	public void _0024TzC(BattleActorChar _1)
	{
		_0024tQA(_1);
		_0024DQA();
	}

	public void _0024uzC(BattleActorBase _1, SkillTypeEnum _1, int _1, bool _1)
	{
		if (EventOnActorSkillChange != null)
		{
			EventOnActorSkillChange(_1._0024AFC(), _1, _1, _1);
		}
	}

	public void _0024UzC(BattleActorBase _1, CharacterEquipType _1, int _1)
	{
		if (EventOnActorTakeOnJewelry != null)
		{
			EventOnActorTakeOnJewelry(_1._0024AFC(), _1, _1);
		}
	}

	public void _0024vzC(BattleActorBase _1, CharacterEquipType _1)
	{
		if (EventOnActorTakeDownJewelry != null)
		{
			EventOnActorTakeDownJewelry(_1._0024AFC(), _1);
		}
	}

	public void _0024VzC(BattleActorBase _1)
	{
		if (EventOnActorWeaponSoulUpdate != null)
		{
			EventOnActorWeaponSoulUpdate(_1._0024AFC());
		}
	}

	public void _0024wzC(BattleActorChar _1)
	{
		_1._0024GFC()?._0024iHA(_1);
		m_compActorContainer._0024DvC(_1);
		_0024bQA();
		if (_1._0024ahC())
		{
			_0024XzC();
		}
		_1._0024VI(null, null);
	}

	public virtual void _0024KUC(BattleEvent _1)
	{
		switch (_1._0024GYA())
		{
		case BattleEventType.BattleEventType_OnBattleStart:
			_0024iQA();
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
			_0024yqA(battleEventOnBattleCampStart.Camp);
			_0024czC(battleEventOnBattleCampStart.Camp);
			break;
		}
		case BattleEventType.BattleEventType_TeamActive:
		{
			BattleEventTeamActive battleEventTeamActive = _1 as BattleEventTeamActive;
			_0024YqA(battleEventTeamActive.Team);
			break;
		}
		case BattleEventType.BattleEventType_DefaultActorActive:
		{
			BattleEventDefaultActorActive battleEventDefaultActorActive = _1 as BattleEventDefaultActorActive;
			_0024zqA(battleEventDefaultActorActive.Actor);
			break;
		}
		case BattleEventType.BattleEventType_AllActorActionEnd:
			_0024ZqA();
			break;
		case BattleEventType.BattleEventType_ActorSwapSkill:
		{
			BattleEventActorSwapSkill battleEventActorSwapSkill = _1 as BattleEventActorSwapSkill;
			_0024aQA(battleEventActorSwapSkill.ActorId, battleEventActorSwapSkill.SkillType, battleEventActorSwapSkill.SrcSkillId, battleEventActorSwapSkill.SwapSkillId);
			break;
		}
		case BattleEventType.BattleEventType_OnActorOnEnterBattle:
		{
			BattleEventOnActorEnterBattle battleEventOnActorEnterBattle = _1 as BattleEventOnActorEnterBattle;
			_0024RYC(battleEventOnActorEnterBattle.Actor);
			break;
		}
		}
	}

	public void _0024XqA()
	{
		foreach (BattleActorChar item in m_compActorContainer._0024qUC())
		{
			item._0024yHC();
		}
	}

	private void _0024yqA(BattleCamp _1)
	{
		m_compProcessQueue._0024Cab();
		m_compProcessQueue._0024Mab(_1);
		m_compProcessQueue._0024Cab();
		m_compProcessQueue._0024WDC();
	}

	private void _0024YqA(BattleTeamBase _1)
	{
		bool flag = false;
		if (m_currInTurnTeam != _1)
		{
			flag = true;
			string text = ((m_currInTurnTeam == null) ? ControllerId.ControllerId_None.ToString() : m_currInTurnTeam.ToString());
			string text2 = ((_1 == null) ? ControllerId.ControllerId_None.ToString() : _1.ToString());
			DebugUtility._0024qdb("OnTeamActive Active team change from: {0} to: {1}, sessionId:{2}, randomSeed:{3}, lastResult:{4}", text, text2, _0024xqA(), m_compBasicCtx._0024HDC(), m_compBasicCtx._0024FDC());
			m_currInTurnTeam = _1;
		}
		_0024VqA(_1: true);
		if (EventOnWaitInput != null)
		{
			EventOnWaitInput(m_currInTurnTeam);
			if (m_currInTurnTeam is BattleTeamPlayer)
			{
				_0024gYC();
			}
		}
		if (flag)
		{
			m_compProcessQueue._0024Cab();
			m_compProcessQueue._0024nab(_1);
			m_compProcessQueue._0024Cab();
			m_compProcessQueue._0024WDC();
		}
		m_activeTeamIndex++;
	}

	private void _0024zqA(BattleActorChar _1)
	{
		m_compProcessQueue._0024Cab();
		m_compProcessQueue._0024Nab(_1);
		m_compProcessQueue._0024Cab();
		m_compProcessQueue._0024WDC();
		_0024dQA(_1);
		m_compProcessQueue._0024WDC();
	}

	private void _0024ZqA()
	{
		_0024tZC();
	}

	private void _0024aQA(int _1, SkillTypeEnum _1, int _1, int _1)
	{
		if (EventOnActorSwapSkill != null)
		{
			int homologySkillParentIdByChildId = ConfigDataLoader.Instance.GetHomologySkillParentIdByChildId(_1);
			EventOnActorSwapSkill(_1, _1, _1, _1, homologySkillParentIdByChildId);
		}
	}

	protected virtual void _0024RYC(BattleActorChar _1)
	{
		if (EventOnActorEnterBattle != null)
		{
			EventOnActorEnterBattle(_1);
		}
	}

	public void _0024WzC()
	{
		foreach (BattleActorChar item in m_compActorContainer._0024QUC())
		{
			if (item._0024yGC())
			{
				item._0024ZGC();
			}
		}
	}

	public void _0024xzC()
	{
		foreach (BattleGrid item in m_compMap._0024CeC())
		{
			item?._0024vH();
		}
		foreach (BattleActorChar item2 in m_compActorContainer._0024QUC())
		{
			if (item2 != null && item2._0024zgC())
			{
				item2._0024ZgC(_1: false);
			}
		}
	}

	private void _0024AQA()
	{
		IBattleActorEnv battleActorEnv = m_owner as IBattleActorEnv;
		try
		{
			foreach (BattleActorChar item in m_compActorContainer._0024PUC())
			{
				battleActorEnv._0024yEd(item);
			}
		}
		catch (Exception ex)
		{
			DebugUtility._0024qdb(ex.ToString());
		}
	}

	public void _0024XzC()
	{
		_0024bQA();
		_0024WzC();
		_0024xzC();
		_0024AQA();
	}

	public void _0024yzC(ActorBufCreateAreaBySelfLocation _1)
	{
		if (!_0024mT.Contains(_1))
		{
			_0024mT.Add(_1);
		}
	}

	public void _0024YzC(ActorBufCreateAreaBySelfLocation _1)
	{
		_0024mT.Remove(_1);
	}

	public void _0024bQA()
	{
		if (_0024MT || _0024mT.Count == 0)
		{
			return;
		}
		_0024MT = true;
		try
		{
			foreach (ActorBufCreateAreaBySelfLocation item in new List<ActorBufCreateAreaBySelfLocation>(_0024mT))
			{
				item._0024CM();
			}
		}
		finally
		{
			_0024MT = false;
		}
	}

	public void _0024zzC()
	{
		foreach (BattleActorChar item in m_compActorContainer._0024PUC())
		{
			item._0024chC();
		}
	}

	public void _0024ZzC(BattleGrid _1, BattleGrid _1)
	{
		List<BattleActorChar> list = m_compActorContainer._0024QUC();
		IBattleCompMap compMap = m_compMap;
		List<BattleGrid> list2 = (list2 = compMap._0024keC().ToList());
		compMap._0024meC(list, _0024izC());
		List<BattleGrid> list3 = compMap._0024keC();
		m_compProcessQueue._0024Rab(list2, list3, (List<BattleGrid>)compMap._0024CeC(), _1: true, _1, _1);
		m_compProcessQueue._0024Cab();
	}

	public void _0024aZC(int _1)
	{
		if (_1 == 1)
		{
			_0024ZzC(null, null);
			return;
		}
		List<BattleGrid> list = (List<BattleGrid>)m_compMap._0024CeC();
		m_compProcessQueue._0024Rab(EnumerableEmptyRefs.EmptyGridLst, list, list, _1: true, null, null);
		m_compProcessQueue._0024Cab();
	}

	private bool _0024BQA(int _1, int _1, int _1, int _1)
	{
		foreach (BattleActorChar item in m_compActorContainer._0024qUC())
		{
			if (item._0024kEC() && item._0024GFC() != null && item._0024gFC()._0024iyA() && !item._0024MFC() && (item._0024lFC().m_y > _1 || item._0024lFC().m_y < _1 || item._0024lFC().m_x > _1 || item._0024lFC().m_x < _1))
			{
				return true;
			}
		}
		return false;
	}

	private void _0024cQA(int _1, int _1, int _1, int _1)
	{
		List<BattleActorChar> list = null;
		foreach (BattleActorChar item in m_compActorContainer._0024qUC())
		{
			if (item._0024kEC() && item._0024GFC() != null && item._0024gFC()._0024iyA() && !item._0024MFC() && (item._0024lFC().m_y > _1 || item._0024lFC().m_y < _1 || item._0024lFC().m_x > _1 || item._0024lFC().m_x < _1))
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
			item2._0024pjC();
		}
	}

	private int _0024CQA()
	{
		List<BattleActorChar> list = m_compActorContainer._0024qUC();
		int num = int.MaxValue;
		foreach (BattleActorChar item in list)
		{
			if (item._0024kEC() && item._0024GFC() != null && item._0024gFC()._0024iyA() && item._0024lFC().m_y < num)
			{
				num = item._0024lFC().m_y;
			}
		}
		return num;
	}

	public void _0024AZC()
	{
		if (m_compBasicCtx._0024dDC().OnlyForwardBackward.Count != 0 && m_compBasicCtx._0024dDC().OnlyForwardBackward.get_Item(0) != 0)
		{
			int num = _0024CQA();
			int num2 = m_compBasicCtx._0024dDC().OnlyForwardBackward.get_Item(1);
			int num3 = m_compBasicCtx._0024dDC().OnlyForwardBackward.get_Item(2);
			int num4 = m_compBasicCtx._0024dDC().OnlyForwardBackward.get_Item(3);
			int num5 = num - (num3 - 1) / 2;
			int num6 = num + (num3 - 1) / 2;
			int num7 = num2 - (num4 - 1) / 2;
			int num8 = num2 + (num4 - 1) / 2;
			m_compProcessQueue._0024sab(num2, num);
			while (_0024BQA(num5, num6, num7, num8))
			{
				_0024cQA(num5, num6, num7, num8);
			}
		}
	}

	public void _0024dQA(BattleActorChar _1)
	{
		foreach (BattleActorChar item in m_compActorContainer._0024PUC())
		{
			foreach (ActorBufAttachBuf4SelfOnDefaultActorActive item2 in item._0024RgC<ActorBufAttachBuf4SelfOnDefaultActorActive>(BufFuncType.BufFuncType_AttachBuf4SelfOnDefaultActorActive))
			{
				if (item2._0024Ak() == 1 && BattleTeamTypeRelationship._0024hyA(item, _1))
				{
					item2._0024tkC();
				}
				else if (item2._0024Ak() == 0 && !BattleTeamTypeRelationship._0024hyA(item, _1))
				{
					item2._0024tkC();
				}
			}
		}
	}

	public string _0024bZC()
	{
		return "";
	}

	public void _0024BZC(string _1)
	{
		if (BattleLogSetting._0024eeb())
		{
			(m_owner as IBattleActorEnv)._0024led(_1);
		}
	}

	public bool _0024cZC(int _1, int _1, int _1, int _1, int _1, int _1, int _1, Dictionary<PropertiesId, Fix64> _1, out BattleActorBase _1, out int _1, BattleActorBase _1 = null, bool _1 = false, int _1 = 0)
	{
		BattleTeamBase battleTeamBase = m_compActorContainer._0024gvC(_1, (BattleTeamType)_1);
		if (!_0024sYC(battleTeamBase, 1, out _1))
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
		_1 = m_compActorContainer._0024bvC(BattleActorSourceType.Summon, (BattleTeamType)_1, _1, _1, _1, _1, _1, new Grid2D(_1, _1), _1);
		if (_1 == null)
		{
			return false;
		}
		if (_1 != null)
		{
			_0024dZC(_1, _1, _1);
			BattleActorChar battleActorChar = _1 as BattleActorChar;
			BattleActorChar battleActorChar2 = _1 as BattleActorChar;
			if (battleActorChar != null && battleActorChar2 != null && !battleActorChar2._0024ojC())
			{
				battleActorChar._0024PI(battleActorChar2._0024OI());
			}
		}
		_1._0024eEC();
		return true;
	}

	public bool _0024CZC(CharInstanceInfo _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1, BattleActorBase _1 = null, Dictionary<PropertiesId, Fix64> _1 = null, bool _1 = false)
	{
		BattleTeamBase battleTeamBase = m_compActorContainer._0024gvC(_1, (BattleTeamType)_1);
		if (!_0024sYC(battleTeamBase, 1, out _1))
		{
			_1 = null;
			return false;
		}
		_1 = 0;
		_1 = m_compActorContainer._0024BvC(BattleActorSourceType.Summon, (BattleTeamType)_1, _1, _1, _1, new Grid2D(_1, _1), 0, _1);
		if (_1 == null)
		{
			return false;
		}
		if (_1 != null)
		{
			_0024dZC(_1, _1, _1);
			BattleActorChar battleActorChar = _1 as BattleActorChar;
			BattleActorChar battleActorChar2 = _1 as BattleActorChar;
			if (battleActorChar != null && battleActorChar2 != null && !battleActorChar2._0024ojC())
			{
				battleActorChar._0024PI(battleActorChar2._0024OI());
			}
		}
		_1._0024eEC();
		return true;
	}

	protected virtual void _0024dZC(BattleActorBase _1, BattleActorBase _1, bool _1)
	{
		if (_1 is BattleActorChar battleActorChar)
		{
			if (!battleActorChar._0024ojC())
			{
				_1.MasterID = _1._0024AFC();
				_1.m_masterActor = battleActorChar;
			}
			_1._0024BI(battleActorChar._0024oIC());
			_1._0024cI(battleActorChar._0024OIC());
			if (_1)
			{
				_1._0024DI(battleActorChar);
			}
		}
	}

	public bool _0024DZC(int _1, int _1, int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1, BattleActorChar _1, bool _1 = false, Dictionary<PropertiesId, Fix64> _1 = null)
	{
		_1 = 0;
		_1 = null;
		if (m_compMap._0024aeC(_1, _1) == null)
		{
			_1 = int.MinValue;
			return false;
		}
		_1 = m_compActorContainer._0024BUC(BattleActorSourceType.Summon, _1, _1, _1, new Grid2D(_1, _1), BattleDir.BattleDir_Up, _1, _1, _1, _1, _1);
		if (_1 == null)
		{
			return false;
		}
		_1._0024eEC();
		return true;
	}

	public bool _0024eZC(int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1, BattleActorBase _1)
	{
		_1 = 0;
		_1 = m_compActorContainer._0024cUC(BattleActorSourceType.Summon, _1, _1, _1, new Grid2D(_1, _1), _1, -1, _1);
		if (_1 == null)
		{
			return false;
		}
		_1._0024eEC();
		return true;
	}

	public bool _0024EZC(BattleActorBase _1, int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1)
	{
		_1 = 0;
		_1 = m_compActorContainer._0024bUC(_1, BattleActorSourceType.Summon, _1, _1, _1, new Grid2D(_1, _1), _1);
		if (_1 == null)
		{
			return false;
		}
		_1._0024eEC();
		return true;
	}

	public bool _0024fZC(BattleActorBase _1, int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1)
	{
		_1 = 0;
		_1 = m_compActorContainer._0024HUC(_1, BattleActorSourceType.Summon, _1, _1, _1, new Grid2D(_1, _1), _1);
		if (_1 == null)
		{
			return false;
		}
		_1._0024eEC();
		return true;
	}

	public bool _0024FZC(int _1, BattleTeamBase _1, Grid2D _1, out BattleActorBase _1, out int _1)
	{
		_1 = m_compActorContainer._0024CvC(BattleActorSourceType.Summon, _1, _1, _1);
		if (_1 == null)
		{
			_1 = 13656;
			return false;
		}
		_1._0024eEC();
		_0024WqA(_1._0024oHA(), _1);
		_1 = 0;
		return true;
	}

	public virtual bool _0024sYC(BattleTeamBase _1, int _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	public SkillCastPreview _0024gZC()
	{
		return _0024rT._0024tdb();
	}

	public void _0024GZC(SkillCastPreview _1)
	{
		_0024rT._0024Tdb(_1);
	}

	public bool _0024hZC()
	{
		return _0024eQA();
	}

	public virtual bool _0024hYC()
	{
		return false;
	}

	public virtual bool _0024AzC()
	{
		return m_fightCmdQueue.Count > 0;
	}

	public ActorSkillBase _0024HZC()
	{
		ActorSkillBase actorSkillBase = _0024qzC().ActiveSkill;
		if (actorSkillBase == null)
		{
			return null;
		}
		if (_0024qzC().CurStage != BattleActionStage.BeforeCastSkill && _0024qzC().CooperateAttackStage == CooperateAttackStage.CooperateAttackStart)
		{
			ActorSkillBase actorSkillBase2 = actorSkillBase._0024peA();
			if (actorSkillBase2 == null)
			{
				return null;
			}
			actorSkillBase = actorSkillBase2;
		}
		if (_0024qzC().CooperateAttackStage == CooperateAttackStage.DamageByTargetLocation)
		{
			ActorSkillBase actorSkillBase3 = actorSkillBase._0024PeA();
			if (actorSkillBase3 != null)
			{
				actorSkillBase = actorSkillBase3;
			}
		}
		return actorSkillBase;
	}

	public virtual Grid2D _0024SYC(BattleActorSouShenMonsterRefiner _1, BattleSouShenCard _1, List<Grid2D> _1)
	{
		return Grid2D.Null;
	}

	public virtual Grid2D _0024tYC(BattleActorSouShenMonsterRefiner _1, IEnumerable<int> _1, List<Grid2D> _1)
	{
		return Grid2D.Null;
	}

	protected void _0024DQA()
	{
		m_curCooperateAttacker = null;
		m_curCooperateDefender = null;
	}

	public void _0024iZC(BattleViewProcessType _1)
	{
		m_isWaitForViewProcessEnd = false;
	}

	public override void _0024CDC(uint _1)
	{
		m_currTime += _1;
		if (!m_battleCompReferee._0024oad() && m_state != BattleFightState.Inited && !_0024eQA() && !_0024IQA())
		{
			_0024tyC(_1);
		}
	}

	protected bool _0024eQA()
	{
		if (m_isWaitForViewProcessEnd)
		{
			return true;
		}
		if (m_compCutscene._0024myC())
		{
			return true;
		}
		if (m_compProcessQueue._0024XDC())
		{
			return true;
		}
		if (m_owner._0024VCd()._0024vAd())
		{
			return true;
		}
		if (m_compEventPipe._0024nyC())
		{
			return true;
		}
		if (m_corutineHelper.Tick())
		{
			return true;
		}
		if (m_delayExecHelper._0024URA())
		{
			return true;
		}
		return false;
	}

	protected virtual void _0024tyC(uint _1)
	{
	}

	public void _0024IZC(FightCmd _1)
	{
		m_fightCmdQueue.Enqueue(_1);
	}

	public void _0024jZC(int _1)
	{
		if (!m_compBasicCtx._0024eDC())
		{
			DebugUtility._0024qdb("OnBattleCancel, code:{0}", _1);
			m_state = BattleFightState.BattleEnd;
			m_compBasicCtx._0024Qh();
			if (_0024PT != null)
			{
				_0024PT();
			}
		}
	}

	private FightCmd _0024EQA(ControllerId _1, GiveUpType _1)
	{
		return new FightCmd
		{
			m_cmdType = FightCmdType.GiveUp,
			m_param1 = (int)_1,
			m_param2 = (int)_1,
			m_extraInfo = 
			{
				m_battleTeamType = ControllerIdHelper._0024ceb(_1),
				m_curTurn = _0024izC()
			}
		};
	}

	protected void _0024fQA(ControllerId _1, GiveUpType _1)
	{
		FightCmd fightCmd = _0024EQA(_1, _1);
		_0024IZC(fightCmd);
	}

	public void _0024FQA(ControllerId _1, GiveUpType _1)
	{
		FightCmd fightCmd = _0024EQA(_1, _1);
		m_compRecord._0024yAd(fightCmd);
	}

	public virtual void _0024HYC(int _1)
	{
	}

	public virtual int _0024iYC(ControllerId _1)
	{
		return 0;
	}

	public BattleActorChar _0024JZC()
	{
		return m_currManualActionCtxActor;
	}

	public bool _0024kZC(ControllerId _1, int _1, out int _1)
	{
		if (m_state != BattleFightState.InCampAction)
		{
			DebugUtility._0024qdb("CheckManualActionCtxOpen state:{0}", m_state);
			_1 = 1009;
			return false;
		}
		if (m_currInTurnTeam == null)
		{
			DebugUtility._0024qdb("CheckManualActionCtxOpen cur team is null");
			_1 = 1009;
			return false;
		}
		if (m_currInTurnTeam._0024oHA() != _1)
		{
			DebugUtility._0024qdb("CheckManualActionCtxOpen error cur team:{0}, req controller:{1}", m_currInTurnTeam.ToString(), _1);
			_1 = 1009;
			return false;
		}
		BattleActorChar battleActorChar = (BattleActorChar)m_compActorContainer._0024oUC(_1);
		if (battleActorChar == null)
		{
			DebugUtility._0024qdb("CheckManualActionCtxOpen no actor for actorId:{0}", _1);
			_1 = 1009;
			return false;
		}
		if (m_currInTurnTeam._0024GHA() != battleActorChar._0024FFC())
		{
			DebugUtility._0024qdb("CheckManualActionCtxOpen error cur team:{0}, actor:{1}, teamId:{2}", m_currInTurnTeam._0024GHA(), _1, battleActorChar._0024FFC());
			_1 = 1009;
			return false;
		}
		if (battleActorChar._0024GFC()._0024lHA() && !battleActorChar._0024MjC())
		{
			DebugUtility._0024qdb("CheckManualActionCtxOpen actorId:{0} is not force action", _1);
			_1 = 1009;
			return false;
		}
		if (!battleActorChar._0024QJC())
		{
			DebugUtility._0024qdb("CheckManualActionCtxOpen actorId:{0} ManualActionCtxOpen failed", _1);
			_1 = 1009;
			return false;
		}
		_1 = 0;
		return true;
	}

	public bool _0024KZC(ControllerId _1, int _1)
	{
		if (!_0024kZC(_1, _1, out var _2))
		{
			DebugUtility._0024qdb("ManualActionCtxOpen error: {0}", _2);
			return false;
		}
		if (m_currManualActionCtxActor != null && m_currManualActionCtxActor._0024AFC() != _1)
		{
			DebugUtility._0024qdb("ManualActionCtxOpen switch actor, cancel old context. controllerId:{0} oldActorId:{1} oldCurrGrid:{2} oldOrgGrid:{3} newActorId:{4}", _1, m_currManualActionCtxActor._0024AFC(), m_currManualActionCtxActor._0024SFC(), m_currManualActionCtxActor._0024tFC(), _1);
			if (!m_currManualActionCtxActor._0024rJC())
			{
				DebugUtility._0024rdb("ManualActionCtxOpen cancel old context failed. controllerId:{0} oldActorId:{1} newActorId:{2}", _1, m_currManualActionCtxActor._0024AFC(), _1);
			}
			m_currManualActionCtxActor = null;
		}
		BattleActorChar currManualActionCtxActor = (BattleActorChar)m_compActorContainer._0024oUC(_1);
		m_currManualActionCtxActor = currManualActionCtxActor;
		return true;
	}

	public bool _0024lZC(ControllerId _1, int _1)
	{
		if (!(m_compActorContainer._0024oUC(_1) is BattleActorChar battleActorChar))
		{
			return false;
		}
		if (!_0024oQA(_1, battleActorChar))
		{
			return false;
		}
		if (!battleActorChar._0024rJC())
		{
			return false;
		}
		m_currManualActionCtxActor = null;
		return true;
	}

	public bool _0024LZC(ControllerId _1, int _1, Grid2D _1)
	{
		BattleActorChar battleActorChar = (BattleActorChar)m_compActorContainer._0024oUC(_1);
		if (battleActorChar == null)
		{
			return false;
		}
		if (!_0024oQA(_1, battleActorChar))
		{
			return false;
		}
		if (!battleActorChar._0024RJC(_1))
		{
			return false;
		}
		m_currManualActionCtxActor = battleActorChar;
		return true;
	}

	public bool _0024mZC(ControllerId _1, int _1, int _1, Grid2D _1, Grid2D _1, Grid2D _1, out int _1, List<int> _1 = null, bool _1 = false)
	{
		BattleActorChar battleActorChar = (BattleActorChar)m_compActorContainer._0024oUC(_1);
		if (battleActorChar == null)
		{
			_1 = 1026;
			return false;
		}
		if (!_0024oQA(_1, battleActorChar))
		{
			_1 = 1009;
			return false;
		}
		if (!battleActorChar._0024sJC(_1, _1, _1, _1, out _1, _1, _1))
		{
			return false;
		}
		m_currManualActionCtxActor = null;
		return true;
	}

	public bool _0024MZC(ControllerId _1, int _1, Grid2D _1, out int _1)
	{
		return _0024nZC(_1, _1, _1, _1: false, out _1);
	}

	public bool _0024nZC(ControllerId _1, int _1, Grid2D _1, bool _1, out int _1)
	{
		BattleActorChar battleActorChar = (BattleActorChar)m_compActorContainer._0024oUC(_1);
		if (battleActorChar == null)
		{
			_1 = 1026;
			return false;
		}
		if (!_0024oQA(_1, battleActorChar))
		{
			_1 = 1009;
			return false;
		}
		if (!battleActorChar._0024SJC(_1, _1, out _1))
		{
			return false;
		}
		m_currManualActionCtxActor = null;
		_1 = 0;
		return true;
	}

	public bool _0024NZC(ControllerId _1, int _1, int _1, Grid2D _1, Grid2D _1, out int _1)
	{
		BattleActorChar battleActorChar = (BattleActorChar)m_compActorContainer._0024oUC(_1);
		if (battleActorChar == null)
		{
			_1 = 1026;
			return false;
		}
		if (!_0024oQA(_1, battleActorChar))
		{
			_1 = 1009;
			return false;
		}
		if (!battleActorChar._0024kIC())
		{
			_1 = 1090;
			return false;
		}
		if (m_currInTurnTeam != null)
		{
			m_currInTurnTeam._0024YHA();
		}
		if (!battleActorChar._0024tJC(_1, _1, _1, out _1))
		{
			return false;
		}
		m_currManualActionCtxActor = null;
		return true;
	}

	public bool _0024oZC(ControllerId _1, out int _1)
	{
		foreach (BattleActorBase item in m_compActorContainer._0024MUC(_1)._0024JHA())
		{
			if (item is BattleActorChar battleActorChar && !battleActorChar._0024LIC() && battleActorChar._0024HFC() && !battleActorChar._0024uJC(battleActorChar._0024lFC(), out _1))
			{
				DebugUtility._0024Qdb("ManualActionCtxMakeCompleteTeamTurn controllerId:{0} failed to wait actor:{1}, code:{2}", _1, battleActorChar._0024AFC(), _1);
			}
		}
		_1 = 0;
		return true;
	}

	public void _0024OZC(ControllerId _1, bool _1)
	{
		foreach (BattleTeamBase item in m_compActorContainer._0024nUC(_1))
		{
			if (item is BattleTeamPlayer battleTeamPlayer)
			{
				_0024hQA(battleTeamPlayer, _1);
			}
		}
	}

	public bool _0024pZC(ControllerId _1, int _1, Grid2D _1, out int _1)
	{
		if (!_0024oQA(_1, null))
		{
			_1 = 1009;
			return false;
		}
		if (!_0024gQA(_1, _1, _1, out _1))
		{
			DebugUtility._0024rdb("CheckManualActionCtxMakeSummonHuanShou fail, code:{0}", _1);
			return false;
		}
		_0024GQA(_1, _1, _1);
		return true;
	}

	private bool _0024gQA(ControllerId _1, int _1, Grid2D _1, out int _1)
	{
		DebugUtility._0024qdb("CheckManualActionCtxMakeSummonHuanShou controllerId={0} huanShouId={1} pos={2}", _1, _1, _1);
		if (m_state != BattleFightState.InCampAction)
		{
			_1 = 1106;
			return false;
		}
		if (m_currManualActionCtxActor != null && !_0024lZC(_1, m_currManualActionCtxActor._0024AFC()))
		{
			_1 = 1107;
			return false;
		}
		if (m_currInTurnTeam._0024lHA())
		{
			_1 = 1108;
			return false;
		}
		if (_0024AzC())
		{
			_1 = 1056;
			return false;
		}
		if (!m_currInTurnTeam._0024zHA())
		{
			_1 = 1021;
			return false;
		}
		if (!_0024KzC(_1, _1, _1, out _1))
		{
			return false;
		}
		_1 = 0;
		return true;
	}

	private void _0024GQA(ControllerId _1, int _1, Grid2D _1)
	{
		BattleTeamBase battleTeamBase = m_compActorContainer._0024MUC(_1);
		FightCmd fightCmd = new FightCmd
		{
			m_cmdType = FightCmdType.SummonHuanShou,
			m_param1 = battleTeamBase._0024GHA(),
			m_param2 = _1,
			m_param3 = _1._0024yEb()
		};
		IBattleActorEnv battleActorEnv = m_owner as IBattleActorEnv;
		fightCmd.m_extraInfo.m_curTurn = battleActorEnv._0024izC();
		fightCmd.m_extraInfo.m_battleTeamType = battleTeamBase._0024hHA();
		battleActorEnv._0024UDd(battleTeamBase._0024GHA(), fightCmd);
	}

	public virtual bool _0024YYC(ControllerId _1, int _1, int _1, Grid2D _1, Grid2D _1, out int _1)
	{
		_1 = 13851;
		return false;
	}

	public virtual bool _0024zYC(ControllerId _1, int _1, out int _1)
	{
		_1 = 13851;
		return false;
	}

	public virtual bool _0024ZYC(ControllerId _1, int _1, Grid2D _1, Grid2D _1, out int _1)
	{
		_1 = 13851;
		return false;
	}

	public virtual bool _0024azC(ControllerId _1, int _1, out int _1)
	{
		_1 = 13851;
		return false;
	}

	public virtual bool _0024bzC(ControllerId _1, Grid2D _1, Grid2D _1, int _1, out int _1)
	{
		_1 = 13851;
		return false;
	}

	public void _0024hQA(BattleTeamPlayer _1, bool _1)
	{
		if (_1)
		{
			_1._0024kIA();
			m_compRecord._0024XAd().m_controlTypes.set_Item((int)_1._0024oHA(), BattleControlType.BattleControlType_Trusteeship);
		}
		else
		{
			_1._0024KIA();
			m_compRecord._0024XAd().m_controlTypes.set_Item((int)_1._0024oHA(), BattleControlType.BattleControlType_Manual);
		}
		if (EventOnTeamTrusteeshipStatusChange != null)
		{
			EventOnTeamTrusteeshipStatusChange(_1);
		}
	}

	private bool _0024PZC(int _1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = m_compBasicCtx._0024dDC();
		if (configDataBattleSceneInfo.Maps == null || _1 < 0 || _1 >= configDataBattleSceneInfo.Maps.Count)
		{
			return false;
		}
		if (_1 == _0024tT)
		{
			return false;
		}
		_0024tT = _1;
		int num = configDataBattleSceneInfo.Maps.get_Item(_1);
		ConfigDataBattleMapResInfo configDataBattleMapResInfo = ConfigDataLoader.Instance.GetConfigDataBattleMapResInfo(num);
		if (configDataBattleMapResInfo == null)
		{
			return false;
		}
		int battleMapId = configDataBattleMapResInfo.BattleMapId;
		m_compActorContainer._0024tUC(num);
		m_compMap._0024yeC(battleMapId);
		m_compActorContainer._0024TUC(num);
		_0024HQA(battleMapId);
		_0024XzC();
		_0024zzC();
		_0024AZC();
		m_compProcessQueue._0024DAb(_1, num);
		return true;
	}

	bool IBattleCompFightBase._0024tAd(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $PZC
		return this._0024PZC(_1);
	}

	private void _0024HQA(int _1)
	{
		if (_0024ST != null)
		{
			_0024ST(_1);
		}
	}

	private void _0024qZC(IBattleMapChangeObserver _1)
	{
		_0024a += _1._0024dEC;
	}

	void IBattleCompFightBase._0024TAd(IBattleMapChangeObserver _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qZC
		this._0024qZC(_1);
	}

	private void _0024QZC(IBattleMapChangeObserver _1)
	{
		_0024a -= _1._0024dEC;
	}

	void IBattleCompFightBase._0024uAd(IBattleMapChangeObserver _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $QZC
		this._0024QZC(_1);
	}

	protected virtual IEnumerator _0024rZC()
	{
		_0024sZC();
		_0024qQA();
		yield return null;
		yield return _0024RZC(_1: true);
	}

	protected virtual IEnumerator _0024RZC(bool _1 = false)
	{
		_0024jYC();
		m_state = BattleFightState.BattleTurnStarting;
		m_isWaitForViewProcessEnd = true;
		m_battleTurnStartTime = m_currTime;
		if (!_1)
		{
			m_battleTurnCount++;
		}
		_0024wqA();
		if (_0024NT != null)
		{
			_0024NT(m_isWaitForViewProcessEnd);
		}
		yield return null;
	}

	protected virtual void _0024sZC()
	{
		m_compProcessQueue._0024hab();
		_0024OQA((BattleTeamBase battleTeamBase) =>
		{
			battleTeamBase._0024wHA();
		});
		m_compProcessQueue._0024Hab();
		m_compProcessQueue._0024WDC();
		_0024XzC();
		_0024ZzC(null, null);
		_0024AZC();
		DebugUtility._0024qdb("Init4BattleStart, turn count:{0}", _0024izC());
	}

	protected virtual void _0024czC(BattleCamp _1)
	{
		_0024OQA((BattleTeamBase battleTeamBase) =>
		{
			if (battleTeamBase._0024NHA() == _1)
			{
				_0024vyC(battleTeamBase);
			}
		});
	}

	protected void _0024iQA()
	{
		_0024OQA((BattleTeamBase battleTeamBase) =>
		{
			battleTeamBase._0024RuC();
		});
	}

	protected virtual void _0024jYC()
	{
		_0024qzC().CurStage = BattleActionStage.BattleTurnStart;
		_0024OQA((BattleTeamBase battleTeamBase) =>
		{
			battleTeamBase._0024xHA();
		});
		foreach (BattleActorBase item in m_compActorContainer._0024SUC())
		{
			item._0024hEC();
		}
		_0024szC()?._0024MeA();
		_0024OQA((BattleTeamBase battleTeamBase) =>
		{
			battleTeamBase._0024XHA();
		});
		_0024XzC();
		m_currInTurnTeam = null;
		DebugUtility._0024qdb("OnBattleTurnStart, turn count:{0}, sessionId:{1}, randomSeed:{2}, lastResult:{3}", _0024izC(), _0024xqA(), m_compBasicCtx._0024HDC(), m_compBasicCtx._0024FDC());
		if (BattleLogSetting._0024eeb())
		{
			_0024BZC(this._0024NYA());
		}
		_0024DQA();
	}

	protected virtual IEnumerator _0024TyC()
	{
		_0024QQA(m_battleTurnCount);
		yield return null;
	}

	protected virtual void _0024SZC(BattleTeamBase _1)
	{
		m_state = BattleFightState.TeamTurnStarting;
		m_isWaitForViewProcessEnd = true;
		m_currInTurnTeam = _1;
		if (EventOnTeamTurnStarting != null)
		{
			EventOnTeamTurnStarting(m_currInTurnTeam, BattleTeamType.TeamC, m_isWaitForViewProcessEnd);
		}
	}

	protected virtual void _0024tZC()
	{
		m_state = BattleFightState.BattleTurnEnding;
		m_isWaitForViewProcessEnd = true;
		m_compActorContainer._0024rUC(_1: true, (BattleActorChar battleActorChar) =>
		{
			battleActorChar._0024CIC();
		});
		if (_0024oT != null)
		{
			_0024oT(m_isWaitForViewProcessEnd);
		}
	}

	protected virtual IEnumerator _0024TZC()
	{
		_0024qzC().CurStage = BattleActionStage.BattleTurnEnd;
		_0024OQA((BattleTeamBase battleTeamBase) =>
		{
			battleTeamBase._0024yHA();
		});
		yield return null;
		BattleActorEnclosureBuf battleActorEnclosureBuf = _0024szC();
		if (battleActorEnclosureBuf != null)
		{
			battleActorEnclosureBuf._0024AFA();
			yield return null;
		}
		DebugUtility._0024qdb("OnBattleTurnEndingEnd, turn count:{0}, sessionId:{1}, randomSeed:{2}, lastResult:{3}", _0024izC(), _0024xqA(), m_compBasicCtx._0024HDC(), m_compBasicCtx._0024FDC());
		_0024rQA(m_battleTurnCount);
		yield return null;
		if (m_battleCompReferee._0024lad())
		{
			m_state = BattleFightState.BattleEnding;
		}
		else
		{
			yield return _0024RZC();
		}
	}

	public bool _0024IQA()
	{
		if (m_state == BattleFightState.Inited)
		{
			return false;
		}
		if (m_battleCompReferee._0024lad() && !_0024qT)
		{
			_0024qT = true;
			_0024VyC();
			return true;
		}
		return false;
	}

	public virtual void _0024VyC()
	{
		if (m_battleCompReferee._0024Lad() == BattleTeamType.TeamA)
		{
			_0024RQA();
		}
		else
		{
			_0024sQA();
		}
	}

	protected IEnumerator _0024jQA()
	{
		m_isWaitForViewProcessEnd = true;
		BattleRecord battleRecord = m_compRecord._0024XAd();
		battleRecord.m_winTeam = m_battleCompReferee._0024Lad();
		_0024JQA();
		battleRecord.m_star = m_starCount;
		battleRecord.m_battleTurnCount = m_battleTurnCount;
		if (_0024OT != null)
		{
			_0024OT(m_compRecord._0024XAd(), m_isWaitForViewProcessEnd);
		}
		yield return null;
		_0024GYC(m_battleCompReferee._0024Lad());
		yield return null;
	}

	protected virtual void _0024GYC(BattleTeamType? _1)
	{
		m_state = BattleFightState.BattleEnd;
		if (_0024pT != null)
		{
			_0024pT(m_compRecord._0024XAd());
		}
	}

	protected void _0024JQA()
	{
		if (m_compBasicCtx._0024dDC().IsNeedStarStat && m_battleCompReferee._0024Lad() == BattleTeamType.TeamA)
		{
			m_starCount++;
			m_starGainedMask |= 1;
			if (m_battleTurnCount < m_compBasicCtx._0024dDC().StarTurnMax)
			{
				m_starCount++;
				m_starGainedMask |= 2;
			}
			if (m_owner._0024ZCd()._0024rgd(BattleTeamType.TeamA, false, false) <= m_compBasicCtx._0024dDC().StarDeadMax)
			{
				m_starCount++;
				m_starGainedMask |= 4;
			}
		}
	}

	protected virtual void _0024vyC(BattleTeamBase _1)
	{
		_1._0024ruC();
	}

	protected virtual void _0024uZC(BattleTeamBase _1)
	{
		_1._0024RuC();
	}

	protected bool _0024kQA()
	{
		if (m_fightCmdQueue.Count == 0)
		{
			return false;
		}
		FightCmd fightCmd = m_fightCmdQueue.Peek();
		switch (fightCmd.m_cmdType)
		{
		case FightCmdType.GiveUp:
			return _0024mQA(fightCmd);
		case FightCmdType.SummonHuanShou:
			return _0024nQA(fightCmd);
		case FightCmdType.EndTurn:
			return _0024CzC(fightCmd);
		case FightCmdType.PlayCard:
			return _0024dzC(fightCmd);
		case FightCmdType.CastMonsterRefinerSpell:
			return _0024DzC(fightCmd);
		case FightCmdType.GMCmd:
			return _0024TQA(fightCmd);
		default:
		{
			BattleActorChar battleActorChar = _0024lQA(fightCmd);
			DebugUtility._0024qdb($"TickFightCmd ExecFightCmd cmd={fightCmd}, m_fightStep:{m_fightStep}");
			bool flag = battleActorChar._0024jjC(fightCmd);
			if (!flag)
			{
				string message = $"TickFightCmd Error cmd:{fightCmd}";
				DebugUtility._0024rdb("TickFightCmd Error cmd:{0}", fightCmd);
				if (!BattleAutoCastSkillManager.IsInAutoPlaying())
				{
					throw new Exception(message);
				}
			}
			_0024LQA(fightCmd);
			if (battleActorChar._0024GFC() is BattleTeamPlayer)
			{
				_0024gYC();
				m_playerTeamInputDelayTime = _0024JYC();
			}
			else
			{
				m_playerTeamInputDelayTime += _0024JYC();
			}
			return flag;
		}
		}
	}

	protected virtual uint _0024JYC()
	{
		return (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_MockActorActionTimeOut) * 1000);
	}

	protected void _0024KQA(FightCmd _1)
	{
		BattleActorChar obj = m_compActorContainer._0024oUC(_1.m_actorId) as BattleActorChar;
		if (obj == null)
		{
			string text = $"Cmd Exec Actor is null actorId:{_1.m_actorId} battleSceneId:{m_compBasicCtx._0024dDC().ID} cmd:{_1}";
			DebugUtility._0024rdb(text);
			throw new Exception(text);
		}
		BattleTeamBase battleTeamBase = obj._0024GFC();
		if (battleTeamBase._0024GHA() != m_currInTurnTeam._0024GHA())
		{
			string text2 = $"Cmd Exec inputSrcTeam:{battleTeamBase} != curInTurnTeam:{m_currInTurnTeam._0024GHA()} cmd:{_1}";
			DebugUtility._0024rdb(text2);
			throw new Exception(text2);
		}
	}

	protected BattleActorChar _0024lQA(FightCmd _1)
	{
		_0024KQA(_1);
		m_fightCmdQueue.Dequeue();
		BattleActorChar battleActorChar = (m_curActionActor = m_compActorContainer._0024oUC(_1.m_actorId) as BattleActorChar);
		if (battleActorChar != null)
		{
			battleActorChar._0024IHC();
			if (battleActorChar._0024iHC())
			{
				BattleActorBase battleActorBase = battleActorChar._0024GFC()._0024kHA();
				if (battleActorBase != null && battleActorBase != battleActorChar && battleActorBase._0024zGC())
				{
					DebugUtility._0024Qdb("PreExecFightCmd wrong actor, actor:{0} IsInForceWeakAction, actor:{1} IsCanAction", battleActorChar._0024AFC(), battleActorBase._0024AFC());
				}
			}
		}
		return battleActorChar;
	}

	protected void _0024LQA(FightCmd _1)
	{
		m_compRecord._0024yAd(_1);
		m_fightStep++;
		_0024VqA(_1: false);
	}

	private bool _0024mQA(FightCmd _1)
	{
		m_fightCmdQueue.Dequeue();
		_0024MQA(_1);
		m_compRecord._0024yAd(_1);
		return true;
	}

	public void _0024MQA(FightCmd _1)
	{
		ControllerId param = (ControllerId)_1.m_param1;
		m_battleCompReferee._0024nad(param, (GiveUpType)_1.m_param2, _1: false);
	}

	private bool _0024nQA(FightCmd _1)
	{
		int param = _1.m_param1;
		if (param != m_currInTurnTeam._0024GHA())
		{
			string text = $"ProcessCmdSummonHuanShou inputSrcTeamId:{param} != curInTurnTeam:{m_currInTurnTeam._0024GHA()} cmd:{_1}";
			DebugUtility._0024rdb(text);
			throw new Exception(text);
		}
		m_fightCmdQueue.Dequeue();
		bool result = _0024NQA(_1, out var _2);
		_0024LQA(_1);
		if (_2 != null)
		{
			m_compProcessQueue._0024YZA(_2, 0, 0);
		}
		return result;
	}

	private bool _0024NQA(FightCmd _1, out BattleActorBase _1)
	{
		_1 = null;
		IBattleActorEnv battleActorEnv = m_owner as IBattleActorEnv;
		if (BattleLogSetting._0024eeb())
		{
			battleActorEnv._0024led(battleActorEnv._0024qUC()._0024kYA(_1: true));
			battleActorEnv._0024led(battleActorEnv._0024Ied(), _1: true);
			battleActorEnv._0024led(_1._0024mYA());
		}
		BattleTeamBase battleTeamBase = m_compActorContainer._0024mUC(_1.m_param1);
		int param = _1.m_param2;
		Grid2D grid2D = new Grid2D(_1.m_param3);
		if (!_0024KzC(battleTeamBase._0024oHA(), param, grid2D, out var _2))
		{
			DebugUtility._0024rdb("ExecSummonHuanShouCmd error:{0}", _2);
			return false;
		}
		battleActorEnv._0024Cab();
		battleActorEnv._0024Oab(null, ProcessType.ProcessType_SummonOnceStart);
		bool flag = _0024FZC(param, battleTeamBase, grid2D, out _1, out _2);
		if (flag)
		{
			battleActorEnv._0024mab(null, _1);
			_1._0024IiC(_1 as BattleActorChar);
		}
		else
		{
			DebugUtility._0024rdb("SummonHuanShou error:{0}", _2);
		}
		battleActorEnv._0024Oab(null, ProcessType.ProcessType_SummonOnceEnd);
		battleActorEnv._0024Cab();
		battleActorEnv._0024Lfd();
		battleActorEnv._0024ked();
		if (BattleLogSetting._0024eeb())
		{
			battleActorEnv._0024led(battleActorEnv._0024qUC()._0024kYA(_1: false));
		}
		return flag;
	}

	protected virtual bool _0024CzC(FightCmd _1)
	{
		DebugUtility._0024rdb("not support PlayCard cmd");
		return false;
	}

	protected virtual bool _0024dzC(FightCmd _1)
	{
		DebugUtility._0024rdb("not support PlayCard cmd");
		return false;
	}

	protected virtual bool _0024DzC(FightCmd _1)
	{
		DebugUtility._0024rdb("not support CastMonsterRefinerSpell cmd");
		return false;
	}

	protected virtual void _0024gYC()
	{
		m_playerTeamInputDuration = 0u;
	}

	public void _0024OrC(BattleActorBase _1, List<ActionProcess> _1)
	{
		m_compProcessQueue._0024wDC(_1);
	}

	private void _0024UZC(IEnumerator _1)
	{
		m_corutineHelper.StartCorutine(_1);
	}

	void IBattleCompFightBase._0024QAd(IEnumerator _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $UZC
		this._0024UZC(_1);
	}

	protected bool _0024oQA(ControllerId _1, BattleActorBase _1)
	{
		if (m_currInTurnTeam == null || m_currInTurnTeam._0024oHA() != _1)
		{
			return false;
		}
		if (_1 != null && _1._0024GFC() != m_currInTurnTeam)
		{
			return false;
		}
		return true;
	}

	protected void _0024OQA(Action<BattleTeamBase> _1)
	{
		List<BattleTeamBase> list = m_compActorContainer._0024JUC();
		ListUsePool<BattleTeamBase> listUsePool = _0024RT._0024Jf(list.Count);
		if (listUsePool == null)
		{
			return;
		}
		listUsePool.AddRange(list);
		foreach (BattleTeamBase item in listUsePool)
		{
			_1(item);
		}
		listUsePool._0024if();
	}

	public virtual void _0024ezC(BattleEvent _1)
	{
	}

	public void _0024vZC(BattleEvent _1)
	{
		if (m_compEventPipe != null)
		{
			_0024gyA(_1);
		}
	}

	private void _0024qQA()
	{
		BattleEventOnBattleStart battleEventOnBattleStart = new BattleEventOnBattleStart();
		_0024gyA(battleEventOnBattleStart);
	}

	protected void _0024QQA(int _1)
	{
		BattleEventOnBattleTurnStart battleEventOnBattleTurnStart = new BattleEventOnBattleTurnStart(_1);
		_0024gyA(battleEventOnBattleTurnStart);
	}

	protected void _0024rQA(int _1)
	{
		BattleEventOnBattleTurnEnd battleEventOnBattleTurnEnd = new BattleEventOnBattleTurnEnd(_1);
		_0024gyA(battleEventOnBattleTurnEnd);
	}

	protected void _0024RQA()
	{
		BattleEventOnWin battleEventOnWin = new BattleEventOnWin();
		_0024gyA(battleEventOnWin);
	}

	protected void _0024sQA()
	{
		BattleEventOnLose battleEventOnLose = new BattleEventOnLose();
		_0024gyA(battleEventOnLose);
	}

	private void _0024SQA(BattleActorChar _1)
	{
		BattleEventOnActorActionExec battleEventOnActorActionExec = new BattleEventOnActorActionExec(_1);
		_0024gyA(battleEventOnActorActionExec);
	}

	private void _0024tQA(BattleActorChar _1)
	{
		BattleEventOnActorActionEnd battleEventOnActorActionEnd = new BattleEventOnActorActionEnd(_1);
		_0024gyA(battleEventOnActorActionEnd);
	}

	public bool _0024VZC(ControllerId _1, string _1, out int _1)
	{
		BattleTeamBase battleTeamBase = m_compActorContainer._0024lUC(_1);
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
		if (!_0024BrA(_1))
		{
			_1 = 4000;
			return false;
		}
		if (_0024AzC())
		{
			_1 = 1056;
			return false;
		}
		if (m_owner._0024yCd()._0024gFd())
		{
			_1 = 1009;
			return false;
		}
		FightCmd fightCmd = FightCmdGenerator._0024LHb(_1, battleTeamBase._0024hHA(), _0024izC());
		_0024IZC(fightCmd);
		_1 = 0;
		return true;
	}

	private bool _0024TQA(FightCmd _1)
	{
		DebugUtility._0024qdb("ProcessGmCmd, cmd:{0}, m_fightStep:{1}", _1, m_fightStep);
		m_fightCmdQueue.Dequeue();
		IBattleActorEnv battleActorEnv = m_owner as IBattleActorEnv;
		if (BattleLogSetting._0024eeb())
		{
			battleActorEnv._0024led(battleActorEnv._0024qUC()._0024kYA(_1: true));
			battleActorEnv._0024led(battleActorEnv._0024Ied(), _1: true);
			battleActorEnv._0024led(_1._0024mYA());
		}
		_0024uQA(_1.m_strParam);
		if (BattleLogSetting._0024eeb())
		{
			battleActorEnv._0024led(battleActorEnv._0024qUC()._0024kYA(_1: false));
		}
		_0024LQA(_1);
		m_owner._0024qCd()._0024WDC();
		return true;
	}

	private void _0024uQA(string _1)
	{
		if (!_0024BrA(_1))
		{
			DebugUtility._0024rdb("DoProcessGmCmd parse error, cmd:{0}", _1);
			return;
		}
		int _2 = 0;
		switch (m_command)
		{
		case "summon":
			_0024UQA(out _2);
			break;
		case "summonfacilitie":
			_0024vQA(out _2);
			break;
		case "summongroundbuf":
			_0024VQA(out _2);
			break;
		case "summongroundbufall":
			_0024wQA(out _2);
			break;
		case "kill":
			_0024WQA(out _2);
			break;
		case "attachbuf":
			_0024xQA(out _2);
			break;
		case "attachbufbycamp":
			_0024XQA(out _2);
			break;
		case "setactorhp":
			_0024yQA(out _2);
			break;
		case "setactorhppercent":
			_0024YQA(out _2);
			break;
		case "setactorshieldhp":
			_0024zQA(out _2);
			break;
		case "putcardintohand":
			_0024EzC(out _2);
			break;
		case "setmaxmana":
			_0024fzC(out _2);
			break;
		case "setcurmana":
			_0024FzC(out _2);
			break;
		case "changemaralepoint":
			_0024arA(out _2);
			break;
		case "ctriditionalstyleselectbuf":
			_0024ArA(out _2);
			break;
		case "setextraactiontimesofeachturnforeachactor":
			_0024brA(out _2);
			break;
		default:
			DebugUtility._0024rdb("DoProcessGmCmd not support cmd error, cmd:{0}", m_command);
			break;
		}
		if (_2 != 0)
		{
			DebugUtility._0024rdb("DoProcessGmCmd exec error, cmd:{0}, errCode={1}", _1, _2);
		}
	}

	private void _0024UQA(out int _1)
	{
		int num = _0024crA(0);
		int num2 = _0024crA(1);
		int num3 = _0024crA(2);
		int num4 = _0024crA(3, 1);
		int num5 = _0024crA(4, 0);
		if (_0024cZC(num, (num5 > 0) ? num5 : m_compBasicCtx._0024dDC().DefaultNpcLevel, 0, num4, 0, num2, num3, null, out var _2, out _1))
		{
			_0024XzC();
			_0024zzC();
			m_compProcessQueue._0024mab(null, _2);
			m_compProcessQueue._0024Cab();
			m_compProcessQueue._0024WDC();
		}
	}

	private void _0024vQA(out int _1)
	{
		int num = _0024crA(0);
		int num2 = _0024crA(1);
		int num3 = _0024crA(2);
		int num4 = _0024crA(3, 1);
		int num5 = _0024crA(4, 0);
		if (_0024DZC(num, 0, 10000, 7, num4, num2, num3, num5, out var _2, out _1, null))
		{
			_0024XzC();
			_0024zzC();
			m_compProcessQueue._0024mab(null, _2);
			m_compProcessQueue._0024Cab();
			m_compProcessQueue._0024WDC();
		}
	}

	private void _0024VQA(out int _1)
	{
		int num = _0024crA(0);
		int num2 = _0024crA(1);
		int num3 = _0024crA(2);
		int num4 = _0024crA(3, 1);
		int num5 = _0024crA(4, 0);
		if (_0024eZC(num, 7, num4, num2, num3, num5, out var _2, out _1, null))
		{
			_0024XzC();
			_0024zzC();
			m_compProcessQueue._0024mab(null, _2);
			m_compProcessQueue._0024Cab();
			m_compProcessQueue._0024WDC();
		}
	}

	private void _0024wQA(out int _1)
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
		int num = _0024crA(0);
		int num2 = _0024crA(1, 1);
		int num3 = _0024crA(2, 0);
		ConfigDataGroundBufInfo configDataGroundBufInfo = ConfigDataLoader.Instance.GetConfigDataGroundBufInfo(num);
		if (configDataGroundBufInfo == null || ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataGroundBufInfo.CharacterID) == null)
		{
			return;
		}
		int num4 = 0;
		int num5 = 0;
		foreach (BattleGrid item in m_compMap._0024CeC())
		{
			Grid2D grid2D = item._0024DH();
			if (!_0024eZC(num, 7, num2, grid2D.m_x, grid2D.m_y, num3, out var _2, out _1, null))
			{
				num5++;
				continue;
			}
			m_compProcessQueue._0024mab(null, _2);
			m_compProcessQueue._0024Cab();
			num4++;
		}
		if (num4 > 0)
		{
			_0024XzC();
			_0024zzC();
			m_compProcessQueue._0024WDC();
		}
		DebugUtility._0024qdb("GMSummonGroundBufAll groundBufId:{0}, summoned:{1}, skipped:{2}", num, num4, num5);
		_1 = 0;
	}

	private void _0024WQA(out int _1)
	{
		int num = _0024crA(0);
		int num2 = _0024crA(1);
		BattleGrid battleGrid = m_compMap._0024aeC(num, num2);
		if (battleGrid == null)
		{
			_1 = 1031;
			return;
		}
		BattleActorChar battleActorChar = battleGrid._0024JH();
		if (battleActorChar == null)
		{
			_1 = 1031;
			return;
		}
		battleActorChar._0024pjC();
		_0024XzC();
		_0024zzC();
		_1 = 0;
	}

	private void _0024xQA(out int _1)
	{
		int num = _0024crA(0);
		int num2 = _0024crA(1);
		int num3 = _0024crA(2);
		int num4 = _0024crA(3, -1);
		int num5 = _0024crA(4, 1);
		BattleGrid battleGrid = m_compMap._0024aeC(num, num2);
		if (battleGrid == null)
		{
			_1 = 1031;
			return;
		}
		BattleActorChar battleActorChar = battleGrid._0024JH();
		if (battleActorChar == null)
		{
			battleActorChar = battleGrid._0024oH();
			if (battleActorChar == null)
			{
				_1 = 1031;
				return;
			}
		}
		battleActorChar._0024EGC(num3, num5, num4, BufSrcType.GM, battleActorChar, null, null, null);
		_1 = 0;
		m_compProcessQueue._0024Cab();
	}

	private void _0024XQA(out int _1)
	{
		BattleCamp battleCamp = (BattleCamp)_0024crA(0);
		int num = _0024crA(1);
		int num2 = _0024crA(2, -1);
		int num3 = _0024crA(3, 1);
		if (!Enum.IsDefined(typeof(BattleCamp), battleCamp) || battleCamp == BattleCamp.Invalid)
		{
			_1 = 1031;
			return;
		}
		foreach (BattleTeamBase item in m_compActorContainer._0024JUC())
		{
			if (battleCamp != BattleCamp.All && item._0024NHA() != battleCamp)
			{
				continue;
			}
			foreach (BattleActorBase item2 in new List<BattleActorBase>(item._0024JHA()))
			{
				if (item2 is BattleActorChar battleActorChar)
				{
					battleActorChar._0024EGC(num, num3, num2, BufSrcType.GM, battleActorChar, null, null, null);
				}
			}
		}
		_1 = 0;
		m_compProcessQueue._0024Cab();
	}

	private void _0024yQA(out int _1)
	{
		int num = _0024crA(0);
		int num2 = _0024crA(1);
		int num3 = _0024crA(2);
		BattleGrid battleGrid = m_compMap._0024aeC(num, num2);
		if (battleGrid == null)
		{
			_1 = 1031;
			return;
		}
		BattleActorChar battleActorChar = battleGrid._0024JH();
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
		else if (num3 > battleActorChar._0024zFC())
		{
			num3 = battleActorChar._0024zFC();
		}
		_0024ZQA(num3, currHp, battleActorChar);
		_1 = 0;
	}

	private void _0024YQA(out int _1)
	{
		int num = _0024crA(0);
		int num2 = _0024crA(1);
		int num3 = _0024crA(2);
		BattleGrid battleGrid = m_compMap._0024aeC(num, num2);
		if (battleGrid == null)
		{
			_1 = 1031;
			return;
		}
		BattleActorChar battleActorChar = battleGrid._0024JH();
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
		int num4 = (int)(long)Fix64.Floor(new Fix64(battleActorChar._0024zFC()) * new Fix64(num3) / Formula.Fix64_100);
		_0024ZQA(num4, currHp, battleActorChar);
		_1 = 0;
	}

	private void _0024zQA(out int _1)
	{
		int num = _0024crA(0);
		int num2 = _0024crA(1);
		int num3 = _0024crA(2);
		BattleGrid battleGrid = m_compMap._0024aeC(num, num2);
		if (battleGrid == null)
		{
			_1 = 1031;
			return;
		}
		BattleActorChar battleActorChar = battleGrid._0024JH();
		if (battleActorChar == null)
		{
			_1 = 1031;
			return;
		}
		int num4 = battleActorChar._0024AgC();
		if (num3 <= 0)
		{
			num3 = 1;
		}
		else if (num3 > battleActorChar._0024zjC())
		{
			num3 = battleActorChar._0024zjC();
		}
		battleActorChar._0024YjC(num3);
		if (num3 > num4)
		{
			HealInfo healInfo = new HealInfo();
			healInfo.m_destActor = battleActorChar;
			healInfo.m_srcActor = battleActorChar;
			healInfo.m_shieldHeal = num3 - num4;
			healInfo.m_showShieldHeal = num3 - num4;
			healInfo.m_isHealSelf = true;
			m_compProcessQueue._0024xZA(battleActorChar, healInfo, 0, 0);
		}
		else
		{
			int num5 = num4 - num3;
			DamageInfo damageInfo = new DamageInfo(null, battleActorChar, DamageInfo.DamageType.Absolute, ActorSign.ActorSign_None, 0, num5, 0, num5, _1: false, _1: false, _1: false, null, 0, DamageSourceInfo.None);
			m_compProcessQueue._0024TZA(battleActorChar, damageInfo, 0, 0);
		}
		_1 = 0;
	}

	private void _0024ZQA(int _1, int _1, BattleActorChar _1)
	{
		((IBattleActorUnsfae)_1)._0024KsC(_1);
		if (_1 > _1)
		{
			HealInfo healInfo = new HealInfo();
			healInfo.m_destActor = _1;
			healInfo.m_srcActor = _1;
			healInfo.m_heal = _1 - _1;
			healInfo.m_showHeal = _1 - _1;
			healInfo.m_isHealSelf = true;
			m_compProcessQueue._0024xZA(_1, healInfo, 0, 0);
		}
		else
		{
			int num = _1 - _1;
			DamageInfo damageInfo = new DamageInfo(null, _1, DamageInfo.DamageType.Absolute, ActorSign.ActorSign_None, 0, num, num, 0, false, false, false, null, 0, DamageSourceInfo.None, true);
			m_compProcessQueue._0024TZA(_1, damageInfo, 0, 0);
		}
	}

	protected virtual void _0024EzC(out int _1)
	{
		_1 = 1031;
		DebugUtility._0024rdb("GMPutCardIntoHand not support, cmd:{0}", m_command);
	}

	protected virtual void _0024fzC(out int _1)
	{
		_1 = 1031;
		DebugUtility._0024rdb("GMSetMaxMana not support, cmd:{0}", m_command);
	}

	protected virtual void _0024FzC(out int _1)
	{
		_1 = 1031;
		DebugUtility._0024rdb("GMSetCurMana not support, cmd:{0}", m_command);
	}

	protected void _0024arA(out int _1)
	{
		int num = _0024crA(0);
		m_owner._0024Edd()._0024BEd(num);
		_1 = 0;
	}

	protected void _0024ArA(out int _1)
	{
		int num = _0024crA(0);
		m_owner._0024Fdd()?._0024OGd(num);
		_1 = 0;
	}

	protected void _0024brA(out int _1)
	{
		int num = _0024crA(0);
		m_owner._0024QCd()._0024NeC(num);
		_1 = 0;
	}

	private bool _0024BrA(string _1)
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

	protected int _0024crA(int _1, int _1 = int.MinValue)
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

	protected string _0024CrA(int _1)
	{
		if (m_paramList.Count > _1)
		{
			return m_paramList.get_Item(_1).Trim();
		}
		return string.Empty;
	}
}
