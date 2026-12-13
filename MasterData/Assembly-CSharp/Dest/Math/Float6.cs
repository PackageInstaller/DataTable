namespace Dest.Math;

internal struct Float6
{
	private double _0;

	private double _1;

	private double _2;

	private double _3;

	private double _4;

	private double _5;

	public double this[int _1]
	{
		get
		{
			return _1 switch
			{
				0 => _0, 
				1 => _1, 
				2 => _2, 
				3 => _3, 
				4 => _4, 
				5 => _5, 
				_ => 0.0, 
			};
		}
		set
		{
			switch (_1)
			{
			case 0:
				_0 = value;
				break;
			case 1:
				_1 = value;
				break;
			case 2:
				_2 = value;
				break;
			case 3:
				_3 = value;
				break;
			case 4:
				_4 = value;
				break;
			case 5:
				_5 = value;
				break;
			}
		}
	}
}
