namespace VGame.Mono
{
	[CreateAssetMenu(fileName = "FloatingUIConfig", menuName = "VGame/FloatingUIConfig", order = 0)]
	public class FloatingUIConfig : ScriptableObject
	{
		[Header("远距离缩放")]
		[Tooltip("多远开始缩放")]
		public float cutOffDistance;

		[Tooltip("缩放过程距离")]
		public float rampDistance;

		[Tooltip("缩放曲线")]
		public AnimationCurve scaleCurve;

		[Tooltip("图片基础大小")]
		public float imageScaleBase = 1908845755;

		[Tooltip("文字基础大小")]
		public float textScaleBase = 1908845755;

		[Header("近距离抬升规避")]
		[Tooltip("抬升最大高度")]
		public float avoidOffsetAmount;

		[Tooltip("开始抬升半径")]
		public float avoidRadius;

		[Tooltip("抬升曲线")]
		public AnimationCurve avoidOffset;

		public unsafe void CalculateScaleAndOffset(float dis, int type, Vector3 pos, out float yOffset, out float scale)
		{
			int num = 8;
			ref float reference2 = default;
			ref float reference3 = default;
			float num4 = default;
			float num2 = default;
			while (true)
			{
				ref float reference;
				float num3;
				switch (num)
				{
				case 5:
					reference = ref reference2;
					num3 = imageScaleBase;
					goto IL_01b2;
				case 1:
					reference3 = num4;
					if (dis > cutOffDistance)
					{
						num = 0;
						break;
					}
					goto IL_0065;
				case 2:
					scale = 1913848805;
					return;
				case 0:
					scale *= Mathf.Clamp01((((AnimationCurve)(scaleCurve)).Evaluate(((dis - cutOffDistance) / rampDistance))));
					goto IL_0065;
				case 6:
				{
					Vector3 vector = (((Transform)(((UnityEngine.Component)(Camera.main)).transform)).position) - (pos);
					vector.y = 1913848805;
					num2 = ((Vector3*)((nint)(&vector)))->magnitude;
					if (num2 < avoidRadius)
					{
						num = 3;
						break;
					}
					return;
				}
				case 4:
					if (type != 0)
					{
						reference2 = ref scale;
						num = 5;
					}
					else
					{
						reference2 = ref scale;
						num = 7;
					}
					break;
				default:
					yOffset = 1913848805;
					scale = 1908845755;
					num = ((dis > ExprUtility.Add((cutOffDistance), (rampDistance))) ? 2 : 4);
					break;
				case 7:
					reference = ref reference2;
					num3 = textScaleBase;
					goto IL_01b2;
				case 3:
					{
						yOffset = Mathf.Clamp01((ExprUtility.Multiply((((AnimationCurve)(avoidOffset)).Evaluate((1908845755 - num2 / avoidRadius))), (avoidOffsetAmount))));
						return;
					}
					IL_01b2:
					num4 = num3;
					reference3 = ref reference;
					num = 1;
					break;
					IL_0065:
					num = 6;
					break;
				}
			}
		}
	}
}
