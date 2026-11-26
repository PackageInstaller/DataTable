using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class QualityStarsCommonUI : UIModule
{
	private const string ROOT = "root";

	private RectTransform m_root;

	public override void BindComponent()
	{
		base.BindComponent();
		m_root = bind.GetComponent<RectTransform>("root");
	}

	public override void Created()
	{
	}

	public void Refresh(int quality)
	{
		if (quality <= 0)
		{
			m_root.gameObject.ActiveTrans(isActive: false);
			return;
		}
		for (int i = 0; i < m_root.childCount; i++)
		{
			m_root.GetChild(i).gameObject.ActiveTrans(i < quality);
		}
	}
}
