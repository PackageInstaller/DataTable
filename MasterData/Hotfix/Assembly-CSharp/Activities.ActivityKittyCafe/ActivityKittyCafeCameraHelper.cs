using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Activities.ActivityKittyCafe;

public class ActivityKittyCafeCameraHelper : MonoBehaviour
{
	public Transform CameraZoneA;

	public Transform CameraZoneB;

	public Transform FollowTarget;

	public Transform Player;

	public Transform VirtualCamera;

	public Transform MainCamera;

	private Camera MBFOFJLHKDD;

	public Transform MainCameraCatch;

	private Camera BLAKHPEHEMA;

	public Transform MainCameraStaff;

	private Camera EPKDFNKJIJG;

	public Transform GaussianCamera;

	private Camera IADFDFAHELG;

	public Transform GaussianBoxVolume;

	public Transform StaffCameraPool;

	private Tweener AOPOCBMPFOA;

	private Tweener BMAPKNNKGJI;

	private uint HEMADAEEHBO;

	public void BKNOIINGGHK(uint HLHOLIBMOEN)
	{
		if (AOPOCBMPFOA != null)
		{
			UITweenManager.KIGGLBFMIML(AOPOCBMPFOA);
			AOPOCBMPFOA = null;
		}
		if (BMAPKNNKGJI != null)
		{
			UITweenManager.KIGGLBFMIML(BMAPKNNKGJI);
			BMAPKNNKGJI = null;
		}
		if (MBFOFJLHKDD == null)
		{
			MBFOFJLHKDD = MainCamera.GetComponent<Camera>();
		}
		VirtualCamera.KJKHOEOBEPE(HLHOLIBMOEN == 0);
		if (HLHOLIBMOEN == 1)
		{
			AOPOCBMPFOA = MainCamera.transform.DOMove((MainCamera.transform.position + MainCameraCatch.transform.position) * 0.5f, 0.2f);
			BMAPKNNKGJI = MBFOFJLHKDD.DOOrthoSize(3f, 0.2f);
		}
		if (HLHOLIBMOEN == 2)
		{
			AOPOCBMPFOA = MainCamera.transform.DOMove((MainCamera.transform.position + MainCameraStaff.transform.position) * 0.5f, 0.2f);
			BMAPKNNKGJI = MBFOFJLHKDD.DOOrthoSize(3f, 0.2f);
		}
	}

	public void BOENPBDPBGH()
	{
		if (IADFDFAHELG == null)
		{
			IADFDFAHELG = GaussianCamera.GetComponent<Camera>();
		}
		UniversalAdditionalCameraData universalAdditionalCameraData = MBFOFJLHKDD.GetUniversalAdditionalCameraData();
		universalAdditionalCameraData.renderPostProcessing = false;
		universalAdditionalCameraData.cameraStack.Remove(IADFDFAHELG);
		Volume component = GaussianBoxVolume.GetComponent<Volume>();
		if (component.profile.TryGet<SceneGaussianBlur>(out var component2))
		{
			component2.active = false;
		}
		if (component.profile.TryGet<TemporalAntiAliasing>(out var component3))
		{
			component3.active = true;
			component3.active = false;
		}
	}

	public ActivityKittyCafeCameraHelper()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void Update()
	{
		KHMBJKCGIIJ();
	}

	public void ABCOMEGCLHL(Vector3 DPAELDAPDIF)
	{
		FollowTarget.position = OMCOFIADJCB(DPAELDAPDIF);
	}

	public void NGILBLHOMDN(uint LDEJDLLMDDE)
	{
		if (AOPOCBMPFOA != null)
		{
			UITweenManager.KIGGLBFMIML(AOPOCBMPFOA);
			AOPOCBMPFOA = null;
		}
		if (BMAPKNNKGJI != null)
		{
			UITweenManager.KIGGLBFMIML(BMAPKNNKGJI);
			BMAPKNNKGJI = null;
		}
		if (MBFOFJLHKDD == null)
		{
			MBFOFJLHKDD = MainCamera.GetComponent<Camera>();
		}
		VirtualCamera.KJKHOEOBEPE(LDEJDLLMDDE == 0);
		Transform transform = StaffCameraPool.transform.Find($"Camera_{LDEJDLLMDDE}");
		if (transform != null)
		{
			MainCamera.transform.position = transform.transform.position;
			Camera component = transform.GetComponent<Camera>();
			MBFOFJLHKDD.orthographicSize = component.orthographicSize;
		}
	}

	private Vector3 OMCOFIADJCB(Vector3 HGPJDIAPPIH)
	{
		Vector3 result = new Vector3
		{
			z = HGPJDIAPPIH.z
		};
		if (HGPJDIAPPIH.x > CameraZoneA.position.x && HGPJDIAPPIH.x < CameraZoneB.position.x)
		{
			result.x = HGPJDIAPPIH.x;
		}
		else if (HGPJDIAPPIH.x < CameraZoneA.position.x)
		{
			result.x = CameraZoneA.position.x;
		}
		else if (HGPJDIAPPIH.x > CameraZoneB.position.x)
		{
			result.x = CameraZoneB.position.x;
		}
		if (HGPJDIAPPIH.y > CameraZoneA.position.y && HGPJDIAPPIH.y < CameraZoneB.position.y)
		{
			result.y = HGPJDIAPPIH.y;
		}
		else if (HGPJDIAPPIH.y < CameraZoneA.position.y)
		{
			result.y = CameraZoneA.position.y;
		}
		else if (HGPJDIAPPIH.y > CameraZoneB.position.y)
		{
			result.y = CameraZoneB.position.y;
		}
		return result;
	}

	public void JEDMLNAMCIJ(uint HLHOLIBMOEN)
	{
		if (AOPOCBMPFOA != null)
		{
			UITweenManager.KIGGLBFMIML(AOPOCBMPFOA);
			AOPOCBMPFOA = null;
		}
		if (BMAPKNNKGJI != null)
		{
			UITweenManager.KIGGLBFMIML(BMAPKNNKGJI);
			BMAPKNNKGJI = null;
		}
		if (MBFOFJLHKDD == null)
		{
			MBFOFJLHKDD = MainCamera.GetComponent<Camera>();
		}
		VirtualCamera.KJKHOEOBEPE(HLHOLIBMOEN == 0);
		if (HLHOLIBMOEN == 1)
		{
			MainCamera.transform.position = MainCameraCatch.transform.position;
			if (BLAKHPEHEMA == null)
			{
				BLAKHPEHEMA = MainCameraCatch.GetComponent<Camera>();
			}
			MBFOFJLHKDD.orthographicSize = BLAKHPEHEMA.orthographicSize;
		}
		if (HLHOLIBMOEN == 2)
		{
			MainCamera.transform.position = MainCameraStaff.transform.position;
			if (EPKDFNKJIJG == null)
			{
				EPKDFNKJIJG = MainCameraStaff.GetComponent<Camera>();
			}
			MBFOFJLHKDD.orthographicSize = EPKDFNKJIJG.orthographicSize;
		}
	}

	private void KHMBJKCGIIJ()
	{
		if (!(null == Player))
		{
			FollowTarget.position = OMCOFIADJCB(Player.position);
		}
	}

	public void ELDHDNJLIIJ()
	{
		if (IADFDFAHELG == null)
		{
			IADFDFAHELG = GaussianCamera.GetComponent<Camera>();
		}
		UniversalAdditionalCameraData universalAdditionalCameraData = MBFOFJLHKDD.GetUniversalAdditionalCameraData();
		universalAdditionalCameraData.renderPostProcessing = true;
		universalAdditionalCameraData.cameraStack.Add(IADFDFAHELG);
		GaussianCamera.transform.position = MainCameraCatch.transform.position;
		GaussianCamera.transform.rotation = MainCameraCatch.transform.rotation;
		GaussianCamera.transform.localScale = MainCameraCatch.transform.localScale;
		IADFDFAHELG.orthographicSize = BLAKHPEHEMA.orthographicSize;
		IADFDFAHELG.farClipPlane = BLAKHPEHEMA.farClipPlane;
		IADFDFAHELG.nearClipPlane = BLAKHPEHEMA.nearClipPlane;
		GaussianCamera.KJKHOEOBEPE(JLDANEKNAAH: true);
		Volume component = GaussianBoxVolume.GetComponent<Volume>();
		if (component.profile.TryGet<SceneGaussianBlur>(out var component2))
		{
			component2.active = true;
		}
		if (component.profile.TryGet<TemporalAntiAliasing>(out var component3))
		{
			component3.active = true;
			component3.active = false;
		}
	}

	public void IDIAJGIPMHK(uint OLAIBIPHDHA)
	{
		HEMADAEEHBO = OLAIBIPHDHA;
	}

	public void ELOIOHGEOKB(Transform FOKCCMBPPMC)
	{
		Player = FOKCCMBPPMC;
	}

	public void FDMGALLDAMM(uint LDEJDLLMDDE)
	{
		if (AOPOCBMPFOA != null)
		{
			UITweenManager.KIGGLBFMIML(AOPOCBMPFOA);
			AOPOCBMPFOA = null;
		}
		if (BMAPKNNKGJI != null)
		{
			UITweenManager.KIGGLBFMIML(BMAPKNNKGJI);
			BMAPKNNKGJI = null;
		}
		if (MBFOFJLHKDD == null)
		{
			MBFOFJLHKDD = MainCamera.GetComponent<Camera>();
		}
		VirtualCamera.KJKHOEOBEPE(LDEJDLLMDDE == 0);
		Transform transform = StaffCameraPool.transform.Find($"Camera_{LDEJDLLMDDE}");
		if (transform != null)
		{
			AOPOCBMPFOA = MainCamera.transform.DOMove((MainCamera.transform.position + transform.transform.position) * 0.5f, 0.2f);
			BMAPKNNKGJI = MBFOFJLHKDD.DOOrthoSize(3f, 0.2f);
		}
	}

	public void ABCOMEGCLHL(FFMJLJNIILJ NMCNHPIBGGB)
	{
		FollowTarget.position = OMCOFIADJCB(new Vector3((float)NMCNHPIBGGB.LKGKGNMHHPP, CameraZoneA.position.y, (float)NMCNHPIBGGB.PLIKBAKOILJ));
	}
}
