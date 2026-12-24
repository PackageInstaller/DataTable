namespace VGame.Mono.Graphics
{
	public sealed class CharacterOutlineColorKeyChannel
	{
		public Color color1 = Color.black;

		public Color color2 = Color.black;

		public Color color3 = Color.black;

		public Color color4 = Color.black;

		public Color color5 = Color.black;

		public Color GetColor(int slot)
		{
			return (slot switch
			{
				2 => 3, 
				0 => 5, 
				3 => 1, 
				4 => 2, 
				1 => 0, 
				_ => 4, 
			}) switch
			{
				3 => color3, 
				0 => color2, 
				1 => color4, 
				2 => color5, 
				4 => Color.black, 
				_ => color1, 
			};
		}

		public void SetColor(int slot, Color color)
		{
			int num;
			switch (slot)
			{
			case 4:
				num = 1;
				break;
			case 3:
				num = 4;
				break;
			case 1:
				num = 2;
				break;
			default:
				return;
			case 0:
				num = 0;
				break;
			case 2:
				num = 3;
				break;
			}
			switch (num)
			{
			case 4:
				color4 = color;
				break;
			case 2:
				color2 = color;
				break;
			default:
				color1 = color;
				break;
			case 3:
				color3 = color;
				break;
			case 1:
				color5 = color;
				break;
			}
		}
	}
}
