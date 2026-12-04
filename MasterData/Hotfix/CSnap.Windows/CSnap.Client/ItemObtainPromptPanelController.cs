using System.Collections.Generic;
using CSnap.Core;
using CustomGamePlay;
using CustomGamePlay.MessageService;
using Entitas;
using Main.Client;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class ItemObtainPromptPanelController : LobbyBasePanelController
{
	public class TraceData
	{
		public UIListItemObtainTemplateItemView itemView;

		public int state;
	}

	private MonoItemObtainPromptPanelController monoData;

	private List<TraceData> m_listTraceData;

	private string[] m_aryAnim = new string[5] { "Ani_ItemTips_In", "Ani_ItemTips_In_N", "Ani_ItemTips_In_R", "Ani_ItemTips_In_SR", "Ani_ItemTips_In_SSR" };

	protected override void OnOpen()
	{
		base.OnOpen();
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() != 3)
		{
			m_listTraceData = CollectionPool<List<TraceData>, TraceData>.Get();
			if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6)
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<IMessageSystem>("MessageService")?.AddListenerCB<FEnterBackPackInfo>(9006u, OnItemEnterBackPack);
			}
		}
	}

	protected override void OnClose()
	{
		base.OnClose();
		if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() != 3)
		{
			CollectionPool<List<TraceData>, TraceData>.Release(m_listTraceData);
			m_listTraceData?.Clear();
			if (Main.Client.MonoSingleton<GameStateMgr>.Instance.GetCurrentState() == 6)
			{
				CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld().GetService<IMessageSystem>("MessageService")?.RemoveListenerCB<FEnterBackPackInfo>(9006u, OnItemEnterBackPack);
			}
		}
	}

	protected override void OnShow()
	{
	}

	protected override void OnHide()
	{
	}

	protected override void OnReset()
	{
	}

	private void OnItemEnterBackPack(FEnterBackPackInfo info)
	{
		if (info.oldNum >= info.newNum || info.enterBackPackWay == EEnterBackPackWay.NaturalIncrement)
		{
			return;
		}
		Entity entity = PawnUtil.LocalPlayerEntity(CSnap.Core.MonoSingleton<UIViewManager>.Instance.GetWorld());
		if (entity != null && entity.ID == info.targetEntityId)
		{
			ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(info.itemID);
			if (itemsBase != null && itemsBase.NewMark != 0)
			{
				TraceData traceData = new TraceData();
				UIListItemObtainTemplateItemView component = monoData.listPrompt.AddListItem().GetComponent<UIListItemObtainTemplateItemView>();
				component.txt_prompt.SetText((ulong)itemsBase.Name);
				int num = Mathf.Clamp(itemsBase.ObtainItemEffect - 1, 0, m_aryAnim.Length - 1);
				component.anim.Play(m_aryAnim[num]);
				UIUtils.SetImageAsync(itemsBase.Icon, component.img_item);
				UIUtils.SetImageQuality(component.img_item_quality, itemsBase.Quality);
				traceData.itemView = component;
				traceData.state = 0;
				m_listTraceData.Add(traceData);
			}
		}
	}

	private void UpdateList()
	{
		if (m_listTraceData == null)
		{
			return;
		}
		for (int num = m_listTraceData.Count - 1; num >= 0; num--)
		{
			TraceData traceData = m_listTraceData.get_Item(num);
			if (!traceData.itemView.anim.isPlaying)
			{
				if (traceData.state == 0)
				{
					traceData.itemView.anim.Play("Ani_ItemTips_Out");
					traceData.state = 1;
				}
				else
				{
					m_listTraceData.RemoveAt(num);
					monoData.listPrompt.IdleItemByIndex(num);
				}
			}
		}
	}

	protected override void OnUpdate()
	{
		base.OnUpdate();
		UpdateList();
	}

	protected override void AddMonoData()
	{
		if (monoData == null)
		{
			monoData = GetComponent<MonoItemObtainPromptPanelController>();
		}
	}

	protected override void AddListeners()
	{
	}

	protected override void RemoveListeners()
	{
	}
}
