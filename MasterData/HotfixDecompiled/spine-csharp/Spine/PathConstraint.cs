namespace Spine
{
	public class PathConstraint : Constraint<PathConstraint, PathConstraintData, PathConstraintPose>
	{
		private const int NONE = -1;

		private const int BEFORE = -2;

		private const int AFTER = -3;

		internal readonly ExposedList<BonePose> bones;

		internal Slot slot;

		internal readonly ExposedList<float> spaces = new ExposedList<float>();

		internal readonly ExposedList<float> positions = new ExposedList<float>();

		internal readonly ExposedList<float> world = new ExposedList<float>();

		internal readonly ExposedList<float> curves = new ExposedList<float>();

		internal readonly ExposedList<float> lengths = new ExposedList<float>();

		internal readonly float[] segments = new float[10];

		public override bool IsSourceActive => slot.bone.active;

		public ExposedList<BonePose> Bones => bones;

		public Slot Slot
		{
			get
			{
				return slot;
			}
			set
			{
				slot = value;
			}
		}

		public PathConstraint(PathConstraintData data, Skeleton skeleton)
			: base(data, new PathConstraintPose(), new PathConstraintPose())
		{
			if (skeleton == null)
			{
				throw new ArgumentNullException("skeleton", "skeleton cannot be null.");
			}
			bones = new ExposedList<BonePose>(data.Bones.Count);
			foreach (BoneData bone in data.bones)
			{
				bones.Add(skeleton.bones.Items[bone.index].constrainedPose);
			}
			slot = skeleton.slots.Items[data.slot.index];
		}

		public override IConstraint Copy(Skeleton skeleton)
		{
			PathConstraint pathConstraint = new PathConstraint(data, skeleton);
			pathConstraint.pose.Set(pose);
			return pathConstraint;
		}

		public static void ArraysFill(float[] a, int fromIndex, int toIndex, float val)
		{
			for (int i = fromIndex; i < toIndex; i++)
			{
				a[i] = val;
			}
		}

		public override void Update(Skeleton skeleton, Physics physics)
		{
			if (!(slot.appliedPose.Attachment is PathAttachment path))
			{
				return;
			}
			PathConstraintPose pathConstraintPose = appliedPose;
			float mixRotate = pathConstraintPose.mixRotate;
			float mixX = pathConstraintPose.mixX;
			float mixY = pathConstraintPose.mixY;
			if (mixRotate == 0f && mixX == 0f && mixY == 0f)
			{
				return;
			}
			PathConstraintData pathConstraintData = data;
			bool flag = pathConstraintData.rotateMode == RotateMode.Tangent;
			bool flag2 = pathConstraintData.rotateMode == RotateMode.ChainScale;
			int count = bones.Count;
			int num = (flag ? count : (count + 1));
			BonePose[] items = bones.Items;
			float[] items2 = spaces.EnsureSize(num).Items;
			float[] array = (flag2 ? lengths.EnsureSize(count).Items : null);
			float spacing = pathConstraintPose.spacing;
			switch (pathConstraintData.spacingMode)
			{
			case SpacingMode.Percent:
				if (flag2)
				{
					int i = 0;
					for (int num7 = num - 1; i < num7; i++)
					{
						BonePose bonePose2 = items[i];
						float length2 = bonePose2.bone.data.length;
						float num8 = length2 * bonePose2.a;
						float num9 = length2 * bonePose2.c;
						array[i] = (float)Math.Sqrt(num8 * num8 + num9 * num9);
					}
				}
				ArraysFill(items2, 1, num, spacing);
				break;
			case SpacingMode.Proportional:
			{
				float num10 = 0f;
				int num11 = 0;
				int num12 = num - 1;
				while (num11 < num12)
				{
					BonePose bonePose3 = items[num11];
					float length3 = bonePose3.bone.data.length;
					if (length3 < 1E-05f)
					{
						if (flag2)
						{
							array[num11] = 0f;
						}
						items2[++num11] = spacing;
						continue;
					}
					float num13 = length3 * bonePose3.a;
					float num14 = length3 * bonePose3.c;
					float num15 = (float)Math.Sqrt(num13 * num13 + num14 * num14);
					if (flag2)
					{
						array[num11] = num15;
					}
					items2[++num11] = num15;
					num10 += num15;
				}
				if (num10 > 0f)
				{
					num10 = (float)num / num10 * spacing;
					for (int j = 1; j < num; j++)
					{
						items2[j] *= num10;
					}
				}
				break;
			}
			default:
			{
				bool flag3 = pathConstraintData.spacingMode == SpacingMode.Length;
				int num2 = 0;
				int num3 = num - 1;
				while (num2 < num3)
				{
					BonePose bonePose = items[num2];
					float length = bonePose.bone.data.length;
					if (length < 1E-05f)
					{
						if (flag2)
						{
							array[num2] = 0f;
						}
						items2[++num2] = spacing;
						continue;
					}
					float num4 = length * bonePose.a;
					float num5 = length * bonePose.c;
					float num6 = (float)Math.Sqrt(num4 * num4 + num5 * num5);
					if (flag2)
					{
						array[num2] = num6;
					}
					items2[++num2] = (flag3 ? Math.Max(0f, length + spacing) : spacing) * num6 / length;
				}
				break;
			}
			}
			float[] array2 = ComputeWorldPositions(skeleton, path, num, flag);
			float num16 = array2[0];
			float num17 = array2[1];
			float num18 = pathConstraintData.offsetRotation;
			bool flag4;
			if (num18 == 0f)
			{
				flag4 = pathConstraintData.rotateMode == RotateMode.Chain;
			}
			else
			{
				flag4 = false;
				BonePose bonePose4 = slot.bone.appliedPose;
				num18 *= ((bonePose4.a * bonePose4.d - bonePose4.b * bonePose4.c > 0f) ? (MathF.PI / 180f) : (-MathF.PI / 180f));
			}
			int num19 = 0;
			int num20 = 3;
			while (num19 < count)
			{
				BonePose bonePose5 = items[num19];
				bonePose5.ModifyWorld(skeleton);
				bonePose5.worldX += (num16 - bonePose5.worldX) * mixX;
				bonePose5.worldY += (num17 - bonePose5.worldY) * mixY;
				float num21 = array2[num20];
				float num22 = array2[num20 + 1];
				float num23 = num21 - num16;
				float num24 = num22 - num17;
				if (flag2)
				{
					float num25 = array[num19];
					if (num25 >= 1E-05f)
					{
						float num26 = ((float)Math.Sqrt(num23 * num23 + num24 * num24) / num25 - 1f) * mixRotate + 1f;
						bonePose5.a *= num26;
						bonePose5.c *= num26;
					}
				}
				num16 = num21;
				num17 = num22;
				if (mixRotate > 0f)
				{
					float a = bonePose5.a;
					float b = bonePose5.b;
					float c = bonePose5.c;
					float d = bonePose5.d;
					float num27;
					if (flag)
					{
						num27 = array2[num20 - 1];
					}
					else
					{
						num27 = ((!(items2[num19 + 1] < 1E-05f)) ? MathUtils.Atan2(num24, num23) : array2[num20 + 2]);
					}
					num27 -= MathUtils.Atan2(c, a);
					float num28;
					float num29;
					if (flag4)
					{
						num28 = MathUtils.Cos(num27);
						num29 = MathUtils.Sin(num27);
						float length4 = bonePose5.bone.data.length;
						num16 += (length4 * (num28 * a - num29 * c) - num23) * mixRotate;
						num17 += (length4 * (num29 * a + num28 * c) - num24) * mixRotate;
					}
					else
					{
						num27 += num18;
					}
					if (num27 > MathF.PI)
					{
						num27 -= MathF.PI * 2f;
					}
					else if (num27 < -MathF.PI)
					{
						num27 += MathF.PI * 2f;
					}
					num27 *= mixRotate;
					num28 = MathUtils.Cos(num27);
					num29 = MathUtils.Sin(num27);
					bonePose5.a = num28 * a - num29 * c;
					bonePose5.b = num28 * b - num29 * d;
					bonePose5.c = num29 * a + num28 * c;
					bonePose5.d = num29 * b + num28 * d;
				}
				num19++;
				num20 += 3;
			}
		}

		private float[] ComputeWorldPositions(Skeleton skeleton, PathAttachment path, int spacesCount, bool tangents)
		{
			Slot slot = this.slot;
			float num = appliedPose.position;
			float[] items = spaces.Items;
			float[] items2 = positions.EnsureSize(spacesCount * 3 + 2).Items;
			bool closed = path.Closed;
			int worldVerticesLength = path.WorldVerticesLength;
			int num2 = worldVerticesLength / 6;
			int num3 = -1;
			float[] items3;
			float num4;
			float num5;
			if (!path.ConstantSpeed)
			{
				float[] array = path.Lengths;
				num2 -= (closed ? 1 : 2);
				num4 = array[num2];
				if (data.positionMode == PositionMode.Percent)
				{
					num *= num4;
				}
				num5 = data.spacingMode switch
				{
					SpacingMode.Percent => num4, 
					SpacingMode.Proportional => num4 / (float)spacesCount, 
					_ => 1f, 
				};
				items3 = world.EnsureSize(8).Items;
				int i = 0;
				int j = 0;
				int num6 = 0;
				for (; i < spacesCount; i++, j += 3)
				{
					float num7 = items[i] * num5;
					num += num7;
					float num8 = num;
					if (closed)
					{
						num8 %= num4;
						if (num8 < 0f)
						{
							num8 += num4;
						}
						num6 = 0;
					}
					else
					{
						if (num8 < 0f)
						{
							if (num3 != -2)
							{
								num3 = -2;
								path.ComputeWorldVertices(skeleton, slot, 2, 4, items3, 0);
							}
							AddBeforePosition(num8, items3, 0, items2, j);
							continue;
						}
						if (num8 > num4)
						{
							if (num3 != -3)
							{
								num3 = -3;
								path.ComputeWorldVertices(skeleton, slot, worldVerticesLength - 6, 4, items3, 0);
							}
							AddAfterPosition(num8 - num4, items3, 0, items2, j);
							continue;
						}
					}
					float num9;
					while (true)
					{
						num9 = array[num6];
						if (!(num8 > num9))
						{
							break;
						}
						num6++;
					}
					if (num6 == 0)
					{
						num8 /= num9;
					}
					else
					{
						float num10 = array[num6 - 1];
						num8 = (num8 - num10) / (num9 - num10);
					}
					if (num6 != num3)
					{
						num3 = num6;
						if (closed && num6 == num2)
						{
							path.ComputeWorldVertices(skeleton, slot, worldVerticesLength - 4, 4, items3, 0);
							path.ComputeWorldVertices(skeleton, slot, 0, 4, items3, 4);
						}
						else
						{
							path.ComputeWorldVertices(skeleton, slot, num6 * 6 + 2, 8, items3, 0);
						}
					}
					AddCurvePosition(num8, items3[0], items3[1], items3[2], items3[3], items3[4], items3[5], items3[6], items3[7], items2, j, tangents || (i > 0 && num7 < 1E-05f));
				}
				return items2;
			}
			if (closed)
			{
				worldVerticesLength += 2;
				items3 = world.EnsureSize(worldVerticesLength).Items;
				path.ComputeWorldVertices(skeleton, slot, 2, worldVerticesLength - 4, items3, 0);
				path.ComputeWorldVertices(skeleton, slot, 0, 2, items3, worldVerticesLength - 4);
				items3[worldVerticesLength - 2] = items3[0];
				items3[worldVerticesLength - 1] = items3[1];
			}
			else
			{
				num2--;
				worldVerticesLength -= 4;
				items3 = world.EnsureSize(worldVerticesLength).Items;
				path.ComputeWorldVertices(skeleton, slot, 2, worldVerticesLength, items3, 0);
			}
			float[] items4 = curves.EnsureSize(num2).Items;
			num4 = 0f;
			float num11 = items3[0];
			float num12 = items3[1];
			float num13 = 0f;
			float num14 = 0f;
			float num15 = 0f;
			float num16 = 0f;
			float num17 = 0f;
			float num18 = 0f;
			int num19 = 0;
			int num20 = 2;
			while (num19 < num2)
			{
				num13 = items3[num20];
				num14 = items3[num20 + 1];
				num15 = items3[num20 + 2];
				num16 = items3[num20 + 3];
				num17 = items3[num20 + 4];
				num18 = items3[num20 + 5];
				float num21 = (num11 - num13 * 2f + num15) * 0.1875f;
				float num22 = (num12 - num14 * 2f + num16) * 0.1875f;
				float num23 = ((num13 - num15) * 3f - num11 + num17) * (3f / 32f);
				float num24 = ((num14 - num16) * 3f - num12 + num18) * (3f / 32f);
				float num25 = num21 * 2f + num23;
				float num26 = num22 * 2f + num24;
				float num27 = (num13 - num11) * 0.75f + num21 + num23 * (1f / 6f);
				float num28 = (num14 - num12) * 0.75f + num22 + num24 * (1f / 6f);
				num4 += (float)Math.Sqrt(num27 * num27 + num28 * num28);
				num27 += num25;
				num28 += num26;
				num25 += num23;
				num26 += num24;
				num4 += (float)Math.Sqrt(num27 * num27 + num28 * num28);
				num27 += num25;
				num28 += num26;
				num4 += (float)Math.Sqrt(num27 * num27 + num28 * num28);
				num27 += num25 + num23;
				num28 += num26 + num24;
				num4 = (items4[num19] = num4 + (float)Math.Sqrt(num27 * num27 + num28 * num28));
				num11 = num17;
				num12 = num18;
				num19++;
				num20 += 6;
			}
			if (data.positionMode == PositionMode.Percent)
			{
				num *= num4;
			}
			num5 = data.spacingMode switch
			{
				SpacingMode.Percent => num4, 
				SpacingMode.Proportional => num4 / (float)spacesCount, 
				_ => 1f, 
			};
			float[] array2 = segments;
			float num29 = 0f;
			int k = 0;
			int l = 0;
			int num30 = 0;
			int num31 = 0;
			for (; k < spacesCount; k++, l += 3)
			{
				float num32 = items[k] * num5;
				num += num32;
				float num33 = num;
				if (closed)
				{
					num33 %= num4;
					if (num33 < 0f)
					{
						num33 += num4;
					}
					num30 = 0;
					num31 = 0;
				}
				else
				{
					if (num33 < 0f)
					{
						AddBeforePosition(num33, items3, 0, items2, l);
						continue;
					}
					if (num33 > num4)
					{
						AddAfterPosition(num33 - num4, items3, worldVerticesLength - 4, items2, l);
						continue;
					}
				}
				float num34;
				while (true)
				{
					num34 = items4[num30];
					if (!(num33 > num34))
					{
						break;
					}
					num30++;
				}
				if (num30 == 0)
				{
					num33 /= num34;
				}
				else
				{
					float num35 = items4[num30 - 1];
					num33 = (num33 - num35) / (num34 - num35);
				}
				if (num30 != num3)
				{
					num3 = num30;
					int num36 = num30 * 6;
					num11 = items3[num36];
					num12 = items3[num36 + 1];
					num13 = items3[num36 + 2];
					num14 = items3[num36 + 3];
					num15 = items3[num36 + 4];
					num16 = items3[num36 + 5];
					num17 = items3[num36 + 6];
					num18 = items3[num36 + 7];
					float num21 = (num11 - num13 * 2f + num15) * 0.03f;
					float num22 = (num12 - num14 * 2f + num16) * 0.03f;
					float num23 = ((num13 - num15) * 3f - num11 + num17) * 0.006f;
					float num24 = ((num14 - num16) * 3f - num12 + num18) * 0.006f;
					float num25 = num21 * 2f + num23;
					float num26 = num22 * 2f + num24;
					float num27 = (num13 - num11) * 0.3f + num21 + num23 * (1f / 6f);
					float num28 = (num14 - num12) * 0.3f + num22 + num24 * (1f / 6f);
					num29 = (array2[0] = (float)Math.Sqrt(num27 * num27 + num28 * num28));
					for (num36 = 1; num36 < 8; num36++)
					{
						num27 += num25;
						num28 += num26;
						num25 += num23;
						num26 += num24;
						num29 = (array2[num36] = num29 + (float)Math.Sqrt(num27 * num27 + num28 * num28));
					}
					num27 += num25;
					num28 += num26;
					num29 = (array2[8] = num29 + (float)Math.Sqrt(num27 * num27 + num28 * num28));
					num27 += num25 + num23;
					num28 += num26 + num24;
					num29 = (array2[9] = num29 + (float)Math.Sqrt(num27 * num27 + num28 * num28));
					num31 = 0;
				}
				num33 *= num29;
				float num37;
				while (true)
				{
					num37 = array2[num31];
					if (!(num33 > num37))
					{
						break;
					}
					num31++;
				}
				if (num31 == 0)
				{
					num33 /= num37;
				}
				else
				{
					float num38 = array2[num31 - 1];
					num33 = (float)num31 + (num33 - num38) / (num37 - num38);
				}
				AddCurvePosition(num33 * 0.1f, num11, num12, num13, num14, num15, num16, num17, num18, items2, l, tangents || (k > 0 && num32 < 1E-05f));
			}
			return items2;
		}

		private static void AddBeforePosition(float p, float[] temp, int i, float[] output, int o)
		{
			float num = temp[i];
			float num2 = temp[i + 1];
			float x = temp[i + 2] - num;
			float num3 = MathUtils.Atan2(temp[i + 3] - num2, x);
			output[o] = num + p * MathUtils.Cos(num3);
			output[o + 1] = num2 + p * MathUtils.Sin(num3);
			output[o + 2] = num3;
		}

		private static void AddAfterPosition(float p, float[] temp, int i, float[] output, int o)
		{
			float num = temp[i + 2];
			float num2 = temp[i + 3];
			float x = num - temp[i];
			float num3 = MathUtils.Atan2(num2 - temp[i + 1], x);
			output[o] = num + p * MathUtils.Cos(num3);
			output[o + 1] = num2 + p * MathUtils.Sin(num3);
			output[o + 2] = num3;
		}

		private static void AddCurvePosition(float p, float x1, float y1, float cx1, float cy1, float cx2, float cy2, float x2, float y2, float[] output, int o, bool tangents)
		{
			if (p < 1E-05f || float.IsNaN(p))
			{
				output[o] = x1;
				output[o + 1] = y1;
				output[o + 2] = (float)Math.Atan2(cy1 - y1, cx1 - x1);
				return;
			}
			float num = p * p;
			float num2 = num * p;
			float num3 = 1f - p;
			float num4 = num3 * num3;
			float num5 = num4 * num3;
			float num6 = num3 * p;
			float num7 = num6 * 3f;
			float num8 = num3 * num7;
			float num9 = num7 * p;
			float num10 = x1 * num5 + cx1 * num8 + cx2 * num9 + x2 * num2;
			float num11 = y1 * num5 + cy1 * num8 + cy2 * num9 + y2 * num2;
			output[o] = num10;
			output[o + 1] = num11;
			if (tangents)
			{
				if (p < 0.001f)
				{
					output[o + 2] = (float)Math.Atan2(cy1 - y1, cx1 - x1);
				}
				else
				{
					output[o + 2] = (float)Math.Atan2(num11 - (y1 * num4 + cy1 * num6 * 2f + cy2 * num), num10 - (x1 * num4 + cx1 * num6 * 2f + cx2 * num));
				}
			}
		}

		public override void Sort(Skeleton skeleton)
		{
			int index = slot.Data.index;
			Bone bone = slot.bone;
			if (skeleton.skin != null)
			{
				SortPathSlot(skeleton, skeleton.skin, index, bone);
			}
			if (skeleton.data.defaultSkin != null && skeleton.data.defaultSkin != skeleton.skin)
			{
				SortPathSlot(skeleton, skeleton.data.defaultSkin, index, bone);
			}
			SortPath(skeleton, slot.pose.attachment, bone);
			BonePose[] items = bones.Items;
			int count = bones.Count;
			for (int i = 0; i < count; i++)
			{
				Bone bone2 = items[i].bone;
				skeleton.SortBone(bone2);
				skeleton.Constrained(bone2);
			}
			skeleton.updateCache.Add(this);
			for (int j = 0; j < count; j++)
			{
				skeleton.SortReset(items[j].bone.children);
			}
			for (int k = 0; k < count; k++)
			{
				items[k].bone.sorted = true;
			}
		}

		private void SortPathSlot(Skeleton skeleton, Skin skin, int slotIndex, Bone slotBone)
		{
			foreach (Skin.SkinEntry attachment in skin.Attachments)
			{
				if (attachment.SlotIndex == slotIndex)
				{
					SortPath(skeleton, attachment.Attachment, slotBone);
				}
			}
		}

		private void SortPath(Skeleton skeleton, Attachment attachment, Bone slotBone)
		{
			if (!(attachment is PathAttachment))
			{
				return;
			}
			int[] array = ((PathAttachment)attachment).bones;
			if (array == null)
			{
				skeleton.SortBone(slotBone);
				return;
			}
			Bone[] items = skeleton.bones.Items;
			int num = 0;
			int num2 = array.Length;
			while (num < num2)
			{
				int num3 = array[num++];
				num3 += num;
				while (num < num3)
				{
					skeleton.SortBone(items[array[num++]]);
				}
			}
		}
	}
}
