using System;

namespace Lens.Gameplay.Modules.BigWorld;

public struct MyAxis3D(MyVector3 right, MyVector3 up, MyVector3 forward)
{
	public MyVector3 x = right;

	public MyVector3 y = up;

	public MyVector3 z = forward;

	public static readonly MyAxis3D identity = new MyAxis3D(MyVector3.right, MyVector3.up, MyVector3.forward);

	public MyVector3 this[int index]
	{
		get
		{
			return index switch
			{
				0 => x, 
				1 => y, 
				2 => z, 
				_ => throw new IndexOutOfRangeException("vector idx invalid" + index), 
			};
		}
		set
		{
			switch (index)
			{
			case 0:
				x = value;
				break;
			case 1:
				y = value;
				break;
			case 2:
				z = value;
				break;
			default:
				throw new IndexOutOfRangeException("vector idx invalid" + index);
			}
		}
	}

	public MyVector3 WorldToLocal(MyVector3 vec)
	{
		MyFloat myFloat = MyVector3.Dot(x, vec);
		MyFloat myFloat2 = MyVector3.Dot(y, vec);
		MyFloat myFloat3 = MyVector3.Dot(z, vec);
		return new MyVector3(myFloat, myFloat2, myFloat3);
	}

	public MyVector3 LocalToWorld(MyVector3 vec)
	{
		return x * vec.x + y * vec.y + z * vec.z;
	}
}
