namespace VGame.YIUI.BattleJumpText
{
	public class JumpTextTypeHelper
	{
		private static Dictionary<JumpTextType, string> pathDic = new Dictionary<JumpTextType, string>
		{
			{
				(JumpTextType)(10),
				"VGameUI/BattleJumpText/Prefabs/BattleJumpTextItem_BuffGain_New.prefab"
			},
			{
				(JumpTextType)8,
				"VGameUI/BattleJumpText/Prefabs/BattleJumpTextItem_NumericalGainCRP_New.prefab"
			},
			{
				(JumpTextType)7,
				"VGameUI/BattleJumpText/Prefabs/BattleJumpTextItem_NumericalGainAP_New.prefab"
			},
			{
				(JumpTextType)9,
				"VGameUI/BattleJumpText/Prefabs/BattleJumpTextItem_NumericalGainHP_New.prefab"
			},
			{
				(JumpTextType)6,
				"VGameUI/BattleJumpText/Prefabs/BattleJumpTextItem_PerfectBlocked_New.prefab"
			},
			{
				(JumpTextType)5,
				"VGameUI/BattleJumpText/Prefabs/BattleJumpTextItem_Dodged_New.prefab"
			},
			{
				(JumpTextType)ExprUtility.Add((2018297415), (-2018297411)),
				"VGameUI/BattleJumpText/Prefabs/BattleJumpTextItem_CriticalDamage_New.prefab"
			},
			{
				(JumpTextType)3,
				"VGameUI/BattleJumpText/Prefabs/BattleJumpTextItem_StrikeDamage_New.prefab"
			},
			{
				(JumpTextType)2,
				"VGameUI/BattleJumpText/Prefabs/BattleJumpTextItem_DirectDamage_New.prefab"
			},
			{
				(JumpTextType)(1),
				"VGameUI/BattleJumpText/Prefabs/BattleJumpTextItem_BlockDamage_New.prefab"
			},
			{
				(JumpTextType)(11),
				"VGameUI/BattleJumpText/Prefabs/BattleJumpTextItem_SureHitDamage_New.prefab"
			}
		};

		public static string GetTextTypePath(JumpTextType jumpTextType)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!pathDic.ContainsKey(jumpTextType)) ? 1 : 0);
					break;
				case 1:
					Log.LogError((string)("不存在的预制体路径"));
					return string.Empty;
				case 0:
					return pathDic[jumpTextType];
				}
			}
		}
	}
}
