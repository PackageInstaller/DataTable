namespace VGame.YIUI.PVPSelectCharacter
{
	[FriendOf(typeof(YIUI_PVPSelectCharacterComponent))]
	public class YIUI_PVPSelectCharacterComponentAwakeSystem : AwakeSystem<YIUI_PVPSelectCharacterComponent>
	{
		protected override void Awake(YIUI_PVPSelectCharacterComponent self)
		{
			((YIUI_PVPSelectCharacterComponent)(self)).ResetSelectState();
		}
	}
}
