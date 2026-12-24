namespace VGame.ModelView
{
	public static class FlyEffectPlayer
	{
		private class Emitter : IShotSpawner
		{
			public GameObject go;

			public HomingTracker tracker;

			public string path;

			public int unitFromId;

			public bool deactivating;

			public readonly List<GameObject> pendingDespawn = new List<GameObject>();

			public GameObject Spawn(int index)
			{
				return ((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).SpawnFxInstance((string)(path), (unitFromId), (((byte)(1))) != 0);
			}

			public void Despawn(GameObject shot)
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						pendingDespawn.Add(shot);
						return;
					default:
						num = (deactivating ? 1 : 0);
						break;
					case 0:
						((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).DespawnFxInstance((string)(path), (GameObject)(shot));
						return;
					}
				}
			}
		}

		private static readonly Stack<Emitter> s_idle = new Stack<Emitter>();

		private static readonly Dictionary<TickPresenter, Emitter> s_playing = new Dictionary<TickPresenter, Emitter>();

		public unsafe static void Play(int timeOwnerId, Transform from, Transform to, in FlyEffectParam param)
		{
			int num = 4;
			Emitter emitter = default;
			HomingTracker tracker = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if (string.IsNullOrEmpty(param.path))
					{
						return;
					}
					num = 5;
					break;
				case 5:
				{
					emitter = FlyEffectPlayer.Acquire();
					emitter.path = param.path;
					emitter.unitFromId = timeOwnerId;
					tracker = emitter.tracker;
					tracker.playOnEnable = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					tracker.previewInPlay = (byte)(0) != 0;
					tracker.startMode = (HomingTracker.TargetMode)(0);
					tracker.startTarget = from;
					HomingTracker homingTracker = tracker;
					FP fP = param.fromOffset.x;
					float x = ((FP*)((nint)(&fP)))->AsFloat();
					fP = param.fromOffset.y;
					float y = ((FP*)((nint)(&fP)))->AsFloat();
					fP = param.fromOffset.z;
					homingTracker.startOffset = new Vector3(x, y, ((FP*)((nint)(&fP)))->AsFloat());
					HomingTracker homingTracker2 = tracker;
					fP = param.toOffset.x;
					float x2 = ((FP*)((nint)(&fP)))->AsFloat();
					fP = param.toOffset.y;
					float y2 = ((FP*)((nint)(&fP)))->AsFloat();
					fP = param.toOffset.z;
					homingTracker2.targetOffset = new Vector3(x2, y2, ((FP*)((nint)(&fP)))->AsFloat());
					tracker.effectPick = (HomingTracker.EffectPick)ExprUtility.Multiply((-1691519837), (0));
					tracker.effectPrefab = null;
					tracker.count = param.count;
					HomingTracker homingTracker3 = tracker;
					fP = param.speed;
					homingTracker3.speed = ((FP*)((nint)(&fP)))->AsFloat();
					HomingTracker homingTracker4 = tracker;
					fP = param.arcOffset;
					homingTracker4.arcOffset = ((FP*)((nint)(&fP)))->AsFloat();
					HomingTracker homingTracker5 = tracker;
					fP = param.arcHeight;
					homingTracker5.arcHeight = ((FP*)((nint)(&fP)))->AsFloat();
					HomingTracker homingTracker6 = tracker;
					fP = param.arcRandom;
					homingTracker6.arcRandom = ((FP*)((nint)(&fP)))->AsFloat();
					tracker.alignToPath = (byte)(0) != 0;
					HomingTracker homingTracker7 = tracker;
					fP = param.arriveDistance;
					homingTracker7.arriveDistance = ((FP*)((nint)(&fP)))->AsFloat();
					tracker.duration = 1913848805;
					((Transform)(((GameObject)(emitter.go)).transform)).SetPositionAndRotation((((Transform)(from)).position), (((Transform)(from)).rotation));
					((GameObject)(emitter.go)).SetActive((((byte)(1))) != 0);
					((HomingTracker)(tracker)).Launch((Transform)(to));
					num = ((!((TickPresenter)(tracker)).IsPlaying) ? 3 : 1);
					break;
				}
				case 3:
					FlyEffectPlayer.Release((FlyEffectPlayer.Emitter)(emitter));
					return;
				case 0:
					if ((UnityEngine.Object)(to) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 2;
					break;
				default:
					if ((UnityEngine.Object)(from) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 0;
					break;
				case 1:
					s_playing[tracker] = emitter;
					((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).StartTickPresenter((TickPresenter)(tracker), (timeOwnerId), (Action<TickPresenter>)(new Action<TickPresenter>(OnEnd)));
					return;
				}
			}
		}

		private static void OnEnd(TickPresenter presenter)
		{
			if ((object)presenter == null)
			{
				return;
			}
			int num = 1;
			Emitter value = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					s_playing.Remove(presenter);
					FlyEffectPlayer.Release((FlyEffectPlayer.Emitter)(value));
					return;
				}
				if (s_playing.TryGetValue(presenter, out value))
				{
					num = 0;
					continue;
				}
				return;
			}
		}

		private static Emitter Acquire()
		{
			Emitter emitter2;
			do
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 1:
						num = ((s_idle.Count > ExprUtility.Multiply((-1691519837), (0))) ? 0 : 2);
						continue;
					case 2:
					{
						GameObject gameObject = new GameObject("FlyEffectEmitter");
						((GameObject)(gameObject)).SetActive((((byte)(0))) != 0);
						((Transform)(((GameObject)(gameObject)).transform)).SetParent((Transform)(((GlobalComponent)(GlobalComponent.Instance)).Global), (((byte)(0))) != 0);
						Emitter emitter = new Emitter
						{
							go = gameObject
						};
						emitter.tracker = ((GameObject)(gameObject)).AddComponent<HomingTracker>();
						emitter.tracker.spawner = emitter;
						return emitter;
					}
					}
					break;
				}
				emitter2 = s_idle.Pop();
			}
			while (!(UnityEngine.Object)(emitter2.go) != (UnityEngine.Object)(null));
			return emitter2;
		}

		private static void Release(Emitter emitter)
		{
			int num = 3;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					((EffectSystem)(ET.Singleton<EffectSystem>.Instance)).DespawnFxInstance((string)(emitter.path), (GameObject)(emitter.pendingDespawn[num2]));
					num2 += 1;
					goto IL_0080;
				default:
					if (!(UnityEngine.Object)(emitter.go) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					return;
				case 4:
					emitter.deactivating = (byte)(1) != 0;
					((GameObject)(emitter.go)).SetActive((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
					emitter.deactivating = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					num2 = 0;
					goto IL_0080;
				case 1:
					num = ((num2 < emitter.pendingDespawn.Count) ? 0 : 2);
					break;
				case 2:
					{
						emitter.pendingDespawn.Clear();
						emitter.tracker.startTarget = null;
						emitter.tracker.target = null;
						emitter.unitFromId = 0;
						s_idle.Push(emitter);
						return;
					}
					IL_0080:
					num = 1;
					break;
				}
			}
		}
	}
}
