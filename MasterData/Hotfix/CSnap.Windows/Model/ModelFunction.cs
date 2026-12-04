#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Client;
using CSnap.Core;
using Google.Protobuf;
using ProtoCsmsg;
using cfg.common;

namespace Model;

public class ModelFunction : ModelBase
{
	private Dictionary<int, FunctionOpen> _dcOpenFuns;

	private List<int> _lstGmCloseFuns;

	private List<int> _lstTippedFuns;

	private bool _isInited;

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_FunctionsNotify), On_SC_FunctionsNotify);
		BindServerMessage(typeof(SC_FunctionNotOpen), On_SC_FunctionNotOpen);
		BindServerMessage(typeof(SC_NotifyGmClosedFunctions), On_SC_NotifyGmClosedFunctions);
		BindServerMessage(typeof(SC_FunctionOpenTipped), On_SC_FunctionOpenTipped);
		_dcOpenFuns = new Dictionary<int, FunctionOpen>();
		_lstGmCloseFuns = new List<int>();
		_lstTippedFuns = new List<int>();
	}

	protected override void Dtor()
	{
		UnbindServerMessage(typeof(SC_FunctionsNotify), On_SC_FunctionsNotify);
		UnbindServerMessage(typeof(SC_FunctionNotOpen), On_SC_FunctionNotOpen);
		UnbindServerMessage(typeof(SC_NotifyGmClosedFunctions), On_SC_NotifyGmClosedFunctions);
		UnbindServerMessage(typeof(SC_FunctionOpenTipped), On_SC_FunctionOpenTipped);
		_dcOpenFuns.Clear();
		_lstGmCloseFuns.Clear();
		_lstTippedFuns.Clear();
	}

	protected override void OnReset()
	{
		_dcOpenFuns.Clear();
		_lstGmCloseFuns.Clear();
		_lstTippedFuns.Clear();
		InitData();
	}

	private void InitData()
	{
		_isInited = false;
		foreach (FunctionOpen data in PbConfigManager.GetTables().TbFunctionOpen.DataList)
		{
			if (data.Condition.Length == 0 && data.IsOpen)
			{
				_dcOpenFuns.Add(data.Id, data);
			}
		}
	}

	private void DoCheckOpenFunction()
	{
		foreach (FunctionOpen value in _dcOpenFuns.Values)
		{
			if (!IsfunctionTipped(value.Id) && !IsfunctionGmClose(value.Id))
			{
				if (value.OpenTips)
				{
					MonoSingleton<FunctionController>.Instance.ShowFunctionOpenEffect(value.Id);
				}
				if (value.GuideId > 0)
				{
					MonoSingleton<FunctionController>.Instance.PlayFunctionOpenGuide(value.Id, value.GuideId);
				}
			}
		}
	}

	public FunctionOpen GetFunctionData(int functionId)
	{
		if (_dcOpenFuns.TryGetValue(functionId, out var value))
		{
			return value;
		}
		return PbConfigManager.GetTables().TbFunctionOpen.Get(functionId);
	}

	public bool IsfunctionOpen(int functionId)
	{
		FunctionOpen functionData = GetFunctionData(functionId);
		if (functionData == null)
		{
			return true;
		}
		if (functionData.Belong <= 0)
		{
			return _dcOpenFuns.ContainsKey(functionId);
		}
		return IsfunctionOpen(functionData.Belong);
	}

	public bool IsfunctionGmClose(int functionId)
	{
		if (_lstGmCloseFuns.Contains(functionId))
		{
			return true;
		}
		FunctionOpen functionData = GetFunctionData(functionId);
		if (functionData == null)
		{
			return true;
		}
		return _lstGmCloseFuns.Contains(functionData.Belong);
	}

	public bool IsfunctionTipped(int functionId)
	{
		return _lstTippedFuns.Contains(functionId);
	}

	public void CS_FunctionOpenTipped(int functionId)
	{
		CS_FunctionOpenTipped cS_FunctionOpenTipped = GenericPool<ProtoCsmsg.CS_FunctionOpenTipped>.Get();
		cS_FunctionOpenTipped.F = functionId;
		NetManager.Instance.Send(cS_FunctionOpenTipped);
		GenericPool<ProtoCsmsg.CS_FunctionOpenTipped>.Release(cS_FunctionOpenTipped, collectionCheck: false);
		_lstTippedFuns.Add(functionId);
	}

	private void On_SC_FunctionsNotify(IMessage iMsg)
	{
		SC_FunctionsNotify sC_FunctionsNotify = (SC_FunctionsNotify)iMsg;
		foreach (int gmClosedFunction in sC_FunctionsNotify.GmClosedFunctions)
		{
			if (!_lstGmCloseFuns.Contains(gmClosedFunction))
			{
				_lstGmCloseFuns.Add(gmClosedFunction);
			}
		}
		foreach (int item in sC_FunctionsNotify.Tipped)
		{
			if (!_lstTippedFuns.Contains(item))
			{
				_lstTippedFuns.Add(item);
			}
		}
		foreach (int userOpenedFunction in sC_FunctionsNotify.UserOpenedFunctions)
		{
			if (_dcOpenFuns.ContainsKey(userOpenedFunction))
			{
				continue;
			}
			FunctionOpen functionOpen = PbConfigManager.GetTables().TbFunctionOpen.Get(userOpenedFunction);
			if (functionOpen == null || !functionOpen.IsOpen)
			{
				continue;
			}
			_dcOpenFuns.Add(userOpenedFunction, functionOpen);
			if (_isInited && !IsfunctionTipped(userOpenedFunction) && !IsfunctionGmClose(userOpenedFunction))
			{
				if (functionOpen.OpenTips)
				{
					MonoSingleton<FunctionController>.Instance.ShowFunctionOpenEffect(userOpenedFunction);
				}
				if (functionOpen.GuideId > 0)
				{
					MonoSingleton<FunctionController>.Instance.PlayFunctionOpenGuide(userOpenedFunction, functionOpen.GuideId);
				}
			}
		}
		if (!_isInited)
		{
			DoCheckOpenFunction();
		}
		_isInited = true;
		Signals.Get<FunctionOpenSignalEnd>().Dispatch();
	}

	private void On_SC_FunctionNotOpen(IMessage iMsg)
	{
		SC_FunctionNotOpen sC_FunctionNotOpen = (SC_FunctionNotOpen)iMsg;
		CSnapLogInstance.Error("[Function Open]SC_FunctionNotOpen Funtion {0} Not Open,but Send Message {1}!", sC_FunctionNotOpen.F.ToString(), sC_FunctionNotOpen.MsgId.ToString());
	}

	private void On_SC_NotifyGmClosedFunctions(IMessage iMsg)
	{
		_lstGmCloseFuns.Clear();
		foreach (int gmClosedFunction in ((SC_NotifyGmClosedFunctions)iMsg).GmClosedFunctions)
		{
			if (!_lstGmCloseFuns.Contains(gmClosedFunction))
			{
				_lstGmCloseFuns.Add(gmClosedFunction);
			}
		}
	}

	private void On_SC_FunctionOpenTipped(IMessage iMsg)
	{
	}
}
