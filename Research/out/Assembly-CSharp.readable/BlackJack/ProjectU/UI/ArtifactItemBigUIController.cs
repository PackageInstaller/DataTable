using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ArtifactItemBigUIController : ArtifactItemBaseUIController
{
	[AutoBind("./Slot1/SlotImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_slotImage;

	[AutoBind("./Slot1", AutoBindAttribute.InitState.NotInit, false)]
	private RedPointComponent m_redCmp;

	protected override RedPointComponent RedPointComp => m_redCmp;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	protected override void OnShowItem()
	{
		base.OnShowItem();
		if (EnhanceUnitLevelInfoConf != null)
		{
			m_slotImage.sprite = AssetUtility.GetSprite(EnhanceUnitLevelInfoConf.Icon);
		}
		else
		{
			Debug.LogError("in OnShowItem, EnhanceUnitInfo id is  " + DivineWeaponEnhanceUnitInfo.UnitId + "   level is " + DivineWeaponEnhanceUnitInfo.Level);
		}
	}

	protected override void SetNor()
	{
		UIUtility.SetImageDefault(m_slotImage.gameObject);
	}
}
