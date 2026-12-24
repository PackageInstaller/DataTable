namespace MagicaCloth2
{
	[HelpURL("https://magicasoft.jp/en/mc2_spherecollidercomponent/")]
	[AddComponentMenu("MagicaCloth2/MagicaSphereCollider")]
	public class MagicaSphereCollider : ColliderComponent
	{
		public override ColliderManager.ColliderType GetColliderType()
		{
			if (WrappersManagerImpl.IsPatched(3))
			{
				return WrappersManagerImpl.GetPatch(3).__Gen_Wrap_0(this);
			}
			return ColliderManager.ColliderType.Sphere;
		}

		public override void DataValidate()
		{
			if (WrappersManagerImpl.IsPatched(4))
			{
				WrappersManagerImpl.GetPatch(4).__Gen_Wrap_1(this);
			}
			else
			{
				size.x = Mathf.Max(size.x, 0.001f);
			}
		}

		public void SetSize(float radius)
		{
			if (WrappersManagerImpl.IsPatched(5))
			{
				WrappersManagerImpl.GetPatch(5).__Gen_Wrap_2(this, radius);
			}
			else
			{
				SetSize(new Vector3(radius, 0f, 0f));
			}
		}
	}
}
