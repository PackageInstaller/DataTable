using System;
using System.Collections.Generic;
using System.IO;
using Azur.Core.MMap;
using Azur.Gameplay.Log;
using Lens.Gameplay.Managers.WorldScene.Streaming.Runtime;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Streaming;

public class WPSoundRuntimeData
{
	public struct CellMultiSoundGroupRuntime
	{
		public int groupId;

		public int soundStart;

		public int soundCount;
	}

	public struct CellSoundRuntimeInfo
	{
		public SoundRuntime[] sounds;

		public SoundAreaRuntime[] areas;

		public CellMultiSoundGroupRuntime[] multiSoundGroups;

		public Vector3[] areaPoints;

		public int[] areaSoundHashIds;

		public SoundRuntime[] multiGroupSounds;
	}

	private const int Magic = 1464881988;

	public const int CurrentVersion = 2;

	private Dictionary<int, int> cellIdToIndex;

	private CellSoundRuntimeInfo[] cellInfos;

	public bool HasCell(int cellIndex)
	{
		return cellIdToIndex.ContainsKey(cellIndex);
	}

	public ref CellSoundRuntimeInfo GetCellInfo(int cellIndex)
	{
		return ref cellInfos[cellIdToIndex.get_Item(cellIndex)];
	}

	public void Dispose()
	{
		cellIdToIndex = null;
		cellInfos = null;
	}

	public static WPSoundRuntimeData FromAsset(WPSoundBakeData soData)
	{
		if (soData.dataVersion != 2)
		{
			MJLog.LogError("[SoundBaking] WPSoundBakeData 数据版本过旧({0} -> {1})，请重新烘焙 WP 场景音效: {2}", soData.dataVersion, 2, soData.name, ELogModule.Audio);
			return null;
		}
		WPSoundRuntimeData wPSoundRuntimeData = new WPSoundRuntimeData();
		int count = soData.CellEntries.Count;
		wPSoundRuntimeData.cellIdToIndex = new Dictionary<int, int>(count);
		wPSoundRuntimeData.cellInfos = new CellSoundRuntimeInfo[count];
		for (int i = 0; i < count; i++)
		{
			WPSoundBakeData.CellSoundEntry cellSoundEntry = soData.CellEntries.get_Item(i);
			wPSoundRuntimeData.cellIdToIndex.set_Item(cellSoundEntry.CellIndex, i);
			ref CellSoundRuntimeInfo reference = ref wPSoundRuntimeData.cellInfos[i];
			reference.sounds = new SoundRuntime[cellSoundEntry.soundDataList.Count];
			for (int j = 0; j < cellSoundEntry.soundDataList.Count; j++)
			{
				SoundData soundData = cellSoundEntry.soundDataList.get_Item(j);
				reference.sounds[j] = new SoundRuntime
				{
					hashId = soundData.hashId,
					eventId = SceneSoundRuntimeBuilder.ToVString(soundData.eventName),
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
					layerMask = soundData.layerMask.value
				};
			}
			int num = 0;
			int num2 = 0;
			for (int k = 0; k < cellSoundEntry.soundAreaDataList.Count; k++)
			{
				SoundAreaData soundAreaData = cellSoundEntry.soundAreaDataList.get_Item(k);
				num += soundAreaData.pointV3s?.Length ?? 0;
				num2 += soundAreaData.soundHashIds?.Length ?? 0;
			}
			reference.areas = new SoundAreaRuntime[cellSoundEntry.soundAreaDataList.Count];
			reference.areaPoints = new Vector3[num];
			reference.areaSoundHashIds = new int[num2];
			int num3 = 0;
			int num4 = 0;
			for (int l = 0; l < cellSoundEntry.soundAreaDataList.Count; l++)
			{
				SoundAreaData soundAreaData2 = cellSoundEntry.soundAreaDataList.get_Item(l);
				Vector3[] array = soundAreaData2.pointV3s ?? Array.Empty<Vector3>();
				int[] array2 = soundAreaData2.soundHashIds ?? Array.Empty<int>();
				reference.areas[l] = new SoundAreaRuntime
				{
					hashId = soundAreaData2.hashId,
					areaType = (byte)soundAreaData2.areaType,
					position = soundAreaData2.position,
					rotation = soundAreaData2.rotation,
					p1 = soundAreaData2.point1V3,
					p2 = soundAreaData2.point2V3,
					size = soundAreaData2.sizeV3,
					height = soundAreaData2.height,
					pointStart = num3,
					pointCount = array.Length,
					soundStart = num4,
					soundCount = array2.Length
				};
				Array.Copy(array, 0, reference.areaPoints, num3, array.Length);
				num3 += array.Length;
				Array.Copy(array2, 0, reference.areaSoundHashIds, num4, array2.Length);
				num4 += array2.Length;
			}
			List<WPSoundBakeData.MultiSoundsGroupData> multiSoundGroupList = cellSoundEntry.multiSoundGroupList;
			int num5 = 0;
			for (int m = 0; m < multiSoundGroupList.Count; m++)
			{
				num5 += multiSoundGroupList.get_Item(m).soundDataList.Count;
			}
			reference.multiSoundGroups = new CellMultiSoundGroupRuntime[multiSoundGroupList.Count];
			reference.multiGroupSounds = new SoundRuntime[num5];
			int num6 = 0;
			for (int n = 0; n < multiSoundGroupList.Count; n++)
			{
				WPSoundBakeData.MultiSoundsGroupData multiSoundsGroupData = multiSoundGroupList.get_Item(n);
				reference.multiSoundGroups[n] = new CellMultiSoundGroupRuntime
				{
					groupId = multiSoundsGroupData.groupId,
					soundStart = num6,
					soundCount = multiSoundsGroupData.soundDataList.Count
				};
				for (int num7 = 0; num7 < multiSoundsGroupData.soundDataList.Count; num7++)
				{
					SoundData soundData2 = multiSoundsGroupData.soundDataList.get_Item(num7);
					reference.multiGroupSounds[num6 + num7] = new SoundRuntime
					{
						hashId = soundData2.hashId,
						eventId = SceneSoundRuntimeBuilder.ToVString(soundData2.eventName),
						position = soundData2.position,
						forward = soundData2.forward,
						up = soundData2.up,
						multiPositionType = (byte)soundData2.multiPositionType,
						obstructionType = (byte)soundData2.obstructionType,
						needObstruction = (byte)(soundData2.needObstruction ? 1u : 0u),
						fadeTime = soundData2.fadeTime,
						maxDistance = soundData2.maxDistance,
						refreshInterval = soundData2.refreshInterval,
						areaHashId = soundData2.areaHashId,
						layerMask = soundData2.layerMask.value
					};
				}
				num6 += multiSoundsGroupData.soundDataList.Count;
			}
		}
		return wPSoundRuntimeData;
	}

	public static byte[] ToBytes(WPSoundBakeData soData)
	{
		if (soData.dataVersion != 2)
		{
			MJLog.LogError("[SoundBaking] WPSoundBakeData 数据版本过旧({0} -> {1})，拒绝导出，请重新烘焙 WP 场景音效: {2}", soData.dataVersion, 2, soData.name, ELogModule.Audio);
			return null;
		}
		using MemoryStream memoryStream = new MemoryStream();
		using BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
		binaryWriter.Write(1464881988);
		binaryWriter.Write(2);
		int count = soData.CellEntries.Count;
		binaryWriter.Write(count);
		for (int i = 0; i < count; i++)
		{
			WPSoundBakeData.CellSoundEntry cellSoundEntry = soData.CellEntries.get_Item(i);
			binaryWriter.Write(cellSoundEntry.CellIndex);
			binaryWriter.Write(cellSoundEntry.soundDataList.Count);
			foreach (SoundData soundData in cellSoundEntry.soundDataList)
			{
				binaryWriter.Write(soundData.hashId);
				binaryWriter.Write(SceneSoundRuntimeBuilder.ToVString(soundData.eventName).key);
				WriteVector3(binaryWriter, soundData.position);
				WriteVector3(binaryWriter, soundData.forward);
				WriteVector3(binaryWriter, soundData.up);
				binaryWriter.Write((byte)soundData.multiPositionType);
				binaryWriter.Write((byte)soundData.obstructionType);
				binaryWriter.Write((byte)(soundData.needObstruction ? 1u : 0u));
				binaryWriter.Write((byte)0);
				binaryWriter.Write(soundData.fadeTime);
				binaryWriter.Write(soundData.maxDistance);
				binaryWriter.Write(soundData.refreshInterval);
				binaryWriter.Write(soundData.areaHashId);
				binaryWriter.Write(soundData.layerMask.value);
			}
			binaryWriter.Write(cellSoundEntry.soundAreaDataList.Count);
			foreach (SoundAreaData soundAreaData in cellSoundEntry.soundAreaDataList)
			{
				binaryWriter.Write(soundAreaData.hashId);
				binaryWriter.Write((byte)soundAreaData.areaType);
				WriteVector3(binaryWriter, soundAreaData.position);
				WriteQuaternion(binaryWriter, soundAreaData.rotation);
				WriteVector3(binaryWriter, soundAreaData.point1V3);
				WriteVector3(binaryWriter, soundAreaData.point2V3);
				WriteVector3(binaryWriter, soundAreaData.sizeV3);
				binaryWriter.Write(soundAreaData.height);
				Vector3[] array = soundAreaData.pointV3s ?? Array.Empty<Vector3>();
				binaryWriter.Write(array.Length);
				Vector3[] array2 = array;
				foreach (Vector3 v in array2)
				{
					WriteVector3(binaryWriter, v);
				}
				int[] array3 = soundAreaData.soundHashIds ?? Array.Empty<int>();
				binaryWriter.Write(array3.Length);
				int[] array4 = array3;
				foreach (int value in array4)
				{
					binaryWriter.Write(value);
				}
			}
			List<WPSoundBakeData.MultiSoundsGroupData> multiSoundGroupList = cellSoundEntry.multiSoundGroupList;
			binaryWriter.Write(multiSoundGroupList.Count);
			foreach (WPSoundBakeData.MultiSoundsGroupData item in multiSoundGroupList)
			{
				binaryWriter.Write(item.groupId);
				binaryWriter.Write(item.soundDataList.Count);
				foreach (SoundData soundData2 in item.soundDataList)
				{
					binaryWriter.Write(soundData2.hashId);
					binaryWriter.Write(SceneSoundRuntimeBuilder.ToVString(soundData2.eventName).key);
					WriteVector3(binaryWriter, soundData2.position);
					WriteVector3(binaryWriter, soundData2.forward);
					WriteVector3(binaryWriter, soundData2.up);
					binaryWriter.Write((byte)soundData2.multiPositionType);
					binaryWriter.Write((byte)soundData2.obstructionType);
					binaryWriter.Write((byte)(soundData2.needObstruction ? 1u : 0u));
					binaryWriter.Write((byte)0);
					binaryWriter.Write(soundData2.fadeTime);
					binaryWriter.Write(soundData2.maxDistance);
					binaryWriter.Write(soundData2.refreshInterval);
					binaryWriter.Write(soundData2.areaHashId);
					binaryWriter.Write(soundData2.layerMask.value);
				}
			}
		}
		return memoryStream.ToArray();
	}

	public static WPSoundRuntimeData FromPath(string path)
	{
		try
		{
			return FromPathInternal(path);
		}
		catch (Exception ex)
		{
			MJLog.LogError("[SoundStreaming] WP 音效烘焙数据读取失败: {0}, {1}", path, ex.Message, ELogModule.Audio);
			return null;
		}
	}

	private static WPSoundRuntimeData FromPathInternal(string path)
	{
		WPSoundRuntimeData wPSoundRuntimeData = new WPSoundRuntimeData();
		using FileStream input = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
		using BinaryReader binaryReader = new BinaryReader(input);
		if (binaryReader.ReadInt32() != 1464881988)
		{
			MJLog.LogError("[SoundStreaming] WP 音效烘焙数据为旧版本或非法文件，请重新烘焙: {0}", path, ELogModule.Audio);
			return null;
		}
		int num = binaryReader.ReadInt32();
		if (num != 2)
		{
			MJLog.LogError("[SoundStreaming] WP 音效烘焙数据版本不匹配: {0}, 文件版本={1}, 支持版本={2}, 请重新烘焙", path, num, 2, ELogModule.Audio);
			return null;
		}
		int num2 = binaryReader.ReadInt32();
		wPSoundRuntimeData.cellIdToIndex = new Dictionary<int, int>(num2);
		wPSoundRuntimeData.cellInfos = new CellSoundRuntimeInfo[num2];
		for (int i = 0; i < num2; i++)
		{
			int key = binaryReader.ReadInt32();
			wPSoundRuntimeData.cellIdToIndex.set_Item(key, i);
			ref CellSoundRuntimeInfo reference = ref wPSoundRuntimeData.cellInfos[i];
			int num3 = binaryReader.ReadInt32();
			reference.sounds = new SoundRuntime[num3];
			for (int j = 0; j < num3; j++)
			{
				reference.sounds[j] = new SoundRuntime
				{
					hashId = binaryReader.ReadInt32(),
					eventId = new VString(binaryReader.ReadInt32()),
					position = ReadVector3(binaryReader),
					forward = ReadVector3(binaryReader),
					up = ReadVector3(binaryReader),
					multiPositionType = binaryReader.ReadByte(),
					obstructionType = binaryReader.ReadByte(),
					needObstruction = binaryReader.ReadByte(),
					padding = binaryReader.ReadByte(),
					fadeTime = binaryReader.ReadSingle(),
					maxDistance = binaryReader.ReadSingle(),
					refreshInterval = binaryReader.ReadSingle(),
					areaHashId = binaryReader.ReadInt32(),
					layerMask = binaryReader.ReadInt32()
				};
			}
			int num4 = binaryReader.ReadInt32();
			reference.areas = new SoundAreaRuntime[num4];
			List<Vector3> list = new List<Vector3>();
			List<int> list2 = new List<int>();
			for (int k = 0; k < num4; k++)
			{
				reference.areas[k] = new SoundAreaRuntime
				{
					hashId = binaryReader.ReadInt32(),
					areaType = binaryReader.ReadByte(),
					position = ReadVector3(binaryReader),
					rotation = ReadQuaternion(binaryReader),
					p1 = ReadVector3(binaryReader),
					p2 = ReadVector3(binaryReader),
					size = ReadVector3(binaryReader),
					height = binaryReader.ReadSingle(),
					pointStart = list.Count
				};
				int num5 = binaryReader.ReadInt32();
				reference.areas[k].pointCount = num5;
				for (int l = 0; l < num5; l++)
				{
					list.Add(ReadVector3(binaryReader));
				}
				reference.areas[k].soundStart = list2.Count;
				int num6 = binaryReader.ReadInt32();
				reference.areas[k].soundCount = num6;
				for (int m = 0; m < num6; m++)
				{
					list2.Add(binaryReader.ReadInt32());
				}
			}
			reference.areaPoints = list.ToArray();
			reference.areaSoundHashIds = list2.ToArray();
			int num7 = binaryReader.ReadInt32();
			reference.multiSoundGroups = new CellMultiSoundGroupRuntime[num7];
			List<SoundRuntime> list3 = new List<SoundRuntime>();
			for (int n = 0; n < num7; n++)
			{
				reference.multiSoundGroups[n].groupId = binaryReader.ReadInt32();
				int num8 = binaryReader.ReadInt32();
				reference.multiSoundGroups[n].soundStart = list3.Count;
				reference.multiSoundGroups[n].soundCount = num8;
				for (int num9 = 0; num9 < num8; num9++)
				{
					list3.Add(new SoundRuntime
					{
						hashId = binaryReader.ReadInt32(),
						eventId = new VString(binaryReader.ReadInt32()),
						position = ReadVector3(binaryReader),
						forward = ReadVector3(binaryReader),
						up = ReadVector3(binaryReader),
						multiPositionType = binaryReader.ReadByte(),
						obstructionType = binaryReader.ReadByte(),
						needObstruction = binaryReader.ReadByte(),
						padding = binaryReader.ReadByte(),
						fadeTime = binaryReader.ReadSingle(),
						maxDistance = binaryReader.ReadSingle(),
						refreshInterval = binaryReader.ReadSingle(),
						areaHashId = binaryReader.ReadInt32(),
						layerMask = binaryReader.ReadInt32()
					});
				}
			}
			reference.multiGroupSounds = list3.ToArray();
		}
		return wPSoundRuntimeData;
	}

	private static void WriteVector3(BinaryWriter bw, Vector3 v)
	{
		bw.Write(v.x);
		bw.Write(v.y);
		bw.Write(v.z);
	}

	private static void WriteQuaternion(BinaryWriter bw, Quaternion q)
	{
		bw.Write(q.x);
		bw.Write(q.y);
		bw.Write(q.z);
		bw.Write(q.w);
	}

	private static Vector3 ReadVector3(BinaryReader br)
	{
		return new Vector3(br.ReadSingle(), br.ReadSingle(), br.ReadSingle());
	}

	private static Quaternion ReadQuaternion(BinaryReader br)
	{
		return new Quaternion(br.ReadSingle(), br.ReadSingle(), br.ReadSingle(), br.ReadSingle());
	}
}
