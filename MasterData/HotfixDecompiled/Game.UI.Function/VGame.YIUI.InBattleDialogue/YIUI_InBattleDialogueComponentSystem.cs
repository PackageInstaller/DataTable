namespace VGame.YIUI.InBattleDialogue
{
	[FriendOf(typeof(YIUI_InBattleDialogueComponent))]
	public static class YIUI_InBattleDialogueComponentSystem
	{
		[EntitySystem]
		public class VGame_YIUI_InBattleDialogue_YIUI_InBattleDialogueComponent_AwakeSystem : AwakeSystem<YIUI_InBattleDialogueComponent>
		{
			protected override void Awake(YIUI_InBattleDialogueComponent self)
			{
				YIUI_InBattleDialogueComponentSystem.Awake((YIUI_InBattleDialogueComponent)(self));
			}
		}

		[EntitySystem]
		public class VGame_YIUI_InBattleDialogue_YIUI_InBattleDialogueComponent_DestroySystem : DestroySystem<YIUI_InBattleDialogueComponent>
		{
			protected override void Destroy(YIUI_InBattleDialogueComponent self)
			{
				YIUI_InBattleDialogueComponentSystem.Destroy((YIUI_InBattleDialogueComponent)(self));
			}
		}

		[EntitySystem]
		private static void Awake(this YIUI_InBattleDialogueComponent self)
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).Register((Action<Evt_ClearInBattleDialogueCachedData>)(new Action<Evt_ClearInBattleDialogueCachedData>(self.OnClearCachedData)));
		}

		[EntitySystem]
		private static void Destroy(this YIUI_InBattleDialogueComponent self)
		{
			((EventDispatcherComponent)(((Entity)(YIUIComponent.ClientScene)).GetComponent<EventDispatcherComponent>())).UnRegister((Action<Evt_ClearInBattleDialogueCachedData>)(new Action<Evt_ClearInBattleDialogueCachedData>(self.OnClearCachedData)));
		}

		public static void OnClearCachedData(this YIUI_InBattleDialogueComponent self, Evt_ClearInBattleDialogueCachedData evt_ClearCachedData)
		{
			((YIUI_InBattleDialogueComponent)(self)).ClearCachedData();
		}

		public static void ClearCachedData(this YIUI_InBattleDialogueComponent self)
		{
			UnityEngine.Debug.Log(("InBattleDialogueComponent: Clearing Cached data"));
			self.CurrentType = (UIType)3;
			self._speakers = null;
			self._playerTeam = null;
			self._enemyTeam = null;
			self.LastDialogue = null;
			self.LastSpeakerName = null;
			self.LastSpeakerSlot = -1;
			self.CallingPhonePickedUp = (byte)(0) != 0;
			self.IsExplainClosed = (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
			self.AvatarInitialized = (byte)(0) != 0;
			self.CommuStatus.Clear();
		}
	}
}
