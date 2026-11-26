using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.MapManager;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Lens.Gameplay.UI;

public static class MapCollectionTraceFlow
{
	private sealed class TransferRequest
	{
		public int collectionId;

		public int petId;

		public int sceneId;

		public int viewedSceneId;

		public string pageName;

		public Vector3 anchorPos;

		public PageBigMap page;

		public KiboTrackNodeInfo kiboNode;

		public bool accepted;

		public bool leftSourceScene;

		public bool enteredTargetScene;

		public bool queryStarted;

		public void OnConfirm()
		{
			OnConfirmTransfer(this);
		}

		public void OnPromptClosed()
		{
			if (this == m_promptRequest)
			{
				ClearPrompt();
			}
		}

		public void OnResult(object data, int errorCode)
		{
			OnTransferResult(this, errorCode);
		}

		public void OnNodes(List<MapNodeBase> nodes)
		{
			OnQueryNodes(this, nodes);
		}

		public void OnSourceNodes(List<MapNodeBase> nodes)
		{
			OnQuerySourceNodes(this, nodes);
		}
	}

	private const string TransferConfirmWordsKey = "notice_collecting_bigmap_text_01";

	private const string NoPointWordsKey = "notice_collecting_bigmap_text_02";

	private static TransferRequest m_promptRequest;

	private static TransferRequest m_pendingRequest;

	private static TransferRequest m_sourceQueryRequest;

	private static bool m_listening;

	private static int m_restoreBlockedSceneId;

	private static int m_restoreBlockedFrame = -1;

	public static bool BlocksStartupRestore
	{
		get
		{
			if (m_pendingRequest == null || !m_pendingRequest.accepted)
			{
				if (m_restoreBlockedSceneId > 0 && m_restoreBlockedSceneId == AzurWorld.Instance.CurWorldId)
				{
					return m_restoreBlockedFrame == Time.frameCount;
				}
				return false;
			}
			return true;
		}
	}

	public static void Initialize()
	{
		if (!m_listening)
		{
			m_listening = true;
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSvrSceneLeave, OnSceneLeave);
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSvrSceneEnter, OnSceneEnter);
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnSceneLoaded, OnSceneLoaded);
		}
	}

	public static void Dispose()
	{
		if (m_listening)
		{
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSvrSceneLeave, OnSceneLeave);
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSvrSceneEnter, OnSceneEnter);
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnSceneLoaded, OnSceneLoaded);
			m_listening = false;
		}
		CancelSourceQuery();
		ClearPending();
		ClearPrompt();
	}

	public static void Request(int collectionId, int viewedSceneId, PageBigMap mapPage, string collectionPageName)
	{
		if (collectionId > 0)
		{
			CancelSourceQuery();
			ClearPending();
			ClearPrompt();
			CollectionTraceRoute route = AzurWorld.MapMgr.ResolveCollectionTraceRoute(collectionId, viewedSceneId);
			if (route.kind == CollectionTraceRoute.Kind.SameMap)
			{
				TransferRequest transferRequest = (m_sourceQueryRequest = new TransferRequest
				{
					collectionId = collectionId,
					sceneId = AzurWorld.Instance.CurWorldId,
					viewedSceneId = viewedSceneId,
					pageName = collectionPageName,
					page = mapPage
				});
				AzurWorld.MapMgr.QueryCurrentSceneCollectionNodes(collectionId, transferRequest.OnSourceNodes);
			}
			else
			{
				HandleNonSameMapRoute(collectionId, route, mapPage, collectionPageName);
			}
		}
	}

	public static void CancelSourceQuery(string collectionPageName = null)
	{
		if (m_sourceQueryRequest != null && (collectionPageName == null || m_sourceQueryRequest.pageName == collectionPageName))
		{
			m_sourceQueryRequest.page = null;
			m_sourceQueryRequest = null;
		}
	}

	public static void RequestKiboTransfer(MapKiboNode node, PageBigMap mapPage)
	{
		if (node != null && node.petId > 0 && node.sceneId > 0 && mapPage != null)
		{
			CancelSourceQuery();
			ClearPending();
			KiboTrackNodeInfo kiboTrackNodeInfo = new KiboTrackNodeInfo();
			kiboTrackNodeInfo.InitOrUpdate(node);
			TransferRequest request = new TransferRequest
			{
				sceneId = node.sceneId,
				anchorPos = node.configPos,
				page = mapPage,
				kiboNode = kiboTrackNodeInfo
			};
			string value = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(node.sceneId).city.value;
			ShowTransferPrompt(request, TDWordsTable.Get("ui_chuansong_des_1", value));
		}
	}

	public static void RequestKiboTransfer(int petId, int sceneId, PageBigMap mapPage)
	{
		if (petId > 0 && sceneId > 0 && mapPage != null)
		{
			CancelSourceQuery();
			ClearPending();
			TransferRequest request = new TransferRequest
			{
				petId = petId,
				sceneId = sceneId,
				anchorPos = AzurWorld.MapMgr.GetKiboTransferAnchorPos(sceneId, petId),
				page = mapPage
			};
			string value = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(sceneId).city.value;
			ShowTransferPrompt(request, TDWordsTable.Get("ui_chuansong_des_1", value));
		}
	}

	private static void OnQuerySourceNodes(TransferRequest request, List<MapNodeBase> nodes)
	{
		bool flag = request == m_sourceQueryRequest && request.sceneId == AzurWorld.Instance.CurWorldId && UIManager.IsPageOpeningOrOpened(request.pageName) && UIManager.IsPageOpeningOrOpened("pageBigMap");
		bool flag2 = false;
		try
		{
			if (flag && nodes != null)
			{
				flag2 = StoreManager.GetStore<MapStore>().TryCommitCollectionTrace(request.sceneId, request.collectionId, nodes);
			}
		}
		finally
		{
			MapManager.ReleaseMapNodeList(nodes);
		}
		if (request != m_sourceQueryRequest)
		{
			return;
		}
		m_sourceQueryRequest = null;
		if (!flag || nodes == null)
		{
			return;
		}
		if (flag2)
		{
			UIManager.Close(request.pageName);
			UIManager.Close("pageBigMap");
			return;
		}
		CollectionTraceRoute route = AzurWorld.MapMgr.ResolveCollectionTraceRoute(request.collectionId, request.viewedSceneId);
		if (route.kind != CollectionTraceRoute.Kind.SameMap)
		{
			HandleNonSameMapRoute(request.collectionId, route, request.page, request.pageName);
		}
	}

	private static void HandleNonSameMapRoute(int collectionId, CollectionTraceRoute route, PageBigMap mapPage, string collectionPageName)
	{
		if (route.kind == CollectionTraceRoute.Kind.Blocked)
		{
			if (!string.IsNullOrEmpty(route.message))
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(route.message);
			}
		}
		else if (mapPage != null && route.targetSceneId > 0)
		{
			ShowTransferPrompt(new TransferRequest
			{
				collectionId = collectionId,
				sceneId = route.targetSceneId,
				anchorPos = route.anchorPos,
				pageName = collectionPageName,
				page = mapPage
			}, TDWordsTable.GetValue("notice_collecting_bigmap_text_01"));
		}
	}

	private static void ShowTransferPrompt(TransferRequest request, string content)
	{
		ClearPrompt();
		m_promptRequest = request;
		PageCommonTipParams pageCommonTipParams = PoolManager.Instance.FastGet<PageCommonTipParams>();
		pageCommonTipParams.txtContent = content;
		pageCommonTipParams.confirmCallback = request.OnConfirm;
		pageCommonTipParams.cancelCallback = request.OnPromptClosed;
		pageCommonTipParams.closeCallback = request.OnPromptClosed;
		pageCommonTipParams.pageClosedCallback = request.OnPromptClosed;
		GameUtil.ShowCommonTip(pageCommonTipParams);
	}

	private static void OnConfirmTransfer(TransferRequest request)
	{
		if (request != m_promptRequest)
		{
			return;
		}
		PageBigMap page = request.page;
		ClearPrompt();
		if (page != null && request.sceneId > 0 && (request.collectionId > 0 || request.petId > 0 || request.kiboNode != null))
		{
			m_pendingRequest = request;
			if (!page.TransferToCollectionScene(request.sceneId, request.anchorPos, request.OnResult))
			{
				ClearPending();
			}
		}
	}

	private static void OnTransferResult(TransferRequest request, int errorCode)
	{
		if (request != m_pendingRequest)
		{
			return;
		}
		if (errorCode != 0)
		{
			ClearPending();
			return;
		}
		request.accepted = true;
		if (!string.IsNullOrEmpty(request.pageName))
		{
			UIManager.Close(request.pageName);
		}
		UIManager.Close("pageBigMap");
		TryApply();
	}

	private static void ClearPending(bool blockCurrentFrameRestore = false)
	{
		m_pendingRequest = null;
		m_restoreBlockedSceneId = (blockCurrentFrameRestore ? AzurWorld.Instance.CurWorldId : 0);
		m_restoreBlockedFrame = (blockCurrentFrameRestore ? Time.frameCount : (-1));
	}

	private static void ClearPrompt()
	{
		if (m_promptRequest != null)
		{
			m_promptRequest.page = null;
			m_promptRequest = null;
		}
	}

	private static void OnSceneLeave(EWorldEvent id, VarList args)
	{
		CancelSourceQuery();
		StoreManager.GetStore<MapStore>().DisposeCollectionTrace();
		ClearPrompt();
		m_restoreBlockedSceneId = 0;
		m_restoreBlockedFrame = -1;
		TransferRequest pendingRequest = m_pendingRequest;
		if (pendingRequest != null)
		{
			if (pendingRequest.leftSourceScene || pendingRequest.enteredTargetScene || pendingRequest.queryStarted)
			{
				ClearPending();
			}
			else
			{
				pendingRequest.leftSourceScene = true;
			}
		}
	}

	private static void OnSceneEnter(EWorldEvent id, VarList args)
	{
		TransferRequest pendingRequest = m_pendingRequest;
		if (pendingRequest != null && args != null && args.count != 0)
		{
			if (args.GetInt(0) != pendingRequest.sceneId)
			{
				ClearPending();
			}
			else
			{
				pendingRequest.enteredTargetScene = true;
			}
		}
	}

	private static void OnSceneLoaded(EWorldEvent id, VarList args)
	{
		TransferRequest pendingRequest = m_pendingRequest;
		if (pendingRequest != null)
		{
			if (AzurWorld.Instance.CurWorldId != pendingRequest.sceneId)
			{
				ClearPending();
			}
			else
			{
				TryApply();
			}
		}
	}

	private static void TryApply()
	{
		TransferRequest pendingRequest = m_pendingRequest;
		if (pendingRequest != null && pendingRequest.accepted && !pendingRequest.queryStarted && AzurWorld.Instance.CurWorldId == pendingRequest.sceneId && AzurWorld.service.map.IsScenePrepared)
		{
			pendingRequest.queryStarted = true;
			if (pendingRequest.petId > 0)
			{
				ClearPending(blockCurrentFrameRestore: true);
				AzurWorld.MapMgr.TrackKiboBigWorld(pendingRequest.petId);
			}
			else if (pendingRequest.kiboNode != null)
			{
				MapKiboNode mapKiboNode = ClassManager.Get<MapKiboNode>();
				mapKiboNode.type = pendingRequest.kiboNode.nodeType;
				mapKiboNode.InitDataFromTrackInfo(pendingRequest.kiboNode);
				StoreManager.GetStore<MapStore>().SetNodeTargetTracing((uint)pendingRequest.sceneId, mapKiboNode);
				ClassManager.Free(mapKiboNode);
				ClearPending(blockCurrentFrameRestore: true);
			}
			else
			{
				AzurWorld.MapMgr.QueryCurrentSceneCollectionNodes(pendingRequest.collectionId, pendingRequest.OnNodes);
			}
		}
	}

	private static void OnQueryNodes(TransferRequest request, List<MapNodeBase> nodes)
	{
		bool flag = request == m_pendingRequest && request.sceneId == AzurWorld.Instance.CurWorldId;
		bool flag2 = false;
		try
		{
			if (flag)
			{
				flag2 = StoreManager.GetStore<MapStore>().TryCommitCollectionTrace(request.sceneId, request.collectionId, nodes);
			}
		}
		finally
		{
			MapManager.ReleaseMapNodeList(nodes);
		}
		if (flag)
		{
			ClearPending(blockCurrentFrameRestore: true);
			if (!flag2)
			{
				AzurWorld.FlymsgManager.ShowNormalMsg(TDWordsTable.GetValue("notice_collecting_bigmap_text_02"));
			}
		}
	}
}
