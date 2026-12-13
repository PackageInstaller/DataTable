using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class Battle4Relic : Battle4SinglePlayer, IRelicBattleEnv
{
	private ConfigDataRelicBattleEntryInfo _0024FV;

	private ConfigDataRelicBattleLevelInfo _0024gV;

	private ConfigDataRelicBattleRelicInfo _0024GV;

	private Grid2D? _0024hV;

	private BattleActorChar _0024HV;

	public Battle4Relic(IPropertiesCalculaterPool _1 = null)
		: base(_1)
	{
	}

	public Battle4Relic(BattleRecordExtraInfo _1, IPropertiesCalculaterPool _1 = null)
		: base(_1)
	{
		if (_1 != null && _1 is BattleRecordRelicExtraInfo battleRecordRelicExtraInfo)
		{
			_0024FV = ConfigDataLoader.Instance.GetConfigDataRelicBattleEntryInfo(battleRecordRelicExtraInfo.m_entryId);
			_0024gV = ConfigDataLoader.Instance.GetConfigDataRelicBattleLevelInfo(battleRecordRelicExtraInfo.m_levelId);
			_0024GV = ConfigDataLoader.Instance.GetConfigDataRelicBattleRelicInfo(battleRecordRelicExtraInfo.m_relicId);
		}
	}

	protected override bool _0024zXC(BattleInitInfo _1)
	{
		if (_1.m_battleParams.Count > 2)
		{
			int num = _1.m_battleParams.get_Item(0);
			_0024FV = ConfigDataLoader.Instance.GetConfigDataRelicBattleEntryInfo(num);
			int num2 = _1.m_battleParams.get_Item(1);
			_0024gV = ConfigDataLoader.Instance.GetConfigDataRelicBattleLevelInfo(num2);
			int num3 = _1.m_battleParams.get_Item(2);
			_0024GV = ConfigDataLoader.Instance.GetConfigDataRelicBattleRelicInfo(num3);
		}
		if (_0024FV == null)
		{
			DebugUtility._0024Pdb("Battle4Relic OnInit failed, m_entryConfig == null");
			return false;
		}
		if (_0024gV == null)
		{
			DebugUtility._0024Pdb("Battle4Relic OnInit failed, m_levelConfig == null");
			return false;
		}
		if (_0024GV == null)
		{
			DebugUtility._0024Pdb("Battle4Relic OnInit failed, m_relicConfig == null");
			return false;
		}
		if (!base._0024zXC(_1))
		{
			return false;
		}
		_0024UYA();
		return true;
	}

	protected override BattleCompFormationSetupBase _0024VXC()
	{
		return new BattleCompFormationSetupRelicBattle(this, m_playerTeamInitFormations, m_formationConfirmTimeout, this);
	}

	protected override BattleCompAchievement _0024lyC()
	{
		return new BattleCompAchievement4Relic(this, m_completedAchievementIds, this);
	}

	protected override BattleCompParticularBufProvider _0024LyC()
	{
		return new BattleCompParticularBufProvider4Relic(this, m_attackCampParticularBufInfos, m_defendCampParticularBufInfos, this);
	}

	private void _0024UYA()
	{
		if (m_compRecord._0024VwC().m_extraInfo == null)
		{
			BattleRecordRelicExtraInfo extraInfo = new BattleRecordRelicExtraInfo
			{
				m_entryId = _0024FV.ID,
				m_levelId = _0024gV.ID,
				m_relicId = _0024GV.ID
			};
			m_compRecord._0024VwC().m_extraInfo = extraInfo;
		}
	}

	private Grid2D _0024ZAd()
	{
		if (!_0024hV.HasValue)
		{
			List<ConfActorPose> list = m_compFormationSetup._0024etC();
			if (list == null || _0024gV.RelicPos >= list.Count)
			{
				_0024hV = Grid2D.Null;
			}
			else
			{
				ConfActorPose confActorPose = list.get_Item(_0024gV.RelicPos);
				_0024hV = new Grid2D(confActorPose.X, confActorPose.Y);
			}
		}
		return _0024hV.Value;
	}

	Grid2D IRelicBattleEnv._0024wAd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ZAd
		return this._0024ZAd();
	}

	public BattleActorChar _0024WAd()
	{
		return _0024HV;
	}

	private void _0024abd(BattleActorChar _1)
	{
		if (_0024HV != null)
		{
			DebugUtility._0024Pdb("SetRelicActor failed, actorId:{0}", _0024HV._0024EbC());
		}
		else
		{
			_0024HV = _1;
		}
	}

	void IRelicBattleEnv._0024xAd(BattleActorChar _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $abd
		this._0024abd(_1);
	}

	private bool _0024Abd(int _1)
	{
		if (!_0024FV.RelicCharIds.Contains(_1))
		{
			return _0024FV.YongCharIds.Contains(_1);
		}
		return true;
	}

	bool IRelicBattleEnv._0024XAd(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Abd
		return this._0024Abd(_1);
	}

	private int _0024bbd()
	{
		return _0024GV.RefBufId;
	}

	int IRelicBattleEnv._0024yAd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bbd
		return this._0024bbd();
	}

	private List<ConfigDataBattleAchievementInfo> _0024Bbd()
	{
		List<ConfigDataBattleAchievementInfo> list = new List<ConfigDataBattleAchievementInfo>();
		foreach (int item in _0024gV.BattleAchievement)
		{
			ConfigDataBattleAchievementInfo configDataBattleAchievementInfo = ConfigDataLoader.Instance.GetConfigDataBattleAchievementInfo(item);
			if (configDataBattleAchievementInfo != null)
			{
				list.Add(configDataBattleAchievementInfo);
			}
		}
		return list;
	}

	List<ConfigDataBattleAchievementInfo> IRelicBattleEnv._0024YAd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Bbd
		return this._0024Bbd();
	}

	public bool _0024zAd(out int _1, out int _1)
	{
		BattleActorChar battleActorChar = _0024WAd();
		if (battleActorChar == null)
		{
			_1 = 0;
			_1 = 0;
			return false;
		}
		return m_compStat._0024bcd(battleActorChar, out _1, out _1);
	}
}
