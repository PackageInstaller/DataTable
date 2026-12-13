using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum TrajectoryType
{
	[OriginalName("TrajectoryType_Unknow")]
	TrajectoryType_Unknow,
	[OriginalName("TrajectoryType_Straight")]
	TrajectoryType_Straight,
	[OriginalName("TrajectoryType_Bezier")]
	TrajectoryType_Bezier,
	[OriginalName("TrajectoryType_Through")]
	TrajectoryType_Through,
	[OriginalName("TrajectoryType_Fall")]
	TrajectoryType_Fall,
	[OriginalName("TrajectoryType_FallFromCaster")]
	TrajectoryType_FallFromCaster
}
