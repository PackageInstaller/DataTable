using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur.Montage;

public class MontagePositionCurveClip : MontageClip
{
	public override void OnEnter()
	{
		base.OnEnter();
		if (Track.Binding is Transform transform && ClipData is MontagePositionCurveClipData { curveData: not null } montagePositionCurveClipData)
		{
			MontageKinematicMove component = transform.gameObject.GetComponent<MontageKinematicMove>();
			if (component != null)
			{
				component.InitWithCurve(montagePositionCurveClipData.curveData);
			}
		}
	}

	public override void OnLeave()
	{
		base.OnLeave();
		if (Track.Binding is Transform transform)
		{
			MontageKinematicMove component = transform.gameObject.GetComponent<MontageKinematicMove>();
			if (component != null)
			{
				component.StopCurve();
			}
		}
	}
}
