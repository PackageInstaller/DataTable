using UnityEngine.UI;

public class ElegantDragoonDrawCardSceneCtrl : BaseDrawCardSceneCtrl
{
	public RawImage PoolTitle;

	public RawImage CardNameImg;

	private int[] _cardIdArr = new int[1] { 1039 };

	private void Start()
	{
		WMClientLanguage.SetLanguageTexture(PoolTitle, "Textures/ProbabilityDesScene/ui-kc-bfz-bt.png");
		WMClientLanguage.SetLanguageTexture(CardNameImg, "Textures/ProbabilityDesScene/ui-kc-bfz-mz.png");
	}

	public override void Show(DrawCardScene drawCardScene, int poolId)
	{
		base.Show(drawCardScene, poolId);
		StartCoroutine(ShowCD());
	}

	public void OnClickGetCardDetailInfo()
	{
		DrawCardInfoDialogCtrlV2 dialog = DrawCardInfoDialogCtrlV2.GetDialog(UIRootCtrl.inst.defaultPanel.transform);
		dialog.Show(_cardIdArr[0]);
	}
}
