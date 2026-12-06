using GameLogic.Helper;
using UnityEngine;

public class UIInst_SortButton : MonoBehaviour
{
	public Transform trans_select;

	public Transform trans_unselect;

	public UILabel label_select;

	public UILabel label_unselect;

	private int _type;

	private UIInst_Sort _inst_Sort;

	public void InitData(int type, UIInst_Sort inst_Sort)
	{
		_type = type;
		_inst_Sort = inst_Sort;
	}

	public void SetButtonText(string str)
	{
		GLMisc.SetText(label_select, str);
		GLMisc.SetText(label_unselect, str);
	}

	public void CallBack_ClickSortBtn()
	{
		if (_inst_Sort != null)
		{
			_inst_Sort.SetSortType(_type);
		}
	}

	public void RefreshSelect(bool isSelect)
	{
		GLMisc.SetActive(trans_select, isSelect);
		GLMisc.SetActive(trans_unselect, !isSelect);
	}
}
