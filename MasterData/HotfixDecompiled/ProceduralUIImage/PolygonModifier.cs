[ModifierID("多边形")]
public class PolygonModifier : ProceduralImageModifier
{
	[SerializeField]
	private List<Vector2> points = new List<Vector2>
	{
		new Vector2(0.5f, 1f),
		new Vector2(0f, 0f),
		new Vector2(1f, 0f)
	};

	public List<Vector2> Points
	{
		get
		{
			if (WrappersManagerImpl.IsPatched(12))
			{
				return WrappersManagerImpl.GetPatch(12).__Gen_Wrap_11(this);
			}
			return points;
		}
		set
		{
			if (WrappersManagerImpl.IsPatched(13))
			{
				WrappersManagerImpl.GetPatch(13).__Gen_Wrap_12(this, value);
				return;
			}
			points = value;
			Graphic graphic = _Graphic;
			if (graphic != null)
			{
				graphic.SetVerticesDirty();
			}
		}
	}

	public override Vector4 CalculateRadius(Rect imageRect)
	{
		if (WrappersManagerImpl.IsPatched(14))
		{
			return WrappersManagerImpl.GetPatch(14).__Gen_Wrap_5(this, imageRect);
		}
		return Vector4.zero;
	}

	private void Awake()
	{
		if (WrappersManagerImpl.IsPatched(15))
		{
			WrappersManagerImpl.GetPatch(15).__Gen_Wrap_6(this);
		}
		else
		{
			hideFlags = HideFlags.HideInInspector;
		}
	}

	private void OnEnable()
	{
		if (WrappersManagerImpl.IsPatched(16))
		{
			WrappersManagerImpl.GetPatch(16).__Gen_Wrap_6(this);
		}
		else
		{
			hideFlags = HideFlags.HideInInspector;
		}
	}
}
