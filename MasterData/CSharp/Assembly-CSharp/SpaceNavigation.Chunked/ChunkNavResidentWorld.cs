using System;
using System.Collections.Generic;
using TaggedAlloc;
using Unity.Collections;
using Unity.Mathematics;

namespace SpaceNavigation.Chunked;

public sealed class ChunkNavResidentWorld : IDisposable
{
	private NativeArray<ResidentChunkHeader> _headers;

	private NativeParallelHashMap<int2, int> _coordToSlot;

	private NativeParallelHashSet<int2> _knownChunks;

	private bool _ownsKnownChunks;

	private NativeArray<ulong> _freeMasks;

	private NativeArray<ulong> _refinedMasks;

	private NativeArray<uint> _prefixes;

	private NativeArray<ulong> _occupancy;

	private NativeArray<byte> _clearances;

	public uint Generation { get; private set; }

	public bool IsCreated => _headers.IsCreated;

	public ChunkNavWorldView View => new ChunkNavWorldView
	{
		Config = Config,
		BoundsMin = BoundsMin,
		BoundsMax = BoundsMax,
		Chunks = _headers,
		CoordToSlot = _coordToSlot,
		KnownChunks = _knownChunks,
		FreeMasks = _freeMasks,
		RefinedMasks = _refinedMasks,
		RefinedPrefixes = _prefixes,
		Occupancy = _occupancy,
		Clearances = _clearances,
		PointAgent = (Config.MaxAgentRadius <= 0.01f)
	};

	public ChunkNavConfig Config { get; private set; }

	public float3 BoundsMin { get; private set; }

	public float3 BoundsMax { get; private set; }

	public static ChunkNavResidentWorld Create(ChunkNavPackManifest manifest, IReadOnlyList<ChunkNavData> residentChunks, uint generation, Allocator allocator = Allocator.Persistent)
	{
		ChunkNavResidentWorld chunkNavResidentWorld = new ChunkNavResidentWorld();
		chunkNavResidentWorld.Initialize(manifest, residentChunks, generation, allocator);
		return chunkNavResidentWorld;
	}

	internal void Initialize(ChunkNavPackManifest manifest, IReadOnlyList<ChunkNavData> residentChunks, uint generation, Allocator allocator = Allocator.Persistent, NativeParallelHashSet<int2> borrowedKnownChunks = default(NativeParallelHashSet<int2>))
	{
		if (manifest?.Entries == null || manifest.Entries.Length == 0)
		{
			throw new ArgumentException("Manifest is empty", "manifest");
		}
		if (residentChunks == null)
		{
			throw new ArgumentNullException("residentChunks");
		}
		manifest.Config.Validate();
		bool flag = manifest.Config.MaxAgentRadius <= 0.01f;
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		for (int i = 0; i < residentChunks.Count; i++)
		{
			ChunkNavData chunkNavData = residentChunks.get_Item(i) ?? throw new ArgumentException("Resident chunk is null");
			chunkNavData.Validate();
			if (!SameConfig(manifest.Config, chunkNavData.Config))
			{
				throw new ArgumentException("Resident chunk does not match manifest");
			}
			checked
			{
				num += chunkNavData.FreeMasks.Length;
				num2 += chunkNavData.RefinedPrefixes.Length;
				num3 += chunkNavData.Occupancy.Length;
				if (!flag)
				{
					num4 += chunkNavData.Clearances.Length;
				}
			}
		}
		Config = manifest.Config;
		BoundsMin = manifest.BoundsMin;
		BoundsMax = manifest.BoundsMax;
		Generation = generation;
		try
		{
			EnsureExact(ref _headers, residentChunks.Count, allocator);
			if (!_coordToSlot.IsCreated)
			{
				_coordToSlot = NativeTagFactory.CreateParallelHashMap<int2, int>(math.max(1, residentChunks.Count), allocator, NativeTagId.SpaceNavigation);
			}
			if (borrowedKnownChunks.IsCreated)
			{
				if (_ownsKnownChunks && _knownChunks.IsCreated)
				{
					_knownChunks.Dispose();
				}
				_knownChunks = borrowedKnownChunks;
				_ownsKnownChunks = false;
			}
			else if (!_ownsKnownChunks || !_knownChunks.IsCreated)
			{
				_knownChunks = NativeTagFactory.CreateParallelHashSet<int2>(manifest.Entries.Length, allocator, NativeTagId.SpaceNavigation);
				_ownsKnownChunks = true;
			}
			EnsureExact(ref _freeMasks, num, allocator);
			EnsureExact(ref _refinedMasks, num, allocator);
			EnsureExact(ref _prefixes, num2, allocator);
			EnsureExact(ref _occupancy, num3, allocator);
			EnsureExact(ref _clearances, num4, allocator);
			if (_ownsKnownChunks)
			{
				_knownChunks.Clear();
				ChunkNavPackEntry[] entries = manifest.Entries;
				for (int j = 0; j < entries.Length; j++)
				{
					ChunkNavPackEntry chunkNavPackEntry = entries[j];
					if (!_knownChunks.Add(chunkNavPackEntry.Coord))
					{
						throw new ArgumentException("Manifest has duplicate chunk coordinates", "manifest");
					}
				}
			}
			_coordToSlot.Clear();
			int num5 = 0;
			int num6 = 0;
			int num7 = 0;
			int num8 = 0;
			for (int k = 0; k < residentChunks.Count; k++)
			{
				ChunkNavData chunkNavData2 = residentChunks.get_Item(k);
				if (!_knownChunks.Contains(chunkNavData2.Coord))
				{
					throw new ArgumentException("Resident chunk does not match manifest");
				}
				_headers.set_Item(k, new ResidentChunkHeader
				{
					Coord = chunkNavData2.Coord,
					CoarseCount = chunkNavData2.Config.CoarseCount,
					MaskWordOffset = num5,
					MaskWordCount = chunkNavData2.FreeMasks.Length,
					PrefixOffset = num6,
					OccupancyOffset = num7,
					OccupancyCount = chunkNavData2.Occupancy.Length,
					ClearanceOffset = (flag ? checked(num7 * 64) : num8),
					ClearanceCount = (flag ? (chunkNavData2.Occupancy.Length * 64) : chunkNavData2.Clearances.Length)
				});
				if (!_coordToSlot.TryAdd(chunkNavData2.Coord, k))
				{
					throw new ArgumentException("Resident chunk does not match manifest");
				}
				Copy(chunkNavData2.FreeMasks, _freeMasks, num5);
				Copy(chunkNavData2.RefinedMasks, _refinedMasks, num5);
				Copy(chunkNavData2.RefinedPrefixes, _prefixes, num6);
				Copy(chunkNavData2.Occupancy, _occupancy, num7);
				if (!flag)
				{
					Copy(chunkNavData2.Clearances, _clearances, num8);
				}
				num5 += chunkNavData2.FreeMasks.Length;
				num6 += chunkNavData2.RefinedPrefixes.Length;
				num7 += chunkNavData2.Occupancy.Length;
				if (!flag)
				{
					num8 += chunkNavData2.Clearances.Length;
				}
			}
		}
		catch
		{
			Dispose();
			throw;
		}
	}

	public void Dispose()
	{
		if (_headers.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref _headers);
		}
		if (_coordToSlot.IsCreated)
		{
			_coordToSlot.Dispose();
		}
		if (_ownsKnownChunks && _knownChunks.IsCreated)
		{
			_knownChunks.Dispose();
		}
		_knownChunks = default;
		_ownsKnownChunks = false;
		if (_freeMasks.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref _freeMasks);
		}
		if (_refinedMasks.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref _refinedMasks);
		}
		if (_prefixes.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref _prefixes);
		}
		if (_occupancy.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref _occupancy);
		}
		if (_clearances.IsCreated)
		{
			NativeTaggedDisposeExtensions.DisposeWithStat(ref _clearances);
		}
	}

	private static void Copy<T>(T[] source, NativeArray<T> target, int offset) where T : unmanaged
	{
		for (int i = 0; i < source.Length; i++)
		{
			target.set_Item(offset + i, source[i]);
		}
	}

	private static void EnsureExact<T>(ref NativeArray<T> array, int count, Allocator allocator) where T : unmanaged
	{
		if (!array.IsCreated || array.Length != count)
		{
			if (array.IsCreated)
			{
				NativeTaggedDisposeExtensions.DisposeWithStat(ref array);
			}
			array = NativeTagFactory.CreateArray<T>(count, allocator, NativeTagId.SpaceNavigation, NativeArrayOptions.UninitializedMemory);
		}
	}

	private static bool SameConfig(ChunkNavConfig a, ChunkNavConfig b)
	{
		if (math.all(a.Origin == b.Origin) && a.MaxY == b.MaxY && a.MaxAgentRadius == b.MaxAgentRadius)
		{
			return a.CoarseY == b.CoarseY;
		}
		return false;
	}
}
