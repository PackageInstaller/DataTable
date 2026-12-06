using UnityEngine;
using UnityEngine.UI;

public class UniversalDrawCardSceneCtrl : BaseDrawCardSceneCtrl
{
	public RawImage PoolTitle;

	public RawImage CardNameImg;

	public RawImage Bg;

	private int[] _cardIdArr = new int[1] { 1021 };

	public override void Show(DrawCardScene drawCardScene, int poolId)
	{
		base.Show(drawCardScene, poolId);
		string[] array = _poolConfig.get_Item("parameter").ToString().Split(';');
		WMResourcesHelper.LoadTextureToRawImage(Bg, "Textures/ProbabilityDesScene/" + array[0] + ".png");
		WMClientLanguage.SetLanguageTexture(PoolTitle, "Textures/ProbabilityDesScene/" + array[1] + ".png");
		string[] array2 = array[2].Split(':');
		PoolTitle.transform.localPosition = new Vector3(float.Parse(array2[0]), float.Parse(array2[1]), 0f);
		WMClientLanguage.SetLanguageTexture(CardNameImg, "Textures/ProbabilityDesScene/" + array[3] + ".png");
		string[] array3 = array[4].Split(':');
		CardNameImg.transform.localPosition = new Vector3(float.Parse(array3[0]), float.Parse(array3[1]), 0f);
		_cardIdArr[0] = int.Parse(_poolConfig.get_Item("pool_main_card").ToString());
		StartCoroutine(ShowCD());
	}

	public void OnClickGetCardDetailInfo()
	{
		DrawCardInfoDialogCtrlV2 dialog = DrawCardInfoDialogCtrlV2.GetDialog(UIRootCtrl.inst.defaultPanel.transform);
		dialog.Show(_cardIdArr[0]);
	}
}
