using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class CloudGallerySelectDifficultyUI : UIControllerBase
{
	public CloudGalleryDifficultyType m_selectHardDifficulty;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_mainUIState;

	[AutoBind("./Detail/CloseButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_backBtn;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_confirmBtn;

	[AutoBind("./Detail/CancelButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_cancelBtn;

	[AutoBind("./Detail/MidGroup/NormalGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_normalBtn;

	[AutoBind("./Detail/MidGroup/HardGroup", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_hardBtn;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_blackBGButton;

	[AutoBind("./Detail/ButtonGroup/AmountGroup/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bonusPerActorText;

	[AutoBind("./Detail/ButtonGroup/AmountGroup01/Text (1)", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_bonusPerBattleText;

	[AutoBind("./Detail/MidGroup/NormalGroup/LevelGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_normallevelText;

	[AutoBind("./Detail/MidGroup/HardGroup/LevelGroup/LevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_hardlevelText;

	[AutoBind("./Detail/MidGroup/NormalGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_normalBtnGroup;

	[AutoBind("./Detail/MidGroup/HardGroup", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_hardBtnGroup;

	[AutoBind("./Detail/MidGroup/NormalGroup/TagImage", AutoBindAttribute.InitState.Inactive, false)]
	public Image m_tagImage1;

	[AutoBind("./Detail/MidGroup/HardGroup/TagImage", AutoBindAttribute.InitState.Inactive, false)]
	public Image m_tagImage2;

	[AutoBind("./Detail/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	public const string m_resPath = "Assets/GameProject/RuntimeAssets/UI/UIPrefab/YiShiJiHuiPrefab_ABS/YIShiJiHuiDifficultySelectionUIPrefab.prefab";

	public UIProcess ShowMainUI(bool p1)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_mainUIState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void RefreshUI()
	{
		ConfigDataCloudGalleryEntryInfo entryInfo = CloudGalleryHelper.GetEntryInfo();
		m_bonusPerActorText.text = "+" + entryInfo.ScoreUpCharacterAddition;
		m_bonusPerBattleText.text = "+" + entryInfo.ScoreAdditionLimit;
		ConfigDataCloudGalleryDifficultyInfo currentActivityDifficultyInfo = CloudGalleryHelper.GetCurrentActivityDifficultyInfo(CloudGalleryDifficultyType.CloudGalleryDifficultyType_Normal);
		ConfigDataCloudGalleryDifficultyInfo currentActivityDifficultyInfo2 = CloudGalleryHelper.GetCurrentActivityDifficultyInfo(CloudGalleryDifficultyType.CloudGalleryDifficultyType_Hard);
		m_normallevelText.text = currentActivityDifficultyInfo.Level.ToString();
		m_hardlevelText.text = currentActivityDifficultyInfo2.Level.ToString();
		SetDifficulty(CloudGalleryDifficultyType.CloudGalleryDifficultyType_Normal);
		m_descText.text = entryInfo.BonusDesc1;
	}

	public void SetDifficulty(CloudGalleryDifficultyType p1)
	{
		m_selectHardDifficulty = p1;
		m_normalBtnGroup.SetToUIStateExtra((p1 == CloudGalleryDifficultyType.CloudGalleryDifficultyType_Normal) ? "Select" : "UnSelect", p2: true);
		m_hardBtnGroup.SetToUIStateExtra((p1 == CloudGalleryDifficultyType.CloudGalleryDifficultyType_Hard) ? "Select" : "UnSelect", p2: true);
	}
}
