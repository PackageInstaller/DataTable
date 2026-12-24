namespace VGame.YIUI.AnnouncementMain
{
	public static class AnnouncementRedPointHelper
	{
		private static bool _registered;

		public static void EnsureRegistered()
		{
			if (!_registered)
			{
				switch (0)
				{
				}
				_registered = (byte)(1) != 0;
				((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).RegisterEvent((Action<Evt_LoadNoticeFinish>)(new Action<Evt_LoadNoticeFinish>(OnNoticeLoaded)), (((byte)(0))) != 0);
			}
		}

		private static void OnNoticeLoaded(Evt_LoadNoticeFinish evt)
		{
			AnnouncementRedPointHelper.RefreshRedPoint((List<NoticeData>)(evt.NoticeDataList));
		}

		public static void RefreshRedPoint()
		{
			int num = 0;
			NoticeSDKModule noticeSDKModule = default;
			while (true)
			{
				switch (num)
				{
				default:
					noticeSDKModule = ((SDKManager)(SDKManager.Instance)).GetModule<NoticeSDKModule>();
					num = ((noticeSDKModule == null) ? 1 : 2);
					break;
				case 1:
					RedDotHelper.SetCount((ERedDot)(ExprUtility.Xor((-2121671537), (-2121671549))), (ExprUtility.Multiply((-1691519837), (0))));
					return;
				case 2:
					AnnouncementRedPointHelper.RefreshRedPoint((List<NoticeData>)(((NoticeSDKModule)(noticeSDKModule)).GetPostLoginNotices()));
					return;
				}
			}
		}

		private static void RefreshRedPoint(List<NoticeData> notices)
		{
			int num;
			if (notices != null)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 2;
			goto IL_0008;
			IL_0008:
			NoticeData current = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					RedDotHelper.SetCount((ERedDot)(12), (0));
					return;
				case 0:
				{
					int num2 = 0;
					List<NoticeData>.Enumerator enumerator = notices.GetEnumerator();
					try
					{
						while (true)
						{
							IL_010a:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!AnnouncementNoticeReadStorage.IsNoticeRead((((NoticeData)(current)).NoticeId)))
									{
										num = 3;
										continue;
									}
									break;
								default:
									current = enumerator.Current;
									if (current != null)
									{
										num = 2;
										continue;
									}
									break;
								case 1:
									if (enumerator.MoveNext())
									{
										num = 4;
										continue;
									}
									goto end_IL_007f;
								case 3:
									num2 += 1;
									break;
								case 2:
									if (((NoticeData)(current)).DisplayCategory == (NoticeDisplayCategory)2)
									{
										num = 0;
										continue;
									}
									break;
								}
								goto IL_010a;
								continue;
								end_IL_007f:
								break;
							}
							break;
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
					switch (0)
					{
					}
					RedDotHelper.SetCount((ERedDot)(12), (num2));
					return;
				}
				}
				if (notices.Count == 0)
				{
					break;
				}
				num = 0;
			}
			goto IL_001c;
		}
	}
}
