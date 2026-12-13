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
		m_dcBase = _0024fQB()._0024Pqd();
		m_compSecretsDailyCopyBase = _0024fQB()._0024ypD<IGamePlayerCompSecretsDailyCopyBase>("SecretsDailyCopy");
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compSummaryBase = _0024fQB()._0024ypD<IGamePlayerCompSummaryBase>("Summary");
		m_compCharacterBase = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compFuncOpenBase = _0024fQB()._0024ypD<IGamePlayerCompFuncOpenBase>("FuncOpen");
		m_compOldRegionBase = _0024fQB()._0024ypD<IGamePlayerCompOldRegionBase>("OldRegion");
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		return true;
	}

	public override string GetName()
	{
		return "Team";
	}

	public bool _0024kyD(GameFunctionType _1, int _1, TeamSetting _1, out int _1)
	{
		_1 = 0;
		if (_1 <= GameFunctionType.GameFunctionType_None || _1 <= 0 || _1.Authority <= TeamAuthority.None || _1.JoinMinLevel <= 0 || _1.JoinMaxLevel <= 0 || _1.JoinMaxLevel < _1.JoinMinLevel)
		{
			_1 = 6014;
			return false;
		}
		if (!_0024KyD(_1, _1, out _1))
		{
			return false;
		}
		return true;
	}

	public bool _0024KyD(GameFunctionType _1, int _1, out int _1)
	{
		_1 = 0;
		if (!m_compFuncOpenBase._0024bUD(_1, out _1))
		{
			return false;
		}
		switch (_1)
		{
		case GameFunctionType.GameFunctionType_SpiritLight:
		case GameFunctionType.GameFunctionType_CreateLife:
		case GameFunctionType.GameFunctionType_ExpInstance:
		{
			SecretsCopyType secretsCopyType = SecretsCopyTypeExtensions._0024oKb(_1);
			if (!m_compSecretsDailyCopyBase._0024XXD(secretsCopyType, _1, out _1))
			{
				return false;
			}
			break;
		}
		case GameFunctionType.GameFunctionType_OldRegionTeamBattle:
			if (!m_compOldRegionBase._0024Oae(_1, _1: true, out _1))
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

	public bool _0024lyD(GameFunctionType _1, int _1, int _1, out int _1)
	{
		DateTime dateTime = m_compBasicCtxBase._0024NTd();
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
			SecretsCopyType secretsCopyType = SecretsCopyTypeExtensions._0024oKb(_1);
			if (_1 != 0 && !m_compSecretsDailyCopyBase._0024WXD(secretsCopyType, _1))
			{
				_1 = 6016;
				return false;
			}
			break;
		}
		case GameFunctionType.GameFunctionType_OldRegionTeamBattle:
			if (_1 != 0 && !m_compOldRegionBase._0024oae(_1, _1: true, out _1))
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

	public List<TeamViewInfo> _0024LyD(GameFunctionType _1, int _1, int _1)
	{
		List<TeamViewInfo> list = new List<TeamViewInfo>();
		if (_1 == GameFunctionType.GameFunctionType_None)
		{
			foreach (GameFunctionType item in TeamHelper._0024tmb())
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
			if (!m_compFuncOpenBase._0024bUD(gameFunctionType, out var _2))
			{
				continue;
			}
			switch (gameFunctionType)
			{
			case GameFunctionType.GameFunctionType_CreateLife:
			{
				if (_1 == 0)
				{
					item2.SectionIds.AddRange(m_compSecretsDailyCopyBase._0024xXD(SecretsCopyType.SecretsCopyType_CreateLife));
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
						if (m_compSecretsDailyCopyBase._0024WXD(SecretsCopyType.SecretsCopyType_CreateLife, level))
						{
							item2.SectionIds.Add(level);
						}
					}
				}
				else if (m_compSecretsDailyCopyBase._0024WXD(SecretsCopyType.SecretsCopyType_CreateLife, _1))
				{
					item2.SectionIds.Add(_1);
				}
				break;
			}
			case GameFunctionType.GameFunctionType_SpiritLight:
			{
				if (_1 == 0)
				{
					item2.SectionIds.AddRange(m_compSecretsDailyCopyBase._0024xXD(SecretsCopyType.SecretsCopyType_SpiritLight));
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
						if (m_compSecretsDailyCopyBase._0024WXD(SecretsCopyType.SecretsCopyType_SpiritLight, level2))
						{
							item2.SectionIds.Add(level2);
						}
					}
				}
				else if (m_compSecretsDailyCopyBase._0024WXD(SecretsCopyType.SecretsCopyType_SpiritLight, _1))
				{
					item2.SectionIds.Add(_1);
				}
				break;
			}
			case GameFunctionType.GameFunctionType_ExpInstance:
				if (_1 == 0 && _1 == 0)
				{
					item2.SectionIds.AddRange(m_compSecretsDailyCopyBase._0024xXD(SecretsCopyType.SecretsCopyType_ExpInstance));
				}
				else if (_1 > 0 && m_compSecretsDailyCopyBase._0024WXD(SecretsCopyType.SecretsCopyType_ExpInstance, _1))
				{
					item2.SectionIds.Add(_1);
				}
				break;
			case GameFunctionType.GameFunctionType_OldRegionTeamBattle:
				if (_1 == 0)
				{
					foreach (int allTeamLevelId in ConfigDataOldRegionHelper.GetAllTeamLevelIds())
					{
						if (m_compOldRegionBase._0024oae(allTeamLevelId, _1: true, out _2))
						{
							item2.SectionIds.Add(allTeamLevelId);
						}
					}
				}
				else if (m_compOldRegionBase._0024oae(_1, _1: true, out _2))
				{
					item2.SectionIds.Add(_1);
				}
				break;
			}
		}
		return list;
	}

	public TeamSimpleInfo _0024myD()
	{
		return m_teamSimpleInfo;
	}

	public virtual void _0024ICD()
	{
		m_teamSimpleInfo = null;
	}

	public int _0024MyD()
	{
		if (m_teamSimpleInfo != null)
		{
			return m_teamSimpleInfo.TeamId;
		}
		return 0;
	}

	public bool _0024nyD()
	{
		return _0024MyD() > 0;
	}

	public bool _0024OKc(SecretsCopyType _1, int _1)
	{
		return m_compSecretsDailyCopyBase._0024YXD(_1, _1);
	}

	public TeamSummary _0024NyD(GameFunctionType _1, int _1)
	{
		TeamSummary teamSummary = new TeamSummary();
		teamSummary.Sumamry = m_compSummaryBase._0024gyD();
		teamSummary.ShowCharId = m_compBasicCtxBase._0024WiD();
		IStaticActor staticActor = m_compCharacterBase._0024qmD(teamSummary.ShowCharId);
		if (staticActor != null)
		{
			teamSummary.WeaponId = staticActor._0024HMd().WeaponId;
			teamSummary.WeaponGrade = staticActor._0024RiC();
		}
		SecretsCopyType secretsCopyType = SecretsCopyTypeExtensions._0024oKb(_1);
		if (secretsCopyType != SecretsCopyType.SecretsCopyType_None)
		{
			teamSummary.HaveSecretsBuff = _0024OKc(secretsCopyType, _1);
		}
		return teamSummary;
	}

	public bool _0024oyD()
	{
		return m_dcBase._0024sIE();
	}

	public void _0024OyD(bool _1)
	{
		m_dcBase._0024SIE(_1);
	}
}
