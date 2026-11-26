using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.Flows;
using Azur.Gameplay.Task;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.BlackMask;

namespace Azur.Gameplay.ActWait;

public class ActWaitManager : BasePlay<EActWait>
{
	private Dictionary<EActWaitCreateOrigin, List<ActWaitGroupData>> m_GroupData = new Dictionary<EActWaitCreateOrigin, List<ActWaitGroupData>>();

	private List<ActWaitGroupData> m_ActWaitTypes = new List<ActWaitGroupData>();

	private List<IWaitHandle> m_HandleList = new List<IWaitHandle>();

	private Dictionary<Type, IWaitHandle> m_HandleDic = new Dictionary<Type, IWaitHandle>();

	private bool m_LoadingStored;

	private bool m_IsWhite;

	protected override void OnCreate()
	{
		base.OnCreate();
		CreateActWaitHandler();
		RegisterEvent(EActWait.OnQueueNeedCreate, OnQueueNeedCreate);
	}

	protected override void OnDispose()
	{
		DisposeActWaitHandler();
		base.OnDispose();
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (m_HandleList != null)
		{
			for (int i = 0; i < m_HandleList.Count; i++)
			{
				m_HandleList.get_Item(i).OnUpdate(deltaTime);
			}
		}
	}

	public void NeedCreateQueue(EActWaitCreateOrigin origin, List<ActWaitGroupData> groups, ActWaitQueEnd queEnd)
	{
		if (groups != null)
		{
			m_ActWaitTypes.Clear();
			m_ActWaitTypes.AddRange(groups);
			CreateActWaitQueue(origin, queEnd);
		}
	}

	public bool GetActWaitIsRunning(EActWaitCreateOrigin origin = EActWaitCreateOrigin.Invalid)
	{
		return GetActWaitHandle<ActWaitExecuteHandle>().GetActWaitState(origin) == EActWaitState.Running;
	}

	public T GetActWaitGroupData<T>() where T : ActWaitGroupData, new()
	{
		return GetActWaitHandle<ActWaitCacheHandle>().Create<T>();
	}

	public List<ActWaitGroupData> GetCacheHandle(EActWaitCreateOrigin origin)
	{
		if (m_GroupData.ContainsKey(origin))
		{
			m_GroupData.get_Item(origin).Clear();
		}
		else
		{
			m_GroupData.set_Item(origin, new List<ActWaitGroupData>());
		}
		return m_GroupData.get_Item(origin);
	}

	public T GetActWaitQueEnd<T>() where T : ActWaitQueEnd, new()
	{
		return GetActWaitHandle<ActWaitCacheHandle>().CreateEndData<T>();
	}

	public void ClosePageCutIn()
	{
	}

	private void OnQueueNeedCreate(EActWait id, VarList args)
	{
		EActWaitCreateOrigin origin = (EActWaitCreateOrigin)args.GetInt(0);
		ActWaitQueEnd queEnd = (ActWaitQueEnd)args.GetObject(1);
		m_ActWaitTypes.Clear();
		for (int i = 2; i < args.count; i++)
		{
			ActWaitGroupData item = (ActWaitGroupData)args.GetObject(i);
			m_ActWaitTypes.Add(item);
		}
		CreateActWaitQueue(origin, queEnd);
	}

	private void CreateActWaitQueue(EActWaitCreateOrigin origin, ActWaitQueEnd queEnd)
	{
		ActWaitQueueHandle actWaitHandle = GetActWaitHandle<ActWaitQueueHandle>();
		ActWaitCreateHandle actWaitHandle2 = GetActWaitHandle<ActWaitCreateHandle>();
		IWaitQueue waitQueue = actWaitHandle.CreateQueue(origin);
		waitQueue.SetEndData(queEnd);
		for (int i = 0; i < m_ActWaitTypes.Count; i++)
		{
			ActWaitGroupData actWaitGroupData = m_ActWaitTypes.get_Item(i);
			IWait iWaitObject = actWaitHandle2.GetIWaitObject(actWaitGroupData.objType);
			iWaitObject.OnInit(actWaitGroupData);
			waitQueue.OnInsetWait(iWaitObject);
			iWaitObject.OnRefresh();
		}
		GetActWaitHandle<ActWaitExecuteHandle>().InsetQueue(waitQueue);
	}

	public long CreateFractalQueue(List<ActWaitGroupData> groups, Action<bool> callback, bool forceStop = false)
	{
		if (groups == null || groups.Count == 0)
		{
			callback?.Invoke(obj: true);
			return -1L;
		}
		ActFractalQueueHandle actWaitHandle = GetActWaitHandle<ActFractalQueueHandle>();
		ActWaitCreateHandle actWaitHandle2 = GetActWaitHandle<ActWaitCreateHandle>();
		ActFractalQueue actFractalQueue = actWaitHandle.CreateQueue();
		for (int i = 0; i < groups.Count; i++)
		{
			ActWaitGroupData actWaitGroupData = groups.get_Item(i);
			IWait iWaitObject = actWaitHandle2.GetIWaitObject(actWaitGroupData.objType);
			iWaitObject.OnInit(actWaitGroupData);
			actFractalQueue.InsetWait(iWaitObject);
			iWaitObject.OnRefresh();
		}
		actFractalQueue.OnComplete(callback);
		actWaitHandle.ExecuteQueue(actFractalQueue, forceStop);
		return actFractalQueue.sId;
	}

	public bool StopFractalQueue(long sId, bool forceStop = false)
	{
		return GetActWaitHandle<ActFractalQueueHandle>().RemoveQueue(sId, forceStop);
	}

	public IWait CreateFractalData(EActWaitObjectType type)
	{
		return GetActWaitHandle<ActWaitCreateHandle>().GetIWaitObject(type);
	}

	public T GetActWaitHandle<T>(IFractalQueue handle) where T : IWaitHandle
	{
		if (handle == null)
		{
			return default;
		}
		return GetActWaitHandle<T>();
	}

	public T GetActWaitHandle<T>(IWaitHandle handle) where T : IWaitHandle
	{
		if (handle == null)
		{
			return default;
		}
		return GetActWaitHandle<T>();
	}

	public T GetActWaitHandle<T>(IWait wait) where T : IWaitHandle
	{
		if (wait == null)
		{
			return default;
		}
		return GetActWaitHandle<T>();
	}

	public T GetActWaitHandle<T>(IWaitQueue queue) where T : IWaitHandle
	{
		if (queue == null)
		{
			return default;
		}
		return GetActWaitHandle<T>();
	}

	private T GetActWaitHandle<T>() where T : IWaitHandle
	{
		if (m_HandleDic.ContainsKey(typeof(T)))
		{
			return (T)m_HandleDic.get_Item(typeof(T));
		}
		return default;
	}

	private void CreateActWaitHandler()
	{
		AddActWaitHandler(new ActWaitCreateHandle(), isNeedUpdate: false);
		AddActWaitHandler(new ActWaitQueueHandle(), isNeedUpdate: true);
		AddActWaitHandler(new ActWaitExecuteHandle(), isNeedUpdate: true);
		AddActWaitHandler(new ActWaitCacheHandle(), isNeedUpdate: false);
		AddActWaitHandler(new ActFractalQueueHandle(), isNeedUpdate: true);
	}

	private void DisposeActWaitHandler()
	{
		foreach (IWaitHandle handle in m_HandleList)
		{
			handle.OnDestroy();
		}
		m_HandleDic.Clear();
		m_HandleList.Clear();
	}

	private bool AddActWaitHandler<T>(T handle, bool isNeedUpdate) where T : IWaitHandle
	{
		if (handle == null)
		{
			return false;
		}
		if (m_HandleDic.ContainsKey(typeof(T)))
		{
			return false;
		}
		handle.OnCreate();
		if (isNeedUpdate)
		{
			m_HandleList.Add(handle);
		}
		m_HandleDic.set_Item(typeof(T), (IWaitHandle)handle);
		return true;
	}

	public void ShowDialogType(EDialogType dialogType)
	{
		switch (dialogType)
		{
		case EDialogType.LoadingN:
			LoadingAdapter.SetLoadingUIVisible(visible: true, 1);
			break;
		case EDialogType.LoadingB:
			LoadingAdapter.SetLoadingUIVisible(visible: true, 2);
			break;
		case EDialogType.LoadingW:
			LoadingAdapter.SetLoadingUIVisible(visible: true, 3);
			break;
		case EDialogType.LoadingClose:
			LoadingAdapter.SetLoadingUIVisible(visible: false);
			break;
		case EDialogType.None:
		case EDialogType.BlackDialog:
		case EDialogType.NarrationDialog:
			break;
		}
	}

	public void RemoveDialogType()
	{
		LoadingAdapter.SetLoadingUIVisible(visible: false);
	}

	public void ShowPageMask(bool isWhite = false)
	{
		BlackMaskManager.Instance.Play(BlackMaskHelper.CreateTaskBlack(isWhite));
	}

	public void ClosePageMaskUI()
	{
		BlackMaskManager.Instance.Close(EBlackMaskSource.TaskBlack, "CloseTaskMaskTemp");
		UIManager.Close<PageTaskMask>();
	}

	public void ShowPageMask(float fadeInTime, float stayTime, float fadeOutTime, bool isWhite = false)
	{
		BlackMaskRequest request = BlackMaskHelper.CreateTaskBlack(isWhite, fadeInTime, fadeOutTime, stayTime, isContinuous: false, isSkipFadeIn: false, autoClose: true);
		BlackMaskManager.Instance.Play(request);
	}

	public void CloseTaskMaskTemp()
	{
		if (UIManager.GetPage("taskPageMask") != null || UIManager.GetPage("PageBlackMask") != null)
		{
			ClosePageMaskUI();
		}
	}

	public void RestoreTaskMask()
	{
		AzurWorld.actWaitMgr.ShowPageMask(m_IsWhite);
	}
}
