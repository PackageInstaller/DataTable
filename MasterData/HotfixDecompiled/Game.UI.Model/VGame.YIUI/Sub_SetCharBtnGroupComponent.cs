namespace VGame.YIUI
{
	[EnableMethod]
	public class Sub_SetCharBtnGroupComponent : Entity, IAwake, IDestroy
	{
		public Sub_SetCharBtnGroupComponentViewComponent View => ((Entity)(this)).GetComponent<Sub_SetCharBtnGroupComponentViewComponent>();
	}
}
