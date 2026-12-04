using System;
using System.Collections.Generic;
using CSnap.Core;

namespace CSnap.Client;

public class UTCAController
{
	private List<IUTCAModelProcessBase> processes = new List<IUTCAModelProcessBase>();

	private Dictionary<Type, IUTCADataCollection> DataCollectionsDic = new Dictionary<Type, IUTCADataCollection>();

	private List<IUTCADataCollection> DataCollectionsList = new List<IUTCADataCollection>();

	private List<IUTCAMonoOperatorBase> _monoOperators = new List<IUTCAMonoOperatorBase>();

	private Queue<Action> _dataCallBack = new Queue<Action>();

	private Queue<Action> _processCallBack = new Queue<Action>();

	public CrosshairPanelBase_V2 TargetCrosshair;

	protected bool IsEnabled { get; set; }

	public void Bind(CrosshairPanelBase_V2 crosshairPanelBaseV2)
	{
		TargetCrosshair = crosshairPanelBaseV2;
	}

	public void SendDataCallBack(Action action)
	{
		if (_dataCallBack == null)
		{
			_dataCallBack = new Queue<Action>();
		}
		if (action != null)
		{
			_dataCallBack.Enqueue(action);
		}
	}

	public void SendProcessCallBack(Action action)
	{
		if (_processCallBack == null)
		{
			_processCallBack = new Queue<Action>();
		}
		if (action != null)
		{
			_processCallBack.Enqueue(action);
		}
	}

	public T RequestProgressDataCollection<T>(Action OnValueUpdated = null) where T : class, IUTCADataCollection
	{
		if (DataCollectionsDic.TryGetValue(typeof(T), out var value))
		{
			T val = value as T;
			if (val != null)
			{
				if (OnValueUpdated != null)
				{
					ref T reference = ref val;
					ref T reference2 = ref reference;
					Action onValueUpdated = (Action)Delegate.Combine(reference.OnValueUpdated, OnValueUpdated);
					reference2.OnValueUpdated = onValueUpdated;
				}
				return val;
			}
			return null;
		}
		T val2 = Activator.CreateInstance<T>();
		if (OnValueUpdated != null)
		{
			ref T reference = ref val2;
			ref T reference3 = ref reference;
			Action onValueUpdated2 = (Action)Delegate.Combine(reference.OnValueUpdated, OnValueUpdated);
			reference3.OnValueUpdated = onValueUpdated2;
		}
		val2.Controller = this;
		DataCollectionsDic.Add(typeof(T), val2);
		DataCollectionsList.Add(val2);
		if (val2 is IUTCADependDataCollection iUTCADependDataCollection)
		{
			iUTCADependDataCollection.RegisterDependencyData(this);
		}
		return val2;
	}

	public T RequestDependProgressDataCollection<T>(IUTCADataCollection SortData, Action OnValueUpdated = null) where T : class, IUTCADataCollection
	{
		T val = RequestProgressDataCollection<T>(OnValueUpdated);
		if (SortData != null && val != null)
		{
			int num = DataCollectionsList.IndexOf(val);
			int num2 = DataCollectionsList.IndexOf(SortData);
			if (num2 != -1 && num2 < num)
			{
				DataCollectionsList.RemoveAt(num2);
				DataCollectionsList.Insert(num, SortData);
			}
		}
		return val;
	}

	public void RegisterProgress<T, T1, T2>(Action<T2> operatorInitCallback) where T : UTCAParamBase where T1 : IUTCAModelProcess<T> where T2 : IUTCAMonoOperator<T>
	{
		T2 oneObject = CommonObjectPool.Instance().GetOneObject<T2>();
		List<IUTCAMonoOperator<T>> list = new List<IUTCAMonoOperator<T>>();
		list.Add(oneObject);
		RegisterProgressLogic<T, T1>(list);
		operatorInitCallback?.Invoke(oneObject);
	}

	public void RegisterProgress<T, T1, T2, T3>(Action<T2> operatorInitCallback, Action<T3> operatorInitCallback2) where T : UTCAParamBase where T1 : IUTCAModelProcess<T> where T2 : IUTCAMonoOperator<T> where T3 : IUTCAMonoOperator<T>
	{
		T2 oneObject = CommonObjectPool.Instance().GetOneObject<T2>();
		T3 oneObject2 = CommonObjectPool.Instance().GetOneObject<T3>();
		List<IUTCAMonoOperator<T>> list = new List<IUTCAMonoOperator<T>>();
		list.Add(oneObject);
		list.Add(oneObject2);
		RegisterProgressLogic<T, T1>(list);
		operatorInitCallback?.Invoke(oneObject);
		operatorInitCallback2?.Invoke(oneObject2);
	}

	public void RegisterProgress<T, T1, T2, T3, T4>(Action<T2> operatorInitCallback, Action<T3> operatorInitCallback2, Action<T4> operatorInitCallback3) where T : UTCAParamBase where T1 : IUTCAModelProcess<T> where T2 : IUTCAMonoOperator<T> where T3 : IUTCAMonoOperator<T> where T4 : IUTCAMonoOperator<T>
	{
		T2 oneObject = CommonObjectPool.Instance().GetOneObject<T2>();
		T3 oneObject2 = CommonObjectPool.Instance().GetOneObject<T3>();
		T4 oneObject3 = CommonObjectPool.Instance().GetOneObject<T4>();
		List<IUTCAMonoOperator<T>> list = new List<IUTCAMonoOperator<T>>();
		list.Add(oneObject);
		list.Add(oneObject2);
		list.Add(oneObject3);
		RegisterProgressLogic<T, T1>(list);
		operatorInitCallback?.Invoke(oneObject);
		operatorInitCallback2?.Invoke(oneObject2);
		operatorInitCallback3?.Invoke(oneObject3);
	}

	public void RegisterProgress<T, T1, T2, T3, T4, T5>(Action<T2> operatorInitCallback, Action<T3> operatorInitCallback2, Action<T4> operatorInitCallback3, Action<T5> operatorInitCallback4) where T : UTCAParamBase where T1 : IUTCAModelProcess<T> where T2 : IUTCAMonoOperator<T> where T3 : IUTCAMonoOperator<T> where T4 : IUTCAMonoOperator<T> where T5 : IUTCAMonoOperator<T>
	{
		T2 oneObject = CommonObjectPool.Instance().GetOneObject<T2>();
		T3 oneObject2 = CommonObjectPool.Instance().GetOneObject<T3>();
		T4 oneObject3 = CommonObjectPool.Instance().GetOneObject<T4>();
		T5 oneObject4 = CommonObjectPool.Instance().GetOneObject<T5>();
		List<IUTCAMonoOperator<T>> list = new List<IUTCAMonoOperator<T>>();
		list.Add(oneObject);
		list.Add(oneObject2);
		list.Add(oneObject3);
		list.Add(oneObject4);
		RegisterProgressLogic<T, T1>(list);
		operatorInitCallback?.Invoke(oneObject);
		operatorInitCallback2?.Invoke(oneObject2);
		operatorInitCallback3?.Invoke(oneObject3);
		operatorInitCallback4?.Invoke(oneObject4);
	}

	protected void RegisterProgressLogic<T, T1>(List<IUTCAMonoOperator<T>> operators) where T : UTCAParamBase where T1 : IUTCAModelProcess<T>
	{
		if (processes == null)
		{
			processes = new List<IUTCAModelProcessBase>();
		}
		T1 progress = CommonObjectPool.Instance().GetOneObject<T1>();
		if (_monoOperators == null)
		{
			_monoOperators = new List<IUTCAMonoOperatorBase>();
		}
		T oneObject = CommonObjectPool.Instance().GetOneObject<T>();
		processes.Add(progress);
		progress.Param = oneObject;
		progress.controller = this;
		if (progress.monoOperators == null)
		{
			ref T1 reference = ref progress;
			List<IUTCAMonoOperator<T>> monoOperators = new List<IUTCAMonoOperator<T>>();
			reference.monoOperators = monoOperators;
		}
		foreach (IUTCAMonoOperator<T> @operator in operators)
		{
			_monoOperators.Add(@operator);
			progress.monoOperators.Add(@operator);
		}
		ref T1 reference2 = ref progress;
		Action disposeAction = (Action)Delegate.Combine(reference2.DisposeAction, (Action)(() =>
		{
			List<IUTCAMonoOperator<T>> monoOperators2 = progress.monoOperators;
			for (int num = monoOperators2.Count - 1; num >= 0; num--)
			{
				IUTCAMonoOperator<T> obj = monoOperators2.get_Item(num);
				monoOperators2.RemoveAt(num);
				obj.Dispose();
				CommonObjectPool.Instance().RecycleToPool(ref obj);
			}
			progress.monoOperators = null;
			_ = progress.Param;
		}));
		reference2.DisposeAction = disposeAction;
	}

	public void OnInit()
	{
		if (processes == null)
		{
			return;
		}
		foreach (IUTCAModelProcessBase process in processes)
		{
			process.RequestProgressDataCollection(this);
		}
		foreach (IUTCAMonoOperatorBase monoOperator in _monoOperators)
		{
			if (monoOperator is IUTCARequestData iUTCARequestData)
			{
				iUTCARequestData.RequestProgressDataCollection(this);
			}
		}
		foreach (IUTCADataCollection dataCollections in DataCollectionsList)
		{
			dataCollections.Init();
		}
		foreach (IUTCAModelProcessBase process2 in processes)
		{
			process2.InitProgress();
		}
		foreach (IUTCAMonoOperatorBase monoOperator2 in _monoOperators)
		{
			monoOperator2.Init();
		}
		Action action = default;
		while (_dataCallBack.TryDequeue(ref action))
		{
			action?.Invoke();
		}
		Action action2 = default;
		while (_processCallBack.TryDequeue(ref action2))
		{
			action2?.Invoke();
		}
	}

	public void OnUpdate()
	{
		if (!IsEnabled)
		{
			return;
		}
		foreach (IUTCADataCollection dataCollections in DataCollectionsList)
		{
			dataCollections.TickValue();
		}
		foreach (IUTCAModelProcessBase process in processes)
		{
			if (process is IUTCATickable iUTCATickable)
			{
				iUTCATickable.TickProgress();
			}
		}
		foreach (IUTCAMonoOperatorBase monoOperator in _monoOperators)
		{
			if (monoOperator is IUTCATickable iUTCATickable2)
			{
				iUTCATickable2.TickProgress();
			}
		}
		Action action = default;
		while (_dataCallBack.TryDequeue(ref action))
		{
			action?.Invoke();
		}
		Action action2 = default;
		while (_processCallBack.TryDequeue(ref action2))
		{
			action2?.Invoke();
		}
	}

	public void OnEnable()
	{
		if (IsEnabled)
		{
			return;
		}
		IsEnabled = true;
		_dataCallBack.Clear();
		_processCallBack.Clear();
		foreach (IUTCADataCollection dataCollections in DataCollectionsList)
		{
			dataCollections.OnUTCAStart();
		}
		foreach (IUTCAModelProcessBase process in processes)
		{
			process.OnUTCAStart();
		}
		Action action = default;
		while (_dataCallBack.TryDequeue(ref action))
		{
			action?.Invoke();
		}
		Action action2 = default;
		while (_processCallBack.TryDequeue(ref action2))
		{
			action2?.Invoke();
		}
	}

	public void OnDisable()
	{
		if (!IsEnabled)
		{
			return;
		}
		IsEnabled = false;
		foreach (IUTCADataCollection dataCollections in DataCollectionsList)
		{
			dataCollections.OnUTCAPause();
		}
		foreach (IUTCAModelProcessBase process in processes)
		{
			process.OnUTCAPause();
		}
		Action action = default;
		while (_dataCallBack.TryDequeue(ref action))
		{
			action?.Invoke();
		}
		Action action2 = default;
		while (_processCallBack.TryDequeue(ref action2))
		{
			action2?.Invoke();
		}
	}

	public void OnUTCADispose()
	{
		OnDisable();
		foreach (IUTCAModelProcessBase process in processes)
		{
			process.DisposeAction?.Invoke();
			process.DisposeAction = null;
			process.DisposeProgress();
			process.controller = null;
			IUTCAModelProcessBase obj = process;
			CommonObjectPool.Instance().RecycleToPool(ref obj);
		}
		foreach (IUTCADataCollection dataCollections in DataCollectionsList)
		{
			dataCollections.Dispose();
			dataCollections.Controller = null;
			IUTCADataCollection obj2 = dataCollections;
			CommonObjectPool.Instance().RecycleToPool(ref obj2);
		}
		TargetCrosshair = null;
		processes.Clear();
		_monoOperators.Clear();
		DataCollectionsDic.Clear();
		DataCollectionsList.Clear();
		_dataCallBack.Clear();
		_processCallBack.Clear();
	}

	public bool GetIsEnabled()
	{
		return IsEnabled;
	}
}
