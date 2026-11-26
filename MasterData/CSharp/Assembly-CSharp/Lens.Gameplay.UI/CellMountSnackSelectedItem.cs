using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellMountSnackSelectedItem : UIModule
{
	protected const string IMG_SNACK_ICON = "img_SnackIcon";

	protected const string TXT_SNACK_SELECT_NUM = "txt_SnackSelectNum";

	protected const string TXT_SNACK_SATIETY_VALUE = "txt_SnackSatietyValue";

	protected const string BTN_REMOVE_SNACK = "btn_RemoveSnack";

	protected const string RECT_SELECTED = "rect_Selected";

	protected const string BTN_REDUCE = "btn_reduce";

	protected const string RECT_UNSELECTED = "rect_unselected";

	protected LImageBinderWrap<string> m_imgSnackIcon;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSnackSelectNum;

	protected LTextMeshProUGUIBinderWrap<string> m_txtSnackSatietyValue;

	protected LButtonBinderWrap<UnityAction> m_btnRemoveSnack;

	protected LButtonBinderWrap<UnityAction> m_btnReduce;

	protected RectTransformBinderWrapVector2 m_rectUnselected;

	protected const string ANIM_SELECTED = "anim_selected";

	protected Animation m_animSelected;

	private RectTransform m_rectSelected;

	private RectTransform m_rectUnSelected;

	public Action OnRemoveCallback;

	private int m_snackItemId;

	private int m_lastSnackItemNum;

	public override void BindComponent()
	{
		base.BindComponent();
		m_animSelected = bind.GetComponent<Animation>("anim_selected");
		m_imgSnackIcon = new LImageBinderWrap<string>("img_SnackIcon", bind);
		m_txtSnackSelectNum = new LTextMeshProUGUIBinderWrap<string>("txt_SnackSelectNum", bind);
		m_txtSnackSatietyValue = new LTextMeshProUGUIBinderWrap<string>("txt_SnackSatietyValue", bind);
		m_btnRemoveSnack = new LButtonBinderWrap<UnityAction>("btn_RemoveSnack", bind);
		m_btnReduce = new LButtonBinderWrap<UnityAction>("btn_reduce", bind);
		m_rectUnselected = new RectTransformBinderWrapVector2("rect_unselected", bind);
	}

	public override void Created()
	{
		m_rectSelected = bind.Get<RectTransform>("rect_Selected");
		m_rectUnSelected = bind.Get<RectTransform>("rect_unselected");
		m_btnRemoveSnack.Add = _OnRemoveSnackClick;
		m_btnReduce.Add = _OnRemoveSnackClick;
	}

	public override void OnClose()
	{
		m_btnRemoveSnack.Remove = _OnRemoveSnackClick;
		m_btnReduce.Remove = _OnRemoveSnackClick;
		base.OnClose();
	}

	public void SetData(int snackItemId, int itemNum, bool isPlayAnim = true)
	{
		if (snackItemId > 0)
		{
			TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(snackItemId);
			if (data != null && data.icon != null && data.icon.Length != 0)
			{
				m_imgSnackIcon.Value = data.icon[0];
			}
			m_txtSnackSelectNum.Value = $"{itemNum}";
			TDFood data2 = TDBaseTable<TDFoodTable, TDFood, int>.GetData(snackItemId);
			if (data2 != null)
			{
				m_txtSnackSatietyValue.Value = $"+{data2.satietyScore}";
			}
			m_rectSelected.gameObject.SetActive(value: true);
			m_rectUnSelected.gameObject.SetActive(value: false);
			if (isPlayAnim)
			{
				m_animSelected?.Rewind();
				m_animSelected?.Play();
			}
		}
		else
		{
			m_rectSelected.gameObject.SetActive(value: false);
			m_rectUnSelected.gameObject.SetActive(value: true);
		}
		m_snackItemId = snackItemId;
		m_lastSnackItemNum = itemNum;
	}

	public int GetItemId()
	{
		return m_snackItemId;
	}

	private void _OnRemoveSnackClick()
	{
		if (m_snackItemId > 0)
		{
			m_snackItemId = 0;
			m_rectSelected.SetActive(_active: false);
			OnRemoveCallback?.Invoke();
		}
	}
}
