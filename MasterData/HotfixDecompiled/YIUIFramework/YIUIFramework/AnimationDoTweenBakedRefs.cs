namespace YIUIFramework
{
	[DisallowMultipleComponent]
	public sealed class AnimationDoTweenBakedRefs : MonoBehaviour
	{
		[Serializable]
		public struct AssetEntry
		{
			public DOTweenAnimClipAsset asset;

			public UnityEngine.Object[] curveTargets;

			public UnityEngine.Object[] pointTargets;
		}

		public AssetEntry[] animEntries;
	}
}
