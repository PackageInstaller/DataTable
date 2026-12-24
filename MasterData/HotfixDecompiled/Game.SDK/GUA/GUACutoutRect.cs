namespace GUA
{
	public class GUACutoutRect
	{
		private int top;

		private int bottom;

		private int left;

		private int right;

		public int Top
		{
			get
			{
				return top;
			}
			set
			{
				top = value;
			}
		}

		public int Bottom
		{
			get
			{
				return bottom;
			}
			set
			{
				bottom = value;
			}
		}

		public int Left
		{
			get
			{
				return left;
			}
			set
			{
				left = value;
			}
		}

		public int Right
		{
			get
			{
				return right;
			}
			set
			{
				right = value;
			}
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{\n");
			stringBuilder.Append(" top:").Append(top).Append(",\n");
			stringBuilder.Append(" bottom:").Append(bottom).Append(",\n");
			stringBuilder.Append(" left:").Append(left).Append(",\n");
			stringBuilder.Append(" right:").Append(right).Append(",\n");
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}

		public GUACutoutRect(int top = 0, int bottom = 0, int left = 0, int right = 0)
		{
		}
	}
}
