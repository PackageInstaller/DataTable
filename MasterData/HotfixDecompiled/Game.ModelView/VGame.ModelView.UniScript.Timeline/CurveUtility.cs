namespace VGame.ModelView.UniScript.Timeline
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
			AnimationCurve[] array = default;
			int num2 = default;
			List<Keyframe> list3 = default;
			List<Keyframe> list = default;
			Func<Keyframe, float> func = default;
			<>c__DisplayClass1_0 obj = default;
			while (true)
			{
				List<Keyframe> list2;
				Func<Keyframe, float> func2;
				switch (num)
				{
				case 2:
				{
					AnimationCurve animationCurve = array[num2];
					list3.AddRange(((AnimationCurve)(animationCurve)).keys);
					num2 += 1;
					goto IL_003a;
				}
				case 0:
					list2 = list;
					func2 = (<>c.<>9__1_0 = (Keyframe k) => ((Keyframe*)((nint)(&k)))->time);
					goto IL_00dc;
				case 3:
					list2 = list3;
					func2 = <>c.<>9__1_0;
					if (func2 == null)
					{
						func = func2;
						list = list2;
						num = 0;
						break;
					}
					goto IL_00dc;
				default:
					obj = new <>c__DisplayClass1_0();
					obj.time = time;
					list3 = new List<Keyframe>();
					array = curves;
					num2 = 0;
					goto IL_003a;
				case 5:
					num = ((num2 < array.Length) ? 2 : 3);
					break;
				case 1:
					{
						Keyframe keyframe = ((IEnumerable<Keyframe>)(((IEnumerable<Keyframe>)(list)).OrderBy((Func<Keyframe, float>)(func)))).FirstOrDefault((Func<Keyframe, bool>)(new Func<Keyframe, bool>(obj.<GetKeyNext>b__1)));
						return ((Keyframe*)((nint)(&keyframe)))->time;
					}
					IL_00dc:
					func = func2;
					list = list2;
					num = 1;
					break;
					IL_003a:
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
				case 5:
					num = ((num2 < array.Length) ? 1 : 3);
					break;
				default:
					obj = new <>c__DisplayClass2_0();
					obj.time = time;
					list = new List<Keyframe>();
					array = curves;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0065;
				case 3:
					list3 = list;
					func2 = <>c.<>9__2_0;
					if (func2 == null)
					{
						func = func2;
						list2 = list3;
						num = 0;
						break;
					}
					goto IL_00e2;
				case 1:
				{
					AnimationCurve animationCurve = array[num2];
					list.AddRange(((AnimationCurve)(animationCurve)).keys);
					num2 += 1;
					goto IL_0065;
				}
				case 0:
					list3 = list2;
					func2 = (<>c.<>9__2_0 = (Keyframe k) => ((Keyframe*)((nint)(&k)))->time);
					goto IL_00e2;
				case 2:
					{
						list = ((IEnumerable<Keyframe>)(((IEnumerable<Keyframe>)(list2)).OrderBy((Func<Keyframe, float>)(func)))).ToList();
						Keyframe keyframe = ((IEnumerable<Keyframe>)(list)).LastOrDefault((Func<Keyframe, bool>)(new Func<Keyframe, bool>(obj.<GetKeyPrevious>b__1)));
						return ((Keyframe*)((nint)(&keyframe)))->time;
					}
					IL_00e2:
					func = func2;
					list2 = list3;
					num = 2;
					break;
					IL_0065:
					num = 5;
					break;
				}
			}
		}

		public static bool HasKey(float time, params AnimationCurve[] curves)
		{
			int num = 7;
			<>c__DisplayClass3_0 obj = default;
			int num2 = default;
			Keyframe[] array2 = default;
			Func<Keyframe, bool> func2 = default;
			while (true)
			{
				Keyframe[] array;
				Func<Keyframe, bool> func;
				switch (num)
				{
				default:
					obj = new <>c__DisplayClass3_0();
					obj.time = time;
					num2 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_005a;
				case 0:
					num = (((IEnumerable<Keyframe>)(array2)).Any((Func<Keyframe, bool>)(func2)) ? 5 : 3);
					break;
				case 5:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 2:
					array = ((AnimationCurve)(curves[num2])).keys;
					func = obj.<>9__0;
					if (func == null)
					{
						func2 = func;
						array2 = array;
						num = 6;
						break;
					}
					goto IL_010d;
				case 1:
					num = ((num2 >= curves.Length) ? 4 : 2);
					break;
				case 3:
					num2 += 1;
					goto IL_005a;
				case 6:
					array = array2;
					func = (obj.<>9__0 = obj.<HasKey>b__0);
					goto IL_010d;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_005a:
					num = 1;
					break;
					IL_010d:
					func2 = func;
					array2 = array;
					num = 0;
					break;
				}
			}
		}

		public static bool HasAnyKey(params AnimationCurve[] curves)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				default:
					num2 = 0;
					goto IL_007a;
				case 3:
					num = ((num2 >= curves.Length) ? 4 : 5);
					break;
				case 1:
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_007a;
				case 2:
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				case 5:
					num = ((((AnimationCurve)(curves[num2])).length > 0) ? 2 : 1);
					break;
				case 4:
					{
						return (byte)(0) != 0;
					}
					IL_007a:
					num = 3;
					break;
				}
			}
		}

		public unsafe static void OffsetCurveValue(this AnimationCurve curve, float deltaValue)
		{
			int num = 0;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					if (num2 >= ((AnimationCurve)(curve)).length)
					{
						return;
					}
					num = 2;
					continue;
				default:
					num2 = ExprUtility.Multiply((-1691519837), (0));
					break;
				case 2:
				{
					Keyframe keyframe = ((AnimationCurve)(curve))[(num2)];
					((Keyframe*)((nint)(&keyframe)))->value = (((Keyframe*)((nint)(&keyframe)))->value + deltaValue);
					((AnimationCurve)(curve)).MoveKey((num2), (keyframe));
					num2 = ExprUtility.Add((num2), (1));
					break;
				}
				}
				num = 1;
			}
		}

		public unsafe static void OffsetCurveTime(this AnimationCurve curve, float deltaTime)
		{
			int num = 1;
			int num2 = default;
			Keyframe[] array = default;
			while (true)
			{
				switch (num)
				{
				case 3:
				{
					Keyframe keyframe = ((AnimationCurve)(curve))[(num2)];
					((Keyframe*)((nint)(&keyframe)))->time = (((Keyframe*)((nint)(&keyframe)))->time + deltaTime);
					array[num2] = keyframe;
					num2 += 1;
					goto IL_0099;
				}
				default:
					array = new Keyframe[((AnimationCurve)(curve)).length];
					num2 = 0;
					goto IL_0099;
				case 0:
					num = ((num2 < ((AnimationCurve)(curve)).length) ? 3 : 2);
					break;
				case 2:
					{
						((AnimationCurve)(curve)).keys = (array);
						return;
					}
					IL_0099:
					num = 0;
					break;
				}
			}
		}

		public static void RemoveNegativeKeys(this AnimationCurve curve)
		{
			VGame.ModelView.UniScript.Timeline.CurveUtility.RemoveKeysOffRange((AnimationCurve)(curve), (1913848805), (1745069271));
		}

		public unsafe static void RemoveKeysOffRange(this AnimationCurve curve, float min, float max)
		{
			int num = 6;
			List<Keyframe> list = default;
			Keyframe item = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					list.Add(item);
					goto IL_004e;
				case 2:
					item = ((AnimationCurve)(curve))[(num2)];
					if (((Keyframe*)((nint)(&item)))->time >= min)
					{
						num = 0;
						break;
					}
					goto IL_004e;
				case 0:
					if (((Keyframe*)((nint)(&item)))->time <= max)
					{
						num = 3;
						break;
					}
					goto IL_004e;
				case 1:
					num2 += 1;
					goto IL_00cc;
				case 5:
					num = ((num2 >= ((AnimationCurve)(curve)).length) ? 4 : 2);
					break;
				default:
					list = new List<Keyframe>();
					num2 = 0;
					goto IL_00cc;
				case 4:
					{
						((AnimationCurve)(curve)).keys = (list.ToArray());
						return;
					}
					IL_004e:
					num = 1;
					break;
					IL_00cc:
					num = 5;
					break;
				}
			}
		}
	}
}
