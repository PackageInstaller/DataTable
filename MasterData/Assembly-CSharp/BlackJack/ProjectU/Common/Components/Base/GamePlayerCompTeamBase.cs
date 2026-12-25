using System;
using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompTeamBase(IGamePlayerCompOwner p1) : GamePlayerCompBase(p1), IGamePlayerCompTeamBase, IGamePlayerComp, IGamePlayerTeamBase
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
		m_dcBase = _0024NrB()._0024Rrd();
		m_compSecretsDailyCopyBase = _0024NrB()._0024aQD<IGamePlayerCompSecretsDailyCopyBase>("SecretsDailyCopy");
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compSummaryBase = _0024NrB()._0024aQD<IGamePlayerCompSummaryBase>("Summary");
		m_compCharacterBase = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compFuncOpenBase = _0024NrB()._0024aQD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compOldRegionBase = _0024NrB()._0024aQD<IGamePlayerCompOldRegionBase>("OldRegion");
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		return true;
	}

	public override string GetName()
	{
		return "Team";
	}

	public bool _0024mzD(GameFunctionType p1, int p2, TeamSetting p3, out int p4)
	{
		p4 = 0;
		if (p1 <= GameFunctionType.GameFunctionType_None || p2 <= 0 || p3.Authority <= TeamAuthority.None || p3.JoinMinLevel <= 0 || p3.JoinMaxLevel <= 0 || p3.JoinMaxLevel < p3.JoinMinLevel)
		{
			p4 = 6014;
			return false;
		}
		if (!_0024MzD(p1, p2, out p4))
		{
			return false;
		}
		return true;
	}

	public bool _0024MzD(GameFunctionType p1, int p2, out int p3)
	{
		p3 = 0;
		if (!m_compFuncOpenBase._0024dVD(p1, out p3))
		{
			return false;
		}
		switch (p1)
		{
		case GameFunctionType.GameFunctionType_SpiritLight:
		case GameFunctionType.GameFunctionType_CreateLife:
		case GameFunctionType.GameFunctionType_ExpInstance:
		{
			SecretsCopyType p4 = SecretsCopyTypeExtensions._0024ulb(p1);
			if (!m_compSecretsDailyCopyBase._0024ZYD(p4, p2, out p3))
			{
				return false;
			}
			break;
		}
		case GameFunctionType.GameFunctionType_OldRegionTeamBattle:
			if (!m_compOldRegionBase._0024Qbe(p2, p2: true, out p3))
			{
				return false;
			}
			break;
		default:
			p3 = 6014;
			return false;
		}
		return true;
	}

	public bool _0024nzD(GameFunctionType p1, int p2, int p3, out int p4)
	{
		DateTime dateTime = m_compBasicCtxBase._0024PUd();
		p4 = 0;
		int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(ConfigableConstId.ConfigableConstId_TeamViewCD);
		if (dateTime <= m_lastViewTeamTime.AddSeconds(configDataConfigableConstInt))
		{
			p4 = -35;
			return false;
		}
		switch (p1)
		{
		case GameFunctionType.GameFunctionType_None:
			return true;
		case GameFunctionType.GameFunctionType_SpiritLight:
		case GameFunctionType.GameFunctionType_CreateLife:
		case GameFunctionType.GameFunctionType_ExpInstance:
		{
			SecretsCopyType p5 = SecretsCopyTypeExtensions._0024ulb(p1);
			if (p3 != 0 && !m_compSecretsDailyCopyBase._0024YYD(p5, p3))
			{
				p4 = 6016;
				return false;
			}
			break;
		}
		case GameFunctionType.GameFunctionType_OldRegionTeamBattle:
			if (p3 != 0 && !m_compOldRegionBase._0024qbe(p3, p2: true, out p4))
			{
				p4 = 6016;
				return false;
			}
			break;
		default:
			p4 = 6014;
			return false;
		}
		return true;
	}

	public List<TeamViewInfo> _0024NzD(GameFunctionType p1, int p2, int p3)
	{
		List<TeamViewInfo> list = new List<TeamViewInfo>();
		if (p1 == GameFunctionType.GameFunctionType_None)
		{
			foreach (GameFunctionType item in TeamHelper._0024zMb())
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
				GameFunctionType = p1
			});
		}
		foreach (TeamViewInfo item2 in list)
		{
			GameFunctionType gameFunctionType = item2.GameFunctionType;
			if (!m_compFuncOpenBase._0024dVD(gameFunctionType, out var p4))
			{
				continue;
			}
			switch (gameFunctionType)
			{
			case GameFunctionType.GameFunctionType_CreateLife:
			{
				if (p2 == 0)
				{
					item2.SectionIds.AddRange(m_compSecretsDailyCopyBase._0024zYD(SecretsCopyType.SecretsCopyType_CreateLife));
					break;
				}
				ConfigDataCreateLifeInfo configDataCreateLifeInfo = ConfigDataLoader.Instance.GetConfigDataCreateLifeInfo(p2);
				if (configDataCreateLifeInfo == null)
				{
					break;
				}
				if (p3 == 0)
				{
					foreach (int level in configDataCreateLifeInfo.LevelList)
					{
						if (m_compSecretsDailyCopyBase._0024YYD(SecretsCopyType.SecretsCopyType_CreateLife, level))
						{
							item2.SectionIds.Add(level);
						}
					}
				}
				else if (m_compSecretsDailyCopyBase._0024YYD(SecretsCopyType.SecretsCopyType_CreateLife, p3))
				{
					item2.SectionIds.Add(p3);
				}
				break;
			}
			case GameFunctionType.GameFunctionType_SpiritLight:
			{
				if (p2 == 0)
				{
					item2.SectionIds.AddRange(m_compSecretsDailyCopyBase._0024zYD(SecretsCopyType.SecretsCopyType_SpiritLight));
					break;
				}
				ConfigDataSpiritLightInfo configDataSpiritLightInfo = ConfigDataLoader.Instance.GetConfigDataSpiritLightInfo(p2);
				if (configDataSpiritLightInfo == null)
				{
					break;
				}
				if (p3 == 0)
				{
					foreach (int level2 in configDataSpiritLightInfo.LevelList)
					{
						if (m_compSecretsDailyCopyBase._0024YYD(SecretsCopyType.SecretsCopyType_SpiritLight, level2))
						{
							item2.SectionIds.Add(level2);
						}
					}
				}
				else if (m_compSecretsDailyCopyBase._0024YYD(SecretsCopyType.SecretsCopyType_SpiritLight, p3))
				{
					item2.SectionIds.Add(p3);
				}
				break;
			}
			case GameFunctionType.GameFunctionType_ExpInstance:
				if (p2 == 0 && p3 == 0)
				{
					item2.SectionIds.AddRange(m_compSecretsDailyCopyBase._0024zYD(SecretsCopyType.SecretsCopyType_ExpInstance));
				}
				else if (p3 > 0 && m_compSecretsDailyCopyBase._0024YYD(SecretsCopyType.SecretsCopyType_ExpInstance, p3))
				{
					item2.SectionIds.Add(p3);
				}
				break;
			case GameFunctionType.GameFunctionType_OldRegionTeamBattle:
				if (p3 == 0)
				{
					foreach (int allTeamLevelId in ConfigDataOldRegionHelper.GetAllTeamLevelIds())
					{
						if (m_compOldRegionBase._0024qbe(allTeamLevelId, p2: true, out p4))
						{
							item2.SectionIds.Add(allTeamLevelId);
						}
					}
				}
				else if (m_compOldRegionBase._0024qbe(p3, p2: true, out p4))
				{
					item2.SectionIds.Add(p3);
				}
				break;
			}
		}
		return list;
	}

	public TeamSimpleInfo _0024ozD()
	{
		return m_teamSimpleInfo;
	}

	public virtual void _0024KDD()
	{
		m_teamSimpleInfo = null;
	}

	public int _0024OzD()
	{
		if (m_teamSimpleInfo != null)
		{
			return m_teamSimpleInfo.TeamId;
		}
		return 0;
	}

	public bool _0024pzD()
	{
		return _0024OzD() > 0;
	}

	public bool _0024CLc(SecretsCopyType p1, int p2)
	{
		return m_compSecretsDailyCopyBase._0024AzD(p1, p2);
	}

	public TeamSummary _0024PzD(GameFunctionType p1, int p2)
	{
		TeamSummary teamSummary = new TeamSummary();
		teamSummary.Sumamry = m_compSummaryBase._0024izD();
		teamSummary.ShowCharId = m_compBasicCtxBase._0024YjD();
		IStaticActor staticActor = m_compCharacterBase._0024snD(teamSummary.ShowCharId);
		if (staticActor != null)
		{
			teamSummary.WeaponId = staticActor._0024JNd().WeaponId;
			teamSummary.WeaponGrade = staticActor._0024NjC();
		}
		SecretsCopyType secretsCopyType = SecretsCopyTypeExtensions._0024ulb(p1);
		if (secretsCopyType != SecretsCopyType.SecretsCopyType_None)
		{
			teamSummary.HaveSecretsBuff = _0024CLc(secretsCopyType, p2);
		}
		return teamSummary;
	}

	public bool _0024qzD()
	{
		return m_dcBase._0024IkE();
	}

	public void _0024QzD(bool p1)
	{
		m_dcBase._0024jkE(p1);
	}
}
