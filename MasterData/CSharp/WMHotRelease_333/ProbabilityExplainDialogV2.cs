using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ProbabilityExplainDialogV2 : WMBaseDialog
{
	public ScrollRect ScrollCtrl;

	public VerticalLayoutGroup Content;

	public RectTransform TipStrParent;

	public RectTransform TipStrParent2;

	public Transform StarGroup;

	public Transform StarGroup2;

	public Text DescriptionTitle;

	private List<int> _hadStar = new List<int>();

	private Dictionary<int, int> _starProbability = new Dictionary<int, int>();

	private Dictionary<int, List<int>> _starACardDic = new Dictionary<int, List<int>>();

	private Dictionary<int, List<int>> _starBCardDic = new Dictionary<int, List<int>>();

	private Dictionary<int, int> _cardUpDic = new Dictionary<int, int>();

	private Dictionary<int, float> _cardStarWhightDic = new Dictionary<int, float>();

	public static ProbabilityExplainDialogV2 GetDialog()
	{
		ProbabilityExplainDialogV2 probabilityExplainDialogV = LogicUtils.AddChild<ProbabilityExplainDialogV2>(UIRootCtrl.inst.defaultPanel.transform, "ScenePrefabs/DrawCard/ProbabilityExplainDialogV2.prefab", -1, string.Empty, isSetSizeZero: false);
		Common.InitFullRect(probabilityExplainDialogV.transform);
		return probabilityExplainDialogV;
	}

	public void Show(object resultNet, string tipStr, string tipStrT, string title = null, bool isUpPool = false)
	{
		_dialogLogName = "概率说明界面";
		DescriptionTitle.text = title;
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
			Dictionary<string, object> dictionary4 = dictionary3.get_Item(key) as Dictionary<string, object>;
			List<int> list2 = new List<int>();
			List<int> list3 = new List<int>();
			float num2 = 0f;
			float num3 = 0f;
			foreach (KeyValuePair<string, object> item5 in dictionary4)
			{
				if (num >= 4)
				{
					Dictionary<string, object> dictionary5 = item5.Value as Dictionary<string, object>;
					if (dictionary5.get_Item("area").ToString() == "0")
					{
						list2.Add(int.Parse(item5.Key));
						num2 += (float)int.Parse(dictionary5.get_Item("wight").ToString());
					}
					else
					{
						list3.Add(int.Parse(item5.Key));
						num3 += (float)int.Parse(dictionary5.get_Item("wight").ToString());
					}
					if (dictionary5.get_Item("up").ToString() == "1")
					{
						_cardUpDic.Add(int.Parse(item5.Key), 1);
					}
				}
				else
				{
					list2.Add(int.Parse(item5.Key));
				}
			}
			_starACardDic.Add(num, list2);
			if (num >= 4)
			{
				_starBCardDic.Add(num, list3);
				_cardStarWhightDic.Add(num, num2 / (num2 + num3) * 100f);
			}
		}
		Vector2 sizeDelta = new Vector2(0f, 96f);
		string text = tipStr.Replace("\n", "@");
		string[] array = text.Split('@');
		for (int j = 0; j < array.Length; j++)
		{
			StarTipCtrl item = StarTipCtrl.GetItem(StarGroup);
			item.Show(array[j]);
			sizeDelta = new Vector2(870f, sizeDelta.y - item.Rect.rect.y + 8.5f);
		}
		TipStrParent.sizeDelta = sizeDelta;
		float num4 = TipStrParent.sizeDelta.y + 41f;
		Vector2 sizeDelta2 = new Vector2(0f, 96f);
		string text2 = tipStrT.Replace("\n", "@");
		string[] array2 = text2.Split('@');
		for (int k = 0; k < array2.Length; k++)
		{
			PointTipCtrl item2 = PointTipCtrl.GetItem(StarGroup2);
			item2.Show(array2[k]);
			sizeDelta2 = new Vector2(870f, sizeDelta2.y - item2.Rect.rect.y + 8.5f);
		}
		TipStrParent2.sizeDelta = sizeDelta2;
		num4 += TipStrParent2.sizeDelta.y + 41f;
		for (int l = 0; l < _hadStar.Count; l++)
		{
			int num5 = _hadStar.get_Item(l);
			List<int> cardList = _starACardDic.get_Item(num5);
			StarCtrlProbabilityExplainV2 item3 = StarCtrlProbabilityExplainV2.GetItem(Content.gameObject, num5);
			float num6 = 0f;
			if (_cardStarWhightDic.ContainsKey(num5))
			{
				num6 = _cardStarWhightDic.get_Item(num5);
			}
			item3.ShowItem(num5, _starProbability.get_Item(num5), l == _hadStar.Count - 1, cardList, num6, _cardUpDic, isUpPool);
			num4 += item3.Rect.sizeDelta.y;
			if (_starBCardDic.ContainsKey(num5) && _starBCardDic.get_Item(num5).Count != 0)
			{
				List<int> cardList2 = _starBCardDic.get_Item(num5);
				StarCtrlProbabilityExplainV2 item4 = StarCtrlProbabilityExplainV2.GetItem(Content.gameObject, num5);
				num6 = 100f - num6;
				item4.ShowItem(num5, _starProbability.get_Item(num5), l == _hadStar.Count - 1, cardList2, num6, _cardUpDic, isUpPool);
				num4 += item4.Rect.sizeDelta.y;
			}
		}
		TipStrParent2.transform.SetAsLastSibling();
		num4 += Content.spacing * (float)(_hadStar.Count + 1) + (float)Content.padding.top;
		Content.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, num4);
	}

	public void OnClose()
	{
		HideDialog();
	}
}
