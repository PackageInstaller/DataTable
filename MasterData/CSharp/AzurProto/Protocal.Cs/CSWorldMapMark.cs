using System.Collections.Generic;
using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public class CSWorldMapMark : ProtoPoolBase, IExtensible
{
	private IExtension __pbn__extensionData;

	private uint? __pbn__trace;

	[ProtoMember(1, Name = "marks")]
	public List<MapMarkInfo> marks { get; } = new List<MapMarkInfo>();

	[ProtoMember(2, Name = "trace")]
	public uint trace
	{
		get
		{
			return __pbn__trace.GetValueOrDefault();
		}
		set
		{
			__pbn__trace = value;
		}
	}

	[ProtoMember(3, Name = "objs")]
	public List<WorldObjDiscoveryMark> objs { get; } = new List<WorldObjDiscoveryMark>();

	[ProtoMember(4, Name = "special_monsters")]
	public List<WorldSpecialMonster> specialMonsters { get; } = new List<WorldSpecialMonster>();

	[ProtoMember(5, Name = "collect_ids")]
	public uint[] collectIds { get; set; }

	[ProtoMember(6, Name = "map_area")]
	public List<WorldMapArea> mapAreas { get; } = new List<WorldMapArea>();

	[ProtoMember(7, Name = "del_mark_list")]
	public uint[] delMarkLists { get; set; }

	[ProtoMember(8, Name = "active_door_scene")]
	public List<ActiveDoorScene> activeDoorScenes { get; } = new List<ActiveDoorScene>();

	[ProtoMember(9, Name = "del_active_door_scene_list")]
	public uint[] delActiveDoorSceneLists { get; set; }

	IExtension IExtensible.GetExtensionObject(bool createIfMissing)
	{
		return Extensible.GetExtensionObject(ref __pbn__extensionData, createIfMissing);
	}

	public void SetTrace(uint trace)
	{
		if (!ProtoPoolBase.CheckDefault(trace))
		{
			this.trace = trace;
		}
	}

	public bool ShouldSerializeTrace()
	{
		return __pbn__trace.HasValue;
	}

	public void ResetTrace()
	{
		__pbn__trace = null;
	}

	public override void Reset()
	{
		__pbn__extensionData = null;
		foreach (MapMarkInfo mark in marks)
		{
			if (mark != null)
			{
				ProtoFactory.Recycle(mark);
			}
		}
		marks.Clear();
		ResetTrace();
		foreach (WorldObjDiscoveryMark obj in objs)
		{
			if (obj != null)
			{
				ProtoFactory.Recycle(obj);
			}
		}
		objs.Clear();
		foreach (WorldSpecialMonster specialMonster in specialMonsters)
		{
			if (specialMonster != null)
			{
				ProtoFactory.Recycle(specialMonster);
			}
		}
		specialMonsters.Clear();
		collectIds = null;
		foreach (WorldMapArea mapArea in mapAreas)
		{
			if (mapArea != null)
			{
				ProtoFactory.Recycle(mapArea);
			}
		}
		mapAreas.Clear();
		delMarkLists = null;
		foreach (ActiveDoorScene activeDoorScene in activeDoorScenes)
		{
			if (activeDoorScene != null)
			{
				ProtoFactory.Recycle(activeDoorScene);
			}
		}
		activeDoorScenes.Clear();
		delActiveDoorSceneLists = null;
	}
}
