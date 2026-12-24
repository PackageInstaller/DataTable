namespace VGame.Mono.Graphics
{
	[Serializable]
	public abstract class CharacterOutlineColorSlots
	{
		public const int SlotCount = 5;

		public bool overrideColor1;

		public Color color1 = Color.black;

		public bool overrideColor2;

		public Color color2 = Color.black;

		public bool overrideColor3;

		public Color color3 = Color.black;

		public bool overrideColor4;

		public Color color4 = Color.black;

		public bool overrideColor5;

		public Color color5 = Color.black;

		public int GetOverrideMask()
		{
			int num = 7;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					if (overrideColor3)
					{
						num = 0;
						continue;
					}
					goto IL_00a8;
				case 8:
					num2 = ExprUtility.Or((num2), (8));
					goto IL_00ca;
				case 1:
					if (overrideColor4)
					{
						num = 8;
						continue;
					}
					goto IL_00ca;
				case 5:
					num2 |= 2;
					goto IL_00f6;
				case 0:
					num2 |= 4;
					goto IL_00a8;
				case 3:
					num2 |= 1;
					goto IL_008d;
				case 4:
					if (overrideColor2)
					{
						num = 5;
						continue;
					}
					goto IL_00f6;
				case 9:
					if (overrideColor5)
					{
						num = 2;
						continue;
					}
					break;
				default:
					num2 = 0;
					if (overrideColor1)
					{
						num = 3;
						continue;
					}
					goto IL_008d;
				case 2:
					{
						num2 |= 16;
						break;
					}
					IL_00ca:
					num = 9;
					continue;
					IL_008d:
					num = 4;
					continue;
					IL_00f6:
					num = 6;
					continue;
					IL_00a8:
					num = 1;
					continue;
				}
				break;
			}
			return num2;
		}

		public bool IsOverride(int slot)
		{
			return (slot switch
			{
				4 => 1, 
				1 => 5, 
				3 => 2, 
				2 => 4, 
				0 => 0, 
				_ => 3, 
			}) switch
			{
				4 => overrideColor3, 
				1 => overrideColor5, 
				5 => overrideColor2, 
				2 => overrideColor4, 
				3 => (byte)(0) != 0, 
				_ => overrideColor1, 
			};
		}

		public Color GetColor(int slot)
		{
			return (slot switch
			{
				4 => 3, 
				3 => 2, 
				2 => 1, 
				1 => 5, 
				0 => 0, 
				_ => 4, 
			}) switch
			{
				2 => color4, 
				5 => color2, 
				3 => color5, 
				1 => color3, 
				4 => Color.black, 
				_ => color1, 
			};
		}

		public void SetColor(int slot, Color color)
		{
			int num;
			switch (slot)
			{
			case 0:
				num = 1;
				break;
			case 4:
				num = 4;
				break;
			case 3:
				num = 0;
				break;
			case 1:
				num = 3;
				break;
			default:
				return;
			case 2:
				num = 2;
				break;
			}
			switch (num)
			{
			case 3:
				color2 = color;
				break;
			default:
				color1 = color;
				break;
			case 2:
				color3 = color;
				break;
			case 0:
				color4 = color;
				break;
			case 4:
				color5 = color;
				break;
			}
		}
	}
}
