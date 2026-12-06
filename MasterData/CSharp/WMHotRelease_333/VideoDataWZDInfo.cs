using System.Collections.Generic;

public class VideoDataWZDInfo : VideoEventData
{
	public override void Init(string[] strArr)
	{
		base.Init(strArr);
		List<object> list = WMJson.Deserialize(strArr[3]) as List<object>;
		MapData.wzdServerRecord.Clear();
		for (int i = 0; i < list.Count; i++)
		{
			MapData.wzdServerRecord.Add(int.Parse(list.get_Item(i).ToString()));
		}
	}

	public override void Excute()
	{
	}
}
