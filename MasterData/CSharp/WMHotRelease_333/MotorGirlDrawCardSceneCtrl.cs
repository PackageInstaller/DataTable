using UnityEngine;
using UnityEngine.UI;

public class MotorGirlDrawCardSceneCtrl : BaseDrawCardSceneCtrl
{
	public RawImage PoolTitle;

	public RectTransform PreviewBg;

	public Image Name;

	private int[] _cardIdArr = new int[1] { 1076 };

	private void Start()
	{
		WMClientLanguage.SetLanguageTexture(PoolTitle, "Textures/ProbabilityDesScene/ui-ck-dym-logo.png");
		WMClientLanguage.SetLanguageSprite(Name, "GeneralDrawCardScene", "ui-ck-dym-name");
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
