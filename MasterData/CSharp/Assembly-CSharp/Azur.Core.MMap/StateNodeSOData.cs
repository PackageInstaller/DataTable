using Azur.Gameplay.Timeline;
using UnityEngine;

namespace Azur.Core.MMap;

public class StateNodeSOData
{
	public VString stateName;

	public VString loopClipName;

	public VString guid;

	public Vector2 position;

	public VString autoNextStateGuid;

	public void FromSource(StateNode src)
	{
		stateName = SODataHelper.ToVString(src.stateName);
		loopClipName = SODataHelper.ToVString(src.loopClipName);
		guid = SODataHelper.ToVString(src.guid);
		position = src.position;
		autoNextStateGuid = SODataHelper.ToVString(src.autoNextStateGuid);
	}

	public void ToBytes(IMemoryWriter writer)
	{
		writer.Write(stateName.key);
		writer.Write(loopClipName.key);
		writer.Write(guid.key);
		writer.WriteUnmanaged(position);
		writer.Write(autoNextStateGuid.key);
	}

	public void FromBytes(IMemoryReader reader)
	{
		stateName = new VString(reader.ReadInt32());
		loopClipName = new VString(reader.ReadInt32());
		guid = new VString(reader.ReadInt32());
		position = reader.Read<Vector2>();
		autoNextStateGuid = new VString(reader.ReadInt32());
	}
}
