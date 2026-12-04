namespace CustomGamePlay;

public struct SceneAudioData(string _eventName, string _currentStateName, string _playAudioName, string _stopAudioName)
{
	public string EventName = _eventName;

	public string CurrentStateName = _currentStateName;

	public string PlayAudioName = _playAudioName;

	public string StopAudioName = _stopAudioName;
}
