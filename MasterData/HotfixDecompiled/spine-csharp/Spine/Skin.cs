namespace Spine
{
	public class Skin
	{
		public struct SkinEntry(int slotIndex, string placeholder, Attachment attachment)
		{
			internal readonly int slotIndex = slotIndex;

			internal readonly string placeholder = placeholder;

			internal readonly Attachment attachment = attachment;

			public int SlotIndex => slotIndex;

			public string Placeholder => placeholder;

			public Attachment Attachment => attachment;
		}

		private struct SkinKey
		{
			internal readonly int slotIndex;

			internal readonly string placeholder;

			internal readonly int hashCode;

			public SkinKey(int slotIndex, string placeholder)
			{
				if (slotIndex < 0)
				{
					throw new ArgumentException("slotIndex must be >= 0.");
				}
				if (placeholder == null)
				{
					throw new ArgumentNullException("placeholder", "placeholder cannot be null");
				}
				this.slotIndex = slotIndex;
				this.placeholder = placeholder;
				hashCode = placeholder.GetHashCode() + slotIndex * 37;
			}
		}

		private class SkinKeyComparer : IEqualityComparer<SkinKey>
		{
			internal static readonly SkinKeyComparer Instance = new SkinKeyComparer();

			bool IEqualityComparer<SkinKey>.Equals(SkinKey e1, SkinKey e2)
			{
				if (e1.slotIndex == e2.slotIndex)
				{
					return string.Equals(e1.placeholder, e2.placeholder, StringComparison.Ordinal);
				}
				return false;
			}

			int IEqualityComparer<SkinKey>.GetHashCode(SkinKey e)
			{
				return e.hashCode;
			}
		}

		internal string name;

		private Dictionary<SkinKey, SkinEntry> attachments = new Dictionary<SkinKey, SkinEntry>(SkinKeyComparer.Instance);

		internal readonly ExposedList<BoneData> bones = new ExposedList<BoneData>();

		internal readonly ExposedList<IConstraintData> constraints = new ExposedList<IConstraintData>();

		public string Name => name;

		public ICollection<SkinEntry> Attachments => attachments.Values;

		public ExposedList<BoneData> Bones => bones;

		public ExposedList<IConstraintData> Constraints => constraints;

		public Skin(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name", "name cannot be null.");
			}
			this.name = name;
		}

		public void SetAttachment(int slotIndex, string placeholder, Attachment attachment)
		{
			if (attachment == null)
			{
				throw new ArgumentNullException("attachment", "attachment cannot be null.");
			}
			attachments[new SkinKey(slotIndex, placeholder)] = new SkinEntry(slotIndex, placeholder, attachment);
		}

		public void AddSkin(Skin skin)
		{
			foreach (BoneData bone in skin.bones)
			{
				if (!bones.Contains(bone))
				{
					bones.Add(bone);
				}
			}
			foreach (IConstraintData constraint in skin.constraints)
			{
				if (!constraints.Contains(constraint))
				{
					constraints.Add(constraint);
				}
			}
			foreach (KeyValuePair<SkinKey, SkinEntry> attachment in skin.attachments)
			{
				SkinEntry value = attachment.Value;
				SetAttachment(value.slotIndex, value.placeholder, value.attachment);
			}
		}

		public void CopySkin(Skin skin)
		{
			foreach (BoneData bone in skin.bones)
			{
				if (!bones.Contains(bone))
				{
					bones.Add(bone);
				}
			}
			foreach (IConstraintData constraint in skin.constraints)
			{
				if (!constraints.Contains(constraint))
				{
					constraints.Add(constraint);
				}
			}
			foreach (KeyValuePair<SkinKey, SkinEntry> attachment in skin.attachments)
			{
				SkinEntry value = attachment.Value;
				if (value.attachment is MeshAttachment)
				{
					SetAttachment(value.slotIndex, value.placeholder, (value.attachment != null) ? ((MeshAttachment)value.attachment).NewLinkedMesh() : null);
				}
				else
				{
					SetAttachment(value.slotIndex, value.placeholder, (value.attachment != null) ? value.attachment.Copy() : null);
				}
			}
		}

		public Attachment GetAttachment(int slotIndex, string placeholder)
		{
			if (!attachments.TryGetValue(new SkinKey(slotIndex, placeholder), out var value))
			{
				return null;
			}
			return value.attachment;
		}

		public void RemoveAttachment(int slotIndex, string placeholder)
		{
			attachments.Remove(new SkinKey(slotIndex, placeholder));
		}

		public void GetAttachments(int slotIndex, List<SkinEntry> attachments)
		{
			if (slotIndex < 0)
			{
				throw new ArgumentException("slotIndex must be >= 0.");
			}
			if (attachments == null)
			{
				throw new ArgumentNullException("attachments", "attachments cannot be null.");
			}
			foreach (KeyValuePair<SkinKey, SkinEntry> attachment in this.attachments)
			{
				SkinEntry value = attachment.Value;
				if (value.slotIndex == slotIndex)
				{
					attachments.Add(value);
				}
			}
		}

		public void Clear()
		{
			attachments.Clear();
			bones.Clear();
			constraints.Clear();
		}

		public override string ToString()
		{
			return name;
		}

		internal void AttachAll(Skeleton skeleton, Skin oldSkin)
		{
			Slot[] items = skeleton.slots.Items;
			foreach (KeyValuePair<SkinKey, SkinEntry> attachment2 in oldSkin.attachments)
			{
				SkinEntry value = attachment2.Value;
				SlotPose pose = items[value.slotIndex].pose;
				if (pose.Attachment == value.attachment)
				{
					Attachment attachment = GetAttachment(value.slotIndex, value.placeholder);
					if (attachment != null)
					{
						pose.Attachment = attachment;
					}
				}
			}
		}
	}
}
