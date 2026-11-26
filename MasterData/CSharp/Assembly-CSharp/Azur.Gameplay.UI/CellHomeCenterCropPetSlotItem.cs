using Gameplay.UI.Page.Common;
using Lens.Gameplay.Home;
using Lens.Gameplay.UI.Home;

namespace Azur.Gameplay.UI;

public class CellHomeCenterCropPetSlotItem : UIModule
{
	private const string BTN_ADD_ACTIVE = "btn_add_active";

	private const string MODULE_PET_PIXEL_ICON = "module_petPixelIcon";

	private const string MODULE_PET_PIXEL_ICON_ACTIVE = "module_petPixelIcon_active";

	private GameObjectBinderWrapBool m_btnAddActive;

	private UIBindingBinderWrap<ModulePetFrameIcon> m_modulePetPixelIcon;

	private GameObjectBinderWrapBool m_modulePetPixelIconActive;

	private CellHomeCenterCropPetSlotItemData m_UIData;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnAddActive = new GameObjectBinderWrapBool("btn_add_active", bind);
		m_modulePetPixelIcon = new UIBindingBinderWrap<ModulePetFrameIcon>("module_petPixelIcon", bind, this);
		m_modulePetPixelIconActive = new GameObjectBinderWrapBool("module_petPixelIcon_active", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_modulePetPixelIcon.Dispose();
	}

	public override void Created()
	{
	}

	public override void OnClose()
	{
	}

	public void RefreshView(uint guid, int idx)
	{
		HomeBuildData buildData = HomeUtil.GetBuildData(guid);
		switch (idx)
		{
		case 0:
			m_UIData.Guid = buildData.auto.plantPetGuid;
			m_UIData.LaborId = 5;
			m_UIData.LaborType = 1001;
			break;
		case 1:
			m_UIData.Guid = buildData.auto.waterPetGuid;
			m_UIData.LaborId = 6;
			m_UIData.LaborType = 1002;
			break;
		case 2:
			m_UIData.Guid = buildData.auto.harvestPetGuid;
			m_UIData.LaborId = 5;
			m_UIData.LaborType = 1003;
			break;
		}
		if (m_UIData.Guid == 0L)
		{
			m_btnAddActive.Value = true;
			m_modulePetPixelIconActive.Value = false;
		}
		else
		{
			m_btnAddActive.Value = false;
			m_modulePetPixelIconActive.Value = true;
			m_modulePetPixelIcon.Value.SetGuid(m_UIData.Guid, autoPlay: true);
		}
	}
}
