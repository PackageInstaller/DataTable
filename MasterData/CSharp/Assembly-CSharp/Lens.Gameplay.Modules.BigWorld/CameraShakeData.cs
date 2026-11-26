namespace Lens.Gameplay.Modules.BigWorld;

public struct CameraShakeData
{
	public MyVector3 offset;

	public MyFloat amplitudeGain;

	public MyFloat frequencyGain;

	public MyFloat time;

	public MyFloat fadeOut;

	public MyVector3 posFreParam;

	public MyVector3 posAmpParam;

	public MyVector3 rotFreParam;

	public MyVector3 rotAmpParam;

	public bool isRandom;

	public MyFloat m_dampingTime;

	public int type;
}
