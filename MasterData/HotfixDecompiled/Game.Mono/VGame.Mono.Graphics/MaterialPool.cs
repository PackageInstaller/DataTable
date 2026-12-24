namespace VGame.Mono.Graphics
{
	public static class MaterialPool<T>
	{
		private static readonly Dictionary<Shader, Stack<Material>> s_availableByShader = new Dictionary<Shader, Stack<Material>>();

		private static readonly HashSet<Material> s_availableMaterials = new HashSet<Material>();

		private static readonly HashSet<Material> s_rentedMaterials = new HashSet<Material>();

		public static int CreatedCount { get; private set; }

		public static int MissCount { get; private set; }

		public static int PeakRentedCount { get; private set; }

		public static int RentedCount => ((HashSet<Material>)(s_rentedMaterials)).Count;

		public static Material GetMaterial(Material source)
		{
			if ((UnityEngine.Object)(source) == (UnityEngine.Object)(null))
			{
				return null;
			}
			Shader shader = ((Material)(source)).shader;
			if ((UnityEngine.Object)(shader) == (UnityEngine.Object)(null))
			{
				return null;
			}
			Material material = TakeAvailableMaterial(GetOrCreatePool(shader));
			if ((UnityEngine.Object)(material) == (UnityEngine.Object)(null))
			{
				material = CreateMaterial(source);
				MissCount = ExprUtility.Add((MissCount), (ExprUtility.Xor((-2097817526), (-2097817525))));
			}
			else
			{
				CopyProperties(material, source);
			}
			((HashSet<Material>)(s_rentedMaterials)).Add((Material)(material));
			if (((HashSet<Material>)(s_rentedMaterials)).Count > PeakRentedCount)
			{
				PeakRentedCount = ((HashSet<Material>)(s_rentedMaterials)).Count;
			}
			return material;
		}

		public static void PutMaterial(Material material)
		{
			if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(null) && ((HashSet<Material>)(s_rentedMaterials)).Remove((Material)(material)))
			{
				Shader shader = ((Material)(material)).shader;
				if ((UnityEngine.Object)(shader) == (UnityEngine.Object)(null))
				{
					DestroyMaterial(material);
					return;
				}
				GetOrCreatePool(shader).Push(material);
				((HashSet<Material>)(s_availableMaterials)).Add((Material)(material));
			}
		}

		public static void Prewarm(Material source, int count)
		{
			if ((UnityEngine.Object)(source) == (UnityEngine.Object)(null) || count <= ExprUtility.Multiply((-1691519837), (0)))
			{
				return;
			}
			Shader shader = ((Material)(source)).shader;
			if (!(UnityEngine.Object)(shader) == (UnityEngine.Object)(null))
			{
				Stack<Material> orCreatePool = GetOrCreatePool(shader);
				RemoveDestroyedMaterialsFromTop(orCreatePool);
				int num = ExprUtility.Subtract((count), (orCreatePool.Count));
				for (int i = 0; i < num; i += ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					Material material = CreateMaterial(source);
					orCreatePool.Push(material);
					((HashSet<Material>)(s_availableMaterials)).Add((Material)(material));
				}
			}
		}

		public unsafe static void Dispose()
		{
			HashSet<Material>.Enumerator enumerator = s_availableMaterials.GetEnumerator();
			try
			{
				while (((HashSet<Material>.Enumerator*)((nint)(&enumerator)))->MoveNext())
				{
					DestroyMaterial(((HashSet<Material>.Enumerator*)((nint)(&enumerator)))->Current);
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
			enumerator = s_rentedMaterials.GetEnumerator();
			try
			{
				while (((HashSet<Material>.Enumerator*)((nint)(&enumerator)))->MoveNext())
				{
					DestroyMaterial(((HashSet<Material>.Enumerator*)((nint)(&enumerator)))->Current);
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
			s_availableByShader.Clear();
			((HashSet<Material>)(s_availableMaterials)).Clear();
			((HashSet<Material>)(s_rentedMaterials)).Clear();
			CreatedCount = 0;
			MissCount = 0;
			PeakRentedCount = 0;
		}

		private static Material CreateMaterial(Material source)
		{
			Material result = new Material(source);
			CreatedCount += 1;
			return result;
		}

		private static void CopyProperties(Material target, Material source)
		{
			((Material)(target)).CopyPropertiesFromMaterial((Material)(source));
		}

		private static Stack<Material> GetOrCreatePool(Shader shader)
		{
			if (s_availableByShader.TryGetValue(shader, out var value))
			{
				return value;
			}
			value = new Stack<Material>();
			s_availableByShader.Add(shader, value);
			return value;
		}

		private static Material TakeAvailableMaterial(Stack<Material> pool)
		{
			while (pool.Count > 0)
			{
				Material material = pool.Pop();
				((HashSet<Material>)(s_availableMaterials)).Remove((Material)(material));
				if ((UnityEngine.Object)(material) != (UnityEngine.Object)(null))
				{
					return material;
				}
			}
			return null;
		}

		private static void RemoveDestroyedMaterialsFromTop(Stack<Material> pool)
		{
			while (pool.Count > 0 && (UnityEngine.Object)(pool.Peek()) == (UnityEngine.Object)(null))
			{
				Material material = pool.Pop();
				((HashSet<Material>)(s_availableMaterials)).Remove((Material)(material));
			}
		}

		private static void DestroyMaterial(Material material)
		{
			if (!(UnityEngine.Object)(material) == (UnityEngine.Object)(null))
			{
				UnityEngine.Object.Destroy((UnityEngine.Object)(material));
			}
		}
	}
}
