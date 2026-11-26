using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

[CSPage("PageMultiComplete")]
public class PageMultiComplete : Page, IEscSystem, IUISystem
{
	private TimerComponent timer = new TimerComponent();

	private float m_ShowTime = 1.6f;

	public override void Created()
	{
	}

	public void OnEsc()
	{
	}

	public override void OnPreOpen()
	{
		timer = AddComponent<TimerComponent>();
		TDGame data = TDGameTable.GetData("COMPLETED_SHOW_TIME");
		if (data != default(TDGame))
		{
			m_ShowTime = TDGameExtend.floatVal(data);
		}
	}

	public override void OnOpen()
	{
		timer?.AddTimer("MultiComplete", OnShowTimeEnd, m_ShowTime);
	}

	public override void OnClose()
	{
		timer?.RemoveTimer("MultiComplete");
		OnCloseCallback();
	}

	private void OnShowTimeEnd(float deltaTime)
	{
		UIManager.Close("PageMultiComplete");
	}
}
