namespace VGame.Function
{
	[Invoke(205)]
	[FriendOf(typeof(LocalStorageComponent))]
	public class LocalStorageFlushTimer : ATimer<LocalStorageComponent>
	{
		protected override void Run(LocalStorageComponent self)
		{
			if (self == null)
			{
				return;
			}
						goto __obf_state_109_default;
			__obf_state_109_default:
				if (((Entity)(self)).IsDisposed)
				{
					return;
				}
				goto __obf_state_109_0;
			__obf_state_109_0:
				if (self.IsGlobalPrefsDirty)
				{
					goto __obf_state_109_2;
				}
				return;
			__obf_state_109_2:
				((LocalStorageComponent)(self)).FlushGlobalPrefs();
				return;


		}
	}
}
