namespace Spine
{
	public struct BoneMatrix
	{
		public float a;

		public float b;

		public float c;

		public float d;

		public float x;

		public float y;

		public static BoneMatrix CalculateSetupWorld(BoneData boneData)
		{
			if (boneData == null)
			{
				return default;
			}
			if (boneData.Parent == null)
			{
				return GetInheritedInternal(boneData, default);
			}
			BoneMatrix parentMatrix = CalculateSetupWorld(boneData.Parent);
			return GetInheritedInternal(boneData, parentMatrix);
		}

		private static BoneMatrix GetInheritedInternal(BoneData boneData, BoneMatrix parentMatrix)
		{
			if (boneData.Parent == null)
			{
				return new BoneMatrix(boneData);
			}
			float num = parentMatrix.a;
			float num2 = parentMatrix.b;
			float num3 = parentMatrix.c;
			float num4 = parentMatrix.d;
			BoneMatrix result = default;
			BonePose setupPose = boneData.GetSetupPose();
			result.x = num * setupPose.X + num2 * setupPose.Y + parentMatrix.x;
			result.y = num3 * setupPose.X + num4 * setupPose.Y + parentMatrix.y;
			switch (setupPose.Inherit)
			{
			case Inherit.Normal:
			{
				float degrees3 = setupPose.Rotation + 90f + setupPose.ShearY;
				float num22 = MathUtils.CosDeg(setupPose.Rotation + setupPose.ShearX) * setupPose.ScaleX;
				float num23 = MathUtils.CosDeg(degrees3) * setupPose.ScaleY;
				float num24 = MathUtils.SinDeg(setupPose.Rotation + setupPose.ShearX) * setupPose.ScaleX;
				float num25 = MathUtils.SinDeg(degrees3) * setupPose.ScaleY;
				result.a = num * num22 + num2 * num24;
				result.b = num * num23 + num2 * num25;
				result.c = num3 * num22 + num4 * num24;
				result.d = num3 * num23 + num4 * num25;
				break;
			}
			case Inherit.OnlyTranslation:
			{
				float degrees4 = setupPose.Rotation + 90f + setupPose.ShearY;
				result.a = MathUtils.CosDeg(setupPose.Rotation + setupPose.ShearX) * setupPose.ScaleX;
				result.b = MathUtils.CosDeg(degrees4) * setupPose.ScaleY;
				result.c = MathUtils.SinDeg(setupPose.Rotation + setupPose.ShearX) * setupPose.ScaleX;
				result.d = MathUtils.SinDeg(degrees4) * setupPose.ScaleY;
				break;
			}
			case Inherit.NoRotationOrReflection:
			{
				float num16 = num * num + num3 * num3;
				float num17;
				if (num16 > 0.0001f)
				{
					num16 = Math.Abs(num * num4 - num2 * num3) / num16;
					num2 = num3 * num16;
					num4 = num * num16;
					num17 = MathUtils.Atan2(num3, num) * (180f / MathF.PI);
				}
				else
				{
					num = 0f;
					num3 = 0f;
					num17 = 90f - MathUtils.Atan2(num4, num2) * (180f / MathF.PI);
				}
				float degrees = setupPose.Rotation + setupPose.ShearX - num17;
				float degrees2 = setupPose.Rotation + setupPose.ShearY - num17 + 90f;
				float num18 = MathUtils.CosDeg(degrees) * setupPose.ScaleX;
				float num19 = MathUtils.CosDeg(degrees2) * setupPose.ScaleY;
				float num20 = MathUtils.SinDeg(degrees) * setupPose.ScaleX;
				float num21 = MathUtils.SinDeg(degrees2) * setupPose.ScaleY;
				result.a = num * num18 - num2 * num20;
				result.b = num * num19 - num2 * num21;
				result.c = num3 * num18 + num4 * num20;
				result.d = num3 * num19 + num4 * num21;
				break;
			}
			case Inherit.NoScale:
			case Inherit.NoScaleOrReflection:
			{
				float num5 = MathUtils.CosDeg(setupPose.Rotation);
				float num6 = MathUtils.SinDeg(setupPose.Rotation);
				float num7 = num * num5 + num2 * num6;
				float num8 = num3 * num5 + num4 * num6;
				float num9 = (float)Math.Sqrt(num7 * num7 + num8 * num8);
				if (num9 > 1E-05f)
				{
					num9 = 1f / num9;
				}
				num7 *= num9;
				num8 *= num9;
				num9 = (float)Math.Sqrt(num7 * num7 + num8 * num8);
				float radians = MathF.PI / 2f + MathUtils.Atan2(num8, num7);
				float num10 = MathUtils.Cos(radians) * num9;
				float num11 = MathUtils.Sin(radians) * num9;
				float num12 = MathUtils.CosDeg(setupPose.ShearX) * setupPose.ScaleX;
				float num13 = MathUtils.CosDeg(90f + setupPose.ShearY) * setupPose.ScaleY;
				float num14 = MathUtils.SinDeg(setupPose.ShearX) * setupPose.ScaleX;
				float num15 = MathUtils.SinDeg(90f + setupPose.ShearY) * setupPose.ScaleY;
				if (setupPose.Inherit != Inherit.NoScaleOrReflection && num * num4 - num2 * num3 < 0f)
				{
					num10 = 0f - num10;
					num11 = 0f - num11;
				}
				result.a = num7 * num12 + num10 * num14;
				result.b = num7 * num13 + num10 * num15;
				result.c = num8 * num12 + num11 * num14;
				result.d = num8 * num13 + num11 * num15;
				break;
			}
			}
			return result;
		}

		public BoneMatrix(BoneData boneData)
		{
			BonePose setupPose = boneData.GetSetupPose();
			float degrees = setupPose.Rotation + 90f + setupPose.ShearY;
			float degrees2 = setupPose.Rotation + setupPose.ShearX;
			a = MathUtils.CosDeg(degrees2) * setupPose.ScaleX;
			c = MathUtils.SinDeg(degrees2) * setupPose.ScaleX;
			b = MathUtils.CosDeg(degrees) * setupPose.ScaleY;
			d = MathUtils.SinDeg(degrees) * setupPose.ScaleY;
			x = setupPose.X;
			y = setupPose.Y;
		}

		public BoneMatrix(Bone bone)
		{
			BonePose pose = bone.Pose;
			float degrees = pose.Rotation + 90f + pose.ShearY;
			float degrees2 = pose.Rotation + pose.ShearX;
			a = MathUtils.CosDeg(degrees2) * pose.ScaleX;
			c = MathUtils.SinDeg(degrees2) * pose.ScaleX;
			b = MathUtils.CosDeg(degrees) * pose.ScaleY;
			d = MathUtils.SinDeg(degrees) * pose.ScaleY;
			x = pose.X;
			y = pose.Y;
		}

		public BoneMatrix TransformMatrix(BoneMatrix local)
		{
			return new BoneMatrix
			{
				a = a * local.a + b * local.c,
				b = a * local.b + b * local.d,
				c = c * local.a + d * local.c,
				d = c * local.b + d * local.d,
				x = a * local.x + b * local.y + x,
				y = c * local.x + d * local.y + y
			};
		}
	}
}
