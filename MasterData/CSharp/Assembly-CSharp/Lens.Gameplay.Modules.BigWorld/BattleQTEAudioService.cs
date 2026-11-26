using Lens.Gameplay.QTE;

namespace Lens.Gameplay.Modules.BigWorld;

internal sealed class BattleQTEAudioService : IQTEAudioService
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
