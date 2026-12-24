namespace UnityEngine.Rendering.Universal
{
	internal class DecalDrawFowardEmissiveSystem : DecalDrawSystem
	{
		public DecalDrawFowardEmissiveSystem(DecalEntityManager entityManager)
			: base("DecalDrawFowardEmissiveSystem.Execute", entityManager)
		{
		}

		protected override int GetPassIndex(DecalCachedChunk decalCachedChunk)
		{
			if (WrappersManagerImpl.IsPatched(1457))
			{
				return WrappersManagerImpl.GetPatch(1457).__Gen_Wrap_151(this, decalCachedChunk);
			}
			return decalCachedChunk.passIndexEmissive;
		}
	}
}
