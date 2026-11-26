using Azur.Gameplay.Log;
using CircularBuffer;
using Gameplay.Utility;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.CharacterMovement;

public class LogicMoveDataManager
{
	public bool enableRecord = true;

	public int entityid;

	public float evaluateMax = 5f;

	public bool isSilence;

	public readonly CircularBuffer<LogicMoveData> datas = new CircularBuffer<LogicMoveData>(10);

	public float _debugLastRt;

	public float _delayLerp;

	public Vector3 _targetPosition;

	public Quaternion _targetRotation;

	public Vector3 _lastRigidbodyPosition;

	public Quaternion _lastRigidbodyRotation;

	public Vector3 _lastVelocity;

	public float lastEvaluateTime;

	public void Clear()
	{
		entityid = 0;
		isSilence = false;
		datas.Clear();
		_debugLastRt = 0f;
		_delayLerp = 0f;
		_targetPosition = Vector3.zero;
		_targetRotation = Quaternion.identity;
		_lastRigidbodyPosition = Vector3.zero;
		_lastRigidbodyRotation = Quaternion.identity;
		lastEvaluateTime = 0f;
	}

	public LogicMoveData GetLastRecordData()
	{
		if (datas.Size <= 0)
		{
			return null;
		}
		return datas[datas.Size - 1];
	}

	public bool GetLastRecord(ref Vector3 _position, ref Quaternion _rotation, ref ELogicMoveType _type)
	{
		bool result = false;
		LogicMoveData lastRecordData = GetLastRecordData();
		if (lastRecordData != null)
		{
			_type = lastRecordData.type;
			_position = lastRecordData.position;
			_rotation = lastRecordData.rotation;
			result = true;
		}
		return result;
	}

	public void Record(ELogicMoveType _type, Vector3 _position, Quaternion _rotation, Vector3 velocity, int frame, float time, bool chaseFrame)
	{
		if (enableRecord)
		{
			int num = ((frame > 0) ? frame : Time.frameCount);
			float num2 = ((time > 0f) ? time : TimeManager.globalTime);
			LogicMoveData logicMoveData = null;
			if (datas.Size > 0)
			{
				logicMoveData = datas[datas.Size - 1];
			}
			LogicMoveData logicMoveData2 = null;
			LogicMoveData logicMoveData3 = null;
			if (logicMoveData != null && !chaseFrame && (logicMoveData.frame == num || num2 <= logicMoveData.time))
			{
				logicMoveData2 = logicMoveData;
				logicMoveData2.type = ((_type > logicMoveData.type) ? _type : logicMoveData.type);
				logicMoveData2.position = _position;
				logicMoveData2.rotation = _rotation.normalized;
				logicMoveData2.velocity = velocity;
				logicMoveData3 = ((datas.Size > 1) ? datas[datas.Size - 2] : null);
			}
			else
			{
				logicMoveData2 = ((!datas.IsFull) ? new LogicMoveData() : datas.Front());
				logicMoveData2.frame = num;
				logicMoveData2.time = num2;
				logicMoveData2.type = ((datas.Size > 0) ? _type : ELogicMoveType.Teleport);
				logicMoveData2.position = _position;
				logicMoveData2.rotation = _rotation.normalized;
				logicMoveData2.velocity = velocity;
				datas.PushBack(logicMoveData2);
				logicMoveData3 = logicMoveData;
			}
			if (logicMoveData2 != null && logicMoveData2.type == ELogicMoveType.Move && velocity != Vector3.zero && logicMoveData3 != null)
			{
				logicMoveData2.velocity = (logicMoveData2.position - logicMoveData3.position) / (logicMoveData2.time - logicMoveData3.time);
			}
			isSilence = false;
		}
	}

	public bool PatchLastRecordY(float y)
	{
		if (!enableRecord)
		{
			return false;
		}
		LogicMoveData logicMoveData = ((datas.Size > 0) ? datas[datas.Size - 1] : null);
		if (logicMoveData == null)
		{
			return false;
		}
		if (logicMoveData.type == ELogicMoveType.Teleport)
		{
			return false;
		}
		Vector3 position = logicMoveData.position;
		position.y = y;
		logicMoveData.position = position;
		LogicMoveData logicMoveData2 = ((datas.Size > 1) ? datas[datas.Size - 2] : null);
		if (logicMoveData2 != null && logicMoveData.type == ELogicMoveType.Move)
		{
			float num = logicMoveData.time - logicMoveData2.time;
			if (num > 0f)
			{
				logicMoveData.velocity = (logicMoveData.position - logicMoveData2.position) / num;
			}
		}
		return true;
	}

	public void RecordTime(float time, float deltaTime)
	{
		if (!enableRecord)
		{
			return;
		}
		_ = Time.frameCount;
		LogicMoveData logicMoveData = null;
		if (datas.Size > 0)
		{
			logicMoveData = datas[datas.Size - 1];
		}
		LogicMoveData logicMoveData2 = null;
		LogicMoveData logicMoveData3 = null;
		logicMoveData2 = logicMoveData;
		logicMoveData2.time = time;
		logicMoveData2.deltaTime = deltaTime;
		logicMoveData3 = ((datas.Size > 1) ? datas[datas.Size - 2] : null);
		if (logicMoveData3 != null)
		{
			float num = logicMoveData2.time - logicMoveData3.time;
			if (num != deltaTime)
			{
				Debug.LogError($"[{Time.frameCount}/{logicMoveData2.frame}][{entityid}]RecordTime _deltatime != deltaTime:{num}/{deltaTime}");
			}
		}
	}

	public bool Evaluate(float _time, ref Vector3 _position, ref Quaternion _rotation, ref ELogicMoveType _type)
	{
		LogicMoveData refdata = null;
		float refevaluate = 0f;
		EEvaluateMode _evaluateMode = EEvaluateMode.NULL;
		return Evaluate(_time, ref _position, ref _rotation, ref _type, ref _evaluateMode, ref refdata, ref refevaluate);
	}

	public bool Evaluate(float _time, ref Vector3 _position, ref Quaternion _rotation, ref ELogicMoveType _type, ref EEvaluateMode _evaluateMode, ref LogicMoveData refdata, ref float refevaluate)
	{
		LogicMoveData logicMoveData = ((datas.Size > 0) ? datas[datas.Size - 1] : null);
		if (logicMoveData == null)
		{
			return false;
		}
		bool flag = false;
		if (logicMoveData.time < _time)
		{
			flag = Evaluate_Extrapolation(_time, ref _position, ref _rotation, ref _type, ref refdata, ref refevaluate);
			_evaluateMode = EEvaluateMode.Extrapolation;
		}
		else
		{
			flag = Evaluate_Interpolation(_time, ref _position, ref _rotation, ref _type, ref refdata, ref refevaluate);
			_evaluateMode = EEvaluateMode.Interpolation;
		}
		return flag;
	}

	public bool Evaluate_Interpolation(float _time, ref Vector3 _position, ref Quaternion _rotation, ref ELogicMoveType _type, ref LogicMoveData refdata, ref float refevaluate)
	{
		bool result = false;
		LogicMoveData logicMoveData = null;
		LogicMoveData logicMoveData2 = null;
		for (int num = datas.Size - 1; num >= 0; num--)
		{
			LogicMoveData logicMoveData3 = datas[num];
			LogicMoveData logicMoveData4 = ((num > 0) ? datas[num - 1] : null);
			if (logicMoveData3.time >= _time && logicMoveData4 != null && logicMoveData4.time < _time)
			{
				logicMoveData = logicMoveData3;
				logicMoveData2 = logicMoveData4;
				break;
			}
			if (logicMoveData3.time >= _time && logicMoveData4 == null)
			{
				logicMoveData = logicMoveData3;
				break;
			}
			if (datas.Size == 1)
			{
				logicMoveData = logicMoveData3;
				break;
			}
			if (logicMoveData3.time < _time)
			{
				break;
			}
		}
		if (logicMoveData != null)
		{
			_type = logicMoveData.type;
			switch (_type)
			{
			case ELogicMoveType.Idle:
			case ELogicMoveType.Teleport:
				_position = logicMoveData.position;
				_rotation = logicMoveData.rotation;
				result = true;
				break;
			case ELogicMoveType.Move:
				if (logicMoveData2 != null)
				{
					float time = logicMoveData2.time;
					float num2 = logicMoveData.time - time;
					if (num2 <= 0f)
					{
						MJLog.LogError("[{0}]Evaluate_Interpolation deltat <= 0!", entityid);
						num2 = TimeManager.globalDeltaTime;
					}
					float num3 = (_time - time) / num2;
					_position = Vector3.Lerp(logicMoveData2.position, logicMoveData.position, num3);
					_rotation = Quaternion.Slerp(logicMoveData2.rotation, logicMoveData.rotation, num3);
					refevaluate = num3;
					result = true;
				}
				break;
			}
		}
		refdata = logicMoveData;
		return result;
	}

	public bool Evaluate_Extrapolation(float _time, ref Vector3 _position, ref Quaternion _rotation, ref ELogicMoveType _type, ref LogicMoveData refdata, ref float refevaluate)
	{
		bool result = false;
		LogicMoveData logicMoveData = ((datas.Size > 0) ? datas[datas.Size - 1] : null);
		LogicMoveData logicMoveData2 = ((datas.Size > 1) ? datas[datas.Size - 2] : null);
		_type = logicMoveData.type;
		switch (_type)
		{
		case ELogicMoveType.Idle:
		case ELogicMoveType.Teleport:
			_position = logicMoveData.position;
			_rotation = logicMoveData.rotation;
			result = true;
			break;
		case ELogicMoveType.Move:
			if (logicMoveData2 != null)
			{
				float time = logicMoveData2.time;
				float num = logicMoveData.time - time;
				if (num <= 0f)
				{
					MJLog.LogError("[{0}]Evaluate_Extrapolation deltat <= 0!", entityid);
					num = TimeManager.globalDeltaTime;
				}
				float num2 = _time - time;
				float num3 = num2 / num;
				if (evaluateMax > 0f && num3 > evaluateMax && num2 > 2f)
				{
					num3 = 1f;
					_type = ELogicMoveType.Teleport;
					isSilence = true;
				}
				_position = Vector3.LerpUnclamped(logicMoveData2.position, logicMoveData.position, num3);
				_rotation = Quaternion.SlerpUnclamped(logicMoveData2.rotation, logicMoveData.rotation, num3);
				refevaluate = num3;
				result = true;
			}
			break;
		}
		refdata = logicMoveData;
		return result;
	}

	public void Dump()
	{
		string text = "LogicMoveDataManager.Dump";
		for (int num = datas.Size - 1; num >= 0; num--)
		{
			LogicMoveData logicMoveData = datas[num];
			LogicMoveData logicMoveData2 = ((num > 0) ? datas[num - 1] : null);
			float num2 = ((logicMoveData2 != null) ? (logicMoveData.time - logicMoveData2.time) : logicMoveData.deltaTime);
			float num3 = ACF.ProjXZ((logicMoveData2 != null) ? (logicMoveData.position - logicMoveData2.position) : Vector3.zero).magnitude / num2;
			text = text + $"\ni:{num} time:{logicMoveData.time} position:{logicMoveData.position} rotation:{logicMoveData.rotation.eulerAngles} type:{logicMoveData.type} " + $"deltatime:{num2} speed:{num3}";
		}
	}
}
