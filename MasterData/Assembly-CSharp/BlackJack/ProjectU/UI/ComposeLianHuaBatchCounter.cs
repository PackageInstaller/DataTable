using System;
using System.Collections.Generic;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class ComposeLianHuaBatchCounter : UIControllerBase
{
	public Action<int> ActionOnCountChange;

	private List<ItemInfo> m_needItemsPerCompose;

	private int m_itemChooseCount;

	private int m_itemChooseMaxCount;

	private const int MaxCount = 10;

	[AutoBind("./AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_incBtn;

	[AutoBind("./AddButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_incBtnState;

	[AutoBind("./ReduceButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_decBtn;

	[AutoBind("./ReduceButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_decBtnState;

	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_countText;

	[AutoBind("./MaxButton", AutoBindAttribute.InitState.NotInit, false)]
	public ButtonEx m_resetToMaxBtn;

	[AutoBind("./MaxButton", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_resetToMaxBtnState;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_incBtn.AddClickListener(() =>
		{
			OnIncDecCount(1);
		});
		m_decBtn.AddClickListener(() =>
		{
			OnIncDecCount(-1);
		});
		m_resetToMaxBtn.AddClickListener(() =>
		{
			OnResetCount(p1: true);
		});
	}

	public int UpdateCounter(List<ItemInfo> p1, int p2)
	{
		m_needItemsPerCompose = p1;
		UpdateMaxCount();
		m_itemChooseCount = Math.Min(m_itemChooseMaxCount, Math.Max(1, p2));
		SetItemChooseCount(m_itemChooseCount);
		return m_itemChooseCount;
	}

	private void OnIncDecCount(int p1)
	{
		SetItemChooseCount(m_itemChooseCount + p1);
	}

	private void SetItemChooseCount(int p1)
	{
		if (p1 >= 1 && p1 <= m_itemChooseMaxCount)
		{
			m_itemChooseCount = p1;
		}
		m_decBtnState.SetToUIStateExtra((m_itemChooseCount <= 1) ? "Grey" : "Normal");
		m_incBtnState.SetToUIStateExtra((m_itemChooseCount >= m_itemChooseMaxCount) ? "Grey" : "Normal");
		m_resetToMaxBtnState.SetToUIStateExtra((m_itemChooseCount >= m_itemChooseMaxCount) ? "Grey" : "Normal");
		m_countText.text = m_itemChooseCount.ToString();
		if (ActionOnCountChange != null)
		{
			ActionOnCountChange(m_itemChooseCount);
		}
	}

	private void OnResetCount(bool p1)
	{
		UpdateMaxCount();
		SetItemChooseCount((!p1) ? 1 : Math.Max(1, m_itemChooseMaxCount));
	}

	private void UpdateMaxCount()
	{
		m_itemChooseMaxCount = 10;
		foreach (ItemInfo item in m_needItemsPerCompose)
		{
			int num = GameStaticVar.gamePlayer._0024Sud(item.ItemId, item.ItemType);
			m_itemChooseMaxCount = Math.Min(m_itemChooseMaxCount, Math.Max(1, num / item.Count));
		}
	}
}
