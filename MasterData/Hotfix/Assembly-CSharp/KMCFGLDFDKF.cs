using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class KMCFGLDFDKF : IJNDCEELCJK
{
	[CompilerGenerated]
	private sealed class NLJFKCBMIAN : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public KMCFGLDFDKF _003C_003E4__this;

		public Vector3 endPos;

		private int _003CframeCount_003E5__2;

		private Vector3 _003CstartPos_003E5__3;

		private Vector3 _003CmoveDir_003E5__4;

		private float _003CtotalDis_003E5__5;

		private float _003CoffsetDis_003E5__6;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Not a type handle*/;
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
				/*Error near IL_0002: Not a type handle*/;
			}
		}

		[DebuggerHidden]
		public NLJFKCBMIAN(int _003C_003E1__state)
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
			KMCFGLDFDKF kMCFGLDFDKF = _003C_003E4__this;
			if (num != 0)
			{
				if (num != 1)
				{
					return false;
				}
				_003C_003E1__state = -1;
				_003CframeCount_003E5__2++;
				if (_003CframeCount_003E5__2 > 200)
				{
					kMCFGLDFDKF.MLMGJKIELBH("RunLoop动作没有位移！");
					kMCFGLDFDKF.PJFNKIAKJFB.JEMOHMDKCNI.BMPKMJAHGJB = endPos;
					goto IL_0160;
				}
			}
			else
			{
				_003C_003E1__state = -1;
				_003CframeCount_003E5__2 = 0;
				kMCFGLDFDKF.LFPPIPOANDF.CIAEDPEJOJI("RunStart");
				_003CstartPos_003E5__3 = kMCFGLDFDKF.PJFNKIAKJFB.JEMOHMDKCNI.BMPKMJAHGJB;
				_003CmoveDir_003E5__4 = endPos - _003CstartPos_003E5__3;
				_003CtotalDis_003E5__5 = _003CmoveDir_003E5__4.magnitude;
				_003CoffsetDis_003E5__6 = 0f;
			}
			Vector3 vector = kMCFGLDFDKF.PJFNKIAKJFB.JEMOHMDKCNI.BMPKMJAHGJB - kMCFGLDFDKF.NIAKMLFMAPG;
			vector.y = 0f;
			_003CoffsetDis_003E5__6 += vector.magnitude;
			if (!(_003CoffsetDis_003E5__6 >= _003CtotalDis_003E5__5 * 0.8f))
			{
				kMCFGLDFDKF.PJFNKIAKJFB.JEMOHMDKCNI.BMPKMJAHGJB = _003CstartPos_003E5__3 + _003CmoveDir_003E5__4 * (_003CoffsetDis_003E5__6 / _003CtotalDis_003E5__5);
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			goto IL_0160;
			IL_0160:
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

	[CompilerGenerated]
	private sealed class OFENMJEDBFO : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public KMCFGLDFDKF _003C_003E4__this;

		private int _003CframeCount_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Invalid field token*/;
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
				/*Error near IL_0002: Invalid field token*/;
			}
		}

		[DebuggerHidden]
		public OFENMJEDBFO(int _003C_003E1__state)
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
			KMCFGLDFDKF kMCFGLDFDKF = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (kMCFGLDFDKF.GGHBEPMCGNA)
				{
					_003C_003E2__current = kMCFGLDFDKF.HIOFCDJLBFE(kMCFGLDFDKF.EGFFCNMAMFJ);
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_005f;
			case 1:
				_003C_003E1__state = -1;
				goto IL_005f;
			case 2:
				_003C_003E1__state = -1;
				_003CframeCount_003E5__2 = 0;
				goto IL_00e4;
			case 3:
				_003C_003E1__state = -1;
				goto IL_00e4;
			case 4:
				_003C_003E1__state = -1;
				goto IL_01ae;
			case 5:
				{
					_003C_003E1__state = -1;
					kMCFGLDFDKF.LFPPIPOANDF.CIAEDPEJOJI("RunStop");
					break;
				}
				IL_00e4:
				if (!kMCFGLDFDKF.LFPPIPOANDF.MJHNAKGINED(kMCFGLDFDKF.ICNPBECLKON))
				{
					_003CframeCount_003E5__2++;
					if (_003CframeCount_003E5__2 <= 200)
					{
						_003C_003E2__current = null;
						_003C_003E1__state = 3;
						return true;
					}
					kMCFGLDFDKF.MLMGJKIELBH("预期进入状态" + kMCFGLDFDKF.ICNPBECLKON + ",等待超时，容错跳过");
				}
				goto IL_01ae;
				IL_01c5:
				if (kMCFGLDFDKF.FBLEPOJOPLH)
				{
					_003C_003E2__current = kMCFGLDFDKF.HIOFCDJLBFE(kMCFGLDFDKF.DBGIKGDOMGK.DNDDFBCEICN);
					_003C_003E1__state = 5;
					return true;
				}
				kMCFGLDFDKF.PJFNKIAKJFB.JEMOHMDKCNI.BMPKMJAHGJB = kMCFGLDFDKF.DBGIKGDOMGK.DNDDFBCEICN;
				kMCFGLDFDKF.PJFNKIAKJFB.JEMOHMDKCNI.KEDKDBNFCJF = kMCFGLDFDKF.FAIIENDDDAB;
				break;
				IL_01ae:
				if (kMCFGLDFDKF.LFPPIPOANDF.MJHNAKGINED(kMCFGLDFDKF.ICNPBECLKON))
				{
					AnimatorStateInfo animatorStateInfo = kMCFGLDFDKF.LFPPIPOANDF.KANFNBPGIFB();
					if (animatorStateInfo.normalizedTime > 0.8f)
					{
						if (kMCFGLDFDKF.FBLEPOJOPLH)
						{
							goto IL_01c5;
						}
						float t = (animatorStateInfo.normalizedTime - 0.8f) / 0.19999999f;
						kMCFGLDFDKF.PJFNKIAKJFB.JEMOHMDKCNI.BMPKMJAHGJB = Vector3.Lerp(kMCFGLDFDKF.PJFNKIAKJFB.JEMOHMDKCNI.BMPKMJAHGJB, kMCFGLDFDKF.DBGIKGDOMGK.DNDDFBCEICN, t);
						kMCFGLDFDKF.PJFNKIAKJFB.JEMOHMDKCNI.KEDKDBNFCJF = Vector3.Slerp(kMCFGLDFDKF.PJFNKIAKJFB.JEMOHMDKCNI.KEDKDBNFCJF, kMCFGLDFDKF.FAIIENDDDAB, t);
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 4;
					return true;
				}
				goto IL_01c5;
				IL_005f:
				kMCFGLDFDKF.LFPPIPOANDF.CIAEDPEJOJI("UltraSkill1");
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			}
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

	private PJBHFIBBAGC IOOHBEDHGCI;

	private bool PBANEPGKCKB;

	private BOKIHGAIAGG EMHNMNEOIOK;

	private NCNLJOAEJGK GFDPOEEPOHN;

	private NCNLJOAEJGK DBGIKGDOMGK;

	private HCMEGELGGDA PJFNKIAKJFB;

	private bool GGHBEPMCGNA;

	private bool FBLEPOJOPLH;

	private Vector3 EGFFCNMAMFJ;

	private DFGCIEMFOOG LFPPIPOANDF;

	private string ICNPBECLKON;

	protected Vector3 NIAKMLFMAPG;

	private Vector3 FAIIENDDDAB;

	public void Update()
	{
		NIAKMLFMAPG = PJFNKIAKJFB.JEMOHMDKCNI.BMPKMJAHGJB;
	}

	[IteratorStateMachine(typeof(NLJFKCBMIAN))]
	private IEnumerator HIOFCDJLBFE(Vector3 LLMIPOFIFOC)
	{
		//yield-return decompiler failed: Could not find currentField
		return new NLJFKCBMIAN(0)
		{
			_003C_003E4__this = this,
			endPos = LLMIPOFIFOC
		};
	}

	private int PLJPHPDGGHM(int JMLDIMPIMDI)
	{
		if (Mathf.Abs(JMLDIMPIMDI) > 5)
		{
			return 6;
		}
		return 4;
	}

	private float AIIJMDICLNE(int JMLDIMPIMDI, int PNCIEFKHLIJ)
	{
		return Mathf.Sign(JMLDIMPIMDI) * (float)(Mathf.Abs(JMLDIMPIMDI) - PNCIEFKHLIJ) * 1.8f;
	}

	private void AKACFDCEELM()
	{
		EMHNMNEOIOK.EPMGGJIIBHF.Resume();
	}

	public void KBIEPEIGKDF()
	{
		if (IOOHBEDHGCI != null && !IOOHBEDHGCI.Update())
		{
			IOOHBEDHGCI = null;
			PBANEPGKCKB = true;
			AKACFDCEELM();
		}
	}

	public void PADJHECFOCO()
	{
		EMHNMNEOIOK.EPMGGJIIBHF.Pause();
		IOOHBEDHGCI = new PJBHFIBBAGC(DBJEFLAIHPO());
		Vector2Int vector2Int = new Vector2Int(GFDPOEEPOHN.HMAFMFPMMAA - PJFNKIAKJFB.BHHDFGNPJGE.HMAFMFPMMAA, GFDPOEEPOHN.PDJKLHDPGMC - PJFNKIAKJFB.BHHDFGNPJGE.PDJKLHDPGMC);
		Vector2Int vector2Int2 = new Vector2Int(DBGIKGDOMGK.HMAFMFPMMAA - GFDPOEEPOHN.HMAFMFPMMAA, DBGIKGDOMGK.PDJKLHDPGMC - GFDPOEEPOHN.PDJKLHDPGMC);
		FAIIENDDDAB = new Vector3(vector2Int2.x, 0f, vector2Int2.y);
		bool flag = (float)(vector2Int.x * vector2Int2.y - vector2Int2.x * vector2Int.y) <= 0f;
		int num;
		if (vector2Int.x == 0)
		{
			num = PLJPHPDGGHM(vector2Int.y);
			GGHBEPMCGNA = Mathf.Abs(vector2Int.y) > num;
			if (GGHBEPMCGNA)
			{
				EGFFCNMAMFJ = PJFNKIAKJFB.BHHDFGNPJGE.DNDDFBCEICN + new Vector3(0f, 0f, AIIJMDICLNE(vector2Int.y, num));
			}
		}
		else if (vector2Int.y == 0)
		{
			num = PLJPHPDGGHM(vector2Int.x);
			GGHBEPMCGNA = Mathf.Abs(vector2Int.x) > num;
			if (GGHBEPMCGNA)
			{
				EGFFCNMAMFJ = PJFNKIAKJFB.BHHDFGNPJGE.DNDDFBCEICN + new Vector3(AIIJMDICLNE(vector2Int.x, num), 0f, 0f);
			}
		}
		else
		{
			UnityEngine.Debug.LogError("异常的漂移中间点，dirA不是水平或垂直方向");
			num = 4;
		}
		int num2;
		if (vector2Int2.x == 0)
		{
			num2 = PLJPHPDGGHM(vector2Int2.y);
			FBLEPOJOPLH = Mathf.Abs(vector2Int2.y) > num2;
		}
		else if (vector2Int2.y == 0)
		{
			num2 = PLJPHPDGGHM(vector2Int2.x);
			FBLEPOJOPLH = Mathf.Abs(vector2Int2.x) > num2;
		}
		else
		{
			UnityEngine.Debug.LogError("异常的漂移终点，dirB不是水平或垂直方向");
			num2 = 4;
		}
		PJFNKIAKJFB.JEMOHMDKCNI.KEDKDBNFCJF = new Vector3(vector2Int.x, 0f, vector2Int.y);
		LFPPIPOANDF.AJCJJBBPHFH("DriftDisX", num);
		LFPPIPOANDF.AJCJJBBPHFH("DriftDisY", num2);
		LFPPIPOANDF.AJCJJBBPHFH("DriftDir", (!flag) ? 1 : 2);
		ICNPBECLKON = string.Format("cardrifting_{0}{1}{2}", flag ? "R" : "L", num, num2);
		LFPPIPOANDF.Update();
	}

	[IteratorStateMachine(typeof(OFENMJEDBFO))]
	private IEnumerator DBJEFLAIHPO()
	{
		//yield-return decompiler failed: Could not find currentField
		return new OFENMJEDBFO(0)
		{
			_003C_003E4__this = this
		};
	}

	public KMCFGLDFDKF(BOKIHGAIAGG BJNGHCLFJAL, long FDNLLFPJDHD)
	{
		EMHNMNEOIOK = BJNGHCLFJAL;
		PJFNKIAKJFB = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.DKOAFMOOAJI.EPNMLFLMPJF(FDNLLFPJDHD);
		LFPPIPOANDF = PJFNKIAKJFB.JEMOHMDKCNI.PPLFOJFOEFD;
		_ = PJFNKIAKJFB.BHHDFGNPJGE;
	}

	private void MLMGJKIELBH(string IHIJNGMLPPK)
	{
		UnityEngine.Debug.LogError($"frame-<color={DebugCenter.PCJGPPIKIKM(Time.frameCount)}>{Time.frameCount}</color> 模型{PJFNKIAKJFB.JEMOHMDKCNI.JLJJLHALGAD.name} {IHIJNGMLPPK} {LFPPIPOANDF}");
	}

	public static List<Vector3> FOPHKLBLEML(NCNLJOAEJGK PHNBJCKBHEH, NCNLJOAEJGK IPFIMKAKBNK, NCNLJOAEJGK HMNFENNLNFM, int GCPLHFECJOI = 20)
	{
		Vector3 vector = PHNBJCKBHEH.DNDDFBCEICN;
		Vector3 vector2 = IPFIMKAKBNK.DNDDFBCEICN;
		Vector3 vector3 = HMNFENNLNFM.DNDDFBCEICN;
		Vector3 vector4 = vector2 - vector;
		Vector3 vector5 = vector3 - vector2;
		float magnitude = vector4.magnitude;
		float magnitude2 = vector5.magnitude;
		if (magnitude < 0.001f || magnitude2 < 0.001f)
		{
			return new List<Vector3> { vector, vector3 };
		}
		Vector3 vector6 = vector4 / magnitude;
		Vector3 vector7 = vector5 / magnitude2;
		float num = vector6.x * vector7.z - vector7.x * vector6.z;
		Vector3 vector8;
		if (Mathf.Abs(num) < 0.001f)
		{
			vector8 = Vector3.zero;
		}
		else
		{
			vector8 = ((num > 0f) ? new Vector3(vector6.z, 0f, 0f - vector6.x) : new Vector3(0f - vector6.z, 0f, vector6.x));
		}
		float num2 = Mathf.Min(magnitude, magnitude2) * 0.3f;
		Vector3 bPNGJFLNKEA = vector;
		Vector3 dHHGECAMLOL = vector3;
		Vector3 iOBJJHNEPDJ = vector + vector4 * 0.6f + vector8 * num2;
		Vector3 aNGHINOEGPA = vector3 - vector5 * 0.4f + vector8 * num2;
		List<Vector3> list = new List<Vector3>(GCPLHFECJOI + 1);
		for (int i = 0; i <= GCPLHFECJOI; i++)
		{
			float gIANBBJADPH = (float)i / (float)GCPLHFECJOI;
			list.Add(AJOOKCLJMAP.ELFIDKHKMAJ(gIANBBJADPH, bPNGJFLNKEA, iOBJJHNEPDJ, aNGHINOEGPA, dHHGECAMLOL));
		}
		return list;
	}

	public bool CHBHOPHEGHL()
	{
		return PBANEPGKCKB;
	}
}
