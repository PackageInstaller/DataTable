using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModulePageTabSlider : UIModule
{
	protected const string LOCAL_POS_TAB = "localPos_tab";

	protected RectTransformBinderWrapVector2 m_localPosTab;

	protected const string RECT_MODULE_PAGE_TAB_SLIDER = "rect_modulePageTabSlider";

	protected RectTransform m_rectModulePageTabSlider;

	public override void BindComponent()
	{
		base.BindComponent();
		m_rectModulePageTabSlider = bind.GetComponent<RectTransform>("rect_modulePageTabSlider");
		m_localPosTab = new RectTransformBinderWrapVector2("localPos_tab", bind);
	}

	public override void Created()
	{
	}

	public void SetPageIndex(int curIndex, int totalPageCount)
	{
		if (totalPageCount > 0 && !(m_rectModulePageTabSlider == null))
		{
			float x = m_rectModulePageTabSlider.sizeDelta.x * (((float)curIndex - 0.5f) / (float)totalPageCount);
			m_localPosTab.Value = new Vector3(x, 0f, 0f);
		}
	}
}
