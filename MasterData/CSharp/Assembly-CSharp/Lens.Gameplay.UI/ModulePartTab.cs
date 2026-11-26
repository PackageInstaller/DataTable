using Azur.Gameplay.UI;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModulePartTab : UIModule
{
	private int m_type;

	public override void Created()
	{
	}

	public override void OnShow()
	{
		bind.GetComponent<LButton>("btn_Select").onClick.AddListener(OnClickPart);
		bind.GetComponent<LButton>("btn_Select").onPointerEnter.AddListener(OnHoverPart);
	}

	public override void OnHide()
	{
		bind.GetComponent<LButton>("btn_Select").onClick.RemoveListener(OnClickPart);
		bind.GetComponent<LButton>("btn_Select").onPointerEnter.RemoveListener(OnHoverPart);
	}

	private void OnClickPart()
	{
		(parent as PageCustomPlayer).OnClickPartTab(m_type, isAnim: true);
	}

	private void OnHoverPart()
	{
		(parent as PageCustomPlayer).OnHoverPartTab(m_type);
	}

	public void InitPartTab(int type)
	{
		m_type = type;
	}

	public void SetSelectByType(int type)
	{
		bool flag = type == m_type;
		bind.GetComponent<RectTransform>("selectTrans")?.gameObject.ActiveTrans(flag);
		bind.GetComponent<RectTransform>("tempTrans")?.gameObject.ActiveTrans(!flag);
	}

	public void PerformClick()
	{
		bind.GetComponent<LButton>("btn_Select").PerformClick();
	}
}
