namespace Spine
{
	public class IkConstraint : Constraint<IkConstraint, IkConstraintData, IkConstraintPose>
	{
		internal readonly ExposedList<BonePose> bones;

		internal Bone target;

		public override bool IsSourceActive => target.active;

		public ExposedList<BonePose> Bones => bones;

		public Bone Target
		{
			get
			{
				return target;
			}
			set
			{
				target = value;
			}
		}

		public IkConstraint(IkConstraintData data, Skeleton skeleton)
			: base(data, new IkConstraintPose(), new IkConstraintPose())
		{
			if (skeleton == null)
			{
				throw new ArgumentNullException("skeleton", "skeleton cannot be null.");
			}
			bones = new ExposedList<BonePose>(data.bones.Count);
			foreach (BoneData bone in data.bones)
			{
				bones.Add(skeleton.bones.Items[bone.index].constrainedPose);
			}
			target = skeleton.bones.Items[data.target.index];
		}

		public override IConstraint Copy(Skeleton skeleton)
		{
			IkConstraint ikConstraint = new IkConstraint(data, skeleton);
			ikConstraint.pose.Set(pose);
			return ikConstraint;
		}

		public override void Update(Skeleton skeleton, Physics physics)
		{
			IkConstraintPose ikConstraintPose = appliedPose;
			if (ikConstraintPose.mix != 0f)
			{
				BonePose bonePose = target.appliedPose;
				BonePose[] items = bones.Items;
				switch (bones.Count)
				{
				case 1:
					Apply(skeleton, items[0], bonePose.worldX, bonePose.worldY, ikConstraintPose.compress, ikConstraintPose.stretch, data.scaleY, ikConstraintPose.mix);
					break;
				case 2:
					Apply(skeleton, items[0], items[1], bonePose.worldX, bonePose.worldY, ikConstraintPose.bendDirection, ikConstraintPose.stretch, data.scaleY, ikConstraintPose.softness, ikConstraintPose.mix);
					break;
				}
			}
		}

		public override void Sort(Skeleton skeleton)
		{
			skeleton.SortBone(target);
			Bone bone = bones.Items[0].bone;
			skeleton.SortBone(bone);
			skeleton.updateCache.Add(this);
			bone.sorted = false;
			skeleton.SortReset(bone.children);
			skeleton.Constrained(bone);
			if (bones.Count > 1)
			{
				skeleton.Constrained(bones.Items[1].bone);
			}
		}

		public static void Apply(Skeleton skeleton, BonePose bone, float targetX, float targetY, bool compress, bool stretch, ScaleYMode scaleY, float mix)
		{
			if (bone == null)
			{
				throw new ArgumentNullException("bone", "bone cannot be null.");
			}
			bone.ModifyLocal(skeleton);
			BonePose bonePose = bone.bone.parent.appliedPose;
			float a = bonePose.a;
			float num = bonePose.b;
			float c = bonePose.c;
			float num2 = bonePose.d;
			float num3 = 0f - bone.shearX - bone.rotation;
			Inherit inherit = bone.inherit;
			float num10;
			float num11;
			if (inherit != Inherit.OnlyTranslation)
			{
				if (inherit == Inherit.NoRotationOrReflection)
				{
					float num4 = Math.Abs(a * num2 - num * c) / Math.Max(1E-05f, a * a + c * c);
					float num5 = a / skeleton.scaleX;
					float num6 = c / skeleton.ScaleY;
					num = (0f - num6) * num4 * skeleton.scaleX;
					num2 = num5 * num4 * skeleton.ScaleY;
					num3 += MathUtils.Atan2Deg(num6, num5);
				}
				float num7 = targetX - bonePose.worldX;
				float num8 = targetY - bonePose.worldY;
				float num9 = a * num2 - num * c;
				if (Math.Abs(num9) <= 1E-05f)
				{
					num10 = 0f;
					num11 = 0f;
				}
				else
				{
					num10 = (num7 * num2 - num8 * num) / num9 - bone.x;
					num11 = (num8 * a - num7 * c) / num9 - bone.y;
				}
			}
			else
			{
				num10 = (targetX - bone.worldX) * (float)Math.Sign(skeleton.ScaleX);
				num11 = (targetY - bone.worldY) * (float)Math.Sign(skeleton.ScaleY);
			}
			num3 += MathUtils.Atan2Deg(num11, num10);
			if (bone.scaleX < 0f)
			{
				num3 += 180f;
			}
			if (num3 > 180f)
			{
				num3 -= 360f;
			}
			else if (num3 <= -180f)
			{
				num3 += 360f;
			}
			bone.rotation += num3 * mix;
			if (!(compress | stretch))
			{
				return;
			}
			inherit = bone.inherit;
			if ((uint)(inherit - 3) <= 1u)
			{
				num10 = targetX - bone.worldX;
				num11 = targetY - bone.worldY;
			}
			float num12 = bone.bone.data.length * bone.scaleX;
			if (!(num12 > 1E-05f))
			{
				return;
			}
			float num13 = num10 * num10 + num11 * num11;
			if ((compress && num13 < num12 * num12) || (stretch && num13 > num12 * num12))
			{
				float num14 = ((float)Math.Sqrt(num13) / num12 - 1f) * mix + 1f;
				bone.scaleX *= num14;
				switch (scaleY)
				{
				case ScaleYMode.Uniform:
					bone.scaleY *= num14;
					break;
				case ScaleYMode.Volume:
					bone.scaleY /= ((num14 < 0.7f) ? (0.25f + 0.642857f * num14) : num14);
					break;
				}
			}
		}

		public static void Apply(Skeleton skeleton, BonePose parent, BonePose child, float targetX, float targetY, int bendDir, bool stretch, ScaleYMode scaleY, float softness, float mix)
		{
			if (parent == null)
			{
				throw new ArgumentNullException("parent", "parent cannot be null.");
			}
			if (child == null)
			{
				throw new ArgumentNullException("child", "child cannot be null.");
			}
			if (parent.inherit != Inherit.Normal || child.inherit != Inherit.Normal)
			{
				return;
			}
			parent.ModifyLocal(skeleton);
			child.ModifyLocal(skeleton);
			float x = parent.x;
			float y = parent.y;
			float num = parent.scaleX;
			float num2 = parent.scaleY;
			float num3 = child.scaleX;
			int num4;
			int num5;
			if (num < 0f)
			{
				num = 0f - num;
				num4 = 180;
				num5 = -1;
			}
			else
			{
				num4 = 0;
				num5 = 1;
			}
			if (num2 < 0f)
			{
				num2 = 0f - num2;
				num5 = -num5;
			}
			int num6;
			if (num3 < 0f)
			{
				num3 = 0f - num3;
				num6 = 180;
			}
			else
			{
				num6 = 0;
			}
			float a = parent.a;
			float b = parent.b;
			float c = parent.c;
			float d = parent.d;
			bool flag = Math.Abs(num - num2) <= 1E-05f;
			float num7;
			float num8;
			if (!flag | stretch)
			{
				child.y = 0f;
				num7 = a * child.x + parent.worldX;
				num8 = c * child.x + parent.worldY;
			}
			else
			{
				num7 = a * child.x + b * child.y + parent.worldX;
				num8 = c * child.x + d * child.y + parent.worldY;
			}
			BonePose bonePose = parent.bone.parent.appliedPose;
			a = bonePose.a;
			b = bonePose.b;
			c = bonePose.c;
			d = bonePose.d;
			float num9 = a * d - b * c;
			float num10 = num7 - bonePose.worldX;
			float num11 = num8 - bonePose.worldY;
			num9 = ((Math.Abs(num9) <= 1E-05f) ? 0f : (1f / num9));
			float num12 = (num10 * d - num11 * b) * num9 - x;
			float num13 = (num11 * a - num10 * c) * num9 - y;
			float num14 = (float)Math.Sqrt(num12 * num12 + num13 * num13);
			float num15 = child.bone.data.length * num3;
			if (num14 < 1E-05f)
			{
				Apply(skeleton, parent, targetX, targetY, compress: false, stretch, ScaleYMode.None, mix);
				child.rotation = 0f;
				return;
			}
			num10 = targetX - bonePose.worldX;
			num11 = targetY - bonePose.worldY;
			float num16 = (num10 * d - num11 * b) * num9 - x;
			float num17 = (num11 * a - num10 * c) * num9 - y;
			float num18 = num16 * num16 + num17 * num17;
			if (softness != 0f)
			{
				softness *= num * (num3 + 1f) * 0.5f;
				float num19 = (float)Math.Sqrt(num18);
				float num20 = num19 - num14 - num15 * num + softness;
				if (num20 > 0f)
				{
					float num21 = Math.Min(1f, num20 / (softness * 2f)) - 1f;
					num21 = (num20 - softness * (1f - num21 * num21)) / num19;
					num16 -= num21 * num16;
					num17 -= num21 * num17;
					num18 = num16 * num16 + num17 * num17;
				}
			}
			float num24;
			float num23;
			if (flag)
			{
				num15 *= num;
				float num22 = (num18 - num14 * num14 - num15 * num15) / (2f * num14 * num15);
				if (num22 < -1f)
				{
					num22 = -1f;
					num23 = MathF.PI * (float)bendDir;
				}
				else if (num22 > 1f)
				{
					num22 = 1f;
					num23 = 0f;
					if (stretch)
					{
						a = ((float)Math.Sqrt(num18) / (num14 + num15) - 1f) * mix + 1f;
						parent.scaleX *= a;
						switch (scaleY)
						{
						case ScaleYMode.Uniform:
							parent.scaleY *= a;
							break;
						case ScaleYMode.Volume:
							parent.scaleY /= ((a < 0.7f) ? (0.25f + 0.642857f * a) : a);
							break;
						}
					}
				}
				else
				{
					num23 = (float)Math.Acos(num22) * (float)bendDir;
				}
				a = num14 + num15 * num22;
				b = num15 * (float)Math.Sin(num23);
				num24 = (float)Math.Atan2(num17 * a - num16 * b, num16 * a + num17 * b);
			}
			else
			{
				a = num * num15;
				b = num2 * num15;
				float num25 = a * a;
				float num26 = b * b;
				float num27 = (float)Math.Atan2(num17, num16);
				c = num26 * num14 * num14 + num25 * num18 - num25 * num26;
				float num28 = -2f * num26 * num14;
				float num29 = num26 - num25;
				d = num28 * num28 - 4f * num29 * c;
				if (d >= 0f)
				{
					float num30 = (float)Math.Sqrt(d);
					if (num28 < 0f)
					{
						num30 = 0f - num30;
					}
					num30 = (0f - (num28 + num30)) * 0.5f;
					float num31 = num30 / num29;
					float num32 = c / num30;
					float num33 = ((Math.Abs(num31) < Math.Abs(num32)) ? num31 : num32);
					num31 = num18 - num33 * num33;
					if (num31 >= 0f)
					{
						num11 = (float)Math.Sqrt(num31) * (float)bendDir;
						num24 = num27 - (float)Math.Atan2(num11, num33);
						num23 = (float)Math.Atan2(num11 / num2, (num33 - num14) / num);
						goto IL_065b;
					}
				}
				float num34 = MathF.PI;
				float num35 = num14 - a;
				float num36 = num35 * num35;
				float num37 = 0f;
				float num38 = 0f;
				float num39 = num14 + a;
				float num40 = num39 * num39;
				float num41 = 0f;
				c = (0f - a) * num14 / (num25 - num26);
				if (c >= -1f && c <= 1f)
				{
					c = (float)Math.Acos(c);
					num10 = a * (float)Math.Cos(c) + num14;
					num11 = b * (float)Math.Sin(c);
					d = num10 * num10 + num11 * num11;
					if (d < num36)
					{
						num34 = c;
						num36 = d;
						num35 = num10;
						num37 = num11;
					}
					if (d > num40)
					{
						num38 = c;
						num40 = d;
						num39 = num10;
						num41 = num11;
					}
				}
				if (num18 <= (num36 + num40) * 0.5f)
				{
					num24 = num27 - (float)Math.Atan2(num37 * (float)bendDir, num35);
					num23 = num34 * (float)bendDir;
				}
				else
				{
					num24 = num27 - (float)Math.Atan2(num41 * (float)bendDir, num39);
					num23 = num38 * (float)bendDir;
				}
			}
			goto IL_065b;
			IL_065b:
			float num42 = (float)Math.Atan2(child.y, child.x) * (float)num5;
			num24 = (num24 - num42) * (180f / MathF.PI) + (float)num4 - parent.rotation;
			if (num24 > 180f)
			{
				num24 -= 360f;
			}
			else if (num24 <= -180f)
			{
				num24 += 360f;
			}
			parent.rotation += num24 * mix;
			num23 = ((num23 + num42) * (180f / MathF.PI) - child.shearX) * (float)num5 + (float)num6 - child.rotation;
			if (num23 > 180f)
			{
				num23 -= 360f;
			}
			else if (num23 <= -180f)
			{
				num23 += 360f;
			}
			child.rotation += num23 * mix;
		}
	}
}
