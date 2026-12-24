public static class EmptySprite
{
	private static Sprite instance;

	public static Sprite Get()
	{
		if (WrappersManagerImpl.IsPatched(0))
		{
			return WrappersManagerImpl.GetPatch(0).__Gen_Wrap_0();
		}
		if (instance == null)
		{
			instance = Resources.Load<Sprite>("procedural_ui_image_default_sprite");
		}
		return instance;
	}

	public static bool IsEmptySprite(Sprite s)
	{
		if (WrappersManagerImpl.IsPatched(1))
		{
			return WrappersManagerImpl.GetPatch(1).__Gen_Wrap_1(s);
		}
		if (Get() == s)
		{
			return true;
		}
		return false;
	}
}
