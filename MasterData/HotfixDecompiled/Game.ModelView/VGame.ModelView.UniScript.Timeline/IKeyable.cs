namespace VGame.ModelView.UniScript.Timeline
{
	public interface IKeyable : Game.Base.UniScript.TL.IDirectable
	{
		AnimationDataCollection animationData { get; }

		object animatedParametersTarget { get; }
	}
}
