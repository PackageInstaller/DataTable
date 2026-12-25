using System.Linq;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using ProjectU.LogicComp.DataStruct;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class StarCrystalTipUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./BGBlackImage", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_bGBlackImage;

	[AutoBind("./Detail/ConfirmButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_confirmButton;

	[AutoBind("./Detail/RemakeUIButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_remakeButton;

	[AutoBind("./Detail/ButtonState", AutoBindAttribute.InitState.NotInit, false)]
	private CommonUIStateController m_buttonState;

	[AutoBind("./Detail/TitleGroup/Text1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text1;

	[AutoBind("./Detail/ItemInfoGroup/EmptyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_emptyGroup;

	[AutoBind("./Detail/ItemInfoGroup/InfoGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_infoGroup;

	[AutoBind("./Detail/ItemInfoGroup/InfoGroup/IconImageDi", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_iconImageDi;

	[AutoBind("./Detail/ItemInfoGroup/InfoGroup/IconImageDi/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	private Image m_iconImage;

	[AutoBind("./Detail/ItemInfoGroup/InfoGroup/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImage;

	[AutoBind("./Detail/ItemInfoGroup/InfoGroup/PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyGroup;

	[AutoBind("./Detail/ItemInfoGroup/InfoGroup/LevelTitleText ", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelTitleText;

	[AutoBind("./Detail/ItemInfoGroup/InfoGroup/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelValueText;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(int p1, int p2, ArtifactShowType p3 = ArtifactShowType.My, int p4 = 0)
	{
		ConfigDataStarCrystalInfo configDataStarCrystalInfo = ConfigDataLoader.Instance.GetConfigDataStarCrystalInfo(p2);
		m_levelValueText.text = configDataStarCrystalInfo.Level.ToString();
		m_iconImageDi.sprite = AssetUtility.GetSprite(configDataStarCrystalInfo.RarityBg);
		m_iconImage.sprite = AssetUtility.GetSprite(configDataStarCrystalInfo.Icon);
		m_text1.text = ConfigDataUtils._0024Shb(configDataStarCrystalInfo.NameStrKey);
		UIUtility.SetRareImg(m_qualityImage, configDataStarCrystalInfo.Rarity);
		ConfigDataStarCrystalReforgeInfo value = ConfigDataLoader.Instance.GetAllConfigDataStarCrystalReforgeInfo().FirstOrDefault().Value;
		IStaticActor staticActor = GameStaticVar.gamePlayer._0024snD(p1);
		CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = staticActor?._0024Vmd(p4);
		bool flag = p3 == ArtifactShowType.My && value != null && value.SupportLevels.Contains(configDataStarCrystalInfo.Level) && characterDivineWeaponEnhanceUnitInfo != null && characterDivineWeaponEnhanceUnitInfo.Level > 0 && staticActor._0024CPC(p4) == p2 && staticActor._0024Ynd(p4) == 0;
		m_buttonState.SetToUIStateExtra(flag ? "Both" : "Mid", p2: true);
		m_confirmButton.SetActiveSafely(p3 == ArtifactShowType.My);
		ShowPropList(configDataStarCrystalInfo);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	private void ShowPropList(ConfigDataStarCrystalInfo p1)
	{
		UIUtility.SetGameObjectChildrenActive(m_propertyGroup, 0);
		int num = 0;
		foreach (CommonPropertyInfo properties in p1.PropertiesList)
		{
			Transform child = m_propertyGroup.transform.GetChild(num);
			child.SetActiveSafely(p2: true);
			CharacterUIUtility.SetPropItem2(properties.Id, properties.Value, child.gameObject);
			num++;
		}
	}
}
