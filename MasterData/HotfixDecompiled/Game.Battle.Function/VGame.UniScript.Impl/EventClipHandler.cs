namespace VGame.UniScript.Impl
{
	public abstract class EventClipHandler<T> : AActionClipHandler<T> where T : EventClip
	{
		public override void Enter(T clip)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((ExprUtility.Add((944503066), (-853856745))));
			}
			int num = 0;
			if (TraceRt.On)
			{
				num = TraceRt.WI((num), (75056121));
			}
			clip.Triggered = (byte)num != 0;
			base.Enter(clip);
		}

		public override void RootDestroyed(T clip)
		{
			if (TraceRt.On)
			{
				TraceRt.E0((24118410));
			}
			if (TraceRt.On)
			{
				TraceRt.WO((null), (1398128049 ^ 0x46A06B8F));
			}
			clip.OnTriggerEvent = null;
			base.RootDestroyed(clip);
		}
	}
}
