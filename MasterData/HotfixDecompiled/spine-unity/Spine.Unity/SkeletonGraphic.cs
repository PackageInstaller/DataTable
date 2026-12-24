namespace Spine.Unity
{
	[ExecuteAlways]
	[DefaultExecutionOrder(1)]
	[RequireComponent(typeof(CanvasRenderer), typeof(RectTransform))]
	[DisallowMultipleComponent]
	[AddComponentMenu("Spine/SkeletonGraphic (Unity UI Canvas)")]
	[HelpURL("https://esotericsoftware.com/spine-unity-main-components#SkeletonGraphic-Component")]
	public class SkeletonGraphic : MaskableGraphic, ISkeletonRenderer, ISkeletonComponent, IHasModifyableSkeletonDataAsset, IHasSkeletonDataAsset, ISpineComponent, ISkeletonRendererEvents, IThreadedRenderer, IUpgradable
	{
		public enum LayoutMode
		{
			None,
			WidthControlsHeight,
			HeightControlsWidth,
			FitInParent,
			EnvelopeParent
		}

		public delegate void MeshAssignmentDelegateSingle(Mesh mesh, Material graphicMaterial, Texture texture);

		public delegate void MeshAssignmentDelegateMultiple(int meshCount, Mesh[] meshes, Material[] graphicMaterials, Texture[] textures);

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

		public const string SeparatorPartGameObjectName = "Part";

		[SerializeField]
		[FormerlySerializedAs("m_Color")]
		protected Color m_SkeletonColor = Color.white;

		public bool freeze;

		public bool allowMultipleCanvasRenderers;

		public bool updateSeparatorPartLocation = true;

		public bool updateSeparatorPartScale;

		public Material additiveMaterial;

		public Material multiplyMaterial;

		public Material screenMaterial;

		public bool forceAdditiveMaterial;

		protected float meshScale = 1f;

		protected Vector2 meshOffset = Vector2.zero;

		public LayoutMode layoutScaleMode;

		[SerializeField]
		protected Vector2 referenceSize = Vector2.one;

		[SerializeField]
		protected Vector2 pivotOffset = Vector2.zero;

		[SerializeField]
		protected float referenceScale = 1f;

		[SerializeField]
		protected float layoutScale = 1f;

		protected Vector2 threadedRectTransformSize = Vector2.zero;

		protected float canvasReferencePixelsPerUnit = 100f;

		protected ExposedList<MeshGenerator> meshGenerators = new ExposedList<MeshGenerator> { null };

		[NonSerialized]
		private readonly MeshRendererBuffers rendererBuffers = new MeshRendererBuffers();

		public List<CanvasRenderer> canvasRenderers = new List<CanvasRenderer>();

		protected List<SkeletonSubmeshGraphic> submeshGraphics = new List<SkeletonSubmeshGraphic>();

		protected int usedRenderersCount;

		protected readonly ExposedList<Mesh> meshes = new ExposedList<Mesh>();

		private readonly ExposedList<Texture> usedTextures = new ExposedList<Texture>();

		[NonSerialized]
		private readonly Dictionary<Texture, Texture> customTextureOverride = new Dictionary<Texture, Texture>();

		[NonSerialized]
		private readonly Dictionary<Texture, Material> customMaterialOverride = new Dictionary<Texture, Material>();

		[SerializeField]
		protected List<Transform> separatorParts = new List<Transform>();

		public bool disableMeshAssignmentOnOverride = true;

		protected const bool EditReferenceRect = false;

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

		public override Color color
		{
			get
			{
				return m_SkeletonColor;
			}
			set
			{
				m_SkeletonColor = value;
			}
		}

		public override Texture mainTexture
		{
			get
			{
				if (usedTextures.Items.Length != 0)
				{
					return usedTextures.Items[0];
				}
				return base.mainTexture;
			}
		}

		public Texture OverrideTexture
		{
			get
			{
				customTextureOverride.TryGetValue(Texture2D.whiteTexture, out var value);
				return value;
			}
			set
			{
				customTextureOverride[Texture2D.whiteTexture] = value;
				SetMainRendererTexture(value);
				materialsNeedUpdate = true;
			}
		}

		protected bool HasMaterialOrTextureOverride
		{
			get
			{
				if (customMaterialOverride.Count <= 0 && customSlotMaterials.Count <= 0)
				{
					return customTextureOverride.Count > 0;
				}
				return true;
			}
		}

		protected bool HasMaterialOverride
		{
			get
			{
				if (customMaterialOverride.Count <= 0)
				{
					return customSlotMaterials.Count > 0;
				}
				return true;
			}
		}

		public Dictionary<Texture, Texture> CustomTextureOverride
		{
			get
			{
				materialsNeedUpdate = true;
				return customTextureOverride;
			}
		}

		public Dictionary<Texture, Material> CustomMaterialOverride
		{
			get
			{
				materialsNeedUpdate = true;
				return customMaterialOverride;
			}
		}

		public List<Transform> SeparatorParts => separatorParts;

		public ExposedList<Mesh> MeshesMultipleCanvasRenderers => meshes;

		public Material[] MaterialsMultipleCanvasRenderers => rendererBuffers.sharedMaterials;

		public ExposedList<Texture> TexturesMultipleCanvasRenderers => usedTextures;

		public float CanvasReferencePixelsPerUnit => canvasReferencePixelsPerUnit;

		public virtual bool NeedsMainThreadRendererPreparation
		{
			get
			{
				if (!allowMultipleCanvasRenderers && canvasRenderers.Count <= 0 && generateMeshOverride == null)
				{
					return OnInstructionsPrepared != null;
				}
				return true;
			}
		}

		public SkeletonClipping SkeletonClipping => meshGenerators.Items[0].SkeletonClipping;

		public bool Freeze
		{
			get
			{
				return freeze;
			}
			set
			{
				freeze = value;
			}
		}

		public float MeshScale => meshScale;

		public Vector2 MeshOffset => meshOffset;

		protected bool UsesSingleSubmesh => !allowMultipleCanvasRenderers;

		protected bool NeedsToGenerateMesh => !freeze;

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

		private event MeshAssignmentDelegateSingle assignMeshOverrideSingle;

		private event MeshAssignmentDelegateMultiple assignMeshOverrideMultiple;

		public event MeshAssignmentDelegateSingle AssignMeshOverrideSingleRenderer
		{
			add
			{
				assignMeshOverrideSingle += value;
				if (disableMeshAssignmentOnOverride && assignMeshOverrideSingle != null)
				{
					Initialize(overwrite: false);
				}
			}
			remove
			{
				assignMeshOverrideSingle -= value;
				if (disableMeshAssignmentOnOverride && assignMeshOverrideSingle == null)
				{
					Initialize(overwrite: false);
				}
			}
		}

		public event MeshAssignmentDelegateMultiple AssignMeshOverrideMultipleRenderers
		{
			add
			{
				assignMeshOverrideMultiple += value;
				if (disableMeshAssignmentOnOverride && assignMeshOverrideMultiple != null)
				{
					Initialize(overwrite: false);
				}
			}
			remove
			{
				assignMeshOverrideMultiple -= value;
				if (disableMeshAssignmentOnOverride && assignMeshOverrideMultiple == null)
				{
					Initialize(overwrite: false);
				}
			}
		}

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

		protected override void Awake()
		{
			base.Awake();
			MeshGenerator.InitializeGlobalSettings();
			if (meshGenerators.Items[0] == null)
			{
				meshGenerators.Items[0] = new MeshGenerator();
			}
			canvasReferencePixelsPerUnit = ((canvas == null) ? 100f : canvas.referencePixelsPerUnit);
			onCullStateChanged.AddListener(OnCullStateChanged);
			m_OnDirtyMaterialCallback = (UnityAction)Delegate.Combine(m_OnDirtyMaterialCallback, (UnityAction)(() =>
			{
				materialsNeedUpdate = true;
			}));
			SyncSubmeshGraphicsWithCanvasRenderers();
			if (!valid)
			{
				Initialize(overwrite: false);
				updateMode = updateWhenInvisible;
				if (!valid)
				{
					return;
				}
			}
			Rebuild(CanvasUpdate.PreRender);
		}

		public void Initialize(bool overwrite, bool quiet = false)
		{
			if (!valid || overwrite)
			{
				skeletonAnimation = GetComponent<ISkeletonAnimation>();
				if (skeletonAnimation != null)
				{
					skeletonAnimation.EnsureRendererEventsSubscribed();
				}
				InitializeCommon(overwrite, quiet);
				SetMaterialDirty();
				if (valid)
				{
					EnsureUsedTexturesCount(1);
					usedTextures.Items[0] = skeletonDataAsset.atlasAssets[0].PrimaryMaterial.mainTexture;
					canvasRenderer.SetTexture(mainTexture);
				}
			}
		}

		public void Clear()
		{
			ClearMeshAtRenderer();
			ClearCommon();
			DestroyMeshes();
			usedTextures.Clear();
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

		protected override void OnEnable()
		{
			base.OnEnable();
			if (Application.isPlaying && UsesThreadedMeshGeneration && !isUpdatedExternally)
			{
				SkeletonUpdateSystem instance = SkeletonUpdateSystem.Instance;
				if ((bool)instance)
				{
					instance.RegisterForUpdate(this);
				}
			}
		}

		protected override void OnDisable()
		{
			base.OnDisable();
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
			foreach (CanvasRenderer canvasRenderer in canvasRenderers)
			{
				canvasRenderer.Clear();
			}
		}

		protected override void OnDestroy()
		{
			ClearSkeletonState();
			rendererBuffers.Dispose();
			valid = false;
		}

		protected void OnCullStateChanged(bool culled)
		{
			if (culled)
			{
				OnBecameInvisible();
			}
			else
			{
				OnBecameVisible();
			}
		}

		protected void OnBecameVisible()
		{
			UpdateMode updateMode = this.updateMode;
			this.updateMode = UpdateMode.FullUpdate;
			if (isActiveAndEnabled && updateMode != UpdateMode.FullUpdate)
			{
				if (skeletonAnimation != null)
				{
					skeletonAnimation.UpdateOncePerFrame(0f);
				}
				LateUpdate();
			}
		}

		protected void OnBecameInvisible()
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

		public override void Rebuild(CanvasUpdate update)
		{
			base.Rebuild(update);
			if (valid && !canvasRenderer.cull)
			{
				if (update == CanvasUpdate.PreRender)
				{
					PrepareInstructionsAndRenderers(isInRebuild: true);
					updateTriangles = UpdateBuffersToInstructions();
					requiresMeshBufferAssignmentMainThread = false;
					SetCurrentRectSize();
					UpdateMeshAndMaterialsToBuffers();
				}
				if (allowMultipleCanvasRenderers)
				{
					canvasRenderer.Clear();
				}
			}
		}

		public bool GetMeshBoundsSingleRenderer(ref Bounds bounds)
		{
			Mesh currentMesh = GetCurrentMesh();
			if (currentMesh == null || currentMesh.vertexCount == 0 || currentMesh.bounds.size == Vector3.zero)
			{
				return false;
			}
			currentMesh.RecalculateBounds();
			bounds = currentMesh.bounds;
			return true;
		}

		public bool GetMeshBoundsMultipleRenderers(ref Bounds bounds)
		{
			bool flag = false;
			Mesh[] items = meshes.Items;
			Bounds bounds2 = default;
			for (int i = 0; i < meshes.Count; i++)
			{
				Mesh mesh = items[i];
				if (!(mesh == null) && mesh.vertexCount != 0)
				{
					mesh.RecalculateBounds();
					Bounds bounds3 = mesh.bounds;
					if (flag)
					{
						bounds2.Encapsulate(bounds3);
						continue;
					}
					flag = true;
					bounds2 = bounds3;
				}
			}
			if (!flag || bounds2.size == Vector3.zero)
			{
				return false;
			}
			bounds = bounds2;
			return true;
		}

		public bool MatchRectTransformWithBounds()
		{
			if (skeletonAnimation != null)
			{
				skeletonAnimation.UpdateOncePerFrame(0f);
			}
			UpdateMesh();
			Vector2 vector = new Vector2(50f, 50f);
			Bounds bounds = new Bounds(vector * 0.5f, vector);
			bool result = (allowMultipleCanvasRenderers ? GetMeshBoundsMultipleRenderers(ref bounds) : GetMeshBoundsSingleRenderer(ref bounds));
			SetRectTransformBounds(bounds);
			return result;
		}

		private void SetRectTransformBounds(Bounds combinedBounds)
		{
			Vector3 size = combinedBounds.size;
			Vector3 center = combinedBounds.center;
			Vector2 pivot = new Vector2(0.5f - center.x / size.x, 0.5f - center.y / size.y);
			SetRectTransformSize(this, size);
			rectTransform.pivot = pivot;
			foreach (Transform separatorPart in separatorParts)
			{
				RectTransform component = separatorPart.GetComponent<RectTransform>();
				if ((bool)component)
				{
					SetRectTransformSize(component, size);
					component.pivot = pivot;
				}
			}
			foreach (SkeletonSubmeshGraphic submeshGraphic in submeshGraphics)
			{
				SetRectTransformSize(submeshGraphic, size);
				submeshGraphic.rectTransform.pivot = pivot;
			}
			referenceSize = size;
			referenceScale *= layoutScale;
			layoutScale = 1f;
		}

		public static void SetRectTransformSize(Graphic target, Vector2 size)
		{
			SetRectTransformSize(target.rectTransform, size);
		}

		public static void SetRectTransformSize(RectTransform targetRectTransform, Vector2 size)
		{
			Vector2 b = Vector2.zero;
			if (targetRectTransform.parent != null)
			{
				RectTransform component = targetRectTransform.parent.GetComponent<RectTransform>();
				if ((bool)component)
				{
					b = component.rect.size;
				}
			}
			Vector2 vector = Vector2.Scale(targetRectTransform.anchorMax - targetRectTransform.anchorMin, b);
			targetRectTransform.sizeDelta = size - vector;
		}

		public void SetScaledPivotOffset(Vector2 pivotOffsetScaled)
		{
			pivotOffset = pivotOffsetScaled / GetLayoutScale(layoutScaleMode);
		}

		protected float GetLayoutScale(LayoutMode mode)
		{
			Vector2 currentRectSize = GetCurrentRectSize();
			mode = GetEffectiveLayoutMode(mode);
			return mode switch
			{
				LayoutMode.WidthControlsHeight => currentRectSize.x / referenceSize.x, 
				LayoutMode.HeightControlsWidth => currentRectSize.y / referenceSize.y, 
				_ => 1f, 
			};
		}

		protected LayoutMode GetEffectiveLayoutMode(LayoutMode mode)
		{
			Vector2 currentRectSize = GetCurrentRectSize();
			float num = referenceSize.x / referenceSize.y;
			float num2 = currentRectSize.x / currentRectSize.y;
			switch (mode)
			{
			case LayoutMode.FitInParent:
				mode = ((!(num2 > num)) ? LayoutMode.WidthControlsHeight : LayoutMode.HeightControlsWidth);
				break;
			case LayoutMode.EnvelopeParent:
				mode = ((num2 > num) ? LayoutMode.WidthControlsHeight : LayoutMode.HeightControlsWidth);
				break;
			}
			return mode;
		}

		public void SetCurrentRectSize()
		{
			threadedRectTransformSize = rectTransform.rect.size;
		}

		private Vector2 GetCurrentRectSize()
		{
			if (!IsUpdatedExternally)
			{
				return rectTransform.rect.size;
			}
			return threadedRectTransformSize;
		}

		protected void ClearMeshGenerator()
		{
			if (meshGenerators.Items[0] == null)
			{
				meshGenerators.Items[0] = new MeshGenerator();
			}
			meshGenerators.Items[0].Begin();
		}

		public Mesh GetCurrentMesh()
		{
			return rendererBuffers.GetCurrentMesh().mesh;
		}

		public bool HasMultipleSubmeshInstructions()
		{
			return RequiresMultipleSubmeshesByDrawOrder();
		}

		protected bool RequiresMultipleSubmeshesByDrawOrder()
		{
			if (!valid)
			{
				return false;
			}
			return MeshGenerator.RequiresMultipleSubmeshesByDrawOrder(skeleton);
		}

		public void PrepareInstructionsAndRenderers(bool isInRebuild = false)
		{
			skeleton.SetColor(color);
			if (UsesSingleSubmesh)
			{
				MeshGenerator.GenerateSingleSubmeshInstruction(currentInstructions, skeleton, skeletonDataAsset.atlasAssets[0].PrimaryMaterial);
				if (canvasRenderers.Count > 0)
				{
					DisableUnusedCanvasRenderers(0, isInRebuild);
				}
				usedRenderersCount = 0;
			}
			else
			{
				GenerateSkeletonRendererInstructions();
				int count = currentInstructions.submeshInstructions.Count;
				EnsureCanvasRendererCount(count);
				EnsureMeshesCount(count);
				EnsureUsedTexturesCount(count);
				EnsureSeparatorPartCount();
				PrepareRendererGameObjects(currentInstructions, isInRebuild);
			}
			if (OnInstructionsPrepared != null)
			{
				OnInstructionsPrepared(currentInstructions);
			}
		}

		protected virtual void GenerateSkeletonRendererInstructions()
		{
			MeshGenerator.GenerateSkeletonRendererInstruction(currentInstructions, skeleton, customSlotMaterials, enableSeparatorSlots ? separatorSlots : null, enableSeparatorSlots && separatorSlots.Count > 0);
		}

		protected void EnsureCanvasRendererCount(int targetCount)
		{
			for (int i = canvasRenderers.Count; i < targetCount; i++)
			{
				GameObject gameObject = new GameObject($"Renderer{i}", typeof(RectTransform));
				gameObject.transform.SetParent(transform, worldPositionStays: false);
				gameObject.transform.localPosition = Vector3.zero;
				CanvasRenderer item = gameObject.AddComponent<CanvasRenderer>();
				canvasRenderers.Add(item);
				SkeletonSubmeshGraphic skeletonSubmeshGraphic = gameObject.AddComponent<SkeletonSubmeshGraphic>();
				skeletonSubmeshGraphic.maskable = maskable;
				skeletonSubmeshGraphic.raycastTarget = false;
				skeletonSubmeshGraphic.rectTransform.pivot = rectTransform.pivot;
				skeletonSubmeshGraphic.rectTransform.anchorMin = Vector2.zero;
				skeletonSubmeshGraphic.rectTransform.anchorMax = Vector2.one;
				skeletonSubmeshGraphic.rectTransform.sizeDelta = Vector2.zero;
				submeshGraphics.Add(skeletonSubmeshGraphic);
			}
		}

		protected void EnsureMeshesCount(int targetCount)
		{
			int count = meshes.Count;
			meshes.EnsureCapacity(targetCount);
			for (int i = count; i < targetCount; i++)
			{
				meshes.Add(SpineMesh.NewSkeletonMesh());
			}
		}

		protected void DestroyMeshes()
		{
			foreach (Mesh mesh in meshes)
			{
				UnityEngine.Object.Destroy(mesh);
			}
			meshes.Clear();
		}

		protected void EnsureGeneratorCount(int targetCount)
		{
			int count = meshGenerators.Count;
			meshGenerators.EnsureCapacity(targetCount);
			for (int i = count; i < targetCount; i++)
			{
				meshGenerators.Add(new MeshGenerator());
			}
		}

		protected void EnsureUsedTexturesCount(int targetCount)
		{
			int count = usedTextures.Count;
			usedTextures.EnsureCapacity(targetCount);
			for (int i = count; i < targetCount; i++)
			{
				usedTextures.Add(null);
			}
		}

		protected void PrepareRendererGameObjects(SkeletonRendererInstruction currentInstructions, bool isInRebuild = false)
		{
			int count = currentInstructions.submeshInstructions.Count;
			DisableUnusedCanvasRenderers(count, isInRebuild);
			Transform transform = ((separatorParts.Count == 0) ? base.transform : separatorParts[0]);
			if (updateSeparatorPartLocation)
			{
				for (int i = 0; i < separatorParts.Count; i++)
				{
					Transform transform2 = separatorParts[i];
					if (!(transform2 == null))
					{
						transform2.position = base.transform.position;
						transform2.rotation = base.transform.rotation;
					}
				}
			}
			if (updateSeparatorPartScale)
			{
				Vector3 lossyScale = base.transform.lossyScale;
				for (int j = 0; j < separatorParts.Count; j++)
				{
					Transform transform3 = separatorParts[j];
					if (!(transform3 == null))
					{
						Transform parent = transform3.parent;
						Vector3 vector = ((parent == null) ? Vector3.one : parent.lossyScale);
						transform3.localScale = new Vector3((vector.x == 0f) ? 1f : (lossyScale.x / vector.x), (vector.y == 0f) ? 1f : (lossyScale.y / vector.y), (vector.z == 0f) ? 1f : (lossyScale.z / vector.z));
					}
				}
			}
			int num = 0;
			int num2 = 0;
			for (int k = 0; k < count; k++)
			{
				CanvasRenderer canvasRenderer = canvasRenderers[k];
				if (canvasRenderer != null)
				{
					if (k >= usedRenderersCount)
					{
						canvasRenderer.gameObject.SetActive(value: true);
					}
					if (canvasRenderer.transform.parent != transform.transform && !isInRebuild)
					{
						canvasRenderer.transform.SetParent(transform.transform, worldPositionStays: false);
					}
					int num3 = num2++;
					if (canvasRenderer.transform.GetSiblingIndex() != num3)
					{
						canvasRenderer.transform.SetSiblingIndex(num3);
					}
				}
				SkeletonSubmeshGraphic skeletonSubmeshGraphic = submeshGraphics[k];
				if (skeletonSubmeshGraphic != null)
				{
					RectTransform rectTransform = skeletonSubmeshGraphic.rectTransform;
					rectTransform.localPosition = Vector3.zero;
					rectTransform.pivot = base.rectTransform.pivot;
					rectTransform.anchorMin = Vector2.zero;
					rectTransform.anchorMax = Vector2.one;
					rectTransform.sizeDelta = Vector2.zero;
				}
				if (currentInstructions.submeshInstructions.Items[k].forceSeparate)
				{
					num2 = 0;
					transform = separatorParts[++num];
				}
			}
			usedRenderersCount = count;
		}

		protected void DisableUnusedCanvasRenderers(int usedCount, bool isInRebuild = false)
		{
			for (int i = usedCount; i < canvasRenderers.Count; i++)
			{
				canvasRenderers[i].Clear();
				if (!isInRebuild)
				{
					canvasRenderers[i].gameObject.SetActive(value: false);
				}
			}
		}

		protected virtual bool FillBuffersFromSubmeshInstructions(ExposedList<SubmeshInstruction> workingSubmeshInstructions, MeshRendererBuffers.SmartMesh currentSmartMesh, bool updateTriangles)
		{
			if (UsesSingleSubmesh)
			{
				return FillSingleBufferFromInstructions(workingSubmeshInstructions, currentSmartMesh, updateTriangles);
			}
			int count = currentInstructions.submeshInstructions.Count;
			currentSmartMesh.instructionUsed.Set(currentInstructions);
			EnsureGeneratorCount(count);
			UpdateMeshScaleAndOffset();
			for (int i = 0; i < count; i++)
			{
				MeshGenerator meshGenerator = meshGenerators.Items[i];
				meshGenerator.settings = meshSettings;
				SubmeshInstruction instruction = currentInstructions.submeshInstructions.Items[i];
				meshGenerator.Begin();
				meshGenerator.AddSubmesh(instruction);
				ScaleAndOffsetGeneratorMesh(i);
				IssueOnPostProcessVertices(meshGenerator.Buffers);
			}
			return true;
		}

		protected virtual bool FillSingleBufferFromInstructions(ExposedList<SubmeshInstruction> workingSubmeshInstructions, MeshRendererBuffers.SmartMesh currentSmartMesh, bool updateTriangles)
		{
			UpdateMeshScaleAndOffset();
			MeshGenerator meshGenerator = meshGenerators.Items[0];
			meshGenerator.settings = meshSettings;
			meshGenerator.Begin();
			if (!currentInstructions.hasActiveClipping || workingSubmeshInstructions.Count == 0)
			{
				meshGenerator.BuildMeshWithArrays(currentInstructions, updateTriangles);
			}
			else
			{
				meshGenerator.AddSubmesh(workingSubmeshInstructions.Items[0], updateTriangles);
			}
			ScaleAndOffsetGeneratorMesh();
			currentSmartMesh.instructionUsed.Set(currentInstructions);
			IssueOnPostProcessVertices(meshGenerator.Buffers);
			return true;
		}

		protected virtual bool FillMeshFromBuffers(MeshRendererBuffers.SmartMesh currentSmartMesh, bool updateTriangles)
		{
			if (UsesSingleSubmesh)
			{
				MeshGenerator meshGenerator = meshGenerators.Items[0];
				Mesh mesh = currentSmartMesh.mesh;
				meshGenerator.FillVertexData(mesh);
				if (updateTriangles)
				{
					meshGenerator.FillTriangles(mesh);
				}
				meshGenerator.FillLateVertexData(mesh);
			}
			else
			{
				int count = currentInstructions.submeshInstructions.Count;
				EnsureMeshesCount(count);
				Mesh[] items = meshes.Items;
				for (int i = 0; i < count; i++)
				{
					MeshGenerator meshGenerator2 = meshGenerators.Items[i];
					Mesh mesh2 = items[i];
					if (meshGenerator2.VertexCount <= 0)
					{
						mesh2.Clear();
						continue;
					}
					meshGenerator2.FillVertexData(mesh2);
					meshGenerator2.FillTriangles(mesh2);
					meshGenerator2.FillLateVertexData(mesh2);
				}
			}
			return true;
		}

		protected void UpdateMeshScaleAndOffset()
		{
			meshScale = CanvasReferencePixelsPerUnit;
			if (layoutScaleMode != LayoutMode.None)
			{
				meshScale *= referenceScale;
				layoutScale = GetLayoutScale(layoutScaleMode);
				meshScale *= layoutScale;
				meshOffset = pivotOffset * layoutScale;
			}
			else
			{
				meshOffset = pivotOffset;
			}
		}

		protected void ScaleAndOffsetGeneratorMesh(int submeshIndex = 0)
		{
			if (meshOffset == Vector2.zero)
			{
				if (meshScale != 1f)
				{
					meshGenerators.Items[submeshIndex].ScaleVertexData(meshScale);
				}
			}
			else
			{
				meshGenerators.Items[submeshIndex].ScaleAndOffsetVertexData(meshScale, meshOffset);
			}
		}

		protected void EnableRenderers()
		{
		}

		protected void DisableRenderers()
		{
		}

		public void TrimRenderers()
		{
			List<CanvasRenderer> list = new List<CanvasRenderer>();
			foreach (CanvasRenderer canvasRenderer in canvasRenderers)
			{
				if (canvasRenderer.gameObject.activeSelf)
				{
					list.Add(canvasRenderer);
				}
				else
				{
					UnityEngine.Object.Destroy(canvasRenderer.gameObject);
				}
			}
			canvasRenderers = list;
			SyncSubmeshGraphicsWithCanvasRenderers();
		}

		protected void SyncSubmeshGraphicsWithCanvasRenderers()
		{
			submeshGraphics.Clear();
			foreach (CanvasRenderer canvasRenderer in canvasRenderers)
			{
				SkeletonSubmeshGraphic skeletonSubmeshGraphic = canvasRenderer.GetComponent<SkeletonSubmeshGraphic>();
				if (skeletonSubmeshGraphic == null)
				{
					skeletonSubmeshGraphic = canvasRenderer.gameObject.AddComponent<SkeletonSubmeshGraphic>();
					skeletonSubmeshGraphic.maskable = maskable;
					skeletonSubmeshGraphic.raycastTarget = false;
				}
				submeshGraphics.Add(skeletonSubmeshGraphic);
			}
		}

		protected virtual void AssignMeshAtRenderer(ExposedList<SubmeshInstruction> workingSubmeshInstructions, MeshRendererBuffers.SmartMesh currentSmartMesh)
		{
			if (!allowMultipleCanvasRenderers)
			{
				AssignMeshAtRenderer(currentSmartMesh.mesh);
			}
			else
			{
				AssignMeshesAtMultipleCanvasRenderers(workingSubmeshInstructions.Count, meshes.Items);
			}
		}

		protected virtual void AssignMeshAtRenderer(Mesh mesh)
		{
			if (assignMeshOverrideSingle != null)
			{
				assignMeshOverrideSingle(mesh, canvasRenderer.GetMaterial(), mainTexture);
			}
			int num;
			if (assignMeshOverrideSingle != null)
			{
				num = ((!disableMeshAssignmentOnOverride) ? 1 : 0);
				if (num == 0)
				{
					canvasRenderer.SetMesh(null);
					goto IL_0056;
				}
			}
			else
			{
				num = 1;
			}
			canvasRenderer.SetMesh(mesh);
			goto IL_0056;
			IL_0056:
			if (num != 0)
			{
				canvasRenderer.SetTexture(usedTextures.Items[0]);
			}
		}

		protected void AssignMeshesAtMultipleCanvasRenderers(int numMeshes, Mesh[] meshes)
		{
			Material[] sharedMaterials = rendererBuffers.sharedMaterials;
			Texture[] items = usedTextures.Items;
			bool flag = assignMeshOverrideSingle == null || !disableMeshAssignmentOnOverride;
			for (int i = 0; i < numMeshes; i++)
			{
				CanvasRenderer canvasRenderer = canvasRenderers[i];
				if (sharedMaterials[i] == null)
				{
					canvasRenderer.Clear();
					continue;
				}
				if (assignMeshOverrideSingle == null || !disableMeshAssignmentOnOverride)
				{
					canvasRenderer.SetMesh(meshes[i]);
				}
				else
				{
					canvasRenderer.SetMesh(null);
				}
				canvasRenderer.materialCount = 1;
				if (flag)
				{
					canvasRenderer.SetMaterial(sharedMaterials[i], items[i]);
				}
			}
			if (assignMeshOverrideMultiple != null)
			{
				assignMeshOverrideMultiple(numMeshes, meshes, sharedMaterials, items);
			}
		}

		protected void ClearMeshAtRenderer()
		{
			canvasRenderer.Clear();
			for (int i = 0; i < canvasRenderers.Count; i++)
			{
				canvasRenderers[i].Clear();
			}
		}

		protected void SetMainRendererTexture(Texture texture)
		{
			canvasRenderer.SetTexture(texture);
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

		protected void EnsureSeparatorPartCount()
		{
			int num = separatorSlots.Count + 1;
			if (num != 1)
			{
				for (int i = separatorParts.Count; i < num; i++)
				{
					GameObject gameObject = new GameObject(string.Format("{0}[{1}]", "Part", i), typeof(RectTransform));
					gameObject.transform.SetParent(transform, worldPositionStays: false);
					RectTransform component = gameObject.transform.GetComponent<RectTransform>();
					component.localPosition = Vector3.zero;
					component.pivot = rectTransform.pivot;
					component.anchorMin = Vector2.zero;
					component.anchorMax = Vector2.one;
					component.sizeDelta = Vector2.zero;
					separatorParts.Add(gameObject.transform);
				}
			}
		}

		protected void UpdateSeparatorPartParents()
		{
			int num = separatorSlots.Count + 1;
			if (num == 1)
			{
				num = 0;
				for (int i = 0; i < canvasRenderers.Count; i++)
				{
					CanvasRenderer canvasRenderer = canvasRenderers[i];
					if (canvasRenderer.transform.parent.name.Contains("Part"))
					{
						canvasRenderer.transform.SetParent(transform, worldPositionStays: false);
						canvasRenderer.transform.localPosition = Vector3.zero;
					}
				}
			}
			for (int j = 0; j < separatorParts.Count; j++)
			{
				bool active = j < num;
				separatorParts[j].gameObject.SetActive(active);
			}
		}

		protected virtual void UpdateUsedMaterialsForRenderers(ExposedList<SubmeshInstruction> instructions)
		{
			rendererBuffers.UpdateSharedMaterialsArray();
			ConfigureMaterialsAndTextures(instructions);
			materialsNeedUpdate = false;
		}

		protected virtual void ConfigureMaterialsAndTextures(ExposedList<SubmeshInstruction> instructions)
		{
			Material[] sharedMaterials = rendererBuffers.sharedMaterials;
			Texture[] items = usedTextures.Items;
			SubmeshInstruction[] items2 = instructions.Items;
			if (sharedMaterials.Length != 0)
			{
				sharedMaterials[0] = this.material;
			}
			Material material = materialForRendering;
			bool flag = customSlotMaterials.Count > 0;
			int i = 0;
			for (int num = sharedMaterials.Length; i < num; i++)
			{
				SubmeshInstruction submeshInstruction = items2[i];
				Material material2 = submeshInstruction.material;
				if (material2 == null)
				{
					items[i] = null;
					sharedMaterials[i] = null;
					continue;
				}
				items[i] = material2.mainTexture;
				bool flag2 = flag && customSlotMaterials.ContainsValue(material2);
				sharedMaterials[i] = (flag2 ? material2 : material);
				if (flag2)
				{
					Slot slot = skeleton.DrawOrder.AppliedPose.Items[submeshInstruction.startSlot];
					Texture originalSlotTexture = GetOriginalSlotTexture(slot);
					if ((bool)originalSlotTexture)
					{
						items[i] = originalSlotTexture;
					}
				}
			}
			BlendModeMaterials blendModeMaterials = skeletonDataAsset.blendModeMaterials;
			bool requiresBlendModeMaterials = blendModeMaterials.RequiresBlendModeMaterials;
			bool hasMaterialOrTextureOverride = HasMaterialOrTextureOverride;
			bool flag3 = HasPMAAdditiveSlots(instructions);
			bool pmaVertexColors = meshGenerators.Items[0].settings.pmaVertexColors;
			bool cullTransparentMesh = canvasRenderer.cullTransparentMesh;
			if (hasMaterialOrTextureOverride | requiresBlendModeMaterials | flag3)
			{
				int j = 0;
				for (int num2 = sharedMaterials.Length; j < num2; j++)
				{
					Material material3 = items2[j].material;
					if (material3 == null)
					{
						continue;
					}
					Texture texture = material3.mainTexture;
					bool flag4 = flag && customSlotMaterials.ContainsValue(material3);
					if (hasMaterialOrTextureOverride && texture != null)
					{
						if (!flag4 && customMaterialOverride.TryGetValue(texture, out var value))
						{
							sharedMaterials[j] = value;
						}
						if (customTextureOverride.TryGetValue(texture, out var value2) || customTextureOverride.TryGetValue(Texture2D.whiteTexture, out value2))
						{
							items[j] = value2;
						}
					}
					if (!flag4 && (requiresBlendModeMaterials | flag3))
					{
						bool allowCullTransparentMesh = true;
						Material blendModeMaterial = GetBlendModeMaterial(items2[j], blendModeMaterials, pmaVertexColors, ref allowCullTransparentMesh);
						if (blendModeMaterial != null)
						{
							sharedMaterials[j] = blendModeMaterial;
						}
						if (!UsesSingleSubmesh)
						{
							canvasRenderers[j].cullTransparentMesh = allowCullTransparentMesh && cullTransparentMesh;
						}
					}
				}
			}
			if (!UsesSingleSubmesh)
			{
				int k = 0;
				for (int num3 = sharedMaterials.Length; k < num3; k++)
				{
					if (sharedMaterials[k] != null)
					{
						sharedMaterials[k] = submeshGraphics[k].UpdateModifiedMaterial(sharedMaterials[k]);
					}
				}
			}
			else
			{
				canvasRenderer.SetMaterial((sharedMaterials.Length != 0) ? sharedMaterials[0] : this.material, usedTextures.Items[0]);
			}
		}

		protected Texture GetOriginalSlotTexture(Slot slot)
		{
			if (slot.AppliedPose.Attachment is IHasSequence { Sequence: var sequence })
			{
				TextureRegion region = sequence.GetRegion(sequence.ResolveIndex(slot.AppliedPose));
				if (region != null)
				{
					return ((Material)((AtlasRegion)region).page.rendererObject).mainTexture;
				}
			}
			return null;
		}

		protected bool HasPMAAdditiveSlots(ExposedList<SubmeshInstruction> instructions)
		{
			SubmeshInstruction[] items = instructions.Items;
			int i = 0;
			for (int count = instructions.Count; i < count; i++)
			{
				if (items[i].hasPMAAdditiveSlot)
				{
					return true;
				}
			}
			return false;
		}

		protected Material GetBlendModeMaterial(SubmeshInstruction instruction, BlendModeMaterials blendModeMaterials, bool pmaVertexColors, ref bool allowCullTransparentMesh)
		{
			BlendMode blendMode = blendModeMaterials.BlendModeForMaterial(instruction.material);
			Material result = null;
			if (blendMode == BlendMode.Normal)
			{
				if (instruction.hasPMAAdditiveSlot)
				{
					allowCullTransparentMesh = false;
				}
			}
			else if (blendMode == BlendMode.Additive)
			{
				if (pmaVertexColors)
				{
					allowCullTransparentMesh = false;
				}
				if ((bool)additiveMaterial && (!pmaVertexColors || forceAdditiveMaterial))
				{
					result = additiveMaterial;
				}
			}
			else if (blendMode == BlendMode.Multiply && (bool)multiplyMaterial)
			{
				result = multiplyMaterial;
			}
			else if (blendMode == BlendMode.Screen && (bool)screenMaterial)
			{
				result = screenMaterial;
			}
			return result;
		}

		public bool GetOverrideMaterial(Texture originalTexture, Material originalMaterial, out Material outMaterial)
		{
			if (!customMaterialOverride.TryGetValue(originalTexture, out outMaterial))
			{
				outMaterial = originalMaterial;
				return false;
			}
			return true;
		}

		public override Material GetModifiedMaterial(Material baseMaterial)
		{
			if (!HasMaterialOverride || allowMultipleCanvasRenderers)
			{
				return base.GetModifiedMaterial(baseMaterial);
			}
			Material[] sharedMaterials = rendererBuffers.sharedMaterials;
			if (sharedMaterials == null || sharedMaterials.Length == 0)
			{
				return base.GetModifiedMaterial(baseMaterial);
			}
			return base.GetModifiedMaterial(sharedMaterials[0]);
		}

		public bool GetOverrideTexture(Texture originalTexture, out Texture outTexture)
		{
			if (!customTextureOverride.TryGetValue(originalTexture, out outTexture) && !customTextureOverride.TryGetValue(Texture2D.whiteTexture, out outTexture))
			{
				outTexture = originalTexture;
				return false;
			}
			return true;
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
				Texture[] items = usedTextures.Items;
				int j = 0;
				for (int count = usedTextures.Count; j < count; j++)
				{
					Texture replacementTexture = null;
					atlasAssetBase.RequireTextureLoaded(items[j], ref replacementTexture, null);
					if ((bool)replacementTexture)
					{
						usedTextures.Items[j] = replacementTexture;
					}
				}
				atlasAssetBase.EndCustomTextureLoading();
			}
		}

		public static SkeletonComponents<SkeletonGraphic, SkeletonAnimation> NewSkeletonGraphicGameObject(SkeletonDataAsset skeletonDataAsset, Transform parent, Material material, bool quiet = false)
		{
			return NewSkeletonGraphicGameObject<SkeletonAnimation>(skeletonDataAsset, parent, material, quiet);
		}

		public static SkeletonComponents<SkeletonGraphic, Animation> NewSkeletonGraphicGameObject<Animation>(SkeletonDataAsset skeletonDataAsset, Transform parent, Material material, bool quiet = false) where Animation : SkeletonAnimationBase
		{
			SkeletonComponents<SkeletonGraphic, Animation> result = AddSkeletonGraphicAnimationComponents<Animation>(new GameObject("New Spine GameObject"), skeletonDataAsset, material, quiet);
			if (parent != null)
			{
				result.skeletonRenderer.transform.SetParent(parent, worldPositionStays: false);
			}
			return result;
		}

		public static SkeletonGraphic AddSkeletonGraphicRenderingComponent(GameObject gameObject, SkeletonDataAsset skeletonDataAsset, Material material)
		{
			SkeletonGraphic skeletonGraphic = gameObject.AddComponent<SkeletonGraphic>();
			if (skeletonDataAsset != null)
			{
				skeletonGraphic.material = material;
				skeletonGraphic.skeletonDataAsset = skeletonDataAsset;
				skeletonGraphic.Initialize(overwrite: false);
			}
			CanvasRenderer component = gameObject.GetComponent<CanvasRenderer>();
			if ((bool)component)
			{
				component.cullTransparentMesh = false;
			}
			return skeletonGraphic;
		}

		public static SkeletonComponents<SkeletonGraphic, SkeletonAnimation> AddSkeletonGraphicAnimationComponents(GameObject gameObject, SkeletonDataAsset skeletonDataAsset, Material material, bool quiet = false)
		{
			return AddSkeletonGraphicAnimationComponents<SkeletonAnimation>(gameObject, skeletonDataAsset, material, quiet);
		}

		public static SkeletonComponents<SkeletonGraphic, Animation> AddSkeletonGraphicAnimationComponents<Animation>(GameObject gameObject, SkeletonDataAsset skeletonDataAsset, Material material, bool quiet = false) where Animation : SkeletonAnimationBase
		{
			SkeletonGraphic skeletonGraphic = gameObject.AddComponent<SkeletonGraphic>();
			if (skeletonDataAsset != null)
			{
				skeletonGraphic.material = material;
				skeletonGraphic.skeletonDataAsset = skeletonDataAsset;
				skeletonGraphic.Initialize(overwrite: false, quiet);
			}
			Animation val = gameObject.AddComponent<Animation>();
			if (skeletonDataAsset != null)
			{
				val.Initialize(overwrite: false, quiet);
			}
			skeletonGraphic.Animation = val;
			CanvasRenderer component = gameObject.GetComponent<CanvasRenderer>();
			if ((bool)component)
			{
				component.cullTransparentMesh = false;
			}
			return new SkeletonComponents<SkeletonGraphic, Animation>(skeletonGraphic, val);
		}

		public virtual void MainThreadPrepareLateUpdateInternal()
		{
			canvasReferencePixelsPerUnit = ((canvas == null) ? 100f : canvas.referencePixelsPerUnit);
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
