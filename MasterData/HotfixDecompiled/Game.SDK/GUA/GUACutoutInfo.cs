namespace GUA
{
	public class GUACutoutInfo : GUABaseResult
	{
		private bool hasCutout;

		private bool isCutoutHidden;

		private int screenHeight;

		private int screenWidth;

		private int statusBarHeight;

		private List<GUACutoutRect> cutoutRects;

		private GUACutoutRect safeArea;

		public bool HasCutout
		{
			get
			{
				return hasCutout;
			}
			set
			{
				hasCutout = value;
			}
		}

		public bool IsCutoutHidden
		{
			get
			{
				return isCutoutHidden;
			}
			set
			{
				isCutoutHidden = value;
			}
		}

		public int ScreenHeight
		{
			get
			{
				return screenHeight;
			}
			set
			{
				screenHeight = value;
			}
		}

		public int ScreenWidth
		{
			get
			{
				return screenWidth;
			}
			set
			{
				screenWidth = value;
			}
		}

		public int StatusBarHeight
		{
			get
			{
				return statusBarHeight;
			}
			set
			{
				statusBarHeight = value;
			}
		}

		public List<GUACutoutRect> CutoutRects
		{
			get
			{
				return cutoutRects;
			}
			set
			{
				cutoutRects = value;
			}
		}

		public GUACutoutRect SafeArea
		{
			get
			{
				return safeArea;
			}
			set
			{
				safeArea = value;
			}
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{\n");
			stringBuilder.Append(" base:").Append(base.ToString()).Append(",\n");
			stringBuilder.Append(" hasCutout:").Append(hasCutout).Append(",\n");
			stringBuilder.Append(" isCutoutHidden:").Append(isCutoutHidden).Append(",\n");
			stringBuilder.Append(" screenHeight:").Append(screenHeight).Append(",\n");
			stringBuilder.Append(" screenWidth:").Append(screenWidth).Append(",\n");
			stringBuilder.Append(" statusBarHeight:").Append(statusBarHeight).Append(",\n");
			stringBuilder.Append(" cutoutRects:").Append(",\n");
			for (int i = 0; i < cutoutRects.Count; i++)
			{
				stringBuilder.Append("[\n").Append(cutoutRects[i].ToString()).Append("\n],\n");
			}
			stringBuilder.Append(" safeArea:").Append(safeArea.ToString()).Append(",\n");
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}
	}
}
