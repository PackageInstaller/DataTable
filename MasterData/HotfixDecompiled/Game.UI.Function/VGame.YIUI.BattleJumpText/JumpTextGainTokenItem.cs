namespace VGame.YIUI.BattleJumpText
{
	public class JumpTextGainTokenItem : MonoBehaviour
	{
		[SerializeField]
		private Image TokenIconBg;

		[SerializeField]
		private Image image;

		public void Refresh(string icon, BattleSkillItemBelong belong)
		{
			string text = ZString.Format((string)("Skill/zdjn_ldi{0}.png"), ((int)belong));
			((Image)(TokenIconBg)).SetImageSprite((string)(text), (((byte)(0))) != 0, (((byte)(0))) != 0);
			((Image)(image)).SetImageSpriteByIconStr((string)(icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)(1))) != 0);
		}
	}
}
