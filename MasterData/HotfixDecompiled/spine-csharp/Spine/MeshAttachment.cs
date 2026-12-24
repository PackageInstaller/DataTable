namespace Spine
{
	public class MeshAttachment : VertexAttachment, IHasSequence
	{
		internal readonly Sequence sequence;

		internal float[] regionUVs;

		internal int[] triangles;

		internal int hullLength;

		internal string path;

		protected Color color = new Color(1f, 1f, 1f, 1f);

		private MeshAttachment sourceMesh;

		public int HullLength
		{
			get
			{
				return hullLength;
			}
			set
			{
				hullLength = value;
			}
		}

		public float[] RegionUVs
		{
			get
			{
				return regionUVs;
			}
			set
			{
				regionUVs = value;
			}
		}

		public int[] Triangles
		{
			get
			{
				return triangles;
			}
			set
			{
				triangles = value;
			}
		}

		public string Path
		{
			get
			{
				return path;
			}
			set
			{
				path = value;
			}
		}

		public Sequence Sequence => sequence;

		public MeshAttachment SourceMesh
		{
			get
			{
				return sourceMesh;
			}
			set
			{
				sourceMesh = value;
				if (value != null)
				{
					bones = value.bones;
					vertices = value.vertices;
					worldVerticesLength = value.worldVerticesLength;
					regionUVs = value.regionUVs;
					triangles = value.triangles;
					HullLength = value.HullLength;
					Edges = value.Edges;
					Width = value.Width;
					Height = value.Height;
				}
			}
		}

		public int[] Edges { get; set; }

		public float Width { get; set; }

		public float Height { get; set; }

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

		public MeshAttachment(string name, Sequence sequence)
			: base(name)
		{
			if (sequence == null)
			{
				throw new ArgumentException("sequence cannot be null.", "sequence");
			}
			this.sequence = sequence;
		}

		protected MeshAttachment(MeshAttachment other)
			: base(other)
		{
			if (sourceMesh != null)
			{
				throw new ArgumentException("Use newLinkedMesh to copy a linked mesh.");
			}
			path = other.path;
			color = other.color;
			regionUVs = new float[other.regionUVs.Length];
			Array.Copy(other.regionUVs, 0, regionUVs, 0, regionUVs.Length);
			triangles = new int[other.triangles.Length];
			Array.Copy(other.triangles, 0, triangles, 0, triangles.Length);
			hullLength = other.hullLength;
			sequence = new Sequence(other.sequence);
			if (other.Edges != null)
			{
				Edges = new int[other.Edges.Length];
				Array.Copy(other.Edges, 0, Edges, 0, Edges.Length);
			}
			Width = other.Width;
			Height = other.Height;
		}

		public void UpdateSequence()
		{
			sequence.Update(this);
		}

		public MeshAttachment NewLinkedMesh()
		{
			MeshAttachment meshAttachment = new MeshAttachment(Name, new Sequence(sequence));
			meshAttachment.timelineAttachment = timelineAttachment;
			meshAttachment.path = path;
			meshAttachment.color = color;
			meshAttachment.SourceMesh = ((sourceMesh != null) ? sourceMesh : this);
			meshAttachment.UpdateSequence();
			return meshAttachment;
		}

		public override Attachment Copy()
		{
			if (sourceMesh == null)
			{
				return new MeshAttachment(this);
			}
			return NewLinkedMesh();
		}

		internal static void ComputeUVs(TextureRegion region, float[] regionUVs, float[] uvs)
		{
			int num = uvs.Length;
			float num4;
			float num5;
			float num6;
			float num7;
			if (region is AtlasRegion { u: var u, v: var v } atlasRegion)
			{
				float num2 = (float)region.width / (region.u2 - region.u);
				float num3 = (float)region.height / (region.v2 - region.v);
				switch (atlasRegion.degrees)
				{
				case 90:
				{
					num4 = u - ((float)atlasRegion.originalHeight - atlasRegion.offsetY - (float)atlasRegion.packedWidth) / num2;
					num5 = v - ((float)atlasRegion.originalWidth - atlasRegion.offsetX - (float)atlasRegion.packedHeight) / num3;
					num6 = (float)atlasRegion.originalHeight / num2;
					num7 = (float)atlasRegion.originalWidth / num3;
					for (int j = 0; j < num; j += 2)
					{
						uvs[j] = num4 + regionUVs[j + 1] * num6;
						uvs[j + 1] = num5 + (1f - regionUVs[j]) * num7;
					}
					return;
				}
				case 180:
				{
					num4 = u - ((float)atlasRegion.originalWidth - atlasRegion.offsetX - (float)atlasRegion.packedWidth) / num2;
					num5 = v - atlasRegion.offsetY / num3;
					num6 = (float)atlasRegion.originalWidth / num2;
					num7 = (float)atlasRegion.originalHeight / num3;
					for (int k = 0; k < num; k += 2)
					{
						uvs[k] = num4 + (1f - regionUVs[k]) * num6;
						uvs[k + 1] = num5 + (1f - regionUVs[k + 1]) * num7;
					}
					return;
				}
				case 270:
				{
					num4 = u - atlasRegion.offsetY / num2;
					num5 = v - atlasRegion.offsetX / num3;
					num6 = (float)atlasRegion.originalHeight / num2;
					num7 = (float)atlasRegion.originalWidth / num3;
					for (int i = 0; i < num; i += 2)
					{
						uvs[i] = num4 + (1f - regionUVs[i + 1]) * num6;
						uvs[i + 1] = num5 + regionUVs[i] * num7;
					}
					return;
				}
				}
				num4 = u - atlasRegion.offsetX / num2;
				num5 = v - ((float)atlasRegion.originalHeight - atlasRegion.offsetY - (float)atlasRegion.packedHeight) / num3;
				num6 = (float)atlasRegion.originalWidth / num2;
				num7 = (float)atlasRegion.originalHeight / num3;
			}
			else if (region == null)
			{
				num4 = (num5 = 0f);
				num6 = (num7 = 1f);
			}
			else
			{
				num4 = region.u;
				num5 = region.v;
				num6 = region.u2 - num4;
				num7 = region.v2 - num5;
			}
			for (int l = 0; l < num; l += 2)
			{
				uvs[l] = num4 + regionUVs[l] * num6;
				uvs[l + 1] = num5 + regionUVs[l + 1] * num7;
			}
		}
	}
}
