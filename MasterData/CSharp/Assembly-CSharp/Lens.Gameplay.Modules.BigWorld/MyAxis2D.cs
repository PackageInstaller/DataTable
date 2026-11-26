using System;

namespace Lens.Gameplay.Modules.BigWorld;

public struct MyAxis2D(MyVector3 x, MyVector3 y)
{
	public MyVector3 x = x;

	public MyVector3 y = y;

	public static readonly MyAxis2D identity = new MyAxis2D(MyVector3.right, MyVector3.up);

	public MyVector3 this[int index]
	{
		get
		{
			return index switch
			{
				0 => x, 
				1 => y, 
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
			default:
				throw new IndexOutOfRangeException("vector idx invalid" + index);
			}
		}
	}
}
