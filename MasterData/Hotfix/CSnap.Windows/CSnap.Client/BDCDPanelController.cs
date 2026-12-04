using System;
using System.Collections.Generic;
using System.Text;
using CSnap.Core;
using CSnap.UIFramework;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using UnityEngine;
using UnityEngine.EventSystems;

namespace CSnap.Client;

public class BDCDPanelController : APanelController
{
	private const int MaxDisplayCount = 4;

	private MonoBDCDPanelController monoData;

	private PassiveSkillComponent cur_passiveSkillComponent;

	private List<int> addPassiveSkillIds = new List<int>();

	private Queue<int> removePassiveSkillIds = new Queue<int>();

	private Queue<BDCDTemplateItemView> removeskillItems = new Queue<BDCDTemplateItemView>();

	private HashSet<int> cur_passiveSkillId = new HashSet<int>();

	private List<BDCDTemplateItemView> cur_passiveSkillItem = new List<BDCDTemplateItemView>();

	private HudState _hudState = HudState.PlayerDead | HudState.GameResultHideUI;

	private StringBuilder m_sb = new StringBuilder();

	private uint m_localRoleEntityId;

	private BDCDTemplateItemView m_curdTipsItemView;

	private List<int> m_listBDGroupId;

	private List<int> m_listRefreshBDGroupId;

	protected override void OnOpen()
	{
		m_listBDGroupId = CollectionPool<List<int>, int>.Get();
		m_listRefreshBDGroupId = CollectionPool<List<int>, int>.Get();
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		IMessageSystem service = world.GetService<IMessageSystem>("MessageService");
		service.AddListenerCB<uint, uint>(5001u, OnCharacterChangeNotiry);
		service.AddListenerCB(9015u, OnEntityReconnectRebuildFinish);
		Entity entity = PawnUtil.LocalRoleEntity(world);
		if (entity != null)
		{
			m_localRoleEntityId = entity.ID;
		}
		(PawnUtil.LocalPlayerEntity(world)?.GetComponent<PlayerBDDataComponent, Game>())?.OnRep_BDGrooveList.AddOnRepListener(OnBDGrooveListRefresh);
		cur_passiveSkillComponent = ((entity != null) ? entity.GetComponent<PassiveSkillComponent>() : null);
		AddCompListener();
		AddUpdate();
		monoData.transTips.gameObject.SetActive(value: false);
		m_curdTipsItemView = null;
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: true, _hudState);
	}

	protected override void OnClose()
	{
		MonoSingleton<UIViewManager>.Instance.SetGlobalNeedHidePanel(this, add: false, _hudState);
		World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
		IMessageSystem service = world.GetService<IMessageSystem>("MessageService");
		service.RemoveListenerCB<uint, uint>(5001u, OnCharacterChangeNotiry);
		service.RemoveListenerCB(9015u, OnEntityReconnectRebuildFinish);
		(PawnUtil.LocalPlayerEntity(world)?.GetComponent<PlayerBDDataComponent, Game>())?.OnRep_BDGrooveList.RemoveOnRepListener(OnBDGrooveListRefresh);
		RemoveCompListener();
		RemoveUpdate();
		if (m_listBDGroupId != null)
		{
			CollectionPool<List<int>, int>.Release(m_listBDGroupId);
			m_listBDGroupId = null;
		}
		if (m_listRefreshBDGroupId != null)
		{
			CollectionPool<List<int>, int>.Release(m_listRefreshBDGroupId);
			m_listRefreshBDGroupId = null;
		}
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	public override void OnMonitoredHudStateChange()
	{
		if (!MonoSingleton<UIViewManager>.Instance.CheckCanShow(ScreenId))
		{
			Hide();
		}
		else
		{
			Show();
		}
	}

	private void OnEntityReconnectRebuildFinish()
	{
		OnCharacterChangeNotiry(m_localRoleEntityId, m_localRoleEntityId);
	}

	private void OnCharacterChangeNotiry(uint oldEntityId, uint newEntityId)
	{
		m_localRoleEntityId = newEntityId;
		RemoveCompListener();
		ClearAllItem();
		Entity entity = MonoSingleton<UIViewManager>.Instance.GetWorld().GetEntity(m_localRoleEntityId);
		if (entity != null)
		{
			cur_passiveSkillComponent = entity.GetComponent<PassiveSkillComponent>();
			AddCompListener();
			addPassiveSkillIds.AddRange(cur_passiveSkillComponent.PassiveSkillComp.AllSkillDic.Keys);
		}
	}

	private void OnBDGrooveListRefresh(VersionList<int> oldValue, VersionList<int> newValue)
	{
		if (m_listRefreshBDGroupId != null)
		{
			m_listRefreshBDGroupId.Clear();
			m_listRefreshBDGroupId.AddRange(newValue);
		}
	}

	protected override void OnUpdate()
	{
		if (m_localRoleEntityId != 0)
		{
			World world = MonoSingleton<UIViewManager>.Instance.GetWorld();
			DrawCDPanel();
			if (monoData.transTips.gameObject.activeSelf && m_curdTipsItemView != null)
			{
				DrawTips(world);
			}
		}
	}

	private void DrawTips(World world)
	{
		PassiveSkillBase passiveSkill = PassiveSkillUtils.GetPassiveSkill(world, m_localRoleEntityId, m_curdTipsItemView.bdId);
		if (passiveSkill != null)
		{
			if (passiveSkill.GetPassiveSkillDuration() > 0f)
			{
				m_sb.Length = 0;
				m_sb.Append(Mathf.CeilToInt(passiveSkill.GetPassiveSkillDuration()));
				m_sb.Append("s");
				monoData.txtCd.SetText(m_sb.ToString());
			}
			else
			{
				monoData.txtCd.SetText(0uL);
			}
		}
	}

	private void DrawCDPanel()
	{
		if (cur_passiveSkillComponent == null || cur_passiveSkillComponent.PassiveSkillComp == null)
		{
			return;
		}
		foreach (BDCDTemplateItemView item2 in cur_passiveSkillItem)
		{
			if (item2 == null)
			{
				continue;
			}
			if (cur_passiveSkillComponent.PassiveSkillComp.AllSkillDic.TryGetValue(item2.passiveSkillId, out PassiveSkillBase value))
			{
				item2.UpdataItem(value);
				if (item2.IsRemove)
				{
					removeskillItems.Enqueue(item2);
				}
			}
			else
			{
				removeskillItems.Enqueue(item2);
			}
		}
		bool flag = false;
		BDCDTemplateItemView item = default;
		while (removeskillItems.TryDequeue(ref item))
		{
			flag = true;
			RemoveItem(item);
		}
		for (int i = 0; i < addPassiveSkillIds.Count; i++)
		{
			int num = addPassiveSkillIds.get_Item(i);
			if (CheckIsValid(num))
			{
				flag = true;
				PassiveSkillBase skillBase = cur_passiveSkillComponent.PassiveSkillComp.AllSkillDic.get_Item(num);
				CreateItem(skillBase);
			}
		}
		addPassiveSkillIds.Clear();
		if (flag && monoData.listBd.layoutGrp != null)
		{
			monoData.listBd.layoutGrp.RefreshLayout();
		}
	}

	private bool CheckIsValid(int skillId, bool isInactive = false)
	{
		if (cur_passiveSkillId.Contains(skillId))
		{
			return false;
		}
		if (skillId == 0 || !cur_passiveSkillComponent.PassiveSkillComp.AllSkillDic.ContainsKey(skillId))
		{
			return false;
		}
		PassiveSkillBase passiveSkillBase = cur_passiveSkillComponent.PassiveSkillComp.AllSkillDic.get_Item(skillId);
		List<int> dynamicIcon = passiveSkillBase.GetCfg().DynamicIcon;
		if (dynamicIcon.Count == 2)
		{
			EPassiveSkillCDType ePassiveSkillCDType = (EPassiveSkillCDType)dynamicIcon.get_Item(0);
			float num = 0f;
			float num2 = 0f;
			switch (ePassiveSkillCDType)
			{
			case EPassiveSkillCDType.TikeTime:
				num = passiveSkillBase.GetPassiveSkillDuration();
				num2 = passiveSkillBase.GetPassiveSkillMaxDuration();
				if (passiveSkillBase.GetCfg().SkillType > 0 && (num <= 0f || num2 == 0f))
				{
					return false;
				}
				break;
			case EPassiveSkillCDType.CD:
				num2 = passiveSkillBase.CDTime;
				if (num2 == 0f)
				{
					return false;
				}
				break;
			}
			return true;
		}
		return false;
	}

	private void CreateItem(PassiveSkillBase skillBase)
	{
		if (cur_passiveSkillItem.Count >= 4)
		{
			RemoveItemByIndex(0);
		}
		BDCDTemplateItemView item = monoData.listBd.AddListItem()?.GetComponent<BDCDTemplateItemView>();
		item.BindEvent((PointerEventData eventData) =>
		{
			m_curdTipsItemView = item;
		}, OnBDPressUp);
		item.InitItem(skillBase);
		cur_passiveSkillItem.Add(item);
		cur_passiveSkillId.Add(skillBase.SkillID);
	}

	private void RemoveItem(BDCDTemplateItemView item)
	{
		int passiveSkillId = item.passiveSkillId;
		monoData.listBd.IdleItem(item.gameObject);
		cur_passiveSkillId.Remove(passiveSkillId);
		cur_passiveSkillItem.Remove(item);
	}

	private void RemoveItemByIndex(int index)
	{
		BDCDTemplateItemView bDCDTemplateItemView = cur_passiveSkillItem.get_Item(index);
		int passiveSkillId = bDCDTemplateItemView.passiveSkillId;
		monoData.listBd.IdleItem(bDCDTemplateItemView.gameObject);
		cur_passiveSkillId.Remove(passiveSkillId);
		cur_passiveSkillItem.RemoveAt(index);
	}

	private void ClearAllItem()
	{
		addPassiveSkillIds.Clear();
		removePassiveSkillIds.Clear();
		removeskillItems.Clear();
		cur_passiveSkillItem.Clear();
		cur_passiveSkillId.Clear();
		monoData.listBd.IdleAll();
	}

	private void AddCompListener()
	{
		if (cur_passiveSkillComponent != null)
		{
			PassiveSkillCompData passiveSkillComp = cur_passiveSkillComponent.PassiveSkillComp;
			passiveSkillComp.OnSkillAdd = (Action<PassiveSkillBase>)Delegate.Combine(passiveSkillComp.OnSkillAdd, new Action<PassiveSkillBase>(OnSkillAdd));
			PassiveSkillCompData passiveSkillComp2 = cur_passiveSkillComponent.PassiveSkillComp;
			passiveSkillComp2.OnSkillTrigger = (Action<PassiveSkillBase>)Delegate.Combine(passiveSkillComp2.OnSkillTrigger, new Action<PassiveSkillBase>(OnSkillTrigger));
			PassiveSkillCompData passiveSkillComp3 = cur_passiveSkillComponent.PassiveSkillComp;
			passiveSkillComp3.OnSkillRemove = (Action<PassiveSkillBase>)Delegate.Combine(passiveSkillComp3.OnSkillRemove, new Action<PassiveSkillBase>(OnSkillRemove));
		}
	}

	private void RemoveCompListener()
	{
		if (cur_passiveSkillComponent != null && cur_passiveSkillComponent.PassiveSkillComp != null)
		{
			PassiveSkillCompData passiveSkillComp = cur_passiveSkillComponent.PassiveSkillComp;
			passiveSkillComp.OnSkillAdd = (Action<PassiveSkillBase>)Delegate.Remove(passiveSkillComp.OnSkillAdd, new Action<PassiveSkillBase>(OnSkillAdd));
			PassiveSkillCompData passiveSkillComp2 = cur_passiveSkillComponent.PassiveSkillComp;
			passiveSkillComp2.OnSkillTrigger = (Action<PassiveSkillBase>)Delegate.Remove(passiveSkillComp2.OnSkillTrigger, new Action<PassiveSkillBase>(OnSkillTrigger));
			PassiveSkillCompData passiveSkillComp3 = cur_passiveSkillComponent.PassiveSkillComp;
			passiveSkillComp3.OnSkillRemove = (Action<PassiveSkillBase>)Delegate.Remove(passiveSkillComp3.OnSkillRemove, new Action<PassiveSkillBase>(OnSkillRemove));
		}
	}

	private void OnSkillAdd(PassiveSkillBase skill)
	{
		if (skill.GetCfg() != null && skill.GetCfg().DynamicIcon.Count == 2)
		{
			EPassiveSkillCDType ePassiveSkillCDType = (EPassiveSkillCDType)skill.GetCfg().DynamicIcon.get_Item(0);
			if ((uint)(ePassiveSkillCDType - 2) <= 1u)
			{
				addPassiveSkillIds.Add(skill.SkillID);
			}
		}
	}

	private void OnSkillRemove(PassiveSkillBase skill)
	{
		if (addPassiveSkillIds.Contains(skill.SkillID))
		{
			addPassiveSkillIds.Remove(skill.SkillID);
		}
		else if (!removePassiveSkillIds.Contains(skill.SkillID))
		{
			removePassiveSkillIds.Enqueue(skill.SkillID);
		}
	}

	private void OnSkillTrigger(PassiveSkillBase skill)
	{
		if (skill.GetCfg() != null && skill.GetCfg().DynamicIcon.Count == 2 && skill.GetCfg().DynamicIcon.get_Item(0) == 1)
		{
			addPassiveSkillIds.Add(skill.SkillID);
		}
	}

	private void OnBDPressUp(PointerEventData eventData)
	{
		monoData.transTips.gameObject.SetActive(value: false);
		m_curdTipsItemView = null;
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoBDCDPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
