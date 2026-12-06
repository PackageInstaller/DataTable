using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

public class FieldOfView : MonoBehaviour
{
	public struct OPANFLNFIOG(bool IJENDJACFMD, Vector3 KGMKPMJLHDC, float OOIOGHDLJLN, float KLKFDOIGEPM)
	{
		public bool HCAMKFEPJJI = IJENDJACFMD;

		public Vector3 PLBJLNMMDCI = KGMKPMJLHDC;

		public float DMBANKANKKK = OOIOGHDLJLN;

		public float DHGMFPJDFNG = KLKFDOIGEPM;
	}

	public struct LCKMFIIGFNE(Vector3 LDNJAKHGNBH, Vector3 LEFMNGCPPKF)
	{
		public Vector3 JEAHNONCEFN = LDNJAKHGNBH;

		public Vector3 CLONPABBCCG = LEFMNGCPPKF;
	}

	[CompilerGenerated]
	private sealed class POOHLAAPIFJ : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public float delay;

		public FieldOfView _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xAD*/;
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
				/*Error near IL_0002: Unknown opcode: 0xAD*/;
			}
		}

		[DebuggerHidden]
		public POOHLAAPIFJ(int _003C_003E1__state)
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
			FieldOfView fieldOfView = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				fieldOfView.MDNCANNOBPL();
			}
			else
			{
				_003C_003E1__state = -1;
			}
			_003C_003E2__current = new WaitForSeconds(delay);
			_003C_003E1__state = 1;
			return true;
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

	public bool isDrawCircle = true;

	public float viewRadius;

	[Range(0f, 360f)]
	public float viewAngle;

	public LayerMask targetMask;

	public LayerMask obstacleMask;

	[HideInInspector]
	public List<Transform> visibleTargets = new List<Transform>();

	public float meshResolution;

	public int edgeResolveIterations;

	public float edgeDstThreshold;

	public float maskCutawayDst = 0.1f;

	public MeshFilter viewMeshFilter;

	private Mesh CGNBNLMCLPM;

	private Vector3[] HPBAPHLCLHM;

	private int[] NOELGNFPMHO;

	private void MDNCANNOBPL()
	{
		visibleTargets.Clear();
		Collider[] array = Physics.OverlapSphere(base.transform.position, viewRadius, targetMask);
		for (int i = 0; i < array.Length; i++)
		{
			Transform transform = array[i].transform;
			Vector3 normalized = (transform.position - base.transform.position).normalized;
			if (Vector3.Angle(base.transform.forward, normalized) < viewAngle / 2f)
			{
				float maxDistance = Vector3.Distance(base.transform.position, transform.position);
				if (!Physics.Raycast(base.transform.position, normalized, maxDistance, obstacleMask))
				{
					visibleTargets.Add(transform);
				}
			}
		}
	}

	public Vector3 IJMEADNDOBL(float DJDHECIDACN, bool OBHLBJGAKFG)
	{
		if (!OBHLBJGAKFG)
		{
			DJDHECIDACN += transform.eulerAngles.y;
		}
		return new Vector3(Mathf.Sin(DJDHECIDACN * ((float)Math.PI / 180f)), 0f, Mathf.Cos(DJDHECIDACN * ((float)Math.PI / 180f)));
	}

	private OPANFLNFIOG NEMIAMJGLNE(float PKDGDMDNLNA)
	{
		Vector3 vector = IJMEADNDOBL(PKDGDMDNLNA, OBHLBJGAKFG: true);
		if (Physics.Raycast(transform.position, vector, out var hitInfo, viewRadius, obstacleMask))
		{
			return new OPANFLNFIOG(IJENDJACFMD: true, hitInfo.point, hitInfo.distance, PKDGDMDNLNA);
		}
		return new OPANFLNFIOG(IJENDJACFMD: false, transform.position + vector * viewRadius, viewRadius, PKDGDMDNLNA);
	}

	private void Start()
	{
		CGNBNLMCLPM = new Mesh();
		CGNBNLMCLPM.name = "View Mesh";
		viewMeshFilter.mesh = CGNBNLMCLPM;
		StartCoroutine("ICKHKOFCBJF", 0.2f);
	}

	private LCKMFIIGFNE DKHPBBNHKND(OPANFLNFIOG DCMBNIPCFHC, OPANFLNFIOG DAEGADNGJME)
	{
		float num = DCMBNIPCFHC.DHGMFPJDFNG;
		float num2 = DAEGADNGJME.DHGMFPJDFNG;
		Vector3 lDNJAKHGNBH = Vector3.zero;
		Vector3 lEFMNGCPPKF = Vector3.zero;
		for (int i = 0; i < edgeResolveIterations; i++)
		{
			float num3 = (num + num2) / 2f;
			OPANFLNFIOG oPANFLNFIOG = NEMIAMJGLNE(num3);
			bool flag = Mathf.Abs(DCMBNIPCFHC.DMBANKANKKK - oPANFLNFIOG.DMBANKANKKK) > edgeDstThreshold;
			if (oPANFLNFIOG.HCAMKFEPJJI == DCMBNIPCFHC.HCAMKFEPJJI && !flag)
			{
				num = num3;
				lDNJAKHGNBH = oPANFLNFIOG.PLBJLNMMDCI;
			}
			else
			{
				num2 = num3;
				lEFMNGCPPKF = oPANFLNFIOG.PLBJLNMMDCI;
			}
		}
		return new LCKMFIIGFNE(lDNJAKHGNBH, lEFMNGCPPKF);
	}

	private void LateUpdate()
	{
		if (!isDrawCircle)
		{
			LEGEOEEBFFL();
		}
		else
		{
			IFGLOALKJAM();
		}
	}

	private void LEGEOEEBFFL()
	{
		int num = Mathf.RoundToInt(viewAngle * meshResolution);
		float num2 = viewAngle / (float)num;
		List<Vector3> list = new List<Vector3>();
		OPANFLNFIOG dCMBNIPCFHC = default;
		for (int i = 0; i <= num; i++)
		{
			float pKDGDMDNLNA = transform.eulerAngles.y - viewAngle / 2f + num2 * (float)i;
			OPANFLNFIOG oPANFLNFIOG = NEMIAMJGLNE(pKDGDMDNLNA);
			if (i > 0)
			{
				bool flag = Mathf.Abs(dCMBNIPCFHC.DMBANKANKKK - oPANFLNFIOG.DMBANKANKKK) > edgeDstThreshold;
				if (dCMBNIPCFHC.HCAMKFEPJJI != oPANFLNFIOG.HCAMKFEPJJI || ((dCMBNIPCFHC.HCAMKFEPJJI && oPANFLNFIOG.HCAMKFEPJJI) & flag))
				{
					LCKMFIIGFNE lCKMFIIGFNE = DKHPBBNHKND(dCMBNIPCFHC, oPANFLNFIOG);
					if (lCKMFIIGFNE.JEAHNONCEFN != Vector3.zero)
					{
						list.Add(lCKMFIIGFNE.JEAHNONCEFN);
					}
					if (lCKMFIIGFNE.CLONPABBCCG != Vector3.zero)
					{
						list.Add(lCKMFIIGFNE.CLONPABBCCG);
					}
				}
			}
			list.Add(oPANFLNFIOG.PLBJLNMMDCI);
			dCMBNIPCFHC = oPANFLNFIOG;
		}
		int num3 = list.Count + 1;
		Vector3[] array = new Vector3[num3];
		int[] array2 = new int[(num3 - 2) * 3];
		array[0] = Vector3.zero;
		for (int j = 0; j < num3 - 1; j++)
		{
			array[j + 1] = transform.InverseTransformPoint(list.get_Item(j)) + Vector3.forward * maskCutawayDst;
			if (j < num3 - 2)
			{
				array2[j * 3] = 0;
				array2[j * 3 + 1] = j + 1;
				array2[j * 3 + 2] = j + 2;
			}
		}
		CGNBNLMCLPM.Clear();
		CGNBNLMCLPM.vertices = array;
		CGNBNLMCLPM.triangles = array2;
		CGNBNLMCLPM.RecalculateNormals();
		HPBAPHLCLHM = array;
		NOELGNFPMHO = array2;
	}

	[IteratorStateMachine(typeof(POOHLAAPIFJ))]
	private IEnumerator ICKHKOFCBJF(float LDFDKFBCNIF)
	{
		//yield-return decompiler failed: Could not find currentField
		return new POOHLAAPIFJ(0)
		{
			_003C_003E4__this = this,
			delay = LDFDKFBCNIF
		};
	}

	private void IFGLOALKJAM()
	{
		if (HPBAPHLCLHM == null || NOELGNFPMHO == null)
		{
			LEGEOEEBFFL();
		}
		CGNBNLMCLPM.vertices = HPBAPHLCLHM;
		CGNBNLMCLPM.triangles = NOELGNFPMHO;
		CGNBNLMCLPM.RecalculateNormals();
	}
}
