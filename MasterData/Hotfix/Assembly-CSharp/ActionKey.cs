using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ActionKey
{
	public int BeginInFrame;

	[SerializeField]
	private List<ActionEvent> _listEvent = new List<ActionEvent>();

	public int BeginInMilliSec => ActionData.Frame2MS(BeginInFrame);

	public List<ActionEvent> ListEvent => _listEvent;

	public ActionEvent CreateEvent(ActionEventType in_type)
	{
		ActionEvent actionEvent = null;
		switch (in_type)
		{
		case ActionEventType.Anim:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_anim");
			break;
		case ActionEventType.TimeScale:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_timeScale");
			break;
		case ActionEventType.Buff:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_buff");
			break;
		case ActionEventType.Bullet:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_bullet");
			break;
		case ActionEventType.Effect:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_effect");
			break;
		case ActionEventType.Move:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_move");
			break;
		case ActionEventType.InputRec:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_inputRecorder");
			break;
		case ActionEventType.CanFinish:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_actionCanFinish");
			break;
		case ActionEventType.CheckState:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_checkState");
			break;
		case ActionEventType.JoystickCtrl:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_joyStickControl");
			break;
		case ActionEventType.AttackPause:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_attackPause");
			break;
		case ActionEventType.FindTarget:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_findTarget");
			break;
		case ActionEventType.TurnScheme:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_turnScheme");
			break;
		case ActionEventType.Script:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_script");
			break;
		case ActionEventType.RemoveEffect:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_removeEffect");
			break;
		case ActionEventType.RemoveAllBuffType:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_removeAllBuffType");
			break;
		case ActionEventType.ChangePriority:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_changePriority");
			break;
		case ActionEventType.HitPause:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_hitPause");
			break;
		case ActionEventType.ShiftSpeed:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_shiftSpeed");
			break;
		case ActionEventType.Sound:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_sound");
			break;
		case ActionEventType.RootMotionRatio:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_rootMotionRatio");
			break;
		case ActionEventType.ChangeModelAvatar:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_changeModelAvatar");
			break;
		case ActionEventType.ClearMarkTarget:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_clearMarkTarget");
			break;
		case ActionEventType.MatModifier:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_matModifier");
			break;
		case ActionEventType.CombatTimeScale:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_combatTimeScale");
			break;
		case ActionEventType.RestoreSelfAssetTimeScale:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_restoreSelfAssetTimeScale");
			break;
		case ActionEventType.SelfFrameJump:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_selfFrameJump");
			break;
		case ActionEventType.ForceCloseTarget:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_forceCloseTarget");
			break;
		case ActionEventType.ChargeShow:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_chargeShow");
			break;
		case ActionEventType.ChangeEffectAlpha:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_changeEffectAlpha");
			break;
		case ActionEventType.ColliderControl:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_colliderControl");
			break;
		case ActionEventType.AnimPause:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_animPause");
			break;
		case ActionEventType.ActionCameraPath:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_actionCameraPath");
			break;
		case ActionEventType.FreeHeight:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_freeHeight");
			break;
		case ActionEventType.AnimBlend:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_animBlend");
			break;
		case ActionEventType.FollowPath:
			actionEvent = (ActionEvent)ScriptableObject.CreateInstance("ActionEvent_followPath");
			break;
		}
		if (actionEvent != null)
		{
			actionEvent.EventType = in_type;
		}
		return actionEvent;
	}

	public virtual void CopyFrom(ActionKey in_src)
	{
		if (in_src != null)
		{
			BeginInFrame = in_src.BeginInFrame;
			_listEvent.Clear();
			for (int i = 0; i < in_src._listEvent.Count; i++)
			{
				ActionEvent actionEvent = in_src._listEvent.get_Item(i);
				ActionEvent actionEvent2 = CreateEvent(actionEvent.EventType);
				actionEvent2.CopyFrom(actionEvent);
				_listEvent.Add(actionEvent2);
			}
		}
	}

	public void AddEvent(ActionEventType in_type)
	{
		ActionEvent actionEvent = CreateEvent(in_type);
		if (actionEvent != null)
		{
			ListEvent.Add(actionEvent);
		}
	}

	public void DeleteEvent(int in_idx)
	{
		if (in_idx >= 0 && in_idx < ListEvent.Count)
		{
			ListEvent.RemoveAt(in_idx);
		}
	}

	public void MoveUpEvent(ActionEvent in_event)
	{
		if (!(in_event == null))
		{
			int num = ListEvent.IndexOf(in_event);
			if (num > 0)
			{
				ListEvent.RemoveAt(num);
				ListEvent.Insert(num - 1, in_event);
			}
		}
	}

	public void MoveDownEvent(ActionEvent in_event)
	{
		if (!(in_event == null))
		{
			int num = ListEvent.IndexOf(in_event);
			if (num >= 0 && num < ListEvent.Count - 1)
			{
				ListEvent.RemoveAt(num);
				ListEvent.Insert(num + 1, in_event);
			}
		}
	}
}
