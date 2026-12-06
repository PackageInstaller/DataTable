using UnityEngine;
using UnityEngine.UI;

public class GeneralDrawCardScene : BaseDrawCardSceneCtrl
{
	public RawImage PoolTitle;

	public RawImage Name;

	public RectTransform PreviewBg;

	private int[] _cardIdArr = new int[1] { 1077 };

	private void Start()
	{
		WMClientLanguage.SetLanguageTexture(PoolTitle, "Textures/ProbabilityDesScene/ui-kc-ym-bt.png");
		WMClientLanguage.SetLanguageTexture(Name, "Textures/ProbabilityDesScene/ui-kc-ym-mz.png");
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
