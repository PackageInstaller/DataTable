using System.Collections.Generic;
using Cinemachine;
using UnityEngine;
using UnityEngine.Events;

public class CmBlendFinishedNotifier : MonoBehaviour
{
	public class MDKHDNMLILA : UnityEvent<CinemachineVirtualCameraBase>
	{
	}

	public class HONFELDBJOM
	{
		public float HKBKMKOIBMD;

		public bool ECACABAAFDJ;

		public MDKHDNMLILA OJNNEKBDJHE;

		public HONFELDBJOM()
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

	private CinemachineVirtualCameraBase KCAEHDLPEEN;

	[HideInInspector]
	public MDKHDNMLILA OnBlendFinished;

	[HideInInspector]
	public MDKHDNMLILA OnCameraActiveWithoutBlendingCallback;

	private List<HONFELDBJOM> MNDIJAOABIG;

	private bool DEIKAKFMMFC;

	private void CNFLMKLFDIK(bool LMDGLHICIBA)
	{
		CinemachineVirtualCamera cinemachineVirtualCamera = KCAEHDLPEEN as CinemachineVirtualCamera;
		if (cinemachineVirtualCamera != null)
		{
			cinemachineVirtualCamera.m_Transitions.m_OnCameraLive.RemoveListener(CHCMJHKPCEJ);
			if (LMDGLHICIBA)
			{
				cinemachineVirtualCamera.m_Transitions.m_OnCameraLive.AddListener(CHCMJHKPCEJ);
			}
		}
		CinemachineFreeLook cinemachineFreeLook = KCAEHDLPEEN as CinemachineFreeLook;
		if (cinemachineFreeLook != null)
		{
			cinemachineFreeLook.m_Transitions.m_OnCameraLive.RemoveListener(CHCMJHKPCEJ);
			if (LMDGLHICIBA)
			{
				cinemachineFreeLook.m_Transitions.m_OnCameraLive.AddListener(CHCMJHKPCEJ);
			}
		}
	}

	private void Awake()
	{
		if (OnBlendFinished == null)
		{
			OnBlendFinished = new MDKHDNMLILA();
		}
		if (OnCameraActiveWithoutBlendingCallback == null)
		{
			OnCameraActiveWithoutBlendingCallback = new MDKHDNMLILA();
		}
		MNDIJAOABIG = new List<HONFELDBJOM>();
	}

	public CmBlendFinishedNotifier()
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

	public void BMODFDIGDGE(float HKBKMKOIBMD, UnityAction<CinemachineVirtualCameraBase> JJKNCOLEFOO)
	{
		List<HONFELDBJOM> mNDIJAOABIG = MNDIJAOABIG;
		if (mNDIJAOABIG != null && mNDIJAOABIG.Count > 0)
		{
			foreach (HONFELDBJOM item in MNDIJAOABIG)
			{
				if (Mathf.Approximately(item.HKBKMKOIBMD, HKBKMKOIBMD))
				{
					item.OJNNEKBDJHE.AddListener(JJKNCOLEFOO);
					return;
				}
			}
		}
		MDKHDNMLILA mDKHDNMLILA = new MDKHDNMLILA();
		mDKHDNMLILA.AddListener(JJKNCOLEFOO);
		MNDIJAOABIG.Add(new HONFELDBJOM
		{
			HKBKMKOIBMD = HKBKMKOIBMD,
			ECACABAAFDJ = false,
			OJNNEKBDJHE = mDKHDNMLILA
		});
	}

	private void GDNPFAOOHIA(bool IMBDBDFDNLH)
	{
		List<HONFELDBJOM> mNDIJAOABIG = MNDIJAOABIG;
		if (mNDIJAOABIG == null || mNDIJAOABIG.Count <= 0)
		{
			return;
		}
		foreach (HONFELDBJOM item in MNDIJAOABIG)
		{
			item.ECACABAAFDJ = IMBDBDFDNLH;
		}
	}

	private void Start()
	{
		KCAEHDLPEEN = GetComponent<CinemachineVirtualCameraBase>();
		CNFLMKLFDIK(LMDGLHICIBA: true);
	}

	public void OOLMIDHIHAH(float HKBKMKOIBMD, UnityAction<CinemachineVirtualCameraBase> JJKNCOLEFOO)
	{
		List<HONFELDBJOM> mNDIJAOABIG = MNDIJAOABIG;
		if (mNDIJAOABIG == null || mNDIJAOABIG.Count <= 0)
		{
			return;
		}
		foreach (HONFELDBJOM item in MNDIJAOABIG)
		{
			if (Mathf.Approximately(item.HKBKMKOIBMD, HKBKMKOIBMD))
			{
				item.OJNNEKBDJHE.RemoveListener(JJKNCOLEFOO);
				break;
			}
		}
	}

	private void CHCMJHKPCEJ(ICinemachineCamera NPANPFBENJG, ICinemachineCamera AEMOAKPPHFC)
	{
		enabled = true;
		DEIKAKFMMFC = true;
	}

	private void Update()
	{
		CinemachineBrain cinemachineBrain = CinemachineCore.Instance.FindPotentialTargetBrain(KCAEHDLPEEN);
		if (cinemachineBrain == null)
		{
			enabled = false;
		}
		else if (cinemachineBrain.IsBlending)
		{
			if (cinemachineBrain.IsLive(KCAEHDLPEEN))
			{
				List<HONFELDBJOM> mNDIJAOABIG = MNDIJAOABIG;
				if (mNDIJAOABIG != null && mNDIJAOABIG.Count > 0)
				{
					float blendWeight = cinemachineBrain.ActiveBlend.BlendWeight;
					foreach (HONFELDBJOM item in MNDIJAOABIG)
					{
						if (!item.ECACABAAFDJ && blendWeight >= item.HKBKMKOIBMD)
						{
							item.OJNNEKBDJHE?.Invoke(KCAEHDLPEEN);
							item.ECACABAAFDJ = true;
							break;
						}
					}
				}
			}
		}
		else if (!cinemachineBrain.IsBlending)
		{
			if (cinemachineBrain.IsLive(KCAEHDLPEEN))
			{
				if (DEIKAKFMMFC)
				{
					OnCameraActiveWithoutBlendingCallback.Invoke(KCAEHDLPEEN);
				}
				else
				{
					OnBlendFinished.Invoke(KCAEHDLPEEN);
				}
			}
			enabled = false;
			GDNPFAOOHIA(IMBDBDFDNLH: false);
		}
		else if (!cinemachineBrain.IsLive(KCAEHDLPEEN))
		{
			enabled = false;
			GDNPFAOOHIA(IMBDBDFDNLH: false);
		}
		DEIKAKFMMFC = false;
	}
}
