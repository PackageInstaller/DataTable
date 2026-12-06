using System.Collections.Generic;

public class VideoDataStoryEvent : VideoEventData
{
	public List<GridVector> Pos = new List<GridVector>();

	public override void Init(string[] strArr)
	{
		base.Init(strArr);
		List<object> list = WMJson.Deserialize(strArr[3]) as List<object>;
		for (int i = 0; i < list.Count; i++)
		{
			string str = list.get_Item(i).ToString();
			GridVector item = GridVector.FromString(str);
			Pos.Add(item);
		}
	}

	public override void Excute()
	{
		OnlyGridVectorParam onlyGridVectorParam = new OnlyGridVectorParam();
		onlyGridVectorParam.pos = Pos;
		BattleEventSystem.Inst.DispatchEvent(74, onlyGridVectorParam);
	}
}
