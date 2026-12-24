namespace UnityEngine.Rendering.Universal
{
	internal class DecalDrawGBufferSystem : DecalDrawSystem
	{
		public DecalDrawGBufferSystem(DecalEntityManager entityManager)
			: base("DecalDrawGBufferSystem.Execute", entityManager)
		{
		}

		protected override int GetPassIndex(DecalCachedChunk decalCachedChunk)
		{
			if (WrappersManagerImpl.IsPatched(1558))
			{
				return WrappersManagerImpl.GetPatch(1558).__Gen_Wrap_151(this, decalCachedChunk);
			}
			return decalCachedChunk.passIndexGBuffer;
		}
	}
}
