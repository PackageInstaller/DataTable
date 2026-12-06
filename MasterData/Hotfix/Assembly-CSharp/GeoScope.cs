using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Google.Protobuf.Collections;
using UnityEngine;

public class GeoScope : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class JKNNMPFGAIP : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GeoScope _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xF8*/;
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
				/*Error near IL_0002: Unknown opcode: 0xF8*/;
			}
		}

		[DebuggerHidden]
		public JKNNMPFGAIP(int _003C_003E1__state)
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
			GeoScope geoScope = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = new WaitForSeconds(geoScope.LDFDKFBCNIF);
				_003C_003E1__state = 1;
				return true;
			case 1:
			{
				_003C_003E1__state = -1;
				Vector3 localEulerAngles = geoScope.transform.localEulerAngles;
				Vector3 vector = localEulerAngles - new Vector3(Input.gyro.rotationRateUnbiased.x, Input.gyro.rotationRateUnbiased.y, 0f);
				float num2 = 1f;
				float num3 = 1f;
				if (localEulerAngles.x < 0f)
				{
					num2 = (geoScope.DPJECCDFNKA + localEulerAngles.x) / geoScope.DPJECCDFNKA;
				}
				else
				{
					num2 = ((!(localEulerAngles.x > 180f)) ? ((geoScope.NAOPJMFMMHD - localEulerAngles.x) / geoScope.NAOPJMFMMHD) : ((geoScope.DPJECCDFNKA + localEulerAngles.x - 360f) / geoScope.DPJECCDFNKA));
				}
				if (localEulerAngles.y < 0f)
				{
					num3 = (geoScope.PIELHFLPIFH + localEulerAngles.y) / geoScope.PIELHFLPIFH;
				}
				else
				{
					num3 = ((!(localEulerAngles.y > 180f)) ? ((geoScope.ELGHODLHBKK - localEulerAngles.y) / geoScope.ELGHODLHBKK) : ((geoScope.PIELHFLPIFH + localEulerAngles.y - 360f) / geoScope.PIELHFLPIFH));
				}
				num2 = Mathf.Clamp(num2, 0.1f, 0.5f);
				num3 = Mathf.Clamp(num3, 0.1f, 0.5f);
				float x = Mathf.LerpAngle(localEulerAngles.x, vector.x, geoScope.ACNFLFKMKEG * num2);
				float y = Mathf.LerpAngle(localEulerAngles.y, vector.y, geoScope.ACNFLFKMKEG * num3);
				geoScope.transform.localEulerAngles = new Vector3(x, y, 0f);
				float num4 = 0f;
				float num5 = 0f;
				num4 = ((!(geoScope.transform.localEulerAngles.x > 180f) || !(geoScope.transform.localEulerAngles.x < 360f)) ? Mathf.Clamp(geoScope.transform.localEulerAngles.x, -1f * geoScope.DPJECCDFNKA, geoScope.DPJECCDFNKA) : Mathf.Clamp(geoScope.transform.localEulerAngles.x, 360f - geoScope.DPJECCDFNKA, 360f));
				num5 = ((!(geoScope.transform.localEulerAngles.y > 180f) || !(geoScope.transform.localEulerAngles.y < 360f)) ? Mathf.Clamp(geoScope.transform.localEulerAngles.y, -1f * geoScope.PIELHFLPIFH, geoScope.PIELHFLPIFH) : Mathf.Clamp(geoScope.transform.localEulerAngles.y, 360f - geoScope.PIELHFLPIFH, 360f));
				geoScope.transform.localEulerAngles = new Vector3(num4, num5, 0f);
				return false;
			}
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

	public static bool bIsStopping;

	private bool DNGINKGODMO;

	private float ACNFLFKMKEG;

	private RepeatedField<int> DLGKCNPIMMD;

	private float LDFDKFBCNIF;

	private float NAOPJMFMMHD => (float)DLGKCNPIMMD[0] / 4f;

	private float DPJECCDFNKA => (float)DLGKCNPIMMD[1] / 4f;

	private float PIELHFLPIFH => (float)DLGKCNPIMMD[2] / 4f;

	private float ELGHODLHBKK => (float)DLGKCNPIMMD[3] / 4f;

	private void IAFDIEKFGKO()
	{
		if (transform.CompareTag("Player"))
		{
			ACNFLFKMKEG = (float)LKPKEOCIFAI.CAHFMCNKGKL.EJFBGEDGCBF / 50f;
			DLGKCNPIMMD = LKPKEOCIFAI.CAHFMCNKGKL.ALCJONMCPJI;
			LDFDKFBCNIF = (float)LKPKEOCIFAI.CAHFMCNKGKL.NDNFOMFGMPE / 1000f;
		}
		else
		{
			ACNFLFKMKEG = (float)LKPKEOCIFAI.CAHFMCNKGKL.OGNHPILGDOO / 50f;
			DLGKCNPIMMD = LKPKEOCIFAI.CAHFMCNKGKL.JNEIKJLCCIJ;
			LDFDKFBCNIF = (float)LKPKEOCIFAI.CAHFMCNKGKL.GDKELNGABFC / 1000f;
		}
	}

	private void Start()
	{
		Input.gyro.updateInterval = 0.05f;
		IAFDIEKFGKO();
	}

	public GeoScope()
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
		/*Error: Read out of bounds.*/;
	}

	private void HEAANPDPCCN(bool LKDOPCMKDKB)
	{
		Input.gyro.enabled = LKDOPCMKDKB;
		if (!LKDOPCMKDKB)
		{
			DNGINKGODMO = true;
			transform.localEulerAngles = Vector3.zero;
		}
		else
		{
			DNGINKGODMO = false;
		}
	}

	[IteratorStateMachine(typeof(JKNNMPFGAIP))]
	private IEnumerator MKPGLMFJBFD()
	{
		//yield-return decompiler failed: Could not find currentField
		return new JKNNMPFGAIP(0)
		{
			_003C_003E4__this = this
		};
	}
}
