using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class FacilityItemUIController : UIControllerBase
{
	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_facilityUIState;

	[AutoBind("./Bg/FacilititeName/NameText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_facilityName;

	[AutoBind("./Bg/FacilititeDesc", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_facilityDesc;

	[AutoBind("./Bg/FacilititeTime", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_facilityTurns;

	[AutoBind("./Bg/FacilititeName/BG", AutoBindAttribute.InitState.NotInit, true)]
	protected GameObject m_enemySign;

	public void ShowActor(BattleActorChar p1)
	{
		UpdateEnemySign(p1);
		if (p1 == null)
		{
			HideFacilityInfo();
			return;
		}
		m_facilityDesc.text = "";
		m_facilityName.text = "";
		if (p1 is BattleActorFacilitie)
		{
			BattleActorFacilitie battleActorFacilitie = p1 as BattleActorFacilitie;
			if (battleActorFacilitie.Config.States.Count > 0)
			{
				ConfigDataFacilitieStateInfo configDataFacilitieStateInfo = null;
				configDataFacilitieStateInfo = ((battleActorFacilitie.CurrentState != null) ? battleActorFacilitie.CurrentState.Config : ConfigDataLoader.Instance.GetConfigDataFacilitieStateInfo(battleActorFacilitie.Config.States.get_Item(0)));
				if (configDataFacilitieStateInfo != null)
				{
					string text = ConfigDataUtils._0024Shb(configDataFacilitieStateInfo.BuffDescStrKey);
					if (string.IsNullOrEmpty(text))
					{
						HideFacilityInfo();
						return;
					}
					if (!string.IsNullOrEmpty(configDataFacilitieStateInfo.DescDynamic))
					{
						if (configDataFacilitieStateInfo.DynamicType == FacilitieStateDynamicType.FacilitieStateDynamicType_None)
						{
							BattleActorChar stashedActor = battleActorFacilitie.StashedActor;
							if (stashedActor != null)
							{
								ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(stashedActor._0024mGC());
								string text2 = string.Format(configDataFacilitieStateInfo.DescDynamic, configDataCharacterInfo.Name);
								text = text + "\n" + text2;
							}
						}
						else if (configDataFacilitieStateInfo.DynamicType == FacilitieStateDynamicType.FacilitieStateDynamicType_Weapon && battleActorFacilitie.Master != null)
						{
							string text3 = string.Format(configDataFacilitieStateInfo.DescDynamic, battleActorFacilitie.Master._0024EI().Name);
							text = text + "\n" + text3;
						}
					}
					m_facilityDesc.text = text;
					m_facilityName.text = ConfigDataUtils._0024Shb(configDataFacilitieStateInfo.NameDescStrKey);
				}
			}
			if (battleActorFacilitie.ElapseTurn >= 0)
			{
				m_facilityTurns.text = $"{battleActorFacilitie.ElapseTurn.ToString()}{ConfigDataUtils._0024thb(StringTableId.StringTableId_TurnTip)}";
			}
			else
			{
				m_facilityTurns.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_Forever);
			}
		}
		else if (p1 is BattleActorGroundBuf)
		{
			BattleActorGroundBuf battleActorGroundBuf = p1 as BattleActorGroundBuf;
			m_facilityDesc.text = ConfigDataUtils._0024Shb(battleActorGroundBuf.Config.BuffDescStrKey);
			m_facilityName.text = ConfigDataUtils._0024Shb(battleActorGroundBuf.Config.NameDescStrKey);
			if (battleActorGroundBuf.ElapseTurn >= 0)
			{
				m_facilityTurns.text = $"{battleActorGroundBuf.ElapseTurn}{ConfigDataUtils._0024thb(StringTableId.StringTableId_TurnTip)}";
			}
			else
			{
				m_facilityTurns.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_Forever);
			}
		}
		else if (p1 is BattleActorWeatherBuf)
		{
			BattleActorWeatherBuf battleActorWeatherBuf = p1 as BattleActorWeatherBuf;
			ConfigDataWeatherBufLevelInfo configDataWeatherBufLevelInfo = ConfigDataLoader.Instance.GetConfigDataWeatherBufLevelInfo(battleActorWeatherBuf.WeatherBufLevelInfoId);
			if (configDataWeatherBufLevelInfo != null)
			{
				m_facilityName.text = ConfigDataUtils._0024Shb(configDataWeatherBufLevelInfo.NameDescStrKey);
				m_facilityDesc.text = ConfigDataUtils._0024Shb(configDataWeatherBufLevelInfo.BuffDescStrKey);
			}
			if (battleActorWeatherBuf.ElapseTurn >= 0)
			{
				m_facilityTurns.text = $"{battleActorWeatherBuf.ElapseTurn}{ConfigDataUtils._0024thb(StringTableId.StringTableId_TurnTip)}";
			}
			else
			{
				m_facilityTurns.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_Forever);
			}
		}
		else if (p1 is BattleActorEnclosureBuf)
		{
			BattleActorEnclosureBuf battleActorEnclosureBuf = p1 as BattleActorEnclosureBuf;
			ShowEnclosureInfo(battleActorEnclosureBuf, ConfigDataLoader.Instance.GetConfigDataEnclosureBufLevelInfo(battleActorEnclosureBuf.EnclosureBufLevelInfoId), battleActorEnclosureBuf.ElapseTurn);
			return;
		}
		m_facilityUIState.SetToUIStateExtra("On");
	}

	public void ShowEnclosureInfo(BattleActorEnclosureBuf p1, ConfigDataEnclosureBufLevelInfo p2, int p3)
	{
		if (p1 == null || p2 == null)
		{
			HideFacilityInfo();
			return;
		}
		UpdateEnemySign(p1);
		m_facilityName.text = ConfigDataUtils._0024Shb(p2.NameDescStrKey);
		m_facilityDesc.text = ConfigDataUtils._0024Shb(p2.BuffDescStrKey);
		m_facilityTurns.text = ((p3 < 0) ? ConfigDataUtils._0024thb(StringTableId.StringTableId_Forever) : $"{p3}{ConfigDataUtils._0024thb(StringTableId.StringTableId_TurnTip)}");
		m_facilityUIState.SetToUIStateExtra("On");
	}

	public void ShowFacilityInfo(string p1, string p2)
	{
		UpdateEnemySign(null);
		if (string.IsNullOrEmpty(p2))
		{
			HideFacilityInfo();
			return;
		}
		m_facilityName.text = p1;
		m_facilityDesc.text = p2;
		m_facilityTurns.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_Forever);
		m_facilityUIState.SetToUIStateExtra("On");
	}

	public void HideFacilityInfo()
	{
		m_facilityUIState.SetToUIStateExtra("Off");
	}

	private void UpdateEnemySign(BattleActorChar p1)
	{
		bool p2 = p1 != null && (p1 is BattleActorFacilitie || p1 is BattleActorGroundBuf || p1 is BattleActorEnclosureBuf) && BattleCampHelper._0024gEb(p1._0024BGC()) != BattleCamp.Neutral && !TeamUtility.IsFriendTeamType(p1._0024BGC());
		m_enemySign.SetActiveSafely(p2);
	}
}
