using BlackJack.BJFramework.Runtime.UI;

namespace BlackJack.ProjectU.UI;

public class DunHuangMainBGUIController : UIControllerBase
{
	public SpineActor m_spineActor;

	public CommonUIStateController m_uiStateController;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_spineActor = GetComponent<SpineActor>();
		m_uiStateController = GetComponent<CommonUIStateController>();
	}

	public void ShowAnim(bool p1)
	{
		Debug.Log($"ShowAnim isCompleteAll:{p1}");
		m_spineActor.Init();
		m_spineActor.Play((!p1) ? "idle1" : "idle2", 0f, p3: true);
		m_uiStateController.SetToUIStateExtra(p1 ? "Effect" : "None");
	}
}
