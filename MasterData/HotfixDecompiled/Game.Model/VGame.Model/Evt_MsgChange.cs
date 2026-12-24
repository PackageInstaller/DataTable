namespace VGame.Model
{
	public struct Evt_MsgChange
	{
		public ulong ChangeMsgId;

		public PhoneTxt NewMsg;

		public bool NeedConfirmSeen;
	}
}
