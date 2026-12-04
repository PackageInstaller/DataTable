using System;

namespace CustomGamePlay;

[Serializable]
public class SoundConfigSingle
{
	public int audioUid;

	public Seliz_float3 scale;

	public Seliz_float3 position;

	public bool staticPoint;

	public SoundConfigSingle(int _audioUid, Seliz_float3 _scale, Seliz_float3 _position, bool _staticPoint)
	{
		audioUid = _audioUid;
		scale = _scale;
		position = _position;
		staticPoint = _staticPoint;
	}
}
