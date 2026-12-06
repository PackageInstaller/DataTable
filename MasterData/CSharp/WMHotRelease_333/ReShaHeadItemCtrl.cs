using UnityEngine;
using UnityEngine.UI;

public class ReShaHeadItemCtrl : HotBehaviour
{
	public RawImage HeadImg;

	public WmCommonButton ClickBtn;

	private CallBackVoid _onClickCallBack;

	public static ReShaHeadItemCtrl Show(Transform parentTran)
	{
		return LogicUtils.AddGameObjectChild(parentTran, "ScenePrefabs/Battle/BattleUI/ReShaHeadItem", -1, string.Empty).GetHotComponent<ReShaHeadItemCtrl>();
	}

	public void Init(string headPath, CallBackVoid callBackVoid)
	{
		_onClickCallBack = callBackVoid;
		WMResourcesHelper.LoadTextureToRawImage(HeadImg, "Textures/CardFace/zqbd-tx/" + headPath + ".png", (Texture tex) =>
		{
			HeadImg.SetNativeSize();
		});
		ClickBtn.onClick.AddListener(OnClickBtn);
	}

	private void OnClickBtn()
	{
		if (_onClickCallBack != null)
		{
			_onClickCallBack();
		}
	}
}
