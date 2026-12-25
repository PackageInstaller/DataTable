namespace Dest.Math;

public struct QuadraticRoots
{
	public double X0;

	public double X1;

	public int RootCount;

	public double this[int p1] => p1 switch
	{
		0 => X0, 
		1 => X1, 
		_ => double.NaN, 
	};
}
