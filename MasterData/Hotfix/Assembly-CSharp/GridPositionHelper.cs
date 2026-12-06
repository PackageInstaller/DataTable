using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

[ExecuteInEditMode]
public class GridPositionHelper : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class KEMKHGFJIML : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public GridPositionHelper _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xFF*/;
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
				/*Error near IL_0002: Unknown opcode: 0xFF*/;
			}
		}

		[DebuggerHidden]
		public KEMKHGFJIML(int _003C_003E1__state)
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
			GridPositionHelper gridPositionHelper = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				if (Application.isPlaying)
				{
					UnityEngine.Object.Destroy(gridPositionHelper.gameObject);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(gridPositionHelper.gameObject);
				}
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

	public uint GridID;

	public ushort GridX;

	public ushort GridY;

	public Transform Target;

	public float Distance;

	private bool OCICOPHMBKJ;

	private unsafe void GCEPCIGGLGG()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(ushort*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xFA*/;
	}

	private bool ONPPHDEAOMH()
	{
		return Target != null;
	}

	[IteratorStateMachine(typeof(KEMKHGFJIML))]
	private IEnumerator LFLBPGBIHEP()
	{
		//yield-return decompiler failed: Could not find currentField
		return new KEMKHGFJIML(0)
		{
			_003C_003E4__this = this
		};
	}

	private void JHCIKEPOOAI()
	{
		OEOECJDKKGM.EBEKJHFGHOF(GridID, out GridX, out GridY);
	}

	private unsafe void OOHGNBPGOCJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(ushort*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xFA*/;
	}

	public GridPositionHelper()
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

	private void KKBGGKMJAHL()
	{
		transform.position = LAPHFPGPNCG.ECODGCKNFCL(new Vector3((int)GridX, 0f, (int)GridY));
	}

	private void OJOBEKGIFLN()
	{
		OCICOPHMBKJ = !OCICOPHMBKJ;
		if (OCICOPHMBKJ)
		{
			BHCEBMCDJPK();
		}
	}

	private void BHCEBMCDJPK()
	{
		Vector3 vector = LAPHFPGPNCG.ECKIIOJOJLF(transform.position);
		GridX = (ushort)vector.x;
		GridY = (ushort)vector.z;
		GridID = OEOECJDKKGM.OOMJHFMKNCA(GridX, GridY);
		KKBGGKMJAHL();
	}

	private void IIGIOIMNBJG(int ELMIMECHFIN)
	{
		if (!Singleton<FBMILMFLJFI>.Instance.IILJAEKLDOK())
		{
			return;
		}
		NCNLJOAEJGK nCNLJOAEJGK = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(GridID);
		if (nCNLJOAEJGK != null)
		{
			JPIBEPHOMCD jPIBEPHOMCD = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI;
			int num = (int)((jPIBEPHOMCD == null) ? 1 : (jPIBEPHOMCD.OPBKGIGJJMN(nCNLJOAEJGK)?.AENAHKGIEBP ?? 1));
			int num2 = OEOECJDKKGM.ADKLOMPNHEF(num);
			PJMCJFAEDFP mCFCFONAKIL = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.HEKPCLACADD(nCNLJOAEJGK);
			HCEJBJJELAC iODBNOAGLBD = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.NAGCHEHLIDE;
			(KAJPBNMHECA, KAJPBNMHECA, KAJPBNMHECA, KAJPBNMHECA) tuple = CNCNIMPHOAM.OCCIDCPCFOK(mCFCFONAKIL, iODBNOAGLBD, nCNLJOAEJGK, ELMIMECHFIN, num);
			Vector3 vector = nCNLJOAEJGK.DNDDFBCEICN;
			float num3 = 0.9f;
			if (tuple.Item1.KMJFHKHIHJC)
			{
				Vector3 vector2 = new Vector3(vector.x - 1.8f * (float)num2 - num3, vector.y, vector.z);
				Gizmos.DrawLine(nCNLJOAEJGK.DNDDFBCEICN, vector2);
				DINKDCNJIKK(num3, num3, vector2);
			}
			if (tuple.Item2.KMJFHKHIHJC)
			{
				Vector3 vector3 = new Vector3(vector.x + 1.8f * (float)num2 + num3, vector.y, vector.z);
				Gizmos.DrawLine(nCNLJOAEJGK.DNDDFBCEICN, vector3);
				DINKDCNJIKK(0f - num3, num3, vector3);
			}
			if (tuple.Item3.KMJFHKHIHJC)
			{
				Vector3 vector4 = new Vector3(vector.x, vector.y, vector.z - 1.8f * (float)num2 - num3);
				Gizmos.DrawLine(nCNLJOAEJGK.DNDDFBCEICN, vector4);
				AEHBPNEIIGI(num3, num3, vector4);
			}
			if (tuple.Item4.KMJFHKHIHJC)
			{
				Vector3 vector5 = new Vector3(vector.x, vector.y, vector.z + 1.8f * (float)num2 + num3);
				Gizmos.DrawLine(nCNLJOAEJGK.DNDDFBCEICN, vector5);
				AEHBPNEIIGI(0f - num3, num3, vector5);
			}
		}
	}

	private void DINKDCNJIKK(float MMHHKGNNDBI, float BIGCEEPFFOO, Vector3 CFGCMFJLFID)
	{
		Gizmos.DrawLine(CFGCMFJLFID, new Vector3(CFGCMFJLFID.x + MMHHKGNNDBI, CFGCMFJLFID.y, CFGCMFJLFID.z + BIGCEEPFFOO));
		Gizmos.DrawLine(CFGCMFJLFID, new Vector3(CFGCMFJLFID.x + MMHHKGNNDBI, CFGCMFJLFID.y, CFGCMFJLFID.z - BIGCEEPFFOO));
	}

	private void AEHBPNEIIGI(float MMHHKGNNDBI, float AIJEGINEDJP, Vector3 CFGCMFJLFID)
	{
		Gizmos.DrawLine(CFGCMFJLFID, new Vector3(CFGCMFJLFID.x + AIJEGINEDJP, CFGCMFJLFID.y, CFGCMFJLFID.z + MMHHKGNNDBI));
		Gizmos.DrawLine(CFGCMFJLFID, new Vector3(CFGCMFJLFID.x - AIJEGINEDJP, CFGCMFJLFID.y, CFGCMFJLFID.z + MMHHKGNNDBI));
	}

	private void EBOAIFHGNCL()
	{
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.red;
		Vector3 oAIDLDDMEKA = LAPHFPGPNCG.ECKIIOJOJLF(transform.position);
		Vector3 vector = LAPHFPGPNCG.ECODGCKNFCL(oAIDLDDMEKA);
		OEOECJDKKGM.OOMJHFMKNCA((ushort)oAIDLDDMEKA.x, (ushort)oAIDLDDMEKA.z);
		Gizmos.DrawWireCube(vector, Vector3.one * 1.8f);
		if (Target != null)
		{
			Gizmos.DrawLine(vector, Target.position);
		}
	}

	private void BIGLDKBKNGA()
	{
		transform.position = Target.position;
	}
}
