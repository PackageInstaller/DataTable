namespace MagicaCloth2
{
	[AddComponentMenu("MagicaCloth2/MagicaBoxCollider")]
	public class MagicaBoxCollider : ColliderComponent
	{
		public override ColliderManager.ColliderType GetColliderType()
		{
			if (WrappersManagerImpl.IsPatched(0))
			{
				return WrappersManagerImpl.GetPatch(0).__Gen_Wrap_0(this);
			}
			return ColliderManager.ColliderType.Box;
		}

		protected virtual void Reset()
		{
			if (WrappersManagerImpl.IsPatched(1))
			{
				WrappersManagerImpl.GetPatch(1).__Gen_Wrap_1(this);
			}
			else
			{
				size = new Vector3(0.1f, 0.1f, 0.1f);
			}
		}

		public override void DataValidate()
		{
			if (WrappersManagerImpl.IsPatched(2))
			{
				WrappersManagerImpl.GetPatch(2).__Gen_Wrap_1(this);
				return;
			}
			size.x = Mathf.Max(size.x, 0.001f);
			size.y = Mathf.Max(size.y, 0.001f);
			size.z = Mathf.Max(size.z, 0.001f);
		}
	}
}
