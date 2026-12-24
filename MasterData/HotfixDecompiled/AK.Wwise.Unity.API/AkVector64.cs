[StructLayout(LayoutKind.Sequential)]
public class AkVector64
{
	public double X;

	public double Y;

	public double Z;

	public void Zero()
	{
		X = 0.0;
		Y = 0.0;
		Z = 0.0;
	}

	public static implicit operator AkVector64(Vector3 vector)
	{
		return new AkVector64
		{
			X = vector.x,
			Y = vector.y,
			Z = vector.z
		};
	}
}
