using Lens.Framework.Managers;
using Lens.Gameplay.QTE;
using UnityEngine.Events;

namespace Lens.Gameplay.Story;

public class QTEInputOnlyView : QTEPresentationViewBase
{
	public override void Init(float initialProgressNormalized, string pcKeyDisplayStr, EInputKeyType keyType)
	{
	}

	public override void Tick(float timeRemainingNormalized, float inputProgressNormalized)
	{
	}

	public override void SetProgressFillVisible(bool visible)
	{
	}

	public override void RegisterClick(UnityAction handler)
	{
	}

	public override void UnregisterClick(UnityAction handler)
	{
	}

	protected override void OnBeginSuccessPresentation()
	{
	}

	protected override void OnPresentationCleanup()
	{
	}

	protected override float GetCompleteFinishDelaySeconds()
	{
		return 0f;
	}
}
