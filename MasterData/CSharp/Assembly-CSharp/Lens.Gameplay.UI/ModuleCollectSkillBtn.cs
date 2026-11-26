using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class ModuleCollectSkillBtn : UIModule
{
	protected const string COLLECTION_TOOL_ACTIVE = "collectionToolActive";

	protected const string COLLECTION_CONTENT = "collectionContent";

	protected const string IMG_TOOL = "img_tool";

	protected const string TXT_EFFICIENCY = "txt_efficiency";

	protected const string GO_CANVAS_EFFICIENCY = "go_canvas_efficiency";

	protected GameObjectBinderWrapBool m_collectionToolActive;

	protected GameObjectBinderWrapBool m_collectionContent;

	protected LImageBinderWrap<string> m_imgTool;

	protected LTextMeshProUGUIBinderWrap<string> m_txtEfficiency;

	protected GameObjectBinderWrapBool m_goCanvasEfficiency;

	protected const string EFFICIENCY_ANI = "EfficiencyAni";

	protected Animation m_efficiencyAni;

	private bool m_isCollecting;

	private int m_toolTypeId;

	private TimerComponent m_timer;

	private bool canShowCollect;

	public override void BindComponent()
	{
		base.BindComponent();
		m_efficiencyAni = bind.GetComponent<Animation>("EfficiencyAni");
		m_collectionToolActive = new GameObjectBinderWrapBool("collectionToolActive", bind);
		m_collectionContent = new GameObjectBinderWrapBool("collectionContent", bind);
		m_imgTool = new LImageBinderWrap<string>("img_tool", bind);
		m_txtEfficiency = new LTextMeshProUGUIBinderWrap<string>("txt_efficiency", bind);
		m_goCanvasEfficiency = new GameObjectBinderWrapBool("go_canvas_efficiency", bind);
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		m_isCollecting = false;
		m_collectionToolActive.Value = false;
		EventAdapter<ECollectionToolStoreEvent>.instance.Listen(ECollectionToolStoreEvent.DataUpdate, OnEventRefreshCollectionTool);
		EventAdapter<ECollectionToolStoreEvent>.instance.Listen(ECollectionToolStoreEvent.TriggerCollect, OnEventTriggerCollect);
		EventAdapter<ECollectionToolStoreEvent>.instance.Listen(ECollectionToolStoreEvent.CollectStatusChange, OnEventCollectStatusChange);
		EventAdapter<ECollectionToolStoreEvent>.instance.Listen(ECollectionToolStoreEvent.CollectTriggerBtnChange, CollectTriggerBtnChange);
		AzurWorld.formationMgr.RegisterEvent(EFormationEvent.ESyncFormationServerData, OnSyncFormationServerData);
	}

	public override void OnClose()
	{
		base.OnClose();
		m_timer.ClearTimer();
		EventAdapter<ECollectionToolStoreEvent>.instance.Cancel(ECollectionToolStoreEvent.DataUpdate, OnEventRefreshCollectionTool);
		EventAdapter<ECollectionToolStoreEvent>.instance.Cancel(ECollectionToolStoreEvent.TriggerCollect, OnEventTriggerCollect);
		EventAdapter<ECollectionToolStoreEvent>.instance.Cancel(ECollectionToolStoreEvent.CollectStatusChange, OnEventCollectStatusChange);
		EventAdapter<ECollectionToolStoreEvent>.instance.Cancel(ECollectionToolStoreEvent.CollectTriggerBtnChange, CollectTriggerBtnChange);
		AzurWorld.formationMgr.UnregisterEvent(EFormationEvent.ESyncFormationServerData, OnSyncFormationServerData);
	}

	private void OnEventTriggerCollect(ECollectionToolStoreEvent id, VarList var)
	{
		bool isIn = var.GetBool(0);
		int toolTypeId = var.GetInt(1);
		TriggerCollect(isIn, toolTypeId);
	}

	private void TriggerCollect(bool isIn, int toolTypeId)
	{
		canShowCollect = isIn || m_isCollecting;
		m_collectionToolActive.Value = canShowCollect && CanShowCollectionToolUi();
		if (!m_isCollecting)
		{
			m_toolTypeId = toolTypeId;
		}
		if (m_toolTypeId > 0)
		{
			if (canShowCollect && CanShowCollectionToolUi())
			{
				RefreshCollectionTool();
			}
			else
			{
				m_goCanvasEfficiency.Value = false;
			}
		}
	}

	private bool CanShowCollectionToolUi()
	{
		return StoreManager.GetStore<CollectionToolStore>()?.CanUseCollectionTool() ?? false;
	}

	private void OnEventRefreshCollectionTool(ECollectionToolStoreEvent id, VarList var)
	{
		RefreshCollectionTool();
	}

	private void RefreshCollectionTool()
	{
		if (m_toolTypeId <= 0)
		{
			return;
		}
		CollectionToolStore store = StoreManager.GetStore<CollectionToolStore>();
		if (store == null || !store.CanUseCollectionTool())
		{
			m_goCanvasEfficiency.Value = false;
			return;
		}
		int bestToolConfigId = store.GetBestToolConfigId(m_toolTypeId);
		if (bestToolConfigId <= 0)
		{
			m_goCanvasEfficiency.Value = false;
			return;
		}
		TDCollectionTool data = TDBaseTable<TDCollectionToolTable, TDCollectionTool, int>.GetData(bestToolConfigId);
		if (data.rowOffset == 0)
		{
			m_goCanvasEfficiency.Value = false;
			return;
		}
		TDCollectionToolType data2 = TDBaseTable<TDCollectionToolTypeTable, TDCollectionToolType, int>.GetData(m_toolTypeId);
		if (data2.rowOffset != 0 && data2.typeIcon != null && data2.typeIcon.Length != 0)
		{
			if (data.dropRate == 0)
			{
				m_goCanvasEfficiency.Value = false;
				return;
			}
			m_goCanvasEfficiency.Value = true;
			m_imgTool.Value = data2.typeIcon[0];
			float num = Mathf.Floor((float)data.dropRate / 100f);
			m_txtEfficiency.Value = string.Format(TDWordsTable.GetValue("ui_gather_manifestation"), num);
		}
	}

	private void OnEventCollectStatusChange(ECollectionToolStoreEvent id, VarList var)
	{
		bool flag = var.GetBool(0);
		PlayAnim(flag);
		RefreshCollectionStatus(flag);
	}

	private void CollectTriggerBtnChange(ECollectionToolStoreEvent id, VarList var)
	{
		bool flag = var.GetBool(0);
		int num = var.GetInt(1);
		if (!flag && m_toolTypeId == num)
		{
			TriggerCollect(isIn: false, num);
		}
	}

	private void PlayAnim(bool isIn)
	{
		if (isIn)
		{
			m_efficiencyAni.Play("anim_effciency_show");
		}
		else if (m_goCanvasEfficiency.Value)
		{
			m_efficiencyAni.Play("anim_effciency_hide");
			m_timer.AddTimerOnce("animTimer", (float time) =>
			{
				m_goCanvasEfficiency.Value = false;
			}, 0.167f);
		}
	}

	private void RefreshCollectionStatus(bool isBegin)
	{
		m_isCollecting = isBegin;
		m_collectionContent.Value = isBegin;
	}

	private void OnSyncFormationServerData(EFormationEvent id, VarList args)
	{
		PlayAnim(isIn: false);
		RefreshCollectionStatus(isBegin: false);
	}
}
