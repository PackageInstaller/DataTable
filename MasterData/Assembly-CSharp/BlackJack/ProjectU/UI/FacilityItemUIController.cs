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

	public void ShowActor(BattleActorChar _1)
	{
		UpdateEnemySign(_1);
		if (_1 == null)
		{
			HideFacilityInfo();
			return;
		}
		m_facilityDesc.text = "";
		m_facilityName.text = "";
		if (_1 is BattleActorFacilitie)
		{
			BattleActorFacilitie battleActorFacilitie = _1 as BattleActorFacilitie;
			if (battleActorFacilitie.Config.States.Count > 0)
			{
				ConfigDataFacilitieStateInfo configDataFacilitieStateInfo = null;
				configDataFacilitieStateInfo = ((battleActorFacilitie.CurrentState != null) ? battleActorFacilitie.CurrentState.Config : ConfigDataLoader.Instance.GetConfigDataFacilitieStateInfo(battleActorFacilitie.Config.States.get_Item(0)));
				if (configDataFacilitieStateInfo != null)
				{
					string text = ConfigDataUtils._0024kGb(configDataFacilitieStateInfo.BuffDescStrKey);
					if (string.IsNullOrEmpty(text))
					{
						HideFacilityInfo();
						return;
					}
					if (!string.IsNullOrEmpty(configDataFacilitieStateInfo.DescDynamic))
					{
						BattleActorChar stashedActor = battleActorFacilitie.StashedActor;
						if (stashedActor != null)
						{
							ConfigDataCharacterInfo configDataCharacterInfo = ConfigDataLoader.Instance.GetConfigDataCharacterInfo(stashedActor._0024UbC());
							string text2 = string.Format(configDataFacilitieStateInfo.DescDynamic, configDataCharacterInfo.Name);
							text = text + "\n" + text2;
						}
					}
					m_facilityDesc.text = text;
					m_facilityName.text = ConfigDataUtils._0024kGb(configDataFacilitieStateInfo.NameDescStrKey);
				}
			}
			if (battleActorFacilitie.ElapseTurn >= 0)
			{
				m_facilityTurns.text = $"{battleActorFacilitie.ElapseTurn.ToString()}{ConfigDataUtils._0024KGb(StringTableId.StringTableId_TurnTip)}";
			}
			else
			{
				m_facilityTurns.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Forever);
			}
		}
		else if (_1 is BattleActorGroundBuf)
		{
			BattleActorGroundBuf battleActorGroundBuf = _1 as BattleActorGroundBuf;
			m_facilityDesc.text = ConfigDataUtils._0024kGb(battleActorGroundBuf.Config.BuffDescStrKey);
			m_facilityName.text = ConfigDataUtils._0024kGb(battleActorGroundBuf.Config.NameDescStrKey);
			if (battleActorGroundBuf.ElapseTurn >= 0)
			{
				m_facilityTurns.text = $"{battleActorGroundBuf.ElapseTurn}{ConfigDataUtils._0024KGb(StringTableId.StringTableId_TurnTip)}";
			}
			else
			{
				m_facilityTurns.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Forever);
			}
		}
		else if (_1 is BattleActorWeatherBuf)
		{
			BattleActorWeatherBuf battleActorWeatherBuf = _1 as BattleActorWeatherBuf;
			ConfigDataWeatherBufLevelInfo configDataWeatherBufLevelInfo = ConfigDataLoader.Instance.GetConfigDataWeatherBufLevelInfo(battleActorWeatherBuf.WeatherBufLevelInfoId);
			if (configDataWeatherBufLevelInfo != null)
			{
				m_facilityName.text = ConfigDataUtils._0024kGb(configDataWeatherBufLevelInfo.NameDescStrKey);
				m_facilityDesc.text = ConfigDataUtils._0024kGb(configDataWeatherBufLevelInfo.BuffDescStrKey);
			}
			if (battleActorWeatherBuf.ElapseTurn >= 0)
			{
				m_facilityTurns.text = $"{battleActorWeatherBuf.ElapseTurn}{ConfigDataUtils._0024KGb(StringTableId.StringTableId_TurnTip)}";
			}
			else
			{
				m_facilityTurns.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Forever);
			}
		}
		else if (_1 is BattleActorEnclosureBuf)
		{
			BattleActorEnclosureBuf battleActorEnclosureBuf = _1 as BattleActorEnclosureBuf;
			ShowEnclosureInfo(battleActorEnclosureBuf, ConfigDataLoader.Instance.GetConfigDataEnclosureBufLevelInfo(battleActorEnclosureBuf.EnclosureBufLevelInfoId), battleActorEnclosureBuf.ElapseTurn);
			return;
		}
		m_facilityUIState.SetToUIStateExtra("On");
	}

	public void ShowEnclosureInfo(BattleActorEnclosureBuf _1, ConfigDataEnclosureBufLevelInfo _1, int _1)
	{
		if (_1 == null || _1 == null)
		{
			HideFacilityInfo();
			return;
		}
		UpdateEnemySign(_1);
		m_facilityName.text = ConfigDataUtils._0024kGb(_1.NameDescStrKey);
		m_facilityDesc.text = ConfigDataUtils._0024kGb(_1.BuffDescStrKey);
		m_facilityTurns.text = ((_1 < 0) ? ConfigDataUtils._0024KGb(StringTableId.StringTableId_Forever) : $"{_1}{ConfigDataUtils._0024KGb(StringTableId.StringTableId_TurnTip)}");
		m_facilityUIState.SetToUIStateExtra("On");
	}

	public void ShowFacilityInfo(string _1, string _1)
	{
		UpdateEnemySign(null);
		if (string.IsNullOrEmpty(_1))
		{
			HideFacilityInfo();
			return;
		}
		m_facilityName.text = _1;
		m_facilityDesc.text = _1;
		m_facilityTurns.text = ConfigDataUtils._0024KGb(StringTableId.StringTableId_Forever);
		m_facilityUIState.SetToUIStateExtra("On");
	}

	public void HideFacilityInfo()
	{
		m_facilityUIState.SetToUIStateExtra("Off");
	}

	private void UpdateEnemySign(BattleActorChar _1)
	{
		bool flag = _1 != null && (_1 is BattleActorFacilitie || _1 is BattleActorGroundBuf || _1 is BattleActorEnclosureBuf) && BattleCampHelper._0024zDb(_1._0024kbC()) != BattleCamp.Neutral && !TeamUtility.IsFriendTeamType(_1._0024kbC());
		m_enemySign.SetActiveSafely(flag);
	}
}
