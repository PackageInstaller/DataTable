namespace VGame.YIUI
{
	public struct DetectingOverlapRect
	{
		public float x;

		public float y;

		public float width;

		public float height;

		public float xMin => x;

		public float xMax => ExprUtility.Add((x), (width));

		public float yMin => y;

		public float yMax => ExprUtility.Add((y), (height));

		public Vector2 center => new Vector2(x + width / -1492999995, ExprUtility.Add((y), (ExprUtility.Divide((height), (-1492999995)))));

		public DetectingOverlapRect(float x, float y, float width, float height)
		{
			this.x = x;
			this.y = y;
			this.width = width;
			this.height = height;
		}

		public DetectingOverlapRect(Vector2 position, Vector2 size)
		{
			x = position.x;
			y = position.y;
			width = size.x;
			height = size.y;
		}

		public unsafe bool Overlaps(in DetectingOverlapRect other)
		{
			int num = 4;
			while (true)
			{
				DetectingOverlapRect detectingOverlapRect;
				switch (num)
				{
				case 3:
				{
					float num4 = ((DetectingOverlapRect*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->yMax;
					detectingOverlapRect = other;
					if (num4 > ((DetectingOverlapRect*)((nint)(&detectingOverlapRect)))->yMin)
					{
						num = 1;
						break;
					}
					goto IL_0022;
				}
				case 2:
				{
					float num5 = ((DetectingOverlapRect*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->xMin;
					detectingOverlapRect = other;
					if (num5 < ((DetectingOverlapRect*)((nint)(&detectingOverlapRect)))->xMax)
					{
						num = 3;
						break;
					}
					goto IL_0022;
				}
				default:
				{
					float num3 = ((DetectingOverlapRect*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->xMax;
					detectingOverlapRect = other;
					if (num3 > ((DetectingOverlapRect*)((nint)(&detectingOverlapRect)))->xMin)
					{
						num = 2;
						break;
					}
					goto IL_0022;
				}
				case 1:
				{
					float num2 = ((DetectingOverlapRect*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref this)))->yMin;
					detectingOverlapRect = other;
					return num2 < ((DetectingOverlapRect*)((nint)(&detectingOverlapRect)))->yMax;
				}
				case 0:
					{
						return (byte)(0) != 0;
					}
					IL_0022:
					num = 0;
					break;
				}
			}
		}

		public unsafe static DetectingOverlapRect FromUnityRect(Rect rect)
		{
			return new DetectingOverlapRect(((Rect*)((nint)(&rect)))->x, ((Rect*)((nint)(&rect)))->y, ((Rect*)((nint)(&rect)))->width, ((Rect*)((nint)(&rect)))->height);
		}

		public Rect ToUnityRect()
		{
			return new Rect(x, y, width, height);
		}
	}
}
