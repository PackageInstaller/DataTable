using UnityEngine;
using UnityEngine.UI;

public class Pack5GoodsItemCtrl : Pack3GoodsItemCtrl
{
	public Text GotoBuyText;

	public override void Init(string goodsId)
	{
		base.Init(goodsId);
		GoodsPrice.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, GoodsPrice.preferredWidth);
		GotoBuyText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, GotoBuyText.preferredWidth);
	}
}
