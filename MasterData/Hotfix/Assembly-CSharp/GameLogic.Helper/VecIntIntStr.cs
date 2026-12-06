namespace GameLogic.Helper;

public class VecIntIntStr
{
	public int x;

	public int y;

	public string z;

	public static VecIntIntStr zero => new VecIntIntStr(0, 0, string.Empty);

	public VecIntIntStr(int in_x, int in_y, string in_z)
	{
		x = in_x;
		y = in_y;
		z = in_z;
	}
}
