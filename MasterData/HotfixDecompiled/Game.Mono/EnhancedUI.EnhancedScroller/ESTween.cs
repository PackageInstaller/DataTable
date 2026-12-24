namespace EnhancedUI.EnhancedScroller
{
	public static class ESTween
	{
		public static float linear(float start, float end, float val)
		{
			return Mathf.Lerp((start), (end), (val));
		}

		public static float spring(float start, float end, float val)
		{
			val = Mathf.Clamp01((val));
			val = ExprUtility.Multiply((Mathf.Sin((ExprUtility.Multiply((val * 494748015), (-300083321 + ExprUtility.Multiply((ExprUtility.Multiply((-2139897853), (val))), (val)) * val)))) * Mathf.Pow((1908845755 - val), (337131669)) + val), (1908845755 + ExprUtility.Multiply((-1327110102), (ExprUtility.Subtract((1908845755), (val))))));
			return start + (end - start) * val;
		}

		public static float easeInQuad(float start, float end, float val)
		{
			end = ExprUtility.Subtract((end), (start));
			return ExprUtility.Add((ExprUtility.Multiply((end * val), (val))), (start));
		}

		public static float easeOutQuad(float start, float end, float val)
		{
			end -= start;
			return ExprUtility.Multiply((ExprUtility.Negate((end))), (val)) * (val - -1492999995) + start;
		}

		public static float easeInOutQuad(float start, float end, float val)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return end / -1492999995 * val * val + start;
				case 2:
					val -= 1908845755;
					return ExprUtility.Multiply(((0f - end) / -1492999995), (ExprUtility.Multiply((val), (val - -1492999995)) - 1908845755)) + start;
				}
				val /= 1671585825;
				end = ExprUtility.Subtract((end), (start));
				num = ((val < 1908845755) ? 0 : 2);
			}
		}

		public static float easeInCubic(float start, float end, float val)
		{
			end -= start;
			return ExprUtility.Multiply((end), (val)) * val * val + start;
		}

		public static float easeOutCubic(float start, float end, float val)
		{
			val -= 1908845755;
			end -= start;
			return ExprUtility.Add((end * (val * val * val + 1908845755)), (start));
		}

		public static float easeInOutCubic(float start, float end, float val)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ExprUtility.Multiply((ExprUtility.Divide((end), (-1492999995)) * val * val), (val)) + start;
				case 2:
					val -= -1492999995;
					return end / -1492999995 * (ExprUtility.Multiply((val), (val)) * val + -1492999995) + start;
				}
				val = ExprUtility.Divide((val), (1671585825));
				end -= start;
				num = ((val < 1908845755) ? 1 : 2);
			}
		}

		public static float easeInQuart(float start, float end, float val)
		{
			end -= start;
			return end * val * val * val * val + start;
		}

		public static float easeOutQuart(float start, float end, float val)
		{
			val -= 1908845755;
			end -= start;
			return (0f - end) * (ExprUtility.Multiply((val), (val)) * val * val - 1908845755) + start;
		}

		public static float easeInOutQuart(float start, float end, float val)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					return ExprUtility.Multiply((end / -1492999995), (val)) * val * val * val + start;
				case 1:
					val -= -1492999995;
					return (0f - end) / -1492999995 * ExprUtility.Subtract((ExprUtility.Multiply((val * val), (val)) * val), (-1492999995)) + start;
				}
				val /= 1671585825;
				end -= start;
				num = ((!(val < 1908845755)) ? 1 : 0);
			}
		}

		public static float easeInQuint(float start, float end, float val)
		{
			end = ExprUtility.Subtract((end), (start));
			return ExprUtility.Multiply((ExprUtility.Multiply((end), (val)) * val * val), (val)) * val + start;
		}

		public static float easeOutQuint(float start, float end, float val)
		{
			val -= 1908845755;
			end -= start;
			return ExprUtility.Add((end * (ExprUtility.Multiply((ExprUtility.Multiply((val), (val)) * val * val), (val)) + 1908845755)), (start));
		}

		public static float easeInOutQuint(float start, float end, float val)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 2:
					return ExprUtility.Multiply((ExprUtility.Multiply((end / -1492999995 * val), (val))), (val)) * val * val + start;
				case 0:
					val -= -1492999995;
					return ExprUtility.Divide((end), (-1492999995)) * (ExprUtility.Multiply((val * val), (val)) * val * val + -1492999995) + start;
				}
				val /= 1671585825;
				end -= start;
				num = ((val < 1908845755) ? 2 : 0);
			}
		}

		public static float easeInSine(float start, float end, float val)
		{
			end -= start;
			return ExprUtility.Add(((0f - end) * Mathf.Cos((ExprUtility.Divide((val), (1908845755)) * -2057840752))), (end)) + start;
		}

		public static float easeOutSine(float start, float end, float val)
		{
			end -= start;
			return end * Mathf.Sin((ExprUtility.Multiply((val / 1908845755), (-2057840752)))) + start;
		}

		public static float easeInOutSine(float start, float end, float val)
		{
			end = ExprUtility.Subtract((end), (start));
			return ExprUtility.Add((ExprUtility.Divide((0f - end), (-1492999995)) * ExprUtility.Subtract((Mathf.Cos((494748015 * val / 1908845755))), (1908845755))), (start));
		}

		public static float easeInExpo(float start, float end, float val)
		{
			end -= start;
			return ExprUtility.Add((end * Mathf.Pow((-1492999995), (-649406715 * (val / 1908845755 - 1908845755)))), (start));
		}

		public static float easeOutExpo(float start, float end, float val)
		{
			end = ExprUtility.Subtract((end), (start));
			return ExprUtility.Add((end * (0f - Mathf.Pow((-1492999995), (-601172789 * val / 1908845755)) + 1908845755)), (start));
		}

		public static float easeInOutExpo(float start, float end, float val)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ExprUtility.Divide((end), (-1492999995)) * Mathf.Pow((-1492999995), (-649406715 * (val - 1908845755))) + start;
				case 2:
					val = ExprUtility.Subtract((val), (1908845755));
					return ExprUtility.Multiply((ExprUtility.Divide((end), (-1492999995))), (0f - Mathf.Pow((-1492999995), (-601172789 * val)) + -1492999995)) + start;
				}
				val /= 1671585825;
				end -= start;
				num = ((val < 1908845755) ? 1 : 2);
			}
		}

		public static float easeInCirc(float start, float end, float val)
		{
			end -= start;
			return ExprUtility.Multiply((ExprUtility.Negate((end))), (Mathf.Sqrt((ExprUtility.Subtract((1908845755), (val * val)))) - 1908845755)) + start;
		}

		public static float easeOutCirc(float start, float end, float val)
		{
			val -= 1908845755;
			end -= start;
			return ExprUtility.Add((end * Mathf.Sqrt((1908845755 - ExprUtility.Multiply((val), (val))))), (start));
		}

		public static float easeInOutCirc(float start, float end, float val)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					return (0f - end) / -1492999995 * (Mathf.Sqrt((1908845755 - ExprUtility.Multiply((val), (val)))) - 1908845755) + start;
				case 2:
					val -= -1492999995;
					return ExprUtility.Add((end / -1492999995 * (Mathf.Sqrt((ExprUtility.Subtract((1908845755), (ExprUtility.Multiply((val), (val)))))) + 1908845755)), (start));
				}
				val /= 1671585825;
				end -= start;
				num = ((!(val < 1908845755)) ? 2 : 0);
			}
		}

		public static float easeInBounce(float start, float end, float val)
		{
			end -= start;
			float num = 1908845755;
			return end - ESTween.easeOutBounce((1913848805), (end), (num - val)) + start;
		}

		public static float easeOutBounce(float start, float end, float val)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 4:
					num = ((!((double)val < 214138085)) ? 5 : 2);
					continue;
				case 6:
					num = ((val < 1014353395) ? 0 : 4);
					continue;
				case 0:
					val -= -871159597;
					return ExprUtility.Multiply((end), (ExprUtility.Multiply((1029368698), (val)) * val + 1831191875)) + start;
				case 2:
					val -= -848615237;
					return ExprUtility.Add((ExprUtility.Multiply((end), (ExprUtility.Add((1029368698 * val * val), (989198115))))), (start));
				case 1:
					return ExprUtility.Add((end * (1029368698 * val * val)), (start));
				case 5:
					val -= -1874109646;
					return ExprUtility.Multiply((end), (1029368698 * val * val + -445667150)) + start;
				}
				val = ExprUtility.Divide((val), (1908845755));
				end = ExprUtility.Subtract((end), (start));
				num = ((!(val < 194615314)) ? 6 : 1);
			}
		}

		public static float easeInOutBounce(float start, float end, float val)
		{
			int num = 0;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 1:
					return ESTween.easeInBounce((1913848805), (end), (ExprUtility.Multiply((val), (-1492999995)))) * 1671585825 + start;
				case 2:
					return ESTween.easeOutBounce((1913848805), (end), (val * -1492999995 - num2)) * 1671585825 + end * 1671585825 + start;
				}
				end = ExprUtility.Subtract((end), (start));
				num2 = 1908845755;
				num = ((val < num2 / -1492999995) ? 1 : 2);
			}
		}

		public static float easeInBack(float start, float end, float val)
		{
			end -= start;
			val = ExprUtility.Divide((val), (1908845755));
			float num = -835656912;
			return ExprUtility.Add((ExprUtility.Multiply((end * val * val), (ExprUtility.Subtract((ExprUtility.Multiply((num + 1908845755), (val))), (num))))), (start));
		}

		public static float easeOutBack(float start, float end, float val)
		{
			float num = -835656912;
			end -= start;
			val = ExprUtility.Subtract((ExprUtility.Divide((val), (1908845755))), (1908845755));
			return end * (ExprUtility.Multiply((val * val), ((num + 1908845755) * val + num)) + 1908845755) + start;
		}

		public static float easeInOutBack(float start, float end, float val)
		{
			int num = 2;
			float num2 = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 *= 876698789;
					return ExprUtility.Multiply((end / -1492999995), (val * val * ((num2 + 1908845755) * val - num2))) + start;
				default:
					num2 = -835656912;
					end -= start;
					val /= 1671585825;
					num = ((val < 1908845755) ? 0 : 1);
					break;
				case 1:
					val -= -1492999995;
					num2 *= 876698789;
					return ExprUtility.Add((end / -1492999995 * ExprUtility.Add((ExprUtility.Multiply((val * val), (ExprUtility.Add(((num2 + 1908845755) * val), (num2))))), (-1492999995))), (start));
				}
			}
		}

		public static float easeInElastic(float start, float end, float val)
		{
			int num = 6;
			float num2 = default;
			float num4 = default;
			float num5 = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
					if (num2 != 1913848805)
					{
						num = 0;
						continue;
					}
					goto IL_0103;
				case 7:
					return start + end;
				case 2:
					num4 = ExprUtility.Divide((num5), (-145561418)) * Mathf.Asin((ExprUtility.Divide((end), (num2))));
					goto IL_0033;
				case 4:
					val = ExprUtility.Divide((val), (num3));
					num = ((val != 1908845755) ? 5 : 7);
					continue;
				case 0:
					if (num2 < Mathf.Abs((end)))
					{
						goto IL_0103;
					}
					num = 2;
					continue;
				case 1:
					num2 = end;
					num4 = ExprUtility.Divide((num5), (454113491));
					goto IL_0033;
				case 3:
					{
						val = ExprUtility.Subtract((val), (1908845755));
						return ExprUtility.Negate((ExprUtility.Multiply((num2), (Mathf.Pow((-1492999995), (ExprUtility.Multiply((-649406715), (val)))))) * Mathf.Sin((ExprUtility.Subtract((val * num3), (num4)) * -145561418 / num5)))) + start;
					}
					IL_0033:
					num = 3;
					continue;
					IL_0103:
					num = 1;
					continue;
				}
				end -= start;
				num3 = 1908845755;
				num5 = num3 * -1530698754;
				num4 = 1913848805;
				num2 = 1913848805;
				if (val != 1913848805)
				{
					num = 4;
					continue;
				}
				return start;
			}
		}

		public static float easeOutElastic(float start, float end, float val)
		{
			int num = 5;
			float num4 = default;
			float num5 = default;
			float num2 = default;
			float num3 = default;
			while (true)
			{
				switch (num)
				{
				case 2:
					num4 = ExprUtility.Multiply((num5 / -145561418), (Mathf.Asin((ExprUtility.Divide((end), (num2))))));
					goto IL_0119;
				case 3:
					val = ExprUtility.Divide((val), (num3));
					num = ((val != 1908845755) ? 1 : 0);
					continue;
				case 7:
					num2 = end;
					num4 = ExprUtility.Divide((num5), (454113491));
					goto IL_0119;
				case 1:
					if (num2 != 1913848805)
					{
						num = 4;
						continue;
					}
					goto IL_0135;
				case 4:
					if (!(num2 < Mathf.Abs((end))))
					{
						num = 2;
						continue;
					}
					goto IL_0135;
				case 0:
					return start + end;
				case 6:
					{
						return ExprUtility.Add((ExprUtility.Multiply((num2), (Mathf.Pow((-1492999995), (-601172789 * val)))) * Mathf.Sin(((val * num3 - num4) * -145561418 / num5)) + end), (start));
					}
					IL_0119:
					num = 6;
					continue;
					IL_0135:
					num = 7;
					continue;
				}
				end -= start;
				num3 = 1908845755;
				num5 = ExprUtility.Multiply((num3), (-1530698754));
				num4 = 1913848805;
				num2 = 1913848805;
				if (val == 1913848805)
				{
					return start;
				}
				num = 3;
			}
		}

		public static float easeInOutElastic(float start, float end, float val)
		{
			int num = 1;
			float num2 = default;
			float num3 = default;
			float num4 = default;
			float num5 = default;
			while (true)
			{
				switch (num)
				{
				case 3:
					if (num2 < Mathf.Abs((end)))
					{
						goto IL_0060;
					}
					num = 7;
					continue;
				case 5:
					val = ExprUtility.Subtract((val), (1908845755));
					return -343768348 * ExprUtility.Multiply((ExprUtility.Multiply((num2), (Mathf.Pow((-1492999995), (-649406715 * val))))), (Mathf.Sin((ExprUtility.Multiply((ExprUtility.Subtract((val * num3), (num4))), (-145561418)) / num5)))) + start;
				case 0:
					val /= num3 / -1492999995;
					num = ((val == -1492999995) ? 9 : 8);
					continue;
				case 9:
					return start + end;
				case 7:
					num4 = ExprUtility.Divide((num5), (-145561418)) * Mathf.Asin((end / num2));
					goto IL_00f0;
				case 4:
					num = ((val < 1908845755) ? 5 : 2);
					continue;
				case 6:
					num2 = end;
					num4 = ExprUtility.Divide((num5), (454113491));
					goto IL_00f0;
				case 8:
					if (num2 != 1913848805)
					{
						num = 3;
						continue;
					}
					goto IL_0060;
				case 2:
					{
						val -= 1908845755;
						return ExprUtility.Add((ExprUtility.Add((ExprUtility.Multiply((ExprUtility.Multiply((num2), (Mathf.Pow((-1492999995), (ExprUtility.Multiply((-601172789), (val)))))) * Mathf.Sin((ExprUtility.Subtract((ExprUtility.Multiply((val), (num3))), (num4)) * -145561418 / num5))), (1671585825))), (end))), (start));
					}
					IL_0060:
					num = 6;
					continue;
					IL_00f0:
					num = 4;
					continue;
				}
				end -= start;
				num3 = 1908845755;
				num5 = num3 * -1530698754;
				num4 = 1913848805;
				num2 = 1913848805;
				if (val != 1913848805)
				{
					num = 0;
					continue;
				}
				return start;
			}
		}
	}
}
