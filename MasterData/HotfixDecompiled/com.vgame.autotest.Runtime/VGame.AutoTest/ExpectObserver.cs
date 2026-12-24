namespace VGame.AutoTest
{
	internal sealed class ExpectObserver
	{
		private sealed class Pending
		{
			public RecordedEvent Event;

			public string TargetPath;

			public string ScopePath;

			public Transform Scope;

			public float ArmedAt;

			public int ArmedFrame;

			public bool EarlySampled;

			public string SceneAtArm;

			public bool ScopeTooLarge;

			public Dictionary<string, NodeState> Baseline;

			public int BaselineHash;

			public HashSet<string> FiredEvents = new HashSet<string>();

			public List<ObservationSpec> Found = new List<ObservationSpec>();
		}

		private struct NodeState
		{
			public bool Visible;

			public int ChildCount;

			public string Text;
		}

		private struct ClickRun
		{
			public int Count;

			public float LastAt;
		}

		private const float WINDOW_S = 1.2f;

		private const int EARLY_SAMPLE_FRAMES = 2;

		private const float MIN_OBSERVE_S = 0.2f;

		private const int MAX_IN_FLIGHT = 4;

		private const int MAX_SNAPSHOT_NODES = 400;

		private const int MAX_OBSERVATIONS = 3;

		private readonly List<Pending> _inFlight = new List<Pending>(4);

		private bool _tapAttached;

		private readonly Dictionary<string, ClickRun> _recentClicks = new Dictionary<string, ClickRun>(16);

		public void ArmForEvent(RecordedEvent rec, GameObject target, string targetPath, float now)
		{
			if (rec == null || target == null)
			{
				return;
			}
			TagIfLikelyNoise(rec, target, targetPath, now);
			CloseOlderObservations(now);
			if (_inFlight.Count >= 4)
			{
				return;
			}
			for (int i = 0; i < _inFlight.Count; i++)
			{
				if (_inFlight[i].TargetPath == targetPath)
				{
					return;
				}
			}
			Transform transform = UiProbe.FindPanelScope(target);
			if (!(transform == null))
			{
				Pending pending = new Pending
				{
					Event = rec,
					TargetPath = targetPath,
					Scope = transform,
					ScopePath = UiProbe.PathOf(transform),
					ArmedAt = now,
					ArmedFrame = Time.frameCount,
					SceneAtArm = SceneManager.GetActiveScene().name
				};
				pending.Baseline = SnapshotScope(transform, out var tooLarge, out var hash);
				pending.ScopeTooLarge = tooLarge;
				pending.BaselineHash = hash;
				AttachTap();
				_inFlight.Add(pending);
			}
		}

		private void CloseOlderObservations(float now)
		{
			for (int num = _inFlight.Count - 1; num >= 0; num--)
			{
				Pending pending = _inFlight[num];
				if (!(now - pending.ArmedAt < 0.2f) && Time.frameCount - pending.ArmedFrame >= 2)
				{
					if (pending.Scope != null)
					{
						Compare(pending);
					}
					Finish(pending, num);
				}
			}
		}

		private void TagIfLikelyNoise(RecordedEvent rec, GameObject target, string targetPath, float now)
		{
			if (string.IsNullOrEmpty(targetPath))
			{
				return;
			}
			if (UiProbe.HasOwnPointerHandler(target))
			{
				_recentClicks.Remove(targetPath);
				return;
			}
			if (!_recentClicks.TryGetValue(targetPath, out var value))
			{
				value = default;
			}
			if (now - value.LastAt > 8f)
			{
				value.Count = 0;
			}
			value.Count++;
			value.LastAt = now;
			_recentClicks[targetPath] = value;
			if (value.Count >= 3)
			{
				if (rec.Tags == null)
				{
					rec.Tags = new List<string>(1);
				}
				if (!rec.Tags.Contains("likely-noise"))
				{
					rec.Tags.Add("likely-noise");
					AutoTestLog.Info($"Flagged likely-noise click ({value.Count} taps on a handler-less " + $"target within {8f:F0}s): {targetPath}");
				}
			}
		}

		public void Tick(float now)
		{
			if (_inFlight.Count == 0)
			{
				return;
			}
			for (int num = _inFlight.Count - 1; num >= 0; num--)
			{
				Pending pending = _inFlight[num];
				if (pending.Scope == null)
				{
					AddObservation(pending, new ObservationSpec
					{
						Kind = "node",
						Id = pending.ScopePath,
						Op = "disappear",
						Weight = 2
					});
					Finish(pending, num);
					continue;
				}
				bool flag = now - pending.ArmedAt >= 1.2f;
				if (SceneManager.GetActiveScene().name != pending.SceneAtArm)
				{
					Compare(pending);
					Finish(pending, num);
					continue;
				}
				if (!pending.EarlySampled && Time.frameCount - pending.ArmedFrame >= 2)
				{
					pending.EarlySampled = true;
					if (Compare(pending))
					{
						Finish(pending, num);
						continue;
					}
				}
				if (flag)
				{
					Compare(pending);
					Finish(pending, num);
				}
			}
			if (_inFlight.Count == 0)
			{
				DetachTap();
			}
		}

		public void FlushAll()
		{
			for (int num = _inFlight.Count - 1; num >= 0; num--)
			{
				Pending pending = _inFlight[num];
				if (pending.Scope != null)
				{
					Compare(pending);
				}
				Finish(pending, num);
			}
			DetachTap();
		}

		public void Reset()
		{
			_inFlight.Clear();
			_recentClicks.Clear();
			DetachTap();
		}

		private bool Compare(Pending p)
		{
			if (SceneManager.GetActiveScene().name != p.SceneAtArm)
			{
				AddObservation(p, new ObservationSpec
				{
					Kind = "scene",
					Op = "changed",
					Weight = 2
				});
				return true;
			}
			if (p.ScopeTooLarge || p.Baseline == null)
			{
				if (HashScope(p.Scope) != p.BaselineHash)
				{
					AddObservation(p, new ObservationSpec
					{
						Kind = "count",
						Id = p.ScopePath,
						Op = "changed",
						Weight = 1
					});
				}
				return false;
			}
			Dictionary<string, NodeState> dictionary = SnapshotScope(p.Scope, out var _, out var _);
			foreach (KeyValuePair<string, NodeState> item in dictionary)
			{
				if (!p.Baseline.TryGetValue(item.Key, out var value))
				{
					if (item.Value.Visible)
					{
						AddObservation(p, new ObservationSpec
						{
							Kind = "node",
							Id = item.Key,
							Op = "appear",
							Weight = 2
						});
					}
					continue;
				}
				if (value.Visible != item.Value.Visible)
				{
					AddObservation(p, new ObservationSpec
					{
						Kind = "node",
						Id = item.Key,
						Op = (item.Value.Visible ? "appear" : "disappear"),
						Weight = 2
					});
				}
				if (value.ChildCount != item.Value.ChildCount)
				{
					AddObservation(p, new ObservationSpec
					{
						Kind = "count",
						Id = item.Key,
						Op = "delta",
						Value = (item.Value.ChildCount - value.ChildCount).ToString(),
						Weight = 1
					});
				}
				if (!string.Equals(value.Text, item.Value.Text, StringComparison.Ordinal))
				{
					AddObservation(p, new ObservationSpec
					{
						Kind = "text",
						Id = item.Key,
						Op = "changed",
						Weight = 1
					});
				}
			}
			foreach (KeyValuePair<string, NodeState> item2 in p.Baseline)
			{
				if (!dictionary.ContainsKey(item2.Key) && item2.Value.Visible)
				{
					AddObservation(p, new ObservationSpec
					{
						Kind = "node",
						Id = item2.Key,
						Op = "disappear",
						Weight = 2
					});
				}
			}
			return false;
		}

		private void Finish(Pending p, int index)
		{
			_inFlight.RemoveAt(index);
			foreach (string firedEvent in p.FiredEvents)
			{
				AddObservation(p, new ObservationSpec
				{
					Kind = "evt",
					Id = firedEvent,
					Op = "fired",
					Weight = 3
				});
			}
			if (p.Found.Count != 0)
			{
				p.Found.Sort((ObservationSpec a, ObservationSpec b) => b.Weight.CompareTo(a.Weight));
				if (p.Found.Count > 3)
				{
					p.Found.RemoveRange(3, p.Found.Count - 3);
				}
				p.Event.Expect = new ExpectSpec
				{
					Mode = "any",
					Window = 1.2f,
					Observations = p.Found
				};
			}
		}

		private static void AddObservation(Pending p, ObservationSpec obs)
		{
			if (obs == null || string.IsNullOrEmpty(obs.Kind))
			{
				return;
			}
			for (int i = 0; i < p.Found.Count; i++)
			{
				ObservationSpec observationSpec = p.Found[i];
				if (observationSpec.Kind == obs.Kind && observationSpec.Id == obs.Id && observationSpec.Op == obs.Op)
				{
					return;
				}
			}
			p.Found.Add(obs);
		}

		private static Dictionary<string, NodeState> SnapshotScope(Transform scope, out bool tooLarge, out int hash)
		{
			tooLarge = false;
			hash = 17;
			if (scope == null)
			{
				return null;
			}
			Transform[] componentsInChildren = scope.GetComponentsInChildren<Transform>(includeInactive: true);
			if (componentsInChildren.Length > 400)
			{
				tooLarge = true;
				hash = HashScope(scope);
				return null;
			}
			Dictionary<string, NodeState> dictionary = new Dictionary<string, NodeState>(componentsInChildren.Length);
			foreach (Transform transform in componentsInChildren)
			{
				if (!(transform == null))
				{
					string text = UiProbe.PathOf(transform);
					if (text != null && !dictionary.ContainsKey(text))
					{
						NodeState nodeState = (dictionary[text] = new NodeState
						{
							Visible = transform.gameObject.activeInHierarchy,
							ChildCount = transform.childCount,
							Text = UiProbe.ReadTextOf(transform.gameObject)
						});
						hash = hash * 31 + (nodeState.Visible ? 1 : 0);
						hash = hash * 31 + nodeState.ChildCount;
					}
				}
			}
			return dictionary;
		}

		private static int HashScope(Transform scope)
		{
			int num = 17;
			if (scope == null)
			{
				return num;
			}
			Transform[] componentsInChildren = scope.GetComponentsInChildren<Transform>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				if (!(componentsInChildren[i] == null))
				{
					num = num * 31 + (componentsInChildren[i].gameObject.activeInHierarchy ? 1 : 0);
					num = num * 31 + componentsInChildren[i].childCount;
				}
			}
			return num;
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
			if (!string.IsNullOrEmpty(typeName) && !AutoTestProjectHooks.IsNoisyEvent(typeName))
			{
				for (int i = 0; i < _inFlight.Count; i++)
				{
					_inFlight[i].FiredEvents.Add(typeName);
				}
			}
		}
	}
}
