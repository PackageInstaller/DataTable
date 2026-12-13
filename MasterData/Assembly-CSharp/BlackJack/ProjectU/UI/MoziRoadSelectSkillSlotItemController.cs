using System;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class MoziRoadSelectSkillSlotItemController : UIControllerBase
{
	public Action<int, int> EventOnSlotBtnClick;

	public CommonUIStateController m_lineState;

	private int m_index;

	private int m_Id;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_slotState;

	[AutoBind("./", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_slotBtn;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_slotIcon;

	public int index => m_index;

	public int Id => m_Id;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		SetButtonClickListener("m_slotBtn", OnSlotBtnClick);
	}

	public void Init(int _1, CommonUIStateController _1)
	{
		m_index = _1;
		m_lineState = _1;
	}

	public void SetId(int _1)
	{
		m_Id = _1;
	}

	public void SetIcon(string _1)
	{
		m_slotIcon.sprite = AssetUtility.GetSprite(_1);
	}

	public void SetLineState(string _1)
	{
		m_lineState.SetToUIStateExtra(_1);
	}

	public void SetSlotState(string _1)
	{
		m_slotState.SetToUIStateExtra(_1);
	}

	private void OnSlotBtnClick(UIControllerBase _1)
	{
		if (EventOnSlotBtnClick != null)
		{
			EventOnSlotBtnClick(m_index, m_Id);
		}
	}
}
