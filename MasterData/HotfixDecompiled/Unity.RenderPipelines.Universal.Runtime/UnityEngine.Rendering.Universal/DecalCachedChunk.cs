namespace UnityEngine.Rendering.Universal
{
	internal class DecalCachedChunk : DecalChunk
	{
		public MaterialPropertyBlock propertyBlock;

		public int passIndexDBuffer;

		public int passIndexEmissive;

		public int passIndexScreenSpace;

		public int passIndexGBuffer;

		public int drawOrder;

		public bool isCreated;

		public NativeArray<float4x4> decalToWorlds;

		public NativeArray<float4x4> normalToWorlds;

		public NativeArray<float4x4> sizeOffsets;

		public NativeArray<float2> drawDistances;

		public NativeArray<float2> angleFades;

		public NativeArray<float4> uvScaleBias;

		public NativeArray<int> layerMasks;

		public NativeArray<ulong> sceneLayerMasks;

		public NativeArray<float> fadeFactors;

		public NativeArray<BoundingSphere> boundingSpheres;

		public NativeArray<DecalScaleMode> scaleModes;

		public NativeArray<uint> renderingLayerMasks;

		public NativeArray<float3> positions;

		public NativeArray<quaternion> rotation;

		public NativeArray<float3> scales;

		public NativeArray<bool> dirty;

		public BoundingSphere[] boundingSphereArray;

		public override void RemoveAtSwapBack(int entityIndex)
		{
			if (WrappersManagerImpl.IsPatched(1543))
			{
				WrappersManagerImpl.GetPatch(1543).__Gen_Wrap_14(this, entityIndex);
				return;
			}
			RemoveAtSwapBack(ref decalToWorlds, entityIndex, count);
			RemoveAtSwapBack(ref normalToWorlds, entityIndex, count);
			RemoveAtSwapBack(ref sizeOffsets, entityIndex, count);
			RemoveAtSwapBack(ref drawDistances, entityIndex, count);
			RemoveAtSwapBack(ref angleFades, entityIndex, count);
			RemoveAtSwapBack(ref uvScaleBias, entityIndex, count);
			RemoveAtSwapBack(ref layerMasks, entityIndex, count);
			RemoveAtSwapBack(ref sceneLayerMasks, entityIndex, count);
			RemoveAtSwapBack(ref fadeFactors, entityIndex, count);
			RemoveAtSwapBack(ref boundingSphereArray, entityIndex, count);
			RemoveAtSwapBack(ref boundingSpheres, entityIndex, count);
			RemoveAtSwapBack(ref scaleModes, entityIndex, count);
			RemoveAtSwapBack(ref renderingLayerMasks, entityIndex, count);
			RemoveAtSwapBack(ref positions, entityIndex, count);
			RemoveAtSwapBack(ref rotation, entityIndex, count);
			RemoveAtSwapBack(ref scales, entityIndex, count);
			RemoveAtSwapBack(ref dirty, entityIndex, count);
			count--;
		}

		public override void SetCapacity(int newCapacity)
		{
			if (WrappersManagerImpl.IsPatched(1544))
			{
				WrappersManagerImpl.GetPatch(1544).__Gen_Wrap_14(this, newCapacity);
				return;
			}
			ArrayExtensions.ResizeArray(ref decalToWorlds, newCapacity);
			ArrayExtensions.ResizeArray(ref normalToWorlds, newCapacity);
			ArrayExtensions.ResizeArray(ref sizeOffsets, newCapacity);
			ArrayExtensions.ResizeArray(ref drawDistances, newCapacity);
			ArrayExtensions.ResizeArray(ref angleFades, newCapacity);
			ArrayExtensions.ResizeArray(ref uvScaleBias, newCapacity);
			ArrayExtensions.ResizeArray(ref layerMasks, newCapacity);
			ArrayExtensions.ResizeArray(ref sceneLayerMasks, newCapacity);
			ArrayExtensions.ResizeArray(ref fadeFactors, newCapacity);
			ArrayExtensions.ResizeArray(ref boundingSpheres, newCapacity);
			ArrayExtensions.ResizeArray(ref scaleModes, newCapacity);
			ArrayExtensions.ResizeArray(ref renderingLayerMasks, newCapacity);
			ArrayExtensions.ResizeArray(ref positions, newCapacity);
			ArrayExtensions.ResizeArray(ref rotation, newCapacity);
			ArrayExtensions.ResizeArray(ref scales, newCapacity);
			ArrayExtensions.ResizeArray(ref dirty, newCapacity);
			ArrayExtensions.ResizeArray(ref boundingSphereArray, newCapacity);
			capacity = newCapacity;
		}

		public override void Dispose()
		{
			if (WrappersManagerImpl.IsPatched(1545))
			{
				WrappersManagerImpl.GetPatch(1545).__Gen_Wrap_1(this);
			}
			else if (capacity != 0)
			{
				decalToWorlds.Dispose();
				normalToWorlds.Dispose();
				sizeOffsets.Dispose();
				drawDistances.Dispose();
				angleFades.Dispose();
				uvScaleBias.Dispose();
				layerMasks.Dispose();
				sceneLayerMasks.Dispose();
				fadeFactors.Dispose();
				boundingSpheres.Dispose();
				scaleModes.Dispose();
				renderingLayerMasks.Dispose();
				positions.Dispose();
				rotation.Dispose();
				scales.Dispose();
				dirty.Dispose();
				count = 0;
				capacity = 0;
			}
		}

		public void <>iFixBaseProxy_Dispose()
		{
			base.Dispose();
		}
	}
}
