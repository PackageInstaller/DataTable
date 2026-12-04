using CSnap.Math;

namespace CSnap.Client;

public struct sceneAudioAreaData(int _audioUid, string _eventName, bool _staticPoint, float3 _pos, float3 _scale)
{
	public int AudioUid = _audioUid;

	public string EventName = _eventName;

	public bool StaticPoint = _staticPoint;

	public float3 Pos = _pos;

	public float3 Scale = _scale;
}
