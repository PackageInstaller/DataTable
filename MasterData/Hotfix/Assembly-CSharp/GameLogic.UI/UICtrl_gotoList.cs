using System.Collections.Generic;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_gotoList : MonoBehaviour
{
	private static readonly int _NUMBER_PER_LINE = 1;

	private static readonly int _STEP_X = 0;

	private static readonly int _STEP_Y = -82;

	public UIPanel uiPanel;

	public Transform uiTrans_addTo;

	private List<UIComponent_goto> _listComponent = new List<UIComponent_goto>();

	public void ResetPanelPosition()
	{
		UIPanel component = GetComponent<UIPanel>();
		if (component != null)
		{
			GLMisc.ResetDraggablePanelPosition_hori(component);
		}
	}

	public void RefreshData(string[] arrGoto)
	{
		ClearComponent();
		updateUI(arrGoto);
	}

	public void ClearComponent()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listComponent.get_Item(i));
		}
		_listComponent.Clear();
	}

	private void OnDisable()
	{
		ClearComponent();
	}

	private void updateUI(string[] arrGoto)
	{
		if (arrGoto != null)
		{
			for (int i = 0; i < arrGoto.Length; i++)
			{
				createComponent(arrGoto[i]);
			}
			repositionComponent();
		}
	}

	private void createComponent(string path)
	{
		UIComponent_goto uIComponent = GLMisc.GetUIComponent<UIComponent_goto>(Name_UIComponent.UIComponent_goto, uiTrans_addTo);
		if (!(uIComponent == null))
		{
			uIComponent.gameObject.name = Name_UIComponent.UIComponent_goto + "_" + _listComponent.Count + "(" + path + ")";
			uIComponent.RefreshData(path);
			_listComponent.Add(uIComponent);
		}
	}

	private void repositionComponent()
	{
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < _listComponent.Count; i++)
		{
			zero.z = _listComponent.get_Item(i).transform.localPosition.z;
			zero.x = i % _NUMBER_PER_LINE * _STEP_X;
			zero.y = i / _NUMBER_PER_LINE * _STEP_Y;
			if (_listComponent.get_Item(i).transform.localPosition != zero)
			{
				_listComponent.get_Item(i).transform.localPosition = zero;
			}
		}
	}

	public void SetPosition_ItemPage()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			_listComponent.get_Item(i).RePosition_ItemPage();
		}
	}
}
