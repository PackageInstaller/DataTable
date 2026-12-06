using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using DynamicWorld;
using LogEngine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public sealed class BCJCHKGBMGH : global::FOKFJENHPAN<DarkTarkovWorldSubSceneParams>, IEnumerable<IKNOCIGCPDI>, IEnumerable
{
	private struct OHDAPDDPACO(IKNOCIGCPDI CNGAIEHIAGM, GameObject BJNGHCLFJAL)
	{
		public readonly IKNOCIGCPDI IKNOCIGCPDI = CNGAIEHIAGM;

		public readonly GameObject IMEHFOJFKKB = BJNGHCLFJAL;
	}

	[CompilerGenerated]
	private sealed class FDHACMMBCBL : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public BCJCHKGBMGH _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between I4 and Unknown
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)checked((uint)/*Error near IL_0003: Stack underflow*/) >= (int)/*Error near IL_0003: ldloc 2 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between I4 and Unknown
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)checked((uint)/*Error near IL_0003: Stack underflow*/) >= (int)/*Error near IL_0003: ldloc 2 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public FDHACMMBCBL(int _003C_003E1__state)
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
			BCJCHKGBMGH bCJCHKGBMGH = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				bCJCHKGBMGH.JBIDECBEEII = DateTime.Now.Ticks;
				break;
			case 1:
				_003C_003E1__state = -1;
				bCJCHKGBMGH.JBIDECBEEII = DateTime.Now.Ticks;
				break;
			}
			while (bCJCHKGBMGH.APIGPEMABDD)
			{
				bool flag = false;
				int num2 = bCJCHKGBMGH.EICHOEIIJMA();
				while (bCJCHKGBMGH.DBADMOIMKDO < num2)
				{
					HKCJGGPOCBM hKCJGGPOCBM = bCJCHKGBMGH.EBJDCHAGEEO();
					if (hKCJGGPOCBM == null)
					{
						break;
					}
					flag = true;
					bCJCHKGBMGH.DBADMOIMKDO++;
					bCJCHKGBMGH.MKJOIKMIHIF(hKCJGGPOCBM);
				}
				while (bCJCHKGBMGH.DBADMOIMKDO < num2)
				{
					GNNICKPNGNH gNNICKPNGNH = bCJCHKGBMGH.HDPNKBBJJAC();
					if (gNNICKPNGNH == null)
					{
						break;
					}
					flag = true;
					bCJCHKGBMGH.DBADMOIMKDO++;
					bCJCHKGBMGH.DOPCKHKAKME(gNNICKPNGNH);
				}
				if (!bCJCHKGBMGH.GKOPICEKMKA())
				{
					if (bCJCHKGBMGH.ELIEDJJPLDA.Count > 0)
					{
						HKCJGGPOCBM mFKMEHDOAHM = bCJCHKGBMGH.ELIEDJJPLDA.Dequeue();
						flag = true;
						bCJCHKGBMGH.BHEJMJMIJGK(mFKMEHDOAHM);
					}
					else
					{
						HKCJGGPOCBM hKCJGGPOCBM2 = bCJCHKGBMGH.FMOPFBEECLL();
						if (hKCJGGPOCBM2 != null)
						{
							flag = true;
							bCJCHKGBMGH.EKNLMAHKJJJ(hKCJGGPOCBM2);
						}
					}
				}
				IKNOCIGCPDI iKNOCIGCPDI = bCJCHKGBMGH.BBHDNDKLNJE(bCJCHKGBMGH.JBIDECBEEII);
				if (iKNOCIGCPDI != null)
				{
					flag = true;
					bCJCHKGBMGH.NFLHANJNNDP(iKNOCIGCPDI);
					bCJCHKGBMGH.LBHMPCELNMH(iKNOCIGCPDI);
				}
				if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Streaming) && flag && DateTime.Now.Ticks - bCJCHKGBMGH.OHPENDJMNBG > 10000000)
				{
					bCJCHKGBMGH.OHPENDJMNBG = DateTime.Now.Ticks;
					LoggerHelper.Info("[DarKovStreamingWorld] _AsyncProcess is running.");
				}
				if (!flag || bCJCHKGBMGH.GKOPICEKMKA())
				{
					long num3 = DateTime.Now.Ticks - bCJCHKGBMGH.JBIDECBEEII;
					bCJCHKGBMGH.LJJBGOKDDMF = (float)num3 / 10000f;
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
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

	[CompilerGenerated]
	private sealed class GPNEHHFKOKH : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LEPEPFJPPPL settingData;

		public BCJCHKGBMGH _003C_003E4__this;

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
				/*Error near IL_0002: Unknown opcode: 0xBB*/;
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
				/*Error near IL_0002: Unknown opcode: 0xBB*/;
			}
		}

		[DebuggerHidden]
		public GPNEHHFKOKH(int _003C_003E1__state)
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
			BCJCHKGBMGH bCJCHKGBMGH = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Ci_003E5__2 = 0;
				break;
			case 1:
				_003C_003E1__state = -1;
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				_003Ci_003E5__2++;
				break;
			}
			if (_003Ci_003E5__2 < settingData.INAOKBCHBJF.Length)
			{
				DarkTarkovWorldSubSceneParams gHOJPMBOCMK = settingData.INAOKBCHBJF[_003Ci_003E5__2];
				_003C_003E2__current = bCJCHKGBMGH.JBAJEOJMECC(gHOJPMBOCMK);
				_003C_003E1__state = 1;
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

	[CompilerGenerated]
	private sealed class ANKHHFBDJOF : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public BCJCHKGBMGH _003C_003E4__this;

		public DarkTarkovWorldSubSceneParams subSceneParams;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				((float[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (float)/*Error near IL_0003: Stack underflow*/;
				if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0003: ldloc 2 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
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
				((float[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (float)/*Error near IL_0003: Stack underflow*/;
				if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0003: ldloc 2 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public ANKHHFBDJOF(int _003C_003E1__state)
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
			BCJCHKGBMGH bCJCHKGBMGH = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003C_003E2__current = bCJCHKGBMGH.JMONEJINMLP(subSceneParams);
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				bCJCHKGBMGH.NCDPAPGMCGH(subSceneParams);
				bCJCHKGBMGH.CDEFKLDLHCP(subSceneParams);
				_003C_003E2__current = bCJCHKGBMGH.JKAICEGGKPB(subSceneParams);
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				_003C_003E2__current = bCJCHKGBMGH.FBEHIHODOAO(subSceneParams);
				_003C_003E1__state = 3;
				return true;
			case 3:
				_003C_003E1__state = -1;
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

	[CompilerGenerated]
	private sealed class ENEFKFBOKAP
	{
		public DynamicWorldSubSceneData asset;

		public bool done;

		internal void AMDIBFMHEID(string _, UnityEngine.Object obj, object __)
		{
			asset = obj as DynamicWorldSubSceneData;
			done = true;
		}

		public ENEFKFBOKAP()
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

	[CompilerGenerated]
	private sealed class PEJBADIDJJJ : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DarkTarkovWorldSubSceneParams subSceneParams;

		public BCJCHKGBMGH _003C_003E4__this;

		private ENEFKFBOKAP _003C_003E8__1;

		private string _003CsubScenePath_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xA6*/;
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
				/*Error near IL_0002: Unknown opcode: 0xA6*/;
			}
		}

		[DebuggerHidden]
		public PEJBADIDJJJ(int _003C_003E1__state)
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
			BCJCHKGBMGH bCJCHKGBMGH = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003CsubScenePath_003E5__2 = subSceneParams.path;
				if (!bCJCHKGBMGH.OFNLJOPPCGJ.ContainsKey(_003CsubScenePath_003E5__2))
				{
					_003C_003E8__1 = new ENEFKFBOKAP();
					_003C_003E8__1.asset = null;
					_003C_003E8__1.done = false;
					bCJCHKGBMGH.GAJCAICABIB<DynamicWorldSubSceneData>(_003CsubScenePath_003E5__2, (string _, UnityEngine.Object obj, object __) =>
					{
						_003C_003E8__1.asset = obj as DynamicWorldSubSceneData;
						_003C_003E8__1.done = true;
					});
					goto IL_00aa;
				}
				goto IL_0178;
			case 1:
				_003C_003E1__state = -1;
				goto IL_00aa;
			case 2:
				{
					_003C_003E1__state = -1;
					return false;
				}
				IL_00aa:
				if (!_003C_003E8__1.done)
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				if (_003C_003E8__1.asset == null)
				{
					LoggerHelper.Error("[DarKovStreamingWorld] SubSceneData async load failed. path:" + _003CsubScenePath_003E5__2);
					return false;
				}
				bCJCHKGBMGH.OFNLJOPPCGJ.Add(_003CsubScenePath_003E5__2, bCJCHKGBMGH.MBAEEKNOBDC.Count);
				bCJCHKGBMGH.MBAEEKNOBDC.Add(_003C_003E8__1.asset);
				bCJCHKGBMGH.FDBBDLAIEKO.Add(null);
				if (_003C_003E8__1.asset.lightingData.lightmapsPath != null && _003C_003E8__1.asset.lightingData.lightmapsPath.Length > 0)
				{
					bCJCHKGBMGH.DDPNMAENBOB.DIMIACPONEP = _003C_003E8__1.asset.lightingData.lightmapsMode;
				}
				_003C_003E8__1 = null;
				goto IL_0178;
				IL_0178:
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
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

	[CompilerGenerated]
	private sealed class CAJCMNKELLJ : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DarkTarkovWorldSubSceneParams subSceneParams;

		public BCJCHKGBMGH _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xAC*/;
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
				/*Error near IL_0002: Unknown opcode: 0xAC*/;
			}
		}

		[DebuggerHidden]
		public CAJCMNKELLJ(int _003C_003E1__state)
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
			BCJCHKGBMGH bCJCHKGBMGH = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				string path = subSceneParams.path;
				if (bCJCHKGBMGH.GJNBHGPALAJ(path, out var FJFKMLFMALG, out var NDMBLPNMNBL))
				{
					string[] lightmapsPath = FJFKMLFMALG.lightingData.lightmapsPath;
					int[] array = new int[lightmapsPath.Length];
					for (int i = 0; i < lightmapsPath.Length; i++)
					{
						int num2 = bCJCHKGBMGH.DDPNMAENBOB.OHOHFNFHNGP(lightmapsPath[i]);
						array[i] = ((num2 >= 0) ? num2 : i);
					}
					bCJCHKGBMGH.FDBBDLAIEKO.set_Item(NDMBLPNMNBL, array);
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			case 1:
				_003C_003E1__state = -1;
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

	[CompilerGenerated]
	private sealed class AMPFIIEICPF : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public DarkTarkovWorldSubSceneParams subSceneParams;

		public BCJCHKGBMGH _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between I4 and Unknown
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] >= (int)/*Error near IL_0003: ldloc 2 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between I4 and Unknown
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)((sbyte[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] >= (int)/*Error near IL_0003: ldloc 2 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public AMPFIIEICPF(int _003C_003E1__state)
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
			BCJCHKGBMGH bCJCHKGBMGH = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				string path = subSceneParams.path;
				if (bCJCHKGBMGH.GJNBHGPALAJ(path, out var FJFKMLFMALG, out var NDMBLPNMNBL))
				{
					bCJCHKGBMGH.ONIOJKOMNFD.JIJKCHNKIGF(subSceneParams, FJFKMLFMALG, NDMBLPNMNBL, bCJCHKGBMGH.BLFOEJILJML);
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			}
			case 1:
				_003C_003E1__state = -1;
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

	[CompilerGenerated]
	private sealed class OHEDEJHNLOM : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public BCJCHKGBMGH _003C_003E4__this;

		public LEPEPFJPPPL settingData;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between I4 and Unknown
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (((int[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] >= (int)/*Error near IL_0003: ldloc 2 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between I4 and Unknown
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (((int[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] >= (int)/*Error near IL_0003: ldloc 2 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public OHEDEJHNLOM(int _003C_003E1__state)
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
			BCJCHKGBMGH bCJCHKGBMGH = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				bCJCHKGBMGH.NKNEIOMHCII(settingData);
				bCJCHKGBMGH.ODHLDOMJPHO();
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003C_003E2__current = bCJCHKGBMGH.LBJMCAFFDOH(settingData);
				_003C_003E1__state = 2;
				return true;
			case 2:
				_003C_003E1__state = -1;
				bCJCHKGBMGH.ODCJBPEBBGA();
				bCJCHKGBMGH.IJHPBKNBFOC();
				bCJCHKGBMGH.INCFIHLLOAK = bCJCHKGBMGH.IKHAPCFFJFC(bCJCHKGBMGH.BDPFLEGLEPK());
				bCJCHKGBMGH.BHKGNAJANCA();
				bCJCHKGBMGH.HBEMINHNHFF = true;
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

	private readonly Queue<OHDAPDDPACO> DPBOCLCDNOA = new Queue<OHDAPDDPACO>(32);

	private readonly HashSet<GameObject> IOJDPINCJAN = new HashSet<GameObject>();

	private const int JFLJFJGKECI = 4;

	private const string HJJBKLMPOKL = "Streaming";

	private const float MKHDGMOLCAC = 0.5f;

	private int IFHBIEPHKJI = -1;

	private int LGBGDDIOLKH = -1;

	private float LNGNGKEFEMB;

	private float ILMMNJOJFLB;

	private const int MMMJLLHLDCA = 4;

	private Texture2D[] ILHLIPGFOJC;

	private Texture2D[] IKPJKOEHJKC;

	private bool[] CDFMOJGEODH;

	private LightmapData[] PONGCBDMDEC;

	private readonly Dictionary<int, int> FMOPFHFDGPP = new Dictionary<int, int>();

	private bool KOECJAPHEFN;

	private int PBKDMGDAEAO;

	private readonly JADIJAPIAKC DDPNMAENBOB = new JADIJAPIAKC();

	private string KEIBNGKJPFN = string.Empty;

	private readonly Queue<HKCJGGPOCBM> KOPONIJKAPL = new Queue<HKCJGGPOCBM>();

	private readonly Queue<GNNICKPNGNH> NHBNNMOANNM = new Queue<GNNICKPNGNH>();

	private Queue<HKCJGGPOCBM>[] ABGJACMKEDG;

	private readonly Queue<HKCJGGPOCBM> ELIEDJJPLDA = new Queue<HKCJGGPOCBM>();

	private int CFOEJHMKICN;

	private readonly LinkedList<uint> GJKIBNLLJBK = new LinkedList<uint>();

	private readonly Dictionary<uint, HAPIHPBIJLG> HLMGFOFOMCL = new Dictionary<uint, HAPIHPBIJLG>();

	private readonly HashSet<uint> ABKCJBOAGIN = new HashSet<uint>();

	private readonly global::NIIFNJBPFGG<HKCJGGPOCBM> CHJPPFCFKII = new global::NIIFNJBPFGG<HKCJGGPOCBM>(-1);

	private readonly global::NIIFNJBPFGG<HAPIHPBIJLG> EAKBHNNDICE = new global::NIIFNJBPFGG<HAPIHPBIJLG>(-1);

	private long JBIDECBEEII;

	private long OHPENDJMNBG;

	private int DBADMOIMKDO;

	private int ALPMLPEMGNM;

	private int PLHLLOFIDGD;

	private int FIGBIAFOLPA;

	private float JOHIMDAHPAK;

	private float MCGIANBBKKA;

	private float GBBJFHIDGGD;

	private float BLPAILDBEEK;

	private float LJJBGOKDDMF;

	private readonly List<MeshRenderer> IPKLGKBHEKA = new List<MeshRenderer>(8);

	private const long NLKNKHDDPLG = 10000000L;

	private static readonly int MEMNBOEEDNJ = LayerMask.NameToLayer("TransparentEnvironment");

	private const string GLCDLKFJHIN = "TransparentHigh";

	private const string HJLEAJNGCAM = "Transparent";

	private readonly List<DynamicWorldSubSceneData> MBAEEKNOBDC = new List<DynamicWorldSubSceneData>();

	private readonly Dictionary<string, int> OFNLJOPPCGJ = new Dictionary<string, int>();

	private readonly List<int[]> FDBBDLAIEKO = new List<int[]>();

	private readonly Dictionary<string, List<GameObject>> PNDKFEIIMCF = new Dictionary<string, List<GameObject>>();

	private readonly Dictionary<string, Transform> EMFIEHCPEEP = new Dictionary<string, Transform>();

	private bool JKKOLAMEAGG;

	private readonly EPGLAFBFMCN ONIOJKOMNFD = new EPGLAFBFMCN();

	private readonly JCAMEHGGNAE HICCOKKPHLM = new JCAMEHGGNAE();

	private readonly HashSet<uint> DOAFAJIDCBL = new HashSet<uint>();

	private readonly HashSet<uint> OILLHOBFABB = new HashSet<uint>();

	private readonly HashSet<uint> GHLDGNFDNHI = new HashSet<uint>();

	private readonly HashSet<uint> ALPFIFPGGFI = new HashSet<uint>();

	private readonly List<uint> EDGOKEDAMII = new List<uint>(512);

	private PCHOFADHCDA BLFOEJILJML;

	private Vector3 DILNEBDMFNM = Vector3.negativeInfinity;

	private Vector3 GPKJBAILKPC = Vector3.zero;

	private Vector3? KGDLKONAFLG;

	private Plane[] FJDJDPAJHII;

	private readonly Plane[] LHLNBALDBHL = new Plane[6];

	private float LDBOKBOMJAH;

	private float LEKOCMOACED;

	private bool JKBAEEENGOE;

	private bool OMNBLDPFJBB;

	private bool OLIFDENIPFO;

	private bool FKGHJFCIDJK;

	private bool MFGFKGBEEED;

	private int CJMEGKHCCIK;

	private bool AMMBLLJDIPI;

	private float NMIOGGBHJNO = -1f;

	private bool OFIENLMHGHG;

	private bool HBEMINHNHFF;

	private bool APIGPEMABDD;

	private float PPHKFHFJGHE;

	private long CGDPDPKBHHK = 30000000L;

	private int DMDKDJILIED;

	[CompilerGenerated]
	private Camera CGIJCPNBKGK__BackingField;

	[CompilerGenerated]
	private GameObject KGGGDAMIFPD__BackingField;

	private Coroutine DBJCGMKAEBJ;

	private Coroutine INCFIHLLOAK;

	public Vector3 EEPKOGKJDFH => GPKJBAILKPC;

	public Vector3 BKKCBAFONJL => HNGMNJAEIEH();

	public int EMPGPADDAMM => ONIOJKOMNFD.DHLHAGMDBOA.Count;

	public int CPDIAMEADBM => IFHBIEPHKJI;

	public Camera IDIFDAKBCOE
	{
		[CompilerGenerated]
		get
		{
			return CGIJCPNBKGK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CGIJCPNBKGK__BackingField = value;
		}
	}

	public GameObject OAKCLNHAKFA
	{
		[CompilerGenerated]
		get
		{
			return KGGGDAMIFPD__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KGGGDAMIFPD__BackingField = value;
		}
	}

	private event Action<float> KGOKMONJGJN;

	public event Action<float> KLBCMLBEECL
	{
		add
		{
			KGOKMONJGJN += value;
			value?.Invoke(LEKOCMOACED);
		}
		remove
		{
			KGOKMONJGJN -= value;
		}
	}

	[IteratorStateMachine(typeof(AMPFIIEICPF))]
	private IEnumerator FBEHIHODOAO(DarkTarkovWorldSubSceneParams GHOJPMBOCMK)
	{
		//yield-return decompiler failed: Could not find currentField
		return new AMPFIIEICPF(0)
		{
			_003C_003E4__this = this,
			subSceneParams = GHOJPMBOCMK
		};
	}

	private bool HBFMGDOMLEN(DynamicWorldSceneObject AJCECMHHPDG)
	{
		string tag = AJCECMHHPDG.tag;
		if (AJCECMHHPDG.layer == MEMNBOEEDNJ)
		{
			if (!(tag == "TransparentHigh"))
			{
				return tag == "Transparent";
			}
			return true;
		}
		return false;
	}

	[IteratorStateMachine(typeof(CAJCMNKELLJ))]
	private IEnumerator JKAICEGGKPB(DarkTarkovWorldSubSceneParams GHOJPMBOCMK)
	{
		//yield-return decompiler failed: Could not find currentField
		return new CAJCMNKELLJ(0)
		{
			_003C_003E4__this = this,
			subSceneParams = GHOJPMBOCMK
		};
	}

	private void FEPJJJOCBJG(uint JAMKKMFGNAI)
	{
		if (DOAFAJIDCBL.Remove(JAMKKMFGNAI))
		{
			BDELNOKIOCD();
		}
	}

	private void EKNLMAHKJJJ(HKCJGGPOCBM MFKMEHDOAHM)
	{
		IKNOCIGCPDI oEOKDLCHBEC = MFKMEHDOAHM.OEOKDLCHBEC;
		EIAOKMNMOJK fMFEGLDFNON = oEOKDLCHBEC.FMFEGLDFNON;
		switch (fMFEGLDFNON)
		{
		case EIAOKMNMOJK.Normal:
		case EIAOKMNMOJK.Floor:
		case EIAOKMNMOJK.DynamicDeport:
		case EIAOKMNMOJK.FurnitureBinding:
		{
			DynamicWorldSceneObject aJCECMHHPDG2 = oEOKDLCHBEC.AJCECMHHPDG;
			Transform nMMILDIJDLE = BNJAAPHKMFI(oEOKDLCHBEC.PKCDOAMKGCI);
			GameObject gameObject = HNGMIPAOACC(oEOKDLCHBEC.PDPDNNHGBML as GameObject, nMMILDIJDLE, DEOFNMNBAKN: false);
			if (gameObject == null)
			{
				LoggerHelper.Error("[DarKovStreamingWorld] GameObject asset is null! path:" + oEOKDLCHBEC.AJCECMHHPDG.assetPath);
				BDKJCLNIFDN(MFKMEHDOAHM, JJBNLNLGIHJ: true);
				break;
			}
			gameObject.name = aJCECMHHPDG2.name;
			gameObject.transform.position = aJCECMHHPDG2.position + oEOKDLCHBEC.NGGJIPMKALB;
			gameObject.transform.rotation = aJCECMHHPDG2.rotation;
			gameObject.transform.localScale = aJCECMHHPDG2.localScale;
			if (fMFEGLDFNON == EIAOKMNMOJK.DynamicDeport)
			{
				NJFDBKNHGFN(oEOKDLCHBEC, gameObject, MFKMEHDOAHM);
				BDKJCLNIFDN(MFKMEHDOAHM);
			}
			else
			{
				oEOKDLCHBEC.BJNGHCLFJAL = gameObject;
				ELIEDJJPLDA.Enqueue(MFKMEHDOAHM);
			}
			break;
		}
		case EIAOKMNMOJK.ColliderNode:
		{
			DynamicWorldSceneObject aJCECMHHPDG = oEOKDLCHBEC.AJCECMHHPDG;
			Transform transform = BNJAAPHKMFI(oEOKDLCHBEC.PKCDOAMKGCI);
			if (transform != null)
			{
				if (aJCECMHHPDG.boxColliders.Length != 0)
				{
					DynamicWorldBoxCollider dynamicWorldBoxCollider = aJCECMHHPDG.boxColliders[0];
					BoxCollider boxCollider = transform.gameObject.AddComponent<BoxCollider>();
					boxCollider.center = dynamicWorldBoxCollider.center + oEOKDLCHBEC.NGGJIPMKALB;
					boxCollider.size = dynamicWorldBoxCollider.size;
					transform.gameObject.layer = dynamicWorldBoxCollider.layer;
					transform.gameObject.tag = dynamicWorldBoxCollider.tag;
					oEOKDLCHBEC.PDPDNNHGBML = boxCollider;
				}
				oEOKDLCHBEC.IEELGIJIDAL = transform;
				NJFDBKNHGFN(oEOKDLCHBEC, null, MFKMEHDOAHM);
			}
			else
			{
				IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Streaming);
			}
			BDKJCLNIFDN(MFKMEHDOAHM);
			break;
		}
		default:
			LoggerHelper.Error($"[DarKovStreamingWorld] Resource type {fMFEGLDFNON} invalid!");
			BDKJCLNIFDN(MFKMEHDOAHM, JJBNLNLGIHJ: true);
			break;
		}
	}

	private int POBGEMAFEHA(int NDMBLPNMNBL, int CLHNCJEBHKA)
	{
		if (!BPPMBDJCKDF(CLHNCJEBHKA) || NDMBLPNMNBL < 0 || NDMBLPNMNBL >= FDBBDLAIEKO.Count)
		{
			return CLHNCJEBHKA;
		}
		int[] array = FDBBDLAIEKO.get_Item(NDMBLPNMNBL);
		if (array == null || CLHNCJEBHKA >= array.Length)
		{
			return CLHNCJEBHKA;
		}
		return array[CLHNCJEBHKA];
	}

	public void GCOIBHGFMOC()
	{
		if (!HBEMINHNHFF)
		{
			return;
		}
		APIGPEMABDD = false;
		HBEMINHNHFF = false;
		AFNAHKPHALP();
		OMLLIAFNJAH(DBJCGMKAEBJ);
		DBJCGMKAEBJ = null;
		OMLLIAFNJAH(INCFIHLLOAK);
		INCFIHLLOAK = null;
		foreach (IKNOCIGCPDI item in ONIOJKOMNFD)
		{
			DFBFPIPEODI.IMEHFOJFKKB?.DFOBGJBLJAF(item.BJNGHCLFJAL);
			LBHMPCELNMH(item);
		}
		if (ABGJACMKEDG != null)
		{
			Queue<HKCJGGPOCBM>[] aBGJACMKEDG = ABGJACMKEDG;
			for (int i = 0; i < aBGJACMKEDG.Length; i++)
			{
				foreach (HKCJGGPOCBM item2 in aBGJACMKEDG[i])
				{
					BDKJCLNIFDN(item2);
				}
			}
			ABGJACMKEDG = null;
		}
		while (ELIEDJJPLDA.Count > 0)
		{
			BDKJCLNIFDN(ELIEDJJPLDA.Dequeue());
		}
		DPBOCLCDNOA.Clear();
		IOJDPINCJAN.Clear();
		GJKIBNLLJBK.Clear();
		HLMGFOFOMCL.Clear();
		ABKCJBOAGIN.Clear();
		EMFIEHCPEEP.Clear();
		DBADMOIMKDO = 0;
		NHBNNMOANNM.Clear();
		if (ILHLIPGFOJC != null)
		{
			for (int j = 0; j < ILHLIPGFOJC.Length; j++)
			{
				FIPGNLKIBMH(j, EFAMAGKGPHI: true);
			}
		}
		ILHLIPGFOJC = null;
		IKPJKOEHJKC = null;
		PONGCBDMDEC = null;
		CDFMOJGEODH = null;
		FMOPFHFDGPP.Clear();
		PBKDMGDAEAO = 0;
		KOECJAPHEFN = false;
		CFOEJHMKICN = 0;
		DDPNMAENBOB.NIJCKENBIHJ();
		foreach (DynamicWorldSubSceneData item3 in MBAEEKNOBDC)
		{
			DEAGFOOGAHP(item3);
		}
		MBAEEKNOBDC.Clear();
		OFNLJOPPCGJ.Clear();
		FDBBDLAIEKO.Clear();
		PNDKFEIIMCF.Clear();
		ONIOJKOMNFD.GGMBBFPLMHH();
		HICCOKKPHLM.GGMBBFPLMHH();
		DMAIBPDOCDD.LPBPEDFIDJJ?.NIJCKENBIHJ();
		DOAFAJIDCBL.Clear();
		OILLHOBFABB.Clear();
		GHLDGNFDNHI.Clear();
		ALPFIFPGGFI.Clear();
		EDGOKEDAMII.Clear();
		FJDJDPAJHII = null;
		KGDLKONAFLG = null;
		JKBAEEENGOE = false;
		OMNBLDPFJBB = false;
		OLIFDENIPFO = false;
		FKGHJFCIDJK = false;
		MFGFKGBEEED = false;
		LEKOCMOACED = 0f;
		CJMEGKHCCIK = 0;
		NMIOGGBHJNO = -1f;
		OFIENLMHGHG = false;
		KGOKMONJGJN = null;
		KEIBNGKJPFN = string.Empty;
		CMIEALJIIDI(IMBDBDFDNLH: false);
	}

	private void MKJOIKMIHIF(HKCJGGPOCBM MFKMEHDOAHM)
	{
		IKNOCIGCPDI oEOKDLCHBEC = MFKMEHDOAHM.OEOKDLCHBEC;
		oEOKDLCHBEC.PKLHLHFFCLD = NOOPBJAPMDP.Loading;
		DynamicWorldSceneObject aJCECMHHPDG = oEOKDLCHBEC.AJCECMHHPDG;
		GAJCAICABIB<GameObject>(aJCECMHHPDG.assetPath, OGELGHBDDGK, MFKMEHDOAHM);
	}

	private T EOOJPPCBNLE<T>(string LJOKKHADJFE) where T : UnityEngine.Object
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000c: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_000c: Metadata token must be either a methoddef, memberref or methodspec*/;
	}

	private void IEEGIONEOLJ(int NNCCABNHDEN)
	{
		DMDKDJILIED = Mathf.Max(0, NNCCABNHDEN);
	}

	private float EHOAFMEKCJB(float NPCCFMGCDCI)
	{
		/*Error: stloc 48 (out-of-bounds)*/;
		if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void LCEHNHMPCPB(float PHLIBECGKMO)
	{
		JOHIMDAHPAK += PHLIBECGKMO;
		if (!(JOHIMDAHPAK < 1f))
		{
			float num = 1f / JOHIMDAHPAK;
			MCGIANBBKKA = (float)ALPMLPEMGNM * num;
			GBBJFHIDGGD = (float)PLHLLOFIDGD * num;
			BLPAILDBEEK = (float)FIGBIAFOLPA * num;
			ALPMLPEMGNM = 0;
			PLHLLOFIDGD = 0;
			FIGBIAFOLPA = 0;
			JOHIMDAHPAK = 0f;
		}
	}

	private int IOJBCMLHHCJ()
	{
		if (ILHLIPGFOJC == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < ILHLIPGFOJC.Length; i++)
		{
			if (ILHLIPGFOJC[i] != null)
			{
				num++;
			}
		}
		return num;
	}

	private bool ELKMOPIACNN(IKNOCIGCPDI OEOKDLCHBEC, int PEAPCMAPBDM, Vector3 OGLFKDNGCMG)
	{
		if (!JGHJELEKCBD(OGLFKDNGCMG, OEOKDLCHBEC))
		{
			switch (OEOKDLCHBEC.PKLHLHFFCLD)
			{
			case NOOPBJAPMDP.WaitForLoading:
				OEOKDLCHBEC.PKLHLHFFCLD = NOOPBJAPMDP.None;
				break;
			case NOOPBJAPMDP.Loading:
			case NOOPBJAPMDP.Loaded:
			case NOOPBJAPMDP.Instantiated:
				GHHCLDDNJHG(OEOKDLCHBEC);
				break;
			}
			return false;
		}
		HKCJGGPOCBM hKCJGGPOCBM = null;
		if (OEOKDLCHBEC.PKLHLHFFCLD == NOOPBJAPMDP.None || OEOKDLCHBEC.PKLHLHFFCLD == NOOPBJAPMDP.Loaded)
		{
			hKCJGGPOCBM = CHJPPFCFKII.JCOAMEFCCJG();
			hKCJGGPOCBM.OFEAMDIDEMG = Mathf.Clamp(PEAPCMAPBDM, 0, ABGJACMKEDG.Length - 1);
			hKCJGGPOCBM.OEOKDLCHBEC = OEOKDLCHBEC;
		}
		if (OEOKDLCHBEC.EPLCIGLPGNK)
		{
			OEOKDLCHBEC.EPLCIGLPGNK = false;
			DFOEBHCHGIL(OEOKDLCHBEC.IHCHOJFOAAJ);
			if (OEOKDLCHBEC.PKLHLHFFCLD == NOOPBJAPMDP.Loaded)
			{
				if (OEOKDLCHBEC.BJNGHCLFJAL != null)
				{
					BDKJCLNIFDN(hKCJGGPOCBM);
					return true;
				}
				LPIGDEPLAHA(hKCJGGPOCBM);
				return true;
			}
		}
		switch (OEOKDLCHBEC.PKLHLHFFCLD)
		{
		case NOOPBJAPMDP.None:
			if (hKCJGGPOCBM.OEOKDLCHBEC.FMFEGLDFNON == EIAOKMNMOJK.ColliderNode)
			{
				OEOKDLCHBEC.PKLHLHFFCLD = NOOPBJAPMDP.Loaded;
				LPIGDEPLAHA(hKCJGGPOCBM);
				return true;
			}
			OEOKDLCHBEC.PKLHLHFFCLD = NOOPBJAPMDP.WaitForLoading;
			LBFNCAODMPL(hKCJGGPOCBM);
			return true;
		default:
			return false;
		}
	}

	internal static void CMIEALJIIDI(bool IMBDBDFDNLH)
	{
		if (IMBDBDFDNLH)
		{
			KCAFHPALHMG();
		}
		else if (DFBFPIPEODI.IIIIEDEGGIB)
		{
			DFBFPIPEODI.FKBEHNIDJED("Streaming");
		}
	}

	private void AIBEEOBBHCP(out int NLPEHOHEPDA, out int CDAPCKLIBJH, out int GCAJMOKHHAG)
	{
		NLPEHOHEPDA = 0;
		CDAPCKLIBJH = 0;
		GCAJMOKHHAG = 0;
		if (CDFMOJGEODH == null)
		{
			return;
		}
		for (int i = 0; i < CDFMOJGEODH.Length; i++)
		{
			if (FMOPFHFDGPP.TryGetValue(i, out var value) && value > 0)
			{
				NLPEHOHEPDA++;
			}
			if (CDFMOJGEODH[i])
			{
				if (ILHLIPGFOJC[i] == null)
				{
					CDAPCKLIBJH++;
				}
				if (i < IKPJKOEHJKC.Length && IKPJKOEHJKC[i] == null)
				{
					GCAJMOKHHAG++;
				}
			}
		}
	}

	private float DIJKGLGPOBD(Vector3 OGLFKDNGCMG, IKNOCIGCPDI OEOKDLCHBEC)
	{
		Bounds bounds = OEOKDLCHBEC.AJCECMHHPDG.bounds;
		bounds.center += OEOKDLCHBEC.NGGJIPMKALB;
		OGLFKDNGCMG.y = bounds.center.y;
		if (!bounds.Contains(OGLFKDNGCMG))
		{
			return bounds.SqrDistance(OGLFKDNGCMG);
		}
		return 0f;
	}

	private void BDELNOKIOCD()
	{
		if (OMNBLDPFJBB)
		{
			return;
		}
		if (OLIFDENIPFO)
		{
			if (CJMEGKHCCIK > 0)
			{
				float dEFOAMHMDLH = Mathf.Clamp01((float)(CJMEGKHCCIK - DOAFAJIDCBL.Count) / (float)CJMEGKHCCIK);
				KKNECEEDAPJ(dEFOAMHMDLH);
			}
			return;
		}
		bool flag = Time.realtimeSinceStartup - LDBOKBOMJAH >= BLFOEJILJML.IKJHCIGIHIM;
		bool flag2 = Time.realtimeSinceStartup - LDBOKBOMJAH >= BLFOEJILJML.IKJHCIGIHIM * 2f;
		bool flag3 = AMMBLLJDIPI || DGIIJEDNGDA();
		if (CJMEGKHCCIK == 0)
		{
			if (flag3 | flag2)
			{
				JIANMBEOLKA(OKGCEAAKNGN: false);
			}
			return;
		}
		float dEFOAMHMDLH2 = Mathf.Clamp01((float)(CJMEGKHCCIK - DOAFAJIDCBL.Count) / (float)CJMEGKHCCIK);
		KKNECEEDAPJ(dEFOAMHMDLH2);
		bool flag4 = (DOAFAJIDCBL.Count == 0) & flag3;
		bool flag5 = flag && (!PFLCCIPFKPM() | flag2);
		if (flag4 | flag5)
		{
			if (flag5)
			{
				_ = DOAFAJIDCBL.Count;
				_ = 0;
			}
			JIANMBEOLKA(flag4);
		}
		else if (flag && !MFGFKGBEEED)
		{
			MFGFKGBEEED = true;
		}
	}

	private void KKNECEEDAPJ(float DEFOAMHMDLH)
	{
		if (!OMNBLDPFJBB && DEFOAMHMDLH >= 1f)
		{
			DEFOAMHMDLH = 0.99f;
		}
		LEKOCMOACED = Mathf.Clamp01(DEFOAMHMDLH);
		KGOKMONJGJN?.Invoke(LEKOCMOACED);
		if (OMNBLDPFJBB && LEKOCMOACED >= 1f && !OFIENLMHGHG)
		{
			OFIENLMHGHG = true;
			if (CHBCNNPCEDO.JEKKLONAJKK)
			{
				AIBEEOBBHCP(out var _, out var CDAPCKLIBJH, out var GCAJMOKHHAG);
				CHBCNNPCEDO.HOBPOADFJMG("stream-progress-complete", $"remain={DOAFAJIDCBL.Count} lmPending={CDAPCKLIBJH} smPending={GCAJMOKHHAG} | {IMIMLCLBJPO(HNGMNJAEIEH())}");
			}
		}
	}

	private void MMBBHIJAMJH(KCLIFHPKBBN JJDBINEHHEK)
	{
		JJDBINEHHEK.MAEBNHCGLEM(ECACABAAFDJ: false);
		if (!BLFOEJILJML.IBAJIGMAAML)
		{
			ICOEKCPEPHL(JJDBINEHHEK);
			return;
		}
		List<GNNICKPNGNH> cONMKNPOAPA = JJDBINEHHEK.CONMKNPOAPA;
		for (int i = 0; i < cONMKNPOAPA.Count; i++)
		{
			GNNICKPNGNH gNNICKPNGNH = cONMKNPOAPA.get_Item(i);
			switch (gNNICKPNGNH.JHCHFBNDCNJ.PKLHLHFFCLD)
			{
			case NOOPBJAPMDP.None:
				HGMDMIPABIM(gNNICKPNGNH);
				break;
			case NOOPBJAPMDP.WaitForLoading:
			case NOOPBJAPMDP.Loading:
			case NOOPBJAPMDP.Loaded:
				if (gNNICKPNGNH.DLNKEJMMKKI != JFNMGCDPOKC.AssetOnly)
				{
					KOCAIBIECHA(gNNICKPNGNH);
				}
				break;
			case NOOPBJAPMDP.Instantiated:
				KOCAIBIECHA(gNNICKPNGNH);
				break;
			}
		}
	}

	private void LBHMPCELNMH(IKNOCIGCPDI OEOKDLCHBEC)
	{
		if (OEOKDLCHBEC == null)
		{
			return;
		}
		ALPFIFPGGFI.Remove(OEOKDLCHBEC.IHCHOJFOAAJ);
		NOOPBJAPMDP pKLHLHFFCLD = OEOKDLCHBEC.PKLHLHFFCLD;
		if (pKLHLHFFCLD != NOOPBJAPMDP.Loaded && pKLHLHFFCLD != NOOPBJAPMDP.Instantiated)
		{
			return;
		}
		GameObject bJNGHCLFJAL = OEOKDLCHBEC.BJNGHCLFJAL;
		if (bJNGHCLFJAL != null)
		{
			if (OEOKDLCHBEC.IEELGIJIDAL != null)
			{
				Singleton<IMMEAJFCEDG>.Instance.JDBOBCBBAIE(OEOKDLCHBEC.IEELGIJIDAL.gameObject);
			}
			KHOGOMNDGLM(bJNGHCLFJAL);
			OEOKDLCHBEC.BJNGHCLFJAL = null;
		}
		DEAGFOOGAHP(OEOKDLCHBEC);
		OEOKDLCHBEC.PKLHLHFFCLD = NOOPBJAPMDP.None;
		OEOKDLCHBEC.EPLCIGLPGNK = false;
		FIGBIAFOLPA++;
	}

	private void HAFJNOMEEIJ(IKNOCIGCPDI OEOKDLCHBEC)
	{
	}

	private bool DGIIJEDNGDA()
	{
		Vector3 PLBJLNMMDCI;
		if (DMAIBPDOCDD.FFKGBEPHKJP != null)
		{
			return DMAIBPDOCDD.FFKGBEPHKJP.CGPOAPOLCBL(out PLBJLNMMDCI);
		}
		return false;
	}

	private string IMIMLCLBJPO(Vector3 FMDNJIILPDH)
	{
		int num = 0;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int num5 = 0;
		int num6 = 0;
		int num7 = 0;
		float num8 = BLFOEJILJML.LMMJDOEDDBL * BLFOEJILJML.LMMJDOEDDBL;
		foreach (IKNOCIGCPDI item in ONIOJKOMNFD)
		{
			if (item != null && !(DIJKGLGPOBD(FMDNJIILPDH, item) > num8))
			{
				num++;
				switch (item.PKLHLHFFCLD)
				{
				case NOOPBJAPMDP.Instantiated:
					num2++;
					break;
				case NOOPBJAPMDP.Loaded:
					num3++;
					break;
				case NOOPBJAPMDP.Loading:
					num4++;
					break;
				case NOOPBJAPMDP.WaitForLoading:
					num5++;
					break;
				case NOOPBJAPMDP.Failed:
					num7++;
					break;
				default:
					num6++;
					break;
				}
			}
		}
		return $"near(r={BLFOEJILJML.LMMJDOEDDBL:F0}) total={num} inst={num2} loaded={num3} loading={num4} wait={num5} none={num6} failed={num7}";
	}

	private void LPIGDEPLAHA(HKCJGGPOCBM MFKMEHDOAHM)
	{
		if (CEBHOKCPBFK(MFKMEHDOAHM.OEOKDLCHBEC))
		{
			ABGJACMKEDG[MFKMEHDOAHM.OFEAMDIDEMG].Enqueue(MFKMEHDOAHM);
			return;
		}
		bool flag = MFKMEHDOAHM.OEOKDLCHBEC.PDPDNNHGBML == null;
		if (flag)
		{
			LoggerHelper.Error("[DarKovStreamingWorld] GameObject asset is null! path:" + MFKMEHDOAHM.OEOKDLCHBEC.AJCECMHHPDG.assetPath);
		}
		BDKJCLNIFDN(MFKMEHDOAHM, flag);
	}

	private Transform BNJAAPHKMFI(string HMJBFGGCMLI, bool OAPGLONEPEF = false)
	{
		if (string.IsNullOrEmpty(HMJBFGGCMLI) || OAKCLNHAKFA == null)
		{
			return null;
		}
		if (!EMFIEHCPEEP.TryGetValue(HMJBFGGCMLI, out var value))
		{
			Transform transform = OAKCLNHAKFA.transform.Find(HMJBFGGCMLI);
			if (transform != null)
			{
				value = transform;
				EMFIEHCPEEP.Add(HMJBFGGCMLI, value);
			}
		}
		if ((value == null) & OAPGLONEPEF)
		{
			string[] array = HMJBFGGCMLI.Split(FOLNGIKNDAM.CKOIMEADDLI);
			if (array.Length > 1)
			{
				Transform transform2 = OAKCLNHAKFA.transform.Find(array[1]);
				GameObject gameObject = ((!(transform2 == null)) ? transform2.gameObject : new GameObject(array[1]));
				value = gameObject.transform;
				for (int i = 2; i < array.Length; i++)
				{
					string text = array[i];
					Transform transform3 = value.Find(text);
					if (transform3 == null)
					{
						transform3 = new GameObject(text).transform;
						transform3.SetParent(value);
					}
					value = transform3;
				}
				EMFIEHCPEEP.Add(HMJBFGGCMLI, value);
			}
		}
		return value;
	}

	[IteratorStateMachine(typeof(GPNEHHFKOKH))]
	private IEnumerator LBJMCAFFDOH(LEPEPFJPPPL EABKAOABJKM)
	{
		//yield-return decompiler failed: Could not find currentField
		return new GPNEHHFKOKH(0)
		{
			_003C_003E4__this = this,
			settingData = EABKAOABJKM
		};
	}

	private void GAJCAICABIB<T>(string LJOKKHADJFE, Action<string, UnityEngine.Object, object> JJKNCOLEFOO, object LCHDHKPOFMB = null) where T : UnityEngine.Object
	{
		if (string.IsNullOrEmpty(LJOKKHADJFE))
		{
			JJKNCOLEFOO?.Invoke(LJOKKHADJFE, null, LCHDHKPOFMB);
		}
		else
		{
			PBBDCHLHEGL.GAJCAICABIB<T>(LJOKKHADJFE, JJKNCOLEFOO, LCHDHKPOFMB);
		}
	}

	private bool PFLCCIPFKPM()
	{
		foreach (uint item in DOAFAJIDCBL)
		{
			if (ONIOJKOMNFD.EDDLDJKCKNA(item, out var OEOKDLCHBEC) && OEOKDLCHBEC != null)
			{
				NOOPBJAPMDP pKLHLHFFCLD = OEOKDLCHBEC.PKLHLHFFCLD;
				if ((uint)(pKLHLHFFCLD - 1) <= 2u)
				{
					return true;
				}
			}
		}
		return false;
	}

	private GNNICKPNGNH HDPNKBBJJAC()
	{
		while (NHBNNMOANNM.Count > 0)
		{
			GNNICKPNGNH gNNICKPNGNH = NHBNNMOANNM.Dequeue();
			if (gNNICKPNGNH?.JHCHFBNDCNJ != null && gNNICKPNGNH.JHCHFBNDCNJ.PKLHLHFFCLD == NOOPBJAPMDP.WaitForLoading)
			{
				return gNNICKPNGNH;
			}
		}
		return null;
	}

	private bool DPCLICKEKAG(Vector3 OGLFKDNGCMG)
	{
		if (DILNEBDMFNM == Vector3.negativeInfinity)
		{
			return true;
		}
		Vector3 vector = OGLFKDNGCMG - DILNEBDMFNM;
		vector.y = 0f;
		return vector.sqrMagnitude >= BLFOEJILJML.GFJAMDFNMIK * BLFOEJILJML.GFJAMDFNMIK;
	}

	private void DOPCKHKAKME(GNNICKPNGNH NMHIDLMLBHE)
	{
		IKNOCIGCPDI jHCHFBNDCNJ = NMHIDLMLBHE.JHCHFBNDCNJ;
		jHCHFBNDCNJ.PKLHLHFFCLD = NOOPBJAPMDP.Loading;
		GAJCAICABIB<GameObject>(jHCHFBNDCNJ.AJCECMHHPDG.assetPath, BHJFCCPDBID, NMHIDLMLBHE);
	}

	private void IBNMJNABIIJ(Vector3 OGLFKDNGCMG)
	{
		if (GHLDGNFDNHI.Count == 0)
		{
			return;
		}
		float num = BLFOEJILJML.ECBOJLBLJJI * BLFOEJILJML.ECBOJLBLJJI;
		EDGOKEDAMII.Clear();
		foreach (uint item in GHLDGNFDNHI)
		{
			if (!ONIOJKOMNFD.EDDLDJKCKNA(item, out var OEOKDLCHBEC) || OEOKDLCHBEC == null)
			{
				EDGOKEDAMII.Add(item);
				continue;
			}
			NOOPBJAPMDP pKLHLHFFCLD = OEOKDLCHBEC.PKLHLHFFCLD;
			GNNICKPNGNH NMHIDLMLBHE;
			if (pKLHLHFFCLD != NOOPBJAPMDP.Loading && pKLHLHFFCLD != NOOPBJAPMDP.Loaded && pKLHLHFFCLD != NOOPBJAPMDP.Instantiated)
			{
				EDGOKEDAMII.Add(item);
			}
			else if ((ONIOJKOMNFD.BMHOEJLHMHP <= 0 || !ONIOJKOMNFD.NNBDGEFNIIM(item, out NMHIDLMLBHE) || !NMHIDLMLBHE.ILNHCKCICPP) && BHANHLMCCBA(OGLFKDNGCMG, OEOKDLCHBEC) > num)
			{
				EDGOKEDAMII.Add(item);
			}
		}
		for (int i = 0; i < EDGOKEDAMII.Count; i++)
		{
			uint num2 = EDGOKEDAMII.get_Item(i);
			if (ONIOJKOMNFD.EDDLDJKCKNA(num2, out var OEOKDLCHBEC2) && OEOKDLCHBEC2 != null)
			{
				NOOPBJAPMDP pKLHLHFFCLD2 = OEOKDLCHBEC2.PKLHLHFFCLD;
				if (pKLHLHFFCLD2 == NOOPBJAPMDP.Loading || pKLHLHFFCLD2 == NOOPBJAPMDP.Loaded || pKLHLHFFCLD2 == NOOPBJAPMDP.Instantiated)
				{
					GHHCLDDNJHG(OEOKDLCHBEC2);
					continue;
				}
			}
			GHLDGNFDNHI.Remove(num2);
		}
	}

	private bool DBNHGJIGFKF(int NFLDKNHFPHP)
	{
		if (NFLDKNHFPHP < FMOPFHFDGPP.Count && FMOPFHFDGPP.get_Item(NFLDKNHFPHP) > 0)
		{
			FMOPFHFDGPP.get_Item(NFLDKNHFPHP)--;
			return true;
		}
		IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Streaming);
		return false;
	}

	private void DEAGFOOGAHP(IKNOCIGCPDI OEOKDLCHBEC)
	{
		if (OEOKDLCHBEC == null)
		{
			return;
		}
		EIAOKMNMOJK fMFEGLDFNON = OEOKDLCHBEC.FMFEGLDFNON;
		if (fMFEGLDFNON == EIAOKMNMOJK.ColliderNode)
		{
			DynamicWorldSceneObject aJCECMHHPDG = OEOKDLCHBEC.AJCECMHHPDG;
			if (aJCECMHHPDG != null && OEOKDLCHBEC.IEELGIJIDAL != null && HBFMGDOMLEN(aJCECMHHPDG))
			{
				Singleton<IMMEAJFCEDG>.Instance.JDBOBCBBAIE(OEOKDLCHBEC.IEELGIJIDAL.gameObject);
			}
			KHOGOMNDGLM(OEOKDLCHBEC.PDPDNNHGBML);
		}
		else
		{
			if (OEOKDLCHBEC.PKLHLHFFCLD == NOOPBJAPMDP.Instantiated && (fMFEGLDFNON == EIAOKMNMOJK.Normal || fMFEGLDFNON == EIAOKMNMOJK.Floor || fMFEGLDFNON == EIAOKMNMOJK.FurnitureBinding))
			{
				DynamicWorldSubObject[] subObjects = OEOKDLCHBEC.AJCECMHHPDG.subObjects;
				foreach (DynamicWorldSubObject dynamicWorldSubObject in subObjects)
				{
					FIPGNLKIBMH(POBGEMAFEHA(OEOKDLCHBEC.NDMBLPNMNBL, dynamicWorldSubObject.lightmapIndex));
				}
			}
			DEAGFOOGAHP(OEOKDLCHBEC.PDPDNNHGBML);
		}
		OEOKDLCHBEC.PDPDNNHGBML = null;
		OEOKDLCHBEC.IEELGIJIDAL = null;
	}

	private int CENEPDHHGAA(Vector3 OGLFKDNGCMG, bool CKPACDCCJFN, int GLCCCIMHHDB, bool NLENJNHBPJG)
	{
		int num = 0;
		GNNICKPNGNH NMHIDLMLBHE;
		while (num < GLCCCIMHHDB && (NLENJNHBPJG ? HICCOKKPHLM.BBOEDILOHCI(out NMHIDLMLBHE) : HICCOKKPHLM.HJAJCECDAGO(out NMHIDLMLBHE)))
		{
			if (NMHIDLMLBHE.JHCHFBNDCNJ != null)
			{
				bool flag = ((!BLFOEJILJML.IBAJIGMAAML || NMHIDLMLBHE.APDEAGJFCDI != NEGGPDNKCKO.Preload) ? HGINIINICBK(NMHIDLMLBHE, OGLFKDNGCMG) : HGMDMIPABIM(NMHIDLMLBHE));
				if ((CKPACDCCJFN & flag) && !DOAFAJIDCBL.Contains(NMHIDLMLBHE.JHCHFBNDCNJ.IHCHOJFOAAJ))
				{
					DOAFAJIDCBL.Add(NMHIDLMLBHE.JHCHFBNDCNJ.IHCHOJFOAAJ);
					CJMEGKHCCIK = DOAFAJIDCBL.Count;
				}
				if (flag)
				{
					num++;
				}
			}
		}
		return num;
	}

	private void LBFNCAODMPL(HKCJGGPOCBM MFKMEHDOAHM)
	{
		KOPONIJKAPL.Enqueue(MFKMEHDOAHM);
	}

	private void CDEFKLDLHCP(DarkTarkovWorldSubSceneParams GHOJPMBOCMK)
	{
		KEIBNGKJPFN = SceneManager.GetActiveScene().name;
		string path = GHOJPMBOCMK.path;
		if (GJNBHGPALAJ(path, out var FJFKMLFMALG, out var _))
		{
			DDPNMAENBOB.KEBEGKMBCCP(FJFKMLFMALG.lightingData);
		}
	}

	private void NJFDBKNHGFN(IKNOCIGCPDI OEOKDLCHBEC, GameObject BJNGHCLFJAL, HKCJGGPOCBM MFKMEHDOAHM)
	{
		OEOKDLCHBEC.BJNGHCLFJAL = BJNGHCLFJAL;
		OEOKDLCHBEC.PKLHLHFFCLD = NOOPBJAPMDP.Instantiated;
		PJHFABEPJEN(OEOKDLCHBEC);
		PLHLLOFIDGD++;
		DMDIHDFOCLC(OEOKDLCHBEC);
	}

	private void OPJIPECABAP(int IEELGIJIDAL)
	{
		if (IFHBIEPHKJI >= 0)
		{
			LGBGDDIOLKH = IFHBIEPHKJI;
			ILMMNJOJFLB = 0f;
		}
		IFHBIEPHKJI = IEELGIJIDAL;
		LNGNGKEFEMB = 0f;
		if (BLFOEJILJML.JODOCLCJALO && IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Streaming))
		{
			IReadOnlyList<KCLIFHPKBBN> readOnlyList = ONIOJKOMNFD.DHLHAGMDBOA;
			string arg = ((IEELGIJIDAL >= 0 && IEELGIJIDAL < readOnlyList.Count) ? readOnlyList.get_Item(IEELGIJIDAL).EIDIBPDDAPG.ToString("F1") : "none");
			LoggerHelper.Info($"[DarKovStreamingWorld] FarView level -> {arg} (index:{IEELGIJIDAL}, retiring:{LGBGDDIOLKH})");
		}
	}

	private Vector3 HNGMNJAEIEH()
	{
		if (DMAIBPDOCDD.FFKGBEPHKJP == null)
		{
			return Vector3.zero;
		}
		return DMAIBPDOCDD.FFKGBEPHKJP.HGIKCDLBACE;
	}

	private void BHJFCCPDBID(string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		if (DBADMOIMKDO > 0)
		{
			DBADMOIMKDO--;
		}
		if (LCHDHKPOFMB is GNNICKPNGNH { JHCHFBNDCNJ: not null, JHCHFBNDCNJ: var jHCHFBNDCNJ } gNNICKPNGNH)
		{
			if (BPNAMLNEDMJ == null)
			{
				LoggerHelper.Error("[DarKovStreamingWorld] Asset-only preload failed. path:" + LJOKKHADJFE);
				jHCHFBNDCNJ.PKLHLHFFCLD = NOOPBJAPMDP.Failed;
				OILLHOBFABB.Add(jHCHFBNDCNJ.IHCHOJFOAAJ);
				GHLDGNFDNHI.Remove(jHCHFBNDCNJ.IHCHOJFOAAJ);
				FEPJJJOCBJG(jHCHFBNDCNJ.IHCHOJFOAAJ);
				return;
			}
			if (!APIGPEMABDD)
			{
				GHLDGNFDNHI.Remove(jHCHFBNDCNJ.IHCHOJFOAAJ);
				DEAGFOOGAHP(BPNAMLNEDMJ);
				return;
			}
			jHCHFBNDCNJ.PDPDNNHGBML = BPNAMLNEDMJ;
			jHCHFBNDCNJ.PKLHLHFFCLD = NOOPBJAPMDP.Loaded;
			GHLDGNFDNHI.Add(jHCHFBNDCNJ.IHCHOJFOAAJ);
			if (gNNICKPNGNH.IKOGNMIFGAG && !jHCHFBNDCNJ.EPLCIGLPGNK)
			{
				gNNICKPNGNH.IKOGNMIFGAG = false;
				HKCJGGPOCBM hKCJGGPOCBM = CHJPPFCFKII.JCOAMEFCCJG();
				hKCJGGPOCBM.OFEAMDIDEMG = Mathf.Clamp(gNNICKPNGNH.GMMDDKGEFAI, 0, ABGJACMKEDG.Length - 1);
				hKCJGGPOCBM.OEOKDLCHBEC = jHCHFBNDCNJ;
				LPIGDEPLAHA(hKCJGGPOCBM);
			}
			else if (!jHCHFBNDCNJ.EPLCIGLPGNK)
			{
				ALPFIFPGGFI.Add(jHCHFBNDCNJ.IHCHOJFOAAJ);
			}
		}
		else if (BPNAMLNEDMJ != null)
		{
			DEAGFOOGAHP(BPNAMLNEDMJ);
		}
	}

	public bool MEOBLCMHHAA(Vector3 PLBJLNMMDCI)
	{
		if (!HBEMINHNHFF || !APIGPEMABDD)
		{
			return true;
		}
		if (!OMNBLDPFJBB)
		{
			return false;
		}
		float num = BLFOEJILJML.GBNJHMFONDO * BLFOEJILJML.GBNJHMFONDO;
		IReadOnlyList<GNNICKPNGNH> readOnlyList = ONIOJKOMNFD.CONMKNPOAPA;
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			IKNOCIGCPDI iKNOCIGCPDI = readOnlyList.get_Item(i)?.JHCHFBNDCNJ;
			if (iKNOCIGCPDI != null && !(DIJKGLGPOBD(PLBJLNMMDCI, iKNOCIGCPDI) > num) && iKNOCIGCPDI.PKLHLHFFCLD != NOOPBJAPMDP.Instantiated && iKNOCIGCPDI.PKLHLHFFCLD != NOOPBJAPMDP.Failed)
			{
				return false;
			}
		}
		return true;
	}

	private void DELOJHBAKJB(Vector3 OGLFKDNGCMG, float PHLIBECGKMO, bool CKPACDCCJFN)
	{
		IReadOnlyList<KCLIFHPKBBN> readOnlyList = ONIOJKOMNFD.DHLHAGMDBOA;
		if (readOnlyList.Count == 0)
		{
			return;
		}
		PHLIBECGKMO = Mathf.Clamp(PHLIBECGKMO, 0f, 0.5f);
		int num = -1;
		bool oJBBLNOMGBL = BLFOEJILJML.OJBBLNOMGBL;
		if (oJBBLNOMGBL)
		{
			if (!DGIIJEDNGDA())
			{
				return;
			}
			float y = OGLFKDNGCMG.y;
			for (int i = 0; i < readOnlyList.Count && !(readOnlyList.get_Item(i).EIDIBPDDAPG > y); i++)
			{
				num = i;
			}
		}
		if (num > IFHBIEPHKJI)
		{
			OPJIPECABAP(num);
		}
		else if (num < IFHBIEPHKJI)
		{
			float num2 = readOnlyList.get_Item(IFHBIEPHKJI).EIDIBPDDAPG - BLFOEJILJML.HAENONDPOBG;
			if (!oJBBLNOMGBL || OGLFKDNGCMG.y < num2)
			{
				LNGNGKEFEMB += PHLIBECGKMO;
				if (!oJBBLNOMGBL || LNGNGKEFEMB >= BLFOEJILJML.FKAMNHJKJNM)
				{
					OPJIPECABAP(num);
				}
			}
			else
			{
				LNGNGKEFEMB = 0f;
			}
		}
		else
		{
			LNGNGKEFEMB = 0f;
		}
		if (LGBGDDIOLKH >= 0)
		{
			ILMMNJOJFLB += PHLIBECGKMO;
			if (IFHBIEPHKJI < 0 || readOnlyList.get_Item(IFHBIEPHKJI).MODNFMELMLK || ILMMNJOJFLB >= BLFOEJILJML.FKAMNHJKJNM)
			{
				LGBGDDIOLKH = -1;
			}
		}
		for (int j = 0; j < readOnlyList.Count; j++)
		{
			KCLIFHPKBBN jJDBINEHHEK = readOnlyList.get_Item(j);
			if (j == IFHBIEPHKJI)
			{
				BNPBKNPKKLI(jJDBINEHHEK, OGLFKDNGCMG, CKPACDCCJFN);
			}
			else if (j != LGBGDDIOLKH)
			{
				if (FMBKOMKKELF(j))
				{
					MMBBHIJAMJH(jJDBINEHHEK);
				}
				else
				{
					ICOEKCPEPHL(jJDBINEHHEK);
				}
			}
		}
	}

	private void EIDMLGPOCPH(string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		if (!(BPNAMLNEDMJ == null))
		{
			Texture2D texture2D = (Texture2D)BPNAMLNEDMJ;
			int num = (int)LCHDHKPOFMB;
			if (APIGPEMABDD && FMOPFHFDGPP.get_Item(num) > 0)
			{
				PONGCBDMDEC[num + PBKDMGDAEAO].shadowMask = texture2D;
				IKPJKOEHJKC[num] = texture2D;
				KOECJAPHEFN = true;
				IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Streaming);
			}
			else
			{
				DEAGFOOGAHP(BPNAMLNEDMJ);
			}
		}
	}

	private bool DEGNJPDCABC(Vector3 OGLFKDNGCMG, bool CKPACDCCJFN)
	{
		int num = (CKPACDCCJFN ? BLFOEJILJML.LGFPEAEBOJA : BLFOEJILJML.CJKBJEDOJDM);
		if (!CKPACDCCJFN || !HICCOKKPHLM.DGNIOFIBODL)
		{
			HICCOKKPHLM.GEGFLMJOMEL(ONIOJKOMNFD, OGLFKDNGCMG, KGDLKONAFLG, GPKJBAILKPC, FJDJDPAJHII, BLFOEJILJML, CKPACDCCJFN);
		}
		int num2 = Mathf.Clamp(Mathf.CeilToInt((float)num * BLFOEJILJML.AFEMGOMFJEG), 0, num);
		int gLCCCIMHHDB = num - num2;
		int num3 = CENEPDHHGAA(OGLFKDNGCMG, CKPACDCCJFN, num2, NLENJNHBPJG: true);
		int num4 = CENEPDHHGAA(OGLFKDNGCMG, CKPACDCCJFN, gLCCCIMHHDB, NLENJNHBPJG: false);
		int num5 = num - num3 - num4;
		if (num5 > 0)
		{
			num4 += CENEPDHHGAA(OGLFKDNGCMG, CKPACDCCJFN, num5, NLENJNHBPJG: false);
		}
		num5 = num - num3 - num4;
		if (num5 > 0)
		{
			num3 += CENEPDHHGAA(OGLFKDNGCMG, CKPACDCCJFN, num5, NLENJNHBPJG: true);
		}
		if (CKPACDCCJFN)
		{
			CJMEGKHCCIK = DOAFAJIDCBL.Count;
		}
		return HICCOKKPHLM.DGNIOFIBODL;
	}

	private void GHHCLDDNJHG(IKNOCIGCPDI OEOKDLCHBEC, bool GIKMCMAKBPP = false)
	{
		OEOKDLCHBEC.EPLCIGLPGNK = true;
		uint iHCHOJFOAAJ = OEOKDLCHBEC.IHCHOJFOAAJ;
		if (GIKMCMAKBPP)
		{
			if (HLMGFOFOMCL.TryGetValue(iHCHOJFOAAJ, out var value))
			{
				GJKIBNLLJBK.Remove(value.ILFFKAOMCNN);
				HLMGFOFOMCL.Remove(iHCHOJFOAAJ);
				EAKBHNNDICE.HCCMAMLINFC(value);
			}
			ABKCJBOAGIN.Add(iHCHOJFOAAJ);
			return;
		}
		long ticks = DateTime.Now.Ticks;
		ABKCJBOAGIN.Remove(iHCHOJFOAAJ);
		if (HLMGFOFOMCL.TryGetValue(iHCHOJFOAAJ, out var value2))
		{
			value2.KHHCKKJBDGL = ticks;
			GJKIBNLLJBK.Remove(value2.ILFFKAOMCNN);
			GJKIBNLLJBK.AddLast(value2.ILFFKAOMCNN);
			return;
		}
		value2 = EAKBHNNDICE.JCOAMEFCCJG();
		if (value2.ILFFKAOMCNN == null)
		{
			value2.ILFFKAOMCNN = new LinkedListNode<uint>(iHCHOJFOAAJ);
		}
		value2.ILFFKAOMCNN.Value = iHCHOJFOAAJ;
		value2.KHHCKKJBDGL = ticks;
		value2.JAMKKMFGNAI = iHCHOJFOAAJ;
		GJKIBNLLJBK.AddLast(value2.ILFFKAOMCNN);
		HLMGFOFOMCL.Add(iHCHOJFOAAJ, value2);
	}

	private void BDKJCLNIFDN(HKCJGGPOCBM MFKMEHDOAHM, bool JJBNLNLGIHJ = false)
	{
		if (MFKMEHDOAHM != null)
		{
			if (JJBNLNLGIHJ)
			{
				GHHCLDDNJHG(MFKMEHDOAHM.OEOKDLCHBEC);
			}
			MFKMEHDOAHM.GGMBBFPLMHH();
			CHJPPFCFKII.HCCMAMLINFC(MFKMEHDOAHM);
		}
	}

	private bool JGHJELEKCBD(Vector3 OGLFKDNGCMG, IKNOCIGCPDI OEOKDLCHBEC)
	{
		if (!ONIOJKOMNFD.NNBDGEFNIIM(OEOKDLCHBEC.IHCHOJFOAAJ, out var NMHIDLMLBHE))
		{
			return false;
		}
		if (NMHIDLMLBHE.NBIJBKOMFGL)
		{
			return true;
		}
		if (NMHIDLMLBHE.ILNHCKCICPP)
		{
			return true;
		}
		return BHANHLMCCBA(OGLFKDNGCMG, OEOKDLCHBEC) <= BLFOEJILJML.KCNEIIEAOEI * BLFOEJILJML.KCNEIIEAOEI;
	}

	private bool LPBMCFJHPOB(IKNOCIGCPDI OEOKDLCHBEC)
	{
		if (!(OEOKDLCHBEC.PDPDNNHGBML != null))
		{
			return OEOKDLCHBEC.FMFEGLDFNON == EIAOKMNMOJK.ColliderNode;
		}
		return true;
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return GetEnumerator();
	}

	private int LJOAHJJMJJI()
	{
		if (ABGJACMKEDG == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < ABGJACMKEDG.Length; i++)
		{
			num += ABGJACMKEDG[i].Count;
		}
		return num;
	}

	public BCJCHKGBMGH(PCHOFADHCDA OHOBGIGFMNL)
	{
		BLFOEJILJML = ((OHOBGIGFMNL != null) ? OHOBGIGFMNL.MIAONEDPMMA() : PCHOFADHCDA.CAPOIBMIJAF.MIAONEDPMMA());
		BLFOEJILJML.BDOIKGFFFLP();
	}

	private float EBGMJPPOKHE(float NPCCFMGCDCI)
	{
		/*Error: stloc 48 (out-of-bounds)*/;
		if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private void DEAGFOOGAHP(UnityEngine.Object BPNAMLNEDMJ)
	{
		PBBDCHLHEGL.DEAGFOOGAHP(BPNAMLNEDMJ);
	}

	private void EDDLGKDJBCC(JADIJAPIAKC AJNKAABOAIP)
	{
		int count = AJNKAABOAIP.ELCAAHLFOIA.Count;
		if (ILHLIPGFOJC == null)
		{
			LightmapData[] lightmaps = LightmapSettings.lightmaps;
			LightmapSettings.lightmapsMode = AJNKAABOAIP.DIMIACPONEP;
			ILHLIPGFOJC = new Texture2D[count];
			IKPJKOEHJKC = new Texture2D[AJNKAABOAIP.DKIGPOGNBIG.Count];
			CDFMOJGEODH = new bool[count];
			PONGCBDMDEC = new LightmapData[count + PBKDMGDAEAO];
			for (int i = 0; i < PBKDMGDAEAO; i++)
			{
				PONGCBDMDEC[i] = lightmaps[i];
			}
			for (int j = PBKDMGDAEAO; j < PONGCBDMDEC.Length; j++)
			{
				PONGCBDMDEC[j] = new LightmapData();
				FMOPFHFDGPP.Add(j - PBKDMGDAEAO, 0);
			}
		}
		else if (ILHLIPGFOJC.Length < count)
		{
			Texture2D[] array = new Texture2D[count];
			Texture2D[] array2 = new Texture2D[AJNKAABOAIP.DKIGPOGNBIG.Count];
			bool[] array3 = new bool[count];
			LightmapData[] array4 = new LightmapData[count + PBKDMGDAEAO];
			Array.Copy(ILHLIPGFOJC, array, ILHLIPGFOJC.Length);
			Array.Copy(IKPJKOEHJKC, array2, IKPJKOEHJKC.Length);
			Array.Copy(CDFMOJGEODH, array3, CDFMOJGEODH.Length);
			Array.Copy(PONGCBDMDEC, array4, PONGCBDMDEC.Length);
			for (int k = PONGCBDMDEC.Length; k < array4.Length; k++)
			{
				array4[k] = new LightmapData();
				FMOPFHFDGPP.Add(k - PBKDMGDAEAO, 0);
			}
			ILHLIPGFOJC = array;
			IKPJKOEHJKC = array2;
			CDFMOJGEODH = array3;
			PONGCBDMDEC = array4;
		}
	}

	public void FKDOOALMKCI(Vector3? PLBJLNMMDCI)
	{
		if (KGDLKONAFLG.HasValue != PLBJLNMMDCI.HasValue || (PLBJLNMMDCI.HasValue && !(KGDLKONAFLG.Value == PLBJLNMMDCI.Value)))
		{
			KGDLKONAFLG = PLBJLNMMDCI;
			FKGHJFCIDJK = true;
			PPHKFHFJGHE = float.MaxValue;
		}
	}

	private HKCJGGPOCBM EBJDCHAGEEO()
	{
		while (KOPONIJKAPL.Count > 0)
		{
			HKCJGGPOCBM hKCJGGPOCBM = KOPONIJKAPL.Dequeue();
			if (OCNFLODLIEG(hKCJGGPOCBM.OEOKDLCHBEC))
			{
				return hKCJGGPOCBM;
			}
			BDKJCLNIFDN(hKCJGGPOCBM);
		}
		return null;
	}

	private void ODCJBPEBBGA(Transform NMMILDIJDLE, int KABDNJFGKME, ref int FFNKEICNBLN)
	{
		int childCount = NMMILDIJDLE.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = NMMILDIJDLE.GetChild(i);
			if (KCLIFHPKBBN.PMBBHAOHAAL(child.name))
			{
				FCMACFBLCLC(child, ref FFNKEICNBLN);
			}
			else if (KABDNJFGKME + 1 < 4)
			{
				ODCJBPEBBGA(child, KABDNJFGKME + 1, ref FFNKEICNBLN);
			}
		}
	}

	private void NKNEIOMHCII(LEPEPFJPPPL EABKAOABJKM)
	{
		APIGPEMABDD = true;
		PPHKFHFJGHE = float.MaxValue;
		IDIFDAKBCOE = EABKAOABJKM.NKAPEHMHMDB;
		OAKCLNHAKFA = EABKAOABJKM.GCMJDPMOHGA;
		BLFOEJILJML = ((BLFOEJILJML != null) ? BLFOEJILJML.MIAONEDPMMA() : PCHOFADHCDA.CAPOIBMIJAF.MIAONEDPMMA());
		BLFOEJILJML.BDOIKGFFFLP();
		ONIOJKOMNFD.GGMBBFPLMHH();
		HICCOKKPHLM.GGMBBFPLMHH();
		DOAFAJIDCBL.Clear();
		OILLHOBFABB.Clear();
		GHLDGNFDNHI.Clear();
		ALPFIFPGGFI.Clear();
		EDGOKEDAMII.Clear();
		CJMEGKHCCIK = 0;
		LEKOCMOACED = 0f;
		OMNBLDPFJBB = false;
		OLIFDENIPFO = false;
		FKGHJFCIDJK = false;
		MFGFKGBEEED = false;
		AMMBLLJDIPI = false;
		JKBAEEENGOE = false;
		DILNEBDMFNM = Vector3.negativeInfinity;
		GPKJBAILKPC = Vector3.zero;
		FJDJDPAJHII = null;
		KGDLKONAFLG = null;
		LDBOKBOMJAH = Time.realtimeSinceStartup;
		NMIOGGBHJNO = -1f;
		OFIENLMHGHG = false;
		DBADMOIMKDO = 0;
		NHBNNMOANNM.Clear();
		NMNCAAENCJI(BLFOEJILJML.CMKCHAGNHIB);
		IEEGIONEOLJ(BLFOEJILJML.NOJCBIGOPFN);
		OJKCPAMCIAD();
		CMIEALJIIDI(IMBDBDFDNLH: true);
		NKMINFOBHHC();
		FIPFBOJPFNF();
		KKNECEEDAPJ(0f);
	}

	private void FIPFBOJPFNF()
	{
		ALPMLPEMGNM = 0;
		PLHLLOFIDGD = 0;
		FIGBIAFOLPA = 0;
		JOHIMDAHPAK = 0f;
		MCGIANBBKKA = 0f;
		GBBJFHIDGGD = 0f;
		BLPAILDBEEK = 0f;
		LJJBGOKDDMF = 0f;
	}

	private bool HGMDMIPABIM(GNNICKPNGNH NMHIDLMLBHE)
	{
		IKNOCIGCPDI jHCHFBNDCNJ = NMHIDLMLBHE.JHCHFBNDCNJ;
		NMHIDLMLBHE.DLNKEJMMKKI = JFNMGCDPOKC.AssetOnly;
		if (jHCHFBNDCNJ.FMFEGLDFNON == EIAOKMNMOJK.ColliderNode)
		{
			return false;
		}
		if (jHCHFBNDCNJ.EPLCIGLPGNK)
		{
			jHCHFBNDCNJ.EPLCIGLPGNK = false;
			DFOEBHCHGIL(jHCHFBNDCNJ.IHCHOJFOAAJ);
		}
		switch (jHCHFBNDCNJ.PKLHLHFFCLD)
		{
		case NOOPBJAPMDP.None:
		case NOOPBJAPMDP.Failed:
			if (BLFOEJILJML.NIKPPKAKPKA > 0 && ALPFIFPGGFI.Count + NHBNNMOANNM.Count >= BLFOEJILJML.NIKPPKAKPKA)
			{
				return false;
			}
			jHCHFBNDCNJ.PKLHLHFFCLD = NOOPBJAPMDP.WaitForLoading;
			NMHIDLMLBHE.IKOGNMIFGAG = false;
			GHLDGNFDNHI.Add(jHCHFBNDCNJ.IHCHOJFOAAJ);
			AGCDLNJLNIK(NMHIDLMLBHE);
			return true;
		default:
			return false;
		}
	}

	private void BHKGNAJANCA()
	{
		Vector3 oGLFKDNGCMG = HNGMNJAEIEH();
		NGIILJCIKGI();
		OLIFDENIPFO = DEGNJPDCABC(oGLFKDNGCMG, CKPACDCCJFN: true);
		PPHKFHFJGHE = 0f;
		BDELNOKIOCD();
		if (BLFOEJILJML.JODOCLCJALO && IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Streaming))
		{
			LoggerHelper.Info($"[DarKovStreamingWorld] Initialized index. Resources:{ONIOJKOMNFD.PLOJGEPEHHL} Required:{ONIOJKOMNFD.MNNAJCJBGPO} Initial:{CJMEGKHCCIK} Failed:{OILLHOBFABB.Count} RefPoint:({oGLFKDNGCMG.x:F1},{oGLFKDNGCMG.y:F1},{oGLFKDNGCMG.z:F1})");
		}
	}

	private bool FMBKOMKKELF(int JFDBEBMJNEE)
	{
		if (IFHBIEPHKJI < 0)
		{
			return JFDBEBMJNEE == 0;
		}
		if (JFDBEBMJNEE != IFHBIEPHKJI - 1)
		{
			return JFDBEBMJNEE == IFHBIEPHKJI + 1;
		}
		return true;
	}

	private Coroutine IKHAPCFFJFC(IEnumerator EEPBANFOHEC)
	{
		if (GameRoot.Instance != null)
		{
			return GameRoot.Instance.StartCoroutineSys(EEPBANFOHEC);
		}
		LoggerHelper.Error("[DarKovStreamingWorld] GameRoot is null!");
		return null;
	}

	private bool OCNFLODLIEG(IKNOCIGCPDI OEOKDLCHBEC)
	{
		return OEOKDLCHBEC.PKLHLHFFCLD == NOOPBJAPMDP.WaitForLoading;
	}

	private void MBGCILPMAKI(IKNOCIGCPDI OEOKDLCHBEC)
	{
		if (OEOKDLCHBEC != null && !(OEOKDLCHBEC.BJNGHCLFJAL == null))
		{
			GameObject bJNGHCLFJAL = OEOKDLCHBEC.BJNGHCLFJAL;
			if (IOJDPINCJAN.Add(bJNGHCLFJAL))
			{
				DPBOCLCDNOA.Enqueue(new OHDAPDDPACO(OEOKDLCHBEC, bJNGHCLFJAL));
			}
		}
	}

	private void DMDIHDFOCLC(IKNOCIGCPDI OEOKDLCHBEC)
	{
		if (OEOKDLCHBEC != null)
		{
			GHLDGNFDNHI.Add(OEOKDLCHBEC.IHCHOJFOAAJ);
		}
		FEPJJJOCBJG(OEOKDLCHBEC.IHCHOJFOAAJ);
		CMIEALJIIDI(IMBDBDFDNLH: true);
		DFBFPIPEODI.IMEHFOJFKKB?.NIJKPDDCJOL(OEOKDLCHBEC.BJNGHCLFJAL);
		MBGCILPMAKI(OEOKDLCHBEC);
		DMAIBPDOCDD.LPBPEDFIDJJ?.EEEIBOMBNPL(OEOKDLCHBEC);
	}

	private void AGCDLNJLNIK(GNNICKPNGNH NMHIDLMLBHE)
	{
		NHBNNMOANNM.Enqueue(NMHIDLMLBHE);
	}

	private bool PHELEHOEKKE(int NFLDKNHFPHP)
	{
		JADIJAPIAKC dDPNMAENBOB = DDPNMAENBOB;
		EDDLGKDJBCC(dDPNMAENBOB);
		bool flag = IECKAILGAKP(NFLDKNHFPHP);
		if (flag && ILHLIPGFOJC[NFLDKNHFPHP] == null && !CDFMOJGEODH[NFLDKNHFPHP])
		{
			GAJCAICABIB<Texture2D>(dDPNMAENBOB.ELCAAHLFOIA.get_Item(NFLDKNHFPHP), DHJFKGNGOPP, NFLDKNHFPHP);
			GAJCAICABIB<Texture2D>(dDPNMAENBOB.DKIGPOGNBIG.get_Item(NFLDKNHFPHP), EIDMLGPOCPH, NFLDKNHFPHP);
			CDFMOJGEODH[NFLDKNHFPHP] = true;
		}
		return flag;
	}

	public void Update(float PHLIBECGKMO)
	{
		if (!HBEMINHNHFF || !APIGPEMABDD)
		{
			return;
		}
		HPHBGPNACLN();
		PIOHHLMNIIF();
		LCEHNHMPCPB(PHLIBECGKMO);
		if (NMIOGGBHJNO > 0f && Time.realtimeSinceStartup >= NMIOGGBHJNO)
		{
			NMIOGGBHJNO = -1f;
			KKNECEEDAPJ(1f);
		}
		if (!OMNBLDPFJBB)
		{
			if (!AMMBLLJDIPI && DGIIJEDNGDA())
			{
				AMMBLLJDIPI = true;
				OLIFDENIPFO = true;
				PPHKFHFJGHE = float.MaxValue;
				CHBCNNPCEDO.HOBPOADFJMG("stream-init-ref-resolved", $"ref={HNGMNJAEIEH()} rebuildInitialSet=true");
			}
			PPHKFHFJGHE += PHLIBECGKMO;
			if (OLIFDENIPFO && PPHKFHFJGHE >= BLFOEJILJML.FGIMKIABEOC)
			{
				Vector3 oGLFKDNGCMG = HNGMNJAEIEH();
				NGIILJCIKGI();
				OLIFDENIPFO = DEGNJPDCABC(oGLFKDNGCMG, CKPACDCCJFN: true);
				PPHKFHFJGHE = 0f;
			}
			DELOJHBAKJB(HNGMNJAEIEH(), PHLIBECGKMO, CKPACDCCJFN: true);
			BDELNOKIOCD();
		}
		if (!JKBAEEENGOE)
		{
			return;
		}
		PPHKFHFJGHE += PHLIBECGKMO;
		if (PPHKFHFJGHE < BLFOEJILJML.FGIMKIABEOC)
		{
			return;
		}
		Vector3 vector = HNGMNJAEIEH();
		DELOJHBAKJB(vector, PPHKFHFJGHE, CKPACDCCJFN: false);
		if (FKGHJFCIDJK || DPCLICKEKAG(vector))
		{
			if (!FKGHJFCIDJK && DILNEBDMFNM != Vector3.negativeInfinity)
			{
				Vector3 vector2 = vector - DILNEBDMFNM;
				vector2.y = 0f;
				if (vector2.sqrMagnitude > 0.0001f)
				{
					GPKJBAILKPC = vector2.normalized;
				}
			}
			NGIILJCIKGI();
			FKGHJFCIDJK = DEGNJPDCABC(vector, CKPACDCCJFN: false);
			IBNMJNABIIJ(vector);
			DILNEBDMFNM = vector;
		}
		PPHKFHFJGHE = 0f;
	}

	public bool EDDLDJKCKNA(uint IHCHOJFOAAJ, out IKNOCIGCPDI OEOKDLCHBEC)
	{
		return ONIOJKOMNFD.EDDLDJKCKNA(IHCHOJFOAAJ, out OEOKDLCHBEC);
	}

	private IKNOCIGCPDI BBHDNDKLNJE(long KHKEMDLALPD)
	{
		using (HashSet<uint>.Enumerator enumerator = ABKCJBOAGIN.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				uint current = enumerator.Current;
				ONIOJKOMNFD.EDDLDJKCKNA(current, out var OEOKDLCHBEC);
				DFOEBHCHGIL(current);
				return OEOKDLCHBEC;
			}
		}
		long cGDPDPKBHHK = CGDPDPKBHHK;
		bool flag = DMDKDJILIED > 0 && HLMGFOFOMCL.Count > DMDKDJILIED;
		LinkedListNode<uint> linkedListNode = GJKIBNLLJBK.First;
		while (linkedListNode != null)
		{
			uint value = linkedListNode.Value;
			if (HLMGFOFOMCL.TryGetValue(value, out var value2))
			{
				if (flag || KHKEMDLALPD - value2.KHHCKKJBDGL > cGDPDPKBHHK)
				{
					ONIOJKOMNFD.EDDLDJKCKNA(value, out var OEOKDLCHBEC2);
					DFOEBHCHGIL(value);
					return OEOKDLCHBEC2;
				}
				return null;
			}
			linkedListNode = linkedListNode.Next;
			DFOEBHCHGIL(value);
		}
		return null;
	}

	private void KHDOPJMABBJ(float KGHIBPLKLGD)
	{
	}

	private void NKMINFOBHHC()
	{
	}

	private void KHOGOMNDGLM(UnityEngine.Object BPNAMLNEDMJ)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error near IL_0003: Unknown opcode: 0xCD*/;
	}

	private GameObject HNGMIPAOACC(GameObject PLCBPNIOECB, Transform NMMILDIJDLE, bool DEOFNMNBAKN)
	{
		if (PLCBPNIOECB == null)
		{
			return null;
		}
		return UnityEngine.Object.Instantiate(PLCBPNIOECB, NMMILDIJDLE, DEOFNMNBAKN);
	}

	public float NCIENPAAGMB(int JFDBEBMJNEE)
	{
		IReadOnlyList<KCLIFHPKBBN> readOnlyList = ONIOJKOMNFD.DHLHAGMDBOA;
		if (JFDBEBMJNEE < 0 || JFDBEBMJNEE >= readOnlyList.Count)
		{
			return 0f;
		}
		return readOnlyList.get_Item(JFDBEBMJNEE).EIDIBPDDAPG;
	}

	private void NMNCAAENCJI(float GBCDHGCNHLD)
	{
		CGDPDPKBHHK = (long)(GBCDHGCNHLD * 10000000f);
	}

	private void ICOEKCPEPHL(KCLIFHPKBBN JJDBINEHHEK)
	{
		JJDBINEHHEK.MAEBNHCGLEM(ECACABAAFDJ: false);
		List<GNNICKPNGNH> cONMKNPOAPA = JJDBINEHHEK.CONMKNPOAPA;
		for (int i = 0; i < cONMKNPOAPA.Count; i++)
		{
			KOCAIBIECHA(cONMKNPOAPA.get_Item(i));
		}
	}

	private void DFOEBHCHGIL(uint JAMKKMFGNAI)
	{
		HAPIHPBIJLG value;
		if (ABKCJBOAGIN.Contains(JAMKKMFGNAI))
		{
			ABKCJBOAGIN.Remove(JAMKKMFGNAI);
		}
		else if (HLMGFOFOMCL.TryGetValue(JAMKKMFGNAI, out value))
		{
			GJKIBNLLJBK.Remove(value.ILFFKAOMCNN);
			HLMGFOFOMCL.Remove(JAMKKMFGNAI);
			EAKBHNNDICE.HCCMAMLINFC(value);
		}
	}

	[IteratorStateMachine(typeof(PEJBADIDJJJ))]
	private IEnumerator JMONEJINMLP(DarkTarkovWorldSubSceneParams GHOJPMBOCMK)
	{
		//yield-return decompiler failed: Could not find currentField
		return new PEJBADIDJJJ(0)
		{
			_003C_003E4__this = this,
			subSceneParams = GHOJPMBOCMK
		};
	}

	private float BHANHLMCCBA(Vector3 OGLFKDNGCMG, IKNOCIGCPDI OEOKDLCHBEC)
	{
		float num = DIJKGLGPOBD(OGLFKDNGCMG, OEOKDLCHBEC);
		if (!KGDLKONAFLG.HasValue)
		{
			return num;
		}
		return Mathf.Min(num, DIJKGLGPOBD(KGDLKONAFLG.Value, OEOKDLCHBEC));
	}

	private void BIMEGHFAGCM(HKCJGGPOCBM MFKMEHDOAHM)
	{
		if (MFKMEHDOAHM?.OEOKDLCHBEC != null)
		{
			OILLHOBFABB.Add(MFKMEHDOAHM.OEOKDLCHBEC.IHCHOJFOAAJ);
			GHLDGNFDNHI.Remove(MFKMEHDOAHM.OEOKDLCHBEC.IHCHOJFOAAJ);
			FEPJJJOCBJG(MFKMEHDOAHM.OEOKDLCHBEC.IHCHOJFOAAJ);
		}
	}

	public void FHFPDOEHGDH(PCHOFADHCDA OHOBGIGFMNL)
	{
		if (OHOBGIGFMNL != null)
		{
			BLFOEJILJML = OHOBGIGFMNL.MIAONEDPMMA();
			BLFOEJILJML.BDOIKGFFFLP();
			NMNCAAENCJI(BLFOEJILJML.CMKCHAGNHIB);
			IEEGIONEOLJ(BLFOEJILJML.NOJCBIGOPFN);
		}
	}

	[IteratorStateMachine(typeof(FDHACMMBCBL))]
	private IEnumerator BDPFLEGLEPK()
	{
		//yield-return decompiler failed: Could not find currentField
		return new FDHACMMBCBL(0)
		{
			_003C_003E4__this = this
		};
	}

	public IEnumerator<IKNOCIGCPDI> GetEnumerator()
	{
		return ONIOJKOMNFD.GetEnumerator();
	}

	private void JIANMBEOLKA(bool OKGCEAAKNGN)
	{
		OMNBLDPFJBB = true;
		JKBAEEENGOE = true;
		OLIFDENIPFO = false;
		FKGHJFCIDJK = true;
		PPHKFHFJGHE = float.MaxValue;
		DILNEBDMFNM = Vector3.negativeInfinity;
		float num = Time.realtimeSinceStartup - LDBOKBOMJAH;
		KHDOPJMABBJ(num);
		if (CHBCNNPCEDO.JEKKLONAJKK)
		{
			CHBCNNPCEDO.HOBPOADFJMG("stream-init-finished", $"useSettle={OKGCEAAKNGN} elapsed={num:F2}s remain={DOAFAJIDCBL.Count}/{CJMEGKHCCIK}");
		}
		if (OKGCEAAKNGN && BLFOEJILJML.PKENNNBKEDB > 0f)
		{
			NMIOGGBHJNO = Time.realtimeSinceStartup + BLFOEJILJML.PKENNNBKEDB;
			KKNECEEDAPJ(0.99f);
		}
		else
		{
			NMIOGGBHJNO = -1f;
			KKNECEEDAPJ(1f);
		}
	}

	private void NFLHANJNNDP(IKNOCIGCPDI OEOKDLCHBEC)
	{
		if (OEOKDLCHBEC != null)
		{
			DFBFPIPEODI.IMEHFOJFKKB?.DFOBGJBLJAF(OEOKDLCHBEC.BJNGHCLFJAL);
		}
		NABAOLMPHGI(OEOKDLCHBEC);
		if (OEOKDLCHBEC != null)
		{
			GHLDGNFDNHI.Remove(OEOKDLCHBEC.IHCHOJFOAAJ);
			if (ONIOJKOMNFD.NNBDGEFNIIM(OEOKDLCHBEC.IHCHOJFOAAJ, out var NMHIDLMLBHE) && NMHIDLMLBHE != null)
			{
				NMHIDLMLBHE.DLNKEJMMKKI = JFNMGCDPOKC.None;
			}
		}
		COJIPPAFPHO(OEOKDLCHBEC);
		DMAIBPDOCDD.LPBPEDFIDJJ?.GNCHLMIOCBK(OEOKDLCHBEC);
	}

	private bool FIPGNLKIBMH(int NFLDKNHFPHP, bool EFAMAGKGPHI = false)
	{
		if (!BPPMBDJCKDF(NFLDKNHFPHP))
		{
			return false;
		}
		if (ILHLIPGFOJC == null || NFLDKNHFPHP >= ILHLIPGFOJC.Length)
		{
			LoggerHelper.Error("[DarKovStreamingWorld] Lighting data is null!");
			return false;
		}
		if (!EFAMAGKGPHI)
		{
			DBNHGJIGFKF(NFLDKNHFPHP);
		}
		if (!EFAMAGKGPHI && (FMOPFHFDGPP.get_Item(NFLDKNHFPHP) > 0 || !(ILHLIPGFOJC[NFLDKNHFPHP] != null)))
		{
			return true;
		}
		LightmapData lightmapData = PONGCBDMDEC[NFLDKNHFPHP + PBKDMGDAEAO];
		if (KDHCHCNCHNK())
		{
			LightmapData lightmapData2 = PONGCBDMDEC[0];
			if (lightmapData2.lightmapColor == null || (lightmapData2.lightmapColor != null && lightmapData2.lightmapColor == lightmapData.lightmapColor))
			{
				for (int i = 1; i < PONGCBDMDEC.Length; i++)
				{
					if (i != NFLDKNHFPHP)
					{
						LightmapData lightmapData3 = PONGCBDMDEC[i];
						if (lightmapData3.lightmapColor != null || lightmapData3.lightmapDir != null)
						{
							PONGCBDMDEC[0].lightmapColor = lightmapData3.lightmapColor;
							PONGCBDMDEC[0].lightmapDir = lightmapData3.lightmapDir;
							PONGCBDMDEC[0].shadowMask = lightmapData3.shadowMask;
						}
					}
				}
			}
		}
		else
		{
			LightmapData[] lightmaps = LightmapSettings.lightmaps;
			int num = NFLDKNHFPHP + PBKDMGDAEAO;
			if (lightmaps.Length >= num && lightmaps[num] != null)
			{
				LightmapData lightmapData4 = lightmaps[num];
				if (lightmapData4.lightmapColor == lightmapData.lightmapColor && lightmapData4.lightmapDir == lightmapData.lightmapDir && lightmapData4.shadowMask == lightmapData.shadowMask)
				{
					lightmapData4.lightmapColor = null;
					lightmapData4.lightmapDir = null;
					lightmapData4.shadowMask = null;
					LightmapSettings.lightmaps = lightmaps;
				}
			}
		}
		lightmapData.lightmapColor = null;
		lightmapData.lightmapDir = null;
		lightmapData.shadowMask = null;
		DEAGFOOGAHP(ILHLIPGFOJC[NFLDKNHFPHP]);
		DEAGFOOGAHP(IKPJKOEHJKC[NFLDKNHFPHP]);
		ILHLIPGFOJC[NFLDKNHFPHP] = null;
		IKPJKOEHJKC[NFLDKNHFPHP] = null;
		CDFMOJGEODH[NFLDKNHFPHP] = false;
		if (KDHCHCNCHNK())
		{
			KOECJAPHEFN = true;
		}
		return true;
	}

	private bool GJNBHGPALAJ(string MJFIIOADNKI, out DynamicWorldSubSceneData FJFKMLFMALG, out int NDMBLPNMNBL)
	{
		if (OFNLJOPPCGJ.TryGetValue(MJFIIOADNKI, out NDMBLPNMNBL))
		{
			FJFKMLFMALG = MBAEEKNOBDC.get_Item(NDMBLPNMNBL);
			return true;
		}
		FJFKMLFMALG = null;
		NDMBLPNMNBL = -1;
		return false;
	}

	private void BHEJMJMIJGK(HKCJGGPOCBM MFKMEHDOAHM)
	{
		IKNOCIGCPDI oEOKDLCHBEC = MFKMEHDOAHM.OEOKDLCHBEC;
		if (oEOKDLCHBEC == null)
		{
			BDKJCLNIFDN(MFKMEHDOAHM);
			return;
		}
		GameObject bJNGHCLFJAL = oEOKDLCHBEC.BJNGHCLFJAL;
		if (oEOKDLCHBEC.EPLCIGLPGNK || bJNGHCLFJAL == null)
		{
			BDKJCLNIFDN(MFKMEHDOAHM);
			return;
		}
		DynamicWorldSceneObject aJCECMHHPDG = oEOKDLCHBEC.AJCECMHHPDG;
		IPKLGKBHEKA.Clear();
		bJNGHCLFJAL.GetComponentsInChildren(IPKLGKBHEKA);
		List<MeshRenderer> iPKLGKBHEKA = IPKLGKBHEKA;
		for (int i = 0; i < iPKLGKBHEKA.Count; i++)
		{
			try
			{
				DynamicWorldSubObject dynamicWorldSubObject = aJCECMHHPDG.subObjects[i];
				MeshRenderer meshRenderer = iPKLGKBHEKA.get_Item(i);
				int num = POBGEMAFEHA(oEOKDLCHBEC.NDMBLPNMNBL, dynamicWorldSubObject.lightmapIndex);
				if (BPPMBDJCKDF(num))
				{
					meshRenderer.lightmapIndex = num + PBKDMGDAEAO;
					meshRenderer.lightmapScaleOffset = dynamicWorldSubObject.lightmapScaleOffset;
					if (PHELEHOEKKE(num))
					{
						meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
					}
					else
					{
						meshRenderer.shadowCastingMode = dynamicWorldSubObject.shadowCastingMode;
					}
				}
				else if (num < 0 && BLFOEJILJML.JKLEFLDIPIL)
				{
					meshRenderer.shadowCastingMode = ShadowCastingMode.Off;
					CFOEJHMKICN++;
				}
			}
			catch (Exception)
			{
				IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Streaming);
			}
		}
		DynamicWorldBoxCollider[] boxColliders = aJCECMHHPDG.boxColliders;
		if (boxColliders != null)
		{
			for (int j = 0; j < boxColliders.Length; j++)
			{
				DynamicWorldBoxCollider dynamicWorldBoxCollider = aJCECMHHPDG.boxColliders[j];
				Transform transform = ((!dynamicWorldBoxCollider.path.Equals(string.Empty)) ? bJNGHCLFJAL.transform.Find(dynamicWorldBoxCollider.path) : bJNGHCLFJAL.transform);
				if (transform != null)
				{
					BoxCollider boxCollider = transform.gameObject.AddComponent<BoxCollider>();
					boxCollider.center = dynamicWorldBoxCollider.center;
					boxCollider.size = dynamicWorldBoxCollider.size;
					transform.gameObject.layer = dynamicWorldBoxCollider.layer;
					transform.gameObject.tag = dynamicWorldBoxCollider.tag;
				}
			}
		}
		if (!oEOKDLCHBEC.KINKNJLFFAH)
		{
			oEOKDLCHBEC.KINKNJLFFAH = true;
			oEOKDLCHBEC.IEELGIJIDAL = JFHJBNCJMBK(bJNGHCLFJAL.transform.parent);
		}
		NJFDBKNHGFN(oEOKDLCHBEC, bJNGHCLFJAL, MFKMEHDOAHM);
		BDKJCLNIFDN(MFKMEHDOAHM);
	}

	private void ODCJBPEBBGA()
	{
		if (!(OAKCLNHAKFA == null))
		{
			int FFNKEICNBLN = 0;
			ODCJBPEBBGA(OAKCLNHAKFA.transform, 0, ref FFNKEICNBLN);
			if (FFNKEICNBLN > 0 && BLFOEJILJML.JODOCLCJALO && IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Streaming))
			{
				LoggerHelper.Info($"[DarKovStreamingWorld] FarView static levels registered: {FFNKEICNBLN}, levels total: {ONIOJKOMNFD.DHLHAGMDBOA.Count}");
			}
		}
	}

	private static bool BPPMBDJCKDF(int CLHNCJEBHKA)
	{
		if (CLHNCJEBHKA >= 0)
		{
			return CLHNCJEBHKA < 1000;
		}
		return false;
	}

	private void NGIILJCIKGI()
	{
		if (BLFOEJILJML.BMILIDLDNPI && IDIFDAKBCOE != null)
		{
			GeometryUtility.CalculateFrustumPlanes(IDIFDAKBCOE.projectionMatrix * IDIFDAKBCOE.worldToCameraMatrix, LHLNBALDBHL);
			FJDJDPAJHII = LHLNBALDBHL;
		}
		else
		{
			FJDJDPAJHII = null;
		}
	}

	public void PGMKHNAPILE(DarkTarkovWorldSubSceneParams GHOJPMBOCMK, DynamicWorldSubSceneData FJFKMLFMALG)
	{
		int nDMBLPNMNBL = (OFNLJOPPCGJ.TryGetValue(GHOJPMBOCMK.path, out var value) ? value : 0);
		ONIOJKOMNFD.JIJKCHNKIGF(GHOJPMBOCMK, FJFKMLFMALG, nDMBLPNMNBL, BLFOEJILJML);
	}

	private void KOCAIBIECHA(GNNICKPNGNH NMHIDLMLBHE)
	{
		IKNOCIGCPDI jHCHFBNDCNJ = NMHIDLMLBHE.JHCHFBNDCNJ;
		switch (jHCHFBNDCNJ.PKLHLHFFCLD)
		{
		case NOOPBJAPMDP.WaitForLoading:
			jHCHFBNDCNJ.PKLHLHFFCLD = NOOPBJAPMDP.None;
			NMHIDLMLBHE.IKOGNMIFGAG = false;
			NMHIDLMLBHE.DLNKEJMMKKI = JFNMGCDPOKC.None;
			GHLDGNFDNHI.Remove(jHCHFBNDCNJ.IHCHOJFOAAJ);
			break;
		case NOOPBJAPMDP.Loading:
		case NOOPBJAPMDP.Loaded:
		case NOOPBJAPMDP.Instantiated:
			if (!jHCHFBNDCNJ.EPLCIGLPGNK || (!HLMGFOFOMCL.ContainsKey(jHCHFBNDCNJ.IHCHOJFOAAJ) && !ABKCJBOAGIN.Contains(jHCHFBNDCNJ.IHCHOJFOAAJ)))
			{
				GHHCLDDNJHG(jHCHFBNDCNJ);
			}
			break;
		}
	}

	internal void HPHBGPNACLN()
	{
		if (KOECJAPHEFN && PONGCBDMDEC != null)
		{
			KOECJAPHEFN = false;
			LightmapSettings.lightmaps = PONGCBDMDEC;
		}
	}

	private float LHBCGJBEKNH(float NPCCFMGCDCI)
	{
		/*Error: stloc 48 (out-of-bounds)*/;
		if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private bool CEBHOKCPBFK(IKNOCIGCPDI OEOKDLCHBEC)
	{
		if (!OEOKDLCHBEC.EPLCIGLPGNK && OEOKDLCHBEC.PKLHLHFFCLD == NOOPBJAPMDP.Loaded)
		{
			return LPBMCFJHPOB(OEOKDLCHBEC);
		}
		return false;
	}

	private void IJHPBKNBFOC()
	{
		if (ILHLIPGFOJC == null)
		{
			LightmapData[] lightmaps = LightmapSettings.lightmaps;
			if (lightmaps != null && lightmaps.Length != 0)
			{
				PBKDMGDAEAO = lightmaps.Length;
			}
		}
	}

	private bool GKOPICEKMKA()
	{
		return DateTime.Now.Ticks - JBIDECBEEII > NFKCDNFBHPN();
	}

	private void BNPBKNPKKLI(KCLIFHPKBBN JJDBINEHHEK, Vector3 OGLFKDNGCMG, bool CKPACDCCJFN)
	{
		JJDBINEHHEK.MAEBNHCGLEM(ECACABAAFDJ: true);
		List<GNNICKPNGNH> cONMKNPOAPA = JJDBINEHHEK.CONMKNPOAPA;
		for (int i = 0; i < cONMKNPOAPA.Count; i++)
		{
			GNNICKPNGNH gNNICKPNGNH = cONMKNPOAPA.get_Item(i);
			IKNOCIGCPDI jHCHFBNDCNJ = gNNICKPNGNH.JHCHFBNDCNJ;
			if (jHCHFBNDCNJ.PKLHLHFFCLD != NOOPBJAPMDP.Failed && (jHCHFBNDCNJ.PKLHLHFFCLD != NOOPBJAPMDP.Instantiated || jHCHFBNDCNJ.EPLCIGLPGNK))
			{
				bool flag = HGINIINICBK(gNNICKPNGNH, OGLFKDNGCMG);
				if ((CKPACDCCJFN & flag) && !DOAFAJIDCBL.Contains(jHCHFBNDCNJ.IHCHOJFOAAJ))
				{
					DOAFAJIDCBL.Add(jHCHFBNDCNJ.IHCHOJFOAAJ);
					CJMEGKHCCIK = DOAFAJIDCBL.Count;
				}
			}
		}
	}

	private void EDJBKIDBNKL(ref AHJFIFHOBFH MJCKAFAFJCH)
	{
		IReadOnlyList<KCLIFHPKBBN> readOnlyList = ONIOJKOMNFD.DHLHAGMDBOA;
		MJCKAFAFJCH.EMPGPADDAMM = readOnlyList.Count;
		MJCKAFAFJCH.PEHPMBAOIII = ONIOJKOMNFD.BMHOEJLHMHP;
		MJCKAFAFJCH.CPDIAMEADBM = IFHBIEPHKJI;
		if (IFHBIEPHKJI >= 0 && IFHBIEPHKJI < readOnlyList.Count)
		{
			KCLIFHPKBBN kCLIFHPKBBN = readOnlyList.get_Item(IFHBIEPHKJI);
			MJCKAFAFJCH.EECEBNOGNGC = kCLIFHPKBBN.EIDIBPDDAPG;
			MJCKAFAFJCH.NEEJCMAMHFB = kCLIFHPKBBN.FOGCAJFEKFD;
			MJCKAFAFJCH.LOBHKNIADBL = kCLIFHPKBBN.KFEGKPPDHCB();
		}
	}

	private void PIOHHLMNIIF()
	{
		if (DPBOCLCDNOA.Count == 0 || !DFBFPIPEODI.IIIIEDEGGIB)
		{
			return;
		}
		int num = 4;
		while (num-- > 0 && DPBOCLCDNOA.Count > 0)
		{
			OHDAPDDPACO oHDAPDDPACO = DPBOCLCDNOA.Dequeue();
			if (IOJDPINCJAN.Remove(oHDAPDDPACO.IMEHFOJFKKB))
			{
				IKNOCIGCPDI iKNOCIGCPDI = oHDAPDDPACO.IKNOCIGCPDI;
				if (iKNOCIGCPDI != null && !iKNOCIGCPDI.EPLCIGLPGNK && !(oHDAPDDPACO.IMEHFOJFKKB == null) && !(iKNOCIGCPDI.BJNGHCLFJAL != oHDAPDDPACO.IMEHFOJFKKB))
				{
					DFBFPIPEODI.IMEHFOJFKKB.BDEIDCJCJFL(oHDAPDDPACO.IMEHFOJFKKB);
				}
			}
		}
	}

	private void AFNAHKPHALP()
	{
		IReadOnlyList<KCLIFHPKBBN> readOnlyList = ONIOJKOMNFD.DHLHAGMDBOA;
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			readOnlyList.get_Item(i).MAEBNHCGLEM(ECACABAAFDJ: false);
		}
		IFHBIEPHKJI = -1;
		LGBGDDIOLKH = -1;
		LNGNGKEFEMB = 0f;
		ILMMNJOJFLB = 0f;
	}

	private HKCJGGPOCBM FMOPFBEECLL()
	{
		for (int num = ABGJACMKEDG.Length - 1; num >= 0; num--)
		{
			Queue<HKCJGGPOCBM> queue = ABGJACMKEDG[num];
			while (queue.Count > 0)
			{
				HKCJGGPOCBM hKCJGGPOCBM = queue.Dequeue();
				if (CEBHOKCPBFK(hKCJGGPOCBM.OEOKDLCHBEC))
				{
					return hKCJGGPOCBM;
				}
				bool flag = hKCJGGPOCBM.OEOKDLCHBEC.PDPDNNHGBML == null;
				if (flag)
				{
					LoggerHelper.Error("[DarKovStreamingWorld] GameObject asset is null! path:" + hKCJGGPOCBM.OEOKDLCHBEC.AJCECMHHPDG.assetPath);
				}
				BDKJCLNIFDN(hKCJGGPOCBM, flag);
			}
		}
		return null;
	}

	private int EICHOEIIJMA()
	{
		if (!OMNBLDPFJBB)
		{
			return BLFOEJILJML.GDLEGEGCGLJ;
		}
		return BLFOEJILJML.CNLBOKMKNFM;
	}

	private static void KCAFHPALHMG()
	{
		if (!DFBFPIPEODI.IIIIEDEGGIB)
		{
			int num = LayerMask.NameToLayer("TinyObjectsCulling");
			int num2 = LayerMask.NameToLayer("TransparentEnvironment");
			if (num < 0 || num2 < 0)
			{
				LoggerHelper.Error("[DarKovStreamingWorld] Missing TinyObjectsCulling or TransparentEnvironment layer.");
			}
			int num3 = 0;
			if (num >= 0)
			{
				num3 |= 1 << num;
			}
			if (num2 >= 0)
			{
				num3 |= 1 << num2;
			}
			DFBFPIPEODI.NPDMGKJOMDO(new DFBFPIPEODI.GGCJKDIOJPN
			{
				GFDENMIGMOJ = num3,
				OMLALAAODEJ = num,
				MEMNBOEEDNJ = num2,
				JKMAGDFHKPD = true,
				AJALBADPAKG = "Streaming"
			}, CMLPPHMFEGD: false);
		}
	}

	private GameObject DLGIAKNOIHA(DynamicWorldSceneObject AJCECMHHPDG, Transform NMMILDIJDLE)
	{
		GameObject gameObject = new GameObject(AJCECMHHPDG.name);
		gameObject.transform.SetParent(NMMILDIJDLE);
		gameObject.transform.position = AJCECMHHPDG.position;
		gameObject.transform.rotation = AJCECMHHPDG.rotation;
		gameObject.transform.localScale = AJCECMHHPDG.localScale;
		gameObject.tag = AJCECMHHPDG.tag;
		gameObject.layer = AJCECMHHPDG.layer;
		return gameObject;
	}

	private void OGELGHBDDGK(string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		HKCJGGPOCBM hKCJGGPOCBM = LCHDHKPOFMB as HKCJGGPOCBM;
		if (DBADMOIMKDO > 0)
		{
			DBADMOIMKDO--;
		}
		if (BPNAMLNEDMJ != null)
		{
			if (APIGPEMABDD)
			{
				IKNOCIGCPDI oEOKDLCHBEC = hKCJGGPOCBM.OEOKDLCHBEC;
				oEOKDLCHBEC.PKLHLHFFCLD = NOOPBJAPMDP.Loaded;
				oEOKDLCHBEC.PDPDNNHGBML = BPNAMLNEDMJ;
				HAFJNOMEEIJ(oEOKDLCHBEC);
				ALPMLPEMGNM++;
				LPIGDEPLAHA(hKCJGGPOCBM);
			}
			else
			{
				hKCJGGPOCBM.OEOKDLCHBEC.PKLHLHFFCLD = NOOPBJAPMDP.None;
				DEAGFOOGAHP(BPNAMLNEDMJ);
			}
		}
		else
		{
			LoggerHelper.Error("[DarKovStreamingWorld] Load scene object asset failed! Path: " + LJOKKHADJFE);
			BIMEGHFAGCM(hKCJGGPOCBM);
			hKCJGGPOCBM.OEOKDLCHBEC.PKLHLHFFCLD = NOOPBJAPMDP.Failed;
			BDKJCLNIFDN(hKCJGGPOCBM);
		}
	}

	private long NFKCDNFBHPN()
	{
		return (long)((OMNBLDPFJBB ? BLFOEJILJML.DNPNMLNDMIE : BLFOEJILJML.MLMILOLNOPF) * 10000f);
	}

	private float NPNEKBKJHBL(float NPCCFMGCDCI)
	{
		/*Error: stloc 48 (out-of-bounds)*/;
		if (/*Error near IL_0004: Stack underflow*/ != /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	private Transform JFHJBNCJMBK(Transform IIHMKDNGOAA)
	{
		if (IIHMKDNGOAA != null)
		{
			if (IIHMKDNGOAA.gameObject.layer == MEMNBOEEDNJ && (IIHMKDNGOAA.CompareTag("TransparentHigh") || IIHMKDNGOAA.CompareTag("Transparent")))
			{
				return IIHMKDNGOAA;
			}
			return JFHJBNCJMBK(IIHMKDNGOAA.parent);
		}
		return null;
	}

	private void FCMACFBLCLC(Transform IIHMKDNGOAA, ref int FFNKEICNBLN)
	{
		if (!IIHMKDNGOAA.gameObject.activeSelf)
		{
			IIHMKDNGOAA.gameObject.SetActive(value: true);
		}
		int childCount = IIHMKDNGOAA.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = IIHMKDNGOAA.GetChild(i);
			if (!KCLIFHPKBBN.HPJOIBEDEHD(child.name, out var KLCPEBDGJAM))
			{
				child.gameObject.SetActive(value: false);
				LoggerHelper.Error("[DarKovStreamingWorld] FarView static level node has no valid H segment, disabled. name:" + child.name + " root:" + IIHMKDNGOAA.name);
				continue;
			}
			if (child.gameObject.activeSelf)
			{
				child.gameObject.SetActive(value: false);
			}
			ONIOJKOMNFD.NKHKBOIIAHE(child.gameObject, KLCPEBDGJAM);
			FFNKEICNBLN++;
		}
	}

	private static void COJIPPAFPHO(IKNOCIGCPDI OEOKDLCHBEC)
	{
		if (DFBFPIPEODI.IIIIEDEGGIB && OEOKDLCHBEC != null && !(OEOKDLCHBEC.BJNGHCLFJAL == null))
		{
			DFBFPIPEODI.IMEHFOJFKKB.NOBEMFBPKKH(OEOKDLCHBEC.BJNGHCLFJAL);
		}
	}

	[IteratorStateMachine(typeof(OHEDEJHNLOM))]
	private IEnumerator ADIJEJKCPMO(LEPEPFJPPPL EABKAOABJKM)
	{
		//yield-return decompiler failed: Could not find currentField
		return new OHEDEJHNLOM(0)
		{
			_003C_003E4__this = this,
			settingData = EABKAOABJKM
		};
	}

	public void AKPEIMDHBOJ(ref AHJFIFHOBFH MJCKAFAFJCH)
	{
		MJCKAFAFJCH = default;
		MJCKAFAFJCH.HMCAMIAPLCE = true;
		MJCKAFAFJCH.BIJLDPCOGLH = ONIOJKOMNFD.PLOJGEPEHHL;
		MJCKAFAFJCH.BBKFACLHOBH = ONIOJKOMNFD.MNNAJCJBGPO;
		MJCKAFAFJCH.IPFODHNFGJN = ((ONIOJKOMNFD.IPFODHNFGJN != null) ? ONIOJKOMNFD.IPFODHNFGJN.Count : 0);
		MJCKAFAFJCH.CBCKODKELJN = DOAFAJIDCBL.Count;
		MJCKAFAFJCH.LFECHDKIKDD = CJMEGKHCCIK;
		MJCKAFAFJCH.LIKOMCJGMDP = OILLHOBFABB.Count;
		MJCKAFAFJCH.FGOPMHOJBGD = LEKOCMOACED;
		MJCKAFAFJCH.BFLBNOIMDFM = OMNBLDPFJBB;
		MJCKAFAFJCH.IEAPFODOKHA = JKBAEEENGOE;
		MJCKAFAFJCH.EEPKOGKJDFH = GPKJBAILKPC;
		MJCKAFAFJCH.AKCPDKEOGAG = HNGMNJAEIEH();
		MJCKAFAFJCH.BGEJNLCOECM = ONIOJKOMNFD.BGEJNLCOECM;
		EDJBKIDBNKL(ref MJCKAFAFJCH);
		MJCKAFAFJCH.LMGOOHPPNLG = KOPONIJKAPL.Count;
		MJCKAFAFJCH.INGOBMOFANG = LJOAHJJMJJI();
		MJCKAFAFJCH.KANCDGEIBDK = ELIEDJJPLDA.Count;
		MJCKAFAFJCH.BOEEOIMDMDP = IOJDPINCJAN.Count;
		MJCKAFAFJCH.KNGEHBCFEGD = KOECJAPHEFN;
		MJCKAFAFJCH.ALJAPMAJIOC = HLMGFOFOMCL.Count;
		MJCKAFAFJCH.CFDGIMCJBDM = ABKCJBOAGIN.Count;
		MJCKAFAFJCH.CFEHAJFEIDC = DBADMOIMKDO;
		int num = (MJCKAFAFJCH.JEJHKJBNPOP = EICHOEIIJMA());
		MJCKAFAFJCH.BGCNJLGJBEH = NHBNNMOANNM.Count;
		MJCKAFAFJCH.IENACMIICNA = GHLDGNFDNHI.Count;
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		MJCKAFAFJCH.IBMKIDMKLEJ = Application.backgroundLoadingPriority;
		MJCKAFAFJCH.KHALMAMNHPF = num > 0 && DBADMOIMKDO >= num;
		MJCKAFAFJCH.OIBBODLICGC = ((num > 0) ? ((float)KOPONIJKAPL.Count / (float)num) : 0f);
		MJCKAFAFJCH.KCONHDNMAPG = ((num > 0) ? ((float)ELIEDJJPLDA.Count / (float)num) : 0f);
		MJCKAFAFJCH.CEBPLDLIPKI = LHBCGJBEKNH(realtimeSinceStartup);
		MJCKAFAFJCH.ADFKCNNHMPL = EHOAFMEKCJB(realtimeSinceStartup);
		MJCKAFAFJCH.ANNEBDCNOMK = NPNEKBKJHBL(realtimeSinceStartup);
		MJCKAFAFJCH.BNMGFHBBNNH = EBGMJPPOKHE(realtimeSinceStartup);
		MJCKAFAFJCH.LFNMCPCPABI = ((ILHLIPGFOJC != null) ? ILHLIPGFOJC.Length : 0);
		MJCKAFAFJCH.LAOGGJGEHFA = IOJBCMLHHCJ();
		MJCKAFAFJCH.KGJFNEDFNKD = PBKDMGDAEAO;
		MJCKAFAFJCH.AECCPIHGJMB = CFOEJHMKICN;
		MJCKAFAFJCH.OCDIPKIIMPC = MCGIANBBKKA;
		MJCKAFAFJCH.ILHDKHKBLBD = GBBJFHIDGGD;
		MJCKAFAFJCH.NFMGEFABBBC = BLPAILDBEEK;
		MJCKAFAFJCH.JJGFGCFCBBK = LJJBGOKDDMF;
		MJCKAFAFJCH.ECKFILEEOAE = (OMNBLDPFJBB ? BLFOEJILJML.DNPNMLNDMIE : BLFOEJILJML.MLMILOLNOPF);
		IReadOnlyList<GNNICKPNGNH> readOnlyList = ONIOJKOMNFD.CONMKNPOAPA;
		for (int i = 0; i < readOnlyList.Count; i++)
		{
			GNNICKPNGNH gNNICKPNGNH = readOnlyList.get_Item(i);
			if (gNNICKPNGNH?.JHCHFBNDCNJ != null)
			{
				switch (gNNICKPNGNH.JHCHFBNDCNJ.PKLHLHFFCLD)
				{
				case NOOPBJAPMDP.None:
					MJCKAFAFJCH.AAMFBNJMPAG++;
					break;
				case NOOPBJAPMDP.WaitForLoading:
					MJCKAFAFJCH.FMMLGKACLBF++;
					break;
				case NOOPBJAPMDP.Loading:
					MJCKAFAFJCH.ABIGIEHBGJD++;
					break;
				case NOOPBJAPMDP.Loaded:
					MJCKAFAFJCH.EGHNLCHPHJP++;
					break;
				case NOOPBJAPMDP.Instantiated:
					MJCKAFAFJCH.KDKBCAJKHPJ++;
					break;
				case NOOPBJAPMDP.Failed:
					MJCKAFAFJCH.BGNLHPHGNAM++;
					break;
				}
				switch (gNNICKPNGNH.APDEAGJFCDI)
				{
				case NEGGPDNKCKO.Required:
					MJCKAFAFJCH.EGJEOBJDCMG++;
					break;
				case NEGGPDNKCKO.Near:
					MJCKAFAFJCH.BBLCKIHFJEE++;
					break;
				case NEGGPDNKCKO.Preload:
					MJCKAFAFJCH.BJCKEHAKHLB++;
					break;
				case NEGGPDNKCKO.Dormant:
					MJCKAFAFJCH.MFKEBIIBHPI++;
					break;
				}
				if (gNNICKPNGNH.DLNKEJMMKKI == JFNMGCDPOKC.AssetOnly)
				{
					MJCKAFAFJCH.BBHDLDLEFFI++;
				}
				else if (gNNICKPNGNH.DLNKEJMMKKI == JFNMGCDPOKC.Instance)
				{
					MJCKAFAFJCH.EAEOEMFDAME++;
				}
			}
		}
	}

	private void NABAOLMPHGI(IKNOCIGCPDI OEOKDLCHBEC)
	{
		if (OEOKDLCHBEC != null && !(OEOKDLCHBEC.BJNGHCLFJAL == null))
		{
			IOJDPINCJAN.Remove(OEOKDLCHBEC.BJNGHCLFJAL);
		}
	}

	private void DHJFKGNGOPP(string LJOKKHADJFE, UnityEngine.Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		if (BPNAMLNEDMJ == null)
		{
			return;
		}
		Texture2D texture2D = (Texture2D)BPNAMLNEDMJ;
		int num = (int)LCHDHKPOFMB;
		if (APIGPEMABDD && FMOPFHFDGPP.get_Item(num) > 0)
		{
			LightmapData lightmapData = PONGCBDMDEC[num + PBKDMGDAEAO];
			if (LightmapSettings.lightmapsMode == LightmapsMode.NonDirectional)
			{
				lightmapData.lightmapColor = texture2D;
			}
			else
			{
				lightmapData.lightmapDir = texture2D;
			}
			LightmapData lightmapData2 = PONGCBDMDEC[0];
			if (lightmapData2.lightmapColor == null && lightmapData2.lightmapDir == null)
			{
				lightmapData2.lightmapColor = lightmapData.lightmapColor;
				lightmapData2.lightmapDir = lightmapData.lightmapDir;
			}
			ILHLIPGFOJC[num] = texture2D;
			KOECJAPHEFN = true;
			IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Streaming);
		}
		else
		{
			DEAGFOOGAHP(BPNAMLNEDMJ);
		}
	}

	private void OMLLIAFNJAH(Coroutine EEPBANFOHEC)
	{
		if (EEPBANFOHEC != null && GameRoot.Instance != null)
		{
			GameRoot.Instance.OFDOEHKHDFF(EEPBANFOHEC);
		}
	}

	private bool KDHCHCNCHNK()
	{
		return KEIBNGKJPFN == SceneManager.GetActiveScene().name;
	}

	private bool IECKAILGAKP(int NFLDKNHFPHP)
	{
		if (NFLDKNHFPHP < FMOPFHFDGPP.Count)
		{
			FMOPFHFDGPP.get_Item(NFLDKNHFPHP)++;
			return true;
		}
		return false;
	}

	private void PJHFABEPJEN(IKNOCIGCPDI OEOKDLCHBEC)
	{
	}

	[IteratorStateMachine(typeof(ANKHHFBDJOF))]
	private IEnumerator JBAJEOJMECC(DarkTarkovWorldSubSceneParams GHOJPMBOCMK)
	{
		//yield-return decompiler failed: Could not find currentField
		return new ANKHHFBDJOF(0)
		{
			_003C_003E4__this = this,
			subSceneParams = GHOJPMBOCMK
		};
	}

	private bool HGINIINICBK(GNNICKPNGNH NMHIDLMLBHE, Vector3 OGLFKDNGCMG)
	{
		IKNOCIGCPDI jHCHFBNDCNJ = NMHIDLMLBHE.JHCHFBNDCNJ;
		NMHIDLMLBHE.DLNKEJMMKKI = JFNMGCDPOKC.Instance;
		if (jHCHFBNDCNJ.PKLHLHFFCLD == NOOPBJAPMDP.Loading && !NMHIDLMLBHE.IKOGNMIFGAG)
		{
			NMHIDLMLBHE.IKOGNMIFGAG = true;
			GHLDGNFDNHI.Add(jHCHFBNDCNJ.IHCHOJFOAAJ);
			return true;
		}
		if (jHCHFBNDCNJ.PKLHLHFFCLD == NOOPBJAPMDP.Loaded && !jHCHFBNDCNJ.EPLCIGLPGNK && jHCHFBNDCNJ.PDPDNNHGBML != null && jHCHFBNDCNJ.BJNGHCLFJAL == null)
		{
			ALPFIFPGGFI.Remove(jHCHFBNDCNJ.IHCHOJFOAAJ);
			NMHIDLMLBHE.IKOGNMIFGAG = false;
			HKCJGGPOCBM hKCJGGPOCBM = CHJPPFCFKII.JCOAMEFCCJG();
			hKCJGGPOCBM.OFEAMDIDEMG = Mathf.Clamp(NMHIDLMLBHE.GMMDDKGEFAI, 0, ABGJACMKEDG.Length - 1);
			hKCJGGPOCBM.OEOKDLCHBEC = jHCHFBNDCNJ;
			LPIGDEPLAHA(hKCJGGPOCBM);
			GHLDGNFDNHI.Add(jHCHFBNDCNJ.IHCHOJFOAAJ);
			return true;
		}
		bool flag = ELKMOPIACNN(jHCHFBNDCNJ, NMHIDLMLBHE.GMMDDKGEFAI, OGLFKDNGCMG);
		if (flag)
		{
			GHLDGNFDNHI.Add(jHCHFBNDCNJ.IHCHOJFOAAJ);
		}
		return flag;
	}

	private void OJKCPAMCIAD()
	{
		int num = 5;
		ABGJACMKEDG = new Queue<HKCJGGPOCBM>[num];
		for (int i = 0; i < num; i++)
		{
			ABGJACMKEDG[i] = new Queue<HKCJGGPOCBM>();
		}
	}

	private void NCDPAPGMCGH(DarkTarkovWorldSubSceneParams GHOJPMBOCMK)
	{
		string path = GHOJPMBOCMK.path;
		if (!GJNBHGPALAJ(path, out var FJFKMLFMALG, out var _) || FJFKMLFMALG.artNodeIds == null || FJFKMLFMALG.artNodeIds.Length == 0)
		{
			return;
		}
		uint[] artNodeIds = FJFKMLFMALG.artNodeIds;
		foreach (uint num in artNodeIds)
		{
			DynamicWorldSceneObject dynamicWorldSceneObject = FJFKMLFMALG.sceneObjects[num];
			string hierarchyPath = dynamicWorldSceneObject.hierarchyPath;
			Transform transform = BNJAAPHKMFI(hierarchyPath, OAPGLONEPEF: true);
			if (transform != null && !transform.Find(dynamicWorldSceneObject.name))
			{
				GameObject item = DLGIAKNOIHA(dynamicWorldSceneObject, transform);
				if (!PNDKFEIIMCF.ContainsKey(path))
				{
					PNDKFEIIMCF.Add(path, new List<GameObject>());
				}
				PNDKFEIIMCF.get_Item(path).Add(item);
			}
		}
	}

	public void JMBKNGKJEBM(GameObject GCMJDPMOHGA, string[] CKGOMDHOBGK, Vector3[] NGGJIPMKALB, Camera NKAPEHMHMDB)
	{
		if (HBEMINHNHFF)
		{
			return;
		}
		if (CKGOMDHOBGK == null || CKGOMDHOBGK.Length == 0)
		{
			LoggerHelper.Error("[DarKovStreamingWorld] LoadWorld failed. Invalid subSceneDataPath.");
			return;
		}
		DarkTarkovWorldSubSceneParams[] array = new DarkTarkovWorldSubSceneParams[CKGOMDHOBGK.Length];
		for (int i = 0; i < CKGOMDHOBGK.Length; i++)
		{
			array[i] = new DarkTarkovWorldSubSceneParams
			{
				path = CKGOMDHOBGK[i]
			};
		}
		LEPEPFJPPPL eABKAOABJKM = new LEPEPFJPPPL
		{
			GCMJDPMOHGA = GCMJDPMOHGA,
			NKAPEHMHMDB = NKAPEHMHMDB,
			INAOKBCHBJF = array
		};
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Streaming))
		{
			LoggerHelper.Info("[DarKovStreamingWorld] Loading.");
		}
		AFNAHKPHALP();
		AMMBLLJDIPI = DGIIJEDNGDA();
		_ = AMMBLLJDIPI;
		CHBCNNPCEDO.HOBPOADFJMG("stream-init-begin", $"refResolved={AMMBLLJDIPI} ref={HNGMNJAEIEH()}");
		DBJCGMKAEBJ = IKHAPCFFJFC(ADIJEJKCPMO(eABKAOABJKM));
	}

	private void ODHLDOMJPHO()
	{
		if (JKKOLAMEAGG)
		{
			return;
		}
		JKKOLAMEAGG = true;
		if (BLFOEJILJML == null || string.IsNullOrEmpty(BLFOEJILJML.CJBKJKNMIAI))
		{
			return;
		}
		ShaderVariantCollection shaderVariantCollection = EOOJPPCBNLE<ShaderVariantCollection>(BLFOEJILJML.CJBKJKNMIAI);
		if (!(shaderVariantCollection == null))
		{
			float realtimeSinceStartup = Time.realtimeSinceStartup;
			shaderVariantCollection.WarmUp();
			float num = (Time.realtimeSinceStartup - realtimeSinceStartup) * 1000f;
			if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Streaming))
			{
				LoggerHelper.Info("[DarKovStreamingWorld] Shader warmup done. Path:" + BLFOEJILJML.CJBKJKNMIAI + " " + $"Variants:{shaderVariantCollection.variantCount} Elapsed:{num:F1}ms");
			}
		}
	}
}
