using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
[ExecuteInEditMode]
public class ActionData : ScriptableObject
{
	public static readonly string ACTION_FILE_RESOURCE_PATH = "Action/";

	public static readonly string ACTION_FILE_PATH = "/GameData/Resources/" + ACTION_FILE_RESOURCE_PATH;

	public static readonly int FRAME_PER_SEC = 30;

	public static readonly float FRAME_PER_TIME = 1f / (float)FRAME_PER_SEC;

	[SerializeField]
	private ActionLine _actionLine = new ActionLine();

	public ActionType ActionType;

	public ActionTrait ActionTrait;

	public ActionFollowEffect ActionFollowEffect;

	public float BackDistance;

	public float BackSeconds;

	public bool IgnoreByCombatTimeScale;

	public int ActionId;

	private uint _myRemoteSerial;

	private bool _end;

	private float _passSeconds;

	public bool UseForceCloseTarget;

	public ActionLine ActionLine => _actionLine;

	public uint MyRemoteSerial => _myRemoteSerial;

	public bool End => _end;

	public float PassSeconds => _passSeconds;

	public List<ActionEvent_inputRecorder_object> InputRecorders { get; } = new List<ActionEvent_inputRecorder_object>();

	private ActionData()
	{
	}

	public void Reset()
	{
		_myRemoteSerial = 0u;
		_end = false;
		_passSeconds = 0f;
		InputRecorders.Clear();
		UseForceCloseTarget = false;
	}

	public void SetToFrame(int in_frame)
	{
		if (in_frame >= 0 && in_frame < _actionLine.LengthInFrame)
		{
			_passSeconds = (float)Frame2MS(in_frame) / 1000f;
		}
	}

	public void SetRemoteSerial(uint in_host)
	{
		_myRemoteSerial = in_host;
	}

	public void UpdateTime(float in_deltaTime)
	{
		_passSeconds += in_deltaTime;
	}

	public void SetEnd(ActionData in_data)
	{
		_end = true;
	}

	public void AddInputRecorder(ActionEvent_inputRecorder_object iro)
	{
		InputRecorders.Add(iro);
	}

	public void RemoveInputRecorder(ActionEvent_inputRecorder_object iro)
	{
		InputRecorders.Remove(iro);
	}

	public static int MS2Frame(int in_timeInMilliSec)
	{
		int num = 0;
		num = in_timeInMilliSec * FRAME_PER_SEC / 1000;
		int num2 = Frame2MS(num);
		if (in_timeInMilliSec > num2)
		{
			num++;
		}
		else if (in_timeInMilliSec < num2)
		{
			num--;
		}
		return num;
	}

	public static int Frame2MS(int in_frame)
	{
		return Mathf.FloorToInt(in_frame * 1000 / FRAME_PER_SEC);
	}

	public static int Sec2MS(string in_sec)
	{
		if (string.IsNullOrEmpty(in_sec))
		{
			return 0;
		}
		string[] array = in_sec.Split('.');
		if (array == null || array.Length != 2)
		{
			int result = 0;
			int.TryParse(in_sec, out result);
			return result * 1000;
		}
		int result2 = 0;
		int.TryParse(array[0], out result2);
		char[] array2 = new char[3];
		for (int i = 0; i < array2.Length; i++)
		{
			if (i < array[1].Length)
			{
				array2[i] = array[1].get_Chars(i);
			}
		}
		int result3 = 0;
		int result4 = 0;
		int result5 = 0;
		int.TryParse(array2[0].ToString(), out result3);
		int.TryParse(array2[1].ToString(), out result4);
		int.TryParse(array2[2].ToString(), out result5);
		return result2 * 1000 + result3 * 100 + result4 * 10 + result5;
	}

	public static string MS2Sec(int in_ms)
	{
		string text = "";
		string text2 = in_ms.ToString();
		if (text2.Length >= 4)
		{
			for (int num = text2.Length - 1; num >= 0; num--)
			{
				text = text2.get_Chars(num) + text;
				if (num == text2.Length - 3)
				{
					text = "." + text;
				}
			}
		}
		else
		{
			text = text2;
			for (int i = 0; i < 3 - text2.Length; i++)
			{
				text = "0" + text;
			}
			text = "0." + text;
		}
		return text;
	}

	public static string GetActionFilePath_resource(string in_actionId)
	{
		return ACTION_FILE_RESOURCE_PATH + in_actionId;
	}

	public static string GetActionFilePath_full(string in_actionId)
	{
		return Application.dataPath + ACTION_FILE_PATH + in_actionId + ".asset";
	}

	public static string GetActionFilePath_asset(string in_actionId)
	{
		string actionFilePath_full = GetActionFilePath_full(in_actionId);
		return actionFilePath_full.Substring(actionFilePath_full.IndexOf("Assets"));
	}

	public void CopyFrom(ActionData in_src)
	{
		if (!(in_src == null))
		{
			_actionLine = new ActionLine();
			_actionLine.CopyFrom(in_src.ActionLine);
			ActionType = in_src.ActionType;
			ActionTrait = in_src.ActionTrait;
			IgnoreByCombatTimeScale = in_src.IgnoreByCombatTimeScale;
		}
	}
}
