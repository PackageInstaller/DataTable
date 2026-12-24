namespace Spine
{
	public class PhysicsConstraint : Constraint<PhysicsConstraint, PhysicsConstraintData, PhysicsConstraintPose>
	{
		internal BonePose bone;

		private bool reset = true;

		private float ux;

		private float uy;

		private float cx;

		private float cy;

		private float tx;

		private float ty;

		private float xOffset;

		private float xLag;

		private float xVelocity;

		private float yOffset;

		private float yLag;

		private float yVelocity;

		private float rotateOffset;

		private float rotateLag;

		private float rotateVelocity;

		private float scaleOffset;

		private float scaleLag;

		private float scaleVelocity;

		private float remaining;

		private float lastTime;

		public override bool IsSourceActive => bone.bone.active;

		public BonePose Bone
		{
			get
			{
				return bone;
			}
			set
			{
				bone = value;
			}
		}

		public PhysicsConstraint(PhysicsConstraintData data, Skeleton skeleton)
			: base(data, new PhysicsConstraintPose(), new PhysicsConstraintPose())
		{
			if (skeleton == null)
			{
				throw new ArgumentNullException("skeleton", "skeleton cannot be null.");
			}
			bone = skeleton.bones.Items[data.bone.index].constrainedPose;
		}

		public override IConstraint Copy(Skeleton skeleton)
		{
			PhysicsConstraint physicsConstraint = new PhysicsConstraint(data, skeleton);
			physicsConstraint.pose.Set(pose);
			return physicsConstraint;
		}

		public void Reset(Skeleton skeleton)
		{
			remaining = 0f;
			lastTime = skeleton.time;
			reset = true;
			xOffset = 0f;
			xLag = 0f;
			xVelocity = 0f;
			yOffset = 0f;
			yLag = 0f;
			yVelocity = 0f;
			rotateOffset = 0f;
			rotateLag = 0f;
			rotateVelocity = 0f;
			scaleOffset = 0f;
			scaleLag = 0f;
			scaleVelocity = 0f;
		}

		public void Translate(float x, float y)
		{
			ux -= x;
			uy -= y;
			cx -= x;
			cy -= y;
		}

		public void Rotate(float x, float y, float degrees)
		{
			float num = degrees * (MathF.PI / 180f);
			float num2 = (float)Math.Cos(num);
			float num3 = (float)Math.Sin(num);
			float num4 = cx - x;
			float num5 = cy - y;
			Translate(num4 * num2 - num5 * num3 - num4, num4 * num3 + num5 * num2 - num5);
		}

		public override void Update(Skeleton skeleton, Physics physics)
		{
			PhysicsConstraintPose physicsConstraintPose = appliedPose;
			float mix = physicsConstraintPose.mix;
			if (mix == 0f)
			{
				return;
			}
			bool flag = data.x > 0f;
			bool flag2 = data.y > 0f;
			bool flag3 = data.rotate > 0f || data.shearX > 0f;
			bool flag4 = data.scaleX > 0f;
			BonePose bonePose = bone;
			float length = bonePose.bone.data.length;
			float step = data.step;
			float num = 0f;
			if (physics == Physics.None)
			{
				return;
			}
			bonePose.ModifyWorld(skeleton);
			switch (physics)
			{
			case Physics.Reset:
				Reset(skeleton);
				goto case Physics.Update;
			case Physics.Update:
			{
				float num2 = Math.Max(skeleton.time - lastTime, 0f);
				float num3 = remaining;
				remaining += num2;
				lastTime = skeleton.time;
				float worldX = bonePose.worldX;
				float worldY = bonePose.worldY;
				if (reset)
				{
					reset = false;
					ux = worldX;
					uy = worldY;
				}
				else
				{
					float num4 = remaining;
					float inertia = physicsConstraintPose.inertia;
					float referenceScale = skeleton.data.referenceScale;
					float num5 = -1f;
					float num6 = 0f;
					float num7 = 0f;
					float num8 = data.limit * num2;
					float num9 = num8 * Math.Abs(skeleton.ScaleY);
					num8 *= Math.Abs(skeleton.ScaleX);
					if (flag | flag2)
					{
						if (flag)
						{
							float num10 = (ux - worldX) * inertia;
							xOffset += ((num10 > num8) ? num8 : ((num10 < 0f - num8) ? (0f - num8) : num10));
							ux = worldX;
						}
						if (flag2)
						{
							float num11 = (uy - worldY) * inertia;
							yOffset += ((num11 > num9) ? num9 : ((num11 < 0f - num9) ? (0f - num9) : num11));
							uy = worldY;
						}
						if (num4 >= step)
						{
							float num12 = xOffset;
							float num13 = yOffset;
							num5 = (float)Math.Pow(physicsConstraintPose.damping, 60f * step);
							num6 = step * physicsConstraintPose.massInverse;
							num7 = physicsConstraintPose.strength;
							float num14 = referenceScale * physicsConstraintPose.wind;
							float num15 = referenceScale * physicsConstraintPose.gravity;
							float num16 = (num14 * skeleton.windX + num15 * skeleton.gravityX) * skeleton.scaleX;
							float num17 = (num14 * skeleton.windY + num15 * skeleton.gravityY) * skeleton.ScaleY;
							do
							{
								if (flag)
								{
									xVelocity += (num16 - xOffset * num7) * num6;
									xOffset += xVelocity * step;
									xVelocity *= num5;
								}
								if (flag2)
								{
									yVelocity -= (num17 + yOffset * num7) * num6;
									yOffset += yVelocity * step;
									yVelocity *= num5;
								}
								num4 -= step;
							}
							while (num4 >= step);
							xLag = xOffset - num12;
							yLag = yOffset - num13;
						}
						num = Math.Max(0f, 1f - num4 / step);
						if (flag)
						{
							bonePose.worldX += (xOffset - xLag * num) * mix * data.x;
						}
						if (flag2)
						{
							bonePose.worldY += (yOffset - yLag * num) * mix * data.y;
						}
					}
					if (flag3 | flag4)
					{
						float num18 = (float)Math.Atan2(bonePose.c, bonePose.a);
						float num19 = 0f;
						float num20 = cx - bonePose.worldX;
						float num21 = cy - bonePose.worldY;
						if (num20 > num8)
						{
							num20 = num8;
						}
						else if (num20 < 0f - num8)
						{
							num20 = 0f - num8;
						}
						if (num21 > num9)
						{
							num21 = num9;
						}
						else if (num21 < 0f - num9)
						{
							num21 = 0f - num9;
						}
						float num23;
						float num24;
						if (flag3)
						{
							num19 = (data.rotate + data.shearX) * mix;
							num = rotateLag * Math.Max(0f, 1f - num3 / step);
							float num22 = (float)Math.Atan2(num21 + ty, num20 + tx) - num18 - (rotateOffset - num) * num19;
							rotateOffset += (num22 - (float)Math.Ceiling(num22 * (1f / (2f * MathF.PI)) - 0.5f) * (MathF.PI * 2f)) * inertia;
							num22 = (rotateOffset - num) * num19 + num18;
							num23 = (float)Math.Cos(num22);
							num24 = (float)Math.Sin(num22);
							if (flag4)
							{
								num22 = length * bonePose.WorldScaleX;
								if (num22 > 0f)
								{
									scaleOffset += (num20 * num23 + num21 * num24) * inertia / num22;
								}
							}
						}
						else
						{
							num23 = (float)Math.Cos(num18);
							num24 = (float)Math.Sin(num18);
							float num25 = length * bonePose.WorldScaleX - scaleLag * Math.Max(0f, 1f - num3 / step);
							if (num25 > 0f)
							{
								scaleOffset += (num20 * num23 + num21 * num24) * inertia / num25;
							}
						}
						num4 = remaining;
						if (num4 >= step)
						{
							if (num5 == -1f)
							{
								num5 = (float)Math.Pow(physicsConstraintPose.damping, 60f * step);
								num6 = step * physicsConstraintPose.massInverse;
								num7 = physicsConstraintPose.strength;
							}
							float num26 = physicsConstraintPose.wind * skeleton.windX + physicsConstraintPose.gravity * skeleton.gravityX;
							float num27 = physicsConstraintPose.wind * skeleton.windY + physicsConstraintPose.gravity * skeleton.gravityY;
							float num28 = rotateOffset;
							float num29 = scaleOffset;
							float num30 = length / referenceScale;
							if (Spine.Bone.yDown)
							{
								num27 = 0f - num27;
							}
							while (true)
							{
								num4 -= step;
								if (flag4)
								{
									scaleVelocity += (num26 * num23 - num27 * num24 - scaleOffset * num7) * num6;
									scaleOffset += scaleVelocity * step;
									scaleVelocity *= num5;
								}
								if (flag3)
								{
									rotateVelocity -= ((num26 * num24 + num27 * num23) * num30 + rotateOffset * num7) * num6;
									rotateOffset += rotateVelocity * step;
									rotateVelocity *= num5;
									if (num4 < step)
									{
										break;
									}
									float num31 = rotateOffset * num19 + num18;
									num23 = (float)Math.Cos(num31);
									num24 = (float)Math.Sin(num31);
								}
								else if (num4 < step)
								{
									break;
								}
							}
							rotateLag = rotateOffset - num28;
							scaleLag = scaleOffset - num29;
						}
						num = Math.Max(0f, 1f - num4 / step);
					}
					remaining = num4;
				}
				cx = bonePose.worldX;
				cy = bonePose.worldY;
				break;
			}
			case Physics.Pose:
				num = Math.Max(0f, 1f - remaining / step);
				if (flag)
				{
					bonePose.worldX += (xOffset - xLag * num) * mix * data.x;
				}
				if (flag2)
				{
					bonePose.worldY += (yOffset - yLag * num) * mix * data.y;
				}
				break;
			}
			if (flag3)
			{
				float num32 = (rotateOffset - rotateLag * num) * mix;
				if (data.shearX > 0f)
				{
					float num33 = 0f;
					float num34;
					float num35;
					float b;
					if (data.rotate > 0f)
					{
						num33 = num32 * data.rotate;
						num34 = (float)Math.Sin(num33);
						num35 = (float)Math.Cos(num33);
						b = bonePose.b;
						bonePose.b = num35 * b - num34 * bonePose.d;
						bonePose.d = num34 * b + num35 * bonePose.d;
					}
					num33 += num32 * data.shearX;
					num34 = (float)Math.Sin(num33);
					num35 = (float)Math.Cos(num33);
					b = bonePose.a;
					bonePose.a = num35 * b - num34 * bonePose.c;
					bonePose.c = num34 * b + num35 * bonePose.c;
				}
				else
				{
					num32 *= data.rotate;
					float num34 = (float)Math.Sin(num32);
					float num35 = (float)Math.Cos(num32);
					float b = bonePose.a;
					bonePose.a = num35 * b - num34 * bonePose.c;
					bonePose.c = num34 * b + num35 * bonePose.c;
					b = bonePose.b;
					bonePose.b = num35 * b - num34 * bonePose.d;
					bonePose.d = num34 * b + num35 * bonePose.d;
				}
			}
			if (flag4)
			{
				float num36 = 1f + (scaleOffset - scaleLag * num) * mix * data.scaleX;
				bonePose.a *= num36;
				bonePose.c *= num36;
				switch (data.scaleYMode)
				{
				case ScaleYMode.Uniform:
					bonePose.b *= num36;
					bonePose.d *= num36;
					break;
				case ScaleYMode.Volume:
					num36 = Math.Abs(num36);
					num36 = ((num36 >= 0.7f) ? (1f / num36) : (4f - 3.67347f * num36));
					bonePose.b *= num36;
					bonePose.d *= num36;
					break;
				}
			}
			if (physics != Physics.Pose)
			{
				tx = length * bonePose.a;
				ty = length * bonePose.c;
			}
		}

		public override void Sort(Skeleton skeleton)
		{
			Bone bone = this.bone.bone;
			skeleton.SortBone(bone);
			skeleton.updateCache.Add(this);
			skeleton.SortReset(bone.children);
			skeleton.Constrained(bone);
		}
	}
}
