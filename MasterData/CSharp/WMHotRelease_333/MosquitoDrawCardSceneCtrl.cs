using UnityEngine.UI;

public class MosquitoDrawCardSceneCtrl : BaseDrawCardSceneCtrl
{
	public RawImage PoolTitle;

	public RawImage CardNameImg;

	private int[] _cardIdArr = new int[1] { 1040 };

	private void Start()
	{
		WMClientLanguage.SetLanguageTexture(PoolTitle, "Textures/ProbabilityDesScene/ui-kc-wen-bt.png");
		WMClientLanguage.SetLanguageTexture(CardNameImg, "Textures/ProbabilityDesScene/ui-kc-wen-mz.png");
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
