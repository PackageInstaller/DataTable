using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using FixMath.NET;
using UtilityTools.Utility;

namespace BlackJack.ProjectU.Common;

public class BattleCompBasicCtx : BattleCompBase, IBattleCompBasicCtx, IBattleBasicCtx, IBattleCompBase, IBattleParamCtx
{
	protected enum BattleRebuildState
	{
		BattleRebuildState_None,
		BattleRebuildState_Rebuilding,
		BattleRebuildState_End
	}

	[CompilerGenerated]
	private Action<Battle4CutScene> _0024CF;

	[CompilerGenerated]
	private Action _0024dF;

	[CompilerGenerated]
	private Action<Battle4CutScene> _0024DF;

	[CompilerGenerated]
	private Action _0024eF;

	[CompilerGenerated]
	private Action<BattleRecord> _0024EF;

	[CompilerGenerated]
	private Action _0024fF;

	[CompilerGenerated]
	private Action _0024FF;

	[CompilerGenerated]
	private Action _0024gF;

	protected ConfigDataBattleSceneInfo m_confInfo;

	protected IBattleCompCutscene m_compCutscene;

	protected IBattleCompFormationSetupBase m_compFormationSetup;

	protected IBattleCompProcessQueue m_compProcessQueue;

	protected IBattleCompFightBase m_compFight;

	protected IBattleCompReferee m_compReferee;

	protected IBattleCompRecord m_compRecord;

	protected IBattleCompRebuild m_compRebuild;

	protected IBattleCompBanPick m_compBanPick;

	protected IBattleCompStat m_compStat;

	protected BattleBeginInfo m_beginInfo;

	protected uint m_timeOutTolerance;

	protected bool m_skipPreCutScene;

	protected bool m_skipPostCutScene;

	protected BattleType m_battleType;

	protected Dictionary<GameInitParamType, int> m_initParamExts = new Dictionary<GameInitParamType, int>();

	protected uint m_curBattleTime;

	protected BattleState m_state;

	protected BattleRebuildState m_rebuildState;

	protected RandomFix64 m_random = new RandomFix64();

	private bool _0024GF;

	private DateTime _0024hF = DateTime.MinValue;

	private int _0024HF;

	public List<int> m_ctxParams;

	private readonly int _0024iF = 16;

	private bool _0024IF;

	private List<int> _0024jF = new List<int>();

	public List<int> m_ctxTempParams;

	private readonly int _0024JF = 16;

	public event Action<Battle4CutScene> EventOnPreCutsceneStart
	{
		[CompilerGenerated]
		add
		{
			Action<Battle4CutScene> action = _0024CF;
			Action<Battle4CutScene> action2;
			do
			{
				action2 = action;
				Action<Battle4CutScene> value2 = (Action<Battle4CutScene>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024CF, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Battle4CutScene> action = _0024CF;
			Action<Battle4CutScene> action2;
			do
			{
				action2 = action;
				Action<Battle4CutScene> value2 = (Action<Battle4CutScene>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024CF, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnPreCutsceneEnd
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024dF;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024dF, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024dF;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024dF, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<Battle4CutScene> EventOnPostCutsceneStart
	{
		[CompilerGenerated]
		add
		{
			Action<Battle4CutScene> action = _0024DF;
			Action<Battle4CutScene> action2;
			do
			{
				action2 = action;
				Action<Battle4CutScene> value2 = (Action<Battle4CutScene>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024DF, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Battle4CutScene> action = _0024DF;
			Action<Battle4CutScene> action2;
			do
			{
				action2 = action;
				Action<Battle4CutScene> value2 = (Action<Battle4CutScene>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024DF, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnPostCutsceneEnd
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024eF;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024eF, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024eF;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024eF, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<BattleRecord> EventOnBattleFinalize
	{
		[CompilerGenerated]
		add
		{
			Action<BattleRecord> action = _0024EF;
			Action<BattleRecord> action2;
			do
			{
				action2 = action;
				Action<BattleRecord> value2 = (Action<BattleRecord>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024EF, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleRecord> action = _0024EF;
			Action<BattleRecord> action2;
			do
			{
				action2 = action;
				Action<BattleRecord> value2 = (Action<BattleRecord>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024EF, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnBattleRebuildBegin
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024fF;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024fF, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024fF;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024fF, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnBattleRebuildEnd
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024FF;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024FF, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024FF;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024FF, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action EventOnBattleRebuildFail
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024gF;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024gF, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024gF;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024gF, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public BattleCompBasicCtx(IBattleCompOwner _1, ConfigDataBattleSceneInfo _1, BattleBeginInfo _1, uint _1, List<int> _1, Dictionary<GameInitParamType, int> _1, bool _1 = false, bool _1 = false, BattleType _1 = BattleType.BattleType_None)
		: base(_1)
	{
		m_beginInfo = _1;
		m_confInfo = _1;
		m_timeOutTolerance = _1;
		m_skipPreCutScene = _1;
		m_skipPostCutScene = _1;
		m_battleType = _1;
		if (_1 != null)
		{
			foreach (KeyValuePair<GameInitParamType, int> item in _1)
			{
				m_initParamExts.set_Item(item.Key, item.Value);
			}
		}
		if (_1 != null && _1.Count > 0)
		{
			_0024rh();
			if (_1.Count > _0024iF)
			{
				DebugUtility._0024Pdb("ctxParams.Count > CtxParamCountMax:{0}", _0024iF);
			}
			for (int i = 0; i < _1.Count && i < _0024iF; i++)
			{
				m_ctxParams.set_Item(i, _1.get_Item(i));
			}
		}
		_0024Rh();
	}

	public override bool _0024Fzc()
	{
		if (!base._0024Fzc())
		{
			return false;
		}
		if (m_beginInfo != null)
		{
			m_random.SetSeed(new Fix64(m_beginInfo.m_randomSeed));
		}
		m_compCutscene = m_owner._0024qyC();
		m_compFormationSetup = m_owner._0024PyC();
		m_compProcessQueue = m_owner._0024oyC();
		m_compFight = m_owner._0024RyC();
		m_compReferee = m_owner._0024SyC();
		m_compRecord = m_owner._0024tyC();
		m_compRebuild = m_owner._0024vyC();
		m_compBanPick = m_owner._0024zyC();
		m_compStat = m_owner._0024XyC();
		return true;
	}

	public override void _0024gzc()
	{
		base._0024gzc();
		m_state = BattleState.Started;
	}

	public override void _0024Gzc(uint _1)
	{
		if (!m_owner._0024wyC()._0024ebd())
		{
			_0024kh();
			_0024mh();
			switch (m_state)
			{
			case BattleState.Started:
				_0024gh(_1);
				break;
			case BattleState.InPreCutscene:
				_0024Gh(_1);
				break;
			case BattleState.InBanPick:
				_0024hh(_1);
				break;
			case BattleState.InFormationSetup:
				_0024ih(_1);
				break;
			case BattleState.InFight:
				_0024Ih(_1);
				break;
			case BattleState.InPostCutscene:
				_0024Jh(_1);
				break;
			case BattleState.AllPlayerReady:
				_0024Hh(_1);
				break;
			case BattleState.None:
			case BattleState.Ended:
				break;
			}
		}
	}

	public ConfigDataBattleSceneInfo _0024hzc()
	{
		return m_confInfo;
	}

	public uint _0024Hzc()
	{
		return m_curBattleTime;
	}

	public bool _0024izc()
	{
		return m_state == BattleState.Ended;
	}

	public uint _0024Izc()
	{
		return m_timeOutTolerance;
	}

	public int _0024jzc(int _1)
	{
		if (_0024GF)
		{
			return 0;
		}
		int num = (int)(long)m_random.Next((Fix64)_1);
		_0024Fh(num);
		return num;
	}

	public int _0024Jzc()
	{
		return (int)(long)m_random.GetLastResult();
	}

	public int _0024kzc(int _1, int _1)
	{
		if (_0024GF)
		{
			return 0;
		}
		int num = m_random.Next(_1, _1);
		_0024Fh(num);
		return num;
	}

	private void _0024Fh(int _1)
	{
	}

	public Func<int, int> _0024Kzc()
	{
		return (int num2) =>
		{
			if (_0024GF)
			{
				return 0;
			}
			int num = (int)(long)m_random.Next((Fix64)num2);
			_0024Fh(num);
			return num;
		};
	}

	public string _0024lzc()
	{
		return $"--RAND :{m_random} RAND--\r\n";
	}

	public int _0024Lzc()
	{
		if (m_beginInfo == null)
		{
			return 0;
		}
		return m_beginInfo.m_randomSeed;
	}

	public void _0024mzc(int _1)
	{
		m_random.SetSeed((Fix64)_1);
	}

	public void _0024Mzc(bool _1)
	{
		_0024GF = _1;
	}

	public bool _0024nzc()
	{
		return _0024GF;
	}

	public int _0024Nzc()
	{
		return _0024HF;
	}

	protected void _0024gh(uint _1)
	{
		int num = _0024Mh();
		if (!m_skipPreCutScene && num != 0 && !_0024Nh())
		{
			Battle4CutScene battle4CutScene = m_compCutscene._0024kTC(num);
			if (battle4CutScene != null)
			{
				m_state = BattleState.InPreCutscene;
				if (_0024CF != null)
				{
					_0024CF(battle4CutScene);
				}
				battle4CutScene._0024cyC();
			}
			else
			{
				DebugUtility._0024Pdb($"PreCutscene is null sceneId:{num}");
			}
		}
		else if (m_compBanPick != null)
		{
			m_compBanPick._0024FSC();
			m_state = BattleState.InBanPick;
		}
		else if (m_compFormationSetup is BattleCompFormationSetupPVPSouShenCard)
		{
			m_state = BattleState.AllPlayerReady;
			DebugUtility._0024Odb("BattleCompBasicCtx change state to BattleState.AllPlayerReady");
		}
		else
		{
			m_compFormationSetup._0024pSC();
			m_state = BattleState.InFormationSetup;
			DebugUtility._0024Odb("BattleCompBasicCtx change state to BattleState.InFormationSetup");
		}
	}

	protected void _0024Gh(uint _1)
	{
		if (!m_compCutscene._0024JTC())
		{
			if (_0024dF != null)
			{
				_0024dF();
			}
			m_compProcessQueue._0024dZc(ProcessFactory._0024pZA<ActionProcessBlockBar>(ProcessType.ProcessType_BlockBar));
			m_compProcessQueue._0024AZc();
			if (m_compBanPick != null)
			{
				m_compBanPick._0024FSC();
				m_state = BattleState.InBanPick;
			}
			else
			{
				m_compFormationSetup._0024pSC();
				m_state = BattleState.InFormationSetup;
			}
		}
	}

	protected void _0024hh(uint _1)
	{
		if (m_compBanPick._0024gSC())
		{
			m_compFormationSetup._0024pSC();
			m_state = BattleState.InFormationSetup;
		}
	}

	protected void _0024Hh(uint _1)
	{
		if (m_compFormationSetup._0024TSC())
		{
			m_compFormationSetup._0024pSC();
			m_state = BattleState.InFormationSetup;
			DebugUtility._0024Odb("BattleCompBasicCtx change state to BattleState.InFormationSetup");
		}
	}

	protected void _0024ih(uint _1)
	{
		if (m_compFormationSetup._0024CtC())
		{
			m_compFight._0024eUC();
			m_state = BattleState.InFight;
			_0024hF = DateTime.Now;
			DebugUtility._0024Odb("BattleCompBasicCtx change state to BattleState.InFight");
		}
	}

	protected void _0024Ih(uint _1)
	{
		if (!m_compFight._0024EUC() || !m_compReferee._0024jVC())
		{
			return;
		}
		if (m_compReferee._0024JVC() == BattleTeamType.TeamA)
		{
			int num = _0024nh();
			if (num != 0 && !_0024oh())
			{
				Battle4CutScene battle4CutScene = m_compCutscene._0024kTC(num);
				if (battle4CutScene != null)
				{
					m_state = BattleState.InPostCutscene;
					if (_0024DF != null)
					{
						_0024DF(battle4CutScene);
					}
					battle4CutScene._0024cyC();
					return;
				}
				DebugUtility._0024Pdb($"PostCutscene is null sceneId:{num}");
			}
		}
		_0024Ph();
		if (_0024EF != null)
		{
			_0024jh();
			_0024EF(m_compRecord._0024VwC());
		}
	}

	public void _0024jh()
	{
		BattleRecord battleRecord = m_compRecord._0024VwC();
		if (battleRecord != null && battleRecord.m_winTeam == BattleTeamType.TeamA)
		{
			BattleResultStatInfo battleResultStatInfo = (m_owner as BattleBase)._0024eyC();
			if (battleResultStatInfo != null)
			{
				battleRecord.m_achievements.Clear();
				battleRecord.m_achievements.AddRange(battleResultStatInfo.m_completedAchievementIds);
			}
		}
	}

	protected void _0024Jh(uint _1)
	{
		if (!m_compCutscene._0024JTC())
		{
			if (_0024eF != null)
			{
				_0024eF();
			}
			_0024Ph();
			if (_0024EF != null)
			{
				_0024jh();
				_0024EF(m_compRecord._0024VwC());
			}
		}
	}

	protected void _0024kh()
	{
		if (m_compRebuild != null)
		{
			switch (m_rebuildState)
			{
			case BattleRebuildState.BattleRebuildState_None:
				_0024Kh();
				break;
			case BattleRebuildState.BattleRebuildState_Rebuilding:
				_0024lh();
				break;
			case BattleRebuildState.BattleRebuildState_End:
				break;
			}
		}
	}

	protected void _0024Kh()
	{
		if (_0024fF != null)
		{
			_0024fF();
		}
		m_rebuildState = BattleRebuildState.BattleRebuildState_Rebuilding;
	}

	protected void _0024lh()
	{
		if (m_compRebuild._0024vxC())
		{
			if (_0024FF != null)
			{
				_0024FF();
			}
			m_rebuildState = BattleRebuildState.BattleRebuildState_End;
		}
		else if (m_compRebuild._0024VxC())
		{
			if (_0024gF != null)
			{
				_0024gF();
			}
			m_rebuildState = BattleRebuildState.BattleRebuildState_End;
		}
	}

	public void _0024Lh()
	{
		m_rebuildState = BattleRebuildState.BattleRebuildState_None;
	}

	private void _0024mh()
	{
		if (m_state != BattleState.Ended && m_compReferee._0024mVC())
		{
			_0024Ph();
			if (_0024EF != null)
			{
				_0024EF(m_compRecord._0024VwC());
			}
		}
	}

	protected int _0024Mh()
	{
		return m_confInfo.PreBattleSceneId;
	}

	protected int _0024nh()
	{
		return m_confInfo.PostBattleSceneId;
	}

	protected bool _0024Nh()
	{
		if (!m_skipPreCutScene)
		{
			return _0024Oh();
		}
		return true;
	}

	protected bool _0024oh()
	{
		if (!m_skipPostCutScene)
		{
			return _0024ph();
		}
		return true;
	}

	public bool _0024ozc()
	{
		return m_owner._0024vyC() != null;
	}

	private bool _0024Oh()
	{
		if (m_compRebuild != null)
		{
			return m_compRebuild._0024wxC();
		}
		return false;
	}

	private bool _0024ph()
	{
		if (m_compRebuild != null)
		{
			return m_compRebuild._0024WxC();
		}
		return false;
	}

	private void _0024Ph()
	{
		m_state = BattleState.Ended;
		if (_0024hF == DateTime.MinValue)
		{
			_0024HF = 0;
		}
		else
		{
			_0024HF = (int)DateTime.Now.Subtract(_0024hF).TotalMilliseconds;
		}
		m_compStat._0024ecd();
		if (BattleLogSetting._0024Ceb())
		{
			(m_owner as IBattleActorEnv)._0024jZC("--RST");
			(m_owner as IBattleActorEnv)._0024jZC((m_owner as BattleBase)._0024eyC().ToString());
			(m_owner as IBattleActorEnv)._0024jZC("RST--");
		}
		DebugUtility._0024Odb("BattleCompBasicCtx change state to BattleState.Ended WinTeam={0}", m_compReferee._0024JVC());
	}

	public void _0024qh()
	{
		m_state = BattleState.Ended;
	}

	public DateTime _0024Qh()
	{
		return _0024hF;
	}

	public void _0024Ozc(bool _1)
	{
		_0024IF = _1;
	}

	public bool _0024pzc()
	{
		return _0024IF;
	}

	public void _0024Pzc(int _1, bool _1)
	{
		if (_1)
		{
			if (!_0024jF.Contains(_1))
			{
				_0024jF.Add(_1);
			}
		}
		else
		{
			_0024jF.Remove(_1);
		}
	}

	public bool _0024qzc(int _1)
	{
		return _0024jF.Contains(_1);
	}

	public BattleType _0024Qzc()
	{
		return m_battleType;
	}

	public int _0024rzc(GameInitParamType _1)
	{
		int value = 0;
		m_initParamExts.TryGetValue(_1, out value);
		return value;
	}

	public Dictionary<GameInitParamType, int> _0024Rzc()
	{
		Dictionary<GameInitParamType, int> dictionary = new Dictionary<GameInitParamType, int>();
		foreach (KeyValuePair<GameInitParamType, int> initParamExt in m_initParamExts)
		{
			dictionary.set_Item(initParamExt.Key, initParamExt.Value);
		}
		return dictionary;
	}

	public virtual void _0024szc(int _1, int _1)
	{
		if (m_ctxParams == null)
		{
			_0024rh();
		}
		if (_1 < 0)
		{
			DebugUtility._0024Pdb("BattleCompBasicCtx::SetCtxParam index:{0} less than zero", _1);
		}
		else if (_1 >= _0024iF)
		{
			DebugUtility._0024Pdb("BattleCompBasicCtx::SetCtxParam index:{0} greater than max:{1}", _1, _0024iF);
		}
		else
		{
			m_ctxParams.set_Item(_1, _1);
			m_compRecord._0024VwC().m_ctxParams.Clear();
			m_compRecord._0024VwC().m_ctxParams.AddRange(m_ctxParams);
		}
	}

	private void _0024rh()
	{
		m_ctxParams = new List<int>(_0024iF);
		m_ctxParams.AddRange(Enumerable.Repeat(0, _0024iF));
	}

	public virtual int _0024Szc(int _1)
	{
		if (_1 < 0)
		{
			DebugUtility._0024Pdb("BattleCompBasicCtx::GetCtxParam index:{0} less than zero", _1);
			return 0;
		}
		if (_1 >= _0024iF)
		{
			DebugUtility._0024Pdb("BattleCompBasicCtx::GetCtxParam index:{0} greater than max:{1}", _1, _0024iF);
			return 0;
		}
		if (m_ctxParams == null)
		{
			return 0;
		}
		return m_ctxParams.get_Item(_1);
	}

	public virtual void _0024tzc(int _1, int _1)
	{
		if (m_ctxTempParams == null)
		{
			_0024Rh();
		}
		if (_1 < 0)
		{
			DebugUtility._0024Pdb("BattleCompBasicCtx::SetCtxParam index:{0} less than zero", _1);
		}
		else if (_1 >= _0024JF)
		{
			DebugUtility._0024Pdb("BattleCompBasicCtx::SetCtxParam index:{0} greater than max:{1}", _1, _0024JF);
		}
		else
		{
			m_ctxTempParams.set_Item(_1, _1);
		}
	}

	private void _0024Rh()
	{
		m_ctxTempParams = new List<int>(_0024JF);
		m_ctxTempParams.AddRange(Enumerable.Repeat(0, _0024JF));
	}

	public virtual int _0024Tzc(int _1)
	{
		if (_1 < 0)
		{
			DebugUtility._0024Pdb("BattleCompBasicCtx::GetCtxTempParam index:{0} less than zero", _1);
			return 0;
		}
		if (_1 >= _0024JF)
		{
			DebugUtility._0024Pdb("BattleCompBasicCtx::GetCtxTempParam index:{0} greater than max:{1}", _1, _0024JF);
			return 0;
		}
		if (m_ctxTempParams == null)
		{
			return 0;
		}
		return m_ctxTempParams.get_Item(_1);
	}

	public virtual void _0024uzc(int _1, int _1)
	{
		if (m_ctxTempParams == null)
		{
			_0024Rh();
		}
		if (_1 < 0)
		{
			DebugUtility._0024Pdb("BattleCompBasicCtx::SetCtxParam index:{0} less than zero", _1);
		}
		else if (_1 >= _0024JF)
		{
			DebugUtility._0024Pdb("BattleCompBasicCtx::SetCtxParam index:{0} greater than max:{1}", _1, _0024JF);
		}
		else
		{
			m_ctxTempParams.get_Item(_1) += _1;
		}
	}
}
