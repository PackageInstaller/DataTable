namespace VGame.YIUI.BattleJumpText
{
	[Invoke(0)]
	public class DetectingOverlapHandler : AInvokeHandler<Evt_DetectingOverlap, Vector2>
	{
		public override Vector2 Handle(Evt_DetectingOverlap evt)
		{
			return ((BattleUIDetectingOverlapComponent)(((Entity)(YIUIComponent.Instance)).GetComponent<BattleUIDetectingOverlapComponent>())).DetectingOverlap((evt.position), (evt.Size));
		}
	}
}
