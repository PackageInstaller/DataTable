namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public abstract class CustomSetting<TPair, TData> : CustomSetting where TPair : struct, ISettingPair<TData>
	{
		[SerializeField]
		protected TPair[] _settingPairs = Array.Empty<TPair>();

		private Dictionary<PerformanceLevel, TData> _customSettingData;

		public Dictionary<PerformanceLevel, TData> customSettingData
		{
			get
			{
				if (_customSettingData == null)
				{
					_customSettingData = new Dictionary<PerformanceLevel, TData>(_settingPairs?.Length ?? (0));
					if (_settingPairs != null)
					{
						TPair[] settingPairs = _settingPairs;
						for (int num = 0; num < settingPairs.Length; num = ExprUtility.Add((num), (1)))
						{
							TPair val = settingPairs[num];
							_customSettingData[val.Level] = val.Data;
						}
					}
				}
				return _customSettingData;
			}
		}

		protected virtual bool FallbackToLowerLevel => (byte)(0) != 0;

		public override void ClearDetailCache()
		{
			((CustomSetting)(this)).ClearDetailCache();
			_customSettingData = null;
		}

		public virtual bool TryGetData(PerformanceLevel level, out TData data)
		{
			return TryGetOutOfBattleData(level, out data);
		}

		public bool TryGetOutOfBattleData(PerformanceLevel level, out TData data)
		{
			if (customSettingData.TryGetValue(level, out data))
			{
				return (byte)(1) != 0;
			}
			if (FallbackToLowerLevel)
			{
				for (int num = ExprUtility.Subtract(((int)level), (1)); num >= 0; num -= 1)
				{
					if (customSettingData.TryGetValue((PerformanceLevel)num, out data))
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
				}
			}
			data = default;
			return (byte)(0) != 0;
		}

		protected bool TryFindInPairs(TPair[] pairs, PerformanceLevel level, out TData data)
		{
			if (pairs != null)
			{
				int num = (FallbackToLowerLevel ? (0) : ((int)level));
				for (int num2 = (int)level; num2 >= num; num2 = ExprUtility.Subtract((num2), (1)))
				{
					int num3 = IndexOfLevel(pairs, (PerformanceLevel)num2);
					if (num3 >= ExprUtility.Multiply((-1691519837), (0)))
					{
						data = pairs[num3].Data;
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
				}
			}
			data = default;
			return (byte)(0) != 0;
		}

		protected static int IndexOfLevel(TPair[] pairs, PerformanceLevel level)
		{
			if (pairs == null)
			{
				return -1;
			}
			for (int i = ExprUtility.Multiply((-1691519837), (0)); i < pairs.Length; i += 1)
			{
				if (pairs[i].Level == level)
				{
					return i;
				}
			}
			return -1;
		}
	}
}
