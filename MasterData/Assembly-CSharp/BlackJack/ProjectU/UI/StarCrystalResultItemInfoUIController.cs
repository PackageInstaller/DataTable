using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class StarCrystalResultItemInfoUIController : UIControllerBase
{
	public UIItemList<CrystalPropertyItemCtrl> m_PropItems = new UIItemList<CrystalPropertyItemCtrl>();

	public ConfigDataStarCrystalInfo m_CrystalCfg;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_uiStateCtrl;

	[AutoBind("./ItemInfoGroup/InfoGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_infoGroup;

	[AutoBind("./ItemInfoGroup/InfoGroup/IconImageDi", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImageBk;

	[AutoBind("./ItemInfoGroup/InfoGroup/IconImageDi/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./ItemInfoGroup/InfoGroup/QualityImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityImage;

	[AutoBind("./ItemInfoGroup/InfoGroup/PropertyGroup", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyGroup;

	[AutoBind("./ItemInfoGroup/InfoGroup/PropertyGroup/Hp", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_propertyItem;

	[AutoBind("./ItemInfoGroup/InfoGroup/IconNameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_iconNameText;

	[AutoBind("./ItemInfoGroup/InfoGroup/LevelValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_levelValueText;

	public void ShowInfo(int p1)
	{
		if (p1 == 0)
		{
			m_uiStateCtrl.SetToUIStateExtra("Empty");
			m_CrystalCfg = null;
			return;
		}
		m_uiStateCtrl.SetToUIStateExtra("Normal");
		m_PropItems.ClearItem();
		m_CrystalCfg = ConfigDataLoader.Instance.GetConfigDataStarCrystalInfo(p1);
		if (m_CrystalCfg != null)
		{
			m_iconImage.SetSpriteSafely(AssetUtility.GetSprite(m_CrystalCfg.Icon));
			m_iconImageBk.SetSpriteSafely(AssetUtility.GetSprite(m_CrystalCfg.RarityBg));
			m_levelValueText.SetTextSafely(m_CrystalCfg.Level.ToString());
			m_iconNameText.SetTextSafely(ConfigDataUtils._0024Shb(m_CrystalCfg.NameStrKey));
			UIUtility.SetRareImg(m_qualityImage, m_CrystalCfg.Rarity);
			for (int i = 0; i < m_CrystalCfg.PropertiesList.Count; i++)
			{
				m_PropItems.CreateItem().ShowProp(m_CrystalCfg.PropertiesList.get_Item(i));
			}
		}
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_PropItems.Create(m_propertyGroup, m_propertyGroup.transform, m_propertyItem, 3);
	}
}
