using Azur.Gameplay.Core;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleAccessorySoulEssenceQualityNode : UIModule
{
	protected const string ACTIVE_ACCESSORY_ICON = "active_accessory_icon";

	protected const string IMG_ACCESSORY_ICON = "img_accessory_icon";

	protected const string IMG_QUALITY = "img_quality";

	protected const string ACTIVE_SOULESSENCE_ICON = "active_soulessence_icon";

	protected const string IMG_SOULESSENCE_ICON = "img_soulessence_icon";

	protected GameObjectBinderWrapBool m_activeAccessoryIcon;

	protected LImageBinderWrap<string> m_imgAccessoryIcon;

	protected LImageBinderWrap<string> m_imgQuality;

	protected GameObjectBinderWrapBool m_activeSoulessenceIcon;

	protected LImageBinderWrap<string> m_imgSoulessenceIcon;

	protected const string BGGLOW = "bgglow";

	protected RectTransform m_bgglow;

	private int m_rarity;

	private const string TXT_QUALITY = "UI/Texture/Accessory/tex_equipmentenhance_bg_dx_{0}.png";

	private int m_accessoryGuidId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_bgglow = bind.GetComponent<RectTransform>("bgglow");
		m_activeAccessoryIcon = new GameObjectBinderWrapBool("active_accessory_icon", bind);
		m_imgAccessoryIcon = new LImageBinderWrap<string>("img_accessory_icon", bind);
		m_imgQuality = new LImageBinderWrap<string>("img_quality", bind);
		m_activeSoulessenceIcon = new GameObjectBinderWrapBool("active_soulessence_icon", bind);
		m_imgSoulessenceIcon = new LImageBinderWrap<string>("img_soulessence_icon", bind);
	}

	public override void Created()
	{
		UIManager.RegisterEvent(EUIStatus.Closed, OnUIPreClosed);
	}

	public override void OnClose()
	{
		base.OnClose();
		UIManager.UnregisterEvent(EUIStatus.Closed, OnUIPreClosed);
	}

	private void OnUIPreClosed(EUIStatus id, VarList args)
	{
		if (args.GetString(0) == "pageAccessoryStrength")
		{
			ShowAccessory(m_accessoryGuidId);
		}
	}

	public void ShowSoulEssence(int itemId)
	{
		if (itemId != 0)
		{
			TDSoulessence data = TDBaseTable<TDSoulessenceTable, TDSoulessence, int>.GetData(itemId);
			if (data != null)
			{
				m_rarity = data.rarity;
			}
			m_activeAccessoryIcon.Value = false;
			m_activeSoulessenceIcon.Value = true;
			m_imgSoulessenceIcon.Value = data.icon[0];
			SetByQuality();
		}
	}

	public void ShowAccessory(int accessoryGuidId)
	{
		m_accessoryGuidId = accessoryGuidId;
		AccessoryManager.AccessoryItem accessory = AzurWorld.AccessoryMgr.getAccessory(accessoryGuidId);
		if (accessory == null)
		{
			return;
		}
		TDAccessory data = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(accessory.accessoryId);
		if (!(data == null))
		{
			m_activeAccessoryIcon.Value = true;
			m_activeSoulessenceIcon.Value = false;
			m_rarity = data.rarity;
			string text = data.texture[2];
			if (accessory.quality == 5)
			{
				text = text.Substring(0, text.Length - 4) + "_G.png";
			}
			m_imgAccessoryIcon.Value = text;
			SetByQuality();
		}
	}

	private void SetByQuality()
	{
		m_imgQuality.Value = $"UI/Texture/Accessory/tex_equipmentenhance_bg_dx_{m_rarity}.png";
		for (int i = 0; i < m_bgglow.childCount; i++)
		{
			m_bgglow.GetChild(i).SetActive(4 - m_rarity == i);
		}
	}
}
