using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ProbabilityExplainDialog : WMBaseDialog
{
	public RawImage BG;

	public ScrollRect ScrollCtrl;

	public VerticalLayoutGroup Content;

	public RectTransform TipStrParent;

	public Text TipStr;

	private WMCallBackVoid _callBackVoid;

	private List<int> _hadStar = new List<int>();

	private Dictionary<int, int> _starProbability = new Dictionary<int, int>();

	private Dictionary<int, List<int>> _starCardDic = new Dictionary<int, List<int>>();

	public static ProbabilityExplainDialog GetDialog()
	{
		ProbabilityExplainDialog probabilityExplainDialog = LogicUtils.AddChild<ProbabilityExplainDialog>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/DrawCard/ProbabilityExplainDialog.prefab", -1, string.Empty, isSetSizeZero: false);
		Common.InitFullRect(probabilityExplainDialog.transform);
		return probabilityExplainDialog;
	}

	public void Show(object resultNet, string tipStr, WMCallBackVoid callBackVoid)
	{
		_dialogLogName = "概率说明界面";
		Dictionary<string, object> dictionary = resultNet as Dictionary<string, object>;
		List<object> list = dictionary.get_Item("poolHadStar") as List<object>;
		Dictionary<string, object> dictionary2 = dictionary.get_Item("probability") as Dictionary<string, object>;
		Dictionary<string, object> dictionary3 = dictionary.get_Item("cardInfo") as Dictionary<string, object>;
		for (int i = 0; i < list.Count; i++)
		{
			string key = list.get_Item(i).ToString();
			int num = int.Parse(list.get_Item(i).ToString());
			_hadStar.Add(num);
			float f = float.Parse(dictionary2.get_Item(key).ToString()) * 100f;
			int value = Mathf.RoundToInt(f);
			_starProbability.Add(num, value);
			List<object> list2 = dictionary3.get_Item(key) as List<object>;
			List<int> list3 = new List<int>();
			for (int j = 0; j < list2.Count; j++)
			{
				list3.Add(int.Parse(list2.get_Item(j).ToString()));
			}
			_starCardDic.Add(num, list3);
		}
		_callBackVoid = callBackVoid;
		EffectUtils.ShowBlurEffect(gameObject, BG);
		TipStr.text = tipStr;
		TipStrParent.sizeDelta = new Vector2(TipStrParent.sizeDelta.x, TipStr.preferredHeight + 1f);
		TipStr.rectTransform.sizeDelta = new Vector2(TipStr.rectTransform.sizeDelta.x, TipStr.preferredHeight + 1f);
		float num2 = TipStr.preferredHeight + 1f;
		for (int k = 0; k < _hadStar.Count; k++)
		{
			int num3 = _hadStar.get_Item(k);
			List<int> cardList = _starCardDic.get_Item(num3);
			StarCtrlProbabilityExplain item = StarCtrlProbabilityExplain.GetItem(Content.gameObject, num3);
			item.ShowItem(num3, _starProbability.get_Item(num3), k == _hadStar.Count - 1, cardList);
			num2 += item.Rect.sizeDelta.y;
		}
		num2 += Content.spacing * (float)_hadStar.Count + (float)Content.padding.top;
		Content.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num2);
	}

	public void OnClose()
	{
		if (_callBackVoid != null)
		{
			_callBackVoid();
		}
		HideDialog();
	}
}
