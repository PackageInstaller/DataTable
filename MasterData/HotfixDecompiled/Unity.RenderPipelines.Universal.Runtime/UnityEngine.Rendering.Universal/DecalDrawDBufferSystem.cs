namespace UnityEngine.Rendering.Universal
{
	internal class DecalDrawDBufferSystem : DecalDrawSystem
	{
		public DecalDrawDBufferSystem(DecalEntityManager entityManager)
			: base("DecalDrawIntoDBufferSystem.Execute", entityManager)
		{
		}

		protected override int GetPassIndex(DecalCachedChunk decalCachedChunk)
		{
			if (WrappersManagerImpl.IsPatched(1435))
			{
				return WrappersManagerImpl.GetPatch(1435).__Gen_Wrap_151(this, decalCachedChunk);
			}
			return decalCachedChunk.passIndexDBuffer;
		}
	}
}
