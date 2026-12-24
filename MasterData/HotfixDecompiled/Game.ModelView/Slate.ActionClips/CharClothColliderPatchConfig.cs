namespace Slate.ActionClips
{
	[Serializable]
	public class CharClothColliderPatchConfig
	{
		[Tooltip("勾选后，在此片段生效期间暂停该角色的场景碰撞壳与近邻道具自动碰撞注入。")]
		public bool suppressAutoColliders;

		[Tooltip("勾选后，片段结束时暂不销毁碰撞体，统一在当前演出停止时自动回收（绝不泄漏至对象池）。")]
		public bool keepUntilCutsceneEnd;

		public List<ClothProxyVolumeItem> proxyVolumes = new List<ClothProxyVolumeItem>();
	}
}
