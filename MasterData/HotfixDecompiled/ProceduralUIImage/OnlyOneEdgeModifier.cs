[ModifierID("Only One Edge")]
public class OnlyOneEdgeModifier : ProceduralImageModifier
{
	public enum ProceduralImageEdge
	{
		Top,
		Bottom,
		Left,
		Right
	}

	[SerializeField]
	private float radius;

	[SerializeField]
	private ProceduralImageEdge side;

	public float Radius
	{
		get
		{
			if (WrappersManagerImpl.IsPatched(7))
			{
				return WrappersManagerImpl.GetPatch(7).__Gen_Wrap_7(this);
			}
			return radius;
		}
		set
		{
			if (WrappersManagerImpl.IsPatched(8))
			{
				WrappersManagerImpl.GetPatch(8).__Gen_Wrap_8(this, value);
				return;
			}
			radius = value;
			_Graphic.SetVerticesDirty();
		}
	}

	public ProceduralImageEdge Side
	{
		get
		{
			if (WrappersManagerImpl.IsPatched(9))
			{
				return WrappersManagerImpl.GetPatch(9).__Gen_Wrap_9(this);
			}
			return side;
		}
		set
		{
			if (WrappersManagerImpl.IsPatched(10))
			{
				WrappersManagerImpl.GetPatch(10).__Gen_Wrap_10(this, value);
			}
			else
			{
				side = value;
			}
		}
	}

	public override Vector4 CalculateRadius(Rect imageRect)
	{
		if (WrappersManagerImpl.IsPatched(11))
		{
			return WrappersManagerImpl.GetPatch(11).__Gen_Wrap_5(this, imageRect);
		}
		return side switch
		{
			ProceduralImageEdge.Top => new Vector4(radius, radius, 0f, 0f), 
			ProceduralImageEdge.Right => new Vector4(0f, radius, radius, 0f), 
			ProceduralImageEdge.Bottom => new Vector4(0f, 0f, radius, radius), 
			ProceduralImageEdge.Left => new Vector4(radius, 0f, 0f, radius), 
			_ => new Vector4(0f, 0f, 0f, 0f), 
		};
	}
}
