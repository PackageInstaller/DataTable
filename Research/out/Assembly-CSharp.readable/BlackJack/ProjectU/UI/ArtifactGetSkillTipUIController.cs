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

public sealed class ArtifactGetSkillTipUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_panelState;

	[AutoBind("./ClickButton", AutoBindAttribute.InitState.NotInit, false)]
	public Button m_clickButton;

	[AutoBind("./Detail/SlotGroup/SlotBig/SlotBig/SoulImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_soulImage;

	[AutoBind("./Detail/SlotGroup/SlotBig/SlotBig/LevelGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./Detail/SlotGroup/DescText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./Detail/SlotGroup/SlotBig/SlotBig", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_slotBig;

	[AutoBind("./Detail/TextScroll/ViewPort/Content/DscribeText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_dscribeText;

	public UIProcess CreateUIProcess(bool p1 = true)
	{
		UIPlayingEffectInfo uIPlayingEffectInfo = new UIPlayingEffectInfo(m_panelState, p1 ? "Show" : "Close", p3: false, p4: true);
		return UIProcessFactory.CreateCommonUIStateEffectProcess(UIProcess.ProcessExecMode.Serial, uIPlayingEffectInfo);
	}

	public void UpdateView(int p1, int p2)
	{
		if (!(GameStaticVar.gamePlayer._0024snD(p1) is StaticActor staticActor))
		{
			Debug.LogError("in ShowItem, staticActor is null!");
			return;
		}
		CharacterDivineWeaponEnhanceUnitInfo characterDivineWeaponEnhanceUnitInfo = staticActor._0024Vmd(p2);
		int p3 = ((staticActor._0024ApC() <= 0) ? 1 : staticActor._0024ApC());
		ConfigDataDivineWeaponEnhanceUnitLevelInfo levelConf = characterDivineWeaponEnhanceUnitInfo.GetLevelConf(p3);
		m_nameText.text = ConfigDataUtils._0024Shb(levelConf.NameStrKey);
		m_dscribeText.text = ConfigDataUtils._0024Shb(levelConf.DescStrKey);
		m_valueText.text = UIUtility.GetChineseNumbers(p3);
		m_soulImage.sprite = AssetUtility.GetSprite(levelConf.Icon);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
