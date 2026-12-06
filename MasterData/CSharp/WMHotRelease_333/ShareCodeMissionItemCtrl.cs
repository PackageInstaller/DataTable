using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShareCodeMissionItemCtrl : HotBehaviour
{
	public Text Desc;

	public Text Progress;

	public GameObject ResAnchor;

	public GameObject HaveGotMask;

	public WmCommonButton Btn;

	public RawImage BgImg;

	private int _id;

	private bool _haveGot;

	private bool _canGet;

	private bool _isGettingRewards;

	public static ShareCodeMissionItemCtrl GetItem(Transform parent)
	{
		return LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/ActivityScene/ShareCodeMissionItem", -1, string.Empty).GetHotComponent<ShareCodeMissionItemCtrl>();
	}

	public void Init(int id, string param, string rewardsStr, string desc, int progress, bool haveGotRewards)
	{
		_id = id;
		_haveGot = haveGotRewards;
		_canGet = progress >= int.Parse(param);
		Desc.text = desc;
		Progress.text = string.Format(HotBehaviour.LANG("1798"), progress, param);
		string[] array = rewardsStr.Split(';');
		for (int i = 0; i < array.Length; i++)
		{
			CommonResItemCtrl itemParent = CommonResItemCtrl.GetItemParent(ResAnchor.gameObject);
			itemParent.ShowResUI(array[i]);
			itemParent.SetCanClick(can: false);
		}
		Btn.onClick.AddListener(OnClickGetRewards);
		HaveGotMask.SetActive(haveGotRewards);
		WMResourcesHelper.LoadTextureToRawImage(BgImg, "Textures/ActivityScene/ui-hd-slgjj-dk" + ((!_canGet || haveGotRewards) ? string.Empty : "gl") + ".png");
	}

	private void OnClickGetRewards()
	{
		if (_haveGot || !_canGet || _isGettingRewards)
		{
			return;
		}
		_isGettingRewards = true;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("reward_id", (object)_id);
		RpcClient.inst.RpcWait("main.logic_sharecode.on_getSharecodeReward", dictionary, (object rst) =>
		{
			_isGettingRewards = false;
			_haveGot = true;
			HaveGotMask.SetActive(value: true);
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			if (dictionary2.ContainsKey("resList"))
			{
				ResFinalData data = new ResFinalData
				{
					ResList = (dictionary2.get_Item("resList") as List<object>)
				};
				CommonResSceneCtrl.inst.ShowAll(data, null, isDrawCard: false);
			}
		}, (string err) =>
		{
			_isGettingRewards = false;
			AlertManager.ShowMini(err);
			Debug.LogError("ShareCodeMissionItemCtrl.OnClickGetRewards error: " + err.ToString());
		});
	}
}
