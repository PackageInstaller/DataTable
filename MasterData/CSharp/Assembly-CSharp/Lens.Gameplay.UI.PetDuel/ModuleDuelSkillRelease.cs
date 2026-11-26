using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.KiboDuel;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.PetDuel;

public class ModuleDuelSkillRelease : UIModule
{
	private const string SKILL_NAME = "skillName";

	private const string SKILL_DES = "skillDes";

	private const string SKILL_ICON = "skillIcon";

	private const string CONTENT_ACTIVE = "contentActive";

	private const string RELEASE_SKILL_ACTIVE = "releaseSkillActive";

	private const string MOBILE_RELEASE_SKILL_ACTIVE = "mobileReleaseSkillActive";

	private const string ON_CLICK_CANCLE_BTN = "onClick_cancleBtn";

	private const string ON_CLICK_CONFIRM_BTN = "onClick_confirmBtn";

	private const string ON_CLICK_MOBILE_CANCEL_BTN = "onClick_mobileCancelBtn";

	private const string ON_CLICK_MOBILE_CONFIRM_BTN = "onClick_mobileConfirmBtn";

	private LTextMeshProUGUIBinderWrap<string> m_skillName;

	private LTextMeshProUGUIBinderWrap<string> m_skillDes;

	private LImageBinderWrap<string> m_skillIcon;

	private GameObjectBinderWrapBool m_contentActive;

	private GameObjectBinderWrapBool m_releaseSkillActive;

	private GameObjectBinderWrapBool m_mobileReleaseSkillActive;

	private LButtonBinderWrap<UnityAction> m_onClickCancleBtn;

	private LButtonBinderWrap<UnityAction> m_onClickConfirmBtn;

	private LButtonBinderWrap<UnityAction> m_onClickMobileCancelBtn;

	private LButtonBinderWrap<UnityAction> m_onClickMobileConfirmBtn;

	public override void BindComponent()
	{
		base.BindComponent();
		m_skillName = new LTextMeshProUGUIBinderWrap<string>("skillName", bind);
		m_skillDes = new LTextMeshProUGUIBinderWrap<string>("skillDes", bind);
		m_skillIcon = new LImageBinderWrap<string>("skillIcon", bind);
		m_contentActive = new GameObjectBinderWrapBool("contentActive", bind);
		m_releaseSkillActive = new GameObjectBinderWrapBool("releaseSkillActive", bind);
		m_mobileReleaseSkillActive = new GameObjectBinderWrapBool("mobileReleaseSkillActive", bind);
		m_onClickCancleBtn = new LButtonBinderWrap<UnityAction>("onClick_cancleBtn", bind);
		m_onClickConfirmBtn = new LButtonBinderWrap<UnityAction>("onClick_confirmBtn", bind);
		m_onClickMobileCancelBtn = new LButtonBinderWrap<UnityAction>("onClick_mobileCancelBtn", bind);
		m_onClickMobileConfirmBtn = new LButtonBinderWrap<UnityAction>("onClick_mobileConfirmBtn", bind);
	}

	public override void Created()
	{
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.ChangeSkillStatus, OnChangeSkillStatus);
		AzurWorld.KiboDuelSystemMgr.RegisterEvent(EKiboDuelEvent.RestartKiBoDuel, RestartKiBoDuel);
		m_onClickCancleBtn.Add = OnClickCancel;
		m_onClickConfirmBtn.Add = OnClickConfirm;
		m_onClickMobileCancelBtn.Add = OnClickCancel;
		m_onClickMobileConfirmBtn.Add = OnClickConfirm;
	}

	public override void OnClose()
	{
		base.OnClose();
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.ChangeSkillStatus, OnChangeSkillStatus);
		AzurWorld.KiboDuelSystemMgr.UnregisterEvent(EKiboDuelEvent.RestartKiBoDuel, RestartKiBoDuel);
	}

	private void RestartKiBoDuel(EKiboDuelEvent e, VarList v)
	{
		AzurWorld.KiboDuelSystemMgr.ChangeSkillStatus(0, ESkillStatus.Normal);
	}

	private void OnChangeSkillStatus(EKiboDuelEvent e, VarList v)
	{
		int skillSlot = v.GetInt(0);
		bool flag = AzurWorld.KiboDuelSystemMgr.IsInReleaseSkill();
		if (flag)
		{
			SetSkillSlot(skillSlot);
		}
		m_contentActive.Value = flag;
		ShowShortCut(29, isAdd: false);
		ShowShortCut(30, isAdd: false);
	}

	private void OnClickCancel()
	{
		AzurWorld.KiboDuelSystemMgr.HandleCancelSkillRelease();
	}

	private void OnClickConfirm()
	{
		AzurWorld.KiboDuelSystemMgr.HandleConfirmSkillRelease();
	}

	private void SetSkillSlot(int slotType)
	{
		EntityHandle playerMainControl = AzurWorld.playerMgr.myPlayerData.GetPlayerMainControl();
		if (playerMainControl != null && playerMainControl.IsValid())
		{
			SkillProperty.Skill skillBySlot = (playerMainControl.entity as AliveEntity).data.skillProperty.GetSkillBySlot(slotType);
			int id = skillBySlot.id;
			TDSkill data = TDBaseTable<TDSkillTable, TDSkill, int>.GetData(id);
			string value = data.battleSkillIcon[0];
			string value2 = data.name.value;
			m_skillIcon.Value = value;
			m_skillName.Value = value2;
			string value3 = TDSkillLevelTable.GetSkillLevel(id, skillBySlot.skillLevel).skillDescribe.value;
			m_skillDes.Value = value3;
		}
	}

	private void ShowShortCut(int id, bool isAdd)
	{
		ModuleShortcutGuideEventArgs e = new ModuleShortcutGuideEventArgs();
		e.tdId = id;
		e.isAdd = isAdd;
		e.isGray = false;
		ExternalManager.DispatchEvent(EExternalEventType.ShortcutGuidePcChange, e);
	}
}
