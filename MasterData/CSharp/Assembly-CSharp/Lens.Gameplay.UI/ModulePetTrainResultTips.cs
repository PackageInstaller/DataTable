using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModulePetTrainResultTips : UIModule
{
	protected const string TXT_TITLE = "txt_title";

	protected LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	protected const string MODULE_PIXEL_ICON_RT = "modulePixelIconRT";

	protected RectTransform m_modulePixelIconRT;

	private ModulePetPixelIcon m_pixelIcon;

	public override void BindComponent()
	{
		base.BindComponent();
		m_modulePixelIconRT = bind.GetComponent<RectTransform>("modulePixelIconRT");
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_title", bind);
	}

	public override void Created()
	{
		m_pixelIcon = UIEntityRegistry.CreateAndAddEntity<ModulePetPixelIcon, GameObject>(m_modulePixelIconRT.gameObject, this);
	}

	public override void Destroy()
	{
		if (m_pixelIcon != null)
		{
			UIEntityRegistry.ReleaseAndRemoveEntity(m_pixelIcon);
			m_pixelIcon.Destroy();
			m_pixelIcon = null;
		}
		base.Destroy();
	}

	public void SetData(int configId, string title)
	{
		m_pixelIcon.SetConfigId(configId);
		m_txtTitle.Value = title;
	}

	public void SetPartner(ulong guid, int configId, bool isSpecial)
	{
		if (StoreManager.GetStore<PetStore>().GetPet(guid) != null)
		{
			m_pixelIcon.SetGuid(guid);
		}
		else if (configId > 0)
		{
			m_pixelIcon.SetConfigId(configId, autoPlay: false, isSpecial);
		}
	}

	public void SetTitle(string title)
	{
		m_txtTitle.Value = title;
	}
}
