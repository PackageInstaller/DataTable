using UnityEngine;
using UnityEngine.UI;

public class AerialGalleryDrawCardSceneCtrl : BaseDrawCardSceneCtrl
{
	public RawImage BigTitle;

	public RawImage Name;

	public RectTransform PreviewBg;

	private int[] _cardIdArr = new int[1] { 1095 };

	private void Start()
	{
		WMClientLanguage.SetLanguageTexture(BigTitle, "Textures/ProbabilityDesScene/ui-kc-dkt-bt.png");
		WMClientLanguage.SetLanguageTexture(Name, "Textures/ProbabilityDesScene/ui-kc-dkt-mz.png");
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
