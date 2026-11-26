using System;
using System.Buffers;
using System.IO;
using System.Text;
using Unity.Mathematics;

namespace SpaceNavigation.Chunked;

public static class ChunkPortalGraphSerializer
{
	private const uint Magic = 1196438355u;

	private const ushort Version = 2;

	private const int MaxNodeCount = 4194304;

	private const int MaxEdgeCount = 33554432;

	public const int MinSerializedBytes = 24;

	public const int MaxSerializedBytes = 536870912;

	public static byte[] Serialize(ChunkPortalGraph graph)
	{
		if (graph == null)
		{
			throw new ArgumentNullException("graph");
		}
		graph.Validate();
		checked
		{
			long num = 24 + 32L * unchecked((long)graph.Nodes.Length) + 12L * unchecked((long)graph.Edges.Length);
			if (graph.Nodes.Length > 4194304 || graph.Edges.Length > 33554432 || num > 536870912)
			{
				throw new ArgumentException("Portal graph is too large", "graph");
			}
			using MemoryStream memoryStream = new MemoryStream((int)num);
			using BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			binaryWriter.Write(1196438355u);
			binaryWriter.Write((ushort)2);
			binaryWriter.Write((ushort)0);
			binaryWriter.Write(graph.Nodes.Length);
			binaryWriter.Write(graph.Edges.Length);
			ChunkPortalNode[] nodes = graph.Nodes;
			unchecked
			{
				for (int i = 0; i < nodes.Length; i++)
				{
					ChunkPortalNode chunkPortalNode = nodes[i];
					binaryWriter.Write(chunkPortalNode.Chunk.x);
					binaryWriter.Write(chunkPortalNode.Chunk.y);
					binaryWriter.Write(chunkPortalNode.GatewayLocalId);
					binaryWriter.Write(chunkPortalNode.Component);
					binaryWriter.Write(chunkPortalNode.Position.x);
					binaryWriter.Write(chunkPortalNode.Position.y);
					binaryWriter.Write(chunkPortalNode.Position.z);
				}
				int[] offsets = graph.Offsets;
				foreach (int value in offsets)
				{
					binaryWriter.Write(value);
				}
				ChunkPortalEdge[] edges = graph.Edges;
				for (int i = 0; i < edges.Length; i++)
				{
					ChunkPortalEdge chunkPortalEdge = edges[i];
					binaryWriter.Write(chunkPortalEdge.Target);
					binaryWriter.Write(chunkPortalEdge.Cost);
					binaryWriter.Write(chunkPortalEdge.Clearance);
					binaryWriter.Write((byte)0);
					binaryWriter.Write((ushort)0);
				}
				binaryWriter.Flush();
			}
			binaryWriter.Write(Checksum(memoryStream.GetBuffer(), (int)memoryStream.Length));
			binaryWriter.Flush();
			return memoryStream.ToArray();
		}
	}

	public static ChunkPortalGraph Deserialize(byte[] bytes)
	{
		if (bytes == null)
		{
			throw new ArgumentNullException("bytes");
		}
		using MemoryStream stream = new MemoryStream(bytes, writable: false);
		return Deserialize(stream, bytes.Length);
	}

	public static ChunkPortalGraph Deserialize(Stream stream, int length, uint? expectedChecksum = null)
	{
		if (stream == null)
		{
			throw new ArgumentNullException("stream");
		}
		if (!stream.CanRead || !stream.CanSeek)
		{
			throw new ArgumentException("Stream must be readable and seekable");
		}
		if (length < 24 || length > 536870912 || stream.Position < 0 || stream.Position > stream.Length - length)
		{
			throw new InvalidDataException("Portal graph is truncated");
		}
		long position = stream.Position;
		int num = length - 4;
		stream.Position = position + num;
		uint num2;
		using (BinaryReader binaryReader = new BinaryReader(stream, Encoding.UTF8, leaveOpen: true))
		{
			num2 = binaryReader.ReadUInt32();
		}
		if ((expectedChecksum.HasValue && num2 != expectedChecksum.Value) || num2 != Checksum(stream, position, num))
		{
			throw new InvalidDataException("Portal graph checksum mismatch");
		}
		stream.Position = position;
		using BinaryReader binaryReader2 = new BinaryReader(stream, Encoding.UTF8, leaveOpen: true);
		if (binaryReader2.ReadUInt32() != 1196438355 || binaryReader2.ReadUInt16() != 2 || binaryReader2.ReadUInt16() != 0)
		{
			throw new NotSupportedException("Unsupported portal graph; rebake the scene");
		}
		int num3 = binaryReader2.ReadInt32();
		int num4 = binaryReader2.ReadInt32();
		ChunkPortalNode[] array;
		checked
		{
			long num5 = 16 + 28L * unchecked((long)num3) + 4L * unchecked((long)checked(num3 + 1)) + 12L * unchecked((long)num4) + 4;
			if (num3 < 0 || num3 > 4194304 || num4 < 0 || num4 > 33554432 || num5 != length)
			{
				throw new InvalidDataException("Invalid portal graph size");
			}
			array = new ChunkPortalNode[num3];
		}
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new ChunkPortalNode
			{
				Chunk = new int2(binaryReader2.ReadInt32(), binaryReader2.ReadInt32()),
				GatewayLocalId = binaryReader2.ReadUInt32(),
				Component = binaryReader2.ReadInt32(),
				Position = new float3(binaryReader2.ReadSingle(), binaryReader2.ReadSingle(), binaryReader2.ReadSingle())
			};
		}
		int[] array2 = new int[num3 + 1];
		for (int j = 0; j < array2.Length; j++)
		{
			array2[j] = binaryReader2.ReadInt32();
		}
		ChunkPortalEdge[] array3 = new ChunkPortalEdge[num4];
		for (int k = 0; k < array3.Length; k++)
		{
			array3[k] = new ChunkPortalEdge
			{
				Target = binaryReader2.ReadInt32(),
				Cost = binaryReader2.ReadSingle(),
				Clearance = binaryReader2.ReadByte()
			};
			if (binaryReader2.ReadByte() != 0 || binaryReader2.ReadUInt16() != 0)
			{
				throw new InvalidDataException("Portal edge reserved data is not zero");
			}
		}
		if (stream.Position != position + num)
		{
			throw new InvalidDataException("Unexpected portal graph data");
		}
		stream.Position = position + length;
		ChunkPortalGraph chunkPortalGraph = new ChunkPortalGraph();
		chunkPortalGraph.Nodes = array;
		chunkPortalGraph.Offsets = array2;
		chunkPortalGraph.Edges = array3;
		chunkPortalGraph.Validate();
		return chunkPortalGraph;
	}

	private static uint Checksum(byte[] bytes, int length)
	{
		uint num = 2166136261u;
		for (int i = 0; i < length; i++)
		{
			num = (num ^ bytes[i]) * 16777619;
		}
		return num;
	}

	private static uint Checksum(Stream stream, long offset, int length)
	{
		uint num = 2166136261u;
		byte[] array = ArrayPool<byte>.Shared.Rent(Math.Min(8192, Math.Max(1, length)));
		try
		{
			stream.Position = offset;
			int num2 = length;
			while (num2 > 0)
			{
				int num3 = stream.Read(array, 0, Math.Min(array.Length, num2));
				if (num3 == 0)
				{
					throw new EndOfStreamException();
				}
				for (int i = 0; i < num3; i++)
				{
					num = (num ^ array[i]) * 16777619;
				}
				num2 -= num3;
			}
			return num;
		}
		finally
		{
			ArrayPool<byte>.Shared.Return(array);
		}
	}
}
