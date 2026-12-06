public class VideoEventData
{
	public int Index;

	public float Time;

	public BattleVideoRecord.VideoDataType DataType;

	public virtual void Init(string[] strArr)
	{
		Index = int.Parse(strArr[0]);
		Time = float.Parse(strArr[1]);
		DataType = (BattleVideoRecord.VideoDataType)int.Parse(strArr[2]);
	}

	public virtual void Excute()
	{
	}
}
