namespace MagicaCloth2
{
	public struct VirtualMeshTransform(Transform t)
	{
		public FixedString32Bytes name = t.name.Substring(0, math.min(t.name.Length, 29));

		public int index = -1;

		public float4x4 localToWorldMatrix = t.localToWorldMatrix;

		public float4x4 worldToLocalMatrix = t.worldToLocalMatrix;

		public int parentIndex = -1;

		public static VirtualMeshTransform Origin
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(58))
				{
					return WrappersManagerImpl.GetPatch(58).__Gen_Wrap_29();
				}
				return new VirtualMeshTransform
				{
					name = "VirtualMesh Origin",
					localToWorldMatrix = float4x4.identity,
					worldToLocalMatrix = float4x4.identity,
					parentIndex = -1
				};
			}
		}

		public VirtualMeshTransform(Transform t, int index)
			: this(t)
		{
			this.index = index;
		}

		public VirtualMeshTransform Clone()
		{
			if (WrappersManagerImpl.IsPatched(57))
			{
				return WrappersManagerImpl.GetPatch(57).__Gen_Wrap_28(ref this);
			}
			return new VirtualMeshTransform
			{
				name = name,
				index = index,
				localToWorldMatrix = localToWorldMatrix,
				worldToLocalMatrix = worldToLocalMatrix,
				parentIndex = parentIndex
			};
		}

		public override int GetHashCode()
		{
			if (WrappersManagerImpl.IsPatched(59))
			{
				return WrappersManagerImpl.GetPatch(59).__Gen_Wrap_30(ref this);
			}
			return name.GetHashCode();
		}

		public void Update(Transform t)
		{
			if (WrappersManagerImpl.IsPatched(60))
			{
				WrappersManagerImpl.GetPatch(60).__Gen_Wrap_31(ref this, t);
				return;
			}
			localToWorldMatrix = t.localToWorldMatrix;
			worldToLocalMatrix = t.worldToLocalMatrix;
		}

		[MethodImpl((MethodImplOptions)256)]
		public float3 TransformPoint(float3 pos)
		{
			if (WrappersManagerImpl.IsPatched(61))
			{
				return WrappersManagerImpl.GetPatch(61).__Gen_Wrap_32(ref this, pos);
			}
			return math.transform(localToWorldMatrix, pos);
		}

		[MethodImpl((MethodImplOptions)256)]
		public float3 TransformVector(float3 vec)
		{
			if (WrappersManagerImpl.IsPatched(62))
			{
				return WrappersManagerImpl.GetPatch(62).__Gen_Wrap_32(ref this, vec);
			}
			return math.mul(localToWorldMatrix, new float4(vec, 0f)).xyz;
		}

		[MethodImpl((MethodImplOptions)256)]
		public float3 TransformDirection(float3 dir)
		{
			if (WrappersManagerImpl.IsPatched(63))
			{
				return WrappersManagerImpl.GetPatch(63).__Gen_Wrap_32(ref this, dir);
			}
			float num = math.length(dir);
			if (num > 0f)
			{
				return math.normalize(TransformVector(dir)) * num;
			}
			return dir;
		}

		[MethodImpl((MethodImplOptions)256)]
		public float3 InverseTransformPoint(float3 pos)
		{
			if (WrappersManagerImpl.IsPatched(64))
			{
				return WrappersManagerImpl.GetPatch(64).__Gen_Wrap_32(ref this, pos);
			}
			return math.transform(worldToLocalMatrix, pos);
		}

		[MethodImpl((MethodImplOptions)256)]
		public float3 InverseTransformVector(float3 vec)
		{
			if (WrappersManagerImpl.IsPatched(65))
			{
				return WrappersManagerImpl.GetPatch(65).__Gen_Wrap_32(ref this, vec);
			}
			return math.mul(worldToLocalMatrix, new float4(vec, 0f)).xyz;
		}

		[MethodImpl((MethodImplOptions)256)]
		public float3 InverseTransformDirection(float3 dir)
		{
			if (WrappersManagerImpl.IsPatched(66))
			{
				return WrappersManagerImpl.GetPatch(66).__Gen_Wrap_32(ref this, dir);
			}
			float num = math.length(dir);
			if (num > 0f)
			{
				return math.normalize(InverseTransformVector(dir)) * num;
			}
			return dir;
		}

		[MethodImpl((MethodImplOptions)256)]
		public quaternion InverseTransformRotation(quaternion rot)
		{
			if (WrappersManagerImpl.IsPatched(67))
			{
				return WrappersManagerImpl.GetPatch(67).__Gen_Wrap_33(ref this, rot);
			}
			return math.mul(new quaternion(worldToLocalMatrix), rot);
		}

		public VirtualMeshTransform Transform(in VirtualMeshTransform to)
		{
			if (WrappersManagerImpl.IsPatched(68))
			{
				return WrappersManagerImpl.GetPatch(68).__Gen_Wrap_34(ref this, ref to);
			}
			return new VirtualMeshTransform
			{
				name = "__(temporary)__",
				index = -1,
				localToWorldMatrix = math.mul(to.worldToLocalMatrix, localToWorldMatrix),
				worldToLocalMatrix = math.mul(worldToLocalMatrix, to.localToWorldMatrix),
				parentIndex = -1
			};
		}

		public int <>iFixBaseProxy_GetHashCode()
		{
			return base.GetHashCode();
		}
	}
}
