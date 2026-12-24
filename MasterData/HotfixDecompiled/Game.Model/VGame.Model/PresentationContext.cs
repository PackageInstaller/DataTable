namespace VGame.Model
{
	[FriendOf(typeof(DelayedNotificationComponent))]
	public class PresentationContext
	{
		public DelayedNotificationComponent Comp;

		public ENotificationScopeType Scope;

		public long Generation;

		public Dictionary<string, object> Bag;

		public bool IsValid
		{
			get
			{
								goto __obf_state_1192_default;
				__obf_state_1192_3:
					return Comp.Generation == Generation;
				__obf_state_1192_1:
					if (Comp.CurrentScope == Scope)
					{
						goto __obf_state_1192_3;
					}
					goto IL_0057;
				__obf_state_1192_default:
					if (Comp != null)
					{
						goto __obf_state_1192_1;
					}
					goto IL_0057;
				__obf_state_1192_0:
					{
						return (byte)(0) != 0;
					}
				IL_0057:
					goto __obf_state_1192_0;


			}
		}
	}
}
