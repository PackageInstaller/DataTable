using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellSoulEssemceAttrItem : UIModule
{
	protected const string TXT_NAME = "txt_name";

	protected const string TXT_CUR_VALUE = "txt_curValue";

	protected const string ACTIVE_UP_VALUE = "active_upValue";

	protected const string TXT_UP_VALUE = "txt_upValue";

	protected LTextMeshProUGUIBinderWrap<string> m_txtName;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCurValue;

	protected GameObjectBinderWrapBool m_activeUpValue;

	protected LTextMeshProUGUIBinderWrap<string> m_txtUpValue;

	protected const string LEVEL_UP_ANIM = "levelUpAnim";

	protected Animation m_levelUpAnim;

	private const string AttAnimName = "anim_cellSoulEssenceAttrItem_att";

	private const float AttAnimStaggerInterval = 0.1f;

	private const string AttAnimTimerKey = "PlayAttAnim";

	private TimerComponent m_timer;

	public override void BindComponent()
	{
		base.BindComponent();
		m_levelUpAnim = bind.GetComponent<Animation>("levelUpAnim");
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_txtCurValue = new LTextMeshProUGUIBinderWrap<string>("txt_curValue", bind);
		m_activeUpValue = new GameObjectBinderWrapBool("active_upValue", bind);
		m_txtUpValue = new LTextMeshProUGUIBinderWrap<string>("txt_upValue", bind);
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
	}

	public override void OnClose()
	{
		m_timer?.RemoveTimer("PlayAttAnim");
		base.OnClose();
	}

	public void Refresh(CellSoulEssemceAttrItemParams row)
	{
		m_txtName.Value = row.name;
		m_txtCurValue.Value = row.curValue;
		m_activeUpValue.Value = row.bShowUpValue;
		if (row.bShowUpValue)
		{
			m_txtUpValue.Value = row.upValue;
		}
	}

	public void PlayAttAnim(int index)
	{
		if (m_levelUpAnim == null)
		{
			return;
		}
		float num = 1f + 0.1f * (float)(index - 1);
		m_timer?.RemoveTimer("PlayAttAnim");
		if (num <= 0f)
		{
			m_levelUpAnim.Play("anim_cellSoulEssenceAttrItem_att");
			return;
		}
		m_timer.AddTimerOnce("PlayAttAnim", (float _) =>
		{
			m_levelUpAnim?.Play("anim_cellSoulEssenceAttrItem_att");
		}, num);
	}
}
