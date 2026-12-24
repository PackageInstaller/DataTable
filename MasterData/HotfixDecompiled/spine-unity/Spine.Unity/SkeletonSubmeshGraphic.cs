namespace Spine.Unity
{
	[RequireComponent(typeof(CanvasRenderer))]
	public class SkeletonSubmeshGraphic : MaskableGraphic
	{
		public override void SetMaterialDirty()
		{
		}

		public override void SetVerticesDirty()
		{
		}

		protected override void OnPopulateMesh(VertexHelper vh)
		{
			vh.Clear();
		}

		protected override void OnDisable()
		{
			base.OnDisable();
			canvasRenderer.cull = true;
		}

		protected override void OnEnable()
		{
			base.OnEnable();
			canvasRenderer.cull = false;
		}

		public Material UpdateModifiedMaterial(Material baseMaterial)
		{
			List<IMaterialModifier> list = CollectionPool<List<IMaterialModifier>, IMaterialModifier>.Get();
			GetComponents(list);
			Material material = baseMaterial;
			for (int i = 0; i < list.Count; i++)
			{
				material = list[i].GetModifiedMaterial(material);
			}
			CollectionPool<List<IMaterialModifier>, IMaterialModifier>.Release(list);
			return material;
		}
	}
}
