namespace VGame.YIUI.BattleTopHud
{
	public sealed class OurPlayerHead : OurPlayerHeadBase
	{
		private int _teamId;

		protected override void Initialize()
		{
		}

		protected override void Start()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		public unsafe void SetTeam(BattleWorldSnapshot snapshot, int teamId, TeamColor teamColor)
		{
			if (snapshot == null || teamId == 0)
			{
				return;
			}
			int num4 = default;
			BattleWorldTeam battleWorldTeam = default;
			int num5 = default;
			int num2 = default;
			int num3 = default;
						goto __obf_state_942_default;
			__obf_state_942_0:
				num4 = ((BattleWorldSnapshot)(snapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)(&battleWorldTeam)), (0));
				if (num4 == 0)
				{
					return;
				}
				goto __obf_state_942_1;
			__obf_state_942_7:
				num5 = ((BattleWorldSnapshot)(snapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)(&battleWorldTeam)), (2));
				if (num5 != 0)
				{
					goto __obf_state_942_6;
				}
				return;
			__obf_state_942_6:
				((Item_Head_Small)(((OurPlayerHeadBase)(this)).u_UIItem_Head_Small_2)).SetIsEmpty((((byte)(0))) != 0);
				((Item_Head_Small)(((OurPlayerHeadBase)(this)).u_UIItem_Head_Small_2)).SetData((BattleWorldSnapshot)(snapshot), (teamId), (num5), (TeamColor)((int)teamColor));
				return;
			__obf_state_942_1:
				((Item_Head_Big)(((OurPlayerHeadBase)(this)).u_UIItem_Head_Big)).SetIsEmpty((((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0);
				((Item_Head_Big)(((OurPlayerHeadBase)(this)).u_UIItem_Head_Big)).SetData((BattleWorldSnapshot)(snapshot), (teamId), (num4), (TeamColor)((int)teamColor));
				((Item_Head_Small)(((OurPlayerHeadBase)(this)).u_UIItem_Head_Small_1)).SetIsEmpty((((byte)(1))) != 0);
				((Item_Head_Small)(((OurPlayerHeadBase)(this)).u_UIItem_Head_Small_2)).SetIsEmpty((((byte)(1))) != 0);
				if (battleWorldTeam.MemberCount > ExprUtility.Xor((-2097817526), (-2097817525)))
				{
					goto __obf_state_942_3;
				}
				goto IL_01f2;
			__obf_state_942_3:
				num2 = ((BattleWorldSnapshot)(snapshot)).MemberAt(in *(BattleWorldTeam*)((UIntPtr)(&battleWorldTeam)), (1));
				if (num2 != 0)
				{
					goto __obf_state_942_5;
				}
				goto IL_01f2;
			__obf_state_942_4:
				if (battleWorldTeam.MemberCount > 2)
				{
					goto __obf_state_942_7;
				}
				return;
			__obf_state_942_2:
				battleWorldTeam = ((BattleWorldSnapshot)(snapshot)).TeamAt((num3));
				if (battleWorldTeam.MemberCount > 0)
				{
					goto __obf_state_942_0;
				}
				return;
			__obf_state_942_default:
				_teamId = teamId;
				num3 = ((BattleWorldSnapshot)(snapshot)).TeamIndexOf((teamId));
				if (num3 < 0)
				{
					return;
				}
				goto __obf_state_942_2;
			__obf_state_942_5:
				{
					((Item_Head_Small)(((OurPlayerHeadBase)(this)).u_UIItem_Head_Small_1)).SetIsEmpty((((byte)(0))) != 0);
					((Item_Head_Small)(((OurPlayerHeadBase)(this)).u_UIItem_Head_Small_1)).SetData((BattleWorldSnapshot)(snapshot), (teamId), (num2), (TeamColor)((int)teamColor));
					goto IL_01f2;
				}
			IL_01f2:
				goto __obf_state_942_4;


		}
	}
}
