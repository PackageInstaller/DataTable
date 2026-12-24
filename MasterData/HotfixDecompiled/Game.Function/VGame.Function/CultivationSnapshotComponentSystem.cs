namespace VGame.Function
{
	[FriendOf(typeof(CultivationSnapshotComponent))]
	public static class CultivationSnapshotComponentSystem
	{
		internal static void ClearEffectSnapshots(this CultivationSnapshotComponent self)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					self.EffectSnapshots.Clear();
					self.EffectSnapshots = null;
					return;
				}
				if (self.EffectSnapshots != null)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		internal static void RefreshEffectSnapshots(this CultivationSnapshotComponent self, ICultivationEffectInspector inspector)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (self.EffectSnapshots == null)
					{
						return;
					}
					break;
				case 1:
				{
					Dictionary<System.Type, ICultivationEffectSnapshot>.Enumerator enumerator = self.EffectSnapshots.GetEnumerator();
					try
					{
						while (true)
						{
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (enumerator.MoveNext())
									{
										num = 0;
										continue;
									}
									return;
								}
								break;
							}
							var (_, cultivationEffectSnapshot2) = enumerator.Current;
							IEnumerable<CultivationEffectSource> enumerable = ((ICultivationEffectInspector)(inspector)).IsChanged((ECultivationEffectInspectType)((int)((ICultivationEffectSnapshot)(cultivationEffectSnapshot2)).InspectTypes));
							((ICultivationEffectSnapshot)(cultivationEffectSnapshot2)).Refresh((IEnumerable<CultivationEffectSource>)(enumerable));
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
				num = 1;
			}
		}

		private static T GetEffectSnapshot<T>(this CultivationSnapshotComponent self) where T : class, ICultivationEffectSnapshot
		{
			if (self.EffectSnapshots == null)
			{
				self.EffectSnapshots = new Dictionary<System.Type, ICultivationEffectSnapshot>();
			}
			System.Type typeFromHandle = typeof(T);
			if (self.EffectSnapshots.TryGetValue(typeFromHandle, out var value) && value is T result)
			{
				return result;
			}
			if (!(Activator.CreateInstance(typeFromHandle) is T val))
			{
				return null;
			}
			((ICultivationEffectSnapshot)(val)).Owner = (CultivationSnapshotComponent)(self);
			((ICultivationEffectSnapshot)(val)).Init();
			self.EffectSnapshots[typeFromHandle] = val;
			return val;
		}

		public static Dictionary<int, int> GetScheduledRewardBonus(this CultivationSnapshotComponent self, IScheduleDetailData schedule, CultivationCharacterData focusedCharacter = null, Func<CultivationScheduleRewardData, bool> filter = null)
		{
			return ((CultivationScheduleRewardBonusSnapshot)(CultivationSnapshotComponentSystem.GetEffectSnapshot<CultivationScheduleRewardBonusSnapshot>((CultivationSnapshotComponent)(self)))).GetBonusMap((IScheduleDetailData)(schedule), (CultivationCharacterData)(focusedCharacter), (Func<CultivationScheduleRewardData, bool>)(filter));
		}

		public static List<int> GetPreviewRewardBonus(this CultivationSnapshotComponent self, IScheduleDetailData schedule, Func<CultivationScheduleRewardData, bool> filter = null)
		{
			CultivationCharacterData cultivationCharacterData = ((CultivationScriptComponent)(((CultivationSnapshotComponent)(self)).ScriptComp())).GetEditingCharacter();
			return ((CultivationScheduleRewardBonusSnapshot)(CultivationSnapshotComponentSystem.GetEffectSnapshot<CultivationScheduleRewardBonusSnapshot>((CultivationSnapshotComponent)(self)))).GetBonusList((IScheduleDetailData)(schedule), (CultivationCharacterData)(cultivationCharacterData), (Func<CultivationScheduleRewardData, bool>)(filter));
		}

		public static int GetPressureBonus(this CultivationSnapshotComponent self, IScheduleDetailData schedule, CultivationCharacterData focusedCharacter)
		{
			return ((CultivationSchedulePressureBonusSnapshot)(CultivationSnapshotComponentSystem.GetEffectSnapshot<CultivationSchedulePressureBonusSnapshot>((CultivationSnapshotComponent)(self)))).GetBonusValue((IScheduleDetailData)(schedule), (CultivationCharacterData)(focusedCharacter));
		}

		public static (Dictionary<int, int> required, Dictionary<int, int> scheduled, bool isRequired) GetSpecialityBonus(this CultivationSnapshotComponent self, CultivationLiveData schedule, CultivationCharacterData focusedCharacter = null)
		{
			CultivationScheduleComponent cultivationScheduleComponent = ((CultivationSnapshotComponent)(self)).ScheduleComp();
			Dictionary<int, int> dictionary = ((CultivationLiveExtraConditionSnapShot)(CultivationSnapshotComponentSystem.GetEffectSnapshot<CultivationLiveExtraConditionSnapShot>((CultivationSnapshotComponent)(self)))).GetBonusValue((CultivationLiveData)(schedule), (CultivationCharacterData)(focusedCharacter));
			Dictionary<int, int> dictionary2 = ((CultivationScheduleComponent)(cultivationScheduleComponent)).GetScheduledLiveSpecialities();
			bool item = CultivationUtil.IsLiveSpecialitySatisfied((Dictionary<int, int>)(dictionary2), (Dictionary<int, int>)(dictionary));
			return (required: dictionary, scheduled: dictionary2, isRequired: item);
		}

		public static int GetNightEmotionPressureBonus(this CultivationSnapshotComponent self, INightScheduleDetailData schedule, CultivationCharacterData focusedCharacter)
		{
			return ((CultivationNightChatPressureBonusSnapshot)(CultivationSnapshotComponentSystem.GetEffectSnapshot<CultivationNightChatPressureBonusSnapshot>((CultivationSnapshotComponent)(self)))).GetBonusValue((INightScheduleDetailData)(schedule), (CultivationCharacterData)(focusedCharacter));
		}
	}
}
