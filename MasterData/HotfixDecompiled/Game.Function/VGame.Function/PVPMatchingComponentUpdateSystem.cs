namespace VGame.Function
{
	[FriendOf(typeof(PVPMatchComponent))]
	public class PVPMatchingComponentUpdateSystem : UpdateSystem<PVPMatchComponent>
	{
		protected override void Update(PVPMatchComponent self)
		{
						goto __obf_state_135_default;
			__obf_state_135_0:
				((PVPMatchComponent)(self)).OnMatchTimeout();
				return;
			__obf_state_135_3:
				if (((PVPMatchComponent)(self)).Cancelling)
				{
					return;
				}
				goto __obf_state_135_2;
			__obf_state_135_2:
				if (((PVPMatchComponent)(self)).IsTimeout())
				{
					goto __obf_state_135_0;
				}
				return;
			__obf_state_135_default:
				if (!((PVPArenaComponent)(((Entity)(self)).PVPArenaComp())).IsMatching())
				{
					return;
				}
				goto __obf_state_135_3;


		}
	}
}
