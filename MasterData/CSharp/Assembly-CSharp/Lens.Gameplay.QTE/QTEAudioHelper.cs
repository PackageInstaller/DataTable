using AK.Wwise;

namespace Lens.Gameplay.QTE;

public static class QTEAudioHelper
{
	private const string ClickSingleEvent = "Play_SFX_System_UI_QTE_Click_Single";

	private const string ClickMultiEvent = "Play_SFX_System_UI_QTE_Click_Multi";

	private const string SuccessEvent = "Play_SFX_System_UI_QTE_Click_Success";

	private const string FailedEvent = "Play_SFX_System_UI_QTE_Click_Failed";

	private const string ChallengeFailedEvent = "Play_SFX_System_UI_QTE_ChallengeFailed";

	public static void PlayClick(QTERuntimeOperationMode operationMode)
	{
		AudioManager.Play((operationMode == QTERuntimeOperationMode.RapidTap) ? "Play_SFX_System_UI_QTE_Click_Multi" : "Play_SFX_System_UI_QTE_Click_Single");
	}

	public static void PlaySuccess()
	{
		AudioManager.Play("Play_SFX_System_UI_QTE_Click_Success");
	}

	public static void PlayFailed()
	{
		AudioManager.Play("Play_SFX_System_UI_QTE_Click_Failed");
	}

	public static void PlayChallengeFailed()
	{
		AudioManager.Play("Play_SFX_System_UI_QTE_ChallengeFailed");
	}
}
