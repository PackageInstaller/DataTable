namespace VGame.YIUI.Common
{
	public static class OneShotRedDotHelper
	{
		private static OneShotRedDotComponent Comp => ((Entity)(YIUIComponent.ClientScene)).GetComponent<OneShotRedDotComponent>();

		public static bool Dismiss(ERedDot key)
		{
			OneShotRedDotComponent oneShotRedDotComponent = default;
						goto __obf_state_1198_default;
			__obf_state_1198_2:
				if (!((OneShotRedDotComponent)(oneShotRedDotComponent)).MarkDismissed(((int)key)))
				{
					goto IL_006b;
				}
				goto __obf_state_1198_3;
			__obf_state_1198_default:
				oneShotRedDotComponent = OneShotRedDotHelper.Comp;
				if (oneShotRedDotComponent != null)
				{
					goto __obf_state_1198_2;
				}
				goto IL_006b;
			__obf_state_1198_0:
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			__obf_state_1198_3:
				{
					RedDotHelper.SetCount((ERedDot)((int)key), (0));
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			IL_006b:
				goto __obf_state_1198_0;


		}

		public static void Restore()
		{
			int num = 3;
			List<int> list = default;
			object obj = default;
			OneShotRedDotComponent oneShotRedDotComponent2 = default;
			while (true)
			{
				object obj2;
				switch (num)
				{
				case 2:
					obj2 = null;
					goto IL_006e;
				case 4:
					list = (List<int>)obj;
					if (list == null)
					{
						return;
					}
					num = 1;
					break;
				case 0:
					obj2 = ((OneShotRedDotComponent)(oneShotRedDotComponent2)).GetShowingKeys();
					goto IL_006e;
				default:
				{
					OneShotRedDotComponent oneShotRedDotComponent = OneShotRedDotHelper.Comp;
					if (oneShotRedDotComponent == null)
					{
						oneShotRedDotComponent2 = oneShotRedDotComponent;
						num = 2;
					}
					else
					{
						oneShotRedDotComponent2 = oneShotRedDotComponent;
						num = 0;
					}
					break;
				}
				case 1:
					{
						List<int>.Enumerator enumerator = list.GetEnumerator();
						try
						{
							while (true)
							{
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (enumerator.MoveNext())
										{
											num = 1;
											continue;
										}
										return;
									}
									break;
								}
								RedDotHelper.SetCount((enumerator.Current), (ExprUtility.Xor((-2097817526), (-2097817525))));
							}
						}
						finally
						{
							switch (0)
							{
							default:
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
					}
					IL_006e:
					obj = obj2;
					num = 4;
					break;
				}
			}
		}
	}
}
