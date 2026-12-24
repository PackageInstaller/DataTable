namespace Spine.Unity
{
	[HelpURL("https://esotericsoftware.com/spine-unity-utility-components#SkeletonRenderSeparator")]
	[RequireComponent(typeof(MeshRenderer), typeof(MeshFilter))]
	public class SkeletonPartsRenderer : MonoBehaviour
	{
		public delegate void SkeletonPartsRendererDelegate(SkeletonPartsRenderer skeletonPartsRenderer);

		private MeshGenerator meshGenerator;

		private MeshRenderer meshRenderer;

		private MeshFilter meshFilter;

		private MeshRendererBuffers buffers;

		private SkeletonRendererInstruction currentInstructions = new SkeletonRendererInstruction();

		public MeshGenerator MeshGenerator
		{
			get
			{
				LazyIntialize();
				return meshGenerator;
			}
		}

		public MeshRenderer MeshRenderer
		{
			get
			{
				LazyIntialize();
				return meshRenderer;
			}
		}

		public MeshFilter MeshFilter
		{
			get
			{
				LazyIntialize();
				return meshFilter;
			}
		}

		public event SkeletonPartsRendererDelegate OnMeshAndMaterialsUpdated;

		private void LazyIntialize()
		{
			if (buffers == null)
			{
				buffers = new MeshRendererBuffers();
				buffers.Initialize();
				if (meshGenerator == null)
				{
					meshGenerator = new MeshGenerator();
					meshFilter = GetComponent<MeshFilter>();
					meshRenderer = GetComponent<MeshRenderer>();
					currentInstructions.Clear();
				}
			}
		}

		private void OnDestroy()
		{
			if (buffers != null)
			{
				buffers.Dispose();
			}
		}

		public void ClearMesh()
		{
			LazyIntialize();
			meshFilter.sharedMesh = null;
		}

		public void RenderParts(SkeletonRenderer skeletonRenderer, ExposedList<SubmeshInstruction> instructions, int startSubmesh, int endSubmesh, bool materialsNeedUpdate = false)
		{
			LazyIntialize();
			MeshRendererBuffers.SmartMesh nextMesh = buffers.GetNextMesh();
			currentInstructions.SetWithSubset(instructions, startSubmesh, endSubmesh);
			bool flag = SkeletonRendererInstruction.GeometryNotEqual(currentInstructions, nextMesh.instructionUsed);
			SubmeshInstruction[] items = currentInstructions.submeshInstructions.Items;
			meshGenerator.Begin();
			if (currentInstructions.hasActiveClipping)
			{
				for (int i = 0; i < currentInstructions.submeshInstructions.Count; i++)
				{
					meshGenerator.AddSubmesh(items[i], flag);
				}
			}
			else
			{
				meshGenerator.BuildMeshWithArrays(currentInstructions, flag);
			}
			buffers.GatherMaterialsFromInstructions(currentInstructions.submeshInstructions, out var materialsChanged);
			Mesh mesh = nextMesh.mesh;
			if (meshGenerator.VertexCount <= 0)
			{
				flag = false;
				mesh.Clear();
			}
			else
			{
				meshGenerator.FillVertexData(mesh);
				if (flag)
				{
					meshGenerator.FillTriangles(mesh);
				}
				if (flag | materialsChanged | materialsNeedUpdate)
				{
					Material[] sharedMaterials = buffers.UpdateSharedMaterialsArray();
					if ((bool)skeletonRenderer)
					{
						skeletonRenderer.ConfigureMaterials(sharedMaterials, currentInstructions.submeshInstructions);
					}
					meshRenderer.sharedMaterials = sharedMaterials;
				}
				meshGenerator.FillLateVertexData(mesh);
			}
			meshFilter.sharedMesh = mesh;
			nextMesh.instructionUsed.Set(currentInstructions);
			if (OnMeshAndMaterialsUpdated != null)
			{
				OnMeshAndMaterialsUpdated(this);
			}
		}

		public void SetPropertyBlock(MaterialPropertyBlock block)
		{
			LazyIntialize();
			meshRenderer.SetPropertyBlock(block);
		}

		public static SkeletonPartsRenderer NewPartsRendererGameObject(Transform parent, string name, int sortingOrder = 0)
		{
			GameObject gameObject = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
			gameObject.transform.SetParent(parent, worldPositionStays: false);
			SkeletonPartsRenderer skeletonPartsRenderer = gameObject.AddComponent<SkeletonPartsRenderer>();
			skeletonPartsRenderer.MeshRenderer.sortingOrder = sortingOrder;
			return skeletonPartsRenderer;
		}
	}
}
