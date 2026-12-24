namespace Game.Base.UniScript.TL
{
	public static class IDirectableExtensions
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass14_0
		{
			public IDirectable directable;

			internal bool <GetPreviousSibling>b__0(IDirectable d)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0064;
				IL_0064:
				num = 1;
				goto IL_0008;
				IL_0008:
				while (true)
				{
					switch (num)
					{
					case 1:
						num = ((d == directable) ? 3 : 2);
						continue;
					case 2:
						return (((IDirectable)(d)).startTime) < (((IDirectable)(directable)).startTime);
					case 3:
						return (byte)(0) != 0;
					}
					break;
				}
				TraceRt.E0((327702566));
				goto IL_0064;
			}
		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass16_0
		{
			public IDirectable directable;

			internal bool <GetNextSibling>b__0(IDirectable d)
			{
				int num;
				if (TraceRt.On)
				{
					num = 0;
					goto IL_0008;
				}
				goto IL_0042;
				IL_0042:
				num = 2;
				goto IL_0008;
				IL_0008:
				while (true)
				{
					switch (num)
					{
					case 2:
						num = ((d == directable) ? 3 : 1);
						continue;
					case 1:
						return (((IDirectable)(d)).startTime) > (((IDirectable)(directable)).startTime);
					case 3:
						return (byte)(0) != 0;
					}
					break;
				}
				TraceRt.E0((437980669));
				goto IL_0042;
			}
		}

		public static FP GetLength(this IDirectable directable)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0020;
			IL_0020:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return (((IDirectable)(directable)).endTime) - (((IDirectable)(directable)).startTime);
			}
			TraceRt.E0((304377395));
			goto IL_0020;
		}

		public static FP RootTimeToLocalTime(this IDirectable directable)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_002f;
			IL_002f:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((IDirectable)(directable)).ToLocalTime((((IDirector)(((IDirectable)(directable)).root)).currentTime));
			}
			TraceRt.E0((160580445));
			goto IL_002f;
		}

		public static FP RootTimeToLocalTimeUnclamped(this IDirectable directable)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0041;
			IL_0041:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return ((IDirectable)(directable)).ToLocalTimeUnclamped((((IDirector)(((IDirectable)(directable)).root)).currentTime));
			}
			TraceRt.E0((ExprUtility.Multiply((2017573417), (-1541704154))));
			goto IL_0041;
		}

		public static bool IsRootTimeWithinClip(this IDirectable directable)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_000b;
			}
			goto IL_002b;
			IL_002b:
			num = 3;
			goto IL_000b;
			IL_000b:
			FP fP = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					fP = ((IDirector)(((IDirectable)(directable)).root)).currentTime;
					num = ((fP) >= (((IDirectable)(directable)).startTime) ? 0 : 1);
					continue;
				case 0:
					return (fP) <= (((IDirectable)(directable)).endTime);
				case 1:
					return (byte)(0) != 0;
				}
				break;
			}
			TraceRt.E0((427111487));
			goto IL_002b;
		}

		public static FP ToLocalTime(this IDirectable directable, FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0041;
			IL_0041:
			num = 1;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 1:
				return TSMath.Clamp(((time) - (((IDirectable)(directable)).startTime)), (FP.Zero), (((IDirectable)(directable)).GetLength()));
			}
			int num2 = 147616669;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num2), ((int)ExprUtility.Xor((serializedValue), (serializedValue >> 32))));
			goto IL_0041;
		}

		public static FP ToLocalTimeUnclamped(this IDirectable directable, FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_003e;
			IL_003e:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return (time) - (((IDirectable)(directable)).startTime);
			}
			int num2 = 145714868;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_003e;
		}

		public static bool IsTimeWithinClip(this IDirectable directable, FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_005f;
			IL_005f:
			num = 2;
			goto IL_0008;
			IL_0008:
			while (true)
			{
				switch (num)
				{
				case 1:
					if ((time) <= (((IDirectable)(directable)).endTime))
					{
						num = 4;
						continue;
					}
					goto IL_0035;
				case 2:
					if ((time) >= (((IDirectable)(directable)).startTime))
					{
						num = 1;
						continue;
					}
					goto IL_0035;
				case 4:
					return (time) > ((FP)(0));
				case 3:
					{
						return (byte)(0) != 0;
					}
					IL_0035:
					num = 3;
					continue;
				}
				break;
			}
			int num2 = 388360576;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_005f;
		}

		public static bool CanCrossBlend(this IDirectable directable, IDirectable other)
		{
			return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
		}

		public static bool CanBlendIn(this IDirectable directable)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_0008;
			}
			goto IL_0028;
			IL_0028:
			num = 3;
			goto IL_0008;
			IL_0008:
			PropertyInfo property = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return property.DeclaringType != typeof(ActionClip);
				case 1:
					if ((((IDirectable)(directable)).blendIn) != ((FP)(-1)))
					{
						num = 2;
						continue;
					}
					goto IL_0068;
				case 3:
					property = directable.GetType().GetProperty("blendIn", (BindingFlags)(20));
					if (property != null)
					{
						num = 0;
						continue;
					}
					goto IL_0068;
				case 0:
					if (property.CanWrite)
					{
						num = 1;
						continue;
					}
					goto IL_0068;
				case 4:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_0068:
					num = 4;
					continue;
				}
				break;
			}
			TraceRt.E0((310787009));
			goto IL_0028;
		}

		public static bool CanBlendOut(this IDirectable directable)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_00e7;
			IL_00e7:
			num = 4;
			goto IL_000b;
			IL_000b:
			PropertyInfo property = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					if ((((IDirectable)(directable)).blendOut) != ((FP)(-1)))
					{
						num = 0;
						continue;
					}
					goto IL_00be;
				case 0:
					return property.DeclaringType != typeof(ActionClip);
				case 4:
					property = directable.GetType().GetProperty("blendOut", (BindingFlags)(20));
					if (property != null)
					{
						num = 1;
						continue;
					}
					goto IL_00be;
				case 1:
					if (property.CanWrite)
					{
						num = 2;
						continue;
					}
					goto IL_00be;
				case 5:
					{
						return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
					}
					IL_00be:
					num = 5;
					continue;
				}
				break;
			}
			TraceRt.E0((448482772));
			goto IL_00e7;
		}

		public static bool CanScale(this IDirectable directable)
		{
			PropertyInfo property = default;
						goto __obf_state_11_default;
			__obf_state_11_3:
				if (property.CanWrite)
				{
					goto __obf_state_11_1;
				}
				goto IL_0068;
			__obf_state_11_default:
				property = directable.GetType().GetProperty("length", (BindingFlags)ExprUtility.Multiply((-875938825), (1760768908)));
				if (property != null)
				{
					goto __obf_state_11_3;
				}
				goto IL_0068;
			__obf_state_11_1:
				return property.DeclaringType != typeof(ActionClip);
			__obf_state_11_0:
				{
					return (byte)(0) != 0;
				}
			IL_0068:
				goto __obf_state_11_0;


		}

		public static bool WithinBufferTriggerRange(this IDirectable directable, FP time, FP previousTime, bool bypass = false)
		{
			int num;
			if (TraceRt.On)
			{
				num = 3;
				goto IL_000b;
			}
			goto IL_0040;
			IL_0040:
			num = 0;
			goto IL_000b;
			IL_000b:
			while (true)
			{
				switch (num)
				{
				case 2:
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((!((IDirector)(((IDirectable)(directable)).root)).isReSampleFrame) ? 1 : 2);
					continue;
				case 1:
					return ((time) - (previousTime)) <= (((FP)(1657413863)) * (((IDirector)(((IDirectable)(directable)).root)).playbackSpeed)) | bypass;
				}
				break;
			}
			int num2 = 31560822;
			long serializedValue = time._serializedValue;
			int num3 = (int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)));
			long serializedValue2 = previousTime._serializedValue;
			TraceRt.E3((num2), (num3), ((int)(serializedValue2 ^ (serializedValue2 >> 32))), (bypass ? 1 : 0));
			goto IL_0040;
		}

		public static IDirectable FindChild(this IDirectable directable, int id)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_001c;
			IL_001c:
			num = 0;
			goto IL_0008;
			IL_0008:
			IDirectable current = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (((IDirectable)(directable)).children != null)
					{
						goto IL_0060;
					}
					return null;
				case 1:
				{
					using (IEnumerator<IDirectable> enumerator = ((IDirectable)(directable)).children.GetEnumerator())
					{
						while (true)
						{
							IL_00d4:
							num = 1;
							while (true)
							{
								switch (num)
								{
								case 1:
									if (enumerator.MoveNext())
									{
										num = 2;
										continue;
									}
									goto end_IL_0089;
								case 0:
									return current;
								}
								current = enumerator.Current;
								if (((IDirectable)(current)).ID == id)
								{
									num = 0;
									continue;
								}
								goto IL_00d4;
								continue;
								end_IL_0089:
								break;
							}
							break;
						}
					}
					return null;
				}
				}
				break;
				IL_0060:
				num = 1;
			}
			TraceRt.E1((ExprUtility.Add((-240783035), (630859917))), (id));
			goto IL_001c;
		}

		public static T GetPreviousSibling<T>(this IDirectable directable) where T : IDirectable
		{
			if (TraceRt.On)
			{
				TraceRt.E0((77294769));
			}
			return (T)((IDirectable)(directable)).GetPreviousSibling();
		}

		public static IDirectable GetPreviousSibling(this IDirectable directable)
		{
			int num;
			if (TraceRt.On)
			{
				num = 0;
				goto IL_0008;
			}
			goto IL_0066;
			IL_0066:
			num = 1;
			goto IL_0008;
			IL_0008:
			<>c__DisplayClass14_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ((IEnumerable<IDirectable>)(((IDirectable)(((IDirectable)(obj.directable)).parent)).children)).LastOrDefault((Func<IDirectable, bool>)(new Func<IDirectable, bool>(obj.<GetPreviousSibling>b__0)));
				case 1:
					obj = new <>c__DisplayClass14_0();
					obj.directable = directable;
					if (((IDirectable)(obj.directable)).parent != null)
					{
						goto IL_002d;
					}
					return null;
				}
				break;
				IL_002d:
				num = 2;
			}
			TraceRt.E0((50374175));
			goto IL_0066;
		}

		public static T GetNextSibling<T>(this IDirectable directable) where T : IDirectable
		{
			if (TraceRt.On)
			{
				TraceRt.E0((11627433));
			}
			return (T)((IDirectable)(directable)).GetNextSibling();
		}

		public static IDirectable GetNextSibling(this IDirectable directable)
		{
			int num;
			if (TraceRt.On)
			{
				num = 2;
				goto IL_0008;
			}
			goto IL_0099;
			IL_0099:
			num = 1;
			goto IL_0008;
			IL_0008:
			<>c__DisplayClass16_0 obj = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ((IEnumerable<IDirectable>)(((IDirectable)(((IDirectable)(obj.directable)).parent)).children)).FirstOrDefault((Func<IDirectable, bool>)(new Func<IDirectable, bool>(obj.<GetNextSibling>b__0)));
				case 1:
					obj = new <>c__DisplayClass16_0();
					obj.directable = directable;
					if (((IDirectable)(obj.directable)).parent != null)
					{
						goto IL_0035;
					}
					return null;
				}
				break;
				IL_0035:
				num = 0;
			}
			TraceRt.E0((515623459));
			goto IL_0099;
		}

		public static T GetFirstParentOfType<T>(this IDirectable directable) where T : IDirectable
		{
			if (TraceRt.On)
			{
				TraceRt.E0((10499051));
			}
			for (IDirectable directable2 = ((IDirectable)(directable)).parent; directable2 != null; directable2 = ((IDirectable)(directable2)).parent)
			{
				if (directable2 is T)
				{
					return (T)directable2;
				}
			}
			return default;
		}

		public static FP GetWeight(this IDirectable directable)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((IDirectable)(directable)).GetWeight((((IDirectable)(directable)).RootTimeToLocalTime()));
			}
			TraceRt.E0((272396431));
			goto IL_0029;
		}

		public static FP GetWeight(this IDirectable directable, FP time)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_003e;
			IL_003e:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((IDirectable)(directable)).GetWeight((time), ((FP)(0)), ((FP)(ExprUtility.Multiply((-1691519837), (0)))));
			}
			int num2 = 510055456;
			long serializedValue = time._serializedValue;
			TraceRt.E1((num2), ((int)(serializedValue ^ (serializedValue >> 32))));
			goto IL_003e;
		}

		public static FP GetWeight(this IDirectable directable, FP time, FP blendInOut)
		{
			int num;
			if (TraceRt.On)
			{
				num = 1;
				goto IL_0008;
			}
			goto IL_0029;
			IL_0029:
			num = 0;
			goto IL_0008;
			IL_0008:
			switch (num)
			{
			case 0:
				return ((IDirectable)(directable)).GetWeight((time), (blendInOut), (blendInOut));
			}
			int num2 = 8073907;
			long serializedValue = time._serializedValue;
			int num3 = (int)ExprUtility.Xor((serializedValue), (ExprUtility.ShiftRight((serializedValue), (32))));
			long serializedValue2 = blendInOut._serializedValue;
			TraceRt.E2((num2), (num3), ((int)(serializedValue2 ^ (serializedValue2 >> 32))));
			goto IL_0029;
		}

		public static FP GetWeight(this IDirectable directable, FP time, FP blendIn, FP blendOut)
		{
			int num;
			if (TraceRt.On)
			{
				num = 5;
				goto IL_000b;
			}
			goto IL_0063;
			IL_0063:
			num = 6;
			goto IL_000b;
			IL_000b:
			int num5 = default;
			FP fP = default;
			int num2 = default;
			while (true)
			{
				int num3;
				int num4;
				switch (num)
				{
				case 7:
					return (FP)(num5);
				case 13:
					num3 = 1;
					goto IL_028c;
				case 6:
					fP = ((IDirectable)(directable)).GetLength();
					num = ((!(time) <= ((FP)(0))) ? 10 : 12);
					continue;
				case 12:
					num = ((!(blendIn) <= ((FP)(ExprUtility.Multiply((-1691519837), (0))))) ? 1 : 13);
					continue;
				case 15:
					return (FP)(num2);
				case 0:
					return (time) / (blendIn);
				case 9:
					num = ((!(time) < (blendIn)) ? 8 : 0);
					continue;
				case 11:
					num4 = 1;
					goto IL_0298;
				case 10:
					num = ((!(time) >= (fP)) ? 9 : 14);
					continue;
				case 1:
					num3 = 0;
					goto IL_028c;
				case 3:
					return ((fP) - (time)) / (blendOut);
				case 8:
					num = ((time) > ((fP) - (blendOut)) ? 3 : 4);
					continue;
				case 2:
					num4 = ExprUtility.Multiply((-1691519837), (0));
					goto IL_0298;
				case 14:
					num = ((blendOut) <= ((FP)(0)) ? 11 : 2);
					continue;
				case 4:
					{
						return (FP)(ExprUtility.Xor((-2097817526), (-2097817525)));
					}
					IL_028c:
					num2 = num3;
					num = 15;
					continue;
					IL_0298:
					num5 = num4;
					num = 7;
					continue;
				}
				break;
			}
			int num6 = 406528684;
			long serializedValue = time._serializedValue;
			int num7 = (int)(serializedValue ^ ExprUtility.ShiftRight((serializedValue), (32)));
			long serializedValue2 = blendIn._serializedValue;
			int num8 = (int)(serializedValue2 ^ (serializedValue2 >> 32));
			long serializedValue3 = blendOut._serializedValue;
			TraceRt.E3((num6), (num7), (num8), ((int)(serializedValue3 ^ (serializedValue3 >> 32))));
			goto IL_0063;
		}
	}
}
