using System;

namespace Lens.Framework.Managers;

[Serializable]
public class QHLODParam
{
	public DeviceGradingManager.EDeviceGrade QualityLevel;

	public int HLod1_X;

	public int HLod1_Y;

	public int HLod0_X;
}
