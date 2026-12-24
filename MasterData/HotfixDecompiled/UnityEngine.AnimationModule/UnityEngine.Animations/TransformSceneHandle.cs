namespace UnityEngine.Animations
{
	[NativeHeader("Modules/Animation/Director/AnimationSceneHandles.h")]
	[NativeHeader("Modules/Animation/ScriptBindings/AnimationStreamHandles.bindings.h")]
	[MovedFrom("UnityEngine.Experimental.Animations")]
	public struct TransformSceneHandle
	{
		private uint valid;

		private int transformSceneHandleDefinitionIndex;

		private bool createdByNative => valid != 0;

		private bool hasTransformSceneHandleDefinitionIndex => transformSceneHandleDefinitionIndex != -1;

		public bool IsValid(AnimationStream stream)
		{
			return stream.isValid && createdByNative && hasTransformSceneHandleDefinitionIndex && HasValidTransform(ref stream);
		}

		private void CheckIsValid(ref AnimationStream stream)
		{
			stream.CheckIsValid();
			if (!createdByNative || !hasTransformSceneHandleDefinitionIndex)
			{
				throw new InvalidOperationException("The TransformSceneHandle is invalid. Please use proper function to create the handle.");
			}
			if (!HasValidTransform(ref stream))
			{
				throw new NullReferenceException("The transform is invalid.");
			}
		}

		public Vector3 GetPosition(AnimationStream stream)
		{
			CheckIsValid(ref stream);
			return GetPositionInternal(ref stream);
		}

		public Vector3 GetLocalPosition(AnimationStream stream)
		{
			CheckIsValid(ref stream);
			return GetLocalPositionInternal(ref stream);
		}

		public Quaternion GetRotation(AnimationStream stream)
		{
			CheckIsValid(ref stream);
			return GetRotationInternal(ref stream);
		}

		public Quaternion GetLocalRotation(AnimationStream stream)
		{
			CheckIsValid(ref stream);
			return GetLocalRotationInternal(ref stream);
		}

		public Vector3 GetLocalScale(AnimationStream stream)
		{
			CheckIsValid(ref stream);
			return GetLocalScaleInternal(ref stream);
		}

		public void GetLocalTRS(AnimationStream stream, out Vector3 position, out Quaternion rotation, out Vector3 scale)
		{
			CheckIsValid(ref stream);
			GetLocalTRSInternal(ref stream, out position, out rotation, out scale);
		}

		public Matrix4x4 GetLocalToParentMatrix(AnimationStream stream)
		{
			CheckIsValid(ref stream);
			return GetLocalToParentMatrixInternal(ref stream);
		}

		public void GetGlobalTR(AnimationStream stream, out Vector3 position, out Quaternion rotation)
		{
			CheckIsValid(ref stream);
			GetGlobalTRInternal(ref stream, out position, out rotation);
		}

		public Matrix4x4 GetLocalToWorldMatrix(AnimationStream stream)
		{
			CheckIsValid(ref stream);
			return GetLocalToWorldMatrixInternal(ref stream);
		}

		[ThreadSafe]
		private bool HasValidTransform(ref AnimationStream stream)
		{
			return HasValidTransform_Injected(ref this, ref stream);
		}

		[NativeMethod(Name = "TransformSceneHandleBindings::GetPositionInternal", IsFreeFunction = true, IsThreadSafe = true, HasExplicitThis = true)]
		private Vector3 GetPositionInternal(ref AnimationStream stream)
		{
			GetPositionInternal_Injected(ref this, ref stream, out var ret);
			return ret;
		}

		[NativeMethod(Name = "TransformSceneHandleBindings::GetLocalPositionInternal", IsFreeFunction = true, IsThreadSafe = true, HasExplicitThis = true)]
		private Vector3 GetLocalPositionInternal(ref AnimationStream stream)
		{
			GetLocalPositionInternal_Injected(ref this, ref stream, out var ret);
			return ret;
		}

		[NativeMethod(Name = "TransformSceneHandleBindings::GetRotationInternal", IsFreeFunction = true, IsThreadSafe = true, HasExplicitThis = true)]
		private Quaternion GetRotationInternal(ref AnimationStream stream)
		{
			GetRotationInternal_Injected(ref this, ref stream, out var ret);
			return ret;
		}

		[NativeMethod(Name = "TransformSceneHandleBindings::GetLocalRotationInternal", IsFreeFunction = true, IsThreadSafe = true, HasExplicitThis = true)]
		private Quaternion GetLocalRotationInternal(ref AnimationStream stream)
		{
			GetLocalRotationInternal_Injected(ref this, ref stream, out var ret);
			return ret;
		}

		[NativeMethod(Name = "TransformSceneHandleBindings::GetLocalScaleInternal", IsFreeFunction = true, IsThreadSafe = true, HasExplicitThis = true)]
		private Vector3 GetLocalScaleInternal(ref AnimationStream stream)
		{
			GetLocalScaleInternal_Injected(ref this, ref stream, out var ret);
			return ret;
		}

		[NativeMethod(Name = "TransformSceneHandleBindings::GetLocalTRSInternal", IsFreeFunction = true, IsThreadSafe = true, HasExplicitThis = true)]
		private void GetLocalTRSInternal(ref AnimationStream stream, out Vector3 position, out Quaternion rotation, out Vector3 scale)
		{
			GetLocalTRSInternal_Injected(ref this, ref stream, out position, out rotation, out scale);
		}

		[NativeMethod(Name = "TransformSceneHandleBindings::GetLocalToParentMatrixInternal", IsFreeFunction = true, HasExplicitThis = true, IsThreadSafe = true)]
		private Matrix4x4 GetLocalToParentMatrixInternal(ref AnimationStream stream)
		{
			GetLocalToParentMatrixInternal_Injected(ref this, ref stream, out var ret);
			return ret;
		}

		[NativeMethod(Name = "TransformSceneHandleBindings::GetGlobalTRInternal", IsFreeFunction = true, IsThreadSafe = true, HasExplicitThis = true)]
		private void GetGlobalTRInternal(ref AnimationStream stream, out Vector3 position, out Quaternion rotation)
		{
			GetGlobalTRInternal_Injected(ref this, ref stream, out position, out rotation);
		}

		[NativeMethod(Name = "TransformSceneHandleBindings::GetLocalToWorldMatrixInternal", IsFreeFunction = true, HasExplicitThis = true, IsThreadSafe = true)]
		private Matrix4x4 GetLocalToWorldMatrixInternal(ref AnimationStream stream)
		{
			GetLocalToWorldMatrixInternal_Injected(ref this, ref stream, out var ret);
			return ret;
		}

		[MethodImpl((MethodImplOptions)4096)]
		private static extern bool HasValidTransform_Injected(ref TransformSceneHandle _unity_self, ref AnimationStream stream);

		[MethodImpl((MethodImplOptions)4096)]
		private static extern void GetPositionInternal_Injected(ref TransformSceneHandle _unity_self, ref AnimationStream stream, out Vector3 ret);

		[MethodImpl((MethodImplOptions)4096)]
		private static extern void GetLocalPositionInternal_Injected(ref TransformSceneHandle _unity_self, ref AnimationStream stream, out Vector3 ret);

		[MethodImpl((MethodImplOptions)4096)]
		private static extern void GetRotationInternal_Injected(ref TransformSceneHandle _unity_self, ref AnimationStream stream, out Quaternion ret);

		[MethodImpl((MethodImplOptions)4096)]
		private static extern void GetLocalRotationInternal_Injected(ref TransformSceneHandle _unity_self, ref AnimationStream stream, out Quaternion ret);

		[MethodImpl((MethodImplOptions)4096)]
		private static extern void GetLocalScaleInternal_Injected(ref TransformSceneHandle _unity_self, ref AnimationStream stream, out Vector3 ret);

		[MethodImpl((MethodImplOptions)4096)]
		private static extern void GetLocalTRSInternal_Injected(ref TransformSceneHandle _unity_self, ref AnimationStream stream, out Vector3 position, out Quaternion rotation, out Vector3 scale);

		[MethodImpl((MethodImplOptions)4096)]
		private static extern void GetLocalToParentMatrixInternal_Injected(ref TransformSceneHandle _unity_self, ref AnimationStream stream, out Matrix4x4 ret);

		[MethodImpl((MethodImplOptions)4096)]
		private static extern void GetGlobalTRInternal_Injected(ref TransformSceneHandle _unity_self, ref AnimationStream stream, out Vector3 position, out Quaternion rotation);

		[MethodImpl((MethodImplOptions)4096)]
		private static extern void GetLocalToWorldMatrixInternal_Injected(ref TransformSceneHandle _unity_self, ref AnimationStream stream, out Matrix4x4 ret);
	}
}
