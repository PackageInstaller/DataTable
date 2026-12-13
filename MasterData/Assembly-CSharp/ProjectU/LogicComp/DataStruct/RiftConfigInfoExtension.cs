using BlackJack.ConfigData;

namespace ProjectU.LogicComp.DataStruct;

public static class RiftConfigInfoExtension
{
	public static int GetStarCount(this RiftSectionGradeType _1)
	{
		return _1 switch
		{
			RiftSectionGradeType.RiftSectionGradeType_S => 3, 
			RiftSectionGradeType.RiftSectionGradeType_A => 2, 
			RiftSectionGradeType.RiftSectionGradeType_B => 1, 
			_ => 0, 
		};
	}
}
