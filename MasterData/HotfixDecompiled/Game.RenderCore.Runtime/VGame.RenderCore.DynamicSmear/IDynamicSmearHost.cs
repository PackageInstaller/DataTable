namespace VGame.RenderCore.DynamicSmear
{
	public interface IDynamicSmearHost
	{
		bool Enabled { get; set; }

		Transform Root { get; }

		DynamicSmearProfile Profile { get; set; }

		DynamicSmearBinding Binding { get; set; }
	}
}
