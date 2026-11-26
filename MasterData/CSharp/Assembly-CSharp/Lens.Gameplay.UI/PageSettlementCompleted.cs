using System;
using AK.Wwise;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

[CSPage("PageSettlementCompleted")]
public class PageSettlementCompleted : Page, IEscSystem, IUISystem
{
	private TimerComponent timer = new TimerComponent();

	private Action CompletedAction;

	private float m_ShowTime = 1.6f;

	public override void Created()
	{
		AudioManager.Play("Play_SFX_System_UI_EnTrust_Cleared");
	}

	public void OnEsc()
	{
	}

	public override void OnPreOpen()
	{
		timer = AddComponent<TimerComponent>();
		if (!(options is SettlementCompletedData settlementCompletedData))
		{
			return;
		}
		CompletedAction = (Action)Delegate.Combine(CompletedAction, settlementCompletedData.OnClose);
		TDGame data = TDGameTable.GetData("COMPLETED_SHOW_TIME");
		if (data != default(TDGame))
		{
			m_ShowTime = TDGameExtend.floatVal(data);
			if (settlementCompletedData.EndTime > 0f)
			{
				m_ShowTime = settlementCompletedData.EndTime;
			}
		}
	}

	public override void OnOpen()
	{
		if (options is SettlementCompletedData settlementCompletedData)
		{
			if (!settlementCompletedData.IsAutoClose && timer != null)
			{
				timer.AddTimer("SettlementCompleted", SettlementCompleted, m_ShowTime);
			}
		}
		else if (timer != null)
		{
			timer.AddTimer("SettlementCompleted", SettlementCompleted, m_ShowTime);
		}
	}

	public override void OnClose()
	{
		if (timer != null)
		{
			timer.RemoveTimer("SettlementCompleted");
		}
		CompletedAction?.Invoke();
		if (options is SettlementCompletedData settlementCompletedData)
		{
			CompletedAction = (Action)Delegate.Remove(CompletedAction, settlementCompletedData.OnClose);
			CompletedAction = null;
		}
		OnCloseCallback();
	}

	private void SettlementCompleted(float deltaTime)
	{
		UIManager.Close("PageSettlementCompleted");
	}
}
