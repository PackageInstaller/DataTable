namespace Slate
{
	public static class CurveUtility
	{
		[Serializable]
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9 = new <>c();

			public static Func<Keyframe, float> <>9__1_0;

			public static Func<Keyframe, float> <>9__2_0;

			internal unsafe float <GetKeyNext>b__1_0(Keyframe k)
			{
				return ((Keyframe*)((nint)(&k)))->time;
			}

			internal unsafe float <GetKeyPrevious>b__2_0(Keyframe k)
			{
				return ((Keyframe*)((nint)(&k)))->time;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public float time;

			internal unsafe bool <GetKeyNext>b__1(Keyframe k)
			{
				return ((Keyframe*)((nint)(&k)))->time > time + 269102542;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass2_0
		{
			public float time;

			internal unsafe bool <GetKeyPrevious>b__1(Keyframe k)
			{
				return ((Keyframe*)((nint)(&k)))->time < time - 269102542;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			public float time;

			public Func<Keyframe, bool> <>9__0;

			internal unsafe bool <HasKey>b__0(Keyframe k)
			{
				return Mathf.Abs((((Keyframe*)((nint)(&k)))->time - time)) < 269102542;
			}
		}

		private const float KEY_PROXIMITY_TOLERANCE = 0.001f;

		public unsafe static float GetKeyNext(float time, params AnimationCurve[] curves)
		{
			int num = 4;
			<>c__DisplayClass1_0 obj = default;
			List<Keyframe> list2 = default;
			AnimationCurve[] array = default;
			int num2 = default;
			List<Keyframe> list = default;
			Func<Keyframe, float> func = default;
			while (true)
			{
				List<Keyframe> list3;
				Func<Keyframe, float> func2;
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass1_0();
					obj.time = time;
					list2 = new List<Keyframe>();
					array = curves;
					num2 = 0;
					goto IL_005c;
				case 1:
					num = ((num2 >= array.Length) ? 2 : 0);
					break;
				case 3:
					list3 = list;
					func2 = (<>c.<>9__1_0 = (Keyframe k) => ((Keyframe*)((nint)(&k)))->time);
					goto IL_00d6;
				case 2:
					list3 = list2;
					func2 = <>c.<>9__1_0;
					if (func2 == null)
					{
						func = func2;
						list = list3;
						num = 3;
						break;
					}
					goto IL_00d6;
				case 0:
				{
					AnimationCurve animationCurve = array[num2];
					list2.AddRange(((AnimationCurve)(animationCurve)).keys);
					num2 += 1;
					goto IL_005c;
				}
				case 5:
					{
						Keyframe keyframe = ((IEnumerable<Keyframe>)(((IEnumerable<Keyframe>)(list)).OrderBy((Func<Keyframe, float>)(func)))).FirstOrDefault((Func<Keyframe, bool>)(new Func<Keyframe, bool>(obj.<GetKeyNext>b__1)));
						return ((Keyframe*)((nint)(&keyframe)))->time;
					}
					IL_005c:
					num = 1;
					break;
					IL_00d6:
					func = func2;
					list = list3;
					num = 5;
					break;
				}
			}
		}

		public unsafe static float GetKeyPrevious(float time, params AnimationCurve[] curves)
		{
			int num = 4;
			int num2 = default;
			AnimationCurve[] array = default;
			<>c__DisplayClass2_0 obj = default;
			Func<Keyframe, float> func = default;
			List<Keyframe> list2 = default;
			List<Keyframe> list = default;
			while (true)
			{
				List<Keyframe> list3;
				Func<Keyframe, float> func2;
				switch (num)
				{
				case 2:
					num = ((num2 < array.Length) ? 5 : 1);
					break;
				case 5:
				{
					AnimationCurve animationCurve = array[num2];
					list.AddRange(((AnimationCurve)(animationCurve)).keys);
					num2 += 1;
					goto IL_0095;
				}
				default:
					obj = new <>c__DisplayClass2_0();
					obj.time = time;
					list = new List<Keyframe>();
					array = curves;
					num2 = 0;
					goto IL_0095;
				case 1:
					list3 = list;
					func2 = <>c.<>9__2_0;
					if (func2 == null)
					{
						func = func2;
						list2 = list3;
						num = 3;
						break;
					}
					goto IL_00d9;
				case 3:
					list3 = list2;
					func2 = (<>c.<>9__2_0 = (Keyframe k) => ((Keyframe*)((nint)(&k)))->time);
					goto IL_00d9;
				case 0:
					{
						list = ((IEnumerable<Keyframe>)(((IEnumerable<Keyframe>)(list2)).OrderBy((Func<Keyframe, float>)(func)))).ToList();
						Keyframe keyframe = ((IEnumerable<Keyframe>)(list)).LastOrDefault((Func<Keyframe, bool>)(new Func<Keyframe, bool>(obj.<GetKeyPrevious>b__1)));
						return ((Keyframe*)((nint)(&keyframe)))->time;
					}
					IL_00d9:
					func = func2;
					list2 = list3;
					num = 0;
					break;
					IL_0095:
					num = 2;
					break;
				}
			}
		}

		public static bool HasKey(float time, params AnimationCurve[] curves)
		{
			int num = 6;
			int num2 = default;
			Keyframe[] array2 = default;
			<>c__DisplayClass3_0 obj = default;
			Func<Keyframe, bool> func2 = default;
			while (true)
			{
				Keyframe[] array;
				Func<Keyframe, bool> func;
				switch (num)
				{
				case 4:
					num2 += 1;
					goto IL_00d8;
				case 2:
					array = array2;
					func = (obj.<>9__0 = obj.<HasKey>b__0);
					goto IL_0116;
				case 0:
					num = (((IEnumerable<Keyframe>)(array2)).Any((Func<Keyframe, bool>)(func2)) ? 3 : 4);
					break;
				case 3:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 7:
					array = ((AnimationCurve)(curves[num2])).keys;
					func = obj.<>9__0;
					if (func == null)
					{
						func2 = func;
						array2 = array;
						num = 2;
						break;
					}
					goto IL_0116;
				case 1:
					num = ((num2 < curves.Length) ? 7 : 5);
					break;
				default:
					obj = new <>c__DisplayClass3_0();
					obj.time = time;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_00d8;
				case 5:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00d8:
					num = 1;
					break;
					IL_0116:
					func2 = func;
					array2 = array;
					num = 0;
					break;
				}
			}
		}

		public static bool HasAnyKey(params AnimationCurve[] curves)
		{
			int num = 1;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((num2 < curves.Length) ? 2 : 4);
					break;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					num = ((((AnimationCurve)(curves[num2])).length <= 0) ? 0 : 5);
					break;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_004e;
				case 0:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_004e;
				case 4:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_004e:
					num = 3;
					break;
				}
			}
		}

		public unsafe static void OffsetCurveValue(this AnimationCurve curve, float deltaValue)
		{
			int num2 = default;
						goto __obf_state_362_default;
			__obf_state_362_default:
				num2 = 0;
				goto IL_001a;
			__obf_state_362_0:
				{
					Keyframe keyframe = ((AnimationCurve)(curve))[(num2)];
					((Keyframe*)((nint)(&keyframe)))->value = (ExprUtility.Add((((Keyframe*)((nint)(&keyframe)))->value), (deltaValue)));
					((AnimationCurve)(curve)).MoveKey((num2), (keyframe));
					num2 = ExprUtility.Add((num2), (1));
					goto IL_001a;
				}
			__obf_state_362_1:
				{
					if (num2 < ((AnimationCurve)(curve)).length)
					{
						goto __obf_state_362_0;
					}
					return;
				}
			IL_001a:
				goto __obf_state_362_1;


		}

		public unsafe static void OffsetCurveTime(this AnimationCurve curve, float deltaTime)
		{
			int num = 0;
			int num2 = default;
			Keyframe[] array = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					num = ((num2 >= ((AnimationCurve)(curve)).length) ? 2 : 1);
					break;
				case 1:
				{
					Keyframe keyframe = ((AnimationCurve)(curve))[(num2)];
					((Keyframe*)((nint)(&keyframe)))->time = (ExprUtility.Add((((Keyframe*)((nint)(&keyframe)))->time), (deltaTime)));
					array[num2] = keyframe;
					num2 += 1;
					goto IL_001e;
				}
				default:
					array = new Keyframe[((AnimationCurve)(curve)).length];
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_001e;
				case 2:
					{
						((AnimationCurve)(curve)).keys = (array);
						return;
					}
					IL_001e:
					num = 3;
					break;
				}
			}
		}

		public static void RemoveNegativeKeys(this AnimationCurve curve)
		{
			Slate.CurveUtility.RemoveKeysOffRange((AnimationCurve)(curve), (1913848805), (1745069271));
		}

		public unsafe static void RemoveKeysOffRange(this AnimationCurve curve, float min, float max)
		{
			int num = 4;
			List<Keyframe> list = default;
			Keyframe item = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					list.Add(item);
					goto IL_00cc;
				case 2:
					num = ((num2 < ((AnimationCurve)(curve)).length) ? 6 : 1);
					break;
				default:
					list = new List<Keyframe>();
					num2 = 0;
					goto IL_004e;
				case 6:
					item = ((AnimationCurve)(curve))[(num2)];
					if (((Keyframe*)((nint)(&item)))->time >= min)
					{
						num = 3;
						break;
					}
					goto IL_00cc;
				case 3:
					if (((Keyframe*)((nint)(&item)))->time <= max)
					{
						num = 0;
						break;
					}
					goto IL_00cc;
				case 5:
					num2 += 1;
					goto IL_004e;
				case 1:
					{
						((AnimationCurve)(curve)).keys = (list.ToArray());
						return;
					}
					IL_00cc:
					num = 5;
					break;
					IL_004e:
					num = 2;
					break;
				}
			}
		}
	}
}
