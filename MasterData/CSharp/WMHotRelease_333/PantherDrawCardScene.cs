using UnityEngine.UI;

public class PantherDrawCardScene : BaseDrawCardSceneCtrl
{
	public RawImage PoolTitle;

	public RawImage Name;

	private int[] _cardIdArr = new int[1] { 1066 };

	private void Start()
	{
		WMClientLanguage.SetLanguageTexture(PoolTitle, "Textures/ProbabilityDesScene/ui-ck-ljx-logo.png");
		WMClientLanguage.SetLanguageTexture(Name, "Textures/ProbabilityDesScene/ui-kc-hb-mz.png");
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
