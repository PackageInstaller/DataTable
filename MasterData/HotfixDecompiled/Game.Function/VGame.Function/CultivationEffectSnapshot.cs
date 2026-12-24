namespace VGame.Function
{
	public abstract class CultivationEffectSnapshot<T> : ICultivationEffectSnapshot, IDisposable where T : ICultivationEffectSnapshotDataSource
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct <>c__DisplayClass21_0
		{
			public Func<CultivationCharacterData, bool> predicate;
		}

		[CompilerGenerated]
		private sealed class <GetTargetCharacters>d__21 : IEnumerable<CultivationCharacterData>, IEnumerable, IEnumerator<CultivationCharacterData>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private CultivationCharacterData <>2__current;

			private int <>l__initialThreadId;

			private Func<CultivationCharacterData, bool> predicate;

			public Func<CultivationCharacterData, bool> <>3__predicate;

			public CultivationEffectSnapshot<T> <>4__this;

			private T dataSource;

			public T <>3__dataSource;

			private <>c__DisplayClass21_0 <>8__1;

			private bool <focusedFound>5__2;

			private IEnumerator<CultivationCharacterData> <>7__wrap2;

			CultivationCharacterData IEnumerator<CultivationCharacterData>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <GetTargetCharacters>d__21(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = <>1__state;
				if (num == -3 || num == ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					try
					{
					}
					finally
					{
						<>m__Finally1();
					}
				}
			}

			private bool MoveNext()
			{
				try
				{
					int num = <>1__state;
					CultivationEffectSnapshot<T> cultivationEffectSnapshot = <>4__this;
					switch (num)
					{
					default:
						return (byte)(0) != 0;
					case 0:
						<>1__state = -1;
						<>8__1.predicate = predicate;
						<focusedFound>5__2 = (byte)(0) != 0;
						<>7__wrap2 = cultivationEffectSnapshot.GetScheduledCharacters(dataSource).GetEnumerator();
						<>1__state = -3;
						goto IL_0126;
					case 1:
						<>1__state = -3;
						goto IL_0126;
					case 2:
						{
							<>1__state = -1;
							break;
						}
						IL_0126:
						while (<>7__wrap2.MoveNext())
						{
							CultivationCharacterData current = <>7__wrap2.Current;
							if (!<focusedFound>5__2 && dataSource.FocusedCharacter != null && dataSource.FocusedCharacter.IP == current.IP)
							{
								<focusedFound>5__2 = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
							}
							if (CultivationEffectSnapshot<T>.<GetTargetCharacters>g__IsCharacterMatch|21_0(current, ref <>8__1))
							{
								<>2__current = current;
								<>1__state = 1;
								return (byte)(1) != 0;
							}
						}
						<>m__Finally1();
						<>7__wrap2 = null;
						if (!<focusedFound>5__2 && dataSource.FocusedCharacter != null && CultivationEffectSnapshot<T>.<GetTargetCharacters>g__IsCharacterMatch|21_0(dataSource.FocusedCharacter, ref <>8__1))
						{
							<>2__current = dataSource.FocusedCharacter;
							<>1__state = 2;
							return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						}
						break;
					}
					return (byte)(0) != 0;
				}
				catch
				{
					//try-fault
					((IDisposable)this).Dispose();
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				<>1__state = -1;
				if (<>7__wrap2 != null)
				{
					<>7__wrap2.Dispose();
				}
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<CultivationCharacterData> IEnumerable<CultivationCharacterData>.GetEnumerator()
			{
				<GetTargetCharacters>d__21 obj;
				if (<>1__state == -2 && <>l__initialThreadId == Environment.CurrentManagedThreadId)
				{
					<>1__state = ExprUtility.Multiply((-1691519837), (0));
					obj = this;
				}
				else
				{
					obj = new <GetTargetCharacters>d__21(ExprUtility.Multiply((-1691519837), (0)))
					{
						<>4__this = <>4__this
					};
				}
				obj.dataSource = <>3__dataSource;
				obj.predicate = <>3__predicate;
				return obj;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<CultivationCharacterData>)this).GetEnumerator();
			}
		}

		protected readonly Dictionary<CultivationEffectSource, List<CultivationEffectIdentifier>> Identifiers = new Dictionary<CultivationEffectSource, List<CultivationEffectIdentifier>>();

		private const int MultiPersonRequireJoin = 2;

		private const int RelationTogetherExclusiveStrict = 1;

		public ECultivationEffectInspectType InspectTypes { get; set; }

		public CultivationSnapshotComponent Owner { get; set; }

		protected CultivationEffectSnapshot()
		{
			CultivationEffectInspectAttribute cultivationEffectInspectAttribute = ((ICustomAttributeProvider)(GetType())).GetAttribute<CultivationEffectInspectAttribute>();
			if (cultivationEffectInspectAttribute != null)
			{
				InspectTypes = ((CultivationEffectInspectAttribute)(cultivationEffectInspectAttribute)).InspectTypes;
			}
		}

		public void Init()
		{
			UpdateTeamAssistCards(new CultivationEffectSource((CultivationEffectSourceType)(0), (cfg.ip_character.IPCharacterEnum)(0)));
			foreach (CultivationCharacterData item in ((CultivationScriptComponent)(((CultivationSnapshotComponent)(Owner)).ScriptComp())).GetCharacters((Func<CultivationCharacterData, bool>)(null)))
			{
				UpdateCharacterStatuses(new CultivationEffectSource((CultivationEffectSourceType)(1), item.IP));
			}
		}

		public void Refresh(IEnumerable<CultivationEffectSource> sources)
		{
			if (sources == null)
			{
				return;
			}
			foreach (CultivationEffectSource source in sources)
			{
				Identifiers.Remove(source);
				CultivationEffectSourceType cultivationEffectSourceType = source.Type;
				if (cultivationEffectSourceType != CultivationEffectSourceType.TeamActiveAssistCard)
				{
					if (cultivationEffectSourceType == (CultivationEffectSourceType)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						UpdateCharacterStatuses(source);
					}
				}
				else
				{
					UpdateTeamAssistCards(source);
				}
			}
			Notify();
		}

		private void UpdateTeamAssistCards(CultivationEffectSource source)
		{
			foreach (CultivationEffectData item2 in ((CultivationScriptComponent)(((CultivationSnapshotComponent)(Owner)).ScriptComp())).GetActiveAssistCardEffects((((byte)(1))) != 0, (Func<CultivationEffectData, bool>)((Func<CultivationEffectData, bool>)((CultivationEffectData x) => CultivationEffectSnapshotUtil.ShouldInspectEffect((ECultivationEffectInspectType)((int)InspectTypes), (CultivationEffectBase)(x.Effect)))), (Func<Item_AssistCardData, bool>)(null)))
			{
				CultivationEffectIdentifier item = new CultivationEffectIdentifier(source, item2.ID, item2);
				Identifiers.TryAdd(source, new List<CultivationEffectIdentifier>());
				Identifiers[source].Add(item);
			}
		}

		private void UpdateCharacterStatuses(CultivationEffectSource source)
		{
			CultivationCharacterData cultivationCharacterData = ((CultivationScriptComponent)(((CultivationSnapshotComponent)(Owner)).ScriptComp())).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)source.Owner));
			if (cultivationCharacterData == null || !((CultivationCharacterData)(cultivationCharacterData)).IsStatusBonusAvailable())
			{
				return;
			}
			foreach (CultivationCharacterStatusData item2 in ((CultivationCharacterData)(cultivationCharacterData)).GetStatusList((Func<CultivationCharacterStatusData, bool>)(null)))
			{
				foreach (CultivationEffectData effect in item2.EffectList)
				{
					if (CultivationEffectSnapshotUtil.ShouldInspectEffect((ECultivationEffectInspectType)((int)InspectTypes), (CultivationEffectBase)(effect.Effect)))
					{
						CultivationEffectIdentifier item = new CultivationEffectIdentifier(source, item2.ID, effect);
						Identifiers.TryAdd(source, new List<CultivationEffectIdentifier>());
						Identifiers[source].Add(item);
					}
				}
			}
		}

		protected virtual void Notify()
		{
		}

		public void Dispose()
		{
			Identifiers?.Clear();
		}

		protected unsafe void Evaluate(T dataSource)
		{
			if (!dataSource.IsValid())
			{
				return;
			}
			List<CultivationEffectIdentifier> list = default;
			using (ListPool<CultivationEffectIdentifier>.Get(out *(List<CultivationEffectIdentifier>*)((UIntPtr)(&list))))
			{
				foreach (var (source, list3) in Identifiers)
				{
					if (!IsSourceMatch(dataSource, source))
					{
						continue;
					}
					foreach (CultivationEffectIdentifier item in list3)
					{
						CultivationEffectIdentifier current = item;
						if (((CultivationEffectIdentifier*)((nint)(&current)))->Data.Probability == 10000 && IsEffectMatch(dataSource, current))
						{
							list.Add(current);
						}
					}
				}
				list.Sort();
				foreach (CultivationEffectIdentifier item2 in list)
				{
					EvaluateTarget(dataSource, item2);
				}
			}
		}

		protected virtual bool IsSourceMatch(T dataSource, CultivationEffectSource source)
		{
			return (byte)(1) != 0;
		}

		protected abstract bool IsEffectMatch(T dataSource, CultivationEffectIdentifier identifier);

		protected abstract void EvaluateTarget(T dataSource, CultivationEffectIdentifier identifier);

		protected IEnumerable<CultivationCharacterData> GetScheduledCharacters(T dataSource)
		{
			return ((CultivationScriptComponent)(((CultivationSnapshotComponent)(Owner)).ScriptComp())).GetCharacters((Func<CultivationCharacterData, bool>)((Func<CultivationCharacterData, bool>)((CultivationCharacterData x) => ((CultivationCharacterData)(x)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)((int)((IScheduleDetailData)(dataSource.TargetSchedule)).ScheduleType), (((IScheduleDetailData)(dataSource.TargetSchedule)).ScheduleID)))));
		}

		[IteratorStateMachine(typeof(CultivationEffectSnapshot<>.<GetTargetCharacters>d__21))]
		protected virtual IEnumerable<CultivationCharacterData> GetTargetCharacters(T dataSource, Func<CultivationCharacterData, bool> predicate = null)
		{
			return new <GetTargetCharacters>d__21(-2)
			{
				<>4__this = this,
				<>3__dataSource = dataSource,
				<>3__predicate = predicate
			};
		}

		protected int GetEffectCharacterMatchCount(T dataSource, CultivationCharacterData effectOwner, int effectScope, int effectIP, Func<CultivationCharacterData, bool> predicate = null)
		{
			int num = 0;
			foreach (CultivationCharacterData targetCharacter in GetTargetCharacters(dataSource, predicate))
			{
				if (IsEffectCharacterMatch(dataSource, effectOwner, effectScope, effectIP, targetCharacter))
				{
					num += ExprUtility.Xor((-2097817526), (-2097817525));
				}
			}
			return num;
		}

		protected bool IsEffectAnyCharacterMatch(T dataSource, CultivationCharacterData effectOwner, int effectScope, int effectIP, Func<CultivationCharacterData, bool> predicate = null)
		{
			foreach (CultivationCharacterData targetCharacter in GetTargetCharacters(dataSource, predicate))
			{
				if (IsEffectCharacterMatch(dataSource, effectOwner, effectScope, effectIP, targetCharacter))
				{
					return (byte)(1) != 0;
				}
			}
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		protected bool IsEffectAnyCharacterMatchWithCondition(T dataSource, CultivationEffectIdentifier identifier, CultivationCharacterData effectOwner, int effectScope, int effectIP)
		{
			foreach (CultivationCharacterData targetCharacter in GetTargetCharacters(dataSource))
			{
				if (IsEffectCharacterMatch(dataSource, effectOwner, effectScope, effectIP, targetCharacter) && EvaluateConditionListSelf(dataSource, identifier, targetCharacter))
				{
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
			return (byte)(0) != 0;
		}

		protected bool IsEffectCharacterMatch(T dataSource, CultivationCharacterData effectOwner, int effectScope, int effectIP, CultivationCharacterData targetCharacter)
		{
			switch (ExprUtility.Subtract((effectScope), (ExprUtility.Xor((-2097817526), (-2097817525)))))
			{
			case 0:
				if (effectOwner == null || targetCharacter == null)
				{
					return (byte)(0) != 0;
				}
				return effectOwner.IP == targetCharacter.IP;
			case 1:
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			case 2:
				if (targetCharacter == null)
				{
					return (byte)(0) != 0;
				}
				return effectIP == (int)targetCharacter.IP;
			case 3:
				if (effectOwner == null || targetCharacter == null || effectOwner.IP == targetCharacter.IP)
				{
					return (byte)(0) != 0;
				}
				return GetRelationValue(effectOwner, targetCharacter) < 0;
			case 4:
				if (effectOwner == null || targetCharacter == null || effectOwner.IP == targetCharacter.IP)
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				return ((GetRelationValue(effectOwner, targetCharacter) < 0) ? 1 : 0) == 0;
			case 5:
				if (effectOwner == null || targetCharacter == null || effectOwner.IP == targetCharacter.IP)
				{
					return (byte)(0) != 0;
				}
				if (dataSource.FocusedCharacter != null)
				{
					if (dataSource.FocusedCharacter.IP == effectOwner.IP)
					{
						foreach (CultivationCharacterData scheduledCharacter in GetScheduledCharacters(dataSource))
						{
							if (scheduledCharacter.IP != effectOwner.IP)
							{
								return (byte)(1) != 0;
							}
						}
					}
					if (dataSource.FocusedCharacter.IP == targetCharacter.IP && IsScheduled(effectOwner))
					{
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
				}
				if (IsScheduled(effectOwner))
				{
					return IsScheduled(targetCharacter);
				}
				return (byte)(0) != 0;
			case 6:
				if (targetCharacter == null)
				{
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				}
				return effectIP == (int)targetCharacter.IP;
			case 7:
				if (effectOwner == null || targetCharacter == null)
				{
					return (byte)(0) != 0;
				}
				return ((effectOwner.IP == targetCharacter.IP) ? 1 : 0) == 0;
			default:
				return (byte)(0) != 0;
			}
			bool IsScheduled(CultivationCharacterData character)
			{
				return ((CultivationCharacterData)(character)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)((int)((IScheduleDetailData)(dataSource.TargetSchedule)).ScheduleType), (((IScheduleDetailData)(dataSource.TargetSchedule)).ScheduleID));
			}
		}

		protected unsafe bool EvaluateConditionListSelf(T dataSource, CultivationEffectIdentifier identifier, CultivationCharacterData receiver)
		{
			List<CultivationStatusConditionBase> conditionListSelf = ((CultivationEffectIdentifier*)((nint)(&identifier)))->Data.ConditionListSelf;
			if (conditionListSelf == null || conditionListSelf.Count == 0)
			{
				return (byte)(1) != 0;
			}
			CultivationCharacterData caster = ((CultivationScriptComponent)(((CultivationSnapshotComponent)(Owner)).ScriptComp())).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)((CultivationEffectIdentifier*)((nint)(&identifier)))->Owner));
			foreach (CultivationStatusConditionBase item in conditionListSelf)
			{
				if (!EvaluateConditionSelf(dataSource, item, caster, receiver))
				{
					return (byte)(0) != 0;
				}
			}
			return (byte)(1) != 0;
		}

		private bool EvaluateConditionSelf(T dataSource, CultivationStatusConditionBase condition, CultivationCharacterData caster, CultivationCharacterData receiver)
		{
			CultivationStatusConditionBase.ValueOneofCase valueOneofCase = ((CultivationStatusConditionBase)(condition)).ValueCase;
			if ((int)valueOneofCase <= 9)
			{
				if (valueOneofCase != (CultivationStatusConditionBase.ValueOneofCase)2)
				{
					if (valueOneofCase != (CultivationStatusConditionBase.ValueOneofCase)ExprUtility.Add((2018297415), (-2018297411)))
					{
						if (valueOneofCase != (CultivationStatusConditionBase.ValueOneofCase)9)
						{
							goto IL_0121;
						}
						return IsRelationTogetherMatch(dataSource, ((CultivationStatusConditionBase)(condition)).RelationTogether, receiver);
					}
					if (!CultivationEffectSnapshotUtil.IsEffectScheduleTypeMatch(((int)((SameScheduleAsSrc)(((CultivationStatusConditionBase)(condition)).SameScheduleAsSrc)).ScheduleType), (-1), (IScheduleDetailData)(dataSource.TargetSchedule)))
					{
						return (byte)(0) != 0;
					}
					return IsEffectCharacterMatch(dataSource, caster, 6, 0, receiver);
				}
				return IsScheduleParticipationMatch(dataSource, ((CultivationStatusConditionBase)(condition)).ScheduleParticipation, receiver);
			}
			if (valueOneofCase != (CultivationStatusConditionBase.ValueOneofCase)(24))
			{
				if (valueOneofCase == (CultivationStatusConditionBase.ValueOneofCase)ExprUtility.Xor((1470916642), (1470916667)))
				{
					return IsReceiverSameWithFree(dataSource, receiver);
				}
				if (valueOneofCase != (CultivationStatusConditionBase.ValueOneofCase)(39))
				{
					goto IL_0121;
				}
			}
			return (byte)(0) != 0;
			IL_0121:
			Log.LogWarning((string)("[CultivationPreview] 暂不支持的预览受术者条件 {0}，已按不满足处理。施术者={1}"), (CultivationStatusConditionBase.ValueOneofCase)((int)((CultivationStatusConditionBase)(condition)).ValueCase), (cfg.ip_character.IPCharacterEnum)(((int?)caster?.IP) ?? (0)));
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		private bool IsRelationTogetherMatch(T dataSource, RelationTogether condition, CultivationCharacterData receiver)
		{
			if (condition == null || receiver == null)
			{
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}
			if (!CultivationEffectSnapshotUtil.IsEffectScheduleTypeMatch(((int)((RelationTogether)(condition)).ScheduleType), (-1), (IScheduleDetailData)(dataSource.TargetSchedule)))
			{
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}
			cfg.ip_character.IPCharacterEnum iPCharacterEnum = (cfg.ip_character.IPCharacterEnum)((RelationTogether)(condition)).CharacterId1;
			cfg.ip_character.IPCharacterEnum iPCharacterEnum2 = (cfg.ip_character.IPCharacterEnum)((RelationTogether)(condition)).CharacterId2;
			if (receiver.IP != iPCharacterEnum && receiver.IP != iPCharacterEnum2)
			{
				return (byte)(0) != 0;
			}
			CultivationScriptComponent cultivationScriptComponent = ((CultivationSnapshotComponent)(Owner)).ScriptComp();
			CultivationCharacterData cultivationCharacterData = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum));
			CultivationCharacterData cultivationCharacterData2 = ((CultivationScriptComponent)(cultivationScriptComponent)).GetCharacterByIP((cfg.ip_character.IPCharacterEnum)((int)iPCharacterEnum2));
			if (cultivationCharacterData == null || cultivationCharacterData2 == null || cultivationCharacterData.IP == cultivationCharacterData2.IP)
			{
				return (byte)(0) != 0;
			}
			if (!IsCharacterScheduledOrFocused(dataSource, cultivationCharacterData) || !IsCharacterScheduledOrFocused(dataSource, cultivationCharacterData2))
			{
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}
			if (((RelationTogether)(condition)).ExclusiveMode == (1) && HasOtherScheduledCharacter(dataSource, cultivationCharacterData, cultivationCharacterData2))
			{
				return (byte)(0) != 0;
			}
			return IsRelationInRange(cultivationCharacterData, cultivationCharacterData2, ((RelationTogether)(condition)).RelationMin, ((RelationTogether)(condition)).RelationMax);
		}

		private bool HasOtherScheduledCharacter(T dataSource, CultivationCharacterData character1, CultivationCharacterData character2)
		{
			foreach (CultivationCharacterData scheduledCharacter in GetScheduledCharacters(dataSource))
			{
				if (scheduledCharacter != null && scheduledCharacter.IP != character1.IP && scheduledCharacter.IP != character2.IP)
				{
					return (byte)(1) != 0;
				}
			}
			CultivationCharacterData focusedCharacter = dataSource.FocusedCharacter;
			if (focusedCharacter != null && focusedCharacter.IP != character1.IP && focusedCharacter.IP != character2.IP && !IsCharacterScheduledInTarget(focusedCharacter, dataSource))
			{
				return (byte)(1) != 0;
			}
			return (byte)(0) != 0;
		}

		private bool IsRelationInRange(CultivationCharacterData character1, CultivationCharacterData character2, int relationMin, int relationMax)
		{
			int relationValue = GetRelationValue(character1, character2);
			if (relationValue < relationMin || relationValue > relationMax)
			{
				return (byte)(0) != 0;
			}
			int relationValue2 = GetRelationValue(character2, character1);
			if (relationValue2 >= relationMin)
			{
				return ((relationValue2 > relationMax) ? 1 : 0) == 0;
			}
			return (byte)(0) != 0;
		}

		private int GetRelationValue(CultivationCharacterData from, CultivationCharacterData to)
		{
			if (from == null || to == null)
			{
				return 0;
			}
			if (from.RelationToCharacters.TryGetValue((int)to.IP, out var value))
			{
				return value.RelationValue;
			}
			return 0;
		}

		private bool IsScheduleParticipationMatch(T dataSource, ScheduleParticipation condition, CultivationCharacterData receiver)
		{
			if (condition == null || receiver == null)
			{
				return (byte)(0) != 0;
			}
			if (((ScheduleParticipation)(condition)).Count != 0 || ((ScheduleParticipation)(condition)).RequirePerfect != 0 || ((ScheduleParticipation)(condition)).WatchScope != 0)
			{
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}
			if (!CultivationEffectSnapshotUtil.IsEffectScheduleTypeMatch(((int)((ScheduleParticipation)(condition)).ScheduleType), (((ScheduleParticipation)(condition)).ScheduleSubType), (IScheduleDetailData)(dataSource.TargetSchedule)))
			{
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}
			if (((ScheduleParticipation)(condition)).CompareLastSchedule != EScheduleParticipationCompareLastSchedule.DontCare)
			{
				(bool, bool) tuple = ((CultivationArchiveComponent)(((CultivationSnapshotComponent)(Owner)).ArchiveComp())).IsCharacterScheduledInLastHistory((cfg.ip_character.IPCharacterEnum)((int)receiver.IP), (((IScheduleDetailData)(dataSource.TargetSchedule)).ScheduleID));
				if (tuple.Item1)
				{
					if (!tuple.Item2 || ((ScheduleParticipation)(condition)).CompareLastSchedule != (EScheduleParticipationCompareLastSchedule)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						if (!tuple.Item2)
						{
							return ((ScheduleParticipation)(condition)).CompareLastSchedule == (EScheduleParticipationCompareLastSchedule)2;
						}
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}
			if (((ScheduleParticipation)(condition)).RequireJoin == 2)
			{
				return IsReceiverScheduledWithOthers(dataSource, receiver);
			}
			return IsCharacterScheduledOrFocused(dataSource, receiver);
		}

		private bool IsCharacterScheduledOrFocused(T dataSource, CultivationCharacterData character)
		{
			if (character == null)
			{
				return (byte)(0) != 0;
			}
			if (dataSource.FocusedCharacter != null && dataSource.FocusedCharacter.IP == character.IP)
			{
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			}
			return IsCharacterScheduledInTarget(character, dataSource);
		}

		private bool IsReceiverSameWithFree(T dataSource, CultivationCharacterData receiver)
		{
			IScheduleDetailData targetSchedule = dataSource.TargetSchedule;
			if (receiver?.ScheduleLocks == null || targetSchedule == null)
			{
				return (byte)(0) != 0;
			}
			if (!receiver.ScheduleLocks.TryGetValue((((IScheduleDetailData)(targetSchedule)).ScheduleType, ((IScheduleDetailData)(targetSchedule)).ScheduleSubType), out var value) || value == null)
			{
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}
			cfg.Cultivation.ECharacterScheduleLockType lockType = value.LockType;
			if (lockType != (cfg.Cultivation.ECharacterScheduleLockType)3 && lockType != (cfg.Cultivation.ECharacterScheduleLockType)2)
			{
				return (byte)(0) != 0;
			}
			return IsLockCausedByFree(receiver, value);
		}

		private bool IsLockCausedByFree(CultivationCharacterData receiver, CultivationCharacterScheduleLockData lockData)
		{
			cfg.Cultivation.ECharacterScheduleLockReason lockReason = lockData.LockReason;
			if (lockReason != (cfg.Cultivation.ECharacterScheduleLockReason)(1))
			{
				if (lockReason == (cfg.Cultivation.ECharacterScheduleLockReason)2)
				{
					return ((CultivationScriptComponent)(((CultivationSnapshotComponent)(Owner)).ScriptComp())).GetActiveAssistCardEffect((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (Func<CultivationEffectData, bool>)((Func<CultivationEffectData, bool>)((CultivationEffectData x) =>
					{
						CultivationEffectBase effect = x.Effect;
						return ((effect != null) ? ((CultivationEffectBase)(effect)).IAmFree : null) != null;
					})), (Func<Item_AssistCardData, bool>)((Func<Item_AssistCardData, bool>)((Item_AssistCardData x) => x.id == lockData.LockReasonID))) != null;
				}
				return (byte)(0) != 0;
			}
			if (receiver.Statuses == null)
			{
				return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}
			foreach (CultivationCharacterStatusData status in receiver.Statuses)
			{
				if (status?.EffectList == null)
				{
					continue;
				}
				foreach (CultivationEffectData effect2 in status.EffectList)
				{
					if (((effect2 != null) ? ((CultivationEffectBase)(effect2.Effect)).IAmFreeByStory : null) != null)
					{
						return (byte)(1) != 0;
					}
				}
			}
			return (byte)(0) != 0;
		}

		private bool IsReceiverScheduledWithOthers(T dataSource, CultivationCharacterData receiver)
		{
			if (!IsCharacterScheduledOrFocused(dataSource, receiver))
			{
				return (byte)(0) != 0;
			}
			foreach (CultivationCharacterData scheduledCharacter in GetScheduledCharacters(dataSource))
			{
				if (scheduledCharacter.IP != receiver.IP)
				{
					return (byte)(1) != 0;
				}
			}
			if (dataSource.FocusedCharacter != null && dataSource.FocusedCharacter.IP != receiver.IP)
			{
				return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
			}
			return (byte)(0) != 0;
		}

		protected bool IsCharacterScheduledInTarget(CultivationCharacterData character, T dataSource)
		{
			if (character == null || dataSource.TargetSchedule == null)
			{
				return (byte)(0) != 0;
			}
			return ((CultivationCharacterData)(character)).IsScheduledTarget((cfg.Cultivation.ECharacterScheduleType)((int)((IScheduleDetailData)(dataSource.TargetSchedule)).ScheduleType), (((IScheduleDetailData)(dataSource.TargetSchedule)).ScheduleID));
		}

		[CompilerGenerated]
		internal static bool <GetTargetCharacters>g__IsCharacterMatch|21_0(CultivationCharacterData character, ref <>c__DisplayClass21_0 P_1)
		{
			if (P_1.predicate != null)
			{
				return P_1.predicate(character);
			}
			return (byte)(1) != 0;
		}
	}
}
