using System.Collections.Generic;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Tools.RuntimeDebug;
using UnityEngine;

namespace Lens.Gameplay.Tools.VisibleManager;

public sealed class VisibleMonitorView
{
	private const float LabelWidth = 180f;

	private const float SourceWidth = 180f;

	private const float PriorityWidth = 100f;

	private const float CountWidth = 80f;

	private const float FlagWidth = 90f;

	private EntityHandle m_target;

	private Vector2 m_scroll;

	private List<EEntityHideSource> m_viewHideReasons = new List<EEntityHideSource>(8);

	private List<EEntityHideSource> m_logicHideReasons = new List<EEntityHideSource>(8);

	private bool m_targetExpanded = true;

	private bool m_summaryExpanded = true;

	private bool m_visibleManagerExpanded = true;

	private bool m_controlPropertyExpanded = true;

	private bool m_effectHiddenExpanded = true;

	public void SetTarget(EntityHandle target)
	{
		m_target = target;
	}

	public void Draw(IDebugGui gui)
	{
		EntityHandle target = m_target;
		int num;
		object obj;
		if (target != null)
		{
			num = (target.IsValid() ? 1 : 0);
			if (num != 0)
			{
				obj = target.entity;
				goto IL_001f;
			}
		}
		else
		{
			num = 0;
		}
		obj = null;
		goto IL_001f;
		IL_001f:
		Entity entity = (Entity)obj;
		m_scroll = gui.BeginScrollView(m_scroll);
		if (num == 0 || entity == null)
		{
			gui.Label("Target: 请选择有效的Entity GameObject节点", bold: true);
			gui.EndScrollView();
			return;
		}
		AliveEntity aliveEntity = entity as AliveEntity;
		DrawTarget(gui, entity);
		if (aliveEntity == null || aliveEntity.data?.controlProperty == null)
		{
			gui.Separator("隐藏原因");
			DrawVisibleManager(gui, target);
			gui.Space(6f);
			gui.Label("仅AliveEntity支持ControlProperty");
			gui.EndScrollView();
		}
		else
		{
			ControlProperty controlProperty = aliveEntity.data.controlProperty;
			DrawSummary(gui, aliveEntity, controlProperty);
			gui.Separator("隐藏原因");
			DrawVisibleManager(gui, target);
			DrawControlProperty(gui, controlProperty);
			DrawEffectHidden(gui, controlProperty);
			gui.EndScrollView();
		}
	}

	private void DrawTarget(IDebugGui gui, Entity entity)
	{
		m_targetExpanded = gui.Foldout(m_targetExpanded, "Target");
		if (m_targetExpanded)
		{
			gui.BeginVertical(box: true);
			DrawRow(gui, "EntityId", entity.data.entityId.ToString());
			DrawRow(gui, "EntityType", entity.data.entityType.ToString());
			DrawRow(gui, "ConfigName", entity.data.configName ?? string.Empty);
			DrawRow(gui, "IsValid", entity.IsValid().ToString());
			gui.EndVertical();
		}
	}

	private void DrawSummary(IDebugGui gui, AliveEntity entity, ControlProperty controlProperty)
	{
		m_summaryExpanded = gui.Foldout(m_summaryExpanded, "Summary");
		if (m_summaryExpanded)
		{
			gui.BeginVertical(box: true);
			DrawRow(gui, Title("显示", "Show"), controlProperty.show.ToString());
			DrawRow(gui, Title("逻辑开关", "LogicActive"), controlProperty.logicActive.ToString());
			DrawRow(gui, Title("逻辑运行", "DataActive"), entity.data.active.ToString());
			DrawRow(gui, Title("碰撞运行", "ColliderActive"), controlProperty.colliderActive.ToString());
			DrawRow(gui, Title("特效显隐", "EffectShow"), IsEffectShow(controlProperty).ToString());
			gui.EndVertical();
		}
	}

	private void DrawVisibleManager(IDebugGui gui, EntityHandle target)
	{
		m_visibleManagerExpanded = gui.Foldout(m_visibleManagerExpanded, Title("外部显隐管理", "VisibleManager"));
		if (!m_visibleManagerExpanded)
		{
			return;
		}
		gui.BeginVertical(box: true);
		Lens.Gameplay.Modules.BigWorld.VisibleManager visbleMgr = AzurWorld.visbleMgr;
		if (visbleMgr == null)
		{
			gui.Label("AzurWorld.visbleMgr == null");
			gui.EndVertical();
			return;
		}
		m_viewHideReasons.Clear();
		m_logicHideReasons.Clear();
		visbleMgr.GetEntityHideReasonForDebug(target, ref m_viewHideReasons, Lens.Gameplay.Modules.BigWorld.VisibleManager.EVisibleSetterChannel.View);
		visbleMgr.GetEntityHideReasonForDebug(target, ref m_logicHideReasons, Lens.Gameplay.Modules.BigWorld.VisibleManager.EVisibleSetterChannel.Logic);
		bool flag = HasReasons(m_viewHideReasons);
		bool flag2 = HasReasons(m_logicHideReasons);
		if (flag)
		{
			DrawReasonList(gui, Title("隐藏原因", "View"), m_viewHideReasons);
		}
		if (flag & flag2)
		{
			gui.Space(6f);
		}
		if (flag2)
		{
			DrawReasonList(gui, Title("逻辑停止原因", "Logic"), m_logicHideReasons);
		}
		gui.EndVertical();
	}

	private void DrawControlProperty(IDebugGui gui, ControlProperty controlProperty)
	{
		m_controlPropertyExpanded = gui.Foldout(m_controlPropertyExpanded, Title("Entity内部", "ControlProperty"));
		if (m_controlPropertyExpanded)
		{
			gui.BeginVertical(box: true);
			bool hasContent = false;
			DrawVisibleDataGroup(gui, ref hasContent, Title("显隐原因", "Show Data"), controlProperty.m_entityShowActiveData);
			DrawVisibleDataGroup(gui, ref hasContent, Title("逻辑原因", "Logic Data"), controlProperty.m_entityLogicActiveData);
			DrawVisibleDataGroup(gui, ref hasContent, Title("碰撞开关原因", "Collider Data"), controlProperty.m_entityColldierActiveData);
			gui.EndVertical();
		}
	}

	private void DrawEffectHidden(IDebugGui gui, ControlProperty controlProperty)
	{
		m_effectHiddenExpanded = gui.Foldout(m_effectHiddenExpanded, Title("特效开关原因", "Effect Hidden"));
		if (m_effectHiddenExpanded)
		{
			gui.BeginVertical(box: true);
			controlProperty.EffectHideData?.ForEachActive((EEffectHiddenType type, int count) =>
			{
				DrawRow(gui, type.ToString(), count.ToString());
			});
			gui.EndVertical();
		}
	}

	private void DrawReasonList(IDebugGui gui, string title, List<EEntityHideSource> reasons)
	{
		gui.Label(title, bold: true);
		for (int i = 0; i < reasons.Count; i++)
		{
			gui.Label(reasons.get_Item(i).ToString());
		}
	}

	private void DrawVisibleDataGroup(IDebugGui gui, ref bool hasContent, string title, EntityVisibleData data)
	{
		if (HasVisibleData(data))
		{
			if (hasContent)
			{
				gui.Space(6f);
			}
			DrawVisibleData(gui, title, data);
			hasContent = true;
		}
	}

	private void DrawVisibleData(IDebugGui gui, string title, EntityVisibleData data)
	{
		gui.Label(title, bold: true);
		List<EntityVisibleData.EntityVisibleStruct> entityVisibleStructs = data.entityVisibleStructs;
		gui.BeginHorizontal();
		gui.Label("Source", bold: true, 180f);
		gui.Label("Priority", bold: true, 100f);
		gui.Label("Count", bold: true, 80f);
		gui.Label("Flag", bold: true, 90f);
		gui.EndHorizontal();
		for (int i = 0; i < entityVisibleStructs.Count; i++)
		{
			EntityVisibleData.EntityVisibleStruct entityVisibleStruct = entityVisibleStructs.get_Item(i);
			gui.BeginHorizontal();
			gui.Label(entityVisibleStruct.sourceType.ToString(), bold: false, 180f);
			gui.Label(entityVisibleStruct.priority.ToString(), bold: false, 100f);
			gui.Label(entityVisibleStruct.count.ToString(), bold: false, 80f);
			gui.Label(entityVisibleStruct.flag ? "Show" : "Hide", bold: false, 90f);
			gui.EndHorizontal();
		}
	}

	private static bool HasReasons(List<EEntityHideSource> reasons)
	{
		if (reasons != null)
		{
			return reasons.Count > 0;
		}
		return false;
	}

	private static bool HasVisibleData(EntityVisibleData data)
	{
		if (data?.entityVisibleStructs != null)
		{
			return data.entityVisibleStructs.Count > 0;
		}
		return false;
	}

	private static void DrawRow(IDebugGui gui, string label, string value)
	{
		gui.BeginHorizontal();
		gui.Label(label, bold: false, 180f);
		gui.Label(value ?? string.Empty);
		gui.EndHorizontal();
	}

	private static string Title(string chinese, string english)
	{
		if (string.IsNullOrEmpty(english) || chinese == english)
		{
			return chinese;
		}
		return chinese + "(" + english + ")";
	}

	private static bool IsEffectShow(ControlProperty controlProperty)
	{
		EffectHiddenData effectHideData = controlProperty.EffectHideData;
		if (effectHideData != null)
		{
			return effectHideData.activeMask == EEffectHiddenType.None;
		}
		return true;
	}
}
