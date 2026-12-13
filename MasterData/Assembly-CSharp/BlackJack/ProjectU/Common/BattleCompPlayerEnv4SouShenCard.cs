using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompPlayerEnv4SouShenCard(IBattleCompOwner _1, List<PlayerEnvironmentInfo> _1) : BattleCompPlayerEnv(_1, _1), IBattleEventProcessor
{
	public class CustomBufInfo
	{
		[CompilerGenerated]
		private int _0024Hw;

		[CompilerGenerated]
		private SouShenCardCustomBufType _0024iw;

		[CompilerGenerated]
		private ConfigDataSouShenCardCustomBuf _0024Iw;

		public int BuffId
		{
			[CompilerGenerated]
			get
			{
				return _0024Hw;
			}
			[CompilerGenerated]
			set
			{
				_0024Hw = value;
			}
		}

		public SouShenCardCustomBufType CustomBufType
		{
			[CompilerGenerated]
			get
			{
				return _0024iw;
			}
			[CompilerGenerated]
			set
			{
				_0024iw = value;
			}
		}

		public ConfigDataSouShenCardCustomBuf Config
		{
			[CompilerGenerated]
			get
			{
				return _0024Iw;
			}
			[CompilerGenerated]
			set
			{
				_0024Iw = value;
			}
		}
	}

	public class CustomBufEnvInfo
	{
		[CompilerGenerated]
		private string _0024jw;

		[CompilerGenerated]
		private ControllerId _0024Jw;

		public readonly List<CustomBufInfo> CustomBufs = new List<CustomBufInfo>();

		public string UserId
		{
			[CompilerGenerated]
			get
			{
				return _0024jw;
			}
			[CompilerGenerated]
			set
			{
				_0024jw = value;
			}
		}

		public ControllerId ControllerId
		{
			[CompilerGenerated]
			get
			{
				return _0024Jw;
			}
			[CompilerGenerated]
			set
			{
				_0024Jw = value;
			}
		}
	}

	private readonly List<CustomBufEnvInfo> _0024Gw = new List<CustomBufEnvInfo>();

	private IBattleCompProcessQueue _0024hw;

	protected IBattleCompActorContainer m_compActorContainer;

	protected IBattleCompFightBase m_compFight;

	protected IBattleCompMap m_compMap;

	protected IBattleCompSouShenCardGroup m_compCardGroup;

	protected readonly Dictionary<ControllerId, int> m_eachTurnChangeActorCount = new Dictionary<ControllerId, int>();

	public override bool _0024iUC()
	{
		if (!base._0024iUC())
		{
			return false;
		}
		_0024hw = m_owner._0024qCd();
		m_compActorContainer = m_owner._0024rCd();
		m_compFight = m_owner._0024TCd();
		m_compMap = m_owner._0024QCd();
		m_compCardGroup = m_owner._0024Bdd();
		foreach (PlayerEnvironmentInfo playerEnvironmentInfo in m_playerEnvironmentInfos)
		{
			CustomBufEnvInfo customBufEnvInfo = null;
			foreach (PlayerEnvironmentInfo.BuffInfo envBuff in playerEnvironmentInfo.EnvBuffs)
			{
				if (envBuff.SrcType != BufSrcType.SouShenCardCustomBuf)
				{
					continue;
				}
				ConfigDataSouShenCardCustomBuf configDataSouShenCardCustomBuf = ConfigDataLoader.Instance.GetConfigDataSouShenCardCustomBuf(envBuff.BuffId);
				if (configDataSouShenCardCustomBuf != null)
				{
					if (customBufEnvInfo == null)
					{
						ControllerId controllerId = m_compFormationSetup._0024iMA(playerEnvironmentInfo.UserId);
						customBufEnvInfo = new CustomBufEnvInfo
						{
							UserId = playerEnvironmentInfo.UserId,
							ControllerId = controllerId
						};
					}
					customBufEnvInfo.CustomBufs.Add(new CustomBufInfo
					{
						BuffId = envBuff.BuffId,
						CustomBufType = configDataSouShenCardCustomBuf.BufType,
						Config = configDataSouShenCardCustomBuf
					});
				}
			}
			if (customBufEnvInfo != null)
			{
				_0024Gw.Add(customBufEnvInfo);
			}
		}
		return true;
	}

	private void _0024yzA()
	{
		foreach (KeyValuePair<string, List<int>> item in m_compFormationSetup._0024vxC())
		{
			string userId = item.Key;
			PlayerEnvironmentInfo playerEnvironmentInfo = m_playerEnvironmentInfos.FirstOrDefault((PlayerEnvironmentInfo playerEnvironmentInfo2) => playerEnvironmentInfo2.UserId == userId);
			if (playerEnvironmentInfo == null)
			{
				playerEnvironmentInfo = new PlayerEnvironmentInfo
				{
					UserId = userId
				};
				m_playerEnvironmentInfos.Add(playerEnvironmentInfo);
			}
			int bufId;
			for (bufId = 8; bufId <= 8; bufId++)
			{
				if (playerEnvironmentInfo.EnvBuffs.FindIndex((PlayerEnvironmentInfo.BuffInfo buffInfo) => buffInfo.SrcType == BufSrcType.SouShenCardCustomBuf && buffInfo.BuffId == bufId) < 0)
				{
					playerEnvironmentInfo.EnvBuffs.Add(new PlayerEnvironmentInfo.BuffInfo
					{
						SrcType = BufSrcType.SouShenCardCustomBuf,
						BuffId = bufId
					});
				}
			}
		}
	}

	public override IEnumerable<IBufProvider> _0024RFd(BattleActorChar _1)
	{
		foreach (IBufProvider item in base._0024RFd(_1))
		{
			yield return item;
		}
		if (_1._0024LIC())
		{
			yield break;
		}
		foreach (ConfigDataSouShenCardCustomBuf item2 in _0024FZA(_1._0024UJC(), SouShenCardCustomBufType.SouShenCardCustomBufType_AddBattleBuf))
		{
			yield return new PlayerEnvBufProvider(BufSrcType.SouShenCardCustomBuf, item2.FuncParams.get_Item(0));
		}
	}

	public override bool _0024tFd(ControllerId _1, BattleActorBase _1)
	{
		int num = _0024gZA(_1);
		if (num <= 0)
		{
			return false;
		}
		if (m_eachTurnChangeActorCount.TryGetValue(_1, out var value))
		{
			if (value >= num)
			{
				return false;
			}
			m_eachTurnChangeActorCount.set_Item(_1, value + 1);
		}
		else
		{
			m_eachTurnChangeActorCount.Add(_1, 1);
		}
		int num2 = _0024GZA(_1);
		if (num2 > 0)
		{
			_1._0024EGC(num2, 0, -1, BufSrcType.SouShenCardCustomBuf, null, null, null, null);
		}
		return true;
	}

	public override IEnumerable<int> _0024uFd(ControllerId _1)
	{
		int num = _0024EZA(_1);
		if (num > 0)
		{
			yield return num;
		}
	}

	public void _0024YzA(ControllerId _1, int _1)
	{
		ConfigDataSouShenCardCustomBuf configDataSouShenCardCustomBuf = ConfigDataLoader.Instance.GetConfigDataSouShenCardCustomBuf(_1);
		if (configDataSouShenCardCustomBuf == null)
		{
			return;
		}
		CustomBufEnvInfo customBufEnvInfo = null;
		foreach (PlayerEnvironmentInfo playerEnvironmentInfo in m_playerEnvironmentInfos)
		{
			if (string.IsNullOrEmpty(playerEnvironmentInfo.UserId))
			{
				continue;
			}
			ControllerId controllerId = m_compFormationSetup._0024iMA(playerEnvironmentInfo.UserId);
			if (controllerId == _1)
			{
				if (customBufEnvInfo == null)
				{
					customBufEnvInfo = new CustomBufEnvInfo
					{
						UserId = playerEnvironmentInfo.UserId,
						ControllerId = controllerId
					};
				}
				customBufEnvInfo.CustomBufs.Add(new CustomBufInfo
				{
					BuffId = _1,
					CustomBufType = configDataSouShenCardCustomBuf.BufType,
					Config = configDataSouShenCardCustomBuf
				});
			}
		}
		if (customBufEnvInfo != null)
		{
			_0024Gw.Add(customBufEnvInfo);
		}
	}

	public IEnumerable<int> _0024zzA(ControllerId _1)
	{
		foreach (ConfigDataSouShenCardCustomBuf item in _0024FZA(_1, SouShenCardCustomBufType.SouShenCardCustomBufType_AddCardBuf))
		{
			yield return item.FuncParams.get_Item(0);
		}
	}

	public int _0024ZzA(ControllerId _1, SouShenCardCustomConfigDataType _1)
	{
		foreach (ConfigDataSouShenCardCustomBuf item in _0024FZA(_1, SouShenCardCustomBufType.SouShenCardCustomBufType_CustomConfigData))
		{
			for (int i = 0; i < item.FuncParams.Count; i += 2)
			{
				if (item.FuncParams.get_Item(i) == (int)_1)
				{
					return item.FuncParams.get_Item(i + 1);
				}
			}
		}
		return 0;
	}

	private List<CustomBufInfo> _0024aZA(string _1)
	{
		return _0024Gw.Find((CustomBufEnvInfo customBufEnvInfo) => customBufEnvInfo.UserId == _1)?.CustomBufs;
	}

	public void _0024KUC(BattleEvent _1)
	{
		if (_1._0024GYA() == BattleEventType.BattleEventType_OnBattleTurnStart)
		{
			m_eachTurnChangeActorCount.Clear();
			_0024AZA(_1);
			_0024CZA(_1);
		}
		else if (_1._0024GYA() == BattleEventType.BattleEventType_SouShen_EndTurn)
		{
			_0024DZA(_1);
		}
		else if (_1._0024GYA() == BattleEventType.BattleEventType_OnActorDie)
		{
			_0024eZA(_1);
		}
	}

	private void _0024AZA(BattleEvent _1)
	{
		if (!(_1 is BattleEventOnBattleTurnStart { Turn: >=1 }))
		{
			return;
		}
		foreach (ConfigDataSouShenCardCustomBuf item in _0024FZA(ControllerId.ControllerId_AttackPlayer0, SouShenCardCustomBufType.SouShenCardCustomBufType_RandomGroundBuf))
		{
			int num = item.FuncParams.get_Item(0);
			int num2 = 1;
			int num3 = 1;
			if (item.FuncParams.Count >= 3)
			{
				num2 = item.FuncParams.get_Item(1);
				num3 = item.FuncParams.get_Item(2);
			}
			else if (item.FuncParams.Count >= 2)
			{
				num3 = item.FuncParams.get_Item(1);
			}
			_0024cZA(num, num2, num3);
		}
	}

	private int _0024bZA(int _1)
	{
		int num = 0;
		foreach (BattleActorChar item in m_compActorContainer._0024QUC())
		{
			if (item._0024JIC() && item is BattleActorGroundBuf battleActorGroundBuf && battleActorGroundBuf.Config.ID == _1)
			{
				num++;
			}
		}
		return num;
	}

	private Grid2D _0024BZA(int _1)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		BattleGrid[,] array = m_compMap._0024ceC();
		foreach (BattleGrid battleGrid in array)
		{
			BattleActorChar battleActorChar = battleGrid._0024JH();
			if (battleActorChar == null || !battleActorChar._0024LIC())
			{
				BattleActorGroundBuf battleActorGroundBuf = battleGrid._0024OH();
				if ((battleActorGroundBuf == null || battleActorGroundBuf.Config.ID != _1) && m_compActorContainer._0024CUC(BattleDir.BattleDir_Up, battleGrid._0024DH(), _1))
				{
					list.Add(battleGrid);
				}
			}
		}
		if (list.Count == 0)
		{
			return Grid2D.Null;
		}
		int index = m_compBasicCtx._0024fDC(list.Count);
		return list.get_Item(index)._0024DH();
	}

	private void _0024cZA(int _1, int _1, int _1)
	{
		if (_0024bZA(_1) >= _1)
		{
			return;
		}
		_0024hw._0024Oab(null, ProcessType.ProcessType_BlockBar);
		_0024hw._0024Oab(null, ProcessType.ProcessType_SummonGroupStart);
		for (int i = 0; i < _1; i++)
		{
			Grid2D grid2D = _0024BZA(_1);
			if (Grid2D._0024bfb(grid2D, Grid2D.Null))
			{
				DebugUtility._0024rdb("GenerateGroundBuf failed, groundBufId:{0}, pos is null", _1);
				continue;
			}
			_0024hw._0024Oab(null, ProcessType.ProcessType_SummonOnceStart);
			if (m_compFight._0024eZC(_1, 7, 0, grid2D.X, grid2D.Y, 0, out var _2, out var _3, null))
			{
				_0024hw._0024mab(null, _2);
			}
			else
			{
				DebugUtility._0024rdb("GenerateGroundBuf failed, groundBufId:{0}, errCode:{1}", _1, _3);
			}
			_0024hw._0024Oab(null, ProcessType.ProcessType_SummonOnceEnd);
		}
		_0024hw._0024Oab(null, ProcessType.ProcessType_SummonGroupEnd);
		_0024hw._0024Oab(null, ProcessType.ProcessType_BlockBar);
		_0024hw._0024WDC();
	}

	private void _0024CZA(BattleEvent _1)
	{
		if (!(_1 is BattleEventOnBattleTurnStart battleEventOnBattleTurnStart))
		{
			return;
		}
		int num = battleEventOnBattleTurnStart.Turn + 1;
		foreach (ConfigDataSouShenCardCustomBuf item in _0024FZA(ControllerId.ControllerId_AttackPlayer0, SouShenCardCustomBufType.SouShenCardCustomBufType_ExchangeHandCard))
		{
			int num2 = item.FuncParams.get_Item(0);
			if (num2 == 0 || (num2 == 1 && num % 2 == 1) || (num2 == 2 && num % 2 == 0))
			{
				_0024dZA();
			}
		}
	}

	private void _0024dZA()
	{
		m_compCardGroup._0024yVC();
	}

	private void _0024DZA(BattleEvent _1)
	{
		if (!(_1 is BattleEventOnSouShenEndTurn battleEventOnSouShenEndTurn))
		{
			return;
		}
		foreach (ConfigDataSouShenCardCustomBuf item in _0024FZA(battleEventOnSouShenEndTurn.ControllerId, SouShenCardCustomBufType.SouShenCardCustomBufType_RemainNumCardWhenEnd))
		{
			int num = item.FuncParams.get_Item(0);
			m_compCardGroup._0024awC(battleEventOnSouShenEndTurn.ControllerId, num);
		}
	}

	private void _0024eZA(BattleEvent _1)
	{
		if (!(_1 is BattleEventOnActorDie battleEventOnActorDie))
		{
			return;
		}
		ControllerId controllerId = battleEventOnActorDie.DeadActor._0024UJC();
		int num = _0024EZA(controllerId);
		if (num == 0)
		{
			return;
		}
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024eUC(controllerId);
		if (battleActorSouShenMonsterRefiner != null)
		{
			if (battleActorSouShenMonsterRefiner._0024mgC(num) is ActorBufTriggerable actorBufTriggerable)
			{
				actorBufTriggerable._0024tkC();
			}
			int num2 = _0024fZA(controllerId);
			m_owner._0024qCd()._0024bAb(controllerId, num2);
		}
	}

	private int _0024EZA(ControllerId _1)
	{
		foreach (ConfigDataSouShenCardCustomBuf item in _0024FZA(_1, SouShenCardCustomBufType.SouShenCardCustomBufType_LossHpWhenActorDead))
		{
			if (item.FuncParams.Count > 0)
			{
				return item.FuncParams.get_Item(0);
			}
		}
		return 0;
	}

	private int _0024fZA(ControllerId _1)
	{
		foreach (ConfigDataSouShenCardCustomBuf item in _0024FZA(_1, SouShenCardCustomBufType.SouShenCardCustomBufType_LossHpWhenActorDead))
		{
			if (item.FuncParams.Count > 1)
			{
				return item.FuncParams.get_Item(1);
			}
		}
		return 0;
	}

	private IEnumerable<ConfigDataSouShenCardCustomBuf> _0024FZA(ControllerId _1, SouShenCardCustomBufType _1)
	{
		CustomBufEnvInfo customBufEnvInfo = _0024Gw.Find((CustomBufEnvInfo customBufEnvInfo2) => customBufEnvInfo2.ControllerId == _1);
		if (customBufEnvInfo == null)
		{
			yield break;
		}
		foreach (CustomBufInfo customBuf in customBufEnvInfo.CustomBufs)
		{
			if (customBuf.CustomBufType == _1)
			{
				yield return customBuf.Config;
			}
		}
	}

	private int _0024gZA(ControllerId _1)
	{
		foreach (ConfigDataSouShenCardCustomBuf item in _0024FZA(_1, SouShenCardCustomBufType.SouShenCardCustomBufType_FirstActorCharge))
		{
			if (item.FuncParams.Count > 0)
			{
				return item.FuncParams.get_Item(0);
			}
		}
		return 0;
	}

	private int _0024GZA(ControllerId _1)
	{
		foreach (ConfigDataSouShenCardCustomBuf item in _0024FZA(_1, SouShenCardCustomBufType.SouShenCardCustomBufType_FirstActorCharge))
		{
			if (item.FuncParams.Count > 1)
			{
				return item.FuncParams.get_Item(1);
			}
		}
		return 0;
	}
}
