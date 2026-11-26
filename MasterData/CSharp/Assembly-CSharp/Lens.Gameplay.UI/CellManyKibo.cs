using System;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellManyKibo : UIModule
{
	protected const string KIBO_ICON = "kiboIcon";

	protected const string GO_SELECT = "go_select";

	protected const string ON_CLICK_SELECT = "onClickSelect";

	protected const string KIBO_DESC = "kiboDesc";

	protected const string NUM = "num";

	protected const string ITEM_NAME = "itemName";

	protected const string CELL_BG = "cellBg";

	protected const string BELL_ICON = "BellIcon";

	protected LImageBinderWrap<string> m_kiboIcon;

	protected GameObjectBinderWrapBool m_goSelect;

	protected LButtonBinderWrap<UnityAction> m_onClickSelect;

	protected LTextMeshProUGUIBinderWrap<string> m_kiboDesc;

	protected LTextMeshProUGUIBinderWrap<string> m_num;

	protected LTextMeshProUGUIBinderWrap<string> m_itemName;

	protected LImageBinderWrap<string> m_cellBg;

	protected LImageBinderWrap<string> m_bellIcon;

	protected const string BUTTON_ANIMATOR = "ButtonAnimator";

	protected Animator m_buttonAnimator;

	private const string AnimBtnKiboAppearIn = "anim_btn_kiboAppear_in";

	private const string ButtonAnimDefaultState = "New State";

	private const int ButtonAnimLayer = 1;

	private ManyKiboAppearItemData m_data;

	private Action<ManyKiboAppearItemData> m_onClick;

	private int m_appearTimerId = -1;

	public override void BindComponent()
	{
		base.BindComponent();
		m_buttonAnimator = bind.GetComponent<Animator>("ButtonAnimator");
		m_kiboIcon = new LImageBinderWrap<string>("kiboIcon", bind);
		m_goSelect = new GameObjectBinderWrapBool("go_select", bind);
		m_onClickSelect = new LButtonBinderWrap<UnityAction>("onClickSelect", bind);
		m_kiboDesc = new LTextMeshProUGUIBinderWrap<string>("kiboDesc", bind);
		m_num = new LTextMeshProUGUIBinderWrap<string>("num", bind);
		m_itemName = new LTextMeshProUGUIBinderWrap<string>("itemName", bind);
		m_cellBg = new LImageBinderWrap<string>("cellBg", bind);
		m_bellIcon = new LImageBinderWrap<string>("BellIcon", bind);
	}

	public override void Created()
	{
		m_onClickSelect.Add = OnClickSelect;
		GetSelectButton()?.onSelected.AddListener(OnNavSelected);
	}

	public void SetData(ManyKiboAppearItemData data, Action<ManyKiboAppearItemData> onClick)
	{
		m_data = data;
		m_onClick = onClick;
		m_kiboIcon.Value = data.pet.GetPetPixelIcon();
		m_num.Value = $"x{data.itemNum}";
		m_itemName.Value = data.item.name.value;
		m_kiboDesc.Value = TDWordsTable.Get("ui_kibo_area_tips_01", data.pet.name.value);
		m_cellBg.Value = data.cellBg;
		m_bellIcon.Value = data.item.icon[0];
	}

	public ManyKiboAppearItemData GetData()
	{
		return m_data;
	}

	public void SetSelect(bool isSelect)
	{
		m_goSelect.Value = isSelect;
	}

	public void ScheduleAppearIn(float delay)
	{
		ClearAppearTimer();
		m_appearTimerId = TimerMgr.instance.Once((float _) =>
		{
			m_appearTimerId = -1;
			PlayButtonInAnim();
		}, delay);
	}

	public void PlayButtonInAnim()
	{
		m_buttonAnimator.Play("New State", 1, 0f);
		m_buttonAnimator.Update(0f);
		m_buttonAnimator.Play("anim_btn_kiboAppear_in", 1, 0f);
		m_buttonAnimator.Update(0f);
	}

	public void ClearAppearTimer()
	{
		if (m_appearTimerId != -1)
		{
			TimerMgr.instance.Stop(m_appearTimerId);
			m_appearTimerId = -1;
		}
	}

	public override void OnClose()
	{
		ClearAppearTimer();
		base.OnClose();
	}

	public override void Destroy()
	{
		GetSelectButton()?.onSelected.RemoveListener(OnNavSelected);
		base.Destroy();
	}

	private void OnClickSelect()
	{
		m_onClick?.Invoke(m_data);
	}

	private LButton GetSelectButton()
	{
		return m_onClickSelect.bindData.obj as LButton;
	}

	private void OnNavSelected()
	{
		OnClickSelect();
	}
}
