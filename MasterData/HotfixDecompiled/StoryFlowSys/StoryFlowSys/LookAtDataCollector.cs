namespace StoryFlowSys
{
	public static class LookAtDataCollector
	{
		public enum LookAtTargetType
		{
			None,
			ActorBody,
			Camera,
			GameObject
		}

		public enum LookAtBodyTarget
		{
			Head,
			Chest,
			Waist,
			Hip,
			RightArm,
			LeftArm,
			RightHand,
			LeftHand,
			RightLeg,
			LeftLeg,
			RightFoot,
			LeftFoot
		}

		public static Dictionary<LookAtBodyTarget, string> lookAtBodyBoneName = new Dictionary<LookAtBodyTarget, string>
		{
			{
				(LookAtBodyTarget)(0),
				"Bip01_Head"
			},
			{
				(LookAtBodyTarget)ExprUtility.Xor((-2097817526), (-2097817525)),
				"Bip01_Spine2"
			},
			{
				(LookAtBodyTarget)2,
				"Bip01_Spine1"
			},
			{
				(LookAtBodyTarget)3,
				"Bip01_Pelvis"
			},
			{
				(LookAtBodyTarget)(4),
				"Bip01_R_Forearm"
			},
			{
				(LookAtBodyTarget)5,
				"Bip01_L_Forearm"
			},
			{
				(LookAtBodyTarget)6,
				"Bip01_R_Hand"
			},
			{
				(LookAtBodyTarget)7,
				"Bip01_L_Hand"
			},
			{
				(LookAtBodyTarget)8,
				"Bip01_R_Calf"
			},
			{
				(LookAtBodyTarget)9,
				"Bip01_L_Calf"
			},
			{
				(LookAtBodyTarget)(10),
				"Bip01_R_Foot"
			},
			{
				(LookAtBodyTarget)(11),
				"Bip01_L_Foot"
			}
		};
	}
}
