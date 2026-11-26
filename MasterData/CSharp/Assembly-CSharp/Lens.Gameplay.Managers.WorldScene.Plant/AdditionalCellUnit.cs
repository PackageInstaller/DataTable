using Azur.Gameplay.Core.Asset;
using UnityEngine;

namespace Lens.Gameplay.Managers.WorldScene.Plant;

public class AdditionalCellUnit
{
	public PlantCellData cellData;

	public AssetOperation cellHandle;

	public PlantGroupData[] groupDatas;

	public AssetOperation[] groupHandles;

	public Matrix4x4 localToWorldMatrix;

	public PlantAdditionalSource additionalSource;
}
