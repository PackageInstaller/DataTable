using Lens.Gameplay.QTE;

namespace Lens.Gameplay.Story;

internal sealed class StoryQTEAudioService : IQTEAudioService
{
	public void PlayClick(QTERuntimeOperationMode operationMode)
	{
		QTEAudioHelper.PlayClick(operationMode);
	}

	public void PlaySuccess()
	{
		QTEAudioHelper.PlaySuccess();
	}

	public void PlayFailed()
	{
		QTEAudioHelper.PlayFailed();
	}
}
