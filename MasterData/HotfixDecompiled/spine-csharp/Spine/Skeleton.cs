namespace Spine
{
	public class Skeleton
	{
		private static readonly int[] quadTriangles = new int[6] { 0, 1, 2, 2, 3, 0 };

		internal SkeletonData data;

		internal ExposedList<Bone> bones;

		internal ExposedList<Slot> slots;

		internal readonly DrawOrder drawOrder;

		internal ExposedList<IConstraint> constraints;

		internal ExposedList<PhysicsConstraint> physics;

		internal ExposedList<object> updateCache = new ExposedList<object>();

		internal ExposedList<IPosedInternal> resetCache = new ExposedList<IPosedInternal>(16);

		internal Skin skin;

		protected Color color;

		internal float x;

		internal float y;

		internal float scaleX = 1f;

		internal float time;

		internal float windX = 1f;

		internal float windY;

		internal float gravityX;

		internal float gravityY = 1f;

		private float scaleY = 1f;

		internal int update;

		public SkeletonData Data => data;

		public ExposedList<Bone> Bones => bones;

		public ExposedList<object> UpdateCacheList => updateCache;

		public Bone RootBone
		{
			get
			{
				if (bones.Count != 0)
				{
					return bones.Items[0];
				}
				return null;
			}
		}

		public ExposedList<Slot> Slots => slots;

		public DrawOrder DrawOrder => drawOrder;

		public Skin Skin
		{
			get
			{
				return skin;
			}
			set
			{
				SetSkin(value);
			}
		}

		public ExposedList<IConstraint> Constraints => constraints;

		public ExposedList<PhysicsConstraint> PhysicsConstraints => physics;

		public float ScaleX
		{
			get
			{
				return scaleX;
			}
			set
			{
				scaleX = value;
			}
		}

		public float ScaleY
		{
			get
			{
				return scaleY * (float)((!Bone.yDown) ? 1 : (-1));
			}
			set
			{
				scaleY = value;
			}
		}

		public float X
		{
			get
			{
				return x;
			}
			set
			{
				x = value;
			}
		}

		public float Y
		{
			get
			{
				return y;
			}
			set
			{
				y = value;
			}
		}

		public float WindX
		{
			get
			{
				return windX;
			}
			set
			{
				windX = value;
			}
		}

		public float WindY
		{
			get
			{
				return windY;
			}
			set
			{
				windY = value;
			}
		}

		public float GravityX
		{
			get
			{
				return gravityX;
			}
			set
			{
				gravityX = value;
			}
		}

		public float GravityY
		{
			get
			{
				return gravityY;
			}
			set
			{
				gravityY = value;
			}
		}

		public float Time
		{
			get
			{
				return time;
			}
			set
			{
				time = value;
			}
		}

		public Skeleton(SkeletonData data)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data", "data cannot be null.");
			}
			this.data = data;
			bones = new ExposedList<Bone>(data.bones.Count);
			Bone[] items = bones.Items;
			foreach (BoneData bone2 in data.bones)
			{
				Bone item;
				if (bone2.parent == null)
				{
					item = new Bone(bone2, null);
				}
				else
				{
					Bone bone = items[bone2.parent.index];
					item = new Bone(bone2, bone);
					bone.children.Add(item);
				}
				bones.Add(item);
			}
			slots = new ExposedList<Slot>(data.slots.Count);
			foreach (SlotData slot in data.slots)
			{
				slots.Add(new Slot(slot, this));
			}
			drawOrder = new DrawOrder(slots);
			physics = new ExposedList<PhysicsConstraint>(8);
			constraints = new ExposedList<IConstraint>(data.constraints.Count);
			foreach (IConstraintData constraint2 in data.constraints)
			{
				IConstraint constraint = constraint2.Create(this);
				if (constraint is PhysicsConstraint item2)
				{
					physics.Add(item2);
				}
				constraints.Add(constraint);
			}
			physics.TrimExcess();
			color = new Color(1f, 1f, 1f, 1f);
			UpdateCache();
		}

		public Skeleton(Skeleton skeleton)
		{
			if (skeleton == null)
			{
				throw new ArgumentNullException("skeleton", "skeleton cannot be null.");
			}
			data = skeleton.data;
			bones = new ExposedList<Bone>(skeleton.bones.Count);
			foreach (Bone bone2 in skeleton.bones)
			{
				Bone item;
				if (bone2.parent == null)
				{
					item = new Bone(bone2, null);
				}
				else
				{
					Bone bone = bones.Items[bone2.parent.data.index];
					item = new Bone(bone2, bone);
					bone.children.Add(item);
				}
				bones.Add(item);
			}
			slots = new ExposedList<Slot>(skeleton.slots.Count);
			Bone[] items = bones.Items;
			foreach (Slot slot in skeleton.slots)
			{
				slots.Add(new Slot(slot, items[slot.bone.data.index], this));
			}
			drawOrder = new DrawOrder(slots);
			drawOrder.pose.Clear();
			foreach (Slot item3 in skeleton.drawOrder.pose)
			{
				drawOrder.pose.Add(slots.Items[item3.data.index]);
			}
			physics = new ExposedList<PhysicsConstraint>(skeleton.physics.Count);
			constraints = new ExposedList<IConstraint>(skeleton.constraints.Count);
			foreach (IConstraint constraint2 in skeleton.constraints)
			{
				IConstraint constraint = constraint2.Copy(this);
				if (constraint is PhysicsConstraint item2)
				{
					physics.Add(item2);
				}
				constraints.Add(constraint);
			}
			skin = skeleton.skin;
			color = skeleton.color;
			x = skeleton.x;
			y = skeleton.y;
			scaleX = skeleton.scaleX;
			scaleY = skeleton.scaleY;
			time = skeleton.time;
			UpdateCache();
		}

		public void UpdateCache()
		{
			updateCache.Clear();
			resetCache.Clear();
			drawOrder.Unconstrained();
			Slot[] items = slots.Items;
			int i = 0;
			for (int count = slots.Count; i < count; i++)
			{
				((IPosedInternal)items[i]).Unconstrained();
			}
			int count2 = bones.Count;
			Bone[] items2 = bones.Items;
			for (int j = 0; j < count2; j++)
			{
				Bone obj = items2[j];
				obj.sorted = obj.data.skinRequired;
				obj.active = !obj.sorted;
				((IPosedInternal)obj).Unconstrained();
			}
			if (skin != null)
			{
				BoneData[] items3 = skin.bones.Items;
				int k = 0;
				for (int count3 = skin.bones.Count; k < count3; k++)
				{
					Bone bone = items2[items3[k].index];
					do
					{
						bone.sorted = false;
						bone.active = true;
						bone = bone.parent;
					}
					while (bone != null);
				}
			}
			IConstraint[] items4 = constraints.Items;
			int count4 = constraints.Count;
			for (int l = 0; l < count4; l++)
			{
				((IPosedInternal)items4[l]).Unconstrained();
			}
			for (int m = 0; m < count4; m++)
			{
				IConstraint constraint = items4[m];
				constraint.Active = constraint.IsSourceActive && (!constraint.IData.SkinRequired || (skin != null && skin.constraints.Contains(constraint.IData)));
				if (constraint.Active)
				{
					constraint.Sort(this);
				}
			}
			for (int n = 0; n < count2; n++)
			{
				SortBone(items2[n]);
			}
			object[] items5 = updateCache.Items;
			count4 = updateCache.Count;
			for (int num = 0; num < count4; num++)
			{
				if (items5[num] is Bone bone2)
				{
					items5[num] = bone2.appliedPose;
				}
			}
		}

		internal void Constrained(IPosedInternal obj)
		{
			if (obj.PoseEqualsApplied)
			{
				obj.Constrained();
				resetCache.Add(obj);
			}
		}

		internal void SortBone(Bone bone)
		{
			if (!bone.sorted && bone.active)
			{
				Bone parent = bone.parent;
				if (parent != null)
				{
					SortBone(parent);
				}
				bone.sorted = true;
				updateCache.Add(bone);
			}
		}

		internal void SortReset(ExposedList<Bone> bones)
		{
			Bone[] items = bones.Items;
			int i = 0;
			for (int count = bones.Count; i < count; i++)
			{
				Bone bone = items[i];
				if (bone.active)
				{
					if (bone.sorted)
					{
						SortReset(bone.children);
					}
					bone.sorted = false;
				}
			}
		}

		public void UpdateWorldTransform(Physics physics)
		{
			update++;
			if (drawOrder.appliedPose == drawOrder.constrainedPose)
			{
				drawOrder.ResetConstrained();
			}
			IPosedInternal[] items = resetCache.Items;
			int i = 0;
			for (int count = resetCache.Count; i < count; i++)
			{
				items[i].ResetConstrained();
			}
			object[] items2 = updateCache.Items;
			int j = 0;
			for (int count2 = updateCache.Count; j < count2; j++)
			{
				((IUpdate)items2[j]).Update(this, physics);
			}
		}

		public void SetupPose()
		{
			SetupPoseBones();
			SetupPoseSlots();
		}

		public void SetupPoseBones()
		{
			Bone[] items = bones.Items;
			int i = 0;
			for (int count = bones.Count; i < count; i++)
			{
				items[i].SetupPose();
			}
			IConstraint[] items2 = constraints.Items;
			int j = 0;
			for (int count2 = constraints.Count; j < count2; j++)
			{
				items2[j].SetupPose();
			}
		}

		public void SetupPoseSlots()
		{
			drawOrder.SetupPose();
			Slot[] items = slots.Items;
			int i = 0;
			for (int count = slots.Count; i < count; i++)
			{
				items[i].SetupPose();
			}
		}

		public Bone FindBone(string boneName)
		{
			if (boneName == null)
			{
				throw new ArgumentNullException("boneName", "boneName cannot be null.");
			}
			Bone[] items = bones.Items;
			int i = 0;
			for (int count = bones.Count; i < count; i++)
			{
				Bone bone = items[i];
				if (bone.data.name == boneName)
				{
					return bone;
				}
			}
			return null;
		}

		public Slot FindSlot(string slotName)
		{
			if (slotName == null)
			{
				throw new ArgumentNullException("slotName", "slotName cannot be null.");
			}
			Slot[] items = slots.Items;
			int i = 0;
			for (int count = slots.Count; i < count; i++)
			{
				Slot slot = items[i];
				if (slot.data.name == slotName)
				{
					return slot;
				}
			}
			return null;
		}

		public void SetSkin(string skinName)
		{
			Skin skin = data.FindSkin(skinName);
			if (skin == null)
			{
				throw new ArgumentException("Skin not found: " + skinName, "skinName");
			}
			SetSkin(skin);
		}

		public void SetSkin(Skin newSkin)
		{
			if (newSkin == skin)
			{
				return;
			}
			if (newSkin != null)
			{
				if (skin != null)
				{
					newSkin.AttachAll(this, skin);
				}
				else
				{
					Slot[] items = slots.Items;
					int i = 0;
					for (int count = slots.Count; i < count; i++)
					{
						Slot slot = items[i];
						string attachmentName = slot.data.attachmentName;
						if (attachmentName != null)
						{
							Attachment attachment = newSkin.GetAttachment(i, attachmentName);
							if (attachment != null)
							{
								slot.pose.Attachment = attachment;
							}
						}
					}
				}
			}
			skin = newSkin;
			UpdateCache();
		}

		public Attachment GetAttachment(string slotName, string placeholder)
		{
			SlotData slotData = data.FindSlot(slotName);
			if (slotData == null)
			{
				throw new ArgumentException("Slot not found: " + slotName, "slotName");
			}
			return GetAttachment(slotData.index, placeholder);
		}

		public Attachment GetAttachment(int slotIndex, string placeholder)
		{
			if (placeholder == null)
			{
				throw new ArgumentNullException("placeholder", "placeholder cannot be null.");
			}
			if (skin != null)
			{
				Attachment attachment = skin.GetAttachment(slotIndex, placeholder);
				if (attachment != null)
				{
					return attachment;
				}
			}
			if (data.defaultSkin != null)
			{
				return data.defaultSkin.GetAttachment(slotIndex, placeholder);
			}
			return null;
		}

		public void SetAttachment(string slotName, string placeholder)
		{
			if (slotName == null)
			{
				throw new ArgumentNullException("slotName", "slotName cannot be null.");
			}
			Slot slot = FindSlot(slotName);
			if (slot == null)
			{
				throw new ArgumentException("Slot not found: " + slotName, "slotName");
			}
			Attachment attachment = null;
			if (placeholder != null)
			{
				attachment = GetAttachment(slot.data.index, placeholder);
				if (attachment == null)
				{
					throw new ArgumentException("Attachment not found: " + placeholder + ", for slot: " + slotName, "placeholder");
				}
			}
			slot.pose.Attachment = attachment;
		}

		public T FindConstraint<T>(string constraintName) where T : class, IConstraint
		{
			if (constraintName == null)
			{
				throw new ArgumentNullException("constraintName", "constraintName cannot be null.");
			}
			IConstraint[] items = constraints.Items;
			int i = 0;
			for (int count = constraints.Count; i < count; i++)
			{
				IConstraint constraint = items[i];
				if (constraint is T && constraint.IData.Name == constraintName)
				{
					return (T)constraint;
				}
			}
			return null;
		}

		public void GetBounds(out float x, out float y, out float width, out float height, ref float[] vertexBuffer, SkeletonClipping clipper = null)
		{
			float[] array = vertexBuffer;
			array = array ?? new float[8];
			ExposedList<Slot> appliedPose = drawOrder.appliedPose;
			Slot[] items = appliedPose.Items;
			float num = 2.1474836E+09f;
			float num2 = 2.1474836E+09f;
			float num3 = -2.1474836E+09f;
			float num4 = -2.1474836E+09f;
			int i = 0;
			for (int count = appliedPose.Count; i < count; i++)
			{
				Slot slot = items[i];
				if (!slot.bone.active)
				{
					continue;
				}
				int num5 = 0;
				float[] array2 = null;
				int[] array3 = null;
				Attachment attachment = slot.appliedPose.attachment;
				if (attachment is RegionAttachment regionAttachment)
				{
					num5 = 8;
					array2 = array;
					if (array2.Length < 8)
					{
						array2 = (array = new float[8]);
					}
					regionAttachment.ComputeWorldVertices(slot, regionAttachment.GetOffsets(slot.appliedPose), array2, 0);
					array3 = quadTriangles;
				}
				else if (attachment is MeshAttachment meshAttachment)
				{
					num5 = meshAttachment.WorldVerticesLength;
					array2 = array;
					if (array2.Length < num5)
					{
						array2 = (array = new float[num5]);
					}
					meshAttachment.ComputeWorldVertices(this, slot, 0, num5, array, 0);
					array3 = meshAttachment.Triangles;
				}
				else if (clipper != null && attachment is ClippingAttachment clip)
				{
					clipper.ClipEnd(slot);
					clipper.ClipStart(this, slot, clip);
					continue;
				}
				if (array2 != null)
				{
					if (clipper != null && clipper.IsClipping && clipper.ClipTriangles(array2, array3, array3.Length))
					{
						array2 = clipper.ClippedVertices.Items;
						num5 = clipper.ClippedVertices.Count;
					}
					for (int j = 0; j < num5; j += 2)
					{
						float val = array2[j];
						float val2 = array2[j + 1];
						num = Math.Min(num, val);
						num2 = Math.Min(num2, val2);
						num3 = Math.Max(num3, val);
						num4 = Math.Max(num4, val2);
					}
				}
				clipper?.ClipEnd(slot);
			}
			clipper?.ClipEnd();
			x = num;
			y = num2;
			width = num3 - num;
			height = num4 - num2;
			vertexBuffer = array;
		}

		public Color GetColor()
		{
			return color;
		}

		public void SetColor(Color color)
		{
			this.color = color;
		}

		public void SetColor(float r, float g, float b, float a)
		{
			color = new Color(r, g, b, a);
		}

		public void SetScale(float scaleX, float scaleY)
		{
			this.scaleX = scaleX;
			this.scaleY = scaleY;
		}

		public void SetPosition(float x, float y)
		{
			this.x = x;
			this.y = y;
		}

		public void PhysicsTranslate(float x, float y)
		{
			PhysicsConstraint[] items = physics.Items;
			int i = 0;
			for (int count = physics.Count; i < count; i++)
			{
				items[i].Translate(x, y);
			}
		}

		public void PhysicsRotate(float x, float y, float degrees)
		{
			PhysicsConstraint[] items = physics.Items;
			int i = 0;
			for (int count = physics.Count; i < count; i++)
			{
				items[i].Rotate(x, y, degrees);
			}
		}

		public void Update(float delta)
		{
			time += delta;
		}

		public override string ToString()
		{
			return data.name;
		}
	}
}
