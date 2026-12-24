namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Serializable]
	public abstract class CustomSetting : ScriptableObject
	{
		public const string PlatformOverridesPropertyName = "_platformOverrides";

		[SerializeField]
		[HideInInspector]
		private List<PlatformFieldOverride> _platformOverrides = new List<PlatformFieldOverride>();

		private PerformanceLevel? _level;

		protected PerformanceLevel _levelBeforeAutoLOD;

		private HashSet<PerformanceLevel> _definedLevels;

		[CompilerGenerated]
		private static Action<CustomSetting> m_OnSettingReapplied;

		public abstract string showName { get; }

		public PerformanceLevel level
		{
			get
			{
				return _level.GetValueOrDefault();
			}
			set
			{
				((CustomSetting)(this)).SetLevel((PerformanceLevel)((int)value));
			}
		}

		public static event Action<CustomSetting> OnSettingReapplied
		{
			[CompilerGenerated]
			add
			{
				Action<CustomSetting> action = CustomSetting.m_OnSettingReapplied;
				while (true)
				{
					switch (0)
					{
					}
					Action<CustomSetting> action2 = action;
					Action<CustomSetting> value2 = (Action<CustomSetting>)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange(ref CustomSetting.m_OnSettingReapplied, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
			[CompilerGenerated]
			remove
			{
				Action<CustomSetting> action = CustomSetting.m_OnSettingReapplied;
				while (true)
				{
					switch (0)
					{
					}
					Action<CustomSetting> action2 = action;
					Action<CustomSetting> value2 = (Action<CustomSetting>)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange(ref CustomSetting.m_OnSettingReapplied, value2, action2);
					if ((object)action == action2)
					{
						return;
					}
				}
			}
		}

		public bool HasPlatformOverride(PerformanceLevel lv, PlatformKind platform)
		{
			return PlatformOverrideResolver.HasActive((List<PlatformFieldOverride>)(_platformOverrides), (PerformanceLevel)((int)lv), (PlatformKind)((int)platform));
		}

		protected T ResolvePlatformData<T>(PerformanceLevel lv, T source) where T : class
		{
			return PlatformOverrideResolver.Resolve(_platformOverrides, lv, PlatformKindUtil.Current, source, ((UnityEngine.Object)(this)).name);
		}

		public bool SetLevel(PerformanceLevel value)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				default:
					if (_level.HasValue)
					{
						num = 6;
						break;
					}
					goto IL_0114;
				case 5:
					Log.LogError((string)("画质:{0} 设置等级：{1}  失败！"), (string)(((CustomSetting)(this)).showName), (PerformanceLevel)((int)value));
					return (byte)(0) != 0;
				case 2:
					return (byte)(0) != 0;
				case 6:
					if (_level.Value == value)
					{
						num = 2;
						break;
					}
					goto IL_0114;
				case 0:
					num = ((!((CustomSetting)(this)).HasLevelData((PerformanceLevel)((int)value))) ? 4 : 7);
					break;
				case 4:
					Log.LogWarning((string)("画质:{0} 未配置等级：{1}，忽略设置"), (string)(((CustomSetting)(this)).showName), (PerformanceLevel)((int)value));
					return (byte)(0) != 0;
				case 7:
					num = (((CustomSetting)(this)).ApplyCustomSettingLevel((PerformanceLevel)((int)value)) ? 1 : 5);
					break;
				case 1:
					{
						_level = value;
						Log.LogInfo((string)("画质:<Color=red>{0}</Color> 设置等级：<Color=red>{1}</Color>  成功！"), (string)(((CustomSetting)(this)).showName), (PerformanceLevel)((int)value));
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_0114:
					num = 0;
					break;
				}
			}
		}

		public virtual void ClearDetailCache()
		{
			_definedLevels = null;
		}

		public abstract bool ApplyCustomSettingLevel(PerformanceLevel lv);

		public virtual bool ApplyAdaptiveDownLevel(PerformanceLevel baseLevel, PerformanceLevel targetLevel)
		{
			return ((CustomSetting)(this)).ApplyCustomSettingLevel((PerformanceLevel)((int)targetLevel));
		}

		public bool HasLevelData(PerformanceLevel lv)
		{
			int num = 4;
			Array array = default;
			object obj3 = default;
			FieldInfo fieldInfo2 = default;
			object current = default;
			FieldInfo fieldInfo = default;
			object obj2 = default;
			while (true)
			{
				object obj4;
				switch (num)
				{
				default:
					if (_definedLevels == null)
					{
						num = 5;
						continue;
					}
					break;
				case 1:
					array = obj3 as Array;
					if (array != null)
					{
						num = 3;
						continue;
					}
					break;
				case 2:
					obj4 = fieldInfo2.GetValue(this);
					goto IL_00c3;
				case 0:
					obj4 = null;
					goto IL_00c3;
				case 5:
				{
					_definedLevels = new HashSet<PerformanceLevel>();
					FieldInfo field = GetType().GetField("_settingPairs", (BindingFlags)ExprUtility.Add((582985239), (-582985187)));
					if ((object)field == null)
					{
						fieldInfo2 = field;
						num = 0;
					}
					else
					{
						fieldInfo2 = field;
						num = 2;
					}
					continue;
				}
				case 3:
					{
						IEnumerator enumerator = array.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0152:
								num = 0;
								while (true)
								{
									object obj;
									switch (num)
									{
									case 2:
										obj = current.GetType().GetField("level");
										goto IL_017f;
									default:
										current = enumerator.Current;
										if (current == null)
										{
											obj = null;
											goto IL_017f;
										}
										num = 2;
										continue;
									case 1:
										((HashSet<PerformanceLevel>)(_definedLevels)).Add((PerformanceLevel)((int)(PerformanceLevel)fieldInfo.GetValue(current)));
										break;
									case 4:
										fieldInfo = (FieldInfo)obj2;
										if (fieldInfo != null)
										{
											num = 1;
											continue;
										}
										break;
									case 0:
										{
											if (!enumerator.MoveNext())
											{
												goto end_IL_00e1;
											}
											num = 3;
											continue;
										}
										IL_017f:
										obj2 = obj;
										num = 4;
										continue;
									}
									goto IL_0152;
									continue;
									end_IL_00e1:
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
								if (enumerator is IDisposable disposable)
								{
									disposable.Dispose();
								}
								break;
							}
						}
						break;
					}
					IL_00c3:
					obj3 = obj4;
					num = 1;
					continue;
				}
				break;
			}
			num = 0;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((HashSet<PerformanceLevel>)(_definedLevels)).Contains((PerformanceLevel)((int)lv));
				case 1:
					return (byte)(1) != 0;
				}
				num = ((((HashSet<PerformanceLevel>)(_definedLevels)).Count != 0) ? 2 : 1);
			}
		}

		public virtual string GetPerformanceShowTips(PerformanceLevel lv)
		{
			return lv.ToString();
		}

		public virtual void RefreshSetting(bool b)
		{
		}

		public virtual void ReApplySetting()
		{
			int num = 2;
			Action<CustomSetting> action = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					action(this);
					return;
				}
				((CustomSetting)(this)).ApplyCustomSettingLevel((PerformanceLevel)((int)((CustomSetting)(this)).level));
				Action<CustomSetting> onSettingReapplied = CustomSetting.m_OnSettingReapplied;
				if (onSettingReapplied == null)
				{
					action = onSettingReapplied;
					num = 0;
				}
				else
				{
					action = onSettingReapplied;
					num = 1;
				}
			}
		}

		public virtual void Update()
		{
		}

		public void ForceRefreshSetting()
		{
			int num = 0;
			Action<CustomSetting> action = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return;
				case 1:
					action(this);
					return;
				}
				((CustomSetting)(this)).ApplyCustomSettingLevel((PerformanceLevel)((int)((CustomSetting)(this)).level));
				Action<CustomSetting> onSettingReapplied = CustomSetting.m_OnSettingReapplied;
				if (onSettingReapplied == null)
				{
					action = onSettingReapplied;
					num = 2;
				}
				else
				{
					action = onSettingReapplied;
					num = 1;
				}
			}
		}
	}
}
