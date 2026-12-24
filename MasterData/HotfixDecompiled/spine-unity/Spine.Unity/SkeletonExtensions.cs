namespace Spine.Unity
{
	public static class SkeletonExtensions
	{
		private const float ByteToFloat = 1f / 255f;

		public static Color GetColor(this Slot s)
		{
			return s.AppliedPose.GetColor();
		}

		public static Color GetColorTintBlack(this Slot s)
		{
			Color? darkColor = s.AppliedPose.GetDarkColor();
			if (!darkColor.HasValue)
			{
				return Color.black;
			}
			return darkColor.Value;
		}

		public static void SetColor(this Slot slot, Color color)
		{
			slot.Pose.SetColor(color);
			slot.AppliedPose.SetColor(color);
		}

		public static void SetColor(this Slot slot, Color32 color)
		{
			slot.Pose.SetColor(color);
			slot.AppliedPose.SetColor(color);
		}

		public static void SetLocalScale(this Skeleton skeleton, Vector2 scale)
		{
			skeleton.ScaleX = scale.x;
			skeleton.ScaleY = scale.y;
		}

		public static Matrix4x4 GetMatrix4x4(this Bone bone)
		{
			return bone.AppliedPose.GetMatrix4x4();
		}

		public static Matrix4x4 GetMatrix4x4(this BonePose bonePose)
		{
			return new Matrix4x4
			{
				m00 = bonePose.A,
				m01 = bonePose.B,
				m03 = bonePose.WorldX,
				m10 = bonePose.C,
				m11 = bonePose.D,
				m13 = bonePose.WorldY,
				m33 = 1f
			};
		}

		public static void SetLocalPosition(this Bone bone, Vector2 position)
		{
			bone.Pose.SetLocalPosition(position);
		}

		public static void SetLocalPosition(this BonePose bonePose, Vector2 position)
		{
			bonePose.X = position.x;
			bonePose.Y = position.y;
		}

		public static void SetLocalPosition(this Bone bone, Vector3 position)
		{
			bone.Pose.SetLocalPosition(position);
		}

		public static void SetLocalPosition(this BonePose bonePose, Vector3 position)
		{
			bonePose.X = position.x;
			bonePose.Y = position.y;
		}

		public static Vector2 GetLocalPosition(this Bone bone)
		{
			return bone.Pose.GetLocalPosition();
		}

		public static Vector2 GetLocalPosition(this BonePose bonePose)
		{
			return new Vector2(bonePose.X, bonePose.Y);
		}

		public static Vector2 GetSkeletonSpacePosition(this Bone bone)
		{
			return bone.GetSkeletonSpacePosition();
		}

		public static Vector2 GetSkeletonSpacePosition(this BonePose bonePose)
		{
			return new Vector2(bonePose.WorldX, bonePose.WorldY);
		}

		public static Vector2 GetSkeletonSpacePosition(this Bone bone, Vector2 boneLocal)
		{
			Vector2 result = default;
			bone.AppliedPose.LocalToWorld(boneLocal.x, boneLocal.y, out result.x, out result.y);
			return result;
		}

		public static Vector3 GetWorldPosition(this Bone bone, Transform spineGameObjectTransform)
		{
			return bone.AppliedPose.GetWorldPosition(spineGameObjectTransform);
		}

		public static Vector3 GetWorldPosition(this Bone bone, Transform spineGameObjectTransform, float positionScale)
		{
			return bone.AppliedPose.GetWorldPosition(spineGameObjectTransform, positionScale);
		}

		public static Vector3 GetWorldPosition(this Bone bone, Transform spineGameObjectTransform, float positionScale, Vector2 positionOffset)
		{
			return bone.AppliedPose.GetWorldPosition(spineGameObjectTransform, positionScale, positionOffset);
		}

		public static Vector3 GetWorldPosition(this BonePose bonePose, Transform spineGameObjectTransform)
		{
			return spineGameObjectTransform.TransformPoint(new Vector3(bonePose.WorldX, bonePose.WorldY));
		}

		public static Vector3 GetWorldPosition(this BonePose bonePose, Transform spineGameObjectTransform, float positionScale)
		{
			return spineGameObjectTransform.TransformPoint(new Vector3(bonePose.WorldX * positionScale, bonePose.WorldY * positionScale));
		}

		public static Vector3 GetWorldPosition(this BonePose bonePose, Transform spineGameObjectTransform, float positionScale, Vector2 positionOffset)
		{
			return spineGameObjectTransform.TransformPoint(new Vector3(bonePose.WorldX * positionScale + positionOffset.x, bonePose.WorldY * positionScale + positionOffset.y));
		}

		public static Quaternion GetQuaternion(this Bone bone)
		{
			return bone.AppliedPose.GetQuaternion();
		}

		public static Quaternion GetQuaternion(this BonePose bonePose)
		{
			float f = Mathf.Atan2(bonePose.C, bonePose.A) * 0.5f;
			return new Quaternion(0f, 0f, Mathf.Sin(f), Mathf.Cos(f));
		}

		public static Quaternion GetLocalQuaternion(this Bone bone)
		{
			return bone.Pose.GetLocalQuaternion();
		}

		public static Quaternion GetLocalQuaternion(this BonePose bonePose)
		{
			float f = bonePose.Rotation * (MathF.PI / 180f) * 0.5f;
			return new Quaternion(0f, 0f, Mathf.Sin(f), Mathf.Cos(f));
		}

		public static Vector2 GetLocalScale(this Skeleton skeleton)
		{
			return new Vector2(skeleton.ScaleX, skeleton.ScaleY);
		}

		public static void GetWorldToLocalMatrix(this Bone bone, out float ia, out float ib, out float ic, out float id)
		{
			bone.AppliedPose.GetWorldToLocalMatrix(out ia, out ib, out ic, out id);
		}

		public static void GetWorldToLocalMatrix(this BonePose bonePose, out float ia, out float ib, out float ic, out float id)
		{
			float a = bonePose.A;
			float b = bonePose.B;
			float c = bonePose.C;
			float d = bonePose.D;
			float num = 1f / (a * d - b * c);
			ia = num * d;
			ib = num * (0f - b);
			ic = num * (0f - c);
			id = num * a;
		}

		public static Vector2 WorldToLocal(this Bone bone, Vector2 worldPosition)
		{
			return bone.AppliedPose.WorldToLocal(worldPosition);
		}

		public static Vector2 WorldToLocal(this BonePose bonePose, Vector2 worldPosition)
		{
			Vector2 result = default;
			bonePose.WorldToLocal(worldPosition.x, worldPosition.y, out result.x, out result.y);
			return result;
		}

		public static Vector2 SetPositionSkeletonSpace(this Bone bone, Vector2 skeletonSpacePosition)
		{
			if (bone.Parent == null)
			{
				bone.SetLocalPosition(skeletonSpacePosition);
				return skeletonSpacePosition;
			}
			Vector2 vector = bone.Parent.WorldToLocal(skeletonSpacePosition);
			bone.SetLocalPosition(vector);
			return vector;
		}

		public static Material GetMaterial(this Attachment a)
		{
			object obj = null;
			if (a is IHasSequence hasSequence)
			{
				obj = hasSequence.Sequence.Regions[0];
			}
			if (obj == null)
			{
				return null;
			}
			return (Material)((AtlasRegion)obj).page.rendererObject;
		}

		public static Vector2[] GetLocalVertices(this VertexAttachment va, Skeleton skeleton, Slot slot, Vector2[] buffer)
		{
			int worldVerticesLength = va.WorldVerticesLength;
			int num = worldVerticesLength >> 1;
			buffer = buffer ?? new Vector2[num];
			if (buffer.Length < num)
			{
				throw new ArgumentException($"Vector2 buffer too small. {va.Name} requires an array of size {worldVerticesLength}. Use the attachment's .WorldVerticesLength to get the correct size.", "buffer");
			}
			if (va.Bones == null && slot.Pose.Deform.Count == 0)
			{
				float[] vertices = va.Vertices;
				for (int i = 0; i < num; i++)
				{
					int num2 = i * 2;
					buffer[i] = new Vector2(vertices[num2], vertices[num2 + 1]);
				}
			}
			else
			{
				float[] array = new float[worldVerticesLength];
				va.ComputeWorldVertices(skeleton, slot, array);
				Bone bone = slot.Bone;
				BonePose appliedPose = slot.Bone.AppliedPose;
				float worldX = appliedPose.WorldX;
				float worldY = appliedPose.WorldY;
				bone.GetWorldToLocalMatrix(out var ia, out var ib, out var ic, out var id);
				for (int j = 0; j < num; j++)
				{
					int num3 = j * 2;
					float num4 = array[num3] - worldX;
					float num5 = array[num3 + 1] - worldY;
					buffer[j] = new Vector2(num4 * ia + num5 * ib, num4 * ic + num5 * id);
				}
			}
			return buffer;
		}

		public static Vector2[] GetWorldVertices(this VertexAttachment a, Skeleton skeleton, Slot slot, Vector2[] buffer)
		{
			int worldVerticesLength = a.WorldVerticesLength;
			int num = worldVerticesLength >> 1;
			buffer = buffer ?? new Vector2[num];
			if (buffer.Length < num)
			{
				throw new ArgumentException($"Vector2 buffer too small. {a.Name} requires an array of size {worldVerticesLength}. Use the attachment's .WorldVerticesLength to get the correct size.", "buffer");
			}
			float[] array = new float[worldVerticesLength];
			a.ComputeWorldVertices(skeleton, slot, array);
			int i = 0;
			for (int num2 = worldVerticesLength >> 1; i < num2; i++)
			{
				int num3 = i * 2;
				buffer[i] = new Vector2(array[num3], array[num3 + 1]);
			}
			return buffer;
		}

		public static Vector3 GetWorldPosition(this PointAttachment attachment, Slot slot, Transform spineGameObjectTransform)
		{
			Vector3 position = default;
			position.z = 0f;
			attachment.ComputeWorldPosition(slot.Bone.AppliedPose, out position.x, out position.y);
			return spineGameObjectTransform.TransformPoint(position);
		}

		public static Vector3 GetWorldPosition(this PointAttachment attachment, Bone bone, Transform spineGameObjectTransform)
		{
			Vector3 position = default;
			position.z = 0f;
			attachment.ComputeWorldPosition(bone.AppliedPose, out position.x, out position.y);
			return spineGameObjectTransform.TransformPoint(position);
		}
	}
}
