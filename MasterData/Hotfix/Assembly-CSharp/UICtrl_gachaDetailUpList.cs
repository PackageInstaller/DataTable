using System;
using System.Collections.Generic;
using GameLogic.Helper;
using UnityEngine;

public class UICtrl_gachaDetailUpList : MonoBehaviour
{
	public Transform uiTrans_addTo;

	public Transform uiTrans_end;

	public UILabel uiLabel_percent;

	private List<UIComponent_GachaDetail> _listComponent = new List<UIComponent_GachaDetail>();

	public bool RefreshData(string upContent, bool isCharacter)
	{
		if (upContent == "")
		{
			GLMisc.SetActive(transform, in_enable: false);
			return false;
		}
		uiTrans_end.transform.position = new Vector3(0f, transform.position.y);
		ClearComponent();
		string[] array = upContent.Split('|');
		string[] showResult = array[1].Split(';');
		updateUI(showResult, isCharacter);
		uiLabel_percent.text = Convert.ToSingle(array[0]) / 100f + "%";
		repositionComponent();
		return true;
	}

	private void ClearComponent()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listComponent.get_Item(i));
		}
		_listComponent.Clear();
	}

	private void updateUI(string[] showResult, bool isCharacter)
	{
		for (int i = 0; i < showResult.Length; i++)
		{
			createComponent(Convert.ToInt32(showResult[i]), isCharacter);
		}
	}

	private void createComponent(int showId, bool isCharacter)
	{
		UIComponent_GachaDetail uIComponent = GLMisc.GetUIComponent<UIComponent_GachaDetail>(Name_UIComponent.UIComponent_GachaDetail, uiTrans_addTo);
		if (!(uIComponent == null))
		{
			uIComponent.gameObject.name = Name_UIComponent.UIComponent_GachaDetail + "_" + _listComponent.Count;
			uIComponent.InitData(showId, isCharacter);
			_listComponent.Add(uIComponent);
		}
	}

	private void repositionComponent()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			_listComponent.get_Item(i).transform.localPosition = new Vector3(300 * i, 0f);
		}
	}
}
