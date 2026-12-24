namespace VGame.Function
{
	[Invoke(206)]
	[FriendOf(typeof(LocalStorageComponent))]
	public class LocalStorageAccountFlushTimer : ATimer<LocalStorageComponent>
	{
		protected override void Run(LocalStorageComponent self)
		{
			if (self == null)
			{
				return;
			}
						goto __obf_state_110_default;
			__obf_state_110_2:
				if (self.IsAccountPrefsDirty)
				{
					goto __obf_state_110_1;
				}
				return;
			__obf_state_110_default:
				if (((Entity)(self)).IsDisposed)
				{
					return;
				}
				goto __obf_state_110_2;
			__obf_state_110_1:
				((LocalStorageComponent)(self)).FlushAccountPrefs();
				return;


		}
	}
}
