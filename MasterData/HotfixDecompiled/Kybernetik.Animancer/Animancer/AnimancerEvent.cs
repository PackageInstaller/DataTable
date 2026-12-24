namespace Animancer
{
	public struct AnimancerEvent : IEquatable<AnimancerEvent>
	{
		public class Dispatcher : IHasDescription
		{
			public readonly AnimancerState State;

			private float _PreviousNormalizedTime;

			private int _NextEventIndex = int.MinValue;

			private int _SequenceVersion = -1;

			private bool _WasPlayingForwards;

			private const int RecalculateEventIndex = int.MinValue;

			private static int _MaximumFullLoopCount = 3;

			public Sequence Events { get; private set; }

			public bool HasOwnEvents { get; private set; }

			public static int MaximumFullLoopCount
			{
				get
				{
					return _MaximumFullLoopCount;
				}
				set
				{
					_MaximumFullLoopCount = Math.Max(value, 1);
				}
			}

			public Dispatcher(AnimancerState state)
			{
				State = state;
				_PreviousNormalizedTime = state.NormalizedTime;
			}

			public void SetEvents(Sequence events, bool isOwned)
			{
				Events = events;
				_NextEventIndex = int.MinValue;
				HasOwnEvents = isOwned;
			}

			[MethodImpl((MethodImplOptions)256)]
			public void DismissEventOwnership()
			{
				HasOwnEvents = false;
			}

			public bool InitializeEvents(out Sequence events)
			{
				if (HasOwnEvents)
				{
					events = Events;
					return false;
				}
				Events = (events = new Sequence(Events));
				_NextEventIndex = int.MinValue;
				_SequenceVersion = Events.Version;
				HasOwnEvents = true;
				return true;
			}

			[MethodImpl((MethodImplOptions)256)]
			internal void OnSetTime()
			{
				_PreviousNormalizedTime = float.NaN;
			}

			public void UpdateEvents(bool raiseEvents)
			{
				State.GetEventDispatchInfo(out var length, out var normalizedTime, out var isLooping);
				if (!raiseEvents || float.IsNaN(_PreviousNormalizedTime))
				{
					_PreviousNormalizedTime = normalizedTime;
					_NextEventIndex = int.MinValue;
					return;
				}
				int version = Events.Version;
				if (_SequenceVersion != version)
				{
					_SequenceVersion = version;
					_NextEventIndex = int.MinValue;
				}
				if (length > 0f)
				{
					if (_PreviousNormalizedTime != normalizedTime)
					{
						CheckGeneralEvents(normalizedTime, isLooping);
						CheckEndEvent(normalizedTime);
						_PreviousNormalizedTime = normalizedTime;
					}
				}
				else
				{
					UpdateZeroLength();
				}
			}

			private void UpdateZeroLength()
			{
				float effectiveSpeed = State.EffectiveSpeed;
				if (effectiveSpeed == 0f)
				{
					return;
				}
				if (Events.Count > 0)
				{
					int playDirectionInt;
					if (effectiveSpeed < 0f)
					{
						playDirectionInt = -1;
						if (_NextEventIndex == int.MinValue || _WasPlayingForwards)
						{
							_NextEventIndex = Events.Count - 1;
							_WasPlayingForwards = false;
						}
					}
					else
					{
						playDirectionInt = 1;
						if (_NextEventIndex == int.MinValue || !_WasPlayingForwards)
						{
							_NextEventIndex = 0;
							_WasPlayingForwards = true;
						}
					}
					if (!InvokeAllEvents(Events, 1, playDirectionInt))
					{
						return;
					}
				}
				AnimancerEvent endEvent = Events.EndEvent;
				if (endEvent.callback != null)
				{
					endEvent.DelayInvoke(EndEventName, State);
				}
			}

			private void CheckGeneralEvents(float currentTime, bool isLooping)
			{
				int count = Events.Count;
				if (count == 0)
				{
					_NextEventIndex = 0;
					return;
				}
				ValidateNextEventIndex(isLooping, ref currentTime, out var playDirectionFloat, out var playDirectionInt);
				if (isLooping)
				{
					AnimancerEvent animancerEvent = Events[_NextEventIndex];
					float eventTime = animancerEvent.normalizedTime * playDirectionFloat;
					int loopDelta = GetLoopDelta(_PreviousNormalizedTime, currentTime, eventTime);
					if (loopDelta == 0 || !InvokeAllEvents(Events, loopDelta - 1, playDirectionInt))
					{
						return;
					}
					int nextEventIndex = _NextEventIndex;
					do
					{
						animancerEvent.DelayInvoke(Events.GetName(_NextEventIndex), State);
						if (!NextEventLooped(Events, playDirectionInt) || _NextEventIndex == nextEventIndex)
						{
							break;
						}
						animancerEvent = Events[_NextEventIndex];
						eventTime = animancerEvent.normalizedTime * playDirectionFloat;
					}
					while (loopDelta == GetLoopDelta(_PreviousNormalizedTime, currentTime, eventTime));
					return;
				}
				while ((uint)_NextEventIndex < (uint)count)
				{
					AnimancerEvent animancerEvent2 = Events[_NextEventIndex];
					float num = animancerEvent2.normalizedTime * playDirectionFloat;
					if (currentTime <= num)
					{
						break;
					}
					animancerEvent2.DelayInvoke(Events.GetName(_NextEventIndex), State);
					_NextEventIndex += playDirectionInt;
				}
			}

			private void ValidateNextEventIndex(bool isLooping, ref float currentTime, out float playDirectionFloat, out int playDirectionInt)
			{
				if (currentTime < _PreviousNormalizedTime)
				{
					float num = _PreviousNormalizedTime;
					_PreviousNormalizedTime = 0f - num;
					currentTime = 0f - currentTime;
					playDirectionFloat = -1f;
					playDirectionInt = -1;
					if (_NextEventIndex != int.MinValue && !_WasPlayingForwards)
					{
						return;
					}
					_NextEventIndex = Events.Count - 1;
					_WasPlayingForwards = false;
					if (isLooping)
					{
						num = AnimancerUtilities.Wrap01(num);
					}
					while (Events[_NextEventIndex].normalizedTime > num)
					{
						_NextEventIndex--;
						if (_NextEventIndex < 0)
						{
							if (isLooping)
							{
								_NextEventIndex = Events.Count - 1;
							}
							break;
						}
					}
					return;
				}
				playDirectionFloat = 1f;
				playDirectionInt = 1;
				if (_NextEventIndex != int.MinValue && _WasPlayingForwards)
				{
					return;
				}
				_NextEventIndex = 0;
				_WasPlayingForwards = true;
				float num2 = _PreviousNormalizedTime;
				if (isLooping)
				{
					num2 = AnimancerUtilities.Wrap01(num2);
				}
				int num3 = Events.Count - 1;
				while (Events[_NextEventIndex].normalizedTime < num2)
				{
					_NextEventIndex++;
					if (_NextEventIndex > num3)
					{
						if (isLooping)
						{
							_NextEventIndex = 0;
						}
						break;
					}
				}
			}

			private static int GetLoopDelta(float previousTime, float nextTime, float eventTime)
			{
				previousTime -= eventTime;
				nextTime -= eventTime;
				int num = Mathf.FloorToInt(previousTime);
				int num2 = Mathf.FloorToInt(nextTime);
				int num3 = num2 - num;
				if (previousTime == (float)num)
				{
					num3++;
				}
				if (nextTime == (float)num2)
				{
					num3--;
				}
				return num3;
			}

			private bool InvokeAllEvents(Sequence events, int count, int playDirectionInt)
			{
				if (count > _MaximumFullLoopCount)
				{
					count = _MaximumFullLoopCount;
				}
				int nextEventIndex = _NextEventIndex;
				while (count-- > 0)
				{
					do
					{
						events[_NextEventIndex].DelayInvoke(events.GetName(_NextEventIndex), State);
						if (!NextEventLooped(events, playDirectionInt))
						{
							return false;
						}
					}
					while (_NextEventIndex != nextEventIndex);
				}
				return true;
			}

			private bool NextEventLooped(Sequence events, int playDirectionInt)
			{
				_NextEventIndex += playDirectionInt;
				int count = events.Count;
				if (_NextEventIndex >= count)
				{
					_NextEventIndex = 0;
				}
				else if (_NextEventIndex < 0)
				{
					_NextEventIndex = count - 1;
				}
				return true;
			}

			private void CheckEndEvent(float normalizedTime)
			{
				AnimancerEvent endEvent = Events.EndEvent;
				if (endEvent.callback == null)
				{
					return;
				}
				if (normalizedTime > _PreviousNormalizedTime)
				{
					float num = (float.IsNaN(endEvent.normalizedTime) ? 1f : endEvent.normalizedTime);
					if (normalizedTime > num)
					{
						endEvent.DelayInvoke(EndEventName, State);
					}
				}
				else
				{
					float num2 = (float.IsNaN(endEvent.normalizedTime) ? 0f : endEvent.normalizedTime);
					if (normalizedTime < num2)
					{
						endEvent.DelayInvoke(EndEventName, State);
					}
				}
			}

			public override string ToString()
			{
				if (State == null)
				{
					return "Dispatcher (No Target State)";
				}
				return string.Format("{0} ({1})", "Dispatcher", State);
			}

			public void AppendDescription(StringBuilder text, string separator = "\n")
			{
				text.AppendField(separator, "State", State.GetPath());
				text.AppendField(separator, "IsLooping", State.IsLooping);
				text.AppendField(separator, "PreviousNormalizedTime", _PreviousNormalizedTime);
				text.AppendField(separator, "NextEventIndex", _NextEventIndex);
				text.AppendField(separator, "SequenceVersion", _SequenceVersion);
				text.AppendField(separator, "WasPlayingForwards", _WasPlayingForwards);
			}
		}

		public readonly struct Invocation
		{
			public readonly AnimancerEvent Event;

			public readonly StringReference Name;

			public readonly AnimancerState State;

			public static Invocation Current { get; private set; }

			public Invocation(AnimancerEvent animancerEvent, StringReference eventName, AnimancerState state)
			{
				Event = animancerEvent;
				State = state;
				Name = eventName;
			}

			[MethodImpl((MethodImplOptions)256)]
			public void Invoke()
			{
				Invocation current = Current;
				object currentParameter = CurrentParameter;
				Current = this;
				CurrentParameter = null;
				try
				{
					Event.callback();
				}
				catch (Exception exception)
				{
					UnityEngine.Debug.LogException(exception, State?.Graph?.Component as UnityEngine.Object);
				}
				Current = current;
				CurrentParameter = currentParameter;
			}

			[MethodImpl((MethodImplOptions)256)]
			public Action GetBoundCallback()
			{
				if (!Name.IsNullOrEmpty())
				{
					return State.Graph._Events?.Get(Name);
				}
				return null;
			}

			public override string ToString()
			{
				return "AnimancerEvent.Invocation(Name=" + AnimancerUtilities.ToStringOrNull(Name) + ", " + $"NormalizedTime={Event.normalizedTime:0.##}, " + "Callback=(" + Event.callback.ToStringDetailed() + "), State=" + AnimancerUtilities.ToStringOrNull(State) + ")";
			}

			public void InvokeBoundCallback()
			{
				if (Name != null && State.Graph._Events != null && State.Graph._Events.TryGetValue(Name, out var callback))
				{
					callback();
				}
			}
		}

		[DefaultExecutionOrder(-30000)]
		[ExecuteAlways]
		public abstract class Invoker : MonoBehaviour
		{
			private static int _CurrentInvocation;

			[MethodImpl((MethodImplOptions)256)]
			public static Invoker Initialize(bool fixedUpdate)
			{
				if (!fixedUpdate)
				{
					return InvokerDynamic.Initialize();
				}
				return InvokerFixed.Initialize();
			}

			[MethodImpl((MethodImplOptions)256)]
			public static Invoker Initialize(AnimatorUpdateMode updateMode)
			{
				return Initialize(updateMode == AnimatorUpdateMode.AnimatePhysics);
			}

			[MethodImpl((MethodImplOptions)256)]
			internal static void Add(Invocation invocation)
			{
				InvocationQueue.Add(invocation);
			}

			public static void InvokeAllAndClear()
			{
				while (_CurrentInvocation < InvocationQueue.Count)
				{
					InvocationQueue[_CurrentInvocation++].Invoke();
				}
				InvocationQueue.Clear();
				_CurrentInvocation = 0;
			}

			public static List<Invocation>.Enumerator EnumerateInvocationQueue()
			{
				return InvocationQueue.GetEnumerator();
			}
		}

		[AddComponentMenu("")]
		public class InvokerDynamic : Invoker
		{
			private static InvokerDynamic _Instance;

			public static bool Enabled
			{
				get
				{
					if (_Instance != null)
					{
						return _Instance.enabled;
					}
					return false;
				}
				set
				{
					if (value)
					{
						Initialize();
						_Instance.enabled = true;
					}
					else if (_Instance != null)
					{
						_Instance.enabled = false;
					}
				}
			}

			[MethodImpl((MethodImplOptions)256)]
			public static InvokerDynamic Initialize()
			{
				return AnimancerUtilities.InitializeSingleton(ref _Instance);
			}

			protected virtual void LateUpdate()
			{
				Invoker.InvokeAllAndClear();
			}
		}

		[AddComponentMenu("")]
		public class InvokerFixed : Invoker
		{
			private static InvokerFixed _Instance;

			public static readonly WaitForFixedUpdate WaitForFixedUpdate = new WaitForFixedUpdate();

			public static bool Enabled
			{
				get
				{
					if (_Instance != null)
					{
						return _Instance.enabled;
					}
					return false;
				}
				set
				{
					if (value)
					{
						Initialize();
						_Instance.enabled = true;
					}
					else if (_Instance != null)
					{
						_Instance.enabled = false;
					}
				}
			}

			[MethodImpl((MethodImplOptions)256)]
			public static InvokerFixed Initialize()
			{
				return AnimancerUtilities.InitializeSingleton(ref _Instance);
			}

			protected virtual void OnEnable()
			{
				StartCoroutine(LateFixedUpdate());
			}

			private IEnumerator LateFixedUpdate()
			{
				while (true)
				{
					yield return WaitForFixedUpdate;
					Invoker.InvokeAllAndClear();
				}
			}
		}

		public class Sequence : IEnumerable<AnimancerEvent>, IEnumerable, ICloneable<Sequence>
		{
			[Serializable]
			public class Serializable : ICloneable<Serializable>
			{
				[SerializeField]
				private float[] _NormalizedTimes;

				[Polymorphic]
				[SerializeReference]
				private IInvokable[] _Callbacks;

				[SerializeField]
				private StringAsset[] _Names;

				private Sequence _Events;

				public ref float[] NormalizedTimes => ref _NormalizedTimes;

				public ref IInvokable[] Callbacks => ref _Callbacks;

				public ref StringAsset[] Names => ref _Names;

				public Sequence InitializedEvents => _Events;

				public Sequence Events
				{
					get
					{
						if (_Events == null)
						{
							GetEventsOptional();
							if (_Events == null)
							{
								_Events = new Sequence();
							}
						}
						return _Events;
					}
					set
					{
						_Events = value;
					}
				}

				public Sequence GetEventsOptional()
				{
					if (_Events != null || _NormalizedTimes == null)
					{
						return _Events;
					}
					int num = _NormalizedTimes.Length;
					if (num == 0)
					{
						return null;
					}
					int num2 = ((_Callbacks != null) ? _Callbacks.Length : 0);
					Action callback = ((num2 >= num--) ? GetInvoke(_Callbacks[num]) : null);
					AnimancerEvent animancerEvent = new AnimancerEvent(_NormalizedTimes[num], callback);
					Sequence sequence = new Sequence(num);
					sequence.EndEvent = animancerEvent;
					sequence.Count = num;
					sequence.Names = StringAsset.ToStringReferences(_Names);
					_Events = sequence;
					AnimancerEvent[] events = _Events._Events;
					for (int i = 0; i < num; i++)
					{
						callback = ((i < num2) ? GetInvoke(_Callbacks[i]) : InvokeBoundCallback);
						events[i] = new AnimancerEvent(_NormalizedTimes[i], callback);
					}
					return _Events;
				}

				public static implicit operator Sequence(Serializable serializable)
				{
					return serializable?.GetEventsOptional();
				}

				public static Action GetInvoke(IInvokable invokable)
				{
					if (invokable == null)
					{
						return InvokeBoundCallback;
					}
					return invokable.Invoke;
				}

				public float GetNormalizedEndTime(float speed = 1f)
				{
					if (!_NormalizedTimes.IsNullOrEmpty())
					{
						float[] normalizedTimes = _NormalizedTimes;
						return normalizedTimes[normalizedTimes.Length - 1];
					}
					return GetDefaultNormalizedEndTime(speed);
				}

				public void SetNormalizedEndTime(float normalizedTime)
				{
					if (_NormalizedTimes.IsNullOrEmpty())
					{
						_NormalizedTimes = new float[1] { normalizedTime };
					}
					else
					{
						float[] normalizedTimes = _NormalizedTimes;
						normalizedTimes[normalizedTimes.Length - 1] = normalizedTime;
					}
				}

				public void SetEndCallback(IInvokable callback = null)
				{
					if (_NormalizedTimes.IsNullOrEmpty())
					{
						_NormalizedTimes = new float[1] { float.NaN };
					}
					InsertOptionalItem(ref _Callbacks, _NormalizedTimes.Length - 1, callback);
				}

				public void SetEndEvent(float normalizedTime = float.NaN, IInvokable callback = null)
				{
					if (_NormalizedTimes.IsNullOrEmpty())
					{
						_NormalizedTimes = new float[1] { normalizedTime };
					}
					else
					{
						float[] normalizedTimes = _NormalizedTimes;
						normalizedTimes[normalizedTimes.Length - 1] = normalizedTime;
					}
					InsertOptionalItem(ref _Callbacks, _NormalizedTimes.Length - 1, callback);
				}

				public int AddEvent(float normalizedTime, IInvokable callback = null, StringAsset name = null)
				{
					int num;
					if (_NormalizedTimes.IsNullOrEmpty())
					{
						_NormalizedTimes = new float[2]
						{
							normalizedTime,
							float.NaN
						};
						num = 0;
					}
					else
					{
						num = _NormalizedTimes.Length - 1;
						for (int i = 0; i < _NormalizedTimes.Length - 1; i++)
						{
							if (_NormalizedTimes[i] > normalizedTime)
							{
								num = i;
								break;
							}
						}
						AnimancerUtilities.InsertAt(ref _NormalizedTimes, num, normalizedTime);
					}
					InsertOptionalItem(ref _Callbacks, num, callback);
					InsertOptionalItem(ref _Names, num, name);
					return num;
				}

				private static void InsertOptionalItem<T>(ref T[] array, int index, T item) where T : class
				{
					if (item != null || (array != null && array.Length >= index))
					{
						AnimancerUtilities.InsertAt(ref array, index, item);
					}
				}

				public void RemoveEvent(int index)
				{
					if (!_NormalizedTimes.IsNullOrEmpty())
					{
						AnimancerUtilities.RemoveAt(ref _NormalizedTimes, index);
						if (_Callbacks != null && _Callbacks.Length > index)
						{
							AnimancerUtilities.RemoveAt(ref _Callbacks, index);
						}
						if (_Names != null && _Names.Length > index)
						{
							AnimancerUtilities.RemoveAt(ref _Names, index);
						}
					}
				}

				public void Clear(bool keepEndEvent = false)
				{
					if (keepEndEvent)
					{
						if (_NormalizedTimes != null && _NormalizedTimes.Length != 0)
						{
							float[] array = new float[1];
							float[] normalizedTimes = _NormalizedTimes;
							array[0] = normalizedTimes[normalizedTimes.Length - 1];
							_NormalizedTimes = array;
						}
						else
						{
							_NormalizedTimes = null;
						}
						if (_Callbacks != null && _Callbacks.Length != 0)
						{
							IInvokable[] array2 = new IInvokable[1];
							IInvokable[] callbacks = _Callbacks;
							array2[0] = callbacks[callbacks.Length - 1];
							_Callbacks = array2;
						}
						else
						{
							_Callbacks = null;
						}
					}
					else
					{
						_NormalizedTimes = null;
						_Callbacks = null;
					}
					_Names = null;
				}

				public Serializable Clone()
				{
					Serializable serializable = new Serializable();
					serializable.CopyFrom(this);
					return serializable;
				}

				public Serializable Clone(CloneContext context)
				{
					return Clone();
				}

				public void CopyFrom(Serializable copyFrom)
				{
					if (copyFrom == null)
					{
						_NormalizedTimes = null;
						_Callbacks = null;
						_Names = null;
					}
					else
					{
						AnimancerUtilities.CopyExactArray(copyFrom._NormalizedTimes, ref _NormalizedTimes);
						AnimancerUtilities.CopyExactArray(copyFrom._Callbacks, ref _Callbacks);
						AnimancerUtilities.CopyExactArray(copyFrom._Names, ref _Names);
					}
				}
			}

			internal const string IndexOutOfRangeError = "index must be within the range of 0 <= index < Count";

			private AnimancerEvent[] _Events;

			public const int DefaultCapacity = 4;

			private AnimancerEvent _EndEvent = new AnimancerEvent(float.NaN, null);

			private StringReference[] _Names = Array.Empty<StringReference>();

			public int Count { get; private set; }

			public bool IsEmpty
			{
				[MethodImpl((MethodImplOptions)256)]
				get
				{
					if (_EndEvent.callback == null && float.IsNaN(_EndEvent.normalizedTime))
					{
						return Count == 0;
					}
					return false;
				}
			}

			public int Capacity
			{
				[MethodImpl((MethodImplOptions)256)]
				get
				{
					return _Events.Length;
				}
				set
				{
					if (value < Count)
					{
						throw new ArgumentOutOfRangeException("value", "Capacity cannot be set lower than Count");
					}
					if (value == _Events.Length)
					{
						return;
					}
					if (value > 0)
					{
						AnimancerEvent[] array = new AnimancerEvent[value];
						if (Count > 0)
						{
							Array.Copy(_Events, 0, array, 0, Count);
						}
						_Events = array;
					}
					else
					{
						_Events = Array.Empty<AnimancerEvent>();
					}
				}
			}

			public int Version { get; private set; }

			public ref AnimancerEvent EndEvent
			{
				[MethodImpl((MethodImplOptions)256)]
				get
				{
					return ref _EndEvent;
				}
			}

			public ref Action OnEnd
			{
				[MethodImpl((MethodImplOptions)256)]
				get
				{
					return ref _EndEvent.callback;
				}
			}

			public ref float NormalizedEndTime
			{
				[MethodImpl((MethodImplOptions)256)]
				get
				{
					return ref _EndEvent.normalizedTime;
				}
			}

			public StringReference[] Names
			{
				[MethodImpl((MethodImplOptions)256)]
				get
				{
					return _Names;
				}
				[MethodImpl((MethodImplOptions)256)]
				set
				{
					_Names = value ?? Array.Empty<StringReference>();
				}
			}

			public AnimancerEvent this[int index]
			{
				[MethodImpl((MethodImplOptions)256)]
				get
				{
					return _Events[index];
				}
			}

			public AnimancerEvent this[StringReference name]
			{
				[MethodImpl((MethodImplOptions)256)]
				get
				{
					return this[IndexOfRequired(name)];
				}
			}

			[MethodImpl((MethodImplOptions)256)]
			public float GetRealNormalizedEndTime(float speed = 1f)
			{
				if (!float.IsNaN(_EndEvent.normalizedTime))
				{
					return _EndEvent.normalizedTime;
				}
				return GetDefaultNormalizedEndTime(speed);
			}

			[MethodImpl((MethodImplOptions)256)]
			public static float GetDefaultNormalizedStartTime(float speed)
			{
				return (speed < 0f) ? 1 : 0;
			}

			[MethodImpl((MethodImplOptions)256)]
			public static float GetDefaultNormalizedEndTime(float speed)
			{
				return (!(speed < 0f)) ? 1 : 0;
			}

			[MethodImpl((MethodImplOptions)256)]
			public StringReference GetName(int index)
			{
				if ((uint)_Names.Length <= (uint)index)
				{
					return null;
				}
				return _Names[index];
			}

			public void SetName(int index, StringReference name)
			{
				if (_Names.Length <= index)
				{
					Array.Resize(ref _Names, Capacity);
				}
				_Names[index] = name;
			}

			public int IndexOf(StringReference name, int startIndex = 0)
			{
				if (_Names.Length == 0)
				{
					return -1;
				}
				int num = Mathf.Min(Count, _Names.Length);
				while (startIndex < num)
				{
					if (_Names[startIndex] == name)
					{
						return startIndex;
					}
					startIndex++;
				}
				return -1;
			}

			public int IndexOfRequired(StringReference name, int startIndex = 0)
			{
				startIndex = IndexOf(name, startIndex);
				if (startIndex >= 0)
				{
					return startIndex;
				}
				throw new ArgumentException($"No event exists with the name '{name}'." + " If the specified event isn't required, use IndexOf which will return -1 if not found.");
			}

			public Sequence()
			{
				_Events = Array.Empty<AnimancerEvent>();
			}

			public Sequence(int capacity)
			{
				_Events = ((capacity > 0) ? new AnimancerEvent[capacity] : Array.Empty<AnimancerEvent>());
			}

			public Sequence(Sequence copyFrom)
			{
				_Events = Array.Empty<AnimancerEvent>();
				if (copyFrom != null)
				{
					CopyFrom(copyFrom);
				}
			}

			public string DeepToString(bool multiLine = true)
			{
				StringBuilder stringBuilder = StringBuilderPool.Instance.Acquire().Append(ToString()).Append('[')
					.Append(Count)
					.Append(']');
				stringBuilder.Append(multiLine ? "\n{" : " {");
				for (int i = 0; i < Count; i++)
				{
					if (multiLine)
					{
						stringBuilder.Append("\n   ");
					}
					else if (i > 0)
					{
						stringBuilder.Append(',');
					}
					stringBuilder.Append(" [");
					stringBuilder.Append(i).Append("] ");
					this[i].AppendDetails(stringBuilder);
					StringReference name = GetName(i);
					if (name != null)
					{
						stringBuilder.Append(", Name: '").Append(name).Append('\'');
					}
				}
				if (multiLine)
				{
					stringBuilder.Append("\n    [End] ");
				}
				else
				{
					if (Count > 0)
					{
						stringBuilder.Append(',');
					}
					stringBuilder.Append(" [End] ");
				}
				_EndEvent.AppendDetails(stringBuilder);
				if (multiLine)
				{
					stringBuilder.Append("\n}\n");
				}
				else
				{
					stringBuilder.Append(" }");
				}
				return stringBuilder.ReleaseToString();
			}

			[MethodImpl((MethodImplOptions)256)]
			public FastEnumerator<AnimancerEvent> GetEnumerator()
			{
				return new FastEnumerator<AnimancerEvent>(_Events, Count);
			}

			[MethodImpl((MethodImplOptions)256)]
			IEnumerator<AnimancerEvent> IEnumerable<AnimancerEvent>.GetEnumerator()
			{
				return GetEnumerator();
			}

			[MethodImpl((MethodImplOptions)256)]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return GetEnumerator();
			}

			[MethodImpl((MethodImplOptions)256)]
			public int IndexOf(AnimancerEvent animancerEvent)
			{
				return IndexOf(Count / 2, animancerEvent);
			}

			[MethodImpl((MethodImplOptions)256)]
			public int IndexOfRequired(AnimancerEvent animancerEvent)
			{
				return IndexOfRequired(Count / 2, animancerEvent);
			}

			public int IndexOf(int indexHint, AnimancerEvent animancerEvent)
			{
				if (Count == 0)
				{
					return -1;
				}
				if (indexHint >= Count)
				{
					indexHint = Count - 1;
				}
				AnimancerEvent[] events = _Events;
				AnimancerEvent animancerEvent2 = events[indexHint];
				if (animancerEvent2 == animancerEvent)
				{
					return indexHint;
				}
				if (animancerEvent2.normalizedTime > animancerEvent.normalizedTime)
				{
					while (--indexHint >= 0)
					{
						animancerEvent2 = events[indexHint];
						if (animancerEvent2.normalizedTime < animancerEvent.normalizedTime)
						{
							return -1;
						}
						if (animancerEvent2.normalizedTime == animancerEvent.normalizedTime && animancerEvent2.callback == animancerEvent.callback)
						{
							return indexHint;
						}
					}
				}
				else
				{
					while (animancerEvent2.normalizedTime == animancerEvent.normalizedTime)
					{
						indexHint--;
						if (indexHint < 0)
						{
							break;
						}
						animancerEvent2 = events[indexHint];
					}
					while (++indexHint < Count)
					{
						animancerEvent2 = events[indexHint];
						if (animancerEvent2.normalizedTime > animancerEvent.normalizedTime)
						{
							return -1;
						}
						if (animancerEvent2.normalizedTime == animancerEvent.normalizedTime && animancerEvent2.callback == animancerEvent.callback)
						{
							return indexHint;
						}
					}
				}
				return -1;
			}

			[MethodImpl((MethodImplOptions)256)]
			public int IndexOfRequired(int indexHint, AnimancerEvent animancerEvent)
			{
				indexHint = IndexOf(indexHint, animancerEvent);
				if (indexHint >= 0)
				{
					return indexHint;
				}
				throw new ArgumentException(string.Format("Event not found in {0} '{1}'.", "Sequence", animancerEvent));
			}

			public int Add(AnimancerEvent animancerEvent)
			{
				int num = Insert(animancerEvent.normalizedTime);
				_Events[num] = animancerEvent;
				return num;
			}

			[MethodImpl((MethodImplOptions)256)]
			public int Add(float normalizedTime, Action callback)
			{
				return Add(new AnimancerEvent(normalizedTime, callback));
			}

			public int Add(int indexHint, AnimancerEvent animancerEvent)
			{
				indexHint = Insert(indexHint, animancerEvent.normalizedTime);
				_Events[indexHint] = animancerEvent;
				return indexHint;
			}

			[MethodImpl((MethodImplOptions)256)]
			public int Add(int indexHint, float normalizedTime, Action callback)
			{
				return Add(indexHint, new AnimancerEvent(normalizedTime, callback));
			}

			[MethodImpl((MethodImplOptions)256)]
			public void AddRange(IEnumerable<AnimancerEvent> enumerable)
			{
				foreach (AnimancerEvent item in enumerable)
				{
					Add(item);
				}
			}

			public void AddCallback(int index, Action callback)
			{
				ref AnimancerEvent reference = ref _Events[index];
				if (reference.callback == DummyCallback)
				{
					reference.callback = callback;
				}
				else
				{
					ref Action callback2 = ref reference.callback;
					callback2 = (Action)Delegate.Combine(callback2, callback);
				}
				Version++;
			}

			[MethodImpl((MethodImplOptions)256)]
			public void AddCallback(StringReference name, Action callback)
			{
				AddCallback(IndexOfRequired(name), callback);
			}

			public int AddCallbacks(StringReference name, Action callback)
			{
				int num = 0;
				int num2 = -1;
				while (true)
				{
					num2 = IndexOf(name, num2 + 1);
					if (num2 < 0)
					{
						break;
					}
					num++;
					AddCallback(num2, callback);
				}
				return num;
			}

			public Action AddCallback<T>(int index, Action<T> callback)
			{
				ref AnimancerEvent reference = ref _Events[index];
				Action action = Parametize(callback);
				ref Action callback2 = ref reference.callback;
				callback2 = (Action)Delegate.Combine(callback2, action);
				Version++;
				return action;
			}

			[MethodImpl((MethodImplOptions)256)]
			public Action AddCallback<T>(StringReference name, Action<T> callback)
			{
				return AddCallback(IndexOfRequired(name), callback);
			}

			public int AddCallbacks<T>(StringReference name, Action<T> callback)
			{
				Action action = null;
				int num = 0;
				int num2 = -1;
				while (true)
				{
					num2 = IndexOf(name, num2 + 1);
					if (num2 < 0)
					{
						break;
					}
					if (action == null)
					{
						action = Parametize(callback);
					}
					num++;
					AddCallback(num2, action);
				}
				return num;
			}

			public void RemoveCallback(int index, Action callback)
			{
				ref AnimancerEvent reference = ref _Events[index];
				ref Action callback2 = ref reference.callback;
				callback2 = (Action)Delegate.Remove(callback2, callback);
				ref Action callback3 = ref reference.callback;
				if (callback3 == null)
				{
					callback3 = DummyCallback;
				}
				Version++;
			}

			[MethodImpl((MethodImplOptions)256)]
			public void RemoveCallback(StringReference name, Action callback)
			{
				RemoveCallback(IndexOfRequired(name), callback);
			}

			public int RemoveCallbacks(StringReference name, Action callback)
			{
				int num = 0;
				int num2 = -1;
				while (true)
				{
					num2 = IndexOf(name, num2 + 1);
					if (num2 < 0)
					{
						break;
					}
					num++;
					RemoveCallback(num2, callback);
				}
				return num;
			}

			public void SetCallback(int index, Action callback)
			{
				_Events[index].callback = callback;
				Version++;
			}

			[MethodImpl((MethodImplOptions)256)]
			public void SetCallback(StringReference name, Action callback)
			{
				SetCallback(IndexOfRequired(name), callback);
			}

			public int SetCallbacks(StringReference name, Action callback)
			{
				int num = 0;
				int num2 = -1;
				while (true)
				{
					num2 = IndexOf(name, num2 + 1);
					if (num2 < 0)
					{
						break;
					}
					num++;
					SetCallback(num2, callback);
				}
				return num;
			}

			public int SetNormalizedTime(int index, float normalizedTime)
			{
				AnimancerEvent[] events = _Events;
				AnimancerEvent animancerEvent = events[index];
				if (animancerEvent.normalizedTime == normalizedTime)
				{
					return index;
				}
				int i = index;
				if (animancerEvent.normalizedTime < normalizedTime)
				{
					for (; i < Count - 1 && !(events[i + 1].normalizedTime >= normalizedTime); i++)
					{
					}
				}
				else
				{
					while (i > 0 && !(events[i - 1].normalizedTime <= normalizedTime))
					{
						i--;
					}
				}
				if (index != i)
				{
					StringReference name = GetName(index);
					Remove(index);
					index = i;
					Insert(index);
					if (!name.IsNullOrEmpty())
					{
						SetName(index, name);
					}
				}
				animancerEvent.normalizedTime = normalizedTime;
				events[index] = animancerEvent;
				Version++;
				return index;
			}

			[MethodImpl((MethodImplOptions)256)]
			public int SetNormalizedTime(StringReference name, float normalizedTime)
			{
				return SetNormalizedTime(IndexOfRequired(name), normalizedTime);
			}

			[MethodImpl((MethodImplOptions)256)]
			public int SetNormalizedTime(AnimancerEvent animancerEvent, float normalizedTime)
			{
				return SetNormalizedTime(IndexOfRequired(animancerEvent), normalizedTime);
			}

			private int Insert(float normalizedTime)
			{
				int num = Count;
				AnimancerEvent[] events = _Events;
				while (num > 0 && events[num - 1].normalizedTime > normalizedTime)
				{
					num--;
				}
				Insert(num);
				return num;
			}

			private int Insert(int indexHint, float normalizedTime)
			{
				if (Count == 0)
				{
					Count = 0;
				}
				else
				{
					if (indexHint >= Count)
					{
						indexHint = Count - 1;
					}
					AnimancerEvent[] events = _Events;
					if (events[indexHint].normalizedTime > normalizedTime)
					{
						while (indexHint > 0 && events[indexHint - 1].normalizedTime > normalizedTime)
						{
							indexHint--;
						}
					}
					else
					{
						while (indexHint < Count && events[indexHint].normalizedTime <= normalizedTime)
						{
							indexHint++;
						}
					}
				}
				Insert(indexHint);
				return indexHint;
			}

			private void Insert(int index)
			{
				int num = _Events.Length;
				if (Count == num)
				{
					if (num == 0)
					{
						num = 4;
						_Events = new AnimancerEvent[4];
					}
					else
					{
						num *= 2;
						if (num < 4)
						{
							num = 4;
						}
						AnimancerEvent[] array = new AnimancerEvent[num];
						Array.Copy(_Events, 0, array, 0, index);
						if (Count > index)
						{
							Array.Copy(_Events, index, array, index + 1, Count - index);
						}
						_Events = array;
					}
				}
				else if (Count > index)
				{
					Array.Copy(_Events, index, _Events, index + 1, Count - index);
				}
				if (_Names.Length != 0)
				{
					if (_Names.Length < num)
					{
						StringReference[] array2 = new StringReference[num];
						Array.Copy(_Names, 0, array2, 0, Math.Min(_Names.Length, index));
						if (index <= Count && index < _Names.Length)
						{
							Array.Copy(_Names, index, array2, index + 1, Count - index);
						}
						_Names = array2;
					}
					else
					{
						if (Count > index)
						{
							Array.Copy(_Names, index, _Names, index + 1, Count - index);
						}
						_Names[index] = null;
					}
				}
				Count++;
				Version++;
			}

			public void Remove(int index)
			{
				Count--;
				if (index < Count)
				{
					Array.Copy(_Events, index + 1, _Events, index, Count - index);
					if (_Names.Length != 0)
					{
						int num = Mathf.Min(Count + 1, _Names.Length);
						if (index + 1 < num)
						{
							Array.Copy(_Names, index + 1, _Names, index, num - index - 1);
						}
						_Names[num - 1] = null;
					}
				}
				else if ((uint)_Names.Length > (uint)index)
				{
					_Names[index] = null;
				}
				_Events[Count] = default;
				Version++;
			}

			public bool Remove(StringReference name)
			{
				int num = IndexOf(name);
				if (num < 0)
				{
					return false;
				}
				Remove(num);
				return true;
			}

			public bool Remove(AnimancerEvent animancerEvent)
			{
				int num = IndexOf(animancerEvent);
				if (num < 0)
				{
					return false;
				}
				Remove(num);
				return true;
			}

			public void Clear()
			{
				Array.Clear(_Names, 0, _Names.Length);
				Array.Clear(_Events, 0, Count);
				Count = 0;
				Version++;
				_EndEvent = new AnimancerEvent(float.NaN, null);
			}

			[MethodImpl((MethodImplOptions)256)]
			public Sequence Clone()
			{
				return new Sequence(this);
			}

			[MethodImpl((MethodImplOptions)256)]
			public Sequence Clone(CloneContext context)
			{
				return new Sequence(this);
			}

			public void CopyFrom(Sequence copyFrom)
			{
				if (copyFrom == null)
				{
					Array.Clear(_Names, 0, _Names.Length);
					Array.Clear(_Events, 0, Count);
					Count = 0;
					Capacity = 0;
					_EndEvent = default;
					return;
				}
				CopyNamesFrom(copyFrom._Names, copyFrom.Count);
				int count = copyFrom.Count;
				if (Count > count)
				{
					Array.Clear(_Events, Count, count - Count);
				}
				else if (_Events.Length < count)
				{
					Capacity = count;
				}
				Count = count;
				Array.Copy(copyFrom._Events, 0, _Events, 0, count);
				_EndEvent = copyFrom._EndEvent;
			}

			private void CopyNamesFrom(StringReference[] copyFrom, int maxCount)
			{
				if (_Names.Length == 0)
				{
					if (copyFrom.Length != 0)
					{
						maxCount = Math.Min(copyFrom.Length, maxCount);
						_Names = new StringReference[copyFrom.Length];
						Array.Copy(copyFrom, _Names, maxCount);
					}
					return;
				}
				if (copyFrom.Length == 0)
				{
					Array.Clear(_Names, 0, _Names.Length);
					return;
				}
				maxCount = Math.Min(copyFrom.Length, maxCount);
				if (_Names.Length >= maxCount)
				{
					Array.Copy(copyFrom, _Names, maxCount);
					Array.Clear(_Names, maxCount, _Names.Length - maxCount);
				}
				else
				{
					_Names = new StringReference[copyFrom.Length];
					Array.Copy(copyFrom, _Names, maxCount);
				}
			}

			public void AddAllEvents(AnimationClip animation)
			{
				if (animation == null)
				{
					return;
				}
				float length = animation.length;
				AnimationEvent[] events = animation.events;
				if (events.Length != 0)
				{
					int num = Count + events.Length;
					if (Capacity < num)
					{
						Capacity = Mathf.Max(Mathf.NextPowerOfTwo(num), 4);
					}
					if (_Names.Length < Capacity)
					{
						Array.Resize(ref _Names, Capacity);
					}
					int num2 = -1;
					foreach (AnimationEvent animationEvent in events)
					{
						num2 = Add(num2 + 1, new AnimancerEvent(animationEvent.time / length, InvokeBoundCallback));
						_Names[num2] = animationEvent.functionName;
					}
				}
			}

			public void CopyTo(AnimancerEvent[] array, int index)
			{
				Array.Copy(_Events, 0, array, index, Count);
			}

			public bool ContentsAreEqual(Sequence other)
			{
				if (other == null || _EndEvent != other._EndEvent)
				{
					return false;
				}
				if (Count != other.Count)
				{
					return false;
				}
				for (int num = Count - 1; num >= 0; num--)
				{
					if (this[num] != other[num])
					{
						return false;
					}
				}
				return true;
			}

			[Conditional("UNITY_ASSERTIONS")]
			public void AssertNormalizedTimes(AnimancerState state)
			{
				if (Count == 0 || (_Events[0].normalizedTime >= 0f && _Events[Count - 1].normalizedTime < 1f))
				{
					return;
				}
				throw new ArgumentOutOfRangeException("normalizedTime", "Events on looping animations are triggered every loop and must be" + string.Format(" within the range of 0 <= {0} < 1.\n{1}\n{2}", "normalizedTime", state, DeepToString()));
			}

			[Conditional("UNITY_ASSERTIONS")]
			public void AssertNormalizedTimes(AnimancerState state, bool isLooping)
			{
			}
		}

		public interface IParameter
		{
			object Value { get; set; }
		}

		public abstract class Parameter<T> : IParameter, IInvokable, IPolymorphic
		{
			[SerializeField]
			private T _Value;

			public virtual T Value
			{
				get
				{
					return _Value;
				}
				set
				{
					_Value = value;
				}
			}

			object IParameter.Value
			{
				get
				{
					return _Value;
				}
				set
				{
					_Value = (T)value;
				}
			}

			public virtual void Invoke()
			{
				CurrentParameter = _Value;
				Current.InvokeBoundCallback();
			}
		}

		public abstract class ParameterBoxed<T> : Parameter<T>, IParameter where T : struct
		{
			private object _Boxed;

			public override T Value
			{
				get
				{
					return base.Value;
				}
				set
				{
					base.Value = value;
					_Boxed = null;
				}
			}

			object IParameter.Value
			{
				get
				{
					return Value;
				}
				set
				{
					Value = (T)value;
				}
			}

			public override void Invoke()
			{
				CurrentParameter = _Boxed ?? (_Boxed = base.Value);
				Current.InvokeBoundCallback();
			}
		}

		[Serializable]
		public class ParameterObject : Parameter<UnityEngine.Object>
		{
		}

		[Serializable]
		public class ParameterString : Parameter<string>
		{
		}

		[Serializable]
		public class ParameterBool : ParameterBoxed<bool>
		{
		}

		[Serializable]
		public class ParameterDouble : ParameterBoxed<double>
		{
		}

		[Serializable]
		public class ParameterFloat : ParameterBoxed<float>
		{
		}

		[Serializable]
		public class ParameterInt : ParameterBoxed<int>
		{
		}

		[Serializable]
		public class ParameterLong : ParameterBoxed<long>
		{
		}

		public float normalizedTime;

		public Action callback;

		public const float AlmostOne = MathF.PI * 113f / 355f;

		public static readonly StringReference EndEventName = StringReference.Unique("EndEvent");

		public static readonly Action DummyCallback = Dummy;

		public static readonly Action InvokeBoundCallback = InvokeCurrentBoundCallback;

		private static readonly List<Invocation> InvocationQueue = new List<Invocation>();

		public static Invocation Current
		{
			[MethodImpl((MethodImplOptions)256)]
			get
			{
				return Invocation.Current;
			}
		}

		public static object CurrentParameter { get; private set; }

		private static void Dummy()
		{
		}

		public static bool IsNullOrDummy(Action callback)
		{
			if (callback != null)
			{
				return callback == DummyCallback;
			}
			return true;
		}

		public AnimancerEvent(float normalizedTime, Action callback)
		{
			this.normalizedTime = normalizedTime;
			this.callback = callback;
		}

		public override readonly string ToString()
		{
			StringBuilder stringBuilder = StringBuilderPool.Instance.Acquire();
			stringBuilder.Append("AnimancerEvent(");
			AppendDetails(stringBuilder);
			stringBuilder.Append(')');
			return stringBuilder.ReleaseToString();
		}

		public readonly void AppendDetails(StringBuilder text)
		{
			text.Append("NormalizedTime: ").Append(normalizedTime).Append(", Callback: ")
				.AppendDelegate(callback);
		}

		private static void InvokeCurrentBoundCallback()
		{
			Current.InvokeBoundCallback();
		}

		public static T GetCurrentParameter<T>()
		{
			return ConvertableUtilities.ConvertOrThrow<T>(CurrentParameter);
		}

		public static Action Parametize<T>(Action<T> callback)
		{
			return () =>
			{
				callback(GetCurrentParameter<T>());
			};
		}

		public static Action Parametize(Action<string> callback)
		{
			return () =>
			{
				callback(CurrentParameter?.ToString());
			};
		}

		[Conditional("UNITY_ASSERTIONS")]
		public static void AssertContainsParameter<T>(Action callback)
		{
			if (!ContainsParameterInvoke<T>(callback))
			{
				UnityEngine.Debug.LogWarning("Adding parametized callback will do nothing because the existing callback doesn't contain a " + typeof(T).GetNameCS() + " parameter.\n• Existing Callback: " + callback.ToStringDetailed());
			}
		}

		private static bool ContainsParameterInvoke<T>(Action callback)
		{
			if (callback == null)
			{
				return false;
			}
			if (IsParameterInvoke<T>(callback))
			{
				return true;
			}
			Delegate[] invocationList = AnimancerReflection.GetInvocationList(callback);
			if (invocationList.Length == 1 && (object)invocationList[0] == callback)
			{
				return false;
			}
			for (int i = 0; i < invocationList.Length; i++)
			{
				if (IsParameterInvoke<T>(invocationList[i]))
				{
					return true;
				}
			}
			return false;
		}

		private static bool IsParameterInvoke<T>(Delegate callback)
		{
			if (callback.Target is IParameter parameter && callback.Method.Name == "Invoke")
			{
				return typeof(T).IsAssignableFrom(parameter.Value.GetType());
			}
			return false;
		}

		[MethodImpl((MethodImplOptions)256)]
		public readonly void DelayInvoke(StringReference eventName, AnimancerState state)
		{
			Invoker.Add(new Invocation(this, eventName, state));
		}

		[Conditional("UNITY_ASSERTIONS")]
		public static void AssertEventPlayMismatch(AnimancerGraph playing)
		{
		}

		public static float GetFadeOutDuration()
		{
			return GetFadeOutDuration(Current.State, AnimancerGraph.DefaultFadeDuration);
		}

		public static float GetFadeOutDuration(float minDuration)
		{
			return GetFadeOutDuration(Current.State, minDuration);
		}

		public static float GetFadeOutDuration(AnimancerState state, float minDuration)
		{
			if (state == null)
			{
				return minDuration;
			}
			float time = state.Time;
			float effectiveSpeed = state.EffectiveSpeed;
			if (effectiveSpeed == 0f)
			{
				return minDuration;
			}
			if (state.IsLooping)
			{
				float num = time - effectiveSpeed * Time.deltaTime;
				float num2 = 1f / state.Length;
				if (Math.Floor(time * num2) != Math.Floor(num * num2))
				{
					return minDuration;
				}
			}
			float val = ((!(effectiveSpeed > 0f)) ? (time / (0f - effectiveSpeed)) : ((state.Length - time) / effectiveSpeed));
			return Math.Max(minDuration, val);
		}

		public static bool operator ==(AnimancerEvent a, AnimancerEvent b)
		{
			return a.Equals(b);
		}

		public static bool operator !=(AnimancerEvent a, AnimancerEvent b)
		{
			return !a.Equals(b);
		}

		public readonly bool Equals(AnimancerEvent other)
		{
			if (callback == other.callback)
			{
				return normalizedTime.IsEqualOrBothNaN(other.normalizedTime);
			}
			return false;
		}

		public override readonly bool Equals(object obj)
		{
			if (obj is AnimancerEvent other)
			{
				return Equals(other);
			}
			return false;
		}

		public override readonly int GetHashCode()
		{
			float num = normalizedTime;
			return AnimancerUtilities.Hash(-78069441, num.GetHashCode(), callback.SafeGetHashCode());
		}
	}
}
