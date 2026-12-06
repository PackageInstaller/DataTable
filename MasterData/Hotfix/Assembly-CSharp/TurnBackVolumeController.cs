using CommonFrameWork;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class TurnBackVolumeController : MonoBehaviour
{
	private Volume MJOAENIOJFG;

	private RollbackEffect ENBNHEDGDKJ;

	private ColorAdjustments EPKGGJHBHFK;

	private FilmGrain FBDCLOPBGHI;

	public Vector3[] RollBackIntensity = new Vector3[3]
	{
		new Vector3(0f, 0f, 0f),
		new Vector3(0.3f, 0.3f, 4f),
		new Vector3(0.3f, 0.1f, 0.2f)
	};

	public Vector4[] TextureTilling = new Vector4[3]
	{
		new Vector4(0f, 0f, 0f, 0f),
		new Vector4(1f, 20f, 0f, 0f),
		new Vector4(0f, 200f, 0f, 0f)
	};

	public Vector2[] TexturePanner = new Vector2[3]
	{
		new Vector2(0f, 0f),
		new Vector2(0f, -50f),
		new Vector2(0f, 0.2f)
	};

	public float[] Saturation = new float[3] { 0f, -80f, -20f };

	private int IKPKIDHNCLP = 5;

	private float OLHNAAKPINH = 0.3f;

	private float NADBPNNCNHJ = 0.5f;

	private bool MCHCBNJDIDL;

	private bool LECKKOBJBPK;

	private float GPODLGPMLAP;

	public float timeZeroToA = 0.15f;

	public float timeStay = 0.1f;

	public float timeATob = 0.5f;

	public float timeOut = 0.15f;

	private string IMFNLBJCOPB = "GeneralUI_Effect/Turbulence/Turbulence_13.tga";

	private Texture ENBCMOKCOJI;

	private void GBHHHGNPHMG(float LMPKNNDBFFF)
	{
		float t = LMPKNNDBFFF / timeOut;
		if (ENBNHEDGDKJ != null)
		{
			ENBNHEDGDKJ.intensity.value = Vector3.Lerp(ENBNHEDGDKJ.intensity.value, RollBackIntensity[0], t);
			ENBNHEDGDKJ.textureTiling.value = Vector4.Lerp(ENBNHEDGDKJ.textureTiling.value, TextureTilling[0], t);
			ENBNHEDGDKJ.texturePanner.value = Vector2.Lerp(ENBNHEDGDKJ.texturePanner.value, TexturePanner[0], t);
		}
		if (EPKGGJHBHFK != null)
		{
			EPKGGJHBHFK.saturation.value = Mathf.Lerp(EPKGGJHBHFK.saturation.value, Saturation[0], t);
		}
	}

	public void GPEKCNJEJNF()
	{
		KFIJFDPGHHB();
		JAOOGDMOODJ(timeZeroToA);
		IONMFAEPLDI(timeATob);
		LECKKOBJBPK = false;
		MCHCBNJDIDL = false;
		GPODLGPMLAP = 0f;
	}

	private void OnDestroy()
	{
		GCOIBHGFMOC();
	}

	private void EHBJINLNHCP()
	{
		LECKKOBJBPK = false;
		MCHCBNJDIDL = false;
		ENBNHEDGDKJ.active = false;
		EPKGGJHBHFK.active = false;
		FBDCLOPBGHI.active = false;
	}

	public void GCOIBHGFMOC()
	{
		if (ENBCMOKCOJI != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(ENBCMOKCOJI);
		}
	}

	private void IONMFAEPLDI(float LMPKNNDBFFF)
	{
		float t = LMPKNNDBFFF / timeATob;
		ENBNHEDGDKJ.intensity.value = Vector3.Lerp(RollBackIntensity[1], RollBackIntensity[2], t);
		ENBNHEDGDKJ.textureTiling.value = Vector4.Lerp(TextureTilling[1], TextureTilling[2], t);
		ENBNHEDGDKJ.texturePanner.value = Vector2.Lerp(TexturePanner[1], TexturePanner[2], t);
		EPKGGJHBHFK.saturation.value = Mathf.Lerp(Saturation[1], Saturation[2], t);
	}

	public void KABDFGKEMKF()
	{
		GBHHHGNPHMG(timeOut);
		EHBJINLNHCP();
	}

	public void BIMIPFMOCIA()
	{
		LECKKOBJBPK = true;
		MCHCBNJDIDL = false;
		GPODLGPMLAP = 0f;
	}

	private void JAOOGDMOODJ(float LMPKNNDBFFF)
	{
		float t = LMPKNNDBFFF / timeZeroToA;
		ENBNHEDGDKJ.intensity.value = Vector3.Lerp(RollBackIntensity[0], RollBackIntensity[1], t);
		ENBNHEDGDKJ.textureTiling.value = Vector4.Lerp(TextureTilling[0], TextureTilling[1], t);
		ENBNHEDGDKJ.texturePanner.value = Vector2.Lerp(TexturePanner[0], TexturePanner[1], t);
		EPKGGJHBHFK.saturation.value = Mathf.Lerp(Saturation[0], Saturation[1], t);
	}

	public void Update()
	{
		if (MCHCBNJDIDL)
		{
			if (GPODLGPMLAP <= timeZeroToA)
			{
				JAOOGDMOODJ(GPODLGPMLAP);
			}
			if (GPODLGPMLAP > timeStay + timeZeroToA)
			{
				IONMFAEPLDI(GPODLGPMLAP - (timeStay + timeZeroToA));
			}
			if (GPODLGPMLAP > timeZeroToA + timeStay + timeATob)
			{
				GPODLGPMLAP = 0f;
				MCHCBNJDIDL = false;
			}
			GPODLGPMLAP += Time.deltaTime;
		}
		if (LECKKOBJBPK)
		{
			if (GPODLGPMLAP <= timeOut)
			{
				GBHHHGNPHMG(GPODLGPMLAP);
			}
			else
			{
				EHBJINLNHCP();
			}
			GPODLGPMLAP += Time.deltaTime;
		}
	}

	public void KFIJFDPGHHB()
	{
		MJOAENIOJFG = GameObject.Find("_PostEffect").GetComponent<Volume>();
		MJOAENIOJFG.profile.TryGet<RollbackEffect>(out ENBNHEDGDKJ);
		if (ENBNHEDGDKJ == null)
		{
			ENBNHEDGDKJ = MJOAENIOJFG.profile.Add<RollbackEffect>();
		}
		MJOAENIOJFG.profile.TryGet<ColorAdjustments>(out EPKGGJHBHFK);
		if (EPKGGJHBHFK == null)
		{
			EPKGGJHBHFK = MJOAENIOJFG.profile.Add<ColorAdjustments>();
		}
		MJOAENIOJFG.profile.TryGet<FilmGrain>(out FBDCLOPBGHI);
		if (FBDCLOPBGHI == null)
		{
			FBDCLOPBGHI = MJOAENIOJFG.profile.Add<FilmGrain>();
		}
		LECKKOBJBPK = false;
		ENBNHEDGDKJ.active = true;
		EPKGGJHBHFK.active = true;
		FBDCLOPBGHI.active = true;
		ENBNHEDGDKJ.isEnabled.overrideState = true;
		ENBNHEDGDKJ.intensity.overrideState = true;
		ENBNHEDGDKJ.texture.overrideState = true;
		ENBNHEDGDKJ.textureTiling.overrideState = true;
		ENBNHEDGDKJ.texturePanner.overrideState = true;
		if (ENBCMOKCOJI == null)
		{
			ENBCMOKCOJI = Singleton<JIHMNDGPNMF>.Instance.HMKEECLDKPN(IMFNLBJCOPB);
		}
		ENBNHEDGDKJ.texture.value = ENBCMOKCOJI;
		EPKGGJHBHFK.postExposure.overrideState = true;
		EPKGGJHBHFK.contrast.overrideState = true;
		EPKGGJHBHFK.colorFilter.overrideState = true;
		EPKGGJHBHFK.hueShift.overrideState = true;
		EPKGGJHBHFK.saturation.overrideState = true;
		FBDCLOPBGHI.type.overrideState = true;
		FBDCLOPBGHI.intensity.overrideState = true;
		FBDCLOPBGHI.response.overrideState = true;
		ENBNHEDGDKJ.isEnabled.value = true;
		ENBNHEDGDKJ.intensity.value = RollBackIntensity[0];
		ENBNHEDGDKJ.textureTiling.value = TextureTilling[0];
		ENBNHEDGDKJ.texturePanner.value = TexturePanner[0];
		EPKGGJHBHFK.saturation.value = Saturation[0];
		FBDCLOPBGHI.type.value = FilmGrainLookup.Medium5;
		FBDCLOPBGHI.intensity.value = OLHNAAKPINH;
		FBDCLOPBGHI.response.value = NADBPNNCNHJ;
		GPODLGPMLAP = 0f;
		MCHCBNJDIDL = true;
	}
}
