using System;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class StoryPOD : IPOD
{
	public static readonly Func<StoryPOD> FACTORY = () => new StoryPOD();

	public static Func<StoryPOD> DynamicFactory = FACTORY;

	public int storyCid;

	public int npcId;

	public int triggerRegionCid;

	public StoryPOD()
	{
	}

	public StoryPOD(int storyCid, int npcId, int triggerRegionCid)
	{
		this.storyCid = storyCid;
		this.npcId = npcId;
		this.triggerRegionCid = triggerRegionCid;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_int(storyCid);
		_out.Write_int(npcId);
		_out.Write_int(triggerRegionCid);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		storyCid = _in.Read_int();
		if (_in.HasRemaining())
		{
			npcId = _in.Read_int();
			if (_in.HasRemaining())
			{
				triggerRegionCid = _in.Read_int();
			}
		}
	}

	public StoryPOD Clone()
	{
		StoryPOD storyPOD = DynamicFactory();
		storyPOD.storyCid = storyCid;
		storyPOD.npcId = npcId;
		storyPOD.triggerRegionCid = triggerRegionCid;
		return storyPOD;
	}

	public void Clear()
	{
		storyCid = 0;
		npcId = 0;
		triggerRegionCid = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("StoryPOD [");
		stringBuilder.Append("storyCid=");
		stringBuilder.Append(storyCid);
		stringBuilder.Append(", npcId=");
		stringBuilder.Append(npcId);
		stringBuilder.Append(", triggerRegionCid=");
		stringBuilder.Append(triggerRegionCid);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
