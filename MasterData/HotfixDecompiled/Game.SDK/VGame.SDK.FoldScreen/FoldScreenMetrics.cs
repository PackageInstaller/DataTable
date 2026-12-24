namespace VGame.SDK.FoldScreen
{
	public struct FoldScreenMetrics : IEquatable<FoldScreenMetrics>
	{
		public int Width;

		public int Height;

		public int DpWidth;

		public int DpHeight;

		public int Orientation;

		public int Dpi;

		public bool IsValid
		{
			get
			{
				if (Width > 0)
				{
					return Height > 0;
				}
				return false;
			}
		}

		public float Aspect
		{
			get
			{
				if (Height != 0)
				{
					return (float)Width / (float)Height;
				}
				return 0f;
			}
		}

		public bool Equals(FoldScreenMetrics other)
		{
			if (Width == other.Width && Height == other.Height)
			{
				return Orientation == other.Orientation;
			}
			return false;
		}

		public override bool Equals(object obj)
		{
			if (obj is FoldScreenMetrics other)
			{
				return Equals(other);
			}
			return false;
		}

		public override int GetHashCode()
		{
			return (Width * 397) ^ (Height * 31) ^ Orientation;
		}

		public override string ToString()
		{
			return $"{Width}x{Height}px ({DpWidth}x{DpHeight}dp) orientation={Orientation} dpi={Dpi}";
		}

		public static bool TryParse(string payload, out FoldScreenMetrics metrics)
		{
			metrics = default;
			if (string.IsNullOrEmpty(payload))
			{
				return false;
			}
			string[] array = payload.Split('|');
			if (array.Length < 6)
			{
				return false;
			}
			if (!int.TryParse(array[0], out var result) || !int.TryParse(array[1], out var result2))
			{
				return false;
			}
			int.TryParse(array[2], out var result3);
			int.TryParse(array[3], out var result4);
			int.TryParse(array[4], out var result5);
			int.TryParse(array[5], out var result6);
			metrics = new FoldScreenMetrics
			{
				Width = result,
				Height = result2,
				DpWidth = result3,
				DpHeight = result4,
				Orientation = result5,
				Dpi = result6
			};
			return metrics.IsValid;
		}
	}
}
