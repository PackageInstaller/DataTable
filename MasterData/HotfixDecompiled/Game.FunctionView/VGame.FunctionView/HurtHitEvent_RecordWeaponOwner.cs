namespace VGame.FunctionView
{
	[Event(SceneType.Current)]
	public class HurtHitEvent_RecordWeaponOwner : AEvent<Evt_HurtHit>
	{
		protected override void Run(Scene scene, Evt_HurtHit args)
		{
			int num = 0;
			UnitView unitView = default;
			while (true)
			{
				switch (num)
				{
				default:
					unitView = UnitViewRegistry.ViewOf((args.DefenderId));
					if (unitView == null)
					{
						return;
					}
					break;
				case 1:
					((UnitView)(unitView)).HurtWeaponOwnerId = (HurtHitEvent_RecordWeaponOwner.WeaponOwnerIdOf((args.AttackerId)));
					return;
				}
				num = 1;
			}
		}

		private static int WeaponOwnerIdOf(int attackerId)
		{
			UnitView unitView = default;
						goto __obf_state_102_default;
			__obf_state_102_default:
				unitView = UnitViewRegistry.ViewOf((attackerId));
				if (unitView != null)
				{
					goto __obf_state_102_2;
				}
				goto IL_004f;
			__obf_state_102_2:
				if (((UnitView)(unitView)).Type == (EEntityType)3)
				{
					goto IL_004f;
				}
				goto __obf_state_102_1;
			__obf_state_102_1:
				{
					return ((UnitView)(unitView)).RootLogicId;
				}
			IL_004f:
				return attackerId;


		}
	}
}
