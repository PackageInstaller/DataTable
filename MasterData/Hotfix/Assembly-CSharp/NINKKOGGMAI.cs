using AVG3DSystem;
using UnityEngine;
using UnityEngine.Playables;

public class NINKKOGGMAI : PlayableBehaviour
{
	private PlayableDirector DGHDEHALJAN;

	private Light DDAAKBJHDBJ;

	private bool FEAIOLIIGFO;

	private Vector3 NBBJGIPKCJN;

	private Vector3 ENFLKLCIGHE;

	private Vector3 JECOLCHJNJK = Vector3.one;

	private Color LNNMEEKNGNH = Color.white;

	private float PDIBAPCENLO;

	private float GHMLJPKPHID;

	private float HHKNHCFLCIF;

	private float KIMFBKHJCBN;

	private float KEEKHKENCEE = 1f;

	private LightRenderMode BAKNGLCJDHC;

	private int PBOAECICPLH;

	private LightShadows ILJGGPJNKMK;

	private float ONOMOOMLDCC;

	private float ICAKKMLNJJA;

	private float EJPBDMIDFHL;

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
		if (DDAAKBJHDBJ == null)
		{
			return;
		}
		if (!FEAIOLIIGFO)
		{
			NBBJGIPKCJN = DDAAKBJHDBJ.transform.position;
			ENFLKLCIGHE = DDAAKBJHDBJ.transform.localRotation.eulerAngles;
			JECOLCHJNJK = DDAAKBJHDBJ.transform.localScale;
			LNNMEEKNGNH = DDAAKBJHDBJ.color;
			PDIBAPCENLO = DDAAKBJHDBJ.range;
			GHMLJPKPHID = DDAAKBJHDBJ.innerSpotAngle;
			HHKNHCFLCIF = DDAAKBJHDBJ.spotAngle;
			KIMFBKHJCBN = DDAAKBJHDBJ.intensity;
			KEEKHKENCEE = DDAAKBJHDBJ.bounceIntensity;
			BAKNGLCJDHC = DDAAKBJHDBJ.renderMode;
			PBOAECICPLH = DDAAKBJHDBJ.cullingMask;
			ILJGGPJNKMK = DDAAKBJHDBJ.shadows;
			ONOMOOMLDCC = DDAAKBJHDBJ.shadowStrength;
			ICAKKMLNJJA = DDAAKBJHDBJ.shadowBias;
			EJPBDMIDFHL = DDAAKBJHDBJ.shadowNearPlane;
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
		float num4 = 0f;
		float num5 = 0f;
		bool flag = false;
		LightRenderMode renderMode = LightRenderMode.Auto;
		bool flag2 = false;
		int num6 = 0;
		bool flag3 = false;
		LightShadows shadows = LightShadows.None;
		float num7 = 0f;
		float num8 = 0f;
		float num9 = 0f;
		float num10 = 0f;
		for (int i = 0; i < inputCount; i++)
		{
			float inputWeight = GJIMKFDJNAL.GetInputWeight(i);
			AVG3DSpotLightBehaviour behaviour = ((ScriptPlayable<AVG3DSpotLightBehaviour>)GJIMKFDJNAL.GetInput(i)).GetBehaviour();
			vector += behaviour.Position * inputWeight;
			vector2 += behaviour.Rotation * inputWeight;
			zero += behaviour.Scale * inputWeight;
			b += behaviour.Color * inputWeight;
			num += behaviour.Range * inputWeight;
			num2 += behaviour.InnerSpotAngle * inputWeight;
			num3 += behaviour.SpotAngle * inputWeight;
			num4 += behaviour.Intensity * inputWeight;
			num5 += behaviour.IndirectMultiplier * inputWeight;
			if (behaviour.ChangeRenderMode)
			{
				flag = behaviour.ChangeRenderMode;
				renderMode = behaviour.RenderMode;
			}
			if (behaviour.ChangeCullingMask)
			{
				flag2 = behaviour.ChangeCullingMask;
				foreach (string item in behaviour.CullingMask)
				{
					num6 |= 1 << DHEOCPONLHG.PPOMFPJJPFJ(item);
				}
			}
			if (behaviour.ChangeShadows)
			{
				flag3 = behaviour.ChangeShadows;
				shadows = behaviour.Shadows;
				num7 += behaviour.ShadowStrength * inputWeight;
				num8 += behaviour.ShadowBias * inputWeight;
				num9 += behaviour.ShadowNearPlane * inputWeight;
			}
			num10 += inputWeight;
		}
		float num11 = 1f - num10;
		if (DDAAKBJHDBJ != null)
		{
			DDAAKBJHDBJ.transform.position = vector + NBBJGIPKCJN * num11;
			DDAAKBJHDBJ.transform.localRotation = Quaternion.Euler(vector2 + ENFLKLCIGHE * num11);
			DDAAKBJHDBJ.transform.localScale = zero + JECOLCHJNJK * num11;
			DDAAKBJHDBJ.color = Color.Lerp(LNNMEEKNGNH, b, num10);
			DDAAKBJHDBJ.range = num + PDIBAPCENLO * num11;
			DDAAKBJHDBJ.innerSpotAngle = num2 + GHMLJPKPHID * num11;
			DDAAKBJHDBJ.spotAngle = num3 + HHKNHCFLCIF * num11;
			DDAAKBJHDBJ.intensity = num4 + KIMFBKHJCBN * num11;
			DDAAKBJHDBJ.bounceIntensity = num5 + KEEKHKENCEE * num11;
			if (flag)
			{
				DDAAKBJHDBJ.renderMode = renderMode;
			}
			if (flag2)
			{
				DDAAKBJHDBJ.cullingMask = num6;
			}
			if (flag3)
			{
				DDAAKBJHDBJ.shadows = shadows;
				DDAAKBJHDBJ.shadowStrength = num7 + ONOMOOMLDCC * num11;
				DDAAKBJHDBJ.shadowBias = num8 + ICAKKMLNJJA * num11;
				DDAAKBJHDBJ.shadowNearPlane = num9 + EJPBDMIDFHL * num11;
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
			DDAAKBJHDBJ.range = PDIBAPCENLO;
			DDAAKBJHDBJ.innerSpotAngle = GHMLJPKPHID;
			DDAAKBJHDBJ.spotAngle = HHKNHCFLCIF;
			DDAAKBJHDBJ.intensity = KIMFBKHJCBN;
			DDAAKBJHDBJ.bounceIntensity = KEEKHKENCEE;
			DDAAKBJHDBJ.renderMode = BAKNGLCJDHC;
			DDAAKBJHDBJ.cullingMask = PBOAECICPLH;
			DDAAKBJHDBJ.shadows = ILJGGPJNKMK;
			DDAAKBJHDBJ.shadowStrength = ONOMOOMLDCC;
			DDAAKBJHDBJ.shadowBias = ICAKKMLNJJA;
			DDAAKBJHDBJ.shadowNearPlane = EJPBDMIDFHL;
		}
	}
}
