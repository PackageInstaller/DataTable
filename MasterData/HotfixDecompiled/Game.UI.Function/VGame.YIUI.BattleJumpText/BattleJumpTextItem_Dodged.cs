namespace VGame.YIUI.BattleJumpText
{
	public class BattleJumpTextItem_Dodged : BattleJumpTextItem, IComponentPoolable
	{
		protected override void SetModificationIndicator(JumpTextData data)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if ((UnityEngine.Object)(Sign))
					{
						break;
					}
					return;
				case 1:
					((GameObject)(((UnityEngine.Component)(Sign)).gameObject)).SetActive((((byte)(0))) != 0);
					return;
				}
				num = 1;
			}
		}
	}
}
