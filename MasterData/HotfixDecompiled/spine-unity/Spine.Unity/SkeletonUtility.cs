namespace Spine.Unity
{
	[HelpURL("https://esotericsoftware.com/spine-unity-utility-components#SkeletonUtility")]
	[RequireComponent(typeof(ISkeletonRenderer))]
	[ExecuteAlways]
	public sealed class SkeletonUtility : MonoBehaviour, IUpgradable
	{
		public delegate void SkeletonUtilityDelegate();

		public Transform boneRoot;

		public bool flipBy180DegreeRotation;

		[HideInInspector]
		public SkeletonRenderer skeletonRenderer;

		[HideInInspector]
		public SkeletonGraphic skeletonGraphic;

		private ISkeletonRenderer skeletonComponent;

		[NonSerialized]
		public List<SkeletonUtilityBone> boneComponents = new List<SkeletonUtilityBone>();

		[NonSerialized]
		public List<SkeletonUtilityConstraint> constraintComponents = new List<SkeletonUtilityConstraint>();

		private float positionScale = 1f;

		private float lastPositionScale = 1f;

		private Vector2 positionOffset = Vector2.zero;

		private bool hasOverrideBones;

		private bool hasConstraintTargetBones;

		private bool needToReprocessBones;

		public ISkeletonComponent SkeletonComponent => SkeletonRenderer;

		public ISkeletonRenderer SkeletonRenderer
		{
			get
			{
				if (skeletonComponent == null)
				{
					ISkeletonRenderer skeletonRenderer;
					if (!(this.skeletonRenderer != null))
					{
						if (!(skeletonGraphic != null))
						{
							skeletonRenderer = GetComponent<ISkeletonRenderer>();
						}
						else
						{
							ISkeletonRenderer skeletonRenderer2 = skeletonGraphic;
							skeletonRenderer = skeletonRenderer2;
						}
					}
					else
					{
						ISkeletonRenderer skeletonRenderer2 = this.skeletonRenderer;
						skeletonRenderer = skeletonRenderer2;
					}
					skeletonComponent = skeletonRenderer;
				}
				return skeletonComponent;
			}
		}

		public Skeleton Skeleton
		{
			get
			{
				if (SkeletonComponent == null)
				{
					return null;
				}
				return skeletonComponent.Skeleton;
			}
		}

		public bool IsValid => SkeletonRenderer?.IsValid ?? false;

		public float PositionScale => positionScale;

		public Vector2 PositionOffset => positionOffset;

		public event SkeletonUtilityDelegate OnReset;

		public static PolygonCollider2D AddBoundingBoxGameObject(Skeleton skeleton, string skinName, string slotName, string attachmentName, Transform parent, bool isTrigger = true)
		{
			Skin skin = (string.IsNullOrEmpty(skinName) ? skeleton.Data.DefaultSkin : skeleton.Data.FindSkin(skinName));
			if (skin == null)
			{
				UnityEngine.Debug.LogError("Skin " + skinName + " not found!");
				return null;
			}
			Slot slot = skeleton.FindSlot(slotName);
			Attachment attachment = ((slot != null) ? skin.GetAttachment(slot.Data.Index, attachmentName) : null);
			if (attachment == null)
			{
				UnityEngine.Debug.LogFormat("Attachment in slot '{0}' named '{1}' not found in skin '{2}'.", slotName, attachmentName, skin.Name);
				return null;
			}
			if (attachment is BoundingBoxAttachment boundingBoxAttachment)
			{
				return AddBoundingBoxGameObject(boundingBoxAttachment.Name, boundingBoxAttachment, skeleton, slot, parent, isTrigger);
			}
			UnityEngine.Debug.LogFormat("Attachment '{0}' was not a Bounding Box.", attachmentName);
			return null;
		}

		public static PolygonCollider2D AddBoundingBoxGameObject(string name, BoundingBoxAttachment box, Skeleton skeleton, Slot slot, Transform parent, bool isTrigger = true)
		{
			GameObject gameObject = new GameObject("[BoundingBox]" + (string.IsNullOrEmpty(name) ? box.Name : name));
			Transform transform = gameObject.transform;
			transform.parent = parent;
			transform.localPosition = Vector3.zero;
			transform.localRotation = Quaternion.identity;
			transform.localScale = Vector3.one;
			return AddBoundingBoxAsComponent(box, skeleton, slot, gameObject, isTrigger);
		}

		public static PolygonCollider2D AddBoundingBoxAsComponent(BoundingBoxAttachment box, Skeleton skeleton, Slot slot, GameObject gameObject, bool isTrigger = true)
		{
			if (box == null)
			{
				return null;
			}
			PolygonCollider2D polygonCollider2D = gameObject.AddComponent<PolygonCollider2D>();
			polygonCollider2D.isTrigger = isTrigger;
			SetColliderPointsLocal(polygonCollider2D, skeleton, slot, box);
			return polygonCollider2D;
		}

		public static void SetColliderPointsLocal(PolygonCollider2D collider, Skeleton skeleton, Slot slot, BoundingBoxAttachment box, float scale = 1f)
		{
			if (box == null)
			{
				return;
			}
			if (box.IsWeighted())
			{
				UnityEngine.Debug.LogWarning("UnityEngine.PolygonCollider2D does not support weighted or animated points. Collider points will not be animated and may have incorrect orientation. If you want to use it as a collider, please remove weights and animations from the bounding box in Spine editor.");
			}
			Vector2[] localVertices = box.GetLocalVertices(skeleton, slot, null);
			if (scale != 1f)
			{
				int i = 0;
				for (int num = localVertices.Length; i < num; i++)
				{
					localVertices[i] *= scale;
				}
			}
			collider.SetPath(0, localVertices);
		}

		public static Bounds GetBoundingBoxBounds(BoundingBoxAttachment boundingBox, float depth = 0f)
		{
			float[] vertices = boundingBox.Vertices;
			int num = vertices.Length;
			Bounds result = new Bounds
			{
				center = new Vector3(vertices[0], vertices[1], 0f)
			};
			for (int i = 2; i < num; i += 2)
			{
				result.Encapsulate(new Vector3(vertices[i], vertices[i + 1], 0f));
			}
			Vector3 size = result.size;
			size.z = depth;
			result.size = size;
			return result;
		}

		public static Rigidbody2D AddBoneRigidbody2D(GameObject gameObject, bool isKinematic = true, float gravityScale = 0f)
		{
			Rigidbody2D rigidbody2D = gameObject.GetComponent<Rigidbody2D>();
			if (rigidbody2D == null)
			{
				rigidbody2D = gameObject.AddComponent<Rigidbody2D>();
				rigidbody2D.isKinematic = isKinematic;
				rigidbody2D.gravityScale = gravityScale;
			}
			return rigidbody2D;
		}

		private void Update()
		{
			Skeleton skeleton = skeletonComponent.Skeleton;
			if (skeleton != null && boneRoot != null)
			{
				if (flipBy180DegreeRotation)
				{
					boneRoot.localScale = new Vector3(Mathf.Abs(skeleton.ScaleX), Mathf.Abs(skeleton.ScaleY), 1f);
					boneRoot.eulerAngles = new Vector3((!(skeleton.ScaleY > 0f)) ? 180 : 0, (!(skeleton.ScaleX > 0f)) ? 180 : 0, 0f);
				}
				else
				{
					boneRoot.localScale = new Vector3(skeleton.ScaleX, skeleton.ScaleY, 1f);
				}
			}
			if (!(skeletonGraphic != null))
			{
				return;
			}
			positionScale = skeletonGraphic.MeshScale;
			lastPositionScale = positionScale;
			if ((bool)boneRoot)
			{
				positionOffset = skeletonGraphic.MeshOffset;
				if (positionOffset != Vector2.zero)
				{
					boneRoot.localPosition = positionOffset;
				}
			}
		}

		private void UpdateToMeshScaleAndOffset(MeshGeneratorBuffers ignoredParameter)
		{
			if (skeletonGraphic == null)
			{
				return;
			}
			positionScale = skeletonGraphic.MeshScale;
			if ((bool)boneRoot)
			{
				positionOffset = skeletonGraphic.MeshOffset;
				if (positionOffset != Vector2.zero)
				{
					boneRoot.localPosition = positionOffset;
				}
			}
			if (lastPositionScale != positionScale)
			{
				UpdateLocal(skeletonGraphic);
				UpdateWorld(skeletonGraphic);
				UpdateComplete(skeletonGraphic);
			}
		}

		public void OnUtilityBoneChanged()
		{
			needToReprocessBones = true;
		}

		public void ResubscribeEvents()
		{
			ResubscribeIndependentEvents();
			ResubscribeDependentEvents();
		}

		private void ResubscribeIndependentEvents()
		{
			ISkeletonRenderer skeletonRenderer = SkeletonRenderer;
			if (skeletonRenderer != null)
			{
				skeletonRenderer.OnRebuild -= HandleRendererReset;
				skeletonRenderer.OnRebuild += HandleRendererReset;
			}
			if (skeletonGraphic != null)
			{
				skeletonGraphic.OnPostProcessVertices -= UpdateToMeshScaleAndOffset;
				skeletonGraphic.OnPostProcessVertices += UpdateToMeshScaleAndOffset;
			}
		}

		private void ResubscribeDependentEvents()
		{
			ISkeletonRenderer skeletonRenderer = SkeletonRenderer;
			if (skeletonRenderer != null)
			{
				skeletonRenderer.UpdateLocal -= UpdateLocal;
				skeletonRenderer.UpdateWorld -= UpdateWorld;
				skeletonRenderer.UpdateComplete -= UpdateComplete;
				bool flag = constraintComponents.Count > 0;
				if (hasOverrideBones || !hasConstraintTargetBones)
				{
					skeletonRenderer.UpdateLocal += UpdateLocal;
				}
				if (hasOverrideBones | flag)
				{
					skeletonRenderer.UpdateWorld += UpdateWorld;
				}
				if (hasConstraintTargetBones)
				{
					skeletonRenderer.UpdateComplete += UpdateComplete;
				}
			}
		}

		private void OnEnable()
		{
			if (skeletonRenderer == null)
			{
				skeletonRenderer = GetComponent<SkeletonRenderer>();
			}
			if (skeletonGraphic == null)
			{
				skeletonGraphic = GetComponent<SkeletonGraphic>();
			}
			CollectBones();
			ResubscribeEvents();
		}

		private void Start()
		{
			CollectBones();
		}

		private void OnDisable()
		{
			ISkeletonRenderer skeletonRenderer = SkeletonRenderer;
			if (skeletonRenderer != null)
			{
				skeletonRenderer.OnRebuild -= HandleRendererReset;
				skeletonRenderer.UpdateLocal -= UpdateLocal;
				skeletonRenderer.UpdateWorld -= UpdateWorld;
				skeletonRenderer.UpdateComplete -= UpdateComplete;
			}
			if ((bool)skeletonGraphic)
			{
				skeletonGraphic.OnPostProcessVertices -= UpdateToMeshScaleAndOffset;
			}
		}

		private void HandleRendererReset(ISkeletonRenderer r)
		{
			if (OnReset != null)
			{
				OnReset();
			}
			CollectBones();
		}

		public void RegisterBone(SkeletonUtilityBone bone)
		{
			if (!boneComponents.Contains(bone))
			{
				boneComponents.Add(bone);
				needToReprocessBones = true;
			}
		}

		public void UnregisterBone(SkeletonUtilityBone bone)
		{
			boneComponents.Remove(bone);
		}

		public void RegisterConstraint(SkeletonUtilityConstraint constraint)
		{
			if (!constraintComponents.Contains(constraint))
			{
				constraintComponents.Add(constraint);
				needToReprocessBones = true;
			}
		}

		public void UnregisterConstraint(SkeletonUtilityConstraint constraint)
		{
			constraintComponents.Remove(constraint);
		}

		public void CollectBones()
		{
			ISkeletonRenderer skeletonRenderer = SkeletonRenderer;
			if (skeletonRenderer == null)
			{
				return;
			}
			Skeleton skeleton = skeletonRenderer.Skeleton;
			if (skeleton == null)
			{
				return;
			}
			if (boneRoot != null)
			{
				hasOverrideBones = false;
				hasConstraintTargetBones = false;
				List<Bone> list = new List<Bone>();
				ExposedList<IConstraint> constraints = skeleton.Constraints;
				int i = 0;
				for (int count = constraints.Count; i < count; i++)
				{
					IConstraint constraint = constraints.Items[i];
					ExposedList<BonePose> exposedList = null;
					if (constraint is IkConstraint)
					{
						exposedList = ((IkConstraint)constraint).Bones;
					}
					else if (constraint is TransformConstraint)
					{
						exposedList = ((TransformConstraint)constraint).Bones;
					}
					else if (constraint is PathConstraint)
					{
						exposedList = ((PathConstraint)constraint).Bones;
					}
					if (exposedList != null)
					{
						int j = 0;
						for (int count2 = exposedList.Count; j < count2; j++)
						{
							list.Add(exposedList.Items[j].bone);
						}
					}
				}
				List<SkeletonUtilityBone> list2 = boneComponents;
				int k = 0;
				for (int count3 = list2.Count; k < count3; k++)
				{
					SkeletonUtilityBone skeletonUtilityBone = list2[k];
					if (skeletonUtilityBone.bone == null)
					{
						skeletonUtilityBone.DoUpdate(SkeletonUtilityBone.UpdatePhase.Local);
						if (skeletonUtilityBone.bone == null)
						{
							continue;
						}
					}
					hasOverrideBones |= skeletonUtilityBone.mode == SkeletonUtilityBone.Mode.Override;
					hasConstraintTargetBones |= list.Contains(skeletonUtilityBone.bone);
				}
				needToReprocessBones = false;
			}
			else
			{
				boneComponents.Clear();
				constraintComponents.Clear();
			}
			ResubscribeDependentEvents();
		}

		private void UpdateLocal(ISkeletonRenderer skeletonRenderer)
		{
			UpdateAllBones(SkeletonUtilityBone.UpdatePhase.Local);
		}

		private void UpdateWorld(ISkeletonRenderer skeletonRenderer)
		{
			UpdateAllBones(SkeletonUtilityBone.UpdatePhase.World);
			int i = 0;
			for (int count = constraintComponents.Count; i < count; i++)
			{
				constraintComponents[i].DoUpdate();
			}
		}

		private void UpdateComplete(ISkeletonRenderer skeletonRenderer)
		{
			UpdateAllBones(SkeletonUtilityBone.UpdatePhase.Complete);
		}

		private void UpdateAllBones(SkeletonUtilityBone.UpdatePhase phase)
		{
			if (boneRoot == null || needToReprocessBones)
			{
				CollectBones();
			}
			List<SkeletonUtilityBone> list = boneComponents;
			if (list != null)
			{
				int i = 0;
				for (int count = list.Count; i < count; i++)
				{
					list[i].DoUpdate(phase);
				}
			}
		}

		public Transform GetBoneRoot()
		{
			if (boneRoot != null)
			{
				return boneRoot;
			}
			GameObject gameObject = new GameObject("SkeletonUtility-SkeletonRoot");
			if (skeletonGraphic != null)
			{
				gameObject.AddComponent<RectTransform>();
			}
			boneRoot = gameObject.transform;
			boneRoot.SetParent(transform);
			boneRoot.localPosition = Vector3.zero;
			boneRoot.localRotation = Quaternion.identity;
			boneRoot.localScale = Vector3.one;
			return boneRoot;
		}

		public GameObject SpawnRoot(SkeletonUtilityBone.Mode mode, bool pos, bool rot, bool sca)
		{
			GetBoneRoot();
			Skeleton skeleton = skeletonComponent.Skeleton;
			GameObject result = SpawnBone(skeleton.RootBone, boneRoot, mode, pos, rot, sca);
			CollectBones();
			return result;
		}

		public GameObject SpawnHierarchy(SkeletonUtilityBone.Mode mode, bool pos, bool rot, bool sca)
		{
			GetBoneRoot();
			Skeleton skeleton = skeletonComponent.Skeleton;
			GameObject result = SpawnBoneRecursively(skeleton.RootBone, boneRoot, mode, pos, rot, sca);
			CollectBones();
			return result;
		}

		public GameObject SpawnBoneRecursively(Bone bone, Transform parent, SkeletonUtilityBone.Mode mode, bool pos, bool rot, bool sca)
		{
			GameObject gameObject = SpawnBone(bone, parent, mode, pos, rot, sca);
			ExposedList<Bone> children = bone.Children;
			int i = 0;
			for (int count = children.Count; i < count; i++)
			{
				Bone bone2 = children.Items[i];
				SpawnBoneRecursively(bone2, gameObject.transform, mode, pos, rot, sca);
			}
			return gameObject;
		}

		public GameObject SpawnBone(Bone bone, Transform parent, SkeletonUtilityBone.Mode mode, bool pos, bool rot, bool sca)
		{
			GameObject gameObject = new GameObject(bone.Data.Name);
			if (skeletonGraphic != null)
			{
				gameObject.AddComponent<RectTransform>();
			}
			Transform transform = gameObject.transform;
			transform.SetParent(parent);
			SkeletonUtilityBone skeletonUtilityBone = gameObject.AddComponent<SkeletonUtilityBone>();
			skeletonUtilityBone.hierarchy = this;
			skeletonUtilityBone.position = pos;
			skeletonUtilityBone.rotation = rot;
			skeletonUtilityBone.scale = sca;
			skeletonUtilityBone.mode = mode;
			skeletonUtilityBone.zPosition = true;
			skeletonUtilityBone.Reset();
			skeletonUtilityBone.bone = bone;
			skeletonUtilityBone.boneName = bone.Data.Name;
			skeletonUtilityBone.valid = true;
			if (mode == SkeletonUtilityBone.Mode.Override)
			{
				BonePose appliedPose = skeletonUtilityBone.bone.AppliedPose;
				if (rot)
				{
					transform.localRotation = Quaternion.Euler(0f, 0f, appliedPose.Rotation);
				}
				if (pos)
				{
					transform.localPosition = new Vector3(appliedPose.X * positionScale + positionOffset.x, appliedPose.Y * positionScale + positionOffset.y, 0f);
				}
				transform.localScale = new Vector3(appliedPose.ScaleX, appliedPose.ScaleY, 0f);
			}
			return gameObject;
		}
	}
}
