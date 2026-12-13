using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompTeamBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompTeamBase, IGamePlayerComp, IGamePlayerTeamBase
{
	protected TeamSimpleInfo m_teamSimpleInfo;

	protected ITeamDataContainerBase m_dcBase;

	protected IGamePlayerCompSecretsDailyCopyBase m_compSecretsDailyCopyBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompSummaryBase m_compSummaryBase;

	protected IGamePlayerCompCharacterBase m_compCharacterBase;

	protected IGamePlayerCompFuncOpenBase m_compFuncOpenBase;

	protected IGamePlayerCompOldRegionBase m_compOldRegionBase;

	protected DateTime m_lastViewTeamTime = DateTime.MinValue;

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		m_dcBase = _0024kPB()._0024MLd();
		m_compSecretsDailyCopyBase = _0024kPB()._0024ikD<IGamePlayerCompSecretsDailyCopyBase>("SecretsDailyCopy");
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compSummaryBase = _0024kPB()._0024ikD<IGamePlayerCompSummaryBase>("Summary");
		m_compCharacterBase = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compFuncOpenBase = _0024kPB()._0024ikD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compOldRegionBase = _0024kPB()._0024ikD<IGamePlayerCompOldRegionBase>("OldRegion");
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		return true;
	}

	public override string GetName()
	{
		return "Team";
	}

	public bool _0024SSD(GameFunctionType _1, int _1, TeamSetting _1, out int _1)
	{
		_1 = 0;
		if (_1 <= GameFunctionType.GameFunctionType_None || _1 <= 0 || _1.Authority <= TeamAuthority.None || _1.JoinMinLevel <= 0 || _1.JoinMaxLevel <= 0 || _1.JoinMaxLevel < _1.JoinMinLevel)
		{
			_1 = 6014;
			return false;
		}
		if (!_0024tSD(_1, _1, out _1))
		{
			return false;
		}
		return true;
	}

	public bool _0024tSD(GameFunctionType _1, int _1, out int _1)
	{
		_1 = 0;
		if (!m_compFuncOpenBase._0024lpD(_1, out _1))
		{
			return false;
		}
		switch (_1)
		{
		case GameFunctionType.GameFunctionType_SpiritLight:
		case GameFunctionType.GameFunctionType_CreateLife:
		case GameFunctionType.GameFunctionType_ExpInstance:
		{
			SecretsCopyType secretsCopyType = SecretsCopyTypeExtensions._0024KKb(_1);
			if (!m_compSecretsDailyCopyBase._0024gSD(secretsCopyType, _1, out _1))
			{
				return false;
			}
			break;
		}
		case GameFunctionType.GameFunctionType_OldRegionTeamBattle:
			if (!m_compOldRegionBase._0024xUD(_1, _1: true, out _1))
			{
				return false;
			}
			break;
		default:
			_1 = 6014;
			return false;
		}
		return true;
	}

	public bool _0024TSD(GameFunctionType _1, int _1, int _1, out int _1)
	{
		DateTime dateTime = m_compBasicCtxBase._0024Jpd();
		_1 = 0;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TeamViewCD);
		if (dateTime <= m_lastViewTeamTime.AddSeconds(configDataConfigableConstInt))
		{
			_1 = -35;
			return false;
		}
		switch (_1)
		{
		case GameFunctionType.GameFunctionType_None:
			return true;
		case GameFunctionType.GameFunctionType_SpiritLight:
		case GameFunctionType.GameFunctionType_CreateLife:
		case GameFunctionType.GameFunctionType_ExpInstance:
		{
			SecretsCopyType secretsCopyType = SecretsCopyTypeExtensions._0024KKb(_1);
			if (_1 != 0 && !m_compSecretsDailyCopyBase._0024fSD(secretsCopyType, _1))
			{
				_1 = 6016;
				return false;
			}
			break;
		}
		case GameFunctionType.GameFunctionType_OldRegionTeamBattle:
			if (_1 != 0 && !m_compOldRegionBase._0024WUD(_1, _1: true, out _1))
			{
				_1 = 6016;
				return false;
			}
			break;
		default:
			_1 = 6014;
			return false;
		}
		return true;
	}

	public List<TeamViewInfo> _0024uSD(GameFunctionType _1, int _1, int _1)
	{
		List<TeamViewInfo> list = new List<TeamViewInfo>();
		if (_1 == GameFunctionType.GameFunctionType_None)
		{
			foreach (GameFunctionType item in TeamHelper._0024Pmb())
			{
				list.Add(new TeamViewInfo
				{
					GameFunctionType = item
				});
			}
		}
		else
		{
			list.Add(new TeamViewInfo
			{
				GameFunctionType = _1
			});
		}
		foreach (TeamViewInfo item2 in list)
		{
			GameFunctionType gameFunctionType = item2.GameFunctionType;
			if (!m_compFuncOpenBase._0024lpD(gameFunctionType, out var _2))
			{
				continue;
			}
			switch (gameFunctionType)
			{
			case GameFunctionType.GameFunctionType_CreateLife:
			{
				if (_1 == 0)
				{
					item2.SectionIds.AddRange(m_compSecretsDailyCopyBase._0024FSD(SecretsCopyType.SecretsCopyType_CreateLife));
					break;
				}
				ConfigDataCreateLifeInfo configDataCreateLifeInfo = ConfigDataLoader.Instance.GetConfigDataCreateLifeInfo(_1);
				if (configDataCreateLifeInfo == null)
				{
					break;
				}
				if (_1 == 0)
				{
					foreach (int level in configDataCreateLifeInfo.LevelList)
					{
						if (m_compSecretsDailyCopyBase._0024fSD(SecretsCopyType.SecretsCopyType_CreateLife, level))
						{
							item2.SectionIds.Add(level);
						}
					}
				}
				else if (m_compSecretsDailyCopyBase._0024fSD(SecretsCopyType.SecretsCopyType_CreateLife, _1))
				{
					item2.SectionIds.Add(_1);
				}
				break;
			}
			case GameFunctionType.GameFunctionType_SpiritLight:
			{
				if (_1 == 0)
				{
					item2.SectionIds.AddRange(m_compSecretsDailyCopyBase._0024FSD(SecretsCopyType.SecretsCopyType_SpiritLight));
					break;
				}
				ConfigDataSpiritLightInfo configDataSpiritLightInfo = ConfigDataLoader.Instance.GetConfigDataSpiritLightInfo(_1);
				if (configDataSpiritLightInfo == null)
				{
					break;
				}
				if (_1 == 0)
				{
					foreach (int level2 in configDataSpiritLightInfo.LevelList)
					{
						if (m_compSecretsDailyCopyBase._0024fSD(SecretsCopyType.SecretsCopyType_SpiritLight, level2))
						{
							item2.SectionIds.Add(level2);
						}
					}
				}
				else if (m_compSecretsDailyCopyBase._0024fSD(SecretsCopyType.SecretsCopyType_SpiritLight, _1))
				{
					item2.SectionIds.Add(_1);
				}
				break;
			}
			case GameFunctionType.GameFunctionType_ExpInstance:
				if (_1 == 0 && _1 == 0)
				{
					item2.SectionIds.AddRange(m_compSecretsDailyCopyBase._0024FSD(SecretsCopyType.SecretsCopyType_ExpInstance));
				}
				else if (_1 > 0 && m_compSecretsDailyCopyBase._0024fSD(SecretsCopyType.SecretsCopyType_ExpInstance, _1))
				{
					item2.SectionIds.Add(_1);
				}
				break;
			case GameFunctionType.GameFunctionType_OldRegionTeamBattle:
				if (_1 == 0)
				{
					foreach (int allTeamLevelId in ConfigDataOldRegionHelper.GetAllTeamLevelIds())
					{
						if (m_compOldRegionBase._0024WUD(allTeamLevelId, _1: true, out _2))
						{
							item2.SectionIds.Add(allTeamLevelId);
						}
					}
				}
				else if (m_compOldRegionBase._0024WUD(_1, _1: true, out _2))
				{
					item2.SectionIds.Add(_1);
				}
				break;
			}
		}
		return list;
	}

	public TeamSimpleInfo _0024USD()
	{
		return m_teamSimpleInfo;
	}

	public virtual void _0024YXd()
	{
		m_teamSimpleInfo = null;
	}

	public int _0024vSD()
	{
		if (m_teamSimpleInfo != null)
		{
			return m_teamSimpleInfo.TeamId;
		}
		return 0;
	}

	public bool _0024VSD()
	{
		return _0024vSD() > 0;
	}

	public bool _0024pic(SecretsCopyType _1, int _1)
	{
		return m_compSecretsDailyCopyBase._0024hSD(_1, _1);
	}

	public TeamSummary _0024wSD(GameFunctionType _1, int _1)
	{
		TeamSummary teamSummary = new TeamSummary();
		teamSummary.Sumamry = m_compSummaryBase._0024OSD();
		teamSummary.ShowCharId = m_compBasicCtxBase._0024ydD();
		IStaticActor staticActor = m_compCharacterBase._0024ahD(teamSummary.ShowCharId);
		if (staticActor != null)
		{
			teamSummary.WeaponId = staticActor._0024fid().WeaponId;
			teamSummary.WeaponGrade = staticActor._0024wDC();
		}
		SecretsCopyType secretsCopyType = SecretsCopyTypeExtensions._0024KKb(_1);
		if (secretsCopyType != SecretsCopyType.SecretsCopyType_None)
		{
			teamSummary.HaveSecretsBuff = _0024pic(secretsCopyType, _1);
		}
		return teamSummary;
	}

	public bool _0024WSD()
	{
		return m_dcBase._0024JcE();
	}

	public void _0024xSD(bool _1)
	{
		m_dcBase._0024kcE(_1);
	}
}
