namespace MagicaCloth2
{
	public static class PinConstraint
	{
		internal static void AppendConnections(ClothProcess cprocess, ref uint[] indices, ref ushort[] data, ref float[] distances)
		{
			if (cprocess == null || indices == null || data == null || distances == null || data.Length != distances.Length)
			{
				return;
			}
			MagicaCloth cloth = cprocess.cloth;
			if (cloth == null || cloth.SerializeData?.pinConstraint == null || !cloth.SerializeData.pinConstraint.enablePin)
			{
				return;
			}
			if (!FindPair(cprocess, out var a, out var b))
			{
				Develop.LogWarning((object)("Pin Constraint requires a Bone Cloth with 2 Root Bones that each have a chain end. [" + cloth.name + "]"));
			}
			else
			{
				if (a < 0 || b < 0 || a >= indices.Length || b >= indices.Length || a > 65535 || b > 65535)
				{
					return;
				}
				VirtualMeshContainer proxyMeshContainer = cprocess.ProxyMeshContainer;
				ExSimpleNativeArray<VertexAttribute> exSimpleNativeArray = proxyMeshContainer?.shareVirtualMesh?.attributes;
				if (exSimpleNativeArray == null || !exSimpleNativeArray.IsValid || a >= exSimpleNativeArray.Count || b >= exSimpleNativeArray.Count)
				{
					return;
				}
				DataUtility.Unpack12_20(indices[a], out var hi, out var low);
				DataUtility.Unpack12_20(indices[b], out var hi2, out var low2);
				if (low + hi > data.Length || low2 + hi2 > data.Length)
				{
					return;
				}
				string transformName = GetTransformName(proxyMeshContainer, a);
				string transformName2 = GetTransformName(proxyMeshContainer, b);
				string text = null;
				if (exSimpleNativeArray[a].IsInvalid() || exSimpleNativeArray[b].IsInvalid())
				{
					text = "an invalid particle cannot be pinned (use Fixed to anchor to the animation)";
				}
				else if (!exSimpleNativeArray[a].IsMove() && !exSimpleNativeArray[b].IsMove())
				{
					text = "at least one of the bones must be a moving particle";
				}
				else if (IsConnected(indices, data, a, b))
				{
					text = "the bones are already connected by the cloth structure";
				}
				if (text != null)
				{
					Develop.LogWarning((object)("Pin Constraint skipped, " + text + ". [" + cloth.name + "] : '" + transformName + "' - '" + transformName2 + "'"));
					return;
				}
				int num = data.Length + hi + hi2 + 2;
				if (hi + 1 > 4095 || hi2 + 1 > 4095 || num > 1048575)
				{
					Develop.LogWarning((object)("Pin Constraint skipped, distance constraint capacity exceeded. [" + cloth.name + "]"));
					return;
				}
				uint[] array = (uint[])indices.Clone();
				ushort[] array2 = new ushort[num];
				float[] array3 = new float[num];
				Array.Copy(data, array2, data.Length);
				Array.Copy(distances, array3, distances.Length);
				int end = AddEdge(array, array2, array3, data.Length, a, b);
				AddEdge(array, array2, array3, end, b, a);
				indices = array;
				data = array2;
				distances = array3;
			}
		}

		private static string GetTransformName(VirtualMeshContainer container, int index)
		{
			if (container == null || index < 0 || index >= container.GetTransformCount())
			{
				return "null";
			}
			Transform transformFromIndex = container.GetTransformFromIndex(index);
			if (!(transformFromIndex != null))
			{
				return "null";
			}
			return transformFromIndex.name;
		}

		private static bool FindPair(ClothProcess cprocess, out int a, out int b)
		{
			a = -1;
			b = -1;
			VirtualMeshContainer proxyMeshContainer = cprocess.ProxyMeshContainer;
			List<Transform> list = cprocess.cloth?.SerializeData?.rootBones;
			VirtualMesh virtualMesh = proxyMeshContainer?.shareVirtualMesh;
			if (cprocess.clothType != ClothProcess.ClothType.BoneCloth || virtualMesh == null || list == null || list.Count != 2 || list[0] == null || list[1] == null || list[0] == list[1])
			{
				return false;
			}
			int vertexCount = virtualMesh.VertexCount;
			if (vertexCount == 0)
			{
				return false;
			}
			NativeArray<uint> vertexChildIndexArray = virtualMesh.vertexChildIndexArray;
			NativeArray<int> vertexParentIndices = virtualMesh.vertexParentIndices;
			ExSimpleNativeArray<float3> localPositions = virtualMesh.localPositions;
			if (!vertexChildIndexArray.IsCreated || vertexChildIndexArray.Length < vertexCount || !vertexParentIndices.IsCreated || vertexParentIndices.Length < vertexCount || localPositions == null || !localPositions.IsValid || localPositions.Count < vertexCount)
			{
				return false;
			}
			int transformCount = proxyMeshContainer.GetTransformCount();
			List<int> list2 = new List<int>();
			List<int> list3 = new List<int>();
			for (int i = 0; i < vertexCount; i++)
			{
				if (DataUtility.Unpack12_20Hi(vertexChildIndexArray[i]) > 0)
				{
					continue;
				}
				int num = i;
				int num2 = 0;
				for (int num3 = vertexParentIndices[i]; num3 >= 0; num3 = vertexParentIndices[num3])
				{
					if (num3 >= vertexCount || ++num2 > vertexCount)
					{
						num = -1;
						break;
					}
					num = num3;
				}
				if (num >= 0 && num < transformCount)
				{
					Transform transformFromIndex = proxyMeshContainer.GetTransformFromIndex(num);
					if (transformFromIndex == list[0])
					{
						list2.Add(i);
					}
					else if (transformFromIndex == list[1])
					{
						list3.Add(i);
					}
				}
			}
			float num4 = float.MaxValue;
			foreach (int item in list2)
			{
				foreach (int item2 in list3)
				{
					float num5 = math.distancesq(localPositions[item], localPositions[item2]);
					if (num5 < num4)
					{
						num4 = num5;
						a = item;
						b = item2;
					}
				}
			}
			return a >= 0;
		}

		private static bool IsConnected(uint[] indices, ushort[] data, int particle, int neighbor)
		{
			DataUtility.Unpack12_20(indices[particle], out var hi, out var low);
			for (int i = 0; i < hi; i++)
			{
				if (data[low + i] == neighbor)
				{
					return true;
				}
			}
			return false;
		}

		private static int AddEdge(uint[] indices, ushort[] data, float[] distances, int end, int particle, int neighbor)
		{
			DataUtility.Unpack12_20(indices[particle], out var hi, out var low);
			Array.Copy(data, low, data, end, hi);
			Array.Copy(distances, low, distances, end, hi);
			data[end + hi] = (ushort)neighbor;
			distances[end + hi] = 0f;
			indices[particle] = DataUtility.Pack12_20(hi + 1, end);
			return end + hi + 1;
		}
	}
}
