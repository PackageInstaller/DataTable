namespace Dest.Math;

public struct Triangle3Triangle3Intr
{
	public IntersectionTypes IntersectionType;

	public IntersectionTypes CoplanarIntersectionType;

	public bool Touching;

	public int Quantity;

	public Vector3D Point0;

	public Vector3D Point1;

	public Vector3D Point2;

	public Vector3D Point3;

	public Vector3D Point4;

	public Vector3D Point5;

	public Vector3D this[int _1]
	{
		get
		{
			return _1 switch
			{
				0 => Point0, 
				1 => Point1, 
				2 => Point2, 
				3 => Point3, 
				4 => Point4, 
				5 => Point5, 
				_ => Vector3D.zero, 
			};
		}
		internal set
		{
			switch (_1)
			{
			case 0:
				Point0 = value;
				break;
			case 1:
				Point1 = value;
				break;
			case 2:
				Point2 = value;
				break;
			case 3:
				Point3 = value;
				break;
			case 4:
				Point4 = value;
				break;
			case 5:
				Point5 = value;
				break;
			}
		}
	}
}
