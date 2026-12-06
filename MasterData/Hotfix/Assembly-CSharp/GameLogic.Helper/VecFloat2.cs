namespace GameLogic.Helper;

public class VecFloat2
{
	public float x;

	public float y;

	public static VecFloat2 zero => new VecFloat2(0f, 0f);

	public VecFloat2(float in_x, float in_y)
	{
		x = in_x;
		y = in_y;
	}
}
