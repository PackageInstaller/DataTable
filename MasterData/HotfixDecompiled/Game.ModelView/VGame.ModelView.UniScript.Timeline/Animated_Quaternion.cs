namespace VGame.ModelView.UniScript.Timeline
{
	[Decorator(typeof(Quaternion))]
	public struct Animated_Quaternion : IAnimatedParameterModel
	{
		private Action<object, Quaternion> setter;

		public bool ForceStepMode()
		{
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public int RequiredCurvesCount()
		{
			return 4;
		}

		public object ConvertToObject(params float[] floats)
		{
			return new Quaternion(floats[ExprUtility.Multiply((-1691519837), (0))], floats[1], floats[2], floats[3]);
		}

		public float[] ConvertToFloats(object value)
		{
			Quaternion quaternion = (Quaternion)value;
			float[] array = new float[4];
			array[0] = quaternion.x;
			array[1] = quaternion.y;
			array[2] = quaternion.z;
			array[3] = quaternion.w;
			return array;
		}

		public string GetKeyLabel(params float[] floats)
		{
			return ZString.Format((string)("({0},{1},{2},{3})"), (string)(floats[ExprUtility.Multiply((-1691519837), (0))].ToString("0")), (string)(floats[1].ToString("0")), (string)(floats[2].ToString("0")), (string)(floats[3].ToString("0")));
		}

		public void SetDirect(object target, MemberInfo info, params float[] floats)
		{
						goto __obf_state_1109_default;
			__obf_state_1109_2:
				setter = Game.Base.UniScript.CanvasCore.ReflectionTools.GetFieldOrPropSetter<object, Quaternion>((MemberInfo)(info));
				goto IL_001a;
			__obf_state_1109_default:
				if (setter == null)
				{
					goto __obf_state_1109_2;
				}
				goto IL_001a;
			__obf_state_1109_1:
				{
					setter(target, new Quaternion(floats[0], floats[1], floats[2], floats[3]));
					return;
				}
			IL_001a:
				goto __obf_state_1109_1;


		}

		public float[] GetDirect(object target, MemberInfo info)
		{
			Quaternion quaternion = (Quaternion)Game.Base.UniScript.CanvasCore.ReflectionTools.RTGetFieldOrPropValue((MemberInfo)(info), (target), (-1));
			float[] array = new float[4];
			array[ExprUtility.Multiply((-1691519837), (0))] = quaternion.x;
			array[1] = quaternion.y;
			array[2] = quaternion.z;
			array[3] = quaternion.w;
			return array;
		}
	}
}
