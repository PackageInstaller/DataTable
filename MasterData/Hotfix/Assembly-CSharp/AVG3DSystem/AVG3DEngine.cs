using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using DG.Tweening;
using GF2.Message;
using Lobby.World;
using LogEngine;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace AVG3DSystem;

public class AVG3DEngine : MonoBehaviour
{
	public enum HHLNPOJHFGN
	{
		Timeline = 1,
		DefaultUI,
		FirstPage
	}

	[CompilerGenerated]
	private sealed class PCIAMGBAHJH : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AVG3DEngine _003C_003E4__this;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xF2*/;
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
				/*Error near IL_0002: Unknown opcode: 0xF2*/;
			}
		}

		[DebuggerHidden]
		public PCIAMGBAHJH(int _003C_003E1__state)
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
			AVG3DEngine CS_0024_003C_003E8__locals22 = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				goto IL_0042;
			case 1:
				_003C_003E1__state = -1;
				goto IL_0042;
			case 2:
				{
					_003C_003E1__state = -1;
					break;
				}
				IL_0042:
				if (!CS_0024_003C_003E8__locals22.BCJJEJAMLNJ())
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				break;
			}
			if (!CS_0024_003C_003E8__locals22.IBLHFEPPAHI.DJPJCJCJBJL())
			{
				if (CS_0024_003C_003E8__locals22.IBLHFEPPAHI.EJFKHEMGBCI())
				{
					LoggerHelper.Error("[AVG3D] CoStartGame MetaData prepare timeout");
					CS_0024_003C_003E8__locals22.MPKAPMFAOAK();
					return false;
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			}
			CS_0024_003C_003E8__locals22.IBLHFEPPAHI.JILAOJOCHLL();
			if (CS_0024_003C_003E8__locals22.dataManager.MetaData != null && CS_0024_003C_003E8__locals22.dataManager.ABJJEPEOANL && Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH != null)
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(CS_0024_003C_003E8__locals22.dataManager.PGAADELGGII, () =>
				{
					if (CS_0024_003C_003E8__locals22.JEFCBGNICFN != null)
					{
						CS_0024_003C_003E8__locals22.StopCoroutine(CS_0024_003C_003E8__locals22.JEFCBGNICFN);
						CS_0024_003C_003E8__locals22.JEFCBGNICFN = null;
					}
					CS_0024_003C_003E8__locals22.JEFCBGNICFN = CS_0024_003C_003E8__locals22.StartCoroutine(CS_0024_003C_003E8__locals22.CAFLAOGJHOK(""));
				}, Ease.Linear, EECHJBEKAJE: false);
			}
			else
			{
				if (CS_0024_003C_003E8__locals22.JEFCBGNICFN != null)
				{
					CS_0024_003C_003E8__locals22.StopCoroutine(CS_0024_003C_003E8__locals22.JEFCBGNICFN);
					CS_0024_003C_003E8__locals22.JEFCBGNICFN = null;
				}
				CS_0024_003C_003E8__locals22.JEFCBGNICFN = CS_0024_003C_003E8__locals22.StartCoroutine(CS_0024_003C_003E8__locals22.CAFLAOGJHOK(""));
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
	private sealed class LCIBCANBEGL : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AVG3DEngine _003C_003E4__this;

		public string pageId;

		private JMONJFCHFJH _003ChideTask_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xF5*/;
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
				/*Error near IL_0002: Unknown opcode: 0xF5*/;
			}
		}

		[DebuggerHidden]
		public LCIBCANBEGL(int _003C_003E1__state)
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
			AVG3DEngine aVG3DEngine = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				aVG3DEngine.PEHPPFLMAMF();
				KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH();
				if (mCCHHLJGDBF != null && mCCHHLJGDBF.MLLNNPOCEDM.TryGetComponent<UIKeyboardEventMono>(out var component))
				{
					component.enabled = false;
				}
				_003ChideTask_003E5__2 = Singleton<KOOODOBOGBA>.Instance.CLPBJIOPGGC(KOOODOBOGBA.OFPKOLFGBEM.Default);
				if (_003ChideTask_003E5__2 != null)
				{
					goto IL_00b2;
				}
				goto IL_00bf;
			}
			case 1:
				_003C_003E1__state = -1;
				goto IL_00b2;
			case 2:
				_003C_003E1__state = -1;
				if (aVG3DEngine.IBLHFEPPAHI.MetaData != null)
				{
					aVG3DEngine.IBLHFEPPAHI.MetaData.EPPPBHLOMBD?.Invoke();
				}
				goto IL_0142;
			case 3:
				_003C_003E1__state = -1;
				goto IL_0142;
			case 4:
				_003C_003E1__state = -1;
				aVG3DEngine.GGADMIEBMAC.KDDKMIGOKLE();
				_003C_003E2__current = null;
				_003C_003E1__state = 5;
				return true;
			case 5:
				_003C_003E1__state = -1;
				aVG3DEngine.OBOCHOEPDIM();
				_003C_003E2__current = null;
				_003C_003E1__state = 6;
				return true;
			case 6:
				_003C_003E1__state = -1;
				if (aVG3DEngine.IBLHFEPPAHI.EnableCharacterRootMotion)
				{
					aVG3DEngine.IEMJPCPOJKP.IGJCBKBBKBI();
				}
				if (aVG3DEngine.CAEHMHJDEHC != null)
				{
					aVG3DEngine.CAEHMHJDEHC.PGGIPMNNIKI();
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 7;
				return true;
			case 7:
				_003C_003E1__state = -1;
				AVG3DMessageWindowManager.OpenDefaultWindowName = false;
				AVG3DMessageWindowManager.OpenNoTextWindowName = false;
				AVG3DMessageWindowManager.defaultWindowName = "AVG3DPanel";
				aVG3DEngine.MGBOHCMHCOJ.IPBIAMDJGJB = IIHAPHKNLBJ.Default;
				if (aVG3DEngine.IBLHFEPPAHI.MetaData != null && aVG3DEngine.IBLHFEPPAHI.CCFPDLPLAAL.KKAHGMFLIGM.Count != 0)
				{
					if (aVG3DEngine.IBLHFEPPAHI.CCFPDLPLAAL.KKAHGMFLIGM.get_Item(0).NHKPCEKHMKG != IIHAPHKNLBJ.NoText)
					{
						if (aVG3DEngine.IBLHFEPPAHI.MetaData.AHICGOPLHOB != IIHAPHKNLBJ.Default)
						{
							aVG3DEngine.MGBOHCMHCOJ.IPBIAMDJGJB = aVG3DEngine.IBLHFEPPAHI.MetaData.AHICGOPLHOB;
							AVG3DMessageWindowManager.defaultWindowName = aVG3DEngine.CAEHMHJDEHC.UIType2WindowName.get_Item(aVG3DEngine.IBLHFEPPAHI.MetaData.AHICGOPLHOB);
						}
						else
						{
							aVG3DEngine.MGBOHCMHCOJ.IPBIAMDJGJB = aVG3DEngine.IBLHFEPPAHI.CCFPDLPLAAL.KKAHGMFLIGM.get_Item(0).NHKPCEKHMKG;
							AVG3DMessageWindowManager.defaultWindowName = aVG3DEngine.IBLHFEPPAHI.CCFPDLPLAAL.KKAHGMFLIGM.get_Item(0).DMODPBBJBGF;
						}
					}
					else
					{
						aVG3DEngine.MGBOHCMHCOJ.IPBIAMDJGJB = aVG3DEngine.IBLHFEPPAHI.CCFPDLPLAAL.KKAHGMFLIGM.get_Item(0).NHKPCEKHMKG;
						IIHAPHKNLBJ iIHAPHKNLBJ = aVG3DEngine.IBLHFEPPAHI.MJKHKJNNGPP();
						AVG3DMessageWindowManager.defaultWindowName = aVG3DEngine.CAEHMHJDEHC.UIType2WindowName.get_Item((iIHAPHKNLBJ == IIHAPHKNLBJ.NoText) ? IIHAPHKNLBJ.Default : iIHAPHKNLBJ);
					}
				}
				AVG3DMessageWindowManager.OpenDefaultWindowName = true;
				aVG3DEngine.MGBOHCMHCOJ.MODMDEEDHKF(AVG3DMessageWindowManager.defaultWindowName, aVG3DEngine.MGBOHCMHCOJ.IPBIAMDJGJB);
				_003C_003E2__current = null;
				_003C_003E1__state = 8;
				return true;
			case 8:
				_003C_003E1__state = -1;
				aVG3DEngine.JFMGJDABEPB.NKAPFKHIPFE();
				_003C_003E2__current = null;
				_003C_003E1__state = 9;
				return true;
			case 9:
				_003C_003E1__state = -1;
				if (aVG3DEngine.IBLHFEPPAHI.MetaData != null)
				{
					aVG3DEngine.IBLHFEPPAHI.MetaData.AGBEKLOGCKA?.Invoke();
					aVG3DEngine.IBLHFEPPAHI.MetaData.LHJIKALLGHN(JLDANEKNAAH: true);
					aVG3DEngine.IBLHFEPPAHI.MetaData.FAGNLEEIMHG(MDGMOALONOI: true);
					aVG3DEngine.IBLHFEPPAHI.MetaData.CJGGOHGIGDJ();
					aVG3DEngine.IBLHFEPPAHI.MetaData.OKJCMEEDKFO();
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 10;
				return true;
			case 10:
				_003C_003E1__state = -1;
				aVG3DEngine.IEOFFKAGCCF();
				_003C_003E2__current = null;
				_003C_003E1__state = 11;
				return true;
			case 11:
				_003C_003E1__state = -1;
				aVG3DEngine.BCGKKBBDKBO.ENJMFPACHID();
				_003C_003E2__current = null;
				_003C_003E1__state = 12;
				return true;
			case 12:
				_003C_003E1__state = -1;
				aVG3DEngine.BAECKMHJHKB.KMMGGEAHPJL.JPECPGFBDJJ();
				_003C_003E2__current = null;
				_003C_003E1__state = 13;
				return true;
			case 13:
				{
					_003C_003E1__state = -1;
					Singleton<MessageSystemEx>.Instance.SendMessage(BCEMBMPDFGJ.OnAvg3DStart, aVG3DEngine, new CJABGJDPIJP(aVG3DEngine.IBLHFEPPAHI.MetaData));
					if (aVG3DEngine.BAECKMHJHKB != null)
					{
						aVG3DEngine.BAECKMHJHKB.OGBHLMJFDBG(pageId);
					}
					return false;
				}
				IL_00b2:
				if (!_003ChideTask_003E5__2.CHBHOPHEGHL())
				{
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_00bf;
				IL_00bf:
				aVG3DEngine.HIENJGPMOIE.CBDPGJEKBIH();
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
				IL_0142:
				if (!aVG3DEngine.IBLHFEPPAHI.DJPJCJCJBJL())
				{
					if (aVG3DEngine.IBLHFEPPAHI.EJFKHEMGBCI())
					{
						LoggerHelper.Error("[AVG3D] CoStartScenario MetaData prepare timeout");
						aVG3DEngine.MPKAPMFAOAK();
						return false;
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 3;
					return true;
				}
				if (aVG3DEngine.FJGEBJEBPJG != null)
				{
					aVG3DEngine.FJGEBJEBPJG.LPGHBBNLIFA(aVG3DEngine);
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 4;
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
	private sealed class GBEMFEGNHIN
	{
		public AVG3DEngine _003C_003E4__this;

		public BIMHIAPDNGO avg3DMetaData;

		internal void HGBMMDJKNHC()
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
			CKCGPBEJCMJ();
		}

		internal void CKCGPBEJCMJ()
		{
			if (_003C_003E4__this.LPANCPHAHIO != null)
			{
				_003C_003E4__this.StopCoroutine(_003C_003E4__this.LPANCPHAHIO);
				_003C_003E4__this.LPANCPHAHIO = null;
			}
			avg3DMetaData.KEJBAKJOBOF();
			avg3DMetaData.BCOELJGOHMO = _003C_003E4__this.dataManager.MetaData.BCOELJGOHMO;
			if (avg3DMetaData.OOELFJLFGBK)
			{
				avg3DMetaData.FOPAOAMGKIC = _003C_003E4__this.dataManager.MetaData.FOPAOAMGKIC;
			}
			if (_003C_003E4__this.IBLHFEPPAHI.MetaData != null)
			{
				_003C_003E4__this.IBLHFEPPAHI.MetaData.DIOEBKHCPJC?.Invoke();
				if (_003C_003E4__this.IBLHFEPPAHI.MetaData.ODHJCKIDCIC)
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(BCEMBMPDFGJ.OnAvg3DEnd, _003C_003E4__this, new INLAKKOIMAP(_003C_003E4__this, _003C_003E4__this.IBLHFEPPAHI.MetaData, _003C_003E4__this.DKNAPGFFHBI.ODNNGFIBLJO));
				}
				_003C_003E4__this.BAECKMHJHKB.MFDFDGMINPK.BKCKMHPEKJI(_003C_003E4__this.IBLHFEPPAHI.MetaData.AEMNNNLIDJP.BJHIGAPDGBP, _003C_003E4__this.IBLHFEPPAHI.MetaData.AEMNNNLIDJP.ACKJBOEOCOA, _003C_003E4__this.LPGPDAKNEJI.FHOINIPDFLF.PDCFPHCGDOI, _003C_003E4__this.LPGPDAKNEJI.FHOINIPDFLF.BCEGPOCBEFE);
			}
			_003C_003E4__this.IBLHFEPPAHI.DJOIBFBMKMG(avg3DMetaData);
			_003C_003E4__this.LPANCPHAHIO = _003C_003E4__this.StartCoroutine(_003C_003E4__this.DMDEOMDCHFG(""));
		}

		public GBEMFEGNHIN()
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
	private sealed class ONHECKJEAHE : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public AVG3DEngine _003C_003E4__this;

		public string pageId;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: Unknown opcode: 0xFC*/;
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
				/*Error near IL_0002: Unknown opcode: 0xFC*/;
			}
		}

		[DebuggerHidden]
		public ONHECKJEAHE(int _003C_003E1__state)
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
			AVG3DEngine aVG3DEngine = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				aVG3DEngine.PEHPPFLMAMF();
				aVG3DEngine.IBLHFEPPAHI.NPPBIKCLLHO();
				goto IL_008b;
			case 1:
				_003C_003E1__state = -1;
				goto IL_008b;
			case 2:
				_003C_003E1__state = -1;
				if (aVG3DEngine.FJGEBJEBPJG != null)
				{
					aVG3DEngine.FJGEBJEBPJG.LPGHBBNLIFA(aVG3DEngine);
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 3;
				return true;
			case 3:
				_003C_003E1__state = -1;
				aVG3DEngine.GGADMIEBMAC.KDDKMIGOKLE();
				_003C_003E2__current = null;
				_003C_003E1__state = 4;
				return true;
			case 4:
				_003C_003E1__state = -1;
				aVG3DEngine.OBOCHOEPDIM();
				_003C_003E2__current = null;
				_003C_003E1__state = 5;
				return true;
			case 5:
				_003C_003E1__state = -1;
				if (aVG3DEngine.IBLHFEPPAHI.EnableCharacterRootMotion)
				{
					aVG3DEngine.IEMJPCPOJKP.IGJCBKBBKBI();
				}
				if (aVG3DEngine.CAEHMHJDEHC != null)
				{
					aVG3DEngine.CAEHMHJDEHC.PGGIPMNNIKI();
				}
				_003C_003E2__current = null;
				_003C_003E1__state = 6;
				return true;
			case 6:
				_003C_003E1__state = -1;
				AVG3DMessageWindowManager.OpenDefaultWindowName = false;
				AVG3DMessageWindowManager.OpenNoTextWindowName = false;
				AVG3DMessageWindowManager.defaultWindowName = "AVG3DPanel";
				aVG3DEngine.MGBOHCMHCOJ.IPBIAMDJGJB = IIHAPHKNLBJ.Default;
				if (aVG3DEngine.IBLHFEPPAHI.MetaData != null && aVG3DEngine.IBLHFEPPAHI.CCFPDLPLAAL.KKAHGMFLIGM.Count != 0)
				{
					if (aVG3DEngine.IBLHFEPPAHI.CCFPDLPLAAL.KKAHGMFLIGM.get_Item(0).NHKPCEKHMKG != IIHAPHKNLBJ.NoText)
					{
						aVG3DEngine.MGBOHCMHCOJ.IPBIAMDJGJB = aVG3DEngine.IBLHFEPPAHI.CCFPDLPLAAL.KKAHGMFLIGM.get_Item(0).NHKPCEKHMKG;
						AVG3DMessageWindowManager.defaultWindowName = aVG3DEngine.IBLHFEPPAHI.CCFPDLPLAAL.KKAHGMFLIGM.get_Item(0).DMODPBBJBGF;
					}
					else
					{
						aVG3DEngine.MGBOHCMHCOJ.IPBIAMDJGJB = aVG3DEngine.IBLHFEPPAHI.CCFPDLPLAAL.KKAHGMFLIGM.get_Item(0).NHKPCEKHMKG;
						IIHAPHKNLBJ iIHAPHKNLBJ = aVG3DEngine.IBLHFEPPAHI.MJKHKJNNGPP();
						AVG3DMessageWindowManager.defaultWindowName = aVG3DEngine.CAEHMHJDEHC.UIType2WindowName.get_Item((iIHAPHKNLBJ == IIHAPHKNLBJ.NoText) ? IIHAPHKNLBJ.Default : iIHAPHKNLBJ);
					}
				}
				AVG3DMessageWindowManager.OpenDefaultWindowName = true;
				aVG3DEngine.MGBOHCMHCOJ.MODMDEEDHKF(AVG3DMessageWindowManager.defaultWindowName, aVG3DEngine.MGBOHCMHCOJ.IPBIAMDJGJB);
				_003C_003E2__current = null;
				_003C_003E1__state = 7;
				return true;
			case 7:
				_003C_003E1__state = -1;
				if (aVG3DEngine.IBLHFEPPAHI.MetaData != null)
				{
					aVG3DEngine.IBLHFEPPAHI.MetaData.AGBEKLOGCKA?.Invoke();
					aVG3DEngine.IBLHFEPPAHI.MetaData.LHJIKALLGHN(JLDANEKNAAH: true);
					aVG3DEngine.IBLHFEPPAHI.MetaData.FAGNLEEIMHG(MDGMOALONOI: true);
					aVG3DEngine.IBLHFEPPAHI.MetaData.CJGGOHGIGDJ();
				}
				aVG3DEngine.BCGKKBBDKBO.ENJMFPACHID();
				_003C_003E2__current = null;
				_003C_003E1__state = 8;
				return true;
			case 8:
				{
					_003C_003E1__state = -1;
					Singleton<MessageSystemEx>.Instance.SendMessage(BCEMBMPDFGJ.OnAvg3DStart, aVG3DEngine, new CJABGJDPIJP(aVG3DEngine.IBLHFEPPAHI.MetaData));
					if (aVG3DEngine.BAECKMHJHKB != null)
					{
						aVG3DEngine.BAECKMHJHKB.IEHFFCNJKLJ(pageId);
					}
					return false;
				}
				IL_008b:
				if (!aVG3DEngine.IBLHFEPPAHI.DJPJCJCJBJL())
				{
					if (aVG3DEngine.IBLHFEPPAHI.EJFKHEMGBCI())
					{
						LoggerHelper.Error("[AVG3D] CoStartContinuousScenario MetaData prepare timeout");
						aVG3DEngine.MPKAPMFAOAK();
						return false;
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				aVG3DEngine.IBLHFEPPAHI.JILAOJOCHLL();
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
	private sealed class MPOPGOFHGHE
	{
		public JJMNCFOEKJH avg3DEndBlackMaskEndInfo;

		public AVG3DEngine _003C_003E4__this;

		public Action _003C_003E9__2;

		public MPOPGOFHGHE()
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

		internal void NAEJKMIGOGH()
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(_003C_003E4__this.dataManager.PGAADELGGII, () =>
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(BCEMBMPDFGJ.OnAvg3DEndBlackMaskEnd, _003C_003E4__this, avg3DEndBlackMaskEndInfo);
			}, Ease.Linear, EECHJBEKAJE: false);
			_003C_003E4__this.GFLELBIAICM();
		}

		internal void PHDKIFOPNAI()
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(BCEMBMPDFGJ.OnAvg3DEndBlackMaskEnd, _003C_003E4__this, avg3DEndBlackMaskEndInfo);
		}
	}

	public static readonly string NameStrForReplace = "{}";

	public bool Paused;

	private AVG3DPage LHKIBIICEFP;

	private AVG3DThread LPGPDAKNEJI;

	private bool PFJJHPBDKLG;

	private AVG3DSelectionManager DEOAJMMKKOB;

	private AVG3DConfig OHOBGIGFMNL;

	[SerializeField]
	private AVG3DUguiManager uiManager;

	private AVG3DMessageWindowManager IOOCPAIIGDO;

	[SerializeField]
	private AVG3DDataManager dataManager;

	[SerializeField]
	private AVG3DTime time;

	[SerializeField]
	private AVG3DVirtualCameraManager virtualCameraManager;

	[SerializeField]
	private AVG3DCameraManager cameraManager;

	[SerializeField]
	private AVG3DSoundManager soundManager;

	[SerializeField]
	private AVG3DCharacterManager characterManager;

	[SerializeField]
	protected GameObject inputManager;

	[SerializeField]
	private AVG3DBacklogManager backlogManager;

	[SerializeField]
	private AVG3DBlackScreenManager blackScreenManager;

	[SerializeField]
	private AVG3DTimelineManager timelineManager;

	private AOMFIHOHBEE ACHCEJPMAHI;

	private Coroutine BMMIAJKNNGP;

	private Coroutine CMFGCDDAFKE;

	private Coroutine JEFCBGNICFN;

	private bool CNPNOELMKNF;

	private Coroutine LPANCPHAHIO;

	private bool KMHAPPFPEAK = true;

	private CinemachineBlendDefinition DHLHLPBNMOF;

	private CinemachineBlendDefinition.Style GKBPEHNGEFP;

	private float PNEPFJBEEAL;

	private string AGKAFJHGEHA;

	private string HIIIGPAPDAC;

	private string BFJLJLIKOCP;

	private string MEMLBIMHGEO;

	private bool GHDEMFLABFE;

	private bool BPDPDCKOLNO;

	private bool JNBPCNAMKEP;

	private bool EIIHHIEDMMJ;

	private GameObject HABHLEHIKIP;

	private bool KAAGKEMJEPC;

	private DepthOfFieldMode BELJONKNPOC = DepthOfFieldMode.Bokeh;

	private float LIEDEMENBLI;

	private float FCNGFBBPAJO;

	private float ANLAOLFDMOI;

	private bool IOCCLMBNCHE;

	private KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF APIKPLPOOIA;

	private bool AKKADPBAMEJ;

	private Coroutine IDKPIIDCOHL;

	public AVG3DPage HFHHKHIGFJG => JGEJNDODHIP.MCJFCCOOKJM(this, ref LHKIBIICEFP);

	public AVG3DThread BAECKMHJHKB
	{
		get
		{
			if (this == null)
			{
				return null;
			}
			if (LPGPDAKNEJI == null)
			{
				LPGPDAKNEJI = JGEJNDODHIP.FPDNHHIDDEA<AVG3DThread>(gameObject);
				LPGPDAKNEJI.LPGHBBNLIFA(this, "MainThread");
			}
			return LPGPDAKNEJI;
		}
	}

	public bool FKHCDFCGPHF => PFJJHPBDKLG;

	public AVG3DSelectionManager DKNAPGFFHBI => JGEJNDODHIP.MCJFCCOOKJM(this, ref DEOAJMMKKOB);

	public AVG3DConfig AKFBPHIKGDJ => JGEJNDODHIP.MCJFCCOOKJM(this, ref OHOBGIGFMNL);

	public AVG3DUguiManager CAEHMHJDEHC => uiManager;

	public AVG3DMessageWindowManager MGBOHCMHCOJ => JGEJNDODHIP.EDMFCKNEDOJ(this, ref IOOCPAIIGDO);

	public AVG3DDataManager IBLHFEPPAHI => dataManager;

	public AVG3DTime FJGEBJEBPJG => time;

	public AVG3DVirtualCameraManager GGADMIEBMAC => virtualCameraManager;

	public AVG3DCameraManager HIENJGPMOIE => cameraManager;

	public AVG3DSoundManager EEIOAOJHJIA => soundManager;

	public AVG3DCharacterManager IEMJPCPOJKP => characterManager;

	public GameObject BDIHCPNKFOO => JGEJNDODHIP.MCJFCCOOKJM(this, ref inputManager);

	public AVG3DBacklogManager JNPKJNOJHMP => JGEJNDODHIP.MCJFCCOOKJM(this, ref backlogManager);

	public AVG3DBlackScreenManager JFMGJDABEPB => JGEJNDODHIP.MCJFCCOOKJM(this, ref blackScreenManager);

	public AVG3DTimelineManager MIAELJHKMCK => timelineManager;

	public AOMFIHOHBEE BCGKKBBDKBO
	{
		get
		{
			if (ACHCEJPMAHI == null)
			{
				ACHCEJPMAHI = new AOMFIHOHBEE();
			}
			return ACHCEJPMAHI;
		}
	}

	public bool PKDGPAJBEAC => CNPNOELMKNF;

	private void GFLELBIAICM()
	{
		try
		{
			HELPFJAMCJN();
		}
		catch (Exception ex)
		{
			if (ex != null)
			{
				LoggerHelper.Error("[AVG3D] InternalClearOnEnd caughtException: Message : " + ex.Message + ", StackTrace : " + ex.StackTrace + ".");
			}
		}
		finally
		{
			if (IBLHFEPPAHI.MetaData != null)
			{
				IBLHFEPPAHI.MetaData.DIOEBKHCPJC?.Invoke();
			}
			if (IBLHFEPPAHI.MetaData.ODHJCKIDCIC)
			{
				Singleton<MessageSystemEx>.Instance.SendMessage(BCEMBMPDFGJ.OnAvg3DEnd, this, new INLAKKOIMAP(this, IBLHFEPPAHI.MetaData, DKNAPGFFHBI.ODNNGFIBLJO));
			}
			BAECKMHJHKB.MFDFDGMINPK.BKCKMHPEKJI(IBLHFEPPAHI.MetaData.AEMNNNLIDJP.BJHIGAPDGBP, IBLHFEPPAHI.MetaData.AEMNNNLIDJP.ACKJBOEOCOA, LPGPDAKNEJI.FHOINIPDFLF.PDCFPHCGDOI, LPGPDAKNEJI.FHOINIPDFLF.BCEGPOCBEFE);
			Singleton<MessageSystemEx>.Instance.SendMessage(BCEMBMPDFGJ.OnAvg3DFinalEnd, this, new INLAKKOIMAP(this, IBLHFEPPAHI.MetaData, DKNAPGFFHBI.ODNNGFIBLJO));
			JHOAEDACDKE();
			BAECKMHJHKB.MPKAPMFAOAK();
			JFKGEEFBJHI();
		}
	}

	private void OnDestroy()
	{
		StopAllCoroutines();
	}

	[IteratorStateMachine(typeof(PCIAMGBAHJH))]
	private IEnumerator CMGHEPJJCFK()
	{
		//yield-return decompiler failed: Could not find currentField
		return new PCIAMGBAHJH(0)
		{
			_003C_003E4__this = this
		};
	}

	[CompilerGenerated]
	private void IGMHEEKNEHD()
	{
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
		GFLELBIAICM();
	}

	public void PEHPPFLMAMF()
	{
		JHOAEDACDKE();
		NGLKLHFIJEK();
	}

	public void JFKGEEFBJHI()
	{
		IBLHFEPPAHI.GALCGKAKIDD(KGHPEMADGFE: false);
		IBLHFEPPAHI.NIJCKENBIHJ();
		AVG3DMainSystem.IMEHFOJFKKB.gameObject.KJKHOEOBEPE(JLDANEKNAAH: false);
		CNPNOELMKNF = false;
	}

	public void AKCBLNDDJFG()
	{
	}

	public bool IKOENNNHIEF()
	{
		bool aKKADPBAMEJ = AKKADPBAMEJ;
		AKKADPBAMEJ = false;
		return aKKADPBAMEJ;
	}

	public void KBECHKOOGKI()
	{
		LoggerHelper.Info("AVG3D StartGame");
		CNPNOELMKNF = true;
		AVG3DMainSystem.IMEHFOJFKKB.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.IDNGBGCMLIL(ICFJNIIILKJ.DisableMove);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.BPILAHNIGPC(NMBFAHLNFFF: false);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.KPKDEOOEDBK(LHAKAMMMCHM: false);
		}
		APIKPLPOOIA = Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH();
		APIKPLPOOIA?.DLODMMBEMDK(NGADOECMJMP: false);
		if (BMMIAJKNNGP != null)
		{
			StopCoroutine(BMMIAJKNNGP);
			BMMIAJKNNGP = null;
		}
		BMMIAJKNNGP = StartCoroutine(CMGHEPJJCFK());
	}

	[IteratorStateMachine(typeof(LCIBCANBEGL))]
	private IEnumerator CAFLAOGJHOK(string DDDBJCFCICI)
	{
		//yield-return decompiler failed: Could not find currentField
		return new LCIBCANBEGL(0)
		{
			_003C_003E4__this = this,
			pageId = DDDBJCFCICI
		};
	}

	public virtual void ECPIINKIICN()
	{
		AKFBPHIKGDJ.FJAMFMFDBHL();
		BOMPOBOAJCD();
	}

	private void JHOAEDACDKE()
	{
		AVG3DMessageWindowManager.OpenDefaultWindowName = false;
		AVG3DMessageWindowManager.OpenNoTextWindowName = false;
		KMHAPPFPEAK = true;
		AGKAFJHGEHA = string.Empty;
		HIIIGPAPDAC = string.Empty;
		BFJLJLIKOCP = string.Empty;
		MEMLBIMHGEO = string.Empty;
		EIIHHIEDMMJ = false;
		GHDEMFLABFE = false;
		BPDPDCKOLNO = false;
		JNBPCNAMKEP = false;
		Paused = false;
		HFHHKHIGFJG.NIJCKENBIHJ();
		JNPKJNOJHMP.NIJCKENBIHJ();
		JFMGJDABEPB.NIJCKENBIHJ();
		DKNAPGFFHBI.NIJCKENBIHJ();
		CAEHMHJDEHC.NIJCKENBIHJ();
		EEIOAOJHJIA.NIJCKENBIHJ();
		FJGEBJEBPJG.NIJCKENBIHJ();
		BAECKMHJHKB.NIJCKENBIHJ();
		HIENJGPMOIE.NIJCKENBIHJ();
		GGADMIEBMAC.NIJCKENBIHJ();
		IEMJPCPOJKP.NIJCKENBIHJ();
		MIAELJHKMCK.NIJCKENBIHJ();
		BCGKKBBDKBO.NIJCKENBIHJ();
		AKFBPHIKGDJ.NIJCKENBIHJ();
	}

	public void BOMPOBOAJCD()
	{
		if (MGBOHCMHCOJ == null || MGBOHCMHCOJ.EBHJKJACFCB == null || MGBOHCMHCOJ.EBHJKJACFCB.DMDCACPDDHA == null)
		{
			return;
		}
		foreach (PJKAAPKBLLK value in MGBOHCMHCOJ.PJOHOJLIPML.Values)
		{
			value?.DMDCACPDDHA?.AKJCBIGAPDJ(AKFBPHIKGDJ.BLMIFFFMNDC);
		}
		foreach (PJKAAPKBLLK value2 in MGBOHCMHCOJ.PJOHOJLIPML.Values)
		{
			value2?.DMDCACPDDHA?.GMMEOOPKAOG(DKNAPGFFHBI.IMFMKLGPHBM == 0);
		}
	}

	[CompilerGenerated]
	private void GHABLIIEKJC()
	{
		if (JEFCBGNICFN != null)
		{
			StopCoroutine(JEFCBGNICFN);
			JEFCBGNICFN = null;
		}
		JEFCBGNICFN = StartCoroutine(CAFLAOGJHOK(""));
	}

	[IteratorStateMachine(typeof(ONHECKJEAHE))]
	private IEnumerator DMDEOMDCHFG(string DDDBJCFCICI)
	{
		//yield-return decompiler failed: Could not find currentField
		return new ONHECKJEAHE(0)
		{
			_003C_003E4__this = this,
			pageId = DDDBJCFCICI
		};
	}

	private void Update()
	{
		BCGKKBBDKBO?.LKOLLIOIEBI();
		BAECKMHJHKB?.AHOLKABINKB?.LKOLLIOIEBI();
	}

	private void OBOCHOEPDIM()
	{
		if (IBLHFEPPAHI.MetaData != null && IBLHFEPPAHI.CCFPDLPLAAL.GEDCMAFOFHF.Count > 0)
		{
			foreach (EJCGEHCEBMA item in IBLHFEPPAHI.CCFPDLPLAAL.GEDCMAFOFHF)
			{
				item.IDELALHLBFE(this);
			}
		}
		if (IBLHFEPPAHI.MetaData != null && IBLHFEPPAHI.CCFPDLPLAAL.NJHNMAFCMBC.Count > 0)
		{
			using List<BCFLKLNMPLN>.Enumerator enumerator2 = IBLHFEPPAHI.CCFPDLPLAAL.NJHNMAFCMBC.GetEnumerator();
			if (enumerator2.MoveNext())
			{
				enumerator2.Current.IDELALHLBFE(this);
			}
		}
		if (IBLHFEPPAHI.MetaData == null || IBLHFEPPAHI.CCFPDLPLAAL.LKPKBPMIICC.Count <= 0)
		{
			return;
		}
		foreach (DIOEGHKJIFN item2 in IBLHFEPPAHI.CCFPDLPLAAL.LKPKBPMIICC)
		{
			item2.IDELALHLBFE(this);
		}
	}

	private bool KCPPAFCKHMA()
	{
		if (IBLHFEPPAHI.MetaData != null && IBLHFEPPAHI.MetaData.BCOELJGOHMO)
		{
			return true;
		}
		return false;
	}

	internal void HJKBGIBHMPG()
	{
		Paused = true;
		if (IBLHFEPPAHI != null && IBLHFEPPAHI.MetaData != null)
		{
			IBLHFEPPAHI.MetaData.HEAHGBMBIPL();
		}
		if (FJGEBJEBPJG != null)
		{
			FJGEBJEBPJG.HEAHGBMBIPL();
		}
		if (BAECKMHJHKB != null)
		{
			BAECKMHJHKB.OJGAHENAIIK();
		}
		if (EEIOAOJHJIA != null)
		{
			EEIOAOJHJIA.HEAHGBMBIPL();
		}
		if (MIAELJHKMCK != null)
		{
			MIAELJHKMCK.HEAHGBMBIPL();
		}
		if (AKFBPHIKGDJ != null)
		{
			AKFBPHIKGDJ.HEAHGBMBIPL();
		}
		if (CAEHMHJDEHC != null)
		{
			CAEHMHJDEHC.HEAHGBMBIPL();
		}
		if (BCGKKBBDKBO != null)
		{
			BCGKKBBDKBO.HEAHGBMBIPL();
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(BCEMBMPDFGJ.OnAvg3DPause, this, null);
	}

	private bool FDFHMKJNIPO()
	{
		if (IBLHFEPPAHI.MetaData != null && IBLHFEPPAHI.MetaData.MPGAELOIKBD.Count != 0 && IBLHFEPPAHI.MetaData.MPGAELOIKBD.get_Item(0))
		{
			return true;
		}
		return false;
	}

	private void IEOFFKAGCCF()
	{
		LoggerHelper.Info("AVG3D PreStartOperation");
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: false);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CKHJMCOHGNI(NMBFAHLNFFF: false);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: false);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.HIJOCCOCBAH(CursorLockMode.None);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(!IBLHFEPPAHI.HideCommander);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ALDDOODKMKP(!IBLHFEPPAHI.HideCommander);
			DHLHLPBNMOF = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBGJLGPFBLK.cameraBrain.m_DefaultBlend;
			GKBPEHNGEFP = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBGJLGPFBLK.cameraBrain.m_DefaultBlend.m_Style;
			PNEPFJBEEAL = MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBGJLGPFBLK.cameraBrain.m_DefaultBlend.m_Time;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBGJLGPFBLK.cameraBrain.m_DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Style.Cut, 0f);
			if (IBLHFEPPAHI.HideOtherCharacters)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.OPMFBEHBEMA(KGLHBNLBMMA: false);
				if (IBLHFEPPAHI.MetaData != null)
				{
					MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.BGDBIELGLEN(IBLHFEPPAHI.MetaData.IGPJNKMKENC);
				}
			}
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.IPINHBMLKBD(IDJOLHPECMD: false);
		}
		if (HABHLEHIKIP == null)
		{
			HABHLEHIKIP = GameObject.Find("_LightSetting/_PostEffect");
		}
		if (HABHLEHIKIP != null)
		{
			Volume component = HABHLEHIKIP.GetComponent<Volume>();
			if (component != null && component.profile.TryGet<DepthOfField>(out var component2))
			{
				KAAGKEMJEPC = component2.active;
				BELJONKNPOC = component2.mode.value;
				LIEDEMENBLI = component2.focusDistance.value;
				FCNGFBBPAJO = component2.focalLength.value;
				ANLAOLFDMOI = component2.aperture.value;
			}
		}
		if (Singleton<KOOODOBOGBA>.Instance != null)
		{
			if (IBLHFEPPAHI.MetaData != null && IBLHFEPPAHI.MetaData.ACFCHHFPLNB)
			{
				IOCCLMBNCHE = false;
			}
			else
			{
				IOCCLMBNCHE = Singleton<KOOODOBOGBA>.Instance.BANBOOHPDGP.enabled;
			}
			Singleton<KOOODOBOGBA>.Instance.BANBOOHPDGP.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		KMHAPPFPEAK = Singleton<KOOODOBOGBA>.Instance.KMKDHDLJMKE();
		Singleton<KOOODOBOGBA>.Instance.CFPLPPJHHFG(NMBFAHLNFFF: true);
		if (IBLHFEPPAHI.DisableLobbyBGM)
		{
			AGKAFJHGEHA = CriWareAudioController.s_CurBGMSheet;
			HIIIGPAPDAC = CriWareAudioController.s_CurBGMCue;
			BFJLJLIKOCP = CriWareAudioController.CurBGMSelector;
			MEMLBIMHGEO = CriWareAudioController.CurBGMLabel;
			CriWareAudioController.AHLADIMICNF();
		}
	}

	public bool BCJJEJAMLNJ()
	{
		if (BAECKMHJHKB == null)
		{
			return false;
		}
		if (!BAECKMHJHKB.IOBKEGAGLCC())
		{
			return false;
		}
		if (DKNAPGFFHBI == null)
		{
			return false;
		}
		if (CAEHMHJDEHC == null)
		{
			return false;
		}
		if (MGBOHCMHCOJ == null)
		{
			return false;
		}
		if (IBLHFEPPAHI == null)
		{
			return false;
		}
		if (FJGEBJEBPJG == null)
		{
			return false;
		}
		if (GGADMIEBMAC == null)
		{
			return false;
		}
		if (HIENJGPMOIE == null)
		{
			return false;
		}
		if (EEIOAOJHJIA == null)
		{
			return false;
		}
		if (IEMJPCPOJKP == null)
		{
			return false;
		}
		if (BDIHCPNKFOO == null)
		{
			return false;
		}
		if (JNPKJNOJHMP == null)
		{
			return false;
		}
		if (JFMGJDABEPB == null)
		{
			return false;
		}
		if (MIAELJHKMCK == null)
		{
			return false;
		}
		return true;
	}

	private void HELPFJAMCJN()
	{
		LoggerHelper.Info("AVG3D RevertOperation");
		if (!FDFHMKJNIPO())
		{
			if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.AMMNNADFPOD(KGLHBNLBMMA: true);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.CKHJMCOHGNI(NMBFAHLNFFF: true);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.InputMgr.LLLMLHBPLLA(JMIBAFKJDJF: false);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.IDNGBGCMLIL(ICFJNIIILKJ.FreeMove);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.FCHGPGONDMM(HAMJCPFIONN: true);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.ModelMgr.ALDDOODKMKP(LHAKAMMMCHM: true);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.BPILAHNIGPC(NMBFAHLNFFF: true);
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.KPKDEOOEDBK(LHAKAMMMCHM: true);
			}
			KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF mCCHHLJGDBF = Singleton<KOOODOBOGBA>.Instance.LIMOMLFDKAH();
			if (mCCHHLJGDBF != null && mCCHHLJGDBF.MLLNNPOCEDM.TryGetComponent<UIKeyboardEventMono>(out var component))
			{
				component.enabled = true;
			}
			APIKPLPOOIA?.DLODMMBEMDK(NGADOECMJMP: true);
			if (IBLHFEPPAHI.MetaData != null)
			{
				if (IBLHFEPPAHI.MetaData.LJBINKBABNK)
				{
					Singleton<KOOODOBOGBA>.Instance.OPHLBDJCJNL(KOOODOBOGBA.OFPKOLFGBEM.Default);
				}
			}
			else
			{
				Singleton<KOOODOBOGBA>.Instance.OPHLBDJCJNL(KOOODOBOGBA.OFPKOLFGBEM.Default);
			}
		}
		if (IBLHFEPPAHI.MetaData != null)
		{
			IBLHFEPPAHI.MetaData.MBFGHMLMNKL();
		}
		if (MonoSingleton<LobbyHelper>.IMEHFOJFKKB != null)
		{
			if (IBLHFEPPAHI.HideOtherCharacters)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.RoomMgr.OPMFBEHBEMA(KGLHBNLBMMA: true);
			}
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.PartyItemsManager.IPINHBMLKBD(IDJOLHPECMD: true);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.CameraMgr.CBGJLGPFBLK.cameraBrain.m_DefaultBlend = DHLHLPBNMOF;
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB.GunModelManager.OINIOEJHLNJ(MonoSingleton<LobbyHelper>.IMEHFOJFKKB.LobbySceneManager.EEIEEAHLPLH);
		}
		if (HABHLEHIKIP == null)
		{
			HABHLEHIKIP = GameObject.Find("_LightSetting/_PostEffect");
		}
		if (HABHLEHIKIP != null)
		{
			Volume component2 = HABHLEHIKIP.GetComponent<Volume>();
			if (component2 != null && component2.profile.TryGet<DepthOfField>(out var component3))
			{
				component3.active = KAAGKEMJEPC;
				component3.mode.Override(BELJONKNPOC);
				component3.focusDistance.Override(LIEDEMENBLI);
				component3.focalLength.Override(FCNGFBBPAJO);
				component3.aperture.Override(ANLAOLFDMOI);
			}
		}
		if (Singleton<KOOODOBOGBA>.Instance != null)
		{
			Singleton<KOOODOBOGBA>.Instance.BANBOOHPDGP.KJKHOEOBEPE(IOCCLMBNCHE);
		}
		Singleton<KOOODOBOGBA>.Instance.CFPLPPJHHFG(KMHAPPFPEAK);
		if (IBLHFEPPAHI.DisableLobbyBGM)
		{
			LobbyHelper.NMCLGDJLOOG()?.NBHMHMBKFDF();
		}
		if (IBLHFEPPAHI.MetaData != null && IBLHFEPPAHI.MetaData.LGHBDIOAGOM)
		{
			AKKADPBAMEJ = true;
			HIENJGPMOIE.EEFBLFGBBAO();
		}
	}

	public void JFBBAACJADL()
	{
		LoggerHelper.Info("AVG3D StopGame");
		if (BAECKMHJHKB != null)
		{
			BAECKMHJHKB.MKLDEHJEHIM();
		}
	}

	private void NGLKLHFIJEK()
	{
		DKNAPGFFHBI.PEHPPFLMAMF();
		BAECKMHJHKB.PEHPPFLMAMF();
	}

	public void MLJFNPFHCPC(HHLNPOJHFGN IMJEPJKHLDA)
	{
		switch (IMJEPJKHLDA)
		{
		case HHLNPOJHFGN.Timeline:
			GHDEMFLABFE = true;
			break;
		case HHLNPOJHFGN.DefaultUI:
			BPDPDCKOLNO = true;
			break;
		case HHLNPOJHFGN.FirstPage:
			JNBPCNAMKEP = true;
			break;
		}
		if (dataManager.OHILKJLJJML && !EIIHHIEDMMJ && (GHDEMFLABFE || JNBPCNAMKEP) && BPDPDCKOLNO)
		{
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.ModelMgr?.IDNGBGCMLIL(ICFJNIIILKJ.DisableMove);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.ModelMgr?.FCHGPGONDMM(!IBLHFEPPAHI.HideCommander);
			MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.ModelMgr?.ALDDOODKMKP(!IBLHFEPPAHI.HideCommander);
			EIIHHIEDMMJ = true;
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(dataManager.PGAADELGGII, () =>
			{
			}, Ease.Linear, EECHJBEKAJE: false);
		}
	}

	internal void DGCOGCFCDML()
	{
		Paused = false;
		if (IBLHFEPPAHI != null && IBLHFEPPAHI.MetaData != null)
		{
			IBLHFEPPAHI.MetaData.JNGEEGEOFCI();
		}
		if (FJGEBJEBPJG != null)
		{
			FJGEBJEBPJG.JNGEEGEOFCI();
		}
		if (BAECKMHJHKB != null)
		{
			BAECKMHJHKB.FPINJMMEOEO();
		}
		if (EEIOAOJHJIA != null)
		{
			EEIOAOJHJIA.JNGEEGEOFCI();
		}
		if (MIAELJHKMCK != null)
		{
			MIAELJHKMCK.JNGEEGEOFCI();
		}
		if (AKFBPHIKGDJ != null)
		{
			AKFBPHIKGDJ.JNGEEGEOFCI();
		}
		if (CAEHMHJDEHC != null)
		{
			CAEHMHJDEHC.JNGEEGEOFCI();
		}
		if (BCGKKBBDKBO != null)
		{
			BCGKKBBDKBO.JNGEEGEOFCI();
		}
		Singleton<MessageSystemEx>.Instance.SendMessage(BCEMBMPDFGJ.OnAvg3DResume, this, null);
	}

	public void NADCEHNLHDJ()
	{
		LoggerHelper.Info("AVG3D ForceStopGame");
		if (BAECKMHJHKB != null)
		{
			BAECKMHJHKB.HBNICFJMNEM();
		}
	}

	public void MPKAPMFAOAK()
	{
		if (BMMIAJKNNGP != null)
		{
			StopCoroutine(BMMIAJKNNGP);
			BMMIAJKNNGP = null;
		}
		if (CMFGCDDAFKE != null)
		{
			StopCoroutine(CMFGCDDAFKE);
			CMFGCDDAFKE = null;
		}
		if (JEFCBGNICFN != null)
		{
			StopCoroutine(JEFCBGNICFN);
			JEFCBGNICFN = null;
		}
		if (LPANCPHAHIO != null)
		{
			StopCoroutine(LPANCPHAHIO);
			LPANCPHAHIO = null;
		}
		BAECKMHJHKB.StopAllCoroutines();
		if (FDFHMKJNIPO() || KCPPAFCKHMA())
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(dataManager.PGAADELGGII, () =>
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
				GFLELBIAICM();
			}, Ease.Linear, EECHJBEKAJE: false);
		}
		else if (dataManager.EnableEndBlackScreen)
		{
			MPOPGOFHGHE CS_0024_003C_003E8__locals6 = new MPOPGOFHGHE();
			CS_0024_003C_003E8__locals6._003C_003E4__this = this;
			CS_0024_003C_003E8__locals6.avg3DEndBlackMaskEndInfo = new JJMNCFOEKJH(IBLHFEPPAHI.MetaData);
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(dataManager.PGAADELGGII, () =>
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ENBAFMLACDM(CS_0024_003C_003E8__locals6._003C_003E4__this.dataManager.PGAADELGGII, () =>
				{
					Singleton<MessageSystemEx>.Instance.SendMessage(BCEMBMPDFGJ.OnAvg3DEndBlackMaskEnd, CS_0024_003C_003E8__locals6._003C_003E4__this, CS_0024_003C_003E8__locals6.avg3DEndBlackMaskEndInfo);
				}, Ease.Linear, EECHJBEKAJE: false);
				CS_0024_003C_003E8__locals6._003C_003E4__this.GFLELBIAICM();
			}, Ease.Linear, EECHJBEKAJE: false);
		}
		else
		{
			if (dataManager.ForceCloseEnhanceBlack)
			{
				Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(0f);
			}
			GFLELBIAICM();
		}
	}

	public void IOCBLBEMLBF(BIMHIAPDNGO OCOBNKEAJOB)
	{
		GBEMFEGNHIN CS_0024_003C_003E8__locals6 = new GBEMFEGNHIN();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.avg3DMetaData = OCOBNKEAJOB;
		if (CS_0024_003C_003E8__locals6.avg3DMetaData != null && !CS_0024_003C_003E8__locals6.avg3DMetaData.HBBLFJKELIK)
		{
			CS_0024_003C_003E8__locals6.CKCGPBEJCMJ();
			return;
		}
		Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.NEDHMMFFCGB(dataManager.PGAADELGGII, () =>
		{
			Singleton<KOOODOBOGBA>.Instance.JJDPNBIFBPH.ANKIKPLJDEB(1f);
			CS_0024_003C_003E8__locals6.CKCGPBEJCMJ();
		}, Ease.Linear, EECHJBEKAJE: false);
	}
}
