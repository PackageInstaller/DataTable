using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FWZJPTipsCtrl : WMBaseDialog
{
	public Text ResName;

	public RawImage ResImage;

	public TextMeshProUGUI ResDesc;

	public Text PayFWZ;

	public Text FreeFWZ;

	public GameObject InfoUI;

	public GameObject PayFWZObj;

	private RectTransform _dialogRect;

	private int _resId;

	private int bestFitHight = 155;

	public static FWZJPTipsCtrl GetDialog(Transform parent)
	{
		FWZJPTipsCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/ResInfoTip/FWZJPTips", -1, string.Empty).GetHotComponent<FWZJPTipsCtrl>();
		Common.InitFullRect(hotComponent.transform);
		return hotComponent;
	}

	public void Show(int resId, Vector3 itemWorldPos)
	{
		_dialogRect = InfoUI.transform as RectTransform;
		_resId = resId;
		ShowResInfo();
		if (_resId == 4003 && WMClientLanguage.CurrentLanguage == Language.jp)
		{
			PayFWZObj.SetActive(value: true);
			ShowFwzRes();
		}
		else
		{
			PayFWZObj.SetActive(value: false);
		}
		SetPos(itemWorldPos);
	}

	private void ShowFwzRes()
	{
		PayFWZ.text = LocalPlayer.inst.model.recharge_awz.ToString();
		FreeFWZ.text = LocalPlayer.inst.model.free_awz.ToString();
	}

	private void ShowResInfo()
	{
		string text = LogicCache.DicResInfo.get_Item(_resId).get_Item("img");
		WMResourcesHelper.LoadTextureToRawImage(ResImage, "ResTexture/Res132/" + text + ".png", (Texture tex) =>
		{
			ResImage.SetNativeSize();
		});
		ResName.text = LogicCache.DicResInfo.get_Item(_resId).get_Item("name");
		ResDesc.text = LogicCache.DicResInfo.get_Item(_resId).get_Item("desc");
	}

	private void SetPos(Vector3 itemWorldPos)
	{
		float num = _dialogRect.sizeDelta.y * 0.5f;
		float num2 = _dialogRect.sizeDelta.x * 0.5f;
		Vector2 canvasSize = UIRootCtrl.inst.canvasSize;
		Vector3 vector = UIRootCtrl.inst.defaultPanel.transform.InverseTransformPoint(itemWorldPos);
		vector = new Vector3(vector.x + 237f, vector.y - 30f, vector.z);
		float num3 = canvasSize.y * 0.5f;
		if (vector.y > num3)
		{
			vector.y = num3 - 20f;
		}
		float num4 = canvasSize.y * -0.5f;
		if (vector.y < num4)
		{
			vector.y = num4 + 20f;
		}
		float num5 = canvasSize.x * -0.5f;
		if (vector.x - num2 < num5)
		{
			vector.x = num5 + num2 + 20f;
		}
		float num6 = canvasSize.x * 0.5f;
		if (vector.x + num2 > num6)
		{
			vector.x = num6 - num2 - 20f;
		}
		InfoUI.transform.localPosition = vector;
	}

	public void OnClose()
	{
		HideDialog();
	}
}
