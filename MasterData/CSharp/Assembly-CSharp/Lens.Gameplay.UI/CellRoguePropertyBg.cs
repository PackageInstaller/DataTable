using Azur.Gameplay.UI;
using Lens.Framework.Managers;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class CellRoguePropertyBg : UIModule
{
	private GameObject m_imgBg;

	private LayoutElement cellPropertyBg;

	public override void Created()
	{
		m_imgBg = bind.GetComponent<RectTransform>("img_bg").gameObject;
		cellPropertyBg = bind.GetComponent<LayoutElement>("cellPropertyBg");
		if (!AppConfigManager.IsPcPlatformForUI)
		{
			cellPropertyBg.preferredWidth = 691.1f;
		}
	}

	public void IsActive(bool isActive)
	{
		m_imgBg.SetActive(isActive);
	}
}
