namespace VGame.AutoTest
{
	internal sealed class ExpectVerifier
	{
		private ExpectSpec _spec;

		private float _openedAt;

		private bool _prepared;

		private bool _open;

		private readonly Dictionary<string, string> _textBaseline = new Dictionary<string, string>();

		private readonly Dictionary<string, int> _countBaseline = new Dictionary<string, int>();

		private readonly Dictionary<string, bool> _visibleBaseline = new Dictionary<string, bool>();

		private string _sceneBaseline;

		private int _globalUiBaseline;

		private readonly HashSet<string> _firedEvents = new HashSet<string>();

		private bool _tapAttached;

		private bool _anySubjectResolved;

		public string LastReason { get; private set; }

		public bool IsOpen => _open;

		public bool IsPrepared => _prepared;

		public bool RequiresBusinessEvidence
		{
			get
			{
				if (_spec != null)
				{
					return _spec.HasEventObservation();
				}
				return false;
			}
		}

		public Func<int> GlobalUiFingerprint { get; set; }

		public float? WindowOverride { get; set; }

		private float Window => WindowOverride ?? _spec?.Window ?? 0f;

		public bool PrepareAttempt(RecordedEvent evt)
		{
			Close();
			_spec = evt?.Expect;
			if (_spec == null || !_spec.HasObservations)
			{
				_spec = null;
				return false;
			}
			_anySubjectResolved = false;
			LastReason = null;
			_sceneBaseline = SceneManager.GetActiveScene().name;
			for (int i = 0; i < _spec.Observations.Count; i++)
			{
				ObservationSpec observationSpec = _spec.Observations[i];
				if (observationSpec == null || string.IsNullOrEmpty(observationSpec.Kind))
				{
					continue;
				}
				switch (observationSpec.Kind)
				{
				case "text":
					if (!string.IsNullOrEmpty(observationSpec.Id) && !_textBaseline.ContainsKey(observationSpec.Id))
					{
						_textBaseline[observationSpec.Id] = UiProbe.ReadText(observationSpec.Id);
					}
					break;
				case "count":
					if (!string.IsNullOrEmpty(observationSpec.Id) && !_countBaseline.ContainsKey(observationSpec.Id))
					{
						_countBaseline[observationSpec.Id] = UiProbe.ChildCount(observationSpec.Id);
					}
					break;
				case "node":
					if (!string.IsNullOrEmpty(observationSpec.Id) && !_visibleBaseline.ContainsKey(observationSpec.Id))
					{
						_visibleBaseline[observationSpec.Id] = UiProbe.IsVisible(observationSpec.Id);
					}
					break;
				case "ui":
					_globalUiBaseline = ((GlobalUiFingerprint != null) ? GlobalUiFingerprint() : 0);
					break;
				case "evt":
					if (!AutoTestEventTap.IsAvailable)
					{
						LastReason = "business-event hook unavailable";
						AbortAttempt();
						return false;
					}
					AttachTap();
					break;
				}
			}
			_prepared = true;
			return true;
		}

		public void CommitAttempt(float gameTime)
		{
			if (_prepared)
			{
				_openedAt = gameTime;
				_open = true;
				_prepared = false;
			}
		}

		public void AbortAttempt()
		{
			Close();
		}

		public VerifyOutcome Poll(float gameTime)
		{
			if (!_open || _spec == null)
			{
				return VerifyOutcome.Pending;
			}
			bool flag = gameTime - _openedAt >= Window;
			int num = 0;
			int num2 = 0;
			string text = null;
			HashSet<string> hashSet = new HashSet<string>();
			for (int i = 0; i < _spec.Observations.Count; i++)
			{
				ObservationSpec observationSpec = _spec.Observations[i];
				if (observationSpec == null)
				{
					continue;
				}
				bool flag2 = Evaluate(observationSpec, out var resolvable);
				if (resolvable)
				{
					num2++;
					_anySubjectResolved = true;
				}
				if (observationSpec.Kind == "evt" && !string.IsNullOrEmpty(observationSpec.Id))
				{
					hashSet.Add(observationSpec.Id);
				}
				if (flag2)
				{
					num++;
					if (text == null)
					{
						text = Describe(observationSpec);
					}
				}
			}
			bool flag3 = hashSet.Count > 0;
			int num3 = 0;
			foreach (string item in hashSet)
			{
				if (_firedEvents.Contains(item))
				{
					num3++;
				}
			}
			bool flag4 = (_spec.Mode == "all") & flag3;
			if (flag3 && (flag4 ? (num3 == hashSet.Count) : (num3 > 0)))
			{
				if (!flag4 || (num2 > 0 && num >= num2))
				{
					LastReason = (flag4 ? $"all {num} expectation(s) met" : ("business event fired: " + text));
					return VerifyOutcome.Satisfied;
				}
			}
			else if (!flag3 && num > 0)
			{
				LastReason = text;
				return VerifyOutcome.Satisfied;
			}
			if (!flag)
			{
				return VerifyOutcome.Pending;
			}
			if (flag3)
			{
				string arg = (flag4 ? ("all business events: " + string.Join(", ", hashSet)) : ("any business event: " + string.Join(", ", hashSet)));
				LastReason = $"business event expectation not met within {Window:F1}s ({arg})";
				return VerifyOutcome.Timeout;
			}
			if (!_anySubjectResolved)
			{
				LastReason = "none of the recorded subjects exist in this build (UI changed?)";
				return VerifyOutcome.Inconclusive;
			}
			LastReason = $"no expectation met within {Window:F1}s ({DescribeAll()})";
			return VerifyOutcome.Timeout;
		}

		public void Close()
		{
			DetachTap();
			_spec = null;
			_prepared = false;
			_open = false;
			_textBaseline.Clear();
			_countBaseline.Clear();
			_visibleBaseline.Clear();
			_firedEvents.Clear();
			_sceneBaseline = null;
			_globalUiBaseline = 0;
			_anySubjectResolved = false;
		}

		private bool Evaluate(ObservationSpec obs, out bool resolvable)
		{
			resolvable = false;
			if (string.IsNullOrEmpty(obs.Kind))
			{
				return false;
			}
			switch (obs.Kind)
			{
			case "evt":
				resolvable = true;
				if (!string.IsNullOrEmpty(obs.Id))
				{
					return _firedEvents.Contains(obs.Id);
				}
				return false;
			case "scene":
				resolvable = true;
				return SceneManager.GetActiveScene().name != _sceneBaseline;
			case "node":
			{
				if (string.IsNullOrEmpty(obs.Id))
				{
					return false;
				}
				bool flag = UiProbe.IsVisible(obs.Id);
				if (!(resolvable = _visibleBaseline.TryGetValue(obs.Id, out var value)))
				{
					return false;
				}
				if (obs.Op == "appear")
				{
					return !value & flag;
				}
				if (obs.Op == "disappear")
				{
					if (value)
					{
						return !flag;
					}
					return false;
				}
				return value != flag;
			}
			case "text":
			{
				if (string.IsNullOrEmpty(obs.Id))
				{
					return false;
				}
				string text = UiProbe.ReadText(obs.Id);
				resolvable = text != null;
				if (text == null)
				{
					return false;
				}
				if (obs.Op == "eq")
				{
					return string.Equals(text, obs.Value, StringComparison.Ordinal);
				}
				_textBaseline.TryGetValue(obs.Id, out var value2);
				return !string.Equals(text, value2, StringComparison.Ordinal);
			}
			case "count":
			{
				if (string.IsNullOrEmpty(obs.Id))
				{
					return false;
				}
				int num = UiProbe.ChildCount(obs.Id);
				resolvable = num >= 0;
				if (num < 0)
				{
					return false;
				}
				_countBaseline.TryGetValue(obs.Id, out var value3);
				if (obs.Op == "delta" && int.TryParse(obs.Value, out var result))
				{
					return num - value3 == result;
				}
				return num != value3;
			}
			case "ui":
				if (GlobalUiFingerprint == null)
				{
					return false;
				}
				resolvable = true;
				return GlobalUiFingerprint() != _globalUiBaseline;
			default:
				return false;
			}
		}

		private void AttachTap()
		{
			if (!_tapAttached)
			{
				AutoTestEventTap.Acquire(this);
				AutoTestEventTap.OnEvent += OnBusinessEvent;
				_tapAttached = true;
			}
		}

		private void DetachTap()
		{
			if (_tapAttached)
			{
				AutoTestEventTap.OnEvent -= OnBusinessEvent;
				AutoTestEventTap.Release(this);
				_tapAttached = false;
			}
		}

		private void OnBusinessEvent(string typeName, string channel)
		{
			if (!string.IsNullOrEmpty(typeName))
			{
				_firedEvents.Add(typeName);
			}
		}

		private static string Describe(ObservationSpec obs)
		{
			return obs.Kind + ":" + (obs.Id ?? "-") + " " + (obs.Op ?? "-");
		}

		private string DescribeAll()
		{
			if (_spec?.Observations == null)
			{
				return "no observations";
			}
			List<string> list = new List<string>(_spec.Observations.Count);
			for (int i = 0; i < _spec.Observations.Count; i++)
			{
				if (_spec.Observations[i] != null)
				{
					list.Add(Describe(_spec.Observations[i]));
				}
			}
			return string.Join(", ", list);
		}
	}
}
