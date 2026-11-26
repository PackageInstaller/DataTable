namespace Lens.Gameplay.QTE;

public interface IQTEAudioService
{
	void PlayClick(QTERuntimeOperationMode operationMode);

	void PlaySuccess();

	void PlayFailed();
}
