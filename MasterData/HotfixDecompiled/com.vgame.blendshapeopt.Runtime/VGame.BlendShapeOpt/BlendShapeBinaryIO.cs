namespace VGame.BlendShapeOpt
{
	public static class BlendShapeBinaryIO
	{
		private const uint MAGIC = 1178882882u;

		private const ushort VERSION = 1;

		public static void Write(Stream stream, BlendShapeData data, BlendShapeFormatFlags flags)
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			if (data.DeltaVertices == null)
			{
				throw new ArgumentException("DeltaVertices is null", "data");
			}
			bool flag = (flags & BlendShapeFormatFlags.Sparse) != 0;
			bool flag2 = (flags & BlendShapeFormatFlags.HasNormals) != 0;
			bool flag3 = (flags & BlendShapeFormatFlags.HasTangents) != 0;
			if (flag && data.SparseIndices == null)
			{
				throw new ArgumentException("Sparse flag set but SparseIndices is null");
			}
			if (flag2 && data.DeltaNormals == null)
			{
				throw new ArgumentException("HasNormals flag set but DeltaNormals is null");
			}
			if (flag3 && data.DeltaTangents == null)
			{
				throw new ArgumentException("HasTangents flag set but DeltaTangents is null");
			}
			if (data.VertexCount > 65535)
			{
				flags |= BlendShapeFormatFlags.Index32;
			}
			int num = (flag ? data.SparseIndices.Length : data.VertexCount);
			byte[] bytes = Encoding.UTF8.GetBytes(data.ShapeName ?? "");
			if (bytes.Length > 65535)
			{
				throw new ArgumentException("Shape name too long");
			}
			using BinaryWriter binaryWriter = new BinaryWriter(stream, Encoding.UTF8, leaveOpen: true);
			binaryWriter.Write(1178882882u);
			binaryWriter.Write((ushort)1);
			binaryWriter.Write((ushort)flags);
			binaryWriter.Write(data.VertexCount);
			binaryWriter.Write(num);
			binaryWriter.Write(data.FrameWeight);
			binaryWriter.Write((ushort)bytes.Length);
			binaryWriter.Write(bytes);
			if (flag)
			{
				bool flag4 = (flags & BlendShapeFormatFlags.Index32) != 0;
				for (int i = 0; i < num; i++)
				{
					if (flag4)
					{
						binaryWriter.Write(data.SparseIndices[i]);
					}
					else
					{
						binaryWriter.Write((ushort)data.SparseIndices[i]);
					}
				}
			}
			bool half = (flags & BlendShapeFormatFlags.HalfPrecision) != 0;
			WriteVectors(binaryWriter, data.DeltaVertices, num, half);
			if (flag2)
			{
				WriteVectors(binaryWriter, data.DeltaNormals, num, half);
			}
			if (flag3)
			{
				WriteVectors(binaryWriter, data.DeltaTangents, num, half);
			}
		}

		public static BlendShapeData Read(Stream stream)
		{
			using BinaryReader binaryReader = new BinaryReader(stream, Encoding.UTF8, leaveOpen: true);
			uint num = binaryReader.ReadUInt32();
			if (num != 1178882882)
			{
				throw new InvalidDataException($"Not a BSDF file (magic=0x{num:X8})");
			}
			ushort num2 = binaryReader.ReadUInt16();
			if (num2 != 1)
			{
				throw new InvalidDataException($"Unsupported BSDF version: {num2}");
			}
			BlendShapeFormatFlags blendShapeFormatFlags = (BlendShapeFormatFlags)binaryReader.ReadUInt16();
			int vertexCount = binaryReader.ReadInt32();
			int num3 = binaryReader.ReadInt32();
			float frameWeight = binaryReader.ReadSingle();
			int count = binaryReader.ReadUInt16();
			string shapeName = Encoding.UTF8.GetString(binaryReader.ReadBytes(count));
			BlendShapeData blendShapeData = new BlendShapeData
			{
				ShapeName = shapeName,
				FrameWeight = frameWeight,
				VertexCount = vertexCount
			};
			if ((blendShapeFormatFlags & BlendShapeFormatFlags.Sparse) != 0)
			{
				bool flag = (blendShapeFormatFlags & BlendShapeFormatFlags.Index32) != 0;
				blendShapeData.SparseIndices = new int[num3];
				for (int i = 0; i < num3; i++)
				{
					blendShapeData.SparseIndices[i] = (flag ? binaryReader.ReadInt32() : binaryReader.ReadUInt16());
				}
			}
			bool half = (blendShapeFormatFlags & BlendShapeFormatFlags.HalfPrecision) != 0;
			blendShapeData.DeltaVertices = ReadVectors(binaryReader, num3, half);
			if ((blendShapeFormatFlags & BlendShapeFormatFlags.HasNormals) != 0)
			{
				blendShapeData.DeltaNormals = ReadVectors(binaryReader, num3, half);
			}
			if ((blendShapeFormatFlags & BlendShapeFormatFlags.HasTangents) != 0)
			{
				blendShapeData.DeltaTangents = ReadVectors(binaryReader, num3, half);
			}
			return blendShapeData;
		}

		private static void WriteVectors(BinaryWriter w, Vector3[] src, int count, bool half)
		{
			for (int i = 0; i < count; i++)
			{
				Vector3 vector = src[i];
				if (half)
				{
					w.Write(HalfFloat.FromFloat(vector.x));
					w.Write(HalfFloat.FromFloat(vector.y));
					w.Write(HalfFloat.FromFloat(vector.z));
				}
				else
				{
					w.Write(vector.x);
					w.Write(vector.y);
					w.Write(vector.z);
				}
			}
		}

		private static Vector3[] ReadVectors(BinaryReader r, int count, bool half)
		{
			Vector3[] array = new Vector3[count];
			for (int i = 0; i < count; i++)
			{
				if (half)
				{
					array[i] = new Vector3(HalfFloat.ToFloat(r.ReadUInt16()), HalfFloat.ToFloat(r.ReadUInt16()), HalfFloat.ToFloat(r.ReadUInt16()));
				}
				else
				{
					array[i] = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle());
				}
			}
			return array;
		}
	}
}
