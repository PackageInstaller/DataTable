using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class BattleCompPlayerEnv4SouShenCard(IBattleCompOwner p1, List<PlayerEnvironmentInfo> p2) : BattleCompPlayerEnv(p1, p2), IBattleEventProcessor
{
	public class CustomBufInfo
	{
		[CompilerGenerated]
		private int _0024yw;

		[CompilerGenerated]
		private SouShenCardCustomBufType _0024Yw;

		[CompilerGenerated]
		private ConfigDataSouShenCardCustomBuf _0024zw;

		public int BuffId
		{
			[CompilerGenerated]
			get
			{
				return _0024yw;
			}
			[CompilerGenerated]
			set
			{
				_0024yw = value;
			}
		}

		public SouShenCardCustomBufType CustomBufType
		{
			[CompilerGenerated]
			get
			{
				return _0024Yw;
			}
			[CompilerGenerated]
			set
			{
				_0024Yw = value;
			}
		}

		public ConfigDataSouShenCardCustomBuf Config
		{
			[CompilerGenerated]
			get
			{
				return _0024zw;
			}
			[CompilerGenerated]
			set
			{
				_0024zw = value;
			}
		}
	}

	public class CustomBufEnvInfo
	{
		[CompilerGenerated]
		private string _0024Zw;

		[CompilerGenerated]
		private ControllerId _0024aW;

		public readonly List<CustomBufInfo> CustomBufs = new List<CustomBufInfo>();

		public string UserId
		{
			[CompilerGenerated]
			get
			{
				return _0024Zw;
			}
			[CompilerGenerated]
			set
			{
				_0024Zw = value;
			}
		}

		public ControllerId ControllerId
		{
			[CompilerGenerated]
			get
			{
				return _0024aW;
			}
			[CompilerGenerated]
			set
			{
				_0024aW = value;
			}
		}
	}

	private readonly List<CustomBufEnvInfo> _0024xw = new List<CustomBufEnvInfo>();

	private IBattleCompProcessQueue _0024Xw;

	protected IBattleCompActorContainer m_compActorContainer;

	protected IBattleCompFightBase m_compFight;

	protected IBattleCompMap m_compMap;

	protected IBattleCompSouShenCardGroup m_compCardGroup;

	protected readonly Dictionary<ControllerId, int> m_eachTurnChangeActorCount = new Dictionary<ControllerId, int>();

	public override bool _0024IVC()
	{
		if (!base._0024IVC())
		{
			return false;
		}
		_0024Xw = m_owner._0024sDd();
		m_compActorContainer = m_owner._0024tDd();
		m_compFight = m_owner._0024VDd();
		m_compMap = m_owner._0024SDd();
		m_compCardGroup = m_owner._0024Ded();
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
						ControllerId controllerId = m_compFormationSetup._0024yMA(playerEnvironmentInfo.UserId);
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
				_0024xw.Add(customBufEnvInfo);
			}
		}
		return true;
	}

	private void _0024Cab()
	{
		foreach (KeyValuePair<string, List<int>> item in m_compFormationSetup._0024VyC())
		{
			string userId = item.Key;
			PlayerEnvironmentInfo playerEnvironmentInfo = m_playerEnvironmentInfos.FirstOrDefault((PlayerEnvironmentInfo p1) => p1.UserId == userId);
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
				if (playerEnvironmentInfo.EnvBuffs.FindIndex((PlayerEnvironmentInfo.BuffInfo p1) => p1.SrcType == BufSrcType.SouShenCardCustomBuf && p1.BuffId == bufId) < 0)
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

	public override IEnumerable<IBufProvider> _0024TGd(BattleActorChar p1)
	{
		foreach (IBufProvider item in base._0024TGd(p1))
		{
			yield return item;
		}
		if (p1._0024HJC())
		{
			yield break;
		}
		foreach (ConfigDataSouShenCardCustomBuf item2 in _0024kab(p1._0024sKC(), SouShenCardCustomBufType.SouShenCardCustomBufType_AddBattleBuf))
		{
			yield return new PlayerEnvBufProvider(BufSrcType.SouShenCardCustomBuf, item2.FuncParams.get_Item(0));
		}
	}

	public override bool _0024vGd(ControllerId p1, BattleActorBase p2)
	{
		int num = _0024Kab(p1);
		if (num <= 0)
		{
			return false;
		}
		if (m_eachTurnChangeActorCount.TryGetValue(p1, out var value))
		{
			if (value >= num)
			{
				return false;
			}
			m_eachTurnChangeActorCount.set_Item(p1, value + 1);
		}
		else
		{
			m_eachTurnChangeActorCount.Add(p1, 1);
		}
		int num2 = _0024lab(p1);
		if (num2 > 0)
		{
			p2._0024AHC(num2, 0, -1, BufSrcType.SouShenCardCustomBuf, null, null, null, null);
		}
		return true;
	}

	public override IEnumerable<int> _0024wGd(ControllerId p1)
	{
		int num = _0024jab(p1);
		if (num > 0)
		{
			yield return num;
		}
	}

	public void _0024dab(ControllerId p1, int p2)
	{
		ConfigDataSouShenCardCustomBuf configDataSouShenCardCustomBuf = ConfigDataLoader.Instance.GetConfigDataSouShenCardCustomBuf(p2);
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
			ControllerId controllerId = m_compFormationSetup._0024yMA(playerEnvironmentInfo.UserId);
			if (controllerId == p1)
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
					BuffId = p2,
					CustomBufType = configDataSouShenCardCustomBuf.BufType,
					Config = configDataSouShenCardCustomBuf
				});
			}
		}
		if (customBufEnvInfo != null)
		{
			_0024xw.Add(customBufEnvInfo);
		}
	}

	public IEnumerable<int> _0024Dab(ControllerId p1)
	{
		foreach (ConfigDataSouShenCardCustomBuf item in _0024kab(p1, SouShenCardCustomBufType.SouShenCardCustomBufType_AddCardBuf))
		{
			yield return item.FuncParams.get_Item(0);
		}
	}

	public int _0024eab(ControllerId p1, SouShenCardCustomConfigDataType p2)
	{
		foreach (ConfigDataSouShenCardCustomBuf item in _0024kab(p1, SouShenCardCustomBufType.SouShenCardCustomBufType_CustomConfigData))
		{
			for (int i = 0; i < item.FuncParams.Count; i += 2)
			{
				if (item.FuncParams.get_Item(i) == (int)p2)
				{
					return item.FuncParams.get_Item(i + 1);
				}
			}
		}
		return 0;
	}

	private List<CustomBufInfo> _0024Eab(string p1)
	{
		return _0024xw.Find((CustomBufEnvInfo customBufEnvInfo) => customBufEnvInfo.UserId == p1)?.CustomBufs;
	}

	public void _0024lVC(BattleEvent p1)
	{
		if (p1._0024bzA() == BattleEventType.BattleEventType_OnBattleTurnStart)
		{
			m_eachTurnChangeActorCount.Clear();
			_0024fab(p1);
			_0024hab(p1);
		}
		else if (p1._0024bzA() == BattleEventType.BattleEventType_SouShen_EndTurn)
		{
			_0024iab(p1);
		}
		else if (p1._0024bzA() == BattleEventType.BattleEventType_OnActorDie)
		{
			_0024Iab(p1);
		}
	}

	private void _0024fab(BattleEvent p1)
	{
		if (!(p1 is BattleEventOnBattleTurnStart { Turn: >=1 }))
		{
			return;
		}
		foreach (ConfigDataSouShenCardCustomBuf item in _0024kab(ControllerId.ControllerId_AttackPlayer0, SouShenCardCustomBufType.SouShenCardCustomBufType_RandomGroundBuf))
		{
			int p2 = item.FuncParams.get_Item(0);
			int p3 = 1;
			int p4 = 1;
			if (item.FuncParams.Count >= 3)
			{
				p3 = item.FuncParams.get_Item(1);
				p4 = item.FuncParams.get_Item(2);
			}
			else if (item.FuncParams.Count >= 2)
			{
				p4 = item.FuncParams.get_Item(1);
			}
			_0024Gab(p2, p3, p4);
		}
	}

	private int _0024Fab(int p1)
	{
		int num = 0;
		foreach (BattleActorChar item in m_compActorContainer._0024rVC())
		{
			if (item._0024FJC() && item is BattleActorGroundBuf battleActorGroundBuf && battleActorGroundBuf.Config.ID == p1)
			{
				num++;
			}
		}
		return num;
	}

	private Grid2D _0024gab(int p1)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		BattleGrid[,] array = m_compMap._0024XEC();
		foreach (BattleGrid battleGrid in array)
		{
			BattleActorChar battleActorChar = battleGrid._0024JH();
			if (battleActorChar == null || !battleActorChar._0024HJC())
			{
				BattleActorGroundBuf battleActorGroundBuf = battleGrid._0024OH();
				if ((battleActorGroundBuf == null || battleActorGroundBuf.Config.ID != p1) && m_compActorContainer._0024dVC(BattleDir.BattleDir_Up, battleGrid._0024DH(), p1))
				{
					list.Add(battleGrid);
				}
			}
		}
		if (list.Count == 0)
		{
			return Grid2D.Null;
		}
		int index = m_compBasicCtx._0024aEC(list.Count);
		return list.get_Item(index)._0024DH();
	}

	private void _0024Gab(int p1, int p2, int p3)
	{
		if (_0024Fab(p1) >= p3)
		{
			return;
		}
		_0024Xw._0024tAb(null, ProcessType.ProcessType_BlockBar);
		_0024Xw._0024tAb(null, ProcessType.ProcessType_SummonGroupStart);
		for (int i = 0; i < p2; i++)
		{
			Grid2D p4 = _0024gab(p1);
			if (Grid2D._0024hFb(p4, Grid2D.Null))
			{
				DebugUtility._0024WDb("GenerateGroundBuf failed, groundBufId:{0}, pos is null", p1);
				continue;
			}
			_0024Xw._0024tAb(null, ProcessType.ProcessType_SummonOnceStart);
			if (m_compFight._0024fAd(p1, 7, 0, p4.X, p4.Y, 0, out var p5, out var p6, null))
			{
				_0024Xw._0024QAb(null, p5);
			}
			else
			{
				DebugUtility._0024WDb("GenerateGroundBuf failed, groundBufId:{0}, errCode:{1}", p1, p6);
			}
			_0024Xw._0024tAb(null, ProcessType.ProcessType_SummonOnceEnd);
		}
		_0024Xw._0024tAb(null, ProcessType.ProcessType_SummonGroupEnd);
		_0024Xw._0024tAb(null, ProcessType.ProcessType_BlockBar);
		_0024Xw._0024REC();
	}

	private void _0024hab(BattleEvent p1)
	{
		if (!(p1 is BattleEventOnBattleTurnStart battleEventOnBattleTurnStart))
		{
			return;
		}
		int num = battleEventOnBattleTurnStart.Turn + 1;
		foreach (ConfigDataSouShenCardCustomBuf item in _0024kab(ControllerId.ControllerId_AttackPlayer0, SouShenCardCustomBufType.SouShenCardCustomBufType_ExchangeHandCard))
		{
			int num2 = item.FuncParams.get_Item(0);
			if (num2 == 0 || (num2 == 1 && num % 2 == 1) || (num2 == 2 && num % 2 == 0))
			{
				_0024Hab();
			}
		}
	}

	private void _0024Hab()
	{
		m_compCardGroup._0024YWC();
	}

	private void _0024iab(BattleEvent p1)
	{
		if (!(p1 is BattleEventOnSouShenEndTurn battleEventOnSouShenEndTurn))
		{
			return;
		}
		foreach (ConfigDataSouShenCardCustomBuf item in _0024kab(battleEventOnSouShenEndTurn.ControllerId, SouShenCardCustomBufType.SouShenCardCustomBufType_RemainNumCardWhenEnd))
		{
			int p2 = item.FuncParams.get_Item(0);
			m_compCardGroup._0024AxC(battleEventOnSouShenEndTurn.ControllerId, p2);
		}
	}

	private void _0024Iab(BattleEvent p1)
	{
		if (!(p1 is BattleEventOnActorDie battleEventOnActorDie))
		{
			return;
		}
		ControllerId controllerId = battleEventOnActorDie.DeadActor._0024sKC();
		int num = _0024jab(controllerId);
		if (num == 0)
		{
			return;
		}
		BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = m_compActorContainer._0024EVC(controllerId);
		if (battleActorSouShenMonsterRefiner != null)
		{
			if (battleActorSouShenMonsterRefiner._0024ihC(num) is ActorBufTriggerable actorBufTriggerable)
			{
				actorBufTriggerable._0024QlC();
			}
			int p2 = _0024Jab(controllerId);
			m_owner._0024sDd()._0024Fbb(controllerId, p2);
		}
	}

	private int _0024jab(ControllerId p1)
	{
		foreach (ConfigDataSouShenCardCustomBuf item in _0024kab(p1, SouShenCardCustomBufType.SouShenCardCustomBufType_LossHpWhenActorDead))
		{
			if (item.FuncParams.Count > 0)
			{
				return item.FuncParams.get_Item(0);
			}
		}
		return 0;
	}

	private int _0024Jab(ControllerId p1)
	{
		foreach (ConfigDataSouShenCardCustomBuf item in _0024kab(p1, SouShenCardCustomBufType.SouShenCardCustomBufType_LossHpWhenActorDead))
		{
			if (item.FuncParams.Count > 1)
			{
				return item.FuncParams.get_Item(1);
			}
		}
		return 0;
	}

	private IEnumerable<ConfigDataSouShenCardCustomBuf> _0024kab(ControllerId p1, SouShenCardCustomBufType p2)
	{
		CustomBufEnvInfo customBufEnvInfo = _0024xw.Find((CustomBufEnvInfo customBufEnvInfo2) => customBufEnvInfo2.ControllerId == p1);
		if (customBufEnvInfo == null)
		{
			yield break;
		}
		foreach (CustomBufInfo customBuf in customBufEnvInfo.CustomBufs)
		{
			if (customBuf.CustomBufType == p2)
			{
				yield return customBuf.Config;
			}
		}
	}

	private int _0024Kab(ControllerId p1)
	{
		foreach (ConfigDataSouShenCardCustomBuf item in _0024kab(p1, SouShenCardCustomBufType.SouShenCardCustomBufType_FirstActorCharge))
		{
			if (item.FuncParams.Count > 0)
			{
				return item.FuncParams.get_Item(0);
			}
		}
		return 0;
	}

	private int _0024lab(ControllerId p1)
	{
		foreach (ConfigDataSouShenCardCustomBuf item in _0024kab(p1, SouShenCardCustomBufType.SouShenCardCustomBufType_FirstActorCharge))
		{
			if (item.FuncParams.Count > 1)
			{
				return item.FuncParams.get_Item(1);
			}
		}
		return 0;
	}
}
