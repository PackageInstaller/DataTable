namespace UnityEngine.UI.ProceduralImage
{
	[DisallowMultipleComponent]
	public abstract class ProceduralImageModifier : MonoBehaviour
	{
		protected Graphic graphic;

		protected Graphic _Graphic
		{
			get
			{
				if (WrappersManagerImpl.IsPatched(4))
				{
					return WrappersManagerImpl.GetPatch(4).__Gen_Wrap_3(this);
				}
				if (graphic == null)
				{
					graphic = GetComponent<Graphic>();
				}
				return graphic;
			}
		}

		public abstract Vector4 CalculateRadius(Rect imageRect);
	}
}
