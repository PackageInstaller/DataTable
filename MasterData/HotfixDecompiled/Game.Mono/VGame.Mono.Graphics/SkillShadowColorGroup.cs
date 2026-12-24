namespace VGame.Mono.Graphics
{
	public sealed class SkillShadowColorGroup
	{
		private static readonly Color DefaultShallow = new Color(1852678144, 1852678144, 1852678144, 1908845755);

		private static readonly Color DefaultShadow = new Color(-1889653745, -1889653745, -1889653745, 1908845755);

		public Color shallow1 = DefaultShallow;

		public Color shallow2 = DefaultShallow;

		public Color shallow3 = DefaultShallow;

		public Color shallow4 = DefaultShallow;

		public Color shallow5 = DefaultShallow;

		public Color shadow1 = DefaultShadow;

		public Color shadow2 = DefaultShadow;

		public Color shadow3 = DefaultShadow;

		public Color shadow4 = DefaultShadow;

		public Color shadow5 = DefaultShadow;

		public Color Get(int index)
		{
			return (index switch
			{
				8 => 10, 
				2 => 0, 
				4 => 1, 
				1 => 9, 
				7 => 3, 
				9 => 4, 
				3 => 2, 
				0 => 6, 
				5 => 7, 
				6 => 8, 
				_ => 5, 
			}) switch
			{
				7 => shadow1, 
				8 => shadow2, 
				4 => shadow5, 
				10 => shadow4, 
				9 => shallow2, 
				3 => shadow3, 
				2 => shallow4, 
				1 => shallow5, 
				0 => shallow3, 
				5 => Color.black, 
				_ => shallow1, 
			};
		}

		public void Set(int index, Color value)
		{
			int num;
			switch (index)
			{
			case 1:
				num = 6;
				break;
			case 5:
				num = 3;
				break;
			case 2:
				num = 5;
				break;
			default:
				return;
			case 6:
				num = 8;
				break;
			case 0:
				num = 0;
				break;
			case 9:
				num = 2;
				break;
			case 8:
				num = 4;
				break;
			case 4:
				num = 7;
				break;
			case 3:
				num = 1;
				break;
			case 7:
				num = 9;
				break;
			}
			switch (num)
			{
			case 4:
				shadow4 = value;
				break;
			case 3:
				shadow1 = value;
				break;
			default:
				shallow1 = value;
				break;
			case 5:
				shallow3 = value;
				break;
			case 7:
				shallow5 = value;
				break;
			case 6:
				shallow2 = value;
				break;
			case 9:
				shadow3 = value;
				break;
			case 1:
				shallow4 = value;
				break;
			case 8:
				shadow2 = value;
				break;
			case 2:
				shadow5 = value;
				break;
			}
		}
	}
}
