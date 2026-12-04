namespace CSnap.Client;

public interface ICameraBattleHelper
{
	bool IsObserver { get; set; }

	bool IsReplayMode { get; set; }

	void BeforeCameraModuleUpdate(ref float dt);

	void AfterCameraModuleUpdate(float dt);

	void OnMainControlCameraChanged(ILogicCamera camera);
}
