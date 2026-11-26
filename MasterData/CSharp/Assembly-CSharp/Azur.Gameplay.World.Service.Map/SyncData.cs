using Lens.Framework;
using Protocal.Cs;

namespace Azur.Gameplay.World.Service.Map;

public class SyncData : IClass
{
	public int worldMapId;

	public int mapId;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public virtual void GenDefault()
	{
	}

	public virtual void ParseExpand(WorldObj.ExpandData expandData)
	{
	}

	public virtual void OnReset()
	{
	}
}
