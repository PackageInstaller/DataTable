using CSnap.Core;
using CSnap.UIFramework;

namespace CSnap.Client;

public class SkillDetailsCommonPanelController : APanelController
{
	private MonoSkillDetailsCommonPanelController monoData;

	protected override void OnOpen()
	{
		Signals.Get<RoleSkillDetailShowSignal>().AddListener(Refresh);
	}

	protected override void OnClose()
	{
		Signals.Get<RoleSkillDetailShowSignal>().RemoveListener(Refresh);
	}

	private void Refresh(int roleId)
	{
		monoData.FindChild<UITextMeshPro>(transform, "#txt_skill_des").SetText("在做了，在做了");
	}

	private void OnButtonBGClick()
	{
		MonoSingleton<UIViewManager>.Instance.CloseScreen("SkillDetailsCommonPanelController");
	}

	protected override void AddMonoData()
	{
		base.AddMonoData();
		monoData = GetComponent<MonoSkillDetailsCommonPanelController>();
	}

	protected override void AddListeners()
	{
		monoData.btnbg.onClick.AddListener(OnButtonBGClick);
	}

	protected override void RemoveListeners()
	{
		monoData.btnbg.onClick.RemoveListener(OnButtonBGClick);
	}
}
