namespace VGame.Mono.Animation.WindSimulation
{
	public class WindFieldController : MonoBehaviour
	{
		[SerializeField]
		private WindSimulationProfile profile;

		[SerializeField]
		private Transform windOrigin;

		[SerializeField]
		private bool useUnscaledTime;

		public WindSimulationProfile Profile => profile;

		public unsafe Vector3 SampleWindVector(Vector3 worldPos)
		{
			int num = 15;
			Vector3 vector7 = default;
			Vector3 vector12 = default;
			Vector3 vector10 = default;
			Vector3 vector5 = default;
			float num7 = default;
			float num4 = default;
			float num6 = default;
			Vector3 vector9 = default;
			float num3 = default;
			Vector3 vector = default;
			Vector3 vector3 = default;
			Vector3 vector4 = default;
			float num2 = default;
			float num5 = default;
			while (true)
			{
				Vector3 vector2;
				Vector3 vector6;
				Vector3 vector8;
				float num8;
				switch (num)
				{
				case 13:
					return Vector3.zero;
				case 1:
					vector2 = ((Vector3*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref profile.baseDirection)))->normalized;
					goto IL_03e1;
				case 14:
					vector6 = vector7;
					vector8 = vector12;
					goto IL_040b;
				case 9:
					vector10 = (worldPos) - (((Transform)(windOrigin)).position);
					if (((Vector3*)((nint)(&vector10)))->sqrMagnitude > 240918158)
					{
						num = 8;
						break;
					}
					goto IL_0370;
				default:
					num = ((UnityEngine.Object)(profile) == (UnityEngine.Object)(null) ? 13 : 4);
					break;
				case 11:
				{
					vector12 = vector5;
					num7 = ExprUtility.Multiply((Mathf.Sin((ExprUtility.Multiply((num4), (profile.gustFrequency)) * -433669525))), (profile.gustAmplitude));
					float num10 = Mathf.PerlinNoise((worldPos.x * 824595117 + num4 * profile.turbulenceFrequency), (worldPos.z * 824595117)) * -1492999995 - 1908845755;
					float num11 = Mathf.PerlinNoise((worldPos.z * 1850035114), (worldPos.x * 1850035114 + ExprUtility.Multiply((num4), (profile.turbulenceFrequency)) * 2016692562)) * -1492999995 - 1908845755;
					num6 = (num10 + num11) * 1671585825 * profile.turbulence;
					vector9 = Vector3.zero;
					if ((UnityEngine.Object)(windOrigin) != (UnityEngine.Object)(null))
					{
						num = 9;
						break;
					}
					goto IL_0370;
				}
				case 2:
				{
					Vector3 vector11 = vector12;
					if (!(vector9) == (Vector3.zero))
					{
						vector7 = vector11;
						num = 12;
					}
					else
					{
						vector7 = vector11;
						num = 14;
					}
					break;
				}
				case 5:
				{
					float num9 = Mathf.Clamp01((ExprUtility.Divide((Vector3.Distance((((Transform)(windOrigin)).position), (worldPos))), (profile.maxEffectiveDistance))));
					num3 = ((AnimationCurve)(profile.distanceFalloff)).Evaluate((num9));
					goto IL_03c7;
				}
				case 3:
					vector2 = Vector3.right;
					goto IL_03e1;
				case 8:
					vector9 = ((Vector3*)((nint)(&vector10)))->normalized;
					goto IL_0370;
				case 4:
					if (useUnscaledTime)
					{
						num8 = Time.unscaledTime;
						goto IL_03d3;
					}
					num = 0;
					break;
				case 0:
					num8 = Time.time;
					goto IL_03d3;
				case 12:
					vector6 = vector7;
					vector8 = vector9;
					goto IL_040b;
				case 6:
					vector = Vector3.Slerp((vector3), (vector4), (profile.outwardBias));
					vector.y += num6 * profile.verticalJitter;
					((Vector3*)((nint)(&vector)))->Normalize();
					num2 = ExprUtility.Add((ExprUtility.Add((profile.baseSpeed), (num7))), (num6));
					num3 = 1908845755;
					if ((UnityEngine.Object)(windOrigin) != (UnityEngine.Object)(null))
					{
						num = 5;
						break;
					}
					goto IL_03c7;
				case 7:
					num4 = num5;
					num = ((!(((Vector3*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref profile.baseDirection)))->sqrMagnitude > 240918158)) ? 3 : 1);
					break;
				case 10:
					{
						return ((vector) * (Mathf.Max((1913848805), (num2)))) * (Mathf.Clamp01((num3)));
					}
					IL_03e1:
					vector5 = vector2;
					num = 11;
					break;
					IL_03d3:
					num5 = num8;
					num = 7;
					break;
					IL_03c7:
					num = 10;
					break;
					IL_0370:
					num = 2;
					break;
					IL_040b:
					vector4 = vector8;
					vector3 = vector6;
					num = 6;
					break;
				}
			}
		}
	}
}
