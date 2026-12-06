using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using VolumetricFogAndMist2;

[ExecuteAlways]
public class DepthAutoScanOnSceneLoaded : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class GDKDBOPPHIJ : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DepthAutoScanOnSceneLoaded _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xCE*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xCE*/;
			}
		}

		[DebuggerHidden]
		public GDKDBOPPHIJ(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			DepthAutoScanOnSceneLoaded depthAutoScanOnSceneLoaded = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(depthAutoScanOnSceneLoaded.wait_sec);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if (Application.isPlaying)
				{
					depthAutoScanOnSceneLoaded.KIDNDHBKOJA();
				}
				depthAutoScanOnSceneLoaded.EKNCKNFFPGN();
				return false;
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	public DepthScanManager depthScanManager;

	public int scanCount = 1;

	public float wait_sec = 2f;

	public float maxScanDistance = 60f;

	public float scanPeriod = 5f;

	[Header("SetFogVolume")]
	public VolumetricFog volumetricFog;

	public float delayStart = 1f;

	private float DLJJFIIBKMJ;

	[Header("SetEffect")]
	public List<GameObject> disableEffects;

	private bool MKHLKNBDJPP;

	private float DJNIHCBLPGJ;

	private float PCJFIDJKDPK;

	private bool EGGGNMEIJFN;

	public void EKNCKNFFPGN()
	{
		if (depthScanManager.isEnabled)
		{
			MKHLKNBDJPP = true;
			CGBMGEDJEOK.GIHGGCIHBLK(1010040);
			depthScanManager.SetAutoScanParam(autoScan: true, maxScanDistance, scanPeriod);
		}
	}

	private void NAGKPHLMBEG()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(101211u, null);
	}

	private void CKFNHCLHGPO(DNJBEJGCEKM DKMPBDOFJNA)
	{
		if (Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB.CBJELKJFKKC != 0)
		{
			float.TryParse(DKMPBDOFJNA.PGLIFEADPLM.ToString(), out wait_sec);
			depthScanManager.isEnabled = true;
			LPGHBBNLIFA();
			StartCoroutine(EEDKPGOAHOC());
		}
		else
		{
			depthScanManager.isEnabled = false;
		}
	}

	private void Start()
	{
		Singleton<MessageSystemEx>.Instance.AddListener(101210u, CKFNHCLHGPO);
	}

	private void Update()
	{
		if (!depthScanManager.isEnabled || !MKHLKNBDJPP)
		{
			return;
		}
		DJNIHCBLPGJ += Time.deltaTime;
		if (volumetricFog != null && DJNIHCBLPGJ > delayStart)
		{
			volumetricFog.profile.albedo.a = Mathf.Lerp(0f, DLJJFIIBKMJ, Mathf.Clamp01((DJNIHCBLPGJ - delayStart) / (PCJFIDJKDPK - delayStart)));
		}
		if (disableEffects != null && disableEffects.Count > 0 && DJNIHCBLPGJ >= PCJFIDJKDPK)
		{
			foreach (GameObject disableEffect in disableEffects)
			{
				if (disableEffect != null)
				{
					disableEffect.SetActive(value: true);
				}
			}
		}
		if (DJNIHCBLPGJ >= PCJFIDJKDPK)
		{
			MKHLKNBDJPP = false;
			NAGKPHLMBEG();
		}
	}

	private void KIDNDHBKOJA()
	{
		HNOIJIAPLAD hNOIJIAPLAD = Singleton<OGNDAJIEOHA>.Instance.PLIAKPIMEOB;
		if (!string.IsNullOrEmpty(hNOIJIAPLAD.KJJNKJAAKIB))
		{
			Vector3 scanStartPos = hNOIJIAPLAD.KJJNKJAAKIB.DABFGEAIMIC();
			depthScanManager.scanStartPos = scanStartPos;
		}
		else if (!string.IsNullOrEmpty(hNOIJIAPLAD.NMKKMNKICBD))
		{
			Vector3[] array = hNOIJIAPLAD.NMKKMNKICBD.KPDMECPHHBE();
			depthScanManager.scanStartPos = array[0];
		}
	}

	private void OnDestroy()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(101210u, CKFNHCLHGPO);
	}

	private void LPGHBBNLIFA()
	{
		depthScanManager.autoScan = false;
		depthScanManager.distance = 0.001f;
		depthScanManager.autoScanCount = scanCount;
		depthScanManager.StopAutoScanAfterNextScan();
		DJNIHCBLPGJ = 0f;
		PCJFIDJKDPK = depthScanManager.scanPeriod * (float)scanCount;
		if (volumetricFog != null)
		{
			DLJJFIIBKMJ = volumetricFog.profile.albedo.a;
			volumetricFog.profile.albedo.a = 0f;
		}
		if (disableEffects == null || disableEffects.Count <= 0)
		{
			return;
		}
		foreach (GameObject disableEffect in disableEffects)
		{
			if (disableEffect != null)
			{
				disableEffect.SetActive(value: false);
			}
		}
	}

	private void ODCNFLOPNOL()
	{
		depthScanManager.isEnabled = true;
		MKHLKNBDJPP = true;
		LPGHBBNLIFA();
		StartCoroutine(EEDKPGOAHOC());
	}

	[IteratorStateMachine(typeof(GDKDBOPPHIJ))]
	private IEnumerator EEDKPGOAHOC()
	{
		//yield-return decompiler failed: Could not find currentField
		return new GDKDBOPPHIJ(0)
		{
			_003C_003E4__this = this
		};
	}
}
