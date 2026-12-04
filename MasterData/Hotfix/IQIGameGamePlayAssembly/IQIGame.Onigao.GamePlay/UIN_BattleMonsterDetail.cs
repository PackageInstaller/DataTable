using System.Collections.Generic;
using System.Linq;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UIN_BattleMonsterDetail : UIBaseNode
{
	protected class UIB_UIN_BattleMonsterDetail
	{
		public GameObject panel_Buff { get; protected set; }

		public GameObject buffListTitle { get; protected set; }

		public GameObject deBuffListTitle { get; protected set; }

		public GameObject buff { get; protected set; }

		public ExText buff_TxtNum { get; protected set; }

		public GameObject deBuff { get; protected set; }

		public GameObject buff_Empty { get; protected set; }

		public ExText buff_Num { get; protected set; }

		public ExText deBuff_TxtNum { get; protected set; }

		public ExText deBuff_Num { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("panel_Buff", out var value);
			panel_Buff = value;
			__binding.TryGetVariableValue<GameObject>("buffListTitle", out var value2);
			buffListTitle = value2;
			__binding.TryGetVariableValue<GameObject>("deBuffListTitle", out var value3);
			deBuffListTitle = value3;
			__binding.TryGetVariableValue<GameObject>("buff", out var value4);
			buff = value4;
			__binding.TryGetVariableValue<ExText>("buff_TxtNum", out var value5);
			buff_TxtNum = value5;
			__binding.TryGetVariableValue<GameObject>("deBuff", out var value6);
			deBuff = value6;
			__binding.TryGetVariableValue<GameObject>("buff_Empty", out var value7);
			buff_Empty = value7;
			__binding.TryGetVariableValue<ExText>("buff_Num", out var value8);
			buff_Num = value8;
			__binding.TryGetVariableValue<ExText>("deBuff_TxtNum", out var value9);
			deBuff_TxtNum = value9;
			__binding.TryGetVariableValue<ExText>("deBuff_Num", out var value10);
			deBuff_Num = value10;
		}
	}

	private ListScrollAdapter<UIN_BattleDetailBuff> _buffList;

	private ListScrollAdapter<UIN_BattleDetailBuff> _debuffList;

	private int _targetGuid;

	private readonly List<(int buffGuid, int previewCid)> _buffs = new List<(int, int)>();

	private readonly List<(int buffGuid, int previewCid)> _debuffs = new List<(int, int)>();

	protected UIB_UIN_BattleMonsterDetail ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIN_BattleMonsterDetail();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_buffList = InitListScroll<UIN_BattleDetailBuff>(ui.buff, OnBuffChanged);
		_debuffList = InitListScroll<UIN_BattleDetailBuff>(ui.deBuff, OnDebuffChanged);
	}

	protected override void OnShow()
	{
		RefreshMonsterDetail(Singleton<BattleManager>.Instance?.ctrl?.data?.GetUnit(_targetGuid));
	}

	protected override void OnHide()
	{
		_buffs.Clear();
		_debuffs.Clear();
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
		_buffs.Clear();
		_debuffs.Clear();
		_targetGuid = 0;
	}

	public void RefreshMonsterDetail(UnitView unit)
	{
		_targetGuid = unit?.guid ?? 0;
		BuffViewComponent rBuffComp = unit?.GetComponent<BuffViewComponent>(ETComponentType.BuffViewComponent);
		List<BuffView> buffs = rBuffComp?.buffs;
		_buffs.Clear();
		_debuffs.Clear();
		if (buffs != null)
		{
			for (int i = 0; i < buffs.Count; i++)
			{
				BuffView buffView = buffs.get_Item(i);
				if (buffView == null || !buffView.visible)
				{
					continue;
				}
				CfgBuff cfgBuff = TableCenter.buff.Get(buffView.buffID);
				if (cfgBuff != null && !string.IsNullOrEmpty(cfgBuff.Icon))
				{
					if (cfgBuff.Tag.Contains(1002))
					{
						_debuffs.Add((buffView.guid != 0) ? (buffView.guid, 0) : (0, buffView.buffID));
					}
					else
					{
						_buffs.Add((buffView.guid != 0) ? (buffView.guid, 0) : (0, buffView.buffID));
					}
				}
			}
		}
		_buffs.Sort(((int buffGuid, int previewCid) x, (int buffGuid, int previewCid) y) =>
		{
			rBuffComp.TryGetView(x, out var view);
			rBuffComp.TryGetView(y, out var view2);
			if (view.isSpBuff != view2.isSpBuff)
			{
				return -view.isSpBuff.CompareTo(view2.isSpBuff);
			}
			return (view.buffID == view2.buffID) ? buffs.IndexOf(view).CompareTo(buffs.IndexOf(view2)) : view.buffID.CompareTo(view2.buffID);
		});
		_debuffs.Sort(((int buffGuid, int previewCid) x, (int buffGuid, int previewCid) y) =>
		{
			rBuffComp.TryGetView(x, out var view);
			rBuffComp.TryGetView(y, out var view2);
			if (view.isSpBuff != view2.isSpBuff)
			{
				return -view.isSpBuff.CompareTo(view2.isSpBuff);
			}
			return (view.buffID == view2.buffID) ? buffs.IndexOf(view).CompareTo(buffs.IndexOf(view2)) : view.buffID.CompareTo(view2.buffID);
		});
		RefreshBuffUI();
	}

	private void RefreshBuffUI()
	{
		int count = _buffs.Count;
		int count2 = _debuffs.Count;
		bool flag = count <= 0 && count2 <= 0;
		ui.buff_Empty.SetActive(flag);
		ui.panel_Buff.SetActive(!flag);
		ui.buffListTitle.SetActive(count > 0);
		ui.deBuffListTitle.SetActive(count2 > 0);
		ui.buff_TxtNum.text = count.ToString();
		ui.buff_Num.text = count.ToString();
		ui.deBuff_TxtNum.text = count2.ToString();
		ui.deBuff_Num.text = count2.ToString();
		_buffList.RefillCells(count);
		_debuffList.RefillCells(count2);
	}

	private void OnBuffChanged(UIN_BattleDetailBuff item, int index)
	{
		RefreshBuffItem(item, _buffs.get_Item(index));
	}

	private void OnDebuffChanged(UIN_BattleDetailBuff item, int index)
	{
		RefreshBuffItem(item, _debuffs.get_Item(index));
	}

	private void RefreshBuffItem(UIN_BattleDetailBuff item, (int buffGuid, int previewCid) identity)
	{
		BuffViewComponent buffViewComponent = (Singleton<BattleManager>.Instance?.ctrl?.data?.GetUnit(_targetGuid))?.GetComponent<BuffViewComponent>(ETComponentType.BuffViewComponent);
		if (buffViewComponent == null || !buffViewComponent.TryGetView(identity, out var view) || !view.visible)
		{
			item.Hide();
			return;
		}
		item.Show();
		item.Refresh(view);
	}
}
