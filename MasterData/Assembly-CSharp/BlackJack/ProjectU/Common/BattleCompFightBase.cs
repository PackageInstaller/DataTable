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
	private readonly List<ActorBufCreateAreaBySelfLocation> _0024xT = new List<ActorBufCreateAreaBySelfLocation>();

	private bool _0024XT;

	[CompilerGenerated]
	private Action<bool> _0024yT;

	[CompilerGenerated]
	private Action<bool> _0024YT;

	public Action<BattleCamp, bool> EventOnBattleCampActionStarting;

	public Action<BattleTeamBase, bool> EventOnBattleTeamActiving;

	[CompilerGenerated]
	private Action<bool> _0024zT;

	public Action<BattleTeamBase, BattleTeamType, bool> EventOnTeamTurnStarting;

	public Action<BattleTeamBase, bool> EventOnTeamTurnEnding;

	[CompilerGenerated]
	private Action<BattleRecord, bool> _0024ZT;

	[CompilerGenerated]
	private Action<BattleRecord> _0024au;

	[CompilerGenerated]
	private Action _0024Au;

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

	private bool _0024bu;

	private StringBuilder _0024Bu = new StringBuilder();

	private ObjectPool<SkillCastPreview> _0024cu = new ObjectPool<SkillCastPreview>(400);

	protected int m_fightStep;

	protected uint m_playerTeamInputTimeout;

	protected uint m_playerTeamInputDuration;

	protected uint m_playerTeamInputDelayTime;

	protected int m_activeTeamIndex;

	protected int m_battleMode;

	protected Dictionary<ControllerId, int> m_summonHuanShouCoolDown = new Dictionary<ControllerId, int>();

	private readonly ListPool<BattleTeamBase> _0024Cu = new ListPool<BattleTeamBase>();

	private Func<BattleActorChar, bool> _0024du = (BattleActorChar battleActorChar) => battleActorChar != null && battleActorChar._0024vgC() == BattleActorSourceType.Formation;

	[CompilerGenerated]
	private Action<int> _0024Du;

	private int _0024eu;

	protected string m_command;

	protected readonly List<string> m_paramList = new List<string>();

	public event Action<bool> EventOnBattleStarting
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = _0024yT;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024yT, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = _0024yT;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024yT, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<bool> EventOnBattleTurnStarting
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = _0024YT;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024YT, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = _0024YT;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024YT, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<bool> EventOnBattleTurnEnding
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = _0024zT;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024zT, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = _0024zT;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024zT, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleRecord, bool> EventOnBattleEnding
	{
		[CompilerGenerated]
		add
		{
			Action<BattleRecord, bool> action = _0024ZT;
			Action<BattleRecord, bool> action2;
			do
			{
				action2 = action;
				Action<BattleRecord, bool> value2 = (Action<BattleRecord, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024ZT, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleRecord, bool> action = _0024ZT;
			Action<BattleRecord, bool> action2;
			do
			{
				action2 = action;
				Action<BattleRecord, bool> value2 = (Action<BattleRecord, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024ZT, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleRecord> EventOnBattleEnd
	{
		[CompilerGenerated]
		add
		{
			Action<BattleRecord> action = _0024au;
			Action<BattleRecord> action2;
			do
			{
				action2 = action;
				Action<BattleRecord> value2 = (Action<BattleRecord>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024au, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleRecord> action = _0024au;
			Action<BattleRecord> action2;
			do
			{
				action2 = action;
				Action<BattleRecord> value2 = (Action<BattleRecord>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024au, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnBattleCancel
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024Au;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Au, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024Au;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Au, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	private event Action<int> _0024a
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = _0024Du;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Du, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = _0024Du;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Du, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected BattleCompFightBase(IBattleCompOwner p1, uint p2)
		: base(p1)
	{
		m_playerTeamInputTimeout = p2;
		if (m_owner is BattleBase battleBase)
		{
			m_battleMode = battleBase._0024Ufd();
		}
	}

	public override bool _0024WeC()
	{
		if (!base._0024WeC())
		{
			return false;
		}
		m_compProcessQueue = m_owner._0024sDd();
		m_compMap = m_owner._0024SDd();
		m_compActorContainer = m_owner._0024tDd();
		m_compCutscene = m_owner._0024uDd();
		m_compRecord = m_owner._0024xDd();
		m_compEventTrigger = m_owner._0024UDd();
		m_compEventPipe = m_owner._0024vDd();
		m_battleCompReferee = m_owner._0024WDd();
		m_compFormationSetup = m_owner._0024TDd();
		m_compRule = m_owner._0024wDd();
		m_compSceneActionHandler = m_owner._0024XDd();
		return true;
	}

	public override bool _0024IVC()
	{
		if (!base._0024IVC())
		{
			return false;
		}
		m_compEventPipe._0024OzC(() =>
		{
			foreach (BattleActorChar item in m_compActorContainer._0024QVC())
			{
				item._0024uIC();
			}
		});
		return true;
	}

	public virtual bool _0024TzC(ControllerId p1, GiveUpType p2, out int p3)
	{
		throw new NotImplementedException();
	}

	public void _0024had()
	{
		if (m_state == BattleFightState.Inited)
		{
			m_compRecord._0024YBd().m_battleState = 5;
			m_state = BattleFightState.Starting;
			m_isWaitForViewProcessEnd = true;
			m_compMap._0024UEC();
			_0024HrA((BattleTeamBase p1) =>
			{
				p1._0024rvC(this);
			});
			if (_0024yT != null)
			{
				_0024yT(m_isWaitForViewProcessEnd);
			}
		}
	}

	public bool _0024Had()
	{
		return m_state == BattleFightState.BattleEnd;
	}

	public bool _0024iad()
	{
		if (m_state >= BattleFightState.Starting)
		{
			return m_state < BattleFightState.BattleEnding;
		}
		return false;
	}

	public bool _0024Iad()
	{
		return m_isWaitInput;
	}

	public void _0024OQA(bool p1)
	{
		m_isWaitInput = p1;
	}

	public int _0024jad()
	{
		return m_battleTurnCount;
	}

	public int _0024Jad()
	{
		return m_fightStep;
	}

	public int _0024kad()
	{
		return m_starCount;
	}

	public int _0024Kad()
	{
		return m_starGainedMask;
	}

	public virtual int _0024LZC(BattleActorChar p1)
	{
		return 10000;
	}

	public virtual int _0024mZC(BattleActorChar p1)
	{
		return 10000;
	}

	public virtual int _0024MZC(BattleActorChar p1, out List<int> p2)
	{
		p2 = new List<int>();
		return _0024mZC(p1);
	}

	public virtual int _0024nZC(BattleActorChar p1, ActorSkillBase p2, BattleGrid p3, BattleGrid p4, out List<int> p5)
	{
		return _0024MZC(p1, out p5);
	}

	public virtual bool _0024qZC(BattleActorChar p1)
	{
		return false;
	}

	public virtual int _0024NZC()
	{
		return 0;
	}

	public virtual int _0024OFd()
	{
		return 0;
	}

	public virtual List<LingMaiDamageRateInfo> _0024oZC()
	{
		return EnumerableEmptyRefs.EmptyLingMaiDamageRateInfoList;
	}

	public virtual List<int> _0024OZC()
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public virtual int _0024RZC(int p1)
	{
		bool p2;
		return _0024sZC(p1, out p2);
	}

	public virtual int _0024sZC(int p1, out bool p2)
	{
		p2 = false;
		return 0;
	}

	public bool _0024lad(ControllerId p1, int p2, out int p3)
	{
		ConfigDataSBSectHuanShouBaseInfo configDataSBSectHuanShouBaseInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(p2);
		if (configDataSBSectHuanShouBaseInfo == null)
		{
			p3 = -111;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataSBSectHuanShouBaseInfo.CharId) == null)
		{
			p3 = -111;
			return false;
		}
		if (!m_compFormationSetup._0024CzC(p1, p2))
		{
			p3 = 13652;
			return false;
		}
		if (_0024Mad(p1) > 0)
		{
			p3 = 13654;
			return false;
		}
		if (m_compActorContainer._0024zVC(p1))
		{
			p3 = 13653;
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024Lad(ControllerId p1, int p2, Grid2D p3, out int p4)
	{
		if (!_0024lad(p1, p2, out p4))
		{
			return false;
		}
		bool flag = false;
		foreach (BattleGrid item in _0024mad(p1, p2))
		{
			if (Grid2D._0024hFb(item._0024DH(), p3))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			p4 = 13655;
			return false;
		}
		p4 = 0;
		return true;
	}

	public IEnumerable<BattleGrid> _0024mad(ControllerId p1, int p2)
	{
		ConfigDataSBSectHuanShouBaseInfo configDataSBSectHuanShouBaseInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(p2);
		if (configDataSBSectHuanShouBaseInfo == null)
		{
			yield break;
		}
		ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataSBSectHuanShouBaseInfo.CharId);
		if (configDataCharacterInfo == null)
		{
			yield break;
		}
		SkillFormType p3;
		switch (configDataSBSectHuanShouBaseInfo.SummonRange)
		{
		case 1:
			p3 = SkillFormType.SkillFormType_Rhombus1;
			break;
		case 2:
			p3 = SkillFormType.SkillFormType_Rhombus2;
			break;
		case 3:
			p3 = SkillFormType.SkillFormType_Rhombus3;
			break;
		case 4:
			p3 = SkillFormType.SkillFormType_Rhombus4;
			break;
		case 5:
			p3 = SkillFormType.SkillFormType_Rhombus5;
			break;
		case 6:
			p3 = SkillFormType.SkillFormType_Rhombus6;
			break;
		case 7:
			p3 = SkillFormType.SkillFormType_Rhombus7;
			break;
		case 8:
			p3 = SkillFormType.SkillFormType_Rhombus8;
			break;
		case 9:
			p3 = SkillFormType.SkillFormType_Rhombus9;
			break;
		default:
			DebugUtility._0024wDb("GetHuanShouValidSummonGrids, huanShouId:{0} summon range:{1} error", p2, configDataSBSectHuanShouBaseInfo.SummonRange);
			yield break;
		}
		BattleTeamBase battleTeamBase = m_compActorContainer._0024LVC(p1);
		if (battleTeamBase == null)
		{
			yield break;
		}
		BattleBase p4 = m_owner as BattleBase;
		foreach (BattleActorChar item in m_compActorContainer._0024PVC(battleTeamBase._0024VHA()))
		{
			ListUsePool<BattleGrid> listUsePool = SkillFormHelper._0024Dy(p4, item._0024OGC(), p3);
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

	public int _0024Mad(ControllerId p1)
	{
		if (m_summonHuanShouCoolDown.TryGetValue(p1, out var value))
		{
			return value;
		}
		return 0;
	}

	public virtual bool _0024UZC(ControllerId p1, int p2, out int p3, out List<Grid2D> p4)
	{
		p3 = 13851;
		p4 = EnumerableEmptyRefs.EmptyGrid2DList;
		return false;
	}

	public virtual bool _0024vZC(ControllerId p1, int p2, Grid2D p3, out int p4, out List<Grid2D> p5)
	{
		p4 = 13851;
		p5 = EnumerableEmptyRefs.EmptyGrid2DList;
		return false;
	}

	public virtual IEnumerable<Grid2D> _0024VZC(ControllerId p1, int p2, Grid2D p3)
	{
		return EnumerableEmptyRefs.EmptyGrid2DList;
	}

	public virtual bool _0024wZC(ControllerId p1, out int p2, out List<Grid2D> p3)
	{
		p2 = 13851;
		p3 = EnumerableEmptyRefs.EmptyGrid2DList;
		return false;
	}

	public virtual bool _0024WZC(ControllerId p1, Grid2D p2, out int p3, out List<Grid2D> p4)
	{
		p3 = 13851;
		p4 = EnumerableEmptyRefs.EmptyGrid2DList;
		return false;
	}

	public virtual IEnumerable<Grid2D> _0024xZC(ControllerId p1, Grid2D p2)
	{
		return EnumerableEmptyRefs.EmptyGrid2DList;
	}

	public virtual bool _0024XZC(ControllerId p1, Grid2D p2, Grid2D p3, out int p4)
	{
		p4 = 13851;
		return false;
	}

	public virtual int _0024yZC(ControllerId p1, int p2)
	{
		return 0;
	}

	public virtual int _0024YZC(ControllerId p1)
	{
		return 0;
	}

	public virtual FightCmd _0024zZC(ControllerId p1, BattleActorChar p2)
	{
		return p2?._0024vIC();
	}

	public virtual bool _0024Cad(ControllerId p1, Grid2D p2, Grid2D p3, out int p4)
	{
		p4 = 13851;
		return false;
	}

	public virtual DateTime _0024JZC()
	{
		return DateTime.MinValue;
	}

	public int _0024nad()
	{
		return _0024eu;
	}

	private void _0024pQA()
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

	private void _0024PQA(ControllerId p1, int p2)
	{
		ConfigDataSBSectHuanShouBaseInfo configDataSBSectHuanShouBaseInfo = ConfigDataLoader.Instance.GetConfigDataSBSectHuanShouBaseInfo(p2);
		m_summonHuanShouCoolDown.set_Item(p1, configDataSBSectHuanShouBaseInfo.SummonCoolDown);
	}

	public BattleTeamBase _0024Nad()
	{
		return m_currInTurnTeam;
	}

	private ulong _0024qQA()
	{
		if (!(m_owner is BattleBase battleBase))
		{
			return 0uL;
		}
		return battleBase._0024Jfd();
	}

	public BattleActorBase _0024oad()
	{
		return m_curActionActor;
	}

	public void _0024Oad(BattleActorChar p1)
	{
		m_curActionActor = p1;
	}

	public virtual void _0024lZC(BattleActorChar p1, ActorSkillBase p2, DamageInfo p3, bool p4, bool p5)
	{
	}

	private BattleActorChar _0024pad()
	{
		return m_curCooperateAttacker;
	}

	BattleActorChar IBattleCompFightBase._0024sBd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pad
		return this._0024pad();
	}

	private void _0024Pad(BattleActorChar p1)
	{
		m_curCooperateAttacker = p1;
	}

	void IBattleCompFightBase._0024SBd(BattleActorChar p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Pad
		this._0024Pad(p1);
	}

	private BattleActorChar _0024qad()
	{
		return m_curCooperateDefender;
	}

	BattleActorChar IBattleCompFightBase._0024tBd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qad
		return this._0024qad();
	}

	private void _0024Qad(BattleActorChar p1)
	{
		m_curCooperateDefender = p1;
	}

	void IBattleCompFightBase._0024TBd(BattleActorChar p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Qad
		this._0024Qad(p1);
	}

	public FightCtx _0024rad()
	{
		return m_actionCtx;
	}

	public MovePassThroughInfo _0024Rad()
	{
		return m_movePassThroughInfo;
	}

	public BattleActorWeatherBuf _0024sad()
	{
		return m_curBattleActorWeatherBuf;
	}

	public void _0024Sad(BattleActorWeatherBuf p1)
	{
		m_curBattleActorWeatherBuf = p1;
	}

	public BattleActorEnclosureBuf _0024tad()
	{
		return m_curBattleActorEnclosureBuf;
	}

	public void _0024Tad(BattleActorEnclosureBuf p1)
	{
		m_curBattleActorEnclosureBuf = p1;
	}

	public void _0024uad(BattleActorChar p1)
	{
		if (m_battleCompReferee._0024qbd())
		{
			return;
		}
		_0024Yad();
		_0024aAd();
		m_compMap._0024dfC(p1, p1._0024oGC());
		_0024LrA(p1);
		m_compActorContainer._0024RVC(p1: true, (BattleActorChar battleActorChar) =>
		{
			if (battleActorChar != p1)
			{
				battleActorChar._0024LJC();
			}
		});
	}

	public void _0024Uad(BattleActorChar p1)
	{
		_0024mrA(p1);
		_0024WQA();
	}

	public virtual void _0024pFd(BattleActorChar p1)
	{
	}

	public void _0024vad(BattleActorBase p1, SkillTypeEnum p2, int p3, bool p4)
	{
		if (EventOnActorSkillChange != null)
		{
			EventOnActorSkillChange(p1._0024wgC(), p2, p3, p4);
		}
	}

	public void _0024Vad(BattleActorBase p1, CharacterEquipType p2, int p3)
	{
		if (EventOnActorTakeOnJewelry != null)
		{
			EventOnActorTakeOnJewelry(p1._0024wgC(), p2, p3);
		}
	}

	public void _0024wad(BattleActorBase p1, CharacterEquipType p2)
	{
		if (EventOnActorTakeDownJewelry != null)
		{
			EventOnActorTakeDownJewelry(p1._0024wgC(), p2);
		}
	}

	public void _0024Wad(BattleActorBase p1)
	{
		if (EventOnActorWeaponSoulUpdate != null)
		{
			EventOnActorWeaponSoulUpdate(p1._0024wgC());
		}
	}

	public void _0024xad(BattleActorChar p1)
	{
		p1._0024cGC()?._0024WHA(p1);
		m_compActorContainer._0024ewC(p1);
		_0024uQA();
		if (p1._0024wHC())
		{
			_0024Yad();
		}
		p1._0024VI(null, null);
	}

	public virtual void _0024lVC(BattleEvent p1)
	{
		switch (p1._0024bzA())
		{
		case BattleEventType.BattleEventType_OnBattleStart:
			_0024brA();
			break;
		case BattleEventType.BattleEventType_OnBattleCampStart:
		{
			BattleEventOnBattleCampStart battleEventOnBattleCampStart = p1 as BattleEventOnBattleCampStart;
			if (battleEventOnBattleCampStart.Camp == BattleCamp.Attack)
			{
				m_actionCtx.CurStage = BattleActionStage.AttackCampStart;
			}
			else if (battleEventOnBattleCampStart.Camp == BattleCamp.Defend)
			{
				m_actionCtx.CurStage = BattleActionStage.DefendCampStart;
			}
			_0024rQA(battleEventOnBattleCampStart.Camp);
			_0024dad(battleEventOnBattleCampStart.Camp);
			break;
		}
		case BattleEventType.BattleEventType_TeamActive:
		{
			BattleEventTeamActive battleEventTeamActive = p1 as BattleEventTeamActive;
			_0024RQA(battleEventTeamActive.Team);
			break;
		}
		case BattleEventType.BattleEventType_DefaultActorActive:
		{
			BattleEventDefaultActorActive battleEventDefaultActorActive = p1 as BattleEventDefaultActorActive;
			_0024sQA(battleEventDefaultActorActive.Actor);
			break;
		}
		case BattleEventType.BattleEventType_AllActorActionEnd:
			_0024SQA();
			break;
		case BattleEventType.BattleEventType_ActorSwapSkill:
		{
			BattleEventActorSwapSkill battleEventActorSwapSkill = p1 as BattleEventActorSwapSkill;
			_0024tQA(battleEventActorSwapSkill.ActorId, battleEventActorSwapSkill.SkillType, battleEventActorSwapSkill.SrcSkillId, battleEventActorSwapSkill.SwapSkillId);
			break;
		}
		case BattleEventType.BattleEventType_OnActorOnEnterBattle:
		{
			BattleEventOnActorEnterBattle battleEventOnActorEnterBattle = p1 as BattleEventOnActorEnterBattle;
			_0024SZC(battleEventOnActorEnterBattle.Actor);
			break;
		}
		}
	}

	public void _0024QQA()
	{
		foreach (BattleActorChar item in m_compActorContainer._0024QVC())
		{
			item._0024uIC();
		}
	}

	private void _0024rQA(BattleCamp p1)
	{
		m_compProcessQueue._0024hAb();
		m_compProcessQueue._0024rAb(p1);
		m_compProcessQueue._0024hAb();
		m_compProcessQueue._0024REC();
	}

	private void _0024RQA(BattleTeamBase p1)
	{
		bool flag = false;
		if (m_currInTurnTeam != p1)
		{
			flag = true;
			string text = ((m_currInTurnTeam == null) ? ControllerId.ControllerId_None.ToString() : m_currInTurnTeam.ToString());
			string text2 = ((p1 == null) ? ControllerId.ControllerId_None.ToString() : p1.ToString());
			DebugUtility._0024VDb("OnTeamActive Active team change from: {0} to: {1}, sessionId:{2}, randomSeed:{3}, lastResult:{4}", text, text2, _0024qQA(), m_compBasicCtx._0024CEC(), m_compBasicCtx._0024AEC());
			m_currInTurnTeam = p1;
		}
		_0024OQA(p1: true);
		if (EventOnWaitInput != null)
		{
			EventOnWaitInput(m_currInTurnTeam);
			if (m_currInTurnTeam is BattleTeamPlayer)
			{
				_0024hZC();
			}
		}
		if (flag)
		{
			m_compProcessQueue._0024hAb();
			m_compProcessQueue._0024RAb(p1);
			m_compProcessQueue._0024hAb();
			m_compProcessQueue._0024REC();
		}
		m_activeTeamIndex++;
	}

	private void _0024sQA(BattleActorChar p1)
	{
		m_compProcessQueue._0024hAb();
		m_compProcessQueue._0024sAb(p1);
		m_compProcessQueue._0024hAb();
		m_compProcessQueue._0024REC();
		_0024wQA(p1);
		m_compProcessQueue._0024REC();
	}

	private void _0024SQA()
	{
		_0024uAd();
	}

	private void _0024tQA(int p1, SkillTypeEnum p2, int p3, int p4)
	{
		if (EventOnActorSwapSkill != null)
		{
			int homologySkillParentIdByChildId = ConfigDataLoader.Instance.GetHomologySkillParentIdByChildId(p4);
			EventOnActorSwapSkill(p1, p2, p3, p4, homologySkillParentIdByChildId);
		}
	}

	protected virtual void _0024SZC(BattleActorChar p1)
	{
		if (EventOnActorEnterBattle != null)
		{
			EventOnActorEnterBattle(p1);
		}
	}

	public void _0024Xad()
	{
		foreach (BattleActorChar item in m_compActorContainer._0024rVC())
		{
			if (item._0024uHC())
			{
				item._0024VHC();
			}
		}
	}

	public void _0024yad()
	{
		foreach (BattleGrid item in m_compMap._0024yEC())
		{
			item?._0024vH();
		}
		foreach (BattleActorChar item2 in m_compActorContainer._0024rVC())
		{
			if (item2 != null && item2._0024vhC())
			{
				item2._0024VhC(p1: false);
			}
		}
	}

	private void _0024TQA()
	{
		IBattleActorEnv battleActorEnv = m_owner as IBattleActorEnv;
		try
		{
			foreach (BattleActorChar item in m_compActorContainer._0024qVC())
			{
				battleActorEnv._0024agd(item);
			}
		}
		catch (Exception ex)
		{
			DebugUtility._0024VDb(ex.ToString());
		}
	}

	public void _0024Yad()
	{
		_0024uQA();
		_0024Xad();
		_0024yad();
		_0024TQA();
	}

	public void _0024zad(ActorBufCreateAreaBySelfLocation p1)
	{
		if (!_0024xT.Contains(p1))
		{
			_0024xT.Add(p1);
		}
	}

	public void _0024Zad(ActorBufCreateAreaBySelfLocation p1)
	{
		_0024xT.Remove(p1);
	}

	public void _0024uQA()
	{
		if (_0024XT || _0024xT.Count == 0)
		{
			return;
		}
		_0024XT = true;
		try
		{
			foreach (ActorBufCreateAreaBySelfLocation item in new List<ActorBufCreateAreaBySelfLocation>(_0024xT))
			{
				item._0024CM();
			}
		}
		finally
		{
			_0024XT = false;
		}
	}

	public void _0024aAd()
	{
		foreach (BattleActorChar item in m_compActorContainer._0024qVC())
		{
			item._0024yHC();
		}
	}

	public void _0024AAd(BattleGrid p1, BattleGrid p2)
	{
		List<BattleActorChar> p3 = m_compActorContainer._0024rVC();
		IBattleCompMap compMap = m_compMap;
		List<BattleGrid> p4 = (p4 = compMap._0024FfC().ToList());
		compMap._0024HfC(p3, _0024jad());
		List<BattleGrid> p5 = compMap._0024FfC();
		m_compProcessQueue._0024wAb(p4, p5, (List<BattleGrid>)compMap._0024yEC(), p5: true, p1, p2);
		m_compProcessQueue._0024hAb();
	}

	public void _0024bAd(int p1)
	{
		if (p1 == 1)
		{
			_0024AAd(null, null);
			return;
		}
		List<BattleGrid> list = (List<BattleGrid>)m_compMap._0024yEC();
		m_compProcessQueue._0024wAb(EnumerableEmptyRefs.EmptyGridLst, list, list, p5: true, null, null);
		m_compProcessQueue._0024hAb();
	}

	private bool _0024UQA(int p1, int p2, int p3, int p4)
	{
		foreach (BattleActorChar item in m_compActorContainer._0024QVC())
		{
			if (item._0024FFC() && item._0024cGC() != null && item._0024BGC()._0024cYA() && !item._0024iGC() && (item._0024GGC().m_y > p2 || item._0024GGC().m_y < p1 || item._0024GGC().m_x > p4 || item._0024GGC().m_x < p3))
			{
				return true;
			}
		}
		return false;
	}

	private void _0024vQA(int p1, int p2, int p3, int p4)
	{
		List<BattleActorChar> list = null;
		foreach (BattleActorChar item in m_compActorContainer._0024QVC())
		{
			if (item._0024FFC() && item._0024cGC() != null && item._0024BGC()._0024cYA() && !item._0024iGC() && (item._0024GGC().m_y > p2 || item._0024GGC().m_y < p1 || item._0024GGC().m_x > p4 || item._0024GGC().m_x < p3))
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
			item2._0024lkC();
		}
	}

	private int _0024VQA()
	{
		List<BattleActorChar> list = m_compActorContainer._0024QVC();
		int num = int.MaxValue;
		foreach (BattleActorChar item in list)
		{
			if (item._0024FFC() && item._0024cGC() != null && item._0024BGC()._0024cYA() && item._0024GGC().m_y < num)
			{
				num = item._0024GGC().m_y;
			}
		}
		return num;
	}

	public void _0024BAd()
	{
		if (m_compBasicCtx._0024yeC().OnlyForwardBackward.Count != 0 && m_compBasicCtx._0024yeC().OnlyForwardBackward.get_Item(0) != 0)
		{
			int num = _0024VQA();
			int num2 = m_compBasicCtx._0024yeC().OnlyForwardBackward.get_Item(1);
			int num3 = m_compBasicCtx._0024yeC().OnlyForwardBackward.get_Item(2);
			int num4 = m_compBasicCtx._0024yeC().OnlyForwardBackward.get_Item(3);
			int p = num - (num3 - 1) / 2;
			int p2 = num + (num3 - 1) / 2;
			int p3 = num2 - (num4 - 1) / 2;
			int p4 = num2 + (num4 - 1) / 2;
			m_compProcessQueue._0024WAb(num2, num);
			while (_0024UQA(p, p2, p3, p4))
			{
				_0024vQA(p, p2, p3, p4);
			}
		}
	}

	public void _0024wQA(BattleActorChar p1)
	{
		foreach (BattleActorChar item in m_compActorContainer._0024qVC())
		{
			foreach (ActorBufAttachBuf4SelfOnDefaultActorActive item2 in item._0024NhC<ActorBufAttachBuf4SelfOnDefaultActorActive>(BufFuncType.BufFuncType_AttachBuf4SelfOnDefaultActorActive))
			{
				if (item2._0024Ak() == 1 && BattleTeamTypeRelationship._0024bYA(item, p1))
				{
					item2._0024QlC();
				}
				else if (item2._0024Ak() == 0 && !BattleTeamTypeRelationship._0024bYA(item, p1))
				{
					item2._0024QlC();
				}
			}
		}
	}

	public string _0024cAd()
	{
		return "";
	}

	public void _0024CAd(string p1)
	{
		if (BattleLogSetting._0024JEb())
		{
			(m_owner as IBattleActorEnv)._0024nfd(p1);
		}
	}

	public bool _0024dAd(int p1, int p2, int p3, int p4, int p5, int p6, int p7, Dictionary<PropertiesId, Fix64> p8, out BattleActorBase p9, out int p10, BattleActorBase p11 = null, bool p12 = false, int p13 = 0)
	{
		BattleTeamBase p14 = m_compActorContainer._0024GwC(p5, (BattleTeamType)p4);
		if (!_0024tZC(p14, 1, out p10))
		{
			p9 = null;
			return false;
		}
		if (ConfigDataLoader.Instance.GetConfigDataCharacterInfo(p1) == null)
		{
			p9 = null;
			return false;
		}
		p10 = 0;
		p9 = m_compActorContainer._0024BwC(BattleActorSourceType.Summon, (BattleTeamType)p4, p5, p1, p2, p3, p8, new Grid2D(p6, p7), p13);
		if (p9 == null)
		{
			return false;
		}
		if (p11 != null)
		{
			_0024eAd(p9, p11, p12);
			BattleActorChar battleActorChar = p9 as BattleActorChar;
			BattleActorChar battleActorChar2 = p11 as BattleActorChar;
			if (battleActorChar != null && battleActorChar2 != null && !battleActorChar2._0024kkC())
			{
				battleActorChar._0024PI(battleActorChar2._0024OI());
			}
		}
		p9._0024ZfC();
		return true;
	}

	public bool _0024DAd(CharInstanceInfo p1, int p2, int p3, int p4, int p5, int p6, out BattleActorBase p7, out int p8, BattleActorBase p9 = null, Dictionary<PropertiesId, Fix64> p10 = null, bool p11 = false)
	{
		BattleTeamBase p12 = m_compActorContainer._0024GwC(p4, (BattleTeamType)p3);
		if (!_0024tZC(p12, 1, out p8))
		{
			p7 = null;
			return false;
		}
		p8 = 0;
		p7 = m_compActorContainer._0024cwC(BattleActorSourceType.Summon, (BattleTeamType)p3, p4, p1, p2, new Grid2D(p5, p6), 0, p10);
		if (p7 == null)
		{
			return false;
		}
		if (p9 != null)
		{
			_0024eAd(p7, p9, p11);
			BattleActorChar battleActorChar = p7 as BattleActorChar;
			BattleActorChar battleActorChar2 = p9 as BattleActorChar;
			if (battleActorChar != null && battleActorChar2 != null && !battleActorChar2._0024kkC())
			{
				battleActorChar._0024PI(battleActorChar2._0024OI());
			}
		}
		p7._0024ZfC();
		return true;
	}

	protected virtual void _0024eAd(BattleActorBase p1, BattleActorBase p2, bool p3)
	{
		if (p2 is BattleActorChar battleActorChar)
		{
			if (!battleActorChar._0024kkC())
			{
				p1.MasterID = p2._0024wgC();
				p1.m_masterActor = battleActorChar;
			}
			p1._0024BI(battleActorChar._0024kJC());
			p1._0024cI(battleActorChar._0024KJC());
			if (p3)
			{
				p1._0024DI(battleActorChar);
			}
		}
	}

	public bool _0024EAd(int p1, int p2, int p3, int p4, int p5, int p6, int p7, int p8, out BattleActorBase p9, out int p10, BattleActorChar p11, bool p12 = false, Dictionary<PropertiesId, Fix64> p13 = null)
	{
		p10 = 0;
		p9 = null;
		if (m_compMap._0024VEC(p6, p7) == null)
		{
			p10 = int.MinValue;
			return false;
		}
		p9 = m_compActorContainer._0024cVC(BattleActorSourceType.Summon, p5, p1, p3, new Grid2D(p6, p7), BattleDir.BattleDir_Up, p2, p8, p11, p12, p13);
		if (p9 == null)
		{
			return false;
		}
		p9._0024ZfC();
		return true;
	}

	public bool _0024fAd(int p1, int p2, int p3, int p4, int p5, int p6, out BattleActorBase p7, out int p8, BattleActorBase p9)
	{
		p8 = 0;
		p7 = m_compActorContainer._0024CVC(BattleActorSourceType.Summon, p2, p3, p1, new Grid2D(p4, p5), p6, -1, p9);
		if (p7 == null)
		{
			return false;
		}
		p7._0024ZfC();
		return true;
	}

	public bool _0024FAd(BattleActorBase p1, int p2, int p3, int p4, int p5, int p6, int p7, out BattleActorBase p8, out int p9)
	{
		p9 = 0;
		p8 = m_compActorContainer._0024BVC(p1, BattleActorSourceType.Summon, p3, p4, p2, new Grid2D(p5, p6), p7);
		if (p8 == null)
		{
			return false;
		}
		p8._0024ZfC();
		return true;
	}

	public bool _0024gAd(BattleActorBase p1, int p2, int p3, int p4, int p5, int p6, int p7, out BattleActorBase p8, out int p9)
	{
		p9 = 0;
		p8 = m_compActorContainer._0024iVC(p1, BattleActorSourceType.Summon, p3, p4, p2, new Grid2D(p5, p6), p7);
		if (p8 == null)
		{
			return false;
		}
		p8._0024ZfC();
		return true;
	}

	public bool _0024GAd(int p1, BattleTeamBase p2, Grid2D p3, out BattleActorBase p4, out int p5)
	{
		p4 = m_compActorContainer._0024dwC(BattleActorSourceType.Summon, p1, p2, p3);
		if (p4 == null)
		{
			p5 = 13656;
			return false;
		}
		p4._0024ZfC();
		_0024PQA(p2._0024CiA(), p1);
		p5 = 0;
		return true;
	}

	public virtual bool _0024tZC(BattleTeamBase p1, int p2, out int p3)
	{
		p3 = 0;
		return true;
	}

	public SkillCastPreview _0024hAd()
	{
		return _0024cu._0024YDb();
	}

	public void _0024HAd(SkillCastPreview p1)
	{
		_0024cu._0024zDb(p1);
	}

	public bool _0024iAd()
	{
		return _0024xQA();
	}

	public virtual bool _0024iZC()
	{
		return false;
	}

	public virtual bool _0024Bad()
	{
		return m_fightCmdQueue.Count > 0;
	}

	public ActorSkillBase _0024IAd()
	{
		ActorSkillBase actorSkillBase = _0024rad().ActiveSkill;
		if (actorSkillBase == null)
		{
			return null;
		}
		if (_0024rad().CurStage != BattleActionStage.BeforeCastSkill && _0024rad().CooperateAttackStage == CooperateAttackStage.CooperateAttackStart)
		{
			ActorSkillBase actorSkillBase2 = actorSkillBase._0024TeA();
			if (actorSkillBase2 == null)
			{
				return null;
			}
			actorSkillBase = actorSkillBase2;
		}
		if (_0024rad().CooperateAttackStage == CooperateAttackStage.DamageByTargetLocation)
		{
			ActorSkillBase actorSkillBase3 = actorSkillBase._0024ueA();
			if (actorSkillBase3 != null)
			{
				actorSkillBase = actorSkillBase3;
			}
		}
		return actorSkillBase;
	}

	public virtual Grid2D _0024TZC(BattleActorSouShenMonsterRefiner p1, BattleSouShenCard p2, List<Grid2D> p3)
	{
		return Grid2D.Null;
	}

	public virtual Grid2D _0024uZC(BattleActorSouShenMonsterRefiner p1, IEnumerable<int> p2, List<Grid2D> p3)
	{
		return Grid2D.Null;
	}

	protected void _0024WQA()
	{
		m_curCooperateAttacker = null;
		m_curCooperateDefender = null;
	}

	public void _0024jAd(BattleViewProcessType p1)
	{
		m_isWaitForViewProcessEnd = false;
	}

	public override void _0024XeC(uint p1)
	{
		m_currTime += p1;
		if (!m_battleCompReferee._0024pbd() && m_state != BattleFightState.Inited && !_0024xQA() && !_0024BrA())
		{
			_0024uzC(p1);
		}
	}

	protected bool _0024xQA()
	{
		if (m_isWaitForViewProcessEnd)
		{
			return true;
		}
		if (m_compCutscene._0024MzC())
		{
			return true;
		}
		if (m_compProcessQueue._0024SEC())
		{
			return true;
		}
		if (m_owner._0024XDd()._0024wBd())
		{
			return true;
		}
		if (m_compEventPipe._0024NzC())
		{
			return true;
		}
		if (m_corutineHelper.Tick())
		{
			return true;
		}
		if (m_delayExecHelper._0024NsA())
		{
			return true;
		}
		return false;
	}

	protected virtual void _0024uzC(uint p1)
	{
	}

	public void _0024JAd(FightCmd p1)
	{
		m_fightCmdQueue.Enqueue(p1);
	}

	public void _0024kAd(int p1)
	{
		if (!m_compBasicCtx._0024zeC())
		{
			DebugUtility._0024VDb("OnBattleCancel, code:{0}", p1);
			m_state = BattleFightState.BattleEnd;
			m_compBasicCtx._0024Qh();
			if (_0024Au != null)
			{
				_0024Au();
			}
		}
	}

	private FightCmd _0024XQA(ControllerId p1, GiveUpType p2)
	{
		return new FightCmd
		{
			m_cmdType = FightCmdType.GiveUp,
			m_param1 = (int)p1,
			m_param2 = (int)p2,
			m_extraInfo = 
			{
				m_battleTeamType = ControllerIdHelper._0024HEb(p1),
				m_curTurn = _0024jad()
			}
		};
	}

	protected void _0024yQA(ControllerId p1, GiveUpType p2)
	{
		FightCmd p3 = _0024XQA(p1, p2);
		_0024JAd(p3);
	}

	public void _0024YQA(ControllerId p1, GiveUpType p2)
	{
		FightCmd p3 = _0024XQA(p1, p2);
		m_compRecord._0024zBd(p3);
	}

	public virtual void _0024IZC(int p1)
	{
	}

	public virtual int _0024jZC(ControllerId p1)
	{
		return 0;
	}

	public BattleActorChar _0024KAd()
	{
		return m_currManualActionCtxActor;
	}

	public bool _0024lAd(ControllerId p1, int p2, out int p3)
	{
		if (m_state != BattleFightState.InCampAction)
		{
			DebugUtility._0024VDb("CheckManualActionCtxOpen state:{0}", m_state);
			p3 = 1009;
			return false;
		}
		if (m_currInTurnTeam == null)
		{
			DebugUtility._0024VDb("CheckManualActionCtxOpen cur team is null");
			p3 = 1009;
			return false;
		}
		if (m_currInTurnTeam._0024CiA() != p1)
		{
			DebugUtility._0024VDb("CheckManualActionCtxOpen error cur team:{0}, req controller:{1}", m_currInTurnTeam.ToString(), p1);
			p3 = 1009;
			return false;
		}
		BattleActorChar battleActorChar = (BattleActorChar)m_compActorContainer._0024OVC(p2);
		if (battleActorChar == null)
		{
			DebugUtility._0024VDb("CheckManualActionCtxOpen no actor for actorId:{0}", p2);
			p3 = 1009;
			return false;
		}
		if (m_currInTurnTeam._0024vHA() != battleActorChar._0024bGC())
		{
			DebugUtility._0024VDb("CheckManualActionCtxOpen error cur team:{0}, actor:{1}, teamId:{2}", m_currInTurnTeam._0024vHA(), p2, battleActorChar._0024bGC());
			p3 = 1009;
			return false;
		}
		if (battleActorChar._0024cGC()._0024ZHA() && !battleActorChar._0024IkC())
		{
			DebugUtility._0024VDb("CheckManualActionCtxOpen actorId:{0} is not force action", p2);
			p3 = 1009;
			return false;
		}
		if (!battleActorChar._0024oKC())
		{
			DebugUtility._0024VDb("CheckManualActionCtxOpen actorId:{0} ManualActionCtxOpen failed", p2);
			p3 = 1009;
			return false;
		}
		p3 = 0;
		return true;
	}

	public bool _0024LAd(ControllerId p1, int p2)
	{
		if (!_0024lAd(p1, p2, out var p3))
		{
			DebugUtility._0024VDb("ManualActionCtxOpen error: {0}", p3);
			return false;
		}
		if (m_currManualActionCtxActor != null && m_currManualActionCtxActor._0024wgC() != p2)
		{
			DebugUtility._0024VDb("ManualActionCtxOpen switch actor, cancel old context. controllerId:{0} oldActorId:{1} oldCurrGrid:{2} oldOrgGrid:{3} newActorId:{4}", p1, m_currManualActionCtxActor._0024wgC(), m_currManualActionCtxActor._0024oGC(), m_currManualActionCtxActor._0024OGC(), p2);
			if (!m_currManualActionCtxActor._0024OKC())
			{
				DebugUtility._0024WDb("ManualActionCtxOpen cancel old context failed. controllerId:{0} oldActorId:{1} newActorId:{2}", p1, m_currManualActionCtxActor._0024wgC(), p2);
			}
			m_currManualActionCtxActor = null;
		}
		BattleActorChar currManualActionCtxActor = (BattleActorChar)m_compActorContainer._0024OVC(p2);
		m_currManualActionCtxActor = currManualActionCtxActor;
		return true;
	}

	public bool _0024mAd(ControllerId p1, int p2)
	{
		if (!(m_compActorContainer._0024OVC(p2) is BattleActorChar battleActorChar))
		{
			return false;
		}
		if (!_0024hrA(p1, battleActorChar))
		{
			return false;
		}
		if (!battleActorChar._0024OKC())
		{
			return false;
		}
		m_currManualActionCtxActor = null;
		return true;
	}

	public bool _0024MAd(ControllerId p1, int p2, Grid2D p3)
	{
		BattleActorChar battleActorChar = (BattleActorChar)m_compActorContainer._0024OVC(p2);
		if (battleActorChar == null)
		{
			return false;
		}
		if (!_0024hrA(p1, battleActorChar))
		{
			return false;
		}
		if (!battleActorChar._0024pKC(p3))
		{
			return false;
		}
		m_currManualActionCtxActor = battleActorChar;
		return true;
	}

	public bool _0024nAd(ControllerId p1, int p2, int p3, Grid2D p4, Grid2D p5, Grid2D p6, out int p7, List<int> p8 = null, bool p9 = false)
	{
		BattleActorChar battleActorChar = (BattleActorChar)m_compActorContainer._0024OVC(p2);
		if (battleActorChar == null)
		{
			p7 = 1026;
			return false;
		}
		if (!_0024hrA(p1, battleActorChar))
		{
			p7 = 1009;
			return false;
		}
		if (!battleActorChar._0024PKC(p3, p4, p5, p6, out p7, p8, p9))
		{
			return false;
		}
		m_currManualActionCtxActor = null;
		return true;
	}

	public bool _0024NAd(ControllerId p1, int p2, Grid2D p3, out int p4)
	{
		return _0024oAd(p1, p2, p3, p4: false, out p4);
	}

	public bool _0024oAd(ControllerId p1, int p2, Grid2D p3, bool p4, out int p5)
	{
		BattleActorChar battleActorChar = (BattleActorChar)m_compActorContainer._0024OVC(p2);
		if (battleActorChar == null)
		{
			p5 = 1026;
			return false;
		}
		if (!_0024hrA(p1, battleActorChar))
		{
			p5 = 1009;
			return false;
		}
		if (!battleActorChar._0024qKC(p3, p4, out p5))
		{
			return false;
		}
		m_currManualActionCtxActor = null;
		p5 = 0;
		return true;
	}

	public bool _0024OAd(ControllerId p1, int p2, int p3, Grid2D p4, Grid2D p5, out int p6)
	{
		BattleActorChar battleActorChar = (BattleActorChar)m_compActorContainer._0024OVC(p2);
		if (battleActorChar == null)
		{
			p6 = 1026;
			return false;
		}
		if (!_0024hrA(p1, battleActorChar))
		{
			p6 = 1009;
			return false;
		}
		if (!battleActorChar._0024gJC())
		{
			p6 = 1090;
			return false;
		}
		if (m_currInTurnTeam != null)
		{
			m_currInTurnTeam._0024niA();
		}
		if (!battleActorChar._0024QKC(p3, p4, p5, out p6))
		{
			return false;
		}
		m_currManualActionCtxActor = null;
		return true;
	}

	public bool _0024pAd(ControllerId p1, out int p2)
	{
		foreach (BattleActorBase item in m_compActorContainer._0024nVC(p1)._0024yHA())
		{
			if (item is BattleActorChar battleActorChar && !battleActorChar._0024HJC() && battleActorChar._0024dGC() && !battleActorChar._0024RKC(battleActorChar._0024GGC(), out p2))
			{
				DebugUtility._0024wDb("ManualActionCtxMakeCompleteTeamTurn controllerId:{0} failed to wait actor:{1}, code:{2}", p1, battleActorChar._0024wgC(), p2);
			}
		}
		p2 = 0;
		return true;
	}

	public void _0024PAd(ControllerId p1, bool p2)
	{
		foreach (BattleTeamBase item in m_compActorContainer._0024NVC(p1))
		{
			if (item is BattleTeamPlayer p3)
			{
				_0024arA(p3, p2);
			}
		}
	}

	public bool _0024qAd(ControllerId p1, int p2, Grid2D p3, out int p4)
	{
		if (!_0024hrA(p1, null))
		{
			p4 = 1009;
			return false;
		}
		if (!_0024zQA(p1, p2, p3, out p4))
		{
			DebugUtility._0024WDb("CheckManualActionCtxMakeSummonHuanShou fail, code:{0}", p4);
			return false;
		}
		_0024ZQA(p1, p2, p3);
		return true;
	}

	private bool _0024zQA(ControllerId p1, int p2, Grid2D p3, out int p4)
	{
		DebugUtility._0024VDb("CheckManualActionCtxMakeSummonHuanShou controllerId={0} huanShouId={1} pos={2}", p1, p2, p3);
		if (m_state != BattleFightState.InCampAction)
		{
			p4 = 1106;
			return false;
		}
		if (m_currManualActionCtxActor != null && !_0024mAd(p1, m_currManualActionCtxActor._0024wgC()))
		{
			p4 = 1107;
			return false;
		}
		if (m_currInTurnTeam._0024ZHA())
		{
			p4 = 1108;
			return false;
		}
		if (_0024Bad())
		{
			p4 = 1056;
			return false;
		}
		if (!m_currInTurnTeam._0024NiA())
		{
			p4 = 1021;
			return false;
		}
		if (!_0024Lad(p1, p2, p3, out p4))
		{
			return false;
		}
		p4 = 0;
		return true;
	}

	private void _0024ZQA(ControllerId p1, int p2, Grid2D p3)
	{
		BattleTeamBase battleTeamBase = m_compActorContainer._0024nVC(p1);
		FightCmd fightCmd = new FightCmd
		{
			m_cmdType = FightCmdType.SummonHuanShou,
			m_param1 = battleTeamBase._0024vHA(),
			m_param2 = p2,
			m_param3 = p3._0024eFb()
		};
		IBattleActorEnv battleActorEnv = m_owner as IBattleActorEnv;
		fightCmd.m_extraInfo.m_curTurn = battleActorEnv._0024jad();
		fightCmd.m_extraInfo.m_battleTeamType = battleTeamBase._0024VHA();
		battleActorEnv._0024WEd(battleTeamBase._0024vHA(), fightCmd);
	}

	public virtual bool _0024ZZC(ControllerId p1, int p2, int p3, Grid2D p4, Grid2D p5, out int p6)
	{
		p6 = 13851;
		return false;
	}

	public virtual bool _0024aad(ControllerId p1, int p2, out int p3)
	{
		p3 = 13851;
		return false;
	}

	public virtual bool _0024Aad(ControllerId p1, int p2, Grid2D p3, Grid2D p4, out int p5)
	{
		p5 = 13851;
		return false;
	}

	public virtual bool _0024bad(ControllerId p1, int p2, out int p3)
	{
		p3 = 13851;
		return false;
	}

	public virtual bool _0024cad(ControllerId p1, Grid2D p2, Grid2D p3, int p4, out int p5)
	{
		p5 = 13851;
		return false;
	}

	public void _0024arA(BattleTeamPlayer p1, bool p2)
	{
		if (p2)
		{
			p1._0024ZIA();
			m_compRecord._0024YBd().m_controlTypes.set_Item((int)p1._0024CiA(), BattleControlType.BattleControlType_Trusteeship);
		}
		else
		{
			p1._0024ajA();
			m_compRecord._0024YBd().m_controlTypes.set_Item((int)p1._0024CiA(), BattleControlType.BattleControlType_Manual);
		}
		if (EventOnTeamTrusteeshipStatusChange != null)
		{
			EventOnTeamTrusteeshipStatusChange(p1);
		}
	}

	private bool _0024QAd(int p1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = m_compBasicCtx._0024yeC();
		if (configDataBattleSceneInfo.Maps == null || p1 < 0 || p1 >= configDataBattleSceneInfo.Maps.Count)
		{
			return false;
		}
		if (p1 == _0024eu)
		{
			return false;
		}
		_0024eu = p1;
		int num = configDataBattleSceneInfo.Maps.get_Item(p1);
		ConfigDataBattleMapResInfo configDataBattleMapResInfo = ConfigDataLoader.Instance.GetConfigDataBattleMapResInfo(num);
		if (configDataBattleMapResInfo == null)
		{
			return false;
		}
		int battleMapId = configDataBattleMapResInfo.BattleMapId;
		m_compActorContainer._0024TVC(num);
		m_compMap._0024TfC(battleMapId);
		m_compActorContainer._0024uVC(num);
		_0024ArA(battleMapId);
		_0024Yad();
		_0024aAd();
		_0024BAd();
		m_compProcessQueue._0024ibb(p1, num);
		return true;
	}

	bool IBattleCompFightBase._0024uBd(int p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $QAd
		return this._0024QAd(p1);
	}

	private void _0024ArA(int p1)
	{
		if (_0024Du != null)
		{
			_0024Du(p1);
		}
	}

	private void _0024rAd(IBattleMapChangeObserver p1)
	{
		_0024a += p1._0024YfC;
	}

	void IBattleCompFightBase._0024UBd(IBattleMapChangeObserver p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rAd
		this._0024rAd(p1);
	}

	private void _0024RAd(IBattleMapChangeObserver p1)
	{
		_0024a -= p1._0024YfC;
	}

	void IBattleCompFightBase._0024vBd(IBattleMapChangeObserver p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $RAd
		this._0024RAd(p1);
	}

	protected virtual IEnumerator _0024sAd()
	{
		_0024tAd();
		_0024jrA();
		yield return null;
		yield return _0024SAd(p1: true);
	}

	protected virtual IEnumerator _0024SAd(bool p1 = false)
	{
		_0024kZC();
		m_state = BattleFightState.BattleTurnStarting;
		m_isWaitForViewProcessEnd = true;
		m_battleTurnStartTime = m_currTime;
		if (!p1)
		{
			m_battleTurnCount++;
		}
		_0024pQA();
		if (_0024YT != null)
		{
			_0024YT(m_isWaitForViewProcessEnd);
		}
		yield return null;
	}

	protected virtual void _0024tAd()
	{
		m_compProcessQueue._0024LAb();
		_0024HrA((BattleTeamBase p1) =>
		{
			p1._0024KiA();
		});
		m_compProcessQueue._0024mAb();
		m_compProcessQueue._0024REC();
		_0024Yad();
		_0024AAd(null, null);
		_0024BAd();
		DebugUtility._0024VDb("Init4BattleStart, turn count:{0}", _0024jad());
	}

	protected virtual void _0024dad(BattleCamp p1)
	{
		_0024HrA((BattleTeamBase battleTeamBase) =>
		{
			if (battleTeamBase._0024ciA() == p1)
			{
				_0024wzC(battleTeamBase);
			}
		});
	}

	protected void _0024brA()
	{
		_0024HrA((BattleTeamBase p1) =>
		{
			p1._0024svC();
		});
	}

	protected virtual void _0024kZC()
	{
		_0024rad().CurStage = BattleActionStage.BattleTurnStart;
		_0024HrA((BattleTeamBase p1) =>
		{
			p1._0024LiA();
		});
		foreach (BattleActorBase item in m_compActorContainer._0024tVC())
		{
			item._0024CFC();
		}
		_0024tad()?._0024QBA();
		_0024HrA((BattleTeamBase p1) =>
		{
			p1._0024miA();
		});
		_0024Yad();
		m_currInTurnTeam = null;
		DebugUtility._0024VDb("OnBattleTurnStart, turn count:{0}, sessionId:{1}, randomSeed:{2}, lastResult:{3}", _0024jad(), _0024qQA(), m_compBasicCtx._0024CEC(), m_compBasicCtx._0024AEC());
		if (BattleLogSetting._0024JEb())
		{
			_0024CAd(this._0024IzA());
		}
		_0024WQA();
	}

	protected virtual IEnumerator _0024UzC()
	{
		_0024JrA(m_battleTurnCount);
		yield return null;
	}

	protected virtual void _0024TAd(BattleTeamBase p1)
	{
		m_state = BattleFightState.TeamTurnStarting;
		m_isWaitForViewProcessEnd = true;
		m_currInTurnTeam = p1;
		if (EventOnTeamTurnStarting != null)
		{
			EventOnTeamTurnStarting(m_currInTurnTeam, BattleTeamType.TeamC, m_isWaitForViewProcessEnd);
		}
	}

	protected virtual void _0024uAd()
	{
		m_state = BattleFightState.BattleTurnEnding;
		m_isWaitForViewProcessEnd = true;
		m_compActorContainer._0024RVC(p1: true, (BattleActorChar p1) =>
		{
			p1._0024YjC();
		});
		if (_0024zT != null)
		{
			_0024zT(m_isWaitForViewProcessEnd);
		}
	}

	protected virtual IEnumerator _0024UAd()
	{
		_0024rad().CurStage = BattleActionStage.BattleTurnEnd;
		_0024HrA((BattleTeamBase p1) =>
		{
			p1._0024MiA();
		});
		yield return null;
		BattleActorEnclosureBuf battleActorEnclosureBuf = _0024tad();
		if (battleActorEnclosureBuf != null)
		{
			battleActorEnclosureBuf._0024rBA();
			yield return null;
		}
		DebugUtility._0024VDb("OnBattleTurnEndingEnd, turn count:{0}, sessionId:{1}, randomSeed:{2}, lastResult:{3}", _0024jad(), _0024qQA(), m_compBasicCtx._0024CEC(), m_compBasicCtx._0024AEC());
		_0024krA(m_battleTurnCount);
		yield return null;
		if (m_battleCompReferee._0024mbd())
		{
			m_state = BattleFightState.BattleEnding;
		}
		else
		{
			yield return _0024SAd();
		}
	}

	public bool _0024BrA()
	{
		if (m_state == BattleFightState.Inited)
		{
			return false;
		}
		if (m_battleCompReferee._0024mbd() && !_0024bu)
		{
			_0024bu = true;
			_0024WzC();
			return true;
		}
		return false;
	}

	public virtual void _0024WzC()
	{
		if (m_battleCompReferee._0024Mbd() == BattleTeamType.TeamA)
		{
			_0024KrA();
		}
		else
		{
			_0024lrA();
		}
	}

	protected IEnumerator _0024crA()
	{
		m_isWaitForViewProcessEnd = true;
		BattleRecord battleRecord = m_compRecord._0024YBd();
		battleRecord.m_winTeam = m_battleCompReferee._0024Mbd();
		_0024CrA();
		battleRecord.m_star = m_starCount;
		battleRecord.m_battleTurnCount = m_battleTurnCount;
		if (_0024ZT != null)
		{
			_0024ZT(m_compRecord._0024YBd(), m_isWaitForViewProcessEnd);
		}
		yield return null;
		_0024HZC(m_battleCompReferee._0024Mbd());
		yield return null;
	}

	protected virtual void _0024HZC(BattleTeamType? p1)
	{
		m_state = BattleFightState.BattleEnd;
		if (_0024au != null)
		{
			_0024au(m_compRecord._0024YBd());
		}
	}

	protected void _0024CrA()
	{
		if (m_compBasicCtx._0024yeC().IsNeedStarStat && m_battleCompReferee._0024Mbd() == BattleTeamType.TeamA)
		{
			m_starCount++;
			m_starGainedMask |= 1;
			if (m_battleTurnCount < m_compBasicCtx._0024yeC().StarTurnMax)
			{
				m_starCount++;
				m_starGainedMask |= 2;
			}
			if (m_owner._0024Bed()._0024thd(BattleTeamType.TeamA, p2: false, p3: false) <= m_compBasicCtx._0024yeC().StarDeadMax)
			{
				m_starCount++;
				m_starGainedMask |= 4;
			}
		}
	}

	protected virtual void _0024wzC(BattleTeamBase p1)
	{
		p1._0024RvC();
	}

	protected virtual void _0024vAd(BattleTeamBase p1)
	{
		p1._0024svC();
	}

	protected bool _0024drA()
	{
		if (m_fightCmdQueue.Count == 0)
		{
			return false;
		}
		FightCmd fightCmd = m_fightCmdQueue.Peek();
		switch (fightCmd.m_cmdType)
		{
		case FightCmdType.GiveUp:
			return _0024frA(fightCmd);
		case FightCmdType.SummonHuanShou:
			return _0024grA(fightCmd);
		case FightCmdType.EndTurn:
			return _0024Dad(fightCmd);
		case FightCmdType.PlayCard:
			return _0024ead(fightCmd);
		case FightCmdType.CastMonsterRefinerSpell:
			return _0024Ead(fightCmd);
		case FightCmdType.GMCmd:
			return _0024MrA(fightCmd);
		default:
		{
			BattleActorChar battleActorChar = _0024erA(fightCmd);
			DebugUtility._0024VDb($"TickFightCmd ExecFightCmd cmd={fightCmd}, m_fightStep:{m_fightStep}");
			bool flag = battleActorChar._0024fkC(fightCmd);
			if (!flag)
			{
				string message = $"TickFightCmd Error cmd:{fightCmd}";
				DebugUtility._0024WDb("TickFightCmd Error cmd:{0}", fightCmd);
				if (!BattleAutoCastSkillManager.IsInAutoPlaying())
				{
					throw new Exception(message);
				}
			}
			_0024ErA(fightCmd);
			if (battleActorChar._0024cGC() is BattleTeamPlayer)
			{
				_0024hZC();
				m_playerTeamInputDelayTime = _0024KZC();
			}
			else
			{
				m_playerTeamInputDelayTime += _0024KZC();
			}
			return flag;
		}
		}
	}

	protected virtual uint _0024KZC()
	{
		return (uint)(ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_MockActorActionTimeOut) * 1000);
	}

	protected void _0024DrA(FightCmd p1)
	{
		BattleActorChar obj = m_compActorContainer._0024OVC(p1.m_actorId) as BattleActorChar;
		if (obj == null)
		{
			string text = $"Cmd Exec Actor is null actorId:{p1.m_actorId} battleSceneId:{m_compBasicCtx._0024yeC().ID} cmd:{p1}";
			DebugUtility._0024WDb(text);
			throw new Exception(text);
		}
		BattleTeamBase battleTeamBase = obj._0024cGC();
		if (battleTeamBase._0024vHA() != m_currInTurnTeam._0024vHA())
		{
			string text2 = $"Cmd Exec inputSrcTeam:{battleTeamBase} != curInTurnTeam:{m_currInTurnTeam._0024vHA()} cmd:{p1}";
			DebugUtility._0024WDb(text2);
			throw new Exception(text2);
		}
	}

	protected BattleActorChar _0024erA(FightCmd p1)
	{
		_0024DrA(p1);
		m_fightCmdQueue.Dequeue();
		BattleActorChar battleActorChar = (m_curActionActor = m_compActorContainer._0024OVC(p1.m_actorId) as BattleActorChar);
		if (battleActorChar != null)
		{
			battleActorChar._0024EIC();
			if (battleActorChar._0024eIC())
			{
				BattleActorBase battleActorBase = battleActorChar._0024cGC()._0024YHA();
				if (battleActorBase != null && battleActorBase != battleActorChar && battleActorBase._0024vHC())
				{
					DebugUtility._0024wDb("PreExecFightCmd wrong actor, actor:{0} IsInForceWeakAction, actor:{1} IsCanAction", battleActorChar._0024wgC(), battleActorBase._0024wgC());
				}
			}
		}
		return battleActorChar;
	}

	protected void _0024ErA(FightCmd p1)
	{
		m_compRecord._0024zBd(p1);
		m_fightStep++;
		_0024OQA(p1: false);
	}

	private bool _0024frA(FightCmd p1)
	{
		m_fightCmdQueue.Dequeue();
		_0024FrA(p1);
		m_compRecord._0024zBd(p1);
		return true;
	}

	public void _0024FrA(FightCmd p1)
	{
		ControllerId param = (ControllerId)p1.m_param1;
		m_battleCompReferee._0024obd(param, (GiveUpType)p1.m_param2, p3: false);
	}

	private bool _0024grA(FightCmd p1)
	{
		int param = p1.m_param1;
		if (param != m_currInTurnTeam._0024vHA())
		{
			string text = $"ProcessCmdSummonHuanShou inputSrcTeamId:{param} != curInTurnTeam:{m_currInTurnTeam._0024vHA()} cmd:{p1}";
			DebugUtility._0024WDb(text);
			throw new Exception(text);
		}
		m_fightCmdQueue.Dequeue();
		bool result = _0024GrA(p1, out var p2);
		_0024ErA(p1);
		if (p2 != null)
		{
			m_compProcessQueue._0024dAb(p2, 0, 0);
		}
		return result;
	}

	private bool _0024GrA(FightCmd p1, out BattleActorBase p2)
	{
		p2 = null;
		IBattleActorEnv battleActorEnv = m_owner as IBattleActorEnv;
		if (BattleLogSetting._0024JEb())
		{
			battleActorEnv._0024nfd(battleActorEnv._0024QVC()._0024fzA(p2: true));
			battleActorEnv._0024nfd(battleActorEnv._0024Kfd(), p2: true);
			battleActorEnv._0024nfd(p1._0024hzA());
		}
		BattleTeamBase battleTeamBase = m_compActorContainer._0024MVC(p1.m_param1);
		int param = p1.m_param2;
		Grid2D p3 = new Grid2D(p1.m_param3);
		if (!_0024Lad(battleTeamBase._0024CiA(), param, p3, out var p4))
		{
			DebugUtility._0024WDb("ExecSummonHuanShouCmd error:{0}", p4);
			return false;
		}
		battleActorEnv._0024hAb();
		battleActorEnv._0024tAb(null, ProcessType.ProcessType_SummonOnceStart);
		bool flag = _0024GAd(param, battleTeamBase, p3, out p2, out p4);
		if (flag)
		{
			battleActorEnv._0024QAb(null, p2);
			p2._0024EjC(p2 as BattleActorChar);
		}
		else
		{
			DebugUtility._0024WDb("SummonHuanShou error:{0}", p4);
		}
		battleActorEnv._0024tAb(null, ProcessType.ProcessType_SummonOnceEnd);
		battleActorEnv._0024hAb();
		battleActorEnv._0024Ngd();
		battleActorEnv._0024mfd();
		if (BattleLogSetting._0024JEb())
		{
			battleActorEnv._0024nfd(battleActorEnv._0024QVC()._0024fzA(p2: false));
		}
		return flag;
	}

	protected virtual bool _0024Dad(FightCmd p1)
	{
		DebugUtility._0024WDb("not support PlayCard cmd");
		return false;
	}

	protected virtual bool _0024ead(FightCmd p1)
	{
		DebugUtility._0024WDb("not support PlayCard cmd");
		return false;
	}

	protected virtual bool _0024Ead(FightCmd p1)
	{
		DebugUtility._0024WDb("not support CastMonsterRefinerSpell cmd");
		return false;
	}

	protected virtual void _0024hZC()
	{
		m_playerTeamInputDuration = 0u;
	}

	public void _0024nsC(BattleActorBase p1, List<ActionProcess> p2)
	{
		m_compProcessQueue._0024rEC(p2);
	}

	private void _0024VAd(IEnumerator p1)
	{
		m_corutineHelper.StartCorutine(p1);
	}

	void IBattleCompFightBase._0024RBd(IEnumerator p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $VAd
		this._0024VAd(p1);
	}

	protected bool _0024hrA(ControllerId p1, BattleActorBase p2)
	{
		if (m_currInTurnTeam == null || m_currInTurnTeam._0024CiA() != p1)
		{
			return false;
		}
		if (p2 != null && p2._0024cGC() != m_currInTurnTeam)
		{
			return false;
		}
		return true;
	}

	protected void _0024HrA(Action<BattleTeamBase> p1)
	{
		List<BattleTeamBase> list = m_compActorContainer._0024kVC();
		ListUsePool<BattleTeamBase> listUsePool = _0024Cu._0024Jf(list.Count);
		if (listUsePool == null)
		{
			return;
		}
		listUsePool.AddRange(list);
		foreach (BattleTeamBase item in listUsePool)
		{
			p1(item);
		}
		listUsePool._0024if();
	}

	public virtual void _0024fad(BattleEvent p1)
	{
	}

	public void _0024wAd(BattleEvent p1)
	{
		if (m_compEventPipe != null)
		{
			_0024aYA(p1);
		}
	}

	private void _0024jrA()
	{
		BattleEventOnBattleStart p = new BattleEventOnBattleStart();
		_0024aYA(p);
	}

	protected void _0024JrA(int p1)
	{
		BattleEventOnBattleTurnStart p2 = new BattleEventOnBattleTurnStart(p1);
		_0024aYA(p2);
	}

	protected void _0024krA(int p1)
	{
		BattleEventOnBattleTurnEnd p2 = new BattleEventOnBattleTurnEnd(p1);
		_0024aYA(p2);
	}

	protected void _0024KrA()
	{
		BattleEventOnWin p = new BattleEventOnWin();
		_0024aYA(p);
	}

	protected void _0024lrA()
	{
		BattleEventOnLose p = new BattleEventOnLose();
		_0024aYA(p);
	}

	private void _0024LrA(BattleActorChar p1)
	{
		BattleEventOnActorActionExec p2 = new BattleEventOnActorActionExec(p1);
		_0024aYA(p2);
	}

	private void _0024mrA(BattleActorChar p1)
	{
		BattleEventOnActorActionEnd p2 = new BattleEventOnActorActionEnd(p1);
		_0024aYA(p2);
	}

	public bool _0024WAd(ControllerId p1, string p2, out int p3)
	{
		BattleTeamBase battleTeamBase = m_compActorContainer._0024LVC(p1);
		if (m_currInTurnTeam == null || m_currInTurnTeam != battleTeamBase)
		{
			p3 = 1009;
			return false;
		}
		if (m_state != BattleFightState.InCampAction)
		{
			p3 = 1106;
			return false;
		}
		if (!_0024UrA(p2))
		{
			p3 = 4000;
			return false;
		}
		if (_0024Bad())
		{
			p3 = 1056;
			return false;
		}
		if (m_owner._0024aed()._0024iGd())
		{
			p3 = 1009;
			return false;
		}
		FightCmd p4 = FightCmdGenerator._0024Rib(p2, battleTeamBase._0024VHA(), _0024jad());
		_0024JAd(p4);
		p3 = 0;
		return true;
	}

	private bool _0024MrA(FightCmd p1)
	{
		DebugUtility._0024VDb("ProcessGmCmd, cmd:{0}, m_fightStep:{1}", p1, m_fightStep);
		m_fightCmdQueue.Dequeue();
		IBattleActorEnv battleActorEnv = m_owner as IBattleActorEnv;
		if (BattleLogSetting._0024JEb())
		{
			battleActorEnv._0024nfd(battleActorEnv._0024QVC()._0024fzA(p2: true));
			battleActorEnv._0024nfd(battleActorEnv._0024Kfd(), p2: true);
			battleActorEnv._0024nfd(p1._0024hzA());
		}
		_0024nrA(p1.m_strParam);
		if (BattleLogSetting._0024JEb())
		{
			battleActorEnv._0024nfd(battleActorEnv._0024QVC()._0024fzA(p2: false));
		}
		_0024ErA(p1);
		m_owner._0024sDd()._0024REC();
		return true;
	}

	private void _0024nrA(string p1)
	{
		if (!_0024UrA(p1))
		{
			DebugUtility._0024WDb("DoProcessGmCmd parse error, cmd:{0}", p1);
			return;
		}
		int p2 = 0;
		switch (m_command)
		{
		case "summon":
			_0024NrA(out p2);
			break;
		case "summonfacilitie":
			_0024orA(out p2);
			break;
		case "summongroundbuf":
			_0024OrA(out p2);
			break;
		case "summongroundbufall":
			_0024prA(out p2);
			break;
		case "kill":
			_0024PrA(out p2);
			break;
		case "attachbuf":
			_0024qrA(out p2);
			break;
		case "attachbufbycamp":
			_0024QrA(out p2);
			break;
		case "setactorhp":
			_0024rrA(out p2);
			break;
		case "setactorhppercent":
			_0024RrA(out p2);
			break;
		case "setactorshieldhp":
			_0024srA(out p2);
			break;
		case "putcardintohand":
			_0024Fad(out p2);
			break;
		case "setmaxmana":
			_0024gad(out p2);
			break;
		case "setcurmana":
			_0024Gad(out p2);
			break;
		case "changemaralepoint":
			_0024trA(out p2);
			break;
		case "ctriditionalstyleselectbuf":
			_0024TrA(out p2);
			break;
		case "setextraactiontimesofeachturnforeachactor":
			_0024urA(out p2);
			break;
		case "setactioncommandcountlimit":
			_0024ARA(out p2);
			break;
		default:
			DebugUtility._0024WDb("DoProcessGmCmd not support cmd error, cmd:{0}", m_command);
			break;
		}
		if (p2 != 0)
		{
			DebugUtility._0024WDb("DoProcessGmCmd exec error, cmd:{0}, errCode={1}", p1, p2);
		}
	}

	private void _0024NrA(out int p1)
	{
		int p2 = _0024vrA(0);
		int p3 = _0024vrA(1);
		int p4 = _0024vrA(2);
		int p5 = _0024vrA(3, 1);
		int num = _0024vrA(4, 0);
		if (_0024dAd(p2, (num > 0) ? num : m_compBasicCtx._0024yeC().DefaultNpcLevel, 0, p5, 0, p3, p4, null, out var p6, out p1))
		{
			_0024Yad();
			_0024aAd();
			m_compProcessQueue._0024QAb(null, p6);
			m_compProcessQueue._0024hAb();
			m_compProcessQueue._0024REC();
		}
	}

	private void _0024orA(out int p1)
	{
		int p2 = _0024vrA(0);
		int p3 = _0024vrA(1);
		int p4 = _0024vrA(2);
		int p5 = _0024vrA(3, 1);
		int p6 = _0024vrA(4, 0);
		if (_0024EAd(p2, 0, 10000, 7, p5, p3, p4, p6, out var p7, out p1, null))
		{
			_0024Yad();
			_0024aAd();
			m_compProcessQueue._0024QAb(null, p7);
			m_compProcessQueue._0024hAb();
			m_compProcessQueue._0024REC();
		}
	}

	private void _0024OrA(out int p1)
	{
		int p2 = _0024vrA(0);
		int p3 = _0024vrA(1);
		int p4 = _0024vrA(2);
		int p5 = _0024vrA(3, 1);
		int p6 = _0024vrA(4, 0);
		if (_0024fAd(p2, 7, p5, p3, p4, p6, out var p7, out p1, null))
		{
			_0024Yad();
			_0024aAd();
			m_compProcessQueue._0024QAb(null, p7);
			m_compProcessQueue._0024hAb();
			m_compProcessQueue._0024REC();
		}
	}

	private void _0024prA(out int p1)
	{
		p1 = 4000;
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
		int num = _0024vrA(0);
		int p2 = _0024vrA(1, 1);
		int p3 = _0024vrA(2, 0);
		ConfigDataGroundBufInfo configDataGroundBufInfo = ConfigDataLoader.Instance.GetConfigDataGroundBufInfo(num);
		if (configDataGroundBufInfo == null || ConfigDataLoader.Instance.GetConfigDataCharacterInfo(configDataGroundBufInfo.CharacterID) == null)
		{
			return;
		}
		int num2 = 0;
		int num3 = 0;
		foreach (BattleGrid item in m_compMap._0024yEC())
		{
			Grid2D grid2D = item._0024DH();
			if (!_0024fAd(num, 7, p2, grid2D.m_x, grid2D.m_y, p3, out var p4, out p1, null))
			{
				num3++;
				continue;
			}
			m_compProcessQueue._0024QAb(null, p4);
			m_compProcessQueue._0024hAb();
			num2++;
		}
		if (num2 > 0)
		{
			_0024Yad();
			_0024aAd();
			m_compProcessQueue._0024REC();
		}
		DebugUtility._0024VDb("GMSummonGroundBufAll groundBufId:{0}, summoned:{1}, skipped:{2}", num, num2, num3);
		p1 = 0;
	}

	private void _0024PrA(out int p1)
	{
		int p2 = _0024vrA(0);
		int p3 = _0024vrA(1);
		BattleGrid battleGrid = m_compMap._0024VEC(p2, p3);
		if (battleGrid == null)
		{
			p1 = 1031;
			return;
		}
		BattleActorChar battleActorChar = battleGrid._0024JH();
		if (battleActorChar == null)
		{
			p1 = 1031;
			return;
		}
		battleActorChar._0024lkC();
		_0024Yad();
		_0024aAd();
		p1 = 0;
	}

	private void _0024qrA(out int p1)
	{
		int p2 = _0024vrA(0);
		int p3 = _0024vrA(1);
		int p4 = _0024vrA(2);
		int p5 = _0024vrA(3, -1);
		int p6 = _0024vrA(4, 1);
		BattleGrid battleGrid = m_compMap._0024VEC(p2, p3);
		if (battleGrid == null)
		{
			p1 = 1031;
			return;
		}
		BattleActorChar battleActorChar = battleGrid._0024JH();
		if (battleActorChar == null)
		{
			battleActorChar = battleGrid._0024oH();
			if (battleActorChar == null)
			{
				p1 = 1031;
				return;
			}
		}
		battleActorChar._0024AHC(p4, p6, p5, BufSrcType.GM, battleActorChar, null, null, null);
		p1 = 0;
		m_compProcessQueue._0024hAb();
	}

	private void _0024QrA(out int p1)
	{
		BattleCamp battleCamp = (BattleCamp)_0024vrA(0);
		int p2 = _0024vrA(1);
		int p3 = _0024vrA(2, -1);
		int p4 = _0024vrA(3, 1);
		if (!Enum.IsDefined(typeof(BattleCamp), battleCamp) || battleCamp == BattleCamp.Invalid)
		{
			p1 = 1031;
			return;
		}
		foreach (BattleTeamBase item in m_compActorContainer._0024kVC())
		{
			if (battleCamp != BattleCamp.All && item._0024ciA() != battleCamp)
			{
				continue;
			}
			foreach (BattleActorBase item2 in new List<BattleActorBase>(item._0024yHA()))
			{
				if (item2 is BattleActorChar battleActorChar)
				{
					battleActorChar._0024AHC(p2, p4, p3, BufSrcType.GM, battleActorChar, null, null, null);
				}
			}
		}
		p1 = 0;
		m_compProcessQueue._0024hAb();
	}

	private void _0024rrA(out int p1)
	{
		int p2 = _0024vrA(0);
		int p3 = _0024vrA(1);
		int num = _0024vrA(2);
		BattleGrid battleGrid = m_compMap._0024VEC(p2, p3);
		if (battleGrid == null)
		{
			p1 = 1031;
			return;
		}
		BattleActorChar battleActorChar = battleGrid._0024JH();
		if (battleActorChar == null)
		{
			p1 = 1031;
			return;
		}
		int currHp = battleActorChar.GetCurrHp();
		if (num <= 0)
		{
			num = 1;
		}
		else if (num > battleActorChar._0024UGC())
		{
			num = battleActorChar._0024UGC();
		}
		_0024SrA(num, currHp, battleActorChar);
		p1 = 0;
	}

	private void _0024RrA(out int p1)
	{
		int p2 = _0024vrA(0);
		int p3 = _0024vrA(1);
		int num = _0024vrA(2);
		BattleGrid battleGrid = m_compMap._0024VEC(p2, p3);
		if (battleGrid == null)
		{
			p1 = 1031;
			return;
		}
		BattleActorChar battleActorChar = battleGrid._0024JH();
		if (battleActorChar == null)
		{
			p1 = 1031;
			return;
		}
		int currHp = battleActorChar.GetCurrHp();
		if (num <= 0)
		{
			num = 1;
		}
		else if (num > 100)
		{
			num = 100;
		}
		int p4 = (int)(long)Fix64.Floor(new Fix64(battleActorChar._0024UGC()) * new Fix64(num) / Formula.Fix64_100);
		_0024SrA(p4, currHp, battleActorChar);
		p1 = 0;
	}

	private void _0024srA(out int p1)
	{
		int p2 = _0024vrA(0);
		int p3 = _0024vrA(1);
		int num = _0024vrA(2);
		BattleGrid battleGrid = m_compMap._0024VEC(p2, p3);
		if (battleGrid == null)
		{
			p1 = 1031;
			return;
		}
		BattleActorChar battleActorChar = battleGrid._0024JH();
		if (battleActorChar == null)
		{
			p1 = 1031;
			return;
		}
		int num2 = battleActorChar._0024wGC();
		if (num <= 0)
		{
			num = 1;
		}
		else if (num > battleActorChar._0024xkC())
		{
			num = battleActorChar._0024xkC();
		}
		battleActorChar._0024WkC(num);
		if (num > num2)
		{
			HealInfo healInfo = new HealInfo();
			healInfo.m_destActor = battleActorChar;
			healInfo.m_srcActor = battleActorChar;
			healInfo.m_shieldHeal = num - num2;
			healInfo.m_showShieldHeal = num - num2;
			healInfo.m_isHealSelf = true;
			m_compProcessQueue._0024BAb(battleActorChar, healInfo, 0, 0);
		}
		else
		{
			int num3 = num2 - num;
			DamageInfo p4 = new DamageInfo(null, battleActorChar, DamageInfo.DamageType.Absolute, ActorSign.ActorSign_None, 0, num3, 0, num3, p9: false, p10: false, p11: false, null, 0, DamageSourceInfo.None);
			m_compProcessQueue._0024yab(battleActorChar, p4, 0, 0);
		}
		p1 = 0;
	}

	private void _0024SrA(int p1, int p2, BattleActorChar p3)
	{
		((IBattleActorUnsfae)p3)._0024jtC(p1);
		if (p1 > p2)
		{
			HealInfo healInfo = new HealInfo();
			healInfo.m_destActor = p3;
			healInfo.m_srcActor = p3;
			healInfo.m_heal = p1 - p2;
			healInfo.m_showHeal = p1 - p2;
			healInfo.m_isHealSelf = true;
			m_compProcessQueue._0024BAb(p3, healInfo, 0, 0);
		}
		else
		{
			int num = p2 - p1;
			DamageInfo p4 = new DamageInfo(null, p3, DamageInfo.DamageType.Absolute, ActorSign.ActorSign_None, 0, num, num, 0, p9: false, p10: false, p11: false, null, 0, DamageSourceInfo.None, p15: true);
			m_compProcessQueue._0024yab(p3, p4, 0, 0);
		}
	}

	protected virtual void _0024Fad(out int p1)
	{
		p1 = 1031;
		DebugUtility._0024WDb("GMPutCardIntoHand not support, cmd:{0}", m_command);
	}

	protected virtual void _0024gad(out int p1)
	{
		p1 = 1031;
		DebugUtility._0024WDb("GMSetMaxMana not support, cmd:{0}", m_command);
	}

	protected virtual void _0024Gad(out int p1)
	{
		p1 = 1031;
		DebugUtility._0024WDb("GMSetCurMana not support, cmd:{0}", m_command);
	}

	protected void _0024trA(out int p1)
	{
		int p2 = _0024vrA(0);
		m_owner._0024Ged()._0024DFd(p2);
		p1 = 0;
	}

	protected void _0024TrA(out int p1)
	{
		int p2 = _0024vrA(0);
		m_owner._0024Hed()?._0024QHd(p2);
		p1 = 0;
	}

	protected void _0024urA(out int p1)
	{
		int p2 = _0024vrA(0);
		m_owner._0024SDd()._0024jfC(p2);
		p1 = 0;
	}

	protected void _0024ARA(out int p1)
	{
		int num = _0024vrA(0);
		if (num <= 0)
		{
			p1 = 4000;
			return;
		}
		m_owner._0024SDd()._0024ibd(num);
		p1 = 0;
	}

	private bool _0024UrA(string p1)
	{
		m_paramList.Clear();
		if (string.IsNullOrEmpty(p1))
		{
			return false;
		}
		string[] array = p1.Split(' ');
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

	protected int _0024vrA(int p1, int p2 = int.MinValue)
	{
		if (m_paramList.Count <= p1)
		{
			return p2;
		}
		if (int.TryParse(m_paramList.get_Item(p1).Trim(), out var result))
		{
			return result;
		}
		return p2;
	}

	protected string _0024VrA(int p1)
	{
		if (m_paramList.Count > p1)
		{
			return m_paramList.get_Item(p1).Trim();
		}
		return string.Empty;
	}
}
