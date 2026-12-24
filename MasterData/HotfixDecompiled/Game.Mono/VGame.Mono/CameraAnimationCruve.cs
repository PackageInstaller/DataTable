namespace VGame.Mono
{
	public class CameraAnimationCruve : ScriptableObject
	{
		[SerializeField]
		public AnimationCurve positionCurveX;

		[SerializeField]
		public AnimationCurve positionCurveY;

		[SerializeField]
		public AnimationCurve positionCurveZ;

		[SerializeField]
		public AnimationCurve rotationCurveX;

		[SerializeField]
		public AnimationCurve rotationCurveY;

		[SerializeField]
		public AnimationCurve rotationCurveZ;

		[SerializeField]
		public AnimationCurve rotationCurveW;

		[SerializeField]
		public AnimationCurve FovCurve;

		public bool bVaild
		{
			get
			{
								goto __obf_state_74_default;
				__obf_state_74_1:
					return rotationCurveW != null;
				__obf_state_74_4:
					if (positionCurveY != null)
					{
						goto __obf_state_74_3;
					}
					goto IL_00aa;
				__obf_state_74_7:
					if (rotationCurveX != null)
					{
						goto __obf_state_74_6;
					}
					goto IL_00aa;
				__obf_state_74_3:
					if (positionCurveZ != null)
					{
						goto __obf_state_74_7;
					}
					goto IL_00aa;
				__obf_state_74_5:
					if (rotationCurveZ != null)
					{
						goto __obf_state_74_1;
					}
					goto IL_00aa;
				__obf_state_74_6:
					if (rotationCurveY != null)
					{
						goto __obf_state_74_5;
					}
					goto IL_00aa;
				__obf_state_74_default:
					if (positionCurveX != null)
					{
						goto __obf_state_74_4;
					}
					goto IL_00aa;
				__obf_state_74_0:
					{
						return (byte)(0) != 0;
					}
				IL_00aa:
					goto __obf_state_74_0;


			}
		}

		public unsafe float length
		{
			get
			{
				int num = 18;
				float num2 = default;
				while (true)
				{
					Keyframe keyframe;
					switch (num)
					{
					case 6:
						keyframe = ((AnimationCurve)(rotationCurveZ))[(((AnimationCurve)(rotationCurveZ)).length - ExprUtility.Xor((-2097817526), (-2097817525)))];
						if (((Keyframe*)((nint)(&keyframe)))->time > num2)
						{
							num = 5;
							continue;
						}
						goto IL_058d;
					case 17:
						if (((AnimationCurve)(FovCurve)).length > 0)
						{
							num = 4;
							continue;
						}
						break;
					case 1:
						keyframe = ((AnimationCurve)(rotationCurveX))[(ExprUtility.Subtract((((AnimationCurve)(rotationCurveX)).length), (1)))];
						num2 = ((Keyframe*)((nint)(&keyframe)))->time;
						goto IL_0632;
					case 24:
						if (FovCurve != null)
						{
							num = 17;
							continue;
						}
						break;
					case 12:
						keyframe = ((AnimationCurve)(rotationCurveW))[(((AnimationCurve)(rotationCurveW)).length - (1))];
						if (((Keyframe*)((nint)(&keyframe)))->time > num2)
						{
							num = 3;
							continue;
						}
						goto IL_02f0;
					case 7:
						keyframe = ((AnimationCurve)(rotationCurveX))[(((AnimationCurve)(rotationCurveX)).length - ExprUtility.Xor((-2097817526), (-2097817525)))];
						if (((Keyframe*)((nint)(&keyframe)))->time > num2)
						{
							num = 1;
							continue;
						}
						goto IL_0632;
					case 22:
						if (positionCurveY != null)
						{
							num = 14;
							continue;
						}
						goto IL_029b;
					case 10:
						keyframe = ((AnimationCurve)(positionCurveZ))[(ExprUtility.Subtract((((AnimationCurve)(positionCurveY)).length), (1)))];
						if (((Keyframe*)((nint)(&keyframe)))->time > num2)
						{
							num = 9;
							continue;
						}
						goto IL_040a;
					case 2:
						keyframe = ((AnimationCurve)(positionCurveY))[(ExprUtility.Subtract((((AnimationCurve)(positionCurveY)).length), (1)))];
						num2 = ((Keyframe*)((nint)(&keyframe)))->time;
						goto IL_029b;
					case 5:
						keyframe = ((AnimationCurve)(rotationCurveZ))[(((AnimationCurve)(rotationCurveZ)).length - (1))];
						num2 = ((Keyframe*)((nint)(&keyframe)))->time;
						goto IL_058d;
					case 14:
						keyframe = ((AnimationCurve)(positionCurveY))[(((AnimationCurve)(positionCurveY)).length - (1))];
						if (((Keyframe*)((nint)(&keyframe)))->time > num2)
						{
							num = 2;
							continue;
						}
						goto IL_029b;
					case 3:
						keyframe = ((AnimationCurve)(rotationCurveW))[(((AnimationCurve)(rotationCurveZ)).length - (1))];
						num2 = ((Keyframe*)((nint)(&keyframe)))->time;
						goto IL_02f0;
					case 23:
						keyframe = ((AnimationCurve)(FovCurve))[(((AnimationCurve)(FovCurve)).length - ExprUtility.Xor((-2097817526), (-2097817525)))];
						num2 = ((Keyframe*)((nint)(&keyframe)))->time;
						break;
					case 19:
						if (rotationCurveZ != null)
						{
							num = 6;
							continue;
						}
						goto IL_058d;
					default:
						num2 = 1913848805;
						if (positionCurveX != null)
						{
							num = 21;
							continue;
						}
						goto IL_02fb;
					case 8:
						keyframe = ((AnimationCurve)(rotationCurveY))[(ExprUtility.Subtract((((AnimationCurve)(rotationCurveY)).length), (1)))];
						num2 = ((Keyframe*)((nint)(&keyframe)))->time;
						goto IL_0486;
					case 20:
						keyframe = ((AnimationCurve)(positionCurveX))[(((AnimationCurve)(positionCurveX)).length - (1))];
						num2 = ((Keyframe*)((nint)(&keyframe)))->time;
						goto IL_02fb;
					case 11:
						keyframe = ((AnimationCurve)(rotationCurveY))[(((AnimationCurve)(rotationCurveY)).length - ExprUtility.Xor((-2097817526), (-2097817525)))];
						if (((Keyframe*)((nint)(&keyframe)))->time > num2)
						{
							num = 8;
							continue;
						}
						goto IL_0486;
					case 16:
						if (rotationCurveX != null)
						{
							num = 7;
							continue;
						}
						goto IL_0632;
					case 21:
						keyframe = ((AnimationCurve)(positionCurveX))[(ExprUtility.Subtract((((AnimationCurve)(positionCurveX)).length), (1)))];
						if (((Keyframe*)((nint)(&keyframe)))->time > num2)
						{
							num = 20;
							continue;
						}
						goto IL_02fb;
					case 0:
						if (rotationCurveY != null)
						{
							num = 11;
							continue;
						}
						goto IL_0486;
					case 15:
						if (rotationCurveW != null)
						{
							num = 12;
							continue;
						}
						goto IL_02f0;
					case 13:
						if (positionCurveZ != null)
						{
							num = 10;
							continue;
						}
						goto IL_040a;
					case 4:
						keyframe = ((AnimationCurve)(FovCurve))[(((AnimationCurve)(FovCurve)).length - (1))];
						if (((Keyframe*)((nint)(&keyframe)))->time > num2)
						{
							num = 23;
							continue;
						}
						break;
					case 9:
						{
							keyframe = ((AnimationCurve)(positionCurveZ))[(ExprUtility.Subtract((((AnimationCurve)(positionCurveZ)).length), (ExprUtility.Xor((-2097817526), (-2097817525)))))];
							num2 = ((Keyframe*)((nint)(&keyframe)))->time;
							goto IL_040a;
						}
						IL_0632:
						num = 0;
						continue;
						IL_029b:
						num = 13;
						continue;
						IL_058d:
						num = 15;
						continue;
						IL_0486:
						num = 19;
						continue;
						IL_02f0:
						num = 24;
						continue;
						IL_02fb:
						num = 22;
						continue;
						IL_040a:
						num = 16;
						continue;
					}
					break;
				}
				return num2;
			}
		}
	}
}
