using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Log;
using Azur.Gameplay.UI;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Unity.Mathematics;
using UnityEngine.Pool;

namespace Azur.Gameplay.WorldPlayable;

public class WumiOneTouchDraw : IPlayableModule, IClass, ISelfInitFromParam
{
	private PlayableUnit m_PlayableUnit;

	private WumiOneTouchDrawModuleInitData m_InitData;

	private const string StartWumiBodyCfgParamKey = "startWumiBodyCfgStr";

	private const string HollowBoardPartCfgParamKey = "hollowBoardPartCfgStr";

	private const string BoardWidthParamKey = "boardWidth";

	private const string BoardHeightParamKey = "boardHeight";

	PlayableUnit IPlayableModule.playableUnit
	{
		get
		{
			return m_PlayableUnit;
		}
		set
		{
			m_PlayableUnit = value;
		}
	}

	public uint objIndex { get; set; }

	public int version { get; set; }

	public bool isUnique => true;

	public bool isInitialized { get; private set; }

	private event Action<IPlayableModule> m_OnStartEvent;

	private event Action<IPlayableModule, bool> m_OnStopEvent;

	public void OnReset()
	{
		m_InitData = default;
		isInitialized = false;
		UnregisterUiEvent();
		m_OnStartEvent = null;
		m_OnStopEvent = null;
	}

	public void OnCreate()
	{
	}

	public void OnPlayableStart()
	{
		StartInternal();
	}

	public void OnPlayableStop()
	{
		PageWumiOneTouchDraw page = UIManager.GetPage<PageWumiOneTouchDraw>("pageWumiOneTouchDraw");
		bool flag;
		if (page != null)
		{
			EUIStatus status = page.status;
			if (status == EUIStatus.ReqOpen || status == EUIStatus.Opened || status == EUIStatus.Showed)
			{
				flag = true;
				goto IL_0027;
			}
		}
		flag = false;
		goto IL_0027;
		IL_0027:
		if (flag)
		{
			UIManager.Close<PageWumiOneTouchDraw>();
		}
		UnregisterUiEvent();
	}

	public void RegisterOnStartEvent(Action<IPlayableModule> cb)
	{
		m_OnStartEvent += cb;
	}

	public void UnregisterOnStartEvent(Action<IPlayableModule> cb)
	{
		m_OnStartEvent -= cb;
	}

	public void RegisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
		m_OnStopEvent += cb;
	}

	public void UnregisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
		m_OnStopEvent -= cb;
	}

	public void Initialized(WumiOneTouchDrawModuleInitData initData)
	{
		if (!isInitialized)
		{
			m_InitData = initData;
			isInitialized = true;
		}
	}

	private void StartInternal()
	{
		if (isInitialized)
		{
			PageWumiOneTouchDrawOptions pageWumiOneTouchDrawOptions = ClassManager.Get<PageWumiOneTouchDrawOptions>();
			ModuleWumiOneTouchDrawMainOptions moduleWumiOneTouchDrawMainOptions = (pageWumiOneTouchDrawOptions.mainOptions = ClassManager.Get<ModuleWumiOneTouchDrawMainOptions>());
			pageWumiOneTouchDrawOptions.playableId = m_PlayableUnit.id;
			moduleWumiOneTouchDrawMainOptions.controllerInitData = m_InitData.controllerInitData;
			moduleWumiOneTouchDrawMainOptions.boardUiCellWidth = 120f;
			moduleWumiOneTouchDrawMainOptions.boardUiCellHeight = 120f;
			CellWumiOneTouchBodyPartOptions cellWumiOneTouchBodyPartOptions = ClassManager.Get<CellWumiOneTouchBodyPartOptions>();
			cellWumiOneTouchBodyPartOptions.headPort = CellWumiOneTouchDrawBodyPart.EBodyPartPort.Up;
			cellWumiOneTouchBodyPartOptions.tailPort = CellWumiOneTouchDrawBodyPart.EBodyPartPort.Down;
			cellWumiOneTouchBodyPartOptions.turnStartPort = CellWumiOneTouchDrawBodyPart.EBodyPartPort.Up;
			cellWumiOneTouchBodyPartOptions.turnEndPort = CellWumiOneTouchDrawBodyPart.EBodyPartPort.Left;
			cellWumiOneTouchBodyPartOptions.straightStartPort = CellWumiOneTouchDrawBodyPart.EBodyPartPort.Down;
			cellWumiOneTouchBodyPartOptions.straightEndPort = CellWumiOneTouchDrawBodyPart.EBodyPartPort.Up;
			moduleWumiOneTouchDrawMainOptions.bodyPartOptions = cellWumiOneTouchBodyPartOptions;
			PageWumiOneTouchDraw page = UIManager.GetPage<PageWumiOneTouchDraw>("pageWumiOneTouchDraw");
			if (page == null)
			{
				UIManager.Open<PageWumiOneTouchDraw>(pageWumiOneTouchDrawOptions);
				m_OnStartEvent?.Invoke(this);
				RegisterUiEvent();
			}
			else
			{
				MJLog.LogError("[乌咪一笔画]玩法开始时page已经打开！对应playableId:{0},目前的playableId:{1}", page.playableId, m_PlayableUnit.id, ELogModule.Playable);
				ClassManager.Free(cellWumiOneTouchBodyPartOptions);
				ClassManager.Free(moduleWumiOneTouchDrawMainOptions);
				ClassManager.Free(pageWumiOneTouchDrawOptions);
			}
		}
	}

	private void RegisterUiEvent()
	{
		AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnWumiOneTouchDrawSuccess, OnGameSuccess);
		AzurWorld.PlayableUnitMgr.RegisterEvent(EPlayableEvent.OnWumiOneTouchDrawSuccess, OnGameSuccess);
		AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnWumiOneTouchDrawCancel, OnGameCancel);
		AzurWorld.PlayableUnitMgr.RegisterEvent(EPlayableEvent.OnWumiOneTouchDrawCancel, OnGameCancel);
	}

	private void UnregisterUiEvent()
	{
		AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnWumiOneTouchDrawSuccess, OnGameSuccess);
		AzurWorld.PlayableUnitMgr.UnregisterEvent(EPlayableEvent.OnWumiOneTouchDrawCancel, OnGameCancel);
	}

	private void OnGameSuccess(EPlayableEvent eventCode, VarList args)
	{
		if (isInitialized)
		{
			m_InitData.onSuccess?.Invoke();
			m_OnStopEvent?.Invoke(this, arg2: true);
			_ = m_InitData.autoSetPlayableState;
		}
	}

	private void OnGameCancel(EPlayableEvent eventCode, VarList args)
	{
		if (isInitialized)
		{
			UnregisterUiEvent();
			int num = args.GetInt(0);
			if (m_PlayableUnit.id == num)
			{
				m_InitData.onCancel?.Invoke();
				m_OnStopEvent?.Invoke(this, arg2: false);
				_ = m_InitData.autoSetPlayableState;
			}
		}
	}

	public void InitializeFromParam()
	{
		if (m_PlayableUnit?.node == null)
		{
			return;
		}
		IReadOnlyDictionary<string, string> stringParams = m_PlayableUnit.node.stringParams;
		List<int2> list = CollectionPool<List<int2>, int2>.Get();
		list.Clear();
		if (stringParams.TryGetValue("startWumiBodyCfgStr", out var value) && !string.IsNullOrEmpty(value))
		{
			string[] array = value.Split(";");
			for (int i = 0; i < array.Length; i++)
			{
				string[] array2 = array[i].Split(",");
				if (array2.Length >= 2 && int.TryParse(array2[0], out var result) && int.TryParse(array2[1], out var result2))
				{
					list.Add(new int2(result, result2));
				}
			}
		}
		List<int2> list2 = CollectionPool<List<int2>, int2>.Get();
		list2.Clear();
		if (stringParams.TryGetValue("hollowBoardPartCfgStr", out var value2) && !string.IsNullOrEmpty(value2))
		{
			string[] array = value2.Split(";");
			for (int i = 0; i < array.Length; i++)
			{
				string[] array3 = array[i].Split(",");
				if (array3.Length >= 2 && int.TryParse(array3[0], out var result3) && int.TryParse(array3[1], out var result4))
				{
					list2.Add(new int2(result3, result4));
				}
			}
		}
		WumiOneTouchDrawInitData controllerInitData = new WumiOneTouchDrawInitData
		{
			wumiBodyStartPartList = list,
			hollowBoardPartList = list2
		};
		IReadOnlyDictionary<string, int> intParams = m_PlayableUnit.node.intParams;
		if (intParams != null)
		{
			if (intParams.TryGetValue("boardWidth", out var value3))
			{
				controllerInitData.boardWidth = value3;
			}
			if (intParams.TryGetValue("boardHeight", out var value4))
			{
				controllerInitData.boardHeight = value4;
			}
		}
		WumiOneTouchDrawModuleInitData initData = new WumiOneTouchDrawModuleInitData
		{
			controllerInitData = controllerInitData,
			autoSetPlayableState = false
		};
		Initialized(initData);
	}
}
