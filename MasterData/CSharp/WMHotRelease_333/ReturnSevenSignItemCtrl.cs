using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ReturnSevenSignItemCtrl : HotBehaviour
{
	public RawImage BG;

	public Button GetBtn;

	public Text Day;

	public GameObject GotMask;

	public GameObject ResParent;

	public Image Mask;

	public GameObject Effect;

	private CallBackInt _callbackInt;

	private CallBackIntInt _callBackIntRes;

	private int _id;

	private bool _isSelect;

	private int _day;

	private int _activityId;

	private string _canotGetPath;

	private string _canGetBgPath;

	public bool _isSign { get; set; }

	public static ReturnSevenSignItemCtrl GetItem(GameObject parent, bool isSeven)
	{
		if (isSeven)
		{
			return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Activity/ReturnSevenSignItem.prefab", -1, string.Empty).GetHotComponent<ReturnSevenSignItemCtrl>();
		}
		return LogicUtils.AddGameObjectChild(parent.transform, "ScenePrefabs/Activity/ReturnOneToSixSignItem.prefab", -1, string.Empty).GetHotComponent<ReturnSevenSignItemCtrl>();
	}

	public void Init(int id, bool isSign, bool isSelect, CallBackInt callbackInt, int activityId = 3, CallBackIntInt callBackIntRes = null)
	{
		if (id % 7 == 0)
		{
			_canotGetPath = "Textures/Activity/ui-hg-cfjd-zs4.png";
			_canGetBgPath = "Textures/Activity/ui-hg-cfjd-zs4.png";
		}
		else
		{
			_canotGetPath = "Textures/Activity/ui-hg-cfjd-zs2.png";
			_canGetBgPath = "Textures/Activity/ui-hg-cfjd-zs2.png";
		}
		_callbackInt = callbackInt;
		_id = id;
		_isSign = isSign;
		_isSelect = isSelect;
		_activityId = activityId;
		_callBackIntRes = callBackIntRes;
		InitUI();
	}

	public void InitUI()
	{
		IReadOnlyDictionary<string, string> readOnlyDictionary;
		if (_activityId == 3)
		{
			readOnlyDictionary = LogicCache.GetDicByKey(_id, LogicCache.DicGuideSignInConfig);
		}
		else
		{
			readOnlyDictionary = ((_activityId != 13) ? LogicCache.GetDicByKey(_id, LogicCache.DicReLiSignInConfig.get_Item(_activityId)) : LogicCache.GetDicByKey(_id, LogicCache.DicRhineTigerSignInConfig));
		}
		string[] array = readOnlyDictionary.get_Item("award").Split('-');
		MissionResItemCtrl item = MissionResItemCtrl.GetItem(ResParent, null);
		item.ShowResUIInSevenSign(int.Parse(array[1]), array[2], new Vector3(0.786f, 0.786f, 0.786f));
		_day = int.Parse(readOnlyDictionary.get_Item("day"));
		Day.text = _day.ToString("00");
		if (_callBackIntRes != null)
		{
			_callBackIntRes(int.Parse(array[1]), int.Parse(array[2]));
		}
		if (_isSign)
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
		else if (_isSelect)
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
