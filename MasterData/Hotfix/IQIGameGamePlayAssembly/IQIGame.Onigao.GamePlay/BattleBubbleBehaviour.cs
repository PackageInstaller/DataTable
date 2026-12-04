using IQIGame.Onigao.Framework;
using UnityEngine.Playables;

namespace IQIGame.Onigao.GamePlay;

public class BattleBubbleBehaviour : PlayableBehaviour
{
	public int bubbleId;

	public UnitView unitView;

	public float duration;

	private bool _isShowed;

	public override void ProcessFrame(Playable playable, FrameData info, object playerData)
	{
		if (!_isShowed && unitView != null)
		{
			UnitViewComponent component = unitView.GetComponent<UnitViewComponent>(ETComponentType.UnitViewComponent);
			float num = duration / Singleton<TimeScaleManager>.Instance.Refresh();
			component?.ShowBubble(bubbleId, num);
			_isShowed = true;
		}
	}
}
