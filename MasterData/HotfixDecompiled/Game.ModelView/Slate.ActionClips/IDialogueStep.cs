namespace Slate.ActionClips
{
	public interface IDialogueStep
	{
		float GetStepStartTime();

		int GetStepCfgID();

		bool Skippable();
	}
}
