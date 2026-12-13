using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class ArtifactUpgradeTipIconUIController : UIControllerBase
{
	[AutoBind("./SoulImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_soulImage;

	[AutoBind("./LevelGroup/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_valueText;

	[AutoBind("./Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./TitlePatternImage/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_titleText;

	public ConfigDataDivineWeaponEnhanceUnitLevelInfo UnitLevelInfo { get; private set; }

	public void ShowItem(ConfigDataDivineWeaponEnhanceUnitLevelInfo _1)
	{
		UnitLevelInfo = _1;
		ShowInternal();
	}

	private void ShowInternal()
	{
		m_soulImage.sprite = AssetUtility.GetSprite(UnitLevelInfo.Icon);
		m_valueText.text = UnitLevelInfo.Level.ToString();
		m_text.text = ConfigDataUtils._0024kGb(UnitLevelInfo.NameStrKey);
	}
}
