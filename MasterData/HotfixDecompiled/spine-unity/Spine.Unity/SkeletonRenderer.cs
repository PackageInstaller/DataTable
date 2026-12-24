namespace Spine.Unity
{
	[HelpURL("https://esotericsoftware.com/spine-unity-main-components#SkeletonRenderer-Component")]
	[RequireComponent(typeof(MeshRenderer))]
	[ExecuteAlways]
	[DisallowMultipleComponent]
	[DefaultExecutionOrder(1)]
	public class SkeletonRenderer : MonoBehaviour, ISkeletonRenderer, ISkeletonComponent, IHasModifyableSkeletonDataAsset, IHasSkeletonDataAsset, ISpineComponent, ISkeletonRendererEvents, IThreadedRenderer, IHasSkeletonRenderer, IUpgradable
	{
		public ISkeletonAnimation skeletonAnimation;

		public SkeletonDataAsset skeletonDataAsset;

		[NonSerialized]
		public Skeleton skeleton;

		[NonSerialized]
		public bool valid;

		protected bool wasMeshUpdatedAfterInit;

		protected bool updateTriangles = true;

		[SpineSkin("", "skeletonDataAsset", false, false, true, false)]
		public string initialSkinName;

		public bool initialFlipX;

		public bool initialFlipY;

		[SerializeField]
		protected MeshGenerator.Settings meshSettings = MeshGenerator.Settings.Default;

		[NonSerialized]
		protected readonly SkeletonRendererInstruction currentInstructions = new SkeletonRendererInstruction();

		protected UpdateMode updateMode = UpdateMode.FullUpdate;

		public UpdateMode updateWhenInvisible = UpdateMode.FullUpdate;

		public bool clearStateOnDisable;

		[SpineSlot("", "", false, true, false)]
		public string[] separatorSlotNames = new string[0];

		[NonSerialized]
		public readonly List<Slot> separatorSlots = new List<Slot>();

		public bool enableSeparatorSlots;

		public bool disableRenderingOnOverride = true;

		[NonSerialized]
		private readonly Dictionary<Slot, Material> customSlotMaterials = new Dictionary<Slot, Material>();

		[NonSerialized]
		protected bool materialsNeedUpdate;

		[SerializeField]
		protected Vector2 physicsPositionInheritanceFactor = Vector2.one;

		[SerializeField]
		protected float physicsRotationInheritanceFactor = 1f;

		[SerializeField]
		protected Vector2 physicsPositionInheritanceLimit = Vector2.positiveInfinity;

		[SerializeField]
		protected float physicsRotationInheritanceLimit = float.MaxValue;

		[SerializeField]
		protected Transform physicsMovementRelativeTo;

		protected Vector3 lastPosition;

		protected float lastRotation;

		protected Vector3 positionDelta;

		protected float rotationDelta;

		protected static int mainThreadID = -1;

		[SerializeField]
		protected SettingsTriState threadedMeshGeneration = SettingsTriState.UseGlobalSetting;

		protected bool isUpdatedExternally;

		protected bool requiresMeshBufferAssignmentMainThread;

		private MeshRenderer meshRenderer;

		private MeshFilter meshFilter;

		public bool singleSubmesh;

		protected MeshGenerator meshGenerator;

		[NonSerialized]
		private readonly MeshRendererBuffers rendererBuffers = new MeshRendererBuffers();

		[NonSerialized]
		private readonly Dictionary<Material, Material> customMaterialOverride = new Dictionary<Material, Material>();

		public bool fixDrawOrder;

		[SerializeField]
		protected SpriteMaskInteraction maskInteraction;

		[NonSerialized]
		public MaterialOverrideSet[] insideMaskMaterials;

		[NonSerialized]
		public MaterialOverrideSet[] outsideMaskMaterials;

		public static readonly int STENCIL_COMP_PARAM_ID = Shader.PropertyToID("_StencilComp");

		public const CompareFunction STENCIL_COMP_MASKINTERACTION_NONE = CompareFunction.Always;

		public const CompareFunction STENCIL_COMP_MASKINTERACTION_VISIBLE_INSIDE = CompareFunction.LessEqual;

		public const CompareFunction STENCIL_COMP_MASKINTERACTION_VISIBLE_OUTSIDE = CompareFunction.Greater;

		public const string MATERIAL_OVERRIDE_SET_INSIDE_MASK_NAME = "InsideMask";

		public const string MATERIAL_OVERRIDE_SET_OUTSIDE_MASK_NAME = "OutsideMask";

		private MaterialPropertyBlock reusedPropertyBlock;

		public static readonly int SUBMESH_DUMMY_PARAM_ID = Shader.PropertyToID("_Submesh");

		public ISkeletonRenderer Renderer => this;

		public MonoBehaviour Component => this;

		public ISkeletonAnimation Animation
		{
			get
			{
				return skeletonAnimation;
			}
			set
			{
				skeletonAnimation = value;
			}
		}

		public SkeletonDataAsset SkeletonDataAsset
		{
			get
			{
				return skeletonDataAsset;
			}
			set
			{
				skeletonDataAsset = value;
			}
		}

		public Skeleton Skeleton
		{
			get
			{
				Initialize(overwrite: false);
				return skeleton;
			}
			set
			{
				skeleton = value;
			}
		}

		public SkeletonData SkeletonData
		{
			get
			{
				Initialize(overwrite: false);
				if (skeleton != null)
				{
					return skeleton.Data;
				}
				return null;
			}
		}

		public bool IsValid => valid;

		public string InitialSkinName
		{
			get
			{
				return initialSkinName;
			}
			set
			{
				initialSkinName = value;
			}
		}

		public bool InitialFlipX
		{
			get
			{
				return initialFlipX;
			}
			set
			{
				initialFlipX = value;
			}
		}

		public bool InitialFlipY
		{
			get
			{
				return initialFlipY;
			}
			set
			{
				initialFlipY = value;
			}
		}

		public UpdateMode UpdateMode
		{
			get
			{
				return updateMode;
			}
			set
			{
				updateMode = value;
			}
		}

		public UpdateMode UpdateWhenInvisible
		{
			get
			{
				return updateWhenInvisible;
			}
			set
			{
				updateWhenInvisible = value;
			}
		}

		public MeshGenerator.Settings MeshSettings
		{
			get
			{
				return meshSettings;
			}
			set
			{
				meshSettings = value;
			}
		}

		public List<Slot> SeparatorSlots => separatorSlots;

		public bool EnableSeparatorSlots
		{
			get
			{
				return enableSeparatorSlots;
			}
			set
			{
				enableSeparatorSlots = value;
			}
		}

		public bool HasGenerateMeshOverride => generateMeshOverride != null;

		public bool MaterialsNeedUpdate
		{
			get
			{
				return materialsNeedUpdate;
			}
			set
			{
				materialsNeedUpdate = value;
			}
		}

		public Dictionary<Slot, Material> CustomSlotMaterials
		{
			get
			{
				materialsNeedUpdate = true;
				return customSlotMaterials;
			}
		}

		public Vector2 PhysicsPositionInheritanceFactor
		{
			get
			{
				return physicsPositionInheritanceFactor;
			}
			set
			{
				if (physicsPositionInheritanceFactor == Vector2.zero && value != Vector2.zero)
				{
					ResetLastPosition();
				}
				physicsPositionInheritanceFactor = value;
			}
		}

		public float PhysicsRotationInheritanceFactor
		{
			get
			{
				return physicsRotationInheritanceFactor;
			}
			set
			{
				if (physicsRotationInheritanceFactor == 0f && value != 0f)
				{
					ResetLastRotation();
				}
				physicsRotationInheritanceFactor = value;
			}
		}

		public Vector2 PhysicsPositionInheritanceLimit
		{
			get
			{
				return physicsPositionInheritanceLimit;
			}
			set
			{
				physicsPositionInheritanceLimit = value;
			}
		}

		public float PhysicsRotationInheritanceLimit
		{
			get
			{
				return physicsRotationInheritanceLimit;
			}
			set
			{
				physicsRotationInheritanceLimit = value;
			}
		}

		public Transform PhysicsMovementRelativeTo
		{
			get
			{
				return physicsMovementRelativeTo;
			}
			set
			{
				physicsMovementRelativeTo = value;
				if (physicsPositionInheritanceFactor != Vector2.zero)
				{
					ResetLastPosition();
				}
				if (physicsRotationInheritanceFactor != 0f)
				{
					ResetLastRotation();
				}
			}
		}

		public bool IsUpdatedExternally
		{
			get
			{
				return isUpdatedExternally;
			}
			set
			{
				isUpdatedExternally = value;
			}
		}

		protected bool UsesThreadedMeshGeneration
		{
			get
			{
				if (threadedMeshGeneration != SettingsTriState.Enable)
				{
					return RuntimeSettings.UseThreadedMeshGeneration;
				}
				return true;
			}
		}

		public bool RequiresMeshBufferAssignmentMainThread => requiresMeshBufferAssignmentMainThread;

		public SettingsTriState ThreadedMeshGeneration
		{
			get
			{
				return threadedMeshGeneration;
			}
			set
			{
				if (threadedMeshGeneration == value)
				{
					return;
				}
				threadedMeshGeneration = value;
				SkeletonUpdateSystem instance = SkeletonUpdateSystem.Instance;
				if ((bool)instance)
				{
					if (threadedMeshGeneration == SettingsTriState.Enable || RuntimeSettings.UseThreadedMeshGeneration)
					{
						instance.RegisterForUpdate(this);
					}
					else
					{
						instance.UnregisterFromUpdate(this);
					}
				}
			}
		}

		public SpriteMaskInteraction MaskInteraction
		{
			get
			{
				return maskInteraction;
			}
			set
			{
				if (maskInteraction != value)
				{
					maskInteraction = value;
					materialsNeedUpdate = true;
				}
			}
		}

		public Dictionary<Material, Material> CustomMaterialOverride
		{
			get
			{
				materialsNeedUpdate = true;
				return customMaterialOverride;
			}
		}

		public SkeletonClipping SkeletonClipping => meshGenerator.SkeletonClipping;

		public bool Freeze => false;

		public float MeshScale => 1f;

		public Vector2 MeshOffset => Vector2.zero;

		protected bool UsesSingleSubmesh => singleSubmesh;

		protected bool NeedsToGenerateMesh
		{
			get
			{
				if (!meshRenderer || !meshRenderer.enabled)
				{
					return HasGenerateMeshOverride;
				}
				return true;
			}
		}

		public virtual bool NeedsMainThreadRendererPreparation
		{
			get
			{
				if (generateMeshOverride == null)
				{
					return OnInstructionsPrepared != null;
				}
				return true;
			}
		}

		public float zSpacing
		{
			get
			{
				return meshSettings.zSpacing;
			}
			set
			{
				meshSettings.zSpacing = value;
			}
		}

		public bool useClipping
		{
			get
			{
				return meshSettings.useClipping;
			}
			set
			{
				meshSettings.useClipping = value;
			}
		}

		public bool immutableTriangles
		{
			get
			{
				return meshSettings.immutableTriangles;
			}
			set
			{
				meshSettings.immutableTriangles = value;
			}
		}

		public bool pmaVertexColors
		{
			get
			{
				return meshSettings.pmaVertexColors;
			}
			set
			{
				meshSettings.pmaVertexColors = value;
			}
		}

		public bool tintBlack
		{
			get
			{
				return meshSettings.tintBlack;
			}
			set
			{
				meshSettings.tintBlack = value;
			}
		}

		public bool addNormals
		{
			get
			{
				return meshSettings.addNormals;
			}
			set
			{
				meshSettings.addNormals = value;
			}
		}

		public bool calculateTangents
		{
			get
			{
				return meshSettings.calculateTangents;
			}
			set
			{
				meshSettings.calculateTangents = value;
			}
		}

		private event InstructionDelegate generateMeshOverride;

		public event InstructionDelegate GenerateMeshOverride
		{
			add
			{
				generateMeshOverride += value;
				if (disableRenderingOnOverride && generateMeshOverride != null)
				{
					Initialize(overwrite: false);
					DisableRenderers();
					updateMode = UpdateMode.FullUpdate;
				}
			}
			remove
			{
				generateMeshOverride -= value;
				if (disableRenderingOnOverride && generateMeshOverride == null)
				{
					Initialize(overwrite: false);
					EnableRenderers();
				}
			}
		}

		protected event SkeletonRendererDelegate _UpdateLocal;

		protected event SkeletonRendererDelegate _UpdateWorld;

		protected event SkeletonRendererDelegate _UpdateComplete;

		public event SkeletonRendererDelegate UpdateLocal
		{
			add
			{
				_UpdateLocal += value;
			}
			remove
			{
				_UpdateLocal -= value;
			}
		}

		public event SkeletonRendererDelegate UpdateWorld
		{
			add
			{
				_UpdateWorld += value;
			}
			remove
			{
				_UpdateWorld -= value;
			}
		}

		public event SkeletonRendererDelegate UpdateComplete
		{
			add
			{
				_UpdateComplete += value;
			}
			remove
			{
				_UpdateComplete -= value;
			}
		}

		public event MeshGeneratorDelegate OnPostProcessVertices;

		public event SkeletonRendererDelegate OnRebuild;

		public event InstructionDelegate OnInstructionsPrepared;

		public event SkeletonRendererDelegate OnMeshAndMaterialsUpdated;

		protected virtual void ClearCommon()
		{
			currentInstructions.Clear();
			rendererBuffers.Clear();
			ClearMeshGenerator();
			skeleton = null;
			valid = false;
			if (skeletonAnimation != null)
			{
				skeletonAnimation.ClearAnimationState();
			}
		}

		protected virtual void InitializeCommon(bool overwrite, bool quiet = false)
		{
			if (valid && !overwrite)
			{
				return;
			}
			if (skeletonDataAsset == null || skeletonDataAsset.skeletonJSON == null)
			{
				Clear();
				return;
			}
			if (skeleton != null && skeletonDataAsset.GetSkeletonData(quiet: true) != skeleton.Data)
			{
				Clear();
			}
			else
			{
				if (Freeze)
				{
					return;
				}
				ClearCommon();
			}
			SkeletonData skeletonData = skeletonDataAsset.GetSkeletonData(quiet);
			if (skeletonData != null)
			{
				rendererBuffers.Initialize();
				skeleton = new Skeleton(skeletonData)
				{
					ScaleX = ((!initialFlipX) ? 1 : (-1)),
					ScaleY = ((!initialFlipY) ? 1 : (-1))
				};
				valid = true;
				ResetLastPositionAndRotation();
				AssignInitialSkin();
				separatorSlots.Clear();
				for (int i = 0; i < separatorSlotNames.Length; i++)
				{
					separatorSlots.Add(skeleton.FindSlot(separatorSlotNames[i]));
				}
				AfterAnimationApplied();
				wasMeshUpdatedAfterInit = false;
				if (OnRebuild != null)
				{
					OnRebuild(this);
				}
			}
		}

		protected virtual void AssignInitialSkin()
		{
			if (string.IsNullOrEmpty(initialSkinName) || string.Equals(initialSkinName, "default", StringComparison.Ordinal))
			{
				skeleton.SetSkin((Skin)null);
			}
			else
			{
				skeleton.SetSkin(initialSkinName);
			}
		}

		public void ResetLastPosition()
		{
			lastPosition = GetPhysicsTransformPosition();
		}

		public void ResetLastRotation()
		{
			lastRotation = GetPhysicsTransformRotation();
		}

		public void ResetLastPositionAndRotation()
		{
			lastPosition = GetPhysicsTransformPosition();
			lastRotation = GetPhysicsTransformRotation();
		}

		public virtual void GatherTransformMovementForPhysics()
		{
			if (1 == 0)
			{
				return;
			}
			if (physicsPositionInheritanceFactor != Vector2.zero)
			{
				Vector3 physicsTransformPosition = GetPhysicsTransformPosition();
				positionDelta = (physicsTransformPosition - lastPosition) / MeshScale;
				positionDelta = transform.InverseTransformVector(positionDelta);
				if (physicsMovementRelativeTo != null)
				{
					positionDelta = physicsMovementRelativeTo.TransformVector(positionDelta);
				}
				positionDelta.x *= physicsPositionInheritanceFactor.x;
				positionDelta.y *= physicsPositionInheritanceFactor.y;
				positionDelta.x = Mathf.Clamp(positionDelta.x, 0f - physicsPositionInheritanceLimit.x, physicsPositionInheritanceLimit.x);
				positionDelta.y = Mathf.Clamp(positionDelta.y, 0f - physicsPositionInheritanceLimit.y, physicsPositionInheritanceLimit.y);
				lastPosition = physicsTransformPosition;
			}
			if (physicsRotationInheritanceFactor != 0f)
			{
				float physicsTransformRotation = GetPhysicsTransformRotation();
				rotationDelta = physicsTransformRotation - lastRotation;
				if (rotationDelta > 180f)
				{
					rotationDelta -= 360f;
				}
				else if (rotationDelta < -180f)
				{
					rotationDelta += 360f;
				}
				rotationDelta = Mathf.Clamp(rotationDelta, 0f - physicsRotationInheritanceLimit, physicsRotationInheritanceLimit);
				lastRotation = physicsTransformRotation;
			}
		}

		public virtual void ApplyTransformMovementToPhysics()
		{
			if (physicsPositionInheritanceFactor != Vector2.zero)
			{
				skeleton.PhysicsTranslate(positionDelta.x, positionDelta.y);
			}
			if (physicsRotationInheritanceFactor != 0f)
			{
				skeleton.PhysicsRotate(0f, 0f, physicsRotationInheritanceFactor * rotationDelta);
			}
		}

		protected Vector3 GetPhysicsTransformPosition()
		{
			if (physicsMovementRelativeTo == null)
			{
				return transform.position;
			}
			if (physicsMovementRelativeTo == transform.parent)
			{
				return transform.localPosition;
			}
			return physicsMovementRelativeTo.InverseTransformPoint(transform.position);
		}

		protected float GetPhysicsTransformRotation()
		{
			if (physicsMovementRelativeTo == null)
			{
				return transform.rotation.eulerAngles.z;
			}
			if (physicsMovementRelativeTo == transform.parent)
			{
				return transform.localRotation.eulerAngles.z;
			}
			return (Quaternion.Inverse(physicsMovementRelativeTo.rotation) * transform.rotation).eulerAngles.z;
		}

		public virtual void AfterAnimationApplied(bool calledFromMainThread = true)
		{
			if (_UpdateLocal != null)
			{
				_UpdateLocal(this);
			}
			if (_UpdateWorld == null)
			{
				UpdateWorldTransform(Physics.Update);
			}
			else
			{
				UpdateWorldTransform(Physics.Pose);
				_UpdateWorld(this);
				UpdateWorldTransform(Physics.Update);
			}
			if (calledFromMainThread && _UpdateComplete != null)
			{
				_UpdateComplete(this);
			}
		}

		public CoroutineIterator AfterAnimationAppliedSplit(CoroutineIterator coroutineIterator)
		{
			if (coroutineIterator.IsDone)
			{
				return CoroutineIterator.Done;
			}
			switch (coroutineIterator.State(7u))
			{
			case 0u:
				if (_UpdateLocal != null)
				{
					return coroutineIterator.YieldReturnAtState(1u, 7u);
				}
				goto case 2u;
			case 1u:
				_UpdateLocal(this);
				return coroutineIterator.YieldReturnAtState(2u, 7u);
			case 2u:
				if (_UpdateWorld == null)
				{
					UpdateWorldTransform(Physics.Update);
					goto case 5u;
				}
				UpdateWorldTransform(Physics.Pose);
				return coroutineIterator.YieldReturnAtState(3u, 7u);
			case 3u:
				_UpdateWorld(this);
				return coroutineIterator.YieldReturnAtState(4u, 7u);
			case 4u:
				UpdateWorldTransform(Physics.Update);
				goto case 5u;
			case 5u:
				if (_UpdateComplete != null)
				{
					return coroutineIterator.YieldReturnAtState(6u, 7u);
				}
				return CoroutineIterator.Done;
			case 6u:
				_UpdateComplete(this);
				return CoroutineIterator.Done;
			default:
				UnityEngine.Debug.LogError($"Internal coroutine logic error: SkeletonRenderer.AfterAnimationAppliedSplit state was {coroutineIterator.State(7u)}.", this);
				return CoroutineIterator.Done;
			}
		}

		protected void IssueOnPostProcessVertices(MeshGeneratorBuffers buffers)
		{
			if (OnPostProcessVertices != null)
			{
				OnPostProcessVertices(buffers);
			}
		}

		protected virtual void UpdateWorldTransform(Physics physics)
		{
			skeleton.UpdateWorldTransform(physics);
		}

		public virtual void UpdateMesh(bool calledFromMainThread = true)
		{
			if (calledFromMainThread || !NeedsMainThreadRendererPreparation)
			{
				PrepareInstructionsAndRenderers();
			}
			bool flag = generateMeshOverride != null;
			updateTriangles = UpdateBuffersToInstructions(calledFromMainThread);
			if (flag && disableRenderingOnOverride)
			{
				requiresMeshBufferAssignmentMainThread = false;
			}
			else if (calledFromMainThread)
			{
				requiresMeshBufferAssignmentMainThread = false;
				UpdateMeshAndMaterialsToBuffers();
			}
			else
			{
				requiresMeshBufferAssignmentMainThread = true;
			}
		}

		public virtual bool UpdateBuffersToInstructions(bool calledFromMainThread = true)
		{
			if (!valid || currentInstructions.rawVertexCount < 0)
			{
				return false;
			}
			wasMeshUpdatedAfterInit = true;
			if (generateMeshOverride != null)
			{
				if (calledFromMainThread)
				{
					generateMeshOverride(currentInstructions);
				}
				if (disableRenderingOnOverride)
				{
					return false;
				}
			}
			ExposedList<SubmeshInstruction> submeshInstructions = currentInstructions.submeshInstructions;
			MeshRendererBuffers.SmartMesh nextMesh = rendererBuffers.GetNextMesh();
			bool result = SkeletonRendererInstruction.GeometryNotEqual(currentInstructions, nextMesh.instructionUsed, calledFromMainThread);
			FillBuffersFromSubmeshInstructions(submeshInstructions, nextMesh, result);
			return result;
		}

		public virtual void UpdateMeshAndMaterialsToBuffers()
		{
			requiresMeshBufferAssignmentMainThread = false;
			ExposedList<SubmeshInstruction> submeshInstructions = currentInstructions.submeshInstructions;
			MeshRendererBuffers.SmartMesh currentMesh = rendererBuffers.GetCurrentMesh();
			UpdateMeshAndMaterialsToBuffers(submeshInstructions, currentMesh, updateTriangles);
		}

		protected virtual void UpdateMeshAndMaterialsToBuffers(ExposedList<SubmeshInstruction> workingSubmeshInstructions, MeshRendererBuffers.SmartMesh currentSmartMesh, bool updateTriangles)
		{
			FillMeshFromBuffers(currentSmartMesh, updateTriangles);
			rendererBuffers.GatherMaterialsFromInstructions(workingSubmeshInstructions, out var materialsChanged);
			if (materialsChanged || materialsNeedUpdate)
			{
				UpdateUsedMaterialsForRenderers(workingSubmeshInstructions);
			}
			if (Application.isPlaying)
			{
				HandleOnDemandLoading();
			}
			AssignMeshAtRenderer(workingSubmeshInstructions, currentSmartMesh);
			if (OnMeshAndMaterialsUpdated != null)
			{
				OnMeshAndMaterialsUpdated(this);
			}
		}

		public virtual void UpdateMaterials()
		{
			UpdateUsedMaterialsForRenderers(currentInstructions.submeshInstructions);
		}

		[Conditional("UNITY_EDITOR")]
		protected void InitializeMainThreadID()
		{
			if (mainThreadID == -1)
			{
				mainThreadID = Thread.CurrentThread.ManagedThreadId;
			}
		}

		[Conditional("UNITY_EDITOR")]
		private void AssertIsMainThread()
		{
			if (Thread.CurrentThread.ManagedThreadId != mainThreadID)
			{
				UnityEngine.Debug.LogError("AssertIsMainThread failed: worker thread calling main thread code. Thread ID:" + Thread.CurrentThread.ManagedThreadId);
			}
		}

		[Conditional("UNITY_EDITOR")]
		private void AssertIsWorkerThread()
		{
			if (Thread.CurrentThread.ManagedThreadId == mainThreadID)
			{
				UnityEngine.Debug.LogError("AssertIsWorkerThread failed: main thread calling worker thread code! Thread ID:" + Thread.CurrentThread.ManagedThreadId);
			}
		}

		public virtual void Awake()
		{
			MeshGenerator.InitializeGlobalSettings();
			if (meshGenerator == null)
			{
				meshGenerator = new MeshGenerator();
			}
			Initialize(overwrite: false);
			if (generateMeshOverride == null || !disableRenderingOnOverride)
			{
				updateMode = updateWhenInvisible;
			}
		}

		public virtual void Initialize(bool overwrite, bool quiet = false)
		{
			if (!valid || overwrite)
			{
				skeletonAnimation = GetComponent<ISkeletonAnimation>();
				if (skeletonAnimation != null)
				{
					skeletonAnimation.EnsureRendererEventsSubscribed();
				}
				meshFilter = GetComponent<MeshFilter>();
				if (meshFilter == null)
				{
					meshFilter = gameObject.AddComponent<MeshFilter>();
				}
				meshRenderer = GetComponent<MeshRenderer>();
				InitializeCommon(overwrite, quiet);
			}
		}

		public void Clear()
		{
			ClearMeshAtRenderer();
			ClearCommon();
		}

		public virtual void ClearState()
		{
			ClearSkeletonState();
			skeletonAnimation.ClearAnimationState();
		}

		public virtual void ClearSkeletonState()
		{
			ClearMeshAtRenderer();
			currentInstructions.Clear();
			if (skeleton != null)
			{
				skeleton.SetupPose();
			}
		}

		private void OnEnable()
		{
			if (Application.isPlaying && UsesThreadedMeshGeneration && !isUpdatedExternally)
			{
				SkeletonUpdateSystem instance = SkeletonUpdateSystem.Instance;
				if ((bool)instance)
				{
					instance.RegisterForUpdate(this);
				}
			}
		}

		private void OnDisable()
		{
			if (Application.isPlaying && UsesThreadedMeshGeneration)
			{
				SkeletonUpdateSystem instance = SkeletonUpdateSystem.Instance;
				if ((bool)instance)
				{
					instance.UnregisterFromUpdate(this);
				}
			}
			if (clearStateOnDisable && valid)
			{
				ClearState();
			}
		}

		private void OnDestroy()
		{
			rendererBuffers.Dispose();
			valid = false;
		}

		public void OnBecameVisible()
		{
			UpdateMode updateMode = this.updateMode;
			this.updateMode = UpdateMode.FullUpdate;
			if (updateMode != UpdateMode.FullUpdate)
			{
				if (skeletonAnimation != null)
				{
					skeletonAnimation.OnBecameVisibleFromMode(updateMode);
				}
				LateUpdate();
			}
		}

		public void OnBecameInvisible()
		{
			updateMode = updateWhenInvisible;
		}

		public void LateUpdate()
		{
			if (!isUpdatedExternally)
			{
				LateUpdateImplementation();
			}
		}

		public void SetMeshSettings(MeshGenerator.Settings settings)
		{
			meshSettings = settings;
		}

		protected void ClearMeshGenerator()
		{
			if (meshGenerator == null)
			{
				meshGenerator = new MeshGenerator();
			}
			meshGenerator.Begin();
		}

		protected Mesh GetCurrentMesh()
		{
			return rendererBuffers.GetCurrentMesh().mesh;
		}

		protected bool RequiresMultipleSubmeshesByDrawOrder()
		{
			if (!valid)
			{
				return false;
			}
			return MeshGenerator.RequiresMultipleSubmeshesByDrawOrder(skeleton);
		}

		public void PrepareInstructionsAndRenderers()
		{
			if (UsesSingleSubmesh)
			{
				MeshGenerator.GenerateSingleSubmeshInstruction(currentInstructions, skeleton, skeletonDataAsset.atlasAssets[0].PrimaryMaterial);
			}
			else
			{
				GenerateSkeletonRendererInstructions();
			}
			if (OnInstructionsPrepared != null)
			{
				OnInstructionsPrepared(currentInstructions);
			}
		}

		protected virtual void GenerateSkeletonRendererInstructions()
		{
			MeshGenerator.GenerateSkeletonRendererInstruction(currentInstructions, skeleton, customSlotMaterials, enableSeparatorSlots ? separatorSlots : null, enableSeparatorSlots && separatorSlots.Count > 0, meshSettings.immutableTriangles);
		}

		protected virtual bool FillBuffersFromSubmeshInstructions(ExposedList<SubmeshInstruction> workingSubmeshInstructions, MeshRendererBuffers.SmartMesh currentSmartMesh, bool updateTriangles)
		{
			return FillSingleBufferFromInstructions(workingSubmeshInstructions, currentSmartMesh, updateTriangles);
		}

		protected virtual bool FillSingleBufferFromInstructions(ExposedList<SubmeshInstruction> workingSubmeshInstructions, MeshRendererBuffers.SmartMesh currentSmartMesh, bool updateTriangles)
		{
			meshGenerator.settings = meshSettings;
			meshGenerator.Begin();
			if (!currentInstructions.hasActiveClipping || workingSubmeshInstructions.Count == 0)
			{
				meshGenerator.BuildMeshWithArrays(currentInstructions, updateTriangles);
			}
			else if (UsesSingleSubmesh)
			{
				meshGenerator.AddSubmesh(workingSubmeshInstructions.Items[0], updateTriangles);
			}
			else
			{
				meshGenerator.BuildMesh(currentInstructions, updateTriangles);
			}
			currentSmartMesh.instructionUsed.Set(currentInstructions);
			IssueOnPostProcessVertices(meshGenerator.Buffers);
			return true;
		}

		protected virtual bool FillMeshFromBuffers(MeshRendererBuffers.SmartMesh currentSmartMesh, bool updateTriangles)
		{
			Mesh mesh = currentSmartMesh.mesh;
			meshGenerator.FillVertexData(mesh);
			if (updateTriangles)
			{
				meshGenerator.FillTriangles(mesh);
			}
			meshGenerator.FillLateVertexData(mesh);
			return true;
		}

		protected void EnableRenderers()
		{
			if ((bool)meshRenderer)
			{
				meshRenderer.enabled = true;
			}
		}

		protected void DisableRenderers()
		{
			if ((bool)meshRenderer)
			{
				meshRenderer.enabled = false;
			}
		}

		protected virtual void AssignMeshAtRenderer(ExposedList<SubmeshInstruction> workingSubmeshInstructions, MeshRendererBuffers.SmartMesh currentSmartMesh)
		{
			Mesh mesh = currentSmartMesh.mesh;
			AssignMeshAtRenderer(mesh);
		}

		protected virtual void AssignMeshAtRenderer(Mesh mesh)
		{
			if (meshFilter != null)
			{
				meshFilter.sharedMesh = mesh;
			}
			if (meshRenderer != null)
			{
				meshRenderer.sharedMaterials = rendererBuffers.sharedMaterials;
			}
			if (fixDrawOrder && meshRenderer.sharedMaterials.Length > 2)
			{
				SetMaterialSettingsToFixDrawOrder();
			}
		}

		protected void ClearMeshAtRenderer()
		{
			if (meshFilter == null)
			{
				meshFilter = GetComponent<MeshFilter>();
			}
			if (meshFilter != null)
			{
				meshFilter.sharedMesh = null;
			}
		}

		public void FindAndApplySeparatorSlots(string startsWith, bool clearExistingSeparators = true, bool updateStringArray = false)
		{
			if (!string.IsNullOrEmpty(startsWith))
			{
				FindAndApplySeparatorSlots((string slotName) => slotName.StartsWith(startsWith), clearExistingSeparators, updateStringArray);
			}
		}

		public void FindAndApplySeparatorSlots(Func<string, bool> slotNamePredicate, bool clearExistingSeparators = true, bool updateStringArray = false)
		{
			if (slotNamePredicate == null || !valid)
			{
				return;
			}
			if (clearExistingSeparators)
			{
				separatorSlots.Clear();
			}
			foreach (Slot slot in skeleton.Slots)
			{
				if (slotNamePredicate(slot.Data.Name))
				{
					separatorSlots.Add(slot);
				}
			}
			if (!updateStringArray)
			{
				return;
			}
			List<string> list = new List<string>();
			foreach (Slot slot2 in skeleton.Slots)
			{
				string text = slot2.Data.Name;
				if (slotNamePredicate(text))
				{
					list.Add(text);
				}
			}
			if (!clearExistingSeparators)
			{
				string[] array = separatorSlotNames;
				foreach (string item in array)
				{
					list.Add(item);
				}
			}
			separatorSlotNames = list.ToArray();
		}

		public void ReapplySeparatorSlotNames()
		{
			if (!valid)
			{
				return;
			}
			separatorSlots.Clear();
			int i = 0;
			for (int num = separatorSlotNames.Length; i < num; i++)
			{
				Slot slot = skeleton.FindSlot(separatorSlotNames[i]);
				if (slot != null)
				{
					separatorSlots.Add(slot);
				}
			}
		}

		protected virtual void UpdateUsedMaterialsForRenderers(ExposedList<SubmeshInstruction> instructions)
		{
			rendererBuffers.UpdateSharedMaterialsArray();
			ConfigureMaterials(instructions);
			materialsNeedUpdate = false;
		}

		public virtual void ConfigureMaterials(Material[] sharedMaterials, ExposedList<SubmeshInstruction> instructions)
		{
			if (customMaterialOverride.Count > 0)
			{
				int i = 0;
				for (int num = sharedMaterials.Length; i < num; i++)
				{
					Material material = sharedMaterials[i];
					if (!(material == null) && customMaterialOverride.TryGetValue(material, out var value))
					{
						sharedMaterials[i] = value;
					}
				}
			}
			if (maskInteraction == SpriteMaskInteraction.VisibleInsideMask)
			{
				if (insideMaskMaterials == null || insideMaskMaterials.Length == 0)
				{
					InitSpriteMaskMaterialsMaskMode(ref insideMaskMaterials, this, "InsideMask", CompareFunction.LessEqual);
					if (insideMaskMaterials == null)
					{
						return;
					}
				}
				MaterialOverrideSet[] array = insideMaskMaterials;
				for (int j = 0; j < array.Length; j++)
				{
					array[j].ApplyOverrideTo(sharedMaterials);
				}
			}
			else
			{
				if (maskInteraction != SpriteMaskInteraction.VisibleOutsideMask)
				{
					return;
				}
				if (outsideMaskMaterials == null || outsideMaskMaterials.Length == 0)
				{
					InitSpriteMaskMaterialsMaskMode(ref outsideMaskMaterials, this, "OutsideMask", CompareFunction.Greater);
					if (outsideMaskMaterials == null)
					{
						return;
					}
				}
				MaterialOverrideSet[] array = outsideMaskMaterials;
				for (int j = 0; j < array.Length; j++)
				{
					array[j].ApplyOverrideTo(sharedMaterials);
				}
			}
		}

		protected virtual void ConfigureMaterials(ExposedList<SubmeshInstruction> instructions)
		{
			ConfigureMaterials(rendererBuffers.sharedMaterials, instructions);
		}

		private void InitSpriteMaskMaterialsMaskMode(ref MaterialOverrideSet[] maskMaterials, SkeletonRenderer skeletonRenderer, string overrideSetName, CompareFunction maskFunction)
		{
			AtlasAssetBase[] atlasAssets = skeletonRenderer.skeletonDataAsset.atlasAssets;
			int num = atlasAssets.Length;
			if (maskMaterials == null || maskMaterials.Length != num)
			{
				maskMaterials = new MaterialOverrideSet[num];
			}
			int i = 0;
			for (int num2 = num; i < num2; i++)
			{
				AtlasAssetBase atlasAssetBase = atlasAssets[i];
				maskMaterials[i] = atlasAssetBase.GetMaterialOverrideSet(overrideSetName);
				if (maskMaterials[i] == null)
				{
					maskMaterials[i] = InitSpriteMaskOverrideSet(atlasAssetBase, overrideSetName, maskFunction);
				}
			}
		}

		private static MaterialOverrideSet InitSpriteMaskOverrideSet(AtlasAssetBase atlasAsset, string overrideSetName, CompareFunction maskFunction)
		{
			MaterialOverrideSet materialOverrideSet = atlasAsset.AddMaterialOverrideSet(overrideSetName);
			foreach (Material material2 in atlasAsset.Materials)
			{
				if (!(material2 == null))
				{
					Material material = new Material(material2);
					material.name += overrideSetName;
					material.SetFloat(STENCIL_COMP_PARAM_ID, (float)maskFunction);
					materialOverrideSet.AddOverride(material2, material);
				}
			}
			return materialOverrideSet;
		}

		private void SetMaterialSettingsToFixDrawOrder()
		{
			if (reusedPropertyBlock == null)
			{
				reusedPropertyBlock = new MaterialPropertyBlock();
			}
			bool flag = meshRenderer.HasPropertyBlock();
			if (flag)
			{
				meshRenderer.GetPropertyBlock(reusedPropertyBlock);
			}
			for (int i = 0; i < meshRenderer.sharedMaterials.Length; i++)
			{
				if ((bool)meshRenderer.sharedMaterials[i])
				{
					if (!flag)
					{
						meshRenderer.GetPropertyBlock(reusedPropertyBlock, i);
					}
					reusedPropertyBlock.SetFloat(SUBMESH_DUMMY_PARAM_ID, i);
					meshRenderer.SetPropertyBlock(reusedPropertyBlock, i);
					meshRenderer.sharedMaterials[i].enableInstancing = false;
				}
			}
		}

		private void HandleOnDemandLoading()
		{
			AtlasAssetBase[] atlasAssets = skeletonDataAsset.atlasAssets;
			foreach (AtlasAssetBase atlasAssetBase in atlasAssets)
			{
				if (atlasAssetBase.TextureLoadingMode == AtlasAssetBase.LoadingMode.Normal)
				{
					continue;
				}
				atlasAssetBase.BeginCustomTextureLoading();
				Material[] sharedMaterials = rendererBuffers.sharedMaterials;
				int j = 0;
				for (int num = sharedMaterials.Length; j < num; j++)
				{
					Material overrideMaterial = null;
					atlasAssetBase.RequireTexturesLoaded(sharedMaterials[j], ref overrideMaterial);
					if (overrideMaterial != null)
					{
						sharedMaterials[j] = overrideMaterial;
					}
				}
				atlasAssetBase.EndCustomTextureLoading();
			}
		}

		public static SkeletonComponents<Renderer, Animation> NewSpineGameObject<Renderer, Animation>(SkeletonDataAsset skeletonDataAsset, bool quiet = false) where Renderer : MonoBehaviour, ISkeletonRenderer where Animation : SkeletonAnimationBase
		{
			return AddSpineComponents<Renderer, Animation>(new GameObject("New Spine GameObject"), skeletonDataAsset, quiet);
		}

		public static SkeletonComponents<Renderer, Animation> AddSpineComponents<Renderer, Animation>(GameObject gameObject, SkeletonDataAsset skeletonDataAsset, bool quiet = false) where Renderer : MonoBehaviour, ISkeletonRenderer where Animation : SkeletonAnimationBase
		{
			Renderer val = gameObject.AddComponent<Renderer>();
			if (skeletonDataAsset != null)
			{
				val.SkeletonDataAsset = skeletonDataAsset;
				val.Initialize(overwrite: false, quiet);
			}
			Animation val2 = gameObject.AddComponent<Animation>();
			if (skeletonDataAsset != null)
			{
				val2.Initialize(overwrite: false, quiet);
			}
			val.Animation = val2;
			return new SkeletonComponents<Renderer, Animation>(val, val2);
		}

		public virtual void MainThreadPrepareLateUpdateInternal()
		{
			if (valid && (updateMode == UpdateMode.FullUpdate || !wasMeshUpdatedAfterInit))
			{
				if (NeedsMainThreadRendererPreparation)
				{
					PrepareInstructionsAndRenderers();
				}
				if (generateMeshOverride != null)
				{
					generateMeshOverride(currentInstructions);
				}
			}
		}

		public virtual void LateUpdateImplementation(bool calledFromMainThread = true)
		{
			if (valid)
			{
				if (calledFromMainThread && skeletonAnimation != null)
				{
					skeletonAnimation.UpdateOncePerFrame(0f);
				}
				if ((updateMode == UpdateMode.FullUpdate || !wasMeshUpdatedAfterInit) && (!calledFromMainThread || NeedsToGenerateMesh))
				{
					UpdateMesh(calledFromMainThread);
				}
			}
		}
	}
}
