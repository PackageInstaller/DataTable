using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using DG.Tweening;
using LogEngine;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;

public class OutGameCameraCtrl : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class GHICODKBJCC
	{
		public CameraBindingInfo cameraBinding;

		public OutGameCameraCtrl _003C_003E4__this;

		internal void FIGGPKOODDI(CinemachineVirtualCameraBase camera)
		{
			_003C_003E4__this.GBFKHNLCNMF(cameraBinding);
		}

		public GHICODKBJCC()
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
	}

	public CinemachineBrain brain;

	[CompilerGenerated]
	private string KBMBHNCKBAA__BackingField;

	public float baseCameraTransitionTime = 0.4f;

	[SerializeField]
	protected CameraBindingInfo[] virtualCameras;

	protected Dictionary<string, CameraBindingInfo> HMCKHALIJIA = new Dictionary<string, CameraBindingInfo>();

	protected Dictionary<string, Vector3> ENFLEJPIOCM = new Dictionary<string, Vector3>();

	protected Dictionary<string, Quaternion> CJIGCEHHNKC = new Dictionary<string, Quaternion>();

	protected Volume NGIIIJKBPKB;

	protected VolumeComponent HGFJMIICDKA;

	private Animator AOKOACHCGJN;

	protected ShaderLightSetting NCHKCAAKBGE;

	protected Dictionary<string, List<PDIKNMDFPGN>> MDLLNMGGAEP = new Dictionary<string, List<PDIKNMDFPGN>>();

	protected const int BLKHPMKHODF = 1020089;

	private bool FNNAPLFFGOG;

	public CinemachineVirtualCameraBase NKDLELLDLGG => BDDFHKIHCLP(MBFJIJAIOIO);

	public string MBFJIJAIOIO
	{
		[CompilerGenerated]
		get
		{
			return KBMBHNCKBAA__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			KBMBHNCKBAA__BackingField = value;
		}
	}

	public void IAAJOFIMDJB(string CMIJCFHPPEM, GameObject JKNJPNHNFMA, GameObject GEEIOAEFEIG, Action<PlayableDirector> KLDKCOCBDFC)
	{
		_ = JKNJPNHNFMA != null;
	}

	protected virtual void OnDestroy()
	{
	}

	protected virtual void Update()
	{
	}

	public void MMHCBBMPCON(Transform IEELGIJIDAL)
	{
		NKDLELLDLGG.LookAt = IEELGIJIDAL;
	}

	public virtual void NLKKMMILAPI(string KECBLMOMCBD)
	{
	}

	public CameraBindingInfo ICPAOEKANDO(string CNAGCKKPNEN)
	{
		CameraBindingInfo[] array = virtualCameras;
		foreach (CameraBindingInfo cameraBindingInfo in array)
		{
			if (cameraBindingInfo.CameraStand == CNAGCKKPNEN)
			{
				return cameraBindingInfo;
			}
		}
		return null;
	}

	public void ABEMMACPGNN(string CNAGCKKPNEN, Vector3 OPADFCOKLIM)
	{
		ENFLEJPIOCM.set_Item(CNAGCKKPNEN, OPADFCOKLIM);
	}

	public virtual CinemachineVirtualCameraBase BDDFHKIHCLP(string CNAGCKKPNEN)
	{
		if (HMCKHALIJIA.ContainsKey(CNAGCKKPNEN))
		{
			return HMCKHALIJIA.get_Item(CNAGCKKPNEN).VirtualCamera;
		}
		return null;
	}

	public virtual void IEAMDJBAIPA(string CNAGCKKPNEN, bool HPMKKJHLDFO = true)
	{
	}

	public void MJAMBMGAOEK(Transform IEELGIJIDAL)
	{
		NKDLELLDLGG.Follow = IEELGIJIDAL;
	}

	protected virtual void AFHACOJNLLE(string CNAGCKKPNEN)
	{
	}

	public Vector3 GBCBKJPJOMA(string CNAGCKKPNEN)
	{
		if (!ENFLEJPIOCM.ContainsKey(CNAGCKKPNEN))
		{
			return Vector3.zero;
		}
		return ENFLEJPIOCM.get_Item(CNAGCKKPNEN);
	}

	protected virtual void Awake()
	{
		CameraBindingInfo[] array = virtualCameras;
		for (int i = 0; i < array.Length; i++)
		{
			GHICODKBJCC CS_0024_003C_003E8__locals11 = new GHICODKBJCC();
			CS_0024_003C_003E8__locals11._003C_003E4__this = this;
			CS_0024_003C_003E8__locals11.cameraBinding = array[i];
			if (CS_0024_003C_003E8__locals11.cameraBinding == null)
			{
				LoggerHelper.Error("OutGameCameraCtrl Awake  virtualCameras element cameraBinding is null");
				continue;
			}
			if (null == CS_0024_003C_003E8__locals11.cameraBinding.VirtualCamera)
			{
				LoggerHelper.Error("OutGameCameraCtrl Awake  virtualCameras element cameraBinding.VirtualCamera is null");
				continue;
			}
			EGFEEDDDAKM(CS_0024_003C_003E8__locals11.cameraBinding.CameraStand, CS_0024_003C_003E8__locals11.cameraBinding.VirtualCamera.transform);
			CmBlendFinishedNotifier cmBlendFinishedNotifier = CS_0024_003C_003E8__locals11.cameraBinding.VirtualCamera.gameObject.AddComponent<CmBlendFinishedNotifier>();
			if (cmBlendFinishedNotifier != null && cmBlendFinishedNotifier.OnBlendFinished != null)
			{
				cmBlendFinishedNotifier.OnBlendFinished.AddListener((CinemachineVirtualCameraBase camera) =>
				{
					CS_0024_003C_003E8__locals11._003C_003E4__this.GBFKHNLCNMF(CS_0024_003C_003E8__locals11.cameraBinding);
				});
			}
			HMCKHALIJIA.Add(CS_0024_003C_003E8__locals11.cameraBinding.CameraStand, CS_0024_003C_003E8__locals11.cameraBinding);
		}
	}

	protected virtual void GBFKHNLCNMF(CameraBindingInfo CBJNHMPKKCN)
	{
		CBJNHMPKKCN.BPNKIHNBAED();
	}

	public Quaternion EHFIHEJFLIC(string CNAGCKKPNEN)
	{
		if (!CJIGCEHHNKC.ContainsKey(CNAGCKKPNEN))
		{
			return Quaternion.identity;
		}
		return CJIGCEHHNKC.get_Item(CNAGCKKPNEN);
	}

	private void EGFEEDDDAKM(string CNAGCKKPNEN, Transform EDHPDHPJKCE)
	{
		ENFLEJPIOCM.set_Item(CNAGCKKPNEN, EDHPDHPJKCE.position);
		CJIGCEHHNKC.set_Item(CNAGCKKPNEN, EDHPDHPJKCE.rotation);
	}

	public void DOHCDDKFPAP(string CNAGCKKPNEN, Transform IEELGIJIDAL)
	{
		CinemachineVirtualCameraBase cinemachineVirtualCameraBase = BDDFHKIHCLP(CNAGCKKPNEN);
		if (null != cinemachineVirtualCameraBase)
		{
			cinemachineVirtualCameraBase.Follow = IEELGIJIDAL;
		}
	}

	public virtual void NKJGKHAJDBN(bool IMBDBDFDNLH, string CNAGCKKPNEN)
	{
	}

	public virtual CameraBindingInfo NFIEMFKFBCH(string CNAGCKKPNEN)
	{
		if (HMCKHALIJIA.ContainsKey(CNAGCKKPNEN))
		{
			return HMCKHALIJIA.get_Item(CNAGCKKPNEN);
		}
		return null;
	}

	public void IKKALOLDCMJ(string CNAGCKKPNEN, Transform IEELGIJIDAL)
	{
		CinemachineVirtualCameraBase cinemachineVirtualCameraBase = BDDFHKIHCLP(CNAGCKKPNEN);
		if (null != cinemachineVirtualCameraBase)
		{
			cinemachineVirtualCameraBase.LookAt = IEELGIJIDAL;
		}
	}

	public virtual void PKMCADKMLAF(string CNAGCKKPNEN, bool HPMKKJHLDFO = true, bool DGDBIPPOGCN = true)
	{
		if (!HPMKKJHLDFO)
		{
			brain.enabled = false;
		}
		if (FNNAPLFFGOG || Singleton<KPAPOJAFCEN>.Instance.KJAILMABJBC)
		{
			baseCameraTransitionTime = 0.8f;
		}
		else
		{
			baseCameraTransitionTime = 0.4f;
		}
		FNNAPLFFGOG = Singleton<KPAPOJAFCEN>.Instance.KJAILMABJBC;
		string text = MBFJIJAIOIO;
		MBFJIJAIOIO = CNAGCKKPNEN;
		CameraBindingInfo[] array = virtualCameras;
		foreach (CameraBindingInfo cameraBindingInfo in array)
		{
			if (!cameraBindingInfo.alwaysOn)
			{
				if (string.IsNullOrEmpty(cameraBindingInfo.ResetStand))
				{
					cameraBindingInfo.VirtualCamera.gameObject.SetActive(CNAGCKKPNEN == cameraBindingInfo.CameraStand);
				}
				else
				{
					cameraBindingInfo.VirtualCamera.gameObject.SetActive(CNAGCKKPNEN == cameraBindingInfo.ResetStand);
				}
			}
		}
		NLKKMMILAPI(text);
		if (!HPMKKJHLDFO)
		{
			brain.enabled = true;
		}
		CinemachineVirtualCameraBase cinemachineVirtualCameraBase = BDDFHKIHCLP(CNAGCKKPNEN);
		if (cinemachineVirtualCameraBase != null)
		{
			Vector3 vector = ENFLEJPIOCM.get_Item(CNAGCKKPNEN);
			Quaternion rotation = CJIGCEHHNKC.get_Item(CNAGCKKPNEN);
			if ((text == CNAGCKKPNEN) & HPMKKJHLDFO)
			{
				cinemachineVirtualCameraBase.transform.DOMove(vector, baseCameraTransitionTime);
				cinemachineVirtualCameraBase.transform.DORotate(rotation.eulerAngles, baseCameraTransitionTime);
			}
			else
			{
				cinemachineVirtualCameraBase.transform.position = vector;
				cinemachineVirtualCameraBase.transform.rotation = rotation;
			}
		}
		array = virtualCameras;
		foreach (CameraBindingInfo cameraBindingInfo2 in array)
		{
			if (cameraBindingInfo2.VirtualCamera != null && cameraBindingInfo2.CameraStand != MBFJIJAIOIO && MBFJIJAIOIO == cameraBindingInfo2.ResetStand)
			{
				cameraBindingInfo2.VirtualCamera.transform.position = ENFLEJPIOCM.get_Item(cameraBindingInfo2.CameraStand);
				cameraBindingInfo2.VirtualCamera.transform.rotation = CJIGCEHHNKC.get_Item(cameraBindingInfo2.CameraStand);
			}
		}
		if (DGDBIPPOGCN)
		{
			IEAMDJBAIPA(CNAGCKKPNEN, HPMKKJHLDFO);
		}
		AFHACOJNLLE(CNAGCKKPNEN);
	}

	protected virtual void Start()
	{
	}

	protected virtual void IGAKDPHCJLF(string KECBLMOMCBD, string OOKJFHFDHEA)
	{
		if (MDLLNMGGAEP == null || !MDLLNMGGAEP.TryGetValue(KECBLMOMCBD, out var value))
		{
			return;
		}
		foreach (PDIKNMDFPGN item in value)
		{
			if (item.CNAGCKKPNEN == OOKJFHFDHEA)
			{
				CGBMGEDJEOK.HOJGFFBKCPA(item.CFOJAGIBLJB);
				break;
			}
		}
	}
}
