using Azur.Gameplay;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

[CSPage("PageTechPointGet")]
public class PageTechPointGet : Page
{
	private const string MODULE_TECH_POINT = "moduleTechPoint";

	private UIBindingBinderWrap<ModuleTechPointGetTop> m_moduleTechPoint;

	public static readonly string Name = "PageTechPointGet";

	private TimerComponent _timer;

	public override void BindComponent()
	{
		base.BindComponent();
		m_moduleTechPoint = new UIBindingBinderWrap<ModuleTechPointGetTop>("moduleTechPoint", bind, this);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_moduleTechPoint.Dispose();
	}

	public override void Created()
	{
	}

	public override void OnOpen()
	{
		base.OnOpen();
		_timer = AddComponent<TimerComponent>();
		m_moduleTechPoint.Value.Refresh();
		m_moduleTechPoint.Value.RegisterHotKey();
		AddEndTimer();
	}

	public override void OnClose()
	{
		base.OnClose();
		_timer.ClearTimer();
	}

	public void AddEndTimer()
	{
		if (_timer != null)
		{
			_timer.RemoveTimer("EndTimer");
			_timer.AddTimerOnce("EndTimer", OnEnd, 3f);
		}
	}

	private void OnEnd(float dt)
	{
		Close();
	}

	public void Close()
	{
		UIManager.Close(name);
	}
}
