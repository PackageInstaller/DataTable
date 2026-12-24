namespace VGame.AutoTest
{
	internal sealed class ReplayCursor
	{
		private const float MAX_EVENT_GAP = 3f;

		private List<RecordedEvent> _events;

		private float[] _effectiveDelays;

		private int _index;

		private float _totalScheduledDuration;

		public int Index => _index;

		public int Count
		{
			get
			{
				if (_events == null)
				{
					return 0;
				}
				return _events.Count;
			}
		}

		public bool AtEnd => _index >= Count;

		public float TotalScheduledDuration => _totalScheduledDuration;

		public bool FormatMixed { get; private set; }

		public RecordedEvent Current
		{
			get
			{
				if (_events == null || _index < 0 || _index >= _events.Count)
				{
					return null;
				}
				return _events[_index];
			}
		}

		public event Action<int, int, string> OnMoved;

		public void Load(List<RecordedEvent> events)
		{
			_events = events;
			_index = 0;
			BuildEffectiveDelays();
		}

		public void Reset()
		{
			_index = 0;
		}

		public void AdvancePlayed(string why)
		{
			Move(_index + 1, why);
		}

		public void AdvanceSkipped(string why)
		{
			Move(_index + 1, why);
		}

		public void JumpTo(int index, string why)
		{
			Move(Mathf.Clamp(index, 0, Count), why);
		}

		public RecordedEvent Peek(int offset)
		{
			if (_events == null)
			{
				return null;
			}
			int num = _index + offset;
			if (num < 0 || num >= _events.Count)
			{
				return null;
			}
			return _events[num];
		}

		public float DelayAt(int idx)
		{
			if (_effectiveDelays == null || idx < 0 || idx >= _effectiveDelays.Length)
			{
				return 0f;
			}
			return _effectiveDelays[idx];
		}

		private void Move(int to, string why)
		{
			if (to != _index)
			{
				int index = _index;
				_index = to;
				OnMoved?.Invoke(index, to, why);
			}
		}

		private void BuildEffectiveDelays()
		{
			_totalScheduledDuration = 0f;
			FormatMixed = false;
			if (_events == null || _events.Count == 0)
			{
				_effectiveDelays = null;
				return;
			}
			bool flag = false;
			bool flag2 = true;
			for (int i = 0; i < _events.Count; i++)
			{
				bool flag3 = _events[i] != null && _events[i].Delay.HasValue;
				flag |= flag3;
				flag2 &= flag3;
			}
			if (flag && !flag2)
			{
				FormatMixed = true;
			}
			_effectiveDelays = new float[_events.Count];
			float num = 0f;
			string text = null;
			for (int j = 0; j < _events.Count; j++)
			{
				RecordedEvent recordedEvent = _events[j];
				float num2;
				if (flag)
				{
					num2 = ((recordedEvent != null && recordedEvent.Delay.HasValue) ? recordedEvent.Delay.Value : 0f);
				}
				else
				{
					float num3 = recordedEvent?.Timestamp ?? num;
					num2 = ((j == 0) ? num3 : (num3 - num));
					if (num3 > num)
					{
						num = num3;
					}
				}
				if (num2 < 0f)
				{
					num2 = 0f;
				}
				string text2 = PanelKey(recordedEvent);
				bool num4 = text2 != null && text2 != text;
				if (text2 != null)
				{
					text = text2;
				}
				if (!num4 && (recordedEvent == null || !recordedEvent.IsUiWait) && num2 > 3f && num2 <= 8f)
				{
					num2 = 3f;
				}
				_effectiveDelays[j] = num2;
				_totalScheduledDuration += num2;
			}
		}

		private static string PanelKey(RecordedEvent evt)
		{
			if (evt?.Payload == null || !evt.Payload.TryGetValue("target", out var value))
			{
				return null;
			}
			string text = value as string;
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			string[] array = text.Split('/');
			for (int num = array.Length - 1; num >= 0; num--)
			{
				string text2 = array[num];
				if (!(text2 == "Panel") && !text2.StartsWith("Panel_", StringComparison.Ordinal) && text2.IndexOf("Panel", StringComparison.Ordinal) >= 0)
				{
					return text2;
				}
			}
			return null;
		}
	}
}
