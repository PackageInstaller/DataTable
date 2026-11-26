using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Framework;
using Protocal.Cs;

namespace Azur.Gameplay.World.Service.Server;

public class SimulatorServerPlayableInfo : IClass
{
	public class SubData : IClass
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
	}

	public TDPlayable tdPlayable;

	public uint playableId;

	public uint finishStep;

	public PlayableStatusType status;

	public uint startTimeStamp;

	public Dictionary<uint, SubData> subDatas = new Dictionary<uint, SubData>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		foreach (SubData value in subDatas.Values)
		{
			ClassManager.Free(value);
		}
		tdPlayable = default;
		subDatas.Clear();
		playableId = 0u;
		finishStep = 0u;
		status = PlayableStatusType.PstNone;
		startTimeStamp = 0u;
	}
}
