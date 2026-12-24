namespace Spine
{
	public class TransformConstraint : Constraint<TransformConstraint, TransformConstraintData, TransformConstraintPose>
	{
		internal readonly ExposedList<BonePose> bones;

		internal Bone source;

		public override bool IsSourceActive => source.active;

		public ExposedList<BonePose> Bones => bones;

		public Bone Source
		{
			get
			{
				return source;
			}
			set
			{
				source = value;
			}
		}

		public TransformConstraint(TransformConstraintData data, Skeleton skeleton)
			: base(data, new TransformConstraintPose(), new TransformConstraintPose())
		{
			if (skeleton == null)
			{
				throw new ArgumentNullException("skeleton", "skeleton cannot be null.");
			}
			bones = new ExposedList<BonePose>(data.bones.Count);
			foreach (BoneData bone in data.bones)
			{
				bones.Add(skeleton.bones.Items[bone.index].constrainedPose);
			}
			source = skeleton.bones.Items[data.source.index];
		}

		public override IConstraint Copy(Skeleton skeleton)
		{
			TransformConstraint transformConstraint = new TransformConstraint(data, skeleton);
			transformConstraint.pose.Set(pose);
			return transformConstraint;
		}

		public override void Update(Skeleton skeleton, Physics physics)
		{
			TransformConstraintPose transformConstraintPose = appliedPose;
			if (transformConstraintPose.mixRotate == 0f && transformConstraintPose.mixX == 0f && transformConstraintPose.mixY == 0f && transformConstraintPose.mixScaleX == 0f && transformConstraintPose.mixScaleY == 0f && transformConstraintPose.mixShearY == 0f)
			{
				return;
			}
			TransformConstraintData transformConstraintData = data;
			bool localSource = transformConstraintData.localSource;
			bool localTarget = transformConstraintData.localTarget;
			bool additive = transformConstraintData.additive;
			bool clamp = transformConstraintData.clamp;
			float[] offsets = transformConstraintData.offsets;
			BonePose bonePose = source.appliedPose;
			if (localSource)
			{
				bonePose.ValidateLocalTransform(skeleton);
			}
			TransformConstraintData.FromProperty[] items = transformConstraintData.properties.Items;
			int count = transformConstraintData.properties.Count;
			BonePose[] items2 = bones.Items;
			int i = 0;
			for (int count2 = bones.Count; i < count2; i++)
			{
				BonePose bonePose2 = items2[i];
				if (localTarget)
				{
					bonePose2.ModifyLocal(skeleton);
				}
				else
				{
					bonePose2.ModifyWorld(skeleton);
				}
				for (int j = 0; j < count; j++)
				{
					TransformConstraintData.FromProperty fromProperty = items[j];
					float num = fromProperty.Value(skeleton, bonePose, localSource, offsets) - fromProperty.offset;
					TransformConstraintData.ToProperty[] items3 = fromProperty.to.Items;
					int k = 0;
					for (int count3 = fromProperty.to.Count; k < count3; k++)
					{
						TransformConstraintData.ToProperty toProperty = items3[k];
						if (toProperty.Mix(transformConstraintPose) != 0f)
						{
							float value = toProperty.offset + num * toProperty.scale;
							if (clamp)
							{
								value = ((!(toProperty.offset < toProperty.max)) ? MathUtils.Clamp(value, toProperty.max, toProperty.offset) : MathUtils.Clamp(value, toProperty.offset, toProperty.max));
							}
							toProperty.Apply(skeleton, transformConstraintPose, bonePose2, value, localTarget, additive);
						}
					}
				}
			}
		}

		public override void Sort(Skeleton skeleton)
		{
			if (!data.localSource)
			{
				skeleton.SortBone(source);
			}
			BonePose[] items = bones.Items;
			int count = bones.Count;
			bool flag = !data.localTarget;
			if (flag)
			{
				for (int i = 0; i < count; i++)
				{
					skeleton.SortBone(items[i].bone);
				}
			}
			skeleton.updateCache.Add(this);
			for (int j = 0; j < count; j++)
			{
				Bone bone = items[j].bone;
				skeleton.SortReset(bone.children);
				skeleton.Constrained(bone);
			}
			for (int k = 0; k < count; k++)
			{
				items[k].bone.sorted = flag;
			}
		}
	}
}
