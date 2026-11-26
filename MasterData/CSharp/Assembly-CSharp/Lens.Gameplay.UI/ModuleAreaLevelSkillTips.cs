using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using Lens.Gameplay.UI.Util;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class ModuleAreaLevelSkillTips : UIModule
{
	private const string IMG_SKILL_ICON = "imgSkillIcon";

	private const string TXT_SKILL_NAME = "txtSkillName";

	private const string TXT_SKILL_DESC = "txtSkillDesc";

	private const string ACTIVE_CONTENT = "activeContentGO";

	private const string BTN_CLICK_CLOSE = "BtnClickClose";

	private LImageBinderWrap<string> m_imgSkillIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtSkillName;

	private LTextMeshProUGUIBinderWrap<string> m_txtSkillDesc;

	private GameObjectBinderWrapBool m_activeContent;

	private LButtonBinderWrap<UnityAction> m_onClickClose;

	private int m_skillId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgSkillIcon = new LImageBinderWrap<string>("imgSkillIcon", bind);
		m_txtSkillName = new LTextMeshProUGUIBinderWrap<string>("txtSkillName", bind);
		m_txtSkillDesc = new LTextMeshProUGUIBinderWrap<string>("txtSkillDesc", bind);
		m_activeContent = new GameObjectBinderWrapBool("activeContentGO", bind);
		m_onClickClose = new LButtonBinderWrap<UnityAction>("BtnClickClose", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
	}

	public override void Created()
	{
		m_onClickClose.Add = OnBtnCloseClick;
	}

	private void OnBtnCloseClick()
	{
		ShowModule(isShow: false);
	}

	public void InitModuleData(int skillId)
	{
		m_skillId = skillId;
		Refresh();
	}

	public void ShowModule(bool isShow)
	{
		m_activeContent.Value = isShow;
	}

	private void Refresh()
	{
		if (m_skillId <= 0)
		{
			ShowModule(isShow: false);
			return;
		}
		TDSkill data = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(m_skillId);
		if (data == null)
		{
			ShowModule(isShow: false);
			return;
		}
		string value = string.Empty;
		if (data.icon != null && data.icon.Length != 0)
		{
			value = data.icon[0];
		}
		m_imgSkillIcon.Value = value;
		m_txtSkillName.Value = data.name.ToString();
		m_txtSkillDesc.Value = GameUtil.GetSkillDesc(m_skillId);
		bind.Get<LImage>("imgSkillIcon").SetNativeSize();
		ShowModule(isShow: true);
	}
}
