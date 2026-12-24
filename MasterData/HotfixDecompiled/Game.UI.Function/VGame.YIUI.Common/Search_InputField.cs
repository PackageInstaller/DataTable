namespace VGame.YIUI.Common
{
	public sealed class Search_InputField : Search_InputFieldBase
	{
		[CompilerGenerated]
		private Action<string> m_searchAction;

		[CompilerGenerated]
		private System.Action m_inputFieldClearAction;

		public bool IsInSearch { get; private set; }

		private event Action<string> searchAction
		{
			[CompilerGenerated]
			add
			{
				int num = 1;
				Action<string> action = default;
				while (true)
				{
					switch (num)
					{
					case 0:
					{
						Action<string> action2 = action;
						Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange(ref this.m_searchAction, value2, action2);
						if ((object)action == action2)
						{
							return;
						}
						break;
					}
					default:
						action = this.m_searchAction;
						break;
					}
					num = 0;
				}
			}
			[CompilerGenerated]
			remove
			{
				int num = 0;
				Action<string> action = default;
				while (true)
				{
					switch (num)
					{
					case 1:
					{
						Action<string> action2 = action;
						Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange(ref this.m_searchAction, value2, action2);
						if ((object)action == action2)
						{
							return;
						}
						break;
					}
					default:
						action = this.m_searchAction;
						break;
					}
					num = 1;
				}
			}
		}

		private event System.Action inputFieldClearAction
		{
			[CompilerGenerated]
			add
			{
				int num = 0;
				System.Action action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_inputFieldClearAction;
						break;
					case 1:
					{
						System.Action action = action2;
						System.Action value2 = (System.Action)Delegate.Combine(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_inputFieldClearAction, value2, action);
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
				System.Action action2 = default;
				while (true)
				{
					switch (num)
					{
					default:
						action2 = this.m_inputFieldClearAction;
						break;
					case 0:
					{
						System.Action action = action2;
						System.Action value2 = (System.Action)Delegate.Remove(action, value);
						action2 = Interlocked.CompareExchange(ref this.m_inputFieldClearAction, value2, action);
						if ((object)action2 == action)
						{
							return;
						}
						break;
					}
					}
					num = 0;
				}
			}
		}

		public void AddSearchAction(Action<string> action, System.Action clearAction)
		{
			((Search_InputField)(this)).searchAction += (Action<string>)(action);
			((Search_InputField)(this)).inputFieldClearAction += (System.Action)(clearAction);
		}

		public void RemoveSearchAction(Action<string> action, System.Action clearAction)
		{
			((Search_InputField)(this)).searchAction -= (Action<string>)(action);
			((Search_InputField)(this)).inputFieldClearAction -= (System.Action)(clearAction);
		}

		private void ExecuteSearch()
		{
			int num = 1;
			Action<string> action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
				{
					int num2 = 0;
					int num3 = ExprUtility.Multiply((-1691519837), (0));
					TraceRt.ViewEnter((497267283));
					UIHelper.ShowTips((string)("请输入查询内容!"), (TipsMode)(num2), (num3));
					TraceRt.ViewExit();
					return;
				}
				case 4:
					return;
				case 3:
				{
					((Search_InputField)(this)).IsInSearch = (((byte)(1))) != 0;
					Action<string> action2 = this.m_searchAction;
					if (action2 == null)
					{
						action = action2;
						num = 4;
					}
					else
					{
						action = action2;
						num = 0;
					}
					break;
				}
				default:
					num = ((!string.IsNullOrEmpty(((TMP_InputField)(((Search_InputFieldBase)(this)).u_ComSearch_InputFieldTMP_InputField)).text)) ? 3 : 2);
					break;
				case 0:
					action(((TMP_InputField)(((Search_InputFieldBase)(this)).u_ComSearch_InputFieldTMP_InputField)).text);
					return;
				}
			}
		}

		protected override void OnEventClickSearchAction()
		{
			((Search_InputField)(this)).ExecuteSearch();
		}

		protected override void OnEventInputFieldChangedAction(string p1)
		{
			int num = 1;
			System.Action action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					((Search_InputField)(this)).IsInSearch = (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0;
					System.Action action2 = this.m_inputFieldClearAction;
					if (action2 == null)
					{
						action = action2;
						num = 4;
					}
					else
					{
						action = action2;
						num = 2;
					}
					break;
				}
				case 2:
					action();
					return;
				case 4:
					return;
				default:
					if (string.IsNullOrEmpty(p1))
					{
						num = 3;
						break;
					}
					return;
				case 3:
					if (((Search_InputField)(this)).IsInSearch)
					{
						num = 0;
						break;
					}
					return;
				}
			}
		}
	}
}
