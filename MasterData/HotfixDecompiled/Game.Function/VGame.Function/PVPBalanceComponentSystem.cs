namespace VGame.Function
{
	[FriendOf(typeof(PVPArenaComponent))]
	[FriendOf(typeof(PVPBalanceComponent))]
	public static class PVPBalanceComponentSystem
	{
		[FriendOf(typeof(PVPBalanceComponent))]
		public class PVPBalanceComponentAwakeSystem : AwakeSystem<PVPBalanceComponent>
		{
			protected override void Awake(PVPBalanceComponent self)
			{
				self.IPCharacters = new List<PVPIPCharacterData>();
				self.RandomCharacters = new List<PVPIPCharacterData>();
				self.InitialCardIds = new List<int>();
				self.SelectedSlots = new List<PVPCharacterSelectSlotData>();
				CCommon cCommon = ((TbCommon)(((Tables)(CfgManager.tables)).TbCommon)).DataList[0];
				((PVPBalanceComponent)(self)).TicketConsumeCount = (((CCommon)(cCommon)).TicketITemCnt);
				((PVPBalanceComponent)(self)).TicketItemId = (((CCommon)(cCommon)).TicketItemID);
				Log.Info((string)("[Balance] Awake"));
			}
		}

		public class PVPBalanceComponentDestroySystem : DestroySystem<PVPBalanceComponent>
		{
			protected override void Destroy(PVPBalanceComponent self)
			{
				Log.Info((string)("[Balance] Destroy"));
			}
		}
	}
}
