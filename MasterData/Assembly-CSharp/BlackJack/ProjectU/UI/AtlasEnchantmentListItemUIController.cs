using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class AtlasEnchantmentListItemUIController : ScrollItemBaseUIController
{
	private ConfigDataEnchantmentScrollInfo m_enchantmentInfo;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_stateCtrl;

	[AutoBind("./BG", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_qualityBgImage;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_nameText;

	[AutoBind("./SelectImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_selectImage;

	public ConfigDataEnchantmentScrollInfo EnchantmentInfo => m_enchantmentInfo;

	protected override void OnBindFiledsCompleted()
	{
	}

	public void RefreshView(ConfigDataEnchantmentScrollInfo _1)
	{
		m_enchantmentInfo = _1;
		m_stateCtrl.SetToUIStateExtra(AtlasUtils.IsAtlasItemOpen(_1.ID) ? "Normal" : "Unavailable");
		m_iconImage.sprite = AssetUtility.GetSprite(_1.Icon);
		m_nameText.text = ConfigDataUtils._0024kGb(_1.NameStrKey);
		AtlasUtils.SetAtlasEnchantmentRareBg(m_qualityBgImage, _1.Rarity);
	}

	public void SetSelect(bool _1)
	{
		m_selectImage.SetActiveSafely(_1);
	}
}
