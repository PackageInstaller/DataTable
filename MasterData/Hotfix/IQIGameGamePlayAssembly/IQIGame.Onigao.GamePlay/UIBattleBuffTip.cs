using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;
using UnityEngine.UI;

namespace IQIGame.Onigao.GamePlay;

public class UIBattleBuffTip : UIBaseWindow
{
	protected class UIB_UIBattleBuffTip
	{
		public ExButtonBack button_Close { get; protected set; }

		public GameObject uIN_BattleBuffTipItem { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExButtonBack>("button_Close", out var value);
			button_Close = value;
			__binding.TryGetVariableValue<GameObject>("uIN_BattleBuffTipItem", out var value2);
			uIN_BattleBuffTipItem = value2;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UIBattleBuffTip",
		parentPath = "Battle",
		layer = EUILayer.Normal
	};

	private ListScrollAdapter<UIN_BattleBuffTipItem> _buffList;

	private List<(int buffGuid, int previewCid)> _buffs = new List<(int, int)>();

	private int _targetGuid;

	private int _spBuff = -1;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UIBattleBuffTip ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UIBattleBuffTip();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		_buffList = InitListScroll<UIN_BattleBuffTipItem>(ui.uIN_BattleBuffTipItem, OnBuffChanged);
	}

	protected override void OnShow(UIBaseData data)
	{
		if (data is UD_BattleBuffTip uD_BattleBuffTip)
		{
			_targetGuid = uD_BattleBuffTip.targetGuid;
			_spBuff = uD_BattleBuffTip.spBuff;
			ShowBuff(uD_BattleBuffTip.buffs);
		}
	}

	protected override void OnHide()
	{
		_buffs.Clear();
		_targetGuid = 0;
		_spBuff = -1;
	}

	protected override void AddUGUIListener()
	{
		ui.button_Close.onClick.AddListener(Close);
	}

	protected override void AddMsgListeners()
	{
		uiMsgDispatcher.AddListener<UnitView>(MsgEventType.BattleView_Buff, OnUnitBuffChanged);
		uiMsgDispatcher.AddListener<UnitView>(MsgEventType.BattleView_UnitRemove, OnUnitRemoved);
		uiMsgDispatcher.AddListener<int>(MsgEventType.BattleView_Round, OnRoundChanged);
	}

	protected override void OnDispose()
	{
		_buffs.Clear();
		_targetGuid = 0;
		_spBuff = -1;
	}

	private void ShowBuff(IReadOnlyList<(int buffGuid, int previewCid)> buffs)
	{
		_buffs.Clear();
		UnitView unitView = Singleton<BattleManager>.Instance?.ctrl?.data?.GetUnit(_targetGuid);
		BuffViewComponent rBuffComp = unitView?.GetComponent<BuffViewComponent>(ETComponentType.BuffViewComponent);
		if (unitView != null && !unitView.disposed && rBuffComp != null)
		{
			for (int i = 0; i < buffs.Count; i++)
			{
				if (rBuffComp.TryGetView(buffs.get_Item(i), out var view) && view.visible)
				{
					CfgBuff cfgBuff = TableCenter.buff.Get(view.buffID);
					if (cfgBuff != null && !string.IsNullOrEmpty(cfgBuff.Icon))
					{
						_buffs.Add(buffs.get_Item(i));
					}
				}
			}
			_buffs.Sort(((int buffGuid, int previewCid) x, (int buffGuid, int previewCid) y) =>
			{
				rBuffComp.TryGetView(x, out var view2);
				rBuffComp.TryGetView(y, out var view3);
				return (view2.isSpBuff == view3.isSpBuff) ? rBuffComp.buffs.IndexOf(view2).CompareTo(rBuffComp.buffs.IndexOf(view3)) : (-view2.isSpBuff.CompareTo(view3.isSpBuff));
			});
		}
		_buffList.RefillCells(_buffs.Count);
		LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)ui.uIN_BattleBuffTipItem.transform.parent);
	}

	private void OnUnitBuffChanged(UnitView unit)
	{
		if (unit.guid == _targetGuid)
		{
			BuffViewComponent component = unit.GetComponent<BuffViewComponent>(ETComponentType.BuffViewComponent);
			if (component != null)
			{
				UD_BattleBuffTip uD_BattleBuffTip = UD_BattleBuffTip.Create(_targetGuid, component.buffs, _spBuff);
				ShowBuff(uD_BattleBuffTip.buffs);
				ClassPool<UD_BattleBuffTip>.Put(uD_BattleBuffTip);
			}
		}
	}

	private void OnRoundChanged(int round)
	{
		UnitView unitView = Singleton<BattleManager>.Instance?.ctrl?.data?.GetUnit(_targetGuid);
		if (unitView != null && !unitView.disposed)
		{
			OnUnitBuffChanged(unitView);
		}
	}

	private void OnUnitRemoved(UnitView unit)
	{
		if (unit.guid == _targetGuid)
		{
			_buffs.Clear();
			_buffList.RefillCells(0);
			_targetGuid = 0;
		}
	}

	private void OnBuffChanged(UIN_BattleBuffTipItem item, int index)
	{
		BuffViewComponent buffViewComponent = (Singleton<BattleManager>.Instance?.ctrl?.data?.GetUnit(_targetGuid))?.GetComponent<BuffViewComponent>(ETComponentType.BuffViewComponent);
		if (buffViewComponent == null || !buffViewComponent.TryGetView(_buffs.get_Item(index), out var view) || !view.visible)
		{
			item.Hide();
			return;
		}
		item.Show();
		item.ShowBuff(view);
	}
}
