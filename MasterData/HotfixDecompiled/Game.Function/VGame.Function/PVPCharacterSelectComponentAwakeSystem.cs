namespace VGame.Function
{
	[FriendOf(typeof(PVPCharacterSelectComponent))]
	public class PVPCharacterSelectComponentAwakeSystem : AwakeSystem<PVPCharacterSelectComponent>
	{
		protected override void Awake(PVPCharacterSelectComponent self)
		{
			((PVPCharacterSelectComponent)(self)).SelectedSlots = (List<PVPCharacterSelectSlotData>)(new List<PVPCharacterSelectSlotData>());
			((PVPCharacterSelectComponent)(self)).CurrentSlotIndex = (0);
			((PVPCharacterSelectComponent)(self)).TotalSlots = (3);
			((PVPCharacterSelectComponent)(self)).PendingIpId = (0);
			((PVPCharacterSelectComponent)(self)).PendingVtypeId = (ExprUtility.Multiply((-1691519837), (0)));
			((PVPCharacterSelectComponent)(self)).PendingStyleId = (0);
			((PVPCharacterSelectComponent)(self)).PendingInitialCardIds = (List<int>)(new List<int>());
			((PVPCharacterSelectComponent)(self)).IsWaitingServerResponse = (((byte)(0))) != 0;
			((PVPCharacterSelectComponent)(self)).SelectStartTime = (((TimeInfo)(Singleton<TimeInfo>.Instance)).ClientNow());
			((PVPCharacterSelectComponent)(self)).SelectTimeout = (0x23965891 ^ 597055631);
		}
	}
}
