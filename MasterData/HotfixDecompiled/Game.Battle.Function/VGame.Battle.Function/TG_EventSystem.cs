namespace VGame.Battle.Function
{
	public static class TG_EventSystem
	{
		public static void OnFireEvent<T>(this TG_Event<T> self, T evt) where T : IScriptEventArg
		{
			if (TraceRt.On)
			{
				TraceRt.E0((344559285));
			}
			VGame.Battle.Model.BuffGraph buffGraph = ((Node)(self)).rootGraph as VGame.Battle.Model.BuffGraph;
			PassiveSkillInstance passiveSkillInstance = null;
			if (buffGraph != null)
			{
				passiveSkillInstance = buffGraph.buff.ownerSkill;
			}
			if (passiveSkillInstance != null && !((PassiveSkillInstance)(passiveSkillInstance)).CanTriggerEvent())
			{
				return;
			}
			if (((ValueInput<int>)(self.totalTimes)).value != -1)
			{
				if (self.triggeredTimes >= ((ValueInput<int>)(self.totalTimes)).value)
				{
					return;
				}
				int num = ExprUtility.Add((self.triggeredTimes), (1));
				if (TraceRt.On)
				{
					num = TraceRt.WI((num), (82957637));
				}
				self.triggeredTimes = num;
			}
			if ((((ValueInput<FP>)(self.TriggerTimeInterval)).value) > ((0)))
			{
				if (((ET.Game.FixedTime) - (self.TriggeredTimestamp)) < (((ValueInput<FP>)(self.TriggerTimeInterval)).value))
				{
					return;
				}
				FP fP = ET.Game.FixedTime;
				if (TraceRt.On)
				{
					fP = __TraceHelpers.W_FP((fP), (75046673));
				}
				self.TriggeredTimestamp = fP;
			}
			if (TraceRt.On)
			{
				TraceRt.WS((94687971));
			}
			self.evtObj = evt;
			((FlowOutput)(self.exec)).Call((default));
		}
	}
}
