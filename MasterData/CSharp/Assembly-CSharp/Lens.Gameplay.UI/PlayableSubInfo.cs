using Lens.Framework;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class PlayableSubInfo : IStoreData<PlayableSubData>, IClass
{
	public uint subId;

	public uint finishStep;

	public bool complete;

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		subId = 0u;
		finishStep = 0u;
		complete = false;
	}

	public void Populate(PlayableSubData data)
	{
		if (data != null)
		{
			if (data.ShouldSerializeSubId())
			{
				subId = data.subId;
			}
			if (data.ShouldSerializeFinishStep())
			{
				finishStep = data.finishStep;
			}
			if (data.ShouldSerializeComplete())
			{
				complete = data.complete;
			}
		}
	}
}
