namespace VGame.YIUI.PVPSelectCharacter
{
	[FriendOf(typeof(YIUI_PVPSelectCharacterComponent))]
	public class YIUI_PVPSelectCharacterComponentDestroySystem : DestroySystem<YIUI_PVPSelectCharacterComponent>
	{
		protected override void Destroy(YIUI_PVPSelectCharacterComponent self)
		{
			((YIUI_PVPSelectCharacterComponent)(self)).ResetSelectState();
		}
	}
}
