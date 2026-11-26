using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Lens.Gameplay.UI.PetDuel;

public class CellPetDuelTarget : UIModule
{
	private const string TXT_CONTENT = "txt_content";

	private const string CONDITION_TOGGLE = "conditionToggle";

	private LTextMeshProUGUIBinderWrap<string> m_txtContent;

	private LToggleBinderWrapBool m_conditionToggle;

	private const string CELL_ANIMATION = "cellAnimation";

	private Animation m_cellAnimation;

	private int lastId;

	private TimerComponent m_Timer;

	private ModuleDuelTarget.DuelTargetData curData;

	public override void BindComponent()
	{
		base.BindComponent();
		m_cellAnimation = bind.GetComponent<Animation>("cellAnimation");
		m_txtContent = new LTextMeshProUGUIBinderWrap<string>("txt_content", bind);
		m_conditionToggle = new LToggleBinderWrapBool("conditionToggle", bind);
	}

	public override void Created()
	{
		m_Timer = AddComponent<TimerComponent>();
	}

	public override void OnClose()
	{
		base.OnClose();
		DisposeTimer();
		m_Timer?.ClearTimer();
	}

	public void SetData(ModuleDuelTarget.DuelTargetData data)
	{
		curData = data;
		if (lastId == 0)
		{
			lastId = data.id;
			m_conditionToggle.Value = false;
		}
		if (lastId != data.id)
		{
			DisposeTimer();
			m_conditionToggle.Value = true;
			TDKiboDuelTask data2 = TDBaseTable<TDKiboDuelTaskTable, TDKiboDuelTask, int>.GetData(lastId);
			string value = data2.task.value;
			int completionTimes = data2.completionTimes;
			string value2 = $"{value} ({completionTimes}/{completionTimes})";
			m_txtContent.Value = value2;
			m_Timer.AddTimerOnce("showTimer", (float f) =>
			{
				m_conditionToggle.Value = false;
				RefreshView();
			}, 1f);
		}
		else
		{
			RefreshView();
		}
		lastId = data.id;
	}

	private void RefreshView()
	{
		if (curData != null)
		{
			TDKiboDuelTask data = TDBaseTable<TDKiboDuelTaskTable, TDKiboDuelTask, int>.GetData(curData.id);
			string value = data.task.value;
			int completionTimes = data.completionTimes;
			string value2 = $"{value} ({curData.value}/{completionTimes})";
			m_txtContent.Value = value2;
			m_conditionToggle.Value = curData.value >= completionTimes;
		}
	}

	private void DisposeTimer()
	{
		m_Timer.RemoveTimer("showTimer");
	}
}
