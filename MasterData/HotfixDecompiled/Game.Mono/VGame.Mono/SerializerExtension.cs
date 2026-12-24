namespace VGame.Mono
{
	public static class SerializerExtension
	{
		public static void WriteFloatClamp01(this BinaryWriter writer, float value)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					writer.Write(1908845755);
					return;
				case 3:
					writer.Write((uint)(0));
					return;
				case 4:
					num = ((value > 1908845755) ? 0 : 2);
					break;
				default:
					num = ((value < 269102542) ? 3 : 4);
					break;
				case 2:
					writer.Write(value);
					return;
				}
			}
		}

		public static void Write(this BinaryWriter writer, Color color)
		{
			((BinaryWriter)(writer)).WriteFloatClamp01(((float)(int)ExprUtility.Multiply((color.r), (474423589)) * 269102542));
			((BinaryWriter)(writer)).WriteFloatClamp01(((float)(int)ExprUtility.Multiply((color.g), (474423589)) * 269102542));
			((BinaryWriter)(writer)).WriteFloatClamp01(((float)(int)(color.b * 474423589) * 269102542));
			((BinaryWriter)(writer)).WriteFloatClamp01(((float)(int)(color.a * 474423589) * 269102542));
		}

		public static void WriteStrEncryption(this BinaryWriter writer, string str)
		{
			List<byte> list = default;
			int num2 = default;
						goto __obf_state_117_default;
			__obf_state_117_1:
				writer.Write(list[num2]);
				num2 += 1;
				goto IL_005c;
			__obf_state_117_default:
				list = StringCrypto.EncryptionString((string)(str));
				num2 = 0;
				goto IL_005c;
			__obf_state_117_0:
				{
					if (num2 >= list.Count)
					{
						return;
					}
					goto __obf_state_117_1;
				}
			IL_005c:
				goto __obf_state_117_0;


		}

		public static void Write(this BinaryWriter writer, Vector2 v)
		{
			writer.Write(v.x);
			writer.Write(v.y);
		}

		public static void Write(this BinaryWriter writer, Vector3 v)
		{
			writer.Write(v.x);
			writer.Write(v.y);
			writer.Write(v.z);
		}

		public static void Write(this BinaryWriter writer, Vector4 v)
		{
			writer.Write(v.x);
			writer.Write(v.y);
			writer.Write(v.z);
			writer.Write(v.w);
		}

		public unsafe static void Write(this BinaryWriter writer, AnimationCurve curve)
		{
			int num = ((curve != null) ? 3 : 2);
			int num2 = default;
						goto __obf_state_118_default;
			__obf_state_118_1:
				writer.Write((int)((AnimationCurve)(curve)).preWrapMode);
				writer.Write((int)((AnimationCurve)(curve)).postWrapMode);
				num2 = ExprUtility.Multiply((-1691519837), (0));
				goto IL_0060;
			__obf_state_118_3:
				writer.Write(((AnimationCurve)(curve)).keys.Length);
				if (((AnimationCurve)(curve)).keys.Length != 0)
				{
					goto __obf_state_118_1;
				}
				return;
			__obf_state_118_default:
				writer.Write(ExprUtility.Multiply((-1691519837), (0)));
				return;
			__obf_state_118_0:
				{
					Keyframe keyframe = ((AnimationCurve)(curve)).keys[num2];
					writer.Write(((Keyframe*)((nint)(&keyframe)))->time);
					writer.Write(((Keyframe*)((nint)(&keyframe)))->value);
					writer.Write(((Keyframe*)((nint)(&keyframe)))->inTangent);
					writer.Write(((Keyframe*)((nint)(&keyframe)))->outTangent);
					writer.Write(((Keyframe*)((nint)(&keyframe)))->inWeight);
					writer.Write(((Keyframe*)((nint)(&keyframe)))->outWeight);
					writer.Write((byte)((Keyframe*)((nint)(&keyframe)))->weightedMode);
					num2 += 1;
					goto IL_0060;
				}
			__obf_state_118_4:
				{
					if (num2 >= ((AnimationCurve)(curve)).keys.Length)
					{
						return;
					}
					goto __obf_state_118_0;
				}
			IL_0060:
				goto __obf_state_118_4;


		}

		public unsafe static void Write(this BinaryWriter writer, ParticleSystem.MinMaxCurve curve)
		{
			writer.Write((int)((ParticleSystem.MinMaxCurve*)((nint)(&curve)))->mode);
			writer.Write(((ParticleSystem.MinMaxCurve*)((nint)(&curve)))->curveMultiplier);
			writer.Write(((ParticleSystem.MinMaxCurve*)((nint)(&curve)))->constantMin);
			writer.Write(((ParticleSystem.MinMaxCurve*)((nint)(&curve)))->constantMax);
			((BinaryWriter)(writer)).Write((AnimationCurve)(((ParticleSystem.MinMaxCurve*)((nint)(&curve)))->curveMax));
			((BinaryWriter)(writer)).Write((AnimationCurve)(((ParticleSystem.MinMaxCurve*)((nint)(&curve)))->curveMin));
		}

		public unsafe static void Write(this BinaryWriter writer, ParticleSystem.MinMaxGradient gradient)
		{
			writer.Write((int)((ParticleSystem.MinMaxGradient*)((nint)(&gradient)))->mode);
			((BinaryWriter)(writer)).Write((((ParticleSystem.MinMaxGradient*)((nint)(&gradient)))->colorMin));
			((BinaryWriter)(writer)).Write((((ParticleSystem.MinMaxGradient*)((nint)(&gradient)))->colorMax));
			((BinaryWriter)(writer)).Write((Gradient)(((ParticleSystem.MinMaxGradient*)((nint)(&gradient)))->gradientMax));
			((BinaryWriter)(writer)).Write((Gradient)(((ParticleSystem.MinMaxGradient*)((nint)(&gradient)))->gradientMin));
		}

		public static void Write(this BinaryWriter writer, Gradient gradient)
		{
			int num = ((gradient == null) ? 3 : 6);
			int num3 = default;
			int num2 = default;
			while (true)
			{
				switch (num)
				{
				case 5:
				{
					GradientAlphaKey gradientAlphaKey = ((Gradient)(gradient)).alphaKeys[num3];
					writer.Write(gradientAlphaKey.alpha);
					writer.Write(gradientAlphaKey.time);
					num3 += 1;
					goto IL_008c;
				}
				default:
					writer.Write(-1);
					return;
				case 0:
					num = ((num2 >= ((Gradient)(gradient)).colorKeys.Length) ? 4 : 2);
					break;
				case 4:
					writer.Write(((Gradient)(gradient)).alphaKeys.Length);
					num3 = 0;
					goto IL_008c;
				case 6:
					writer.Write((int)((Gradient)(gradient)).mode);
					writer.Write(((Gradient)(gradient)).colorKeys.Length);
					num2 = 0;
					goto IL_00b6;
				case 1:
					if (num3 < ((Gradient)(gradient)).alphaKeys.Length)
					{
						num = 5;
						break;
					}
					return;
				case 2:
					{
						GradientColorKey gradientColorKey = ((Gradient)(gradient)).colorKeys[num2];
						Color color = gradientColorKey.color;
						((BinaryWriter)(writer)).Write((color));
						writer.Write(gradientColorKey.time);
						num2 += 1;
						goto IL_00b6;
					}
					IL_00b6:
					num = 0;
					break;
					IL_008c:
					num = 1;
					break;
				}
			}
		}

		public unsafe static void Write(this BinaryWriter writer, ParticleSystem.Burst burst)
		{
			((BinaryWriter)(writer)).Write((((ParticleSystem.Burst*)((nint)(&burst)))->count));
			writer.Write(((ParticleSystem.Burst*)((nint)(&burst)))->time);
			writer.Write(((ParticleSystem.Burst*)((nint)(&burst)))->minCount);
			writer.Write(((ParticleSystem.Burst*)((nint)(&burst)))->maxCount);
			writer.Write(((ParticleSystem.Burst*)((nint)(&burst)))->cycleCount);
			writer.Write(((ParticleSystem.Burst*)((nint)(&burst)))->repeatInterval);
			writer.Write(((ParticleSystem.Burst*)((nint)(&burst)))->probability);
		}

		public static Color ReadColor(this FastBinaryReader reader)
		{
			return new Color(((FastBinaryReader)(reader)).ReadSingle(), ((FastBinaryReader)(reader)).ReadSingle(), ((FastBinaryReader)(reader)).ReadSingle(), ((FastBinaryReader)(reader)).ReadSingle());
		}

		public static Vector2 ReadVector2(this FastBinaryReader reader)
		{
			return new Vector2(((FastBinaryReader)(reader)).ReadSingle(), ((FastBinaryReader)(reader)).ReadSingle());
		}

		public static Vector3 ReadVector3(this FastBinaryReader reader)
		{
			return new Vector3(((FastBinaryReader)(reader)).ReadSingle(), ((FastBinaryReader)(reader)).ReadSingle(), ((FastBinaryReader)(reader)).ReadSingle());
		}

		public static Vector4 ReadVector4(this FastBinaryReader reader)
		{
			return new Vector4(((FastBinaryReader)(reader)).ReadSingle(), ((FastBinaryReader)(reader)).ReadSingle(), ((FastBinaryReader)(reader)).ReadSingle(), ((FastBinaryReader)(reader)).ReadSingle());
		}

		public unsafe static AnimationCurve ReadAnimationCurve(this FastBinaryReader reader)
		{
			AnimationCurve animationCurve = default;
			int num3 = default;
			int num2 = default;
						goto __obf_state_119_default;
			__obf_state_119_3:
				animationCurve = new AnimationCurve();
				((AnimationCurve)(animationCurve)).preWrapMode = (WrapMode)(((FastBinaryReader)(reader)).ReadInt());
				((AnimationCurve)(animationCurve)).postWrapMode = (WrapMode)(((FastBinaryReader)(reader)).ReadInt());
				num3 = 0;
				goto IL_006c;
			__obf_state_119_0:
				{
					Keyframe keyframe = default;
					((Keyframe*)((nint)(&keyframe)))->time = (((FastBinaryReader)(reader)).ReadSingle());
					((Keyframe*)((nint)(&keyframe)))->value = (((FastBinaryReader)(reader)).ReadSingle());
					((Keyframe*)((nint)(&keyframe)))->inTangent = (((FastBinaryReader)(reader)).ReadSingle());
					((Keyframe*)((nint)(&keyframe)))->outTangent = (((FastBinaryReader)(reader)).ReadSingle());
					((Keyframe*)((nint)(&keyframe)))->inWeight = (((FastBinaryReader)(reader)).ReadSingle());
					((Keyframe*)((nint)(&keyframe)))->outWeight = (((FastBinaryReader)(reader)).ReadSingle());
					((Keyframe*)((nint)(&keyframe)))->weightedMode = (WeightedMode)(((FastBinaryReader)(reader)).ReadByte());
					((AnimationCurve)(animationCurve)).AddKey((keyframe));
					num3 += 1;
					goto IL_006c;
				}
			__obf_state_119_2:
				if (num3 < num2)
				{
					goto __obf_state_119_0;
				}
				return animationCurve;
			__obf_state_119_default:
				{
					num2 = ((FastBinaryReader)(reader)).ReadInt();
					if (num2 != 0)
					{
						goto __obf_state_119_3;
					}
					return null;
				}
			IL_006c:
				goto __obf_state_119_2;


		}

		public unsafe static ParticleSystem.MinMaxCurve ReadMinMaxCurve(this FastBinaryReader reader)
		{
			ParticleSystem.MinMaxCurve result = default;
			((ParticleSystem.MinMaxCurve*)((nint)(&result)))->mode = (ParticleSystemCurveMode)(((FastBinaryReader)(reader)).ReadInt());
			((ParticleSystem.MinMaxCurve*)((nint)(&result)))->curveMultiplier = (((FastBinaryReader)(reader)).ReadSingle());
			((ParticleSystem.MinMaxCurve*)((nint)(&result)))->constantMin = (((FastBinaryReader)(reader)).ReadSingle());
			((ParticleSystem.MinMaxCurve*)((nint)(&result)))->constantMax = (((FastBinaryReader)(reader)).ReadSingle());
			((ParticleSystem.MinMaxCurve*)((nint)(&result)))->curveMax = (AnimationCurve)(((FastBinaryReader)(reader)).ReadAnimationCurve());
			((ParticleSystem.MinMaxCurve*)((nint)(&result)))->curveMin = (AnimationCurve)(((FastBinaryReader)(reader)).ReadAnimationCurve());
			return result;
		}

		public unsafe static ParticleSystem.MinMaxGradient ReadMinMaxGradient(this FastBinaryReader reader)
		{
			ParticleSystem.MinMaxGradient result = default;
			((ParticleSystem.MinMaxGradient*)((nint)(&result)))->mode = (ParticleSystemGradientMode)(((FastBinaryReader)(reader)).ReadInt());
			((ParticleSystem.MinMaxGradient*)((nint)(&result)))->colorMin = (((FastBinaryReader)(reader)).ReadColor());
			((ParticleSystem.MinMaxGradient*)((nint)(&result)))->colorMax = (((FastBinaryReader)(reader)).ReadColor());
			((ParticleSystem.MinMaxGradient*)((nint)(&result)))->gradientMax = (Gradient)(((FastBinaryReader)(reader)).ReadGradient());
			((ParticleSystem.MinMaxGradient*)((nint)(&result)))->gradientMin = (Gradient)(((FastBinaryReader)(reader)).ReadGradient());
			return result;
		}

		public static Gradient ReadGradient(this FastBinaryReader reader)
		{
			int num = 4;
			Gradient gradient = default;
			int num4 = default;
			int num5 = default;
			GradientColorKey[] array2 = default;
			int num3 = default;
			int num2 = default;
			GradientAlphaKey[] array = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					gradient = new Gradient();
					((Gradient)(gradient)).mode = (GradientMode)(num4);
					num5 = ((FastBinaryReader)(reader)).ReadInt();
					array2 = new GradientColorKey[num5];
					num3 = 0;
					goto IL_0074;
				case 7:
					num = ((num2 >= num5) ? 1 : 5);
					break;
				case 6:
					((Gradient)(gradient)).colorKeys = (array2);
					num5 = ((FastBinaryReader)(reader)).ReadInt();
					array = new GradientAlphaKey[num5];
					num2 = 0;
					goto IL_00b3;
				case 2:
					num = ((num3 < num5) ? 3 : 6);
					break;
				default:
					num4 = ((FastBinaryReader)(reader)).ReadInt();
					if (num4 == -1)
					{
						return null;
					}
					num = 0;
					break;
				case 3:
					array2[num3] = new GradientColorKey
					{
						color = ((FastBinaryReader)(reader)).ReadColor(),
						time = ((FastBinaryReader)(reader)).ReadSingle()
					};
					num3 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_0074;
				case 5:
					array[num2] = new GradientAlphaKey
					{
						alpha = ((FastBinaryReader)(reader)).ReadSingle(),
						time = ((FastBinaryReader)(reader)).ReadSingle()
					};
					num2 += ExprUtility.Xor((-2097817526), (-2097817525));
					goto IL_00b3;
				case 1:
					{
						((Gradient)(gradient)).alphaKeys = (array);
						return gradient;
					}
					IL_00b3:
					num = 7;
					break;
					IL_0074:
					num = 2;
					break;
				}
			}
		}

		public unsafe static ParticleSystem.Burst ReadBurst(this FastBinaryReader reader)
		{
			ParticleSystem.Burst result = default;
			((ParticleSystem.Burst*)((nint)(&result)))->count = (((FastBinaryReader)(reader)).ReadMinMaxCurve());
			((ParticleSystem.Burst*)((nint)(&result)))->time = (((FastBinaryReader)(reader)).ReadSingle());
			((ParticleSystem.Burst*)((nint)(&result)))->minCount = ((((FastBinaryReader)(reader)).ReadInt16()));
			((ParticleSystem.Burst*)((nint)(&result)))->maxCount = ((((FastBinaryReader)(reader)).ReadInt16()));
			((ParticleSystem.Burst*)((nint)(&result)))->cycleCount = (((FastBinaryReader)(reader)).ReadInt());
			((ParticleSystem.Burst*)((nint)(&result)))->repeatInterval = (((FastBinaryReader)(reader)).ReadSingle());
			((ParticleSystem.Burst*)((nint)(&result)))->probability = (((FastBinaryReader)(reader)).ReadSingle());
			return result;
		}
	}
}
