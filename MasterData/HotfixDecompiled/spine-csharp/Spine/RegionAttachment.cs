namespace Spine
{
	public class RegionAttachment : Attachment, IHasSequence
	{
		public const int BLX = 0;

		public const int BLY = 1;

		public const int ULX = 2;

		public const int ULY = 3;

		public const int URX = 4;

		public const int URY = 5;

		public const int BRX = 6;

		public const int BRY = 7;

		internal readonly Sequence sequence;

		internal float x;

		internal float y;

		internal float rotation;

		internal float scaleX = 1f;

		internal float scaleY = 1f;

		internal float width;

		internal float height;

		protected Color color = new Color(1f, 1f, 1f, 1f);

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

		public float Rotation
		{
			get
			{
				return rotation;
			}
			set
			{
				rotation = value;
			}
		}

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
				return scaleY;
			}
			set
			{
				scaleY = value;
			}
		}

		public float Width
		{
			get
			{
				return width;
			}
			set
			{
				width = value;
			}
		}

		public float Height
		{
			get
			{
				return height;
			}
			set
			{
				height = value;
			}
		}

		public string Path { get; set; }

		public Sequence Sequence => sequence;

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

		public RegionAttachment(string name, Sequence sequence)
			: base(name)
		{
			if (sequence == null)
			{
				throw new ArgumentException("sequence cannot be null.", "sequence");
			}
			this.sequence = sequence;
		}

		public RegionAttachment(RegionAttachment other)
			: base(other)
		{
			Path = other.Path;
			x = other.x;
			y = other.y;
			scaleX = other.scaleX;
			scaleY = other.scaleY;
			rotation = other.rotation;
			width = other.width;
			height = other.height;
			color = other.color;
			sequence = new Sequence(other.sequence);
		}

		public void ComputeWorldVertices(Slot slot, float[] vertexOffsets, float[] worldVertices, int offset, int stride = 2)
		{
			BonePose appliedPose = slot.Bone.AppliedPose;
			float worldX = appliedPose.worldX;
			float worldY = appliedPose.worldY;
			float a = appliedPose.a;
			float b = appliedPose.b;
			float c = appliedPose.c;
			float d = appliedPose.d;
			float num = vertexOffsets[6];
			float num2 = vertexOffsets[7];
			worldVertices[offset] = num * a + num2 * b + worldX;
			worldVertices[offset + 1] = num * c + num2 * d + worldY;
			offset += stride;
			num = vertexOffsets[0];
			num2 = vertexOffsets[1];
			worldVertices[offset] = num * a + num2 * b + worldX;
			worldVertices[offset + 1] = num * c + num2 * d + worldY;
			offset += stride;
			num = vertexOffsets[2];
			num2 = vertexOffsets[3];
			worldVertices[offset] = num * a + num2 * b + worldX;
			worldVertices[offset + 1] = num * c + num2 * d + worldY;
			offset += stride;
			num = vertexOffsets[4];
			num2 = vertexOffsets[5];
			worldVertices[offset] = num * a + num2 * b + worldX;
			worldVertices[offset + 1] = num * c + num2 * d + worldY;
		}

		public float[] GetOffsets(SlotPose pose)
		{
			return sequence.GetOffsets(sequence.ResolveIndex(pose));
		}

		public void UpdateSequence()
		{
			sequence.Update(this);
		}

		public override Attachment Copy()
		{
			return new RegionAttachment(this);
		}

		internal static void ComputeUVs(TextureRegion region, float x, float y, float scaleX, float scaleY, float rotation, float width, float height, float[] offset, float[] uvs)
		{
			float num = width / 2f;
			float num2 = height / 2f;
			float num3 = 0f - num;
			float num4 = 0f - num2;
			bool flag = false;
			if (region is AtlasRegion atlasRegion)
			{
				num3 += atlasRegion.offsetX / (float)atlasRegion.originalWidth * width;
				num4 += atlasRegion.offsetY / (float)atlasRegion.originalHeight * height;
				if (atlasRegion.degrees == 90)
				{
					flag = true;
					num -= ((float)atlasRegion.originalWidth - atlasRegion.offsetX - (float)atlasRegion.packedHeight) / (float)atlasRegion.originalWidth * width;
					num2 -= ((float)atlasRegion.originalHeight - atlasRegion.offsetY - (float)atlasRegion.packedWidth) / (float)atlasRegion.originalHeight * height;
				}
				else
				{
					num -= ((float)atlasRegion.originalWidth - atlasRegion.offsetX - (float)atlasRegion.packedWidth) / (float)atlasRegion.originalWidth * width;
					num2 -= ((float)atlasRegion.originalHeight - atlasRegion.offsetY - (float)atlasRegion.packedHeight) / (float)atlasRegion.originalHeight * height;
				}
			}
			num3 *= scaleX;
			num4 *= scaleY;
			num *= scaleX;
			num2 *= scaleY;
			float num5 = rotation * (MathF.PI / 180f);
			float num6 = (float)Math.Cos(num5);
			float num7 = (float)Math.Sin(num5);
			float num8 = num3 * num6 + x;
			float num9 = num3 * num7;
			float num10 = num4 * num6 + y;
			float num11 = num4 * num7;
			float num12 = num * num6 + x;
			float num13 = num * num7;
			float num14 = num2 * num6 + y;
			float num15 = num2 * num7;
			offset[0] = num8 - num11;
			offset[1] = num10 + num9;
			offset[2] = num8 - num15;
			offset[3] = num14 + num9;
			offset[4] = num12 - num15;
			offset[5] = num14 + num13;
			offset[6] = num12 - num11;
			offset[7] = num10 + num13;
			if (region == null)
			{
				uvs[0] = 0f;
				uvs[1] = 0f;
				uvs[2] = 0f;
				uvs[3] = 1f;
				uvs[4] = 1f;
				uvs[5] = 1f;
				uvs[6] = 1f;
				uvs[7] = 0f;
				return;
			}
			uvs[0] = region.u2;
			uvs[3] = region.v2;
			uvs[4] = region.u;
			uvs[7] = region.v;
			if (flag)
			{
				uvs[1] = region.v;
				uvs[2] = region.u2;
				uvs[5] = region.v2;
				uvs[6] = region.u;
			}
			else
			{
				uvs[1] = region.v2;
				uvs[2] = region.u;
				uvs[5] = region.v;
				uvs[6] = region.u2;
			}
		}
	}
}
