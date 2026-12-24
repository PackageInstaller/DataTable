namespace Game.Base.UniScript.CanvasCore.Design
{
	[AttributeUsage(AttributeTargets.Field)]
	public class EnumExcludeAttribute : DrawerAttribute
	{
		public readonly int[] excludedValues;

		public EnumExcludeAttribute(params int[] excludedValues)
		{
			int num = 0;
			int[] array = default;
			EnumExcludeAttribute enumExcludeAttribute = default;
			while (true)
			{
				EnumExcludeAttribute enumExcludeAttribute2;
				int[] array2;
				switch (num)
				{
				default:
					base..ctor();
					enumExcludeAttribute2 = this;
					array2 = excludedValues;
					if (array2 == null)
					{
						array = array2;
						enumExcludeAttribute = enumExcludeAttribute2;
						num = 1;
						break;
					}
					goto IL_0043;
				case 1:
					enumExcludeAttribute2 = enumExcludeAttribute;
					array2 = Array.Empty<int>();
					goto IL_0043;
				case 2:
					{
						enumExcludeAttribute.excludedValues = array;
						return;
					}
					IL_0043:
					array = array2;
					enumExcludeAttribute = enumExcludeAttribute2;
					num = 2;
					break;
				}
			}
		}
	}
}
