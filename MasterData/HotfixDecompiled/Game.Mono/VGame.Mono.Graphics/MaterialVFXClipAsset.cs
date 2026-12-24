namespace VGame.Mono.Graphics
{
	public sealed class MaterialVFXClipAsset : ScriptableObject
	{
		[SerializeField]
		public List<CharMaterialController.MaterialType> materialTypes = new List<CharMaterialController.MaterialType> { (CharMaterialController.MaterialType)(0) };

		[SerializeField]
		public bool isDelay;

		[SerializeReference]
		public MaterialClipBaseData clipBaseData = new DissolveClipBaseData();
	}
}
