using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleAccessoryQualityNode : UIModule
{
	protected const string IMG_ICON = "img_icon";

	protected const string GO_IMG_FX = "go_img_FX";

	protected const string IMG_ICON_EFT = "img_iconEft";

	protected LRawImageBinderWrap<string> m_imgIcon;

	protected GameObjectBinderWrapBool m_goImgFx;

	protected LRawImageBinderWrap<string> m_imgIconEft;

	protected const string BGGLOW = "bgglow";

	protected const string FX_UI_GOLDEN_EQUIPMENT = "fx_ui_golden_equipment";

	protected RectTransform m_bgglow;

	protected LRawImage m_fxUiGoldenEquipment;

	public override void BindComponent()
	{
		base.BindComponent();
		m_bgglow = bind.GetComponent<RectTransform>("bgglow");
		m_fxUiGoldenEquipment = bind.GetComponent<LRawImage>("fx_ui_golden_equipment");
		m_imgIcon = new LRawImageBinderWrap<string>("img_icon", bind);
		m_goImgFx = new GameObjectBinderWrapBool("go_img_FX", bind);
		m_imgIconEft = new LRawImageBinderWrap<string>("img_iconEft", bind);
	}

	public override void Created()
	{
	}

	public void SetAccessory(int accessoryGuidId)
	{
		AccessoryManager.AccessoryItem accessory = AzurWorld.AccessoryMgr.getAccessory(accessoryGuidId);
		if (accessory == null)
		{
			return;
		}
		TDAccessory data = TDBaseTable<TDAccessoryTable, TDAccessory, int>.GetData(accessory.accessoryId);
		if (data == null)
		{
			return;
		}
		int rarity = data.rarity;
		if (accessory.quality == 5)
		{
			string text = data.texture[2];
			m_imgIcon.Value = text.Replace(".png", "_G.png");
			m_goImgFx.Value = true;
			LuaUtility.LoadTexture(text.Replace("%.png", "_G.png"), (Texture tex) =>
			{
				m_fxUiGoldenEquipment.material.SetTexture("_MaskTex", tex);
				m_fxUiGoldenEquipment.material.SetTexture("_DissolveTex", tex);
			});
		}
		else
		{
			m_imgIcon.Value = data.texture[2].Replace(".png", "_G.png");
			m_goImgFx.Value = false;
		}
		m_imgIconEft.Value = data.texture[2];
		for (int num = 0; num < m_bgglow.childCount; num++)
		{
			m_bgglow.GetChild(num).SetActive(4 - rarity == num);
		}
	}
}
