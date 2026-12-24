namespace VGame.YIUI.NpcTalk
{
	[FriendOf(typeof(YIUI_NpcTalkComponent))]
	public static class YIUI_NpcTalkComponentSystem
	{
		[EntitySystem]
		public class VGame_YIUI_NpcTalk_YIUI_NpcTalkComponent_AwakeSystem : AwakeSystem<YIUI_NpcTalkComponent>
		{
			protected override void Awake(YIUI_NpcTalkComponent self)
			{
				YIUI_NpcTalkComponentSystem.Awake((YIUI_NpcTalkComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_YIUI_NpcTalk_YIUI_NpcTalkComponent_DestroySystem : DestroySystem<YIUI_NpcTalkComponent>
		{
			protected override void Destroy(YIUI_NpcTalkComponent self)
			{
				YIUI_NpcTalkComponentSystem.Destroy((YIUI_NpcTalkComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this YIUI_NpcTalkComponent self)
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).Register((Action<Evt_NpcTalkSetActive>)(new Action<Evt_NpcTalkSetActive>(self.OnNpcTalkSetActive)));
		}

		[EntitySystem]
		private static void Destroy(this YIUI_NpcTalkComponent self)
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegister((Action<Evt_NpcTalkSetActive>)(new Action<Evt_NpcTalkSetActive>(self.OnNpcTalkSetActive)));
		}

		private static void OnNpcTalkSetActive(this YIUI_NpcTalkComponent self, Evt_NpcTalkSetActive evt_NpcTalkSetActive)
		{
			((BindableProperty<bool>)(self.IsActive)).Value = ((evt_NpcTalkSetActive.Active ? ((byte)1) : ((byte)0))) != 0;
		}
	}
}
