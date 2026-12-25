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

	protected override void RefreshInternal(TaiWuXiShuaiMainNodeViewData p1, TaiWuXiShuaiMainNodeDisplayState p2, bool p3)
	{
		if (m_effectActor == null)
		{
			return;
		}
		if (p2 == TaiWuXiShuaiMainNodeDisplayState.Empty)
		{
			m_effectActor.SetDisableColor();
			m_effectActor.Pause();
			return;
		}
		m_effectActor.SetNormalColor();
		if (p2 == TaiWuXiShuaiMainNodeDisplayState.LowCount)
		{
			m_effectActor.Pause();
		}
		else
		{
			m_effectActor.Resume();
		}
	}
}
