using System.Collections.Generic;
using DG.Tweening;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using HttpProto;
using UnityEngine;

namespace GameLogic.UI;

public class UICtrl_rewardItemListEclipse : MonoBehaviour
{
	private static readonly int _NUMBER_PER_LINE = int.MaxValue;

	private static readonly int _STEP_X = 160;

	private static readonly int _STEP_Y = 0;

	public UIPanel uiPanel;

	public Transform uiTrans_addTo;

	private List<UIComponent_RewardItem> _listComponent = new List<UIComponent_RewardItem>();

	private bool clearFlag;

	public void InitDepth(UIPanel parent)
	{
		UIPanel component = GetComponent<UIPanel>();
		if (component != null)
		{
			component.depth = parent.depth + 3;
		}
	}

	public void ResetPanelPosition()
	{
		UIPanel component = GetComponent<UIPanel>();
		if (component != null)
		{
			GLMisc.ResetDraggablePanelPosition_hori(component);
		}
	}

	public void RefreshData(List<ProtoData_Item> in_listItem, int rewardType, bool gained, bool isResult = false, TipsType tipsType = TipsType.Preview)
	{
		ClearComponent();
		updateUI(in_listItem, rewardType, gained, isResult, tipsType);
	}

	public void RefreshData(List<List<int>> in_listItem, int rewardType, bool gained, bool isResult = false, TipsType tipsType = TipsType.Preview)
	{
		ClearComponent();
		updateUI(in_listItem, rewardType, gained, isResult, tipsType);
	}

	public void ClearComponent()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			GLMisc.ReleaseUIComponent(_listComponent.get_Item(i));
		}
		_listComponent.Clear();
	}

	private void OnDisable()
	{
		clearFlag = true;
	}

	private void updateUI(List<ProtoData_Item> in_listItem, int rewardType, bool gained, bool isResult = false, TipsType tipsType = TipsType.Preview)
	{
		if (in_listItem != null)
		{
			if (clearFlag)
			{
				ClearComponent();
				clearFlag = false;
			}
			for (int i = 0; i < in_listItem.Count; i++)
			{
				createComponent(in_listItem.get_Item(i), rewardType, gained, isResult, tipsType);
			}
			repositionComponent();
		}
	}

	private void createComponent(ProtoData_Item in_item, int rewardType, bool gained = false, bool isResult = false, TipsType tipsType = TipsType.Preview)
	{
		if (in_item == null)
		{
			return;
		}
		UIComponent_RewardItem uIComponent = GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, uiTrans_addTo);
		if (!(uIComponent == null))
		{
			uIComponent.gameObject.name = Name_UIComponent.UIComponent_item + "_" + _listComponent.Count;
			uIComponent.RefreshData(new CompItemData(in_item), in_item.rewardType, gained, isResult, () =>
			{
				CommonUI.ShowCommonItemTips(in_item, null, tipsType);
			});
			_listComponent.Add(uIComponent);
		}
	}

	private void updateUI(List<List<int>> in_listItem, int rewardType, bool gained, bool isResult = false, TipsType tipsType = TipsType.Preview)
	{
		if (in_listItem != null)
		{
			if (clearFlag)
			{
				ClearComponent();
				clearFlag = false;
			}
			for (int i = 0; i < in_listItem.Count; i++)
			{
				createComponent(in_listItem.get_Item(i), rewardType, gained, isResult, tipsType);
			}
			repositionComponent();
		}
	}

	private void createComponent(List<int> in_item, int rewardType, bool gained = false, bool isResult = false, TipsType tipsType = TipsType.Preview)
	{
		if (in_item == null || in_item.Count < 2)
		{
			return;
		}
		UIComponent_RewardItem uIComponent = GLMisc.GetUIComponent<UIComponent_RewardItem>(Name_UIComponent.UIComponent_RewardItem, uiTrans_addTo);
		if (uIComponent == null)
		{
			return;
		}
		uIComponent.gameObject.name = Name_UIComponent.UIComponent_item + "_" + _listComponent.Count + "(" + in_item.get_Item(0) + ")";
		GameData_Item itemData = Singleton<DataHub>.Get().GetData<GameData_Item>(in_item.get_Item(0));
		if (itemData == null)
		{
			return;
		}
		int in_level = ((in_item.Count >= 3) ? in_item.get_Item(2) : 0);
		int in_exp = ((in_item.Count >= 4) ? in_item.get_Item(3) : 0);
		ProtoData_Item proto = new ProtoData_Item(in_item.get_Item(0), in_item.get_Item(1), in_level, in_exp);
		if (in_item.Count == 5)
		{
			uIComponent.RefreshData(new CompItemData(proto), in_item.get_Item(4), gained, isResult, () =>
			{
				CommonUI.ShowCommonItemTips(itemData, null, tipsType);
			});
		}
		else if (in_item.Count == 3)
		{
			uIComponent.RefreshData(new CompItemData(proto), in_item.get_Item(2), gained, isResult, () =>
			{
				CommonUI.ShowCommonItemTips(itemData, null, tipsType);
			});
		}
		else
		{
			uIComponent.RefreshData(new CompItemData(proto), rewardType, gained, isResult, () =>
			{
				CommonUI.ShowCommonItemTips(itemData, null, tipsType);
			});
		}
		_listComponent.Add(uIComponent);
	}

	public void SetDatasOfGainAndType(List<Vector2> listVector2s, bool isPassed)
	{
		bool isGained = false;
		for (int i = 0; i < listVector2s.Count; i++)
		{
			_listComponent.get_Item(i).SetGainAndType(isGained, isPassed && (int)listVector2s.get_Item(i).y == 1);
			GLMisc.SetActive(_listComponent.get_Item(i).uiLabel_count, in_enable: false);
		}
	}

	public void ReplaceComponent()
	{
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < _listComponent.Count; i++)
		{
			zero.x = i * _STEP_X;
			_listComponent.get_Item(i).transform.localPosition = zero;
		}
	}

	public void ReplaceBossComponent()
	{
		Vector3 zero = Vector3.zero;
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < _listComponent.Count; i++)
		{
			_listComponent.get_Item(i).transform.localScale = Vector3.one;
			num = i % 6;
			num2 = i / 6;
			zero.x = num * 110;
			zero.y = 9 - num2 * 100;
			_listComponent.get_Item(i).transform.localPosition = zero;
		}
	}

	private void repositionComponent()
	{
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < _listComponent.Count; i++)
		{
			zero.z = _listComponent.get_Item(i).transform.localPosition.z;
			zero.x = i % _NUMBER_PER_LINE * _STEP_X;
			zero.y = i / _NUMBER_PER_LINE * _STEP_Y;
			_listComponent.get_Item(i).transform.localScale = 0.9f * Vector3.one;
			if (_listComponent.get_Item(i).transform.localPosition != zero)
			{
				_listComponent.get_Item(i).transform.localPosition = zero;
			}
		}
	}

	public void ShowAppearAnim()
	{
		for (int i = 0; i < _listComponent.Count; i++)
		{
			_listComponent.get_Item(i).GetComponent<UIWidget>().alpha = 0f;
		}
		RecursionAnim(0);
	}

	private void RecursionAnim(int index)
	{
		if (index >= _listComponent.Count)
		{
			return;
		}
		UIWidget midWdt = _listComponent.get_Item(index).GetComponent<UIWidget>();
		DOTween.To(() => midWdt.alpha, (float a) =>
		{
			midWdt.alpha = a;
		}, 0.2f, 0.2f).OnComplete(() =>
		{
			DOTween.To(() => midWdt.alpha, (float a) =>
			{
				midWdt.alpha = a;
			}, 1f, 0.4f);
			RecursionAnim(++index);
		});
	}
}
