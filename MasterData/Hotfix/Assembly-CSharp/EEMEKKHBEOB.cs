using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using MagicLightProbes;
using UnityEngine;

public class EEMEKKHBEOB
{
	[CompilerGenerated]
	private sealed class MJFGJBPBBLF : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public global::MagicLightProbes.MagicLightProbes parent;

		private int _003Ci_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Read out of bounds.*/;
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
				/*Error near IL_0002: Read out of bounds.*/;
			}
		}

		[DebuggerHidden]
		public MJFGJBPBBLF(int _003C_003E1__state)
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
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				goto IL_013f;
			}
			_003C_003E1__state = -1;
			parent.totalProbesInSubVolume = parent.tmpSharedPointsArray.Count;
			parent.currentPass = "Check For Light Leak Areas...";
			parent.currentPassProgressCounter = 0;
			parent.currentPassProgressFrameSkipper = 0;
			_003Ci_003E5__2 = 0;
			goto IL_014f;
			IL_013f:
			_003Ci_003E5__2++;
			goto IL_014f;
			IL_014f:
			if (_003Ci_003E5__2 < parent.tmpNearbyGeometryPoints.Count)
			{
				GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
				gameObject.name = "Temporary Point " + _003Ci_003E5__2;
				gameObject.transform.position = parent.tmpNearbyGeometryPoints.get_Item(_003Ci_003E5__2).OPADFCOKLIM;
				gameObject.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
				gameObject.AddComponent<SphereCollider>().radius = 0.1f;
				parent.tmpNearbyGeometryPoints.get_Item(_003Ci_003E5__2).DADNPAFLJHB = gameObject;
				if (!parent.isInBackground && parent.JONMCMPPKML(parent.tmpNearbyGeometryPoints.Count))
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_013f;
			}
			for (int i = 0; i < parent.tmpNearbyGeometryPoints.Count; i++)
			{
				if (parent.tmpNearbyGeometryPoints.get_Item(i).DFCIBPKLILM != null)
				{
					parent.tmpNearbyGeometryPoints.get_Item(i).DFCIBPKLILM.SetActive(value: false);
					if (Physics.Raycast(new Ray(parent.tmpNearbyGeometryPoints.get_Item(i).OPADFCOKLIM, (parent.tmpNearbyGeometryPoints.get_Item(i).FNNEEEPIPKP - parent.tmpNearbyGeometryPoints.get_Item(i).OPADFCOKLIM).normalized), out var hitInfo, float.PositiveInfinity, parent.layerMask) && hitInfo.collider.name.Contains("Temporary Point"))
					{
						parent.tmpNearbyGeometryPoints.get_Item(i).HIICFMOEPGK = true;
					}
					parent.tmpNearbyGeometryPoints.get_Item(i).DFCIBPKLILM.SetActive(value: true);
				}
			}
			for (int j = 0; j < parent.tmpNearbyGeometryPoints.Count; j++)
			{
				UnityEngine.Object.DestroyImmediate(parent.tmpNearbyGeometryPoints.get_Item(j).DADNPAFLJHB);
			}
			parent.totalProbesInSubVolume = parent.tmpSharedPointsArray.Count;
			parent.calculatingVolumeSubPass = false;
			return false;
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

	[IteratorStateMachine(typeof(MJFGJBPBBLF))]
	public IEnumerator EDFNNCCKBEA(global::MagicLightProbes.MagicLightProbes NMMILDIJDLE)
	{
		//yield-return decompiler failed: Could not find currentField
		return new MJFGJBPBBLF(0)
		{
			parent = NMMILDIJDLE
		};
	}

	public EEMEKKHBEOB()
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
