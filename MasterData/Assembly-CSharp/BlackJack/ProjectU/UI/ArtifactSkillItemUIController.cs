using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class ArtifactSkillItemUIController : UIControllerBase
{
	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./Image", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_image;

	[AutoBind("./SlotBig/SoulImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_soulImage;

	[AutoBind("./SlotBig/SoulImageGray", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_soulImageGray;

	[AutoBind("./SlotBig/LevelGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./SlotBig", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_slotBig;

	[AutoBind("./Scroll/ViewPort/Content/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	[AutoBind("./Scroll/ViewPort/Content/Text/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_descText;

	public void ShowItem(int _1, ConfigDataDivineWeaponEnhanceUnitLevelInfo _1)
	{
		if (!(GameStaticVar.gamePlayer._0024qmD(_1) is StaticActor staticActor))
		{
			Debug.LogError("in ShowItem, staticActor is null!");
			return;
		}
		int num = staticActor._0024coC();
		m_stateCtrl.SetToUIStateExtra((num == _1.Level) ? "Selected" : "Normal");
		m_slotBig.SetToUIStateExtra((num > 0) ? "Normal" : "Gray");
		m_soulImage.sprite = AssetUtility.GetSprite(_1.Icon);
		m_soulImageGray.sprite = AssetUtility.GetSprite(_1.Icon);
		m_descText.text = ConfigDataUtils._0024MGb(_1.DescStrKey);
		m_valueText.text = UIUtility.GetChineseNumbers(_1.Level);
		m_titleText.text = ConfigDataUtils._0024MGb(_1.UnlockDescStrKey);
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}
}
