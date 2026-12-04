public struct FRotator(float pitch, float yaw, float roll)
{
	public float pitch = pitch;

	public float yaw = yaw;

	public float roll = roll;

	private static readonly FRotator ZeroRotator = new FRotator(0f, 0f, 0f);

	public static FRotator Zero => ZeroRotator;
}
