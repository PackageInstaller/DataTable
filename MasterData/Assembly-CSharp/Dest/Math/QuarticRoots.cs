namespace Dest.Math;

public struct QuarticRoots
{
	public double X0;

	public double X1;

	public double X2;

	public double X3;

	public int RootCount;

	public double this[int p1] => p1 switch
	{
		0 => X0, 
		1 => X1, 
		2 => X2, 
		3 => X3, 
		_ => double.NaN, 
	};
}
