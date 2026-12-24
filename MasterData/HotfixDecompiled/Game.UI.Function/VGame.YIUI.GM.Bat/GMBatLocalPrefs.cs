namespace VGame.YIUI.GM.Bat
{
	public static class GMBatLocalPrefs
	{
		[Serializable]
		private class PinnedIdListWrapper
		{
			public List<int> ids = new List<int>();
		}

		private const string PrefsKey = "GMBat_PinnedIds";

		private static List<int> _pinnedIds;

		public static IReadOnlyList<int> PinnedIds
		{
			get
			{
				if (_pinnedIds == null)
				{
					GMBatLocalPrefs.Load();
				}
				return _pinnedIds;
			}
		}

		public static bool IsPinned(int id)
		{
			if (_pinnedIds == null)
			{
				GMBatLocalPrefs.Load();
			}
			return 0 switch
			{
				_ => _pinnedIds.Contains(id), 
			};
		}

		public static void Pin(int id)
		{
			if (_pinnedIds == null)
			{
				GMBatLocalPrefs.Load();
			}
			switch (0)
			{
			}
			_pinnedIds.Remove(id);
			_pinnedIds.Insert(ExprUtility.Multiply((-1691519837), (0)), id);
			GMBatLocalPrefs.Save();
		}

		public static void Unpin(int id)
		{
			if (_pinnedIds == null)
			{
				GMBatLocalPrefs.Load();
			}
			switch (0)
			{
			}
			if (_pinnedIds.Remove(id))
			{
				GMBatLocalPrefs.Save();
			}
		}

		public static void Toggle(int id)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					num = (GMBatLocalPrefs.IsPinned((id)) ? 1 : 2);
					break;
				case 1:
					GMBatLocalPrefs.Unpin((id));
					return;
				case 2:
					GMBatLocalPrefs.Pin((id));
					return;
				}
			}
		}

		private static void Load()
		{
			int num = 1;
			PinnedIdListWrapper pinnedIdListWrapper = default;
			string text = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					pinnedIdListWrapper = JsonUtility.FromJson<GMBatLocalPrefs.PinnedIdListWrapper>((string)(text));
					if (pinnedIdListWrapper != null)
					{
						num = 2;
						continue;
					}
					return;
				case 2:
					if (pinnedIdListWrapper.ids != null)
					{
						num = 3;
						continue;
					}
					return;
				case 3:
					_pinnedIds.AddRange(pinnedIdListWrapper.ids);
					return;
				}
				_pinnedIds = new List<int>();
				text = PlayerPrefs.GetString((string)("GMBat_PinnedIds"), (string)(string.Empty));
				if (string.IsNullOrEmpty(text))
				{
					return;
				}
				num = 0;
			}
		}

		private static void Save()
		{
			int num = 1;
			List<int> ids = default;
			PinnedIdListWrapper pinnedIdListWrapper3 = default;
			PinnedIdListWrapper pinnedIdListWrapper2 = default;
			while (true)
			{
				PinnedIdListWrapper pinnedIdListWrapper5;
				PinnedIdListWrapper pinnedIdListWrapper6;
				List<int> list;
				switch (num)
				{
				default:
					pinnedIdListWrapper5 = new PinnedIdListWrapper();
					pinnedIdListWrapper6 = pinnedIdListWrapper5;
					list = _pinnedIds;
					if (list == null)
					{
						ids = list;
						pinnedIdListWrapper3 = pinnedIdListWrapper6;
						pinnedIdListWrapper2 = pinnedIdListWrapper5;
						num = 2;
						break;
					}
					goto IL_004a;
				case 2:
					pinnedIdListWrapper5 = pinnedIdListWrapper2;
					pinnedIdListWrapper6 = pinnedIdListWrapper3;
					list = new List<int>();
					goto IL_004a;
				case 0:
					{
						PinnedIdListWrapper pinnedIdListWrapper = pinnedIdListWrapper2;
						pinnedIdListWrapper3.ids = ids;
						PinnedIdListWrapper pinnedIdListWrapper4 = pinnedIdListWrapper;
						PlayerPrefs.SetString((string)("GMBat_PinnedIds"), (string)(JsonUtility.ToJson((pinnedIdListWrapper4))));
						PlayerPrefs.Save();
						return;
					}
					IL_004a:
					ids = list;
					pinnedIdListWrapper3 = pinnedIdListWrapper6;
					pinnedIdListWrapper2 = pinnedIdListWrapper5;
					num = 0;
					break;
				}
			}
		}
	}
}
