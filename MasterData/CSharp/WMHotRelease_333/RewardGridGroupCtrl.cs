using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RewardGridGroupCtrl : HotBehaviour
{
	public GameObject Type;

	public Text TypeText;

	public TextMeshProUGUI TypeTextMeshPro;

	public Transform RewardGridAnchor;

	public RectTransform Scroll;

	public RectTransform Mask;

	public CanvasGroup TypeCanvas;

	public const int ITEM_SIZE = 160;

	public static RewardGridGroupCtrl Show(Transform parent, RewardGridGroupType type, int minCount, List<ResourceModel> resList, CallBackFloat onLoadGridFinished, bool isScroll = false)
	{
		RewardGridGroupCtrl hotComponent = LogicUtils.AddGameObjectChild(parent, "ScenePrefabs/FinallyDialog/RewardGridGroup", -1, string.Empty).GetHotComponent<RewardGridGroupCtrl>();
		hotComponent.Init(type, minCount, resList, onLoadGridFinished, isScroll);
		return hotComponent;
	}

	private void Init(RewardGridGroupType type, int minCount, List<ResourceModel> resList, CallBackFloat onLoadGridFinished, bool isScroll = false)
	{
		if (resList == null)
		{
			resList = new List<ResourceModel>();
		}
		if (type == RewardGridGroupType.None || resList.Count == 0)
		{
			Type.SetActive(value: false);
		}
		else
		{
			string text = string.Empty;
			switch (type)
			{
			case RewardGridGroupType.Common:
				text = HotBehaviour.LANG("632");
				break;
			case RewardGridGroupType.FirstWin:
				text = HotBehaviour.LANG("633");
				break;
			case RewardGridGroupType.ThreeStars:
				text = HotBehaviour.LANG("394");
				break;
			case RewardGridGroupType.TwoStars:
				text = HotBehaviour.LANG("839");
				break;
			case RewardGridGroupType.OneStars:
				text = HotBehaviour.LANG("840");
				break;
			}
			TypeText.text = text;
			TypeTextMeshPro.text = "<rotate=90>" + text + "</rotate>";
			Type.SetActive(value: true);
		}
		Sequence s = DOTween.Sequence();
		TypeCanvas.alpha = 0f;
		TypeCanvas.DOFade(1f, 0.2f);
		for (int i = 0; i < minCount; i++)
		{
			if (i < resList.Count)
			{
				CommonResItemCtrl resItem = CommonResItemCtrl.GetItem(RewardGridAnchor.gameObject, null);
				resItem.ShowResUINewFrame(resList.get_Item(i).r_id.ToString(), resList.get_Item(i).r_num.ToString());
				CanvasGroup component = resItem.ResRarity.GetComponent<CanvasGroup>();
				component.alpha = 0f;
				s.Append(component.DOFade(1f, 0.2f).OnPlay(() =>
				{
					resItem.ShowLight();
				}));
				s.AppendInterval(0.1f);
			}
			else
			{
				RewardGridItemCtrl.Show(RewardGridAnchor);
			}
		}
		for (int num = minCount; num < resList.Count; num++)
		{
			CommonResItemCtrl resItem2 = CommonResItemCtrl.GetItem(RewardGridAnchor.gameObject, null);
			resItem2.ShowResUINewFrame(resList.get_Item(num).r_id.ToString(), resList.get_Item(num).r_num.ToString());
			CanvasGroup component2 = resItem2.ResRarity.GetComponent<CanvasGroup>();
			component2.alpha = 0f;
			s.Append(component2.DOFade(1f, 0.2f).OnPlay(() =>
			{
				resItem2.ShowLight();
			}));
			s.AppendInterval(0.1f);
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(RewardGridAnchor.GetComponent<RectTransform>());
		float spacing = RewardGridAnchor.GetComponent<HorizontalLayoutGroup>().spacing;
		float preferredWidth = RewardGridAnchor.GetComponent<HorizontalLayoutGroup>().preferredWidth;
		RewardGridAnchor.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, preferredWidth + spacing);
		Mask.sizeDelta = new Vector2(preferredWidth + spacing, 400f);
		Scroll.sizeDelta = new Vector2(preferredWidth + spacing, 153f);
		float num2 = Scroll.localPosition.x + preferredWidth + spacing;
		GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, num2);
		if (isScroll || resList.Count > 5)
		{
			Scroll.gameObject.GetComponent<ScrollRect>().enabled = true;
		}
		onLoadGridFinished?.Invoke(num2);
	}

	public void SetScrollWith(float width)
	{
		Scroll.sizeDelta = new Vector2(width, 153f);
	}
}
