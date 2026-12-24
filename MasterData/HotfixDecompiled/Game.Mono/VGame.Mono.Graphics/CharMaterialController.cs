namespace VGame.Mono.Graphics
{
	[ExecuteInEditMode]
	public class CharMaterialController : MonoBehaviour, IController, ICustomJob, IDynamicSmearHost
	{
		public enum PropType
		{
			Default,
			CharacterProp,
			SceneProp
		}

		public enum ShadowObjectSize
		{
			None,
			Small,
			Large
		}

		public enum RimLightingMode
		{
			ScreenSpace = 0,
			Story = 2,
			Battle = 3
		}

		[Flags]
		public enum RimLightIndependentParameter
		{
			[InspectorName("无")]
			None = 0,
			[InspectorName("边缘光颜色")]
			RimlightColor = 2,
			[InspectorName("边缘光强度")]
			MixAmount = 4,
			[InspectorName("边缘光颜色混合")]
			RimColorMixAmount = 8,
			[InspectorName("边缘光方向性开关")]
			UseRimDir = 0x10,
			[InspectorName("边缘光方向")]
			RimLightDir = 0x20,
			[InspectorName("边缘光宽度")]
			RimWidth = 0x40,
			[InspectorName("边缘光阈值")]
			RimThreshold = 0x80,
			[InspectorName("边缘光衰减")]
			WorldSpaceRimPower = 0x100,
			[InspectorName("边缘范围偏移")]
			WorldSpaceRimOffset = 0x200,
			[InspectorName("背光区边缘光强度")]
			RimShadowIntensity = 0x800
		}

		[Flags]
		public enum BattleRimLightIndependentParameter
		{
			[InspectorName("无")]
			None = 0,
			[InspectorName("受光区边缘光强度")]
			MixAmount = 1,
			[InspectorName("背光区边缘光强度")]
			RimShadowIntensity = 2,
			[InspectorName("边缘光方向性开关")]
			UseRimDir = 4,
			[InspectorName("边缘光方向")]
			RimLightDir = 8,
			[InspectorName("受光侧颜色")]
			LitColor = 0x10,
			[InspectorName("受光侧范围")]
			LitRange = 0x20,
			[InspectorName("背光侧颜色")]
			ShadowColor = 0x40,
			[InspectorName("背光侧范围")]
			ShadowRange = 0x80,
			[InspectorName("明暗分界")]
			SplitRange = 0x100
		}

		[Flags]
		public enum FaceRimLightIndependentParameter
		{
			[InspectorName("无")]
			None = 0,
			[InspectorName("边缘光颜色")]
			RimlightColor = 1,
			[InspectorName("边缘光强度")]
			MixAmount = 2,
			[InspectorName("背光区边缘光强度")]
			RimShadowIntensity = 4,
			[InspectorName("边缘光颜色混合")]
			RimColorMixAmount = 8,
			[InspectorName("边缘光方向性开关")]
			UseRimDir = 0x10,
			[InspectorName("边缘光方向")]
			RimLightDir = 0x20,
			[InspectorName("边缘光衰减")]
			WorldSpaceRimPower = 0x40,
			[InspectorName("边缘范围偏移")]
			WorldSpaceRimOffset = 0x80
		}

		public enum FaceShadowLockMode
		{
			不锁定,
			锁定左侧,
			锁定右侧
		}

		public enum MaterialType
		{
			None = -1,
			Body = 0,
			Face = 1,
			Hair = 2,
			Weapon = 3,
			Glass = 4,
			Ribbon = 5,
			Eye = 6,
			Big_Body = 1000,
			Big_Face = 1001,
			Big_Hair = 1002,
			Big_Weapon = 1003,
			Weapon01 = 2000,
			Weapon02 = 2001,
			All = 999999999
		}

		public class CharacterRendererData
		{
			public Renderer renderer;

			public MaterialType materialType;

			public MaterialPropertyBlock propertyBlock;

			public bool isHeadExtend;

			public bool isMeshFlag;

			public CharMatIDParamsMono matIDParamsMono;

			public bool isEnabled;

			public bool ignoreLocalOverlayColor;

			public bool isOverlayIgnored;

			public int outlineColorOverrideMask;

			public Color[] outlineColorOverrideValues;

			public string rendererName;

			public Material[] copiedMaterials;

			public void CopyMaterials()
			{
				if ((UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
				{
					return;
				}
				Material[] array = ((Renderer)(renderer)).sharedMaterials;
				bool flag = array != null && array.Length != 0;
				if (flag)
				{
					for (int i = 0; i < array.Length; i++)
					{
						if ((UnityEngine.Object)(array[i]) != (UnityEngine.Object)(null) && !((UnityEngine.Object)(array[i])).name.EndsWith("(Instance)", StringComparison.Ordinal))
						{
							flag = false;
							break;
						}
					}
				}
				if (flag)
				{
					copiedMaterials = array;
					return;
				}
				Material[] array2 = ((Renderer)(renderer)).materials;
				((Renderer)(renderer)).sharedMaterials = (array2);
				copiedMaterials = array2;
			}

			public void ReleaseCopiedMaterials()
			{
				if ((UnityEngine.Object)(matIDParamsMono) != (UnityEngine.Object)(null))
				{
					((CharMatIDParamsMono)(matIDParamsMono)).ReleaseShadowMaterialInstances((CharMaterialController.CharacterRendererData)(this), (CharMateialTransfer)(null), ((1)) != 0);
				}
				if (copiedMaterials == null)
				{
					return;
				}
				for (int i = 0; i < copiedMaterials.Length; i++)
				{
					if ((UnityEngine.Object)(copiedMaterials[i]) != (UnityEngine.Object)(null))
					{
						UnityEngine.Object.Destroy((UnityEngine.Object)(copiedMaterials[i]));
					}
				}
				copiedMaterials = null;
			}
		}

		private struct SkinMeshInfo
		{
			public Mesh SkinnedMesh;

			public Bounds SkinnedLocalBounds;

			public Material[] SkinnedMaterials;

			public Material[] CopiedSpMaterials;

			public bool HasOriginalMatIDParams;

			public List<MatIDParamsData> OriginalMatIDShaderDatas;

			public CharMatIDParamsMono AddedMatIDParamsMono;
		}

		public enum EPartType
		{
			Body,
			Weapon
		}

		[Serializable]
		public struct MatIdShadowColorPair
		{
			public CharacterLightColor Shallow;

			public CharacterLightColor Shadow;
		}

		[Serializable]
		public struct MatIdShadowColors
		{
			public MatIdShadowColorPair MatId1;

			public MatIdShadowColorPair MatId2;

			public MatIdShadowColorPair MatId3;

			public MatIdShadowColorPair MatId4;

			public MatIdShadowColorPair MatId5;

			public static MatIdShadowColors CreateDefault()
			{
				MatIdShadowColorPair matIdShadowColorPair = new MatIdShadowColorPair
				{
					Shallow = new CharacterLightColor
					{
						value = new Color(0.8f, 0.8f, 0.8f, 1f)
					},
					Shadow = new CharacterLightColor
					{
						value = new Color(0.6f, 0.6f, 0.6f, 1f)
					}
				};
				return new MatIdShadowColors
				{
					MatId1 = matIdShadowColorPair,
					MatId2 = matIdShadowColorPair,
					MatId3 = matIdShadowColorPair,
					MatId4 = matIdShadowColorPair,
					MatId5 = matIdShadowColorPair
				};
			}

			public readonly MatIdShadowColorPair GetMatId(int index)
			{
				return index switch
				{
					0 => MatId1, 
					1 => MatId2, 
					2 => MatId3, 
					3 => MatId4, 
					4 => MatId5, 
					_ => throw new ArgumentOutOfRangeException("index"), 
				};
			}

			public void SetMatId(int index, MatIdShadowColorPair value)
			{
				switch (index)
				{
				case 0:
					MatId1 = value;
					break;
				case 1:
					MatId2 = value;
					break;
				case 2:
					MatId3 = value;
					break;
				case 3:
					MatId4 = value;
					break;
				case 4:
					MatId5 = value;
					break;
				default:
					throw new ArgumentOutOfRangeException("index");
				}
			}
		}

		[Serializable]
		public class SceneLightDataEntry
		{
			[Tooltip("当前战斗场景的 scene_reskey 包含此字符串时生效，如 205_BattleField04")]
			public string sceneKey;

			public CharacterLightData lightData;
		}

		public delegate void GetObjInScreenInfoDelegate(GameObject go, out float dis, out float angle);

		private struct CutsceneLightBlendValues
		{
			public Vector3 mainLightDir;

			public Vector3 mainLightShadowDir;

			public Vector3 weaponMainLightDir;

			public Vector3 hairMainLightDir;

			public Color mainlightColor;

			public Color localShadowColor;

			public Color localLightColor;

			public CharacterLightFloat albedoSmoothness;

			public CharacterLightFloat outlineWidth;

			public float baseOutlineWidth;

			public MatIdShadowColors bodyShadowColors;

			public MatIdShadowColors hairShadowColors;

			public float screenSpaceRimIntensity;

			public Color screenSpaceRimColor;

			public Vector3 screenSpaceRimLightDir;

			public float screenSpaceRimBacklightSoftness;

			public Color rimlightColor;

			public float mixAmount;

			public float rimShadowIntensity;

			public float rimColorMixAmount;

			public Vector3 rimLightDir;

			public float rimWidth;

			public float rimThreshold;

			public float worldSpaceRimPower;

			public float worldSpaceRimOffset;

			public Color battleRimLitColor;

			public Vector2 battleRimLitRange;

			public Color battleRimShadowColor;

			public Vector2 battleRimShadowRange;

			public Vector2 battleRimSplitRange;

			public BattleRimLightIndependentParameter hairBattleRimLightParameters;

			public Color hairBattleRimLitColor;

			public Vector2 hairBattleRimLitRange;

			public Color hairBattleRimShadowColor;

			public Vector2 hairBattleRimShadowRange;

			public Vector2 hairBattleRimSplitRange;

			public Color hairRimlightColor;

			public float hairMixAmount;

			public float hairRimShadowIntensity;

			public float hairRimColorMixAmount;

			public Vector3 hairRimLightDir;

			public float hairRimWidth;

			public float hairRimThreshold;

			public float hairWorldSpaceRimPower;

			public float hairWorldSpaceRimOffset;

			public float diffuseBiasBias;

			public float fixSDFBias;

			public CharacterLightHDRColor faceLocalLightColor;

			public CharacterLightHDRColor faceLocalShadowColor;

			public bool useFaceAlbedoSmoothnessSplit;

			public float faceAlbedoSmoothness;

			public bool useFaceSDFAngleLimit;

			public float faceSDFFrontLimitAngle;

			public float faceSDFBackLimitAngle;

			public Color eyeColor;

			public float eyeLightAmount;

			public float eyeShadowLightAmount;

			public Color eyeShadowColor;

			public Color fringeShadowColor;

			public float screenOffsetScaleX;

			public float screenOffsetScaleY;

			public float selfShadow;

			public Vector3 capsuleAOShadowDir;

			public float caoShadowIntensity;

			public float caoShadowSharpness;

			public void Capture(CharMaterialController c)
			{
				mainLightDir = c.MainLightDir;
				mainLightShadowDir = c.MainLightShadowDir;
				weaponMainLightDir = c.WeaponMainLightDir;
				hairMainLightDir = c.HairMainLightDir;
				mainlightColor = c.MainlightColor;
				localShadowColor = c.localShadowColor;
				localLightColor = c.localLightColor;
				albedoSmoothness = c.albedoSmoothness;
				outlineWidth = c.outlineWidth;
				baseOutlineWidth = c.baseOutlineWidth;
				bodyShadowColors = c.BodyShadowColors;
				hairShadowColors = c.HairShadowColors;
				screenSpaceRimIntensity = c.ScreenSpaceRimIntensity;
				screenSpaceRimColor = c.ScreenSpaceRimColor;
				screenSpaceRimLightDir = c.ScreenSpaceRimLightDir;
				screenSpaceRimBacklightSoftness = c.ScreenSpaceRimBacklightSoftness;
				rimlightColor = c.RimlightColor;
				mixAmount = c.MixAmount;
				rimShadowIntensity = c.RimShadowIntensity;
				rimColorMixAmount = c.RimColorMixAmount;
				rimLightDir = c.RimLightDir;
				rimWidth = c.RimWidth;
				rimThreshold = c.RimThreshold;
				worldSpaceRimPower = c.WorldSpaceRimPower;
				worldSpaceRimOffset = c.WorldSpaceRimOffset;
				battleRimLitColor = c.BattleRimLitColor;
				battleRimLitRange = c.BattleRimLitRange;
				battleRimShadowColor = c.BattleRimShadowColor;
				battleRimShadowRange = c.BattleRimShadowRange;
				battleRimSplitRange = c.BattleRimSplitRange;
				hairBattleRimLightParameters = (((CharMaterialController)(c)).IsBattleRim() ? c.hairBattleRimLightParameters : BattleRimLightIndependentParameter.None);
				hairBattleRimLitColor = c.HairBattleRimLitColor;
				hairBattleRimLitRange = c.HairBattleRimLitRange;
				hairBattleRimShadowColor = c.HairBattleRimShadowColor;
				hairBattleRimShadowRange = c.HairBattleRimShadowRange;
				hairBattleRimSplitRange = c.HairBattleRimSplitRange;
				hairRimlightColor = c.HairRimlightColor;
				hairMixAmount = c.HairMixAmount;
				hairRimShadowIntensity = c.HairRimShadowIntensity;
				hairRimColorMixAmount = c.HairRimColorMixAmount;
				hairRimLightDir = c.HairRimLightDir;
				hairRimWidth = c.HairRimWidth;
				hairRimThreshold = c.HairRimThreshold;
				hairWorldSpaceRimPower = c.HairWorldSpaceRimPower;
				hairWorldSpaceRimOffset = c.HairWorldSpaceRimOffset;
				diffuseBiasBias = c.DiffuseBiasBias;
				fixSDFBias = c.FixSDFBias;
				faceLocalLightColor = c.faceLocalLightColor;
				faceLocalShadowColor = c.faceLocalShadowColor;
				useFaceAlbedoSmoothnessSplit = c.UseFaceAlbedoSmoothnessSplit;
				faceAlbedoSmoothness = c.FaceAlbedoSmoothness;
				useFaceSDFAngleLimit = c.UseFaceSDFAngleLimit;
				faceSDFFrontLimitAngle = c.FaceSDFFrontLimitAngle;
				faceSDFBackLimitAngle = c.FaceSDFBackLimitAngle;
				eyeColor = c.EyeColor;
				eyeLightAmount = c.EyeLightAmount;
				eyeShadowLightAmount = c.EyeShadowLightAmount;
				eyeShadowColor = c.EyeShadowColor;
				fringeShadowColor = c.FringeShadowColor;
				screenOffsetScaleX = c.ScreenOffsetScaleX;
				screenOffsetScaleY = c.ScreenOffsetScaleY;
				selfShadow = c.SelfShadow;
				capsuleAOShadowDir = c.CapsuleAOShadowDir;
				caoShadowIntensity = c.caoShadowIntensity;
				caoShadowSharpness = c.caoShadowSharpness;
			}
		}

		private sealed class CutsceneLightBlendRuntime
		{
			public bool active;

			public float weight;

			public bool startValid;

			public CharacterLightData startFrom;

			public CharacterLightData startTo;

			public CutsceneLightBlendValues start;
		}

		private sealed class OutlineMaterialState
		{
			public Material material;

			public Shader shader;

			public Color[] originalColors;

			public Color[] appliedColors;

			public int propertyMask;

			public int appliedMask;
		}

		public sealed class SkillFaceOverlay
		{
			public Color value = Color.white;

			public bool isOverride;

			private int? _colorOwner;

			private int? _switchOwner;

			public CharacterLightHDRColor Resolve(CharacterLightHDRColor original)
			{
				if (_colorOwner.HasValue)
				{
					original.value = value;
					original.isOverride = true;
				}
				if (_switchOwner.HasValue)
				{
					original.isOverride = isOverride;
				}
				return original;
			}

			public void Bind(int sourceId, bool colorKeyed, bool switchKeyed)
			{
				if (colorKeyed)
				{
					_colorOwner = sourceId;
				}
				else if (_colorOwner == sourceId)
				{
					_colorOwner = null;
				}
				if (switchKeyed)
				{
					_switchOwner = sourceId;
				}
				else if (_switchOwner == sourceId)
				{
					_switchOwner = null;
				}
			}

			public void Reset()
			{
				_colorOwner = (_switchOwner = null);
			}
		}

		private sealed class ShadowBlockState
		{
			public MaterialPropertyBlock[] originals;

			public bool applied;
		}

		private struct KeywordBits
		{
			public int Bits;

			public int Known;

			public int ShaderId;
		}

		private struct CachedKeyword
		{
			public LocalKeyword Keyword;

			public bool Valid;
		}

		[StructLayout(LayoutKind.Explicit)]
		private struct MatFloatBits
		{
			[FieldOffset(0)]
			public float F;

			[FieldOffset(0)]
			public int I;
		}

		[CompilerGenerated]
		private sealed class <GetMaterialTypeDropdownFor>d__790 : IEnumerable<ValueDropdownItem<MaterialType>>, IEnumerable, IEnumerator<ValueDropdownItem<MaterialType>>, IEnumerator, IDisposable
		{
			private int <>1__state;

			private ValueDropdownItem<MaterialType> <>2__current;

			private int <>l__initialThreadId;

			public CharMaterialController <>4__this;

			private List<KeyValuePair<MaterialType, int>>.Enumerator <>7__wrap1;

			ValueDropdownItem<MaterialType> IEnumerator<ValueDropdownItem<MaterialType>>.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			object IEnumerator.Current
			{
				[DebuggerHidden]
				get
				{
					return <>2__current;
				}
			}

			[DebuggerHidden]
			public <GetMaterialTypeDropdownFor>d__790(int <>1__state)
			{
				this.<>1__state = <>1__state;
				<>l__initialThreadId = Environment.CurrentManagedThreadId;
			}

			[DebuggerHidden]
			void IDisposable.Dispose()
			{
				int num = <>1__state;
				if (num == -3 || num == 1)
				{
					try
					{
					}
					finally
					{
						((CharMaterialController.<GetMaterialTypeDropdownFor>d__790)(this)).<>m__Finally1();
					}
				}
			}

			private bool MoveNext()
			{
				try
				{
					int num = <>1__state;
					CharMaterialController charMaterialController = <>4__this;
					switch (num)
					{
					default:
						return false;
					case 0:
						<>1__state = -1;
						<>7__wrap1 = ((CharMaterialController)(charMaterialController)).CollectMaterialTypeCounts().GetEnumerator();
						<>1__state = -3;
						break;
					case 1:
						<>1__state = -3;
						break;
					}
					if (<>7__wrap1.MoveNext())
					{
						KeyValuePair<MaterialType, int> current = <>7__wrap1.Current;
						<>2__current = new ValueDropdownItem<MaterialType>($"{current.Key}({current.Value}个Renderer)", current.Key);
						<>1__state = 1;
						return true;
					}
					((CharMaterialController.<GetMaterialTypeDropdownFor>d__790)(this)).<>m__Finally1();
					<>7__wrap1 = default;
					return false;
				}
				catch
				{
					//try-fault
					((IDisposable)(this)).Dispose();
					throw;
				}
			}

			bool IEnumerator.MoveNext()
			{
				//ILSpy generated this explicit interface implementation from .override directive in MoveNext
				return this.MoveNext();
			}

			private void <>m__Finally1()
			{
				<>1__state = -1;
				((IDisposable)<>7__wrap1/*cast due to constrained. prefix*/).Dispose();
			}

			[DebuggerHidden]
			void IEnumerator.Reset()
			{
				throw new NotSupportedException();
			}

			[DebuggerHidden]
			IEnumerator<ValueDropdownItem<MaterialType>> IEnumerable<ValueDropdownItem<MaterialType>>.GetEnumerator()
			{
				<GetMaterialTypeDropdownFor>d__790 result;
				if (<>1__state == -2 && <>l__initialThreadId == Environment.CurrentManagedThreadId)
				{
					<>1__state = 0;
					result = this;
				}
				else
				{
					result = new <GetMaterialTypeDropdownFor>d__790(0)
					{
						<>4__this = <>4__this
					};
				}
				return result;
			}

			[DebuggerHidden]
			IEnumerator IEnumerable.GetEnumerator()
			{
				return ((IEnumerable<ValueDropdownItem<CharMaterialController.MaterialType>>)(this)).GetEnumerator();
			}
		}

		public PropType propType;

		public ShadowObjectSize shadowObjectSize;

		public CharacterRendererData[] CharacterRenderers;

		[SerializeField]
		public AddLightBlendMode addLightBlendMode;

		public int characterID;

		[SerializeField]
		private bool bSplitScreenDissolve;

		[SerializeField]
		private bool DissolveFaceDir;

		private int tempCharacterID = -1;

		private static readonly Dictionary<int, Color> globalIdColorMap = new Dictionary<int, Color>();

		private static readonly Regex idRegex = new Regex("_(\\d{1,8})$", RegexOptions.Compiled);

		private Vector3 MainCamRotation = new Vector3(0f, 0f, 0f);

		private Quaternion followCameraRotation = Quaternion.identity;

		private Vector3 MainLightDirWithRotation = new Vector3(11f, 200f, 0f);

		private float effectiveFollowCameraYaw;

		[SerializeField]
		public bool disableGlobalLight;

		[SerializeField]
		public bool useMaterialLight = true;

		[SerializeField]
		public bool useMaterialLightShadow = true;

		[Tooltip("与“主光源是否跟随相机旋转”互斥，只能选择其中一个")]
		[SerializeField]
		public bool IsLightFollowCam;

		[Tooltip("与“主光源是否跟随角色旋转”互斥，只能选择其中一个")]
		[SerializeField]
		public bool IsLightFollowCamera;

		[Tooltip("开启后按相机完整 3D 旋转（含俯仰与滚转）变换材质主光方向，不再叠加水平方位偏移；适用于挂在相机下的 3D UI（如手机、Pad），不影响角色投影与 Capsule AO")]
		[SerializeField]
		public bool FollowCameraFullRotation;

		[Tooltip("开启后，每个角色按自身被相机观察的水平方位计算主光、角色投影和 Capsule AO；关闭时保持原有统一 Camera Yaw 方案")]
		[SerializeField]
		public bool MaintainCharacterLightDarkSeparation = true;

		[SerializeField]
		public bool DisableSceneShadow;

		[SerializeField]
		public bool EnableSceneShadow_Face;

		[ColorUsage(true, true)]
		[SerializeField]
		public Color MainlightColor = Color.white;

		[SerializeField]
		public Vector3 MainLightDir = new Vector3(11f, 200f, 0f);

		[Tooltip("总开关。开启后按来光方向控制 N 图 B/A 手绘阴影淡化：右侧来光趋向 A，左侧来光趋向 B；关闭时固定使用 B 通道。")]
		[SerializeField]
		public bool HairPaintedShadowFollowMainLight;

		[Range(-0.5f, 0.5f)]
		[SerializeField]
		public float HairPaintedShadowDirectionBias;

		[SerializeField]
		public bool UseMainShadowDirSplit;

		[SerializeField]
		public Vector3 MainLightShadowDir = new Vector3(11f, 200f, 0f);

		[Tooltip("开启后武器部位（Weapon / Big_Weapon / Weapon01 / Weapon02）的材质主光方向改用下方独立方向，跟随角色/相机旋转规则与角色一致；不影响角色投影与胶囊体阴影方向，闭时与角色主光源方向一致")]
		[SerializeField]
		public bool UseWeaponMainLightDirSplit;

		[SerializeField]
		public Vector3 WeaponMainLightDir = new Vector3(11f, 200f, 0f);

		[Tooltip("开启后头发部位（Hair / Big_Hair）的材质主光方向改用下方独立方向，跟随角色/相机旋转规则与角色一致；头发手绘阴影跟随也使用该方向；不影响角色投影与胶囊体阴影方向，关闭时与角色主光源方向一致")]
		[SerializeField]
		public bool UseHairMainLightDirSplit;

		[SerializeField]
		public Vector3 HairMainLightDir = new Vector3(11f, 200f, 0f);

		[ColorUsage(true, true)]
		[SerializeField]
		public Color localLightColor = new Color(1f, 1f, 1f);

		[ColorUsage(true, true)]
		[SerializeField]
		public Color localShadowColor = new Color(1f, 1f, 1f);

		[Tooltip("点击添加后选择具体 Mesh；已添加项不会重复出现。仅屏蔽角色主光颜色、亮部叠加色和暗部叠加色，主光方向、N·L 明暗分层、场景阴影、角色自阴影及其他材质效果保持不变。")]
		[SerializeField]
		public List<Renderer> CantEffect = new List<Renderer>();

		[SerializeField]
		public CharacterLightFloat albedoSmoothness = new CharacterLightFloat
		{
			value = 0.1f
		};

		[SerializeField]
		public CharacterLightFloat outlineWidth = new CharacterLightFloat
		{
			value = 1f
		};

		[Tooltip("开启后，描边跟随角色缩放，特写限制过粗的线，远景保留细线。常规镜头沿用各材质的描边宽度；勾选描边宽度覆盖时使用覆盖值。")]
		[SerializeField]
		public bool ScaleOutlineWidthWithParent;

		[Tooltip("逐 Mesh 覆盖材质 Outline Color 1~5：勾选“覆盖”的槽位使用此处颜色，未勾选的槽位保持材质资产默认值（灰显为当前生效值）。灯光模板的描边颜色层按槽位优先于此处。只改描边颜色，不改描边宽度、描边 Pass 开关和全局描边染色。LOD0/LOD1 是不同 Mesh，需要分别配置。")]
		[SerializeField]
		public List<CharacterOutlineColorOverride> OutlineColorOverrides = new List<CharacterOutlineColorOverride>();

		[Tooltip("按 MatID 分别覆盖两阶阴影色；勾选后写入 Renderer 属性块，关闭后停止写入并保留最后一次覆盖值。")]
		public MatIdShadowColors BodyShadowColors = CharMaterialController.MatIdShadowColors.CreateDefault();

		[Tooltip("按 MatID 分别覆盖两阶阴影色；勾选后写入 Renderer 属性块，关闭后停止写入并保留最后一次覆盖值。")]
		public MatIdShadowColors HairShadowColors = CharMaterialController.MatIdShadowColors.CreateDefault();

		[SerializeField]
		public bool Use360SDF = true;

		[Range(-1f, 1f)]
		[SerializeField]
		public float DiffuseBiasBias;

		[SerializeField]
		public bool UseFixSDF;

		[Range(0f, 1f)]
		[SerializeField]
		public float FixSDFBias = 0.15f;

		[SerializeField]
		private FaceShadowLockMode LockFaceShadowSide;

		[SerializeField]
		private bool FixFace;

		[Tooltip("勾选后脸部（Face / Big_Face / Eye）使用此亮部叠加颜色；未勾选时沿用“角色主光源设置”的亮部叠加颜色。列入“忽略主光及明暗叠加色”的 Mesh 不受影响。")]
		[SerializeField]
		public CharacterLightHDRColor faceLocalLightColor = new CharacterLightHDRColor
		{
			value = Color.white
		};

		[Tooltip("勾选后脸部（Face / Big_Face / Eye）使用此暗部叠加颜色；未勾选时沿用“角色主光源设置”的暗部叠加颜色。列入“忽略主光及明暗叠加色”的 Mesh 不受影响。")]
		[SerializeField]
		public CharacterLightHDRColor faceLocalShadowColor = new CharacterLightHDRColor
		{
			value = Color.white
		};

		[Tooltip("开启后脸部改用下方独立的明暗过渡软硬程度；关闭时与“角色主光源设置”的明暗过渡软硬程度一致。")]
		[SerializeField]
		public bool UseFaceAlbedoSmoothnessSplit;

		[Range(0f, 1f)]
		[SerializeField]
		public float FaceAlbedoSmoothness = 0.1f;

		[Tooltip("仅在“主光源跟随相机旋转”和“维持角色明暗区分”都开启时生效。光与脸正前方的水平夹角落在下面两个角度之间时，脸部光方向吸附到较近的一端（越过中点才切换），避免 SDF 图出现三角区、阴阳脸；身体不受影响。软硬程度或偏移值使某一端超出 0°~180° 时只吸附到另一端，两端都超出时不吸附。")]
		[SerializeField]
		public bool UseFaceSDFAngleLimit;

		[Tooltip("夹角超过此值开始出现三角区。按明暗过渡软硬程度、明暗交界线偏移值都为 0 时测得的角度填写，运行时自动扣除过渡带。CombatFemale L/M 实测 40，S 约 34。")]
		[Range(0f, 180f)]
		[SerializeField]
		public float FaceSDFFrontLimitAngle = 40f;

		[Tooltip("夹角低于此值会出现阴阳脸。按明暗交界线偏移值为 0 时测得的角度填写。CombatFemale L/M 实测 94.75，S 约 87.5。")]
		[Range(0f, 180f)]
		[SerializeField]
		public float FaceSDFBackLimitAngle = 94.75f;

		[SerializeField]
		public bool isControlEyeColor;

		[ColorUsage(true, true)]
		[SerializeField]
		public Color EyeColor = new Color(1f, 1f, 1f, 1f);

		[Range(0f, 1f)]
		[SerializeField]
		public float EyeLightAmount;

		[Range(0f, 1f)]
		[SerializeField]
		public float EyeShadowLightAmount;

		[ColorUsage(true, true)]
		[SerializeField]
		public Color EyeShadowColor = new Color(0.8f, 0.8f, 0.8f, 1f);

		[SerializeField]
		public bool isControlFringeShadowColor;

		[ColorUsage(true, true)]
		[SerializeField]
		public Color FringeShadowColor = new Color(0.988f, 0.937f, 0.894f, 1f);

		[SerializeField]
		public bool isControlFringeShadowOffset;

		[Range(1f, 5f)]
		[SerializeField]
		public float ScreenOffsetScaleX = 1f;

		[Range(1f, 5f)]
		[SerializeField]
		public float ScreenOffsetScaleY = 1f;

		[SerializeField]
		public RimLightingMode rimLightingMode;

		[Tooltip("默认关闭；在灯光模板中开启后，仅在 Story 边缘光模式下使下方 Body / Hair 边缘光叠加色生效。")]
		[SerializeField]
		public bool UseRimTintColor;

		[Tooltip("角色 Prefab 专有，不受灯光模板覆盖；仅在 Story 边缘光模式且开启「启用边缘光叠加色」时自动乘到非头发部位边缘光颜色上。")]
		[ColorUsage(false, true)]
		[SerializeField]
		public Color RimBodyTintColor = Color.white;

		[Tooltip("角色 Prefab 专有，不受灯光模板覆盖；仅在 Story 边缘光模式且开启「启用边缘光叠加色」时自动乘到头发部位边缘光颜色上。")]
		[ColorUsage(false, true)]
		[SerializeField]
		public Color RimHairTintColor = Color.white;

		[HideInInspector]
		public bool useRimMask;

		[Tooltip("仅在Story模式下生效；可通过脸部独立控制参数选择需要单独调整的参数。")]
		[SerializeField]
		public bool EnableFaceViewSpaceRim;

		[Tooltip("未选择时脸部与Body共用以下参数；选择后仅对应参数使用脸部值。边缘光模式始终共用。")]
		[SerializeField]
		public FaceRimLightIndependentParameter faceRimLightParameters;

		[Tooltip("未选择时头发与Body共用以下参数；选择后仅对应参数使用头发值。边缘光模式始终共用。")]
		[SerializeField]
		public RimLightIndependentParameter hairRimLightParameters;

		[Tooltip("头发和 HeadExtend 部件共用勾选项，未勾选的参数跟随 Body。")]
		public BattleRimLightIndependentParameter hairBattleRimLightParameters;

		[ColorUsage(true, true)]
		[SerializeField]
		public Color RimlightColor = Color.white;

		[Range(0f, 2f)]
		[SerializeField]
		public float MixAmount;

		[Range(0f, 2f)]
		[SerializeField]
		public float RimShadowIntensity;

		[SerializeField]
		public bool UseRimTextureMask = true;

		[Range(0f, 1f)]
		[SerializeField]
		public float RimColorMixAmount;

		[SerializeField]
		public bool UseRimDir;

		[Tooltip("输入欧拉角（度）；Story / Battle 下 (0,0,0) 对应朝向相机的方向 (0,0,1)。Battle 仅改变轮廓朝向，明暗分区仍沿用角色主光。")]
		[SerializeField]
		public Vector3 RimLightDir = Vector3.zero;

		[Range(0.1f, 32f)]
		[SerializeField]
		public float WorldSpaceRimPower = 20f;

		[Range(-1f, 1f)]
		[SerializeField]
		public float WorldSpaceRimOffset;

		[ColorUsage(true, true)]
		[SerializeField]
		public Color ScreenSpaceRimColor = Color.white;

		[Range(0f, 10f)]
		[SerializeField]
		public float ScreenSpaceRimIntensity;

		[SerializeField]
		public bool ScreenSpaceUseRimDir;

		[Tooltip("输入欧拉角（度），沿用 ScreenSpace 的世界空间方向；(0,0,0) 对应世界 -Z。仅控制屏幕空间叠加，不影响 Story 边缘光。")]
		[SerializeField]
		public Vector3 ScreenSpaceRimLightDir = Vector3.zero;

		[Range(0f, 0.01f)]
		[SerializeField]
		public float RimWidth = 0.001f;

		[Range(0f, 1f)]
		[SerializeField]
		public float RimThreshold = 0.1f;

		[Range(0f, 0.01f)]
		[SerializeField]
		public float HairRimWidth = 0.001f;

		[Range(0f, 1f)]
		[SerializeField]
		public float HairRimThreshold = 0.1f;

		[Tooltip("开启时仅在法线背向主光的区域显示；关闭后不限制明暗区域，不含投影判断。")]
		[SerializeField]
		public bool ScreenSpaceRimBacklightOnly;

		[Tooltip("只按法线与主光方向判断；NdotL 从负宽度过渡到 0，不含投影。")]
		[Range(0.001f, 1f)]
		[SerializeField]
		public float ScreenSpaceRimBacklightSoftness = 0.1f;

		[ColorUsage(true, true)]
		[SerializeField]
		public Color HairRimlightColor = Color.white;

		[Range(0f, 2f)]
		[SerializeField]
		public float HairMixAmount;

		[Range(0f, 2f)]
		[SerializeField]
		public float HairRimShadowIntensity;

		[Range(0f, 1f)]
		[SerializeField]
		public float HairRimColorMixAmount;

		[SerializeField]
		public bool HairUseRimDir;

		[Tooltip("输入欧拉角（度）；Story / Battle 下 (0,0,0) 对应朝向相机的方向 (0,0,1)。")]
		[SerializeField]
		public Vector3 HairRimLightDir = Vector3.zero;

		[Range(0.1f, 32f)]
		[SerializeField]
		public float HairWorldSpaceRimPower = 20f;

		[Range(-1f, 1f)]
		[SerializeField]
		public float HairWorldSpaceRimOffset;

		[ColorUsage(true, true)]
		[SerializeField]
		public Color FaceRimlightColor = Color.white;

		[Range(0f, 2f)]
		[SerializeField]
		public float FaceMixAmount;

		[Range(0f, 2f)]
		[SerializeField]
		public float FaceRimShadowIntensity;

		[Range(0f, 1f)]
		[SerializeField]
		public float FaceRimColorMixAmount;

		[SerializeField]
		public bool FaceUseRimDir;

		[Tooltip("输入欧拉角（度）；Story 下 (0,0,0) 对应朝向相机的方向 (0,0,1)。")]
		[SerializeField]
		public Vector3 FaceRimLightDir = Vector3.zero;

		[Range(0.1f, 32f)]
		[SerializeField]
		public float FaceWorldSpaceRimPower = 20f;

		[Range(-1f, 1f)]
		[SerializeField]
		public float FaceWorldSpaceRimOffset;

		[ColorUsage(true, true)]
		public Color BattleRimLitColor = new Color(1f, 0.4f, 0.6f, 1f);

		public Vector2 BattleRimLitRange = new Vector2(0.3f, 0.35f);

		[ColorUsage(true, true)]
		public Color BattleRimShadowColor = new Color(0.4f, 0.7f, 1f, 1f);

		public Vector2 BattleRimShadowRange = new Vector2(0.6f, 0.65f);

		public Vector2 BattleRimSplitRange = new Vector2(0.4f, 0.6f);

		[ColorUsage(true, true)]
		public Color HairBattleRimLitColor = new Color(1f, 0.4f, 0.6f, 1f);

		public Vector2 HairBattleRimLitRange = new Vector2(0.3f, 0.35f);

		[ColorUsage(true, true)]
		public Color HairBattleRimShadowColor = new Color(0.4f, 0.7f, 1f, 1f);

		public Vector2 HairBattleRimShadowRange = new Vector2(0.6f, 0.65f);

		public Vector2 HairBattleRimSplitRange = new Vector2(0.4f, 0.6f);

		private const string RimParameterGroup = "角色边缘光设置/$RimParameterGroupTitle";

		private const string ScreenSpaceRimGroup = "角色边缘光设置/$ScreenSpaceRimGroupTitle";

		[SerializeField]
		public bool FullDisableSelfShadow;

		[Range(0f, 1f)]
		[SerializeField]
		public float SelfShadow = 1f;

		[SerializeField]
		public Vector3 CapsuleAOShadowDir = new Vector3(11f, 200f, 0f);

		[Range(0f, 5f)]
		[SerializeField]
		public float caoShadowIntensity;

		[Range(0.01f, 40f)]
		[SerializeField]
		public float caoShadowSharpness = 2f;

		[SerializeField]
		public bool isControlGlassCol;

		[SerializeField]
		public Color GlassColor = new Color(1f, 1f, 1f);

		private bool isForceFreshMaterial;

		private MaterialPropertyBlock propertyBlock;

		private List<Material> materials = new List<Material>();

		private static readonly int OutlineWidthPropertyId = Shader.PropertyToID((string)("_OutlineWidth"));

		private static readonly int HairShadowParamsPropertyId = Shader.PropertyToID((string)("_HairShadowParams"));

		private static readonly int HairShadowMoveEndPropertyId = Shader.PropertyToID((string)("_HairShadowMoveEnd"));

		private static readonly int HairShadowFadeWidthPropertyId = Shader.PropertyToID((string)("_HairShadowFadeWidth"));

		private static readonly int HairShadowDirectionControlPropertyId = Shader.PropertyToID((string)("_HairShadowDirectionControl"));

		private static readonly Vector4 DefaultHairShadowParams = new Vector4(0f, 0.75f, 0.25f, 0f);

		private float hairShadowCrossFadeSnapshot;

		private float hairShadowDirectionBiasSnapshot;

		private Vector4 hairShadowDirectionControlSnapshot = new Vector4(1f, 0f, 0f, 0f);

		private static readonly int HeadForwardPropertyId = Shader.PropertyToID((string)("_HeadForward"));

		private static readonly int HeadRightPropertyId = Shader.PropertyToID((string)("_HeadRight"));

		private const float FaceSDFSwitchHysteresis = 2f;

		private const float FaceSDFSnapDeadBand = 0.25f;

		private readonly List<Material> faceSDFMaterials = new List<Material>();

		private bool faceSDFLightActive;

		private bool faceSDFSnapToBack;

		private Vector3 faceSDFLightDirSnapshot;

		private float baseOutlineWidth = 1f;

		private static readonly int OutlineWidthParamsId = Shader.PropertyToID((string)("_OutlineWidthParams"));

		private Vector4 outlineWidthParams;

		[HideInInspector]
		public PerObjectShadow perObjectShadow;

		private CapsuleAOItem capsuleAOItem;

		private Vector3 MainLightDirCache;

		private bool UseMaterialLightShadowCache;

		[HideInInspector]
		public CharAuraOutlineController charAuraOutlineController;

		[HideInInspector]
		public CharMateialTransfer CharMateialTransfer;

		private bool tempenableMalfunctionPass;

		private bool initPerObjectShadow;

		private bool _shadowActiveApplied;

		private LODGroup lodGroup;

		private CharLodController charLodController;

		private bool managedLodRenderersDirty = true;

		private Renderer Lod1Renderer;

		private float lastFOV;

		private bool HasInit;

		private Transform Root;

		private Transform Pelvis;

		private Transform HeadRoot;

		private Transform Parent;

		private object _lock = new object();

		private const int k_UILayer = 5;

		private bool countedAsUICharacter;

		private int CurrLod = -1;

		private bool pause;

		private bool UpdateBounds;

		public const string HairTransPass = "HairTrans";

		public const string FringeShadowMaskPass = "FringeShadowMask";

		public static readonly string[] NonHairDisabledPasses = new string[4] { "HairTrans", "CharacterHairTransGBuffer", "HairZWrite", "FringeShadowCaster" };

		private Renderer[] CurrLodRenders;

		private Dictionary<int, Renderer[]> LodRenderersDict = new Dictionary<int, Renderer[]>();

		private bool HasApplyLodRenderers;

		private PlayableDirector playerEnterTimeline;

		private Action playerEnterAbortCallBack;

		private PlayableDirector playerExitTimeline;

		private Action playerExitAbortCallBack;

		private PlayableDirector playerBeHitTimeline;

		private PlayableDirector characterPlayableDirector;

		private GhostEffectController ghostEffectController;

		private bool InSpecicalMode;

		private Action<PlayableDirector> lastStoppedCallBack;

		private static string CharSpBundlePath = "Characters/{0}_Sp{1}.prefab";

		private Dictionary<SkinnedMeshRenderer, SkinMeshInfo> CacheModelMeshes = new Dictionary<SkinnedMeshRenderer, SkinMeshInfo>();

		private List<SkinnedMeshRenderer> AddedSpRenderers = new List<SkinnedMeshRenderer>();

		[NonSerialized]
		private int _addedSpRenderersVersion;

		[NonSerialized]
		private int _spModelRequestVersion;

		[NonSerialized]
		private int _spForcedLod = -1;

		private const string PartNameBody = "mesh_body";

		private const string PartNameWeapon = "mesh_weapon";

		private const string PartNameBigWeapon = "mesh_big_weapon";

		private Dictionary<EPartType, List<Renderer>> _partRendererCache;

		private CharacterRendererData[] _partRendererCacheSource;

		private static readonly int GlobalLightColId = Shader.PropertyToID((string)("_GlobalLightCol"));

		private static readonly int GlobalShadowColId = Shader.PropertyToID((string)("_GlobalShadowCol"));

		private static readonly int OutlineTintColorId = Shader.PropertyToID((string)("_GlobalOutlineTintColor"));

		private static readonly int UseOutlineTintId = Shader.PropertyToID((string)("_UseGlobalOutlineTint"));

		private static readonly int OutlineTintModeId = Shader.PropertyToID((string)("_GlobalOutlineTintMode"));

		private static readonly int OutlineTintProgressId = Shader.PropertyToID((string)("_GlobalOutlineTintProgress"));

		private object _colorCardOwner;

		private CharacterColorCardPreset _colorCardPreset;

		private CharMaterialGlobalController _colorCardScene;

		private float _colorCardWeight;

		private Color _colorCardMainlight = Color.white;

		private static CharMaterialController _sceneColorCardWriter;

		private static CharMaterialGlobalController _sceneGlobalController;

		private Camera battleCamera;

		public bool isDebugLightDataMode;

		public bool isMuteLightDataMode;

		public LightCameraDistanceType currentDistanceType;

		public LightCameraPosType currentPosType;

		public CharacterLightData baseLightData;

		[Tooltip("按当前战斗场景替换基础灯光数据，未命中任何场景时使用上方的基础灯光数据")]
		public List<SceneLightDataEntry> sceneLightDataList = new List<SceneLightDataEntry>();

		private static string sceneLightKey;

		private static int sceneLightKeyVersion;

		[NonSerialized]
		private int appliedSceneLightKeyVersion;

		[HideInInspector]
		public CharacterLightDataFullDistance distanceLightData;

		[HideInInspector]
		public CharacterLightDataFullPos posLightData;

		private CharacterLightData stationLightData;

		private int stationLightTemplateID = -1;

		private int stationLightSlotIndex = -1;

		private CharacterLightData cutsceneLightData;

		private int cutsceneLightSourceID = -1;

		[NonSerialized]
		private RimLightingMode prefabRimLightingMode;

		[NonSerialized]
		private bool prefabRimLightingModeCaptured;

		[NonSerialized]
		private bool characterPrefabNameResolved;

		[NonSerialized]
		private string characterPrefabName;

		private CutsceneLightBlendRuntime cutsceneBlend;

		private Vector2 cutsceneOutlineWidthMix;

		public List<CharacterLightDataFullDistance> distanceLightDataList = new List<CharacterLightDataFullDistance>();

		public List<CharacterLightDataFullPos> posLightDataList = new List<CharacterLightDataFullPos>();

		private LightCameraDistanceType tempDistanceType;

		private LightCameraPosType tempPosType;

		private float dis;

		private float angle;

		[NonSerialized]
		private CharMaterialController lightFollowSource;

		private static readonly List<CharMaterialController> controllerSearchBuffer = new List<CharMaterialController>();

		[NonSerialized]
		private int lightLayersResolvedFrame = -1;

		private bool hasApplyParams;

		public static bool ForceRefreshMatIDParams = false;

		private const string OutlineColorGroup = "角色描边设置";

		private const int OutlineColorSlotCount = 5;

		private static readonly int[] OutlineColorPropertyIds = new int[5]
		{
			Shader.PropertyToID((string)("_OutlineColor")),
			Shader.PropertyToID((string)("_OutlineColor2")),
			Shader.PropertyToID((string)("_OutlineColor3")),
			Shader.PropertyToID((string)("_OutlineColor4")),
			Shader.PropertyToID((string)("_OutlineColor5"))
		};

		private static readonly List<Material> s_OutlineColorMaterials = new List<Material>(4);

		[NonSerialized]
		private readonly Dictionary<CharacterRendererData, OutlineMaterialState[]> outlineMaterialStates = new Dictionary<CharacterRendererData, OutlineMaterialState[]>();

		[NonSerialized]
		private bool _outlineColorOverridesDirty = true;

		[NonSerialized]
		private int _outlineColorOverrideHash;

		[NonSerialized]
		public bool UseBaseOutlineColor;

		[NonSerialized]
		private List<CharacterOutlineColorTemplateEntry> outlineColorTemplateLayer;

		[NonSerialized]
		private List<CharacterOutlineColorTemplateEntry> _resolvedOutlineColorTemplateLayer;

		[NonSerialized]
		internal readonly CharacterOutlineColorKeyChannel SkillOutlineColor = new CharacterOutlineColorKeyChannel();

		[NonSerialized]
		internal readonly SkillOutlineColorBank skillOutlineColors = new SkillOutlineColorBank();

		public const int SkillOutlineMeshCapacity = 12;

		private const string SkillOutlineColorMemberPrefix = "SkillOutlineColor.";

		private const string SkillOutlineColorBankPrefix = "skillOutlineColors.m";

		private static readonly string[] SkillOutlineColorSlotNames = new string[5] { "color1", "color2", "color3", "color4", "color5" };

		private static readonly string[] SkillOutlineColorMemberPaths = new string[5] { "SkillOutlineColor.color1", "SkillOutlineColor.color2", "SkillOutlineColor.color3", "SkillOutlineColor.color4", "SkillOutlineColor.color5" };

		private static readonly string[] SkillOutlineColorSlotLabels = new string[5] { "One 金属", "Two 皮革", "Three 塑料", "Four 布料", "Five 皮肤" };

		[NonSerialized]
		private int skillOutlineColorOwner;

		[NonSerialized]
		private List<SkillOutlineColorBinding> skillOutlineBindings;

		[NonSerialized]
		private readonly List<SkillOutlineColorBinding> _resolvedSkillOutlineBindings = new List<SkillOutlineColorBinding>(4);

		[NonSerialized]
		private readonly Color[] _resolvedSkillOutlineColors = new Color[65];

		[NonSerialized]
		private static readonly Color[] s_SkillOutlineScratch = new Color[5];

		[NonSerialized]
		private int outlineTemplateSuppressOwner;

		[NonSerialized]
		internal readonly SkillFaceOverlay skillFaceLight = new SkillFaceOverlay();

		[NonSerialized]
		internal readonly SkillFaceOverlay skillFaceShadow = new SkillFaceOverlay();

		public const string FaceLightColorPath = "skillFaceLight.value";

		public const string FaceLightSwitchPath = "skillFaceLight.isOverride";

		public const string FaceShadowColorPath = "skillFaceShadow.value";

		public const string FaceShadowSwitchPath = "skillFaceShadow.isOverride";

		[NonSerialized]
		internal readonly SkillOverlayIgnoreBank skillOverlayIgnore = new SkillOverlayIgnoreBank();

		public const int SkillOverlayIgnoreMeshCapacity = 12;

		private const string SkillOverlayIgnorePrefix = "skillOverlayIgnore.m";

		[NonSerialized]
		private int skillOverlayIgnoreOwner;

		[NonSerialized]
		private List<SkillOverlayIgnoreBinding> skillOverlayIgnoreBindings;

		[NonSerialized]
		private int _overlayIgnoreHash;

		private const string RENDERING_LAYER_GROUP = "Rendering Layer 覆盖";

		private const string RENDERING_LAYER_TOOLTIP = "勾选任意一项即生效：所有 Renderer 的 Player / PlayerA~D 位替换为勾选组合，其余位（如拖影占用的位）保持不变；全部不勾时恢复原值。可在 Animator 中 K 帧。";

		[Tooltip("勾选任意一项即生效：所有 Renderer 的 Player / PlayerA~D 位替换为勾选组合，其余位（如拖影占用的位）保持不变；全部不勾时恢复原值。可在 Animator 中 K 帧。")]
		[SerializeField]
		public bool renderingLayerPlayer;

		[Tooltip("勾选任意一项即生效：所有 Renderer 的 Player / PlayerA~D 位替换为勾选组合，其余位（如拖影占用的位）保持不变；全部不勾时恢复原值。可在 Animator 中 K 帧。")]
		[SerializeField]
		public bool renderingLayerPlayerA;

		[Tooltip("勾选任意一项即生效：所有 Renderer 的 Player / PlayerA~D 位替换为勾选组合，其余位（如拖影占用的位）保持不变；全部不勾时恢复原值。可在 Animator 中 K 帧。")]
		[SerializeField]
		public bool renderingLayerPlayerB;

		[Tooltip("勾选任意一项即生效：所有 Renderer 的 Player / PlayerA~D 位替换为勾选组合，其余位（如拖影占用的位）保持不变；全部不勾时恢复原值。可在 Animator 中 K 帧。")]
		[SerializeField]
		public bool renderingLayerPlayerC;

		[Tooltip("勾选任意一项即生效：所有 Renderer 的 Player / PlayerA~D 位替换为勾选组合，其余位（如拖影占用的位）保持不变；全部不勾时恢复原值。可在 Animator 中 K 帧。")]
		[SerializeField]
		public bool renderingLayerPlayerD;

		private static bool s_CharacterLayerBitsResolved;

		private static uint s_PlayerBit;

		private static uint s_PlayerABit;

		private static uint s_PlayerBBit;

		private static uint s_PlayerCBit;

		private static uint s_PlayerDBit;

		private static uint s_CharacterLayerBits;

		private const long RENDERING_LAYER_NOT_OVERRIDDEN = -1L;

		[NonSerialized]
		private long _appliedRenderingLayer = -1L;

		[NonSerialized]
		private CharacterRendererData[] _renderingLayerAppliedRenderers;

		[NonSerialized]
		private int _renderingLayerAppliedSpVersion;

		[NonSerialized]
		private Dictionary<Renderer, uint> _originalRenderingLayers;

		private static readonly List<Renderer> s_DeadRenderingLayerKeys = new List<Renderer>();

		public const int SkillShadowColorSlotCount = 20;

		private const int ShadowColorPartMask = 1023;

		[NonSerialized]
		internal readonly SkillShadowColorBank skillShadowColors = new SkillShadowColorBank();

		private const string SkillShadowColorMemberPrefix = "skillShadowColors.";

		private static readonly string[] SkillShadowColorMemberPaths = CharMaterialController.CreateSkillShadowColorMemberPaths();

		[NonSerialized]
		private int skillShadowColorOwner;

		[NonSerialized]
		private int skillShadowColorMask;

		[NonSerialized]
		private int _resolvedSkillShadowMask;

		[NonSerialized]
		private readonly Color[] _resolvedSkillShadowColors = new Color[20];

		[NonSerialized]
		private int _skillShadowColorHash;

		[NonSerialized]
		private int _uploadedShadowColorHash;

		private static readonly List<Material> s_ShadowColorMaterials = new List<Material>(4);

		private MaterialPropertyBlock shadowColorBlock;

		private readonly Dictionary<CharacterRendererData, ShadowBlockState> shadowBlocks = new Dictionary<CharacterRendererData, ShadowBlockState>();

		private static readonly Color[] s_ShadowArrayColors = new Color[10];

		private const int KwCustomDissolve = 0;

		private const int KwCharDissolve = 5;

		private const int KwCharDither = 6;

		private const int KwCharFlow = 7;

		private const int KwCharFresnel = 8;

		private const int KwRamp = 9;

		private const int KwDissolveMask = 10;

		private const int KwFlowMask = 11;

		private const int KwRimStory = 18;

		private const int KwRimScreen = 19;

		private const int PassMalfunction = 22;

		private const int KwRimBattle = 23;

		private const int FeatRimMode = 2;

		private static Dictionary<int, KeywordBits> s_MatKeywords;

		private static Dictionary<long, CachedKeyword> s_ShaderKeywords;

		private static Dictionary<int, int> s_ShaderFeatures;

		private bool _materialUploadReady;

		private bool _uploadAllMaterialParams = true;

		private int _stableHash;

		private int _keywordHash;

		private int _rendererHash;

		private int _effectHash;

		private int _motionHash;

		private readonly List<MaterialType> _usedMaterialTypes = new List<MaterialType>(8);

		private static readonly int[] ShallowColorIds = new int[5]
		{
			Shader.PropertyToID((string)("_ShallowColor")),
			Shader.PropertyToID((string)("_ShallowColor2")),
			Shader.PropertyToID((string)("_ShallowColor3")),
			Shader.PropertyToID((string)("_ShallowColor4")),
			Shader.PropertyToID((string)("_ShallowColor5"))
		};

		private static readonly int[] ShadowColorIds = new int[5]
		{
			Shader.PropertyToID((string)("_ShadowColor")),
			Shader.PropertyToID((string)("_ShadowColor2")),
			Shader.PropertyToID((string)("_ShadowColor3")),
			Shader.PropertyToID((string)("_ShadowColor4")),
			Shader.PropertyToID((string)("_ShadowColor5"))
		};

		private const string SecondVfxGroup = "VFX Setting (特效设置第二版)";

		private const string AdvGroup = "VFX Setting (特效设置第二版)/高级设置";

		private const string AdvDissolveGroup = "VFX Setting (特效设置第二版)/高级设置/溶解参数组";

		private const string AdvDitherGroup = "VFX Setting (特效设置第二版)/高级设置/Dither 溶解参数组";

		private const string AdvFlowLightGroup = "VFX Setting (特效设置第二版)/高级设置/特效流光参数组";

		private const string AdvFresnelGroup = "VFX Setting (特效设置第二版)/高级设置/菲涅尔参数组";

		private const string AdvRampColorGroup = "VFX Setting (特效设置第二版)/高级设置/Ramp颜色参数组";

		private const string AdvAuraOutlineGroup = "VFX Setting (特效设置第二版)/高级设置/Aura描边参数组";

		private const string AdvDisturbGroup = "VFX Setting (特效设置第二版)/高级设置/抖动参数组";

		[SerializeField]
		public List<DissolveEffectOverride> DissolveOverrides = new List<DissolveEffectOverride>();

		[SerializeField]
		public List<DitherEffectOverride> DitherOverrides = new List<DitherEffectOverride>();

		[SerializeField]
		public List<FlowLightEffectOverride> FlowLightOverrides = new List<FlowLightEffectOverride>();

		[SerializeField]
		public List<FresnelEffectOverride> FresnelOverrides = new List<FresnelEffectOverride>();

		[SerializeField]
		public List<RampColorEffectOverride> RampColorOverrides = new List<RampColorEffectOverride>();

		[SerializeField]
		public List<AuraOutlineEffectOverride> AuraOutlineOverrides = new List<AuraOutlineEffectOverride>();

		[SerializeField]
		public List<DisturbEffectOverride> DisturbOverrides = new List<DisturbEffectOverride>();

		[NonSerialized]
		private readonly Dictionary<MaterialType, DissolveEffectOverride> _dissolveBinding = new Dictionary<MaterialType, DissolveEffectOverride>();

		[NonSerialized]
		private readonly Dictionary<MaterialType, DitherEffectOverride> _ditherBinding = new Dictionary<MaterialType, DitherEffectOverride>();

		[NonSerialized]
		private readonly Dictionary<MaterialType, FlowLightEffectOverride> _flowLightBinding = new Dictionary<MaterialType, FlowLightEffectOverride>();

		[NonSerialized]
		private readonly Dictionary<MaterialType, FresnelEffectOverride> _fresnelBinding = new Dictionary<MaterialType, FresnelEffectOverride>();

		[NonSerialized]
		private readonly Dictionary<MaterialType, RampColorEffectOverride> _rampColorBinding = new Dictionary<MaterialType, RampColorEffectOverride>();

		[NonSerialized]
		private readonly Dictionary<MaterialType, AuraOutlineEffectOverride> _auraBinding = new Dictionary<MaterialType, AuraOutlineEffectOverride>();

		[NonSerialized]
		private readonly Dictionary<MaterialType, DisturbEffectOverride> _disturbBinding = new Dictionary<MaterialType, DisturbEffectOverride>();

		[NonSerialized]
		private bool _overrideBindingsDirty = true;

		[NonSerialized]
		private readonly Dictionary<MaterialType, DissolveEffectParams> _dissolveFinalParams = new Dictionary<MaterialType, DissolveEffectParams>();

		[NonSerialized]
		private readonly Dictionary<MaterialType, DitherEffectParams> _ditherFinalParams = new Dictionary<MaterialType, DitherEffectParams>();

		[NonSerialized]
		private readonly Dictionary<MaterialType, FlowLightEffectParams> _flowLightFinalParams = new Dictionary<MaterialType, FlowLightEffectParams>();

		[NonSerialized]
		private readonly Dictionary<MaterialType, FresnelEffectParams> _fresnelFinalParams = new Dictionary<MaterialType, FresnelEffectParams>();

		[NonSerialized]
		private readonly Dictionary<MaterialType, RampColorEffectParams> _rampColorFinalParams = new Dictionary<MaterialType, RampColorEffectParams>();

		[NonSerialized]
		private readonly Dictionary<MaterialType, AuraOutlineEffectParams> _auraFinalParams = new Dictionary<MaterialType, AuraOutlineEffectParams>();

		[NonSerialized]
		private readonly Dictionary<MaterialType, DisturbEffectParams> _disturbFinalParams = new Dictionary<MaterialType, DisturbEffectParams>();

		private const string SecondAuraOutlineGroup = "VFX Setting (特效设置第二版)/Aura描边";

		[SerializeField]
		public bool AuraOutlineOnlyUseAdvance;

		private const string SecondDissolveGroup = "VFX Setting (特效设置第二版)/溶解";

		[SerializeField]
		public bool UseDissolveEffect;

		[SerializeField]
		public bool DissolveOnlyUseAdvance;

		[SerializeField]
		public Texture2D DissolveTex;

		[SerializeField]
		public Vector4 DissolveTexScaleOffset = new Vector4(1f, 1f, 0f, 0f);

		[SerializeField]
		public TexTransformData DissolveTexTransform;

		[SerializeField]
		public UVChannel DissolveUV;

		[SerializeField]
		public RGBAChannel DissolveTexRGBChannel;

		[SerializeField]
		public EffectWrapMode DissolveTexWrapMode = EffectWrapMode.RepeatUV;

		[SerializeField]
		public EffectUVSampleMode DissolveTexUvMode;

		[SerializeField]
		public WorldAxis DissolveTexWorld;

		[SerializeField]
		public bool EnableDissolveMask;

		[SerializeField]
		public Texture2D DissolveMask;

		[SerializeField]
		public Vector4 DissolveMaskScaleOffset = new Vector4(1f, 1f, 0f, 0f);

		[SerializeField]
		public TexTransformData DissolveMaskTransform;

		[SerializeField]
		public UVChannel DissolveMaskUV;

		[SerializeField]
		public RGBAChannel DissolveMaskRGBChannel;

		[SerializeField]
		public EffectWrapMode DissolveMaskWrapMode = EffectWrapMode.RepeatUV;

		[SerializeField]
		public EffectUVSampleMode DissolveMaskUvMode;

		[SerializeField]
		public WorldAxis DissolveMaskWorld;

		[SerializeField]
		public float DissolveMaskBlend;

		[SerializeField]
		[Range(0f, 1f)]
		public float DissolveValue;

		[SerializeField]
		public bool EdgeOverrideBase;

		[SerializeField]
		[ColorUsage(true, true)]
		public Color DissolveRangeCol = new Color(1f, 1f, 1f);

		[SerializeField]
		[Range(0f, 1f)]
		public float DissolveLightWidth;

		[SerializeField]
		[Range(0f, 1f)]
		public float EdgeHardEdge;

		private const string SecondDisturbGroup = "VFX Setting (特效设置第二版)/抖动";

		[SerializeField]
		public bool UseDisturb;

		[SerializeField]
		public bool DisturbOnlyUseAdvance;

		[SerializeField]
		public bool EnableMalfunctionPass;

		[SerializeField]
		[Tooltip("R：角色顶点扰动,G:受击顶点偏移,B:受击颜色Ramp图,A:受击Alpha")]
		public Texture2D DisturbNoiseTex;

		[SerializeField]
		[Range(0f, 1f)]
		public float DisturbInt;

		[SerializeField]
		[Range(0f, 10f)]
		public float DisturbSpeed = 0.5f;

		[SerializeField]
		[ColorUsage(true, true)]
		public Color DisturbColor1 = Color.white;

		[SerializeField]
		[ColorUsage(true, true)]
		public Color DisturbColor2 = Color.white;

		[SerializeField]
		public Vector4 DisturbNoiseRScaleAndSpeed = new Vector4(1f, 1f, 0f, 0f);

		[SerializeField]
		public Vector4 DisturbNoiseBScaleAndSpeed = new Vector4(1f, 1f, 0f, 0f);

		[SerializeField]
		public Vector4 DisturbNoiseAScaleAndSpeed = new Vector4(1f, 1f, 0f, 0f);

		[SerializeField]
		[Range(0f, 1f)]
		public float DisturbNoiseIntensity;

		private const string SecondDitherGroup = "VFX Setting (特效设置第二版)/Dither 溶解";

		[SerializeField]
		public bool UseDitherEffect;

		[SerializeField]
		public bool DitherOnlyUseAdvance;

		[SerializeField]
		public Vector4 DitherScaleOffset = new Vector4(1f, 1f, 0f, 0f);

		[SerializeField]
		public TexTransformData DitherTransform;

		[SerializeField]
		[Range(0f, 1f)]
		public float DitherAlpha;

		private const string SecondDynamicSmearGroup = "VFX Setting (特效设置第二版)/速度线";

		[SerializeField]
		[FormerlySerializedAs("UseSmear")]
		[Tooltip("常开开关，默认关闭；按动作出现请用 TTB 材质轨道的“速度线”片段。")]
		public bool UseDynamicSmear;

		[SerializeField]
		[FormerlySerializedAs("SmearProfile")]
		public DynamicSmearProfile DynamicSmearProfile;

		[SerializeField]
		[FormerlySerializedAs("SmearBinding")]
		public DynamicSmearBinding DynamicSmearBinding;

		private List<DynamicSmearEffectOverride> dynamicSmearOverrides;

		private DynamicSmearRuntime dynamicSmear;

		private const string SecondFlowLightGroup = "VFX Setting (特效设置第二版)/特效流光";

		[SerializeField]
		public bool UseFlowLightEffect;

		[SerializeField]
		public bool FlowLightOnlyUseAdvance;

		[SerializeField]
		[ColorUsage(true, true)]
		public Color FlowLightColor = new Color(1f, 1f, 1f);

		[SerializeField]
		public Texture2D FlowLightTex;

		[SerializeField]
		public Vector4 FlowLightTexScaleOffset = new Vector4(1f, 1f, 0f, 0f);

		[SerializeField]
		public TexTransformData FlowLightTransform;

		[SerializeField]
		public UVChannel FlowLightTexUV;

		[SerializeField]
		public EffectWrapMode FlowLightTexWrapMode = EffectWrapMode.RepeatUV;

		[SerializeField]
		public FlowRGBChannel FlowLightRGBChannel;

		[SerializeField]
		public EffectUVSampleMode FlowLightUvMode;

		[SerializeField]
		public WorldAxis FlowLightTexWorld;

		[SerializeField]
		public bool EnableFlowLightMask;

		[SerializeField]
		public Texture2D FlowLightMask;

		[SerializeField]
		public Vector4 FlowLightMaskScaleOffset = new Vector4(1f, 1f, 0f, 0f);

		[SerializeField]
		public TexTransformData FlowLightMaskTransform;

		[SerializeField]
		public UVChannel FlowLightMaskUV;

		[SerializeField]
		public EffectWrapMode FlowLightMaskWrapMode = EffectWrapMode.RepeatUV;

		[SerializeField]
		public RGBAChannel FlowLightMaskRGBChannel;

		[SerializeField]
		public EffectUVSampleMode FlowLightMaskUvMode;

		[SerializeField]
		public WorldAxis FlowLightMaskWorld;

		[SerializeField]
		[Range(0f, 10f)]
		public float FlowLightStrength = 1f;

		[SerializeField]
		[Range(0f, 1f)]
		public float FlowLightMixing = 1f;

		[SerializeField]
		[Range(0f, 1f)]
		public float MainColStrength = 1f;

		private const string SecondFresnelGroup = "VFX Setting (特效设置第二版)/菲涅尔";

		[SerializeField]
		public bool UseFresnelEffect;

		[SerializeField]
		public bool FresnelOnlyUseAdvance;

		[SerializeField]
		[ColorUsage(true, true)]
		public Color FresnelColor = new Color(1f, 1f, 1f);

		[SerializeField]
		public bool FresnelRim;

		[SerializeField]
		[Range(0f, 1f)]
		public float FresnelBlend = 1f;

		[SerializeField]
		public float FresnelScope = 0.5f;

		[SerializeField]
		[Range(0f, 1f)]
		public float FresnelRimSoft;

		[SerializeField]
		[Range(0.01f, 0.99f)]
		public float FresnelReverse = 0.01f;

		private const string SecondRampColorGroup = "VFX Setting (特效设置第二版)/Ramp颜色";

		[SerializeField]
		public bool UseRampColorEffect;

		[SerializeField]
		public bool RampOnlyUseAdvance;

		[SerializeField]
		public Texture2D RampColorTex;

		[SerializeField]
		public Vector4 RampColorTilingOffset = new Vector4(1f, 1f, 0f, 0f);

		[SerializeField]
		public TexTransformData RampColorTransform;

		[SerializeField]
		public UVChannel RampColorUV;

		[SerializeField]
		public EffectWrapMode RampColorWrapMode = EffectWrapMode.RepeatUV;

		[SerializeField]
		public FlowRGBChannel RampColorRGBChannel;

		[SerializeField]
		public EffectUVSampleMode RampColorUvMode;

		[SerializeField]
		public WorldAxis RampColorWorld;

		[SerializeField]
		public RampIsFor RampIsFor;

		[SerializeField]
		[Range(0f, 10f)]
		public float RampColorStrength = 1f;

		[SerializeField]
		[ColorUsage(true, true)]
		public Color RampCol = new Color(1f, 1f, 1f, 1f);

		[SerializeField]
		[Range(0f, 1f)]
		public float RampColorBlend = 1f;

		private const string SecondSilhouetteGroup = "VFX Setting (特效设置第二版)/剪影";

		[SerializeField]
		public bool UseSilhouette;

		[SerializeField]
		public Material SilhouetteMaterial;

		[SerializeField]
		[Tooltip("X/Y 为屏幕宽高比例，X 向右、Y 向上；Z 为观察空间偏移，正值靠近相机。")]
		public Vector3 SilhouetteOffset;

		[SerializeField]
		[Tooltip("围绕角色节点的屏幕缩放，1 为原尺寸，0 不绘制。")]
		[Min(0f)]
		public float SilhouetteScale = 1f;

		[SerializeField]
		[Tooltip("写入后，开启 Character Mask 的离屏特效和后处理会把剪影视为角色。")]
		public bool SilhouetteWriteCharacterMask;

		private readonly CharacterRenderFeature.Silhouette.Settings silhouette = new CharacterRenderFeature.Silhouette.Settings();

		private bool silhouetteRegistered;

		private List<SilhouetteEffectOverride> silhouetteOverrides;

		public int HeroId
		{
			get
			{
				if (characterID <= 0)
				{
					int num = ((CharMaterialController)(this)).ExtractIDFromParentName();
					if (num > 0)
					{
						characterID = num;
					}
				}
				return characterID;
			}
		}

		private string RimParameterGroupTitle => $"{rimLightingMode}参数";

		private string ScreenSpaceRimGroupTitle
		{
			get
			{
				if (rimLightingMode != RimLightingMode.Story)
				{
					return "屏幕空间检测参数";
				}
				return "屏幕空间叠加参数（仅非移动平台生效）";
			}
		}

		private string MixAmountLabel
		{
			get
			{
				if (!((CharMaterialController)(this)).IsScreenSpaceRim())
				{
					return "受光区边缘光强度";
				}
				return "边缘光强度";
			}
		}

		private string HairMixAmountLabel
		{
			get
			{
				if (!((CharMaterialController)(this)).IsScreenSpaceRim())
				{
					return "头发受光区边缘光强度";
				}
				return "头发边缘光强度";
			}
		}

		public int PendingRefreshFrame { get; private set; } = -1;

		private CharacterLightData ActiveBaseLightDataView => ((CharMaterialController)(this)).ActiveBaseLightData;

		public string CharacterPrefabName
		{
			get
			{
				if (!characterPrefabNameResolved)
				{
					characterPrefabNameResolved = true;
					Transform transform = ((Transform)(((UnityEngine.Component)(this)).transform)).parent;
					characterPrefabName = ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null) ? CharMaterialController.ToPrefabShortName((string)(((UnityEngine.Object)(transform)).name)) : null);
				}
				return characterPrefabName;
			}
		}

		public CharacterLightData ActiveBaseLightData
		{
			get
			{
				string text = sceneLightKey;
				if (!string.IsNullOrEmpty(text) && sceneLightDataList != null)
				{
					for (int i = 0; i < sceneLightDataList.Count; i++)
					{
						SceneLightDataEntry sceneLightDataEntry = sceneLightDataList[i];
						if (sceneLightDataEntry != null && (UnityEngine.Object)(sceneLightDataEntry.lightData) != (UnityEngine.Object)(null) && !string.IsNullOrEmpty(sceneLightDataEntry.sceneKey) && CharMaterialController.MatchesSceneKey((string)(text), (string)(sceneLightDataEntry.sceneKey)))
						{
							return sceneLightDataEntry.lightData;
						}
					}
				}
				return baseLightData;
			}
		}

		private CharMaterialController LightFollowSourceView => lightFollowSource;

		private bool HasLightFollowSource => (UnityEngine.Object)(lightFollowSource) != (UnityEngine.Object)(null);

		private bool IsLightFollower => (object)lightFollowSource != null;

		private CharMaterialController LightFrameController
		{
			get
			{
				if (!(UnityEngine.Object)(lightFollowSource) != (UnityEngine.Object)(null))
				{
					return this;
				}
				return lightFollowSource;
			}
		}

		public List<CharacterOutlineColorTemplateEntry> OutlineColorTemplateLayer
		{
			get
			{
				return outlineColorTemplateLayer;
			}
			set
			{
				outlineColorTemplateLayer = value;
				((CharMaterialController)(this)).MarkOutlineColorOverridesDirty();
			}
		}

		private CharacterLightHDRColor EffectiveFaceLight => ((CharMaterialController.SkillFaceOverlay)(skillFaceLight)).Resolve((faceLocalLightColor));

		private CharacterLightHDRColor EffectiveFaceShadow => ((CharMaterialController.SkillFaceOverlay)(skillFaceShadow)).Resolve((faceLocalShadowColor));

		private string SecondVfxGroupHint => "总配置作用于全部部位；高级设置可按部位覆盖参数";

		private string AdvancedGroupHint => "添加参数组后，为每个组选择目标部位并设置参数；命中部位将覆盖上方总配置。";

		private bool IsDissolveWorldUvMode => DissolveTexUvMode == EffectUVSampleMode.World;

		private bool IsDissolveMaskWorldUvMode
		{
			get
			{
				if (EnableDissolveMask)
				{
					return DissolveMaskUvMode == EffectUVSampleMode.World;
				}
				return false;
			}
		}

		private Transform DynamicSmearRoot
		{
			get
			{
				if (!(UnityEngine.Object)(((Transform)(((UnityEngine.Component)(this)).transform)).parent) != (UnityEngine.Object)(null))
				{
					return ((UnityEngine.Component)(this)).transform;
				}
				return ((Transform)(((UnityEngine.Component)(this)).transform)).parent;
			}
		}

		bool IDynamicSmearHost.Enabled
		{
			get
			{
				return UseDynamicSmear;
			}
			set
			{
				((CharMaterialController)(this)).SetDynamicSmearEnabled(((value ? ((byte)1) : ((byte)0))) != 0);
			}
		}

		Transform IDynamicSmearHost.Root => ((CharMaterialController)(this)).DynamicSmearRoot;

		DynamicSmearProfile IDynamicSmearHost.Profile
		{
			get
			{
				return DynamicSmearProfile;
			}
			set
			{
				DynamicSmearProfile = value;
			}
		}

		DynamicSmearBinding IDynamicSmearHost.Binding
		{
			get
			{
				return DynamicSmearBinding;
			}
			set
			{
				DynamicSmearBinding = value;
			}
		}

		private bool IsFlowLightWorldUvMode => FlowLightUvMode == EffectUVSampleMode.World;

		private bool IsFlowLightMaskWorldUvMode
		{
			get
			{
				if (EnableFlowLightMask)
				{
					return FlowLightMaskUvMode == EffectUVSampleMode.World;
				}
				return false;
			}
		}

		private bool IsRampWorldUvMode => RampColorUvMode == EffectUVSampleMode.World;

		public static event GetObjInScreenInfoDelegate GetObjInScreenInfoEvent;

		private bool IsFaceViewSpaceRimEnabled()
		{
			if (EnableFaceViewSpaceRim)
			{
				return rimLightingMode == RimLightingMode.Story;
			}
			return false;
		}

		private bool IsFaceRimlightColorIndependent()
		{
			if (((CharMaterialController)(this)).IsFaceViewSpaceRimEnabled())
			{
				return (faceRimLightParameters & FaceRimLightIndependentParameter.RimlightColor) != 0;
			}
			return false;
		}

		private bool IsFaceMixAmountIndependent()
		{
			if (((CharMaterialController)(this)).IsFaceViewSpaceRimEnabled())
			{
				return (faceRimLightParameters & FaceRimLightIndependentParameter.MixAmount) != 0;
			}
			return false;
		}

		private bool IsFaceRimShadowIntensityIndependent()
		{
			if (((CharMaterialController)(this)).IsFaceViewSpaceRimEnabled())
			{
				return (faceRimLightParameters & FaceRimLightIndependentParameter.RimShadowIntensity) != 0;
			}
			return false;
		}

		private bool IsFaceRimColorMixAmountIndependent()
		{
			if (((CharMaterialController)(this)).IsFaceViewSpaceRimEnabled())
			{
				return (faceRimLightParameters & FaceRimLightIndependentParameter.RimColorMixAmount) != 0;
			}
			return false;
		}

		private bool IsFaceUseRimDirIndependent()
		{
			if (((CharMaterialController)(this)).IsFaceViewSpaceRimEnabled())
			{
				return (faceRimLightParameters & FaceRimLightIndependentParameter.UseRimDir) != 0;
			}
			return false;
		}

		private bool IsFaceRimLightDirIndependent()
		{
			if (((CharMaterialController)(this)).IsFaceViewSpaceRimEnabled())
			{
				return (faceRimLightParameters & FaceRimLightIndependentParameter.RimLightDir) != 0;
			}
			return false;
		}

		private bool IsFaceWorldSpaceRimPowerIndependent()
		{
			if (((CharMaterialController)(this)).IsFaceViewSpaceRimEnabled())
			{
				return (faceRimLightParameters & FaceRimLightIndependentParameter.WorldSpaceRimPower) != 0;
			}
			return false;
		}

		private bool IsFaceWorldSpaceRimOffsetIndependent()
		{
			if (((CharMaterialController)(this)).IsFaceViewSpaceRimEnabled())
			{
				return (faceRimLightParameters & FaceRimLightIndependentParameter.WorldSpaceRimOffset) != 0;
			}
			return false;
		}

		private bool IsHairBattleRimLitColorIndependent()
		{
			if (((CharMaterialController)(this)).IsBattleRim())
			{
				return (hairBattleRimLightParameters & BattleRimLightIndependentParameter.LitColor) != 0;
			}
			return false;
		}

		private bool IsHairBattleRimLitRangeIndependent()
		{
			if (((CharMaterialController)(this)).IsBattleRim())
			{
				return (hairBattleRimLightParameters & BattleRimLightIndependentParameter.LitRange) != 0;
			}
			return false;
		}

		private bool IsHairBattleRimShadowColorIndependent()
		{
			if (((CharMaterialController)(this)).IsBattleRim())
			{
				return (hairBattleRimLightParameters & BattleRimLightIndependentParameter.ShadowColor) != 0;
			}
			return false;
		}

		private bool IsHairBattleRimShadowRangeIndependent()
		{
			if (((CharMaterialController)(this)).IsBattleRim())
			{
				return (hairBattleRimLightParameters & BattleRimLightIndependentParameter.ShadowRange) != 0;
			}
			return false;
		}

		private bool IsHairBattleRimSplitRangeIndependent()
		{
			if (((CharMaterialController)(this)).IsBattleRim())
			{
				return (hairBattleRimLightParameters & BattleRimLightIndependentParameter.SplitRange) != 0;
			}
			return false;
		}

		private bool IsBattleRim()
		{
			return rimLightingMode == RimLightingMode.Battle;
		}

		private bool IsHairRimlightColorIndependent()
		{
			if (!((CharMaterialController)(this)).IsBattleRim())
			{
				return (hairRimLightParameters & RimLightIndependentParameter.RimlightColor) != 0;
			}
			return false;
		}

		private bool IsHairMixAmountIndependent()
		{
			if (!((CharMaterialController)(this)).IsBattleRim())
			{
				return (hairRimLightParameters & RimLightIndependentParameter.MixAmount) != 0;
			}
			return (hairBattleRimLightParameters & BattleRimLightIndependentParameter.MixAmount) != 0;
		}

		private bool IsHairRimShadowIntensityIndependent()
		{
			if (!((CharMaterialController)(this)).IsBattleRim())
			{
				if ((hairRimLightParameters & RimLightIndependentParameter.RimShadowIntensity) != 0)
				{
					return rimLightingMode == RimLightingMode.Story;
				}
				return false;
			}
			return (hairBattleRimLightParameters & BattleRimLightIndependentParameter.RimShadowIntensity) != 0;
		}

		private bool IsHairRimColorMixAmountIndependent()
		{
			if (!((CharMaterialController)(this)).IsBattleRim())
			{
				return (hairRimLightParameters & RimLightIndependentParameter.RimColorMixAmount) != 0;
			}
			return false;
		}

		private bool IsHairUseRimDirIndependent()
		{
			if (!((CharMaterialController)(this)).IsBattleRim())
			{
				return (hairRimLightParameters & RimLightIndependentParameter.UseRimDir) != 0;
			}
			return (hairBattleRimLightParameters & BattleRimLightIndependentParameter.UseRimDir) != 0;
		}

		private bool IsHairRimLightDirIndependent()
		{
			if (!((CharMaterialController)(this)).IsBattleRim())
			{
				return (hairRimLightParameters & RimLightIndependentParameter.RimLightDir) != 0;
			}
			return (hairBattleRimLightParameters & BattleRimLightIndependentParameter.RimLightDir) != 0;
		}

		private bool IsScreenSpaceRim()
		{
			return rimLightingMode == RimLightingMode.ScreenSpace;
		}

		private bool IsHairRimWidthIndependent()
		{
			if ((hairRimLightParameters & RimLightIndependentParameter.RimWidth) != 0)
			{
				return !((CharMaterialController)(this)).IsBattleRim();
			}
			return false;
		}

		private bool IsHairRimThresholdIndependent()
		{
			if ((hairRimLightParameters & RimLightIndependentParameter.RimThreshold) != 0)
			{
				return !((CharMaterialController)(this)).IsBattleRim();
			}
			return false;
		}

		private bool IsHairWorldSpaceRimPowerIndependent()
		{
			if ((hairRimLightParameters & RimLightIndependentParameter.WorldSpaceRimPower) != 0)
			{
				return rimLightingMode == RimLightingMode.Story;
			}
			return false;
		}

		private bool IsHairWorldSpaceRimOffsetIndependent()
		{
			if ((hairRimLightParameters & RimLightIndependentParameter.WorldSpaceRimOffset) != 0)
			{
				return rimLightingMode == RimLightingMode.Story;
			}
			return false;
		}

		public void Reset()
		{
			((CharMaterialController)(this)).ResetTransparent();
			((CharMaterialController)(this)).ResetLight();
			((CharMaterialController)(this)).ResetSplit();
			((CharMaterialController)(this)).DisableAllSecondEffects();
		}

		private void ResetTransparent()
		{
			MixAmount = 0f;
			RimShadowIntensity = 0f;
			HairRimShadowIntensity = 0f;
			UseDisturb = false;
			EnableMalfunctionPass = false;
		}

		private void ResetLight()
		{
			((CharMaterialController)(this)).RestorePrefabRimLightingMode();
			if ((UnityEngine.Object)(UnityEngine.Rendering.Universal.RenderManager.Instance) != (UnityEngine.Object)(null) && !UnityEngine.Rendering.Universal.RenderManager.Instance.isPreBattle)
			{
				UseFixSDF = false;
				DiffuseBiasBias = 0f;
			}
			((CharMaterialController)(this)).RefreshLightDataForce((CharacterLightData)(((CharMaterialController)(this)).ActiveBaseLightData), (1f));
		}

		private void ResetSplit()
		{
			bSplitScreenDissolve = false;
			DissolveFaceDir = false;
		}

		private void Awake()
		{
			Transform transform = ((Transform)(((UnityEngine.Component)(this)).transform)).parent;
			lodGroup = (((object)transform != null) ? ((UnityEngine.Component)(transform)).GetComponent<LODGroup>() : null);
			((CharMaterialController)(this)).CapturePrefabRimLightingMode();
		}

		private void OnEnable()
		{
			((CharMaterialController)(this)).PendingRefreshFrame = (HasInit ? Time.frameCount : (-1));
			countedAsUICharacter = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).layer == 5;
			if (countedAsUICharacter)
			{
				CharacterRenderFeature.uiCharacterCount++;
			}
			((CharMaterialController)(this)).InitRootData();
			((CharMaterialController)(this)).RestorePrefabRimLightingMode();
			initPerObjectShadow = false;
			_shadowActiveApplied = false;
			((CharMaterialController)(this)).MarkOverrideBindingsDirty();
			((CharMaterialController)(this)).GetPerObjectShadow();
			((CharMaterialController)(this)).GetCharMateialTransfer();
			((CharMaterialController)(this)).GetAuraOutline();
			isForceFreshMaterial = true;
			CharLodController.OnUseManualLodModelChanged += (Action)(new Action(OnManualLodModelChanged));
			((CharMaterialController)(this)).MarkManagedLodRenderersDirty();
			((CharMaterialControllerManager)(CharMaterialControllerManager.Instance)).AddCharMaterialController((CharMaterialController)(this));
		}

		private void Start()
		{
			((CharMaterialController)(this)).InitRootData();
			initPerObjectShadow = false;
			_shadowActiveApplied = false;
			((CharMaterialController)(this)).ClearShadowColorOverrides();
			((CharMaterialController)(this)).ClearOutlineColorMaterialOverrides();
			CharacterRenderers = null;
			((CharMaterialController)(this)).InitLightData();
			((CharMaterialController)(this)).InitCharLodController();
			((CharMaterialController)(this)).InitCharacterRenderers();
			((CharMaterialController)(this)).GetPerObjectShadow();
			((CharMaterialController)(this)).GetAuraOutline();
			((CharMaterialController)(this)).GetCharMateialTransfer();
			((CharMaterialControllerManager)(CharMaterialControllerManager.Instance)).AddCharMaterialController((CharMaterialController)(this));
			HasInit = true;
			propertyBlock = new MaterialPropertyBlock();
			((CharMaterialController)(this)).LateUpdate();
			((CharMaterialController)(this)).CheckMaterialPass();
		}

		public void RefreshMaterialsImmediately()
		{
			if (HasInit && ((Behaviour)(this)).isActiveAndEnabled)
			{
				((CharMaterialController)(this)).RefreshFrameMaterials(((1)) != 0);
				isForceFreshMaterial = false;
				((CharMaterialController)(this)).PendingRefreshFrame = (-1);
			}
		}

		private void RefreshFrameMaterials(bool resolveShadowAfterLighting)
		{
			((CharMaterialController)(this)).GetCharMateialTransfer();
			((CharMaterialController)(this)).OnUpdateLod(((1)) != 0);
			((CharMaterialController)(this)).SetCameraFOV();
			Camera camera = ((CharMaterialController)(this)).GetActiveCamera(((1)) != 0);
			MainCamRotation = CharMaterialController.GetCameraEulerAngles((Camera)(camera));
			followCameraRotation = ((FollowCameraFullRotation && (UnityEngine.Object)(camera) != (UnityEngine.Object)(null)) ? ((Transform)(((UnityEngine.Component)(camera)).transform)).rotation : Quaternion.identity);
			effectiveFollowCameraYaw = ((CharMaterialController)(this)).ResolveFollowCameraYaw((Camera)(camera));
			if ((UnityEngine.Object)(CharMateialTransfer) != (UnityEngine.Object)(null) && tempenableMalfunctionPass != EnableMalfunctionPass)
			{
				((CharMateialTransfer)(CharMateialTransfer)).ApplyMalfunctionMats(((EnableMalfunctionPass ? ((byte)1) : ((byte)0))) != 0);
				tempenableMalfunctionPass = EnableMalfunctionPass;
			}
			if (!resolveShadowAfterLighting)
			{
				((CharMaterialController)(this)).UpdateRoleShadowLightData();
			}
			((CharMaterialController)(this)).ResolveFrameLightLayers();
			if (((CharMaterialController)(this)).ApplyLightFollowSource() | resolveShadowAfterLighting)
			{
				effectiveFollowCameraYaw = ((CharMaterialController)(this)).ResolveFollowCameraYaw((Camera)(camera));
				((CharMaterialController)(this)).UpdateRoleShadowLightData();
			}
			((CharMaterialController)(this)).UpdateColorCard();
			((CharMaterialController)(this)).UpdateCapsuleAOData();
			((CharMaterialController)(this)).InitCharacterRenderers();
			((CharMaterialController)(this)).UpdateRenderingLayerOverride();
			((CharMaterialController)(this)).UpdateMaterials(((1)) != 0);
			((CharMaterialController)(this)).ApplyParamsToMaterial();
		}

		private void LateUpdate()
		{
			((CharMaterialController)(this)).RefreshFrameMaterials(((0)) != 0);
			if ((UnityEngine.Object)(lodGroup) != (UnityEngine.Object)(null) && !UpdateBounds)
			{
				((LODGroup)(lodGroup)).RecalculateBounds();
				UpdateBounds = true;
			}
			if (isForceFreshMaterial)
			{
				isForceFreshMaterial = false;
				((CharMaterialController)(this)).UpdateMaterials(((1)) != 0);
			}
			((CharMaterialController)(this)).UpdateSilhouette();
			((CharMaterialController)(this)).UpdateDynamicSmear();
		}

		public void OnDisable()
		{
			((CharMaterialController)(this)).PendingRefreshFrame = (-1);
			((CharMaterialController)(this)).ClearShadowColorOverrides();
			((CharMaterialController)(this)).ClearOutlineColorMaterialOverrides();
			if (countedAsUICharacter)
			{
				CharacterRenderFeature.uiCharacterCount--;
			}
			((CharMaterialController)(this)).RemoveSilhouette();
			((CharMaterialController)(this)).RemoveDynamicSmear();
			((CharMaterialController)(this)).UpdateOutlineWidth((Vector4.zero), ((0)) != 0);
			((CharMaterialController)(this)).RestoreRenderingLayerOverride();
			CharLodController.OnUseManualLodModelChanged -= (Action)(new Action(OnManualLodModelChanged));
			((CharMaterialController)(this)).ResetHasApplyParams();
			((CharMaterialController)(this)).ClearColorCardSkillState();
			((CharMaterialController)(this)).ResetSkillOutlineColorLayer();
			((CharMaterialController)(this)).ResetOutlineColorTemplateSuppress();
			((CharMaterialController)(this)).ResetSkillOverlayIgnoreLayer();
			((CharMaterialController)(this)).ResetSkillShadowColorLayer();
			if ((UnityEngine.Object)(characterPlayableDirector) != (UnityEngine.Object)(null))
			{
				((PlayableDirector)(characterPlayableDirector)).Pause();
			}
			((CharMaterialController)(this)).Reset();
			((CharMaterialControllerManager)(CharMaterialControllerManager.Instance)).RemoveCharMaterialController((CharMaterialController)(this));
		}

		private void OnDestroy()
		{
			((CharMaterialController)(this)).ReleaseAllCopiedMaterials();
			((CharMaterialController)(this)).ReleaseSpCopiedMaterials();
			((CharMaterialController)(this)).DestroyLightData();
			((CharMaterialControllerManager)(CharMaterialControllerManager.Instance)).RemoveCharMaterialController((CharMaterialController)(this));
		}

		private void ReleaseAllCopiedMaterials()
		{
			if (CharacterRenderers == null)
			{
				return;
			}
			for (int i = 0; i < CharacterRenderers.Length; i++)
			{
				CharacterRendererData obj = CharacterRenderers[i];
				if (obj != null)
				{
					((CharMaterialController.CharacterRendererData)(obj)).ReleaseCopiedMaterials();
				}
			}
		}

		public void UpdateCharacterID()
		{
			if (CharacterRenderers == null)
			{
				return;
			}
			int num = ((CharMaterialController)(this)).ExtractIDFromParentName();
			if (num == -1 || num == tempCharacterID)
			{
				return;
			}
			tempCharacterID = num;
			characterID = num;
			Color color = ((CharMaterialController)(this)).GetOrCreateIdColor((characterID));
			Vector4 vector = new Vector4(color.r, color.g, color.b, color.a);
			CharacterRendererData[] characterRenderers = CharacterRenderers;
			foreach (CharacterRendererData characterRendererData in characterRenderers)
			{
				if (!(UnityEngine.Object)(characterRendererData.renderer) == (UnityEngine.Object)(null) && characterRendererData.isMeshFlag)
				{
					((Renderer)(characterRendererData.renderer)).GetPropertyBlock((MaterialPropertyBlock)(propertyBlock));
					((MaterialPropertyBlock)(propertyBlock)).SetVector((string)("_CharacterID"), (vector));
					((Renderer)(characterRendererData.renderer)).SetPropertyBlock((MaterialPropertyBlock)(propertyBlock));
				}
			}
		}

		private int ExtractIDFromParentName()
		{
			if ((UnityEngine.Object)(((Transform)(((UnityEngine.Component)(this)).transform)).parent) == (UnityEngine.Object)(null))
			{
				return -1;
			}
			string text = ((UnityEngine.Object)(((Transform)(((UnityEngine.Component)(this)).transform)).parent)).name;
			Match match = ((Regex)(idRegex)).Match((string)(text));
			if (!((Group)(match)).Success)
			{
				return -1;
			}
			if (!int.TryParse(((Capture)(((GroupCollection)(((Match)(match)).Groups))[(1)])).Value, out var result))
			{
				return -1;
			}
			return result;
		}

		private Color GetOrCreateIdColor(int characterId)
		{
			if (globalIdColorMap.TryGetValue(characterId, out var value))
			{
				return value;
			}
			uint num = (uint)characterId;
			num = ((num >> 16) ^ num) * 73244475;
			num = ((num >> 16) ^ num) * 73244475;
			num = (num >> 16) ^ num;
			float r = (float)(int)(byte)(num & 0xFF) / 255f;
			float g = (float)(int)(byte)((num >> 8) & 0xFF) / 255f;
			float b = (float)(int)(byte)((num >> 16) & 0xFF) / 255f;
			Color color = new Color(r, g, b);
			globalIdColorMap[characterId] = color;
			Log.Info((string)($"Assigned new color for ID {characterId}: {color}"));
			return color;
		}

		private void UpdateMaterialParameters(Renderer renderer, MaterialType materialType)
		{
			if ((UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
			{
				return;
			}
			if (Application.isPlaying)
			{
				((Renderer)(renderer)).GetSharedMaterials((List<Material>)(materials));
			}
			else
			{
				((Renderer)(renderer)).GetSharedMaterials((List<Material>)(materials));
			}
			for (int i = 0; i < materials.Count; i++)
			{
				Material material = materials[i];
				if ((UnityEngine.Object)(material) != (UnityEngine.Object)(null))
				{
					((Material)(material)).SetShaderPassEnabled((string)("FringeShadowMask"), ((((Material)(material)).GetShaderPassEnabled((string)("HairTrans")) ? ((byte)1) : ((byte)0))) != 0);
					CharMaterialController.ApplyKeyword((Material)(material), (0), (string)("_CUSTOM_DISSOLVE"), ((bSplitScreenDissolve ? ((byte)1) : ((byte)0))) != 0);
					((CharMaterialController)(this)).SetSecondEffectKeywords((Material)(material));
					((CharMaterialController)(this)).ApplyRimLightKeywords((Material)(material));
				}
			}
		}

		private void ApplyRimLightKeywords(Material material)
		{
			if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(null) && !(UnityEngine.Object)(((Material)(material)).shader) == (UnityEngine.Object)(null) && (CharMaterialController.ShaderFeatures((Material)(material)) & 2) != 0)
			{
				int num = ((rimLightingMode == RimLightingMode.Battle) ? 2 : ((rimLightingMode == RimLightingMode.Story) ? 1 : 0));
				CharMaterialController.ApplyKeyword((Material)(material), (19), (string)("_RIMLIGHTINGMODE_SCREENSPACE"), (((num == 0) ? ((byte)1) : ((byte)0))) != 0);
				CharMaterialController.ApplyKeyword((Material)(material), (18), (string)("_RIMLIGHTINGMODE_STORY"), (((num == 1) ? ((byte)1) : ((byte)0))) != 0);
				CharMaterialController.ApplyKeyword((Material)(material), (23), (string)("_RIMLIGHTINGMODE_BATTLE"), (((num == 2) ? ((byte)1) : ((byte)0))) != 0);
				CharMaterialController.SetMaterialFloatIfChanged((Material)(material), (CharMatId.RimLightingMode), (num));
			}
		}

		private static void SetMaterialFloatIfChanged(Material material, int propertyId, float value)
		{
			if (!Mathf.Approximately((((Material)(material)).GetFloat((propertyId))), (value)))
			{
				((Material)(material)).SetFloat((propertyId), (value));
			}
		}

		private float GetParentScaleFactor()
		{
			Vector3 vector = ((Transform)(((UnityEngine.Component)(this)).transform)).lossyScale;
			if ((UnityEngine.Object)(Pelvis) != (UnityEngine.Object)(null))
			{
				vector = Vector3.Scale((vector), (((Transform)(Pelvis)).localScale));
			}
			return Mathf.Max((Mathf.Max((Mathf.Abs((vector.x))), (Mathf.Abs((vector.y))))), (Mathf.Abs((vector.z))));
		}

		public void CustomJobExecute()
		{
			lock (_lock)
			{
				for (int i = 0; i < CharacterRenderers.Length; i++)
				{
					CharacterRendererData characterRendererData = CharacterRenderers[i];
					if ((characterRendererData.isMeshFlag || propType == PropType.CharacterProp) && characterRendererData.isEnabled && characterRendererData.propertyBlock != null)
					{
						MaterialType materialType = characterRendererData.materialType;
						Vector3 vector = ((CharMaterialController)(this)).ComputeLightDirection((CharMaterialController.MaterialType)((int)materialType));
						((CharMaterialController)(this)).ApplyMovingMaterialParams((CharMaterialController.CharacterRendererData)(characterRendererData), (MaterialPropertyBlock)(characterRendererData.propertyBlock), (CharMaterialController.MaterialType)((int)materialType), (vector));
						if (_uploadAllMaterialParams)
						{
							((CharMaterialController)(this)).ApplyStableMaterialParams((CharMaterialController.CharacterRendererData)(characterRendererData), (MaterialPropertyBlock)(characterRendererData.propertyBlock), (CharMaterialController.MaterialType)((int)materialType), (localLightColor), (localShadowColor));
						}
						((Renderer)(characterRendererData.renderer)).SetPropertyBlock((MaterialPropertyBlock)(characterRendererData.propertyBlock));
					}
				}
			}
		}

		public void GetAuraOutline()
		{
			if ((UnityEngine.Object)(charAuraOutlineController) == (UnityEngine.Object)(null))
			{
				charAuraOutlineController = ((UnityEngine.Component)(this)).GetComponentInChildren<CharAuraOutlineController>();
			}
			else if (Application.isPlaying)
			{
				((Behaviour)(charAuraOutlineController)).enabled = ((0)) != 0;
			}
		}

		public void GetCharMateialTransfer()
		{
			if ((UnityEngine.Object)(CharMateialTransfer) == (UnityEngine.Object)(null))
			{
				CharMateialTransfer = CharMateialTransfer.GetMatTransferComponent((GameObject)(((UnityEngine.Component)(this)).gameObject));
			}
			else
			{
				((CharMateialTransfer)(CharMateialTransfer)).Init();
			}
		}

		public void GetPerObjectShadow()
		{
			if ((UnityEngine.Object)(perObjectShadow) == (UnityEngine.Object)(null))
			{
				perObjectShadow = ((UnityEngine.Component)(this)).GetComponentInChildren<PerObjectShadow>();
			}
			if ((UnityEngine.Object)(perObjectShadow) != (UnityEngine.Object)(null))
			{
				perObjectShadow.GetRenderersCallback = GetCurrLodRenders;
				perObjectShadow.littleSceneItem = shadowObjectSize == ShadowObjectSize.Small || (shadowObjectSize == ShadowObjectSize.None && propType == PropType.SceneProp);
			}
		}

		private void UpdateCapsuleAOData()
		{
			if ((UnityEngine.Object)(capsuleAOItem) == (UnityEngine.Object)(null))
			{
				capsuleAOItem = ((UnityEngine.Component)(this)).GetComponentInChildren<CapsuleAOItem>();
			}
			if (!(UnityEngine.Object)(capsuleAOItem) == (UnityEngine.Object)(null))
			{
				Vector3 vector = CapsuleAOShadowDir;
				if (IsLightFollowCam && (UnityEngine.Object)(((Transform)(((UnityEngine.Component)(this)).transform)).parent) != (UnityEngine.Object)(null))
				{
					vector = (vector) + (((Transform)(((Transform)(((UnityEngine.Component)(this)).transform)).parent)).eulerAngles);
				}
				else if (IsLightFollowCamera)
				{
					vector = (vector) + (new Vector3(0f, effectiveFollowCameraYaw, 0f));
				}
				((CapsuleAOManager)(CapsuleAOManager.instance)).SetCharacterSettings((CapsuleAOItem)(capsuleAOItem), (caoShadowIntensity), (caoShadowSharpness), ((((CharMaterialController)(this)).EulerToDir((vector))) * (-1f)));
			}
		}

		public void UpdateRoleShadowLightData()
		{
			if (PerObjectShadowMgr.Instance == null)
			{
				return;
			}
			Vector3 vector = MainLightDir;
			if (UseMainShadowDirSplit)
			{
				vector = MainLightShadowDir;
			}
			Vector3 vector2 = vector;
			Transform transform = ((Transform)(((UnityEngine.Component)(((CharMaterialController)(this)).LightFrameController)).transform)).parent;
			if (IsLightFollowCam && (UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
			{
				vector2 = (vector) + (((Transform)(transform)).eulerAngles);
			}
			else if (IsLightFollowCamera)
			{
				vector2 = (vector) + (new Vector3(0f, effectiveFollowCameraYaw, 0f));
			}
			bool flag = (UnityEngine.Object)(perObjectShadow) != (UnityEngine.Object)(null) && ((Behaviour)(perObjectShadow)).isActiveAndEnabled;
			if (!initPerObjectShadow || flag != _shadowActiveApplied || (vector2) != (MainLightDirCache) || useMaterialLightShadow != UseMaterialLightShadowCache)
			{
				Vector3 vector3 = new Vector3(vector2.x + 30f, vector2.y, vector2.z);
				if (((PerObjectShadowMgr)(PerObjectShadowMgr.Instance)).SetRoleRenderers((PerObjectShadow)(perObjectShadow), ((useMaterialLightShadow ? ((byte)1) : ((byte)0))) != 0, (vector3), (1f)))
				{
					initPerObjectShadow = true;
					_shadowActiveApplied = flag;
					MainLightDirCache = vector2;
					UseMaterialLightShadowCache = useMaterialLightShadow;
				}
			}
		}

		private static bool IsWeaponMaterialType(MaterialType type)
		{
			if (type != MaterialType.Weapon && type != MaterialType.Big_Weapon && type != MaterialType.Weapon01)
			{
				return type == MaterialType.Weapon02;
			}
			return true;
		}

		private static bool IsHairMaterialType(MaterialType type)
		{
			if (type != MaterialType.Hair)
			{
				return type == MaterialType.Big_Hair;
			}
			return true;
		}

		private static bool IsFaceAreaMaterialType(MaterialType type)
		{
			if (type != MaterialType.Face && type != MaterialType.Big_Face)
			{
				return type == MaterialType.Eye;
			}
			return true;
		}

		private void InitCharacterRenderers()
		{
			if (CharacterRenderers != null && CharacterRenderers.Length != 0)
			{
				if (managedLodRenderersDirty)
				{
					((CharMaterialController)(this)).EnsureManagedLodRenderers();
					managedLodRenderersDirty = false;
				}
				return;
			}
			List<CharacterRendererData> list = new List<CharacterRendererData>();
			if ((UnityEngine.Object)(lodGroup) != (UnityEngine.Object)(null))
			{
				LOD[] array = ((LODGroup)(lodGroup)).GetLODs();
				for (int i = 0; i < array.Length; i++)
				{
					LOD lOD = array[i];
					LodRenderersDict.TryAdd(i, lOD.renderers);
					Renderer[] renderers = lOD.renderers;
					foreach (Renderer renderer in renderers)
					{
						if ((UnityEngine.Object)(renderer) != (UnityEngine.Object)(null) && !list.Exists((CharacterRendererData x) => (UnityEngine.Object)(x.renderer) == (UnityEngine.Object)(renderer)))
						{
							CharacterRendererData item = ((CharMaterialController)(this)).CreateRendererData((Renderer)(renderer));
							list.Add(item);
						}
						if ((UnityEngine.Object)(renderer) != (UnityEngine.Object)(null) && i == 1 && ((UnityEngine.Object)(renderer)).name.EndsWith("Mesh_Body"))
						{
							Lod1Renderer = renderer;
						}
					}
				}
				Log.Info((string)($"Found {list.Count} renderers from LODGroup"));
			}
			else
			{
				Renderer[] renderers = ((UnityEngine.Component)(this)).GetComponentsInChildren<Renderer>(((1)) != 0);
				foreach (Renderer renderer2 in renderers)
				{
					CharacterRendererData item2 = ((CharMaterialController)(this)).CreateRendererData((Renderer)(renderer2));
					list.Add(item2);
				}
			}
			((CharMaterialController)(this)).AppendManagedLodRenderers((List<CharMaterialController.CharacterRendererData>)(list));
			((CharMaterialController)(this)).AppendAddedSpRenderers((List<CharMaterialController.CharacterRendererData>)(list));
			CharacterRenderers = list.ToArray();
			managedLodRenderersDirty = false;
			((CharMaterialController)(this)).InitializeBaseOutlineWidth();
			for (int num = 0; num < CharacterRenderers.Length; num++)
			{
				CharacterRendererData characterRendererData = CharacterRenderers[num];
				if (characterRendererData.propertyBlock == null)
				{
					characterRendererData.propertyBlock = new MaterialPropertyBlock();
				}
			}
		}

		public void InitRootData()
		{
			if ((UnityEngine.Object)(((Transform)(((UnityEngine.Component)(this)).transform)).parent) == (UnityEngine.Object)(null))
			{
				return;
			}
			Parent = ((Transform)(((UnityEngine.Component)(this)).transform)).parent;
			if (!(UnityEngine.Object)(Root) == (UnityEngine.Object)(null))
			{
				return;
			}
			Root = ((Transform)(((Transform)(((UnityEngine.Component)(this)).transform)).parent)).Find((string)("Root"));
			if ((UnityEngine.Object)(Root) == (UnityEngine.Object)(null) || ((Transform)(Root)).childCount == 0)
			{
				return;
			}
			Pelvis = ((Transform)(Root)).GetChild((0));
			if (!(UnityEngine.Object)(HeadRoot) == (UnityEngine.Object)(null))
			{
				return;
			}
			Transform transform = ((Transform)(((UnityEngine.Component)(this)).transform)).Find((string)("Mesh_Face"));
			if ((UnityEngine.Object)(transform) != (UnityEngine.Object)(null))
			{
				SkinnedMeshRenderer skinnedMeshRenderer = (((object)transform != null) ? ((UnityEngine.Component)(transform)).GetComponent<SkinnedMeshRenderer>() : null);
				if ((UnityEngine.Object)(skinnedMeshRenderer) != (UnityEngine.Object)(null) && (UnityEngine.Object)(((SkinnedMeshRenderer)(skinnedMeshRenderer)).rootBone) != (UnityEngine.Object)(null))
				{
					HeadRoot = ((Transform)(((SkinnedMeshRenderer)(skinnedMeshRenderer)).rootBone)).parent;
				}
			}
		}

		public static PropType GetPropTypeByShader(Shader shader)
		{
			UnityEngine.Debug.LogError(("shader name:" + ((UnityEngine.Object)(shader)).name));
			if (((UnityEngine.Object)(shader)).name.Contains("Character"))
			{
				return PropType.CharacterProp;
			}
			if (((UnityEngine.Object)(shader)).name.Contains("Scene"))
			{
				return PropType.SceneProp;
			}
			return PropType.Default;
		}

		private void MarkManagedLodRenderersDirty()
		{
			managedLodRenderersDirty = true;
		}

		private void OnManualLodModelChanged()
		{
			((CharMaterialController)(this)).MarkManagedLodRenderersDirty();
		}

		private void InitCharLodController()
		{
			if ((UnityEngine.Object)(charLodController) == (UnityEngine.Object)(null))
			{
				charLodController = ((UnityEngine.Component)(this)).GetComponent<CharLodController>();
			}
			if ((UnityEngine.Object)(charLodController) != (UnityEngine.Object)(null))
			{
				((CharLodController)(charLodController)).Initialize();
			}
			((CharMaterialController)(this)).MarkManagedLodRenderersDirty();
		}

		private void AppendManagedLodRenderers(List<CharacterRendererData> renderersList)
		{
			if ((UnityEngine.Object)(charLodController) == (UnityEngine.Object)(null))
			{
				charLodController = ((UnityEngine.Component)(this)).GetComponent<CharLodController>();
			}
			if ((UnityEngine.Object)(charLodController) == (UnityEngine.Object)(null))
			{
				return;
			}
			Renderer[] array = ((CharLodController)(charLodController)).GetAllBoundRenderers();
			foreach (Renderer renderer in array)
			{
				if ((UnityEngine.Object)(renderer) != (UnityEngine.Object)(null) && !renderersList.Exists((CharacterRendererData x) => (UnityEngine.Object)(x.renderer) == (UnityEngine.Object)(renderer)))
				{
					renderersList.Add(((CharMaterialController)(this)).CreateRendererData((Renderer)(renderer)));
				}
			}
			((CharMaterialController)(this)).MergeCharLodRenderers((0), (((CharLodController)(charLodController)).GetLodRenderers((0))));
			((CharMaterialController)(this)).MergeCharLodRenderers((1), (((CharLodController)(charLodController)).GetLodRenderers((1))));
		}

		private void EnsureManagedLodRenderers()
		{
			if ((UnityEngine.Object)(charLodController) == (UnityEngine.Object)(null))
			{
				charLodController = ((UnityEngine.Component)(this)).GetComponent<CharLodController>();
			}
			Renderer[] array = ((UnityEngine.Object)(charLodController) != (UnityEngine.Object)(null) ? ((CharLodController)(charLodController)).GetAllBoundRenderers() : Array.Empty<Renderer>());
			if (CharacterRenderers == null)
			{
				return;
			}
			List<CharacterRendererData> list = null;
			foreach (Renderer renderer in array)
			{
				if ((UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
				{
					continue;
				}
				bool flag = false;
				for (int j = 0; j < CharacterRenderers.Length; j++)
				{
					if (CharacterRenderers[j] != null && (UnityEngine.Object)(CharacterRenderers[j].renderer) == (UnityEngine.Object)(renderer))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					if (list == null)
					{
						list = new List<CharacterRendererData>(CharacterRenderers);
					}
					CharacterRendererData characterRendererData = ((CharMaterialController)(this)).CreateRendererData((Renderer)(renderer));
					characterRendererData.propertyBlock = new MaterialPropertyBlock();
					list.Add(characterRendererData);
				}
			}
			if (AddedSpRenderers.Count > 0)
			{
				for (int k = 0; k < AddedSpRenderers.Count; k++)
				{
					Renderer renderer2 = AddedSpRenderers[k];
					if ((UnityEngine.Object)(renderer2) == (UnityEngine.Object)(null))
					{
						continue;
					}
					bool flag2 = false;
					for (int l = 0; l < CharacterRenderers.Length; l++)
					{
						if (CharacterRenderers[l] != null && (UnityEngine.Object)(CharacterRenderers[l].renderer) == (UnityEngine.Object)(renderer2))
						{
							flag2 = true;
							break;
						}
					}
					if (!flag2 && list != null)
					{
						for (int m = CharacterRenderers.Length; m < list.Count; m++)
						{
							if (list[m] != null && (UnityEngine.Object)(list[m].renderer) == (UnityEngine.Object)(renderer2))
							{
								flag2 = true;
								break;
							}
						}
					}
					if (!flag2)
					{
						if (list == null)
						{
							list = new List<CharacterRendererData>(CharacterRenderers);
						}
						CharacterRendererData characterRendererData2 = ((CharMaterialController)(this)).CreateRendererData((Renderer)(renderer2));
						characterRendererData2.isMeshFlag = true;
						characterRendererData2.propertyBlock = new MaterialPropertyBlock();
						list.Add(characterRendererData2);
					}
				}
			}
			if (list != null && list.Count != CharacterRenderers.Length)
			{
				lock (_lock)
				{
					CharacterRenderers = list.ToArray();
				}
			}
			if (!(UnityEngine.Object)(charLodController) == (UnityEngine.Object)(null))
			{
				((CharMaterialController)(this)).MergeCharLodRenderers((0), (((CharLodController)(charLodController)).GetLodRenderers((0))));
				((CharMaterialController)(this)).MergeCharLodRenderers((1), (((CharLodController)(charLodController)).GetLodRenderers((1))));
			}
		}

		private void AppendAddedSpRenderers(List<CharacterRendererData> renderersList)
		{
			for (int i = 0; i < AddedSpRenderers.Count; i++)
			{
				Renderer renderer = AddedSpRenderers[i];
				if (!(UnityEngine.Object)(renderer) == (UnityEngine.Object)(null) && !renderersList.Exists((CharacterRendererData x) => (UnityEngine.Object)(x.renderer) == (UnityEngine.Object)(renderer)))
				{
					CharacterRendererData characterRendererData = ((CharMaterialController)(this)).CreateRendererData((Renderer)(renderer));
					characterRendererData.isMeshFlag = true;
					characterRendererData.propertyBlock = new MaterialPropertyBlock();
					renderersList.Add(characterRendererData);
				}
			}
		}

		private Renderer[] AppendAddedSpRenderersToArray(Renderer[] source)
		{
			if (AddedSpRenderers.Count == 0)
			{
				return source;
			}
			List<Renderer> list = ((source != null) ? new List<Renderer>(source.Length + AddedSpRenderers.Count) : new List<Renderer>(AddedSpRenderers.Count));
			if (source != null)
			{
				list.AddRange(source);
			}
			for (int i = 0; i < AddedSpRenderers.Count; i++)
			{
				Renderer renderer = AddedSpRenderers[i];
				if ((UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
				{
					continue;
				}
				bool flag = false;
				for (int j = 0; j < list.Count; j++)
				{
					if ((UnityEngine.Object)(list[j]) == (UnityEngine.Object)(renderer))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					list.Add(renderer);
				}
			}
			return list.ToArray();
		}

		private void RemoveAddedSpRendererData()
		{
			if (CharacterRenderers == null || AddedSpRenderers.Count == 0)
			{
				return;
			}
			lock (_lock)
			{
				List<CharacterRendererData> list = null;
				for (int i = 0; i < CharacterRenderers.Length; i++)
				{
					CharacterRendererData characterRendererData = CharacterRenderers[i];
					if (characterRendererData != null && characterRendererData.renderer is SkinnedMeshRenderer item && AddedSpRenderers.Contains(item))
					{
						if (list == null)
						{
							list = new List<CharacterRendererData>(CharacterRenderers.Length);
							for (int j = 0; j < i; j++)
							{
								list.Add(CharacterRenderers[j]);
							}
						}
						outlineMaterialStates.Remove(characterRendererData);
						((CharMaterialController.CharacterRendererData)(characterRendererData)).ReleaseCopiedMaterials();
					}
					else
					{
						list?.Add(characterRendererData);
					}
				}
				if (list != null)
				{
					CharacterRenderers = list.ToArray();
				}
			}
		}

		private void MergeCharLodRenderers(int lodId, Renderer[] faceRenderers)
		{
			if (faceRenderers != null)
			{
				for (int i = 0; i < faceRenderers.Length; i++)
				{
					((CharMaterialController)(this)).MergeCharLodRenderer((lodId), (Renderer)(faceRenderers[i]));
				}
			}
		}

		private void MergeCharLodRenderer(int lodId, Renderer faceRenderer)
		{
			if ((UnityEngine.Object)(faceRenderer) == (UnityEngine.Object)(null))
			{
				return;
			}
			if (!LodRenderersDict.TryGetValue(lodId, out var value) || value == null)
			{
				LodRenderersDict[lodId] = new Renderer[1] { faceRenderer };
				return;
			}
			for (int i = 0; i < value.Length; i++)
			{
				if ((UnityEngine.Object)(value[i]) == (UnityEngine.Object)(faceRenderer))
				{
					return;
				}
			}
			Renderer[] array = new Renderer[value.Length + 1];
			Array.Copy(value, array, value.Length);
			array[value.Length] = faceRenderer;
			LodRenderersDict[lodId] = array;
		}

		private Renderer[] AppendCurrentFaceRenderer(Renderer[] source)
		{
			if ((UnityEngine.Object)(charLodController) == (UnityEngine.Object)(null))
			{
				return source;
			}
			Renderer[] array = ((CharLodController)(charLodController)).GetCurrentRenderers();
			if (array == null || array.Length == 0)
			{
				return source;
			}
			if (source == null || source.Length == 0)
			{
				return array;
			}
			List<Renderer> list = new List<Renderer>(source.Length + array.Length);
			list.AddRange(source);
			foreach (Renderer renderer in array)
			{
				if ((UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
				{
					continue;
				}
				bool flag = false;
				for (int j = 0; j < list.Count; j++)
				{
					if ((UnityEngine.Object)(list[j]) == (UnityEngine.Object)(renderer))
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					list.Add(renderer);
				}
			}
			return list.ToArray();
		}

		public bool SwitchFaceLod(int lod)
		{
			if ((UnityEngine.Object)(charLodController) == (UnityEngine.Object)(null))
			{
				charLodController = ((UnityEngine.Component)(this)).GetComponent<CharLodController>();
			}
			if ((UnityEngine.Object)(charLodController) == (UnityEngine.Object)(null))
			{
				return false;
			}
			if (!((CharLodController)(charLodController)).SwitchManualLod((lod)))
			{
				return false;
			}
			((CharMaterialController)(this)).EnsureManagedLodRenderers();
			managedLodRenderersDirty = false;
			if (CurrLod < 0)
			{
				((CharMaterialController)(this)).OnUpdateLod(((1)) != 0);
			}
			else
			{
				((CharMaterialController)(this)).OnLodChange(((1)) != 0);
			}
			((CharMaterialController)(this)).UpdateMaterials(((1)) != 0);
			return true;
		}

		private unsafe CharacterRendererData CreateRendererData(Renderer renderer)
		{
			string text = ((UnityEngine.Object)(renderer)).name;
			MaterialType materialType = default;
			((CharMaterialController)(this)).TryGetMaterialType((string)(text), out *(CharMaterialController.MaterialType*)((UIntPtr)(&materialType)));
			int num = text.IndexOf('_');
			CharacterRendererData characterRendererData = new CharacterRendererData
			{
				renderer = renderer,
				materialType = materialType,
				isHeadExtend = (num >= 0 && text.AsSpan(num + 1).StartsWith("HeadExtend", StringComparison.OrdinalIgnoreCase)),
				isMeshFlag = text.Contains("Mesh"),
				matIDParamsMono = ((GameObject)(((UnityEngine.Component)(renderer)).gameObject)).GetComponent<CharMatIDParamsMono>(),
				ignoreLocalOverlayColor = ((CharMaterialController)(this)).IsCantEffectRenderer((Renderer)(renderer))
			};
			characterRendererData.isOverlayIgnored = characterRendererData.ignoreLocalOverlayColor;
			((CharMaterialController.CharacterRendererData)(characterRendererData)).CopyMaterials();
			return characterRendererData;
		}

		private bool IsCantEffectRenderer(Renderer renderer)
		{
			if ((UnityEngine.Object)(renderer) != (UnityEngine.Object)(null) && CantEffect != null)
			{
				return CantEffect.Contains(renderer);
			}
			return false;
		}

		private void RefreshCantEffectRendererCache()
		{
			if (CharacterRenderers == null)
			{
				return;
			}
			for (int i = 0; i < CharacterRenderers.Length; i++)
			{
				CharacterRendererData characterRendererData = CharacterRenderers[i];
				if (characterRendererData != null)
				{
					characterRendererData.ignoreLocalOverlayColor = ((CharMaterialController)(this)).IsCantEffectRenderer((Renderer)(characterRendererData.renderer));
					characterRendererData.isOverlayIgnored = characterRendererData.ignoreLocalOverlayColor;
				}
			}
		}

		private void InitializeBaseOutlineWidth()
		{
			baseOutlineWidth = 1f;
			if (CharacterRenderers == null)
			{
				return;
			}
			for (int i = 0; i < CharacterRenderers.Length; i++)
			{
				CharacterRendererData characterRendererData = CharacterRenderers[i];
				if (characterRendererData != null && !(UnityEngine.Object)(characterRendererData.renderer) == (UnityEngine.Object)(null) && characterRendererData.materialType == MaterialType.Body)
				{
					baseOutlineWidth = CharMaterialController.GetBaseOutlineWidth((Renderer)(characterRendererData.renderer));
					break;
				}
			}
		}

		private static float GetBaseOutlineWidth(Renderer renderer)
		{
			if ((UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
			{
				return 1f;
			}
			Material[] array = ((Renderer)(renderer)).sharedMaterials;
			foreach (Material material in array)
			{
				if ((UnityEngine.Object)(material) != (UnityEngine.Object)(null) && ((Material)(material)).HasProperty((OutlineWidthPropertyId)))
				{
					return ((Material)(material)).GetFloat((OutlineWidthPropertyId));
				}
			}
			return 1f;
		}

		private static Vector4 GetHairShadowParams(Renderer renderer)
		{
			if ((UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
			{
				return DefaultHairShadowParams;
			}
			Material material = ((Renderer)(renderer)).sharedMaterial;
			if ((UnityEngine.Object)(material) == (UnityEngine.Object)(null))
			{
				return DefaultHairShadowParams;
			}
			if (((Material)(material)).HasProperty((HairShadowMoveEndPropertyId)) && ((Material)(material)).HasProperty((HairShadowFadeWidthPropertyId)))
			{
				return new Vector4(0f, ((Material)(material)).GetFloat((HairShadowMoveEndPropertyId)), ((Material)(material)).GetFloat((HairShadowFadeWidthPropertyId)), 0f);
			}
			if (!((Material)(material)).HasProperty((HairShadowParamsPropertyId)))
			{
				return DefaultHairShadowParams;
			}
			return ((Material)(material)).GetVector((HairShadowParamsPropertyId));
		}

		private unsafe void UpdateHairShadowDirectionSnapshot()
		{
			hairShadowCrossFadeSnapshot = (HairPaintedShadowFollowMainLight ? 1f : 0f);
			hairShadowDirectionBiasSnapshot = Mathf.Clamp((HairPaintedShadowDirectionBias), (-0.5f), (0.5f));
			if (!HairPaintedShadowFollowMainLight)
			{
				hairShadowDirectionControlSnapshot = new Vector4(1f, 0f, 0f, 0f);
				return;
			}
			Vector3 vector;
			if (!(UnityEngine.Object)(Pelvis) != (UnityEngine.Object)(null))
			{
				vector = ((!(UnityEngine.Object)(Parent) != (UnityEngine.Object)(null)) ? ((Transform)(((UnityEngine.Component)(this)).transform)).TransformDirection((Vector3.right)) : ((Transform)(Parent)).TransformDirection((Vector3.right)));
			}
			else
			{
				float num = ((Transform)(Pelvis)).eulerAngles.y + 90f;
				vector = (Quaternion.Euler((0f), (num), (0f))) * (Vector3.right);
			}
			((Vector3*)((nint)(&vector)))->Normalize();
			hairShadowDirectionControlSnapshot = new Vector4(vector.x, vector.y, vector.z, 1f);
		}

		public Vector3 EulerToDir(Vector3 rotation)
		{
			return (Quaternion.Euler((rotation))) * (Vector3.forward);
		}

		public Vector3 GetLightDir()
		{
			return ((CharMaterialController)(this)).EulerToDir((MainLightDir));
		}

		public List<Material> GetMaterials()
		{
			return new List<Material>();
		}

		public bool TryGetMaterialType(string nodeName, out MaterialType materialType)
		{
			materialType = MaterialType.None;
			if (string.IsNullOrEmpty(nodeName))
			{
				return false;
			}
			int num = nodeName.IndexOf('_');
			if (num < 0 || num == nodeName.Length - 1)
			{
				return false;
			}
			string text = nodeName.Substring(num + 1);
			MaterialType materialType2 = MaterialType.None;
			int num2 = -1;
			foreach (MaterialType item in CharMaterialTypeSetting.GetAllowedMaterialTypes((((CharMaterialController)(this)).HeroId)))
			{
				if (item != MaterialType.None)
				{
					string text2 = item.ToString();
					if (text.StartsWith(text2, StringComparison.OrdinalIgnoreCase) && text2.Length > num2)
					{
						materialType2 = item;
						num2 = text2.Length;
					}
				}
			}
			if (materialType2 == MaterialType.None)
			{
				return false;
			}
			materialType = materialType2;
			return true;
		}

		public unsafe MaterialType GetMaterialType(string name)
		{
			MaterialType result = default;
			((CharMaterialController)(this)).TryGetMaterialType((string)(name), out *(CharMaterialController.MaterialType*)((UIntPtr)(&result)));
			return result;
		}

		public void ChangeMaterial(MaterialType type, Material material)
		{
			((CharMaterialController)(this)).ResetHasApplyParams();
			CharacterRendererData[] characterRenderers = CharacterRenderers;
			foreach (CharacterRendererData characterRendererData in characterRenderers)
			{
				if (characterRendererData.materialType == type)
				{
					((Renderer)(characterRendererData.renderer)).material = (Material)(material);
					return;
				}
			}
			Log.Error((string)(ZString.Format((string)("没有找到对应的 Rednerer {0}"), (CharMaterialController.MaterialType)((int)type))));
		}

		public List<Renderer> GetMaterialTypeRenderer(MaterialType matType, bool onlyCurrentLod = false)
		{
			CharMateialTransfer charMateialTransfer = ((UnityEngine.Component)(this)).GetComponent<CharMateialTransfer>();
			if ((UnityEngine.Object)(charMateialTransfer) == (UnityEngine.Object)(null))
			{
				return new List<Renderer>();
			}
			return ((CharMateialTransfer)(charMateialTransfer)).GetMaterialTypeRenderer((CharMaterialController.MaterialType)((int)matType), ((onlyCurrentLod ? ((byte)1) : ((byte)0))) != 0);
		}

		public bool ChangeMaterialByRenderer(Renderer renderer, string[] materialPaths)
		{
			CharMateialTransfer charMateialTransfer = ((UnityEngine.Component)(this)).GetComponent<CharMateialTransfer>();
			if ((UnityEngine.Object)(charMateialTransfer) == (UnityEngine.Object)(null))
			{
				return false;
			}
			return ((CharMateialTransfer)(charMateialTransfer)).ChangeMaterialByRenderer((Renderer)(renderer), (materialPaths));
		}

		public bool ChangeMaterialByRenderer(Renderer renderer, string materialPath, int index)
		{
			CharMateialTransfer charMateialTransfer = ((UnityEngine.Component)(this)).GetComponent<CharMateialTransfer>();
			if ((UnityEngine.Object)(charMateialTransfer) == (UnityEngine.Object)(null))
			{
				return false;
			}
			return ((CharMateialTransfer)(charMateialTransfer)).ChangeMaterialByRenderer((Renderer)(renderer), (string)(materialPath), (index));
		}

		public Vector3 GetCurrentCameraEulerAngles(bool isMainThread = true)
		{
			return CharMaterialController.GetCameraEulerAngles((Camera)(((CharMaterialController)(this)).GetActiveCamera(((isMainThread ? ((byte)1) : ((byte)0))) != 0)));
		}

		private static Vector3 GetCameraEulerAngles(Camera activeCamera)
		{
			if ((UnityEngine.Object)(activeCamera) != (UnityEngine.Object)(null))
			{
				return ((Transform)(((UnityEngine.Component)(activeCamera)).transform)).eulerAngles;
			}
			Log.LogWarning((string)("No active camera found"));
			return Vector3.zero;
		}

		private Camera GetActiveCamera(bool isMainThread = true)
		{
			return UnityEngine.Rendering.Universal.RenderManager.GetCurrentCamera();
		}

		private float ResolveFollowCameraYaw(Camera orientationCamera)
		{
			if (!IsLightFollowCamera || !MaintainCharacterLightDarkSeparation)
			{
				return MainCamRotation.y;
			}
			return ((CharMaterialController)(this)).GetCameraToCharYaw((Camera)(orientationCamera), (MainCamRotation.y));
		}

		private unsafe float GetCameraToCharYaw(Camera activeCamera, float fallbackYaw)
		{
			if ((UnityEngine.Object)(activeCamera) == (UnityEngine.Object)(null))
			{
				return fallbackYaw;
			}
			Vector3 vector = (((Transform)(((UnityEngine.Component)(((CharMaterialController)(this)).LightFrameController)).transform)).position) - (((Transform)(((UnityEngine.Component)(activeCamera)).transform)).position);
			vector.y = 0f;
			if (((Vector3*)((nint)(&vector)))->sqrMagnitude < 1E-06f)
			{
				return fallbackYaw;
			}
			return Mathf.Atan2((vector.x), (vector.z)) * 57.29578f;
		}

		public void SetCameraFOV()
		{
			Camera camera = UnityEngine.Rendering.Universal.RenderManager.GetCurrentCamera();
			if ((UnityEngine.Object)(camera) != (UnityEngine.Object)(null))
			{
				float num = ((Camera)(camera)).fieldOfView;
				if (Mathf.Abs((num - lastFOV)) > 0.001f)
				{
					Shader.SetGlobalFloat((string)("_CameraFOV"), (num));
					lastFOV = num;
				}
			}
		}

		private void CheckMaterialPass()
		{
			if (CharacterRenderers == null)
			{
				return;
			}
			for (int i = 0; i < CharacterRenderers.Length; i++)
			{
				CharacterRendererData characterRendererData = CharacterRenderers[i];
				if (characterRendererData == null || (UnityEngine.Object)(characterRendererData.renderer) == (UnityEngine.Object)(null))
				{
					continue;
				}
				Material[] array = ((Renderer)(characterRendererData.renderer)).sharedMaterials;
				for (int j = 0; j < array.Length; j++)
				{
					if ((UnityEngine.Object)(array[j]) == (UnityEngine.Object)(null))
					{
						continue;
					}
					if (characterRendererData.materialType != MaterialType.Hair)
					{
						for (int k = 0; k < NonHairDisabledPasses.Length; k++)
						{
							((Material)(array[j])).SetShaderPassEnabled((string)(NonHairDisabledPasses[k]), ((0)) != 0);
						}
					}
					((Material)(array[j])).SetShaderPassEnabled((string)("FringeShadowMask"), ((((Material)(array[j])).GetShaderPassEnabled((string)("HairTrans")) ? ((byte)1) : ((byte)0))) != 0);
				}
			}
		}

		private void ApplySHFromLightProbes()
		{
			if (CharacterRenderers != null)
			{
				for (int i = 0; i < CharacterRenderers.Length; i++)
				{
					CharacterRendererData obj = CharacterRenderers[i];
					List<Vector3> list = new List<Vector3>();
					List<SphericalHarmonicsL2> list2 = new List<SphericalHarmonicsL2>();
					List<Vector4> list3 = new List<Vector4>();
					list.Add(((Transform)(((GameObject)(((UnityEngine.Component)(this)).gameObject)).transform)).position);
					MaterialPropertyBlock materialPropertyBlock = CharacterRenderers[i].propertyBlock;
					LightProbes.CalculateInterpolatedLightAndOcclusionProbes((List<Vector3>)(list), (List<SphericalHarmonicsL2>)(list2), (List<Vector4>)(list3));
					((Renderer)(obj.renderer)).GetPropertyBlock((MaterialPropertyBlock)(materialPropertyBlock));
					((MaterialPropertyBlock)(materialPropertyBlock)).CopySHCoefficientArraysFrom((List<SphericalHarmonicsL2>)(list2));
					((MaterialPropertyBlock)(materialPropertyBlock)).CopyProbeOcclusionArrayFrom((List<Vector4>)(list3));
					((Renderer)(obj.renderer)).SetPropertyBlock((MaterialPropertyBlock)(materialPropertyBlock));
				}
			}
		}

		public int GetCurrentLodIndex()
		{
			if (!HasInit)
			{
				((CharMaterialController)(this)).InitCharacterRenderers();
			}
			if (InSpecicalMode && _spForcedLod >= 0)
			{
				return _spForcedLod;
			}
			return Math.Max(((UnityEngine.Object)(Lod1Renderer) != (UnityEngine.Object)(null) && ((Renderer)(Lod1Renderer)).isVisible) ? 1 : 0, QualitySettings.maximumLODLevel);
		}

		private void OnUpdateLod(bool applyChange)
		{
			int num = ((CharMaterialController)(this)).GetCurrentLodIndex();
			if (CurrLod != num)
			{
				CurrLod = num;
				((CharMaterialController)(this)).OnLodChange(((applyChange ? ((byte)1) : ((byte)0))) != 0);
			}
		}

		public Dictionary<int, Renderer[]> GetLodRenderers()
		{
			if (!HasInit)
			{
				((CharMaterialController)(this)).InitCharacterRenderers();
			}
			return LodRenderersDict;
		}

		public Renderer[] GetCurrLodRenders()
		{
			if (!HasInit)
			{
				((CharMaterialController)(this)).InitCharacterRenderers();
			}
			if (CurrLodRenders == null)
			{
				((CharMaterialController)(this)).OnUpdateLod(((0)) != 0);
			}
			return CurrLodRenders;
		}

		private void OnLodChange(bool applyChange = true)
		{
			if ((UnityEngine.Object)(lodGroup) != (UnityEngine.Object)(null))
			{
				LOD[] array = ((LODGroup)(lodGroup)).GetLODs();
				if (CurrLod >= array.Length)
				{
					UnityEngine.Debug.LogError((ZString.Format((string)("CurrLod:{0} >= lods.Length:{1}, {2}"), (CurrLod), (array.Length), (string)(((UnityEngine.Object)(((UnityEngine.Component)(this)).gameObject)).name))));
					return;
				}
				CurrLodRenders = array[CurrLod].renderers;
			}
			else
			{
				CurrLodRenders = new Renderer[CharacterRenderers.Length];
				for (int i = 0; i < CharacterRenderers.Length; i++)
				{
					CurrLodRenders[i] = CharacterRenderers[i].renderer;
				}
			}
			CurrLodRenders = ((CharMaterialController)(this)).AppendCurrentFaceRenderer((CurrLodRenders));
			CurrLodRenders = ((CharMaterialController)(this)).AppendAddedSpRenderersToArray((CurrLodRenders));
			if (CurrLodRenders != null && CurrLodRenders.Length != 0 && (!HasApplyLodRenderers || applyChange))
			{
				HasApplyLodRenderers = true;
				if ((UnityEngine.Object)(perObjectShadow) != (UnityEngine.Object)(null))
				{
					PerObjectShadow.SetRenderer((PerObjectShadow)(perObjectShadow), (CurrLodRenders));
				}
				if ((UnityEngine.Object)(CharMateialTransfer) != (UnityEngine.Object)(null))
				{
					((CharMateialTransfer)(CharMateialTransfer)).OnLodRendererChange((CurrLodRenders), (CurrLod));
				}
			}
		}

		public void ResetAnimation()
		{
		}

		public void InitCharacterTimeline(string timelineName, float initTime, out PlayableDirector director)
		{
			Transform transform = ((UnityEngine.Component)(this)).transform;
			director = ((CharMaterialController)(this)).InitTimelineAndBinding((Transform)(transform), (string)(timelineName), (initTime));
			characterPlayableDirector = director;
		}

		public void InterruptCharacterTimeline()
		{
			if ((UnityEngine.Object)(ghostEffectController) == (UnityEngine.Object)(null))
			{
				ghostEffectController = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).GetComponent<GhostEffectController>();
			}
			if ((UnityEngine.Object)(ghostEffectController) != (UnityEngine.Object)(null))
			{
				ghostEffectController.openGhost = false;
			}
			if ((UnityEngine.Object)(characterPlayableDirector) != (UnityEngine.Object)(null))
			{
				((PlayableDirector)(characterPlayableDirector)).Stop();
			}
			((CharMaterialController)(this)).Reset();
		}

		public void MoveCharacterTimeline(float targetTime)
		{
			if ((UnityEngine.Object)(characterPlayableDirector) != (UnityEngine.Object)(null) && (UnityEngine.Object)(((PlayableDirector)(characterPlayableDirector)).playableAsset) != (UnityEngine.Object)(null))
			{
				((PlayableDirector)(characterPlayableDirector)).time = (Mathf.Clamp((targetTime), (0f), ((float)((PlayableDirector)(characterPlayableDirector)).duration)));
				((PlayableDirector)(characterPlayableDirector)).Evaluate();
			}
		}

		public void PlayEffectTimeline(GameObject effectObj, string effectPrefabPath, out PlayableDirector director, Action timelineOverCallBack = null, DirectorUpdateMode updatemode = DirectorUpdateMode.GameTime)
		{
			director = null;
			if ((UnityEngine.Object)(effectObj) == (UnityEngine.Object)(null))
			{
				return;
			}
			GhostEffectController ghostEffectController = ((GameObject)(((UnityEngine.Component)(this)).gameObject)).GetComponentInChildren<GhostEffectController>(((1)) != 0);
			if ((UnityEngine.Object)(ghostEffectController) != (UnityEngine.Object)(null))
			{
				((Behaviour)(ghostEffectController)).enabled = ((1)) != 0;
			}
			EffectController effectController = GameObjectExt.GetOrAddComponent<EffectController>((GameObject)(((GameObject)(effectObj)).gameObject));
			if ((UnityEngine.Object)(effectController) == (UnityEngine.Object)(null))
			{
				return;
			}
			effectController.isAutoDestroy = true;
			director = ((GameObject)(effectObj)).GetComponent<PlayableDirector>();
			if (!(UnityEngine.Object)(director) != (UnityEngine.Object)(null) || !(UnityEngine.Object)(((PlayableDirector)(director)).playableAsset) != (UnityEngine.Object)(null))
			{
				return;
			}
			((CharMaterialController)(this)).OnEffectTimelineLoadSuccess((PlayableDirector)(director));
			((PlayableDirector)(director)).playOnAwake = ((0)) != 0;
			TimelineAsset timelineAsset = ((PlayableDirector)(director)).playableAsset as TimelineAsset;
			Animator animator = GameObjectExt.GetOrAddComponent<Animator>((GameObject)(((UnityEngine.Component)(((UnityEngine.Component)(this)).transform)).gameObject));
			if ((UnityEngine.Object)(timelineAsset) == (UnityEngine.Object)(null))
			{
				UnityEngine.Debug.LogErrorFormat((string)("timelineAsset is null: {0} {1} "), (new object[2]
				{
					effectPrefabPath,
					((UnityEngine.Object)(((Transform)(((UnityEngine.Component)(this)).transform)).parent)).name
				}));
				return;
			}
			if (((TimelineAsset)(timelineAsset)).outputTrackCount > 0)
			{
				((PlayableDirector)(director)).SetGenericBinding((UnityEngine.Object)(((TimelineAsset)(timelineAsset)).GetOutputTrack((0))), (UnityEngine.Object)(animator));
			}
			((PlayableDirector)(director)).playableAsset = (PlayableAsset)(timelineAsset);
			((PlayableDirector)(director)).timeUpdateMode = (DirectorUpdateMode)((int)updatemode);
			((PlayableDirector)(director)).extrapolationMode = (DirectorWrapMode)(2);
			if (timelineOverCallBack != null)
			{
				effectController.playingEffectPath = effectPrefabPath;
				effectController.playingUserCallback = timelineOverCallBack;
				effectController.playingMaterial = this;
				((EffectController)(effectController)).EnsureEffectTimelineStopped();
				((PlayableDirector)(director)).stopped -= (Action<PlayableDirector>)(effectController.effectTimelineStopped);
				((PlayableDirector)(director)).stopped += (Action<PlayableDirector>)(effectController.effectTimelineStopped);
				effectController.timelineOverCallBack = effectController.effectTimelineStopped;
			}
			((PlayableDirector)(director)).Play();
			((PlayableDirector)(director)).Evaluate();
		}

		private void OnEffectTimelineLoadSuccess(PlayableDirector director)
		{
			((Behaviour)(director)).enabled = ((1)) != 0;
		}

		internal void OnEffectTimelinePlayFinish(string effectPrefabPath)
		{
			((CharMaterialController)(this)).ResetTransparent();
			((CharMaterialController)(this)).DisableAllSecondEffects();
		}

		public void SetPlayerEnterTimeline(PlayableDirector director)
		{
			playerEnterTimeline = director;
		}

		public void SetPlayerExitTimeline(PlayableDirector director)
		{
			playerExitTimeline = director;
		}

		public void ClearPlayerEnterTimeline()
		{
			playerEnterTimeline = null;
			playerEnterAbortCallBack = null;
			((CharMaterialController)(this)).DisableAllSecondEffects();
		}

		public void ClearPlayerExitTimeline()
		{
			playerExitTimeline = null;
			playerExitAbortCallBack = null;
			((CharMaterialController)(this)).DisableAllSecondEffects();
		}

		public unsafe void PlayHeroEnterEffect(GameObject effectObj, string effectPrefabPath, Action timelineOverCallBack = null, Action timelineAbortCallBack = null, DirectorUpdateMode updatemode = DirectorUpdateMode.GameTime)
		{
			if ((UnityEngine.Object)(playerExitTimeline) != (UnityEngine.Object)(null))
			{
				((Behaviour)(playerExitTimeline)).enabled = ((0)) != 0;
				playerExitAbortCallBack?.Invoke();
			}
			playerEnterAbortCallBack = timelineAbortCallBack;
			PlayableDirector playableDirector = default;
			((CharMaterialController)(this)).PlayEffectTimeline((GameObject)(effectObj), (string)(effectPrefabPath), out *(PlayableDirector*)((UIntPtr)(&playableDirector)), (Action)(timelineOverCallBack), (DirectorUpdateMode)((int)updatemode));
			((CharMaterialController)(this)).SetPlayerEnterTimeline((PlayableDirector)(playableDirector));
		}

		public unsafe void PlayHeroExitEffect(GameObject effectObj, string effectPrefabPath, Action timelineOverCallBack = null, Action timelineAbortCallBack = null, DirectorUpdateMode updatemode = DirectorUpdateMode.GameTime)
		{
			if ((UnityEngine.Object)(playerEnterTimeline) != (UnityEngine.Object)(null))
			{
				((Behaviour)(playerEnterTimeline)).enabled = ((0)) != 0;
				playerEnterAbortCallBack?.Invoke();
			}
			playerExitAbortCallBack = timelineAbortCallBack;
			PlayableDirector playableDirector = default;
			((CharMaterialController)(this)).PlayEffectTimeline((GameObject)(effectObj), (string)(effectPrefabPath), out *(PlayableDirector*)((UIntPtr)(&playableDirector)), (Action)(timelineOverCallBack), (DirectorUpdateMode)((int)updatemode));
			((CharMaterialController)(this)).SetPlayerExitTimeline((PlayableDirector)(playableDirector));
		}

		public unsafe void PlayHeroBeHitEffect(GameObject effectObj, string effectPrefabPath, Action timelineOverCallBack = null, DirectorUpdateMode updatemode = DirectorUpdateMode.GameTime)
		{
			PlayableDirector playableDirector = default;
			((CharMaterialController)(this)).PlayEffectTimeline((GameObject)(effectObj), (string)(effectPrefabPath), out *(PlayableDirector*)((UIntPtr)(&playableDirector)), (Action)(null), (DirectorUpdateMode)((int)updatemode));
		}

		public unsafe void PlayEffectWithTimeline(GameObject effectObj, string effectPrefabPath, Action timelineOverCallBack = null, DirectorUpdateMode updatemode = DirectorUpdateMode.GameTime)
		{
			PlayableDirector playableDirector = default;
			((CharMaterialController)(this)).PlayEffectTimeline((GameObject)(effectObj), (string)(effectPrefabPath), out *(PlayableDirector*)((UIntPtr)(&playableDirector)), (Action)(timelineOverCallBack), (DirectorUpdateMode)((int)updatemode));
		}

		private void DestroyTimeline(PlayableDirector timeline)
		{
			if ((UnityEngine.Object)(timeline) != (UnityEngine.Object)(null))
			{
				((Behaviour)(timeline)).enabled = ((0)) != 0;
			}
		}

		private GameObject LoadEffectPrefab(string effectPath)
		{
			return AssetCache.GetCachedAssetAutoLoad<GameObject>((string)(effectPath));
		}

		private PlayableDirector InitTimelineAndBinding(Transform targetTrans, string timelineName = "", float initTime = 0f)
		{
			PlayableDirector director = ((UnityEngine.Component)(targetTrans)).GetComponent<PlayableDirector>();
			if ((UnityEngine.Object)(director) == (UnityEngine.Object)(null))
			{
				director = ((GameObject)(((UnityEngine.Component)(targetTrans)).gameObject)).AddComponent<PlayableDirector>();
				((PlayableDirector)(director)).extrapolationMode = (DirectorWrapMode)(0);
			}
			((PlayableDirector)(director)).playOnAwake = ((0)) != 0;
			TimelineAsset timelineAsset = ((PlayableDirector)(director)).playableAsset as TimelineAsset;
			if (!string.IsNullOrEmpty(timelineName) && Application.isPlaying)
			{
				timelineAsset = AssetCache.GetCachedAssetAutoLoad<TimelineAsset>((string)(timelineName));
			}
			if ((UnityEngine.Object)(timelineAsset) == (UnityEngine.Object)(null))
			{
				return director;
			}
			if (((TimelineAsset)(timelineAsset)).outputTrackCount > 0)
			{
				Animator animator = GameObjectExt.GetOrAddComponent<Animator>((GameObject)(((UnityEngine.Component)(targetTrans)).gameObject));
				((PlayableDirector)(director)).SetGenericBinding((UnityEngine.Object)(((TimelineAsset)(timelineAsset)).GetOutputTrack((0))), (UnityEngine.Object)(animator));
			}
			((PlayableDirector)(director)).initialTime = (initTime);
			((PlayableDirector)(director)).playableAsset = (PlayableAsset)(timelineAsset);
			((PlayableDirector)(director)).playOnAwake = ((UnityEngine.Rendering.Universal.RenderManager.Instance.isPreBattle ? ((byte)1) : ((byte)0))) != 0;
			((PlayableDirector)(director)).stopped += (Action<PlayableDirector>)((Action<PlayableDirector>)((PlayableDirector playableDirector) =>
			{
				((PlayableDirector)(director)).playableAsset = (PlayableAsset)(null);
				((CharMaterialController)(this)).Reset();
			}));
			return director;
		}

		public unsafe async void SetCharToSpecialModel(int spIndex, bool toSpecial)
		{
			if (InSpecicalMode == toSpecial)
			{
				return;
			}
			InSpecicalMode = toSpecial;
			int requestVersion = ++_spModelRequestVersion;
			if (!toSpecial)
			{
				foreach (KeyValuePair<SkinnedMeshRenderer, SkinMeshInfo> cacheModelMesh in CacheModelMeshes)
				{
					SkinnedMeshRenderer key = cacheModelMesh.Key;
					SkinMeshInfo value = cacheModelMesh.Value;
					if ((UnityEngine.Object)(key) != (UnityEngine.Object)(null))
					{
						CharMaterialController.ReplaceSkinnedMesh((SkinnedMeshRenderer)(key), (Mesh)(value.SkinnedMesh), (value.SkinnedLocalBounds));
						((Renderer)(key)).sharedMaterials = (value.SkinnedMaterials);
						CharMaterialController.RestoreSpMatIDParams((SkinnedMeshRenderer)(key), in *(CharMaterialController.SkinMeshInfo*)((UIntPtr)(&value)));
					}
					CharMaterialController.DestroyMaterials((value.CopiedSpMaterials));
				}
				((CharMaterialController)(this)).RemoveAddedSpRendererData();
				for (int i = 0; i < AddedSpRenderers.Count; i++)
				{
					SkinnedMeshRenderer skinnedMeshRenderer = AddedSpRenderers[i];
					if (!(UnityEngine.Object)(skinnedMeshRenderer) == (UnityEngine.Object)(null))
					{
						GameObject gameObject = ((UnityEngine.Component)(skinnedMeshRenderer)).gameObject;
						if (Application.isPlaying)
						{
							UnityEngine.Object.Destroy((UnityEngine.Object)(gameObject));
						}
						else
						{
							UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(gameObject));
						}
					}
				}
				AddedSpRenderers.Clear();
				_addedSpRenderersVersion++;
				CacheModelMeshes.Clear();
				_spForcedLod = -1;
				if ((UnityEngine.Object)(lodGroup) != (UnityEngine.Object)(null))
				{
					((LODGroup)(lodGroup)).ForceLOD((-1));
				}
				((CharMaterialController)(this)).SyncSpModelMaterials();
				return;
			}
			if ((UnityEngine.Object)(((Transform)(((UnityEngine.Component)(this)).transform)).parent) == (UnityEngine.Object)(null))
			{
				InSpecicalMode = false;
				return;
			}
			string charPrefabName = ((UnityEngine.Object)(((Transform)(((UnityEngine.Component)(this)).transform)).parent)).name.Replace("(Clone)", "").Replace("(Instance)", "")
				.Replace(" ", "");
			string text = string.Format(CharSpBundlePath, charPrefabName, spIndex);
			if (!ResManager.AssetExist((string)(text)))
			{
				InSpecicalMode = false;
				UnityEngine.Debug.LogError((ZString.Format((string)("Asset not exist, {0}"), (string)(text))));
				return;
			}
			ETTask<GameObject> eTTask = ((ETTask<GameObject>)(ResManager.LoadAsync<GameObject>((string)(text)))).GetAwaiter();
			if (!((ETTask<GameObject>)(eTTask)).IsCompleted)
			{
				await eTTask;
				object obj = default;
				eTTask = (ETTask<GameObject>)obj;
			}
			GameObject gameObject2 = ((ETTask<GameObject>)(eTTask)).GetResult();
			if ((UnityEngine.Object)(this) == (UnityEngine.Object)(null) || requestVersion != _spModelRequestVersion || !InSpecicalMode)
			{
				return;
			}
			if ((UnityEngine.Object)(gameObject2) == (UnityEngine.Object)(null) || (UnityEngine.Object)(((Transform)(((UnityEngine.Component)(this)).transform)).parent) == (UnityEngine.Object)(null))
			{
				InSpecicalMode = false;
				return;
			}
			SkinnedMeshRenderer[] array = ((GameObject)(gameObject2)).GetComponentsInChildren<SkinnedMeshRenderer>(((1)) != 0);
			((CharMaterialController)(this)).OnUpdateLod(((HasInit ? ((byte)1) : ((byte)0))) != 0);
			Renderer[] array2 = ((CharMaterialController)(this)).GetCurrLodRenders();
			Renderer renderer = ((array2 != null) ? Array.Find(array2, (Renderer rd) => (UnityEngine.Object)(rd) != (UnityEngine.Object)(null)) : null);
			Transform transform = ((Transform)(((UnityEngine.Component)(this)).transform)).parent;
			SkinnedMeshRenderer skinnedMeshRenderer2 = null;
			List<SkinnedMeshRenderer> list = new List<SkinnedMeshRenderer>();
			SkinnedMeshRenderer[] array3 = array;
			foreach (SkinnedMeshRenderer skinnedMeshRenderer3 in array3)
			{
				if ((UnityEngine.Object)(skinnedMeshRenderer3) == (UnityEngine.Object)(null))
				{
					continue;
				}
				string replaceName = ((UnityEngine.Object)(((UnityEngine.Component)(skinnedMeshRenderer3)).gameObject)).name;
				if (((array2 != null) ? Array.Find(array2, (Renderer rd) => (UnityEngine.Object)(rd) != (UnityEngine.Object)(null) && string.Equals(((UnityEngine.Object)(((UnityEngine.Component)(rd)).gameObject)).name, replaceName, StringComparison.OrdinalIgnoreCase)) : null) is SkinnedMeshRenderer skinnedMeshRenderer4)
				{
					if (!CacheModelMeshes.ContainsKey(skinnedMeshRenderer4))
					{
						Material[] array4 = null;
						Material[] array5 = ((Renderer)(skinnedMeshRenderer3)).sharedMaterials;
						if (Application.isPlaying)
						{
							array4 = CharMaterialController.CreateRuntimeMaterialCopies((array5));
							array5 = array4;
						}
						SkinMeshInfo value2 = new SkinMeshInfo
						{
							SkinnedMesh = ((SkinnedMeshRenderer)(skinnedMeshRenderer4)).sharedMesh,
							SkinnedLocalBounds = ((Renderer)(skinnedMeshRenderer4)).localBounds,
							SkinnedMaterials = ((Renderer)(skinnedMeshRenderer4)).sharedMaterials,
							CopiedSpMaterials = array4
						};
						CharMaterialController.ApplySpMatIDParams((SkinnedMeshRenderer)(skinnedMeshRenderer4), (SkinnedMeshRenderer)(skinnedMeshRenderer3), ref *(CharMaterialController.SkinMeshInfo*)((UIntPtr)(&value2)));
						CacheModelMeshes.Add(skinnedMeshRenderer4, value2);
						CharMaterialController.ReplaceSkinnedMesh((SkinnedMeshRenderer)(skinnedMeshRenderer4), (Mesh)(((SkinnedMeshRenderer)(skinnedMeshRenderer3)).sharedMesh), (((Renderer)(skinnedMeshRenderer3)).localBounds));
						((Renderer)(skinnedMeshRenderer4)).sharedMaterials = (array5);
					}
					if ((UnityEngine.Object)(skinnedMeshRenderer2) == (UnityEngine.Object)(null))
					{
						skinnedMeshRenderer2 = skinnedMeshRenderer4;
					}
					continue;
				}
				GameObject gameObject3 = new GameObject(replaceName);
				if ((UnityEngine.Object)(skinnedMeshRenderer2) != (UnityEngine.Object)(null))
				{
					((Transform)(((GameObject)(gameObject3)).transform)).SetParent((Transform)(((Transform)(((UnityEngine.Component)(skinnedMeshRenderer2)).transform)).parent), ((0)) != 0);
				}
				else
				{
					((Transform)(((GameObject)(gameObject3)).transform)).SetParent((Transform)(transform), ((0)) != 0);
				}
				((Transform)(((GameObject)(gameObject3)).transform)).localPosition = (((Transform)(((UnityEngine.Component)(skinnedMeshRenderer3)).transform)).localPosition);
				((Transform)(((GameObject)(gameObject3)).transform)).localRotation = (((Transform)(((UnityEngine.Component)(skinnedMeshRenderer3)).transform)).localRotation);
				((Transform)(((GameObject)(gameObject3)).transform)).localScale = (((Transform)(((UnityEngine.Component)(skinnedMeshRenderer3)).transform)).localScale);
				Renderer renderer2 = ((UnityEngine.Object)(skinnedMeshRenderer2) != (UnityEngine.Object)(null) ? skinnedMeshRenderer2 : renderer);
				((GameObject)(gameObject3)).layer = ((UnityEngine.Object)(renderer2) != (UnityEngine.Object)(null) ? ((GameObject)(((UnityEngine.Component)(renderer2)).gameObject)).layer : ((GameObject)(((UnityEngine.Component)(skinnedMeshRenderer3)).gameObject)).layer);
				((GameObject)(gameObject3)).SetActive(((((GameObject)(((UnityEngine.Component)(skinnedMeshRenderer3)).gameObject)).activeSelf ? ((byte)1) : ((byte)0))) != 0);
				SkinnedMeshRenderer skinnedMeshRenderer5 = ((GameObject)(gameObject3)).AddComponent<SkinnedMeshRenderer>();
				((SkinnedMeshRenderer)(skinnedMeshRenderer5)).sharedMesh = (Mesh)(((SkinnedMeshRenderer)(skinnedMeshRenderer3)).sharedMesh);
				((Renderer)(skinnedMeshRenderer5)).sharedMaterials = (((Renderer)(skinnedMeshRenderer3)).sharedMaterials);
				((Renderer)(skinnedMeshRenderer5)).localBounds = (((Renderer)(skinnedMeshRenderer3)).localBounds);
				((SkinnedMeshRenderer)(skinnedMeshRenderer5)).quality = (SkinQuality)((int)((SkinnedMeshRenderer)(skinnedMeshRenderer3)).quality);
				((SkinnedMeshRenderer)(skinnedMeshRenderer5)).skinnedMotionVectors = ((((SkinnedMeshRenderer)(skinnedMeshRenderer3)).skinnedMotionVectors ? ((byte)1) : ((byte)0))) != 0;
				((SkinnedMeshRenderer)(skinnedMeshRenderer5)).updateWhenOffscreen = ((((SkinnedMeshRenderer)(skinnedMeshRenderer3)).updateWhenOffscreen ? ((byte)1) : ((byte)0))) != 0;
				((Renderer)(skinnedMeshRenderer5)).shadowCastingMode = (ShadowCastingMode)((int)((Renderer)(skinnedMeshRenderer3)).shadowCastingMode);
				((Renderer)(skinnedMeshRenderer5)).receiveShadows = ((((Renderer)(skinnedMeshRenderer3)).receiveShadows ? ((byte)1) : ((byte)0))) != 0;
				((Renderer)(skinnedMeshRenderer5)).enabled = ((((Renderer)(skinnedMeshRenderer3)).enabled ? ((byte)1) : ((byte)0))) != 0;
				if ((UnityEngine.Object)(renderer2) != (UnityEngine.Object)(null))
				{
					((Renderer)(skinnedMeshRenderer5)).renderingLayerMask = (((CharMaterialController)(this)).GetUnoverriddenRenderingLayerMask((Renderer)(renderer2)));
				}
				CharMaterialController.CopySpMatIDParamsToAddedRenderer((GameObject)(gameObject3), (SkinnedMeshRenderer)(skinnedMeshRenderer3));
				AddedSpRenderers.Add(skinnedMeshRenderer5);
				if ((UnityEngine.Object)(skinnedMeshRenderer2) != (UnityEngine.Object)(null))
				{
					((SkinnedMeshRenderer)(skinnedMeshRenderer5)).rootBone = (Transform)(((SkinnedMeshRenderer)(skinnedMeshRenderer2)).rootBone);
					((SkinnedMeshRenderer)(skinnedMeshRenderer5)).bones = (((SkinnedMeshRenderer)(skinnedMeshRenderer2)).bones);
				}
				else
				{
					list.Add(skinnedMeshRenderer5);
				}
			}
			if (list.Count > 0 && (UnityEngine.Object)(skinnedMeshRenderer2) != (UnityEngine.Object)(null))
			{
				Transform transform2 = ((Transform)(((UnityEngine.Component)(skinnedMeshRenderer2)).transform)).parent;
				int num2 = ((GameObject)(((UnityEngine.Component)(skinnedMeshRenderer2)).gameObject)).layer;
				uint num3 = ((CharMaterialController)(this)).GetUnoverriddenRenderingLayerMask((Renderer)(skinnedMeshRenderer2));
				for (int num4 = 0; num4 < list.Count; num4++)
				{
					SkinnedMeshRenderer skinnedMeshRenderer6 = list[num4];
					if (!(UnityEngine.Object)(skinnedMeshRenderer6) == (UnityEngine.Object)(null))
					{
						if ((UnityEngine.Object)(transform2) != (UnityEngine.Object)(null) && (UnityEngine.Object)(((Transform)(((UnityEngine.Component)(skinnedMeshRenderer6)).transform)).parent) != (UnityEngine.Object)(transform2))
						{
							Vector3 vector = ((Transform)(((UnityEngine.Component)(skinnedMeshRenderer6)).transform)).localPosition;
							Quaternion quaternion2 = ((Transform)(((UnityEngine.Component)(skinnedMeshRenderer6)).transform)).localRotation;
							Vector3 vector2 = ((Transform)(((UnityEngine.Component)(skinnedMeshRenderer6)).transform)).localScale;
							((Transform)(((UnityEngine.Component)(skinnedMeshRenderer6)).transform)).SetParent((Transform)(transform2), ((0)) != 0);
							((Transform)(((UnityEngine.Component)(skinnedMeshRenderer6)).transform)).localPosition = (vector);
							((Transform)(((UnityEngine.Component)(skinnedMeshRenderer6)).transform)).localRotation = (quaternion2);
							((Transform)(((UnityEngine.Component)(skinnedMeshRenderer6)).transform)).localScale = (vector2);
						}
						((GameObject)(((UnityEngine.Component)(skinnedMeshRenderer6)).gameObject)).layer = (num2);
						((Renderer)(skinnedMeshRenderer6)).renderingLayerMask = (num3);
						((SkinnedMeshRenderer)(skinnedMeshRenderer6)).rootBone = (Transform)(((SkinnedMeshRenderer)(skinnedMeshRenderer2)).rootBone);
						((SkinnedMeshRenderer)(skinnedMeshRenderer6)).bones = (((SkinnedMeshRenderer)(skinnedMeshRenderer2)).bones);
					}
				}
			}
			else if (list.Count > 0)
			{
				UnityEngine.Debug.LogError((ZString.Format((string)("[SetCharToSpecialModel] 找不到任何已存在的SkinnedMeshRenderer用于参考rootBone, char:{0}"), (string)(charPrefabName))));
			}
			_addedSpRenderersVersion++;
			if (AddedSpRenderers.Count > 0)
			{
				((CharMaterialController)(this)).MarkManagedLodRenderersDirty();
			}
			if ((UnityEngine.Object)(lodGroup) != (UnityEngine.Object)(null))
			{
				int num5 = (_spForcedLod = ((CurrLod >= 0) ? CurrLod : ((CharMaterialController)(this)).GetCurrentLodIndex()));
				((LODGroup)(lodGroup)).ForceLOD((num5));
			}
			((CharMaterialController)(this)).SyncSpModelMaterials();
		}

		private static void ReplaceSkinnedMesh(SkinnedMeshRenderer renderer, Mesh mesh, Bounds localBounds)
		{
			((SkinnedMeshRenderer)(renderer)).sharedMesh = (Mesh)(mesh);
			((Renderer)(renderer)).localBounds = (localBounds);
			if (((Renderer)(renderer)).enabled)
			{
				((Renderer)(renderer)).enabled = ((0)) != 0;
				((Renderer)(renderer)).enabled = ((1)) != 0;
			}
		}

		private void SyncSpModelMaterials()
		{
			((CharMaterialController)(this)).InitCharacterRenderers();
			if (CurrLod < 0)
			{
				((CharMaterialController)(this)).OnUpdateLod(((HasInit ? ((byte)1) : ((byte)0))) != 0);
			}
			else
			{
				((CharMaterialController)(this)).OnLodChange(((HasInit ? ((byte)1) : ((byte)0))) != 0);
			}
			((CharMaterialController)(this)).UpdateRenderingLayerOverride();
			((CharMaterialController)(this)).CheckMaterialPass();
			((CharMaterialController)(this)).ResetHasApplyParams();
			if (((Behaviour)(this)).isActiveAndEnabled && (HasInit || !Application.isPlaying))
			{
				((CharMaterialController)(this)).UpdateMaterials(((1)) != 0);
				((CharMaterialController)(this)).ApplyParamsToMaterial();
			}
		}

		private void ReleaseSpCopiedMaterials()
		{
			if (CacheModelMeshes.Count == 0)
			{
				return;
			}
			foreach (KeyValuePair<SkinnedMeshRenderer, SkinMeshInfo> cacheModelMesh in CacheModelMeshes)
			{
				CharMaterialController.DestroyMaterials((cacheModelMesh.Value.CopiedSpMaterials));
			}
			CacheModelMeshes.Clear();
		}

		private static Material[] CreateRuntimeMaterialCopies(Material[] sourceMaterials)
		{
			if (sourceMaterials == null || sourceMaterials.Length == 0)
			{
				return sourceMaterials;
			}
			Material[] array = new Material[sourceMaterials.Length];
			for (int i = 0; i < sourceMaterials.Length; i++)
			{
				Material material = sourceMaterials[i];
				if ((UnityEngine.Object)(material) != (UnityEngine.Object)(null))
				{
					array[i] = new Material(material);
					((UnityEngine.Object)(array[i])).name = (string)(((UnityEngine.Object)(material)).name + " (Instance)");
				}
			}
			return array;
		}

		private static void DestroyMaterials(Material[] mats)
		{
			if (mats == null)
			{
				return;
			}
			for (int i = 0; i < mats.Length; i++)
			{
				if ((UnityEngine.Object)(mats[i]) != (UnityEngine.Object)(null))
				{
					UnityEngine.Object.Destroy((UnityEngine.Object)(mats[i]));
				}
			}
		}

		private static List<MatIDParamsData> CloneMatIDShaderDatas(List<MatIDParamsData> source)
		{
			if (source == null || source.Count == 0)
			{
				return null;
			}
			List<MatIDParamsData> list = new List<MatIDParamsData>(source.Count);
			for (int i = 0; i < source.Count; i++)
			{
				MatIDParamsData matIDParamsData = source[i];
				if (matIDParamsData == null || matIDParamsData.array == null)
				{
					list.Add(null);
					continue;
				}
				MatIDParamsDataSub[] array = new MatIDParamsDataSub[matIDParamsData.array.Length];
				for (int j = 0; j < matIDParamsData.array.Length; j++)
				{
					MatIDParamsDataSub matIDParamsDataSub = matIDParamsData.array[j];
					array[j] = ((matIDParamsDataSub != null) ? new MatIDParamsDataSub(matIDParamsDataSub.index, matIDParamsDataSub.uniformName, matIDParamsDataSub.data) : null);
				}
				list.Add(new MatIDParamsData
				{
					array = array
				});
			}
			return list;
		}

		private unsafe static void ApplySpMatIDParams(SkinnedMeshRenderer showRenderer, SkinnedMeshRenderer spRenderer, ref SkinMeshInfo meshInfo)
		{
			CharMatIDParamsMono charMatIDParamsMono = default;
			if (((UnityEngine.Component)(spRenderer)).TryGetComponent(out *(CharMatIDParamsMono*)((UIntPtr)(&charMatIDParamsMono))) && charMatIDParamsMono.shaderDatas != null && charMatIDParamsMono.shaderDatas.Count != 0)
			{
				List<MatIDParamsData> shaderDatas = CharMaterialController.CloneMatIDShaderDatas((List<MatIDParamsData>)(charMatIDParamsMono.shaderDatas));
				CharMatIDParamsMono charMatIDParamsMono2 = default;
				if (((UnityEngine.Component)(showRenderer)).TryGetComponent(out *(CharMatIDParamsMono*)((UIntPtr)(&charMatIDParamsMono2))))
				{
					meshInfo.HasOriginalMatIDParams = true;
					meshInfo.OriginalMatIDShaderDatas = charMatIDParamsMono2.shaderDatas;
					charMatIDParamsMono2.shaderDatas = shaderDatas;
				}
				else
				{
					CharMatIDParamsMono charMatIDParamsMono3 = ((GameObject)(((UnityEngine.Component)(showRenderer)).gameObject)).AddComponent<CharMatIDParamsMono>();
					charMatIDParamsMono3.shaderDatas = shaderDatas;
					meshInfo.AddedMatIDParamsMono = charMatIDParamsMono3;
				}
			}
		}

		private unsafe static void RestoreSpMatIDParams(SkinnedMeshRenderer renderer, in SkinMeshInfo meshInfo)
		{
			CharMatIDParamsMono charMatIDParamsMono = default;
			if (meshInfo.HasOriginalMatIDParams && ((UnityEngine.Component)(renderer)).TryGetComponent(out *(CharMatIDParamsMono*)((UIntPtr)(&charMatIDParamsMono))))
			{
				charMatIDParamsMono.shaderDatas = meshInfo.OriginalMatIDShaderDatas;
			}
			if ((UnityEngine.Object)(meshInfo.AddedMatIDParamsMono) != (UnityEngine.Object)(null))
			{
				meshInfo.AddedMatIDParamsMono.shaderDatas?.Clear();
				if (Application.isPlaying)
				{
					UnityEngine.Object.Destroy((UnityEngine.Object)(meshInfo.AddedMatIDParamsMono));
				}
				else
				{
					UnityEngine.Object.DestroyImmediate((UnityEngine.Object)(meshInfo.AddedMatIDParamsMono));
				}
			}
		}

		private unsafe static void CopySpMatIDParamsToAddedRenderer(GameObject newGo, SkinnedMeshRenderer spRenderer)
		{
			CharMatIDParamsMono charMatIDParamsMono = default;
			if (((UnityEngine.Component)(spRenderer)).TryGetComponent(out *(CharMatIDParamsMono*)((UIntPtr)(&charMatIDParamsMono))) && charMatIDParamsMono.shaderDatas != null && charMatIDParamsMono.shaderDatas.Count != 0)
			{
				((GameObject)(newGo)).AddComponent<CharMatIDParamsMono>().shaderDatas = CharMaterialController.CloneMatIDShaderDatas((List<MatIDParamsData>)(charMatIDParamsMono.shaderDatas));
			}
		}

		public void SetCharToAnimSpModel(bool toSpecial)
		{
			((CharMaterialController)(this)).SetCharToSpecialModel((0), ((toSpecial ? ((byte)1) : ((byte)0))) != 0);
		}

		public void ChangeToSp()
		{
			((CharMaterialController)(this)).SetCharToAnimSpModel((((!InSpecicalMode) ? ((byte)1) : ((byte)0))) != 0);
		}

		public bool SetCharRenderEnable(GameObject renderObj, string nodeName, bool enable)
		{
			if ((UnityEngine.Object)(renderObj) == (UnityEngine.Object)(null) || Array.IndexOf(CharLodController.DefaultManagedMeshNames, nodeName) < 0)
			{
				return false;
			}
			Renderer renderer = ((GameObject)(renderObj)).GetComponent<Renderer>();
			if ((UnityEngine.Object)(renderer) != (UnityEngine.Object)(null))
			{
				((Renderer)(renderer)).enabled = ((enable ? ((byte)1) : ((byte)0))) != 0;
				return true;
			}
			return false;
		}

		public bool SetCharRenderEnable(EPartType partType, bool enable)
		{
			List<Renderer> list = ((CharMaterialController)(this)).GetPartRenderers((CharMaterialController.EPartType)((int)partType));
			if (list == null || list.Count == 0)
			{
				return false;
			}
			bool result = false;
			for (int i = 0; i < list.Count; i++)
			{
				Renderer renderer = list[i];
				if (!(UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
				{
					((Renderer)(renderer)).enabled = ((enable ? ((byte)1) : ((byte)0))) != 0;
					result = true;
				}
			}
			return result;
		}

		private List<Renderer> GetPartRenderers(EPartType partType)
		{
			if (CharacterRenderers == null || CharacterRenderers.Length == 0)
			{
				((CharMaterialController)(this)).InitCharacterRenderers();
			}
			if (_partRendererCache == null || _partRendererCacheSource != CharacterRenderers)
			{
				((CharMaterialController)(this)).RebuildPartRendererCache();
			}
			if (_partRendererCache == null || !_partRendererCache.TryGetValue(partType, out var value))
			{
				return null;
			}
			return value;
		}

		private void RebuildPartRendererCache()
		{
			if (_partRendererCache == null)
			{
				_partRendererCache = new Dictionary<EPartType, List<Renderer>>(2)
				{
					{
						EPartType.Body,
						new List<Renderer>(4)
					},
					{
						EPartType.Weapon,
						new List<Renderer>(4)
					}
				};
			}
			_partRendererCache[EPartType.Body].Clear();
			_partRendererCache[EPartType.Weapon].Clear();
			_partRendererCacheSource = CharacterRenderers;
			if (CharacterRenderers == null)
			{
				return;
			}
			for (int i = 0; i < CharacterRenderers.Length; i++)
			{
				CharacterRendererData characterRendererData = CharacterRenderers[i];
				if (characterRendererData != null && !(UnityEngine.Object)(characterRendererData.renderer) == (UnityEngine.Object)(null))
				{
					string text = CharMaterialController.GetRendererName((CharMaterialController.CharacterRendererData)(characterRendererData)).ToLowerInvariant();
					if (text.IndexOf("mesh_body", StringComparison.Ordinal) >= 0)
					{
						_partRendererCache[EPartType.Body].Add(characterRendererData.renderer);
					}
					else if (text.IndexOf("mesh_big_weapon", StringComparison.Ordinal) >= 0 || text.IndexOf("mesh_weapon", StringComparison.Ordinal) >= 0)
					{
						_partRendererCache[EPartType.Weapon].Add(characterRendererData.renderer);
					}
				}
			}
		}

		public void SetSkillColorCard(object owner, CharacterColorCardPreset preset, CharMaterialGlobalController scene, float weight)
		{
			_colorCardOwner = owner;
			_colorCardPreset = preset;
			_colorCardScene = scene;
			_colorCardWeight = weight;
		}

		public void ReleaseSkillColorCard(object owner)
		{
			if (_colorCardOwner == owner)
			{
				_colorCardOwner = null;
				if (!Application.isPlaying)
				{
					_colorCardWeight = 0f;
				}
			}
		}

		private void ClearColorCardSkillState()
		{
			if ((UnityEngine.Object)(_sceneColorCardWriter) == (UnityEngine.Object)(this))
			{
				CharMaterialController.RestoreSceneColorCard();
			}
			_colorCardOwner = null;
			_colorCardPreset = null;
			_colorCardScene = null;
			_colorCardWeight = 0f;
		}

		private void UpdateColorCard()
		{
			if (_colorCardOwner == null && _colorCardWeight > 0f)
			{
				float num = ((_colorCardPreset != null) ? _colorCardPreset.fadeOut : 0f);
				_colorCardWeight = ((num > 0f) ? Mathf.Max((0f), (_colorCardWeight - Time.deltaTime / num)) : 0f);
			}
			((CharMaterialController)(this)).UpdateSceneColorCard();
		}

		private void RefreshColorCardMainlight()
		{
			CharacterColorCardPreset characterColorCardPreset = ((_colorCardWeight > 0f) ? _colorCardPreset : null);
			_colorCardMainlight = ((characterColorCardPreset != null && characterColorCardPreset.mainlightColor.isOverride) ? Color.Lerp((MainlightColor), (characterColorCardPreset.mainlightColor.value), (_colorCardWeight)) : MainlightColor);
		}

		private void UpdateSceneColorCard()
		{
			CharacterColorCardPreset characterColorCardPreset = ((_colorCardWeight > 0f) ? _colorCardPreset : null);
			bool flag = characterColorCardPreset != null && (characterColorCardPreset.globalLightColor.isOverride || characterColorCardPreset.globalShadowColor.isOverride || characterColorCardPreset.outlineTint.isOverride);
			if ((UnityEngine.Object)(_sceneColorCardWriter) != (UnityEngine.Object)(this))
			{
				if (!flag || _colorCardOwner == null)
				{
					return;
				}
				if ((UnityEngine.Object)(_sceneColorCardWriter) != (UnityEngine.Object)(null))
				{
					if (_sceneColorCardWriter._colorCardOwner != null)
					{
						return;
					}
					CharMaterialController.RestoreSceneColorCard();
				}
				if ((UnityEngine.Object)(_colorCardScene) == (UnityEngine.Object)(null))
				{
					return;
				}
				_sceneGlobalController = _colorCardScene;
				_sceneColorCardWriter = this;
			}
			CharMaterialGlobalController sceneGlobalController = _sceneGlobalController;
			if (!flag || (UnityEngine.Object)(sceneGlobalController) == (UnityEngine.Object)(null) || !((Behaviour)(sceneGlobalController)).isActiveAndEnabled)
			{
				CharMaterialController.RestoreSceneColorCard();
				return;
			}
			float colorCardWeight = _colorCardWeight;
			if (characterColorCardPreset.globalLightColor.isOverride)
			{
				Shader.SetGlobalColor((GlobalLightColId), (Color.Lerp((sceneGlobalController.globalLightColor), (characterColorCardPreset.globalLightColor.value), (colorCardWeight))));
			}
			if (characterColorCardPreset.globalShadowColor.isOverride)
			{
				Shader.SetGlobalColor((GlobalShadowColId), (Color.Lerp((sceneGlobalController.globalShadowColor), (characterColorCardPreset.globalShadowColor.value), (colorCardWeight))));
			}
			if (characterColorCardPreset.outlineTint.isOverride)
			{
				CharMaterialController.ApplySceneOutlineTint((CharMaterialGlobalController)(sceneGlobalController), (characterColorCardPreset.outlineTint), (colorCardWeight));
			}
		}

		private static void ApplySceneOutlineTint(CharMaterialGlobalController controller, CharacterColorCardOutlineTint card, float weight)
		{
			float num = (controller.enableGlobalOutlineTint ? controller.globalOutlineTintProgress : 0f);
			GlobalOutlineTintMode globalOutlineTintMode = card.mode;
			Color color = card.color;
			float num2;
			if (num <= 0f || controller.globalOutlineTintBlendMode == card.mode)
			{
				color = Color.Lerp(((num > 0f) ? controller.globalOutlineTintColor : card.color), (card.color), (weight));
				num2 = Mathf.Lerp((num), (card.progress), (weight));
			}
			else if (weight < 0.5f)
			{
				globalOutlineTintMode = controller.globalOutlineTintBlendMode;
				color = controller.globalOutlineTintColor;
				num2 = num * (1f - 2f * weight);
			}
			else
			{
				num2 = card.progress * (2f * weight - 1f);
			}
			Shader.SetGlobalFloat((UseOutlineTintId), (1f));
			Shader.SetGlobalColor((OutlineTintColorId), (color));
			Shader.SetGlobalInt((OutlineTintModeId), ((int)globalOutlineTintMode));
			Shader.SetGlobalFloat((OutlineTintProgressId), (num2));
		}

		private static void RestoreSceneColorCard()
		{
			CharMaterialGlobalController sceneGlobalController = _sceneGlobalController;
			if ((UnityEngine.Object)(sceneGlobalController) != (UnityEngine.Object)(null) && ((Behaviour)(sceneGlobalController)).isActiveAndEnabled)
			{
				((CharMaterialGlobalController)(sceneGlobalController)).UpdateShaderValues(((1)) != 0);
			}
			_sceneGlobalController = null;
			_sceneColorCardWriter = null;
		}

		private void CapturePrefabRimLightingMode()
		{
			if (!prefabRimLightingModeCaptured)
			{
				prefabRimLightingModeCaptured = true;
				prefabRimLightingMode = rimLightingMode;
			}
		}

		private void RestorePrefabRimLightingMode()
		{
			if (prefabRimLightingModeCaptured && rimLightingMode != prefabRimLightingMode)
			{
				rimLightingMode = prefabRimLightingMode;
				((CharMaterialController)(this)).ResetHasApplyParams();
			}
		}

		private static string ToPrefabShortName(string name)
		{
			name = name.Replace("(Clone)", "").Replace("(Instance)", "").Replace(" ", "");
			int num = Math.Max(name.LastIndexOf('/'), name.LastIndexOf('\\'));
			if (num >= 0)
			{
				name = name.Substring(num + 1);
			}
			if (name.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase))
			{
				name = name.Substring(0, name.Length - ".prefab".Length);
			}
			return name;
		}

		private void UpdateCurrentLightCameraType()
		{
			if (UnityEngine.Rendering.Universal.RenderManager.isInBattleScene && !(UnityEngine.Object)(((Transform)(((UnityEngine.Component)(this)).transform)).parent) == (UnityEngine.Object)(null))
			{
				GetObjInScreenInfoEvent?.Invoke(((UnityEngine.Component)(((Transform)(((UnityEngine.Component)(this)).transform)).parent)).gameObject, out dis, out angle);
				currentDistanceType = ((!(dis > 3.8f)) ? LightCameraDistanceType.Near : LightCameraDistanceType.Far);
				currentPosType = ((!(angle > 0f)) ? LightCameraPosType.Right : LightCameraPosType.Left);
			}
		}

		public static void SetSceneLightKey(string key)
		{
			if (!string.Equals(sceneLightKey, key, StringComparison.Ordinal))
			{
				sceneLightKey = key;
				sceneLightKeyVersion++;
			}
		}

		private static bool MatchesSceneKey(string reskey, string sceneKey)
		{
			int num = 0;
			while (num + sceneKey.Length <= reskey.Length)
			{
				int num2 = reskey.IndexOf(sceneKey, num, StringComparison.Ordinal);
				if (num2 < 0)
				{
					return false;
				}
				if (CharMaterialController.IsSceneKeySeparator((string)(reskey), (num2 - 1)) && CharMaterialController.IsSceneKeySeparator((string)(reskey), (num2 + sceneKey.Length)))
				{
					return true;
				}
				num = num2 + 1;
			}
			return false;
		}

		private static bool IsSceneKeySeparator(string reskey, int index)
		{
			if (index < 0 || index >= reskey.Length)
			{
				return true;
			}
			char c = reskey[index];
			if (c != '/')
			{
				return c == '.';
			}
			return true;
		}

		private void InitLightData()
		{
			battleCamera = Camera.main;
			appliedSceneLightKeyVersion = sceneLightKeyVersion;
			((CharMaterialController)(this)).RefreshLightData((CharacterLightData)(((CharMaterialController)(this)).ActiveBaseLightData), (1f));
		}

		private void UpdateSceneBaseLightData()
		{
			if (!isMuteLightDataMode && appliedSceneLightKeyVersion != sceneLightKeyVersion)
			{
				appliedSceneLightKeyVersion = sceneLightKeyVersion;
				if (sceneLightDataList != null && sceneLightDataList.Count != 0)
				{
					((CharMaterialController)(this)).RebuildResolvedLightLayers();
				}
			}
		}

		private void DestroyLightData()
		{
			distanceLightData = null;
			posLightData = null;
			stationLightData = null;
			stationLightTemplateID = -1;
			stationLightSlotIndex = -1;
			cutsceneLightData = null;
			cutsceneLightSourceID = -1;
			cutsceneBlend = null;
		}

		private void UpdateLightData()
		{
			if ((UnityEngine.Object)(characterPlayableDirector) != (UnityEngine.Object)(null) && (((PlayableDirector)(characterPlayableDirector)).state == PlayState.Playing || (UnityEngine.Object)(((PlayableDirector)(characterPlayableDirector)).playableAsset) != (UnityEngine.Object)(null)))
			{
				isMuteLightDataMode = true;
			}
			else
			{
				isMuteLightDataMode = false;
			}
			((CharMaterialController)(this)).UpdateSceneBaseLightData();
			if (Application.isPlaying)
			{
				((CharMaterialController)(this)).UpdateCurrentLightCameraType();
			}
			if (currentDistanceType == tempDistanceType && currentPosType == tempPosType)
			{
				return;
			}
			tempDistanceType = currentDistanceType;
			tempPosType = currentPosType;
			((CharMaterialController)(this)).RefreshLightData((CharacterLightData)(((CharMaterialController)(this)).ActiveBaseLightData), (1f));
			distanceLightData = ((CharMaterialController)(this)).GetCameraLightData((LightCameraDistanceType)((int)currentDistanceType));
			if (distanceLightData != null)
			{
				((CharacterLightDataFullBase)(distanceLightData)).UpdateAnimation((CharMaterialController)(this), (Action)(null));
				posLightData = ((CharMaterialController)(this)).GetCameraLightData((LightCameraPosType)((int)currentPosType));
				if (posLightData != null)
				{
					((CharacterLightDataFullBase)(posLightData)).UpdateAnimation((CharMaterialController)(this), (Action)(null));
				}
			}
		}

		private CharacterLightDataFullDistance GetCameraLightData(LightCameraDistanceType distanceType)
		{
			if (distanceLightDataList == null || distanceLightDataList.Count <= 0)
			{
				return null;
			}
			foreach (CharacterLightDataFullDistance distanceLightData in distanceLightDataList)
			{
				if (distanceLightData.distanceType == distanceType)
				{
					return distanceLightData;
				}
			}
			return null;
		}

		private CharacterLightDataFullPos GetCameraLightData(LightCameraPosType posType)
		{
			if (posLightDataList == null || posLightDataList.Count <= 0)
			{
				return null;
			}
			foreach (CharacterLightDataFullPos posLightData in posLightDataList)
			{
				if (posLightData.posType == posType)
				{
					return posLightData;
				}
			}
			return null;
		}

		public void RefreshLightDataAll(CharacterLightData data, float t)
		{
			((CharMaterialController)(this)).RefreshLightData((CharacterLightData)(((CharMaterialController)(this)).ActiveBaseLightData), (1f));
			((CharMaterialController)(this)).RefreshLightData((CharacterLightData)(data), (t));
		}

		public void SetStationLightLayer(int stationTemplateID, int slotIndex, CharacterLightData data)
		{
			bool num = stationLightTemplateID != stationTemplateID || stationLightSlotIndex != slotIndex;
			stationLightTemplateID = stationTemplateID;
			stationLightSlotIndex = slotIndex;
			stationLightData = data;
			if (num)
			{
				cutsceneLightData = null;
				cutsceneLightSourceID = -1;
				((CharMaterialController)(this)).InvalidateCutsceneLightBlend();
			}
			((CharMaterialController)(this)).RebuildResolvedLightLayers();
		}

		public void ClearStationLightLayer(int stationTemplateID, int slotIndex)
		{
			if (stationLightTemplateID == stationTemplateID && stationLightSlotIndex == slotIndex)
			{
				stationLightData = null;
				stationLightTemplateID = -1;
				stationLightSlotIndex = -1;
				cutsceneLightData = null;
				cutsceneLightSourceID = -1;
				((CharMaterialController)(this)).InvalidateCutsceneLightBlend();
				((CharMaterialController)(this)).RebuildResolvedLightLayers();
			}
		}

		public void SetCutsceneLightLayer(int sourceID, CharacterLightData data)
		{
			((CharMaterialController)(this)).StopCutsceneLightBlend();
			cutsceneLightSourceID = sourceID;
			cutsceneLightData = data;
			((CharMaterialController)(this)).ResolvePersistentLightLayers();
		}

		public void ClearCutsceneLightLayer(int sourceID)
		{
			if (cutsceneLightSourceID == sourceID)
			{
				cutsceneLightData = null;
				cutsceneLightSourceID = -1;
				((CharMaterialController)(this)).InvalidateCutsceneLightBlend();
				((CharMaterialController)(this)).RebuildResolvedLightLayers();
			}
		}

		public unsafe void BeginCutsceneLightBlend(int sourceID, CharacterLightData from, CharacterLightData to, float weight, bool recaptureStart)
		{
			if ((UnityEngine.Object)(to) == (UnityEngine.Object)(null))
			{
				return;
			}
			if ((UnityEngine.Object)(from) == (UnityEngine.Object)(null) || (object)from == to)
			{
				((CharMaterialController)(this)).SetCutsceneLightLayer((sourceID), (CharacterLightData)(to));
				return;
			}
			CutsceneLightBlendRuntime cutsceneLightBlendRuntime = cutsceneBlend ?? (cutsceneBlend = new CutsceneLightBlendRuntime());
			if (recaptureStart || !cutsceneLightBlendRuntime.startValid || (object)cutsceneLightBlendRuntime.startFrom != from || (object)cutsceneLightBlendRuntime.startTo != to)
			{
				((CharMaterialController)(this)).SetCutsceneLightLayer((sourceID), (CharacterLightData)(from));
				((CharMaterialController.CutsceneLightBlendValues*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref cutsceneLightBlendRuntime.start)))->Capture((CharMaterialController)(this));
				cutsceneLightBlendRuntime.startFrom = from;
				cutsceneLightBlendRuntime.startTo = to;
				cutsceneLightBlendRuntime.startValid = true;
			}
			cutsceneLightSourceID = sourceID;
			cutsceneLightData = to;
			cutsceneLightBlendRuntime.weight = Mathf.Clamp01((weight));
			cutsceneLightBlendRuntime.active = true;
		}

		public bool SetCutsceneLightBlendWeight(int sourceID, float weight)
		{
			CutsceneLightBlendRuntime cutsceneLightBlendRuntime = cutsceneBlend;
			if (cutsceneLightBlendRuntime == null || !cutsceneLightBlendRuntime.active || cutsceneLightSourceID != sourceID)
			{
				return false;
			}
			cutsceneLightBlendRuntime.weight = Mathf.Clamp01((weight));
			return true;
		}

		public bool IsCutsceneLightBlendOwner(int sourceID)
		{
			if (cutsceneBlend != null && cutsceneBlend.active)
			{
				return cutsceneLightSourceID == sourceID;
			}
			return false;
		}

		private void StopCutsceneLightBlend()
		{
			if (cutsceneBlend != null)
			{
				cutsceneBlend.active = false;
			}
		}

		private void InvalidateCutsceneLightBlend()
		{
			CutsceneLightBlendRuntime cutsceneLightBlendRuntime = cutsceneBlend;
			if (cutsceneLightBlendRuntime != null)
			{
				cutsceneLightBlendRuntime.active = false;
				cutsceneLightBlendRuntime.startValid = false;
				cutsceneLightBlendRuntime.startFrom = null;
				cutsceneLightBlendRuntime.startTo = null;
			}
		}

		private void ResolvePersistentLightLayers()
		{
			cutsceneOutlineWidthMix = Vector2.zero;
			if (!isMuteLightDataMode)
			{
				((CharMaterialController)(this)).RefreshLightDataCommon((CharacterLightData)(stationLightData), (1f));
				CutsceneLightBlendRuntime cutsceneLightBlendRuntime = cutsceneBlend;
				if (cutsceneLightBlendRuntime != null && cutsceneLightBlendRuntime.active && cutsceneLightBlendRuntime.startValid && (UnityEngine.Object)(cutsceneLightData) != (UnityEngine.Object)(null))
				{
					((CharMaterialController)(this)).ApplyCutsceneLightBlend((CharacterLightData)(cutsceneLightData), (CharMaterialController.CutsceneLightBlendRuntime)(cutsceneLightBlendRuntime));
				}
				else
				{
					((CharMaterialController)(this)).RefreshLightDataCommon((CharacterLightData)(cutsceneLightData), (1f));
				}
			}
		}

		private void RebuildResolvedLightLayers()
		{
			if (!isMuteLightDataMode)
			{
				((CharMaterialController)(this)).RestorePrefabRimLightingMode();
				((CharMaterialController)(this)).RefreshLightDataCommon((CharacterLightData)(((CharMaterialController)(this)).ActiveBaseLightData), (1f));
				CharacterLightDataFullDistance characterLightDataFullDistance = ((CharMaterialController)(this)).GetCameraLightData((LightCameraDistanceType)((int)currentDistanceType));
				if ((UnityEngine.Object)(characterLightDataFullDistance?.present) != (UnityEngine.Object)(null))
				{
					((CharMaterialController)(this)).RefreshLightDataCommon((CharacterLightData)(characterLightDataFullDistance.present), (1f));
				}
				CharacterLightDataFullPos characterLightDataFullPos = ((CharMaterialController)(this)).GetCameraLightData((LightCameraPosType)((int)currentPosType));
				if ((UnityEngine.Object)(characterLightDataFullPos?.present) != (UnityEngine.Object)(null))
				{
					((CharMaterialController)(this)).RefreshLightDataCommon((CharacterLightData)(characterLightDataFullPos.present), (1f));
				}
				((CharMaterialController)(this)).ResolvePersistentLightLayers();
			}
		}

		public void RefreshLightDataForce(CharacterLightData data, float t)
		{
			((CharMaterialController)(this)).RefreshLightDataCommon((CharacterLightData)(data), (t));
		}

		public void RefreshLightData(CharacterLightData data, float t)
		{
			if (!isMuteLightDataMode)
			{
				((CharMaterialController)(this)).RefreshLightDataCommon((CharacterLightData)(data), (t));
			}
		}

		public void RefreshLightDataCommon(CharacterLightData data, float t)
		{
			if (!(UnityEngine.Object)(data) == (UnityEngine.Object)(null))
			{
				bool flag = t >= 1f;
				((CharMaterialController)(this)).ApplyMainLightData((CharacterLightData)(data), (t), ((flag ? ((byte)1) : ((byte)0))) != 0);
				((CharMaterialController)(this)).ApplyOutlineColorTemplateData((CharacterLightData)(data), ((flag ? ((byte)1) : ((byte)0))) != 0);
				((CharMaterialController)(this)).ApplyRimLightData((CharacterLightData)(data), (t), ((flag ? ((byte)1) : ((byte)0))) != 0);
				((CharMaterialController)(this)).ApplyFaceLightData((CharacterLightData)(data), (t), ((flag ? ((byte)1) : ((byte)0))) != 0);
				((CharMaterialController)(this)).ApplyShadowData((CharacterLightData)(data), (t), ((flag ? ((byte)1) : ((byte)0))) != 0);
				((CharMaterialController)(this)).ApplyVFXData((data.VFX), ((flag ? ((byte)1) : ((byte)0))) != 0);
			}
		}

		private unsafe void ApplyMainLightData(CharacterLightData data, float t, bool completed)
		{
			if (data.DisableGlobalLight.isOverride)
			{
				disableGlobalLight = (completed ? data.DisableGlobalLight.value : disableGlobalLight);
			}
			if (data.UseMaterialLight.isOverride)
			{
				useMaterialLight = (completed ? data.UseMaterialLight.value : useMaterialLight);
			}
			if (data.UseMaterialLightShadow.isOverride)
			{
				useMaterialLightShadow = (completed ? data.UseMaterialLightShadow.value : useMaterialLightShadow);
			}
			if (data.MainLightDir.isOverride)
			{
				MainLightDir = Vector3.Lerp((MainLightDir), (data.MainLightDir.value), (t));
			}
			if (data.UseMainShadowDirSplit.isOverride)
			{
				UseMainShadowDirSplit = (completed ? data.UseMainShadowDirSplit.value : UseMainShadowDirSplit);
			}
			if (data.MainLightShadowDir.isOverride)
			{
				MainLightShadowDir = Vector3.Lerp((MainLightShadowDir), (data.MainLightShadowDir.value), (t));
			}
			if (data.UseWeaponMainLightDirSplit.isOverride)
			{
				UseWeaponMainLightDirSplit = (completed ? data.UseWeaponMainLightDirSplit.value : UseWeaponMainLightDirSplit);
			}
			if (data.WeaponMainLightDir.isOverride)
			{
				WeaponMainLightDir = Vector3.Lerp((WeaponMainLightDir), (data.WeaponMainLightDir.value), (t));
			}
			if (data.UseHairMainLightDirSplit.isOverride)
			{
				UseHairMainLightDirSplit = (completed ? data.UseHairMainLightDirSplit.value : UseHairMainLightDirSplit);
			}
			if (data.HairMainLightDir.isOverride)
			{
				HairMainLightDir = Vector3.Lerp((HairMainLightDir), (data.HairMainLightDir.value), (t));
			}
			if (data.IsLightFollowCamera.isOverride)
			{
				IsLightFollowCamera = (completed ? data.IsLightFollowCamera.value : IsLightFollowCamera);
			}
			if (data.MaintainCharacterLightDarkSeparation.isOverride)
			{
				MaintainCharacterLightDarkSeparation = (completed ? data.MaintainCharacterLightDarkSeparation.value : MaintainCharacterLightDarkSeparation);
			}
			if (data.IsLightFollowCharacter.isOverride)
			{
				IsLightFollowCam = (completed ? data.IsLightFollowCharacter.value : IsLightFollowCam);
			}
			if (data.MainlightColor.isOverride)
			{
				MainlightColor = Color.Lerp((MainlightColor), (data.MainlightColor.value), (t));
			}
			if (data.LocalShadowColor.isOverride)
			{
				localShadowColor = Color.Lerp((localShadowColor), (data.LocalShadowColor.value), (t));
			}
			if (data.LocalLightColor.isOverride)
			{
				localLightColor = Color.Lerp((localLightColor), (data.LocalLightColor.value), (t));
			}
			if (data.DisableSceneShadow.isOverride)
			{
				DisableSceneShadow = (completed ? data.DisableSceneShadow.value : DisableSceneShadow);
			}
			if (data.EnableSceneShadow_Face.isOverride)
			{
				EnableSceneShadow_Face = (completed ? data.EnableSceneShadow_Face.value : EnableSceneShadow_Face);
			}
			if (data.AlbedoSmoothness.isOverride)
			{
				albedoSmoothness = (completed ? data.AlbedoSmoothness : new CharacterLightFloat
				{
					isOverride = albedoSmoothness.isOverride,
					value = Mathf.Lerp((albedoSmoothness.value), (data.AlbedoSmoothness.value), (t))
				});
			}
			if (data.OutlineWidth.isOverride)
			{
				cutsceneOutlineWidthMix = Vector2.zero;
				outlineWidth = (completed ? data.OutlineWidth : new CharacterLightFloat
				{
					isOverride = outlineWidth.isOverride,
					value = Mathf.Lerp((outlineWidth.value), (data.OutlineWidth.value), (t))
				});
			}
			if (data.ScaleOutlineWidthWithParent.isOverride)
			{
				ScaleOutlineWidthWithParent = (completed ? data.ScaleOutlineWidthWithParent.value : ScaleOutlineWidthWithParent);
			}
			CharMaterialController.ApplyShadowColorLightData(ref BodyShadowColors, in *(CharMaterialController.MatIdShadowColors*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref data.BodyShadowColors)), (t));
			CharMaterialController.ApplyShadowColorLightData(ref HairShadowColors, in *(CharMaterialController.MatIdShadowColors*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref data.HairShadowColors)), (t));
		}

		private unsafe static void ApplyShadowColorLightData(ref MatIdShadowColors target, in MatIdShadowColors source, float t)
		{
			for (int i = 0; i < 5; i++)
			{
				MatIdShadowColorPair matIdShadowColorPair = ((CharMaterialController.MatIdShadowColors*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref source)))->GetMatId((i));
				if (matIdShadowColorPair.Shallow.isOverride || matIdShadowColorPair.Shadow.isOverride)
				{
					MatIdShadowColorPair matIdShadowColorPair2 = ((CharMaterialController.MatIdShadowColors*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref target)))->GetMatId((i));
					if (matIdShadowColorPair.Shallow.isOverride)
					{
						matIdShadowColorPair2.Shallow = ((t >= 1f) ? matIdShadowColorPair.Shallow : new CharacterLightColor
						{
							isOverride = matIdShadowColorPair2.Shallow.isOverride,
							value = Color.Lerp((matIdShadowColorPair2.Shallow.value), (matIdShadowColorPair.Shallow.value), (t))
						});
					}
					if (matIdShadowColorPair.Shadow.isOverride)
					{
						matIdShadowColorPair2.Shadow = ((t >= 1f) ? matIdShadowColorPair.Shadow : new CharacterLightColor
						{
							isOverride = matIdShadowColorPair2.Shadow.isOverride,
							value = Color.Lerp((matIdShadowColorPair2.Shadow.value), (matIdShadowColorPair.Shadow.value), (t))
						});
					}
					((CharMaterialController.MatIdShadowColors*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref target)))->SetMatId((i), (matIdShadowColorPair2));
				}
			}
		}

		private unsafe static void BlendShadowColors(ref MatIdShadowColors target, in MatIdShadowColors start, in MatIdShadowColors end, float weight)
		{
			for (int i = 0; i < 5; i++)
			{
				MatIdShadowColorPair matIdShadowColorPair = ((CharMaterialController.MatIdShadowColors*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref start)))->GetMatId((i));
				MatIdShadowColorPair matIdShadowColorPair2 = ((CharMaterialController.MatIdShadowColors*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref end)))->GetMatId((i));
				if (matIdShadowColorPair.Shallow.isOverride && matIdShadowColorPair2.Shallow.isOverride)
				{
					matIdShadowColorPair2.Shallow.value = Color.Lerp((matIdShadowColorPair.Shallow.value), (matIdShadowColorPair2.Shallow.value), (weight));
				}
				if (matIdShadowColorPair.Shadow.isOverride && matIdShadowColorPair2.Shadow.isOverride)
				{
					matIdShadowColorPair2.Shadow.value = Color.Lerp((matIdShadowColorPair.Shadow.value), (matIdShadowColorPair2.Shadow.value), (weight));
				}
				((CharMaterialController.MatIdShadowColors*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref target)))->SetMatId((i), (matIdShadowColorPair2));
			}
		}

		private void ApplyRimLightData(CharacterLightData data, float t, bool completed)
		{
			CharacterRimLightDirEntry characterRimLightDirEntry = ((data.CharacterRimLightDirs != null && data.CharacterRimLightDirs.Count > 0) ? ((CharacterLightData)(data)).FindCharacterRimLightDir((string)(((CharMaterialController)(this)).CharacterPrefabName)) : null);
			CharacterLightVector3 characterLightVector = ((characterRimLightDirEntry != null && characterRimLightDirEntry.RimLightDir.isOverride) ? characterRimLightDirEntry.RimLightDir : data.RimLightDir);
			CharacterLightVector3 characterLightVector2 = ((characterRimLightDirEntry != null && characterRimLightDirEntry.HairRimLightDir.isOverride) ? characterRimLightDirEntry.HairRimLightDir : data.HairRimLightDir);
			if (data.RimLightingMode.isOverride)
			{
				rimLightingMode = (completed ? data.RimLightingMode.value : rimLightingMode);
			}
			if (data.UseRimTintColor.isOverride)
			{
				UseRimTintColor = (completed ? data.UseRimTintColor.value : UseRimTintColor);
			}
			if (data.UseRimTextureMask.isOverride)
			{
				UseRimTextureMask = (completed ? data.UseRimTextureMask.value : UseRimTextureMask);
			}
			if (data.HairRimLightParameters.isOverride)
			{
				hairRimLightParameters = (completed ? data.HairRimLightParameters.value : hairRimLightParameters);
			}
			if (data.HairBattleRimLightParameters.isOverride)
			{
				hairBattleRimLightParameters = (completed ? data.HairBattleRimLightParameters.value : hairBattleRimLightParameters);
			}
			if (data.ScreenSpaceRimIntensity.isOverride)
			{
				ScreenSpaceRimIntensity = Mathf.Lerp((ScreenSpaceRimIntensity), (data.ScreenSpaceRimIntensity.value), (t));
			}
			if (data.ScreenSpaceRimColor.isOverride)
			{
				ScreenSpaceRimColor = Color.Lerp((ScreenSpaceRimColor), (data.ScreenSpaceRimColor.value), (t));
			}
			if (data.ScreenSpaceUseRimDir.isOverride)
			{
				ScreenSpaceUseRimDir = (completed ? data.ScreenSpaceUseRimDir.value : ScreenSpaceUseRimDir);
			}
			if (data.ScreenSpaceRimLightDir.isOverride)
			{
				ScreenSpaceRimLightDir = CharMaterialController.LerpLightEuler((ScreenSpaceRimLightDir), (data.ScreenSpaceRimLightDir.value), (t));
			}
			if (data.ScreenSpaceRimBacklightOnly.isOverride)
			{
				ScreenSpaceRimBacklightOnly = (completed ? data.ScreenSpaceRimBacklightOnly.value : ScreenSpaceRimBacklightOnly);
			}
			if (data.ScreenSpaceRimBacklightSoftness.isOverride)
			{
				ScreenSpaceRimBacklightSoftness = Mathf.Lerp((ScreenSpaceRimBacklightSoftness), (data.ScreenSpaceRimBacklightSoftness.value), (t));
			}
			if (data.RimlightColor.isOverride)
			{
				RimlightColor = Color.Lerp((RimlightColor), (data.RimlightColor.value), (t));
			}
			if (data.MixAmount.isOverride)
			{
				MixAmount = Mathf.Lerp((MixAmount), (data.MixAmount.value), (t));
			}
			if (data.RimShadowIntensity.isOverride)
			{
				RimShadowIntensity = Mathf.Lerp((RimShadowIntensity), (data.RimShadowIntensity.value), (t));
			}
			if (data.RimColorMixAmount.isOverride)
			{
				RimColorMixAmount = Mathf.Lerp((RimColorMixAmount), (data.RimColorMixAmount.value), (t));
			}
			if (data.UseRimDir.isOverride)
			{
				UseRimDir = (completed ? data.UseRimDir.value : UseRimDir);
			}
			if (characterLightVector.isOverride)
			{
				RimLightDir = Vector3.Lerp((RimLightDir), (characterLightVector.value), (t));
			}
			if (data.RimWidth.isOverride)
			{
				RimWidth = Mathf.Lerp((RimWidth), (data.RimWidth.value), (t));
			}
			if (data.RimThreshold.isOverride)
			{
				RimThreshold = Mathf.Lerp((RimThreshold), (data.RimThreshold.value), (t));
			}
			if (data.WorldSpaceRimPower.isOverride)
			{
				WorldSpaceRimPower = Mathf.Lerp((WorldSpaceRimPower), (data.WorldSpaceRimPower.value), (t));
			}
			if (data.WorldSpaceRimOffset.isOverride)
			{
				WorldSpaceRimOffset = Mathf.Lerp((WorldSpaceRimOffset), (data.WorldSpaceRimOffset.value), (t));
			}
			if (data.BattleRimLitColor.isOverride)
			{
				BattleRimLitColor = Color.Lerp((BattleRimLitColor), (data.BattleRimLitColor.value), (t));
			}
			if (data.BattleRimLitRange.isOverride)
			{
				BattleRimLitRange = Vector2.Lerp((BattleRimLitRange), (data.BattleRimLitRange.value), (t));
			}
			if (data.BattleRimShadowColor.isOverride)
			{
				BattleRimShadowColor = Color.Lerp((BattleRimShadowColor), (data.BattleRimShadowColor.value), (t));
			}
			if (data.BattleRimShadowRange.isOverride)
			{
				BattleRimShadowRange = Vector2.Lerp((BattleRimShadowRange), (data.BattleRimShadowRange.value), (t));
			}
			if (data.BattleRimSplitRange.isOverride)
			{
				BattleRimSplitRange = Vector2.Lerp((BattleRimSplitRange), (data.BattleRimSplitRange.value), (t));
			}
			if (data.HairBattleRimLitColor.isOverride)
			{
				HairBattleRimLitColor = (completed ? data.HairBattleRimLitColor.value : Color.Lerp((HairBattleRimLitColor), (data.HairBattleRimLitColor.value), (t)));
			}
			if (data.HairBattleRimLitRange.isOverride)
			{
				HairBattleRimLitRange = (completed ? data.HairBattleRimLitRange.value : Vector2.Lerp((HairBattleRimLitRange), (data.HairBattleRimLitRange.value), (t)));
			}
			if (data.HairBattleRimShadowColor.isOverride)
			{
				HairBattleRimShadowColor = (completed ? data.HairBattleRimShadowColor.value : Color.Lerp((HairBattleRimShadowColor), (data.HairBattleRimShadowColor.value), (t)));
			}
			if (data.HairBattleRimShadowRange.isOverride)
			{
				HairBattleRimShadowRange = (completed ? data.HairBattleRimShadowRange.value : Vector2.Lerp((HairBattleRimShadowRange), (data.HairBattleRimShadowRange.value), (t)));
			}
			if (data.HairBattleRimSplitRange.isOverride)
			{
				HairBattleRimSplitRange = (completed ? data.HairBattleRimSplitRange.value : Vector2.Lerp((HairBattleRimSplitRange), (data.HairBattleRimSplitRange.value), (t)));
			}
			if (data.HairRimlightColor.isOverride)
			{
				HairRimlightColor = Color.Lerp((HairRimlightColor), (data.HairRimlightColor.value), (t));
			}
			if (data.HairMixAmount.isOverride)
			{
				HairMixAmount = Mathf.Lerp((HairMixAmount), (data.HairMixAmount.value), (t));
			}
			if (data.HairRimShadowIntensity.isOverride)
			{
				HairRimShadowIntensity = Mathf.Lerp((HairRimShadowIntensity), (data.HairRimShadowIntensity.value), (t));
			}
			if (data.HairRimColorMixAmount.isOverride)
			{
				HairRimColorMixAmount = Mathf.Lerp((HairRimColorMixAmount), (data.HairRimColorMixAmount.value), (t));
			}
			if (data.HairUseRimDir.isOverride)
			{
				HairUseRimDir = (completed ? data.HairUseRimDir.value : HairUseRimDir);
			}
			if (characterLightVector2.isOverride)
			{
				HairRimLightDir = Vector3.Lerp((HairRimLightDir), (characterLightVector2.value), (t));
			}
			if (data.HairRimWidth.isOverride)
			{
				HairRimWidth = Mathf.Lerp((HairRimWidth), (data.HairRimWidth.value), (t));
			}
			if (data.HairRimThreshold.isOverride)
			{
				HairRimThreshold = Mathf.Lerp((HairRimThreshold), (data.HairRimThreshold.value), (t));
			}
			if (data.HairWorldSpaceRimPower.isOverride)
			{
				HairWorldSpaceRimPower = Mathf.Lerp((HairWorldSpaceRimPower), (data.HairWorldSpaceRimPower.value), (t));
			}
			if (data.HairWorldSpaceRimOffset.isOverride)
			{
				HairWorldSpaceRimOffset = Mathf.Lerp((HairWorldSpaceRimOffset), (data.HairWorldSpaceRimOffset.value), (t));
			}
		}

		private void ApplyFaceLightData(CharacterLightData data, float t, bool completed)
		{
			if (data.Use360SDF.isOverride)
			{
				Use360SDF = (completed ? data.Use360SDF.value : Use360SDF);
			}
			if (data.DiffuseBiasBias.isOverride)
			{
				DiffuseBiasBias = Mathf.Lerp((DiffuseBiasBias), (data.DiffuseBiasBias.value), (t));
			}
			if (data.UseFixSDF.isOverride)
			{
				UseFixSDF = (completed ? data.UseFixSDF.value : UseFixSDF);
			}
			if (data.FixSDFBias.isOverride)
			{
				FixSDFBias = Mathf.Lerp((FixSDFBias), (data.FixSDFBias.value), (t));
			}
			if (data.LockFaceShadowSide.isOverride)
			{
				LockFaceShadowSide = (completed ? data.LockFaceShadowSide.value : LockFaceShadowSide);
			}
			if (data.FixFace.isOverride)
			{
				FixFace = (completed ? data.FixFace.value : FixFace);
			}
			if (data.FaceLocalLightColor.isOverride)
			{
				Color color = (faceLocalLightColor.isOverride ? faceLocalLightColor.value : localLightColor);
				faceLocalLightColor = new CharacterLightHDRColor
				{
					isOverride = true,
					value = (completed ? data.FaceLocalLightColor.value : Color.Lerp((color), (data.FaceLocalLightColor.value), (t)))
				};
			}
			if (data.FaceLocalShadowColor.isOverride)
			{
				Color color2 = (faceLocalShadowColor.isOverride ? faceLocalShadowColor.value : localShadowColor);
				faceLocalShadowColor = new CharacterLightHDRColor
				{
					isOverride = true,
					value = (completed ? data.FaceLocalShadowColor.value : Color.Lerp((color2), (data.FaceLocalShadowColor.value), (t)))
				};
			}
			if (data.UseFaceAlbedoSmoothnessSplit.isOverride)
			{
				if (data.UseFaceAlbedoSmoothnessSplit.value && !UseFaceAlbedoSmoothnessSplit)
				{
					UseFaceAlbedoSmoothnessSplit = true;
					FaceAlbedoSmoothness = albedoSmoothness.value;
				}
				else if (completed)
				{
					UseFaceAlbedoSmoothnessSplit = data.UseFaceAlbedoSmoothnessSplit.value;
				}
			}
			if (data.FaceAlbedoSmoothness.isOverride)
			{
				FaceAlbedoSmoothness = Mathf.Lerp((FaceAlbedoSmoothness), (data.FaceAlbedoSmoothness.value), (t));
			}
			if (data.UseFaceSDFAngleLimit.isOverride)
			{
				UseFaceSDFAngleLimit = (completed ? data.UseFaceSDFAngleLimit.value : UseFaceSDFAngleLimit);
			}
			if (data.FaceSDFFrontLimitAngle.isOverride)
			{
				FaceSDFFrontLimitAngle = Mathf.Lerp((FaceSDFFrontLimitAngle), (data.FaceSDFFrontLimitAngle.value), (t));
			}
			if (data.FaceSDFBackLimitAngle.isOverride)
			{
				FaceSDFBackLimitAngle = Mathf.Lerp((FaceSDFBackLimitAngle), (data.FaceSDFBackLimitAngle.value), (t));
			}
			if (data.IsControlEyeColor.isOverride)
			{
				isControlEyeColor = (completed ? data.IsControlEyeColor.value : isControlEyeColor);
			}
			if (data.EyeColor.isOverride)
			{
				EyeColor = Color.Lerp((EyeColor), (data.EyeColor.value), (t));
			}
			if (data.EyeLightAmount.isOverride)
			{
				EyeLightAmount = Mathf.Lerp((EyeLightAmount), (data.EyeLightAmount.value), (t));
			}
			if (data.EyeShadowLightAmount.isOverride)
			{
				EyeShadowLightAmount = Mathf.Lerp((EyeShadowLightAmount), (data.EyeShadowLightAmount.value), (t));
			}
			if (data.EyeShadowColor.isOverride)
			{
				EyeShadowColor = Color.Lerp((EyeShadowColor), (data.EyeShadowColor.value), (t));
			}
			if (data.IsControlFringeShadowColor.isOverride)
			{
				isControlFringeShadowColor = (completed ? data.IsControlFringeShadowColor.value : isControlFringeShadowColor);
			}
			if (data.FringeShadowColor.isOverride)
			{
				FringeShadowColor = Color.Lerp((FringeShadowColor), (data.FringeShadowColor.value), (t));
			}
			if (data.IsControlFringeShadowOffset.isOverride)
			{
				isControlFringeShadowOffset = (completed ? data.IsControlFringeShadowOffset.value : isControlFringeShadowOffset);
			}
			if (data.ScreenOffsetScaleX.isOverride)
			{
				ScreenOffsetScaleX = Mathf.Lerp((ScreenOffsetScaleX), (data.ScreenOffsetScaleX.value), (t));
			}
			if (data.ScreenOffsetScaleY.isOverride)
			{
				ScreenOffsetScaleY = Mathf.Lerp((ScreenOffsetScaleY), (data.ScreenOffsetScaleY.value), (t));
			}
		}

		private void ApplyShadowData(CharacterLightData data, float t, bool completed)
		{
			if (data.FullDisableSelfShadow.isOverride)
			{
				FullDisableSelfShadow = (completed ? data.FullDisableSelfShadow.value : FullDisableSelfShadow);
			}
			if (data.SelfShadow.isOverride)
			{
				SelfShadow = Mathf.Lerp((SelfShadow), (data.SelfShadow.value), (t));
			}
			if (data.CapsuleAOShadowDir.isOverride)
			{
				CapsuleAOShadowDir = Vector3.Lerp((CapsuleAOShadowDir), (data.CapsuleAOShadowDir.value), (t));
			}
			if (data.CAOShadowIntensity.isOverride)
			{
				caoShadowIntensity = Mathf.Lerp((caoShadowIntensity), (data.CAOShadowIntensity.value), (t));
			}
			if (data.CAOShadowSharpness.isOverride)
			{
				caoShadowSharpness = Mathf.Lerp((caoShadowSharpness), (data.CAOShadowSharpness.value), (t));
			}
		}

		private void ApplyVFXData(CharacterLightVFXData vfx, bool completed)
		{
			((CharMaterialController)(this)).ApplySecondVFXData((vfx), ((completed ? ((byte)1) : ((byte)0))) != 0);
		}

		private void ApplySecondVFXData(CharacterLightVFXData vfx, bool completed)
		{
			if (vfx.UseDissolveEffect.isOverride)
			{
				UseDissolveEffect = (completed ? vfx.UseDissolveEffect.value : UseDissolveEffect);
			}
			if (vfx.DissolveParams.isOverride)
			{
				((CharMaterialController)(this)).ApplyGlobalDissolveParams((vfx.DissolveParams.value));
			}
			if (vfx.UseDitherEffect.isOverride)
			{
				UseDitherEffect = (completed ? vfx.UseDitherEffect.value : UseDitherEffect);
			}
			if (vfx.DitherParams.isOverride)
			{
				((CharMaterialController)(this)).ApplyGlobalDitherParams((vfx.DitherParams.value));
			}
			if (vfx.UseFlowLightEffect.isOverride)
			{
				UseFlowLightEffect = (completed ? vfx.UseFlowLightEffect.value : UseFlowLightEffect);
			}
			if (vfx.FlowLightParams.isOverride)
			{
				((CharMaterialController)(this)).ApplyGlobalFlowLightParams((vfx.FlowLightParams.value));
			}
			if (vfx.UseFresnelEffect.isOverride)
			{
				UseFresnelEffect = (completed ? vfx.UseFresnelEffect.value : UseFresnelEffect);
			}
			if (vfx.FresnelParams.isOverride)
			{
				((CharMaterialController)(this)).ApplyGlobalFresnelParams((vfx.FresnelParams.value));
			}
			if (vfx.UseRampColorEffect.isOverride)
			{
				UseRampColorEffect = (completed ? vfx.UseRampColorEffect.value : UseRampColorEffect);
			}
			if (vfx.RampColorParams.isOverride)
			{
				((CharMaterialController)(this)).ApplyGlobalRampColorParams((vfx.RampColorParams.value));
			}
			if ((vfx.DissolveOverrides.isOverride & completed) && DissolveOverrides != vfx.DissolveOverrides.value)
			{
				DissolveOverrides = vfx.DissolveOverrides.value;
				((CharMaterialController)(this)).MarkOverrideBindingsDirty();
			}
			if ((vfx.DitherOverrides.isOverride & completed) && DitherOverrides != vfx.DitherOverrides.value)
			{
				DitherOverrides = vfx.DitherOverrides.value;
				((CharMaterialController)(this)).MarkOverrideBindingsDirty();
			}
			if ((vfx.FlowLightOverrides.isOverride & completed) && FlowLightOverrides != vfx.FlowLightOverrides.value)
			{
				FlowLightOverrides = vfx.FlowLightOverrides.value;
				((CharMaterialController)(this)).MarkOverrideBindingsDirty();
			}
			if ((vfx.FresnelOverrides.isOverride & completed) && FresnelOverrides != vfx.FresnelOverrides.value)
			{
				FresnelOverrides = vfx.FresnelOverrides.value;
				((CharMaterialController)(this)).MarkOverrideBindingsDirty();
			}
			if ((vfx.RampColorOverrides.isOverride & completed) && RampColorOverrides != vfx.RampColorOverrides.value)
			{
				RampColorOverrides = vfx.RampColorOverrides.value;
				((CharMaterialController)(this)).MarkOverrideBindingsDirty();
			}
		}

		private unsafe void ApplyCutsceneLightBlend(CharacterLightData to, CutsceneLightBlendRuntime blend)
		{
			((CharMaterialController)(this)).RefreshLightDataCommon((CharacterLightData)(to), (1f));
			CutsceneLightBlendValues cutsceneLightBlendValues = default;
			((CharMaterialController.CutsceneLightBlendValues*)((nint)(&cutsceneLightBlendValues)))->Capture((CharMaterialController)(this));
			((CharMaterialController)(this)).ApplyCutsceneLightBlendValues(in *(CharMaterialController.CutsceneLightBlendValues*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref blend.start)), in *(CharMaterialController.CutsceneLightBlendValues*)((UIntPtr)(&cutsceneLightBlendValues)), (blend.weight));
		}

		private unsafe void ApplyCutsceneLightBlendValues(in CutsceneLightBlendValues s, in CutsceneLightBlendValues e, float w)
		{
			MainLightDir = CharMaterialController.LerpLightEuler((s.mainLightDir), (e.mainLightDir), (w));
			MainLightShadowDir = CharMaterialController.LerpLightEuler((s.mainLightShadowDir), (e.mainLightShadowDir), (w));
			WeaponMainLightDir = CharMaterialController.LerpLightEuler((s.weaponMainLightDir), (e.weaponMainLightDir), (w));
			HairMainLightDir = CharMaterialController.LerpLightEuler((s.hairMainLightDir), (e.hairMainLightDir), (w));
			MainlightColor = Color.Lerp((s.mainlightColor), (e.mainlightColor), (w));
			localShadowColor = Color.Lerp((s.localShadowColor), (e.localShadowColor), (w));
			localLightColor = Color.Lerp((s.localLightColor), (e.localLightColor), (w));
			CharMaterialController.BlendShadowColors(ref BodyShadowColors, in *(CharMaterialController.MatIdShadowColors*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref s.bodyShadowColors)), in *(CharMaterialController.MatIdShadowColors*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref e.bodyShadowColors)), (w));
			CharMaterialController.BlendShadowColors(ref HairShadowColors, in *(CharMaterialController.MatIdShadowColors*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref s.hairShadowColors)), in *(CharMaterialController.MatIdShadowColors*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref e.hairShadowColors)), (w));
			if (s.albedoSmoothness.isOverride && e.albedoSmoothness.isOverride)
			{
				albedoSmoothness.value = Mathf.Lerp((s.albedoSmoothness.value), (e.albedoSmoothness.value), (w));
			}
			if (e.outlineWidth.isOverride)
			{
				outlineWidth.value = Mathf.Lerp((s.outlineWidth.isOverride ? s.outlineWidth.value : s.baseOutlineWidth), (e.outlineWidth.value), (w));
				if (ScaleOutlineWidthWithParent && !s.outlineWidth.isOverride)
				{
					cutsceneOutlineWidthMix = new Vector2(1f - w, w * e.outlineWidth.value);
				}
			}
			ScreenSpaceRimIntensity = Mathf.Lerp((s.screenSpaceRimIntensity), (e.screenSpaceRimIntensity), (w));
			ScreenSpaceRimColor = Color.Lerp((s.screenSpaceRimColor), (e.screenSpaceRimColor), (w));
			ScreenSpaceRimLightDir = CharMaterialController.LerpLightEuler((s.screenSpaceRimLightDir), (e.screenSpaceRimLightDir), (w));
			ScreenSpaceRimBacklightSoftness = Mathf.Lerp((s.screenSpaceRimBacklightSoftness), (e.screenSpaceRimBacklightSoftness), (w));
			RimlightColor = Color.Lerp((s.rimlightColor), (e.rimlightColor), (w));
			MixAmount = Mathf.Lerp((s.mixAmount), (e.mixAmount), (w));
			RimShadowIntensity = Mathf.Lerp((s.rimShadowIntensity), (e.rimShadowIntensity), (w));
			RimColorMixAmount = Mathf.Lerp((s.rimColorMixAmount), (e.rimColorMixAmount), (w));
			RimLightDir = CharMaterialController.LerpLightEuler((s.rimLightDir), (e.rimLightDir), (w));
			RimWidth = Mathf.Lerp((s.rimWidth), (e.rimWidth), (w));
			RimThreshold = Mathf.Lerp((s.rimThreshold), (e.rimThreshold), (w));
			WorldSpaceRimPower = Mathf.Lerp((s.worldSpaceRimPower), (e.worldSpaceRimPower), (w));
			WorldSpaceRimOffset = Mathf.Lerp((s.worldSpaceRimOffset), (e.worldSpaceRimOffset), (w));
			BattleRimLitColor = Color.Lerp((s.battleRimLitColor), (e.battleRimLitColor), (w));
			BattleRimLitRange = Vector2.Lerp((s.battleRimLitRange), (e.battleRimLitRange), (w));
			BattleRimShadowColor = Color.Lerp((s.battleRimShadowColor), (e.battleRimShadowColor), (w));
			BattleRimShadowRange = Vector2.Lerp((s.battleRimShadowRange), (e.battleRimShadowRange), (w));
			BattleRimSplitRange = Vector2.Lerp((s.battleRimSplitRange), (e.battleRimSplitRange), (w));
			BattleRimLightIndependentParameter battleRimLightIndependentParameter = e.hairBattleRimLightParameters;
			BattleRimLightIndependentParameter battleRimLightIndependentParameter2 = s.hairBattleRimLightParameters;
			if (battleRimLightIndependentParameter != BattleRimLightIndependentParameter.None)
			{
				if ((battleRimLightIndependentParameter & BattleRimLightIndependentParameter.LitColor) != 0)
				{
					HairBattleRimLitColor = Color.Lerp((((battleRimLightIndependentParameter2 & BattleRimLightIndependentParameter.LitColor) != 0) ? s.hairBattleRimLitColor : s.battleRimLitColor), (e.hairBattleRimLitColor), (w));
				}
				if ((battleRimLightIndependentParameter & BattleRimLightIndependentParameter.LitRange) != 0)
				{
					HairBattleRimLitRange = Vector2.Lerp((((battleRimLightIndependentParameter2 & BattleRimLightIndependentParameter.LitRange) != 0) ? s.hairBattleRimLitRange : s.battleRimLitRange), (e.hairBattleRimLitRange), (w));
				}
				if ((battleRimLightIndependentParameter & BattleRimLightIndependentParameter.ShadowColor) != 0)
				{
					HairBattleRimShadowColor = Color.Lerp((((battleRimLightIndependentParameter2 & BattleRimLightIndependentParameter.ShadowColor) != 0) ? s.hairBattleRimShadowColor : s.battleRimShadowColor), (e.hairBattleRimShadowColor), (w));
				}
				if ((battleRimLightIndependentParameter & BattleRimLightIndependentParameter.ShadowRange) != 0)
				{
					HairBattleRimShadowRange = Vector2.Lerp((((battleRimLightIndependentParameter2 & BattleRimLightIndependentParameter.ShadowRange) != 0) ? s.hairBattleRimShadowRange : s.battleRimShadowRange), (e.hairBattleRimShadowRange), (w));
				}
				if ((battleRimLightIndependentParameter & BattleRimLightIndependentParameter.SplitRange) != 0)
				{
					HairBattleRimSplitRange = Vector2.Lerp((((battleRimLightIndependentParameter2 & BattleRimLightIndependentParameter.SplitRange) != 0) ? s.hairBattleRimSplitRange : s.battleRimSplitRange), (e.hairBattleRimSplitRange), (w));
				}
			}
			HairRimlightColor = Color.Lerp((s.hairRimlightColor), (e.hairRimlightColor), (w));
			HairMixAmount = Mathf.Lerp((((battleRimLightIndependentParameter & BattleRimLightIndependentParameter.MixAmount) != 0 && (battleRimLightIndependentParameter2 & BattleRimLightIndependentParameter.MixAmount) == 0) ? s.mixAmount : s.hairMixAmount), (e.hairMixAmount), (w));
			HairRimShadowIntensity = Mathf.Lerp((((battleRimLightIndependentParameter & BattleRimLightIndependentParameter.RimShadowIntensity) != 0 && (battleRimLightIndependentParameter2 & BattleRimLightIndependentParameter.RimShadowIntensity) == 0) ? s.rimShadowIntensity : s.hairRimShadowIntensity), (e.hairRimShadowIntensity), (w));
			HairRimColorMixAmount = Mathf.Lerp((s.hairRimColorMixAmount), (e.hairRimColorMixAmount), (w));
			HairRimLightDir = CharMaterialController.LerpLightEuler((((battleRimLightIndependentParameter & BattleRimLightIndependentParameter.RimLightDir) != 0 && (battleRimLightIndependentParameter2 & BattleRimLightIndependentParameter.RimLightDir) == 0) ? s.rimLightDir : s.hairRimLightDir), (e.hairRimLightDir), (w));
			HairRimWidth = Mathf.Lerp((s.hairRimWidth), (e.hairRimWidth), (w));
			HairRimThreshold = Mathf.Lerp((s.hairRimThreshold), (e.hairRimThreshold), (w));
			HairWorldSpaceRimPower = Mathf.Lerp((s.hairWorldSpaceRimPower), (e.hairWorldSpaceRimPower), (w));
			HairWorldSpaceRimOffset = Mathf.Lerp((s.hairWorldSpaceRimOffset), (e.hairWorldSpaceRimOffset), (w));
			DiffuseBiasBias = Mathf.Lerp((s.diffuseBiasBias), (e.diffuseBiasBias), (w));
			FixSDFBias = Mathf.Lerp((s.fixSDFBias), (e.fixSDFBias), (w));
			if (e.faceLocalLightColor.isOverride)
			{
				faceLocalLightColor.value = Color.Lerp((s.faceLocalLightColor.isOverride ? s.faceLocalLightColor.value : s.localLightColor), (e.faceLocalLightColor.value), (w));
			}
			if (e.faceLocalShadowColor.isOverride)
			{
				faceLocalShadowColor.value = Color.Lerp((s.faceLocalShadowColor.isOverride ? s.faceLocalShadowColor.value : s.localShadowColor), (e.faceLocalShadowColor.value), (w));
			}
			bool flag = e.useFaceAlbedoSmoothnessSplit && !s.useFaceAlbedoSmoothnessSplit;
			FaceAlbedoSmoothness = Mathf.Lerp((flag ? s.albedoSmoothness.value : s.faceAlbedoSmoothness), (e.faceAlbedoSmoothness), (w));
			FaceSDFFrontLimitAngle = Mathf.Lerp((s.faceSDFFrontLimitAngle), (e.faceSDFFrontLimitAngle), (w));
			FaceSDFBackLimitAngle = Mathf.Lerp((s.faceSDFBackLimitAngle), (e.faceSDFBackLimitAngle), (w));
			EyeColor = Color.Lerp((s.eyeColor), (e.eyeColor), (w));
			EyeLightAmount = Mathf.Lerp((s.eyeLightAmount), (e.eyeLightAmount), (w));
			EyeShadowLightAmount = Mathf.Lerp((s.eyeShadowLightAmount), (e.eyeShadowLightAmount), (w));
			EyeShadowColor = Color.Lerp((s.eyeShadowColor), (e.eyeShadowColor), (w));
			FringeShadowColor = Color.Lerp((s.fringeShadowColor), (e.fringeShadowColor), (w));
			ScreenOffsetScaleX = Mathf.Lerp((s.screenOffsetScaleX), (e.screenOffsetScaleX), (w));
			ScreenOffsetScaleY = Mathf.Lerp((s.screenOffsetScaleY), (e.screenOffsetScaleY), (w));
			SelfShadow = Mathf.Lerp((s.selfShadow), (e.selfShadow), (w));
			CapsuleAOShadowDir = CharMaterialController.LerpLightEuler((s.capsuleAOShadowDir), (e.capsuleAOShadowDir), (w));
			caoShadowIntensity = Mathf.Lerp((s.caoShadowIntensity), (e.caoShadowIntensity), (w));
			caoShadowSharpness = Mathf.Lerp((s.caoShadowSharpness), (e.caoShadowSharpness), (w));
		}

		private static Vector3 LerpLightEuler(Vector3 from, Vector3 to, float w)
		{
			return new Vector3(Mathf.LerpAngle((from.x), (to.x), (w)), Mathf.LerpAngle((from.y), (to.y), (w)), Mathf.LerpAngle((from.z), (to.z), (w)));
		}

		public void RevertToBase()
		{
			((CharMaterialController)(this)).RestorePrefabRimLightingMode();
			((CharMaterialController)(this)).RefreshLightData((CharacterLightData)(((CharMaterialController)(this)).ActiveBaseLightData), (1f));
		}

		public void ChangeCharacterLight(CharacterLightData data)
		{
			((CharMaterialController)(this)).RefreshLightDataAll((CharacterLightData)(data), (1f));
		}

		private void ResolveFrameLightLayers()
		{
			((CharMaterialController)(this)).UpdateLightData();
			((CharMaterialController)(this)).ResolvePersistentLightLayers();
			lightLayersResolvedFrame = Time.frameCount;
		}

		public static CharMaterialController FindBodyController(GameObject actor)
		{
			if (!(UnityEngine.Object)(actor) != (UnityEngine.Object)(null))
			{
				return null;
			}
			return CharMaterialController.FindBodyController((Transform)(((GameObject)(actor)).transform), (Transform)(null));
		}

		private static CharMaterialController FindBodyController(Transform root, Transform excludeRoot)
		{
			CharMaterialController charMaterialController = null;
			CharMaterialController charMaterialController2 = null;
			CharMaterialController charMaterialController3 = null;
			((UnityEngine.Component)(root)).GetComponentsInChildren(((1)) != 0, (List<CharMaterialController>)(controllerSearchBuffer));
			for (int i = 0; i < controllerSearchBuffer.Count; i++)
			{
				CharMaterialController charMaterialController4 = controllerSearchBuffer[i];
				if (((CharMaterialController)(charMaterialController4)).IsLightFollower || ((UnityEngine.Object)(excludeRoot) != (UnityEngine.Object)(null) && ((Transform)(((UnityEngine.Component)(charMaterialController4)).transform)).IsChildOf((Transform)(excludeRoot))))
				{
					continue;
				}
				if (charMaterialController4.propType != PropType.Default)
				{
					if ((UnityEngine.Object)(charMaterialController3) == (UnityEngine.Object)(null))
					{
						charMaterialController3 = charMaterialController4;
					}
					continue;
				}
				if (((GameObject)(((UnityEngine.Component)(charMaterialController4)).gameObject)).activeInHierarchy)
				{
					charMaterialController = charMaterialController4;
					break;
				}
				if ((UnityEngine.Object)(charMaterialController2) == (UnityEngine.Object)(null))
				{
					charMaterialController2 = charMaterialController4;
				}
			}
			controllerSearchBuffer.Clear();
			if ((UnityEngine.Object)(charMaterialController) != (UnityEngine.Object)(null))
			{
				return charMaterialController;
			}
			if (!(UnityEngine.Object)(charMaterialController2) != (UnityEngine.Object)(null))
			{
				return charMaterialController3;
			}
			return charMaterialController2;
		}

		public static void BindLightFollowSource(GameObject attachment, Transform ownerRoot)
		{
			if ((UnityEngine.Object)(attachment) == (UnityEngine.Object)(null) || (UnityEngine.Object)(ownerRoot) == (UnityEngine.Object)(null))
			{
				return;
			}
			CharMaterialController charMaterialController = CharMaterialController.FindBodyController((Transform)(ownerRoot), (Transform)(((GameObject)(attachment)).transform));
			if (!(UnityEngine.Object)(charMaterialController) == (UnityEngine.Object)(null))
			{
				((GameObject)(attachment)).GetComponentsInChildren(((1)) != 0, (List<CharMaterialController>)(controllerSearchBuffer));
				for (int i = 0; i < controllerSearchBuffer.Count; i++)
				{
					controllerSearchBuffer[i].lightFollowSource = charMaterialController;
				}
				controllerSearchBuffer.Clear();
			}
		}

		private bool ApplyLightFollowSource()
		{
			CharMaterialController charMaterialController = lightFollowSource;
			if ((UnityEngine.Object)(charMaterialController) == (UnityEngine.Object)(null))
			{
				return false;
			}
			if (charMaterialController.HasInit && ((Behaviour)(charMaterialController)).isActiveAndEnabled && charMaterialController.lightLayersResolvedFrame != Time.frameCount)
			{
				((CharMaterialController)(charMaterialController)).ResolveFrameLightLayers();
			}
			disableGlobalLight = charMaterialController.disableGlobalLight;
			useMaterialLight = charMaterialController.useMaterialLight;
			useMaterialLightShadow = charMaterialController.useMaterialLightShadow;
			MainlightColor = charMaterialController.MainlightColor;
			DisableSceneShadow = charMaterialController.DisableSceneShadow;
			EnableSceneShadow_Face = charMaterialController.EnableSceneShadow_Face;
			albedoSmoothness = charMaterialController.albedoSmoothness;
			IsLightFollowCam = charMaterialController.IsLightFollowCam;
			IsLightFollowCamera = charMaterialController.IsLightFollowCamera;
			MaintainCharacterLightDarkSeparation = charMaterialController.MaintainCharacterLightDarkSeparation;
			MainLightDir = charMaterialController.MainLightDir;
			UseMainShadowDirSplit = charMaterialController.UseMainShadowDirSplit;
			MainLightShadowDir = charMaterialController.MainLightShadowDir;
			UseWeaponMainLightDirSplit = false;
			UseHairMainLightDirSplit = false;
			localLightColor = charMaterialController.localLightColor;
			localShadowColor = charMaterialController.localShadowColor;
			faceLocalLightColor = ((CharMaterialController)(charMaterialController)).EffectiveFaceLight;
			faceLocalShadowColor = ((CharMaterialController)(charMaterialController)).EffectiveFaceShadow;
			UseFaceAlbedoSmoothnessSplit = charMaterialController.UseFaceAlbedoSmoothnessSplit;
			FaceAlbedoSmoothness = charMaterialController.FaceAlbedoSmoothness;
			UseFaceSDFAngleLimit = charMaterialController.UseFaceSDFAngleLimit;
			FaceSDFFrontLimitAngle = charMaterialController.FaceSDFFrontLimitAngle;
			FaceSDFBackLimitAngle = charMaterialController.FaceSDFBackLimitAngle;
			FullDisableSelfShadow = charMaterialController.FullDisableSelfShadow;
			SelfShadow = charMaterialController.SelfShadow;
			return true;
		}

		public void ResetHasApplyParams()
		{
			hasApplyParams = false;
			_materialUploadReady = false;
			((CharMaterialController)(this)).ClearUploadedMaterialKeywords();
		}

		private void ApplyParamsToMaterial()
		{
			if (!Application.isPlaying || (hasApplyParams && !ForceRefreshMatIDParams) || CharacterRenderers == null)
			{
				return;
			}
			CharacterRendererData[] characterRenderers = CharacterRenderers;
			foreach (CharacterRendererData characterRendererData in characterRenderers)
			{
				if (!(UnityEngine.Object)(characterRendererData.renderer) == (UnityEngine.Object)(null))
				{
					if ((UnityEngine.Object)(characterRendererData.matIDParamsMono) == (UnityEngine.Object)(null))
					{
						characterRendererData.matIDParamsMono = ((GameObject)(((UnityEngine.Component)(characterRendererData.renderer)).gameObject)).GetComponent<CharMatIDParamsMono>();
					}
					if ((UnityEngine.Object)(characterRendererData.matIDParamsMono) != (UnityEngine.Object)(null))
					{
						((CharMatIDParamsMono)(characterRendererData.matIDParamsMono)).ApplyParamsToPropertyBlock((CharMaterialController.CharacterRendererData)(characterRendererData));
					}
				}
			}
			hasApplyParams = true;
		}

		public static string GetSkillOutlineColorMemberPath(int slot)
		{
			return SkillOutlineColorMemberPaths[slot];
		}

		public static string GetSkillOutlineMemberPath(int channel, int slot)
		{
			return "skillOutlineColors.m" + channel + "." + SkillOutlineColorSlotNames[slot];
		}

		public static string GetSkillOutlineColorSlotLabel(int slot)
		{
			if ((uint)slot >= (uint)SkillOutlineColorSlotLabels.Length)
			{
				return string.Empty;
			}
			return SkillOutlineColorSlotLabels[slot];
		}

		public static bool TryGetSkillOutlineColorSlot(string memberPath, out int slot)
		{
			slot = 0;
			while (slot < 5)
			{
				if (string.Equals(SkillOutlineColorMemberPaths[slot], memberPath, StringComparison.Ordinal))
				{
					return true;
				}
				slot++;
			}
			slot = -1;
			return false;
		}

		public unsafe static bool TryParseSkillOutlineColorParameter(string memberPath, out int channel, out int slot)
		{
			channel = -1;
			if (CharMaterialController.TryGetSkillOutlineColorSlot((string)(memberPath), out slot))
			{
				return true;
			}
			slot = -1;
			if (string.IsNullOrEmpty(memberPath) || !memberPath.StartsWith("skillOutlineColors.m", StringComparison.Ordinal))
			{
				return false;
			}
			int num = memberPath.IndexOf('.', "skillOutlineColors.m".Length);
			if (num < 0)
			{
				return false;
			}
			if (!int.TryParse(memberPath.Substring("skillOutlineColors.m".Length, num - "skillOutlineColors.m".Length), out channel))
			{
				return false;
			}
			if ((uint)channel >= 12u)
			{
				return false;
			}
			string b = memberPath.Substring(num + 1);
			slot = 0;
			while (slot < 5)
			{
				if (string.Equals(SkillOutlineColorSlotNames[slot], b, StringComparison.Ordinal))
				{
					return true;
				}
				slot++;
			}
			channel = -1;
			slot = -1;
			return false;
		}

		public void SetSkillOutlineColorLayer(int sourceId, List<SkillOutlineColorBinding> bindings)
		{
			if (bindings == null || bindings.Count == 0)
			{
				((CharMaterialController)(this)).ClearSkillOutlineColorLayer((sourceId));
			}
			else if (skillOutlineColorOwner != sourceId || skillOutlineBindings != bindings)
			{
				skillOutlineColorOwner = sourceId;
				skillOutlineBindings = bindings;
				((CharMaterialController)(this)).MarkOutlineColorOverridesDirty();
			}
		}

		public void ClearSkillOutlineColorLayer(int sourceId)
		{
			if (skillOutlineBindings != null && skillOutlineBindings.Count > 0 && skillOutlineColorOwner == sourceId)
			{
				((CharMaterialController)(this)).ResetSkillOutlineColorLayer();
			}
		}

		private void ResetSkillOutlineColorLayer()
		{
			if (skillOutlineBindings != null && skillOutlineBindings.Count != 0)
			{
				skillOutlineColorOwner = 0;
				skillOutlineBindings = null;
				((CharMaterialController)(this)).MarkOutlineColorOverridesDirty();
			}
		}

		public void SuppressOutlineColorTemplateLayer(int sourceId)
		{
			if (outlineTemplateSuppressOwner != sourceId)
			{
				bool flag = outlineTemplateSuppressOwner == 0;
				outlineTemplateSuppressOwner = sourceId;
				if (flag)
				{
					((CharMaterialController)(this)).MarkOutlineColorOverridesDirty();
				}
			}
		}

		public void ReleaseOutlineColorTemplateLayer(int sourceId)
		{
			if (outlineTemplateSuppressOwner != 0 && outlineTemplateSuppressOwner == sourceId)
			{
				((CharMaterialController)(this)).ResetOutlineColorTemplateSuppress();
			}
		}

		private void ResetOutlineColorTemplateSuppress()
		{
			if (outlineTemplateSuppressOwner != 0)
			{
				outlineTemplateSuppressOwner = 0;
				((CharMaterialController)(this)).MarkOutlineColorOverridesDirty();
			}
		}

		private void ApplyOutlineColorTemplateData(CharacterLightData data, bool completed)
		{
			if (completed)
			{
				if (UseBaseOutlineColor && (UnityEngine.Object)(data) == (UnityEngine.Object)(((CharMaterialController)(this)).ActiveBaseLightData))
				{
					outlineColorTemplateLayer = (((UnityEngine.Object)(baseLightData) != (UnityEngine.Object)(null) && baseLightData.OutlineColorOverrides.isOverride) ? baseLightData.OutlineColorOverrides.value : null);
				}
				else if (data.OutlineColorOverrides.isOverride)
				{
					outlineColorTemplateLayer = data.OutlineColorOverrides.value;
				}
			}
		}

		private bool IsOutlineColorLayerChanged()
		{
			if (outlineColorTemplateLayer != _resolvedOutlineColorTemplateLayer || !CharMaterialController.SameSkillOutlineBindings((List<SkillOutlineColorBinding>)(skillOutlineBindings), (List<SkillOutlineColorBinding>)(_resolvedSkillOutlineBindings)))
			{
				return true;
			}
			if (skillOutlineBindings != null)
			{
				for (int i = 0; i < skillOutlineBindings.Count; i++)
				{
					SkillOutlineColorBinding skillOutlineColorBinding = skillOutlineBindings[i];
					for (int j = 0; j < 5; j++)
					{
						if ((skillOutlineColorBinding.slotMask & (1 << j)) != 0 && (((CharMaterialController)(this)).GetLiveSkillOutlineColor((skillOutlineColorBinding.channel), (j))) != (_resolvedSkillOutlineColors[CharMaterialController.SkillOutlineColorIndex((skillOutlineColorBinding.channel), (j))]))
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		private static bool SameSkillOutlineBindings(List<SkillOutlineColorBinding> current, List<SkillOutlineColorBinding> resolved)
		{
			int num = current?.Count ?? 0;
			int num2 = resolved?.Count ?? 0;
			if (num != num2)
			{
				return false;
			}
			for (int i = 0; i < num; i++)
			{
				SkillOutlineColorBinding skillOutlineColorBinding = current[i];
				SkillOutlineColorBinding skillOutlineColorBinding2 = resolved[i];
				if (skillOutlineColorBinding.channel != skillOutlineColorBinding2.channel || skillOutlineColorBinding.slotMask != skillOutlineColorBinding2.slotMask || !string.Equals(skillOutlineColorBinding.meshName, skillOutlineColorBinding2.meshName, StringComparison.Ordinal))
				{
					return false;
				}
			}
			return true;
		}

		private static int SkillOutlineColorIndex(int channel, int slot)
		{
			return (channel + 1) * 5 + slot;
		}

		private Color GetLiveSkillOutlineColor(int channel, int slot)
		{
			if (channel < 0)
			{
				return ((CharacterOutlineColorKeyChannel)(SkillOutlineColor)).GetColor((slot));
			}
			CharacterOutlineColorKeyChannel characterOutlineColorKeyChannel = ((SkillOutlineColorBank)(skillOutlineColors)).Get((channel));
			if (characterOutlineColorKeyChannel == null)
			{
				return Color.black;
			}
			return ((CharacterOutlineColorKeyChannel)(characterOutlineColorKeyChannel)).GetColor((slot));
		}

		private void SnapshotSkillOutlineBindings()
		{
			_resolvedSkillOutlineBindings.Clear();
			if (skillOutlineBindings == null)
			{
				return;
			}
			for (int i = 0; i < skillOutlineBindings.Count; i++)
			{
				SkillOutlineColorBinding item = skillOutlineBindings[i];
				_resolvedSkillOutlineBindings.Add(item);
				for (int j = 0; j < 5; j++)
				{
					if ((item.slotMask & (1 << j)) != 0)
					{
						_resolvedSkillOutlineColors[CharMaterialController.SkillOutlineColorIndex((item.channel), (j))] = ((CharMaterialController)(this)).GetLiveSkillOutlineColor((item.channel), (j));
					}
				}
			}
		}

		private int CollectResolvedSkillOutline(string rendererName, Color[] into)
		{
			int num = 0;
			for (int i = 0; i < 2; i++)
			{
				for (int j = 0; j < _resolvedSkillOutlineBindings.Count; j++)
				{
					SkillOutlineColorBinding skillOutlineColorBinding = _resolvedSkillOutlineBindings[j];
					bool flag = string.IsNullOrEmpty(skillOutlineColorBinding.meshName);
					if ((i == 0 && !flag) || (i == 1 && (flag || !string.Equals(skillOutlineColorBinding.meshName, rendererName, StringComparison.Ordinal))))
					{
						continue;
					}
					for (int k = 0; k < 5; k++)
					{
						int num2 = 1 << k;
						if ((skillOutlineColorBinding.slotMask & num2) != 0)
						{
							into[k] = _resolvedSkillOutlineColors[CharMaterialController.SkillOutlineColorIndex((skillOutlineColorBinding.channel), (k))];
							num |= num2;
						}
					}
				}
			}
			return num;
		}

		private static string GetRendererName(CharacterRendererData data)
		{
			return data.rendererName ?? (data.rendererName = ((UnityEngine.Object)(data.renderer)).name);
		}

		private CharacterOutlineColorTemplateEntry FindOutlineColorTemplateEntry(CharacterRendererData data)
		{
			List<CharacterOutlineColorTemplateEntry> list = outlineColorTemplateLayer;
			if (outlineTemplateSuppressOwner != 0 || list == null || list.Count == 0 || (UnityEngine.Object)(data.renderer) == (UnityEngine.Object)(null))
			{
				return null;
			}
			return ((CharMaterialController)(this)).FindOutlineColorTemplateEntry((List<CharacterOutlineColorTemplateEntry>)(list), (Renderer)(data.renderer));
		}

		private CharacterOutlineColorTemplateEntry FindOutlineColorTemplateEntry(List<CharacterOutlineColorTemplateEntry> layer, Renderer renderer)
		{
			object obj;
			if (!(UnityEngine.Object)(lodGroup) != (UnityEngine.Object)(null))
			{
				Transform transform = ((Transform)(((UnityEngine.Component)(this)).transform)).parent;
				if ((object)transform == null)
				{
					obj = null;
				}
				else
				{
					LODGroup lODGroup = ((UnityEngine.Component)(transform)).GetComponent<LODGroup>();
					obj = (((object)lODGroup != null) ? ((UnityEngine.Component)(lODGroup)).transform : null);
				}
				if (obj == null)
				{
					obj = ((UnityEngine.Component)(this)).transform;
				}
			}
			else
			{
				obj = ((UnityEngine.Component)(lodGroup)).transform;
			}
			Transform transform2 = (Transform)obj;
			Transform transform3 = ((UnityEngine.Component)(renderer)).transform;
			for (int i = 0; i < layer.Count; i++)
			{
				CharacterOutlineColorTemplateEntry characterOutlineColorTemplateEntry = layer[i];
				if (characterOutlineColorTemplateEntry != null && !string.IsNullOrEmpty(characterOutlineColorTemplateEntry.meshName) && (UnityEngine.Object)((characterOutlineColorTemplateEntry.meshName == ".") ? transform2 : ((Transform)(transform2)).Find((string)(characterOutlineColorTemplateEntry.meshName))) == (UnityEngine.Object)(transform3))
				{
					return characterOutlineColorTemplateEntry;
				}
			}
			return null;
		}

		public void MarkOutlineColorOverridesDirty()
		{
			_outlineColorOverridesDirty = true;
		}

		private CharacterOutlineColorOverride FindOutlineColorOverride(Renderer renderer)
		{
			if ((UnityEngine.Object)(renderer) == (UnityEngine.Object)(null) || OutlineColorOverrides == null)
			{
				return null;
			}
			for (int i = 0; i < OutlineColorOverrides.Count; i++)
			{
				CharacterOutlineColorOverride characterOutlineColorOverride = OutlineColorOverrides[i];
				if (characterOutlineColorOverride != null && (object)characterOutlineColorOverride.renderer == renderer)
				{
					return characterOutlineColorOverride;
				}
			}
			return null;
		}

		private void RefreshOutlineColorOverrides()
		{
			_outlineColorOverridesDirty = false;
			_resolvedOutlineColorTemplateLayer = outlineColorTemplateLayer;
			((CharMaterialController)(this)).SnapshotSkillOutlineBindings();
			int num = 17;
			bool flag = true;
			if (CharacterRenderers == null)
			{
				_outlineColorOverrideHash = num;
				return;
			}
			lock (_lock)
			{
				for (int i = 0; i < CharacterRenderers.Length; i++)
				{
					CharacterRendererData characterRendererData = CharacterRenderers[i];
					if (characterRendererData == null)
					{
						continue;
					}
					CharacterOutlineColorOverride characterOutlineColorOverride = ((CharMaterialController)(this)).FindOutlineColorOverride((Renderer)(characterRendererData.renderer));
					CharacterOutlineColorTemplateEntry characterOutlineColorTemplateEntry = ((CharMaterialController)(this)).FindOutlineColorTemplateEntry((CharMaterialController.CharacterRendererData)(characterRendererData));
					int num2 = ((characterOutlineColorOverride != null) ? ((CharacterOutlineColorSlots)(characterOutlineColorOverride)).GetOverrideMask() : 0);
					int num3 = ((characterOutlineColorTemplateEntry != null) ? ((CharacterOutlineColorSlots)(characterOutlineColorTemplateEntry)).GetOverrideMask() : 0);
					int num4 = ((UnityEngine.Object)(characterRendererData.renderer) != (UnityEngine.Object)(null) ? ((CharMaterialController)(this)).CollectResolvedSkillOutline((string)(CharMaterialController.GetRendererName((CharMaterialController.CharacterRendererData)(characterRendererData))), (s_SkillOutlineScratch)) : 0);
					int num5 = num2 | num3 | num4;
					if (num5 != 0 && !CharMaterialController.HasOutlineColorMaterial((Renderer)(characterRendererData.renderer)))
					{
						num5 = 0;
					}
					if (num5 != 0)
					{
						if (characterRendererData.outlineColorOverrideValues == null)
						{
							characterRendererData.outlineColorOverrideValues = new Color[5];
						}
						for (int j = 0; j < 5; j++)
						{
							int num6 = 1 << j;
							if ((num5 & num6) != 0)
							{
								Color color;
								if ((num4 & num6) != 0)
								{
									color = s_SkillOutlineScratch[j];
								}
								else
								{
									color = (((num3 & num6) != 0) ? ((CharacterOutlineColorSlots)(characterOutlineColorTemplateEntry)).GetColor((j)) : ((CharacterOutlineColorSlots)(characterOutlineColorOverride)).GetColor((j)));
								}
								characterRendererData.outlineColorOverrideValues[j] = color;
								num = CharMaterialController.Mix((num), (color));
							}
						}
					}
					((CharMaterialController)(this)).RefreshOutlineColorMaterialStates((CharMaterialController.CharacterRendererData)(characterRendererData), (num5), ((flag ? ((byte)1) : ((byte)0))) != 0);
					characterRendererData.outlineColorOverrideMask = num5;
					num = CharMaterialController.Mix((num), (num5));
					if ((UnityEngine.Object)(characterRendererData.matIDParamsMono) != (UnityEngine.Object)(null))
					{
						((CharMatIDParamsMono)(characterRendererData.matIDParamsMono)).SetOutlineColorOverride((CharMaterialController.CharacterRendererData)(characterRendererData), (num5), (characterRendererData.outlineColorOverrideValues));
					}
				}
			}
			_outlineColorOverrideHash = num;
		}

		private void RefreshOutlineColorMaterialStates(CharacterRendererData data, int mask, bool useMaterialInstances)
		{
			Renderer renderer = data.renderer;
			outlineMaterialStates.TryGetValue(data, out var value);
			if ((UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
			{
				if (value != null)
				{
					OutlineMaterialState[] array = value;
					foreach (OutlineMaterialState outlineMaterialState in array)
					{
						((CharMaterialController)(this)).RestoreOutlineMaterialState((Renderer)(null), (0), (CharMaterialController.OutlineMaterialState)(outlineMaterialState));
					}
				}
				outlineMaterialStates.Remove(data);
			}
			else
			{
				if (mask == 0 && value == null)
				{
					return;
				}
				((Renderer)(renderer)).GetMaterials((List<Material>)(s_OutlineColorMaterials));
				int count = s_OutlineColorMaterials.Count;
				if (value != null && (mask == 0 || value.Length != count))
				{
					for (int j = 0; j < value.Length; j++)
					{
						((CharMaterialController)(this)).RestoreOutlineMaterialState((Renderer)((j < count) ? renderer : null), (j), (CharMaterialController.OutlineMaterialState)(value[j]));
					}
					outlineMaterialStates.Remove(data);
					value = null;
				}
				if (mask != 0)
				{
					if (value == null)
					{
						value = (outlineMaterialStates[data] = new OutlineMaterialState[count]);
					}
					for (int k = 0; k < count; k++)
					{
						Material material = s_OutlineColorMaterials[k];
						OutlineMaterialState outlineMaterialState2 = value[k];
						bool flag = CharMaterialController.IsOutlineColorMaterial((Material)(material));
						if (outlineMaterialState2 != null && (!flag || (UnityEngine.Object)(outlineMaterialState2.material) != (UnityEngine.Object)(material) || (UnityEngine.Object)(outlineMaterialState2.shader) != (UnityEngine.Object)(((Material)(material)).shader) || outlineMaterialState2.originalColors != null != useMaterialInstances))
						{
							((CharMaterialController)(this)).RestoreOutlineMaterialState((Renderer)(renderer), (k), (CharMaterialController.OutlineMaterialState)(outlineMaterialState2));
							outlineMaterialState2 = (value[k] = null);
						}
						if (flag && outlineMaterialState2 == null)
						{
							OutlineMaterialState[] array3 = value;
							int num = k;
							OutlineMaterialState outlineMaterialState3 = new OutlineMaterialState
							{
								material = material,
								shader = ((Material)(material)).shader
							};
							outlineMaterialState2 = outlineMaterialState3;
							array3[num] = outlineMaterialState3;
							CharMaterialController.CaptureOutlineMaterialColors((CharMaterialController.OutlineMaterialState)(outlineMaterialState2));
						}
					}
					if (((Renderer)(renderer)).enabled && ((GameObject)(((UnityEngine.Component)(renderer)).gameObject)).activeInHierarchy)
					{
						for (int l = 0; l < value.Length; l++)
						{
							CharMaterialController.ApplyOutlineMaterialColors((CharMaterialController.OutlineMaterialState)(value[l]), (mask), (data.outlineColorOverrideValues));
						}
					}
				}
				s_OutlineColorMaterials.Clear();
			}
		}

		private static void CaptureOutlineMaterialColors(OutlineMaterialState state)
		{
			state.originalColors = new Color[5];
			state.appliedColors = new Color[5];
			for (int i = 0; i < 5; i++)
			{
				int num = OutlineColorPropertyIds[i];
				if (((Material)(state.material)).HasProperty((num)))
				{
					state.propertyMask |= 1 << i;
					state.originalColors[i] = (state.appliedColors[i] = ((Material)(state.material)).GetColor((num)));
				}
			}
		}

		private static void ApplyOutlineMaterialColors(OutlineMaterialState state, int mask, Color[] colors)
		{
			if (state == null || (UnityEngine.Object)(state.material) == (UnityEngine.Object)(null))
			{
				return;
			}
			mask &= state.propertyMask;
			int num = mask | state.appliedMask;
			for (int i = 0; i < 5; i++)
			{
				int num2 = 1 << i;
				if ((num & num2) == 0)
				{
					continue;
				}
				Color color = (((mask & num2) != 0) ? colors[i] : state.originalColors[i]);
				if (!(color) == (state.appliedColors[i]))
				{
					int num3 = OutlineColorPropertyIds[i];
					if (mask != 0 || ((Material)(state.material)).HasProperty((num3)))
					{
						((Material)(state.material)).SetColor((num3), (color));
					}
					state.appliedColors[i] = color;
				}
			}
			state.appliedMask = mask;
		}

		private void RestoreOutlineMaterialState(Renderer renderer, int materialIndex, OutlineMaterialState state)
		{
			if (state != null && state.appliedMask != 0 && state.originalColors != null)
			{
				CharMaterialController.ApplyOutlineMaterialColors((CharMaterialController.OutlineMaterialState)(state), (0), (null));
			}
		}

		private void ClearOutlineColorMaterialOverrides()
		{
			lock (_lock)
			{
				foreach (KeyValuePair<CharacterRendererData, OutlineMaterialState[]> outlineMaterialState in outlineMaterialStates)
				{
					Renderer renderer = outlineMaterialState.Key.renderer;
					s_OutlineColorMaterials.Clear();
					if ((UnityEngine.Object)(renderer) != (UnityEngine.Object)(null))
					{
						((Renderer)(renderer)).GetSharedMaterials((List<Material>)(s_OutlineColorMaterials));
					}
					for (int i = 0; i < outlineMaterialState.Value.Length; i++)
					{
						((CharMaterialController)(this)).RestoreOutlineMaterialState((Renderer)((i < s_OutlineColorMaterials.Count) ? renderer : null), (i), (CharMaterialController.OutlineMaterialState)(outlineMaterialState.Value[i]));
					}
					outlineMaterialState.Key.outlineColorOverrideMask = 0;
					if ((UnityEngine.Object)(outlineMaterialState.Key.matIDParamsMono) != (UnityEngine.Object)(null))
					{
						((CharMatIDParamsMono)(outlineMaterialState.Key.matIDParamsMono)).SetOutlineColorOverride((CharMaterialController.CharacterRendererData)(outlineMaterialState.Key), (0), (null));
					}
				}
				s_OutlineColorMaterials.Clear();
				outlineMaterialStates.Clear();
				((CharMaterialController)(this)).MarkOutlineColorOverridesDirty();
			}
		}

		private static bool IsOutlineColorMaterial(Material material)
		{
			if ((UnityEngine.Object)(material) == (UnityEngine.Object)(null) || (UnityEngine.Object)(((Material)(material)).shader) == (UnityEngine.Object)(null) || ((UnityEngine.Object)(((Material)(material)).shader)).name == "VGame/Character/BaseTranparent")
			{
				return false;
			}
			for (int i = 0; i < OutlineColorPropertyIds.Length; i++)
			{
				if (((Material)(material)).HasProperty((OutlineColorPropertyIds[i])))
				{
					return true;
				}
			}
			return false;
		}

		internal static bool HasOutlineColorMaterial(Renderer renderer)
		{
			if ((UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
			{
				return false;
			}
			((Renderer)(renderer)).GetSharedMaterials((List<Material>)(s_OutlineColorMaterials));
			bool result = false;
			for (int i = 0; i < s_OutlineColorMaterials.Count; i++)
			{
				if (CharMaterialController.IsOutlineColorMaterial((Material)(s_OutlineColorMaterials[i])))
				{
					result = true;
					break;
				}
			}
			s_OutlineColorMaterials.Clear();
			return result;
		}

		internal unsafe static bool TryGetMaterialOutlineColor(Renderer renderer, int slot, out Color color)
		{
			color = Color.clear;
			if ((UnityEngine.Object)(renderer) == (UnityEngine.Object)(null) || slot < 0 || slot >= 5)
			{
				return false;
			}
			((Renderer)(renderer)).GetSharedMaterials((List<Material>)(s_OutlineColorMaterials));
			bool result = CharMaterialController.TryGetMaterialOutlineColor((List<Material>)(s_OutlineColorMaterials), (slot), out color);
			s_OutlineColorMaterials.Clear();
			return result;
		}

		private static bool TryGetMaterialOutlineColor(List<Material> materials, int slot, out Color color)
		{
			int num = OutlineColorPropertyIds[slot];
			for (int i = 0; i < materials.Count; i++)
			{
				Material material = materials[i];
				if (CharMaterialController.IsOutlineColorMaterial((Material)(material)) && ((Material)(material)).HasProperty((num)))
				{
					color = ((Material)(material)).GetColor((num));
					return true;
				}
			}
			color = Color.clear;
			return false;
		}

		public void SeedSkillFaceOverlay(string path)
		{
			Color color = localLightColor;
			Color color2 = localShadowColor;
			switch (path)
			{
			case "skillFaceLight.value":
			{
				CharacterLightHDRColor characterLightHDRColor2 = ((CharMaterialController)(this)).EffectiveFaceLight;
				skillFaceLight.value = (characterLightHDRColor2.isOverride ? characterLightHDRColor2.value : color);
				break;
			}
			case "skillFaceShadow.value":
			{
				CharacterLightHDRColor characterLightHDRColor = ((CharMaterialController)(this)).EffectiveFaceShadow;
				skillFaceShadow.value = (characterLightHDRColor.isOverride ? characterLightHDRColor.value : color2);
				break;
			}
			case "skillFaceLight.isOverride":
				skillFaceLight.isOverride = ((CharMaterialController)(this)).EffectiveFaceLight.isOverride;
				break;
			case "skillFaceShadow.isOverride":
				skillFaceShadow.isOverride = ((CharMaterialController)(this)).EffectiveFaceShadow.isOverride;
				break;
			}
		}

		public void SetSkillFaceOverlayLayer(int sourceId, bool lightColor, bool lightSwitch, bool shadowColor, bool shadowSwitch)
		{
			((CharMaterialController.SkillFaceOverlay)(skillFaceLight)).Bind((sourceId), ((lightColor ? ((byte)1) : ((byte)0))) != 0, ((lightSwitch ? ((byte)1) : ((byte)0))) != 0);
			((CharMaterialController.SkillFaceOverlay)(skillFaceShadow)).Bind((sourceId), ((shadowColor ? ((byte)1) : ((byte)0))) != 0, ((shadowSwitch ? ((byte)1) : ((byte)0))) != 0);
		}

		public static string GetSkillOverlayIgnoreMemberPath(int channel)
		{
			return "skillOverlayIgnore.m" + channel;
		}

		public static bool TryParseSkillOverlayIgnoreParameter(string memberPath, out int channel)
		{
			channel = -1;
			if (string.IsNullOrEmpty(memberPath) || !memberPath.StartsWith("skillOverlayIgnore.m", StringComparison.Ordinal))
			{
				return false;
			}
			if (!int.TryParse(memberPath.Substring("skillOverlayIgnore.m".Length), out channel) || (uint)channel >= 12u)
			{
				channel = -1;
				return false;
			}
			return true;
		}

		public void SetSkillOverlayIgnoreLayer(int sourceId, List<SkillOverlayIgnoreBinding> bindings)
		{
			if (bindings == null || bindings.Count == 0)
			{
				((CharMaterialController)(this)).ClearSkillOverlayIgnoreLayer((sourceId));
				return;
			}
			skillOverlayIgnoreOwner = sourceId;
			skillOverlayIgnoreBindings = bindings;
		}

		public void ClearSkillOverlayIgnoreLayer(int sourceId)
		{
			if (skillOverlayIgnoreBindings != null && skillOverlayIgnoreOwner == sourceId)
			{
				((CharMaterialController)(this)).ResetSkillOverlayIgnoreLayer();
			}
		}

		private void ResetSkillOverlayIgnoreLayer()
		{
			skillOverlayIgnoreOwner = 0;
			skillOverlayIgnoreBindings = null;
		}

		private void RefreshOverlayIgnoreStates()
		{
			List<SkillOverlayIgnoreBinding> list = skillOverlayIgnoreBindings;
			bool flag = list != null && list.Count > 0;
			if (!flag && _overlayIgnoreHash == 0)
			{
				return;
			}
			int num = 0;
			for (int i = 0; i < CharacterRenderers.Length; i++)
			{
				CharacterRendererData characterRendererData = CharacterRenderers[i];
				if (characterRendererData == null)
				{
					continue;
				}
				bool flag2 = characterRendererData.ignoreLocalOverlayColor;
				if (flag && (UnityEngine.Object)(characterRendererData.renderer) != (UnityEngine.Object)(null))
				{
					string b = CharMaterialController.GetRendererName((CharMaterialController.CharacterRendererData)(characterRendererData));
					for (int j = 0; j < list.Count; j++)
					{
						SkillOverlayIgnoreBinding skillOverlayIgnoreBinding = list[j];
						if (string.Equals(skillOverlayIgnoreBinding.meshName, b, StringComparison.Ordinal))
						{
							flag2 = ((SkillOverlayIgnoreBank)(skillOverlayIgnore)).Get((skillOverlayIgnoreBinding.channel));
						}
					}
				}
				characterRendererData.isOverlayIgnored = flag2;
				if (flag2 != characterRendererData.ignoreLocalOverlayColor)
				{
					num = CharMaterialController.Mix((num), (i + 1));
				}
			}
			_overlayIgnoreHash = num;
		}

		private static void ResolveCharacterLayerBits()
		{
			if (!s_CharacterLayerBitsResolved)
			{
				s_PlayerBit = CharMaterialController.LayerBit((string)("Player"));
				s_PlayerABit = CharMaterialController.LayerBit((string)("PlayerA"));
				s_PlayerBBit = CharMaterialController.LayerBit((string)("PlayerB"));
				s_PlayerCBit = CharMaterialController.LayerBit((string)("PlayerC"));
				s_PlayerDBit = CharMaterialController.LayerBit((string)("PlayerD"));
				s_CharacterLayerBits = s_PlayerBit | s_PlayerABit | s_PlayerBBit | s_PlayerCBit | s_PlayerDBit;
				s_CharacterLayerBitsResolved = true;
			}
		}

		private static uint LayerBit(string layerName)
		{
			int num = LayerMask.NameToLayer((string)(layerName));
			if (num >= 0)
			{
				return (uint)(1 << num);
			}
			return 0u;
		}

		private uint GetRenderingLayerOverrideBits()
		{
			uint num = 0u;
			if (renderingLayerPlayer)
			{
				num |= s_PlayerBit;
			}
			if (renderingLayerPlayerA)
			{
				num |= s_PlayerABit;
			}
			if (renderingLayerPlayerB)
			{
				num |= s_PlayerBBit;
			}
			if (renderingLayerPlayerC)
			{
				num |= s_PlayerCBit;
			}
			if (renderingLayerPlayerD)
			{
				num |= s_PlayerDBit;
			}
			return num;
		}

		private uint GetUnoverriddenRenderingLayerMask(Renderer reference)
		{
			if (_originalRenderingLayers != null && _originalRenderingLayers.TryGetValue(reference, out var value))
			{
				return (((Renderer)(reference)).renderingLayerMask & ~s_CharacterLayerBits) | (value & s_CharacterLayerBits);
			}
			return ((Renderer)(reference)).renderingLayerMask;
		}

		private void UpdateRenderingLayerOverride()
		{
			CharMaterialController.ResolveCharacterLayerBits();
			uint num = ((CharMaterialController)(this)).GetRenderingLayerOverrideBits();
			if (num == 0)
			{
				if (_appliedRenderingLayer != -1)
				{
					((CharMaterialController)(this)).RestoreRenderingLayerOverride();
				}
			}
			else
			{
				if (_appliedRenderingLayer == num && _renderingLayerAppliedRenderers == CharacterRenderers && _renderingLayerAppliedSpVersion == _addedSpRenderersVersion)
				{
					return;
				}
				CharacterRendererData[] characterRenderers = CharacterRenderers;
				if (characterRenderers != null)
				{
					if (_originalRenderingLayers == null)
					{
						_originalRenderingLayers = new Dictionary<Renderer, uint>(characterRenderers.Length);
					}
					((CharMaterialController)(this)).RemoveDeadRenderingLayerKeys();
					for (int i = 0; i < characterRenderers.Length; i++)
					{
						((CharMaterialController)(this)).ApplyRenderingLayerOverride((Renderer)(characterRenderers[i]?.renderer), (num));
					}
					for (int j = 0; j < AddedSpRenderers.Count; j++)
					{
						((CharMaterialController)(this)).ApplyRenderingLayerOverride((Renderer)(AddedSpRenderers[j]), (num));
					}
					_appliedRenderingLayer = num;
					_renderingLayerAppliedRenderers = characterRenderers;
					_renderingLayerAppliedSpVersion = _addedSpRenderersVersion;
				}
			}
		}

		private void ApplyRenderingLayerOverride(Renderer renderer, uint bits)
		{
			if (!(UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
			{
				uint num = ((Renderer)(renderer)).renderingLayerMask;
				if (!_originalRenderingLayers.ContainsKey(renderer))
				{
					_originalRenderingLayers.Add(renderer, num);
				}
				uint num2 = (num & ~s_CharacterLayerBits) | bits;
				if (num2 != num)
				{
					((Renderer)(renderer)).renderingLayerMask = (num2);
				}
			}
		}

		private void RemoveDeadRenderingLayerKeys()
		{
			if (_originalRenderingLayers.Count == 0)
			{
				return;
			}
			foreach (Renderer key in _originalRenderingLayers.Keys)
			{
				if ((UnityEngine.Object)(key) == (UnityEngine.Object)(null))
				{
					s_DeadRenderingLayerKeys.Add(key);
				}
			}
			for (int i = 0; i < s_DeadRenderingLayerKeys.Count; i++)
			{
				_originalRenderingLayers.Remove(s_DeadRenderingLayerKeys[i]);
			}
			s_DeadRenderingLayerKeys.Clear();
		}

		private void RestoreRenderingLayerOverride()
		{
			if (_originalRenderingLayers != null)
			{
				foreach (KeyValuePair<Renderer, uint> originalRenderingLayer in _originalRenderingLayers)
				{
					Renderer key = originalRenderingLayer.Key;
					if (!(UnityEngine.Object)(key) == (UnityEngine.Object)(null))
					{
						uint num = ((Renderer)(key)).renderingLayerMask;
						uint num2 = (num & ~s_CharacterLayerBits) | (originalRenderingLayer.Value & s_CharacterLayerBits);
						if (num2 != num)
						{
							((Renderer)(key)).renderingLayerMask = (num2);
						}
					}
				}
				_originalRenderingLayers.Clear();
			}
			_appliedRenderingLayer = -1L;
			_renderingLayerAppliedRenderers = null;
		}

		private static string[] CreateSkillShadowColorMemberPaths()
		{
			string[] array = new string[20];
			for (int i = 0; i < array.Length; i++)
			{
				int num = i % 10;
				string text = ((i < 10) ? "body" : "hair");
				string text2 = ((num < 5) ? "shallow" : "shadow");
				array[i] = "skillShadowColors." + text + "." + text2 + (num % 6);
			}
			return array;
		}

		public static int GetSkillShadowColorSlot(int part, int tier, int matId)
		{
			return part * 10 + tier * 5 + matId;
		}

		public static string GetSkillShadowColorMemberPath(int slot)
		{
			return SkillShadowColorMemberPaths[slot];
		}

		public static bool TryParseSkillShadowColorParameter(string memberPath, out int slot)
		{
			if (!string.IsNullOrEmpty(memberPath) && memberPath.StartsWith("skillShadowColors.", StringComparison.Ordinal))
			{
				for (slot = 0; slot < SkillShadowColorMemberPaths.Length; slot++)
				{
					if (string.Equals(SkillShadowColorMemberPaths[slot], memberPath, StringComparison.Ordinal))
					{
						return true;
					}
				}
			}
			slot = -1;
			return false;
		}

		public void SetSkillShadowColorLayer(int sourceId, int mask)
		{
			if (mask == 0)
			{
				((CharMaterialController)(this)).ClearSkillShadowColorLayer((sourceId));
				return;
			}
			skillShadowColorOwner = sourceId;
			skillShadowColorMask = mask;
		}

		public void ClearSkillShadowColorLayer(int sourceId)
		{
			if (skillShadowColorMask != 0 && skillShadowColorOwner == sourceId)
			{
				((CharMaterialController)(this)).ResetSkillShadowColorLayer();
			}
		}

		private void ResetSkillShadowColorLayer()
		{
			skillShadowColorOwner = 0;
			skillShadowColorMask = 0;
		}

		public unsafe void SeedSkillShadowColors(int mask)
		{
			Color color = default;
			for (int i = 0; i < 20; i++)
			{
				if ((mask & (1 << i)) != 0 && ((CharMaterialController)(this)).TryGetEffectiveShadowColor((i), out *(Color*)((UIntPtr)(&color))))
				{
					((SkillShadowColorBank)(skillShadowColors)).Set((i), (color));
				}
			}
		}

		private unsafe bool TryGetEffectiveShadowColor(int slot, out Color color)
		{
			if ((skillShadowColorMask & (1 << slot)) != 0)
			{
				color = ((SkillShadowColorBank)(skillShadowColors)).Get((slot));
				return true;
			}
			int num = slot / 10;
			int num2 = slot % 10;
			MatIdShadowColors matIdShadowColors = ((num == 0) ? BodyShadowColors : HairShadowColors);
			MatIdShadowColorPair matIdShadowColorPair = ((CharMaterialController.MatIdShadowColors*)((nint)(&matIdShadowColors)))->GetMatId((num2 % 5));
			CharacterLightColor characterLightColor = ((num2 < 5) ? matIdShadowColorPair.Shallow : matIdShadowColorPair.Shadow);
			if (characterLightColor.isOverride)
			{
				color = characterLightColor.value;
				return true;
			}
			if (CharacterRenderers != null)
			{
				int num3 = default;
				for (int i = 0; i < 2; i++)
				{
					CharacterRendererData[] characterRenderers = CharacterRenderers;
					foreach (CharacterRendererData characterRendererData in characterRenderers)
					{
						if (((CharMaterialController)(this)).TryGetShadowColorTarget((CharMaterialController.CharacterRendererData)(characterRendererData), out *(int*)((UIntPtr)(&num3))) && num3 == num && (((Renderer)(characterRendererData.renderer)).enabled && ((GameObject)(((UnityEngine.Component)(characterRendererData.renderer)).gameObject)).activeInHierarchy) == (i == 0) && ((CharMaterialController)(this)).TryGetDisplayedShadowColor((CharMaterialController.CharacterRendererData)(characterRendererData), (num2), out color))
						{
							return true;
						}
					}
				}
			}
			color = default;
			return false;
		}

		private void RefreshSkillShadowColorStates()
		{
			int num = skillShadowColorMask;
			int resolvedSkillShadowMask = _resolvedSkillShadowMask;
			if (num == 0 && resolvedSkillShadowMask == 0)
			{
				return;
			}
			bool flag = num != resolvedSkillShadowMask;
			int num2 = 0;
			while (!flag && num2 < 20)
			{
				flag = (num & (1 << num2)) != 0 && (((SkillShadowColorBank)(skillShadowColors)).Get((num2))) != (_resolvedSkillShadowColors[num2]);
				num2++;
			}
			if (!flag)
			{
				return;
			}
			int num3 = num;
			lock (_lock)
			{
				for (int i = 0; i < 20; i++)
				{
					if ((num & (1 << i)) != 0)
					{
						Color color = ((SkillShadowColorBank)(skillShadowColors)).Get((i));
						_resolvedSkillShadowColors[i] = color;
						num3 = CharMaterialController.Mix((num3), (color));
					}
				}
				_resolvedSkillShadowMask = num;
			}
			_skillShadowColorHash = num3;
		}

		private static int ShadowPropertyId(int bit)
		{
			if (bit >= 5)
			{
				return ShadowColorIds[bit - 5];
			}
			return ShallowColorIds[bit];
		}

		private bool TryGetDisplayedShadowColor(CharacterRendererData data, int bit, out Color color)
		{
			int num = CharMaterialController.ShadowPropertyId((bit));
			Renderer renderer = data.renderer;
			if (shadowColorBlock == null)
			{
				shadowColorBlock = new MaterialPropertyBlock();
			}
			shadowBlocks.TryGetValue(data, out var value);
			((Renderer)(renderer)).GetSharedMaterials((List<Material>)(s_ShadowColorMaterials));
			try
			{
				for (int i = 0; i < s_ShadowColorMaterials.Count; i++)
				{
					Material material = s_ShadowColorMaterials[i];
					if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(null) && ((Material)(material)).HasProperty((num)))
					{
						MaterialPropertyBlock materialPropertyBlock;
						if (value != null && value.applied && i < value.originals.Length)
						{
							materialPropertyBlock = value.originals[i];
						}
						else
						{
							((Renderer)(renderer)).GetPropertyBlock((MaterialPropertyBlock)(shadowColorBlock), (i));
							materialPropertyBlock = shadowColorBlock;
						}
						if (((MaterialPropertyBlock)(materialPropertyBlock)).isEmpty)
						{
							((Renderer)(renderer)).GetPropertyBlock((MaterialPropertyBlock)(shadowColorBlock));
							materialPropertyBlock = shadowColorBlock;
						}
						color = (((MaterialPropertyBlock)(materialPropertyBlock)).HasColor((num)) ? ((MaterialPropertyBlock)(materialPropertyBlock)).GetColor((num)) : ((Material)(material)).GetColor((num)));
						return true;
					}
				}
			}
			finally
			{
				s_ShadowColorMaterials.Clear();
			}
			color = default;
			return false;
		}

		private unsafe void ApplySkillShadowBlocks(CharacterRendererData data)
		{
			int num = default;
			if (!((CharMaterialController)(this)).TryGetShadowColorTarget((CharMaterialController.CharacterRendererData)(data), out *(int*)((UIntPtr)(&num))))
			{
				return;
			}
			int num2 = num * 10;
			int num3 = (_resolvedSkillShadowMask >> num2) & 0x3FF;
			if (num3 == 0)
			{
				return;
			}
			Renderer renderer = data.renderer;
			if (!shadowBlocks.TryGetValue(data, out var value))
			{
				shadowBlocks.Add(data, value = new ShadowBlockState());
			}
			if (!value.applied)
			{
				((Renderer)(renderer)).GetSharedMaterials((List<Material>)(s_ShadowColorMaterials));
				int count = s_ShadowColorMaterials.Count;
				s_ShadowColorMaterials.Clear();
				if (value.originals == null || value.originals.Length != count)
				{
					value.originals = new MaterialPropertyBlock[count];
				}
				for (int i = 0; i < count; i++)
				{
					ref MaterialPropertyBlock reference = ref value.originals[i];
					if (reference == null)
					{
						reference = new MaterialPropertyBlock();
					}
					((Renderer)(renderer)).GetPropertyBlock((MaterialPropertyBlock)(value.originals[i]), (i));
				}
				value.applied = true;
			}
			if (shadowColorBlock == null)
			{
				shadowColorBlock = new MaterialPropertyBlock();
			}
			for (int j = 0; j < value.originals.Length; j++)
			{
				if (((MaterialPropertyBlock)(value.originals[j])).isEmpty)
				{
					((Renderer)(renderer)).GetPropertyBlock((MaterialPropertyBlock)(shadowColorBlock));
				}
				else
				{
					((Renderer)(renderer)).GetPropertyBlock((MaterialPropertyBlock)(shadowColorBlock), (j));
				}
				for (int k = 0; k < 10; k++)
				{
					if ((num3 & (1 << k)) != 0)
					{
						((MaterialPropertyBlock)(shadowColorBlock)).SetColor((CharMaterialController.ShadowPropertyId((k))), (_resolvedSkillShadowColors[num2 + k]));
					}
				}
				((Renderer)(renderer)).SetPropertyBlock((MaterialPropertyBlock)(shadowColorBlock), (j));
			}
		}

		private void RestoreSkillShadowBlocks(bool release)
		{
			if (shadowBlocks.Count == 0)
			{
				return;
			}
			lock (_lock)
			{
				foreach (KeyValuePair<CharacterRendererData, ShadowBlockState> shadowBlock in shadowBlocks)
				{
					Renderer renderer = shadowBlock.Key.renderer;
					ShadowBlockState value = shadowBlock.Value;
					if (!(UnityEngine.Object)(renderer) == (UnityEngine.Object)(null) && value.applied)
					{
						((Renderer)(renderer)).GetSharedMaterials((List<Material>)(s_ShadowColorMaterials));
						int num = Math.Min(value.originals.Length, s_ShadowColorMaterials.Count);
						s_ShadowColorMaterials.Clear();
						for (int i = 0; i < num; i++)
						{
							MaterialPropertyBlock materialPropertyBlock = value.originals[i];
							((Renderer)(renderer)).SetPropertyBlock((MaterialPropertyBlock)(((MaterialPropertyBlock)(materialPropertyBlock)).isEmpty ? null : materialPropertyBlock), (i));
						}
						value.applied = false;
					}
				}
				if (release)
				{
					shadowBlocks.Clear();
				}
			}
		}

		private static bool UseOptimizedShadowColors()
		{
			if (!Application.isPlaying || !MatIDParamsMonoManager.isActive)
			{
				return false;
			}
			GraphicsDeviceType graphicsDeviceType = SystemInfo.graphicsDeviceType;
			if (graphicsDeviceType != GraphicsDeviceType.Metal && graphicsDeviceType != GraphicsDeviceType.OpenGLES3)
			{
				return graphicsDeviceType == GraphicsDeviceType.Vulkan;
			}
			return true;
		}

		private unsafe void SyncShadowColorArray(CharacterRendererData data)
		{
			int num = default;
			if (!CharMaterialController.TryGetShadowColorPart((CharMaterialController.MaterialType)((int)data.materialType), out *(int*)((UIntPtr)(&num))))
			{
				return;
			}
			int num2 = num * 10;
			int num3 = (_resolvedSkillShadowMask >> num2) & 0x3FF;
			int num4 = num3;
			MatIdShadowColors matIdShadowColors = ((num == 0) ? BodyShadowColors : HairShadowColors);
			for (int i = 0; i < 10; i++)
			{
				if ((num3 & (1 << i)) != 0)
				{
					s_ShadowArrayColors[i] = _resolvedSkillShadowColors[num2 + i];
					continue;
				}
				MatIdShadowColorPair matIdShadowColorPair = ((CharMaterialController.MatIdShadowColors*)((nint)(&matIdShadowColors)))->GetMatId((i % 5));
				CharacterLightColor characterLightColor = ((i < 5) ? matIdShadowColorPair.Shallow : matIdShadowColorPair.Shadow);
				int num5 = CharMaterialController.ShadowPropertyId((i));
				if (characterLightColor.isOverride || ((MaterialPropertyBlock)(data.propertyBlock)).HasColor((num5)))
				{
					s_ShadowArrayColors[i] = (characterLightColor.isOverride ? characterLightColor.value : ((MaterialPropertyBlock)(data.propertyBlock)).GetColor((num5)));
					num4 |= 1 << i;
				}
			}
			((CharMatIDParamsMono)(data.matIDParamsMono)).SetShadowColorOverride((CharMaterialController.CharacterRendererData)(data), (num4), (s_ShadowArrayColors));
		}

		private void ClearShadowColorOverrides()
		{
			((CharMaterialController)(this)).RestoreSkillShadowBlocks(((1)) != 0);
			if (CharacterRenderers == null)
			{
				return;
			}
			CharacterRendererData[] characterRenderers = CharacterRenderers;
			foreach (CharacterRendererData characterRendererData in characterRenderers)
			{
				if ((UnityEngine.Object)(characterRendererData?.matIDParamsMono) != (UnityEngine.Object)(null))
				{
					((CharMatIDParamsMono)(characterRendererData.matIDParamsMono)).SetShadowColorOverride((CharMaterialController.CharacterRendererData)(characterRendererData), (0), (null));
				}
			}
		}

		private unsafe bool TryGetShadowColorTarget(CharacterRendererData data, out int part)
		{
			part = 0;
			if (data != null && (UnityEngine.Object)(data.renderer) != (UnityEngine.Object)(null) && (data.isMeshFlag || propType == PropType.CharacterProp))
			{
				return CharMaterialController.TryGetShadowColorPart((CharMaterialController.MaterialType)((int)data.materialType), out part);
			}
			return false;
		}

		private static bool TryGetShadowColorPart(MaterialType type, out int part)
		{
			part = ((type == MaterialType.Hair || type == MaterialType.Big_Hair) ? 1 : 0);
			if (part != 1 && type != MaterialType.Body)
			{
				return type == MaterialType.Big_Body;
			}
			return true;
		}

		private static int Mix(int hash, int value)
		{
			return hash * 397 + value;
		}

		private static int Mix(int hash, float value)
		{
			MatFloatBits matFloatBits = new MatFloatBits
			{
				F = value
			};
			return CharMaterialController.Mix((hash), (matFloatBits.I));
		}

		private static int Mix(int hash, bool value)
		{
			return CharMaterialController.Mix((hash), (value ? 1 : 0));
		}

		private static int Mix(int hash, Vector2 value)
		{
			return CharMaterialController.Mix((CharMaterialController.Mix((hash), (value.x))), (value.y));
		}

		private static int Mix(int hash, Vector3 value)
		{
			return CharMaterialController.Mix((CharMaterialController.Mix((CharMaterialController.Mix((hash), (value.x))), (value.y))), (value.z));
		}

		private static int Mix(int hash, Vector4 value)
		{
			return CharMaterialController.Mix((CharMaterialController.Mix((CharMaterialController.Mix((CharMaterialController.Mix((hash), (value.x))), (value.y))), (value.z))), (value.w));
		}

		private static int Mix(int hash, Quaternion value)
		{
			return CharMaterialController.Mix((CharMaterialController.Mix((CharMaterialController.Mix((CharMaterialController.Mix((hash), (value.x))), (value.y))), (value.z))), (value.w));
		}

		private static int Mix(int hash, Color value)
		{
			return CharMaterialController.Mix((hash), (new Vector4(value.r, value.g, value.b, value.a)));
		}

		private static int Mix(int hash, Texture value)
		{
			return CharMaterialController.Mix((hash), ((UnityEngine.Object)(value) != (UnityEngine.Object)(null) ? ((UnityEngine.Object)(value)).GetInstanceID() : 0));
		}

		private static int Mix(int hash, TexTransformData value)
		{
			return CharMaterialController.Mix((CharMaterialController.Mix((CharMaterialController.Mix((hash), (value.Rotation))), (value.UScroll))), (value.VScroll));
		}

		private static int MixObject(int hash, UnityEngine.Object value)
		{
			return CharMaterialController.Mix((hash), ((UnityEngine.Object)(value) != (UnityEngine.Object)(null) ? ((UnityEngine.Object)(value)).GetInstanceID() : 0));
		}

		public unsafe void UpdateMaterials(bool forceMainThread = false)
		{
			if (CharacterRenderers == null)
			{
				return;
			}
			((CharMaterialController)(this)).RefreshColorCardMainlight();
			((CharMaterialController)(this)).UpdateHairShadowDirectionSnapshot();
			((CharMaterialController)(this)).UpdateFaceSDFLightSnapshot();
			bool num = isForceFreshMaterial || !_materialUploadReady;
			((CharMaterialController)(this)).RefreshOverlayIgnoreStates();
			int resolvedSkillShadowMask = _resolvedSkillShadowMask;
			((CharMaterialController)(this)).RefreshSkillShadowColorStates();
			int num2 = ((CharMaterialController)(this)).HashKeywordInputs();
			int num3 = ((CharMaterialController)(this)).HashRendererSlots();
			bool flag = num || num3 != _rendererHash;
			bool flag2 = flag || _outlineColorOverridesDirty || ((CharMaterialController)(this)).IsOutlineColorLayerChanged();
			bool flag3 = shadowBlocks.Count != 0 && (flag || resolvedSkillShadowMask != _resolvedSkillShadowMask || (flag2 && !Application.isPlaying));
			if (flag3)
			{
				((CharMaterialController)(this)).RestoreSkillShadowBlocks((((flag || _resolvedSkillShadowMask == 0) ? ((byte)1) : ((byte)0))) != 0);
			}
			if (flag2)
			{
				((CharMaterialController)(this)).RefreshOutlineColorOverrides();
			}
			int num4 = ((CharMaterialController)(this)).HashEffectInputs();
			int num5 = CharMaterialController.HashShadowColors((CharMaterialController.HashShadowColors((_skillShadowColorHash), in *(CharMaterialController.MatIdShadowColors*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref BodyShadowColors)))), in *(CharMaterialController.MatIdShadowColors*)((UIntPtr)System.Runtime.CompilerServices.Unsafe.AsPointer(ref HairShadowColors)));
			int num6 = ((CharMaterialController)(this)).HashStableInputs((num2), (num3), (num4), (num5));
			int num7 = ((CharMaterialController)(this)).HashMotionInputs();
			bool flag4 = (num | flag3) || num6 != _stableHash;
			bool flag5 = num || num2 != _keywordHash || num3 != _rendererHash;
			bool flag6 = num || num4 != _effectHash || num3 != _rendererHash;
			Vector4 vector = ((CharMaterialController)(this)).GetOutlineWidthParams();
			bool flag7 = num || num7 != _motionHash || (shadowBlocks.Count != 0 && !((Vector4*)((nint)(&vector)))->Equals((outlineWidthParams)));
			((CharMaterialController)(this)).UpdateOutlineWidth((vector), (((flag4 | flag7) ? ((byte)1) : ((byte)0))) != 0);
			if (!flag4 && !flag7)
			{
				return;
			}
			if (flag4)
			{
				((CharMaterialController)(this)).EnsureUploadTextures();
			}
			if (flag6)
			{
				((CharMaterialController)(this)).RefreshEffectParams();
			}
			((CharMaterialController)(this)).PrepareRendererUpload(((flag ? ((byte)1) : ((byte)0))) != 0, (((num5 != _uploadedShadowColorHash) ? ((byte)1) : ((byte)0))) != 0, ((flag5 ? ((byte)1) : ((byte)0))) != 0);
			bool flag8 = _resolvedSkillShadowMask != 0 && !CharMaterialController.UseOptimizedShadowColors();
			((CharMaterialController)(this)).RunMaterialJob((((forceMainThread | flag8) ? ((byte)1) : ((byte)0))) != 0, ((flag4 ? ((byte)1) : ((byte)0))) != 0);
			if (flag8)
			{
				CharacterRendererData[] characterRenderers = CharacterRenderers;
				foreach (CharacterRendererData characterRendererData in characterRenderers)
				{
					if (characterRendererData.isEnabled)
					{
						((CharMaterialController)(this)).ApplySkillShadowBlocks((CharMaterialController.CharacterRendererData)(characterRendererData));
					}
				}
			}
			_stableHash = num6;
			_uploadedShadowColorHash = num5;
			_keywordHash = num2;
			_rendererHash = num3;
			_effectHash = num4;
			_motionHash = num7;
			_materialUploadReady = true;
		}

		private void EnsureUploadTextures()
		{
			if ((UnityEngine.Object)(DisturbNoiseTex) == (UnityEngine.Object)(null))
			{
				DisturbNoiseTex = Texture2D.whiteTexture;
			}
		}

		private unsafe void PrepareRendererUpload(bool rendererChanged, bool shadowDirty, bool writeKeyword)
		{
			bool flag = (rendererChanged | shadowDirty) && Application.isPlaying && MatIDParamsMonoManager.isActive;
			lock (_lock)
			{
				int num = default;
				for (int i = 0; i < CharacterRenderers.Length; i++)
				{
					CharacterRendererData characterRendererData = CharacterRenderers[i];
					if (rendererChanged && (UnityEngine.Object)(characterRendererData.matIDParamsMono) != (UnityEngine.Object)(null))
					{
						((CharMatIDParamsMono)(characterRendererData.matIDParamsMono)).ReleaseShadowMaterialInstances((CharMaterialController.CharacterRendererData)(characterRendererData), (CharMateialTransfer)(CharMateialTransfer), ((0)) != 0);
					}
					if ((UnityEngine.Object)(characterRendererData.renderer) == (UnityEngine.Object)(null))
					{
						characterRendererData.isEnabled = false;
					}
					else
					{
						if (!characterRendererData.isMeshFlag && propType != PropType.CharacterProp)
						{
							continue;
						}
						characterRendererData.isEnabled = ((Renderer)(characterRendererData.renderer)).enabled && ((GameObject)(((UnityEngine.Component)(characterRendererData.renderer)).gameObject)).activeInHierarchy;
						bool flag2 = flag && (UnityEngine.Object)(characterRendererData.matIDParamsMono) != (UnityEngine.Object)(null) && CharMaterialController.TryGetShadowColorPart((CharMaterialController.MaterialType)((int)characterRendererData.materialType), out *(int*)((UIntPtr)(&num)));
						if (characterRendererData.isEnabled || flag2)
						{
							if (characterRendererData.propertyBlock == null)
							{
								characterRendererData.propertyBlock = new MaterialPropertyBlock();
							}
							if (writeKeyword && characterRendererData.isEnabled)
							{
								((CharMaterialController)(this)).UpdateMaterialParameters((Renderer)(characterRendererData.renderer), (CharMaterialController.MaterialType)((int)characterRendererData.materialType));
							}
							((Renderer)(characterRendererData.renderer)).GetPropertyBlock((MaterialPropertyBlock)(characterRendererData.propertyBlock));
							if (flag2)
							{
								((CharMaterialController)(this)).SyncShadowColorArray((CharMaterialController.CharacterRendererData)(characterRendererData));
							}
						}
					}
				}
			}
		}

		private unsafe void ApplyShadowColorParams(MaterialPropertyBlock block, MaterialType type)
		{
			int num = default;
			if (!CharMaterialController.TryGetShadowColorPart((CharMaterialController.MaterialType)((int)type), out *(int*)((UIntPtr)(&num))))
			{
				return;
			}
			MatIdShadowColors matIdShadowColors = ((num == 0) ? BodyShadowColors : HairShadowColors);
			for (int i = 0; i < 5; i++)
			{
				MatIdShadowColorPair matIdShadowColorPair = ((CharMaterialController.MatIdShadowColors*)((nint)(&matIdShadowColors)))->GetMatId((i));
				if (matIdShadowColorPair.Shallow.isOverride)
				{
					((MaterialPropertyBlock)(block)).SetColor((ShallowColorIds[i]), (matIdShadowColorPair.Shallow.value));
				}
				if (matIdShadowColorPair.Shadow.isOverride)
				{
					((MaterialPropertyBlock)(block)).SetColor((ShadowColorIds[i]), (matIdShadowColorPair.Shadow.value));
				}
			}
		}

		private void RunMaterialJob(bool forceMainThread, bool uploadAll)
		{
			_uploadAllMaterialParams = uploadAll;
			if (forceMainThread)
			{
				((CharMaterialController)(this)).CustomJobExecute();
			}
			else
			{
				((CustomThreadJobRunner)(CustomThreadJobRunner.Instance)).AddJob((ICustomJob)(this));
			}
			_uploadAllMaterialParams = true;
		}

		private Vector3 ComputeLightDirection(MaterialType type)
		{
			bool flag = UseWeaponMainLightDirSplit && CharMaterialController.IsWeaponMaterialType((CharMaterialController.MaterialType)((int)type));
			bool flag2 = UseHairMainLightDirSplit && CharMaterialController.IsHairMaterialType((CharMaterialController.MaterialType)((int)type));
			Vector3 vector;
			if (flag)
			{
				vector = WeaponMainLightDir;
			}
			else
			{
				vector = (flag2 ? HairMainLightDir : MainLightDir);
			}
			Vector3 vector2 = ((CharMaterialController)(this)).EulerToDir((vector));
			if (type == MaterialType.Face && (UnityEngine.Object)(HeadRoot) != (UnityEngine.Object)(null) && UseFixSDF)
			{
				vector2 = (Quaternion.Euler((((Transform)(HeadRoot)).eulerAngles.x), (((Transform)(HeadRoot)).eulerAngles.y), (((Transform)(HeadRoot)).eulerAngles.z))) * (-(vector2));
			}
			CharMaterialController charMaterialController = ((CharMaterialController)(this)).LightFrameController;
			if (IsLightFollowCam && (UnityEngine.Object)(charMaterialController.Parent) != (UnityEngine.Object)(null))
			{
				if ((UnityEngine.Object)(charMaterialController.Pelvis) != (UnityEngine.Object)(null))
				{
					float num = ((Transform)(charMaterialController.Pelvis)).eulerAngles.y + 90f;
					vector2 = (Quaternion.Euler((0f), (num), (0f))) * (vector2);
				}
				else
				{
					vector2 = ((Transform)(charMaterialController.Parent)).TransformDirection((vector2));
				}
			}
			else if (IsLightFollowCamera)
			{
				if (FollowCameraFullRotation)
				{
					vector2 = (followCameraRotation) * (vector2);
				}
				else if (flag | flag2)
				{
					vector2 = ((CharMaterialController)(this)).EulerToDir(((vector) + (new Vector3(0f, effectiveFollowCameraYaw, 0f))));
				}
				else
				{
					MainLightDirWithRotation = (MainLightDir) + (new Vector3(0f, effectiveFollowCameraYaw, 0f));
					vector2 = ((CharMaterialController)(this)).EulerToDir((MainLightDirWithRotation));
				}
			}
			return vector2;
		}

		private unsafe void UpdateFaceSDFLightSnapshot()
		{
			bool flag = faceSDFLightActive;
			faceSDFLightActive = false;
			Vector3 vector = default;
			Vector3 vector2 = default;
			float num = default;
			if (!UseFaceSDFAngleLimit || !IsLightFollowCamera || !MaintainCharacterLightDarkSeparation || UseFixSDF || !useMaterialLight || !((CharMaterialController)(this)).TryGetFaceSDFFrame(out *(Vector3*)((UIntPtr)(&vector)), out *(Vector3*)((UIntPtr)(&vector2)), out *(float*)((UIntPtr)(&num))))
			{
				faceSDFSnapToBack = false;
				return;
			}
			float num2 = FaceSDFFrontLimitAngle + (DiffuseBiasBias - num) * 180f;
			float num3 = FaceSDFBackLimitAngle + DiffuseBiasBias * 180f;
			bool flag2 = num2 >= 0f;
			bool flag3 = num3 <= 180f;
			if (num2 >= num3 || (!flag2 && !flag3))
			{
				return;
			}
			Vector3 vector3 = Vector3.Cross((vector), (vector2));
			Vector3 vector4 = ((Vector3*)((nint)(&vector3)))->normalized;
			vector3 = -(((CharMaterialController)(this)).ComputeLightDirection((CharMaterialController.MaterialType)(1)));
			Vector3 vector5 = ((Vector3*)((nint)(&vector3)))->normalized;
			float num4 = Vector3.Dot((vector5), (vector4));
			vector3 = (vector5) - ((num4) * (vector4));
			float num5 = ((Vector3*)((nint)(&vector3)))->magnitude;
			if (num5 < 0.0001f)
			{
				return;
			}
			float num6 = CharMaterialController.GetFaceSDFSignedAngle((vector5), (vector), (vector2));
			float num7 = Mathf.Abs((num6));
			if (num7 <= num2 || num7 >= num3)
			{
				faceSDFSnapToBack = num7 >= num3;
				return;
			}
			if (!flag2 || !flag3)
			{
				faceSDFSnapToBack = !flag2;
			}
			else
			{
				float num8 = (num2 + num3) * 0.5f;
				if (faceSDFSnapToBack ? (num7 < num8 - 2f) : (num7 > num8 + 2f))
				{
					faceSDFSnapToBack = !faceSDFSnapToBack;
				}
			}
			float num9 = (faceSDFSnapToBack ? num3 : num2) * Mathf.Sign((num6));
			float num10 = num9 * (MathF.PI / 180f);
			vector3 = ((((Mathf.Cos((num10))) * (vector)) + ((Mathf.Sin((num10))) * (vector2))) * (num5)) + ((vector4) * (num4));
			Vector3 vector6 = ((Vector3*)((nint)(&vector3)))->normalized;
			if (!flag || Vector3.Angle((vector6), (faceSDFLightDirSnapshot)) > 0.25f || Mathf.Abs((Mathf.DeltaAngle((CharMaterialController.GetFaceSDFSignedAngle((faceSDFLightDirSnapshot), (vector), (vector2))), (num9)))) > 0.25f)
			{
				faceSDFLightDirSnapshot = vector6;
			}
			faceSDFLightActive = true;
		}

		private static float GetFaceSDFSignedAngle(Vector3 light, Vector3 forward, Vector3 right)
		{
			return Mathf.Atan2((Vector3.Dot((light), (right))), (Vector3.Dot((light), (forward)))) * 57.29578f;
		}

		private unsafe bool TryGetFaceSDFFrame(out Vector3 forward, out Vector3 right, out float smoothness)
		{
			Vector3 vector = (forward = (right = Vector3.zero));
			smoothness = 0f;
			for (int i = 0; i < CharacterRenderers.Length; i++)
			{
				CharacterRendererData characterRendererData = CharacterRenderers[i];
				Renderer renderer = characterRendererData?.renderer;
				if ((UnityEngine.Object)(renderer) == (UnityEngine.Object)(null) || (characterRendererData.materialType != MaterialType.Face && characterRendererData.materialType != MaterialType.Big_Face) || !((Renderer)(renderer)).enabled || !((GameObject)(((UnityEngine.Component)(renderer)).gameObject)).activeInHierarchy)
				{
					continue;
				}
				((Renderer)(renderer)).GetSharedMaterials((List<Material>)(faceSDFMaterials));
				foreach (Material faceSDFMaterial in faceSDFMaterials)
				{
					if (!(UnityEngine.Object)(faceSDFMaterial) == (UnityEngine.Object)(null) && ((Material)(faceSDFMaterial)).HasProperty((HeadForwardPropertyId)) && ((Material)(faceSDFMaterial)).HasProperty((HeadRightPropertyId)))
					{
						Matrix4x4 matrix4x = ((renderer is SkinnedMeshRenderer skinnedMeshRenderer && (UnityEngine.Object)(((SkinnedMeshRenderer)(skinnedMeshRenderer)).rootBone) != (UnityEngine.Object)(null)) ? ((Transform)(((SkinnedMeshRenderer)(skinnedMeshRenderer)).rootBone)).localToWorldMatrix : ((Renderer)(renderer)).localToWorldMatrix);
						vector = ((Matrix4x4*)((nint)(&matrix4x)))->MultiplyVector(((Vector3)(((Material)(faceSDFMaterial)).GetVector((HeadForwardPropertyId)))));
						forward = ((Vector3*)((nint)(&vector)))->normalized;
						vector = ((Matrix4x4*)((nint)(&matrix4x)))->MultiplyVector(((Vector3)(((Material)(faceSDFMaterial)).GetVector((HeadRightPropertyId)))));
						right = ((Vector3*)((nint)(&vector)))->normalized;
						if (!((CharMaterialController)(this)).TryGetUploadedAlbedoSmoothness(((1)) != 0, (MaterialPropertyBlock)(characterRendererData.propertyBlock), out smoothness))
						{
							smoothness = (((Material)(faceSDFMaterial)).HasProperty((CharMatId.AlbedoSmoothness)) ? ((Material)(faceSDFMaterial)).GetFloat((CharMatId.AlbedoSmoothness)) : 0f);
						}
						return ((Vector3*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref forward)))->sqrMagnitude > 0f && ((Vector3*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref right)))->sqrMagnitude > 0f;
					}
				}
			}
			return false;
		}

		private Vector4 GetOutlineWidthParams()
		{
			if (!ScaleOutlineWidthWithParent && !outlineWidth.isOverride)
			{
				return Vector4.zero;
			}
			float num = (ScaleOutlineWidthWithParent ? ((CharMaterialController)(this)).GetParentScaleFactor() : 1f);
			Vector2 vector = (outlineWidth.isOverride ? new Vector2(0f, outlineWidth.value) : Vector2.right);
			if (ScaleOutlineWidthWithParent && outlineWidth.isOverride && cutsceneOutlineWidthMix.x > 0f)
			{
				vector = cutsceneOutlineWidthMix;
			}
			return new Vector4(vector.x * num, vector.y * num, (ScaleOutlineWidthWithParent && num > 0f) ? (1f / num) : (-1f), ScaleOutlineWidthWithParent ? Mathf.SmoothStep((0f), (1f), (num - 1f)) : 0f);
		}

		private unsafe void UpdateOutlineWidth(Vector4 next, bool materialUpload)
		{
			if (((Vector4*)((nint)(&next)))->Equals((outlineWidthParams)))
			{
				return;
			}
			lock (_lock)
			{
				outlineWidthParams = next;
				if ((materialUpload && !((Vector4*)((nint)(&next)))->Equals((Vector4.zero))) || CharacterRenderers == null)
				{
					return;
				}
				CharacterRendererData[] characterRenderers = CharacterRenderers;
				foreach (CharacterRendererData characterRendererData in characterRenderers)
				{
					if (!(UnityEngine.Object)(characterRendererData?.renderer) == (UnityEngine.Object)(null) && characterRendererData.propertyBlock != null && (characterRendererData.isMeshFlag || propType == PropType.CharacterProp))
					{
						((Renderer)(characterRendererData.renderer)).GetPropertyBlock((MaterialPropertyBlock)(characterRendererData.propertyBlock));
						((MaterialPropertyBlock)(characterRendererData.propertyBlock)).SetVector((OutlineWidthParamsId), (next));
						((Renderer)(characterRendererData.renderer)).SetPropertyBlock((MaterialPropertyBlock)(characterRendererData.propertyBlock));
					}
				}
			}
		}

		private unsafe void ApplyMovingMaterialParams(CharacterRendererData data, MaterialPropertyBlock block, MaterialType type, Vector3 direction)
		{
			((MaterialPropertyBlock)(block)).SetVector((CharMatId.LightDir), ((Vector4)((faceSDFLightActive && CharMaterialController.IsFaceAreaMaterialType((CharMaterialController.MaterialType)((int)type))) ? faceSDFLightDirSnapshot : (direction) * (-1f))));
			if (!((Vector4*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref outlineWidthParams)))->Equals((Vector4.zero)) || (_uploadAllMaterialParams && ((MaterialPropertyBlock)(block)).HasVector((OutlineWidthParamsId))))
			{
				((MaterialPropertyBlock)(block)).SetVector((OutlineWidthParamsId), (outlineWidthParams));
			}
			if (type == MaterialType.Hair || type == MaterialType.Big_Hair)
			{
				Vector4 vector = CharMaterialController.GetHairShadowParams((Renderer)(data.renderer));
				vector.x = hairShadowCrossFadeSnapshot;
				vector.w = hairShadowDirectionBiasSnapshot;
				((MaterialPropertyBlock)(block)).SetVector((HairShadowParamsPropertyId), (vector));
				((MaterialPropertyBlock)(block)).SetVector((HairShadowDirectionControlPropertyId), (hairShadowDirectionControlSnapshot));
			}
		}

		private bool TryGetUploadedAlbedoSmoothness(bool isFaceArea, MaterialPropertyBlock block, out float value)
		{
			if (isFaceArea && UseFaceAlbedoSmoothnessSplit)
			{
				value = FaceAlbedoSmoothness;
			}
			else
			{
				if (!albedoSmoothness.isOverride && (!isFaceArea || block == null || !((MaterialPropertyBlock)(block)).HasFloat((CharMatId.AlbedoSmoothness))))
				{
					value = 0f;
					return false;
				}
				value = albedoSmoothness.value;
			}
			return true;
		}

		private unsafe void ApplyStableMaterialParams(CharacterRendererData data, MaterialPropertyBlock block, MaterialType type, Color lightColor, Color shadowColor)
		{
			bool flag = CharMaterialController.IsFaceAreaMaterialType((CharMaterialController.MaterialType)((int)type));
			if (flag)
			{
				CharacterLightHDRColor characterLightHDRColor = ((CharMaterialController)(this)).EffectiveFaceLight;
				CharacterLightHDRColor characterLightHDRColor2 = ((CharMaterialController)(this)).EffectiveFaceShadow;
				if (characterLightHDRColor.isOverride)
				{
					lightColor = characterLightHDRColor.value;
				}
				if (characterLightHDRColor2.isOverride)
				{
					shadowColor = characterLightHDRColor2.value;
				}
			}
			((MaterialPropertyBlock)(block)).SetFloat((CharMatId.DisableGlobalLight), (disableGlobalLight ? 1 : 0));
			((MaterialPropertyBlock)(block)).SetFloat((CharMatId.AddLightBlendMode), ((float)addLightBlendMode));
			((MaterialPropertyBlock)(block)).SetColor((CharMatId.LightColor), (data.isOverlayIgnored ? Color.white : _colorCardMainlight));
			((MaterialPropertyBlock)(block)).SetFloat((CharMatId.UseMaterialLight), (useMaterialLight ? 1 : 0));
			((MaterialPropertyBlock)(block)).SetFloat((CharMatId.DisableSceneShadow), (DisableSceneShadow ? 1 : 0));
			((MaterialPropertyBlock)(block)).SetFloat((CharMatId.EnableSceneShadowFace), (EnableSceneShadow_Face ? 1 : 0));
			((MaterialPropertyBlock)(block)).SetColor((CharMatId.LocalLightColor), (data.isOverlayIgnored ? Color.white : lightColor));
			((MaterialPropertyBlock)(block)).SetColor((CharMatId.LocalShadowColor), (data.isOverlayIgnored ? Color.white : shadowColor));
			((CharMaterialController)(this)).ApplyShadowColorParams((MaterialPropertyBlock)(block), (CharMaterialController.MaterialType)((int)type));
			((MaterialPropertyBlock)(block)).SetFloat((CharMatId.DiffuseBias), (DiffuseBiasBias));
			((MaterialPropertyBlock)(block)).SetFloat((CharMatId.UseFixSDF), (UseFixSDF ? 1 : 0));
			((MaterialPropertyBlock)(block)).SetFloat((CharMatId.SDFBias), (FixSDFBias));
			((MaterialPropertyBlock)(block)).SetFloat((CharMatId.FullDisableSelfShadow), (FullDisableSelfShadow ? 1 : 0));
			float num = default;
			if (((CharMaterialController)(this)).TryGetUploadedAlbedoSmoothness(((flag ? ((byte)1) : ((byte)0))) != 0, (MaterialPropertyBlock)(block), out *(float*)((UIntPtr)(&num))))
			{
				((MaterialPropertyBlock)(block)).SetFloat((CharMatId.AlbedoSmoothness), (num));
			}
			((MaterialPropertyBlock)(block)).SetFloat((CharMatId.DissolveFaceDir), (DissolveFaceDir ? 1f : 0f));
			((CharMaterialController)(this)).SetSecondEffectParametersToPropertyBlock(((type != MaterialType.None) ? new MaterialType?(type) : ((MaterialType?)null)), (MaterialPropertyBlock)(block));
			((CharMaterialController)(this)).ApplyFaceMaterialParams((MaterialPropertyBlock)(block), (CharMaterialController.MaterialType)((int)type));
			((CharMaterialController)(this)).ApplyHairStableParams((MaterialPropertyBlock)(block), (CharMaterialController.MaterialType)((int)type));
			((CharMaterialController)(this)).ApplyGlassMaterialParams((MaterialPropertyBlock)(block), (CharMaterialController.MaterialType)((int)type));
			((CharMaterialController)(this)).ApplyRimMaterialParams((MaterialPropertyBlock)(block), (CharMaterialController.MaterialType)((int)((data.isHeadExtend && ((CharMaterialController)(this)).IsBattleRim()) ? MaterialType.Hair : type)));
		}

		private void ApplyFaceMaterialParams(MaterialPropertyBlock block, MaterialType type)
		{
			if (type == MaterialType.Face || type == MaterialType.Eye)
			{
				((MaterialPropertyBlock)(block)).SetVector((CharMatId.EyeControlParams), (new Vector4(isControlEyeColor ? 1f : 0f, EyeLightAmount, EyeShadowLightAmount, 0f)));
				((MaterialPropertyBlock)(block)).SetColor((CharMatId.EyeColorControl), (EyeColor));
				((MaterialPropertyBlock)(block)).SetColor((CharMatId.EyeShadowColorControl), (EyeShadowColor));
				Color fringeShadowColor = FringeShadowColor;
				fringeShadowColor.a = (isControlFringeShadowColor ? 1f : 0f);
				((MaterialPropertyBlock)(block)).SetColor((CharMatId.FringeShadowColorControl), (fringeShadowColor));
			}
			if (type == MaterialType.Face)
			{
				((MaterialPropertyBlock)(block)).SetFloat((CharMatId.Use360SDF), (Use360SDF ? 1 : 0));
				((MaterialPropertyBlock)(block)).SetInt((CharMatId.LockFaceShadowSide), ((int)LockFaceShadowSide));
				if (FixFace)
				{
					((MaterialPropertyBlock)(block)).SetFloat((CharMatId.FixFace), (1f));
				}
			}
		}

		private void ApplyHairStableParams(MaterialPropertyBlock block, MaterialType type)
		{
			if ((type == MaterialType.Hair || type == MaterialType.Big_Hair) && isControlFringeShadowOffset)
			{
				((MaterialPropertyBlock)(block)).SetFloat((CharMatId.ScreenOffsetScaleX), (ScreenOffsetScaleX));
				((MaterialPropertyBlock)(block)).SetFloat((CharMatId.ScreenOffsetScaleY), (ScreenOffsetScaleY));
			}
		}

		private void ApplyGlassMaterialParams(MaterialPropertyBlock block, MaterialType type)
		{
			if (type == MaterialType.Glass)
			{
				((MaterialPropertyBlock)(block)).SetInt((CharMatId.IsControlGlassCol), (isControlGlassCol ? 1 : 0));
				((MaterialPropertyBlock)(block)).SetColor((CharMatId.GlassColor), (GlassColor));
			}
		}

		private void ApplyRimMaterialParams(MaterialPropertyBlock block, MaterialType type)
		{
			bool flag = ((CharMaterialController)(this)).IsBattleRim();
			bool flag2 = type == MaterialType.Face || type == MaterialType.Big_Face;
			bool flag3 = ((CharMaterialController)(this)).IsFaceViewSpaceRimEnabled();
			if (flag2)
			{
				((MaterialPropertyBlock)(block)).SetFloat((CharMatId.EnableFaceViewSpaceRim), (flag3 ? 1f : 0f));
			}
			if (!flag2 | flag3)
			{
				FaceRimLightIndependentParameter faceRimLightIndependentParameter = (flag2 ? faceRimLightParameters : FaceRimLightIndependentParameter.None);
				RimLightIndependentParameter rimLightIndependentParameter = ((type == MaterialType.Hair && !flag) ? hairRimLightParameters : RimLightIndependentParameter.None);
				BattleRimLightIndependentParameter battleRimLightIndependentParameter = ((flag && CharMaterialController.IsHairMaterialType((CharMaterialController.MaterialType)((int)type))) ? hairBattleRimLightParameters : BattleRimLightIndependentParameter.None);
				Vector3 vector;
				if ((faceRimLightIndependentParameter & FaceRimLightIndependentParameter.RimLightDir) != 0)
				{
					vector = FaceRimLightDir;
				}
				else
				{
					vector = (((rimLightIndependentParameter & RimLightIndependentParameter.RimLightDir) != 0 || (battleRimLightIndependentParameter & BattleRimLightIndependentParameter.RimLightDir) != 0) ? HairRimLightDir : RimLightDir);
				}
				Vector3 vector2 = ((CharMaterialController)(this)).EulerToDir((vector));
				int rimIntensity = CharMatId.RimIntensity;
				float num;
				if ((faceRimLightIndependentParameter & FaceRimLightIndependentParameter.MixAmount) != 0)
				{
					num = FaceMixAmount;
				}
				else
				{
					num = (((rimLightIndependentParameter & RimLightIndependentParameter.MixAmount) != 0 || (battleRimLightIndependentParameter & BattleRimLightIndependentParameter.MixAmount) != 0) ? HairMixAmount : MixAmount);
				}
				((MaterialPropertyBlock)(block)).SetFloat((rimIntensity), (num));
				int rimShadowIntensity = CharMatId.RimShadowIntensity;
				float num2;
				if ((faceRimLightIndependentParameter & FaceRimLightIndependentParameter.RimShadowIntensity) != 0)
				{
					num2 = FaceRimShadowIntensity;
				}
				else
				{
					num2 = (((rimLightIndependentParameter & RimLightIndependentParameter.RimShadowIntensity) != 0 || (battleRimLightIndependentParameter & BattleRimLightIndependentParameter.RimShadowIntensity) != 0) ? HairRimShadowIntensity : RimShadowIntensity);
				}
				((MaterialPropertyBlock)(block)).SetFloat((rimShadowIntensity), (num2));
				((MaterialPropertyBlock)(block)).SetFloat((CharMatId.DisableRimTextureMask), (UseRimTextureMask ? 0f : 1f));
				((MaterialPropertyBlock)(block)).SetVector((CharMatId.RimLightDir), ((Vector4)(((rimLightingMode == RimLightingMode.Story) | flag) ? new Vector3(0f - vector2.x, 0f - vector2.y, vector2.z) : -(vector2))));
				int useRimDir = CharMatId.UseRimDir;
				bool flag4;
				if ((faceRimLightIndependentParameter & FaceRimLightIndependentParameter.UseRimDir) != 0)
				{
					flag4 = FaceUseRimDir;
				}
				else
				{
					flag4 = (((rimLightIndependentParameter & RimLightIndependentParameter.UseRimDir) != 0 || (battleRimLightIndependentParameter & BattleRimLightIndependentParameter.UseRimDir) != 0) ? HairUseRimDir : UseRimDir);
				}
				((MaterialPropertyBlock)(block)).SetFloat((useRimDir), (flag4 ? 1 : 0));
				if (flag)
				{
					((MaterialPropertyBlock)(block)).SetColor((CharMatId.BattleRimLitColor), (((battleRimLightIndependentParameter & BattleRimLightIndependentParameter.LitColor) != 0) ? HairBattleRimLitColor : BattleRimLitColor));
					((MaterialPropertyBlock)(block)).SetColor((CharMatId.BattleRimShadowColor), (((battleRimLightIndependentParameter & BattleRimLightIndependentParameter.ShadowColor) != 0) ? HairBattleRimShadowColor : BattleRimShadowColor));
					((MaterialPropertyBlock)(block)).SetVector((CharMatId.BattleRimLitRange), ((Vector4)(((battleRimLightIndependentParameter & BattleRimLightIndependentParameter.LitRange) != 0) ? HairBattleRimLitRange : BattleRimLitRange)));
					((MaterialPropertyBlock)(block)).SetVector((CharMatId.BattleRimShadowRange), ((Vector4)(((battleRimLightIndependentParameter & BattleRimLightIndependentParameter.ShadowRange) != 0) ? HairBattleRimShadowRange : BattleRimShadowRange)));
					((MaterialPropertyBlock)(block)).SetVector((CharMatId.BattleRimSplitRange), ((Vector4)(((battleRimLightIndependentParameter & BattleRimLightIndependentParameter.SplitRange) != 0) ? HairBattleRimSplitRange : BattleRimSplitRange)));
				}
				else
				{
					Color color;
					if ((faceRimLightIndependentParameter & FaceRimLightIndependentParameter.RimlightColor) != 0)
					{
						color = FaceRimlightColor;
					}
					else
					{
						color = (((rimLightIndependentParameter & RimLightIndependentParameter.RimlightColor) != 0) ? HairRimlightColor : RimlightColor);
					}
					((CharMaterialController)(this)).SetRimLightColor((MaterialPropertyBlock)(block), (CharMaterialController.MaterialType)((int)type), (color));
					int rimColorMixAmount = CharMatId.RimColorMixAmount;
					float num3;
					if ((faceRimLightIndependentParameter & FaceRimLightIndependentParameter.RimColorMixAmount) != 0)
					{
						num3 = FaceRimColorMixAmount;
					}
					else
					{
						num3 = (((rimLightIndependentParameter & RimLightIndependentParameter.RimColorMixAmount) != 0) ? HairRimColorMixAmount : RimColorMixAmount);
					}
					((MaterialPropertyBlock)(block)).SetFloat((rimColorMixAmount), (num3));
					((MaterialPropertyBlock)(block)).SetFloat((CharMatId.DepthOffset), (((rimLightIndependentParameter & RimLightIndependentParameter.RimWidth) != 0) ? HairRimWidth : RimWidth));
					((MaterialPropertyBlock)(block)).SetFloat((CharMatId.Threshold), (((rimLightIndependentParameter & RimLightIndependentParameter.RimThreshold) != 0) ? HairRimThreshold : RimThreshold));
					((MaterialPropertyBlock)(block)).SetFloat((CharMatId.ScreenSpaceRimBrightness), (ScreenSpaceRimIntensity));
					((MaterialPropertyBlock)(block)).SetColor((CharMatId.ScreenSpaceRimColor), (ScreenSpaceRimColor));
					((MaterialPropertyBlock)(block)).SetFloat((CharMatId.ScreenSpaceUseRimDir), (ScreenSpaceUseRimDir ? 1f : 0f));
					((MaterialPropertyBlock)(block)).SetVector((CharMatId.ScreenSpaceRimLightDir), ((Vector4)(-(((CharMaterialController)(this)).EulerToDir((ScreenSpaceRimLightDir))))));
					((MaterialPropertyBlock)(block)).SetFloat((CharMatId.ScreenSpaceRimBacklightOnly), (ScreenSpaceRimBacklightOnly ? 1f : 0f));
					((MaterialPropertyBlock)(block)).SetFloat((CharMatId.ScreenSpaceRimBacklightSoftness), (ScreenSpaceRimBacklightSoftness));
					int worldSpaceRimPower = CharMatId.WorldSpaceRimPower;
					float num4;
					if ((faceRimLightIndependentParameter & FaceRimLightIndependentParameter.WorldSpaceRimPower) != 0)
					{
						num4 = FaceWorldSpaceRimPower;
					}
					else
					{
						num4 = (((rimLightIndependentParameter & RimLightIndependentParameter.WorldSpaceRimPower) != 0) ? HairWorldSpaceRimPower : WorldSpaceRimPower);
					}
					((MaterialPropertyBlock)(block)).SetFloat((worldSpaceRimPower), (num4));
					int worldSpaceRimOffset = CharMatId.WorldSpaceRimOffset;
					float num5;
					if ((faceRimLightIndependentParameter & FaceRimLightIndependentParameter.WorldSpaceRimOffset) != 0)
					{
						num5 = FaceWorldSpaceRimOffset;
					}
					else
					{
						num5 = (((rimLightIndependentParameter & RimLightIndependentParameter.WorldSpaceRimOffset) != 0) ? HairWorldSpaceRimOffset : WorldSpaceRimOffset);
					}
					((MaterialPropertyBlock)(block)).SetFloat((worldSpaceRimOffset), (num5));
				}
			}
			if (type != MaterialType.Face)
			{
				((MaterialPropertyBlock)(block)).SetFloat((CharMatId.SelfShadowInt), (FullDisableSelfShadow ? 0f : SelfShadow));
			}
		}

		private unsafe void SetRimLightColor(MaterialPropertyBlock block, MaterialType type, Color rimColor)
		{
			if (rimLightingMode == RimLightingMode.Story && UseRimTintColor)
			{
				Color color = (CharMaterialController.IsHairMaterialType((CharMaterialController.MaterialType)((int)type)) ? RimHairTintColor : RimBodyTintColor);
				if (QualitySettings.activeColorSpace == ColorSpace.Linear)
				{
					Color color2 = (((Color*)((nint)(&rimColor)))->linear) * (((Color*)((nint)(&color)))->linear);
					color2.a = rimColor.a;
					((MaterialPropertyBlock)(block)).SetVector((CharMatId.RimLightColor), ((Vector4)(color2)));
					return;
				}
				rimColor.r *= color.r;
				rimColor.g *= color.g;
				rimColor.b *= color.b;
			}
			((MaterialPropertyBlock)(block)).SetColor((CharMatId.RimLightColor), (rimColor));
		}

		private int HashMotionInputs()
		{
			int num = CharMaterialController.Mix((17), ((IsLightFollowCam ? ((byte)1) : ((byte)0))) != 0);
			num = CharMaterialController.Mix((num), ((IsLightFollowCamera ? ((byte)1) : ((byte)0))) != 0);
			num = CharMaterialController.Mix((num), ((FollowCameraFullRotation ? ((byte)1) : ((byte)0))) != 0);
			num = CharMaterialController.Mix((num), ((UseFixSDF ? ((byte)1) : ((byte)0))) != 0);
			num = CharMaterialController.Mix((num), (effectiveFollowCameraYaw));
			if (IsLightFollowCamera && FollowCameraFullRotation)
			{
				num = CharMaterialController.Mix((num), (followCameraRotation));
			}
			num = CharMaterialController.Mix((num), (hairShadowCrossFadeSnapshot));
			num = CharMaterialController.Mix((num), (hairShadowDirectionBiasSnapshot));
			num = CharMaterialController.Mix((num), (hairShadowDirectionControlSnapshot));
			num = CharMaterialController.Mix((num), ((faceSDFLightActive ? ((byte)1) : ((byte)0))) != 0);
			if (faceSDFLightActive)
			{
				num = CharMaterialController.Mix((num), (faceSDFLightDirSnapshot));
			}
			CharMaterialController charMaterialController = ((CharMaterialController)(this)).LightFrameController;
			if ((UnityEngine.Object)(charMaterialController.Pelvis) != (UnityEngine.Object)(null))
			{
				num = CharMaterialController.Mix((num), (((Transform)(charMaterialController.Pelvis)).eulerAngles));
			}
			if ((UnityEngine.Object)(charMaterialController.Parent) != (UnityEngine.Object)(null))
			{
				num = CharMaterialController.Mix((num), (((Transform)(charMaterialController.Parent)).eulerAngles));
			}
			if ((UnityEngine.Object)(HeadRoot) != (UnityEngine.Object)(null))
			{
				num = CharMaterialController.Mix((num), (((Transform)(HeadRoot)).eulerAngles));
			}
			return num;
		}

		private int HashRendererSlots()
		{
			int num = CharacterRenderers.Length;
			for (int i = 0; i < CharacterRenderers.Length; i++)
			{
				CharacterRendererData characterRendererData = CharacterRenderers[i];
				Renderer renderer = characterRendererData.renderer;
				num = CharMaterialController.Mix((num), ((int)characterRendererData.materialType));
				num = CharMaterialController.Mix((num), ((characterRendererData.isMeshFlag ? ((byte)1) : ((byte)0))) != 0);
				num = CharMaterialController.Mix((num), ((characterRendererData.ignoreLocalOverlayColor ? ((byte)1) : ((byte)0))) != 0);
				if (!(UnityEngine.Object)(renderer) == (UnityEngine.Object)(null))
				{
					num = CharMaterialController.MixObject((num), (UnityEngine.Object)(renderer));
					num = CharMaterialController.Mix((num), ((((Renderer)(renderer)).enabled ? ((byte)1) : ((byte)0))) != 0);
					num = CharMaterialController.Mix((num), ((((GameObject)(((UnityEngine.Component)(renderer)).gameObject)).activeInHierarchy ? ((byte)1) : ((byte)0))) != 0);
					num = CharMaterialController.MixObject((num), (UnityEngine.Object)(((Renderer)(renderer)).sharedMaterial));
				}
			}
			return num;
		}

		private int HashKeywordInputs()
		{
			return CharMaterialController.Mix((CharMaterialController.Mix((CharMaterialController.Mix((CharMaterialController.Mix((CharMaterialController.Mix((CharMaterialController.Mix((CharMaterialController.Mix((CharMaterialController.Mix((CharMaterialController.Mix((CharMaterialController.Mix((CharMaterialController.Mix((17), ((bSplitScreenDissolve ? ((byte)1) : ((byte)0))) != 0)), ((UseDissolveEffect ? ((byte)1) : ((byte)0))) != 0)), ((((CharMaterialController)(this)).IsAnyDissolveMaskEnabled() ? ((byte)1) : ((byte)0))) != 0)), ((UseDitherEffect ? ((byte)1) : ((byte)0))) != 0)), ((UseFlowLightEffect ? ((byte)1) : ((byte)0))) != 0)), ((((CharMaterialController)(this)).IsAnyFlowLightMaskEnabled() ? ((byte)1) : ((byte)0))) != 0)), ((UseFresnelEffect ? ((byte)1) : ((byte)0))) != 0)), ((UseRampColorEffect ? ((byte)1) : ((byte)0))) != 0)), ((EnableMalfunctionPass ? ((byte)1) : ((byte)0))) != 0)), ((int)rimLightingMode))), ((int)hairRimLightParameters));
		}

		private unsafe static int HashShadowColors(int hash, in MatIdShadowColors colors)
		{
			for (int i = 0; i < 5; i++)
			{
				MatIdShadowColorPair matIdShadowColorPair = ((CharMaterialController.MatIdShadowColors*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref colors)))->GetMatId((i));
				CharacterLightColor shallow = matIdShadowColorPair.Shallow;
				CharacterLightColor shadow = matIdShadowColorPair.Shadow;
				hash = CharMaterialController.Mix((hash), ((shallow.isOverride ? ((byte)1) : ((byte)0))) != 0);
				hash = CharMaterialController.Mix((hash), ((shadow.isOverride ? ((byte)1) : ((byte)0))) != 0);
				if (shallow.isOverride)
				{
					hash = CharMaterialController.Mix((hash), (shallow.value));
				}
				if (shadow.isOverride)
				{
					hash = CharMaterialController.Mix((hash), (shadow.value));
				}
			}
			return hash;
		}

		private int HashStableInputs(int keywordHash, int rendererHash, int effectHash, int shadowColorHash)
		{
			int num = CharMaterialController.Mix((CharMaterialController.Mix((CharMaterialController.Mix((17), (keywordHash))), (rendererHash))), (effectHash));
			num = CharMaterialController.Mix((num), ((int)addLightBlendMode));
			num = CharMaterialController.Mix((num), ((disableGlobalLight ? ((byte)1) : ((byte)0))) != 0);
			num = CharMaterialController.Mix((num), ((useMaterialLight ? ((byte)1) : ((byte)0))) != 0);
			num = CharMaterialController.Mix((num), ((DisableSceneShadow ? ((byte)1) : ((byte)0))) != 0);
			num = CharMaterialController.Mix((num), ((EnableSceneShadow_Face ? ((byte)1) : ((byte)0))) != 0);
			num = CharMaterialController.Mix((num), (_colorCardMainlight));
			num = CharMaterialController.Mix((num), (localLightColor));
			num = CharMaterialController.Mix((num), (localShadowColor));
			num = CharMaterialController.Mix((num), (_overlayIgnoreHash));
			num = CharMaterialController.Mix((num), (DiffuseBiasBias));
			num = CharMaterialController.Mix((num), ((UseFixSDF ? ((byte)1) : ((byte)0))) != 0);
			num = CharMaterialController.Mix((num), (FixSDFBias));
			num = CharMaterialController.Mix((num), ((FullDisableSelfShadow ? ((byte)1) : ((byte)0))) != 0);
			num = CharMaterialController.Mix((num), ((albedoSmoothness.isOverride ? ((byte)1) : ((byte)0))) != 0);
			num = CharMaterialController.Mix((num), (albedoSmoothness.value));
			CharacterLightHDRColor characterLightHDRColor = ((CharMaterialController)(this)).EffectiveFaceLight;
			CharacterLightHDRColor characterLightHDRColor2 = ((CharMaterialController)(this)).EffectiveFaceShadow;
			num = CharMaterialController.Mix((num), ((characterLightHDRColor.isOverride ? ((byte)1) : ((byte)0))) != 0);
			num = CharMaterialController.Mix((num), (characterLightHDRColor.value));
			num = CharMaterialController.Mix((num), ((characterLightHDRColor2.isOverride ? ((byte)1) : ((byte)0))) != 0);
			num = CharMaterialController.Mix((num), (characterLightHDRColor2.value));
			num = CharMaterialController.Mix((num), ((UseFaceAlbedoSmoothnessSplit ? ((byte)1) : ((byte)0))) != 0);
			num = CharMaterialController.Mix((num), (FaceAlbedoSmoothness));
			num = CharMaterialController.Mix((num), (_outlineColorOverrideHash));
			num = CharMaterialController.Mix((num), ((DissolveFaceDir ? ((byte)1) : ((byte)0))) != 0);
			num = CharMaterialController.Mix((num), ((UseWeaponMainLightDirSplit ? ((byte)1) : ((byte)0))) != 0);
			num = CharMaterialController.Mix((num), (MainLightDir));
			num = CharMaterialController.Mix((num), (WeaponMainLightDir));
			num = CharMaterialController.Mix((num), ((UseHairMainLightDirSplit ? ((byte)1) : ((byte)0))) != 0);
			num = CharMaterialController.Mix((num), (HairMainLightDir));
			num = CharMaterialController.Mix((num), ((IsLightFollowCam ? ((byte)1) : ((byte)0))) != 0);
			num = CharMaterialController.Mix((num), ((IsLightFollowCamera ? ((byte)1) : ((byte)0))) != 0);
			num = CharMaterialController.Mix((num), ((FollowCameraFullRotation ? ((byte)1) : ((byte)0))) != 0);
			num = ((CharMaterialController)(this)).HashRimAndPartInputs((num));
			return CharMaterialController.Mix((num), (shadowColorHash));
		}

		private int HashRimAndPartInputs(int hash)
		{
			hash = CharMaterialController.Mix((hash), ((EnableFaceViewSpaceRim ? ((byte)1) : ((byte)0))) != 0);
			hash = CharMaterialController.Mix((hash), ((int)faceRimLightParameters));
			hash = CharMaterialController.Mix((hash), (FaceRimlightColor));
			hash = CharMaterialController.Mix((hash), (FaceMixAmount));
			hash = CharMaterialController.Mix((hash), (FaceRimShadowIntensity));
			hash = CharMaterialController.Mix((hash), (FaceRimColorMixAmount));
			hash = CharMaterialController.Mix((hash), ((FaceUseRimDir ? ((byte)1) : ((byte)0))) != 0);
			hash = CharMaterialController.Mix((hash), (FaceRimLightDir));
			hash = CharMaterialController.Mix((hash), (FaceWorldSpaceRimPower));
			hash = CharMaterialController.Mix((hash), (FaceWorldSpaceRimOffset));
			hash = CharMaterialController.Mix((hash), ((int)hairRimLightParameters));
			hash = CharMaterialController.Mix((hash), ((int)rimLightingMode));
			if (((CharMaterialController)(this)).IsBattleRim())
			{
				hash = CharMaterialController.Mix((hash), (BattleRimLitColor));
				hash = CharMaterialController.Mix((hash), (BattleRimLitRange));
				hash = CharMaterialController.Mix((hash), (BattleRimShadowColor));
				hash = CharMaterialController.Mix((hash), (BattleRimShadowRange));
				hash = CharMaterialController.Mix((hash), (BattleRimSplitRange));
				BattleRimLightIndependentParameter battleRimLightIndependentParameter = hairBattleRimLightParameters;
				if (battleRimLightIndependentParameter != BattleRimLightIndependentParameter.None)
				{
					hash = CharMaterialController.Mix((hash), ((int)battleRimLightIndependentParameter));
					if ((battleRimLightIndependentParameter & BattleRimLightIndependentParameter.MixAmount) != 0)
					{
						hash = CharMaterialController.Mix((hash), (HairMixAmount));
					}
					if ((battleRimLightIndependentParameter & BattleRimLightIndependentParameter.RimShadowIntensity) != 0)
					{
						hash = CharMaterialController.Mix((hash), (HairRimShadowIntensity));
					}
					if ((battleRimLightIndependentParameter & BattleRimLightIndependentParameter.UseRimDir) != 0)
					{
						hash = CharMaterialController.Mix((hash), ((HairUseRimDir ? ((byte)1) : ((byte)0))) != 0);
					}
					if ((battleRimLightIndependentParameter & BattleRimLightIndependentParameter.RimLightDir) != 0)
					{
						hash = CharMaterialController.Mix((hash), (HairRimLightDir));
					}
					if ((battleRimLightIndependentParameter & BattleRimLightIndependentParameter.LitColor) != 0)
					{
						hash = CharMaterialController.Mix((hash), (HairBattleRimLitColor));
					}
					if ((battleRimLightIndependentParameter & BattleRimLightIndependentParameter.LitRange) != 0)
					{
						hash = CharMaterialController.Mix((hash), (HairBattleRimLitRange));
					}
					if ((battleRimLightIndependentParameter & BattleRimLightIndependentParameter.ShadowColor) != 0)
					{
						hash = CharMaterialController.Mix((hash), (HairBattleRimShadowColor));
					}
					if ((battleRimLightIndependentParameter & BattleRimLightIndependentParameter.ShadowRange) != 0)
					{
						hash = CharMaterialController.Mix((hash), (HairBattleRimShadowRange));
					}
					if ((battleRimLightIndependentParameter & BattleRimLightIndependentParameter.SplitRange) != 0)
					{
						hash = CharMaterialController.Mix((hash), (HairBattleRimSplitRange));
					}
				}
			}
			else
			{
				hash = CharMaterialController.Mix((hash), (HairMixAmount));
				hash = CharMaterialController.Mix((hash), (HairRimShadowIntensity));
				hash = CharMaterialController.Mix((hash), ((HairUseRimDir ? ((byte)1) : ((byte)0))) != 0);
				hash = CharMaterialController.Mix((hash), (HairRimLightDir));
			}
			hash = CharMaterialController.Mix((hash), (RimlightColor));
			hash = CharMaterialController.Mix((hash), (HairRimlightColor));
			hash = CharMaterialController.Mix((hash), ((UseRimTintColor ? ((byte)1) : ((byte)0))) != 0);
			hash = CharMaterialController.Mix((hash), (RimBodyTintColor));
			hash = CharMaterialController.Mix((hash), (RimHairTintColor));
			hash = CharMaterialController.Mix((hash), (RimColorMixAmount));
			hash = CharMaterialController.Mix((hash), (HairRimColorMixAmount));
			hash = CharMaterialController.Mix((hash), (MixAmount));
			hash = CharMaterialController.Mix((hash), (RimShadowIntensity));
			hash = CharMaterialController.Mix((hash), (ScreenSpaceRimIntensity));
			hash = CharMaterialController.Mix((hash), (ScreenSpaceRimColor));
			hash = CharMaterialController.Mix((hash), ((ScreenSpaceUseRimDir ? ((byte)1) : ((byte)0))) != 0);
			hash = CharMaterialController.Mix((hash), (ScreenSpaceRimLightDir));
			hash = CharMaterialController.Mix((hash), ((ScreenSpaceRimBacklightOnly ? ((byte)1) : ((byte)0))) != 0);
			hash = CharMaterialController.Mix((hash), (ScreenSpaceRimBacklightSoftness));
			hash = CharMaterialController.Mix((hash), (RimWidth));
			hash = CharMaterialController.Mix((hash), (HairRimWidth));
			hash = CharMaterialController.Mix((hash), (RimThreshold));
			hash = CharMaterialController.Mix((hash), (HairRimThreshold));
			hash = CharMaterialController.Mix((hash), (RimLightDir));
			hash = CharMaterialController.Mix((hash), ((UseRimDir ? ((byte)1) : ((byte)0))) != 0);
			hash = CharMaterialController.Mix((hash), ((UseRimTextureMask ? ((byte)1) : ((byte)0))) != 0);
			hash = CharMaterialController.Mix((hash), (WorldSpaceRimPower));
			hash = CharMaterialController.Mix((hash), (HairWorldSpaceRimPower));
			hash = CharMaterialController.Mix((hash), (WorldSpaceRimOffset));
			hash = CharMaterialController.Mix((hash), (HairWorldSpaceRimOffset));
			hash = CharMaterialController.Mix((hash), (SelfShadow));
			hash = CharMaterialController.Mix((hash), ((isControlEyeColor ? ((byte)1) : ((byte)0))) != 0);
			hash = CharMaterialController.Mix((hash), (EyeLightAmount));
			hash = CharMaterialController.Mix((hash), (EyeShadowLightAmount));
			hash = CharMaterialController.Mix((hash), (EyeColor));
			hash = CharMaterialController.Mix((hash), (EyeShadowColor));
			hash = CharMaterialController.Mix((hash), (FringeShadowColor));
			hash = CharMaterialController.Mix((hash), ((isControlFringeShadowColor ? ((byte)1) : ((byte)0))) != 0);
			hash = CharMaterialController.Mix((hash), ((Use360SDF ? ((byte)1) : ((byte)0))) != 0);
			hash = CharMaterialController.Mix((hash), ((int)LockFaceShadowSide));
			hash = CharMaterialController.Mix((hash), ((FixFace ? ((byte)1) : ((byte)0))) != 0);
			hash = CharMaterialController.Mix((hash), ((isControlFringeShadowOffset ? ((byte)1) : ((byte)0))) != 0);
			hash = CharMaterialController.Mix((hash), (ScreenOffsetScaleX));
			hash = CharMaterialController.Mix((hash), (ScreenOffsetScaleY));
			hash = CharMaterialController.Mix((hash), ((isControlGlassCol ? ((byte)1) : ((byte)0))) != 0);
			hash = CharMaterialController.Mix((hash), (GlassColor));
			return hash;
		}

		private int HashEffectInputs()
		{
			int num = 17;
			num = ((CharMaterialController)(this)).HashDissolveInputs((num));
			num = ((CharMaterialController)(this)).HashFlowAndRampInputs((num));
			num = ((CharMaterialController)(this)).HashAuraInputs((num));
			num = ((CharMaterialController)(this)).HashDisturbInputs((num));
			return ((CharMaterialController)(this)).HashOverrideInputs((num));
		}

		private int HashDisturbInputs(int hash)
		{
			hash = CharMaterialController.Mix((hash), ((UseDisturb ? ((byte)1) : ((byte)0))) != 0);
			hash = CharMaterialController.Mix((hash), ((DisturbOnlyUseAdvance ? ((byte)1) : ((byte)0))) != 0);
			hash = CharMaterialController.Mix((hash), (Texture)(DisturbNoiseTex));
			hash = CharMaterialController.Mix((hash), (DisturbInt));
			hash = CharMaterialController.Mix((hash), (DisturbSpeed));
			hash = CharMaterialController.Mix((hash), (DisturbColor1));
			hash = CharMaterialController.Mix((hash), (DisturbColor2));
			hash = CharMaterialController.Mix((hash), (DisturbNoiseRScaleAndSpeed));
			hash = CharMaterialController.Mix((hash), (DisturbNoiseBScaleAndSpeed));
			hash = CharMaterialController.Mix((hash), (DisturbNoiseAScaleAndSpeed));
			return CharMaterialController.Mix((hash), (DisturbNoiseIntensity));
		}

		private int HashDissolveInputs(int hash)
		{
			hash = CharMaterialController.Mix((hash), ((UseDissolveEffect ? ((byte)1) : ((byte)0))) != 0);
			hash = CharMaterialController.Mix((hash), ((DissolveOnlyUseAdvance ? ((byte)1) : ((byte)0))) != 0);
			hash = CharMaterialController.Mix((hash), (Texture)(DissolveTex));
			hash = CharMaterialController.Mix((hash), (DissolveTexScaleOffset));
			hash = CharMaterialController.Mix((hash), (DissolveTexTransform));
			hash = CharMaterialController.Mix((hash), ((int)DissolveUV));
			hash = CharMaterialController.Mix((hash), ((int)DissolveTexRGBChannel));
			hash = CharMaterialController.Mix((hash), ((int)DissolveTexWrapMode));
			hash = CharMaterialController.Mix((hash), ((int)DissolveTexUvMode));
			hash = CharMaterialController.Mix((hash), ((int)DissolveTexWorld));
			hash = CharMaterialController.Mix((hash), ((EnableDissolveMask ? ((byte)1) : ((byte)0))) != 0);
			hash = CharMaterialController.Mix((hash), (Texture)(DissolveMask));
			hash = CharMaterialController.Mix((hash), (DissolveMaskScaleOffset));
			hash = CharMaterialController.Mix((hash), (DissolveMaskTransform));
			hash = CharMaterialController.Mix((hash), ((int)DissolveMaskUV));
			hash = CharMaterialController.Mix((hash), ((int)DissolveMaskRGBChannel));
			hash = CharMaterialController.Mix((hash), ((int)DissolveMaskWrapMode));
			hash = CharMaterialController.Mix((hash), ((int)DissolveMaskUvMode));
			hash = CharMaterialController.Mix((hash), ((int)DissolveMaskWorld));
			hash = CharMaterialController.Mix((hash), (DissolveMaskBlend));
			hash = CharMaterialController.Mix((hash), (DissolveValue));
			hash = CharMaterialController.Mix((hash), ((EdgeOverrideBase ? ((byte)1) : ((byte)0))) != 0);
			hash = CharMaterialController.Mix((hash), (DissolveRangeCol));
			hash = CharMaterialController.Mix((hash), (DissolveLightWidth));
			hash = CharMaterialController.Mix((hash), (EdgeHardEdge));
			hash = CharMaterialController.Mix((hash), ((UseDitherEffect ? ((byte)1) : ((byte)0))) != 0);
			hash = CharMaterialController.Mix((hash), ((DitherOnlyUseAdvance ? ((byte)1) : ((byte)0))) != 0);
			hash = CharMaterialController.Mix((hash), (DitherScaleOffset));
			hash = CharMaterialController.Mix((hash), (DitherTransform));
			hash = CharMaterialController.Mix((hash), (DitherAlpha));
			hash = CharMaterialController.Mix((hash), ((UseFresnelEffect ? ((byte)1) : ((byte)0))) != 0);
			hash = CharMaterialController.Mix((hash), ((FresnelOnlyUseAdvance ? ((byte)1) : ((byte)0))) != 0);
			hash = CharMaterialController.Mix((hash), (FresnelColor));
			hash = CharMaterialController.Mix((hash), ((FresnelRim ? ((byte)1) : ((byte)0))) != 0);
			hash = CharMaterialController.Mix((hash), (FresnelBlend));
			hash = CharMaterialController.Mix((hash), (FresnelScope));
			hash = CharMaterialController.Mix((hash), (FresnelRimSoft));
			hash = CharMaterialController.Mix((hash), (FresnelReverse));
			return hash;
		}

		private int HashFlowAndRampInputs(int hash)
		{
			hash = CharMaterialController.Mix((hash), ((UseFlowLightEffect ? ((byte)1) : ((byte)0))) != 0);
			hash = CharMaterialController.Mix((hash), ((FlowLightOnlyUseAdvance ? ((byte)1) : ((byte)0))) != 0);
			hash = CharMaterialController.Mix((hash), (FlowLightColor));
			hash = CharMaterialController.Mix((hash), (Texture)(FlowLightTex));
			hash = CharMaterialController.Mix((hash), (FlowLightTexScaleOffset));
			hash = CharMaterialController.Mix((hash), (FlowLightTransform));
			hash = CharMaterialController.Mix((hash), ((int)FlowLightTexUV));
			hash = CharMaterialController.Mix((hash), ((int)FlowLightTexWrapMode));
			hash = CharMaterialController.Mix((hash), ((int)FlowLightRGBChannel));
			hash = CharMaterialController.Mix((hash), ((int)FlowLightUvMode));
			hash = CharMaterialController.Mix((hash), ((int)FlowLightTexWorld));
			hash = CharMaterialController.Mix((hash), ((EnableFlowLightMask ? ((byte)1) : ((byte)0))) != 0);
			hash = CharMaterialController.Mix((hash), (Texture)(FlowLightMask));
			hash = CharMaterialController.Mix((hash), (FlowLightMaskScaleOffset));
			hash = CharMaterialController.Mix((hash), (FlowLightMaskTransform));
			hash = CharMaterialController.Mix((hash), ((int)FlowLightMaskUV));
			hash = CharMaterialController.Mix((hash), ((int)FlowLightMaskWrapMode));
			hash = CharMaterialController.Mix((hash), ((int)FlowLightMaskRGBChannel));
			hash = CharMaterialController.Mix((hash), ((int)FlowLightMaskUvMode));
			hash = CharMaterialController.Mix((hash), ((int)FlowLightMaskWorld));
			hash = CharMaterialController.Mix((hash), (FlowLightStrength));
			hash = CharMaterialController.Mix((hash), (FlowLightMixing));
			hash = CharMaterialController.Mix((hash), (MainColStrength));
			hash = CharMaterialController.Mix((hash), ((UseRampColorEffect ? ((byte)1) : ((byte)0))) != 0);
			hash = CharMaterialController.Mix((hash), ((RampOnlyUseAdvance ? ((byte)1) : ((byte)0))) != 0);
			hash = CharMaterialController.Mix((hash), (Texture)(RampColorTex));
			hash = CharMaterialController.Mix((hash), (RampColorTilingOffset));
			hash = CharMaterialController.Mix((hash), (RampColorTransform));
			hash = CharMaterialController.Mix((hash), ((int)RampColorUV));
			hash = CharMaterialController.Mix((hash), ((int)RampColorWrapMode));
			hash = CharMaterialController.Mix((hash), ((int)RampColorRGBChannel));
			hash = CharMaterialController.Mix((hash), ((int)RampColorUvMode));
			hash = CharMaterialController.Mix((hash), ((int)RampColorWorld));
			hash = CharMaterialController.Mix((hash), ((int)RampIsFor));
			hash = CharMaterialController.Mix((hash), (RampColorStrength));
			hash = CharMaterialController.Mix((hash), (RampCol));
			hash = CharMaterialController.Mix((hash), (RampColorBlend));
			return hash;
		}

		private int HashAuraInputs(int hash)
		{
			hash = CharMaterialController.Mix((hash), ((AuraOutlineOnlyUseAdvance ? ((byte)1) : ((byte)0))) != 0);
			hash = CharMaterialController.Mix((hash), ((((UnityEngine.Object)(charAuraOutlineController) != (UnityEngine.Object)(null) && ((Behaviour)(charAuraOutlineController)).enabled) ? ((byte)1) : ((byte)0))) != 0);
			if ((UnityEngine.Object)(charAuraOutlineController) == (UnityEngine.Object)(null))
			{
				return hash;
			}
			hash = CharMaterialController.Mix((hash), (charAuraOutlineController.auraColor));
			hash = CharMaterialController.Mix((hash), (charAuraOutlineController.outlineWidth));
			hash = CharMaterialController.Mix((hash), (Texture)(charAuraOutlineController.noiseTexture));
			hash = CharMaterialController.Mix((hash), (charAuraOutlineController.maskTiling));
			hash = CharMaterialController.Mix((hash), (charAuraOutlineController.maskOffset));
			hash = CharMaterialController.Mix((hash), (charAuraOutlineController.maskFlowSpeed));
			hash = CharMaterialController.Mix((hash), (charAuraOutlineController.maskRotation));
			hash = CharMaterialController.Mix((hash), (charAuraOutlineController.maskUV));
			hash = CharMaterialController.Mix((hash), (charAuraOutlineController.maskWrapMode));
			hash = CharMaterialController.Mix((hash), (charAuraOutlineController.maskRGBChannel));
			hash = CharMaterialController.Mix((hash), (charAuraOutlineController.maskUvMode));
			hash = CharMaterialController.Mix((hash), (charAuraOutlineController.maskWorld));
			hash = CharMaterialController.Mix((hash), ((charAuraOutlineController.maskInvert ? ((byte)1) : ((byte)0))) != 0);
			return hash;
		}

		private int HashOverrideInputs(int hash)
		{
			hash = CharMaterialController.Mix((hash), ((_overrideBindingsDirty ? ((byte)1) : ((byte)0))) != 0);
			hash = ((CharMaterialController)(this)).HashDissolveOverrides((hash));
			hash = ((CharMaterialController)(this)).HashSimpleOverrides((hash));
			return hash;
		}

		private static int HashTargets(int hash, EffectOverrideGroupBase group)
		{
			List<MaterialType> targetMaterialTypes = group.TargetMaterialTypes;
			if (targetMaterialTypes == null)
			{
				return CharMaterialController.Mix((hash), (0));
			}
			hash = CharMaterialController.Mix((hash), (targetMaterialTypes.Count));
			for (int i = 0; i < targetMaterialTypes.Count; i++)
			{
				hash = CharMaterialController.Mix((hash), ((int)targetMaterialTypes[i]));
			}
			return hash;
		}

		private int HashDissolveOverrides(int hash)
		{
			if (DissolveOverrides == null)
			{
				return CharMaterialController.Mix((hash), (0));
			}
			hash = CharMaterialController.Mix((hash), (DissolveOverrides.Count));
			for (int i = 0; i < DissolveOverrides.Count; i++)
			{
				DissolveEffectOverride dissolveEffectOverride = DissolveOverrides[i];
				hash = CharMaterialController.Mix((hash), (((dissolveEffectOverride != null) ? ((byte)1) : ((byte)0))) != 0);
				if (dissolveEffectOverride != null)
				{
					hash = CharMaterialController.HashTargets((hash), (EffectOverrideGroupBase)(dissolveEffectOverride));
					hash = CharMaterialController.HashDissolveParams((hash), (dissolveEffectOverride.Parameters));
				}
			}
			return hash;
		}

		private static int HashDissolveParams(int hash, DissolveEffectParams p)
		{
			hash = CharMaterialController.Mix((hash), (Texture)(p.DissolveTex));
			hash = CharMaterialController.Mix((hash), (p.DissolveTexScaleOffset));
			hash = CharMaterialController.Mix((hash), (p.DissolveTexTransform));
			hash = CharMaterialController.Mix((hash), ((int)p.DissolveUV));
			hash = CharMaterialController.Mix((hash), ((int)p.DissolveTexWrapMode));
			hash = CharMaterialController.Mix((hash), ((int)p.DissolveTexRGBChannel));
			hash = CharMaterialController.Mix((hash), ((int)p.DissolveTexUvMode));
			hash = CharMaterialController.Mix((hash), ((int)p.DissolveTexWorld));
			hash = CharMaterialController.Mix((hash), (p.DissolveValue));
			hash = CharMaterialController.Mix((hash), ((p.EdgeOverrideBase ? ((byte)1) : ((byte)0))) != 0);
			hash = CharMaterialController.Mix((hash), (p.DissolveRangeCol));
			hash = CharMaterialController.Mix((hash), (p.DissolveLightWidth));
			hash = CharMaterialController.Mix((hash), (p.EdgeHardEdge));
			hash = CharMaterialController.Mix((hash), ((p.EnableDissolveMask ? ((byte)1) : ((byte)0))) != 0);
			if (!p.EnableDissolveMask)
			{
				return hash;
			}
			return CharMaterialController.HashDissolveMask((hash), (p.DissolveMask));
		}

		private static int HashDissolveMask(int hash, DissolveMaskParams mask)
		{
			hash = CharMaterialController.Mix((hash), (Texture)(mask.DissolveMask));
			hash = CharMaterialController.Mix((hash), (mask.DissolveMaskScaleOffset));
			hash = CharMaterialController.Mix((hash), (mask.DissolveMaskTransform));
			hash = CharMaterialController.Mix((hash), ((int)mask.DissolveMaskUV));
			hash = CharMaterialController.Mix((hash), ((int)mask.DissolveMaskRGBChannel));
			hash = CharMaterialController.Mix((hash), ((int)mask.DissolveMaskWrapMode));
			hash = CharMaterialController.Mix((hash), ((int)mask.DissolveMaskUvMode));
			hash = CharMaterialController.Mix((hash), ((int)mask.DissolveMaskWorld));
			return CharMaterialController.Mix((hash), (mask.DissolveMaskBlend));
		}

		private int HashSimpleOverrides(int hash)
		{
			hash = ((CharMaterialController)(this)).HashDitherOverrides((hash));
			hash = ((CharMaterialController)(this)).HashFresnelOverrides((hash));
			hash = ((CharMaterialController)(this)).HashFlowLightOverrides((hash));
			hash = ((CharMaterialController)(this)).HashRampOverrides((hash));
			hash = ((CharMaterialController)(this)).HashAuraOverrides((hash));
			return ((CharMaterialController)(this)).HashDisturbOverrides((hash));
		}

		private int HashDisturbOverrides(int hash)
		{
			if (DisturbOverrides == null)
			{
				return CharMaterialController.Mix((hash), (0));
			}
			hash = CharMaterialController.Mix((hash), (DisturbOverrides.Count));
			for (int i = 0; i < DisturbOverrides.Count; i++)
			{
				DisturbEffectOverride disturbEffectOverride = DisturbOverrides[i];
				hash = CharMaterialController.Mix((hash), (((disturbEffectOverride != null) ? ((byte)1) : ((byte)0))) != 0);
				if (disturbEffectOverride != null)
				{
					hash = CharMaterialController.HashTargets((hash), (EffectOverrideGroupBase)(disturbEffectOverride));
					DisturbEffectParams parameters = disturbEffectOverride.Parameters;
					hash = CharMaterialController.Mix((hash), (Texture)(parameters.DisturbNoiseTex));
					hash = CharMaterialController.Mix((hash), (parameters.DisturbInt));
					hash = CharMaterialController.Mix((hash), (parameters.DisturbSpeed));
					hash = CharMaterialController.Mix((hash), (parameters.DisturbColor1));
					hash = CharMaterialController.Mix((hash), (parameters.DisturbColor2));
					hash = CharMaterialController.Mix((hash), (parameters.DisturbNoiseRScaleAndSpeed));
					hash = CharMaterialController.Mix((hash), (parameters.DisturbNoiseBScaleAndSpeed));
					hash = CharMaterialController.Mix((hash), (parameters.DisturbNoiseAScaleAndSpeed));
					hash = CharMaterialController.Mix((hash), (parameters.DisturbNoiseIntensity));
				}
			}
			return hash;
		}

		private int HashDitherOverrides(int hash)
		{
			if (DitherOverrides == null)
			{
				return CharMaterialController.Mix((hash), (0));
			}
			hash = CharMaterialController.Mix((hash), (DitherOverrides.Count));
			for (int i = 0; i < DitherOverrides.Count; i++)
			{
				DitherEffectOverride ditherEffectOverride = DitherOverrides[i];
				hash = CharMaterialController.Mix((hash), (((ditherEffectOverride != null) ? ((byte)1) : ((byte)0))) != 0);
				if (ditherEffectOverride != null)
				{
					hash = CharMaterialController.HashTargets((hash), (EffectOverrideGroupBase)(ditherEffectOverride));
					DitherEffectParams parameters = ditherEffectOverride.Parameters;
					hash = CharMaterialController.Mix((hash), (parameters.DitherScaleOffset));
					hash = CharMaterialController.Mix((hash), (parameters.DitherTransform));
					hash = CharMaterialController.Mix((hash), (parameters.DitherAlpha));
				}
			}
			return hash;
		}

		private int HashFresnelOverrides(int hash)
		{
			if (FresnelOverrides == null)
			{
				return CharMaterialController.Mix((hash), (0));
			}
			hash = CharMaterialController.Mix((hash), (FresnelOverrides.Count));
			for (int i = 0; i < FresnelOverrides.Count; i++)
			{
				FresnelEffectOverride fresnelEffectOverride = FresnelOverrides[i];
				hash = CharMaterialController.Mix((hash), (((fresnelEffectOverride != null) ? ((byte)1) : ((byte)0))) != 0);
				if (fresnelEffectOverride != null)
				{
					hash = CharMaterialController.HashTargets((hash), (EffectOverrideGroupBase)(fresnelEffectOverride));
					FresnelEffectParams parameters = fresnelEffectOverride.Parameters;
					hash = CharMaterialController.Mix((hash), (parameters.FresnelColor));
					hash = CharMaterialController.Mix((hash), ((parameters.FresnelRim ? ((byte)1) : ((byte)0))) != 0);
					hash = CharMaterialController.Mix((hash), (parameters.FresnelBlend));
					hash = CharMaterialController.Mix((hash), (parameters.FresnelScope));
					hash = CharMaterialController.Mix((hash), (parameters.FresnelRimSoft));
					hash = CharMaterialController.Mix((hash), (parameters.FresnelReverse));
				}
			}
			return hash;
		}

		private int HashFlowLightOverrides(int hash)
		{
			if (FlowLightOverrides == null)
			{
				return CharMaterialController.Mix((hash), (0));
			}
			hash = CharMaterialController.Mix((hash), (FlowLightOverrides.Count));
			for (int i = 0; i < FlowLightOverrides.Count; i++)
			{
				FlowLightEffectOverride flowLightEffectOverride = FlowLightOverrides[i];
				hash = CharMaterialController.Mix((hash), (((flowLightEffectOverride != null) ? ((byte)1) : ((byte)0))) != 0);
				if (flowLightEffectOverride != null)
				{
					hash = CharMaterialController.HashTargets((hash), (EffectOverrideGroupBase)(flowLightEffectOverride));
					hash = CharMaterialController.HashFlowLightParams((hash), (flowLightEffectOverride.Parameters));
				}
			}
			return hash;
		}

		private static int HashFlowLightParams(int hash, FlowLightEffectParams p)
		{
			hash = CharMaterialController.Mix((hash), (p.FlowLightColor));
			hash = CharMaterialController.Mix((hash), (Texture)(p.FlowLightTex));
			hash = CharMaterialController.Mix((hash), (p.FlowLightTexScaleOffset));
			hash = CharMaterialController.Mix((hash), (p.FlowLightTransform));
			hash = CharMaterialController.Mix((hash), ((int)p.FlowLightTexUV));
			hash = CharMaterialController.Mix((hash), ((int)p.FlowLightTexWrapMode));
			hash = CharMaterialController.Mix((hash), ((int)p.FlowLightRGBChannel));
			hash = CharMaterialController.Mix((hash), ((int)p.FlowLightUvMode));
			hash = CharMaterialController.Mix((hash), ((int)p.FlowLightTexWorld));
			hash = CharMaterialController.Mix((hash), (p.FlowLightStrength));
			hash = CharMaterialController.Mix((hash), (p.FlowLightMixing));
			hash = CharMaterialController.Mix((hash), (p.MainColStrength));
			hash = CharMaterialController.Mix((hash), ((p.EnableFlowLightMask ? ((byte)1) : ((byte)0))) != 0);
			if (!p.EnableFlowLightMask)
			{
				return hash;
			}
			return CharMaterialController.HashFlowLightMask((hash), (p.FlowLightMask));
		}

		private static int HashFlowLightMask(int hash, FlowLightMaskParams mask)
		{
			hash = CharMaterialController.Mix((hash), (Texture)(mask.FlowLightMask));
			hash = CharMaterialController.Mix((hash), (mask.FlowLightMaskScaleOffset));
			hash = CharMaterialController.Mix((hash), (mask.FlowLightMaskTransform));
			hash = CharMaterialController.Mix((hash), ((int)mask.FlowLightMaskUV));
			hash = CharMaterialController.Mix((hash), ((int)mask.FlowLightMaskWrapMode));
			hash = CharMaterialController.Mix((hash), ((int)mask.FlowLightMaskRGBChannel));
			hash = CharMaterialController.Mix((hash), ((int)mask.FlowLightMaskUvMode));
			return CharMaterialController.Mix((hash), ((int)mask.FlowLightMaskWorld));
		}

		private int HashRampOverrides(int hash)
		{
			if (RampColorOverrides == null)
			{
				return CharMaterialController.Mix((hash), (0));
			}
			hash = CharMaterialController.Mix((hash), (RampColorOverrides.Count));
			for (int i = 0; i < RampColorOverrides.Count; i++)
			{
				RampColorEffectOverride rampColorEffectOverride = RampColorOverrides[i];
				hash = CharMaterialController.Mix((hash), (((rampColorEffectOverride != null) ? ((byte)1) : ((byte)0))) != 0);
				if (rampColorEffectOverride != null)
				{
					hash = CharMaterialController.HashTargets((hash), (EffectOverrideGroupBase)(rampColorEffectOverride));
					RampColorEffectParams parameters = rampColorEffectOverride.Parameters;
					hash = CharMaterialController.Mix((hash), (Texture)(parameters.RampColorTex));
					hash = CharMaterialController.Mix((hash), (parameters.RampColorTilingOffset));
					hash = CharMaterialController.Mix((hash), (parameters.RampColorTransform));
					hash = CharMaterialController.Mix((hash), ((int)parameters.RampColorUV));
					hash = CharMaterialController.Mix((hash), ((int)parameters.RampColorWrapMode));
					hash = CharMaterialController.Mix((hash), ((int)parameters.RampColorRGBChannel));
					hash = CharMaterialController.Mix((hash), ((int)parameters.RampColorUvMode));
					hash = CharMaterialController.Mix((hash), ((int)parameters.RampColorWorld));
					hash = CharMaterialController.Mix((hash), ((int)parameters.RampIsFor));
					hash = CharMaterialController.Mix((hash), (parameters.RampColorStrength));
					hash = CharMaterialController.Mix((hash), (parameters.RampCol));
					hash = CharMaterialController.Mix((hash), (parameters.RampColorBlend));
				}
			}
			return hash;
		}

		private int HashAuraOverrides(int hash)
		{
			if (AuraOutlineOverrides == null)
			{
				return CharMaterialController.Mix((hash), (0));
			}
			hash = CharMaterialController.Mix((hash), (AuraOutlineOverrides.Count));
			for (int i = 0; i < AuraOutlineOverrides.Count; i++)
			{
				AuraOutlineEffectOverride auraOutlineEffectOverride = AuraOutlineOverrides[i];
				hash = CharMaterialController.Mix((hash), (((auraOutlineEffectOverride != null) ? ((byte)1) : ((byte)0))) != 0);
				if (auraOutlineEffectOverride != null)
				{
					hash = CharMaterialController.HashTargets((hash), (EffectOverrideGroupBase)(auraOutlineEffectOverride));
					AuraOutlineEffectParams parameters = auraOutlineEffectOverride.Parameters;
					hash = CharMaterialController.Mix((hash), (parameters.AuraColor));
					hash = CharMaterialController.Mix((hash), (parameters.OutlineWidth));
					hash = CharMaterialController.Mix((hash), (Texture)(parameters.MaskTex));
					hash = CharMaterialController.Mix((hash), (parameters.MaskTiling));
					hash = CharMaterialController.Mix((hash), (parameters.MaskOffset));
					hash = CharMaterialController.Mix((hash), (parameters.MaskFlowSpeed));
					hash = CharMaterialController.Mix((hash), (parameters.MaskRotation));
					hash = CharMaterialController.Mix((hash), ((int)parameters.MaskUV));
					hash = CharMaterialController.Mix((hash), ((int)parameters.MaskWrapMode));
					hash = CharMaterialController.Mix((hash), ((int)parameters.MaskRGBChannel));
					hash = CharMaterialController.Mix((hash), ((int)parameters.MaskUvMode));
					hash = CharMaterialController.Mix((hash), ((int)parameters.MaskWorld));
					hash = CharMaterialController.Mix((hash), ((parameters.MaskInvert ? ((byte)1) : ((byte)0))) != 0);
				}
			}
			return hash;
		}

		private static int ShaderFeatures(Material material)
		{
			if ((UnityEngine.Object)(((Material)(material)).shader) == (UnityEngine.Object)(null))
			{
				return 0;
			}
			if (s_ShaderFeatures == null)
			{
				s_ShaderFeatures = new Dictionary<int, int>(32);
			}
			int key = ((UnityEngine.Object)(((Material)(material)).shader)).GetInstanceID();
			if (s_ShaderFeatures.TryGetValue(key, out var value))
			{
				return value;
			}
			value = 0;
			if (((Material)(material)).HasProperty((CharMatId.RimLightingMode)))
			{
				value |= 2;
			}
			s_ShaderFeatures[key] = value;
			return value;
		}

		private unsafe static void ApplyKeyword(Material material, int bit, string keyword, bool enabled)
		{
			LocalKeyword localKeyword = default;
			if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(null) && !(UnityEngine.Object)(((Material)(material)).shader) == (UnityEngine.Object)(null) && !CharMaterialController.KeywordUnchanged((Material)(material), (bit), ((enabled ? ((byte)1) : ((byte)0))) != 0) && CharMaterialController.TryGetKeyword((Shader)(((Material)(material)).shader), (bit), (string)(keyword), out *(LocalKeyword*)((UIntPtr)(&localKeyword))))
			{
				((Material)(material)).SetKeyword(in *(LocalKeyword*)((UIntPtr)(&localKeyword)), ((enabled ? ((byte)1) : ((byte)0))) != 0);
				CharMaterialController.StoreKeyword((((UnityEngine.Object)(material)).GetInstanceID()), (((UnityEngine.Object)(((Material)(material)).shader)).GetInstanceID()), (bit), ((enabled ? ((byte)1) : ((byte)0))) != 0);
			}
		}

		private static void ApplyPass(Material material, int bit, string passName, bool enabled)
		{
			if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(null) && !(UnityEngine.Object)(((Material)(material)).shader) == (UnityEngine.Object)(null) && !CharMaterialController.KeywordUnchanged((Material)(material), (bit), ((enabled ? ((byte)1) : ((byte)0))) != 0))
			{
				((Material)(material)).SetShaderPassEnabled((string)(passName), ((enabled ? ((byte)1) : ((byte)0))) != 0);
				CharMaterialController.StoreKeyword((((UnityEngine.Object)(material)).GetInstanceID()), (((UnityEngine.Object)(((Material)(material)).shader)).GetInstanceID()), (bit), ((enabled ? ((byte)1) : ((byte)0))) != 0);
			}
		}

		private void ClearUploadedMaterialKeywords()
		{
			if (s_MatKeywords == null || CharacterRenderers == null)
			{
				return;
			}
			for (int i = 0; i < CharacterRenderers.Length; i++)
			{
				CharacterRendererData characterRendererData = CharacterRenderers[i];
				if (characterRendererData == null || (UnityEngine.Object)(characterRendererData.renderer) == (UnityEngine.Object)(null))
				{
					continue;
				}
				((Renderer)(characterRendererData.renderer)).GetSharedMaterials((List<Material>)(materials));
				for (int j = 0; j < materials.Count; j++)
				{
					Material material = materials[j];
					if ((UnityEngine.Object)(material) != (UnityEngine.Object)(null))
					{
						s_MatKeywords.Remove(((UnityEngine.Object)(material)).GetInstanceID());
					}
				}
			}
		}

		private static bool KeywordUnchanged(Material material, int bit, bool enabled)
		{
			if (s_MatKeywords == null || (UnityEngine.Object)(((Material)(material)).shader) == (UnityEngine.Object)(null) || !s_MatKeywords.TryGetValue(((UnityEngine.Object)(material)).GetInstanceID(), out var value))
			{
				return false;
			}
			if (value.ShaderId != ((UnityEngine.Object)(((Material)(material)).shader)).GetInstanceID())
			{
				return false;
			}
			int num = 1 << bit;
			if ((value.Known & num) != 0)
			{
				return (value.Bits & num) != 0 == enabled;
			}
			return false;
		}

		private static void StoreKeyword(int materialId, int shaderId, int bit, bool enabled)
		{
			if (s_MatKeywords == null)
			{
				s_MatKeywords = new Dictionary<int, KeywordBits>(128);
			}
			s_MatKeywords.TryGetValue(materialId, out var value);
			int num = 1 << bit;
			if (enabled)
			{
				value.Bits |= num;
			}
			else
			{
				value.Bits &= ~num;
			}
			value.Known |= num;
			value.ShaderId = shaderId;
			s_MatKeywords[materialId] = value;
		}

		private unsafe static bool TryGetKeyword(Shader shader, int bit, string keyword, out LocalKeyword localKeyword)
		{
			if (s_ShaderKeywords == null)
			{
				s_ShaderKeywords = new Dictionary<long, CachedKeyword>(64);
			}
			long key = ((long)((UnityEngine.Object)(shader)).GetInstanceID() << 8) | (uint)bit;
			if (!s_ShaderKeywords.TryGetValue(key, out var value))
			{
				LocalKeywordSpace localKeywordSpace = ((Shader)(shader)).keywordSpace;
				LocalKeyword keyword2 = ((LocalKeywordSpace*)((nint)(&localKeywordSpace)))->FindKeyword((string)(keyword));
				value = new CachedKeyword
				{
					Keyword = keyword2,
					Valid = ((LocalKeyword*)((nint)(&keyword2)))->isValid
				};
				s_ShaderKeywords[key] = value;
			}
			localKeyword = value.Keyword;
			return value.Valid;
		}

		private void SetSecondEffectKeywords(Material material)
		{
			CharMaterialController.ApplyKeyword((Material)(material), (5), (string)("_CHAR_DISSOLVE_ON"), ((UseDissolveEffect ? ((byte)1) : ((byte)0))) != 0);
			CharMaterialController.ApplyKeyword((Material)(material), (6), (string)("_CHAR_DITHER_ON"), ((UseDitherEffect ? ((byte)1) : ((byte)0))) != 0);
			CharMaterialController.ApplyKeyword((Material)(material), (7), (string)("_CHAR_FLOWLIGHT_ON"), ((UseFlowLightEffect ? ((byte)1) : ((byte)0))) != 0);
			CharMaterialController.ApplyKeyword((Material)(material), (8), (string)("_CHAR_FRESNEL_ON"), ((UseFresnelEffect ? ((byte)1) : ((byte)0))) != 0);
			CharMaterialController.ApplyKeyword((Material)(material), (9), (string)("_RAMPCOLOR_ON"), ((UseRampColorEffect ? ((byte)1) : ((byte)0))) != 0);
			CharMaterialController.ApplyKeyword((Material)(material), (10), (string)("_CHAR_DISSOLVEMASK_ON"), (((UseDissolveEffect && ((CharMaterialController)(this)).IsAnyDissolveMaskEnabled()) ? ((byte)1) : ((byte)0))) != 0);
			CharMaterialController.ApplyKeyword((Material)(material), (11), (string)("_CHAR_FLOWLIGHTMASK_ON"), (((UseFlowLightEffect && ((CharMaterialController)(this)).IsAnyFlowLightMaskEnabled()) ? ((byte)1) : ((byte)0))) != 0);
			((CharMaterialController)(this)).SetDisturbEffectKeywords((Material)(material));
		}

		private void SetSecondEffectParametersToPropertyBlock(MaterialType? materialType, MaterialPropertyBlock pb)
		{
			((CharMaterialController)(this)).SetDissolveEffectParameters((materialType), (MaterialPropertyBlock)(pb));
			((CharMaterialController)(this)).SetDitherEffectParameters((materialType), (MaterialPropertyBlock)(pb));
			((CharMaterialController)(this)).SetFlowLightEffectParameters((materialType), (MaterialPropertyBlock)(pb));
			((CharMaterialController)(this)).SetFresnelEffectParameters((materialType), (MaterialPropertyBlock)(pb));
			((CharMaterialController)(this)).SetRampColorEffectParameters((materialType), (MaterialPropertyBlock)(pb));
			((CharMaterialController)(this)).SetAuraOutlineEffectParameters((materialType), (MaterialPropertyBlock)(pb));
			((CharMaterialController)(this)).SetDisturbEffectParameters((materialType), (MaterialPropertyBlock)(pb));
		}

		public void DisableAllSecondEffects()
		{
			((CharMaterialController)(this)).ResetDissolve();
			((CharMaterialController)(this)).ResetDither();
			((CharMaterialController)(this)).ResetFlowLight();
			((CharMaterialController)(this)).ResetFresnel();
			((CharMaterialController)(this)).ResetRampColor();
			((CharMaterialController)(this)).ResetDisturb();
			((CharMaterialController)(this)).ResetSilhouette();
			((CharMaterialController)(this)).ResetAuraOutline();
			((CharMaterialController)(this)).SetDynamicSmearEnabled(((0)) != 0);
		}

		public void CleanBlock()
		{
			CharacterRendererData[] characterRenderers = CharacterRenderers;
			for (int i = 0; i < characterRenderers.Length; i++)
			{
				((MaterialPropertyBlock)(characterRenderers[i].propertyBlock)).Clear();
			}
		}

		private DissolveEffectOverride CreateDissolveOverride()
		{
			return new DissolveEffectOverride
			{
				Owner = this,
				Parameters = DissolveEffectParams.CreateDefault()
			};
		}

		private DitherEffectOverride CreateDitherOverride()
		{
			return new DitherEffectOverride
			{
				Owner = this,
				Parameters = DitherEffectParams.CreateDefault()
			};
		}

		private FlowLightEffectOverride CreateFlowLightOverride()
		{
			return new FlowLightEffectOverride
			{
				Owner = this,
				Parameters = FlowLightEffectParams.CreateDefault()
			};
		}

		private FresnelEffectOverride CreateFresnelOverride()
		{
			return new FresnelEffectOverride
			{
				Owner = this,
				Parameters = FresnelEffectParams.CreateDefault()
			};
		}

		private RampColorEffectOverride CreateRampColorOverride()
		{
			return new RampColorEffectOverride
			{
				Owner = this,
				Parameters = RampColorEffectParams.CreateDefault()
			};
		}

		private AuraOutlineEffectOverride CreateAuraOutlineOverride()
		{
			return new AuraOutlineEffectOverride
			{
				Owner = this,
				Parameters = AuraOutlineEffectParams.CreateDefault()
			};
		}

		private DisturbEffectOverride CreateDisturbOverride()
		{
			return new DisturbEffectOverride
			{
				Owner = this,
				Parameters = DisturbEffectParams.CreateDefault()
			};
		}

		public void MarkOverrideBindingsDirty()
		{
			_overrideBindingsDirty = true;
		}

		private void EnsureOverrideOwners()
		{
			((CharMaterialController)(this)).AssignOwners<DissolveEffectOverride>((List<DissolveEffectOverride>)(DissolveOverrides));
			((CharMaterialController)(this)).AssignOwners<DitherEffectOverride>((List<DitherEffectOverride>)(DitherOverrides));
			((CharMaterialController)(this)).AssignOwners<FlowLightEffectOverride>((List<FlowLightEffectOverride>)(FlowLightOverrides));
			((CharMaterialController)(this)).AssignOwners<FresnelEffectOverride>((List<FresnelEffectOverride>)(FresnelOverrides));
			((CharMaterialController)(this)).AssignOwners<RampColorEffectOverride>((List<RampColorEffectOverride>)(RampColorOverrides));
			((CharMaterialController)(this)).AssignOwners<AuraOutlineEffectOverride>((List<AuraOutlineEffectOverride>)(AuraOutlineOverrides));
			((CharMaterialController)(this)).AssignOwners<DisturbEffectOverride>((List<DisturbEffectOverride>)(DisturbOverrides));
		}

		private void AssignOwners<T>(List<T> groups) where T : EffectOverrideGroupBase
		{
			if (groups == null)
			{
				return;
			}
			for (int i = 0; i < groups.Count; i++)
			{
				if (groups[i] != null)
				{
					groups[i].Owner = this;
				}
			}
		}

		private void RebuildOverrideBindings()
		{
			((CharMaterialController)(this)).EnsureOverrideOwners();
			((CharMaterialController)(this)).BuildBinding<DissolveEffectOverride>((List<DissolveEffectOverride>)(DissolveOverrides), (Dictionary<CharMaterialController.MaterialType, DissolveEffectOverride>)(_dissolveBinding));
			((CharMaterialController)(this)).BuildBinding<DitherEffectOverride>((List<DitherEffectOverride>)(DitherOverrides), (Dictionary<CharMaterialController.MaterialType, DitherEffectOverride>)(_ditherBinding));
			((CharMaterialController)(this)).BuildBinding<FlowLightEffectOverride>((List<FlowLightEffectOverride>)(FlowLightOverrides), (Dictionary<CharMaterialController.MaterialType, FlowLightEffectOverride>)(_flowLightBinding));
			((CharMaterialController)(this)).BuildBinding<FresnelEffectOverride>((List<FresnelEffectOverride>)(FresnelOverrides), (Dictionary<CharMaterialController.MaterialType, FresnelEffectOverride>)(_fresnelBinding));
			((CharMaterialController)(this)).BuildBinding<RampColorEffectOverride>((List<RampColorEffectOverride>)(RampColorOverrides), (Dictionary<CharMaterialController.MaterialType, RampColorEffectOverride>)(_rampColorBinding));
			((CharMaterialController)(this)).BuildBinding<AuraOutlineEffectOverride>((List<AuraOutlineEffectOverride>)(AuraOutlineOverrides), (Dictionary<CharMaterialController.MaterialType, AuraOutlineEffectOverride>)(_auraBinding));
			((CharMaterialController)(this)).BuildBinding<DisturbEffectOverride>((List<DisturbEffectOverride>)(DisturbOverrides), (Dictionary<CharMaterialController.MaterialType, DisturbEffectOverride>)(_disturbBinding));
			_overrideBindingsDirty = false;
		}

		private void RebuildOverrideBindingsIfDirty()
		{
			if (_overrideBindingsDirty)
			{
				((CharMaterialController)(this)).RebuildOverrideBindings();
			}
		}

		private void RefreshEffectParams()
		{
			((CharMaterialController)(this)).RebuildOverrideBindingsIfDirty();
			((CharMaterialController)(this)).SyncGlobalParamViews();
		}

		private void BuildBinding<T>(List<T> groups, Dictionary<MaterialType, T> binding) where T : EffectOverrideGroupBase
		{
			binding.Clear();
			if (groups == null)
			{
				return;
			}
			for (int i = 0; i < groups.Count; i++)
			{
				T val = groups[i];
				if (val == null || val.TargetMaterialTypes == null)
				{
					continue;
				}
				for (int j = 0; j < val.TargetMaterialTypes.Count; j++)
				{
					MaterialType key = val.TargetMaterialTypes[j];
					if (!binding.ContainsKey(key))
					{
						binding.Add(key, val);
					}
				}
			}
		}

		private void SyncGlobalParamViews()
		{
			((CharMaterialController)(this)).CollectUsedMaterialTypes();
			_dissolveFinalParams.Clear();
			_ditherFinalParams.Clear();
			_flowLightFinalParams.Clear();
			_fresnelFinalParams.Clear();
			_rampColorFinalParams.Clear();
			_auraFinalParams.Clear();
			for (int i = 0; i < _usedMaterialTypes.Count; i++)
			{
				MaterialType materialType = _usedMaterialTypes[i];
				_dissolveFinalParams[materialType] = ((CharMaterialController)(this)).ResolveDissolveParams((CharMaterialController.MaterialType)((int)materialType));
				_ditherFinalParams[materialType] = ((CharMaterialController)(this)).ResolveDitherParams((CharMaterialController.MaterialType)((int)materialType));
				_flowLightFinalParams[materialType] = ((CharMaterialController)(this)).ResolveFlowLightParams((CharMaterialController.MaterialType)((int)materialType));
				_fresnelFinalParams[materialType] = ((CharMaterialController)(this)).ResolveFresnelParams((CharMaterialController.MaterialType)((int)materialType));
				_rampColorFinalParams[materialType] = ((CharMaterialController)(this)).ResolveRampColorParams((CharMaterialController.MaterialType)((int)materialType));
				_auraFinalParams[materialType] = ((CharMaterialController)(this)).ResolveAuraOutlineParams((CharMaterialController.MaterialType)((int)materialType));
				_disturbFinalParams[materialType] = ((CharMaterialController)(this)).ResolveDisturbParams((CharMaterialController.MaterialType)((int)materialType));
			}
		}

		private void CollectUsedMaterialTypes()
		{
			_usedMaterialTypes.Clear();
			_usedMaterialTypes.Add(MaterialType.None);
			if (CharacterRenderers == null)
			{
				return;
			}
			for (int i = 0; i < CharacterRenderers.Length; i++)
			{
				MaterialType materialType = CharacterRenderers[i].materialType;
				if (materialType != MaterialType.None && !_usedMaterialTypes.Contains(materialType))
				{
					_usedMaterialTypes.Add(materialType);
				}
			}
		}

		private DissolveEffectParams ResolveDissolveParams(MaterialType materialType)
		{
			if (_dissolveBinding.TryGetValue(materialType, out var value) && value != null)
			{
				return value.Parameters;
			}
			return ((CharMaterialController)(this)).BuildGlobalDissolveParams();
		}

		private DitherEffectParams ResolveDitherParams(MaterialType materialType)
		{
			if (_ditherBinding.TryGetValue(materialType, out var value) && value != null)
			{
				return value.Parameters;
			}
			return ((CharMaterialController)(this)).BuildGlobalDitherParams();
		}

		private FlowLightEffectParams ResolveFlowLightParams(MaterialType materialType)
		{
			if (_flowLightBinding.TryGetValue(materialType, out var value) && value != null)
			{
				return value.Parameters;
			}
			return ((CharMaterialController)(this)).BuildGlobalFlowLightParams();
		}

		private FresnelEffectParams ResolveFresnelParams(MaterialType materialType)
		{
			if (_fresnelBinding.TryGetValue(materialType, out var value) && value != null)
			{
				return value.Parameters;
			}
			return ((CharMaterialController)(this)).BuildGlobalFresnelParams();
		}

		private RampColorEffectParams ResolveRampColorParams(MaterialType materialType)
		{
			if (_rampColorBinding.TryGetValue(materialType, out var value) && value != null)
			{
				return value.Parameters;
			}
			return ((CharMaterialController)(this)).BuildGlobalRampColorParams();
		}

		private AuraOutlineEffectParams ResolveAuraOutlineParams(MaterialType materialType)
		{
			if (_auraBinding.TryGetValue(materialType, out var value) && value != null)
			{
				return value.Parameters;
			}
			return ((CharMaterialController)(this)).BuildGlobalAuraOutlineParams();
		}

		private DisturbEffectParams ResolveDisturbParams(MaterialType materialType)
		{
			if (_disturbBinding.TryGetValue(materialType, out var value) && value != null)
			{
				return value.Parameters;
			}
			return ((CharMaterialController)(this)).BuildGlobalDisturbParams();
		}

		private List<KeyValuePair<MaterialType, int>> CollectMaterialTypeCounts()
		{
			((CharMaterialController)(this)).InitCharacterRenderers();
			List<KeyValuePair<MaterialType, int>> list = new List<KeyValuePair<MaterialType, int>>();
			Dictionary<MaterialType, int> dictionary = new Dictionary<MaterialType, int>();
			if (CharacterRenderers == null)
			{
				return list;
			}
			CharacterRendererData[] characterRenderers = CharacterRenderers;
			foreach (CharacterRendererData characterRendererData in characterRenderers)
			{
				Renderer renderer = characterRendererData?.renderer;
				if (!(UnityEngine.Object)(renderer) == (UnityEngine.Object)(null) && ((Renderer)(renderer)).enabled && characterRendererData.materialType != MaterialType.None && (characterRendererData.isMeshFlag || propType == PropType.CharacterProp))
				{
					if (dictionary.TryGetValue(characterRendererData.materialType, out var value))
					{
						list[value] = new KeyValuePair<MaterialType, int>(characterRendererData.materialType, list[value].Value + 1);
						continue;
					}
					dictionary.Add(characterRendererData.materialType, list.Count);
					list.Add(new KeyValuePair<MaterialType, int>(characterRendererData.materialType, 1));
				}
			}
			return list;
		}

		public HashSet<MaterialType> GetAvailableMaterialTypes()
		{
			HashSet<MaterialType> hashSet = new HashSet<MaterialType>();
			foreach (KeyValuePair<MaterialType, int> item in ((CharMaterialController)(this)).CollectMaterialTypeCounts())
			{
				((HashSet<CharMaterialController.MaterialType>)(hashSet)).Add((CharMaterialController.MaterialType)((int)item.Key));
			}
			return hashSet;
		}

		[IteratorStateMachine(typeof(<GetMaterialTypeDropdownFor>d__790))]
		internal IEnumerable<ValueDropdownItem<MaterialType>> GetMaterialTypeDropdownFor()
		{
			//yield-return decompiler failed: Unexpected fault block contents in MoveNext()
			return new <GetMaterialTypeDropdownFor>d__790(-2)
			{
				<>4__this = this
			};
		}

		public DissolveEffectOverride AddDissolveOverride(HashSet<MaterialType> materialTypes)
		{
			if (materialTypes == null || ((HashSet<CharMaterialController.MaterialType>)(materialTypes)).Count == 0)
			{
				UnityEngine.Debug.LogError(("新增效果材质类型列表不能为空"));
				return null;
			}
			DissolveEffectOverride dissolveEffectOverride = new DissolveEffectOverride
			{
				Owner = this,
				Parameters = DissolveEffectParams.CreateDefault()
			};
			dissolveEffectOverride.TargetMaterialTypes.AddRange(materialTypes);
			dissolveEffectOverride.TargetMaterialTypes.Sort();
			DissolveOverrides.Insert(0, dissolveEffectOverride);
			((CharMaterialController)(this)).MarkOverrideBindingsDirty();
			return dissolveEffectOverride;
		}

		public DitherEffectOverride AddDitherOverride(HashSet<MaterialType> materialTypes)
		{
			if (materialTypes == null || ((HashSet<CharMaterialController.MaterialType>)(materialTypes)).Count == 0)
			{
				UnityEngine.Debug.LogError(("新增效果材质类型列表不能为空"));
				return null;
			}
			DitherEffectOverride ditherEffectOverride = new DitherEffectOverride
			{
				Owner = this,
				Parameters = DitherEffectParams.CreateDefault()
			};
			ditherEffectOverride.TargetMaterialTypes.AddRange(materialTypes);
			ditherEffectOverride.TargetMaterialTypes.Sort();
			DitherOverrides.Insert(0, ditherEffectOverride);
			((CharMaterialController)(this)).MarkOverrideBindingsDirty();
			return ditherEffectOverride;
		}

		public FlowLightEffectOverride AddFlowLightOverride(HashSet<MaterialType> materialTypes)
		{
			if (materialTypes == null || ((HashSet<CharMaterialController.MaterialType>)(materialTypes)).Count == 0)
			{
				UnityEngine.Debug.LogError(("新增效果材质类型列表不能为空"));
				return null;
			}
			FlowLightEffectOverride flowLightEffectOverride = new FlowLightEffectOverride
			{
				Owner = this,
				Parameters = FlowLightEffectParams.CreateDefault()
			};
			flowLightEffectOverride.TargetMaterialTypes.AddRange(materialTypes);
			flowLightEffectOverride.TargetMaterialTypes.Sort();
			FlowLightOverrides.Insert(0, flowLightEffectOverride);
			((CharMaterialController)(this)).MarkOverrideBindingsDirty();
			return flowLightEffectOverride;
		}

		public FresnelEffectOverride AddFresnelOverride(HashSet<MaterialType> materialTypes)
		{
			if (materialTypes == null || ((HashSet<CharMaterialController.MaterialType>)(materialTypes)).Count == 0)
			{
				UnityEngine.Debug.LogError(("新增效果材质类型列表不能为空"));
				return null;
			}
			FresnelEffectOverride fresnelEffectOverride = new FresnelEffectOverride
			{
				Owner = this,
				Parameters = FresnelEffectParams.CreateDefault()
			};
			fresnelEffectOverride.TargetMaterialTypes.AddRange(materialTypes);
			fresnelEffectOverride.TargetMaterialTypes.Sort();
			FresnelOverrides.Insert(0, fresnelEffectOverride);
			((CharMaterialController)(this)).MarkOverrideBindingsDirty();
			return fresnelEffectOverride;
		}

		public RampColorEffectOverride AddRampColorOverride(HashSet<MaterialType> materialTypes)
		{
			if (materialTypes == null || ((HashSet<CharMaterialController.MaterialType>)(materialTypes)).Count == 0)
			{
				UnityEngine.Debug.LogError(("新增效果材质类型列表不能为空"));
				return null;
			}
			RampColorEffectOverride rampColorEffectOverride = new RampColorEffectOverride
			{
				Owner = this,
				Parameters = RampColorEffectParams.CreateDefault()
			};
			rampColorEffectOverride.TargetMaterialTypes.AddRange(materialTypes);
			rampColorEffectOverride.TargetMaterialTypes.Sort();
			RampColorOverrides.Insert(0, rampColorEffectOverride);
			((CharMaterialController)(this)).MarkOverrideBindingsDirty();
			return rampColorEffectOverride;
		}

		public AuraOutlineEffectOverride AddAuraOutlineOverride(HashSet<MaterialType> materialTypes)
		{
			if (materialTypes == null || ((HashSet<CharMaterialController.MaterialType>)(materialTypes)).Count == 0)
			{
				UnityEngine.Debug.LogError(("新增效果材质类型列表不能为空"));
				return null;
			}
			AuraOutlineEffectOverride auraOutlineEffectOverride = new AuraOutlineEffectOverride
			{
				Owner = this,
				Parameters = AuraOutlineEffectParams.CreateDefault()
			};
			auraOutlineEffectOverride.TargetMaterialTypes.AddRange(materialTypes);
			auraOutlineEffectOverride.TargetMaterialTypes.Sort();
			AuraOutlineOverrides.Insert(0, auraOutlineEffectOverride);
			((CharMaterialController)(this)).MarkOverrideBindingsDirty();
			return auraOutlineEffectOverride;
		}

		public DisturbEffectOverride AddDisturbOverride(HashSet<MaterialType> materialTypes)
		{
			if (materialTypes == null || ((HashSet<CharMaterialController.MaterialType>)(materialTypes)).Count == 0)
			{
				UnityEngine.Debug.LogError(("新增效果材质类型列表不能为空"));
				return null;
			}
			DisturbEffectOverride disturbEffectOverride = new DisturbEffectOverride
			{
				Owner = this,
				Parameters = DisturbEffectParams.CreateDefault()
			};
			disturbEffectOverride.TargetMaterialTypes.AddRange(materialTypes);
			disturbEffectOverride.TargetMaterialTypes.Sort();
			DisturbOverrides.Insert(0, disturbEffectOverride);
			((CharMaterialController)(this)).MarkOverrideBindingsDirty();
			return disturbEffectOverride;
		}

		public void RemoveOverride(EffectOverrideGroupBase group)
		{
			if (group != null)
			{
				bool flag = false;
				if (group is DissolveEffectOverride item)
				{
					flag = DissolveOverrides.Remove(item);
				}
				else if (group is DitherEffectOverride item2)
				{
					flag = DitherOverrides.Remove(item2);
				}
				else if (group is FlowLightEffectOverride item3)
				{
					flag = FlowLightOverrides.Remove(item3);
				}
				else if (group is FresnelEffectOverride item4)
				{
					flag = FresnelOverrides.Remove(item4);
				}
				else if (group is RampColorEffectOverride item5)
				{
					flag = RampColorOverrides.Remove(item5);
				}
				else if (group is DynamicSmearEffectOverride dynamicSmearEffectOverride)
				{
					flag = ((CharMaterialController)(this)).RemoveDynamicSmearOverride((DynamicSmearEffectOverride)(dynamicSmearEffectOverride));
				}
				else if (group is SilhouetteEffectOverride silhouetteEffectOverride)
				{
					flag = ((CharMaterialController)(this)).RemoveSilhouetteOverride((SilhouetteEffectOverride)(silhouetteEffectOverride));
				}
				else if (group is AuraOutlineEffectOverride item6)
				{
					flag = AuraOutlineOverrides.Remove(item6);
				}
				else if (group is DisturbEffectOverride item7)
				{
					flag = DisturbOverrides.Remove(item7);
				}
				if (flag)
				{
					((CharMaterialController)(this)).MarkOverrideBindingsDirty();
				}
			}
		}

		public void AddTargetMaterialType(EffectOverrideGroupBase group, MaterialType materialType)
		{
			if (group != null && !group.TargetMaterialTypes.Contains(materialType))
			{
				group.TargetMaterialTypes.Add(materialType);
				group.TargetMaterialTypes.Sort();
				((CharMaterialController)(this)).MarkOverrideBindingsDirty();
			}
		}

		public void RemoveTargetMaterialType(EffectOverrideGroupBase group, MaterialType materialType)
		{
			if (group != null && group.TargetMaterialTypes.Remove(materialType))
			{
				((CharMaterialController)(this)).MarkOverrideBindingsDirty();
			}
		}

		public void SetTargetMaterialTypes(EffectOverrideGroupBase group, HashSet<MaterialType> materialTypes)
		{
			if (group != null)
			{
				if (materialTypes == null)
				{
					throw new System.ArgumentNullException("materialTypes");
				}
				if (!((HashSet<CharMaterialController.MaterialType>)(materialTypes)).SetEquals((IEnumerable<CharMaterialController.MaterialType>)(group.TargetMaterialTypes)))
				{
					group.TargetMaterialTypes.Clear();
					group.TargetMaterialTypes.AddRange(materialTypes);
					group.TargetMaterialTypes.Sort();
					((CharMaterialController)(this)).MarkOverrideBindingsDirty();
				}
			}
		}

		public void ApplyGlobalAuraOutlineParams(AuraOutlineEffectParams parameters)
		{
			if (!(UnityEngine.Object)(charAuraOutlineController) == (UnityEngine.Object)(null))
			{
				charAuraOutlineController.auraColor = parameters.AuraColor;
				charAuraOutlineController.outlineWidth = parameters.OutlineWidth;
				charAuraOutlineController.noiseTexture = parameters.MaskTex;
				charAuraOutlineController.maskTiling = parameters.MaskTiling;
				charAuraOutlineController.maskOffset = parameters.MaskOffset;
				charAuraOutlineController.maskFlowSpeed = parameters.MaskFlowSpeed;
				charAuraOutlineController.maskRotation = parameters.MaskRotation;
				charAuraOutlineController.maskUV = (int)parameters.MaskUV;
				charAuraOutlineController.maskWrapMode = (int)parameters.MaskWrapMode;
				charAuraOutlineController.maskRGBChannel = (int)parameters.MaskRGBChannel;
				charAuraOutlineController.maskUvMode = (int)parameters.MaskUvMode;
				charAuraOutlineController.maskWorld = (int)parameters.MaskWorld;
				charAuraOutlineController.maskInvert = parameters.MaskInvert;
			}
		}

		public void ResetAuraOutline()
		{
			if ((UnityEngine.Object)(charAuraOutlineController) != (UnityEngine.Object)(null))
			{
				((Behaviour)(charAuraOutlineController)).enabled = ((0)) != 0;
			}
			((CharMaterialController)(this)).ApplyGlobalAuraOutlineParams((AuraOutlineEffectParams.CreateDefault()));
		}

		public AuraOutlineEffectParams BuildGlobalAuraOutlineParams()
		{
			if ((UnityEngine.Object)(charAuraOutlineController) != (UnityEngine.Object)(null))
			{
				return new AuraOutlineEffectParams
				{
					AuraColor = charAuraOutlineController.auraColor,
					OutlineWidth = charAuraOutlineController.outlineWidth,
					MaskTex = charAuraOutlineController.noiseTexture,
					MaskTiling = charAuraOutlineController.maskTiling,
					MaskOffset = charAuraOutlineController.maskOffset,
					MaskFlowSpeed = charAuraOutlineController.maskFlowSpeed,
					MaskRotation = charAuraOutlineController.maskRotation,
					MaskUV = (UVChannel)charAuraOutlineController.maskUV,
					MaskWrapMode = (EffectWrapMode)charAuraOutlineController.maskWrapMode,
					MaskRGBChannel = (RGBAChannel)charAuraOutlineController.maskRGBChannel,
					MaskUvMode = (EffectUVSampleMode)charAuraOutlineController.maskUvMode,
					MaskWorld = (WorldAxis)charAuraOutlineController.maskWorld,
					MaskInvert = charAuraOutlineController.maskInvert
				};
			}
			return AuraOutlineEffectParams.CreateDefault();
		}

		private void SetAuraOutlineEffectParameters(MaterialType? materialType, MaterialPropertyBlock pb)
		{
			bool flag = (UnityEngine.Object)(charAuraOutlineController) != (UnityEngine.Object)(null) && ((Behaviour)(charAuraOutlineController)).enabled && (!AuraOutlineOnlyUseAdvance || (materialType.HasValue && _auraBinding.ContainsKey(materialType.Value)));
			AuraOutlineEffectParams auraOutlineEffectParams = (_auraFinalParams.TryGetValue(materialType ?? MaterialType.None, out var value) ? value : default(AuraOutlineEffectParams));
			((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.AuraOutlineWidth), (flag ? auraOutlineEffectParams.OutlineWidth : 0f));
			if (flag)
			{
				((MaterialPropertyBlock)(pb)).SetColor((CharMatId.AuraColor), (auraOutlineEffectParams.AuraColor));
				((MaterialPropertyBlock)(pb)).SetTexture((CharMatId.AuraMaskTex), (Texture)((UnityEngine.Object)(auraOutlineEffectParams.MaskTex) ? auraOutlineEffectParams.MaskTex : Texture2D.whiteTexture));
				((MaterialPropertyBlock)(pb)).SetVector((CharMatId.AuraMaskST), (new Vector4(auraOutlineEffectParams.MaskTiling.x, auraOutlineEffectParams.MaskTiling.y, auraOutlineEffectParams.MaskOffset.x, auraOutlineEffectParams.MaskOffset.y)));
				float num = auraOutlineEffectParams.MaskRotation * (MathF.PI / 180f);
				((MaterialPropertyBlock)(pb)).SetVector((CharMatId.AuraMaskTransform), (new Vector4(auraOutlineEffectParams.MaskFlowSpeed.x, auraOutlineEffectParams.MaskFlowSpeed.y, Mathf.Cos((num)), Mathf.Sin((num)))));
				((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.AuraMaskUV), ((float)auraOutlineEffectParams.MaskUV));
				((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.AuraMaskUvMode), ((float)auraOutlineEffectParams.MaskUvMode));
				((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.AuraMaskWorld), ((float)auraOutlineEffectParams.MaskWorld));
				((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.AuraMaskChannel), ((float)auraOutlineEffectParams.MaskRGBChannel + 2f));
				((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.AuraMaskWrapMode), ((float)auraOutlineEffectParams.MaskWrapMode));
				((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.AuraMaskInvert), (auraOutlineEffectParams.MaskInvert ? 1f : 0f));
			}
		}

		public void ApplyGlobalDissolveParams(DissolveEffectParams parameters)
		{
			DissolveTex = parameters.DissolveTex;
			DissolveTexScaleOffset = parameters.DissolveTexScaleOffset;
			DissolveTexTransform = parameters.DissolveTexTransform;
			DissolveUV = parameters.DissolveUV;
			DissolveTexRGBChannel = parameters.DissolveTexRGBChannel;
			DissolveTexWrapMode = parameters.DissolveTexWrapMode;
			DissolveTexUvMode = parameters.DissolveTexUvMode;
			DissolveTexWorld = parameters.DissolveTexWorld;
			EnableDissolveMask = parameters.EnableDissolveMask;
			DissolveMask = parameters.DissolveMask.DissolveMask;
			DissolveMaskScaleOffset = parameters.DissolveMask.DissolveMaskScaleOffset;
			DissolveMaskTransform = parameters.DissolveMask.DissolveMaskTransform;
			DissolveMaskUV = parameters.DissolveMask.DissolveMaskUV;
			DissolveMaskRGBChannel = parameters.DissolveMask.DissolveMaskRGBChannel;
			DissolveMaskWrapMode = parameters.DissolveMask.DissolveMaskWrapMode;
			DissolveMaskUvMode = parameters.DissolveMask.DissolveMaskUvMode;
			DissolveMaskWorld = parameters.DissolveMask.DissolveMaskWorld;
			DissolveMaskBlend = parameters.DissolveMask.DissolveMaskBlend;
			DissolveValue = parameters.DissolveValue;
			EdgeOverrideBase = parameters.EdgeOverrideBase;
			DissolveRangeCol = parameters.DissolveRangeCol;
			DissolveLightWidth = parameters.DissolveLightWidth;
			EdgeHardEdge = parameters.EdgeHardEdge;
		}

		public void ResetDissolve()
		{
			UseDissolveEffect = false;
			((CharMaterialController)(this)).ApplyGlobalDissolveParams((DissolveEffectParams.CreateDefault()));
		}

		public DissolveEffectParams BuildGlobalDissolveParams()
		{
			return new DissolveEffectParams
			{
				DissolveTex = DissolveTex,
				DissolveTexScaleOffset = DissolveTexScaleOffset,
				DissolveTexTransform = DissolveTexTransform,
				DissolveUV = DissolveUV,
				DissolveTexRGBChannel = DissolveTexRGBChannel,
				DissolveTexWrapMode = DissolveTexWrapMode,
				DissolveTexUvMode = DissolveTexUvMode,
				DissolveTexWorld = DissolveTexWorld,
				EnableDissolveMask = EnableDissolveMask,
				DissolveMask = new DissolveMaskParams
				{
					DissolveMask = DissolveMask,
					DissolveMaskScaleOffset = DissolveMaskScaleOffset,
					DissolveMaskTransform = DissolveMaskTransform,
					DissolveMaskUV = DissolveMaskUV,
					DissolveMaskRGBChannel = DissolveMaskRGBChannel,
					DissolveMaskWrapMode = DissolveMaskWrapMode,
					DissolveMaskUvMode = DissolveMaskUvMode,
					DissolveMaskWorld = DissolveMaskWorld,
					DissolveMaskBlend = DissolveMaskBlend
				},
				DissolveValue = DissolveValue,
				EdgeOverrideBase = EdgeOverrideBase,
				DissolveRangeCol = DissolveRangeCol,
				DissolveLightWidth = DissolveLightWidth,
				EdgeHardEdge = EdgeHardEdge
			};
		}

		private unsafe void SetDissolveEffectParameters(MaterialType? materialType, MaterialPropertyBlock pb)
		{
			if (!UseDissolveEffect)
			{
				return;
			}
			bool flag = !DissolveOnlyUseAdvance || (materialType.HasValue && _dissolveBinding.ContainsKey(materialType.Value));
			((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.DissolveEnabled), (flag ? 1 : 0));
			if (flag)
			{
				DissolveEffectParams dissolveEffectParams = (_dissolveFinalParams.TryGetValue(materialType ?? MaterialType.None, out var value) ? value : default(DissolveEffectParams));
				((MaterialPropertyBlock)(pb)).SetTexture((CharMatId.DissolveTex), (Texture)((UnityEngine.Object)(dissolveEffectParams.DissolveTex) ? dissolveEffectParams.DissolveTex : Texture2D.whiteTexture));
				((MaterialPropertyBlock)(pb)).SetVector((CharMatId.DissolveTexST), (dissolveEffectParams.DissolveTexScaleOffset));
				((MaterialPropertyBlock)(pb)).SetVector((CharMatId.DissolveTexTransform), (((TexTransformData*)((nint)(&dissolveEffectParams.DissolveTexTransform)))->ToVector4()));
				((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.DissolveUV), ((float)dissolveEffectParams.DissolveUV));
				((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.DissolveTexWrapMode), ((float)dissolveEffectParams.DissolveTexWrapMode));
				((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.DissolveTexRGBChannel), ((float)dissolveEffectParams.DissolveTexRGBChannel));
				((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.DissolveTexUvMode), ((float)dissolveEffectParams.DissolveTexUvMode));
				((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.DissolveTexWorld), ((float)dissolveEffectParams.DissolveTexWorld));
				((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.DissolveValue), (dissolveEffectParams.DissolveValue));
				((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.EdgeOverrideBase), (dissolveEffectParams.EdgeOverrideBase ? 1 : 0));
				((MaterialPropertyBlock)(pb)).SetColor((CharMatId.DissolveRangeCol), (dissolveEffectParams.DissolveRangeCol));
				((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.DissolveLightWidth), (dissolveEffectParams.DissolveLightWidth));
				((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.EdgeHardEdge), (dissolveEffectParams.EdgeHardEdge));
				if (dissolveEffectParams.EnableDissolveMask)
				{
					((MaterialPropertyBlock)(pb)).SetTexture((CharMatId.DissolveMask), (Texture)((UnityEngine.Object)(dissolveEffectParams.DissolveMask.DissolveMask) ? dissolveEffectParams.DissolveMask.DissolveMask : Texture2D.whiteTexture));
					((MaterialPropertyBlock)(pb)).SetVector((CharMatId.DissolveMaskST), (dissolveEffectParams.DissolveMask.DissolveMaskScaleOffset));
					((MaterialPropertyBlock)(pb)).SetVector((CharMatId.DissolveMaskTransform), (((TexTransformData*)((nint)(&dissolveEffectParams.DissolveMask.DissolveMaskTransform)))->ToVector4()));
					((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.DissolveMaskUV), ((float)dissolveEffectParams.DissolveMask.DissolveMaskUV));
					((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.DissolveMaskRGBChannel), ((float)dissolveEffectParams.DissolveMask.DissolveMaskRGBChannel));
					((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.DissolveMaskUvMode), ((float)dissolveEffectParams.DissolveMask.DissolveMaskUvMode));
					((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.DissolveMaskWorld), ((float)dissolveEffectParams.DissolveMask.DissolveMaskWorld));
					((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.DissolveMaskWrapMode), ((float)dissolveEffectParams.DissolveMask.DissolveMaskWrapMode));
					((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.DissolveMaskBlend), (dissolveEffectParams.DissolveMask.DissolveMaskBlend));
				}
			}
		}

		private bool IsAnyDissolveMaskEnabled()
		{
			if (EnableDissolveMask)
			{
				return true;
			}
			for (int i = 0; i < DissolveOverrides.Count; i++)
			{
				if (DissolveOverrides[i] != null && DissolveOverrides[i].Parameters.EnableDissolveMask)
				{
					return true;
				}
			}
			return false;
		}

		public void ApplyGlobalDisturbParams(DisturbEffectParams parameters)
		{
			DisturbNoiseTex = parameters.DisturbNoiseTex;
			DisturbInt = parameters.DisturbInt;
			DisturbSpeed = parameters.DisturbSpeed;
			DisturbColor1 = parameters.DisturbColor1;
			DisturbColor2 = parameters.DisturbColor2;
			DisturbNoiseRScaleAndSpeed = parameters.DisturbNoiseRScaleAndSpeed;
			DisturbNoiseBScaleAndSpeed = parameters.DisturbNoiseBScaleAndSpeed;
			DisturbNoiseAScaleAndSpeed = parameters.DisturbNoiseAScaleAndSpeed;
			DisturbNoiseIntensity = parameters.DisturbNoiseIntensity;
		}

		public void ResetDisturb()
		{
			UseDisturb = false;
			((CharMaterialController)(this)).ApplyGlobalDisturbParams((DisturbEffectParams.CreateDefault()));
		}

		public DisturbEffectParams BuildGlobalDisturbParams()
		{
			return new DisturbEffectParams
			{
				DisturbNoiseTex = DisturbNoiseTex,
				DisturbInt = DisturbInt,
				DisturbSpeed = DisturbSpeed,
				DisturbColor1 = DisturbColor1,
				DisturbColor2 = DisturbColor2,
				DisturbNoiseRScaleAndSpeed = DisturbNoiseRScaleAndSpeed,
				DisturbNoiseBScaleAndSpeed = DisturbNoiseBScaleAndSpeed,
				DisturbNoiseAScaleAndSpeed = DisturbNoiseAScaleAndSpeed,
				DisturbNoiseIntensity = DisturbNoiseIntensity
			};
		}

		private void SetDisturbEffectParameters(MaterialType? materialType, MaterialPropertyBlock pb)
		{
			if (!UseDisturb)
			{
				((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.UseDisturb), (0f));
				return;
			}
			bool flag = !DisturbOnlyUseAdvance || (materialType.HasValue && _disturbBinding.ContainsKey(materialType.Value));
			((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.UseDisturb), (flag ? 1f : 0f));
			if (flag)
			{
				DisturbEffectParams disturbEffectParams = (_disturbFinalParams.TryGetValue(materialType ?? MaterialType.None, out var value) ? value : default(DisturbEffectParams));
				((MaterialPropertyBlock)(pb)).SetTexture((CharMatId.DisturbNoiseTex), (Texture)((UnityEngine.Object)(disturbEffectParams.DisturbNoiseTex) ? disturbEffectParams.DisturbNoiseTex : Texture2D.whiteTexture));
				((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.DisturbInt), (disturbEffectParams.DisturbInt));
				((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.DisturbSpeed), (disturbEffectParams.DisturbSpeed));
				((MaterialPropertyBlock)(pb)).SetColor((CharMatId.DisturbColor1), (disturbEffectParams.DisturbColor1));
				((MaterialPropertyBlock)(pb)).SetColor((CharMatId.DisturbColor2), (disturbEffectParams.DisturbColor2));
				((MaterialPropertyBlock)(pb)).SetVector((CharMatId.DisturbNoiseRScaleAndSpeed), (disturbEffectParams.DisturbNoiseRScaleAndSpeed));
				((MaterialPropertyBlock)(pb)).SetVector((CharMatId.DisturbNoiseBScaleAndSpeed), (disturbEffectParams.DisturbNoiseBScaleAndSpeed));
				((MaterialPropertyBlock)(pb)).SetVector((CharMatId.DisturbNoiseAScaleAndSpeed), (disturbEffectParams.DisturbNoiseAScaleAndSpeed));
				((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.DisturbNoiseIntensity), (disturbEffectParams.DisturbNoiseIntensity));
			}
		}

		private void SetDisturbEffectKeywords(Material material)
		{
			CharMaterialController.ApplyPass((Material)(material), (22), (string)("Malfunction"), ((EnableMalfunctionPass ? ((byte)1) : ((byte)0))) != 0);
		}

		public void ApplyGlobalDitherParams(DitherEffectParams parameters)
		{
			DitherScaleOffset = parameters.DitherScaleOffset;
			DitherTransform = parameters.DitherTransform;
			DitherAlpha = parameters.DitherAlpha;
		}

		public void ResetDither()
		{
			UseDitherEffect = false;
			((CharMaterialController)(this)).ApplyGlobalDitherParams((DitherEffectParams.CreateDefault()));
		}

		public DitherEffectParams BuildGlobalDitherParams()
		{
			return new DitherEffectParams
			{
				DitherScaleOffset = DitherScaleOffset,
				DitherTransform = DitherTransform,
				DitherAlpha = DitherAlpha
			};
		}

		private unsafe void SetDitherEffectParameters(MaterialType? materialType, MaterialPropertyBlock pb)
		{
			if (UseDitherEffect)
			{
				bool flag = !DitherOnlyUseAdvance || (materialType.HasValue && _ditherBinding.ContainsKey(materialType.Value));
				((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.DitherEnabled), (flag ? 1 : 0));
				if (flag)
				{
					DitherEffectParams ditherEffectParams = (_ditherFinalParams.TryGetValue(materialType ?? MaterialType.None, out var value) ? value : default(DitherEffectParams));
					((MaterialPropertyBlock)(pb)).SetVector((CharMatId.DitherScaleOffset), (ditherEffectParams.DitherScaleOffset));
					((MaterialPropertyBlock)(pb)).SetVector((CharMatId.DitherTransform), (((TexTransformData*)((nint)(&ditherEffectParams.DitherTransform)))->ToVector4()));
					((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.DitherAlpha), (ditherEffectParams.DitherAlpha));
				}
			}
		}

		public void SetDynamicSmearEnabled(bool enabled)
		{
			UseDynamicSmear = enabled;
			((CharMaterialController)(this)).UpdateDynamicSmear();
		}

		public DynamicSmearEffectOverride AddDynamicSmearOverride(DynamicSmearProfile profile, DynamicSmearBinding binding, float weight)
		{
			DynamicSmearEffectOverride dynamicSmearEffectOverride = new DynamicSmearEffectOverride
			{
				Owner = this,
				Profile = profile,
				Binding = binding,
				Weight = weight
			};
			(dynamicSmearOverrides ?? (dynamicSmearOverrides = new List<DynamicSmearEffectOverride>())).Insert(0, dynamicSmearEffectOverride);
			((CharMaterialController)(this)).UpdateDynamicSmear();
			return dynamicSmearEffectOverride;
		}

		private bool RemoveDynamicSmearOverride(DynamicSmearEffectOverride group)
		{
			bool result = dynamicSmearOverrides != null && dynamicSmearOverrides.Remove(group);
			((CharMaterialController)(this)).UpdateDynamicSmear();
			return result;
		}

		private void UpdateDynamicSmear()
		{
			DynamicSmearEffectOverride dynamicSmearEffectOverride = ((dynamicSmearOverrides != null && dynamicSmearOverrides.Count > 0) ? dynamicSmearOverrides[0] : null);
			if (!UseDynamicSmear || !DynamicSmearRuntime.QualityEnabled)
			{
				((CharMaterialController)(this)).RemoveDynamicSmear();
				return;
			}
			if (dynamicSmear == null)
			{
				dynamicSmear = new DynamicSmearRuntime(this);
			}
			((DynamicSmearRuntime)(dynamicSmear)).Weight = (dynamicSmearEffectOverride?.Weight ?? 1f);
			DynamicSmearProfile dynamicSmearProfile = ((dynamicSmearEffectOverride != null && (UnityEngine.Object)(dynamicSmearEffectOverride.Profile) != (UnityEngine.Object)(null)) ? dynamicSmearEffectOverride.Profile : DynamicSmearProfile);
			DynamicSmearBinding dynamicSmearBinding = ((dynamicSmearEffectOverride != null && (UnityEngine.Object)(dynamicSmearEffectOverride.Binding) != (UnityEngine.Object)(null)) ? dynamicSmearEffectOverride.Binding : DynamicSmearBinding);
			((DynamicSmearRuntime)(dynamicSmear)).Sync((Transform)(((CharMaterialController)(this)).DynamicSmearRoot), (DynamicSmearBinding)(dynamicSmearBinding), (DynamicSmearProfile)(dynamicSmearProfile), (((CharMaterialController)(this)).GetCurrLodRenders()));
		}

		private void RemoveDynamicSmear()
		{
			if (dynamicSmear != null)
			{
				((DynamicSmearRuntime)(dynamicSmear)).Dispose();
				dynamicSmear = null;
			}
		}

		public void ApplyGlobalFlowLightParams(FlowLightEffectParams parameters)
		{
			FlowLightColor = parameters.FlowLightColor;
			FlowLightTex = parameters.FlowLightTex;
			FlowLightTexScaleOffset = parameters.FlowLightTexScaleOffset;
			FlowLightTransform = parameters.FlowLightTransform;
			FlowLightTexUV = parameters.FlowLightTexUV;
			FlowLightTexWrapMode = parameters.FlowLightTexWrapMode;
			FlowLightRGBChannel = parameters.FlowLightRGBChannel;
			FlowLightUvMode = parameters.FlowLightUvMode;
			FlowLightTexWorld = parameters.FlowLightTexWorld;
			EnableFlowLightMask = parameters.EnableFlowLightMask;
			FlowLightMask = parameters.FlowLightMask.FlowLightMask;
			FlowLightMaskScaleOffset = parameters.FlowLightMask.FlowLightMaskScaleOffset;
			FlowLightMaskTransform = parameters.FlowLightMask.FlowLightMaskTransform;
			FlowLightMaskUV = parameters.FlowLightMask.FlowLightMaskUV;
			FlowLightMaskWrapMode = parameters.FlowLightMask.FlowLightMaskWrapMode;
			FlowLightMaskRGBChannel = parameters.FlowLightMask.FlowLightMaskRGBChannel;
			FlowLightMaskUvMode = parameters.FlowLightMask.FlowLightMaskUvMode;
			FlowLightMaskWorld = parameters.FlowLightMask.FlowLightMaskWorld;
			FlowLightStrength = parameters.FlowLightStrength;
			FlowLightMixing = parameters.FlowLightMixing;
			MainColStrength = parameters.MainColStrength;
		}

		public void ResetFlowLight()
		{
			UseFlowLightEffect = false;
			((CharMaterialController)(this)).ApplyGlobalFlowLightParams((FlowLightEffectParams.CreateDefault()));
		}

		public FlowLightEffectParams BuildGlobalFlowLightParams()
		{
			return new FlowLightEffectParams
			{
				FlowLightColor = FlowLightColor,
				FlowLightTex = FlowLightTex,
				FlowLightTexScaleOffset = FlowLightTexScaleOffset,
				FlowLightTransform = FlowLightTransform,
				FlowLightTexUV = FlowLightTexUV,
				FlowLightTexWrapMode = FlowLightTexWrapMode,
				FlowLightRGBChannel = FlowLightRGBChannel,
				FlowLightUvMode = FlowLightUvMode,
				FlowLightTexWorld = FlowLightTexWorld,
				EnableFlowLightMask = EnableFlowLightMask,
				FlowLightMask = new FlowLightMaskParams
				{
					FlowLightMask = FlowLightMask,
					FlowLightMaskScaleOffset = FlowLightMaskScaleOffset,
					FlowLightMaskTransform = FlowLightMaskTransform,
					FlowLightMaskUV = FlowLightMaskUV,
					FlowLightMaskWrapMode = FlowLightMaskWrapMode,
					FlowLightMaskRGBChannel = FlowLightMaskRGBChannel,
					FlowLightMaskUvMode = FlowLightMaskUvMode,
					FlowLightMaskWorld = FlowLightMaskWorld
				},
				FlowLightStrength = FlowLightStrength,
				FlowLightMixing = FlowLightMixing,
				MainColStrength = MainColStrength
			};
		}

		private unsafe void SetFlowLightEffectParameters(MaterialType? materialType, MaterialPropertyBlock pb)
		{
			if (!UseFlowLightEffect)
			{
				return;
			}
			bool flag = !FlowLightOnlyUseAdvance || (materialType.HasValue && _flowLightBinding.ContainsKey(materialType.Value));
			((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.FlowLightEnabled), (flag ? 1 : 0));
			if (flag)
			{
				FlowLightEffectParams flowLightEffectParams = (_flowLightFinalParams.TryGetValue(materialType ?? MaterialType.None, out var value) ? value : default(FlowLightEffectParams));
				((MaterialPropertyBlock)(pb)).SetColor((CharMatId.FlowLightColor), (flowLightEffectParams.FlowLightColor));
				((MaterialPropertyBlock)(pb)).SetTexture((CharMatId.FlowLightTex), (Texture)((UnityEngine.Object)(flowLightEffectParams.FlowLightTex) ? flowLightEffectParams.FlowLightTex : Texture2D.blackTexture));
				((MaterialPropertyBlock)(pb)).SetVector((CharMatId.FlowLightTexST), (flowLightEffectParams.FlowLightTexScaleOffset));
				((MaterialPropertyBlock)(pb)).SetVector((CharMatId.FlowLightTransform), (((TexTransformData*)((nint)(&flowLightEffectParams.FlowLightTransform)))->ToVector4()));
				((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.FlowLightTexUV), ((float)flowLightEffectParams.FlowLightTexUV));
				((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.FlowLightTexWrapMode), ((float)flowLightEffectParams.FlowLightTexWrapMode));
				((MaterialPropertyBlock)(pb)).SetInt((CharMatId.FlowLightRGBChannel), ((int)flowLightEffectParams.FlowLightRGBChannel));
				((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.FlowLightUvMode), ((float)flowLightEffectParams.FlowLightUvMode));
				((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.FlowLightTexWorld), ((float)flowLightEffectParams.FlowLightTexWorld));
				((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.FlowLightStrength), (flowLightEffectParams.FlowLightStrength));
				((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.FlowLightMixing), (flowLightEffectParams.FlowLightMixing));
				((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.MainColStrength), (flowLightEffectParams.MainColStrength));
				if (flowLightEffectParams.EnableFlowLightMask)
				{
					((MaterialPropertyBlock)(pb)).SetTexture((CharMatId.FlowLightMask), (Texture)((UnityEngine.Object)(flowLightEffectParams.FlowLightMask.FlowLightMask) ? flowLightEffectParams.FlowLightMask.FlowLightMask : Texture2D.whiteTexture));
					((MaterialPropertyBlock)(pb)).SetVector((CharMatId.FlowLightMaskST), (flowLightEffectParams.FlowLightMask.FlowLightMaskScaleOffset));
					((MaterialPropertyBlock)(pb)).SetVector((CharMatId.FlowLightMaskTransform), (((TexTransformData*)((nint)(&flowLightEffectParams.FlowLightMask.FlowLightMaskTransform)))->ToVector4()));
					((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.FlowLightMaskUV), ((float)flowLightEffectParams.FlowLightMask.FlowLightMaskUV));
					((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.FlowLightMaskRGBChannel), ((float)flowLightEffectParams.FlowLightMask.FlowLightMaskRGBChannel));
					((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.FlowLightMaskUvMode), ((float)flowLightEffectParams.FlowLightMask.FlowLightMaskUvMode));
					((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.FlowLightMaskWorld), ((float)flowLightEffectParams.FlowLightMask.FlowLightMaskWorld));
					((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.FlowLightMaskWrapMode), ((float)flowLightEffectParams.FlowLightMask.FlowLightMaskWrapMode));
				}
			}
		}

		private bool IsAnyFlowLightMaskEnabled()
		{
			if (EnableFlowLightMask)
			{
				return true;
			}
			for (int i = 0; i < FlowLightOverrides.Count; i++)
			{
				if (FlowLightOverrides[i] != null && FlowLightOverrides[i].Parameters.EnableFlowLightMask)
				{
					return true;
				}
			}
			return false;
		}

		public void ApplyGlobalFresnelParams(FresnelEffectParams parameters)
		{
			FresnelColor = parameters.FresnelColor;
			FresnelRim = parameters.FresnelRim;
			FresnelBlend = parameters.FresnelBlend;
			FresnelScope = parameters.FresnelScope;
			FresnelRimSoft = parameters.FresnelRimSoft;
			FresnelReverse = parameters.FresnelReverse;
		}

		public void ResetFresnel()
		{
			UseFresnelEffect = false;
			((CharMaterialController)(this)).ApplyGlobalFresnelParams((FresnelEffectParams.CreateDefault()));
		}

		public FresnelEffectParams BuildGlobalFresnelParams()
		{
			return new FresnelEffectParams
			{
				FresnelColor = FresnelColor,
				FresnelRim = FresnelRim,
				FresnelBlend = FresnelBlend,
				FresnelScope = FresnelScope,
				FresnelRimSoft = FresnelRimSoft,
				FresnelReverse = FresnelReverse
			};
		}

		private void SetFresnelEffectParameters(MaterialType? materialType, MaterialPropertyBlock pb)
		{
			if (UseFresnelEffect)
			{
				bool flag = !FresnelOnlyUseAdvance || (materialType.HasValue && _fresnelBinding.ContainsKey(materialType.Value));
				((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.FresnelEnabled), (flag ? 1 : 0));
				if (flag)
				{
					FresnelEffectParams fresnelEffectParams = (_fresnelFinalParams.TryGetValue(materialType ?? MaterialType.None, out var value) ? value : default(FresnelEffectParams));
					((MaterialPropertyBlock)(pb)).SetColor((CharMatId.FresnelColor), (fresnelEffectParams.FresnelColor));
					((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.FresnelRim), (fresnelEffectParams.FresnelRim ? 1 : 0));
					((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.FresnelBlend), (fresnelEffectParams.FresnelBlend));
					((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.FresnelScope), (fresnelEffectParams.FresnelScope));
					((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.FresnelRimSoft), (fresnelEffectParams.FresnelRimSoft));
					((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.FresnelReverse), (fresnelEffectParams.FresnelReverse));
				}
			}
		}

		public void ApplyGlobalRampColorParams(RampColorEffectParams parameters)
		{
			RampColorTex = parameters.RampColorTex;
			RampColorTilingOffset = parameters.RampColorTilingOffset;
			RampColorTransform = parameters.RampColorTransform;
			RampColorUV = parameters.RampColorUV;
			RampColorWrapMode = parameters.RampColorWrapMode;
			RampColorRGBChannel = parameters.RampColorRGBChannel;
			RampColorUvMode = parameters.RampColorUvMode;
			RampColorWorld = parameters.RampColorWorld;
			RampIsFor = parameters.RampIsFor;
			RampColorStrength = parameters.RampColorStrength;
			RampCol = parameters.RampCol;
			RampColorBlend = parameters.RampColorBlend;
		}

		public void ResetRampColor()
		{
			UseRampColorEffect = false;
			((CharMaterialController)(this)).ApplyGlobalRampColorParams((RampColorEffectParams.CreateDefault()));
		}

		public RampColorEffectParams BuildGlobalRampColorParams()
		{
			return new RampColorEffectParams
			{
				RampColorTex = RampColorTex,
				RampColorTilingOffset = RampColorTilingOffset,
				RampColorTransform = RampColorTransform,
				RampColorUV = RampColorUV,
				RampColorWrapMode = RampColorWrapMode,
				RampColorRGBChannel = RampColorRGBChannel,
				RampColorUvMode = RampColorUvMode,
				RampColorWorld = RampColorWorld,
				RampIsFor = RampIsFor,
				RampColorStrength = RampColorStrength,
				RampCol = RampCol,
				RampColorBlend = RampColorBlend
			};
		}

		private unsafe void SetRampColorEffectParameters(MaterialType? materialType, MaterialPropertyBlock pb)
		{
			if (UseRampColorEffect)
			{
				bool flag = !RampOnlyUseAdvance || (materialType.HasValue && _rampColorBinding.ContainsKey(materialType.Value));
				((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.RampColorEnabled), (flag ? 1 : 0));
				if (flag)
				{
					RampColorEffectParams rampColorEffectParams = (_rampColorFinalParams.TryGetValue(materialType ?? MaterialType.None, out var value) ? value : default(RampColorEffectParams));
					((MaterialPropertyBlock)(pb)).SetTexture((CharMatId.RampColorTex), (Texture)((UnityEngine.Object)(rampColorEffectParams.RampColorTex) ? rampColorEffectParams.RampColorTex : Texture2D.whiteTexture));
					((MaterialPropertyBlock)(pb)).SetVector((CharMatId.RampColorTilingOffset), (rampColorEffectParams.RampColorTilingOffset));
					((MaterialPropertyBlock)(pb)).SetVector((CharMatId.RampColorTransform), (((TexTransformData*)((nint)(&rampColorEffectParams.RampColorTransform)))->ToVector4()));
					((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.RampColorUV), ((float)rampColorEffectParams.RampColorUV));
					((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.RampColorWrapMode), ((float)rampColorEffectParams.RampColorWrapMode));
					((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.RampColorRGBChannel), ((float)rampColorEffectParams.RampColorRGBChannel));
					((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.RampColorUvMode), ((float)rampColorEffectParams.RampColorUvMode));
					((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.RampColorWorld), ((float)rampColorEffectParams.RampColorWorld));
					((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.RampIsFor), ((float)rampColorEffectParams.RampIsFor));
					((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.RampColorStrength), (rampColorEffectParams.RampColorStrength));
					((MaterialPropertyBlock)(pb)).SetColor((CharMatId.RampCol), (rampColorEffectParams.RampCol));
					((MaterialPropertyBlock)(pb)).SetFloat((CharMatId.RampColorBlend), (rampColorEffectParams.RampColorBlend));
				}
			}
		}

		public void SetSilhouetteEnabled(bool enabled)
		{
			UseSilhouette = enabled;
			((CharMaterialController)(this)).UpdateSilhouette();
		}

		public SilhouetteEffectOverride AddSilhouetteOverride(HashSet<MaterialType> materialTypes)
		{
			if (materialTypes == null || ((HashSet<CharMaterialController.MaterialType>)(materialTypes)).Count == 0)
			{
				UnityEngine.Debug.LogError(("新增剪影材质类型列表不能为空"));
				return null;
			}
			SilhouetteEffectOverride silhouetteEffectOverride = new SilhouetteEffectOverride
			{
				Owner = this,
				Parameters = SilhouetteEffectParams.CreateDefault()
			};
			silhouetteEffectOverride.TargetMaterialTypes.AddRange(materialTypes);
			silhouetteEffectOverride.TargetMaterialTypes.Sort();
			(silhouetteOverrides ?? (silhouetteOverrides = new List<SilhouetteEffectOverride>())).Insert(0, silhouetteEffectOverride);
			((CharMaterialController)(this)).UpdateSilhouette();
			return silhouetteEffectOverride;
		}

		private bool RemoveSilhouetteOverride(SilhouetteEffectOverride group)
		{
			bool result = silhouetteOverrides != null && silhouetteOverrides.Remove(group);
			((CharMaterialController)(this)).UpdateSilhouette();
			return result;
		}

		public void ApplyGlobalSilhouetteParams(SilhouetteEffectParams parameters)
		{
			SilhouetteMaterial = parameters.Material;
			SilhouetteOffset = parameters.Offset;
			SilhouetteScale = parameters.Scale;
			SilhouetteWriteCharacterMask = parameters.WriteCharacterMask;
		}

		public void ResetSilhouette()
		{
			((CharMaterialController)(this)).SetSilhouetteEnabled(((0)) != 0);
			((CharMaterialController)(this)).ApplyGlobalSilhouetteParams((SilhouetteEffectParams.CreateDefault()));
		}

		public SilhouetteEffectParams BuildGlobalSilhouetteParams()
		{
			return new SilhouetteEffectParams
			{
				Material = SilhouetteMaterial,
				Offset = SilhouetteOffset,
				Scale = SilhouetteScale,
				WriteCharacterMask = SilhouetteWriteCharacterMask
			};
		}

		private void UpdateSilhouette()
		{
			SilhouetteEffectOverride silhouetteEffectOverride = ((silhouetteOverrides != null && silhouetteOverrides.Count > 0) ? silhouetteOverrides[0] : null);
			if (!UseSilhouette)
			{
				if (silhouetteRegistered)
				{
					((CharMaterialController)(this)).RemoveSilhouette();
				}
				return;
			}
			Material material = ((silhouetteEffectOverride != null && (UnityEngine.Object)(silhouetteEffectOverride.Parameters.Material) != (UnityEngine.Object)(null)) ? silhouetteEffectOverride.Parameters.Material : SilhouetteMaterial);
			Vector3 offset = silhouetteEffectOverride?.Parameters.Offset ?? SilhouetteOffset;
			float scale = silhouetteEffectOverride?.Parameters.Scale ?? SilhouetteScale;
			bool writeCharacterMask = silhouetteEffectOverride?.Parameters.WriteCharacterMask ?? SilhouetteWriteCharacterMask;
			silhouette.Material = material;
			silhouette.Offset = offset;
			silhouette.Scale = scale;
			silhouette.WriteCharacterMask = writeCharacterMask;
			silhouette.Pivot = ((Transform)(((UnityEngine.Component)(this)).transform)).position;
			silhouette.Renderers = ((CharMaterialController)(this)).FilterSilhouetteRenderers((SilhouetteEffectOverride)(silhouetteEffectOverride));
			if (!silhouetteRegistered)
			{
				CharacterRenderFeature.Silhouette.Add((CharacterRenderFeature.Silhouette.Settings)(silhouette));
				silhouetteRegistered = true;
			}
		}

		private Renderer[] FilterSilhouetteRenderers(SilhouetteEffectOverride driver)
		{
			Renderer[] array = ((CharMaterialController)(this)).GetCurrLodRenders();
			if (driver == null || driver.TargetMaterialTypes == null || driver.TargetMaterialTypes.Count == 0 || driver.TargetMaterialTypes.Contains(MaterialType.All))
			{
				return array;
			}
			HashSet<Renderer> hashSet = new HashSet<Renderer>(array);
			List<Renderer> list = new List<Renderer>();
			for (int i = 0; i < CharacterRenderers.Length; i++)
			{
				CharacterRendererData characterRendererData = CharacterRenderers[i];
				if ((UnityEngine.Object)(characterRendererData.renderer) != (UnityEngine.Object)(null) && ((HashSet<Renderer>)(hashSet)).Contains((Renderer)(characterRendererData.renderer)) && driver.TargetMaterialTypes.Contains(characterRendererData.materialType))
				{
					list.Add(characterRendererData.renderer);
				}
			}
			return list.ToArray();
		}

		private void RemoveSilhouette()
		{
			CharacterRenderFeature.Silhouette.Remove((CharacterRenderFeature.Silhouette.Settings)(silhouette));
			silhouetteRegistered = false;
		}
	}
}
