namespace Spine
{
	public class TransformConstraintData(string name) : ConstraintData<TransformConstraint, TransformConstraintPose>(name, new TransformConstraintPose())
	{
		public abstract class FromProperty
		{
			public float offset;

			public readonly ExposedList<ToProperty> to = new ExposedList<ToProperty>(1);

			public abstract float Value(Skeleton skeleton, BonePose source, bool local, float[] offsets);
		}

		public abstract class ToProperty
		{
			public float offset;

			public float max;

			public float scale;

			public abstract float Mix(TransformConstraintPose pose);

			public abstract void Apply(Skeleton skeleton, TransformConstraintPose pose, BonePose bone, float value, bool local, bool additive);
		}

		public class FromRotate : FromProperty
		{
			public override float Value(Skeleton skeleton, BonePose source, bool local, float[] offsets)
			{
				if (local)
				{
					return source.rotation + offsets[0];
				}
				float scaleX = skeleton.scaleX;
				float scaleY = skeleton.ScaleY;
				float num = MathUtils.Atan2(source.c / scaleY, source.a / scaleX) * (180f / MathF.PI) + (((source.a * source.d - source.b * source.c) * scaleX * scaleY > 0f) ? offsets[0] : (0f - offsets[0]));
				if (num < 0f)
				{
					num += 360f;
				}
				return num;
			}
		}

		public class ToRotate : ToProperty
		{
			public override float Mix(TransformConstraintPose pose)
			{
				return pose.mixRotate;
			}

			public override void Apply(Skeleton skeleton, TransformConstraintPose pose, BonePose bone, float value, bool local, bool additive)
			{
				if (local)
				{
					bone.rotation += (additive ? value : (value - bone.rotation)) * pose.mixRotate;
					return;
				}
				float scaleX = skeleton.scaleX;
				float scaleY = skeleton.ScaleY;
				float num = 1f / scaleX;
				float num2 = 1f / scaleY;
				float num3 = bone.a * num;
				float num4 = bone.b * num;
				float num5 = bone.c * num2;
				float num6 = bone.d * num2;
				value *= MathF.PI / 180f;
				if (!additive)
				{
					value -= MathUtils.Atan2(num5, num3);
				}
				if (value > MathF.PI)
				{
					value -= MathF.PI * 2f;
				}
				else if (value < -MathF.PI)
				{
					value += MathF.PI * 2f;
				}
				value *= pose.mixRotate;
				float num7 = MathUtils.Cos(value);
				float num8 = MathUtils.Sin(value);
				bone.a = (num7 * num3 - num8 * num5) * scaleX;
				bone.b = (num7 * num4 - num8 * num6) * scaleX;
				bone.c = (num8 * num3 + num7 * num5) * scaleY;
				bone.d = (num8 * num4 + num7 * num6) * scaleY;
			}
		}

		public class FromX : FromProperty
		{
			public override float Value(Skeleton skeleton, BonePose source, bool local, float[] offsets)
			{
				if (!local)
				{
					return (offsets[1] * source.a + offsets[2] * source.b + source.worldX) / skeleton.scaleX;
				}
				return source.x + offsets[1];
			}
		}

		public class ToX : ToProperty
		{
			public override float Mix(TransformConstraintPose pose)
			{
				return pose.mixX;
			}

			public override void Apply(Skeleton skeleton, TransformConstraintPose pose, BonePose bone, float value, bool local, bool additive)
			{
				if (local)
				{
					bone.x += (additive ? value : (value - bone.x)) * pose.mixX;
					return;
				}
				if (!additive)
				{
					value -= bone.worldX / skeleton.scaleX;
				}
				bone.worldX += value * pose.mixX * skeleton.scaleX;
			}
		}

		public class FromY : FromProperty
		{
			public override float Value(Skeleton skeleton, BonePose source, bool local, float[] offsets)
			{
				if (!local)
				{
					return (offsets[1] * source.c + offsets[2] * source.d + source.worldY) / skeleton.ScaleY;
				}
				return source.y + offsets[2];
			}
		}

		public class ToY : ToProperty
		{
			public override float Mix(TransformConstraintPose pose)
			{
				return pose.mixY;
			}

			public override void Apply(Skeleton skeleton, TransformConstraintPose pose, BonePose bone, float value, bool local, bool additive)
			{
				if (local)
				{
					bone.y += (additive ? value : (value - bone.y)) * pose.mixY;
					return;
				}
				float scaleY = skeleton.ScaleY;
				if (!additive)
				{
					value -= bone.worldY / scaleY;
				}
				bone.worldY += value * pose.mixY * scaleY;
			}
		}

		public class FromScaleX : FromProperty
		{
			public override float Value(Skeleton skeleton, BonePose source, bool local, float[] offsets)
			{
				if (local)
				{
					return source.scaleX + offsets[3];
				}
				float num = source.a / skeleton.scaleX;
				float num2 = source.c / skeleton.ScaleY;
				return (float)Math.Sqrt(num * num + num2 * num2) + offsets[3];
			}
		}

		public class ToScaleX : ToProperty
		{
			public override float Mix(TransformConstraintPose pose)
			{
				return pose.mixScaleX;
			}

			public override void Apply(Skeleton skeleton, TransformConstraintPose pose, BonePose bone, float value, bool local, bool additive)
			{
				if (local)
				{
					if (additive)
					{
						bone.scaleX *= 1f + (value - 1f) * pose.mixScaleX;
					}
					else if (bone.scaleX != 0f)
					{
						bone.scaleX += (value - bone.scaleX) * pose.mixScaleX;
					}
					return;
				}
				if (additive)
				{
					float num = 1f + (value - 1f) * pose.mixScaleX;
					bone.a *= num;
					bone.c *= num;
					return;
				}
				float num2 = bone.a / skeleton.scaleX;
				float num3 = bone.c / skeleton.ScaleY;
				float num4 = (float)Math.Sqrt(num2 * num2 + num3 * num3);
				if (num4 != 0f)
				{
					num4 = 1f + (value - num4) * pose.mixScaleX / num4;
					bone.a *= num4;
					bone.c *= num4;
				}
			}
		}

		public class FromScaleY : FromProperty
		{
			public override float Value(Skeleton skeleton, BonePose source, bool local, float[] offsets)
			{
				if (local)
				{
					return source.scaleY + offsets[4];
				}
				float num = source.b / skeleton.scaleX;
				float num2 = source.d / skeleton.ScaleY;
				return (float)Math.Sqrt(num * num + num2 * num2) + offsets[4];
			}
		}

		public class ToScaleY : ToProperty
		{
			public override float Mix(TransformConstraintPose pose)
			{
				return pose.mixScaleY;
			}

			public override void Apply(Skeleton skeleton, TransformConstraintPose pose, BonePose bone, float value, bool local, bool additive)
			{
				if (local)
				{
					if (additive)
					{
						bone.scaleY *= 1f + (value - 1f) * pose.mixScaleY;
					}
					else if (bone.scaleY != 0f)
					{
						bone.scaleY += (value - bone.scaleY) * pose.mixScaleY;
					}
					return;
				}
				if (additive)
				{
					float num = 1f + (value - 1f) * pose.mixScaleY;
					bone.b *= num;
					bone.d *= num;
					return;
				}
				float num2 = bone.b / skeleton.scaleX;
				float num3 = bone.d / skeleton.ScaleY;
				float num4 = (float)Math.Sqrt(num2 * num2 + num3 * num3);
				if (num4 != 0f)
				{
					num4 = 1f + (value - num4) * pose.mixScaleY / num4;
					bone.b *= num4;
					bone.d *= num4;
				}
			}
		}

		public class FromShearY : FromProperty
		{
			public override float Value(Skeleton skeleton, BonePose source, bool local, float[] offsets)
			{
				if (local)
				{
					return source.shearY + offsets[5];
				}
				float num = 1f / skeleton.scaleX;
				float num2 = 1f / skeleton.ScaleY;
				return (MathUtils.Atan2(source.d * num2, source.b * num) - MathUtils.Atan2(source.c * num2, source.a * num)) * (180f / MathF.PI) - 90f + offsets[5];
			}
		}

		public class ToShearY : ToProperty
		{
			public override float Mix(TransformConstraintPose pose)
			{
				return pose.mixShearY;
			}

			public override void Apply(Skeleton skeleton, TransformConstraintPose pose, BonePose bone, float value, bool local, bool additive)
			{
				if (local)
				{
					if (!additive)
					{
						value -= bone.shearY;
					}
					bone.shearY += value * pose.mixShearY;
					return;
				}
				float scaleX = skeleton.scaleX;
				float scaleY = skeleton.ScaleY;
				float num = bone.b / scaleX;
				float num2 = bone.d / scaleY;
				float num3 = MathUtils.Atan2(num2, num);
				value = (value + 90f) * (MathF.PI / 180f);
				if (additive)
				{
					value -= MathF.PI / 2f;
				}
				else
				{
					value -= num3 - MathUtils.Atan2(bone.c / scaleY, bone.a / scaleX);
					if (value > MathF.PI)
					{
						value -= MathF.PI * 2f;
					}
					else if (value < -MathF.PI)
					{
						value += MathF.PI * 2f;
					}
				}
				value = num3 + value * pose.mixShearY;
				float num4 = (float)Math.Sqrt(num * num + num2 * num2);
				bone.b = MathUtils.Cos(value) * num4 * scaleX;
				bone.d = MathUtils.Sin(value) * num4 * scaleY;
			}
		}

		public const int ROTATION = 0;

		public const int X = 1;

		public const int Y = 2;

		public const int SCALEX = 3;

		public const int SCALEY = 4;

		public const int SHEARY = 5;

		internal readonly ExposedList<BoneData> bones = new ExposedList<BoneData>();

		internal BoneData source;

		internal float[] offsets = new float[6];

		internal bool localSource;

		internal bool localTarget;

		internal bool additive;

		internal bool clamp;

		internal readonly ExposedList<FromProperty> properties = new ExposedList<FromProperty>();

		public ExposedList<BoneData> Bones => bones;

		public BoneData Source
		{
			get
			{
				return source;
			}
			set
			{
				if (source == null)
				{
					throw new ArgumentNullException("Source", "source cannot be null.");
				}
				source = value;
			}
		}

		public float OffsetRotation
		{
			get
			{
				return offsets[0];
			}
			set
			{
				offsets[0] = value;
			}
		}

		public float OffsetX
		{
			get
			{
				return offsets[1];
			}
			set
			{
				offsets[1] = value;
			}
		}

		public float OffsetY
		{
			get
			{
				return offsets[2];
			}
			set
			{
				offsets[2] = value;
			}
		}

		public float OffsetScaleX
		{
			get
			{
				return offsets[3];
			}
			set
			{
				offsets[3] = value;
			}
		}

		public float OffsetScaleY
		{
			get
			{
				return offsets[4];
			}
			set
			{
				offsets[4] = value;
			}
		}

		public float OffsetShearY
		{
			get
			{
				return offsets[5];
			}
			set
			{
				offsets[5] = value;
			}
		}

		public bool LocalSource
		{
			get
			{
				return localSource;
			}
			set
			{
				localSource = value;
			}
		}

		public bool LocalTarget
		{
			get
			{
				return localTarget;
			}
			set
			{
				localTarget = value;
			}
		}

		public bool Additive
		{
			get
			{
				return additive;
			}
			set
			{
				additive = value;
			}
		}

		public bool Clamp
		{
			get
			{
				return clamp;
			}
			set
			{
				clamp = value;
			}
		}

		public ExposedList<FromProperty> Properties => properties;

		public override IConstraint Create(Skeleton skeleton)
		{
			return new TransformConstraint(this, skeleton);
		}
	}
}
