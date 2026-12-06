using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using UniRx;
using UnityEngine;

namespace UI._3DModel.CollectionRoom;

public class CollectionRoomCameraManager : MonoBehaviour
{
	public enum DIBHNAIIHHF
	{
		None,
		Preview,
		Edit
	}

	[CompilerGenerated]
	private sealed class MBHCMEIFKKC
	{
		public Action callback;

		public MBHCMEIFKKC()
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

		internal void FNBDBMNGILG(long l)
		{
			callback?.Invoke();
		}
	}

	private Camera IGDNDKGPKKB;

	private Transform AGIMNELEGPO;

	private Transform HILLNBABAFL;

	private CinemachineBrain EDNIOEBILJJ;

	private IDisposable HAMFFFBPFCC;

	private Dictionary<DIBHNAIIHHF, float> HLIFNNCHPCE;

	private HandmadeHandTouchController CMOAOHJLNBM;

	[SerializeField]
	public GameObject HandmadeCanvas;

	private Transform PPMGIDKNKOD;

	public Transform HandmadeRotateRoot;

	public Transform TransformerRoot;

	public Dictionary<NKINECPCMLK.FDDFPLKCBAM, Transform> Lights;

	private GameObject MKNEBOECPAG
	{
		get
		{
			//IL_0002: Invalid comparison between Unknown and I8
			if ((long)/*Error near IL_0007: Stack underflow*/ == 3L)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0007: Unknown opcode: 0xED*/;
		}
	}

	public CinemachineBrain GAAENHHMOFJ => EDNIOEBILJJ;

	public HandmadeHandTouchController KAAHDJLDEID => CMOAOHJLNBM;

	public void KBPNLPGNDNK(bool IDJOLHPECMD)
	{
		if (!(null == HandmadeCanvas))
		{
			HandmadeCanvas.KJKHOEOBEPE(IDJOLHPECMD);
		}
	}

	public void JLKCLNKNGPK(GameObject GCMJDPMOHGA)
	{
		if (null == GCMJDPMOHGA)
		{
			return;
		}
		if (null == AGIMNELEGPO)
		{
			AGIMNELEGPO = MKNEBOECPAG.transform.Find("_Environment/CameraPos/CameraVMCameraPreview");
		}
		if (null == HILLNBABAFL)
		{
			HILLNBABAFL = MKNEBOECPAG.transform.Find("_Environment/CameraPos/CameraVMCameraEdit");
		}
		if (null == IGDNDKGPKKB)
		{
			Transform transform = MKNEBOECPAG.transform.Find("_Environment/Camera");
			if (null != transform)
			{
				IGDNDKGPKKB = transform.GetComponent<Camera>();
				EDNIOEBILJJ = IGDNDKGPKKB.GetComponent<CinemachineBrain>();
			}
		}
		Camera iGDNDKGPKKB = IGDNDKGPKKB;
		if ((object)iGDNDKGPKKB != null)
		{
			iGDNDKGPKKB.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		CMCBLDNLGIB();
		GMFABIPOFAP();
	}

	public void PKMCADKMLAF(DIBHNAIIHHF CACHKLOOJCP, Action JJKNCOLEFOO = null, float PHLIBECGKMO = 0f)
	{
		MBHCMEIFKKC CS_0024_003C_003E8__locals3 = new MBHCMEIFKKC();
		CS_0024_003C_003E8__locals3.callback = JJKNCOLEFOO;
		AGIMNELEGPO.KJKHOEOBEPE(CACHKLOOJCP == DIBHNAIIHHF.Preview);
		HILLNBABAFL.KJKHOEOBEPE(CACHKLOOJCP == DIBHNAIIHHF.Edit);
		IGDNDKGPKKB.KJKHOEOBEPE(JLDANEKNAAH: true);
		HAMFFFBPFCC?.Dispose();
		if (CS_0024_003C_003E8__locals3.callback != null)
		{
			HLIFNNCHPCE.TryGetValue(CACHKLOOJCP, out var value);
			PHLIBECGKMO += value;
			HAMFFFBPFCC = Observable.Timer(TimeSpan.FromSeconds(PHLIBECGKMO)).Subscribe((long l) =>
			{
				CS_0024_003C_003E8__locals3.callback?.Invoke();
			}).AddTo(gameObject);
		}
	}

	private void GMFABIPOFAP()
	{
		if (!(null == HandmadeCanvas))
		{
			CMOAOHJLNBM = HandmadeCanvas.GGIKAPJFCNL<HandmadeHandTouchController>();
			HandmadeRotateRoot = HandmadeCanvas.transform.Find("HandmadeRotateRoot");
			CMOAOHJLNBM.HKCCGJCMOGA(HandmadeRotateRoot);
			PPMGIDKNKOD = HandmadeCanvas.transform.Find("UICharacterCamera/3DCanvas/HandemadeDetailPanel/GrpLockIcon");
			HandmadeCanvas.transform.position = new Vector3(0f, 1000f, 0f);
			TransformerRoot = HandmadeCanvas.transform.Find("HandmadeRotateRoot/Transformer");
			if (Lights == null)
			{
				Lights = new Dictionary<NKINECPCMLK.FDDFPLKCBAM, Transform>();
				Lights.set_Item(NKINECPCMLK.FDDFPLKCBAM.Artifact, HandmadeCanvas.transform.Find("UICharacterCamera/_Light_Handmade"));
				Lights.set_Item(NKINECPCMLK.FDDFPLKCBAM.Trinket, HandmadeCanvas.transform.Find("UICharacterCamera/_Light_Ornament"));
			}
		}
	}

	private void CMCBLDNLGIB()
	{
		HLIFNNCHPCE = new Dictionary<DIBHNAIIHHF, float>();
		CinemachineBrain cinemachineBrain = MonoSingleton<CollectionRoomHelper>.IMEHFOJFKKB.CollectionRoomCameraManager.GAAENHHMOFJ;
		if (!(null == cinemachineBrain))
		{
			CinemachineBlenderSettings.CustomBlend[] customBlends = cinemachineBrain.m_CustomBlends.m_CustomBlends;
			float time = customBlends[0].m_Blend.m_Time;
			HLIFNNCHPCE.Add(DIBHNAIIHHF.Preview, time);
			float time2 = customBlends[1].m_Blend.m_Time;
			HLIFNNCHPCE.Add(DIBHNAIIHHF.Edit, time2);
		}
	}

	public CollectionRoomCameraManager()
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

	public void GNPGOFGBLLO(GameObject HGOCFOBEFMN)
	{
		HandmadeCanvas = HGOCFOBEFMN;
		GMFABIPOFAP();
	}

	public void HIMINJBGPJG(bool IDJOLHPECMD)
	{
		PPMGIDKNKOD.KJKHOEOBEPE(IDJOLHPECMD);
	}

	public Transform IJNDLEDCBNI(DIBHNAIIHHF CACHKLOOJCP)
	{
		return CACHKLOOJCP switch
		{
			DIBHNAIIHHF.None => null, 
			DIBHNAIIHHF.Preview => AGIMNELEGPO, 
			DIBHNAIIHHF.Edit => HILLNBABAFL, 
			_ => null, 
		};
	}
}
