namespace VGame.Mono.VFX
{
	public class EffectControllerProxy : MonoBehaviour, IEffectController
	{
		[SerializeField]
		public List<EffectController> effectControllers = new List<EffectController>();

		public EffectController firstEffectControllder;

		public List<Animator> animatorList;

		public Action<GameObject, GameObject> OnCreate { get; set; }

		public float InitTime
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					default:
						if ((UnityEngine.Object)(firstEffectControllder) != (UnityEngine.Object)(null))
						{
							break;
						}
						return 1913848805;
					case 0:
						return ((EffectController)(firstEffectControllder)).InitTime;
					}
					num = 0;
				}
			}
			set
			{
				switch (0)
				{
				default:
				{
					List<EffectController>.Enumerator enumerator = effectControllers.GetEnumerator();
					try
					{
						while (true)
						{
							int num = 0;
							while (true)
							{
								switch (num)
								{
								case 0:
									if (!enumerator.MoveNext())
									{
										return;
									}
									num = 1;
									continue;
								}
								break;
							}
							((EffectController)(enumerator.Current)).InitTime = (value);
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
		}

		public bool AlwayLookAtCamera
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return ((EffectController)(firstEffectControllder)).AlwayLookAtCamera;
					case 0:
						return (byte)(0) != 0;
					}
					num = ((UnityEngine.Object)(firstEffectControllder) != (UnityEngine.Object)(null) ? 1 : 0);
				}
			}
		}

		public bool IsAllowInterrupt
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((EffectController)(firstEffectControllder)).IsAllowInterrupt;
					case 2:
						return (byte)(0) != 0;
					}
					num = ((!(UnityEngine.Object)(firstEffectControllder) != (UnityEngine.Object)(null)) ? 2 : 0);
				}
			}
		}

		public bool IsLightEffect
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 1:
						return firstEffectControllder.isLightEffect;
					case 2:
						return (byte)(0) != 0;
					}
					num = ((UnityEngine.Object)(firstEffectControllder) != (UnityEngine.Object)(null) ? 1 : 2);
				}
			}
		}

		public float IsRandomRotateRangeOnZ
		{
			get
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						if ((UnityEngine.Object)(firstEffectControllder) != (UnityEngine.Object)(null))
						{
							break;
						}
						return 1913848805;
					case 1:
						return ((EffectController)(firstEffectControllder)).IsRandomRotateRangeOnZ;
					}
					num = 1;
				}
			}
		}

		public bool IsDynamicAngleCorrection
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((EffectController)(firstEffectControllder)).IsDynamicAngleCorrection;
					case 2:
						return (byte)(0) != 0;
					}
					num = ((UnityEngine.Object)(firstEffectControllder) != (UnityEngine.Object)(null) ? 0 : 2);
				}
			}
		}

		public bool IsSyncUnitLayer
		{
			get
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((EffectController)(firstEffectControllder)).IsSyncUnitLayer;
					case 2:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = ((!(UnityEngine.Object)(firstEffectControllder) != (UnityEngine.Object)(null)) ? 2 : 0);
				}
			}
		}

		public int ExpectLayer
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						return ((EffectController)(firstEffectControllder)).ExpectLayer;
					case 1:
						return 0;
					}
					num = ((UnityEngine.Object)(firstEffectControllder) != (UnityEngine.Object)(null) ? 0 : 1);
				}
			}
		}

		public List<Animator> AnimatorList
		{
			get
			{
				int num = 3;
				EffectController current = default;
				while (true)
				{
					switch (num)
					{
					case 1:
						animatorList = new List<Animator>();
						goto IL_004d;
					case 2:
						if (animatorList.Count == 0)
						{
							num = 0;
							continue;
						}
						break;
					default:
						if (animatorList == null)
						{
							num = 1;
							continue;
						}
						goto IL_004d;
					case 0:
						{
							List<EffectController>.Enumerator enumerator = effectControllers.GetEnumerator();
							try
							{
								while (true)
								{
									IL_0097:
									num = 1;
									while (true)
									{
										switch (num)
										{
										case 1:
											if (!enumerator.MoveNext())
											{
												goto end_IL_007b;
											}
											num = 2;
											continue;
										default:
											current = enumerator.Current;
											if ((UnityEngine.Object)(current.animator) != (UnityEngine.Object)(null))
											{
												num = 0;
												continue;
											}
											break;
										case 0:
											animatorList.Add(current.animator);
											break;
										}
										goto IL_0097;
										continue;
										end_IL_007b:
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
						IL_004d:
						num = 2;
						continue;
					}
					break;
				}
				return 0 switch
				{
					_ => animatorList, 
				};
			}
			set
			{
				animatorList = value;
			}
		}

		public bool IsFollow
		{
			get
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 1:
						return firstEffectControllder.isFollow;
					case 0:
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					num = ((!(UnityEngine.Object)(firstEffectControllder) != (UnityEngine.Object)(null)) ? 0 : 1);
				}
			}
		}

		public void DoAwake()
		{
			switch (0)
			{
			default:
			{
				List<EffectController>.Enumerator enumerator = effectControllers.GetEnumerator();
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
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							}
							break;
						}
						((EffectController)(enumerator.Current)).DoAwake();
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

		public void DoEnable()
		{
			switch (0)
			{
			default:
			{
				List<EffectController>.Enumerator enumerator = effectControllers.GetEnumerator();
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
						((EffectController)(enumerator.Current)).DoEnable();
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

		public void DoDisable()
		{
			switch (0)
			{
			default:
			{
				List<EffectController>.Enumerator enumerator = effectControllers.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							}
							break;
						}
						((EffectController)(enumerator.Current)).DoDisable();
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

		public void DoUpdate(float deltaTime)
		{
			switch (0)
			{
			default:
			{
				List<EffectController>.Enumerator enumerator = effectControllers.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							}
							break;
						}
						((EffectController)(enumerator.Current)).DoUpdate((deltaTime));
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

		public void DoUpdate()
		{
			switch (0)
			{
			default:
			{
				List<EffectController>.Enumerator enumerator = effectControllers.GetEnumerator();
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
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							}
							break;
						}
						((EffectController)(enumerator.Current)).DoDestroy();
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
			switch (0)
			{
			default:
			{
				List<EffectController>.Enumerator enumerator = effectControllers.GetEnumerator();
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
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							}
							break;
						}
						((EffectController)(enumerator.Current)).Play();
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

		public void Pause()
		{
			switch (0)
			{
			default:
			{
				List<EffectController>.Enumerator enumerator = effectControllers.GetEnumerator();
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
						((EffectController)(enumerator.Current)).Play();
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

		public void Stop()
		{
			switch (0)
			{
			default:
			{
				List<EffectController>.Enumerator enumerator = effectControllers.GetEnumerator();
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
						((EffectController)(enumerator.Current)).Play();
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

		public void MoveTime(float time)
		{
			switch (0)
			{
			default:
			{
				List<EffectController>.Enumerator enumerator = effectControllers.GetEnumerator();
				try
				{
					while (true)
					{
						int num = 0;
						while (true)
						{
							switch (num)
							{
							case 0:
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 1;
								continue;
							}
							break;
						}
						((EffectController)(enumerator.Current)).MoveTime((time));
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

		public float GetEffectMaxTime()
		{
			switch (0)
			{
			default:
			{
				float num = 1913848805;
				List<EffectController>.Enumerator enumerator = effectControllers.GetEnumerator();
				try
				{
					while (true)
					{
						int num2 = 1;
						while (true)
						{
							switch (num2)
							{
							case 1:
								if (enumerator.MoveNext())
								{
									num2 = 0;
									continue;
								}
								return num;
							}
							break;
						}
						num = Mathf.Max((((EffectController)(enumerator.Current)).GetEffectMaxTime()), (num));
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

		public void ClearTimelineBinds()
		{
			switch (0)
			{
			default:
			{
				List<EffectController>.Enumerator enumerator = effectControllers.GetEnumerator();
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
								if (!enumerator.MoveNext())
								{
									return;
								}
								num = 0;
								continue;
							}
							break;
						}
						((EffectController)(enumerator.Current)).ClearTimelineBinds();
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

		public bool CheckIsAllowFreeze()
		{
			switch (0)
			{
			default:
			{
				List<EffectController>.Enumerator enumerator = effectControllers.GetEnumerator();
				try
				{
					while (true)
					{
						IL_0053:
						int num = 2;
						while (true)
						{
							switch (num)
							{
							case 1:
								return (byte)(1) != 0;
							case 2:
								if (enumerator.MoveNext())
								{
									num = 0;
									continue;
								}
								goto end_IL_002e;
							}
							if (((EffectController)(enumerator.Current)).updateMode == (EffectUpdateMode)(1))
							{
								num = 1;
								continue;
							}
							goto IL_0053;
							continue;
							end_IL_002e:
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
				return 0 switch
				{
					_ => (byte)(0) != 0, 
				};
			}
			}
		}

		public void Reset()
		{
		}

		private void OnValidate()
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					firstEffectControllder = effectControllers[0];
					return;
				case 2:
					if (effectControllers.Count > 0)
					{
						num = 0;
						continue;
					}
					return;
				}
				effectControllers = ((IEnumerable<EffectController>)(((UnityEngine.Component)(((UnityEngine.Component)(this)).transform)).GetComponentsInChildren<EffectController>())).ToList();
				if (effectControllers != null)
				{
					num = 2;
					continue;
				}
				return;
			}
		}
	}
}
