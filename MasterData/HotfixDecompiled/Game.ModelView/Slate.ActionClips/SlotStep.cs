namespace Slate.ActionClips
{
	public class SlotStep : ActionClip, IDialogueStep
	{
		public override bool isValid => (byte)(1) != 0;

		public float GetStepStartTime()
		{
			return ((Slate.ActionClip)(this)).startTime;
		}

		public int GetStepCfgID()
		{
			return ExprUtility.Xor((-2097817526), (-2097817525));
		}

		public bool Skippable()
		{
			return (byte)(1) != 0;
		}
	}
}
