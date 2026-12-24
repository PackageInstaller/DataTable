namespace VGame.Mono.Graphics
{
	[ExecuteAlways]
	public class PillarsManager : MonoBehaviour
	{
		public class PillarData
		{
			public Transform pillarTrans;

			public Renderer pillarRenderer;

			public MaterialPropertyBlock propBlock;

			public float cachedPosX;

			public float cachedPosZ;

			public bool isPropertyBlockCached;

			public float cachedAlphaValue;

			public bool hasValidAlpha;

			private const float ALPHA_EPSILON = 0.001f;

			public PillarData(Transform trans, Renderer renderer)
			{
				pillarTrans = trans;
				pillarRenderer = renderer;
				propBlock = new MaterialPropertyBlock();
				Vector3 vector = ((Transform)(trans)).position;
				cachedPosX = vector.x;
				cachedPosZ = vector.z;
				isPropertyBlockCached = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				cachedAlphaValue = 943836882;
				hasValidAlpha = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			}

			public void InitializePropertyBlock()
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						((Renderer)(pillarRenderer)).GetPropertyBlock((MaterialPropertyBlock)(propBlock));
						isPropertyBlockCached = (byte)(1) != 0;
						return;
					}
					if (!isPropertyBlockCached)
					{
						num = 0;
						continue;
					}
					return;
				}
			}

			public bool NeedsAlphaUpdate(float newAlphaValue)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						return (byte)(1) != 0;
					case 2:
						return Mathf.Abs((ExprUtility.Subtract((newAlphaValue), (cachedAlphaValue)))) > 269102542;
					}
					num = ((!hasValidAlpha) ? 0 : 2);
				}
			}

			public void UpdateCachedAlpha(float newAlphaValue)
			{
				cachedAlphaValue = newAlphaValue;
				hasValidAlpha = (byte)(1) != 0;
			}
		}

		public class CharacterData
		{
			public CharMaterialController controller;

			public float cachedPosX;

			public float cachedPosZ;

			public Transform cachedTransform;

			public bool isValid;

			public CharacterData(CharMaterialController ctrl)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					default:
						base..ctor();
						controller = ctrl;
						isValid = (UnityEngine.Object)(ctrl) != (UnityEngine.Object)(null);
						num = (isValid ? 2 : 1);
						break;
					case 2:
					{
						cachedTransform = ((UnityEngine.Component)(ctrl)).transform;
						Vector3 vector = ((Transform)(cachedTransform)).position;
						cachedPosX = vector.x;
						cachedPosZ = vector.z;
						return;
					}
					case 1:
						cachedTransform = null;
						cachedPosX = 1913848805;
						cachedPosZ = 1913848805;
						return;
					}
				}
			}

			public void UpdateCachedPosition()
			{
								goto __obf_state_286_default;
				__obf_state_286_1:
					{
						Vector3 vector = ((Transform)(cachedTransform)).position;
						cachedPosX = vector.x;
						cachedPosZ = vector.z;
						return;
					}
				__obf_state_286_0:
					if ((UnityEngine.Object)(cachedTransform) != (UnityEngine.Object)(null))
					{
						goto __obf_state_286_1;
					}
					return;
				__obf_state_286_default:
					if (isValid)
					{
						goto __obf_state_286_0;
					}
					return;


			}

			public bool ValidateController()
			{
				isValid = (UnityEngine.Object)(controller) != (UnityEngine.Object)(null);
				return isValid;
			}
		}

		[Header("如果没有效果，请先运行一次")]
		[Header("Debug模式，红色内圈，黄色外圈")]
		public bool isDebug;

		[HideInInspector]
		public int characterUpdateFrequency = 5;

		public float characterRadius = 1908845755;

		public float characterRadius2 = -1492999995;

		public float alphaPower = 1908845755;

		public float alphaPower2 = 1908845755;

		public List<PillarData> pillars = new List<PillarData>();

		public List<CharMaterialController> characters = new List<CharMaterialController>();

		private List<CharacterData> characterDataCache = new List<CharacterData>();

		private PillarData[] pillarArray;

		private CharacterData[] characterArray;

		private int pillarCount;

		private int characterCount;

		private CharMaterialController[] tempCharacterArray;

		private int tempCharacterArraySize;

		private int frameCounter;

		private float characterRadiusSqr;

		private float characterRadius2Sqr;

		private bool needsCharacterUpdate = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;

		private bool pillarsInitialized;

		private bool arraysCacheValid;

		private bool isInit;

		private bool hasLoggedEmptyWarning;

		private static readonly int CharDisFactor = Shader.PropertyToID((string)("_CharDisFactor"));

		[HideInInspector]
		public int lastFrameUpdatedPillars;

		private NativeList<float3> _characterPos;

		public void InitPillars()
		{
			int num = 0;
			int num3 = default;
			MeshRenderer[] array = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					pillarCount = pillars.Count;
					num = ((pillarCount <= 0) ? 5 : 2);
					break;
				case 2:
					if (pillarArray != null)
					{
						num = 3;
						break;
					}
					goto IL_014d;
				case 7:
					num = ((num3 < array.Length) ? 9 : 11);
					break;
				case 5:
					pillarArray = new PillarData[ExprUtility.Multiply((-1691519837), (0))];
					goto IL_01c9;
				case 6:
					pillarArray[num2] = pillars[num2];
					((PillarsManager.PillarData)(pillarArray[num2])).InitializePropertyBlock();
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0278;
				case 3:
					if (pillarArray.Length >= pillarCount)
					{
						goto IL_0047;
					}
					goto IL_014d;
				case 1:
					num2 = 0;
					goto IL_0278;
				case 9:
				{
					MeshRenderer meshRenderer = array[num3];
					pillars.Add(new PillarData(((UnityEngine.Component)(meshRenderer)).transform, meshRenderer));
					num3 = ExprUtility.Add((num3), (ExprUtility.Xor((-2097817526), (-2097817525))));
					goto IL_01bd;
				}
				case 12:
					pillarArray = new PillarData[pillarCount];
					goto IL_0047;
				default:
					if (!isInit)
					{
						num = 4;
						break;
					}
					return;
				case 4:
					isInit = (byte)(1) != 0;
					hasLoggedEmptyWarning = (byte)(0) != 0;
					characterRadiusSqr = characterRadius * characterRadius;
					characterRadius2Sqr = characterRadius2 * characterRadius2;
					pillars.Clear();
					array = ((UnityEngine.Component)(this)).GetComponentsInChildren<MeshRenderer>();
					num3 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_01bd;
				case 8:
					if (num2 < pillarCount)
					{
						num = 6;
						break;
					}
					goto IL_01c9;
				case 10:
					{
						pillarsInitialized = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
						arraysCacheValid = (byte)(0) != 0;
						return;
					}
					IL_014d:
					num = 12;
					break;
					IL_01bd:
					num = 7;
					break;
					IL_0047:
					num = 1;
					break;
					IL_0278:
					num = 8;
					break;
					IL_01c9:
					num = 10;
					break;
				}
			}
		}

		public void Awake()
		{
			((PillarsManager)(this)).InitPillars();
			tempCharacterArray = new CharMaterialController[32];
			tempCharacterArraySize = 0;
		}

		private unsafe void OnEnable()
		{
						goto __obf_state_287_default;
			__obf_state_287_default:
				if (!((NativeList<float3>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _characterPos)))->IsCreated)
				{
					goto __obf_state_287_1;
				}
				goto IL_001e;
			__obf_state_287_0:
				if ((UnityEngine.Object)(StaticInstanceManager.instance) != (UnityEngine.Object)(null))
				{
					goto __obf_state_287_3;
				}
				return;
			__obf_state_287_1:
				_characterPos = new NativeList<float3>((AllocatorManager.AllocatorHandle)(Allocator)(4));
				goto IL_001e;
			__obf_state_287_3:
				{
					StaticInstanceManager.instance.pillarsJob = UpdatePillarsAlpha;
					return;
				}
			IL_001e:
				goto __obf_state_287_0;


		}

		private void UpdateCharacterCache()
		{
			int num = 21;
			int num4 = default;
			int num2 = default;
			CharacterData characterData = default;
			int count2 = default;
			int num3 = default;
			int num5 = default;
			int count = default;
			bool flag = default;
			CharMaterialController charMaterialController2 = default;
			List<CharMaterialController> list = default;
			while (true)
			{
				switch (num)
				{
				case 14:
				{
					CharMaterialController charMaterialController = tempCharacterArray[num4];
					characters.Add(charMaterialController);
					characterDataCache.Add(new CharacterData(charMaterialController));
					num4 = ExprUtility.Add((num4), (1));
					goto IL_018e;
				}
				case 1:
					arraysCacheValid = (byte)(0) != 0;
					((PillarsManager)(this)).ForceAllPillarsAlphaUpdate();
					goto IL_0251;
				case 25:
					num2 -= 1;
					goto IL_03a2;
				case 10:
					characterDataCache.Capacity = tempCharacterArraySize;
					characters.Capacity = tempCharacterArraySize;
					goto IL_0427;
				case 28:
					((PillarsManager.CharacterData)(characterData)).UpdateCachedPosition();
					goto IL_0251;
				case 17:
					arraysCacheValid = (byte)(0) != 0;
					((PillarsManager)(this)).ForceAllPillarsAlphaUpdate();
					goto IL_0345;
				case 2:
					characterDataCache.Clear();
					characters.Clear();
					if (characterDataCache.Capacity < tempCharacterArraySize)
					{
						num = 10;
						break;
					}
					goto IL_0427;
				case 23:
					count2 = characterDataCache.Count;
					num3 = 0;
					goto IL_041b;
				case 0:
					if ((object)characterDataCache[num3].controller != tempCharacterArray[num3])
					{
						goto IL_01cb;
					}
					num = 9;
					break;
				case 5:
					num = ((num5 < count) ? 24 : 18);
					break;
				case 18:
					flag = ((tempCharacterArraySize == characterDataCache.Count) ? 1 : 0) == 0;
					if (!flag)
					{
						num = 23;
						break;
					}
					goto IL_052d;
				case 4:
					characterData = characterDataCache[num2];
					num = ((!((PillarsManager.CharacterData)(characterData)).ValidateController()) ? 15 : 28);
					break;
				case 24:
					charMaterialController2 = list[num5];
					if ((UnityEngine.Object)(charMaterialController2) != (UnityEngine.Object)(null))
					{
						num = 22;
						break;
					}
					goto IL_025d;
				case 7:
					num = ((num4 >= tempCharacterArraySize) ? 17 : 14);
					break;
				case 22:
					tempCharacterArray[tempCharacterArraySize] = charMaterialController2;
					tempCharacterArraySize += 1;
					goto IL_025d;
				case 27:
					tempCharacterArraySize = 0;
					num5 = 0;
					goto IL_0301;
				case 8:
					num2 = characterDataCache.Count - ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_03a2;
				case 19:
					if (num3 < count2)
					{
						num = 0;
						break;
					}
					goto IL_01cb;
				case 6:
					num5 += 1;
					goto IL_0301;
				case 12:
					tempCharacterArray = new CharMaterialController[Mathf.NextPowerOfTwo((count))];
					goto IL_0400;
				case 16:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_018e;
				case 11:
					if (num3 >= tempCharacterArraySize)
					{
						goto IL_052d;
					}
					num = 19;
					break;
				case 15:
					characterDataCache.RemoveAt(num2);
					if (num2 < characters.Count)
					{
						num = 20;
						break;
					}
					goto IL_0275;
				case 13:
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_052d;
				default:
					list = ((CharMaterialControllerManager)(CharMaterialControllerManager.Instance)).GetCharMaterialControllers();
					count = list.Count;
					if (tempCharacterArray.Length < count)
					{
						num = 12;
						break;
					}
					goto IL_0400;
				case 9:
					num3 += 1;
					goto IL_041b;
				case 20:
					characters.RemoveAt(num2);
					goto IL_0275;
				case 26:
					if (num2 >= 0)
					{
						num = 4;
						break;
					}
					goto IL_0345;
				case 3:
					{
						((PillarsManager)(this)).UpdateCharacterArrayCache();
						return;
					}
					IL_01cb:
					num = 13;
					break;
					IL_0275:
					num = 1;
					break;
					IL_041b:
					num = 11;
					break;
					IL_0400:
					num = 27;
					break;
					IL_0301:
					num = 5;
					break;
					IL_018e:
					num = 7;
					break;
					IL_0345:
					num = 3;
					break;
					IL_025d:
					num = 6;
					break;
					IL_0427:
					num = 16;
					break;
					IL_052d:
					num = ((!flag) ? 8 : 2);
					break;
					IL_03a2:
					num = 26;
					break;
					IL_0251:
					num = 25;
					break;
				}
			}
		}

		private void UpdateCharacterArrayCache()
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 6:
					characterArray[num2] = characterDataCache[num2];
					num2 += 1;
					goto IL_002e;
				default:
					if (arraysCacheValid)
					{
						return;
					}
					num = 2;
					break;
				case 0:
					num2 = 0;
					goto IL_002e;
				case 7:
					num = ((num2 < characterCount) ? 6 : 5);
					break;
				case 3:
					if (characterArray.Length >= characterCount)
					{
						goto IL_0075;
					}
					goto IL_00d9;
				case 2:
					characterCount = characterDataCache.Count;
					if (characterArray != null)
					{
						num = 3;
						break;
					}
					goto IL_00d9;
				case 4:
					characterArray = new CharacterData[Mathf.Max((characterCount), (12))];
					goto IL_0075;
				case 5:
					{
						arraysCacheValid = (byte)(1) != 0;
						return;
					}
					IL_00d9:
					num = 4;
					break;
					IL_0075:
					num = 0;
					break;
					IL_002e:
					num = 7;
					break;
				}
			}
		}

		private void ForceAllPillarsAlphaUpdate()
		{
			int num2 = default;
						goto __obf_state_288_default;
			__obf_state_288_5:
				num2 = 0;
				goto IL_0026;
			__obf_state_288_1:
				num2 += ExprUtility.Xor((-2097817526), (-2097817525));
				goto IL_0026;
			__obf_state_288_default:
				if (pillarArray == null)
				{
					return;
				}
				goto __obf_state_288_5;
			__obf_state_288_2:
				if (pillarArray[num2] != null)
				{
					goto __obf_state_288_3;
				}
				goto IL_005e;
			__obf_state_288_3:
				pillarArray[num2].hasValidAlpha = (byte)(0) != 0;
				goto IL_005e;
			__obf_state_288_4:
				{
					if (num2 < pillarCount)
					{
						goto __obf_state_288_2;
					}
					return;
				}
			IL_005e:
				goto __obf_state_288_1;
			IL_0026:
				goto __obf_state_288_4;


		}

		public void UpdatePillarsAlpha(NativeList<float3> pillarsPos, NativeList<float> outputAlphas)
		{
			IJobExtensions.Run((new UpdatePillarsAlphaJob
			{
				PillarPositions = pillarsPos,
				CharacterPositions = _characterPos,
				CharacterRadiusSqr = characterRadiusSqr,
				CharacterRadius2Sqr = characterRadius2Sqr,
				CharacterRadius = characterRadius,
				CharacterRadius2 = characterRadius2,
				AlphaPower = alphaPower,
				AlphaPower2 = alphaPower2,
				OutputAlpha = outputAlphas
			}));
		}

		public unsafe void Update()
		{
			int num = 30;
			float num3 = default;
			float num4 = default;
			float num10 = default;
			bool flag = default;
			CharacterData characterData2 = default;
			float cachedPosX = default;
			float cachedPosZ = default;
			int num5 = default;
			PillarData pillarData = default;
			CharacterData characterData = default;
			int num7 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 25:
					if (needsCharacterUpdate)
					{
						goto IL_048a;
					}
					num = 22;
					break;
				case 8:
				{
					float num6 = ExprUtility.Divide((Mathf.Sqrt((num3)) - characterRadius), (characterRadius2 - characterRadius));
					num4 = Mathf.Pow((ExprUtility.Subtract((1908845755), (num6))), (alphaPower2));
					goto IL_0201;
				}
				case 28:
					((PillarsManager)(this)).UpdateCharacterArrayCache();
					goto IL_0287;
				case 14:
					num4 = Mathf.Pow((Mathf.Sqrt((num3)) / characterRadius), (alphaPower));
					goto IL_0201;
				case 3:
					num3 = num10;
					flag = (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
					goto IL_020d;
				case 23:
					num = ((!(num3 < characterRadiusSqr)) ? 27 : 14);
					break;
				case 29:
				{
					float num8 = ExprUtility.Subtract((characterData2.cachedPosX), (cachedPosX));
					float num9 = characterData2.cachedPosZ - cachedPosZ;
					num10 = num8 * num8 + num9 * num9;
					if (num10 < num3)
					{
						num = 3;
						break;
					}
					goto IL_020d;
				}
				case 22:
					if (!arraysCacheValid)
					{
						num = 7;
						break;
					}
					goto IL_00b7;
				case 32:
					if (!isDebug)
					{
						return;
					}
					num = 33;
					break;
				case 20:
					num5 += 1;
					goto IL_019e;
				case 27:
					num = ((num3 < characterRadius2Sqr) ? 8 : 10);
					break;
				case 13:
					((PillarsManager)(this)).SetPillarAlphaIfNeeded((PillarsManager.PillarData)(pillarData), (1908845755));
					goto IL_00ab;
				case 34:
					if ((UnityEngine.Object)(characterData.cachedTransform) != (UnityEngine.Object)(null))
					{
						num = 17;
						break;
					}
					goto IL_057f;
				default:
					((PillarsManager)(this)).InitPillars();
					frameCounter += 1;
					if (frameCounter % characterUpdateFrequency != 0)
					{
						num = 25;
						break;
					}
					goto IL_048a;
				case 16:
					if (!arraysCacheValid)
					{
						num = 28;
						break;
					}
					goto IL_0287;
				case 31:
					if (pillarArray != null)
					{
						num = 6;
						break;
					}
					goto IL_0573;
				case 2:
					((PillarsManager)(this)).SetPillarAlphaIfNeeded((PillarsManager.PillarData)(pillarData), (num4));
					goto IL_00ab;
				case 24:
					characterData = characterArray[num7];
					((PillarsManager.CharacterData)(characterData)).UpdateCachedPosition();
					if (characterData.isValid)
					{
						num = 34;
						break;
					}
					goto IL_057f;
				case 21:
					cachedPosX = pillarData.cachedPosX;
					cachedPosZ = pillarData.cachedPosZ;
					num5 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_019e;
				case 26:
					if (num2 < pillarCount)
					{
						num = 18;
						break;
					}
					return;
				case 9:
					if (num7 < characterCount)
					{
						num = 24;
						break;
					}
					goto IL_02d1;
				case 5:
					num7 = ExprUtility.Add((num7), (1));
					goto IL_0393;
				case 7:
					((PillarsManager)(this)).UpdateCharacterArrayCache();
					goto IL_00b7;
				case 33:
					if (hasLoggedEmptyWarning)
					{
						return;
					}
					num = 1;
					break;
				case 11:
					num2 += 1;
					goto IL_0536;
				case 0:
					((NativeList<float3>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _characterPos)))->Clear();
					num7 = 0;
					goto IL_0393;
				case 1:
					hasLoggedEmptyWarning = (byte)(1) != 0;
					Log.LogWarning((string)("[PillarsManager] " + ((UnityEngine.Object)(this)).name + " 存在某些数据为空，开关一下脚本"));
					return;
				case 19:
					characterData2 = characterArray[num5];
					if (characterData2.isValid)
					{
						num = 29;
						break;
					}
					goto IL_020d;
				case 10:
					num4 = 1913848805;
					goto IL_0201;
				case 12:
					if (num5 >= characterCount)
					{
						if (!flag)
						{
							num4 = 1908845755;
							goto IL_0201;
						}
						num = 23;
						break;
					}
					num = 19;
					break;
				case 4:
					lastFrameUpdatedPillars = 0;
					num2 = 0;
					goto IL_0536;
				case 6:
					if (pillarCount != 0)
					{
						num = 4;
						break;
					}
					goto IL_0573;
				case 15:
					((PillarsManager)(this)).UpdateCharacterCache();
					needsCharacterUpdate = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					goto IL_02d1;
				case 18:
					pillarData = pillarArray[num2];
					num3 = 198212703;
					flag = (byte)(0) != 0;
					num = ((characterCount == 0) ? 13 : 21);
					break;
				case 17:
					{
						ref NativeList<float3> characterPos = ref _characterPos;
						float3 float5 = (float3)(((Transform)(characterData.cachedTransform)).position);
						((NativeList<float3>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref characterPos)))->Add(in *(float3*)((UIntPtr)(&float5)));
						goto IL_057f;
					}
					IL_019e:
					num = 12;
					break;
					IL_0287:
					num = 31;
					break;
					IL_0536:
					num = 26;
					break;
					IL_00b7:
					num = 0;
					break;
					IL_0393:
					num = 9;
					break;
					IL_02d1:
					num = 16;
					break;
					IL_0201:
					num = 2;
					break;
					IL_0573:
					num = 32;
					break;
					IL_048a:
					num = 15;
					break;
					IL_020d:
					num = 20;
					break;
					IL_057f:
					num = 5;
					break;
					IL_00ab:
					num = 11;
					break;
				}
			}
		}

		private void SetPillarAlphaIfNeeded(PillarData pillar, float alphaValue)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					if (((PillarsManager.PillarData)(pillar)).NeedsAlphaUpdate((alphaValue)))
					{
						break;
					}
					return;
				case 0:
					((MaterialPropertyBlock)(pillar.propBlock)).SetFloat((CharDisFactor), (alphaValue));
					((Renderer)(pillar.pillarRenderer)).SetPropertyBlock((MaterialPropertyBlock)(pillar.propBlock));
					((PillarsManager.PillarData)(pillar)).UpdateCachedAlpha((alphaValue));
					lastFrameUpdatedPillars += 1;
					return;
				}
				num = 0;
			}
		}

		public void ForceCharacterUpdate()
		{
			needsCharacterUpdate = (byte)(1) != 0;
			arraysCacheValid = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			((PillarsManager)(this)).ForceAllPillarsAlphaUpdate();
		}

		public void OnValidate()
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					characterRadiusSqr = characterRadius * characterRadius;
					characterRadius2Sqr = ExprUtility.Multiply((characterRadius2), (characterRadius2));
					((PillarsManager)(this)).ForceAllPillarsAlphaUpdate();
					return;
				}
				if (Application.isPlaying)
				{
					num = 1;
					continue;
				}
				return;
			}
		}

		private unsafe void OnDestroy()
		{
						goto __obf_state_289_default;
			__obf_state_289_0:
				((NativeList<float3>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _characterPos)))->Dispose();
				goto IL_001e;
			__obf_state_289_default:
				characterArray = null;
				pillarArray = null;
				tempCharacterArray = null;
				characterDataCache.Clear();
				pillarCount = 0;
				characterCount = 0;
				tempCharacterArraySize = ExprUtility.Multiply((-1691519837), (0));
				arraysCacheValid = (byte)(0) != 0;
				isInit = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				if (((NativeList<float3>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _characterPos)))->IsCreated)
				{
					goto __obf_state_289_0;
				}
				goto IL_001e;
			__obf_state_289_1:
				StaticInstanceManager.instance.pillarsJob = null;
				return;
			__obf_state_289_3:
				{
					if ((UnityEngine.Object)(StaticInstanceManager.instance) != (UnityEngine.Object)(null))
					{
						goto __obf_state_289_1;
					}
					return;
				}
			IL_001e:
				goto __obf_state_289_3;


		}

		private unsafe void OnDisable()
		{
						goto __obf_state_290_default;
			__obf_state_290_0:
				if ((UnityEngine.Object)(StaticInstanceManager.instance) != (UnityEngine.Object)(null))
				{
					goto __obf_state_290_1;
				}
				return;
			__obf_state_290_default:
				characterArray = null;
				pillarArray = null;
				characterDataCache.Clear();
				pillarCount = 0;
				characterCount = 0;
				tempCharacterArraySize = 0;
				arraysCacheValid = (byte)(0) != 0;
				isInit = (byte)(0) != 0;
				if (((NativeList<float3>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _characterPos)))->IsCreated)
				{
					goto __obf_state_290_2;
				}
				goto IL_00ec;
			__obf_state_290_2:
				((NativeList<float3>*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref _characterPos)))->Dispose();
				goto IL_00ec;
			__obf_state_290_1:
				{
					StaticInstanceManager.instance.pillarsJob = null;
					return;
				}
			IL_00ec:
				goto __obf_state_290_0;


		}
	}
}
