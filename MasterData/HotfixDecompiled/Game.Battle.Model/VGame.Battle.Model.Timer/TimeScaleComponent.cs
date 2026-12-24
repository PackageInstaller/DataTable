namespace VGame.Battle.Model.Timer
{
	public class TimeScaleComponent : Entity, IUpdate, IAwake, IDestroy, IFixedUpdate
	{
		public struct Task
		{
			public bool Enable;

			public FP OriginTimeScale;

			public List<FP> TimeScaleList;

			public int CurrentFrame;

			public int Priority;
		}

		public Task CurrentTask;
	}
}
