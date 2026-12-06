using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SpringSevenSignItemCtrl : HotBehaviour
{
	public RawImage BG;

	public Button GetBtn;

	public Text Day;

	public GameObject GotMask;

	public GameObject[] Res;

	public Image Mask;

	public GameObject Effect;

	private CallBackInt _callbackInt;

	private int _id;

	private bool _isSelect;

	private int _day;

	private string _canotGetPath;

	private string _canGetBgPath;

	private int[] resId = new int[6] { 0, 0, 1, 0, 0, 0 };

	public bool _isSign { get; set; }

	public static SpringSevenSignItemCtrl GetItem(GameObject parent, bool isSeven)
	{
		if (isSeven)
		{
			return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Activity/SpringSevenSignItem.prefab", -1, string.Empty).GetHotComponent<SpringSevenSignItemCtrl>();
		}
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Activity/SpringOneToSixSignItem.prefab", -1, string.Empty).GetHotComponent<SpringSevenSignItemCtrl>();
	}

	public void Init(int id, bool isSign, bool isSelect, CallBackInt callbackInt, int activityId = 3, CallBackIntInt callBackIntRes = null)
	{
		if (id % 7 == 0)
		{
			_canotGetPath = "Textures/Activity/ui-hd-cjqd-qd5.png";
			_canGetBgPath = "Textures/Activity/ui-hd-cjqd-qd5.png";
		}
		else
		{
			_canotGetPath = "Textures/Activity/ui-hd-cjqd-qd1.png";
			_canGetBgPath = "Textures/Activity/ui-hd-cjqd-qd1.png";
			Res[resId[id % 7 - 1]].SetActive(value: true);
		}
		_callbackInt = callbackInt;
		_id = id;
		_isSign = isSign;
		_isSelect = isSelect;
		IReadOnlyDictionary<string, string> dicByKey = LogicCache.GetDicByKey(_id, LogicCache.DicReLiSignInConfig.get_Item(activityId));
		string[] array = dicByKey.get_Item("award").Split('-');
		_day = int.Parse(dicByKey.get_Item("day"));
		Day.text = _day.ToString("00");
		callBackIntRes?.Invoke(int.Parse(array[1]), int.Parse(array[2]));
		if (isSign)
		{
			WMResourcesHelper.LoadTextureToRawImage(BG, _canotGetPath, (Texture tex) =>
			{
				BG.SetNativeSize();
			});
			Mask.color = new Color(Mask.color.r, Mask.color.g, Mask.color.b, 0.6f);
			GotMask.SetActive(value: true);
			Effect.SetActive(value: false);
			GetBtn.gameObject.SetActive(value: false);
		}
		else if (isSelect)
		{
			WMResourcesHelper.LoadTextureToRawImage(BG, _canGetBgPath, (Texture tex) =>
			{
				BG.SetNativeSize();
			});
			Effect.SetActive(value: true);
			Mask.color = new Color(Mask.color.r, Mask.color.g, Mask.color.b, 0f);
			Day.text = "<color=#242424>" + _day.ToString("00") + "</color>";
			GetBtn.gameObject.SetActive(value: true);
			GetBtn.onClick.AddListener(GetAwardClick);
		}
		else
		{
			Effect.SetActive(value: false);
			GetBtn.gameObject.SetActive(value: false);
			Mask.color = new Color(Mask.color.r, Mask.color.g, Mask.color.b, 0f);
			WMResourcesHelper.LoadTextureToRawImage(BG, _canotGetPath, (Texture tex) =>
			{
				BG.SetNativeSize();
			});
		}
	}

	private void GetAwardClick()
	{
		if (_isSelect && _callbackInt != null)
		{
			_callbackInt(_id);
		}
	}

	public void RefreshUI()
	{
		GetBtn.gameObject.SetActive(value: false);
		GetBtn.onClick.RemoveListener(GetAwardClick);
		Mask.color = new Color(Mask.color.r, Mask.color.g, Mask.color.b, 0.6f);
		GotMask.SetActive(value: true);
		Effect.SetActive(value: false);
		WMResourcesHelper.LoadTextureToRawImage(BG, _canotGetPath, (Texture tex) =>
		{
			BG.SetNativeSize();
		});
		Day.text = _day.ToString("00");
	}
}
