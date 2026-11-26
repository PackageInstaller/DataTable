using Lens.Framework.Managers;
using UnityEngine.Rendering.Azur.Quality;

namespace UnityEngine.Rendering.Azur;

public class AzurCharacterLodSettings : AzurQualityBase
{
	public int CharacterMaxLodLevel;

	public QualityItemInt CharacterLodOffset = new QualityItemInt();

	public QualityItemFloat CharacterLodBias = new QualityItemFloat(1f);

	public QualityItemInt PlayerCountForLod1 = new QualityItemInt(3);

	public QualityItemInt PlayerCountForLod2 = new QualityItemInt(8);

	public QualityItemInt LodOffsetForLow = new QualityItemInt(2);

	public QualityItemInt LodOffsetForMedium = new QualityItemInt(1);

	public QualityItemInt LodOffsetForHigh = new QualityItemInt();

	public int CurrentLodOffsetByGrade { get; private set; }

	public void SetLodOffsetByGrade(DeviceGradingManager.EDeviceGrade grade)
	{
		CurrentLodOffsetByGrade = grade switch
		{
			DeviceGradingManager.EDeviceGrade.Low => LodOffsetForLow.Value, 
			DeviceGradingManager.EDeviceGrade.Medium => LodOffsetForMedium.Value, 
			DeviceGradingManager.EDeviceGrade.High => LodOffsetForHigh.Value, 
			DeviceGradingManager.EDeviceGrade.Ultra => LodOffsetForHigh.Value, 
			_ => 0, 
		};
	}

	public override void RegisterItem(QualityAgent agent)
	{
		agent.RegisterInt(CharacterMaxLodLevel, 0, 3, "BiologyAvatar Lod Level", (QualityItemInt x) =>
		{
			CharacterMaxLodLevel = x.Value;
		}, () => CharacterMaxLodLevel);
		agent.RegisterInt(CharacterLodOffset, -5, 5, "BiologyAvatar Lod Offset");
		agent.RegisterFloat(CharacterLodBias, 0.1f, 5f, "BiologyAvatar Lod Bias");
		agent.RegisterInt(PlayerCountForLod1, 0, 100, "Player Count For LOD1");
		agent.RegisterInt(PlayerCountForLod2, 0, 100, "Player Count For LOD2");
		agent.RegisterInt(LodOffsetForLow, 0, 5, "LOD Offset For Low Grade");
		agent.RegisterInt(LodOffsetForMedium, 0, 5, "LOD Offset For Medium Grade");
		agent.RegisterInt(LodOffsetForHigh, 0, 5, "LOD Offset For High Grade");
	}
}
