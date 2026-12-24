namespace VGame.YIUI.BattleJumpText
{
	[Event(SceneType.Current)]
	public class BuffGainJumpTextEvent : AEvent<Evt_ShowBuffGainJumpText>
	{
		protected override void Run(Scene scene, Evt_ShowBuffGainJumpText evt)
		{
			Icon icon = default;
						goto __obf_state_1032_default;
			__obf_state_1032_default:
				icon = ((TbIcon)(((Tables)(CfgManager.tables)).TbIcon)).GetByName((string)(evt.Icon));
				if (icon != null)
				{
					goto __obf_state_1032_1;
				}
				goto IL_0058;
			__obf_state_1032_3:
				Log.LogError((string)(ZString.Format((string)("evt.Icon is null:{0}"), (string)(evt.Icon))));
				return;
			__obf_state_1032_1:
				if (((Icon)(icon)).BuffSource.HasValue)
				{
					goto __obf_state_1032_2;
				}
				goto IL_0058;
			__obf_state_1032_2:
				{
					YIUI_BattleJumpTextComponent yIUI_BattleJumpTextComponent = ((YIUIComponent)(YIUIComponent.Instance)).GetUIComponent<YIUI_BattleJumpTextComponent>();
					JumpTextData jumpTextData = new JumpTextData();
					((JumpTextData)(jumpTextData)).Type = (JumpTextType)(10);
					jumpTextData.BuffSource = (BuffSource)ExprUtility.Multiply((-1691519837), (0));
					jumpTextData.Icon = evt.Icon;
					((YIUI_BattleJumpTextComponent)(yIUI_BattleJumpTextComponent)).SetNewJumpTextDataProp((JumpTextData)(jumpTextData));
					return;
				}
			IL_0058:
				goto __obf_state_1032_3;


		}
	}
}
