namespace Lens.Gameplay.Home;

public static class FrameUpdateableAdapter
{
	public static IFrameUpdateable CreateHomePetAdapter(HomePet pet)
	{
		return new FrameUpdateableWrapper<HomePet>(pet, (HomePet p) =>
		{
			p.Update();
		});
	}

	public static IFrameUpdateable CreateHomeBlockAdapter(BaseHomeBlock block)
	{
		return new FrameUpdateableWrapper<BaseHomeBlock>(block, (BaseHomeBlock b) =>
		{
			b.OnUpdate();
		});
	}

	public static IFrameUpdateable CreateHomeBuildAdapter(BaseHomeBuild build)
	{
		return new FrameUpdateableWrapper<BaseHomeBuild>(build, (BaseHomeBuild b) =>
		{
			b.OnUpdate();
		});
	}
}
