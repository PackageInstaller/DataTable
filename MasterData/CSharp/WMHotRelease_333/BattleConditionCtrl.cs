using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class BattleConditionCtrl : WMBaseDialog
{
	public CanvasGroup ConditionInfoPanel;

	public Text WinDesc;

	public Text FailDesc;

	public RectTransform Group;

	public GameObject ConditionGo;

	public Text[] StartsDesc;

	public Image[] Starts;

	public GameObject[] Lines;

	public GameObject[] Lines2;

	public Color NormalColor;

	public Color CompletedColor;

	private MapData _mapData;

	private float _moveValue;

	private float maxWidth = 350f;

	private List<string> _descList = new List<string>();

	private Dictionary<int, int> _needChangeStarDesc = new Dictionary<int, int>();

	private Sequence _tweener;

	public void Init(MapData mapData)
	{
		_mapData = mapData;
		if (WMClientLanguage.CurrentLanguage == Language.en)
		{
			WinDesc.text = mapData.desc;
			FailDesc.text = mapData.failDesc;
		}
		else
		{
			WinDesc.text = mapData.desc.Replace(" ", "\u00a0");
			FailDesc.text = mapData.failDesc.Replace(" ", "\u00a0");
		}
		ConditionGo.SetActive(mapData.type != MapType.Novice);
		_descList.Clear();
		_needChangeStarDesc.Clear();
		if (mapData.type != MapType.Novice)
		{
			_descList.Add(mapData.star1Desc);
			_descList.Add(mapData.star2Desc);
			_descList.Add(mapData.star3Desc);
			GetNeedChange();
			AddEnter(StartsDesc[0], mapData.star1Desc, 0);
			AddEnter(StartsDesc[1], mapData.star2Desc, 1);
			AddEnter(StartsDesc[2], mapData.star3Desc, 2);
			List<bool> starsRecord = MapData.starsRecord;
			for (int i = 0; i < Starts.Length; i++)
			{
				if (starsRecord.Count > i && starsRecord.get_Item(i))
				{
					ShowStarCompletedWhenInit(i);
					continue;
				}
				WMResourcesHelper.LoadSpriteToImage(Starts[i], "Battle", "ui-zd-xx");
				Starts[i].SetNativeSize();
				Lines[i].SetActive(value: false);
			}
		}
		LayoutRebuilder.ForceRebuildLayoutImmediate(Group);
		_moveValue = ConditionInfoPanel.GetComponent<RectTransform>().rect.width;
		HidePanel();
	}

	private void GetNeedChange()
	{
		if (_mapData.starsConditionDic == null)
		{
			return;
		}
		foreach (KeyValuePair<MapStarConditionType, List<KeyValuePair<string, int>>> item in _mapData.starsConditionDic)
		{
			if (item.Key == MapStarConditionType.DefeatPluralEnemies)
			{
				foreach (KeyValuePair<string, int> item2 in item.Value)
				{
					string[] array = item2.Key.Split(';');
					int num = int.Parse(array[0]);
					_needChangeStarDesc.Add(item2.Value, num + 1);
				}
			}
			else if (item.Key == MapStarConditionType.SpecMarkUnitDefeatPluralEnemies)
			{
				foreach (KeyValuePair<string, int> item3 in item.Value)
				{
					string[] array2 = item3.Key.Split(';');
					int num2 = int.Parse(array2[2]);
					_needChangeStarDesc.Add(item3.Value, num2 + 1);
				}
			}
			else if (item.Key == MapStarConditionType.DefeatSpecMarkEnemyMoreThanSpecTimes)
			{
				foreach (KeyValuePair<string, int> item4 in item.Value)
				{
					string[] array3 = item4.Key.Split(';');
					int num3 = int.Parse(array3[1]);
					_needChangeStarDesc.Add(item4.Value, num3 + 1);
				}
			}
			else if (item.Key == MapStarConditionType.RetreatEnemiesNotMoreThanNumber)
			{
				foreach (KeyValuePair<string, int> item5 in item.Value)
				{
					int num4 = int.Parse(item5.Key);
					_needChangeStarDesc.Add(item5.Value, num4 + 1);
				}
			}
			else if (item.Key == MapStarConditionType.RetreatPlayerUnitsMoreThanNumber)
			{
				foreach (KeyValuePair<string, int> item6 in item.Value)
				{
					int num5 = int.Parse(item6.Key);
					_needChangeStarDesc.Add(item6.Value, num5 + 1);
				}
			}
			else if (item.Key == MapStarConditionType.SpecCardIdUnitDefeatPluralEnemies)
			{
				foreach (KeyValuePair<string, int> item7 in item.Value)
				{
					string[] array4 = item7.Key.Split(';');
					int num6 = int.Parse(array4[1]);
					_needChangeStarDesc.Add(item7.Value, num6 + 1);
				}
			}
			else if (item.Key == MapStarConditionType.DefeatEnemiesWithinNumberOfRounds)
			{
				foreach (KeyValuePair<string, int> item8 in item.Value)
				{
					string[] array5 = item8.Key.Split(';');
					int value = int.Parse(array5[1]);
					_needChangeStarDesc.Add(item8.Value, value);
				}
			}
			else
			{
				if (item.Key != MapStarConditionType.PlayerUnitUseActiveSkill)
				{
					continue;
				}
				foreach (KeyValuePair<string, int> item9 in item.Value)
				{
					string[] array6 = item9.Key.Split(';');
					int value2 = int.Parse(array6[3]);
					_needChangeStarDesc.Add(item9.Value, value2);
				}
			}
		}
	}

	private void AddEnter(Text text, string value, int index)
	{
		RectTransform component = text.GetComponent<RectTransform>();
		string text2 = ((WMClientLanguage.CurrentLanguage != Language.en) ? value.Replace(" ", "\u00a0") : value);
		if (_needChangeStarDesc.ContainsKey(index + 1))
		{
			text.text = text2 + "(0/" + _needChangeStarDesc.get_Item(index + 1) + ")";
		}
		else
		{
			text.text = text2;
		}
		float size = ((!(text.preferredWidth > maxWidth)) ? text.preferredWidth : maxWidth);
		component.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size);
		if (text.preferredWidth > maxWidth)
		{
			RectTransform component2 = Lines2[index].GetComponent<RectTransform>();
			component2.sizeDelta = new Vector2(text.preferredWidth - maxWidth, component2.sizeDelta.y);
		}
	}

	public void ChangePanel(bool isShow = false)
	{
		if (isShow)
		{
			ShowPanel();
		}
		else
		{
			HidePanel();
		}
	}

	public void ShowPanel()
	{
		if (_tweener != null)
		{
			_tweener.Kill();
		}
		_tweener = DOTween.Sequence();
		_tweener.Append(ConditionInfoPanel.DOFade(1f, 0.15f));
		_tweener.Join(ConditionInfoPanel.transform.DOLocalMoveX(0f, 0.15f)).OnComplete(() =>
		{
			_tweener = null;
		});
	}

	public void HidePanel()
	{
		ConditionInfoPanel.alpha = 0f;
		ConditionInfoPanel.transform.localPosition = new Vector2(_moveValue, ConditionInfoPanel.transform.localPosition.y);
	}

	private void ShowStarCompletedWhenInit(int index)
	{
		Lines[index].GetComponent<Image>().color = CompletedColor;
		Lines[index].SetActive(value: true);
		Lines2[index].GetComponent<Image>().color = CompletedColor;
		Lines2[index].SetActive(value: true);
		ShowCompletedDescAndStarUI(index);
	}

	private void ShowStarCompleted(int order)
	{
		int num = order - 1;
		if (!Lines[num].activeSelf)
		{
			ShowCompletedDescAndStarUI(num);
		}
	}

	private void ShowCompletedDescAndStarUI(int index)
	{
		StartsDesc[index].color = CompletedColor;
		WMResourcesHelper.LoadSpriteToImage(Starts[index], "Battle", "ui-zd-xxgl");
		Starts[index].SetNativeSize();
		if (_needChangeStarDesc.ContainsKey(index + 1))
		{
			StartsDesc[index].text = _descList.get_Item(index) + "(" + _needChangeStarDesc.get_Item(index + 1) + "/" + _needChangeStarDesc.get_Item(index + 1) + ")";
		}
	}

	private void ShowStarNoCompleted(int order)
	{
		int num = order - 1;
		try
		{
			StartsDesc[num].color = NormalColor;
			WMResourcesHelper.LoadSpriteToImage(Starts[num], "Battle", "ui-zd-xx");
			Starts[num].SetNativeSize();
			Lines[num].SetActive(value: false);
		}
		catch (Exception ex)
		{
			Debug.LogError("星级评级悔棋出错：" + ex.Message + "  index:" + num);
		}
	}

	private void ShowStarFailed(int order)
	{
		int num = order - 1;
		if (!Lines[num].activeSelf)
		{
			Lines[num].GetComponent<Image>().color = NormalColor;
			Lines[num].SetActive(value: true);
			Lines2[num].GetComponent<Image>().color = NormalColor;
			Lines2[num].SetActive(value: true);
			StartsDesc[num].color = NormalColor;
		}
	}

	private void ShowProgress(string progress, int order)
	{
		int num = order - 1;
		if (!Lines[num].activeSelf)
		{
			StartsDesc[num].text = _descList.get_Item(num) + progress;
			LayoutRebuilder.ForceRebuildLayoutImmediate(Group);
		}
	}

	private void OnEnable()
	{
		MapData mapData = MapCtrl.inst.mapData;
		if (mapData.type != MapType.Novice && mapData.useNewStarRules)
		{
			BattleStarManager.Inst.OnStarCompleted += ShowStarCompleted;
			BattleStarManager.Inst.OnStarUndoCompleted += ShowStarNoCompleted;
			BattleStarManager.Inst.OnStarFailed += ShowStarFailed;
			BattleStarManager.Inst.OnStarProgress += ShowProgress;
		}
	}

	private void OnDisable()
	{
		MapData mapData = MapCtrl.inst.mapData;
		if (BattleStarManager.Inst != null && mapData.type != MapType.Novice && mapData.useNewStarRules)
		{
			BattleStarManager.Inst.OnStarCompleted -= ShowStarCompleted;
			BattleStarManager.Inst.OnStarUndoCompleted -= ShowStarNoCompleted;
			BattleStarManager.Inst.OnStarFailed -= ShowStarFailed;
			BattleStarManager.Inst.OnStarProgress -= ShowProgress;
		}
	}
}
