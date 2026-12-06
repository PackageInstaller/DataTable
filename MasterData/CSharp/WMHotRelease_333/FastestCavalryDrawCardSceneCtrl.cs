using UnityEngine;
using UnityEngine.UI;

public class FastestCavalryDrawCardSceneCtrl : BaseDrawCardSceneCtrl
{
	public Transform[] TagGroup;

	public RawImage CardNameImg;

	public RawImage PoolTitle;

	public Image TransferType;

	private int[] _cardIdArr = new int[1] { 1065 };

	private void Start()
	{
		WMClientLanguage.SetLanguageTexture(PoolTitle, "Textures/ProbabilityDesScene/ui-kc-xf-bt.png");
		WMClientLanguage.SetLanguageTexture(CardNameImg, "Textures/ProbabilityDesScene/ui-kc-xf-mz.png");
	}

	public override void Show(DrawCardScene drawCardScene, int poolId)
	{
		base.Show(drawCardScene, poolId);
		StartCoroutine(ShowCD());
		LoadCardTag(_cardIdArr[0], TagGroup);
	}

	public void OnClickGetCardDetailInfo()
	{
		DrawCardInfoDialogCtrlV2 dialog = DrawCardInfoDialogCtrlV2.GetDialog(UIRootCtrl.inst.defaultPanel.transform);
		dialog.Show(_cardIdArr[0]);
	}
}
