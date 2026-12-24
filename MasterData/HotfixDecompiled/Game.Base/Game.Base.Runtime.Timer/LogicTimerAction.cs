namespace Game.Base.Runtime.Timer
{
	public class LogicTimerAction
	{
		public long Id;

		public TimerClass TimerClass;

		public object Object;

		public long Frame;

		public long StartFrame;

		public int Type;

		public static LogicTimerAction Create(long id, TimerClass timerClass, long startFrame, FP time, int type, object obj)
		{
			LogicTimerAction logicTimerAction = ((Pools)(Singleton<Pools>.Instance)).Fetch<LogicTimerAction>();
			logicTimerAction.Id = id;
			logicTimerAction.TimerClass = timerClass;
			logicTimerAction.Object = obj;
			logicTimerAction.StartFrame = startFrame;
			logicTimerAction.Frame = TSMath.RoundToInt(((time) / (EngineTime.fixedDeltaTime_Orignal)));
			logicTimerAction.Type = type;
			return logicTimerAction;
		}

		public void Recycle()
		{
			Id = 0;
			Object = null;
			StartFrame = ExprUtility.Multiply((-1691519837), (0));
			Frame = 0;
			TimerClass = (TimerClass)(0);
			Type = 0;
			((Pools)(Singleton<Pools>.Instance)).Recycle((LogicTimerAction)(this));
		}
	}
}
