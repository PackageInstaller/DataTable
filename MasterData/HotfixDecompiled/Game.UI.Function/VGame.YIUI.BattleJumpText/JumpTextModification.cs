namespace VGame.YIUI.BattleJumpText
{
	public class JumpTextModification : MonoBehaviour
	{
		[SerializeField]
		private Image iconImg;

		public bool Refresh(PassiveSkill data)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				default:
					num = ((!string.IsNullOrWhiteSpace(((PassiveSkill)(data)).Icon)) ? 0 : 2);
					break;
				case 4:
					Log.LogError((string)(ZString.Format((string)("JumpTextModification PassiveSkill id:{0}  icon:{1}配置错误"), (((PassiveSkill)(data)).Id), (string)(((PassiveSkill)(data)).Icon))));
					return (byte)ExprUtility.Multiply((-1691519837), (0)) != 0;
				case 0:
					num = ((((TbIcon)(((Tables)(CfgManager.tables)).TbIcon)).GetByName((string)(((PassiveSkill)(data)).Icon)) == null) ? 4 : 3);
					break;
				case 2:
					Log.LogError((string)(ZString.Format((string)("PassiveSkill id:{0} icon配置为空"), (((PassiveSkill)(data)).Id))));
					return (byte)(0) != 0;
				case 3:
					((Image)(iconImg)).SetImageSpriteByIconStr((string)(((PassiveSkill)(data)).Icon), (((byte)ExprUtility.Multiply((-1691519837), (0)))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0);
					return (byte)ExprUtility.Xor((-2097817526), (-2097817525)) != 0;
				}
			}
		}
	}
}
