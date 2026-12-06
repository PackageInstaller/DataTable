using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class JiangJunDecisionItemCtrl : HotBehaviour
{
	public RawImage RoleImg;

	public Text DecisionName;

	public GameObject[] FinishLogo;

	public GameObject CanChoose;

	public GameObject HadChoose;

	public Text ScoreNum;

	public Transform BuffLoadTransform;

	public Button ClickBtn;

	public Text FinishText;

	private int _decisionId;

	private bool _hadFinish;

	private int _activityId;

	public static JiangJunDecisionItemCtrl Show(Transform parentTran)
	{
		return LogicUtils.AddGameObjectChild(parentTran, "ScenePrefabs/ActivityScene/JiangJunDecisionItem", -1, string.Empty).GetHotComponent<JiangJunDecisionItemCtrl>();
	}

	public void Init(int decisionId, bool hadFinish, int activityId)
	{
		_decisionId = decisionId;
		_hadFinish = hadFinish;
		_activityId = activityId;
		IReadOnlyDictionary<int, IReadOnlyDictionary<string, string>> decisionByActivity = LogicCache.GetDecisionByActivity(_activityId);
		string text = decisionByActivity.get_Item(decisionId).get_Item("name");
		char c = text.get_Chars(0);
		DecisionName.text = $"<size=65>「{c}</size>{text.Substring(1)}」";
		string text2 = HotBehaviour.LANG("511");
		FinishText.text = $"<size=43>{text2.get_Chars(0)}</size>{text2.Substring(1)}";
		string text3 = decisionByActivity.get_Item(decisionId).get_Item("belong_jiangjun");
		WMResourcesHelper.LoadTextureToRawImage(RoleImg, "Textures/ExtraChapterScene/jiangjun_" + text3 + ".png", (Texture tex) =>
		{
			RoleImg.SetNativeSize();
		});
		string text4 = decisionByActivity.get_Item(decisionId).get_Item("score");
		ScoreNum.text = "+" + text4.ToString();
		string descStr = decisionByActivity.get_Item(decisionId).get_Item("buff_str");
		float num = LoadBuffItem(descStr, isNative: true);
		string descStr2 = decisionByActivity.get_Item(decisionId).get_Item("debuff_str");
		float num2 = LoadBuffItem(descStr2, isNative: false);
		RectTransform component = BuffLoadTransform.GetComponent<RectTransform>();
		float num3 = num + num2 + 13f;
		if (num3 > component.sizeDelta.y)
		{
			component.sizeDelta = new Vector2(component.sizeDelta.x, num3);
		}
		ClickBtn.onClick.AddListener(OnClickChooseDecision);
		RefreshObjActive();
	}

	private float LoadBuffItem(string descStr, bool isNative)
	{
		if (!string.IsNullOrEmpty(descStr))
		{
			ReshaBuffItemCtrl reshaBuffItemCtrl = ReshaBuffItemCtrl.Show(BuffLoadTransform);
			return reshaBuffItemCtrl.Init(descStr, isNative);
		}
		return 0f;
	}

	public void RefreshObjActive()
	{
		bool flag = LocalPlayer.inst.model.ReshaDecisionList.get_Item(_activityId).Contains(_decisionId);
		GameObject[] finishLogo = FinishLogo;
		foreach (GameObject gameObject in finishLogo)
		{
			gameObject.SetActive(_hadFinish);
		}
		if (flag)
		{
			RoleImg.material = null;
			HadChoose.SetActive(value: true);
			CanChoose.SetActive(value: false);
		}
		else
		{
			RoleImg.ToGray();
			HadChoose.SetActive(value: false);
			CanChoose.SetActive(value: true);
		}
	}

	private void OnClickChooseDecision()
	{
		if (LocalPlayer.inst.model.ReshaDecisionList.get_Item(_activityId).Contains(_decisionId))
		{
			AlertManager.ShowModal(HotBehaviour.LANG("1952"), () =>
			{
				NetChangeDecision();
			}, null, string.Empty, string.Empty);
		}
		else
		{
			NetChangeDecision();
		}
	}

	private void NetChangeDecision()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.set_Item("selectDecisionId", (object)_decisionId);
		dictionary.set_Item("activityId", (object)_activityId);
		RpcClient.inst.RpcWait("main.logic_activity.on_select_reshaJiangJunDecision", dictionary, (object rst) =>
		{
			Dictionary<string, object> dictionary2 = rst as Dictionary<string, object>;
			List<object> decisionList = dictionary2.get_Item("ChooseDesion") as List<object>;
			LocalPlayer.inst.model.RefreshDesicon(_activityId, decisionList);
			RefreshObjActive();
		}, (string err) =>
		{
			Debug.LogError("OnClickChooseDecision error: " + err.ToString());
			AlertManager.ShowMini(err.ToString());
		});
	}
}
