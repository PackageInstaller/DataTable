namespace Spine
{
	public class ClippingAttachment : VertexAttachment
	{
		internal SlotData endSlot;

		internal bool convex;

		internal bool inverse;

		public SlotData EndSlot
		{
			get
			{
				return endSlot;
			}
			set
			{
				endSlot = value;
			}
		}

		public bool Convex
		{
			get
			{
				return convex;
			}
			set
			{
				convex = value;
			}
		}

		public bool Inverse
		{
			get
			{
				return inverse;
			}
			set
			{
				inverse = value;
			}
		}

		public ClippingAttachment(string name)
			: base(name)
		{
		}

		protected ClippingAttachment(ClippingAttachment other)
			: base(other)
		{
			endSlot = other.endSlot;
			convex = other.convex;
			inverse = other.inverse;
		}

		public override Attachment Copy()
		{
			return new ClippingAttachment(this);
		}
	}
}
