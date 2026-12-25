namespace Dest.Math;

public struct CubicRoots
{
	public double X0;

	public double X1;

	public double X2;

	public int RootCount;

	public double this[int p1] => p1 switch
	{
		0 => X0, 
		1 => X1, 
		2 => X2, 
		_ => double.NaN, 
	};
}
