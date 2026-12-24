namespace UnityEngine.Rendering.Universal
{
	internal class DecalDrawScreenSpaceSystem : DecalDrawSystem
	{
		public DecalDrawScreenSpaceSystem(DecalEntityManager entityManager)
			: base("DecalDrawScreenSpaceSystem.Execute", entityManager)
		{
		}

		protected override int GetPassIndex(DecalCachedChunk decalCachedChunk)
		{
			if (WrappersManagerImpl.IsPatched(1575))
			{
				return WrappersManagerImpl.GetPatch(1575).__Gen_Wrap_151(this, decalCachedChunk);
			}
			return decalCachedChunk.passIndexScreenSpace;
		}
	}
}
