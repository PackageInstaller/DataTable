using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDHomeDormFurnitureCameraTable : TDBaseTable<TDHomeDormFurnitureCameraTable, TDHomeDormFurnitureCamera, int>
{
	protected override string tableName => "home_dorm_furniture_camera";

	protected override string fingerprint => "f1a5b3b908ed25e12be23100df030700";

	protected override void ClearExtend()
	{
	}

	protected override TDHomeDormFurnitureCamera OnGenData(TDHomeDormFurnitureCamera data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(5)
		{
			{ "id", 0 },
			{ "doubleInteractIdleAnimateName", 1 },
			{ "doubleFurnitureMontageName", 2 },
			{ "pose", 3 },
			{ "interactPoint", 4 }
		};
	}
}
