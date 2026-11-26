using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellSubSkillRecommendInfo : UIModule
{
	private const string TXT_NAMR = "txt_name";

	private const string IMG_ICON = "img_icon";

	private const string TOGGLE_ISON = "toggle_ison";

	private const string CLICK_CHANGEVALUE = "click_changeValue";

	private LTextMeshProUGUIBinderWrap<string> m_txtName;

	private LImageBinderWrap<string> m_imgIcon;

	private LToggleBinderWrapBool m_toggleIsOn;

	private LToggleBinderWrap<UnityAction<bool>> m_clickChangeValue;

	private int m_skillId;

	private bool isOn;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtName = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_toggleIsOn = new LToggleBinderWrapBool("toggle_ison", bind);
		m_clickChangeValue = new LToggleBinderWrap<UnityAction<bool>>("click_changeValue", bind);
		m_toggleIsOn.Value = false;
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
	}

	public override void Created()
	{
		m_clickChangeValue.Add = OnChangeSubSkillRecommend;
	}

	public void InitCell(int skillId)
	{
		m_skillId = skillId;
		TDSkillEntry tplBySkillEntryIdAndLv = TDSkillEntryTable.GetTplBySkillEntryIdAndLv(skillId, 1);
		m_txtName.Value = tplBySkillEntryIdAndLv.skillName.value;
	}

	private void OnChangeSubSkillRecommend(bool isOn)
	{
		EventAdapter<EBagEvent>.instance.DispatchEvent(EBagEvent.AccessorySubSkillRecommendChange, VarList.Get() < isOn < m_skillId);
	}
}
