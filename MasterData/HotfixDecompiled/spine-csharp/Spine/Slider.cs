namespace Spine
{
	public class Slider : Constraint<Slider, SliderData, SliderPose>
	{
		private static readonly float[] offsets = new float[6];

		internal Bone bone;

		public Bone Bone
		{
			get
			{
				return bone;
			}
			set
			{
				bone = value;
			}
		}

		public Slider(SliderData data, Skeleton skeleton)
			: base(data, new SliderPose(), new SliderPose())
		{
			if (skeleton == null)
			{
				throw new ArgumentNullException("skeleton", "skeleton cannot be null.");
			}
			if (data.bone != null)
			{
				bone = skeleton.bones.Items[data.bone.index];
			}
		}

		public override IConstraint Copy(Skeleton skeleton)
		{
			Slider slider = new Slider(data, skeleton);
			slider.pose.Set(pose);
			return slider;
		}

		public override void Update(Skeleton skeleton, Physics physics)
		{
			SliderPose sliderPose = appliedPose;
			if (sliderPose.mix == 0f)
			{
				return;
			}
			Animation animation = data.animation;
			if (bone != null)
			{
				if (!bone.active)
				{
					return;
				}
				if (data.local)
				{
					bone.appliedPose.ValidateLocalTransform(skeleton);
				}
				sliderPose.time = data.offset + (data.property.Value(skeleton, bone.appliedPose, data.local, offsets) - data.property.offset) * data.scale;
				if (data.loop)
				{
					sliderPose.time = animation.duration + sliderPose.time % animation.duration;
				}
				else
				{
					sliderPose.time = Math.Max(0f, sliderPose.time);
				}
			}
			Bone[] items = skeleton.bones.Items;
			int[] items2 = animation.bones.Items;
			int i = 0;
			for (int count = animation.bones.Count; i < count; i++)
			{
				items[items2[i]].appliedPose.ModifyLocal(skeleton);
			}
			animation.Apply(skeleton, sliderPose.time, sliderPose.time, data.loop, null, sliderPose.mix, MixFrom.Current, data.additive, mixOut: false, appliedPose: true);
		}

		public override void Sort(Skeleton skeleton)
		{
			if (this.bone != null && !data.local)
			{
				skeleton.SortBone(this.bone);
			}
			skeleton.updateCache.Add(this);
			Timeline[] items = data.animation.timelines.Items;
			Bone[] items2 = skeleton.bones.Items;
			Slot[] items3 = skeleton.slots.Items;
			IConstraint[] items4 = skeleton.constraints.Items;
			PhysicsConstraint[] items5 = skeleton.physics.Items;
			int count = skeleton.physics.Count;
			int i = 0;
			for (int count2 = data.animation.timelines.Count; i < count2; i++)
			{
				Timeline timeline = items[i];
				if (timeline is IBoneTimeline boneTimeline)
				{
					Bone bone = items2[boneTimeline.BoneIndex];
					bone.sorted = false;
					skeleton.SortReset(bone.children);
					skeleton.Constrained(bone);
				}
				else if (timeline is ISlotTimeline)
				{
					ISlotTimeline slotTimeline = (ISlotTimeline)timeline;
					skeleton.Constrained(items3[slotTimeline.SlotIndex]);
				}
				else if (timeline is DrawOrderTimeline || timeline is DrawOrderFolderTimeline)
				{
					skeleton.drawOrder.Constrained();
				}
				else if (timeline is PhysicsConstraintTimeline)
				{
					PhysicsConstraintTimeline physicsConstraintTimeline = (PhysicsConstraintTimeline)timeline;
					if (physicsConstraintTimeline.constraintIndex == -1)
					{
						for (int j = 0; j < count; j++)
						{
							skeleton.Constrained(items5[j]);
						}
					}
					else
					{
						skeleton.Constrained((IPosedInternal)items4[physicsConstraintTimeline.constraintIndex]);
					}
				}
				else if (timeline is IConstraintTimeline)
				{
					IConstraintTimeline constraintTimeline = (IConstraintTimeline)timeline;
					skeleton.Constrained((IPosedInternal)items4[constraintTimeline.ConstraintIndex]);
				}
			}
		}
	}
}
