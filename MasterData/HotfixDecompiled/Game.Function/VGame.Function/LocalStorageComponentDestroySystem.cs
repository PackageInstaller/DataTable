namespace VGame.Function
{
	[FriendOf(typeof(LocalStorageComponent))]
	public class LocalStorageComponentDestroySystem : DestroySystem<LocalStorageComponent>
	{
		protected unsafe override void Destroy(LocalStorageComponent self)
		{
			int num = 2;
			TimerComponent timerComponent3 = default;
			TimerComponent timerComponent = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					Application.quitting -= (System.Action)(new System.Action(LocalStorageComponentSystem.OnQuitting));
					Application.focusChanged -= (Action<bool>)(new Action<bool>(LocalStorageComponentSystem.OnFocusChanged));
					((LocalStorageComponent)(self)).FlushGlobalPrefs();
					if (self.CurrentUid != 0L)
					{
						num = 7;
						break;
					}
					goto IL_00cb;
				case 3:
					((TimerComponent)(timerComponent3)).Remove(ref self.GlobalFlushTimerId);
					goto case 8;
				case 5:
					((TimerComponent)(timerComponent)).Remove(ref self.AccountFlushTimerId);
					goto case 1;
				case 0:
				{
					TimerComponent timerComponent4 = Singleton<TimerComponent>.Instance;
					if (timerComponent4 == null)
					{
						timerComponent = timerComponent4;
						num = 1;
					}
					else
					{
						timerComponent = timerComponent4;
						num = 5;
					}
					break;
				}
				case 8:
					num = 0;
					break;
				default:
				{
					TimerComponent timerComponent2 = Singleton<TimerComponent>.Instance;
					if (timerComponent2 == null)
					{
						timerComponent3 = timerComponent2;
						num = 8;
					}
					else
					{
						timerComponent3 = timerComponent2;
						num = 3;
					}
					break;
				}
				case 1:
					num = 6;
					break;
				case 7:
					((LocalStorageComponent)(self)).FlushAccountPrefs();
					goto IL_00cb;
				case 4:
					{
						if (self.GlobalWalStream != null)
						{
							try
							{
								switch (0)
								{
								default:
									self.GlobalWalStream.Close();
									break;
								}
							}
							catch
							{
								switch (0)
								{
								case 0:
									break;
								}
							}
							num = 1;
							goto IL_018e;
						}
						goto IL_019e;
					}
					IL_00cb:
					num = 4;
					break;
					IL_019e:
					num = 0;
					goto IL_018e;
					IL_018e:
					switch (num)
					{
					case 0:
						{
							if (self.AccountWalStream != null)
							{
								try
								{
									switch (0)
									{
									default:
										self.AccountWalStream.Close();
										break;
									}
								}
								catch
								{
									switch (0)
									{
									case 0:
										break;
									}
								}
								num = 1;
								goto IL_020f;
							}
							goto IL_0228;
						}
						IL_0228:
						num = 0;
						goto IL_020f;
						IL_020f:
						switch (num)
						{
						case 0:
							self.GlobalPrefsCache = null;
							self.AccountPrefsCache = null;
							self.IsGlobalPrefsDirty = (byte)(0) != 0;
							self.IsAccountPrefsDirty = (byte)(0) != 0;
							return;
						}
						self.AccountWalStream = null;
						goto IL_0228;
					}
					self.GlobalWalStream = null;
					goto IL_019e;
				}
			}
		}
	}
}
