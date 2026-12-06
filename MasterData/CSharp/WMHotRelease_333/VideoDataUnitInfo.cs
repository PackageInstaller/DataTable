public class VideoDataUnitInfo : VideoEventData
{
	private UnitInfo _unitInfo;

	public override void Init(string[] strArr)
	{
		base.Init(strArr);
		_unitInfo = UnitInfo.Deserialize(strArr[3]);
	}

	public UnitInfo GetUnitInfo()
	{
		return _unitInfo;
	}
}
