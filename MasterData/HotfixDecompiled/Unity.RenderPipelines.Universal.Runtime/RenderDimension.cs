internal struct RenderDimension : IDimension
{
	public int width { get; set; }

	public int height { get; set; }

	public RenderDimension renderDimension
	{
		get
		{
			if (WrappersManagerImpl.IsPatched(5))
			{
				return WrappersManagerImpl.GetPatch(5).__Gen_Wrap_2(ref this);
			}
			return this;
		}
	}

	public RenderDimension(int width, int height)
	{
		this = default;
		this.width = width;
		this.height = height;
	}
}
