namespace MagicaCloth2
{
	public static class MeshUtility
	{
		public static Mesh GetSharedMesh(Renderer ren)
		{
			if (WrappersManagerImpl.IsPatched(23))
			{
				return WrappersManagerImpl.GetPatch(23).__Gen_Wrap_11(ren);
			}
			if (ren == null)
			{
				return null;
			}
			if (ren is SkinnedMeshRenderer)
			{
				return (ren as SkinnedMeshRenderer).sharedMesh;
			}
			MeshFilter component = ren.GetComponent<MeshFilter>();
			if (component == null)
			{
				UnityEngine.Debug.LogError("Not found MeshFilter!");
				return null;
			}
			return component.sharedMesh;
		}

		public static bool SetMesh(Renderer ren, Mesh mesh, Transform[] skinBones = null)
		{
			if (WrappersManagerImpl.IsPatched(24))
			{
				return WrappersManagerImpl.GetPatch(24).__Gen_Wrap_12(ren, mesh, skinBones);
			}
			if (ren is SkinnedMeshRenderer)
			{
				SkinnedMeshRenderer skinnedMeshRenderer = ren as SkinnedMeshRenderer;
				skinnedMeshRenderer.sharedMesh = mesh;
				if (skinBones != null && skinBones.Length != 0)
				{
					skinnedMeshRenderer.bones = skinBones;
				}
			}
			else
			{
				MeshFilter component = ren.GetComponent<MeshFilter>();
				if (component == null)
				{
					UnityEngine.Debug.LogError("Not found MeshFilter!");
					return false;
				}
				component.mesh = mesh;
			}
			return true;
		}

		public static int GetTransformCount(Renderer ren)
		{
			if (WrappersManagerImpl.IsPatched(25))
			{
				return WrappersManagerImpl.GetPatch(25).__Gen_Wrap_13(ren);
			}
			int num = 0;
			if ((bool)ren)
			{
				num++;
				if (ren is SkinnedMeshRenderer)
				{
					SkinnedMeshRenderer skinnedMeshRenderer = ren as SkinnedMeshRenderer;
					num++;
					num += skinnedMeshRenderer.bones?.Length ?? 0;
				}
			}
			return num;
		}
	}
}
