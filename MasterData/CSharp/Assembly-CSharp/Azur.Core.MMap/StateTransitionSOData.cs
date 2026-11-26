using Azur.Gameplay.Timeline;

namespace Azur.Core.MMap;

public class StateTransitionSOData
{
	public VString fromStateGuid;

	public VString toStateGuid;

	public VString name;

	public void FromSource(StateTransition src)
	{
		fromStateGuid = SODataHelper.ToVString(src.fromStateGuid);
		toStateGuid = SODataHelper.ToVString(src.toStateGuid);
		name = SODataHelper.ToVString(src.name);
	}

	public void ToBytes(IMemoryWriter writer)
	{
		writer.Write(fromStateGuid.key);
		writer.Write(toStateGuid.key);
		writer.Write(name.key);
	}

	public void FromBytes(IMemoryReader reader)
	{
		fromStateGuid = new VString(reader.ReadInt32());
		toStateGuid = new VString(reader.ReadInt32());
		name = new VString(reader.ReadInt32());
	}
}
