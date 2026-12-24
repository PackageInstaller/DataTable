[ModifierID("Uniform")]
public class UniformModifier : ProceduralImageModifier
{
	[SerializeField]
	private float radius;

	public float Radius
	{
		get
		{
			if (WrappersManagerImpl.IsPatched(18))
			{
				return WrappersManagerImpl.GetPatch(18).__Gen_Wrap_7(this);
			}
			return radius;
		}
		set
		{
			if (WrappersManagerImpl.IsPatched(19))
			{
				WrappersManagerImpl.GetPatch(19).__Gen_Wrap_8(this, value);
				return;
			}
			radius = value;
			_Graphic.SetVerticesDirty();
		}
	}

	public override Vector4 CalculateRadius(Rect imageRect)
	{
		if (WrappersManagerImpl.IsPatched(20))
		{
			return WrappersManagerImpl.GetPatch(20).__Gen_Wrap_5(this, imageRect);
		}
		float num = radius;
		return new Vector4(num, num, num, num);
	}
}
