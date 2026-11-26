using System.Collections.Generic;
using Lens.Framework;
using Protocal.Cs;

namespace Lens.Gameplay.UI;

public class PlayableInfo : IStoreData<PlayableData>, IClass
{
	public uint playId;

	public uint finishStep;

	public List<PlayableSubInfo> subDatas = new List<PlayableSubInfo>();

	public PlayableStatusType Status { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		playId = 0u;
		finishStep = 0u;
		Status = PlayableStatusType.PstNone;
		for (int i = 0; i < subDatas.Count; i++)
		{
			ClassManager.Free(subDatas.get_Item(i));
		}
		subDatas.Clear();
	}

	public void Populate(PlayableData data)
	{
		if (data == null)
		{
			return;
		}
		if (data.ShouldSerializePlayId())
		{
			playId = data.playId;
		}
		if (data.ShouldSerializeFinishStep())
		{
			finishStep = data.finishStep;
		}
		if (data.ShouldSerializeStatus())
		{
			Status = (PlayableStatusType)data.status;
		}
		int num = ((data.subDatas == null) ? subDatas.Count : (subDatas.Count - data.subDatas.Count));
		for (int i = 0; i < num; i++)
		{
			ClassManager.Free(subDatas.get_Item(subDatas.Count - 1));
			subDatas.RemoveAt(subDatas.Count - 1);
		}
		if (data.subDatas != null)
		{
			int num2 = data.subDatas.Count - subDatas.Count;
			for (int j = 0; j < num2; j++)
			{
				PlayableSubInfo item = ClassManager.Get<PlayableSubInfo>();
				subDatas.Add(item);
			}
			for (int k = 0; k < data.subDatas.Count; k++)
			{
				subDatas.get_Item(k).Populate(data.subDatas.get_Item(k));
			}
		}
	}

	public PlayableSubInfo GetSubInfo(int index)
	{
		if (index < 0)
		{
			return null;
		}
		if (index >= subDatas.Count)
		{
			return null;
		}
		return subDatas.get_Item(index);
	}
}
