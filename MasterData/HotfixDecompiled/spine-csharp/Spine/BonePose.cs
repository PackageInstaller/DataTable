namespace Spine
{
	public class BonePose : IPose<BonePose>, IUpdate
	{
		public Bone bone;

		internal float x;

		internal float y;

		internal float rotation;

		internal float scaleX;

		internal float scaleY;

		internal float shearX;

		internal float shearY;

		internal Inherit inherit;

		internal float a;

		internal float b;

		internal float worldX;

		internal float c;

		internal float d;

		internal float worldY;

		internal int world;

		internal int local;

		public float X
		{
			get
			{
				return x;
			}
			set
			{
				x = value;
			}
		}

		public float Y
		{
			get
			{
				return y;
			}
			set
			{
				y = value;
			}
		}

		public float Rotation
		{
			get
			{
				return rotation;
			}
			set
			{
				rotation = value;
			}
		}

		public float ScaleX
		{
			get
			{
				return scaleX;
			}
			set
			{
				scaleX = value;
			}
		}

		public float ScaleY
		{
			get
			{
				return scaleY;
			}
			set
			{
				scaleY = value;
			}
		}

		public float ShearX
		{
			get
			{
				return shearX;
			}
			set
			{
				shearX = value;
			}
		}

		public float ShearY
		{
			get
			{
				return shearY;
			}
			set
			{
				shearY = value;
			}
		}

		public Inherit Inherit
		{
			get
			{
				return inherit;
			}
			set
			{
				inherit = value;
			}
		}

		public float A
		{
			get
			{
				return a;
			}
			set
			{
				a = value;
			}
		}

		public float B
		{
			get
			{
				return b;
			}
			set
			{
				b = value;
			}
		}

		public float C
		{
			get
			{
				return c;
			}
			set
			{
				c = value;
			}
		}

		public float D
		{
			get
			{
				return d;
			}
			set
			{
				d = value;
			}
		}

		public float WorldX
		{
			get
			{
				return worldX;
			}
			set
			{
				worldX = value;
			}
		}

		public float WorldY
		{
			get
			{
				return worldY;
			}
			set
			{
				worldY = value;
			}
		}

		public float WorldRotationX => MathUtils.Atan2Deg(c, a);

		public float WorldRotationY => MathUtils.Atan2Deg(d, b);

		public float WorldScaleX => (float)Math.Sqrt(a * a + c * c);

		public float WorldScaleY => (float)Math.Sqrt(b * b + d * d);

		public void Set(BonePose pose)
		{
			if (pose == null)
			{
				throw new ArgumentNullException("pose", "pose cannot be null.");
			}
			x = pose.x;
			y = pose.y;
			rotation = pose.rotation;
			scaleX = pose.scaleX;
			scaleY = pose.scaleY;
			shearX = pose.shearX;
			shearY = pose.shearY;
			inherit = pose.inherit;
		}

		public void SetPosition(float x, float y)
		{
			this.x = x;
			this.y = y;
		}

		public void SetScale(float scaleX, float scaleY)
		{
			this.scaleX = scaleX;
			this.scaleY = scaleY;
		}

		public void SetScale(float scale)
		{
			scaleX = scale;
			scaleY = scale;
		}

		public void Update(Skeleton skeleton, Physics physics)
		{
			if (world != skeleton.update)
			{
				UpdateWorldTransform(skeleton);
			}
		}

		public void UpdateWorldTransform(Skeleton skeleton)
		{
			if (local == skeleton.update)
			{
				UpdateLocalTransform(skeleton);
			}
			else
			{
				world = skeleton.update;
			}
			if (bone.parent == null)
			{
				float num = skeleton.scaleX;
				float num2 = skeleton.ScaleY;
				float num3 = (rotation + shearX) * (MathF.PI / 180f);
				float num4 = (rotation + 90f + shearY) * (MathF.PI / 180f);
				a = (float)Math.Cos(num3) * scaleX * num;
				b = (float)Math.Cos(num4) * scaleY * num;
				c = (float)Math.Sin(num3) * scaleX * num2;
				d = (float)Math.Sin(num4) * scaleY * num2;
				worldX = x * num + skeleton.x;
				worldY = y * num2 + skeleton.y;
				return;
			}
			BonePose appliedPose = bone.parent.appliedPose;
			float num5 = appliedPose.a;
			float num6 = appliedPose.b;
			float num7 = appliedPose.c;
			float num8 = appliedPose.d;
			worldX = num5 * x + num6 * y + appliedPose.worldX;
			worldY = num7 * x + num8 * y + appliedPose.worldY;
			switch (inherit)
			{
			case Inherit.Normal:
			{
				float num31 = (rotation + shearX) * (MathF.PI / 180f);
				float num32 = (rotation + 90f + shearY) * (MathF.PI / 180f);
				float num33 = (float)Math.Cos(num31) * scaleX;
				float num34 = (float)Math.Cos(num32) * scaleY;
				float num35 = (float)Math.Sin(num31) * scaleX;
				float num36 = (float)Math.Sin(num32) * scaleY;
				a = num5 * num33 + num6 * num35;
				b = num5 * num34 + num6 * num36;
				c = num7 * num33 + num8 * num35;
				d = num7 * num34 + num8 * num36;
				break;
			}
			case Inherit.OnlyTranslation:
			{
				float num27 = skeleton.scaleX;
				float num28 = skeleton.ScaleY;
				float num29 = (rotation + shearX) * (MathF.PI / 180f);
				float num30 = (rotation + 90f + shearY) * (MathF.PI / 180f);
				a = (float)Math.Cos(num29) * scaleX * num27;
				b = (float)Math.Cos(num30) * scaleY * num27;
				c = (float)Math.Sin(num29) * scaleX * num28;
				d = (float)Math.Sin(num30) * scaleY * num28;
				break;
			}
			case Inherit.NoRotationOrReflection:
			{
				float num37 = skeleton.scaleX;
				float num38 = skeleton.ScaleY;
				float num39 = 1f / num37;
				float num40 = 1f / num38;
				num5 *= num39;
				num7 *= num40;
				float num41 = num5 * num5 + num7 * num7;
				float num42;
				if (num41 > 9.9999994E-11f)
				{
					num41 = Math.Abs(num5 * num8 * num40 - num6 * num39 * num7) / num41;
					num6 = num7 * num41;
					num8 = num5 * num41;
					num42 = rotation - MathUtils.Atan2Deg(num7, num5);
				}
				else
				{
					num5 = 0f;
					num7 = 0f;
					num42 = rotation - 90f + MathUtils.Atan2Deg(num8, num6);
				}
				float num43 = (num42 + shearX) * (MathF.PI / 180f);
				float num44 = (num42 + shearY + 90f) * (MathF.PI / 180f);
				float num45 = (float)Math.Cos(num43) * scaleX;
				float num46 = (float)Math.Cos(num44) * scaleY;
				float num47 = (float)Math.Sin(num43) * scaleX;
				float num48 = (float)Math.Sin(num44) * scaleY;
				a = (num5 * num45 - num6 * num47) * num37;
				b = (num5 * num46 - num6 * num48) * num37;
				c = (num7 * num45 + num8 * num47) * num38;
				d = (num7 * num46 + num8 * num48) * num38;
				break;
			}
			case Inherit.NoScale:
			case Inherit.NoScaleOrReflection:
			{
				float num9 = skeleton.scaleX;
				float num10 = skeleton.ScaleY;
				float num11 = 1f / num9;
				float num12 = 1f / num10;
				float num13 = rotation * (MathF.PI / 180f);
				float num14 = (float)Math.Cos(num13);
				float num15 = (float)Math.Sin(num13);
				float num16 = (num5 * num14 + num6 * num15) * num11;
				float num17 = (num7 * num14 + num8 * num15) * num12;
				float num18 = 1f / (float)Math.Sqrt(num16 * num16 + num17 * num17);
				num16 *= num18;
				num17 *= num18;
				float num19 = 0f - num17;
				float num20 = num16;
				if (inherit == Inherit.NoScale && num5 * num8 - num6 * num7 < 0f != (num9 < 0f != num10 < 0f))
				{
					num19 = 0f - num19;
					num20 = 0f - num20;
				}
				float num21 = shearX * (MathF.PI / 180f);
				float num22 = (90f + shearY) * (MathF.PI / 180f);
				float num23 = (float)Math.Cos(num21) * scaleX;
				float num24 = (float)Math.Cos(num22) * scaleY;
				float num25 = (float)Math.Sin(num21) * scaleX;
				float num26 = (float)Math.Sin(num22) * scaleY;
				a = (num16 * num23 + num19 * num25) * num9;
				b = (num16 * num24 + num19 * num26) * num9;
				c = (num17 * num23 + num20 * num25) * num10;
				d = (num17 * num24 + num20 * num26) * num10;
				break;
			}
			}
		}

		public void UpdateLocalTransform(Skeleton skeleton)
		{
			local = 0;
			world = skeleton.update;
			float num = skeleton.scaleX;
			float num2 = skeleton.ScaleY;
			if (bone.parent == null)
			{
				float num3 = 1f / num;
				float num4 = 1f / num2;
				x = (worldX - skeleton.x) * num3;
				y = (worldY - skeleton.y) * num4;
				Set(a * num3, b * num3, c * num4, d * num4, 0f);
				return;
			}
			BonePose appliedPose = bone.parent.appliedPose;
			float num5 = appliedPose.a;
			float num6 = appliedPose.b;
			float num7 = appliedPose.c;
			float num8 = appliedPose.d;
			float num9 = num5 * num8 - num6 * num7;
			float num10 = 1f / num9;
			float num11 = num8 * num10;
			float num12 = num6 * num10;
			float num13 = num7 * num10;
			float num14 = num5 * num10;
			float num15 = worldX - appliedPose.worldX;
			float num16 = worldY - appliedPose.worldY;
			x = num15 * num11 - num16 * num12;
			y = num16 * num14 - num15 * num13;
			switch (inherit)
			{
			case Inherit.Normal:
				Set(num11 * a - num12 * c, num11 * b - num12 * d, num14 * c - num13 * a, num14 * d - num13 * b, 0f);
				break;
			case Inherit.OnlyTranslation:
			{
				float num40 = 1f / num;
				float num41 = 1f / num2;
				Set(a * num40, b * num40, c * num41, d * num41, 0f);
				break;
			}
			case Inherit.NoRotationOrReflection:
			{
				float num32 = 1f / num;
				float num33 = 1f / num2;
				num5 *= num32;
				num7 *= num33;
				float num34 = a * num32;
				float num35 = b * num32;
				float num36 = c * num33;
				float num37 = d * num33;
				float num38 = 1f / (num5 * num5 + num7 * num7);
				float num39 = 1f / Math.Abs(num9 * num32 * num33);
				Set((num5 * num34 + num7 * num36) * num38, (num5 * num35 + num7 * num37) * num38, (num5 * num36 - num7 * num34) * num39, (num5 * num37 - num7 * num35) * num39, MathUtils.Atan2Deg(num7, num5));
				break;
			}
			case Inherit.NoScale:
			case Inherit.NoScaleOrReflection:
			{
				float num17 = 1f / num;
				float num18 = 1f / num2;
				float num19 = a * num17;
				float num20 = b * num17;
				float num21 = c * num18;
				float num22 = d * num18;
				float num23 = num8 * a - num6 * c;
				float num24 = num5 * c - num7 * a;
				if (num9 < 0f)
				{
					num23 = 0f - num23;
					num24 = 0f - num24;
				}
				float num25 = (rotation = MathUtils.Atan2Deg(num24, num23)) * (MathF.PI / 180f);
				float num26 = (float)Math.Cos(num25);
				float num27 = (float)Math.Sin(num25);
				float num28 = (num5 * num26 + num6 * num27) * num17;
				float num29 = (num7 * num26 + num8 * num27) * num18;
				float num30 = 1f / (float)Math.Sqrt(num28 * num28 + num29 * num29);
				num28 *= num30;
				num29 *= num30;
				float num31 = ((inherit != Inherit.NoScale || num9 < 0f == (num < 0f != num2 < 0f)) ? 1 : (-1));
				Set(num28 * num19 + num29 * num21, num28 * num20 + num29 * num22, (num28 * num21 - num29 * num19) * num31, (num28 * num22 - num29 * num20) * num31);
				break;
			}
			}
		}

		private void Set(float ra, float rb, float rc, float rd)
		{
			float num = ra * ra + rc * rc;
			float num2 = rb * rb + rd * rd;
			if (num > 9.9999994E-11f)
			{
				shearX = MathUtils.Atan2Deg(rc, ra);
				scaleX = (float)Math.Sqrt(num);
			}
			else
			{
				shearX = 0f;
				scaleX = 0f;
			}
			scaleY = (float)Math.Sqrt(num2);
			if (num2 > 9.9999994E-11f)
			{
				shearY = MathUtils.Atan2Deg(rd, rb);
				if (ra * rd - rb * rc < 0f)
				{
					scaleY = 0f - scaleY;
					shearY += 90f;
				}
				else
				{
					shearY -= 90f;
				}
				if (shearY > 180f)
				{
					shearY -= 360f;
				}
				else if (shearY <= -180f)
				{
					shearY += 360f;
				}
			}
			else
			{
				shearY = 0f;
			}
		}

		private void Set(float ra, float rb, float rc, float rd, float ro)
		{
			shearX = 0f;
			float num = ra * ra + rc * rc;
			float num2 = rb * rb + rd * rd;
			if (num > 9.9999994E-11f)
			{
				float num3 = MathUtils.Atan2Deg(rc, ra);
				rotation = num3 + ro;
				scaleX = (float)Math.Sqrt(num);
				scaleY = (float)Math.Sqrt(num2);
				if (num2 > 9.9999994E-11f)
				{
					shearY = MathUtils.Atan2Deg(rd, rb);
					if (ra * rd - rb * rc < 0f)
					{
						scaleY = 0f - scaleY;
						shearY += 90f - num3;
					}
					else
					{
						shearY -= 90f + num3;
					}
					if (shearY > 180f)
					{
						shearY -= 360f;
					}
					else if (shearY <= -180f)
					{
						shearY += 360f;
					}
				}
				else
				{
					shearY = 0f;
				}
			}
			else
			{
				scaleX = 0f;
				scaleY = (float)Math.Sqrt(num2);
				shearY = 0f;
				rotation = ((num2 > 9.9999994E-11f) ? (MathUtils.Atan2Deg(rd, rb) - 90f + ro) : ro);
			}
		}

		public void ValidateLocalTransform(Skeleton skeleton)
		{
			if (local == skeleton.update)
			{
				UpdateLocalTransform(skeleton);
			}
		}

		internal void ModifyLocal(Skeleton skeleton)
		{
			if (local == skeleton.update)
			{
				UpdateLocalTransform(skeleton);
			}
			world = 0;
			ResetWorld(skeleton, skeleton.update);
		}

		internal void ModifyWorld(Skeleton skeleton)
		{
			ResetWorld(skeleton, world = (local = skeleton.update));
		}

		private void ResetWorld(Skeleton skeleton, int update)
		{
			Bone[] items = bone.children.Items;
			int i = 0;
			for (int count = bone.children.Count; i < count; i++)
			{
				BonePose appliedPose = items[i].appliedPose;
				if (appliedPose.world == update)
				{
					if (appliedPose.local == update)
					{
						appliedPose.UpdateLocalTransform(skeleton);
					}
					appliedPose.world = 0;
					appliedPose.ResetWorld(skeleton, update);
				}
			}
		}

		public void WorldToLocal(float worldX, float worldY, out float localX, out float localY)
		{
			float num = a;
			float num2 = b;
			float num3 = c;
			float num4 = d;
			float num5 = num * num4 - num2 * num3;
			float num6 = worldX - this.worldX;
			float num7 = worldY - this.worldY;
			localX = (num6 * num4 - num7 * num2) / num5;
			localY = (num7 * num - num6 * num3) / num5;
		}

		public void LocalToWorld(float localX, float localY, out float worldX, out float worldY)
		{
			worldX = localX * a + localY * b + this.worldX;
			worldY = localX * c + localY * d + this.worldY;
		}

		public void WorldToParent(float worldX, float worldY, out float parentX, out float parentY)
		{
			if (bone.parent == null)
			{
				parentX = worldX;
				parentY = worldY;
			}
			else
			{
				bone.parent.appliedPose.WorldToLocal(worldX, worldY, out parentX, out parentY);
			}
		}

		public void ParentToWorld(float parentX, float parentY, out float worldX, out float worldY)
		{
			if (bone.parent == null)
			{
				worldX = parentX;
				worldY = parentY;
			}
			else
			{
				bone.parent.appliedPose.LocalToWorld(parentX, parentY, out worldX, out worldY);
			}
		}

		public float WorldToLocalRotation(float worldRotation)
		{
			worldRotation *= MathF.PI / 180f;
			float num = (float)Math.Sin(worldRotation);
			float num2 = (float)Math.Cos(worldRotation);
			return MathUtils.Atan2Deg(a * num - c * num2, d * num2 - b * num) + rotation - shearX;
		}

		public float LocalToWorldRotation(float localRotation)
		{
			localRotation = (localRotation - rotation - shearX) * (MathF.PI / 180f);
			float num = (float)Math.Sin(localRotation);
			float num2 = (float)Math.Cos(localRotation);
			return MathUtils.Atan2Deg(num2 * c + num * d, num2 * a + num * b);
		}

		public void RotateWorld(float degrees)
		{
			degrees *= MathF.PI / 180f;
			float num = (float)Math.Sin(degrees);
			float num2 = (float)Math.Cos(degrees);
			float num3 = a;
			float num4 = b;
			a = num2 * num3 - num * c;
			b = num2 * num4 - num * d;
			c = num * num3 + num2 * c;
			d = num * num4 + num2 * d;
		}

		public override string ToString()
		{
			return bone.data.name;
		}
	}
}
