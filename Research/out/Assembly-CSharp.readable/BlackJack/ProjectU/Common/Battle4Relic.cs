using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4Relic : Battle4SinglePlayer, IRelicBattleEnv
{
	private ConfigDataRelicBattleEntryInfo _0024zV;

	private ConfigDataRelicBattleLevelInfo _0024ZV;

	private ConfigDataRelicBattleRelicInfo _0024aw;

	private Grid2D? _0024Aw;

	private BattleActorChar _0024bw;

	public Battle4Relic(IPropertiesCalculaterPool p1 = null)
		: base(p1)
	{
	}

	public Battle4Relic(BattleRecordExtraInfo p1, IPropertiesCalculaterPool p2 = null)
		: base(p2)
	{
		if (p1 != null && p1 is BattleRecordRelicExtraInfo battleRecordRelicExtraInfo)
		{
			_0024zV = ConfigDataLoader.Instance.GetConfigDataRelicBattleEntryInfo(battleRecordRelicExtraInfo.m_entryId);
			_0024ZV = ConfigDataLoader.Instance.GetConfigDataRelicBattleLevelInfo(battleRecordRelicExtraInfo.m_levelId);
			_0024aw = ConfigDataLoader.Instance.GetConfigDataRelicBattleRelicInfo(battleRecordRelicExtraInfo.m_relicId);
		}
	}

	protected override bool _0024dDd(BattleInitInfo p1)
	{
		if (p1.m_battleParams.Count > 2)
		{
			int p2 = p1.m_battleParams.get_Item(0);
			_0024zV = ConfigDataLoader.Instance.GetConfigDataRelicBattleEntryInfo(p2);
			int p3 = p1.m_battleParams.get_Item(1);
			_0024ZV = ConfigDataLoader.Instance.GetConfigDataRelicBattleLevelInfo(p3);
			int p4 = p1.m_battleParams.get_Item(2);
			_0024aw = ConfigDataLoader.Instance.GetConfigDataRelicBattleRelicInfo(p4);
		}
		if (_0024zV == null)
		{
			DebugUtility._0024WDb("Battle4Relic OnInit failed, m_entryConfig == null");
			return false;
		}
		if (_0024ZV == null)
		{
			DebugUtility._0024WDb("Battle4Relic OnInit failed, m_levelConfig == null");
			return false;
		}
		if (_0024aw == null)
		{
			DebugUtility._0024WDb("Battle4Relic OnInit failed, m_relicConfig == null");
			return false;
		}
		if (!base._0024dDd(p1))
		{
			return false;
		}
		_0024AZA();
		return true;
	}

	protected override BattleCompFormationSetupBase _0024Zdd()
	{
		return new BattleCompFormationSetupRelicBattle(this, m_playerTeamInitFormations, m_formationConfirmTimeout, this);
	}

	protected override BattleCompAchievement _0024pDd()
	{
		return new BattleCompAchievement4Relic(this, m_completedAchievementIds, this);
	}

	protected override BattleCompParticularBufProvider _0024PDd()
	{
		return new BattleCompParticularBufProvider4Relic(this, m_attackCampParticularBufInfos, m_defendCampParticularBufInfos, this);
	}

	private void _0024AZA()
	{
		if (m_compRecord._0024YBd().m_extraInfo == null)
		{
			BattleRecordRelicExtraInfo extraInfo = new BattleRecordRelicExtraInfo
			{
				m_entryId = _0024zV.ID,
				m_levelId = _0024ZV.ID,
				m_relicId = _0024aw.ID
			};
			m_compRecord._0024YBd().m_extraInfo = extraInfo;
		}
	}

	private Grid2D _0024DGd()
	{
		if (!_0024Aw.HasValue)
		{
			List<ConfActorPose> list = m_compFormationSetup._0024hYC();
			if (list == null || _0024ZV.RelicPos >= list.Count)
			{
				_0024Aw = Grid2D.Null;
			}
			else
			{
				ConfActorPose confActorPose = list.get_Item(_0024ZV.RelicPos);
				_0024Aw = new Grid2D(confActorPose.X, confActorPose.Y);
			}
		}
		return _0024Aw.Value;
	}

	Grid2D IRelicBattleEnv._0024aGd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $DGd
		return this._0024DGd();
	}

	public BattleActorChar _0024AGd()
	{
		return _0024bw;
	}

	private void _0024eGd(BattleActorChar p1)
	{
		if (_0024bw != null)
		{
			DebugUtility._0024WDb("SetRelicActor failed, actorId:{0}", _0024bw._0024wgC());
		}
		else
		{
			_0024bw = p1;
		}
	}

	void IRelicBattleEnv._0024bGd(BattleActorChar p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $eGd
		this._0024eGd(p1);
	}

	private bool _0024EGd(int p1)
	{
		if (!_0024zV.RelicCharIds.Contains(p1))
		{
			return _0024zV.YongCharIds.Contains(p1);
		}
		return true;
	}

	bool IRelicBattleEnv._0024BGd(int p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $EGd
		return this._0024EGd(p1);
	}

	private int _0024fGd()
	{
		return _0024aw.RefBufId;
	}

	int IRelicBattleEnv._0024cGd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fGd
		return this._0024fGd();
	}

	private List<ConfigDataBattleAchievementInfo> _0024FGd()
	{
		List<ConfigDataBattleAchievementInfo> list = new List<ConfigDataBattleAchievementInfo>();
		foreach (int item in _0024ZV.BattleAchievement)
		{
			ConfigDataBattleAchievementInfo configDataBattleAchievementInfo = ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(item);
			if (configDataBattleAchievementInfo != null)
			{
				list.Add(configDataBattleAchievementInfo);
			}
		}
		return list;
	}

	List<ConfigDataBattleAchievementInfo> IRelicBattleEnv._0024CGd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FGd
		return this._0024FGd();
	}

	public bool _0024dGd(out int p1, out int p2)
	{
		BattleActorChar battleActorChar = _0024AGd();
		if (battleActorChar == null)
		{
			p1 = 0;
			p2 = 0;
			return false;
		}
		return m_compStat._0024fHd(battleActorChar, out p1, out p2);
	}
}
