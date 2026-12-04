using CSnap.Performance;
using UnityEngine;

[CreateAssetMenu(fileName = "DeviceLevelSettings", menuName = "ScriptableObjects/DeviceLevelSettings", order = 100)]
public class DeviceLevelSettings : ScriptableObject
{
	public string displayName;

	public DeviceLevel deviceLevel = DeviceLevel.Medium;

	public float socScoreTier = 1f;

	public int memoryTierForIOS = 1024;

	public int memoryTierForAndroid = 1024;

	public QualityLevelSettings smooth = new QualityLevelSettings(0);

	public QualityLevelSettings balance = new QualityLevelSettings(1);

	public QualityLevelSettings ultimate = new QualityLevelSettings(2);

	private void OnEnable()
	{
		displayName = deviceLevel.ToString();
	}

	public QualityLevelSettings ApplySettings(DeviceSubLevel deviceSubLevel, bool isBattle)
	{
		QualityLevelSettings result = balance;
		switch (deviceSubLevel)
		{
		case DeviceSubLevel.Smooth:
			smooth.ApplySettings(isBattle);
			result = smooth;
			break;
		case DeviceSubLevel.Balance:
			balance.ApplySettings(isBattle);
			result = balance;
			break;
		case DeviceSubLevel.Ultimate:
			ultimate.ApplySettings(isBattle);
			result = ultimate;
			break;
		}
		return result;
	}
}
