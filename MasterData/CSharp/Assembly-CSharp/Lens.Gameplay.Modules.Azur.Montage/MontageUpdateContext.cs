using System.Collections.Generic;

namespace Lens.Gameplay.Modules.Azur.Montage;

public class MontageUpdateContext
{
	public List<IMontagePlayable> enterPlayableList = new List<IMontagePlayable>();

	public List<IMontagePlayable> updatePlayableList = new List<IMontagePlayable>();

	public List<IMontagePlayable> leavePlayableList = new List<IMontagePlayable>();

	public MontageFrameData frameData;

	public void Reset()
	{
		frameData.deltaTime = 0f;
		frameData.curTime = 0.0;
		frameData.lastTime = 0.0;
		enterPlayableList.Clear();
		updatePlayableList.Clear();
		leavePlayableList.Clear();
	}

	public void ExecuteEnter()
	{
		for (int i = 0; i < enterPlayableList.Count; i++)
		{
			enterPlayableList.get_Item(i).OnEnter();
		}
	}

	public void ExecuteUpdate()
	{
		for (int i = 0; i < updatePlayableList.Count; i++)
		{
			updatePlayableList.get_Item(i).OnUpdate(frameData);
		}
	}

	public void ExecuteLateUpdate()
	{
		for (int i = 0; i < updatePlayableList.Count; i++)
		{
			updatePlayableList.get_Item(i).OnLateUpdate(frameData);
		}
	}

	public void ExecuteLeave()
	{
		for (int i = 0; i < leavePlayableList.Count; i++)
		{
			leavePlayableList.get_Item(i).OnLeave();
		}
	}

	public void StopExecute()
	{
		for (int i = 0; i < updatePlayableList.Count; i++)
		{
			updatePlayableList.get_Item(i).OnLeave();
		}
		enterPlayableList.Clear();
		updatePlayableList.Clear();
		leavePlayableList.Clear();
	}
}
