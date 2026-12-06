public class QualityCheck : HotBehaviour
{
	public bool low;

	public bool mid = true;

	public bool high = true;

	private void OnEnable()
	{
		Check(HotQualitySetting.CurQualityLevel);
	}

	public void Check(QualityLevel curQL)
	{
		bool active = (curQL == QualityLevel.Low && low) || (curQL == QualityLevel.Mid && mid) || (curQL == QualityLevel.High && high);
		gameObject.SetActive(active);
	}
}
