namespace MagicaCloth2
{
	[HelpURL("https://magicasoft.jp/en/mc2_planecollidercomponent/")]
	[AddComponentMenu("MagicaCloth2/MagicaPlaneCollider")]
	public class MagicaPlaneCollider : ColliderComponent
	{
		public override ColliderManager.ColliderType GetColliderType()
		{
			return ColliderManager.ColliderType.Plane;
		}

		public override void DataValidate()
		{
		}
	}
}
