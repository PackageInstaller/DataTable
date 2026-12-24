namespace UnityEngine.Rendering
{
	public abstract class RenderPipelineResources : ScriptableObject
	{
		protected virtual string packagePath
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1244))
				{
					return WrappersManagerImpl.GetPatch(1244).__Gen_Wrap_70(this);
				}
				return null;
			}
		}

		internal string packagePath_Internal
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(1245))
				{
					return WrappersManagerImpl.GetPatch(1245).__Gen_Wrap_70(this);
				}
				return packagePath;
			}
		}
	}
}
