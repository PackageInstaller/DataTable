using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur.WorldHud;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudScanComponent : HudSubBaseComponent
{
	public LImage scan;

	public LSortingOrderFromCanvas sortingOrderFromCanvas;

	public override void Refresh()
	{
		if (m_UserToken != null && m_UserToken is ScanToken scanToken)
		{
			scan.LoadSprite(scanToken.path);
			scan.color = scanToken.iconColor;
		}
	}

	public override void OnAttachToParent(GameObject parentObj)
	{
		if (parentObj == null)
		{
			sortingOrderFromCanvas.parentCanvas = null;
		}
		else if (sortingOrderFromCanvas.parentCanvas == null)
		{
			sortingOrderFromCanvas.parentCanvas = parentObj.transform.parent.GetComponent<Canvas>();
		}
	}

	private void ShowSprite(string path)
	{
		if (!string.IsNullOrEmpty(path))
		{
			scan.LoadSprite(path);
		}
	}
}
