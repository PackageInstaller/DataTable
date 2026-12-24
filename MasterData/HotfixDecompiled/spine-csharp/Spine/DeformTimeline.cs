namespace Spine
{
	public class DeformTimeline : CurveTimeline, ISlotTimeline
	{
		internal readonly int slotIndex;

		private readonly VertexAttachment attachment;

		internal float[][] vertices;

		public override int FrameCount => frames.Length;

		public int SlotIndex => slotIndex;

		public VertexAttachment Attachment => attachment;

		public float[][] Vertices => vertices;

		public DeformTimeline(int frameCount, int bezierCount, int slotIndex, VertexAttachment attachment)
			: base(frameCount, bezierCount, 0x180000000000000L | ((ulong)(uint)slotIndex << 32) | (uint)attachment.Id)
		{
			this.slotIndex = slotIndex;
			this.attachment = attachment;
			vertices = new float[frameCount][];
			additive = true;
		}

		public void SetFrame(int frame, float time, float[] vertices)
		{
			frames[frame] = time;
			this.vertices[frame] = vertices;
		}

		public override void SetBezier(int bezier, int frame, int value, float time1, float value1, float cx1, float cy1, float cx2, float cy2, float time2, float value2)
		{
			float[] array = curves;
			int i = FrameCount + bezier * 18;
			if (value == 0)
			{
				array[frame] = 2 + i;
			}
			float num = (time1 - cx1 * 2f + cx2) * 0.03f;
			float num2 = cy2 * 0.03f - cy1 * 0.06f;
			float num3 = ((cx1 - cx2) * 3f - time1 + time2) * 0.006f;
			float num4 = (cy1 - cy2 + 1f / 3f) * 0.018f;
			float num5 = num * 2f + num3;
			float num6 = num2 * 2f + num4;
			float num7 = (cx1 - time1) * 0.3f + num + num3 * (1f / 6f);
			float num8 = cy1 * 0.3f + num2 + num4 * (1f / 6f);
			float num9 = time1 + num7;
			float num10 = num8;
			for (int num11 = i + 18; i < num11; i += 2)
			{
				array[i] = num9;
				array[i + 1] = num10;
				num7 += num5;
				num8 += num6;
				num5 += num3;
				num6 += num4;
				num9 += num7;
				num10 += num8;
			}
		}

		private float GetCurvePercent(float time, int frame)
		{
			float[] array = curves;
			int num = (int)array[frame];
			switch (num)
			{
			case 0:
			{
				float num8 = frames[frame];
				return (time - num8) / (frames[frame + FrameEntries] - num8);
			}
			case 1:
				return 0f;
			default:
			{
				num -= 2;
				if (array[num] > time)
				{
					float num2 = frames[frame];
					return array[num + 1] * (time - num2) / (array[num] - num2);
				}
				int num3 = num + 18;
				for (num += 2; num < num3; num += 2)
				{
					if (array[num] >= time)
					{
						float num4 = array[num - 2];
						float num5 = array[num - 1];
						return num5 + (time - num4) / (array[num] - num4) * (array[num + 1] - num5);
					}
				}
				float num6 = array[num3 - 2];
				float num7 = array[num3 - 1];
				return num7 + (1f - num7) * (time - num6) / (frames[frame + FrameEntries] - num6);
			}
			}
		}

		public override void Apply(Skeleton skeleton, float lastTime, float time, ExposedList<Event> events, float alpha, MixFrom from, bool add, bool mixOut, bool appliedPose)
		{
			Slot[] items = skeleton.slots.Items;
			if (!attachment.IsTimelineActive(items, slotIndex, appliedPose))
			{
				return;
			}
			int[] timelineSlots = attachment.TimelineSlots;
			float[] array = frames;
			int[] array2;
			if (time < array[0])
			{
				ApplyBeforeFirst(items[slotIndex], appliedPose, alpha, from);
				array2 = timelineSlots;
				foreach (int num in array2)
				{
					ApplyBeforeFirst(items[num], appliedPose, alpha, from);
				}
				return;
			}
			float percent;
			float[] v;
			float[] v2;
			if (time >= array[array.Length - 1])
			{
				percent = 0f;
				v = vertices[array.Length - 1];
				v2 = null;
			}
			else
			{
				int num2 = Timeline.Search(array, time);
				percent = GetCurvePercent(time, num2);
				v = vertices[num2];
				v2 = vertices[num2 + 1];
			}
			int vertexCount = vertices[0].Length;
			ApplyToSlot(items[slotIndex], appliedPose, v, v2, percent, vertexCount, alpha, from, add);
			array2 = timelineSlots;
			foreach (int num3 in array2)
			{
				ApplyToSlot(items[num3], appliedPose, v, v2, percent, vertexCount, alpha, from, add);
			}
		}

		private void ApplyBeforeFirst(Slot slot, bool appliedPose, float alpha, MixFrom from)
		{
			if (!slot.bone.active)
			{
				return;
			}
			SlotPose slotPose = (appliedPose ? slot.appliedPose : slot.pose);
			if (slotPose.attachment == null || slotPose.attachment.TimelineAttachment != attachment)
			{
				return;
			}
			ExposedList<float> deform = slotPose.deform;
			if (deform.Count == 0)
			{
				from = MixFrom.Setup;
			}
			switch (from)
			{
			case MixFrom.Setup:
				deform.Clear();
				break;
			case MixFrom.First:
			{
				if (alpha == 1f)
				{
					deform.Clear();
					break;
				}
				int num = vertices[0].Length;
				float[] items = deform.Resize(num).Items;
				VertexAttachment vertexAttachment = (VertexAttachment)slotPose.attachment;
				if (vertexAttachment.Bones == null)
				{
					float[] array = vertexAttachment.Vertices;
					for (int i = 0; i < num; i++)
					{
						items[i] += (array[i] - items[i]) * alpha;
					}
				}
				else
				{
					alpha = 1f - alpha;
					for (int j = 0; j < num; j++)
					{
						items[j] *= alpha;
					}
				}
				break;
			}
			}
		}

		private void ApplyToSlot(Slot slot, bool appliedPose, float[] v1, float[] v2, float percent, int vertexCount, float alpha, MixFrom from, bool add)
		{
			if (!slot.bone.active)
			{
				return;
			}
			SlotPose slotPose = (appliedPose ? slot.appliedPose : slot.pose);
			if (slotPose.attachment == null || slotPose.attachment.TimelineAttachment != attachment)
			{
				return;
			}
			VertexAttachment vertexAttachment = (VertexAttachment)slotPose.attachment;
			ExposedList<float> deform = slotPose.deform;
			if (deform.Count == 0)
			{
				from = MixFrom.Setup;
			}
			bool flag = from == MixFrom.Setup;
			float[] items = deform.EnsureSize(vertexCount).Items;
			if (v2 == null)
			{
				if (alpha == 1f)
				{
					if (add && !flag)
					{
						if (vertexAttachment.Bones == null)
						{
							float[] array = vertexAttachment.Vertices;
							for (int i = 0; i < vertexCount; i++)
							{
								items[i] += v1[i] - array[i];
							}
						}
						else
						{
							for (int j = 0; j < vertexCount; j++)
							{
								items[j] += v1[j];
							}
						}
					}
					else
					{
						Array.Copy(v1, 0, items, 0, vertexCount);
					}
				}
				else if (flag)
				{
					if (vertexAttachment.Bones == null)
					{
						float[] array2 = vertexAttachment.Vertices;
						for (int k = 0; k < vertexCount; k++)
						{
							float num = array2[k];
							items[k] = num + (v1[k] - num) * alpha;
						}
					}
					else
					{
						for (int l = 0; l < vertexCount; l++)
						{
							items[l] = v1[l] * alpha;
						}
					}
				}
				else if (add)
				{
					if (vertexAttachment.Bones == null)
					{
						float[] array3 = vertexAttachment.Vertices;
						for (int m = 0; m < vertexCount; m++)
						{
							items[m] += (v1[m] - array3[m]) * alpha;
						}
					}
					else
					{
						for (int n = 0; n < vertexCount; n++)
						{
							items[n] += v1[n] * alpha;
						}
					}
				}
				else
				{
					for (int num2 = 0; num2 < vertexCount; num2++)
					{
						items[num2] += (v1[num2] - items[num2]) * alpha;
					}
				}
			}
			else if (alpha == 1f)
			{
				if (add && !flag)
				{
					if (vertexAttachment.Bones == null)
					{
						float[] array4 = vertexAttachment.Vertices;
						for (int num3 = 0; num3 < vertexCount; num3++)
						{
							float num4 = v1[num3];
							items[num3] += num4 + (v2[num3] - num4) * percent - array4[num3];
						}
					}
					else
					{
						for (int num5 = 0; num5 < vertexCount; num5++)
						{
							float num6 = v1[num5];
							items[num5] += num6 + (v2[num5] - num6) * percent;
						}
					}
				}
				else if (percent == 0f)
				{
					Array.Copy(v1, 0, items, 0, vertexCount);
				}
				else
				{
					for (int num7 = 0; num7 < vertexCount; num7++)
					{
						float num8 = v1[num7];
						items[num7] = num8 + (v2[num7] - num8) * percent;
					}
				}
			}
			else if (flag)
			{
				if (vertexAttachment.Bones == null)
				{
					float[] array5 = vertexAttachment.Vertices;
					for (int num9 = 0; num9 < vertexCount; num9++)
					{
						float num10 = v1[num9];
						float num11 = array5[num9];
						items[num9] = num11 + (num10 + (v2[num9] - num10) * percent - num11) * alpha;
					}
				}
				else
				{
					for (int num12 = 0; num12 < vertexCount; num12++)
					{
						float num13 = v1[num12];
						items[num12] = (num13 + (v2[num12] - num13) * percent) * alpha;
					}
				}
			}
			else if (add)
			{
				if (vertexAttachment.Bones == null)
				{
					float[] array6 = vertexAttachment.Vertices;
					for (int num14 = 0; num14 < vertexCount; num14++)
					{
						float num15 = v1[num14];
						items[num14] += (num15 + (v2[num14] - num15) * percent - array6[num14]) * alpha;
					}
				}
				else
				{
					for (int num16 = 0; num16 < vertexCount; num16++)
					{
						float num17 = v1[num16];
						items[num16] += (num17 + (v2[num16] - num17) * percent) * alpha;
					}
				}
			}
			else
			{
				for (int num18 = 0; num18 < vertexCount; num18++)
				{
					float num19 = v1[num18];
					items[num18] += (num19 + (v2[num18] - num19) * percent - items[num18]) * alpha;
				}
			}
		}
	}
}
