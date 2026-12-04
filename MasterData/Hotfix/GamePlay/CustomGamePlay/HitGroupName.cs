using System.Collections.Generic;

namespace CustomGamePlay;

public static class HitGroupName
{
	public const string BodyName = "Spine_M_Collider";

	public const string ChestName = "Chest_M_Collider";

	public const string Body_M_Name = "Waist_M_Collider";

	public const string Body_B_Name = "Spine1_M_Collider";

	public const string HeadName = "Head_M_Collider";

	public const string FootName = "Foot";

	public const string HandName = "Hand";

	public const string ShieldName = "Shield";

	public const string LFootName = "Toes_L_Collider";

	public const string RFootName = "Toes_R_Collider";

	public const string LHandName = "Wrist_L_Collider";

	public const string RHandName = "Wrist_R_Collider";

	public const string WheelFL = "WheelFL";

	public const string WheelFR = "WheelFR";

	public const string WheelRL = "WheelRL";

	public const string WheelRR = "WheelRR";

	public const string SteelGun01 = "Gun_M_Collider";

	public const string LElbow = "Elbow_L_Collider";

	public const string RElbow = "Elbow_R_Collider";

	public const string LShoulder = "Shoulder_L_Collider";

	public const string RShoulder = "Shoulder_R_Collider";

	public const string LKnee = "Knee_L_Collider";

	public const string RKnee = "Knee_R_Collider";

	public const string LHip = "Hip_L_Collider";

	public const string RHip = "Hip_R_Collider";

	public const string Extra = "Extra_Collider";

	public const string Neck = "Neck_M_Collider";

	public static EHitGroup NameToEnum(string inName)
	{
		switch (inName)
		{
		case "Spine_M_Collider":
		case "Waist_M_Collider":
		case "Chest_M_Collider":
		case "Gun_M_Collider":
		case "Spine1_M_Collider":
			return EHitGroup.Body;
		case "Neck_M_Collider":
			return EHitGroup.Head;
		case "Head_M_Collider":
			return EHitGroup.Head;
		case "Foot":
			return EHitGroup.Foot;
		case "Hand":
			return EHitGroup.Hand;
		case "Shield":
			return EHitGroup.Shield;
		case "Hip_L_Collider":
		case "Toes_L_Collider":
		case "Knee_L_Collider":
			return EHitGroup.Left_Foot;
		case "Hip_R_Collider":
		case "Toes_R_Collider":
		case "Knee_R_Collider":
			return EHitGroup.Right_Foot;
		case "Elbow_L_Collider":
		case "Wrist_L_Collider":
		case "Shoulder_L_Collider":
			return EHitGroup.Left_Hand;
		case "Elbow_R_Collider":
		case "Wrist_R_Collider":
		case "Shoulder_R_Collider":
			return EHitGroup.Right_Hand;
		case "WheelFL":
			return EHitGroup.WheelFL;
		case "WheelFR":
			return EHitGroup.WheelFR;
		case "WheelRL":
			return EHitGroup.WheelRL;
		case "WheelRR":
			return EHitGroup.WheelRR;
		case "Extra_Collider":
			return EHitGroup.Extra;
		default:
			return EHitGroup.Default;
		}
	}

	public static string EnumToName(EHitGroup inEnum)
	{
		return inEnum switch
		{
			EHitGroup.Body => "Spine_M_Collider", 
			EHitGroup.Head => "Head_M_Collider", 
			EHitGroup.Foot => "Foot", 
			EHitGroup.Hand => "Hand", 
			EHitGroup.Shield => "Shield", 
			EHitGroup.Left_Foot => "Toes_L_Collider", 
			EHitGroup.Right_Foot => "Toes_R_Collider", 
			EHitGroup.Left_Hand => "Wrist_L_Collider", 
			EHitGroup.Right_Hand => "Wrist_R_Collider", 
			_ => "Spine_M_Collider", 
		};
	}

	public static bool TryEnumTagToName(EFireColliderHardness inEnum, List<string> boneNames)
	{
		boneNames.Clear();
		switch (inEnum)
		{
		case EFireColliderHardness.LeftArm:
			boneNames.Add("Elbow_L_Collider");
			boneNames.Add("Shoulder_L_Collider");
			return true;
		case EFireColliderHardness.RightArm:
			boneNames.Add("Elbow_R_Collider");
			boneNames.Add("Shoulder_R_Collider");
			return true;
		case EFireColliderHardness.LeftLeg:
			boneNames.Add("Knee_L_Collider");
			boneNames.Add("Hip_L_Collider");
			return true;
		case EFireColliderHardness.RightLeg:
			boneNames.Add("Knee_R_Collider");
			boneNames.Add("Hip_R_Collider");
			return true;
		case EFireColliderHardness.Extra:
			boneNames.Add("Extra_Collider");
			return true;
		default:
			return false;
		}
	}
}
