using BlackJack.BJFramework.Runtime.Prefab;

namespace BlackJack.ProjectU.UI;

internal sealed class TaiWuXiShuaiMainCatchNodeUIController : TaiWuXiShuaiMainNodeUIControllerBase
{
	[AutoBind("./Image/SpineDummy/ui_ququrukou_1_Graphic_Prefab", AutoBindAttribute.InitState.NotInit, true)]
	public SpineActor m_effectActor;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_effectActor?.Init();
	}

	protected override void RefreshInternal(TaiWuXiShuaiMainNodeViewData _1, TaiWuXiShuaiMainNodeDisplayState _1, bool _1)
	{
		if (m_effectActor == null)
		{
			return;
		}
		if (_1 == TaiWuXiShuaiMainNodeDisplayState.Empty)
		{
			m_effectActor.SetDisableColor();
			m_effectActor.Pause();
			return;
		}
		m_effectActor.SetNormalColor();
		if (_1 == TaiWuXiShuaiMainNodeDisplayState.LowCount)
		{
			m_effectActor.Pause();
		}
		else
		{
			m_effectActor.Resume();
		}
	}
}
