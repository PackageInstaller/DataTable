using System;

namespace GameLogic.GameModules.PlayerModule.Operation;

public class OpHintGroup
{
	public int skillId;

	public OpHintData[] group;

	public OpHintGroup(int skillId, string[] hintDataGroup)
	{
		if (hintDataGroup == null)
		{
			return;
		}
		this.skillId = skillId;
		group = new OpHintData[hintDataGroup.Length];
		for (int i = 0; i < hintDataGroup.Length; i++)
		{
			string[] array = hintDataGroup[i].Split(';');
			if (array != null && array.Length >= 2)
			{
				OpHintData opHintData = new OpHintData
				{
					type = (OpHintType)Convert.ToInt32(array[0]),
					show = array[1]
				};
				group[i] = opHintData;
			}
		}
	}

	public OpHintData GetData(int period)
	{
		if (group == null || period < 0 || period >= group.Length)
		{
			return default;
		}
		return group[period];
	}

	public void Dispose()
	{
		group = null;
	}
}
