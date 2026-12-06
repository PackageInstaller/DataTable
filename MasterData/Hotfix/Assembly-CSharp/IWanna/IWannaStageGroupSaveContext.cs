using System;
using System.Collections.Generic;
using UnityEngine.Rendering;

namespace IWanna;

[Serializable]
public class IWannaStageGroupSaveContext
{
	private uint mStartStage;

	public KEEPOPCNBAL LastSavePointStage;

	private float mTotalTimeSinceStartup;

	public SerializedDictionary<uint, IWannaStageSaveContext> data = new SerializedDictionary<uint, IWannaStageSaveContext>();

	public uint KillCount { get; private set; }

	public uint RebornTimes { get; private set; }

	public uint ShotTimes { get; private set; }

	public uint JumpTimes { get; private set; }

	public uint StartStage
	{
		get
		{
			return mStartStage;
		}
		set
		{
			mStartStage = value;
		}
	}

	public float TotalTimeSinceStartup
	{
		get
		{
			return mTotalTimeSinceStartup;
		}
		set
		{
			mTotalTimeSinceStartup = value;
		}
	}

	public int CollectCoin
	{
		get
		{
			int num = 0;
			foreach (KeyValuePair<uint, IWannaStageSaveContext> datum in data)
			{
				num += datum.Value.CollectCoin;
			}
			return num;
		}
	}

	public IWannaStageSaveContext AGLDLKEJFPJ(uint IHCHOJFOAAJ)
	{
		if (data.TryGetValue(IHCHOJFOAAJ, out var value))
		{
			return value;
		}
		data.Add(IHCHOJFOAAJ, new IWannaStageSaveContext());
		return ((Dictionary<uint, IWannaStageSaveContext>)data).get_Item(IHCHOJFOAAJ);
	}

	public void LPGHBBNLIFA()
	{
		LastSavePointStage = default;
		TotalTimeSinceStartup = 0f;
		data = new SerializedDictionary<uint, IWannaStageSaveContext>();
	}

	public void LMIDKJKDKEP()
	{
		KillCount++;
	}

	public void OIHIIEEPIJE()
	{
		RebornTimes++;
	}

	public void GDFIIIIBNKO(uint IHCHOJFOAAJ)
	{
		IWannaStageSaveContext wannaStageSaveContext = AGLDLKEJFPJ(IHCHOJFOAAJ);
		if (wannaStageSaveContext != null)
		{
			wannaStageSaveContext.StageStatus = HHFOGDNHMEF.Entered;
		}
	}

	public void HPCFHHDIJEM()
	{
		JumpTimes++;
	}

	public void HEIHNKPOBIP(float LMPKNNDBFFF)
	{
		TotalTimeSinceStartup += LMPKNNDBFFF;
	}

	public void DBPBGJDHFNK()
	{
		ShotTimes++;
	}
}
