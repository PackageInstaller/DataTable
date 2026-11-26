using System;
using System.Collections.Generic;
using System.IO;
using Azur.Core.MMap;
using Azur.Gameplay.Log;
using Lens.Gameplay.RefLibs.Criware;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Streaming.Runtime;

public static class SceneSoundRuntimeBuilder
{
	private const int Magic = 1397638227;

	public const int CurrentVersion = 2;

	public static SoundRuntimeBlob Build(SoundConfigData so)
	{
		if (so.dataVersion != 2)
		{
			MJLog.LogError("[SoundBaking] SoundConfigData 数据版本过旧({0} -> {1})，请重新烘焙场景音效: {2}", so.dataVersion, 2, so.name, ELogModule.Audio);
			return null;
		}
		SoundRuntimeBlob soundRuntimeBlob = new SoundRuntimeBlob();
		soundRuntimeBlob.baseTileSize = so.baseTileSize;
		BuildLevelNames(so, out soundRuntimeBlob.levelNames, out var levelNameToIndex);
		BuildSounds(so, levelNameToIndex, out soundRuntimeBlob.sounds, out var hashToIndex);
		BuildAreas(so, hashToIndex, out soundRuntimeBlob.areas, out soundRuntimeBlob.areaPoints, out soundRuntimeBlob.areaSoundIndices, out var hashToIndex2);
		BuildObstructions(so, levelNameToIndex, out soundRuntimeBlob.obstructions, out var hashToIndex3);
		BuildCurveSounds(so, levelNameToIndex, hashToIndex, out soundRuntimeBlob.curves, out soundRuntimeBlob.curveSoundIndices, out var curveHashToIndex);
		BuildBlockCurveMapping(so, curveHashToIndex, out soundRuntimeBlob.blockCurveRanges, out soundRuntimeBlob.blockCurveIndices);
		BuildMultiSoundGroups(so, levelNameToIndex, hashToIndex, out soundRuntimeBlob.multiSoundGroups, out soundRuntimeBlob.multiGroupSoundIndices, out Dictionary<int, (int, int)> blockGroupRanges);
		BuildBlocks(so, hashToIndex, hashToIndex2, hashToIndex3, soundRuntimeBlob.blockCurveRanges, blockGroupRanges, out soundRuntimeBlob.blocks, out soundRuntimeBlob.blockSoundIndices, out soundRuntimeBlob.blockAreaIndices, out soundRuntimeBlob.blockObstructionIndices);
		return soundRuntimeBlob;
	}

	private static void BuildBlockCurveMapping(SoundConfigData so, Dictionary<int, int> curveHashToIndex, out BlockCurveRange[] blockCurveRanges, out int[] blockCurveIndices)
	{
		List<int> list = new List<int>();
		blockCurveRanges = new BlockCurveRange[so.existsBlockList.Count];
		for (int i = 0; i < so.existsBlockList.Count; i++)
		{
			SoundBlockData soundBlockData = so.existsBlockList.get_Item(i);
			int count = list.Count;
			HashSet<int> hashSet = new HashSet<int>();
			foreach (CurveMultiSoundInfo curveMultiSoundInfo in soundBlockData.curveMultiSoundInfoList)
			{
				if (curveHashToIndex.TryGetValue(curveMultiSoundInfo.curveHash, out var value))
				{
					hashSet.Add(value);
				}
			}
			foreach (int item in hashSet)
			{
				list.Add(item);
			}
			blockCurveRanges[i] = new BlockCurveRange
			{
				curveStart = count,
				curveCount = hashSet.Count
			};
		}
		blockCurveIndices = list.ToArray();
	}

	private static void BuildCurveSounds(SoundConfigData so, Dictionary<string, int> levelNameToIndex, Dictionary<int, int> soundHashToIndex, out CurveRuntimeInfo[] curves, out int[] curveSoundIndices, out Dictionary<int, int> curveHashToIndex)
	{
		Dictionary<int, HashSet<int>> dictionary = new Dictionary<int, HashSet<int>>();
		foreach (SoundBlockData existsBlock in so.existsBlockList)
		{
			foreach (CurveMultiSoundInfo curveMultiSoundInfo in existsBlock.curveMultiSoundInfoList)
			{
				if (!dictionary.TryGetValue(curveMultiSoundInfo.curveHash, out var value))
				{
					value = new HashSet<int>();
					dictionary.set_Item(curveMultiSoundInfo.curveHash, value);
				}
				foreach (int multiSoundHash in curveMultiSoundInfo.multiSoundHashList)
				{
					value.Add(multiSoundHash);
				}
			}
		}
		Dictionary<int, string> dictionary2 = new Dictionary<int, string>();
		foreach (SoundBlockData existsBlock2 in so.existsBlockList)
		{
			foreach (CurveMultiSoundInfo curveMultiSoundInfo2 in existsBlock2.curveMultiSoundInfoList)
			{
				if (!string.IsNullOrEmpty(curveMultiSoundInfo2?.levelName) && !dictionary2.ContainsKey(curveMultiSoundInfo2.curveHash))
				{
					dictionary2.set_Item(curveMultiSoundInfo2.curveHash, curveMultiSoundInfo2.levelName);
				}
			}
		}
		List<CurveRuntimeInfo> list = new List<CurveRuntimeInfo>();
		List<int> list2 = new List<int>();
		curveHashToIndex = new Dictionary<int, int>(dictionary.Count);
		foreach (KeyValuePair<int, HashSet<int>> item in dictionary)
		{
			int count = list2.Count;
			foreach (int item2 in item.Value)
			{
				list2.Add(soundHashToIndex.get_Item(item2));
			}
			int count2 = list.Count;
			curveHashToIndex.set_Item(item.Key, count2);
			int levelIndex = (dictionary2.TryGetValue(item.Key, out var value2) ? GetLevelIndex(value2, levelNameToIndex) : (-1));
			list.Add(new CurveRuntimeInfo
			{
				curveHash = item.Key,
				soundStart = count,
				soundCount = item.Value.Count,
				levelIndex = levelIndex
			});
		}
		curves = list.ToArray();
		curveSoundIndices = list2.ToArray();
	}

	private static void BuildLevelNames(SoundConfigData so, out string[] levelNames, out Dictionary<string, int> levelNameToIndex)
	{
		List<string> names = new List<string>();
		Dictionary<string, int> map = new Dictionary<string, int>();
		if (so.soundDataList != null)
		{
			foreach (SoundData soundData in so.soundDataList)
			{
				AddLevel(soundData?.levelName);
			}
		}
		if (so.soundObstructionDataList != null)
		{
			foreach (SoundObstructionData soundObstructionData in so.soundObstructionDataList)
			{
				AddLevel(soundObstructionData?.levelName);
			}
		}
		if (so.existsBlockList != null)
		{
			foreach (SoundBlockData existsBlock in so.existsBlockList)
			{
				if (existsBlock?.curveMultiSoundInfoList == null)
				{
					continue;
				}
				foreach (CurveMultiSoundInfo curveMultiSoundInfo in existsBlock.curveMultiSoundInfoList)
				{
					AddLevel(curveMultiSoundInfo?.levelName);
				}
			}
		}
		levelNames = ((names.Count > 0) ? names.ToArray() : Array.Empty<string>());
		levelNameToIndex = map;
		void AddLevel(string levelName)
		{
			if (!string.IsNullOrEmpty(levelName) && !map.ContainsKey(levelName))
			{
				map.set_Item(levelName, names.Count);
				names.Add(levelName);
			}
		}
	}

	private static int GetLevelIndex(string levelName, Dictionary<string, int> levelNameToIndex)
	{
		if (string.IsNullOrEmpty(levelName))
		{
			return -1;
		}
		if (!levelNameToIndex.TryGetValue(levelName, out var value))
		{
			return -1;
		}
		return value;
	}

	private static void BuildSounds(SoundConfigData so, Dictionary<string, int> levelNameToIndex, out SoundRuntime[] sounds, out Dictionary<int, int> hashToIndex)
	{
		int count = so.soundDataList.Count;
		sounds = new SoundRuntime[count];
		hashToIndex = new Dictionary<int, int>(count);
		for (int i = 0; i < count; i++)
		{
			SoundData soundData = so.soundDataList.get_Item(i);
			sounds[i] = new SoundRuntime
			{
				hashId = soundData.hashId,
				eventId = ToVString(soundData.eventName),
				position = soundData.position,
				forward = soundData.forward,
				up = soundData.up,
				multiPositionType = (byte)soundData.multiPositionType,
				obstructionType = (byte)soundData.obstructionType,
				needObstruction = (byte)(soundData.needObstruction ? 1u : 0u),
				fadeTime = soundData.fadeTime,
				maxDistance = soundData.maxDistance,
				refreshInterval = soundData.refreshInterval,
				areaHashId = soundData.areaHashId,
				layerMask = soundData.layerMask.value,
				levelIndex = GetLevelIndex(soundData.levelName, levelNameToIndex)
			};
			hashToIndex.set_Item(soundData.hashId, i);
		}
	}

	private static void BuildAreas(SoundConfigData so, Dictionary<int, int> soundHashToIndex, out SoundAreaRuntime[] areas, out Vector3[] areaPoints, out int[] areaSoundIndices, out Dictionary<int, int> hashToIndex)
	{
		int count = so.soundAreaDataList.Count;
		areas = new SoundAreaRuntime[count];
		hashToIndex = new Dictionary<int, int>(count);
		int num = 0;
		int num2 = 0;
		foreach (SoundAreaData soundAreaData2 in so.soundAreaDataList)
		{
			if (soundAreaData2.areaType == SoundArea.AreaType.PolyShape && soundAreaData2.pointV3s != null)
			{
				num += soundAreaData2.pointV3s.Length;
			}
			if (soundAreaData2.soundHashIds != null)
			{
				num2 += soundAreaData2.soundHashIds.Length;
			}
		}
		areaPoints = new Vector3[num];
		areaSoundIndices = new int[num2];
		int pointStart = 0;
		int num3 = 0;
		for (int i = 0; i < count; i++)
		{
			SoundAreaData soundAreaData = so.soundAreaDataList.get_Item(i);
			int soundStart = num3;
			int soundCount = soundAreaData.soundHashIds?.Length ?? 0;
			if (soundAreaData.soundHashIds != null)
			{
				int[] soundHashIds = soundAreaData.soundHashIds;
				foreach (int key in soundHashIds)
				{
					if (soundHashToIndex.TryGetValue(key, out var value))
					{
						areaSoundIndices[num3++] = value;
					}
				}
			}
			SoundAreaRuntime soundAreaRuntime = new SoundAreaRuntime
			{
				hashId = soundAreaData.hashId,
				areaType = (byte)soundAreaData.areaType,
				position = soundAreaData.position,
				rotation = soundAreaData.rotation,
				p1 = soundAreaData.point1V3,
				p2 = soundAreaData.point2V3,
				size = soundAreaData.sizeV3,
				height = soundAreaData.height,
				soundStart = soundStart,
				soundCount = soundCount
			};
			if (soundAreaData.areaType == SoundArea.AreaType.PolyShape && soundAreaData.pointV3s != null)
			{
				soundAreaRuntime.pointStart = pointStart;
				soundAreaRuntime.pointCount = soundAreaData.pointV3s.Length;
				for (int k = 0; k < soundAreaData.pointV3s.Length; k++)
				{
					areaPoints[pointStart++] = soundAreaData.pointV3s[k];
				}
			}
			areas[i] = soundAreaRuntime;
			hashToIndex.set_Item(soundAreaData.hashId, i);
		}
	}

	private static void BuildObstructions(SoundConfigData so, Dictionary<string, int> levelNameToIndex, out SoundObstructionRuntime[] obstructions, out Dictionary<int, int> hashToIndex)
	{
		int count = so.soundObstructionDataList.Count;
		obstructions = new SoundObstructionRuntime[count];
		hashToIndex = new Dictionary<int, int>(count);
		for (int i = 0; i < count; i++)
		{
			SoundObstructionData soundObstructionData = so.soundObstructionDataList.get_Item(i);
			obstructions[i] = new SoundObstructionRuntime
			{
				hashId = soundObstructionData.hashId,
				position = soundObstructionData.position,
				layerMask = soundObstructionData.layerMask.value,
				levelIndex = GetLevelIndex(soundObstructionData.levelName, levelNameToIndex)
			};
			hashToIndex.set_Item(soundObstructionData.hashId, i);
		}
	}

	private static void BuildMultiSoundGroups(SoundConfigData so, Dictionary<string, int> levelNameToIndex, Dictionary<int, int> soundHashToIndex, out MultiSoundGroupRuntime[] groups, out int[] groupSoundIndices, out Dictionary<int, (int start, int count)> blockGroupRanges)
	{
		List<MultiSoundGroupRuntime> list = new List<MultiSoundGroupRuntime>();
		List<int> list2 = new List<int>();
		blockGroupRanges = new Dictionary<int, (int, int)>();
		foreach (SoundBlockData existsBlock in so.existsBlockList)
		{
			int count = list.Count;
			foreach (MultiSoundsGroupInfo multiSoundGroup in existsBlock.multiSoundGroupList)
			{
				int count2 = list2.Count;
				int levelIndex = GetLevelIndex(multiSoundGroup.levelName, levelNameToIndex);
				foreach (int multiSoundHash in multiSoundGroup.multiSoundHashList)
				{
					list2.Add(soundHashToIndex.get_Item(multiSoundHash));
				}
				list.Add(new MultiSoundGroupRuntime
				{
					rootBlockId = multiSoundGroup.rootBlockId,
					groupId = multiSoundGroup.groupId,
					soundStart = count2,
					soundCount = multiSoundGroup.multiSoundHashList.Count,
					levelIndex = levelIndex
				});
			}
			int num = list.Count - count;
			if (num > 0)
			{
				blockGroupRanges.set_Item(existsBlock.blockId, (count, num));
			}
		}
		groups = list.ToArray();
		groupSoundIndices = list2.ToArray();
	}

	private static void BuildBlocks(SoundConfigData so, Dictionary<int, int> soundHashToIndex, Dictionary<int, int> areaHashToIndex, Dictionary<int, int> obstructionHashToIndex, BlockCurveRange[] blockCurveRanges, Dictionary<int, (int start, int count)> blockGroupRanges, out SoundBlockRuntime[] blocks, out int[] blockSoundIndices, out int[] blockAreaIndices, out int[] blockObstructionIndices)
	{
		blocks = new SoundBlockRuntime[so.existsBlockList.Count];
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		List<int> list3 = new List<int>();
		for (int i = 0; i < so.existsBlockList.Count; i++)
		{
			SoundBlockData soundBlockData = so.existsBlockList.get_Item(i);
			SoundBlockRuntime soundBlockRuntime = new SoundBlockRuntime
			{
				blockId = soundBlockData.blockId,
				soundStart = list.Count,
				soundCount = soundBlockData.soundHashList.Count,
				areaStart = list2.Count,
				areaCount = soundBlockData.regionAreaGuidList.Count,
				obstructionStart = list3.Count,
				obstructionCount = soundBlockData.obstructionGuidList.Count,
				curveStart = blockCurveRanges[i].curveStart,
				curveCount = blockCurveRanges[i].curveCount
			};
			foreach (int soundHash in soundBlockData.soundHashList)
			{
				list.Add(soundHashToIndex.get_Item(soundHash));
			}
			foreach (int regionAreaGuid in soundBlockData.regionAreaGuidList)
			{
				list2.Add(areaHashToIndex.get_Item(regionAreaGuid));
			}
			foreach (int obstructionGuid in soundBlockData.obstructionGuidList)
			{
				list3.Add(obstructionHashToIndex.get_Item(obstructionGuid));
			}
			if (blockGroupRanges.TryGetValue(soundBlockData.blockId, out (int, int) value))
			{
				(soundBlockRuntime.multiGroupStart, soundBlockRuntime.multiGroupCount) = value;
			}
			blocks[i] = soundBlockRuntime;
		}
		blockSoundIndices = list.ToArray();
		blockAreaIndices = list2.ToArray();
		blockObstructionIndices = list3.ToArray();
	}

	public static byte[] Serialize(SoundRuntimeBlob blob)
	{
		using MemoryStream memoryStream = new MemoryStream(65536);
		using BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.Write(1397638227);
		binaryWriter.Write(2);
		binaryWriter.Write(blob.baseTileSize);
		WriteArray(binaryWriter, blob.levelNames, (BinaryWriter w, string s) =>
		{
			w.Write(s);
		});
		WriteArray(binaryWriter, blob.sounds, (BinaryWriter w, SoundRuntime s) =>
		{
			w.Write(s.hashId);
			w.Write(s.eventId.key);
			w.Write(s.position.x);
			w.Write(s.position.y);
			w.Write(s.position.z);
			w.Write(s.forward.x);
			w.Write(s.forward.y);
			w.Write(s.forward.z);
			w.Write(s.up.x);
			w.Write(s.up.y);
			w.Write(s.up.z);
			w.Write(s.multiPositionType);
			w.Write(s.obstructionType);
			w.Write(s.needObstruction);
			w.Write(s.padding);
			w.Write(s.fadeTime);
			w.Write(s.maxDistance);
			w.Write(s.refreshInterval);
			w.Write(s.areaHashId);
			w.Write(s.layerMask);
			w.Write(s.levelIndex);
		});
		WriteArray(binaryWriter, blob.areas, (BinaryWriter w, SoundAreaRuntime a) =>
		{
			w.Write(a.hashId);
			w.Write(a.areaType);
			w.Write(a.position.x);
			w.Write(a.position.y);
			w.Write(a.position.z);
			w.Write(a.rotation.x);
			w.Write(a.rotation.y);
			w.Write(a.rotation.z);
			w.Write(a.rotation.w);
			w.Write(a.p1.x);
			w.Write(a.p1.y);
			w.Write(a.p1.z);
			w.Write(a.p2.x);
			w.Write(a.p2.y);
			w.Write(a.p2.z);
			w.Write(a.size.x);
			w.Write(a.size.y);
			w.Write(a.size.z);
			w.Write(a.height);
			w.Write(a.pointStart);
			w.Write(a.pointCount);
			w.Write(a.soundStart);
			w.Write(a.soundCount);
		});
		WriteArray(binaryWriter, blob.areaPoints, (BinaryWriter w, Vector3 p) =>
		{
			w.Write(p.x);
			w.Write(p.y);
			w.Write(p.z);
		});
		WriteArray(binaryWriter, blob.areaSoundIndices, (BinaryWriter w, int i) =>
		{
			w.Write(i);
		});
		WriteArray(binaryWriter, blob.obstructions, (BinaryWriter w, SoundObstructionRuntime o) =>
		{
			w.Write(o.hashId);
			w.Write(o.position.x);
			w.Write(o.position.y);
			w.Write(o.position.z);
			w.Write(o.layerMask);
			w.Write(o.levelIndex);
		});
		WriteArray(binaryWriter, blob.multiSoundGroups, (BinaryWriter w, MultiSoundGroupRuntime g) =>
		{
			w.Write(g.rootBlockId);
			w.Write(g.groupId);
			w.Write(g.soundStart);
			w.Write(g.soundCount);
			w.Write(g.levelIndex);
		});
		WriteArray(binaryWriter, blob.multiGroupSoundIndices, (BinaryWriter w, int i) =>
		{
			w.Write(i);
		});
		WriteArray(binaryWriter, blob.blocks, (BinaryWriter w, SoundBlockRuntime b) =>
		{
			w.Write(b.blockId);
			w.Write(b.soundStart);
			w.Write(b.soundCount);
			w.Write(b.areaStart);
			w.Write(b.areaCount);
			w.Write(b.obstructionStart);
			w.Write(b.obstructionCount);
			w.Write(b.curveStart);
			w.Write(b.curveCount);
			w.Write(b.multiGroupStart);
			w.Write(b.multiGroupCount);
		});
		WriteArray(binaryWriter, blob.blockSoundIndices, (BinaryWriter w, int i) =>
		{
			w.Write(i);
		});
		WriteArray(binaryWriter, blob.blockAreaIndices, (BinaryWriter w, int i) =>
		{
			w.Write(i);
		});
		WriteArray(binaryWriter, blob.blockObstructionIndices, (BinaryWriter w, int i) =>
		{
			w.Write(i);
		});
		WriteArray(binaryWriter, blob.curves, (BinaryWriter w, CurveRuntimeInfo c) =>
		{
			w.Write(c.curveHash);
			w.Write(c.soundStart);
			w.Write(c.soundCount);
			w.Write(c.levelIndex);
		});
		WriteArray(binaryWriter, blob.curveSoundIndices, (BinaryWriter w, int i) =>
		{
			w.Write(i);
		});
		WriteArray(binaryWriter, blob.blockCurveIndices, (BinaryWriter w, int i) =>
		{
			w.Write(i);
		});
		WriteArray(binaryWriter, blob.blockCurveRanges, (BinaryWriter w, BlockCurveRange r) =>
		{
			w.Write(r.curveStart);
			w.Write(r.curveCount);
		});
		return memoryStream.ToArray();
	}

	private static void WriteArray<T>(BinaryWriter bw, T[] array, Action<BinaryWriter, T> writeElement)
	{
		if (array == null || array.Length == 0)
		{
			bw.Write(0);
			return;
		}
		bw.Write(array.Length);
		foreach (T arg in array)
		{
			writeElement(bw, arg);
		}
	}

	public static SoundRuntimeBlob DeserializeFromFile(string path)
	{
		if (!File.Exists(path))
		{
			return null;
		}
		try
		{
			return DeserializeFromFileInternal(path);
		}
		catch (Exception ex)
		{
			MJLog.LogError("[SoundStreaming] 音效烘焙数据读取失败: {0}, {1}", path, ex.Message, ELogModule.Audio);
			return null;
		}
	}

	private static SoundRuntimeBlob DeserializeFromFileInternal(string path)
	{
		using FileStream input = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
		using BinaryReader binaryReader = new BinaryReader(input);
		if (binaryReader.ReadInt32() != 1397638227)
		{
			MJLog.LogError("[SoundStreaming] 音效烘焙数据为旧版本或非法文件，请重新烘焙: {0}", path, ELogModule.Audio);
			return null;
		}
		int num = binaryReader.ReadInt32();
		if (num != 2)
		{
			MJLog.LogError("[SoundStreaming] 音效烘焙数据版本不匹配: {0}, 文件版本={1}, 支持版本={2}, 请重新烘焙", path, num, 2, ELogModule.Audio);
			return null;
		}
		return new SoundRuntimeBlob
		{
			baseTileSize = binaryReader.ReadInt32(),
			levelNames = ReadArray(binaryReader, (BinaryReader r) => r.ReadString()),
			sounds = ReadArray(binaryReader, (BinaryReader r) => new SoundRuntime
			{
				hashId = r.ReadInt32(),
				eventId = new VString(r.ReadInt32()),
				position = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()),
				forward = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()),
				up = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()),
				multiPositionType = r.ReadByte(),
				obstructionType = r.ReadByte(),
				needObstruction = r.ReadByte(),
				padding = r.ReadByte(),
				fadeTime = r.ReadSingle(),
				maxDistance = r.ReadSingle(),
				refreshInterval = r.ReadSingle(),
				areaHashId = r.ReadInt32(),
				layerMask = r.ReadInt32(),
				levelIndex = r.ReadInt32()
			}),
			areas = ReadArray(binaryReader, (BinaryReader r) => new SoundAreaRuntime
			{
				hashId = r.ReadInt32(),
				areaType = r.ReadByte(),
				position = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()),
				rotation = new Quaternion(r.ReadSingle(), r.ReadSingle(), r.ReadSingle(), r.ReadSingle()),
				p1 = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()),
				p2 = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()),
				size = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()),
				height = r.ReadSingle(),
				pointStart = r.ReadInt32(),
				pointCount = r.ReadInt32(),
				soundStart = r.ReadInt32(),
				soundCount = r.ReadInt32()
			}),
			areaPoints = ReadArray(binaryReader, (BinaryReader r) => new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle())),
			areaSoundIndices = ReadArray(binaryReader, (BinaryReader r) => r.ReadInt32()),
			obstructions = ReadArray(binaryReader, (BinaryReader r) => new SoundObstructionRuntime
			{
				hashId = r.ReadInt32(),
				position = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()),
				layerMask = r.ReadInt32(),
				levelIndex = r.ReadInt32()
			}),
			multiSoundGroups = ReadArray(binaryReader, (BinaryReader r) => new MultiSoundGroupRuntime
			{
				rootBlockId = r.ReadInt32(),
				groupId = r.ReadInt32(),
				soundStart = r.ReadInt32(),
				soundCount = r.ReadInt32(),
				levelIndex = r.ReadInt32()
			}),
			multiGroupSoundIndices = ReadArray(binaryReader, (BinaryReader r) => r.ReadInt32()),
			blocks = ReadArray(binaryReader, (BinaryReader r) => new SoundBlockRuntime
			{
				blockId = r.ReadInt32(),
				soundStart = r.ReadInt32(),
				soundCount = r.ReadInt32(),
				areaStart = r.ReadInt32(),
				areaCount = r.ReadInt32(),
				obstructionStart = r.ReadInt32(),
				obstructionCount = r.ReadInt32(),
				curveStart = r.ReadInt32(),
				curveCount = r.ReadInt32(),
				multiGroupStart = r.ReadInt32(),
				multiGroupCount = r.ReadInt32()
			}),
			blockSoundIndices = ReadArray(binaryReader, (BinaryReader r) => r.ReadInt32()),
			blockAreaIndices = ReadArray(binaryReader, (BinaryReader r) => r.ReadInt32()),
			blockObstructionIndices = ReadArray(binaryReader, (BinaryReader r) => r.ReadInt32()),
			curves = ReadArray(binaryReader, (BinaryReader r) => new CurveRuntimeInfo
			{
				curveHash = r.ReadInt32(),
				soundStart = r.ReadInt32(),
				soundCount = r.ReadInt32(),
				levelIndex = r.ReadInt32()
			}),
			curveSoundIndices = ReadArray(binaryReader, (BinaryReader r) => r.ReadInt32()),
			blockCurveIndices = ReadArray(binaryReader, (BinaryReader r) => r.ReadInt32()),
			blockCurveRanges = ReadArray(binaryReader, (BinaryReader r) => new BlockCurveRange
			{
				curveStart = r.ReadInt32(),
				curveCount = r.ReadInt32()
			})
		};
	}

	private static T[] ReadArray<T>(BinaryReader br, Func<BinaryReader, T> readElement)
	{
		int num = br.ReadInt32();
		if (num == 0)
		{
			return Array.Empty<T>();
		}
		T[] array = new T[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = readElement(br);
		}
		return array;
	}

	public static VString ToVString(string input)
	{
		if (!VStringDefine.isBuildingMode)
		{
			return VString.SmartToVString(input);
		}
		return VStringBuilder.AddString("Audio", input);
	}
}
