namespace Lens.Gameplay.Modules.Azur.Montage;

public interface IMontagePlayable
{
	void OnEnter();

	void OnUpdate(MontageFrameData frameData);

	void OnLateUpdate(MontageFrameData frameData);

	void OnLeave();

	void OnPause();

	void OnResume();
}
