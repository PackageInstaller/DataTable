namespace VGame.YIUI.Common
{
	public sealed class Item_CommonAward : Item_CommonAwardBase
	{
		public void UpdateData(bool isNew, string icon)
		{
			((GameObject)(((UnityEngine.Component)(((Item_CommonAwardBase)(this)).u_ComDecoRectTransform)).gameObject)).SetActive(((((isNew ? 1 : 0) == ExprUtility.Multiply((-1691519837), (0))) ? ((byte)1) : ((byte)0))) != 0);
			((GameObject)(((UnityEngine.Component)(((Item_CommonAwardBase)(this)).u_ComImgNewRectTransform)).gameObject)).SetActive(((isNew ? ((byte)1) : ((byte)0))) != 0);
			((ETTask)(((Image)(((Item_CommonAwardBase)(this)).u_ComIconImage)).SetImageSpriteByIconStr((string)(icon), (((byte)(1))) != 0, (((byte)ExprUtility.Xor((-2097817526), (-2097817525)))) != 0))).Coroutine();
		}
	}
}
