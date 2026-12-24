namespace VGame.Mono.Graphics
{
	public sealed class SkillOverlayIgnoreBank
	{
		public const int Capacity = 12;

		public bool m0;

		public bool m1;

		public bool m2;

		public bool m3;

		public bool m4;

		public bool m5;

		public bool m6;

		public bool m7;

		public bool m8;

		public bool m9;

		public bool m10;

		public bool m11;

		public bool Get(int index)
		{
			return (index switch
			{
				9 => 12, 
				4 => 7, 
				1 => 3, 
				5 => 9, 
				2 => 2, 
				6 => 8, 
				3 => 4, 
				11 => 0, 
				10 => 5, 
				8 => 6, 
				7 => 11, 
				0 => 1, 
				_ => 10, 
			}) switch
			{
				6 => m8, 
				3 => m1, 
				8 => m6, 
				2 => m2, 
				0 => m11, 
				4 => m3, 
				9 => m5, 
				12 => m9, 
				7 => m4, 
				11 => m7, 
				5 => m10, 
				10 => (byte)ExprUtility.Multiply((-1691519837), (0)) != 0, 
				_ => m0, 
			};
		}

		public void Set(int index, bool value)
		{
			int num;
			switch (index)
			{
			case 1:
				num = 8;
				break;
			case 3:
				num = 5;
				break;
			case 4:
				num = 11;
				break;
			case 8:
				num = 4;
				break;
			default:
				return;
			case 2:
				num = 10;
				break;
			case 6:
				num = 9;
				break;
			case 9:
				num = 6;
				break;
			case 5:
				num = 2;
				break;
			case 7:
				num = 7;
				break;
			case 10:
				num = 1;
				break;
			case 11:
				num = 0;
				break;
			case 0:
				num = 3;
				break;
			}
			switch (num)
			{
			case 7:
				m7 = value;
				break;
			case 8:
				m1 = value;
				break;
			case 11:
				m4 = value;
				break;
			case 10:
				m2 = value;
				break;
			default:
				m0 = value;
				break;
			case 2:
				m5 = value;
				break;
			case 4:
				m8 = value;
				break;
			case 5:
				m3 = value;
				break;
			case 9:
				m6 = value;
				break;
			case 6:
				m9 = value;
				break;
			case 1:
				m10 = value;
				break;
			case 0:
				m11 = value;
				break;
			}
		}
	}
}
