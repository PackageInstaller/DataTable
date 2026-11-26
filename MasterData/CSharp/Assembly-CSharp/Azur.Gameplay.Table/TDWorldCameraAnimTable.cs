using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldCameraAnimTable : TDBaseTable<TDWorldCameraAnimTable, TDWorldCameraAnim, int>
{
	protected override string tableName => "world_camera_anim";

	protected override string fingerprint => "8f5ad66fa7a3234c793cfd464411ad0f";

	protected override void ClearExtend()
	{
	}

	protected override TDWorldCameraAnim OnGenData(TDWorldCameraAnim data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(3)
		{
			{ "id", 0 },
			{ "animType", 1 },
			{ "resource", 2 }
		};
	}
}
