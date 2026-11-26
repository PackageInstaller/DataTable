using Lens.Framework.UI;

[BinderParams(typeof(LAnimation))]
public enum LAnimationBinderWrapAttributeType
{
	playAnimation = 10005,
	playQueueAnimation = 20005,
	stop = 30003,
	onEnd = 40104,
	enabled = 50003,
	onEndTaskId = 60103,
	onAnimEvent = 70104
}
