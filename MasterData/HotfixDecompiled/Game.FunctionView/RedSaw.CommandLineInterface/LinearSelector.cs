namespace RedSaw.CommandLineInterface
{
	internal class LinearSelector
	{
		[CompilerGenerated]
		private Action<int> m_OnSelectionChanged;

		private readonly List<string> optionsBuffer;

		private int currentIndex;

		private int TotalCount
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 2:
						return 0;
					case 1:
						return optionsBuffer.Count;
					}
					num = ((optionsBuffer == null) ? 2 : 1);
				}
			}
		}

		public int SelectionIndex => currentIndex;

		public event Action<int> OnSelectionChanged
		{
			[CompilerGenerated]
			add
			{
				int num = 0;
				Action<int> action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_OnSelectionChanged;
						break;
					case 1:
					{
						Action<int> action = action2;
						Action<int> value2 = (Action<int>)Delegate.Combine(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_OnSelectionChanged, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 1;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 1;
				Action<int> action = default;
				while (true)
				{
					switch (num)
					{
					case 0:
					{
						Action<int> action2 = action;
						Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange(ref this.m_OnSelectionChanged, value2, action2);
						if ((object)action == action2)
						{
							return;
						}
						break;
					}
					default:
						action = this.m_OnSelectionChanged;
						break;
					}
					num = 0;
				}
			}
		}

		public LinearSelector()
		{
			optionsBuffer = new List<string>();
			currentIndex = -1;
		}

		public void LoadOptions(List<string> options)
		{
			optionsBuffer.Clear();
			optionsBuffer.AddRange(options);
			currentIndex = -1;
		}

		public bool GetCurrentSelection(out string selection)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)(0) != 0;
				default:
					selection = string.Empty;
					num = ((currentIndex == -1) ? 2 : 1);
					break;
				case 1:
					selection = optionsBuffer[currentIndex];
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}

		public void MoveNext()
		{
			int num = 4;
			Action<int> action3 = default;
			LinearSelector linearSelector3 = default;
			int num3 = default;
			Action<int> action = default;
			LinearSelector linearSelector2 = default;
			while (true)
			{
				LinearSelector linearSelector;
				int num2;
				switch (num)
				{
				case 1:
					action3(currentIndex);
					return;
				default:
					if (((LinearSelector)(this)).TotalCount == 0)
					{
						return;
					}
					num = 8;
					break;
				case 6:
				{
					linearSelector3.currentIndex = num3;
					Action<int> action4 = this.m_OnSelectionChanged;
					if (action4 == null)
					{
						action = action4;
						num = 10;
					}
					else
					{
						action = action4;
						num = 2;
					}
					break;
				}
				case 9:
					linearSelector = linearSelector2;
					num2 = ExprUtility.Add((currentIndex), (1));
					goto IL_014c;
				case 5:
					linearSelector = linearSelector2;
					num2 = 0;
					goto IL_014c;
				case 3:
					if (currentIndex >= ((LinearSelector)(this)).TotalCount - (1))
					{
						linearSelector2 = this;
						num = 5;
					}
					else
					{
						linearSelector2 = this;
						num = 9;
					}
					break;
				case 7:
				{
					currentIndex = 0;
					Action<int> action2 = this.m_OnSelectionChanged;
					if (action2 == null)
					{
						action3 = action2;
						num = 0;
					}
					else
					{
						action3 = action2;
						num = 1;
					}
					break;
				}
				case 0:
					return;
				case 8:
					num = ((currentIndex == -1) ? 7 : 3);
					break;
				case 10:
					return;
				case 2:
					{
						action(currentIndex);
						return;
					}
					IL_014c:
					num3 = num2;
					linearSelector3 = linearSelector;
					num = 6;
					break;
				}
			}
		}

		public void MoveLast()
		{
			int num = 10;
			Action<int> action2 = default;
			LinearSelector linearSelector = default;
			LinearSelector linearSelector3 = default;
			int num3 = default;
			Action<int> action = default;
			while (true)
			{
				LinearSelector linearSelector2;
				int num2;
				switch (num)
				{
				case 9:
					action2(currentIndex);
					return;
				case 3:
					linearSelector2 = linearSelector;
					num2 = currentIndex - ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_016d;
				case 2:
				{
					linearSelector3.currentIndex = num3;
					Action<int> action3 = this.m_OnSelectionChanged;
					if (action3 == null)
					{
						action = action3;
						num = 1;
					}
					else
					{
						action = action3;
						num = 8;
					}
					break;
				}
				case 0:
					return;
				case 4:
					linearSelector2 = linearSelector;
					num2 = ((LinearSelector)(this)).TotalCount - (1);
					goto IL_016d;
				case 5:
				{
					currentIndex = ExprUtility.Subtract((((LinearSelector)(this)).TotalCount), (1));
					Action<int> action4 = this.m_OnSelectionChanged;
					if (action4 == null)
					{
						action2 = action4;
						num = 0;
					}
					else
					{
						action2 = action4;
						num = 9;
					}
					break;
				}
				case 1:
					return;
				case 6:
					num = ((currentIndex != -1) ? 7 : 5);
					break;
				default:
					if (((LinearSelector)(this)).TotalCount == 0)
					{
						return;
					}
					num = 6;
					break;
				case 7:
					if (currentIndex <= 0)
					{
						linearSelector = this;
						num = 4;
					}
					else
					{
						linearSelector = this;
						num = 3;
					}
					break;
				case 8:
					{
						action(currentIndex);
						return;
					}
					IL_016d:
					num3 = num2;
					linearSelector3 = linearSelector2;
					num = 2;
					break;
				}
			}
		}
	}
}
