namespace MagicaCloth2
{
	public abstract class ColliderComponent : ClothBehaviour, IDataValidate, ITransform
	{
		public Vector3 center;

		[SerializeField]
		protected Vector3 size;

		public ColliderSymmetryMode symmetryMode;

		public Transform symmetryTarget;

		private HashSet<int> teamIdSet = new HashSet<int>();

		public ColliderSymmetryMode? ActiveSymmetryMode { get; private set; }

		public Transform ActiveSymmetryTarget { get; private set; }

		public int UseTeamCount => teamIdSet.Count;

		public abstract ColliderManager.ColliderType GetColliderType();

		public abstract void DataValidate();

		public virtual Vector3 GetSize()
		{
			return size;
		}

		public void SetSize(Vector3 size)
		{
			this.size = size;
		}

		public void SetSizeX(float size)
		{
			this.size.x = size;
		}

		public void SetSizeY(float size)
		{
			this.size.y = size;
		}

		public void SetSizeZ(float size)
		{
			this.size.z = size;
		}

		public virtual float GetScale()
		{
			return transform.lossyScale.x;
		}

		public virtual bool IsReverseDirection()
		{
			return false;
		}

		internal void Register(int teamId)
		{
			teamIdSet.Add(teamId);
		}

		internal bool Exit(int teamId)
		{
			teamIdSet.Remove(teamId);
			return teamIdSet.Count == 0;
		}

		public void UpdateParameters()
		{
			DataValidate();
			ColliderSymmetryMode? activeSymmetryMode = ActiveSymmetryMode;
			Transform activeSymmetryTarget = ActiveSymmetryTarget;
			SetActiveSymmetryMode(firstOnly: false);
			bool changeSymmetry = activeSymmetryMode != ActiveSymmetryMode || activeSymmetryTarget != ActiveSymmetryTarget;
			foreach (int item in teamIdSet)
			{
				MagicaManager.Collider.UpdateParameters(this, item, changeSymmetry);
			}
		}

		public ColliderSymmetryMode CalcSymmetryMode(out Transform symmetryParent)
		{
			symmetryParent = symmetryTarget;
			Transform parent = base.transform.parent;
			if (parent == null)
			{
				return ColliderSymmetryMode.None;
			}
			switch (symmetryMode)
			{
			case ColliderSymmetryMode.None:
				return ColliderSymmetryMode.None;
			case ColliderSymmetryMode.X_Symmetry:
			case ColliderSymmetryMode.Y_Symmetry:
			case ColliderSymmetryMode.Z_Symmetry:
			case ColliderSymmetryMode.XYZ_Symmetry:
				if (symmetryParent == null)
				{
					symmetryParent = parent;
				}
				return symmetryMode;
			default:
				Develop.LogError((object)"Unknown symmetry mode.");
				return ColliderSymmetryMode.None;
			case ColliderSymmetryMode.AutomaticHumanBody:
			case ColliderSymmetryMode.AutomaticTarget:
			{
				Animator animator = ((symmetryMode == ColliderSymmetryMode.AutomaticHumanBody) ? gameObject.GetComponentInParent<Animator>(includeInactive: true) : null);
				if (animator != null && !animator.isHuman)
				{
					animator = null;
				}
				Transform target = ((symmetryMode == ColliderSymmetryMode.AutomaticTarget) ? symmetryTarget : null);
				if (target == null && (bool)animator)
				{
					GetHumanoidSymmetryBone(ref target, parent, animator, HumanBodyBones.Hips, HumanBodyBones.Hips);
					GetHumanoidSymmetryBone(ref target, parent, animator, HumanBodyBones.LeftUpperLeg, HumanBodyBones.RightUpperLeg);
					GetHumanoidSymmetryBone(ref target, parent, animator, HumanBodyBones.RightUpperLeg, HumanBodyBones.LeftUpperLeg);
					GetHumanoidSymmetryBone(ref target, parent, animator, HumanBodyBones.LeftLowerLeg, HumanBodyBones.RightLowerLeg);
					GetHumanoidSymmetryBone(ref target, parent, animator, HumanBodyBones.RightLowerLeg, HumanBodyBones.LeftLowerLeg);
					GetHumanoidSymmetryBone(ref target, parent, animator, HumanBodyBones.LeftFoot, HumanBodyBones.RightFoot);
					GetHumanoidSymmetryBone(ref target, parent, animator, HumanBodyBones.RightFoot, HumanBodyBones.LeftFoot);
					GetHumanoidSymmetryBone(ref target, parent, animator, HumanBodyBones.Spine, HumanBodyBones.Spine);
					GetHumanoidSymmetryBone(ref target, parent, animator, HumanBodyBones.Chest, HumanBodyBones.Chest);
					GetHumanoidSymmetryBone(ref target, parent, animator, HumanBodyBones.Neck, HumanBodyBones.Neck);
					GetHumanoidSymmetryBone(ref target, parent, animator, HumanBodyBones.Head, HumanBodyBones.Head);
					GetHumanoidSymmetryBone(ref target, parent, animator, HumanBodyBones.LeftShoulder, HumanBodyBones.RightShoulder);
					GetHumanoidSymmetryBone(ref target, parent, animator, HumanBodyBones.RightShoulder, HumanBodyBones.LeftShoulder);
					GetHumanoidSymmetryBone(ref target, parent, animator, HumanBodyBones.LeftUpperArm, HumanBodyBones.RightUpperArm);
					GetHumanoidSymmetryBone(ref target, parent, animator, HumanBodyBones.RightUpperArm, HumanBodyBones.LeftUpperArm);
					GetHumanoidSymmetryBone(ref target, parent, animator, HumanBodyBones.LeftLowerArm, HumanBodyBones.RightLowerArm);
					GetHumanoidSymmetryBone(ref target, parent, animator, HumanBodyBones.RightLowerArm, HumanBodyBones.LeftLowerArm);
					GetHumanoidSymmetryBone(ref target, parent, animator, HumanBodyBones.LeftHand, HumanBodyBones.RightHand);
					GetHumanoidSymmetryBone(ref target, parent, animator, HumanBodyBones.RightHand, HumanBodyBones.LeftHand);
					GetHumanoidSymmetryBone(ref target, parent, animator, HumanBodyBones.LeftToes, HumanBodyBones.RightToes);
					GetHumanoidSymmetryBone(ref target, parent, animator, HumanBodyBones.RightToes, HumanBodyBones.LeftToes);
					GetHumanoidSymmetryBone(ref target, parent, animator, HumanBodyBones.Jaw, HumanBodyBones.Jaw);
					GetHumanoidSymmetryBone(ref target, parent, animator, HumanBodyBones.UpperChest, HumanBodyBones.UpperChest);
				}
				if (target == null)
				{
					target = parent;
				}
				symmetryParent = target;
				bool flag = target == parent;
				Vector3 right = parent.right;
				Vector3 up = parent.up;
				Vector3 forward = parent.forward;
				Vector3 right2 = target.right;
				Vector3 up2 = target.up;
				Vector3 forward2 = target.forward;
				Vector3 right3 = Vector3.right;
				if ((bool)animator)
				{
					right3 = animator.transform.right;
				}
				else
				{
					Transform transform = FindCommonParent(base.transform, symmetryParent);
					if ((bool)transform)
					{
						right3 = transform.right;
					}
				}
				float num = Mathf.Abs(Vector3.Dot(right3, right));
				float num2 = Mathf.Abs(Vector3.Dot(right3, up));
				float num3 = Mathf.Abs(Vector3.Dot(right3, forward));
				bool flag2 = Vector3.Dot(right, right2) >= 0f;
				bool flag3 = Vector3.Dot(up, up2) >= 0f;
				bool flag4 = Vector3.Dot(forward, forward2) >= 0f;
				if (num > num2 && num > num3)
				{
					if (flag)
					{
						return ColliderSymmetryMode.X_Symmetry;
					}
					if (Vector3.Dot(right3, right) * Vector3.Dot(right3, right2) > 0f)
					{
						if (!flag3 && !flag4)
						{
							return ColliderSymmetryMode.XYZ_Symmetry;
						}
						return ColliderSymmetryMode.X_Symmetry;
					}
					if (flag4)
					{
						return ColliderSymmetryMode.Y_Symmetry;
					}
					return ColliderSymmetryMode.Z_Symmetry;
				}
				if (num2 > num && num2 > num3)
				{
					if (flag)
					{
						return ColliderSymmetryMode.Y_Symmetry;
					}
					if (Vector3.Dot(right3, up) * Vector3.Dot(right3, up2) > 0f)
					{
						if (!flag2 && !flag4)
						{
							return ColliderSymmetryMode.XYZ_Symmetry;
						}
						return ColliderSymmetryMode.Y_Symmetry;
					}
					if (flag4)
					{
						return ColliderSymmetryMode.X_Symmetry;
					}
					return ColliderSymmetryMode.Z_Symmetry;
				}
				if (flag)
				{
					return ColliderSymmetryMode.Z_Symmetry;
				}
				if (Vector3.Dot(right3, forward) * Vector3.Dot(right3, forward2) > 0f)
				{
					if (!flag2 && !flag3)
					{
						return ColliderSymmetryMode.XYZ_Symmetry;
					}
					return ColliderSymmetryMode.Z_Symmetry;
				}
				if (flag2)
				{
					return ColliderSymmetryMode.Y_Symmetry;
				}
				return ColliderSymmetryMode.X_Symmetry;
			}
			}
		}

		private bool GetHumanoidSymmetryBone(ref Transform target, Transform parent, Animator ani, HumanBodyBones src, HumanBodyBones dst)
		{
			if (ani == null || !ani.isHuman)
			{
				return false;
			}
			Transform boneTransform = ani.GetBoneTransform(src);
			if ((bool)boneTransform && parent == boneTransform)
			{
				Transform boneTransform2 = ani.GetBoneTransform(dst);
				if ((bool)boneTransform2)
				{
					target = boneTransform2;
					return true;
				}
			}
			return false;
		}

		private Transform FindCommonParent(Transform at, Transform bt)
		{
			if (at == null || bt == null)
			{
				return null;
			}
			HashSet<Transform> hashSet = new HashSet<Transform>(16);
			Transform transform = at;
			while (transform != null)
			{
				hashSet.Add(transform);
				transform = transform.parent;
			}
			transform = bt;
			while (transform != null)
			{
				if (hashSet.Contains(transform))
				{
					return transform;
				}
				transform = transform.parent;
			}
			return null;
		}

		internal void SetActiveSymmetryMode(bool firstOnly)
		{
			if (!ActiveSymmetryMode.HasValue || !firstOnly)
			{
				ActiveSymmetryMode = CalcSymmetryMode(out var symmetryParent);
				ActiveSymmetryTarget = symmetryParent;
			}
		}

		public void GetUsedTransform(HashSet<Transform> transformSet)
		{
			if ((bool)symmetryTarget)
			{
				transformSet.Add(symmetryTarget);
			}
		}

		public void ReplaceTransform(Dictionary<int, Transform> replaceDict)
		{
			if ((bool)symmetryTarget)
			{
				int instanceID = symmetryTarget.GetInstanceID();
				if (instanceID != 0 && replaceDict.ContainsKey(instanceID))
				{
					symmetryTarget = replaceDict[instanceID];
				}
			}
		}

		protected virtual void Start()
		{
			SetActiveSymmetryMode(firstOnly: true);
		}

		protected virtual void OnValidate()
		{
			UpdateParameters();
		}

		protected virtual void OnEnable()
		{
			foreach (int item in teamIdSet)
			{
				MagicaManager.Collider.EnableCollider(this, item, sw: true);
			}
		}

		protected virtual void OnDisable()
		{
			foreach (int item in teamIdSet)
			{
				MagicaManager.Collider.EnableCollider(this, item, sw: false);
			}
		}

		protected virtual void OnDestroy()
		{
			if (teamIdSet.Count <= 0)
			{
				return;
			}
			foreach (int item in teamIdSet.ToList())
			{
				MagicaManager.Collider.RemoveCollider(this, item);
			}
			teamIdSet.Clear();
		}
	}
}
