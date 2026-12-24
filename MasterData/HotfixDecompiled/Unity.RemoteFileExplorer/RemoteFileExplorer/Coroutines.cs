namespace RemoteFileExplorer
{
	public sealed class Coroutines
	{
		private static Coroutines instance;

		public const int TickToSecond = 10000000;

		private long previousTicks;

		private Dictionary<string, List<Coroutine>> m_CoroutineDict = new Dictionary<string, List<Coroutine>>();

		private Coroutines()
		{
		}

		public static Coroutine Start(IEnumerator routine, object target = null)
		{
			return InternalStart(new Coroutine(routine, target));
		}

		public static Coroutine Start(string methodName, object target)
		{
			return Start(methodName, null, target);
		}

		public static Coroutine Start(string methodName, object value, object target)
		{
			MethodInfo method = target.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (method == null)
			{
				UnityEngine.Debug.LogError("Coroutine '" + methodName + "' couldn't be started!");
				return null;
			}
			object obj = ((value != null) ? method.Invoke(target, new object[1] { value }) : method.Invoke(target, null));
			if (obj is IEnumerator)
			{
				return InternalStart(new Coroutine((IEnumerator)obj, methodName, target));
			}
			return null;
		}

		private static Coroutine InternalStart(Coroutine coroutine)
		{
			CreateInstanceIfRequired();
			instance.StartCoroutine(coroutine);
			return coroutine;
		}

		private static void CreateInstanceIfRequired()
		{
			if (instance == null)
			{
				instance = new Coroutines();
				instance.previousTicks = DateTime.Now.Ticks;
			}
		}

		public static void Stop(IEnumerator routine, object target)
		{
			Stop(new Coroutine(routine, target));
		}

		public static void Stop(string methodName, object target)
		{
			Stop(new Coroutine(null, methodName, target));
		}

		public static void Stop(Coroutine routine)
		{
			if (instance != null)
			{
				instance.StopCoroutine(routine);
			}
		}

		public static void StopAll(object target)
		{
			if (instance != null)
			{
				instance.StopAllCoroutines(new Coroutine(null, target).TargetKey);
			}
		}

		public static void StopAll()
		{
			if (instance != null)
			{
				instance.StopAllCoroutines();
			}
		}

		private void StopCoroutine(Coroutine routine)
		{
			if (m_CoroutineDict.ContainsKey(routine.Key))
			{
				m_CoroutineDict.Remove(routine.Key);
			}
		}

		private void StopAllCoroutines(string targetKey)
		{
			foreach (string item in new List<string>(m_CoroutineDict.Keys))
			{
				List<Coroutine> list = m_CoroutineDict[item];
				for (int num = list.Count - 1; num >= 0; num--)
				{
					if (list[num].TargetKey == targetKey)
					{
						list.RemoveAt(num);
					}
				}
				if (m_CoroutineDict[item].Count == 0)
				{
					m_CoroutineDict.Remove(item);
				}
			}
		}

		private void StopAllCoroutines()
		{
			m_CoroutineDict.Clear();
		}

		public static void Update()
		{
			CreateInstanceIfRequired();
			float num = (float)(DateTime.Now.Ticks - instance.previousTicks) / 10000000f;
			if (num > 0f)
			{
				instance.OnUpdate(num);
				instance.previousTicks = DateTime.Now.Ticks;
			}
		}

		private void StartCoroutine(Coroutine coroutine)
		{
			MoveNext(coroutine);
			if (!m_CoroutineDict.ContainsKey(coroutine.Key))
			{
				m_CoroutineDict.Add(coroutine.Key, new List<Coroutine>());
			}
			m_CoroutineDict[coroutine.Key].Add(coroutine);
		}

		private void OnUpdate(float dt)
		{
			if (m_CoroutineDict.Count == 0)
			{
				return;
			}
			foreach (string item in new List<string>(m_CoroutineDict.Keys))
			{
				List<Coroutine> list = m_CoroutineDict[item];
				for (int num = list.Count - 1; num >= 0; num--)
				{
					Coroutine coroutine = list[num];
					if (coroutine.CurrentYield.IsDone(dt) && !MoveNext(coroutine))
					{
						list.RemoveAt(num);
						coroutine.CurrentYield = null;
						coroutine.Finished = true;
					}
				}
				if (m_CoroutineDict[item].Count == 0)
				{
					m_CoroutineDict.Remove(item);
				}
			}
		}

		private bool MoveNext(Coroutine coroutine)
		{
			if (!coroutine.Routine.MoveNext())
			{
				return false;
			}
			object current = coroutine.Routine.Current;
			if (current == null)
			{
				coroutine.CurrentYield = new YieldDefault();
			}
			else if (current is Coroutine)
			{
				coroutine.CurrentYield = new YieldNestedCoroutine
				{
					coroutine = (Coroutine)current
				};
			}
			else if (current is IEnumerator)
			{
				Coroutine coroutine2 = Start((IEnumerator)current);
				coroutine.CurrentYield = new YieldNestedCoroutine
				{
					coroutine = coroutine2
				};
			}
			else if (current is ICoroutineYield)
			{
				coroutine.CurrentYield = (ICoroutineYield)current;
			}
			else
			{
				coroutine.CurrentYield = new YieldDefault();
			}
			return true;
		}
	}
}
