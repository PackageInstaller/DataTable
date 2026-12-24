namespace Game.Base.UniScript.CanvasCore.Design
{
	[AttributeUsage(AttributeTargets.Field)]
	public class SendPhoneMsgNodeChoiceAttr : DrawerAttribute
	{
		public string OtherList;

		public SendPhoneMsgNodeChoiceAttr(string otherList)
		{
			OtherList = otherList;
		}
	}
}
