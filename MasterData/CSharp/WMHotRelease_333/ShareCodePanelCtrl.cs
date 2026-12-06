using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShareCodePanelCtrl : ActivityBaseCtrl
{
	public RawImage TitleImg;

	public Text DurationText;

	public Transform MissionItemsAnchor;

	public Text GetRewardsConditionDesc;

	public GameObject NotFillGo;

	public InputField NotFillInputField;

	public GameObject HaveFilledGo;

	public Text HaveFilledCodeText;

	public GameObject FillCodeRewardsAnchor;

	public GameObject RewardsCompleteGo;

	public Text GetCodeCondition;

	public GameObject NotGetGo;

	public Text NotGetProgressText;

	public GameObject HaveGotGo;

	public Text HaveGotCodeText;

	public GameObject GetCodeConditionCompleteGo;

	public WmCommonButton GetCodeConfirmBtn;

	public override void Init(int activityId, ActivitySceneCtrl activitySceneCtrl)
	{
		_activityId = activityId;
		WMClientLanguage.SetLanguageTexture(TitleImg, "Textures/ActivityScene/ui-hd-slgjj-bt.png");
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicActivityOpenTimeConfig.get_Item(activityId);
		string[] array = readOnlyDictionary.get_Item("open_time").Split('-', ' ', ':');
		string[] array2 = readOnlyDictionary.get_Item("close_time").Split('-', ' ', ':');
		DurationText.text = string.Format(HotBehaviour.LANG("1799"), array[0] + "." + array[1] + "." + array[2], array2[0] + "." + array2[1] + "." + array2[2]);
		DurationText.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, DurationText.preferredWidth);
		IReadOnlyDictionary<string, string> fillShareCodeConfig = LogicCache.DicFillShareCodeConfig.get_Item(0);
		GetRewardsConditionDesc.text = fillShareCodeConfig.get_Item("desc");
		IReadOnlyDictionary<string, string> getShareCodeConfig = LogicCache.DicGetShareCodeConfig.get_Item(0);
		GetCodeCondition.text = string.Format(HotBehaviour.LANG("1795"), getShareCodeConfig.get_Item("desc"));
		RpcClient.inst.RpcWait("main.logic_sharecode.on_getShareCodeInfos", null, (object rst) =>
		{
			Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
			Dictionary<string, object> dictionary2 = dictionary.get_Item("allShareInfo") as Dictionary<string, object>;
			List<CommonResItemCtrl> list = new List<CommonResItemCtrl>();
			string[] array3 = fillShareCodeConfig.get_Item("user_reward").Split(';');
			for (int i = 0; i < array3.Length; i++)
			{
				CommonResItemCtrl itemParent = CommonResItemCtrl.GetItemParent(FillCodeRewardsAnchor);
				itemParent.ShowResUI(array3[i]);
				list.Add(itemParent);
			}
			bool flag = dictionary2.ContainsKey("usedCode") && !string.IsNullOrEmpty(dictionary2.get_Item("usedCode").ToString());
			NotFillGo.SetActive(!flag);
			HaveFilledGo.SetActive(flag);
			if (flag)
			{
				HaveFilledCodeText.text = dictionary2.get_Item("usedCode").ToString();
				bool flag2 = bool.Parse(dictionary2.get_Item("code_reward_status").ToString());
				RewardsCompleteGo.SetActive(flag2);
				if (flag2)
				{
					foreach (CommonResItemCtrl item3 in list)
					{
						item3.ShowHaveGotMask();
					}
				}
				if (dictionary2.ContainsKey("resList"))
				{
					ResFinalData data = new ResFinalData
					{
						ResList = (dictionary2.get_Item("resList") as List<object>)
					};
					CommonResSceneCtrl.inst.ShowAll(data, null, isDrawCard: false);
				}
			}
			else
			{
				StartCoroutine(CorrectInputFieldCaretPos());
			}
			bool flag3 = dictionary2.ContainsKey("shareCode") && !string.IsNullOrEmpty(dictionary2.get_Item("shareCode").ToString());
			NotGetGo.SetActive(!flag3);
			HaveGotGo.SetActive(flag3);
			if (flag3)
			{
				HaveGotCodeText.text = dictionary2.get_Item("shareCode").ToString();
				GetCodeConditionCompleteGo.SetActive(value: true);
			}
			else
			{
				int num = 0;
				int num2 = 0;
				if (getShareCodeConfig.get_Item("condition_type") == "0")
				{
					num = int.Parse(dictionary2.get_Item("newCodeProgress").ToString());
					num2 = int.Parse(getShareCodeConfig.get_Item("param"));
				}
				else
				{
					Debug.LogError("暂时没有这个招待码获得条件: " + getShareCodeConfig.get_Item("condition_type") + ", 请检查配置表t_sharecode_config");
				}
				NotGetProgressText.text = string.Format(HotBehaviour.LANG("1797"), num, num2);
				bool flag4 = num >= num2;
				GetCodeConditionCompleteGo.SetActive(flag4);
				if (!flag4)
				{
					GetCodeConfirmBtn.interactable = false;
				}
			}
			int num3 = 0;
			int num4 = 0;
			if (flag3)
			{
				num3 = int.Parse(dictionary2.get_Item("shareCount").ToString());
				num4 = int.Parse(dictionary2.get_Item("reachLevelCount").ToString());
			}
			List<int> list2 = new List<int>();
			List<object> list3 = dictionary2.get_Item("reward_list") as List<object>;
			foreach (object item4 in list3)
			{
				Dictionary<string, object> dictionary3 = item4 as Dictionary<string, object>;
				int item = int.Parse(dictionary3.get_Item("rewardId").ToString());
				list2.Add(item);
			}
			foreach (KeyValuePair<int, IReadOnlyDictionary<string, string>> item5 in LogicCache.DicShareCodeMissionConfig)
			{
				int key = item5.Key;
				Dictionary<string, string> dictionary4 = item5.Value as Dictionary<string, string>;
				ShareCodeConditionType shareCodeConditionType = (ShareCodeConditionType)int.Parse(dictionary4.get_Item("condition_type"));
				string text = dictionary4.get_Item("param");
				if (shareCodeConditionType == ShareCodeConditionType.ReachLevelCount)
				{
					string[] array4 = text.Split(';');
					if (array4.Length != 2)
					{
						continue;
					}
					text = array4[1];
				}
				string rewardsStr = dictionary4.get_Item("sharer_reward");
				string desc = dictionary4.get_Item("desc");
				bool haveGotRewards = list2.Contains(key);
				ShareCodeMissionItemCtrl item2 = ShareCodeMissionItemCtrl.GetItem(MissionItemsAnchor);
				item2.Init(key, text, rewardsStr, desc, (shareCodeConditionType != ShareCodeConditionType.ShareCount) ? num4 : num3, haveGotRewards);
			}
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
			Debug.LogError("ShareCodePanelCtrl.Init error: " + err.ToString());
		});
	}

	private IEnumerator CorrectInputFieldCaretPos()
	{
		Transform caretTrans = null;
		while (caretTrans == null)
		{
			yield return 0;
			caretTrans = NotFillInputField.transform.Find("InputField Input Caret");
		}
		caretTrans.localPosition = new Vector2(caretTrans.localPosition.x, caretTrans.localPosition.y + 9f);
	}

	private void CopySelfShareCode()
	{
		AlertManager.ShowMini(HotBehaviour.LANG("1803"));
		GUIUtility.systemCopyBuffer = HaveGotCodeText.text;
	}

	private void OnFillShareCode()
	{
		if (!NotFillGo.activeInHierarchy)
		{
			return;
		}
		if (HaveGotCodeText.gameObject.activeInHierarchy && HaveGotCodeText.text == NotFillInputField.text)
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1804"));
			return;
		}
		if (string.IsNullOrEmpty(NotFillInputField.text))
		{
			AlertManager.ShowMini(HotBehaviour.LANG("1793"));
			return;
		}
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("useCode", (object)NotFillInputField.text);
		RpcClient.inst.RpcWait("main.logic_sharecode.on_bindCode", dictionary, (object rst) =>
		{
			NotFillGo.SetActive(value: false);
			HaveFilledGo.SetActive(value: true);
			HaveFilledCodeText.text = NotFillInputField.text;
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			if (dictionary2.ContainsKey("resList"))
			{
				RewardsCompleteGo.SetActive(value: true);
				ResFinalData data = new ResFinalData
				{
					ResList = (dictionary2.get_Item("resList") as List<object>)
				};
				CommonResSceneCtrl.inst.ShowAll(data, null, isDrawCard: false);
			}
		}, (string err) =>
		{
			AlertManager.ShowMini(err);
			Debug.LogWarning("ShareCodePanelCtrl.OnFillShareCode error: " + err.ToString());
		});
	}

	private void OnGetShareCode()
	{
		if (!NotGetGo.activeInHierarchy)
		{
		}
		if (GetCodeConditionCompleteGo.activeInHierarchy)
		{
			RpcClient.inst.RpcWait("main.logic_sharecode.on_getShareCode", null, (object rst) =>
			{
				AlertManager.ShowMini(HotBehaviour.LANG("1802"));
				NotGetGo.SetActive(value: false);
				HaveGotGo.SetActive(value: true);
				Dictionary<string, object> dictionary = rst as Dictionary<string, object>;
				HaveGotCodeText.text = dictionary.get_Item("shareCode").ToString();
			}, (string err) =>
			{
				AlertManager.ShowMini(err);
				Debug.LogError("ShareCodePanelCtrl.OnGetShareCode error: " + err.ToString());
			});
		}
	}

	private void OnClickInstruction()
	{
		TrialActivityExplainDialogCtrl dialog = TrialActivityExplainDialogCtrl.GetDialog();
		IReadOnlyDictionary<string, string> readOnlyDictionary = LogicCache.DicActivityOpenTimeConfig.get_Item(_activityId);
		dialog.Init(HotBehaviour.LANG("762"), readOnlyDictionary.get_Item("desc"));
	}
}
