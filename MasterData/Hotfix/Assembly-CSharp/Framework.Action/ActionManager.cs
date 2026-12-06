using System.Collections.Generic;
using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic.GameModules.CombatModule;
using GameLogic.Helper;
using UnityEngine;
using UnityEngine.Rendering;

namespace Framework.Action;

public class ActionManager
{
	private List<ActionData> _listActionData = new List<ActionData>();

	private List<ActionEvent_inputRecorder_object> _listInputRecorderObjects = new List<ActionEvent_inputRecorder_object>();

	private Dictionary<ActionData, Dictionary<string, Collider>> _dictColliderControl = new SerializedDictionary<ActionData, Dictionary<string, Collider>>();

	private ActionData _changedAction;

	public void Init()
	{
		Singleton<SignalManager>.Get().Subscribe<Signal_ActionEvent_recordInput>(callBakc_ActionEvent_recordInput);
		Singleton<SignalManager>.Get().Subscribe<Signal_ChangeAttack>(Callback_Combat_ChangeAttack);
	}

	public void Term()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ActionEvent_recordInput>(callBakc_ActionEvent_recordInput);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_ChangeAttack>(Callback_Combat_ChangeAttack);
	}

	public ActionData CreateActionData(string in_actionDataID)
	{
		if (in_actionDataID.IsNullOrEmpty())
		{
			Debug.LogError("load Action null");
			return null;
		}
		string actionFilePath_resource = ActionData.GetActionFilePath_resource(in_actionDataID);
		if (actionFilePath_resource.IsNullOrEmpty())
		{
			Debug.LogError("load Action Path fail: " + in_actionDataID);
			return null;
		}
		ActionData actionData = Singleton<AssetsManager>.Get().Load<ActionData>(actionFilePath_resource);
		if (actionData == null)
		{
			Debug.LogError("load ActionData fail: " + actionFilePath_resource);
			return null;
		}
		return Object.Instantiate(actionData);
	}

	public void DestroyActionData(ActionData in_actionData)
	{
		Object.Destroy(in_actionData);
	}

	public void AttachActionData(ActionData in_actionData, uint in_remoteSerial)
	{
		if (in_actionData != null)
		{
			in_actionData.SetRemoteSerial(in_remoteSerial);
			_listActionData.Add(in_actionData);
		}
	}

	public void ClearAttachActionDataOfAction(ActionData in_actionData)
	{
		if (!(in_actionData != null))
		{
			return;
		}
		for (int num = _listInputRecorderObjects.Count - 1; num >= 0; num--)
		{
			ActionEvent_inputRecorder_object actionEvent_inputRecorder_object = _listInputRecorderObjects.get_Item(num);
			if (actionEvent_inputRecorder_object != null && actionEvent_inputRecorder_object.Mother == in_actionData)
			{
				removeRecordObj(in_actionData, actionEvent_inputRecorder_object);
			}
		}
	}

	public void DetachActionData(ActionData in_actionData)
	{
		if (!(in_actionData != null))
		{
			return;
		}
		for (int num = _listInputRecorderObjects.Count - 1; num >= 0; num--)
		{
			ActionEvent_inputRecorder_object actionEvent_inputRecorder_object = _listInputRecorderObjects.get_Item(num);
			if (actionEvent_inputRecorder_object != null && actionEvent_inputRecorder_object.Mother == in_actionData)
			{
				removeRecordObj(in_actionData, actionEvent_inputRecorder_object);
			}
		}
		if (_dictColliderControl.ContainsKey(in_actionData))
		{
			foreach (KeyValuePair<string, Collider> item in _dictColliderControl.get_Item(in_actionData))
			{
				if (item.Value != null)
				{
					item.Value.enabled = true;
				}
			}
			_dictColliderControl.Remove(in_actionData);
		}
		if (in_actionData.UseForceCloseTarget)
		{
			in_actionData.UseForceCloseTarget = false;
			Singleton<DCombatManager>.Get().GetValidCombater(in_actionData.MyRemoteSerial)?.Find<Combat_ClearForcePositionMove>()?.Invoke();
		}
		_listActionData.Remove(in_actionData);
	}

	public void ActionDataColliderControl(ActionData in_actionData, string in_colliderObjName, bool in_enable, DCombater in_combater)
	{
		if (in_actionData == null || !_listActionData.Contains(in_actionData) || in_combater == null || in_combater.BindChar == null || in_combater.BindChar.ActiveModel == null)
		{
			return;
		}
		if (in_colliderObjName.IsNullOrEmpty())
		{
			Collider[] components = in_combater.BindChar.ActiveModel.GetComponents<Collider>();
			for (int i = 0; i < components.Length; i++)
			{
				components[i].enabled = in_enable;
			}
			return;
		}
		if (_dictColliderControl.ContainsKey(in_actionData))
		{
			if (_dictColliderControl.get_Item(in_actionData).ContainsKey(in_colliderObjName))
			{
				if (_dictColliderControl.get_Item(in_actionData).get_Item(in_colliderObjName) != null)
				{
					_dictColliderControl.get_Item(in_actionData).get_Item(in_colliderObjName).enabled = in_enable;
				}
				return;
			}
			Transform transform = in_combater.BindChar.ActiveModel.transform.FindChildOfName(in_colliderObjName);
			if (transform != null)
			{
				Collider component = transform.GetComponent<Collider>();
				if (component != null)
				{
					component.enabled = in_enable;
					_dictColliderControl.get_Item(in_actionData).Add(in_colliderObjName, component);
				}
			}
			return;
		}
		Transform transform2 = in_combater.BindChar.ActiveModel.transform.FindChildOfName(in_colliderObjName);
		if (transform2 != null)
		{
			Collider component2 = transform2.GetComponent<Collider>();
			if (component2 != null)
			{
				component2.enabled = in_enable;
				_dictColliderControl.Add(in_actionData, new Dictionary<string, Collider>());
				_dictColliderControl.get_Item(in_actionData).Add(in_colliderObjName, component2);
			}
		}
	}

	public bool UpdateActionData(ActionData mo_data, float mo_deltaTime)
	{
		if (mo_data == null)
		{
			Debug.LogError("null actionData");
			return false;
		}
		if (mo_deltaTime > ActionData.FRAME_PER_TIME)
		{
			if (UpdateActionData(mo_data, mo_deltaTime - ActionData.FRAME_PER_TIME))
			{
				return true;
			}
			mo_deltaTime = ActionData.FRAME_PER_TIME;
		}
		float num = mo_data.PassSeconds * 1000f;
		mo_data.UpdateTime(mo_deltaTime);
		float num2 = mo_data.PassSeconds * 1000f;
		if (mo_data.ActionLine == null || mo_data.ActionLine.ListKey == null || mo_data.ActionLine.ListKey.Count == 0)
		{
			return true;
		}
		for (int i = 0; i < mo_data.ActionLine.ListKey.Count; i++)
		{
			ActionKey actionKey = mo_data.ActionLine.ListKey.get_Item(i);
			if (num <= (float)actionKey.BeginInMilliSec && (float)actionKey.BeginInMilliSec < num2)
			{
				executKey(mo_data, actionKey);
			}
		}
		for (int j = 0; j < mo_data.InputRecorders.Count; j++)
		{
			ActionEvent_inputRecorder_object actionEvent_inputRecorder_object = mo_data.InputRecorders.get_Item(j);
			if (actionEvent_inputRecorder_object.UpdateMe(mo_deltaTime))
			{
				removeRecordObj(mo_data, actionEvent_inputRecorder_object);
			}
		}
		if (num2 > (float)mo_data.ActionLine.LengthInMilliSec)
		{
			mo_data.SetEnd(mo_data);
			return true;
		}
		return false;
	}

	private void executKey(ActionData in_data, ActionKey in_key)
	{
		if (in_data == null || in_key == null || in_key.ListEvent == null || in_key.ListEvent.Count == 0)
		{
			return;
		}
		_changedAction = null;
		for (int i = 0; i < in_key.ListEvent.Count; i++)
		{
			ActionEvent actionEvent = in_key.ListEvent.get_Item(i);
			if (actionEvent == null)
			{
				Debug.LogError("null event in action: " + ((in_data != null) ? in_data.name : ""));
			}
			else
			{
				actionEvent.Exec(in_data);
			}
			if (_changedAction == in_data)
			{
				break;
			}
		}
		_changedAction = null;
	}

	private void callBakc_ActionEvent_recordInput(ActionData in_data, float in_recordSec, Dictionary<int, int> in_translateMap)
	{
		ActionEvent_inputRecorder_object in_obj = new ActionEvent_inputRecorder_object(in_data, in_recordSec, in_translateMap);
		addRecordObj(in_data, in_obj, in_translateMap);
	}

	private void Callback_Combat_ChangeAttack(ActionData in_data)
	{
		_changedAction = in_data;
	}

	private void addRecordObj(ActionData in_data, ActionEvent_inputRecorder_object in_obj, Dictionary<int, int> in_translateMap)
	{
		if (in_obj == null)
		{
			return;
		}
		for (int num = _listInputRecorderObjects.Count - 1; num >= 0; num--)
		{
			if (_listInputRecorderObjects.get_Item(num).MyRemoteSerial == in_obj.MyRemoteSerial)
			{
				removeRecordObj(in_data, _listInputRecorderObjects.get_Item(num));
			}
		}
		_listInputRecorderObjects.Add(in_obj);
		in_data.AddInputRecorder(in_obj);
		Singleton<SignalManager>.Get().Find<Signal_ActionEvent_recordInput_start>()?.Invoke(in_obj.MyRemoteSerial, in_translateMap);
	}

	private void removeRecordObj(ActionData in_data, ActionEvent_inputRecorder_object in_obj)
	{
		Singleton<SignalManager>.Get().Find<Signal_ActionEvent_recordInput_over>()?.Invoke(in_obj.MyRemoteSerial);
		in_obj.EndMe();
		_listInputRecorderObjects.Remove(in_obj);
		in_data.RemoveInputRecorder(in_obj);
	}
}
