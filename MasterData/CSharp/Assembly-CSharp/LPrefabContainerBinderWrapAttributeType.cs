using Lens.Framework.UI;

[BinderParams(typeof(LPrefabContainer))]
public enum LPrefabContainerBinderWrapAttributeType
{
	offset = 10001,
	euler = 20001,
	scale = 30001,
	isAsync = 40003,
	layer = 50005,
	parentName = 60005,
	prefabName = 70005,
	enabled = 80003,
	prefabActive = 90003,
	onLoaded = 100100
}
