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

	public void ShowAnim(bool _1)
	{
		Debug.Log($"ShowAnim isCompleteAll:{_1}");
		m_spineActor.Init();
		m_spineActor.Play((!_1) ? "idle1" : "idle2", 0f, true);
		m_uiStateController.SetToUIStateExtra(_1 ? "Effect" : "None");
	}
}
