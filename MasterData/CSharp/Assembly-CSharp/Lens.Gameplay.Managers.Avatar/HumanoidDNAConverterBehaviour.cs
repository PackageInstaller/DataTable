namespace Lens.Gameplay.Managers.Avatar;

public class HumanoidDNAConverterBehaviour : DnaConverterBehaviour
{
	private static bool builtHashes;

	protected static int headAdjustHash;

	protected static int neckAdjustHash;

	protected static int leftOuterBreastHash;

	protected static int rightOuterBreastHash;

	protected static int leftEyeHash;

	protected static int rightEyeHash;

	protected static int leftEyeAdjustHash;

	protected static int rightEyeAdjustHash;

	protected static int spine1AdjustHash;

	protected static int spineAdjustHash;

	protected static int lowerBackBellyHash;

	protected static int lowerBackAdjustHash;

	protected static int leftTrapeziusHash;

	protected static int rightTrapeziusHash;

	protected static int leftArmAdjustHash;

	protected static int rightArmAdjustHash;

	protected static int leftForeArmAdjustHash;

	protected static int rightForeArmAdjustHash;

	protected static int leftForeArmTwistAdjustHash;

	protected static int rightForeArmTwistAdjustHash;

	protected static int leftShoulderAdjustHash;

	protected static int rightShoulderAdjustHash;

	protected static int leftUpLegAdjustHash;

	protected static int rightUpLegAdjustHash;

	protected static int leftLegAdjustHash;

	protected static int rightLegAdjustHash;

	protected static int leftGluteusHash;

	protected static int rightGluteusHash;

	protected static int leftEarAdjustHash;

	protected static int rightEarAdjustHash;

	protected static int noseBaseAdjustHash;

	protected static int noseMiddleAdjustHash;

	protected static int leftNoseAdjustHash;

	protected static int rightNoseAdjustHash;

	protected static int upperLipsAdjustHash;

	protected static int mandibleAdjustHash;

	protected static int leftLowMaxilarAdjustHash;

	protected static int rightLowMaxilarAdjustHash;

	protected static int leftCheekAdjustHash;

	protected static int rightCheekAdjustHash;

	protected static int leftLowCheekAdjustHash;

	protected static int rightLowCheekAdjustHash;

	protected static int noseTopAdjustHash;

	protected static int leftEyebrowLowAdjustHash;

	protected static int rightEyebrowLowAdjustHash;

	protected static int leftEyebrowMiddleAdjustHash;

	protected static int rightEyebrowMiddleAdjustHash;

	protected static int leftEyebrowUpAdjustHash;

	protected static int rightEyebrowUpAdjustHash;

	protected static int lipsSuperiorAdjustHash;

	protected static int lipsInferiorAdjustHash;

	protected static int leftLipsSuperiorMiddleAdjustHash;

	protected static int rightLipsSuperiorMiddleAdjustHash;

	protected static int leftLipsInferiorAdjustHash;

	protected static int rightLipsInferiorAdjustHash;

	protected static int leftLipsAdjustHash;

	protected static int rightLipsAdjustHash;

	protected static int globalHash;

	protected static int positionHash;

	protected static int lowerBackHash;

	protected static int headHash;

	protected static int leftArmHash;

	protected static int rightArmHash;

	protected static int leftForeArmHash;

	protected static int rightForeArmHash;

	protected static int leftHandHash;

	protected static int rightHandHash;

	protected static int leftFootHash;

	protected static int rightFootHash;

	protected static int leftUpLegHash;

	protected static int rightUpLegHash;

	protected static int leftShoulderHash;

	protected static int rightShoulderHash;

	protected static int mandibleHash;

	public override void Prepare()
	{
		if (!builtHashes)
		{
			headAdjustHash = AvatarUtils.StringToHash("HeadAdjust");
			neckAdjustHash = AvatarUtils.StringToHash("NeckAdjust");
			leftOuterBreastHash = AvatarUtils.StringToHash("LeftOuterBreast");
			rightOuterBreastHash = AvatarUtils.StringToHash("RightOuterBreast");
			leftEyeHash = AvatarUtils.StringToHash("LeftEye");
			rightEyeHash = AvatarUtils.StringToHash("RightEye");
			leftEyeAdjustHash = AvatarUtils.StringToHash("LeftEyeAdjust");
			rightEyeAdjustHash = AvatarUtils.StringToHash("RightEyeAdjust");
			spine1AdjustHash = AvatarUtils.StringToHash("Spine1Adjust");
			spineAdjustHash = AvatarUtils.StringToHash("SpineAdjust");
			lowerBackBellyHash = AvatarUtils.StringToHash("LowerBackBelly");
			lowerBackAdjustHash = AvatarUtils.StringToHash("LowerBackAdjust");
			leftTrapeziusHash = AvatarUtils.StringToHash("LeftTrapezius");
			rightTrapeziusHash = AvatarUtils.StringToHash("RightTrapezius");
			leftArmAdjustHash = AvatarUtils.StringToHash("LeftArmAdjust");
			rightArmAdjustHash = AvatarUtils.StringToHash("RightArmAdjust");
			leftForeArmAdjustHash = AvatarUtils.StringToHash("LeftForeArmAdjust");
			rightForeArmAdjustHash = AvatarUtils.StringToHash("RightForeArmAdjust");
			leftForeArmTwistAdjustHash = AvatarUtils.StringToHash("LeftForeArmTwistAdjust");
			rightForeArmTwistAdjustHash = AvatarUtils.StringToHash("RightForeArmTwistAdjust");
			leftShoulderAdjustHash = AvatarUtils.StringToHash("LeftShoulderAdjust");
			rightShoulderAdjustHash = AvatarUtils.StringToHash("RightShoulderAdjust");
			leftUpLegAdjustHash = AvatarUtils.StringToHash("LeftUpLegAdjust");
			rightUpLegAdjustHash = AvatarUtils.StringToHash("RightUpLegAdjust");
			leftLegAdjustHash = AvatarUtils.StringToHash("LeftLegAdjust");
			rightLegAdjustHash = AvatarUtils.StringToHash("RightLegAdjust");
			leftGluteusHash = AvatarUtils.StringToHash("LeftGluteus");
			rightGluteusHash = AvatarUtils.StringToHash("RightGluteus");
			leftEarAdjustHash = AvatarUtils.StringToHash("LeftEarAdjust");
			rightEarAdjustHash = AvatarUtils.StringToHash("RightEarAdjust");
			noseBaseAdjustHash = AvatarUtils.StringToHash("NoseBaseAdjust");
			noseMiddleAdjustHash = AvatarUtils.StringToHash("NoseMiddleAdjust");
			leftNoseAdjustHash = AvatarUtils.StringToHash("LeftNoseAdjust");
			rightNoseAdjustHash = AvatarUtils.StringToHash("RightNoseAdjust");
			upperLipsAdjustHash = AvatarUtils.StringToHash("UpperLipsAdjust");
			mandibleAdjustHash = AvatarUtils.StringToHash("MandibleAdjust");
			leftLowMaxilarAdjustHash = AvatarUtils.StringToHash("LeftLowMaxilarAdjust");
			rightLowMaxilarAdjustHash = AvatarUtils.StringToHash("RightLowMaxilarAdjust");
			leftCheekAdjustHash = AvatarUtils.StringToHash("LeftCheekAdjust");
			rightCheekAdjustHash = AvatarUtils.StringToHash("RightCheekAdjust");
			leftLowCheekAdjustHash = AvatarUtils.StringToHash("LeftLowCheekAdjust");
			rightLowCheekAdjustHash = AvatarUtils.StringToHash("RightLowCheekAdjust");
			noseTopAdjustHash = AvatarUtils.StringToHash("NoseTopAdjust");
			leftEyebrowLowAdjustHash = AvatarUtils.StringToHash("LeftEyebrowLowAdjust");
			rightEyebrowLowAdjustHash = AvatarUtils.StringToHash("RightEyebrowLowAdjust");
			leftEyebrowMiddleAdjustHash = AvatarUtils.StringToHash("LeftEyebrowMiddleAdjust");
			rightEyebrowMiddleAdjustHash = AvatarUtils.StringToHash("RightEyebrowMiddleAdjust");
			leftEyebrowUpAdjustHash = AvatarUtils.StringToHash("LeftEyebrowUpAdjust");
			rightEyebrowUpAdjustHash = AvatarUtils.StringToHash("RightEyebrowUpAdjust");
			lipsSuperiorAdjustHash = AvatarUtils.StringToHash("LipsSuperiorAdjust");
			lipsInferiorAdjustHash = AvatarUtils.StringToHash("LipsInferiorAdjust");
			leftLipsSuperiorMiddleAdjustHash = AvatarUtils.StringToHash("LeftLipsSuperiorMiddleAdjust");
			rightLipsSuperiorMiddleAdjustHash = AvatarUtils.StringToHash("RightLipsSuperiorMiddleAdjust");
			leftLipsInferiorAdjustHash = AvatarUtils.StringToHash("LeftLipsInferiorAdjust");
			rightLipsInferiorAdjustHash = AvatarUtils.StringToHash("RightLipsInferiorAdjust");
			leftLipsAdjustHash = AvatarUtils.StringToHash("LeftLipsAdjust");
			rightLipsAdjustHash = AvatarUtils.StringToHash("RightLipsAdjust");
			globalHash = AvatarUtils.StringToHash("Global");
			lowerBackHash = AvatarUtils.StringToHash("LowerBack");
			headHash = AvatarUtils.StringToHash("Head");
			leftArmHash = AvatarUtils.StringToHash("LeftArm");
			rightArmHash = AvatarUtils.StringToHash("RightArm");
			leftForeArmHash = AvatarUtils.StringToHash("LeftForeArm");
			rightForeArmHash = AvatarUtils.StringToHash("RightForeArm");
			leftHandHash = AvatarUtils.StringToHash("LeftHand");
			rightHandHash = AvatarUtils.StringToHash("RightHand");
			leftFootHash = AvatarUtils.StringToHash("LeftFoot");
			rightFootHash = AvatarUtils.StringToHash("RightFoot");
			leftUpLegHash = AvatarUtils.StringToHash("LeftUpLeg");
			rightUpLegHash = AvatarUtils.StringToHash("RightUpLeg");
			leftShoulderHash = AvatarUtils.StringToHash("LeftShoulder");
			rightShoulderHash = AvatarUtils.StringToHash("RightShoulder");
			mandibleHash = AvatarUtils.StringToHash("Mandible");
			builtHashes = true;
		}
	}
}
