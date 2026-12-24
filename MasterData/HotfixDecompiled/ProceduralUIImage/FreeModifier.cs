[ModifierID("Free")]
public class FreeModifier : ProceduralImageModifier
{
	[SerializeField]
	private Vector4 radius;

	public Vector4 Radius
	{
		get
		{
			if (WrappersManagerImpl.IsPatched(2))
			{
				return WrappersManagerImpl.GetPatch(2).__Gen_Wrap_2(this);
			}
			return radius;
		}
		set
		{
			if (WrappersManagerImpl.IsPatched(3))
			{
				WrappersManagerImpl.GetPatch(3).__Gen_Wrap_4(this, value);
				return;
			}
			radius = value;
			_Graphic.SetVerticesDirty();
		}
	}

	public override Vector4 CalculateRadius(Rect imageRect)
	{
		if (WrappersManagerImpl.IsPatched(5))
		{
			return WrappersManagerImpl.GetPatch(5).__Gen_Wrap_5(this, imageRect);
		}
		return radius;
	}

	protected void OnValidate()
	{
		if (WrappersManagerImpl.IsPatched(6))
		{
			WrappersManagerImpl.GetPatch(6).__Gen_Wrap_6(this);
			return;
		}
		radius.x = Mathf.Max(0f, radius.x);
		radius.y = Mathf.Max(0f, radius.y);
		radius.z = Mathf.Max(0f, radius.z);
		radius.w = Mathf.Max(0f, radius.w);
		if (_Graphic != null)
		{
			_Graphic.SetVerticesDirty();
		}
	}
}
