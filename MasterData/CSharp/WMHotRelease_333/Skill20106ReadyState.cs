public class Skill20106ReadyState : SkillNeedGridReadyState
{
	private int _buffId;

	public override void Begin(AIStateParam param)
	{
		base.Begin(param);
		_buffId = int.Parse(_skill.skBase.SkillReadyStateParam);
	}

	public override void OnStateEvent(AIStateEventType eventType, AIEventParam param)
	{
		if (eventType == AIStateEventType.SelectOptionGrid)
		{
			BaseSelectGrid selectGrid = (param as SelectOptionGridEventParam).SelectGrid;
			MapGridItemCtrl byPos = MapCtrl.inst.gridCtrl.GetByPos(selectGrid.pos);
			if (byPos == null)
			{
				AlertManager.ShowMini(WMClientLanguage.GetString("Key1542"));
			}
			else if (byPos.BuffContainer.CheckHadBuff(_buffId))
			{
				AlertManager.ShowMini(WMClientLanguage.GetString("Key1542"));
			}
			else
			{
				OnSelectPos(selectGrid.pos);
			}
		}
		else
		{
			base.OnStateEvent(eventType, param);
		}
	}
}
