namespace Spine.Unity
{
	public class MeshRendererBuffers : IDisposable
	{
		public class SmartMesh : IDisposable
		{
			public Mesh mesh = SpineMesh.NewSkeletonMesh();

			public SkeletonRendererInstruction instructionUsed = new SkeletonRendererInstruction();

			public void Clear()
			{
				mesh.Clear();
				instructionUsed.Clear();
			}

			public void Dispose()
			{
				if (mesh != null)
				{
					UnityEngine.Object.Destroy(mesh);
				}
				mesh = null;
			}
		}

		private DoubleBuffered<SmartMesh> doubleBufferedMesh;

		internal readonly ExposedList<Material> submeshMaterials = new ExposedList<Material>();

		internal Material[] sharedMaterials = new Material[0];

		internal int previousMaterialHash;

		public void Initialize()
		{
			if (doubleBufferedMesh != null)
			{
				doubleBufferedMesh.GetNext().Clear();
				doubleBufferedMesh.GetNext().Clear();
				submeshMaterials.Clear();
			}
			else
			{
				doubleBufferedMesh = new DoubleBuffered<SmartMesh>();
			}
		}

		public void GatherMaterialsFromInstructions(ExposedList<SubmeshInstruction> instructions, out bool materialsChanged)
		{
			int count = instructions.Count;
			if (count > submeshMaterials.Items.Length)
			{
				Array.Resize(ref submeshMaterials.Items, count);
			}
			submeshMaterials.Count = count;
			Material[] items = submeshMaterials.Items;
			SubmeshInstruction[] items2 = instructions.Items;
			for (int i = 0; i < count; i++)
			{
				items[i] = items2[i].material;
			}
			materialsChanged = EvaluateMaterialsChanged();
		}

		public Material[] UpdateSharedMaterialsArray()
		{
			if (submeshMaterials.Count == sharedMaterials.Length)
			{
				submeshMaterials.CopyTo(sharedMaterials);
			}
			else
			{
				sharedMaterials = submeshMaterials.ToArray();
			}
			return sharedMaterials;
		}

		public SmartMesh GetCurrentMesh()
		{
			return doubleBufferedMesh.GetCurrent();
		}

		public SmartMesh GetNextMesh()
		{
			return doubleBufferedMesh.GetNext();
		}

		public void Clear()
		{
			sharedMaterials = new Material[0];
			submeshMaterials.Clear();
		}

		public void Dispose()
		{
			if (doubleBufferedMesh != null)
			{
				doubleBufferedMesh.GetNext().Dispose();
				doubleBufferedMesh.GetNext().Dispose();
				doubleBufferedMesh = null;
			}
		}

		protected bool EvaluateMaterialsChanged()
		{
			int num = 0;
			int count = submeshMaterials.Count;
			Material[] items = submeshMaterials.Items;
			for (int i = 0; i < count; i++)
			{
				Material material = items[i];
				if (!(material == null))
				{
					int num2 = material.GetHashCode() * (i + 1);
					num += num2;
				}
			}
			bool flag = previousMaterialHash != num;
			previousMaterialHash = num;
			if (!flag)
			{
				return sharedMaterials.Length != count;
			}
			return true;
		}
	}
}
