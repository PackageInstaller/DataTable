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
		private int _0024Ew;

		[CompilerGenerated]
		private SouShenCardCustomBufType _0024fw;

		[CompilerGenerated]
		private ConfigDataSouShenCardCustomBuf _0024Fw;

		public int BuffId
		{
			[CompilerGenerated]
			get
			{
				return _0024Ew;
			}
			[CompilerGenerated]
			set
			{
				_0024Ew = value;
			}
		}

		public SouShenCardCustomBufType CustomBufType
		{
			[CompilerGenerated]
			get
			{
				return _0024fw;
			}
			[CompilerGenerated]
			set
			{
				_0024fw = value;
			}
		}

		public ConfigDataSouShenCardCustomBuf Config
		{
			[CompilerGenerated]
			get
			{
				return _0024Fw;
			}
			[CompilerGenerated]
			set
			{
				_0024Fw = value;
			}
		}
	}

	public class CustomBufEnvInfo
	{
		[CompilerGenerated]
		private string _0024gw;

		[CompilerGenerated]
		private ControllerId _0024Gw;

		public readonly List<CustomBufInfo> CustomBufs = new List<CustomBufInfo>();

		public string UserId
		{
			[CompilerGenerated]
			get
			{
				return _0024gw;
			}
			[CompilerGenerated]
			set
			{
				_0024gw = value;
			}
		}

		public ControllerId ControllerId
		{
			[CompilerGenerated]
			get
			{
				return _0024Gw;
			}
			[CompilerGenerated]
			set
			{
				_0024Gw = value;
			}
		}
	}

	private readonly List<CustomBufEnvInfo> _0024Dw = new List<CustomBufEnvInfo>();

	private IBattleCompProcessQueue _0024ew;

	protected IBattleCompActorContainer m_compActorContainer;

	protected IBattleCompFightBase m_compFight;

	protected IBattleCompMap m_compMap;

	protected IBattleCompSouShenCardGroup m_compCardGroup;

	protected readonly Dictionary<ControllerId, int> m_eachTurnChangeActorCount = new Dictionary<ControllerId, int>();

	public override bool _0024FqC()
	{
		if (!base._0024FqC())
		{
			return false;
		}
		_0024ew = m_owner._0024oyC();
		m_compActorContainer = m_owner._0024pyC();
		m_compFight = m_owner._0024RyC();
		m_compMap = m_owner._0024OyC();
		m_compCardGroup = m_owner._0024ZyC();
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
						ControllerId controllerId = m_compFormationSetup._0024DMA(playerEnvironmentInfo.UserId);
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
				_0024Dw.Add(customBufEnvInfo);
			}
		}
		return true;
	}

	private void _0024WzA()
	{
		foreach (KeyValuePair<string, List<int>> item in m_compFormationSetup._0024SSC())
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

	public override IEnumerable<IBufProvider> _0024Pbd(BattleActorChar _1)
	{
		foreach (IBufProvider item in base._0024Pbd(_1))
		{
			yield return item;
		}
		if (_1._0024qeC())
		{
			yield break;
		}
		foreach (ConfigDataSouShenCardCustomBuf item2 in _0024eZA(_1._0024yfC(), SouShenCardCustomBufType.SouShenCardCustomBufType_AddBattleBuf))
		{
			yield return new PlayerEnvBufProvider(BufSrcType.SouShenCardCustomBuf, item2.FuncParams.get_Item(0));
		}
	}

	public override bool _0024rbd(ControllerId _1, BattleActorBase _1)
	{
		int num = _0024EZA(_1);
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
		int num2 = _0024fZA(_1);
		if (num2 > 0)
		{
			_1._0024jcC(num2, 0, -1, BufSrcType.SouShenCardCustomBuf, null, null, null, null);
		}
		return true;
	}

	public override IEnumerable<int> _0024sbd(ControllerId _1)
	{
		int num = _0024dZA(_1);
		if (num > 0)
		{
			yield return num;
		}
	}

	public void _0024xzA(ControllerId _1, int _1)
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
			ControllerId controllerId = m_compFormationSetup._0024DMA(playerEnvironmentInfo.UserId);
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
			_0024Dw.Add(customBufEnvInfo);
		}
	}

	public IEnumerable<int> _0024XzA(ControllerId _1)
	{
		foreach (ConfigDataSouShenCardCustomBuf item in _0024eZA(_1, SouShenCardCustomBufType.SouShenCardCustomBufType_AddCardBuf))
		{
			yield return item.FuncParams.get_Item(0);
		}
	}

	public int _0024yzA(ControllerId _1, SouShenCardCustomConfigDataType _1)
	{
		foreach (ConfigDataSouShenCardCustomBuf item in _0024eZA(_1, SouShenCardCustomBufType.SouShenCardCustomBufType_CustomConfigData))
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

	private List<CustomBufInfo> _0024YzA(string _1)
	{
		return _0024Dw.Find((CustomBufEnvInfo customBufEnvInfo) => customBufEnvInfo.UserId == _1)?.CustomBufs;
	}

	public void _0024iqC(BattleEvent _1)
	{
		if (_1._0024FYA() == BattleEventType.BattleEventType_OnBattleTurnStart)
		{
			m_eachTurnChangeActorCount.Clear();
			_0024zzA(_1);
			_0024bZA(_1);
		}
		else if (_1._0024FYA() == BattleEventType.BattleEventType_SouShen_EndTurn)
		{
			_0024cZA(_1);
		}
		else if (_1._0024FYA() == BattleEventType.BattleEventType_OnActorDie)
		{
			_0024CZA(_1);
		}
	}

	private void _0024zzA(BattleEvent _1)
	{
		if (!(_1 is BattleEventOnBattleTurnStart { Turn: >=1 }))
		{
			return;
		}
		foreach (ConfigDataSouShenCardCustomBuf item in _0024eZA(ControllerId.ControllerId_AttackPlayer0, SouShenCardCustomBufType.SouShenCardCustomBufType_RandomGroundBuf))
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
			_0024AZA(num, num2, num3);
		}
	}

	private int _0024ZzA(int _1)
	{
		int num = 0;
		foreach (BattleActorChar item in m_compActorContainer._0024oqC())
		{
			if (item._0024oeC() && item is BattleActorGroundBuf battleActorGroundBuf && battleActorGroundBuf.Config.ID == _1)
			{
				num++;
			}
		}
		return num;
	}

	private Grid2D _0024aZA(int _1)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		BattleGrid[,] array = m_compMap._0024GZc();
		foreach (BattleGrid battleGrid in array)
		{
			BattleActorChar battleActorChar = battleGrid._0024jH();
			if (battleActorChar == null || !battleActorChar._0024qeC())
			{
				BattleActorGroundBuf battleActorGroundBuf = battleGrid._0024oH();
				if ((battleActorGroundBuf == null || battleActorGroundBuf.Config.ID != _1) && m_compActorContainer._0024aqC(BattleDir.BattleDir_Up, battleGrid._0024dH(), _1))
				{
					list.Add(battleGrid);
				}
			}
		}
		if (list.Count == 0)
		{
			return Grid2D.Null;
		}
		int index = m_compBasicCtx._0024jzc(list.Count);
		return list.get_Item(index)._0024dH();
	}

	private void _0024AZA(int _1, int _1, int _1)
	{
		if (_0024ZzA(_1) >= _1)
		{
			return;
		}
		_0024ew._0024nab(null, ProcessType.ProcessType_BlockBar);
		_0024ew._0024nab(null, ProcessType.ProcessType_SummonGroupStart);
		for (int i = 0; i < _1; i++)
		{
			Grid2D grid2D = _0024aZA(_1);
			if (Grid2D._0024ZEb(grid2D, Grid2D.Null))
			{
				DebugUtility._0024Pdb("GenerateGroundBuf failed, groundBufId:{0}, pos is null", _1);
				continue;
			}
			_0024ew._0024nab(null, ProcessType.ProcessType_SummonOnceStart);
			if (m_compFight._0024cvC(_1, 7, 0, grid2D.X, grid2D.Y, 0, out var _2, out var _3, null))
			{
				_0024ew._0024Kab(null, _2);
			}
			else
			{
				DebugUtility._0024Pdb("GenerateGroundBuf failed, groundBufId:{0}, errCode:{1}", _1, _3);
			}
			_0024ew._0024nab(null, ProcessType.ProcessType_SummonOnceEnd);
		}
		_0024ew._0024nab(null, ProcessType.ProcessType_SummonGroupEnd);
		_0024ew._0024nab(null, ProcessType.ProcessType_BlockBar);
		_0024ew._0024AZc();
	}

	private void _0024bZA(BattleEvent _1)
	{
		if (!(_1 is BattleEventOnBattleTurnStart battleEventOnBattleTurnStart))
		{
			return;
		}
		int num = battleEventOnBattleTurnStart.Turn + 1;
		foreach (ConfigDataSouShenCardCustomBuf item in _0024eZA(ControllerId.ControllerId_AttackPlayer0, SouShenCardCustomBufType.SouShenCardCustomBufType_ExchangeHandCard))
		{
			int num2 = item.FuncParams.get_Item(0);
			if (num2 == 0 || (num2 == 1 && num % 2 == 1) || (num2 == 2 && num % 2 == 0))
			{
				_0024BZA();
			}
		}
	}

	private void _0024BZA()
	{
		m_compCardGroup._0024VrC();
	}

	private void _0024cZA(BattleEvent _1)
	{
		if (!(_1 is BattleEventOnSouShenEndTurn battleEventOnSouShenEndTurn))
		{
			return;
		}
		foreach (ConfigDataSouShenCardCustomBuf item in _0024eZA(battleEventOnSouShenEndTurn.ControllerId, SouShenCardCustomBufType.SouShenCardCustomBufType_RemainNumCardWhenEnd))
		{
			int num = item.FuncParams.get_Item(0);
			m_compCardGroup._0024XrC(battleEventOnSouShenEndTurn.ControllerId, num);
		}
	}

	private void _0024CZA(BattleEvent _1)
	{
		if (!(_1 is BattleEventOnActorDie battleEventOnActorDie))
		{
			return;
		}
		ControllerId controllerId = battleEventOnActorDie.DeadActor._0024yfC();
		int num = _0024dZA(controllerId);
		if (num == 0)
		{
			return;
		}
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024BqC(controllerId);
		if (battleActorSouShenMonsterRefiner != null)
		{
			if (battleActorSouShenMonsterRefiner._0024QBC(num) is ActorBufTriggerable actorBufTriggerable)
			{
				actorBufTriggerable._0024WFC();
			}
			int num2 = _0024DZA(controllerId);
			m_owner._0024oyC()._0024Zab(controllerId, num2);
		}
	}

	private int _0024dZA(ControllerId _1)
	{
		foreach (ConfigDataSouShenCardCustomBuf item in _0024eZA(_1, SouShenCardCustomBufType.SouShenCardCustomBufType_LossHpWhenActorDead))
		{
			if (item.FuncParams.Count > 0)
			{
				return item.FuncParams.get_Item(0);
			}
		}
		return 0;
	}

	private int _0024DZA(ControllerId _1)
	{
		foreach (ConfigDataSouShenCardCustomBuf item in _0024eZA(_1, SouShenCardCustomBufType.SouShenCardCustomBufType_LossHpWhenActorDead))
		{
			if (item.FuncParams.Count > 1)
			{
				return item.FuncParams.get_Item(1);
			}
		}
		return 0;
	}

	private IEnumerable<ConfigDataSouShenCardCustomBuf> _0024eZA(ControllerId _1, SouShenCardCustomBufType _1)
	{
		CustomBufEnvInfo customBufEnvInfo = _0024Dw.Find((CustomBufEnvInfo customBufEnvInfo2) => customBufEnvInfo2.ControllerId == _1);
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

	private int _0024EZA(ControllerId _1)
	{
		foreach (ConfigDataSouShenCardCustomBuf item in _0024eZA(_1, SouShenCardCustomBufType.SouShenCardCustomBufType_FirstActorCharge))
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
		foreach (ConfigDataSouShenCardCustomBuf item in _0024eZA(_1, SouShenCardCustomBufType.SouShenCardCustomBufType_FirstActorCharge))
		{
			if (item.FuncParams.Count > 1)
			{
				return item.FuncParams.get_Item(1);
			}
		}
		return 0;
	}
}
