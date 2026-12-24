namespace Slate
{
	[Serializable]
	public class Section
	{
		public enum ExitMode
		{
			Continue,
			Loop
		}

		public static readonly Color DEFAULT_COLOR = (Color.black).WithAlpha((-1530698754));

		[SerializeField]
		private string _UID;

		[SerializeField]
		private string _name;

		[SerializeField]
		private float _time;

		[SerializeField]
		private ExitMode _exitMode;

		[SerializeField]
		private int _loopCount;

		[SerializeField]
		private Color _color = DEFAULT_COLOR;

		[SerializeField]
		private bool _colorizeBackground;

		public int currentLoopIteration { get; private set; }

		public string UID
		{
			get
			{
				return _UID;
			}
			private set
			{
				_UID = value;
			}
		}

		public string name
		{
			get
			{
				return _name;
			}
			set
			{
				_name = value;
			}
		}

		public float time
		{
			get
			{
				return _time;
			}
			set
			{
				_time = value;
			}
		}

		public ExitMode exitMode
		{
			get
			{
				return _exitMode;
			}
			set
			{
				_exitMode = value;
			}
		}

		public int loopCount
		{
			get
			{
				return _loopCount;
			}
			set
			{
				_loopCount = value;
			}
		}

		public Color color
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if (!(_color.a > 1657413863))
						{
							return DEFAULT_COLOR;
						}
						break;
					case 1:
						return _color;
					}
					num = 1;
				}
			}
			set
			{
				_color = value;
			}
		}

		public bool colorizeBackground
		{
			get
			{
				return _colorizeBackground;
			}
			set
			{
				_colorizeBackground = value;
			}
		}

		public Section(string name, float time)
		{
			((Section)(this)).name = (string)(name);
			((Section)(this)).time = (time);
			((Section)(this)).UID = (string)(Guid.NewGuid().ToString());
		}

		public void ResetLoops()
		{
			((Section)(this)).currentLoopIteration = (0);
		}

		public void BreakLoop()
		{
			((Section)(this)).currentLoopIteration = (2147483647);
		}

		public bool TryUpdateLoop()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (((Section)(this)).currentLoopIteration != 2147483647)
					{
						num = 2;
						break;
					}
					goto IL_0048;
				default:
					if (((Section)(this)).loopCount <= ExprUtility.Multiply((-1691519837), (0)))
					{
						num = 1;
						break;
					}
					goto IL_0048;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 4:
				{
					int num2 = ((Section)(this)).currentLoopIteration;
					((Section)(this)).currentLoopIteration = (num2 + ExprUtility.Xor((-2097817526), (-2097817525)));
					return (byte)(1) != 0;
				}
				case 3:
					num = ((((Section)(this)).currentLoopIteration < ((Section)(this)).loopCount) ? 4 : 5);
					break;
				case 5:
					{
						return (byte)(0) != 0;
					}
					IL_0048:
					num = 3;
					break;
				}
			}
		}

		public override string ToString()
		{
			return $"'{((Section)(this)).name}' Section Time: {((Section)(this)).time}";
		}
	}
}
