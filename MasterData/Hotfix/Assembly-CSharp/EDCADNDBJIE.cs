using AVG3DSystem;
using UnityEngine.Playables;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class EDCADNDBJIE : PlayableBehaviour
{
	private PlayableDirector DGHDEHALJAN;

	private Volume NGIIIJKBPKB;

	private bool FEAIOLIIGFO;

	private float LOFGEENOLIB;

	private float GFBEKIDAIEA;

	private float MMFAIJEKKJE;

	private bool MIHFBAJOBEL;

	private float DELPHAGNFMK;

	private float AOLIBHCPIKL;

	private float LPEMKPECLGF;

	private bool CJNAFCKOKNB;

	public override void OnPlayableCreate(Playable GJIMKFDJNAL)
	{
		DGHDEHALJAN = GJIMKFDJNAL.GetGraph().GetResolver() as PlayableDirector;
	}

	public override void OnBehaviourPlay(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN)
	{
	}

	public override void ProcessFrame(Playable GJIMKFDJNAL, FrameData CBJNHMPKKCN, object IOMJJOIODFH)
	{
		base.PrepareFrame(GJIMKFDJNAL, CBJNHMPKKCN);
		NGIIIJKBPKB = IOMJJOIODFH as Volume;
		if (NGIIIJKBPKB == null)
		{
			return;
		}
		DepthOfField component;
		if (!FEAIOLIIGFO)
		{
			if (NGIIIJKBPKB.profile.TryGet<DepthOfField>(out component))
			{
				LOFGEENOLIB = component.focusDistance.value;
				GFBEKIDAIEA = component.focalLength.value;
				MMFAIJEKKJE = component.aperture.value;
				MIHFBAJOBEL = component.renderAfterTransparent.value;
			}
			FEAIOLIIGFO = true;
		}
		int inputCount = GJIMKFDJNAL.GetInputCount();
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		float num4 = 0f;
		CJNAFCKOKNB = MIHFBAJOBEL;
		for (int i = 0; i < inputCount; i++)
		{
			float inputWeight = GJIMKFDJNAL.GetInputWeight(i);
			AVG3DDepthOfFieldBehaviour behaviour = ((ScriptPlayable<AVG3DDepthOfFieldBehaviour>)GJIMKFDJNAL.GetInput(i)).GetBehaviour();
			num += behaviour.FocusDistance * inputWeight;
			num2 += behaviour.FocalLength * inputWeight;
			num3 += behaviour.Aperture * inputWeight;
			num4 += inputWeight;
			if (inputWeight > 0f)
			{
				CJNAFCKOKNB = behaviour.RenderAfterTransparent;
			}
		}
		float num5 = 1f - num4;
		if (NGIIIJKBPKB.profile.TryGet<DepthOfField>(out component))
		{
			component.focusDistance.Override(num + LOFGEENOLIB * num5);
			component.focalLength.Override(num2 + GFBEKIDAIEA * num5);
			component.aperture.Override(num3 + MMFAIJEKKJE * num5);
			component.renderAfterTransparent.Override(CJNAFCKOKNB);
		}
	}

	public override void OnPlayableDestroy(Playable GJIMKFDJNAL)
	{
		FEAIOLIIGFO = false;
		if (!(NGIIIJKBPKB == null) && NGIIIJKBPKB.profile.TryGet<DepthOfField>(out var component))
		{
			component.focusDistance.Override(LOFGEENOLIB);
			component.focalLength.Override(GFBEKIDAIEA);
			component.aperture.Override(MMFAIJEKKJE);
			component.renderAfterTransparent.Override(MIHFBAJOBEL);
		}
	}
}
