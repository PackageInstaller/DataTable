using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class SignInAwardItemCtrl : HotBehaviour
{
	public RawImage Icon;

	public RawImage Wk;

	public Text Number;

	public Text DayNum;

	public GameObject GotIcon;

	public GameObject GetedIcon;

	public Image RarityLine;

	private int _awardId;

	private string _awardStr;

	private bool _isGot;

	private CallBackInt _onClick;

	private Color _gray = new Color(0.4f, 0.4f, 0.4f);

	public static SignInAwardItemCtrl GetItem(Transform parent)
	{
		return LogicUtils.AddChild<SignInAwardItemCtrl>(parent, "ScenePrefabs/SignIn/SignInAwardItem", -1, string.Empty);
	}

	public void Show(int awardId, bool isGot, string iconName, int resNum, int rarity, bool isCurDay, bool ShowEffect, string awardStr)
	{
		_awardId = awardId;
		_isGot = isGot;
		_awardStr = awardStr;
		Number.text = resNum.ToString();
		DayNum.text = awardId.ToString("00");
		if (isCurDay && ShowEffect)
		{
			WMTimer.Delay(0.5f, () =>
			{
				Common.AddChild(transform, "Effect/UIEffect/qiandao.prefab");
			});
			WMTimer.Delay(0.75f, () =>
			{
				Image component = GotIcon.GetComponent<Image>();
				component.color = new Color(1f, 1f, 1f, 0f);
				GotIcon.SetActive(value: true);
				component.DOFade(1f, 0.25f);
			});
		}
		else if (isCurDay)
		{
			GotIcon.SetActive(isGot);
		}
		else
		{
			GetedIcon.SetActive(isGot);
		}
		WMResourcesHelper.LoadTextureToRawImage(Icon, "ResTexture/Res96/" + iconName + ".png", (Texture tex) =>
		{
			Icon.SetNativeSize();
		});
		LogicUtils.RefreshRarityLineColor(RarityLine, rarity.ToString());
	}

	public void OnClick()
	{
		string s = _awardStr.Split('-')[1];
		StorageResInfoDialogCtrl.GetDialog().Show(int.Parse(s), isJump: false);
	}
}
