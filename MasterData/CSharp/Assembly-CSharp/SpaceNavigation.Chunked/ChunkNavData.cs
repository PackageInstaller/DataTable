using System;
using System.IO;
using Unity.Mathematics;

namespace SpaceNavigation.Chunked;

public sealed class ChunkNavData
{
	public ChunkNavConfig Config;

	public int2 Coord;

	public ulong[] FreeMasks;

	public ulong[] RefinedMasks;

	public uint[] RefinedPrefixes;

	public ulong[] Occupancy;

	public byte[] Clearances;

	public static ChunkNavData Build(ChunkNavConfig config, int2 coord, ulong[] coarseOccupancy)
	{
		return Build(config, coord, coarseOccupancy, null);
	}

	public static ChunkNavData Build(ChunkNavConfig config, int2 coord, ulong[] coarseOccupancy, byte[][] coarseClearances)
	{
		config.Validate();
		if (coarseOccupancy == null || coarseOccupancy.Length != config.CoarseCount)
		{
			throw new ArgumentException("Coarse occupancy count does not match chunk config", "coarseOccupancy");
		}
		if (coarseClearances != null && coarseClearances.Length != config.CoarseCount)
		{
			throw new ArgumentException("Coarse clearance count does not match chunk config", "coarseClearances");
		}
		ulong[] array = new ulong[config.MaskWordCount];
		ulong[] array2 = new ulong[config.MaskWordCount];
		int num = 0;
		for (int i = 0; i < coarseOccupancy.Length; i++)
		{
			ulong num2 = coarseOccupancy[i];
			byte[] array3 = ((coarseClearances != null) ? coarseClearances[i] : null);
			if (array3 == null)
			{
				switch (num2)
				{
				case 0uL:
					array[i >> 6] |= (ulong)(1L << i);
					break;
				default:
					array2[i >> 6] |= (ulong)(1L << i);
					num++;
					break;
				case ulong.MaxValue:
					break;
				}
				continue;
			}
			ValidateFineClearance(num2, array3);
			bool flag = num2 == 0;
			for (int j = 0; (j < array3.Length) & flag; j++)
			{
				flag = array3[j] == byte.MaxValue;
			}
			if (flag)
			{
				array[i >> 6] |= (ulong)(1L << i);
			}
			else if (num2 != ulong.MaxValue)
			{
				array2[i >> 6] |= (ulong)(1L << i);
				num++;
			}
		}
		uint[] array4 = new uint[config.MaskWordCount + 1];
		ulong[] array5 = new ulong[num];
		byte[] array6 = ((coarseClearances == null) ? Array.Empty<byte>() : new byte[checked(num * 64)]);
		int num3 = 0;
		for (int k = 0; k < array2.Length; k++)
		{
			array4[k] = (uint)num3;
			for (ulong num4 = array2[k]; num4 != 0L; num4 &= num4 - 1)
			{
				int num5 = math.tzcnt(num4);
				int num6 = (k << 6) + num5;
				ulong num7 = coarseOccupancy[num6];
				array5[num3] = num7;
				byte[] array7 = ((coarseClearances != null) ? coarseClearances[num6] : null);
				int destinationIndex = num3 * 64;
				if (array7 != null)
				{
					Array.Copy(array7, 0, array6, destinationIndex, 64);
				}
				num3++;
			}
		}
		array4[^1] = (uint)num3;
		ChunkNavData chunkNavData = new ChunkNavData();
		chunkNavData.Config = config;
		chunkNavData.Coord = coord;
		chunkNavData.FreeMasks = array;
		chunkNavData.RefinedMasks = array2;
		chunkNavData.RefinedPrefixes = array4;
		chunkNavData.Occupancy = array5;
		chunkNavData.Clearances = array6;
		chunkNavData.Validate();
		return chunkNavData;
	}

	public void Validate()
	{
		Config.Validate();
		bool flag = Config.MaxAgentRadius <= 0.01f;
		int num = checked(Occupancy.Length * 64);
		bool flag2 = ((!flag) ? (Clearances.Length == num) : (Clearances.Length == 0 || Clearances.Length == num));
		if (FreeMasks == null || RefinedMasks == null || RefinedPrefixes == null || Occupancy == null || Clearances == null || FreeMasks.Length != Config.MaskWordCount || RefinedMasks.Length != Config.MaskWordCount || RefinedPrefixes.Length != Config.MaskWordCount + 1 || !flag2)
		{
			throw new InvalidDataException("Invalid chunk section length");
		}
		if (RefinedPrefixes[0] != 0)
		{
			throw new InvalidDataException("Refined prefix must start at zero");
		}
		uint num2 = 0u;
		for (int i = 0; i < RefinedMasks.Length; i++)
		{
			if ((FreeMasks[i] & RefinedMasks[i]) != 0L)
			{
				throw new InvalidDataException("Chunk masks overlap");
			}
			if (RefinedPrefixes[i] != num2)
			{
				throw new InvalidDataException("Invalid refined prefix");
			}
			num2 += (uint)math.countbits(RefinedMasks[i]);
			if (RefinedPrefixes[i + 1] != num2)
			{
				throw new InvalidDataException("Invalid refined prefix delta");
			}
		}
		int num3 = Config.CoarseCount & 0x3F;
		if (num3 != 0)
		{
			ulong num4 = (ulong)((1L << num3) - 1);
			if (((FreeMasks[FreeMasks.Length - 1] | RefinedMasks[RefinedMasks.Length - 1]) & ~num4) != 0L)
			{
				throw new InvalidDataException("Chunk mask tail bits must be zero");
			}
		}
		if (num2 != Occupancy.Length)
		{
			throw new InvalidDataException("Refined count does not match occupancy");
		}
		for (int j = 0; j < Occupancy.Length; j++)
		{
			int num5 = j * 64;
			if (Clearances.Length != 0)
			{
				ValidateFineClearance(Occupancy[j], Clearances, num5);
			}
			bool flag3 = Occupancy[j] == 0;
			if (Clearances.Length != 0)
			{
				for (int k = 0; (k < 64) & flag3; k++)
				{
					flag3 = Clearances[num5 + k] == byte.MaxValue;
				}
			}
			if (flag3)
			{
				throw new InvalidDataException("Saturated refined cell must be coarse free");
			}
		}
	}

	public byte GetClearance(uint localId)
	{
		int coarseIndex = ChunkNavGrid.GetCoarseIndex(localId);
		if ((uint)coarseIndex >= (uint)Config.CoarseCount)
		{
			return 0;
		}
		if ((FreeMasks[coarseIndex >> 6] & (ulong)(1L << coarseIndex)) != 0L)
		{
			return byte.MaxValue;
		}
		if ((RefinedMasks[coarseIndex >> 6] & (ulong)(1L << coarseIndex)) == 0L)
		{
			return 0;
		}
		int num = coarseIndex >> 6;
		ulong num2 = (ulong)(((coarseIndex & 0x3F) == 0) ? 0 : ((1L << coarseIndex) - 1));
		int num3 = (int)RefinedPrefixes[num] + math.countbits(RefinedMasks[num] & num2);
		int num4 = ((!ChunkNavGrid.IsCoarseId(localId)) ? ChunkNavGrid.GetFineBit(localId) : 0);
		if (Clearances.Length != 0)
		{
			return Clearances[num3 * 64 + num4];
		}
		if ((Occupancy[num3] & (ulong)(1L << num4)) == 0L)
		{
			return byte.MaxValue;
		}
		return 0;
	}

	private static void ValidateFineClearance(ulong occupancy, byte[] clearances, int offset = 0)
	{
		if (clearances == null || offset < 0 || offset > clearances.Length - 64)
		{
			throw new InvalidDataException("Invalid fine clearance count");
		}
		if (occupancy == ulong.MaxValue)
		{
			for (int i = 0; i < 64; i++)
			{
				if (clearances[offset + i] != 0)
				{
					throw new InvalidDataException("Blocked fine cell has clearance");
				}
			}
			return;
		}
		for (int j = 0; j < 64; j++)
		{
			if ((occupancy & (ulong)(1L << j)) != 0 != (clearances[offset + j] == 0))
			{
				throw new InvalidDataException("Fine clearance does not match occupancy");
			}
		}
	}
}
