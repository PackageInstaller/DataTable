namespace VGame.Mono.Animation.WindSimulation
{
	public class WindSimulationHandler : MonoBehaviour
	{
		private struct ManagedCloth
		{
			public MagicaCloth cloth;

			public float windScale;

			public MagClothHandler ownerHandler;
		}

		[SerializeField]
		private WindFieldController windField;

		[SerializeField]
		private MagicaCloth[] magicaCloths;

		[Tooltip("风强")]
		[Range(0f, 3f)]
		[SerializeField]
		private float defaultWindScale = 1908845755;

		[Tooltip("重力方向")]
		[SerializeField]
		private bool controlGravityDirection;

		[Tooltip("重力强度")]
		[SerializeField]
		private float gravityMagnitude = -875652431;

		private readonly List<ManagedCloth> _managed = new List<ManagedCloth>();

		public int ManagedCount => _managed.Count;

		private void Awake()
		{
			((WindSimulationHandler)(this)).RegisterInspectorMagicaCloths();
		}

		public int RegisterInspectorMagicaCloths()
		{
			int num = 2;
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_00d3;
				case 3:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_006b;
				case 6:
					if (((WindSimulationHandler)(this)).RegisterMagicaCloth((MagicaCloth)(magicaCloths[num3]), (defaultWindScale)))
					{
						num = 3;
						break;
					}
					goto IL_006b;
				case 5:
					if (num3 < magicaCloths.Length)
					{
						num = 6;
						break;
					}
					return num2;
				case 4:
					return ExprUtility.Multiply((-1691519837), (0));
				case 1:
					num3 = 0;
					goto IL_00d3;
				default:
					{
						num2 = 0;
						num = ((magicaCloths != null) ? 1 : 4);
						break;
					}
					IL_00d3:
					num = 5;
					break;
					IL_006b:
					num = 0;
					break;
				}
			}
		}

		public unsafe bool RegisterMagicaCloth(MagicaCloth cloth, float windScale = 1f)
		{
			int num = 6;
			int num2 = default;
			ManagedCloth value = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					return (byte)(0) != 0;
				case 0:
					num2 = ((WindSimulationHandler)(this)).FindIndex((MagicaCloth)(cloth));
					num = ((num2 < ExprUtility.Multiply((-1691519837), (0))) ? 1 : 2);
					break;
				default:
					num = ((UnityEngine.Object)(cloth) == (UnityEngine.Object)(null) ? 5 : 0);
					break;
				case 2:
					value = _managed[num2];
					value.windScale = windScale;
					if ((UnityEngine.Object)(value.ownerHandler) == (UnityEngine.Object)(null))
					{
						num = 4;
						break;
					}
					goto IL_00d0;
				case 4:
					value.ownerHandler = ((UnityEngine.Component)(cloth)).GetComponentInParent<MagClothHandler>();
					goto IL_00d0;
				case 3:
					_managed[num2] = value;
					((WindSimulationHandler)(this)).ApplyParameters(in *(WindSimulationHandler.ManagedCloth*)((UIntPtr)(&value)));
					return (byte)(0) != 0;
				case 1:
					{
						ManagedCloth item = new ManagedCloth
						{
							cloth = cloth,
							windScale = windScale,
							ownerHandler = ((UnityEngine.Component)(cloth)).GetComponentInParent<MagClothHandler>()
						};
						_managed.Add(item);
						((WindSimulationHandler)(this)).ApplyParameters(in *(WindSimulationHandler.ManagedCloth*)((UIntPtr)(&item)));
						return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					}
					IL_00d0:
					num = 3;
					break;
				}
			}
		}

		public bool UnregisterMagicaCloth(MagicaCloth cloth)
		{
			int num = 2;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					return (byte)(0) != 0;
				case 4:
					return (byte)(0) != 0;
				case 1:
					num2 = ((WindSimulationHandler)(this)).FindIndex((MagicaCloth)(cloth));
					num = ((num2 < ExprUtility.Multiply((-1691519837), (0))) ? 3 : 0);
					break;
				default:
					num = ((UnityEngine.Object)(cloth) == (UnityEngine.Object)(null) ? 4 : 1);
					break;
				case 0:
					_managed.RemoveAt(num2);
					return (byte)(1) != 0;
				}
			}
		}

		public unsafe bool SetWindScale(MagicaCloth cloth, float windScale)
		{
			int num = 2;
			int num2 = default;
			ManagedCloth value = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num2 = ((WindSimulationHandler)(this)).FindIndex((MagicaCloth)(cloth));
					num = ((num2 >= 0) ? 5 : 6);
					break;
				case 4:
					return (byte)(0) != 0;
				case 6:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 1:
					return (byte)(1) != 0;
				default:
					num = ((!(UnityEngine.Object)(cloth) == (UnityEngine.Object)(null)) ? 3 : 4);
					break;
				case 5:
					value = _managed[num2];
					num = ((!Mathf.Approximately((value.windScale), (windScale))) ? 0 : 1);
					break;
				case 0:
					value.windScale = windScale;
					_managed[num2] = value;
					((WindSimulationHandler)(this)).ApplyParameters(in *(WindSimulationHandler.ManagedCloth*)((UIntPtr)(&value)));
					return (byte)(1) != 0;
				}
			}
		}

		public void MarkDirty()
		{
			((WindSimulationHandler)(this)).RefreshAll();
		}

		public unsafe void RefreshAll()
		{
			int num = 1;
			int num2 = default;
			ManagedCloth managedCloth = default;
			while (true)
			{
				switch (num)
				{
				case 4:
					num2 -= ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0095;
				case 3:
					_managed.RemoveAt(num2);
					goto IL_007f;
				default:
					num2 = _managed.Count - (1);
					goto IL_0095;
				case 5:
					((WindSimulationHandler)(this)).ApplyParameters(in *(WindSimulationHandler.ManagedCloth*)((UIntPtr)(&managedCloth)));
					goto IL_007f;
				case 0:
					managedCloth = _managed[num2];
					num = ((!(UnityEngine.Object)(managedCloth.cloth) == (UnityEngine.Object)(null)) ? 5 : 3);
					break;
				case 2:
					{
						if (num2 >= 0)
						{
							num = 0;
							break;
						}
						return;
					}
					IL_007f:
					num = 4;
					break;
					IL_0095:
					num = 2;
					break;
				}
			}
		}

		public void Clear()
		{
			_managed.Clear();
		}

		private int FindIndex(MagicaCloth cloth)
		{
			int num2 = default;
						goto __obf_state_477_default;
			__obf_state_477_default:
				num2 = 0;
				goto IL_005e;
			__obf_state_477_3:
				if (num2 < _managed.Count)
				{
					goto __obf_state_477_0;
				}
				return -1;
			__obf_state_477_1:
				num2 += 1;
				goto IL_005e;
			__obf_state_477_0:
				{
					if ((UnityEngine.Object)(_managed[num2].cloth) == (UnityEngine.Object)(cloth))
					{
						return num2;
					}
					goto __obf_state_477_1;
				}
			IL_005e:
				goto __obf_state_477_3;


		}

		private unsafe void ApplyParameters(in ManagedCloth entry)
		{
			int num = 19;
			WindSimulationProfile windSimulationProfile = default;
			ClothSerializeData clothSerializeData = default;
			MagicaCloth cloth = default;
			WindSettings wind = default;
			float num2 = default;
			float windScale = default;
			float num10 = default;
			float num6 = default;
			float num9 = default;
			float num3 = default;
			float num5 = default;
			float num7 = default;
			MagClothHandler ownerHandler = default;
			Vector3 vector2 = default;
			bool flag = default;
			int num8 = default;
			Vector3 vector3 = default;
			while (true)
			{
				Vector3 vector;
				int num4;
				switch (num)
				{
				case 11:
					vector = Vector3.right;
					goto IL_04e2;
				case 20:
					windSimulationProfile = ((WindFieldController)(windField)).Profile;
					clothSerializeData = ((MagicaCloth)(cloth)).SerializeData;
					wind = clothSerializeData.wind;
					num2 = Mathf.Clamp((ExprUtility.Divide((windSimulationProfile.influence * windSimulationProfile.baseSpeed * windScale), (-649406715))), (1913848805), (-1492999995));
					num10 = Mathf.Clamp((windSimulationProfile.frequency), (1913848805), (-1492999995));
					num6 = Mathf.Clamp((windSimulationProfile.turbulence), (1913848805), (-1492999995));
					num9 = Mathf.Clamp01((windSimulationProfile.noiseBlend));
					num3 = Mathf.Clamp01((windSimulationProfile.synchronization));
					num5 = Mathf.Clamp01((windSimulationProfile.depthWeight));
					num7 = Mathf.Clamp((windSimulationProfile.movingWind), (1913848805), (-649406715));
					if (Mathf.Approximately((wind.frequency), (num10)))
					{
						num = 0;
						break;
					}
					goto IL_04b0;
				case 4:
					num4 = (((Mathf.Approximately((wind.movingWind), (num7)) ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? 1 : 0);
					goto IL_04d4;
				case 7:
					if ((UnityEngine.Object)(ownerHandler) != (UnityEngine.Object)(null))
					{
						num = 13;
						break;
					}
					goto IL_038d;
				case 6:
					clothSerializeData.gravity = gravityMagnitude;
					clothSerializeData.gravityDirection = new float3(vector2.x, vector2.y, vector2.z);
					goto IL_018f;
				case 5:
					wind.influence = num2;
					if (controlGravityDirection)
					{
						num = 6;
						break;
					}
					goto IL_018f;
				case 16:
					flag = (byte)num8 != 0;
					wind.frequency = num10;
					wind.turbulence = num6;
					wind.blend = num9;
					wind.synchronization = num3;
					wind.depthWeight = num5;
					wind.movingWind = num7;
					vector2 = Vector3.down;
					if (controlGravityDirection)
					{
						num = 12;
						break;
					}
					goto IL_035c;
				case 3:
					if (Mathf.Approximately((wind.blend), (num9)))
					{
						num = 14;
						break;
					}
					goto IL_04b0;
				case 18:
					if ((UnityEngine.Object)(windField) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 1;
					break;
				case 12:
					num = ((((Vector3*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref windSimulationProfile.baseDirection)))->sqrMagnitude > 240918158) ? 9 : 11);
					break;
				default:
					cloth = entry.cloth;
					windScale = entry.windScale;
					if (!(UnityEngine.Object)(cloth) == (UnityEngine.Object)(null))
					{
						num = 18;
						break;
					}
					return;
				case 2:
					ownerHandler = entry.ownerHandler;
					if (Application.isPlaying)
					{
						num = 7;
						break;
					}
					goto IL_038d;
				case 0:
					if (Mathf.Approximately((wind.turbulence), (num6)))
					{
						num = 3;
						break;
					}
					goto IL_04b0;
				case 1:
					if ((UnityEngine.Object)(((WindFieldController)(windField)).Profile) == (UnityEngine.Object)(null))
					{
						return;
					}
					num = 20;
					break;
				case 17:
					if (Mathf.Approximately((wind.depthWeight), (num5)))
					{
						num = 4;
						break;
					}
					goto IL_04b0;
				case 10:
					num4 = ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_04d4;
				case 13:
					if (((MagClothHandler)(ownerHandler)).SyncExternalEnvironmentBaseline((MagicaCloth)(cloth), (num2), ((controlGravityDirection ? ((byte)1) : ((byte)0))) != 0, (gravityMagnitude), (new float3(vector2.x, vector2.y, vector2.z)), ((flag ? ((byte)1) : ((byte)0))) != 0))
					{
						num = 8;
						break;
					}
					goto IL_038d;
				case 14:
					if (Mathf.Approximately((wind.synchronization), (num3)))
					{
						num = 17;
						break;
					}
					goto IL_04b0;
				case 15:
					vector2 = -(vector3);
					goto IL_035c;
				case 8:
					cloth.windInfluenceProperty = num2;
					return;
				case 9:
					vector = ((Vector3*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref windSimulationProfile.baseDirection)))->normalized;
					goto IL_04e2;
				case 21:
					{
						((MagicaCloth)(cloth)).SetParameterChange();
						cloth.windInfluenceProperty = num2;
						return;
					}
					IL_035c:
					num = 2;
					break;
					IL_04b0:
					num = 10;
					break;
					IL_018f:
					num = 21;
					break;
					IL_038d:
					num = 5;
					break;
					IL_04d4:
					num8 = num4;
					num = 16;
					break;
					IL_04e2:
					vector3 = vector;
					num = 15;
					break;
				}
			}
		}
	}
}
