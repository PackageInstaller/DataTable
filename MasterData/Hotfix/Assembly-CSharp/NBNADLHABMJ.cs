using AVG3DSystem;
using UnityEngine;
using UnityEngine.Playables;

public class NBNADLHABMJ : PlayableBehaviour
{
	private PlayableDirector DGHDEHALJAN;

	private Light DDAAKBJHDBJ;

	private bool FEAIOLIIGFO;

	private Vector3 NBBJGIPKCJN;

	private Vector3 ENFLKLCIGHE;

	private Vector3 JECOLCHJNJK = Vector3.one;

	private Color LNNMEEKNGNH = Color.white;

	private float KIMFBKHJCBN;

	private float KEEKHKENCEE = 1f;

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
		DDAAKBJHDBJ = IOMJJOIODFH as Light;
		if (!(DDAAKBJHDBJ == null))
		{
			if (!FEAIOLIIGFO)
			{
				NBBJGIPKCJN = DDAAKBJHDBJ.transform.position;
				ENFLKLCIGHE = DDAAKBJHDBJ.transform.localRotation.eulerAngles;
				JECOLCHJNJK = DDAAKBJHDBJ.transform.localScale;
				LNNMEEKNGNH = DDAAKBJHDBJ.color;
				KIMFBKHJCBN = DDAAKBJHDBJ.intensity;
				KEEKHKENCEE = DDAAKBJHDBJ.bounceIntensity;
				FEAIOLIIGFO = true;
			}
			int inputCount = GJIMKFDJNAL.GetInputCount();
			Vector3 vector = default;
			Vector3 vector2 = default;
			Vector3 zero = Vector3.zero;
			Color b = new Color(0f, 0f, 0f, 0f);
			float num = 0f;
			float num2 = 0f;
			float num3 = 0f;
			for (int i = 0; i < inputCount; i++)
			{
				float inputWeight = GJIMKFDJNAL.GetInputWeight(i);
				AVG3DMainLightBehaviour behaviour = ((ScriptPlayable<AVG3DMainLightBehaviour>)GJIMKFDJNAL.GetInput(i)).GetBehaviour();
				vector += behaviour.Position * inputWeight;
				vector2 += behaviour.Rotation * inputWeight;
				zero += behaviour.Scale * inputWeight;
				b += behaviour.Color * inputWeight;
				num += behaviour.Intensity * inputWeight;
				num2 += behaviour.IndirectMultiplier * inputWeight;
				num3 += inputWeight;
			}
			float num4 = 1f - num3;
			if (DDAAKBJHDBJ != null)
			{
				DDAAKBJHDBJ.transform.position = vector + NBBJGIPKCJN * num4;
				DDAAKBJHDBJ.transform.localRotation = Quaternion.Euler(vector2 + ENFLKLCIGHE * num4);
				DDAAKBJHDBJ.transform.localScale = zero + JECOLCHJNJK * num4;
				DDAAKBJHDBJ.color = Color.Lerp(LNNMEEKNGNH, b, num3);
				DDAAKBJHDBJ.intensity = num + KIMFBKHJCBN * num4;
				DDAAKBJHDBJ.bounceIntensity = num2 + KEEKHKENCEE * num4;
			}
		}
	}

	public override void OnPlayableDestroy(Playable GJIMKFDJNAL)
	{
		FEAIOLIIGFO = false;
		if (!(DDAAKBJHDBJ == null))
		{
			DDAAKBJHDBJ.transform.position = NBBJGIPKCJN;
			DDAAKBJHDBJ.transform.localRotation = Quaternion.Euler(ENFLKLCIGHE);
			DDAAKBJHDBJ.transform.localScale = JECOLCHJNJK;
			DDAAKBJHDBJ.color = LNNMEEKNGNH;
			DDAAKBJHDBJ.intensity = KIMFBKHJCBN;
			DDAAKBJHDBJ.bounceIntensity = KEEKHKENCEE;
		}
	}
}
