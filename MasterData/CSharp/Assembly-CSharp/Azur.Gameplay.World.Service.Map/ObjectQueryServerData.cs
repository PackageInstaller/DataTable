using Lens.Framework;
using Protocal.Cs;

namespace Azur.Gameplay.World.Service.Map;

public class ObjectQueryServerData : IClass
{
	public QueryObjState state;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		state = QueryObjState.QueryObjStateInvalid;
	}
}
