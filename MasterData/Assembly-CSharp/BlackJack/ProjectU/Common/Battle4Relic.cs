using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4Relic : Battle4SinglePlayer, IRelicBattleEnv
{
	private ConfigDataRelicBattleEntryInfo _0024IV;

	private ConfigDataRelicBattleLevelInfo _0024jV;

	private ConfigDataRelicBattleRelicInfo _0024JV;

	private Grid2D? _0024kV;

	private BattleActorChar _0024KV;

	public Battle4Relic(IPropertiesCalculaterPool _1 = null)
		: base(_1)
	{
	}

	public Battle4Relic(BattleRecordExtraInfo _1, IPropertiesCalculaterPool _1 = null)
		: base(_1)
	{
		if (_1 != null && _1 is BattleRecordRelicExtraInfo battleRecordRelicExtraInfo)
		{
			_0024IV = ConfigDataLoader.Instance.GetConfigDataRelicBattleEntryInfo(battleRecordRelicExtraInfo.m_entryId);
			_0024jV = ConfigDataLoader.Instance.GetConfigDataRelicBattleLevelInfo(battleRecordRelicExtraInfo.m_levelId);
			_0024JV = ConfigDataLoader.Instance.GetConfigDataRelicBattleRelicInfo(battleRecordRelicExtraInfo.m_relicId);
		}
	}

	protected override bool _0024bCd(BattleInitInfo _1)
	{
		if (_1.m_battleParams.Count > 2)
		{
			int num = _1.m_battleParams.get_Item(0);
			_0024IV = ConfigDataLoader.Instance.GetConfigDataRelicBattleEntryInfo(num);
			int num2 = _1.m_battleParams.get_Item(1);
			_0024jV = ConfigDataLoader.Instance.GetConfigDataRelicBattleLevelInfo(num2);
			int num3 = _1.m_battleParams.get_Item(2);
			_0024JV = ConfigDataLoader.Instance.GetConfigDataRelicBattleRelicInfo(num3);
		}
		if (_0024IV == null)
		{
			DebugUtility._0024rdb("Battle4Relic OnInit failed, m_entryConfig == null");
			return false;
		}
		if (_0024jV == null)
		{
			DebugUtility._0024rdb("Battle4Relic OnInit failed, m_levelConfig == null");
			return false;
		}
		if (_0024JV == null)
		{
			DebugUtility._0024rdb("Battle4Relic OnInit failed, m_relicConfig == null");
			return false;
		}
		if (!base._0024bCd(_1))
		{
			return false;
		}
		_0024wYA();
		return true;
	}

	protected override BattleCompFormationSetupBase _0024Xcd()
	{
		return new BattleCompFormationSetupRelicBattle(this, m_playerTeamInitFormations, m_formationConfirmTimeout, this);
	}

	protected override BattleCompAchievement _0024nCd()
	{
		return new BattleCompAchievement4Relic(this, m_completedAchievementIds, this);
	}

	protected override BattleCompParticularBufProvider _0024NCd()
	{
		return new BattleCompParticularBufProvider4Relic(this, m_attackCampParticularBufInfos, m_defendCampParticularBufInfos, this);
	}

	private void _0024wYA()
	{
		if (m_compRecord._0024XAd().m_extraInfo == null)
		{
			BattleRecordRelicExtraInfo extraInfo = new BattleRecordRelicExtraInfo
			{
				m_entryId = _0024IV.ID,
				m_levelId = _0024jV.ID,
				m_relicId = _0024JV.ID
			};
			m_compRecord._0024XAd().m_extraInfo = extraInfo;
		}
	}

	private Grid2D _0024BFd()
	{
		if (!_0024kV.HasValue)
		{
			List<ConfActorPose> list = m_compFormationSetup._0024GXC();
			if (list == null || _0024jV.RelicPos >= list.Count)
			{
				_0024kV = Grid2D.Null;
			}
			else
			{
				ConfActorPose confActorPose = list.get_Item(_0024jV.RelicPos);
				_0024kV = new Grid2D(confActorPose.X, confActorPose.Y);
			}
		}
		return _0024kV.Value;
	}

	Grid2D IRelicBattleEnv._0024yfd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $BFd
		return this._0024BFd();
	}

	public BattleActorChar _0024Yfd()
	{
		return _0024KV;
	}

	private void _0024cFd(BattleActorChar _1)
	{
		if (_0024KV != null)
		{
			DebugUtility._0024rdb("SetRelicActor failed, actorId:{0}", _0024KV._0024AFC());
		}
		else
		{
			_0024KV = _1;
		}
	}

	void IRelicBattleEnv._0024zfd(BattleActorChar _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $cFd
		this._0024cFd(_1);
	}

	private bool _0024CFd(int _1)
	{
		if (!_0024IV.RelicCharIds.Contains(_1))
		{
			return _0024IV.YongCharIds.Contains(_1);
		}
		return true;
	}

	bool IRelicBattleEnv._0024Zfd(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $CFd
		return this._0024CFd(_1);
	}

	private int _0024dFd()
	{
		return _0024JV.RefBufId;
	}

	int IRelicBattleEnv._0024aFd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dFd
		return this._0024dFd();
	}

	private List<ConfigDataBattleAchievementInfo> _0024DFd()
	{
		List<ConfigDataBattleAchievementInfo> list = new List<ConfigDataBattleAchievementInfo>();
		foreach (int item in _0024jV.BattleAchievement)
		{
			ConfigDataBattleAchievementInfo configDataBattleAchievementInfo = ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(item);
			if (configDataBattleAchievementInfo != null)
			{
				list.Add(configDataBattleAchievementInfo);
			}
		}
		return list;
	}

	List<ConfigDataBattleAchievementInfo> IRelicBattleEnv._0024AFd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $DFd
		return this._0024DFd();
	}

	public bool _0024bFd(out int _1, out int _1)
	{
		BattleActorChar battleActorChar = _0024Yfd();
		if (battleActorChar == null)
		{
			_1 = 0;
			_1 = 0;
			return false;
		}
		return m_compStat._0024dGd(battleActorChar, out _1, out _1);
	}
}
