public class LightProbeRuntime : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <Start>d__2 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int <>1__state;

		private object <>2__current;

		public LightProbeRuntime <>4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return <>2__current;
			}
		}

		[DebuggerHidden]
		public <Start>d__2(int <>1__state)
		{
			this.<>1__state = <>1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private unsafe bool MoveNext()
		{
			int num = 18;
			int num3 = default;
			int num4 = default;
			SphericalHarmonicsL2[] array = default;
			int num5 = default;
			Light light = default;
			int num7 = default;
			Light[] lights = default;
			LightProbeRuntime lightProbeRuntime = default;
			Vector3[] array2 = default;
			int num8 = default;
			int num6 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 11:
					num = ((num3 < num4) ? 5 : 0);
					break;
				case 4:
					((SphericalHarmonicsL2*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref array[num5])))->AddDirectionalLight((-(((Transform)(((UnityEngine.Component)(light)).transform)).forward)), (((Light)(light)).color), (((Light)(light)).intensity));
					num5 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_03e7;
				case 17:
					num = ((num7 >= lights.Length) ? 3 : 13);
					break;
				case 14:
					((LightProbeRuntime)(lightProbeRuntime)).SHAddPointLight((array2[num8]), (((Transform)(((UnityEngine.Component)(light)).transform)).position), (((Light)(light)).range), (((Light)(light)).color), (((Light)(light)).intensity), ref array[num8]);
					num8 += 1;
					goto IL_03db;
				case 16:
					<>1__state = -1;
					<>2__current = null;
					<>1__state = 1;
					return (byte)(1) != 0;
				case 19:
					((SphericalHarmonicsL2*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref array[num6])))->AddAmbientLight((lightProbeRuntime.m_Ambient));
					num6 += 1;
					goto IL_0248;
				case 20:
					num = ((num6 >= num4) ? 1 : 19);
					break;
				case 2:
					if (num8 >= num4)
					{
						goto IL_00ea;
					}
					num = 14;
					break;
				case 7:
					num5 = 0;
					goto IL_03e7;
				case 15:
					return (byte)(0) != 0;
				case 9:
					num8 = 0;
					goto IL_03db;
				case 1:
					lights = lightProbeRuntime.m_Lights;
					num7 = 0;
					goto IL_006b;
				case 6:
					num7 = ExprUtility.Add((num7), (1));
					goto IL_006b;
				case 10:
					num = ((num2 != (1)) ? 15 : 8);
					break;
				case 21:
					if (((Light)(light)).type == (LightType)2)
					{
						num = 9;
						break;
					}
					goto IL_00ea;
				case 5:
					((SphericalHarmonicsL2*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref array[num3])))->Clear();
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_045f;
				case 8:
					<>1__state = -1;
					lightProbeRuntime.m_Lights = UnityEngine.Object.FindObjectsOfType<Light>();
					array = ((LightProbes)(LightmapSettings.lightProbes)).bakedProbes;
					array2 = ((LightProbes)(LightmapSettings.lightProbes)).positions;
					num4 = ((LightProbes)(LightmapSettings.lightProbes)).count;
					num3 = 0;
					goto IL_045f;
				case 0:
					num6 = 0;
					goto IL_0248;
				case 13:
					light = lights[num7];
					num = ((((Light)(light)).type == (LightType)(1)) ? 7 : 21);
					break;
				case 12:
					if (num5 >= num4)
					{
						goto IL_00ea;
					}
					num = 4;
					break;
				default:
					num2 = <>1__state;
					lightProbeRuntime = <>4__this;
					num = ((num2 != 0) ? 10 : 16);
					break;
				case 3:
					{
						((LightProbes)(LightmapSettings.lightProbes)).bakedProbes = (array);
						return (byte)(0) != 0;
					}
					IL_0248:
					num = 20;
					break;
					IL_045f:
					num = 11;
					break;
					IL_03db:
					num = 2;
					break;
					IL_006b:
					num = 17;
					break;
					IL_00ea:
					num = 6;
					break;
					IL_03e7:
					num = 12;
					break;
				}
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	public Color m_Ambient;

	private Light[] m_Lights;

	[IteratorStateMachine(typeof(<Start>d__2))]
	private IEnumerator Start()
	{
		return new <Start>d__2(ExprUtility.Multiply((-1691519837), (0)))
		{
			<>4__this = this
		};
	}

	private unsafe void SHAddPointLight(Vector3 probePosition, Vector3 position, float range, Color color, float intensity, ref SphericalHarmonicsL2 sh)
	{
		Vector3 vector = (position) - (probePosition);
		float num = ExprUtility.Divide((1908845755), (339610674 * ((Vector3*)((nint)(&vector)))->sqrMagnitude / ExprUtility.Multiply((range), (range))));
		((SphericalHarmonicsL2*)((nint)System.Runtime.CompilerServices.Unsafe.AsPointer(ref sh)))->AddDirectionalLight((((Vector3*)((nint)(&vector)))->normalized), (color), (intensity * num));
	}
}
