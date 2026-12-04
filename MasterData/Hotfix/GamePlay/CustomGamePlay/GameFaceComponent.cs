using CSnap.Core;

namespace CustomGamePlay;

[Singleton]
[DontSerialize]
public class GameFaceComponent : BaseComponent
{
	public BaseGameFace GameFace { get; set; }

	public override void OnReset()
	{
		GameFace = null;
	}
}
