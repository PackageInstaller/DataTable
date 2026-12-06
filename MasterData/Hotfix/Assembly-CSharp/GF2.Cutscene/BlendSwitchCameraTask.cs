using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.Timeline;

namespace GF2.Cutscene;

[CustomStyle("BlendSwitchCamera")]
[HideInMenu]
[JDLGJJPAOKN(typeof(CameraTrack))]
public class BlendSwitchCameraTask : CameraTaskBase
{
	[CompilerGenerated]
	private sealed class FELCBGCMGOG
	{
		public BlendSwitchCameraTask _003C_003E4__this;

		public CinemachineVirtualCamera currentVCam;

		public CinemachineVirtualCamera targetVCam;

		public FELCBGCMGOG()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}

		internal void LOIFCEFOFGI()
		{
			_003C_003E4__this.INOGIFAFHDI(currentVCam, targetVCam);
		}
	}

	public float BlendTime = 2f;

	private GameObject fadeInQuadGo;

	private void OnDestroy()
	{
		if ((bool)fadeInQuadGo)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(fadeInQuadGo);
		}
	}

	private void INOGIFAFHDI(CinemachineVirtualCamera JOCLPKEJGPM, CinemachineVirtualCamera IEELGIJIDAL)
	{
		if ((bool)JOCLPKEJGPM)
		{
			JOCLPKEJGPM.Priority = 5;
		}
		if ((bool)IEELGIJIDAL)
		{
			IEELGIJIDAL.Priority = 10;
		}
	}

	private bool EBJCFAHOMLC()
	{
		if (DevicesGrading.GEHDGIPELJC == DevicesGrading.GLLLEKDMIHA.Low)
		{
			return true;
		}
		return SystemInfo.systemMemorySize <= 3072;
	}

	public override void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL)
	{
		FELCBGCMGOG CS_0024_003C_003E8__locals12 = new FELCBGCMGOG();
		CS_0024_003C_003E8__locals12._003C_003E4__this = this;
		ELBEKOLBICK eLBEKOLBICK = BJNGHCLFJAL.IOAAOGIPKPH();
		if (eLBEKOLBICK == null)
		{
			IsCompleted = true;
			return;
		}
		ELBEKOLBICK eLBEKOLBICK2 = BJNGHCLFJAL.NMNEBPADMPP(((CameraTrack)parent).id);
		if (eLBEKOLBICK2 == null)
		{
			IsCompleted = true;
			return;
		}
		if (eLBEKOLBICK == eLBEKOLBICK2)
		{
			IsCompleted = true;
			return;
		}
		CS_0024_003C_003E8__locals12.currentVCam = eLBEKOLBICK.BDBNOABOLEK;
		CS_0024_003C_003E8__locals12.targetVCam = eLBEKOLBICK2.BDBNOABOLEK;
		if (EBJCFAHOMLC() || BlendTime <= 0.01f)
		{
			INOGIFAFHDI(CS_0024_003C_003E8__locals12.currentVCam, CS_0024_003C_003E8__locals12.targetVCam);
			IsCompleted = true;
			return;
		}
		fadeInQuadGo = Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD("Assets/ArtsResource/CommonRes/ScreenshotFadeIn/FadeInQuad.prefab");
		if (!fadeInQuadGo)
		{
			INOGIFAFHDI(CS_0024_003C_003E8__locals12.currentVCam, CS_0024_003C_003E8__locals12.targetVCam);
			IsCompleted = true;
			return;
		}
		ScreenshotFadeIn component = fadeInQuadGo.GetComponent<ScreenshotFadeIn>();
		if (!component)
		{
			INOGIFAFHDI(CS_0024_003C_003E8__locals12.currentVCam, CS_0024_003C_003E8__locals12.targetVCam);
			IsCompleted = true;
			return;
		}
		component.DKLKACPLFGJ(() =>
		{
			CS_0024_003C_003E8__locals12._003C_003E4__this.INOGIFAFHDI(CS_0024_003C_003E8__locals12.currentVCam, CS_0024_003C_003E8__locals12.targetVCam);
		});
		component.fadeDuration = BlendTime;
		component.targetCamera = NKKIJGDCLGA.NKAPEHMHMDB;
		component.enabled = false;
		component.enabled = true;
		IsCompleted = true;
	}
}
