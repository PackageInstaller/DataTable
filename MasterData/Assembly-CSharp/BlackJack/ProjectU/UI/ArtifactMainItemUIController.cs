using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArtifactMainItemUIController : ArtifactItemBaseUIController
{
	[AutoBind("./SlotCenter/SoulImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_soulImage;

	[AutoBind("./SlotCenter/SoulImageGray", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_soulImageGray;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public RedPointComponent m_redCmp;

	protected override RedPointComponent RedPointComp => m_redCmp;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	protected override void OnShowItem()
	{
		base.OnShowItem();
		int num = ((GetEnhanceUnitInfoLevel() <= 0) ? 1 : GetEnhanceUnitInfoLevel());
		ConfigDataDivineWeaponEnhanceUnitLevelInfo levelConf = DivineWeaponEnhanceUnitInfo.GetLevelConf(num);
		m_soulImage.sprite = AssetUtility.GetSprite(levelConf.Icon);
		m_soulImageGray.sprite = AssetUtility.GetSprite(levelConf.Icon);
	}

	public override int GetEnhanceUnitInfoLevel()
	{
		return StaticActor._0024coC();
	}

	protected override void SetNor()
	{
		UIUtility.SetImageDefault(m_soulImage.gameObject);
	}
}
