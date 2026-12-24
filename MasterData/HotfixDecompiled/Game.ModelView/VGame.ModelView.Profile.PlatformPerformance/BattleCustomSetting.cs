namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public abstract class BattleCustomSetting<TPair, TData> : CustomSetting<TPair, TData>, IBattleProfileSetting, ITabletProfileSetting where TPair : struct, ISettingPair<TData>
	{
		[SerializeField]
		protected BattleProfile<TPair> _battlePC = new BattleProfile<TPair>();

		[SerializeField]
		protected BattleProfile<TPair> _battleAndroid = new BattleProfile<TPair>();

		[SerializeField]
		protected BattleProfile<TPair> _battleIOS = new BattleProfile<TPair>();

		[SerializeField]
		protected BattleProfile<TPair> _tabletAndroid = new BattleProfile<TPair>();

		[SerializeField]
		protected BattleProfile<TPair> _tabletIOS = new BattleProfile<TPair>();

		[SerializeField]
		protected BattleProfile<TPair> _tabletBattleAndroid = new BattleProfile<TPair>();

		[SerializeField]
		protected BattleProfile<TPair> _tabletBattleIOS = new BattleProfile<TPair>();

		public bool UsesBattleProfile
		{
			get
			{
				PlatformKind platform = PlatformKindUtil.Current;
				if (IsIndependent(GetBattleProfile(platform)))
				{
					return (byte)(1) != 0;
				}
				if (BattleProfileUtil.IsTablet)
				{
					return IsIndependent(GetTabletProfile(platform, (byte)(1) != 0));
				}
				return (byte)(0) != 0;
			}
		}

		public BattleProfile<TPair> GetBattleProfile(PlatformKind platform)
		{
			return BattleProfileUtil.Get(platform, _battlePC, _battleAndroid, _battleIOS);
		}

		public BattleProfile<TPair> GetTabletProfile(PlatformKind platform, bool battle)
		{
			if (!battle)
			{
				return BattleProfileUtil.GetTablet(platform, _tabletAndroid, _tabletIOS);
			}
			return BattleProfileUtil.GetTablet(platform, _tabletBattleAndroid, _tabletBattleIOS);
		}

		private static bool IsIndependent(BattleProfile<TPair> profile)
		{
			if (profile != null)
			{
				return (profile.followOutOfBattle ? 1 : 0) == 0;
			}
			return (byte)(0) != 0;
		}

		private BattleProfile<TPair> GetActiveBattleProfile()
		{
			if (!BattleProfileUtil.UseBattleData)
			{
				return null;
			}
			PlatformKind platform = PlatformKindUtil.Current;
			if (BattleProfileUtil.IsTablet)
			{
				BattleProfile<TPair> tabletProfile = GetTabletProfile(platform, (byte)(1) != 0);
				if (IsIndependent(tabletProfile))
				{
					return tabletProfile;
				}
			}
			BattleProfile<TPair> battleProfile = GetBattleProfile(platform);
			if (!IsIndependent(battleProfile))
			{
				return null;
			}
			return battleProfile;
		}

		private TPair[] GetDeviceOutOfBattlePairs()
		{
			if (BattleProfileUtil.IsTablet)
			{
				BattleProfile<TPair> tabletProfile = GetTabletProfile(PlatformKindUtil.Current, (byte)(0) != 0);
				if (IsIndependent(tabletProfile))
				{
					return tabletProfile.settingPairs;
				}
			}
			return _settingPairs;
		}

		protected TPair[] GetActivePairs()
		{
			return GetActiveBattleProfile()?.settingPairs ?? GetDeviceOutOfBattlePairs();
		}

		public override bool TryGetData(PerformanceLevel level, out TData data)
		{
			return TryGetDataFor(PlatformKindUtil.Current, BattleProfileUtil.IsTablet, BattleProfileUtil.UseBattleData, level, out data);
		}

		public bool TryGetOutOfBattleDataForDevice(PerformanceLevel level, out TData data)
		{
			return TryGetDataFor(PlatformKindUtil.Current, BattleProfileUtil.IsTablet, (byte)(0) != 0, level, out data);
		}

		public bool TryGetDataFor(PlatformKind platform, bool tablet, bool battle, PerformanceLevel level, out TData data)
		{
			if (battle)
			{
				if (tablet && TryFindInIndependent(GetTabletProfile(platform, (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0), "平板战斗", level, out data))
				{
					return (byte)(1) != 0;
				}
				if (TryFindInIndependent(GetBattleProfile(platform), "战斗", level, out data))
				{
					return (byte)(1) != 0;
				}
			}
			if (tablet && TryFindInIndependent(GetTabletProfile(platform, (byte)(0) != 0), "平板非战斗", level, out data))
			{
				return (byte)(1) != 0;
			}
			return TryGetOutOfBattleData(level, out data);
		}

		private bool TryFindInIndependent(BattleProfile<TPair> profile, string profileName, PerformanceLevel level, out TData data)
		{
			data = default;
			if (!IsIndependent(profile))
			{
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}
			if (TryFindInPairs(profile.settingPairs, level, out data))
			{
				return (byte)(1) != 0;
			}
			Log.LogWarning((string)("[{0}] {1}配置缺少 level={2} 的数据，回退下一级配置"), (string)(((CustomSetting)(this)).showName), (string)(profileName), (PerformanceLevel)((int)level));
			return (byte)(0) != 0;
		}

		public void CopyOutOfBattleToBattle(PlatformKind platform)
		{
			BattleProfile<TPair> battleProfile = GetBattleProfile(platform);
			if (battleProfile != null)
			{
				battleProfile.settingPairs = (TPair[])(_settingPairs ?? Array.Empty<TPair>()).Clone();
			}
		}

		public void FillMissingBattleLevels(PlatformKind platform)
		{
			BattleProfile<TPair> battleProfile = GetBattleProfile(platform);
			if (battleProfile == null || _settingPairs == null)
			{
				return;
			}
			TPair[] array = battleProfile.settingPairs ?? Array.Empty<TPair>();
			List<TPair> list = new List<TPair>(Math.Max(array.Length, _settingPairs.Length));
			TPair[] settingPairs = _settingPairs;
			for (int i = 0; i < settingPairs.Length; i += 1)
			{
				TPair val = settingPairs[i];
				int num = CustomSetting<TPair, TData>.IndexOfLevel(array, val.Level);
				list.Add((num >= ExprUtility.Multiply((-1691519837), (0))) ? array[num] : val);
			}
			settingPairs = array;
			for (int i = 0; i < settingPairs.Length; i += ExprUtility.Xor((-2097817526), (-2097817525)))
			{
				TPair item = settingPairs[i];
				if (CustomSetting<TPair, TData>.IndexOfLevel(_settingPairs, item.Level) < 0)
				{
					list.Add(item);
				}
			}
			battleProfile.settingPairs = list.ToArray();
		}

		public TPair[] GetTabletInheritedPairs(PlatformKind platform, bool battle)
		{
			if (battle)
			{
				BattleProfile<TPair> battleProfile = GetBattleProfile(platform);
				if (IsIndependent(battleProfile))
				{
					return battleProfile.settingPairs;
				}
				BattleProfile<TPair> tabletProfile = GetTabletProfile(platform, (byte)ExprUtility.Multiply((-1691519837), (0)) != 0);
				if (IsIndependent(tabletProfile))
				{
					return tabletProfile.settingPairs;
				}
			}
			return _settingPairs;
		}

		public void CopyInheritedToTablet(PlatformKind platform, bool battle)
		{
			BattleProfile<TPair> tabletProfile = GetTabletProfile(platform, battle);
			if (tabletProfile != null)
			{
				tabletProfile.settingPairs = (TPair[])(GetTabletInheritedPairs(platform, battle) ?? Array.Empty<TPair>()).Clone();
			}
		}

		public void FillMissingTabletLevels(PlatformKind platform, bool battle)
		{
			BattleProfile<TPair> tabletProfile = GetTabletProfile(platform, battle);
			TPair[] tabletInheritedPairs = GetTabletInheritedPairs(platform, battle);
			if (tabletProfile == null || tabletInheritedPairs == null)
			{
				return;
			}
			TPair[] array = tabletProfile.settingPairs ?? Array.Empty<TPair>();
			List<TPair> list = new List<TPair>(Math.Max(array.Length, tabletInheritedPairs.Length));
			TPair[] array2 = tabletInheritedPairs;
			for (int i = 0; i < array2.Length; i += 1)
			{
				TPair val = array2[i];
				int num = CustomSetting<TPair, TData>.IndexOfLevel(array, val.Level);
				list.Add((num >= 0) ? array[num] : val);
			}
			array2 = array;
			for (int i = 0; i < array2.Length; i = ExprUtility.Add((i), (1)))
			{
				TPair item = array2[i];
				if (CustomSetting<TPair, TData>.IndexOfLevel(tabletInheritedPairs, item.Level) < 0)
				{
					list.Add(item);
				}
			}
			tabletProfile.settingPairs = list.ToArray();
		}
	}
}
