namespace VGame.YIUI.AnnouncementMain
{
	internal static class AnnouncementNoticeReadStorage
	{
		[Serializable]
		private sealed class AnnouncementReadStateWrapper
		{
			public List<int> NoticeIds = new List<int>();
		}

		private const string PlayerPrefsKey = "AnnouncementMainPanel.ReadStates";

		private static HashSet<int> _readNoticeIds;

		public static bool IsNoticeRead(int noticeId)
		{
			AnnouncementNoticeReadStorage.EnsureCacheLoaded();
			return ((HashSet<int>)(_readNoticeIds)).Contains((noticeId));
		}

		public static void MarkAsRead(int noticeId)
		{
			switch (0)
			{
			}
			AnnouncementNoticeReadStorage.EnsureCacheLoaded();
			if (((HashSet<int>)(_readNoticeIds)).Add((noticeId)))
			{
				AnnouncementNoticeReadStorage.Save();
			}
		}

		private static void EnsureCacheLoaded()
		{
			if (_readNoticeIds != null)
			{
				return;
			}
			int num = 1;
			AnnouncementReadStateWrapper announcementReadStateWrapper = default;
			object obj = default;
			while (true)
			{
				switch (num)
				{
				case 0:
				{
					string text = PlayerPrefs.GetString((string)("AnnouncementMainPanel.ReadStates"));
					if (string.IsNullOrWhiteSpace(text))
					{
						return;
					}
					try
					{
						num = 1;
						while (true)
						{
							switch (num)
							{
							default:
								announcementReadStateWrapper = JsonUtility.FromJson<AnnouncementNoticeReadStorage.AnnouncementReadStateWrapper>((string)(text));
								obj = announcementReadStateWrapper?.NoticeIds;
								num = 0;
								break;
							case 0:
								if (obj != null)
								{
									num = 2;
									break;
								}
								return;
							case 2:
							{
								List<int>.Enumerator enumerator = announcementReadStateWrapper.NoticeIds.GetEnumerator();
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
												if (!enumerator.MoveNext())
												{
													return;
												}
												num = 1;
												continue;
											}
											break;
										}
										int current = enumerator.Current;
										((HashSet<int>)(_readNoticeIds)).Add((current));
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
							}
						}
					}
					catch (Exception ex)
					{
						switch (0)
						{
						}
						Exception arg = ex;
						UnityEngine.Debug.LogWarning(($"[AnnouncementNoticeReadStorage] Failed to parse saved data: {arg}"));
						((HashSet<int>)(_readNoticeIds)).Clear();
						return;
					}
				}
				default:
					_readNoticeIds = new HashSet<int>();
					if (!PlayerPrefs.HasKey((string)("AnnouncementMainPanel.ReadStates")))
					{
						return;
					}
					num = 0;
					break;
				}
			}
		}

		private static void Save()
		{
			string text = JsonUtility.ToJson((new AnnouncementReadStateWrapper
			{
				NoticeIds = new List<int>(_readNoticeIds)
			}));
			PlayerPrefs.SetString((string)("AnnouncementMainPanel.ReadStates"), (string)(text));
			PlayerPrefs.Save();
		}
	}
}
