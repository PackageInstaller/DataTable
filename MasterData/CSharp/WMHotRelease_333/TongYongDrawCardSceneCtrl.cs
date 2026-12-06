using UnityEngine.UI;

public class TongYongDrawCardSceneCtrl : BaseDrawCardSceneCtrl
{
	public RawImage PoolTitle;

	public RawImage CardNameImg;

	public RawImage Bg;

	private int[] _cardIdArr = new int[1];

	public override void Show(DrawCardScene drawCardScene, int poolId)
	{
		base.Show(drawCardScene, poolId);
		_cardIdArr[0] = int.Parse(_poolConfig.get_Item("pool_main_card").ToString());
		string name = PoolTitle.texture.name;
		string name2 = CardNameImg.texture.name;
		WMClientLanguage.SetLanguageTexture(PoolTitle, "Textures/ProbabilityDesScene/" + name + ".png");
		WMClientLanguage.SetLanguageTexture(CardNameImg, "Textures/ProbabilityDesScene/" + name2 + ".png");
		StartCoroutine(ShowCD());
	}

	public void OnClickGetCardDetailInfo()
	{
		DrawCardInfoDialogCtrlV2 dialog = DrawCardInfoDialogCtrlV2.GetDialog(UIRootCtrl.inst.defaultPanel.transform);
		dialog.Show(_cardIdArr[0]);
	}
}
