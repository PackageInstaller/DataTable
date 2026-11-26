using System.Collections.Generic;

namespace Azur.Gameplay.Table;

public class TDWorldCameraTable : TDBaseTable<TDWorldCameraTable, TDWorldCamera, int>
{
	protected override string tableName => "world_camera";

	protected override string fingerprint => "aa2be80c2fe544950ef125d859c302d7";

	protected override void ClearExtend()
	{
	}

	protected override TDWorldCamera OnGenData(TDWorldCamera data, int rowOffset)
	{
		data.rowOffset = rowOffset;
		return data;
	}

	protected override Dictionary<string, int> GetFieldHeadIndex()
	{
		return new Dictionary<string, int>(31)
		{
			{ "id", 0 },
			{ "targetOffset", 1 },
			{ "lookAtOffset", 2 },
			{ "cameraDirType", 3 },
			{ "cameraDirOffset", 4 },
			{ "sight", 5 },
			{ "fov", 6 },
			{ "blendStyle", 7 },
			{ "enterBlendTime", 8 },
			{ "exitBlendTime", 9 },
			{ "waitTime", 10 },
			{ "shakeType", 11 },
			{ "shakeStartTime", 12 },
			{ "shakeTime", 13 },
			{ "shakeRange", 14 },
			{ "frequency", 15 },
			{ "positionShakeRange", 16 },
			{ "positionFrequency", 17 },
			{ "rotationShakeRange", 18 },
			{ "rotationFrequency", 19 },
			{ "offset", 20 },
			{ "fadeOut", 21 },
			{ "damping", 22 },
			{ "blurStartTime", 23 },
			{ "blurTime", 24 },
			{ "focusDistance", 25 },
			{ "blurStrength", 26 },
			{ "cameraType", 27 },
			{ "cameraFreeParameters", 28 },
			{ "lookAtTargetMode", 29 },
			{ "dollyTrackId", 30 }
		};
	}
}
