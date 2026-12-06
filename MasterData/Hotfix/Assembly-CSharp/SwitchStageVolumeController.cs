using System;
using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class SwitchStageVolumeController : MonoBehaviour
{
	[Serializable]
	public struct KeyFrame
	{
		public float Time;

		public Vector3 RollBackIntensity;

		public Vector4 TextureTilling;

		public Vector2 TexturePanner;

		public float Saturation;
	}

	public List<KeyFrame> FadeIn;

	public List<KeyFrame> FadeOut;

	private float JHAPPEPODDK;

	private Volume MJOAENIOJFG;

	private RollbackEffect ENBNHEDGDKJ;

	private ColorAdjustments EPKGGJHBHFK;

	private FilmGrain FBDCLOPBGHI;

	private string IMFNLBJCOPB = "GeneralUI_Effect/Turbulence/Turbulence_13.tga";

	private Texture ENBCMOKCOJI;

	private int IKPKIDHNCLP = 5;

	private float OLHNAAKPINH = 0.3f;

	private float NADBPNNCNHJ = 0.5f;

	public float m_Duration;

	private List<KeyFrame> IKMGKOJJKJI;

	public bool m_IsFadeIn;

	public bool CHBHOPHEGHL => JHAPPEPODDK >= m_Duration;

	private void INKIBAGGHGI(float LMPKNNDBFFF)
	{
		if (LMPKNNDBFFF > m_Duration)
		{
			if (m_IsFadeIn)
			{
				LGLBFCFHPCH(IKMGKOJJKJI.Count - 1);
				return;
			}
			ENBNHEDGDKJ.active = false;
			EPKGGJHBHFK.active = false;
			FBDCLOPBGHI.active = false;
			return;
		}
		int i;
		for (i = 0; i < IKMGKOJJKJI.Count && !(IKMGKOJJKJI.get_Item(i).Time > LMPKNNDBFFF); i++)
		{
		}
		if (i == 0)
		{
			LGLBFCFHPCH(0);
			return;
		}
		if (i >= IKMGKOJJKJI.Count)
		{
			LGLBFCFHPCH(IKMGKOJJKJI.Count - 1);
			return;
		}
		KeyFrame keyFrame = IKMGKOJJKJI.get_Item(i - 1);
		KeyFrame keyFrame2 = IKMGKOJJKJI.get_Item(i);
		float t = (LMPKNNDBFFF - keyFrame.Time) / (keyFrame2.Time - keyFrame.Time);
		ENBNHEDGDKJ.intensity.value = Vector3.Lerp(keyFrame.RollBackIntensity, keyFrame2.RollBackIntensity, t);
		ENBNHEDGDKJ.textureTiling.value = Vector4.Lerp(keyFrame.TextureTilling, keyFrame2.TextureTilling, t);
		ENBNHEDGDKJ.texturePanner.value = Vector2.Lerp(keyFrame.TexturePanner, keyFrame2.TexturePanner, t);
		EPKGGJHBHFK.saturation.value = Mathf.Lerp(keyFrame.Saturation, keyFrame2.Saturation, t);
	}

	public void GCOIBHGFMOC()
	{
		if (ENBCMOKCOJI != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(ENBCMOKCOJI);
		}
	}

	public void Update()
	{
		if (JHAPPEPODDK < m_Duration)
		{
			JHAPPEPODDK += Time.deltaTime;
			INKIBAGGHGI(JHAPPEPODDK);
		}
		else if (!m_IsFadeIn)
		{
			ABDJHMBFMBN(IMBDBDFDNLH: false);
		}
	}

	private void LGLBFCFHPCH(int JFDBEBMJNEE)
	{
		KeyFrame keyFrame = IKMGKOJJKJI.get_Item(JFDBEBMJNEE);
		ENBNHEDGDKJ.intensity.value = keyFrame.RollBackIntensity;
		ENBNHEDGDKJ.textureTiling.value = keyFrame.TextureTilling;
		ENBNHEDGDKJ.texturePanner.value = keyFrame.TexturePanner;
		EPKGGJHBHFK.saturation.value = keyFrame.Saturation;
	}

	public void MCMIMJFODLM()
	{
		if (ENBNHEDGDKJ != null)
		{
			ENBNHEDGDKJ.active = false;
		}
		if (EPKGGJHBHFK != null)
		{
			EPKGGJHBHFK.active = false;
		}
		if (FBDCLOPBGHI != null)
		{
			FBDCLOPBGHI.active = false;
		}
		ABDJHMBFMBN(IMBDBDFDNLH: false);
		Debug.LogError($"淡出超时 {JHAPPEPODDK} {m_Duration} {enabled} {gameObject.activeInHierarchy}");
	}

	public bool PADJHECFOCO(bool MCHCBNJDIDL)
	{
		IKMGKOJJKJI = (MCHCBNJDIDL ? FadeIn : FadeOut);
		if (IKMGKOJJKJI.Count < 2)
		{
			Debug.LogError("帧数据至少要有两帧，否则无法播放！");
			return false;
		}
		for (int i = 1; i < IKMGKOJJKJI.Count; i++)
		{
			if (IKMGKOJJKJI.get_Item(i).Time < IKMGKOJJKJI.get_Item(i - 1).Time)
			{
				Debug.LogError($"{i - 1}帧的时间比{i}帧的时间大！");
				return false;
			}
		}
		m_IsFadeIn = MCHCBNJDIDL;
		m_Duration = IKMGKOJJKJI.get_Item(IKMGKOJJKJI.Count - 1).Time;
		if (GameObject.Find("_PostEffect") == null)
		{
			Debug.LogError("切换场景找不到posteffect");
			return false;
		}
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
		LGLBFCFHPCH(0);
		FBDCLOPBGHI.type.value = FilmGrainLookup.Medium5;
		FBDCLOPBGHI.intensity.value = OLHNAAKPINH;
		FBDCLOPBGHI.response.value = NADBPNNCNHJ;
		JHAPPEPODDK = 0f;
		ABDJHMBFMBN(IMBDBDFDNLH: true);
		return true;
	}

	private void ABDJHMBFMBN(bool IMBDBDFDNLH)
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ != -56)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ != /*Error near IL_0008: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void OnDestroy()
	{
		GCOIBHGFMOC();
	}
}
