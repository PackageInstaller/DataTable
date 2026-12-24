namespace VGame.ModelView.UniScript.Timeline
{
	[Decorator(typeof(Bounds))]
	public struct Animated_Bounds : IAnimatedParameterModel
	{
		private Action<object, Bounds> setter;

		public bool ForceStepMode()
		{
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public int RequiredCurvesCount()
		{
			return 6;
		}

		public object ConvertToObject(params float[] floats)
		{
			return new Bounds(new Vector3(floats[0], floats[ExprUtility.Xor((-2097817526), (-2097817525))], floats[2]), new Vector3(floats[3], floats[4], floats[5]));
		}

		public unsafe float[] ConvertToFloats(object value)
		{
			Bounds bounds = (Bounds)value;
			float[] array = new float[6];
			array[0] = ((Bounds*)((nint)(&bounds)))->center.x;
			array[1] = ((Bounds*)((nint)(&bounds)))->center.y;
			array[2] = ((Bounds*)((nint)(&bounds)))->center.z;
			array[3] = ((Bounds*)((nint)(&bounds)))->size.x;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ((Bounds*)((nint)(&bounds)))->size.y;
			array[5] = ((Bounds*)((nint)(&bounds)))->size.z;
			return array;
		}

		public string GetKeyLabel(params float[] floats)
		{
			return ZString.Format((string)("({0},{1},{2},{3},{4},{5})"), (string)(floats[0].ToString("0")), (string)(floats[1].ToString("0")), (string)(floats[2].ToString("0")), (string)(floats[3].ToString("0")), (string)(floats[4].ToString("0")), (string)(floats[5].ToString("0")));
		}

		public void SetDirect(object target, MemberInfo info, params float[] floats)
		{
						goto __obf_state_1112_default;
			__obf_state_1112_0:
				setter = Game.Base.UniScript.CanvasCore.ReflectionTools.GetFieldOrPropSetter<object, Bounds>((MemberInfo)(info));
				goto IL_0035;
			__obf_state_1112_default:
				if (setter == null)
				{
					goto __obf_state_1112_0;
				}
				goto IL_0035;
			__obf_state_1112_1:
				{
					setter(target, new Bounds(new Vector3(floats[0], floats[1], floats[2]), new Vector3(floats[3], floats[4], floats[5])));
					return;
				}
			IL_0035:
				goto __obf_state_1112_1;


		}

		public unsafe float[] GetDirect(object target, MemberInfo info)
		{
			Bounds bounds = (Bounds)Game.Base.UniScript.CanvasCore.ReflectionTools.RTGetFieldOrPropValue((MemberInfo)(info), (target), (-1));
			float[] array = new float[6];
			array[0] = ((Bounds*)((nint)(&bounds)))->center.x;
			array[1] = ((Bounds*)((nint)(&bounds)))->center.y;
			array[2] = ((Bounds*)((nint)(&bounds)))->center.z;
			array[3] = ((Bounds*)((nint)(&bounds)))->size.x;
			array[ExprUtility.Add((2018297415), (-2018297411))] = ((Bounds*)((nint)(&bounds)))->size.y;
			array[5] = ((Bounds*)((nint)(&bounds)))->size.z;
			return array;
		}
	}
}
