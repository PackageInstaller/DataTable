namespace Game.Base.UniScript.TL
{
	public interface IDirectableTimePointer
	{
		bool triggered { get; set; }

		IDirectable target { get; }

		FP time { get; }

		int priority { get; }

		void TriggerForward(FP currentTime, FP previousTime);

		void TriggerBackward(FP currentTime, FP previousTime);

		void Update(FP currentTime, FP previousTime);
	}
}
