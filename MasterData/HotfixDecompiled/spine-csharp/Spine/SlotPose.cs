namespace Spine
{
	public class SlotPose : IPose<SlotPose>
	{
		protected Color color = new Color(1f, 1f, 1f, 1f);

		protected Color? darkColor;

		internal Attachment attachment;

		internal int sequenceIndex;

		internal readonly ExposedList<float> deform = new ExposedList<float>();

		public bool HasDarkColor => darkColor.HasValue;

		public Attachment Attachment
		{
			get
			{
				return attachment;
			}
			set
			{
				if (attachment != value)
				{
					if (!(value is VertexAttachment) || !(attachment is VertexAttachment) || ((VertexAttachment)value).TimelineAttachment != ((VertexAttachment)attachment).TimelineAttachment)
					{
						deform.Clear();
					}
					attachment = value;
					sequenceIndex = -1;
				}
			}
		}

		public int SequenceIndex
		{
			get
			{
				return sequenceIndex;
			}
			set
			{
				sequenceIndex = value;
			}
		}

		public ExposedList<float> Deform => deform;

		internal SlotPose()
		{
		}

		public void Set(SlotPose pose)
		{
			if (pose == null)
			{
				throw new ArgumentNullException("pose", "pose cannot be null.");
			}
			color = pose.color;
			if (darkColor.HasValue)
			{
				darkColor = pose.darkColor;
			}
			attachment = pose.attachment;
			sequenceIndex = pose.sequenceIndex;
			deform.Clear(clearArray: false);
			deform.AddRange(pose.deform);
		}

		public Color GetColor()
		{
			return color;
		}

		public void SetColor(Color color)
		{
			this.color = color;
		}

		public void ClampColor()
		{
			color = color.Clamp();
		}

		public Color? GetDarkColor()
		{
			return darkColor;
		}

		public void SetDarkColor(Color? darkColor)
		{
			this.darkColor = darkColor;
		}

		public void ClampDarkColor()
		{
			if (darkColor.HasValue)
			{
				darkColor = darkColor.Value.Clamp();
			}
		}
	}
}
