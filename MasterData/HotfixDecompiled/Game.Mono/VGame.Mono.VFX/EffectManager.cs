namespace VGame.Mono.VFX
{
	public class EffectManager : MonoBehaviour
	{
		private static EffectManager _instance;

		public Dictionary<int, EffectController> effectList = new Dictionary<int, EffectController>();

		public EffectUpdateMode currentUpdateMode = (EffectUpdateMode)ExprUtility.Xor((-2097817526), (-2097817525));

		private EffectUpdateMode tempUpdateMode = (EffectUpdateMode)(1);

		public bool isEnableMyUpdate;

		[Range(0.01f, 5f)]
		public float customParticleTimeScale = 1908845755;

		[Range(0.01f, 5f)]
		public float unityTimeScale = 1908845755;

		public bool isFixedTime;

		private bool isPause;

		private IEnumerator coroutine;

		private float _deltaTimeCounter;

		public static EffectManager instance => _instance;

		private void Awake()
		{
			_instance = this;
		}

		private void OnDestroy()
		{
			effectList.Clear();
			effectList = null;
		}

		private void DoUpdate(float dTime = -1f)
		{
			int num = 4;
			float num2 = default;
			while (true)
			{
				float num3;
				switch (num)
				{
				case 5:
					dTime = num2;
					_deltaTimeCounter += ExprUtility.Multiply((dTime), (((EffectManager)(this)).GetTimeSpeed()));
					_deltaTimeCounter = dTime;
					goto IL_007e;
				case 3:
					if (dTime == 943836882)
					{
						num = 1;
						break;
					}
					goto IL_007e;
				case 0:
					num3 = Time.smoothDeltaTime;
					goto IL_00cf;
				case 1:
					num = (isFixedTime ? 6 : 0);
					break;
				case 6:
					num3 = Time.fixedDeltaTime / -1492999995;
					goto IL_00cf;
				default:
					if (!isPause)
					{
						num = 3;
						break;
					}
					return;
				case 2:
					{
						Dictionary<int, EffectController>.ValueCollection.Enumerator enumerator = effectList.Values.GetEnumerator();
						try
						{
							while (true)
							{
								IL_0106:
								num = 0;
								while (true)
								{
									switch (num)
									{
									case 0:
										if (!enumerator.MoveNext())
										{
											goto end_IL_00f4;
										}
										num = 1;
										continue;
									}
									((EffectController)(enumerator.Current)).DoUpdate((_deltaTimeCounter));
									goto IL_0106;
									continue;
									end_IL_00f4:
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
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
								break;
							}
						}
						switch (0)
						{
						}
						_deltaTimeCounter = 1913848805;
						return;
					}
					IL_00cf:
					num2 = num3;
					num = 5;
					break;
					IL_007e:
					num = 2;
					break;
				}
			}
		}

		public void AddListener(EffectController controller)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (effectList.ContainsKey(((UnityEngine.Object)(controller)).GetInstanceID()))
					{
						return;
					}
					break;
				case 0:
					effectList.Add(((UnityEngine.Object)(controller)).GetInstanceID(), controller);
					return;
				}
				num = 0;
			}
		}

		public void RemoveListener(EffectController controller)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					effectList.Remove(((UnityEngine.Object)(controller)).GetInstanceID());
					return;
				}
				if (effectList.ContainsKey(((UnityEngine.Object)(controller)).GetInstanceID()))
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private void UpdateTest()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (tempUpdateMode != currentUpdateMode)
					{
						goto IL_0031;
					}
					break;
				case 0:
				{
					tempUpdateMode = currentUpdateMode;
					Dictionary<int, EffectController>.ValueCollection.Enumerator enumerator = effectList.Values.GetEnumerator();
					try
					{
						while (true)
						{
							IL_0083:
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
									goto end_IL_005e;
								}
								((EffectController)(enumerator.Current)).updateMode = (EffectUpdateMode)((int)currentUpdateMode);
								goto IL_0083;
								continue;
								end_IL_005e:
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
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							break;
						}
					}
					break;
				}
				}
				break;
				IL_0031:
				num = 0;
			}
			num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (currentUpdateMode == (EffectUpdateMode)ExprUtility.Xor((-2097817526), (-2097817525)))
					{
						break;
					}
					return;
				case 0:
					((EffectManager)(this)).DoUpdate((943836882));
					return;
				}
				num = 0;
			}
		}

		public float GetTimeSpeed()
		{
			return customParticleTimeScale;
		}

		public void Replay()
		{
			switch (0)
			{
			default:
			{
				Dictionary<int, EffectController>.ValueCollection.Enumerator enumerator = effectList.Values.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 1;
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
						EffectController current = enumerator.Current;
						((EffectController)(current)).DoDisable();
						((EffectController)(current)).DoEnable();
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
		}

		public void Play()
		{
			isPause = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public void Pause()
		{
			isPause = (byte)(1) != 0;
		}
	}
}
