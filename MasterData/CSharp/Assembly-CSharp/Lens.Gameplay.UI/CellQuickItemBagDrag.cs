using System;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellQuickItemBagDrag : UIModule
{
	private CellIconBag m_cellIconBag;

	private void InitBindComponents()
	{
		m_cellIconBag = AddModuleMulti<CellIconBag, GameObject>(this, bind.GetComponent<RectTransform>("cellIconBag").gameObject);
		UnityEngine.Object.Destroy(m_cellIconBag.uiBinding.GetBindComponent<RectTransform>("img_icon").GetComponent<CanvasGroup>());
	}

	private void DisposeBindComponents()
	{
		RemoveModuleMulti<CellIconBag>(m_cellIconBag.gameObject);
		m_cellIconBag = null;
	}

	public override void Created()
	{
		InitBindComponents();
	}

	public override void OnClose()
	{
		DisposeBindComponents();
	}

	public void SetCellIconBagContent(int itemType, int itemId, int itemNum, Action callback = null)
	{
		m_cellIconBag.SetGeneralContent(itemType, itemId, itemNum);
	}

	public void PlayFx(string animName)
	{
		m_cellIconBag.PlayFx(animName);
	}
}
