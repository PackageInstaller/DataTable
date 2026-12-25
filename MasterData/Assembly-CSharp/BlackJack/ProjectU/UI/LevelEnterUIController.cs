using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class LevelEnterUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BlackBGButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_quitButton;

	[AutoBind("./Detail/StageInfoGroup/MapImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_mapImage;

	[AutoBind("./Detail/StageInfoGroup/ButtonGroup/AttackButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_attackButton;

	[AutoBind("./Detail/StageInfoGroup/EnergyValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_energyValueText;

	[AutoBind("./Detail/StageInfoGroup/DaliyValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_daliyValueText;

	[AutoBind("./Detail/StageInfoGroup/DifficultValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_difficultValueText;

	[AutoBind("./Detail/StageInfoGroup/StageLevelText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_stageLevelText;

	[AutoBind("./Detail/StageInfoGroup/NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/ItemDummy4", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy4;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/ItemDummy3", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy3;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/ItemDummy2", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy2;

	[AutoBind("./Detail/StageInfoGroup/RewardGroup/ItemDummy1", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_itemDummy1;

	[AutoBind("./Detail/StageInfoGroup/WinConditionGroup/ConditionGroup/ConditionText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_winConditionText;

	[AutoBind("./Detail/StageInfoGroup/StoryGroup/TextScroll/ViewPort/Content/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	public UIProcess CreateShowUIProcess()
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, "Show", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void InitLevelInfo(EnterLevelInfo p1)
	{
		ConfigDataBattleSceneInfo configDataBattleSceneInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneInfo(p1.m_battleSceneId);
		m_nameText.text = p1.m_levelName;
		m_mapImage.sprite = AssetUtility.GetSprite(p1.m_minMap);
		string text = p1.m_levelDesc;
		if (text.Contains("\\n"))
		{
			text = text.Replace("\\n", "\n");
		}
		m_descText.text = text;
		m_difficultValueText.text = ConfigDataUtils._0024thb(StringTableId.StringTableId_CharacterLevel) + configDataBattleSceneInfo.DefaultNpcLevel;
		m_winConditionText.text = ConfigDataUtils._0024Shb(configDataBattleSceneInfo.AttackWinDescStrKey);
		m_energyValueText.text = p1.m_energyCost.ToString();
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
