using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.Resource;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class OpponentFormationUIController : UIControllerBase
{
	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_opponentFormationPanelState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_blackColseButton;

	[AutoBind("./Detail", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_detailPanelState;

	[AutoBind("./Detail/AutoButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_autoButton;

	[AutoBind("./Detail/AttackButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_attackButton;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_opponentFormationColseButton;

	[AutoBind("./Detail/OpponentInfoGroup/PlayerImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_headIcon;

	[AutoBind("./Detail/OpponentInfoGroup/NormalState/PlayerNameText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_nameValue;

	[AutoBind("./Detail/OpponentInfoGroup/NormalState/PlayerLevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_levelValue;

	[AutoBind("./Detail/OpponentInfoGroup/NormalState/ReputationValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_reputationValue;

	[AutoBind("./Detail/OpponentInfoGroup/NormalState/BestPowerValueText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_bestPowerValue;

	[AutoBind("./Detail/MapGroup/MapNameGroup/MapName", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_mapName;

	[AutoBind("./Detail/MapGroup/MapNameGroup/InfoButton", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_mapInfoButton;

	[AutoBind("./Detail/MapGroup/MapInfoGroup", AutoBindAttribute.InitState.NotInit, false)]
	protected CommonUIStateController m_mapInfoUIState;

	[AutoBind("./Detail/MapGroup/MapInfoGroup/CloseBtn", AutoBindAttribute.InitState.NotInit, false)]
	protected ButtonEx m_closeMapInfoButton;

	[AutoBind("./Detail/MapGroup/MapInfoGroup/MapInfoTips/MapImage", AutoBindAttribute.InitState.NotInit, false)]
	protected Image m_mapImage;

	[AutoBind("./Detail/MapGroup/MapInfoGroup/MapInfoTips/WinCondition/DescText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_mapWinConditionDescText;

	[AutoBind("./Detail/MapGroup/MapInfoGroup/MapInfoTips/SceneProperty/DescText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_mapPropertyDescText;

	[AutoBind("./Detail/MapGroup/MapInfoGroup/MapInfoTips/NameText", AutoBindAttribute.InitState.NotInit, false)]
	protected Text m_mapNameText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_mapInfoButton", OnMapInfoButtonClick);
		SetButtonClickListener("m_closeMapInfoButton", OnMapInfoCloseButtonClick);
	}

	public UIProcess CreateShowUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_opponentFormationPanelState, "Show", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateOpponentFormationInfo(ArenaPlayerSimpleInfo p1, int p2, bool p3)
	{
		if (p1 == null)
		{
			return;
		}
		if (p3)
		{
			m_detailPanelState.SetToUIStateExtra("Mystery");
			ConfigDataCharacterShowInfo configDataCharacterShowInfo = ConfigDataLoader.Instance.GetConfigDataCharacterShowInfo(9999970);
			m_headIcon.sprite = ((configDataCharacterShowInfo != null) ? AssetUtility.GetSprite(configDataCharacterShowInfo.Head) : null);
		}
		else
		{
			m_detailPanelState.SetToUIStateExtra("Normal");
			m_nameValue.text = p1.Name;
			m_levelValue.text = p1.Level.ToString();
			m_reputationValue.text = p1.ArenaPoints.ToString();
			m_bestPowerValue.text = p1.DefensiveBattlePower.ToString();
			m_headIcon.sprite = ResourceManager.Instance.LoadAssetSync<Sprite>(UIUtility.GetHeadIconNameByHeadIcon(p1.HeadIcon, p1.BattleShowIcon));
		}
		ConfigDataArenaBattleInfo configDataArenaBattleInfo = ConfigDataLoader.Instance.GetConfigDataArenaBattleInfo(p2);
		if (configDataArenaBattleInfo == null)
		{
			return;
		}
		m_mapName.text = ConfigDataUtils._0024Shb(configDataArenaBattleInfo.NameStrKey);
		m_mapNameText.text = ConfigDataUtils._0024Shb(configDataArenaBattleInfo.NameStrKey);
		m_mapImage.sprite = AssetUtility.GetSprite(configDataArenaBattleInfo.Image);
		m_mapWinConditionDescText.text = configDataArenaBattleInfo.DefendWinCond;
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(configDataArenaBattleInfo.BattleSceneId);
		if (configDataBattleSceneInfo != null)
		{
			ConfigDataBattleAssistInfo configDataBattleAssistInfo = ConfigDataLoader.Instance.GetConfigDataBattleAssistInfo(configDataBattleSceneInfo.DefendBatteAssistId);
			if (configDataBattleAssistInfo != null)
			{
				m_mapPropertyDescText.text = ConfigDataUtils._0024Shb(configDataBattleAssistInfo.AssistDescStrKey);
			}
		}
	}

	public void ShowOrHideOpponentUIPanel(bool p1)
	{
		m_opponentFormationPanelState.SetToUIStateExtra(p1 ? "Show" : "Close", p2: false, p3: true, (bool flag) =>
		{
			m_opponentFormationPanelState.SetActiveSafely(p1);
		});
	}

	private void OnMapInfoButtonClick(UIControllerBase p1)
	{
		m_mapInfoUIState.SetToUIStateExtra("Show");
	}

	private void OnMapInfoCloseButtonClick(UIControllerBase p1)
	{
		m_mapInfoUIState.SetToUIStateExtra("Close");
	}
}
