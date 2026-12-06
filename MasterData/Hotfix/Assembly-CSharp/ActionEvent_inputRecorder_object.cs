using System.Collections.Generic;

public class ActionEvent_inputRecorder_object
{
	private float _recordSeconds;

	private float _passSeconds;

	private uint _myRemoteSerial;

	private ActionData _mother;

	public uint MyRemoteSerial => _myRemoteSerial;

	public ActionData Mother => _mother;

	public ActionEvent_inputRecorder_object(ActionData in_actionData, float in_lifeTime, Dictionary<int, int> in_translateMap)
	{
		_mother = in_actionData;
		_myRemoteSerial = in_actionData.MyRemoteSerial;
		_recordSeconds = in_lifeTime;
		_passSeconds = 0f;
	}

	public void EndMe()
	{
	}

	public bool UpdateMe(float in_deltaTime)
	{
		_passSeconds += in_deltaTime;
		if (_passSeconds > _recordSeconds)
		{
			return true;
		}
		return false;
	}
}
