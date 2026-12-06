using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using SuperScrollView;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DIEHIGIJJBF : CGPCAGADJHC, NFLGCFOPDNM
{
	public struct KJHHMBMIIHC
	{
		public AEMMAGNNCEO ENADOCEEBKN;

		public bool LPCOIPPACDF;
	}

	private sealed class EFGLAHABMAJ : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler
	{
		private DIEHIGIJJBF OGAHJJLDFAI;

		private ScrollRect BHIFKJAJKLK;

		public EFGLAHABMAJ()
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

		public void OnDrag(PointerEventData IKDKPBFGCLO)
		{
			OGAHJJLDFAI?.IJFBINLFPAK(BHIFKJAJKLK, IKDKPBFGCLO);
		}

		public bool IJIIDJOFAKL(DIEHIGIJJBF AGFOOEIJDHF)
		{
			return OGAHJJLDFAI == AGFOOEIJDHF;
		}

		public void OnEndDrag(PointerEventData IKDKPBFGCLO)
		{
			OGAHJJLDFAI?.IIGPKGLOHEN(BHIFKJAJKLK, IKDKPBFGCLO);
		}

		public void DNGOOEBKGBL(DIEHIGIJJBF AGFOOEIJDHF, ScrollRect DGDEAALIDFK)
		{
			OGAHJJLDFAI = AGFOOEIJDHF;
			BHIFKJAJKLK = DGDEAALIDFK;
		}

		public void BJDOOBMGAJD(DIEHIGIJJBF AGFOOEIJDHF)
		{
			if (OGAHJJLDFAI == AGFOOEIJDHF)
			{
				OGAHJJLDFAI = null;
				BHIFKJAJKLK = null;
			}
		}

		public void OnBeginDrag(PointerEventData IKDKPBFGCLO)
		{
			OGAHJJLDFAI?.CFOPGAIDILI(BHIFKJAJKLK, IKDKPBFGCLO);
		}
	}

	[CompilerGenerated]
	private sealed class CLJGGGBJNDI
	{
		public DIEHIGIJJBF _003C_003E4__this;

		public AEMMAGNNCEO zoneType;

		internal void BFOFOPNCHFD(uint _)
		{
			_003C_003E4__this.BNODMCPCKDL(zoneType);
		}

		public CLJGGGBJNDI()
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
	private sealed class APNOFPELJIE
	{
		public DIEHIGIJJBF _003C_003E4__this;

		public AEMMAGNNCEO zoneType;

		public APNOFPELJIE()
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

		internal void MGJIABLOFFI(object _)
		{
			_003C_003E4__this.MFBCCJDPCDG(zoneType);
		}
	}

	[CompilerGenerated]
	private sealed class OCMEHCHHJLG
	{
		public List<Animator> animators;

		public DIEHIGIJJBF _003C_003E4__this;

		public float fadeOutDuration;

		public Action<object> _003C_003E9__1;

		internal void FCDNIFGEJCN(object __)
		{
			_003C_003E4__this.OCILMNIIEGJ();
		}

		public OCMEHCHHJLG()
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

		internal void OLJHAFNFNPL(object _)
		{
			foreach (Animator item in animators)
			{
				if (item != null)
				{
					item.SetTrigger("FadeOut");
				}
			}
			_003C_003E4__this.MCOMKENLHFH = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(fadeOutDuration, (object __) =>
			{
				_003C_003E4__this.OCILMNIIEGJ();
			});
		}
	}

	[CompilerGenerated]
	private sealed class BLFKFDFMMGI
	{
		public Func<EKOFJMJNECE, bool> canEquip;

		internal void FJIOHKMBBNH(int _, BOIMMELAFPE itemView)
		{
			if (itemView != null && !itemView.JPCDKDEOKMG.AFFJPPPMDLD)
			{
				itemView.CIAALIDINMA(canEquip);
			}
		}

		public BLFKFDFMMGI()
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

		internal void NKJBPOBOPBO(int _, CALLGFMODLG itemView)
		{
			itemView?.DCIALPAMCIM(canEquip);
		}

		internal void LOEBMFDIHNE(int _, BOIMMELAFPE itemView)
		{
			itemView?.CIAALIDINMA(canEquip);
		}
	}

	[CompilerGenerated]
	private sealed class IAAJNGBCPPO
	{
		public Func<EKOFJMJNECE, bool> canEquip;

		public IAAJNGBCPPO()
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

		internal void LMLIELHHMNL(int _, BOIMMELAFPE itemView)
		{
			if (itemView != null && itemView.JPCDKDEOKMG.AFFJPPPMDLD)
			{
				itemView.CIAALIDINMA(canEquip);
			}
		}
	}

	[CompilerGenerated]
	private sealed class OEDKEPNACOK
	{
		public EFCOCGGDIFI proxy;

		public Func<EKOFJMJNECE, HIHIFAFGBPG, bool> canDrop;

		public EKOFJMJNECE target;

		internal void BFLKILCJMDC(int slotIndex, BOIMMELAFPE itemView)
		{
			if (proxy.IOLDNOPABJF(slotIndex, out var OEDJAIAEONJ) && OEDJAIAEONJ.AFFJPPPMDLD && canDrop(target, OEDJAIAEONJ))
			{
				itemView?.MFCJPDELFJN();
			}
		}

		public OEDKEPNACOK()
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
	private sealed class GMDIHEPKJLJ
	{
		public EFCOCGGDIFI proxy;

		public Func<EKOFJMJNECE, HIHIFAFGBPG, bool> canDrop;

		public EKOFJMJNECE target;

		public GMDIHEPKJLJ()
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

		internal void DENOCJIJNHD(int slotIndex, BOIMMELAFPE itemView)
		{
			if (proxy.MHOOOHNFEFG(slotIndex, out var OEDJAIAEONJ) && OEDJAIAEONJ.AFFJPPPMDLD && canDrop(target, OEDJAIAEONJ))
			{
				itemView?.MFCJPDELFJN();
			}
		}
	}

	[CompilerGenerated]
	private sealed class KNGCCJPBBBE : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public DIEHIGIJJBF _003C_003E4__this;

		private bool isPc;

		public bool _003C_003E3__isPc;

		private ScrollListChild _003Ccontainer_003E5__2;

		private IEnumerator<object> _003C_003E7__wrap2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				/*Error near IL_0002: stloc 3 (out-of-bounds)*/;
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0003: ldloc 1 (out-of-bounds)*/)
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
				/*Error near IL_0002: stloc 3 (out-of-bounds)*/;
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0003: ldloc 1 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		private unsafe void KIKNPGLNOMG()
		{
			//IL_0005: Invalid comparison between F4 and Unknown
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (*(float*)(nint)/*Error near IL_0003: Stack underflow*/ <= (float)/*Error near IL_0003: ldarg 2 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ >= /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0009: Metadata token must be either a methoddef, memberref or methodspec*/;
		}

		[DebuggerHidden]
		public KNGCCJPBBBE(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			switch (_003C_003E1__state)
			{
			case -3:
			case 1:
				try
				{
					break;
				}
				finally
				{
					CFLOAMBEKHM();
				}
			case -4:
			case 3:
				try
				{
					break;
				}
				finally
				{
					LPPHLEGPGFA();
				}
			case -5:
			case 4:
				try
				{
					break;
				}
				finally
				{
					HLPHENMKAMD();
				}
			case -6:
			case 7:
				try
				{
					break;
				}
				finally
				{
					KIKNPGLNOMG();
				}
			case -2:
			case -1:
			case 0:
			case 2:
			case 5:
			case 6:
				break;
			}
		}

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				DIEHIGIJJBF dIEHIGIJJBF = _003C_003E4__this;
				switch (num)
				{
				default:
					return false;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E7__wrap2 = dIEHIGIJJBF.GPKMEAMNMLB(dIEHIGIJJBF.FNPHJJHKION).GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_008c;
				case 1:
					_003C_003E1__state = -3;
					goto IL_008c;
				case 2:
					_003C_003E1__state = -1;
					_003C_003E7__wrap2 = dIEHIGIJJBF.LNHFDEMDJDC(dIEHIGIJJBF.FNPHJJHKION, dIEHIGIJJBF.DHKEFJCBLCK, isPc).GetEnumerator();
					_003C_003E1__state = -4;
					goto IL_0120;
				case 3:
					_003C_003E1__state = -4;
					goto IL_0120;
				case 4:
					_003C_003E1__state = -5;
					goto IL_018c;
				case 5:
					_003C_003E1__state = -1;
					dIEHIGIJJBF.KNDIEJIBMPE(_003Ccontainer_003E5__2);
					_003C_003E2__current = null;
					_003C_003E1__state = 6;
					return true;
				case 6:
					_003C_003E1__state = -1;
					_003C_003E7__wrap2 = dIEHIGIJJBF.NONBCGJLANG().GetEnumerator();
					_003C_003E1__state = -6;
					break;
				case 7:
					{
						_003C_003E1__state = -6;
						break;
					}
					IL_0120:
					if (_003C_003E7__wrap2.MoveNext())
					{
						object current = _003C_003E7__wrap2.Current;
						_003C_003E2__current = current;
						_003C_003E1__state = 3;
						return true;
					}
					LPPHLEGPGFA();
					_003C_003E7__wrap2 = null;
					_003C_003E7__wrap2 = dIEHIGIJJBF.FNAGOHBBCNK(dIEHIGIJJBF.FNPHJJHKION, dIEHIGIJJBF.DHKEFJCBLCK).GetEnumerator();
					_003C_003E1__state = -5;
					goto IL_018c;
					IL_018c:
					if (_003C_003E7__wrap2.MoveNext())
					{
						object current2 = _003C_003E7__wrap2.Current;
						_003C_003E2__current = current2;
						_003C_003E1__state = 4;
						return true;
					}
					HLPHENMKAMD();
					_003C_003E7__wrap2 = null;
					dIEHIGIJJBF.PLDMFPDMAHN.transform.parent.KJKHOEOBEPE(dIEHIGIJJBF.DKJJIPDKHBF || !isPc);
					_003Ccontainer_003E5__2 = (isPc ? dIEHIGIJJBF.ONJHGMOGOOA : dIEHIGIJJBF.GHLECCDMGKC(dIEHIGIJJBF.ONJHGMOGOOA));
					if (isPc)
					{
						dIEHIGIJJBF.LFOLAHAOLLG(AEMMAGNNCEO.MainBag, _003Ccontainer_003E5__2.transform as RectTransform);
					}
					_003C_003E2__current = null;
					_003C_003E1__state = 5;
					return true;
					IL_008c:
					if (_003C_003E7__wrap2.MoveNext())
					{
						object current3 = _003C_003E7__wrap2.Current;
						_003C_003E2__current = current3;
						_003C_003E1__state = 1;
						return true;
					}
					CFLOAMBEKHM();
					_003C_003E7__wrap2 = null;
					dIEHIGIJJBF.ONKKLLMGLGA();
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
					return true;
				}
				if (_003C_003E7__wrap2.MoveNext())
				{
					object current4 = _003C_003E7__wrap2.Current;
					_003C_003E2__current = current4;
					_003C_003E1__state = 7;
					return true;
				}
				KIKNPGLNOMG();
				_003C_003E7__wrap2 = null;
				return false;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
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

		[DebuggerHidden]
		IEnumerator<object> IEnumerable<object>.GetEnumerator()
		{
			KNGCCJPBBBE kNGCCJPBBBE;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				kNGCCJPBBBE = this;
			}
			else
			{
				kNGCCJPBBBE = new KNGCCJPBBBE(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			kNGCCJPBBBE.isPc = _003C_003E3__isPc;
			return kNGCCJPBBBE;
		}

		private unsafe void CFLOAMBEKHM()
		{
			//IL_0005: Invalid comparison between F4 and Unknown
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (*(float*)(nint)/*Error near IL_0003: Stack underflow*/ <= (float)/*Error near IL_0003: ldarg 2 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ >= /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0009: Metadata token must be either a methoddef, memberref or methodspec*/;
		}

		private unsafe void HLPHENMKAMD()
		{
			//IL_0005: Invalid comparison between F4 and Unknown
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (*(float*)(nint)/*Error near IL_0003: Stack underflow*/ <= (float)/*Error near IL_0003: ldarg 2 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ >= /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0009: Metadata token must be either a methoddef, memberref or methodspec*/;
		}

		private unsafe void LPPHLEGPGFA()
		{
			//IL_0005: Invalid comparison between F4 and Unknown
			if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (*(float*)(nint)/*Error near IL_0003: Stack underflow*/ <= (float)/*Error near IL_0003: ldarg 2 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0009: Stack underflow*/ >= /*Error near IL_0009: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0009: Metadata token must be either a methoddef, memberref or methodspec*/;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<object>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class GEOHMACIMHP : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public DIEHIGIJJBF _003C_003E4__this;

		private Action<long> onItemClick;

		public Action<long> _003C_003E3__onItemClick;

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
		public GEOHMACIMHP(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			DIEHIGIJJBF dIEHIGIJJBF = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				dIEHIGIJJBF.LFOLAHAOLLG(AEMMAGNNCEO.Weapon, dIEHIGIJJBF.FCLALFBJHKO.transform as RectTransform);
				_003Ci_003E5__2 = 0;
				break;
			case 1:
				_003C_003E1__state = -1;
				_003Ci_003E5__2++;
				break;
			}
			if (_003Ci_003E5__2 < dIEHIGIJJBF.DFDFAAGGJOK.FJHJBJLCIOC.Count)
			{
				Transform transform = dIEHIGIJJBF.FCLALFBJHKO.JBJILGPFMHJ();
				CALLGFMODLG cHGGFNEIDLG = new CALLGFMODLG(transform, dIEHIGIJJBF.BPKIHJBDBLK);
				dIEHIGIJJBF.CJGHGJGLCCA(cHGGFNEIDLG, transform, dIEHIGIJJBF.DFDFAAGGJOK.FJHJBJLCIOC.get_Item(_003Ci_003E5__2), onItemClick);
				_003C_003E2__current = null;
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

		[DebuggerHidden]
		IEnumerator<object> IEnumerable<object>.GetEnumerator()
		{
			GEOHMACIMHP gEOHMACIMHP;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				gEOHMACIMHP = this;
			}
			else
			{
				gEOHMACIMHP = new GEOHMACIMHP(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			gEOHMACIMHP.onItemClick = _003C_003E3__onItemClick;
			return gEOHMACIMHP;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<object>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class LLCGGAEECDE : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private bool isPc;

		public bool _003C_003E3__isPc;

		public DIEHIGIJJBF _003C_003E4__this;

		private Action<long> onItemClick;

		public Action<long> _003C_003E3__onItemClick;

		private Func<AIKPJLGPDMI, string> getDoubleClickHint;

		public Func<AIKPJLGPDMI, string> _003C_003E3__getDoubleClickHint;

		private int _003Ci_003E5__2;

		private NBEHPOIHCPA _003CmobileBox_003E5__3;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0003: Stack underflow*/ >> (int)/*Error near IL_0003: Stack underflow*/ > /*Error near IL_0003: ldloc 1 (out-of-bounds)*/)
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
				//IL_0002: Unknown result type (might be due to invalid IL or missing references)
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0003: Stack underflow*/ >> (int)/*Error near IL_0003: Stack underflow*/ > /*Error near IL_0003: ldloc 1 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public LLCGGAEECDE(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			DIEHIGIJJBF dIEHIGIJJBF = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				if (isPc)
				{
					dIEHIGIJJBF.LFOLAHAOLLG(AEMMAGNNCEO.Equipment, dIEHIGIJJBF.FOLDIKPFFDM.transform as RectTransform);
					NBEHPOIHCPA.HACMGHNIMIE(dIEHIGIJJBF.HEAEMDLBCBL, AEMMAGNNCEO.Equipment);
					_003Ci_003E5__2 = 0;
					goto IL_00dd;
				}
				Transform transform3 = dIEHIGIJJBF.FOLDIKPFFDM.JBJILGPFMHJ();
				transform3.SetAsLastSibling();
				_003CmobileBox_003E5__3 = new NBEHPOIHCPA(transform3);
				dIEHIGIJJBF.LFOLAHAOLLG(AEMMAGNNCEO.Equipment, _003CmobileBox_003E5__3.IIOABMACGMK as RectTransform);
				_003CmobileBox_003E5__3.OGGCIBGBFGL(EBKIANCIKLJ.GMBACJEEACH(2002003));
				NBEHPOIHCPA.HACMGHNIMIE(_003CmobileBox_003E5__3.BCFJFCFJDNP, AEMMAGNNCEO.Equipment);
				_003CmobileBox_003E5__3.KAJIADBBMCL.PNIJEOPHBEE();
				_003C_003E2__current = null;
				_003C_003E1__state = 2;
				return true;
			}
			case 1:
				_003C_003E1__state = -1;
				_003Ci_003E5__2++;
				goto IL_00dd;
			case 2:
				_003C_003E1__state = -1;
				_003Ci_003E5__2 = 0;
				goto IL_0209;
			case 3:
				{
					_003C_003E1__state = -1;
					_003Ci_003E5__2++;
					goto IL_0209;
				}
				IL_0209:
				if (_003Ci_003E5__2 < dIEHIGIJJBF.DFDFAAGGJOK.HJNCMEELAJD.Count)
				{
					Transform transform = _003CmobileBox_003E5__3.KAJIADBBMCL.JBJILGPFMHJ();
					BOIMMELAFPE iIAFALNHEHI = new BOIMMELAFPE(transform, dIEHIGIJJBF.BPKIHJBDBLK);
					dIEHIGIJJBF.IKBAOBNGHFA(_003Ci_003E5__2, iIAFALNHEHI, transform, dIEHIGIJJBF.DFDFAAGGJOK.HJNCMEELAJD.get_Item(_003Ci_003E5__2), onItemClick, getDoubleClickHint);
					_003C_003E2__current = null;
					_003C_003E1__state = 3;
					return true;
				}
				_003CmobileBox_003E5__3 = null;
				break;
				IL_00dd:
				if (_003Ci_003E5__2 < dIEHIGIJJBF.DFDFAAGGJOK.HJNCMEELAJD.Count)
				{
					Transform transform2 = dIEHIGIJJBF.FOLDIKPFFDM.JBJILGPFMHJ();
					transform2.SetAsLastSibling();
					BOIMMELAFPE iIAFALNHEHI2 = new BOIMMELAFPE(transform2, dIEHIGIJJBF.BPKIHJBDBLK);
					dIEHIGIJJBF.IKBAOBNGHFA(_003Ci_003E5__2, iIAFALNHEHI2, transform2, dIEHIGIJJBF.DFDFAAGGJOK.HJNCMEELAJD.get_Item(_003Ci_003E5__2), onItemClick, getDoubleClickHint);
					_003C_003E2__current = null;
					_003C_003E1__state = 1;
					return true;
				}
				break;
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

		[DebuggerHidden]
		IEnumerator<object> IEnumerable<object>.GetEnumerator()
		{
			LLCGGAEECDE lLCGGAEECDE;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				lLCGGAEECDE = this;
			}
			else
			{
				lLCGGAEECDE = new LLCGGAEECDE(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			lLCGGAEECDE.onItemClick = _003C_003E3__onItemClick;
			lLCGGAEECDE.getDoubleClickHint = _003C_003E3__getDoubleClickHint;
			lLCGGAEECDE.isPc = _003C_003E3__isPc;
			return lLCGGAEECDE;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<object>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class NPBPEODFNNE : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public DIEHIGIJJBF _003C_003E4__this;

		private Action<long> onItemClick;

		public Action<long> _003C_003E3__onItemClick;

		private Func<AIKPJLGPDMI, string> getDoubleClickHint;

		public Func<AIKPJLGPDMI, string> _003C_003E3__getDoubleClickHint;

		private NBEHPOIHCPA _003CmobileBox_003E5__2;

		private int _003Ci_003E5__3;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Obj and Unknown
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (Unsafe.As<object, UIntPtr>(ref Unsafe.Read<object>((void*)(nint)/*Error near IL_0003: Stack underflow*/)) > Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0003: ldloc 1 (out-of-bounds)*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between Obj and Unknown
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (Unsafe.As<object, UIntPtr>(ref Unsafe.Read<object>((void*)(nint)/*Error near IL_0003: Stack underflow*/)) > Unsafe.As<_003F, UIntPtr>(ref /*Error near IL_0003: ldloc 1 (out-of-bounds)*/))
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public NPBPEODFNNE(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			DIEHIGIJJBF dIEHIGIJJBF = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003CmobileBox_003E5__2 = new NBEHPOIHCPA(dIEHIGIJJBF.PFIDKJNJKBD.JBJILGPFMHJ());
				dIEHIGIJJBF.LFOLAHAOLLG(AEMMAGNNCEO.SafeBox, _003CmobileBox_003E5__2.IIOABMACGMK as RectTransform);
				_003CmobileBox_003E5__2.OGGCIBGBFGL(EBKIANCIKLJ.GMBACJEEACH(2002004));
				NBEHPOIHCPA.HACMGHNIMIE(_003CmobileBox_003E5__2.BCFJFCFJDNP, AEMMAGNNCEO.SafeBox);
				_003CmobileBox_003E5__2.KAJIADBBMCL.PNIJEOPHBEE();
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003Ci_003E5__3 = 0;
				break;
			case 2:
				_003C_003E1__state = -1;
				_003Ci_003E5__3++;
				break;
			}
			if (_003Ci_003E5__3 < dIEHIGIJJBF.DFDFAAGGJOK.OGMLKCMLGDM.Count)
			{
				Transform transform = _003CmobileBox_003E5__2.KAJIADBBMCL.JBJILGPFMHJ();
				transform.SetAsLastSibling();
				BOIMMELAFPE iIAFALNHEHI = new BOIMMELAFPE(transform, dIEHIGIJJBF.BPKIHJBDBLK);
				RectTransform component = transform.GetComponent<RectTransform>();
				try
				{
					dIEHIGIJJBF.CKFILMGMFIG(iIAFALNHEHI, component, dIEHIGIJJBF.DFDFAAGGJOK.OGMLKCMLGDM.get_Item(_003Ci_003E5__3), onItemClick, _003Ci_003E5__3, getDoubleClickHint);
				}
				catch (Exception ex)
				{
					ICGIBJMKKJL.HCACLDKOOCC($"[UIDarKov_MainBag] 渲染保险箱槽位时发生异常，索引: {_003Ci_003E5__3}, 错误: {ex.StackTrace}");
				}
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

		[DebuggerHidden]
		IEnumerator<object> IEnumerable<object>.GetEnumerator()
		{
			NPBPEODFNNE nPBPEODFNNE;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				nPBPEODFNNE = this;
			}
			else
			{
				nPBPEODFNNE = new NPBPEODFNNE(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			nPBPEODFNNE.onItemClick = _003C_003E3__onItemClick;
			nPBPEODFNNE.getDoubleClickHint = _003C_003E3__getDoubleClickHint;
			return nPBPEODFNNE;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<object>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class LKLFJBNNOOL
	{
		public Action<long> onItemClick;

		public IOKBEPFEKPN slotData;

		public LKLFJBNNOOL()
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

		internal void DCFNHPFPGEO()
		{
			onItemClick?.Invoke(slotData.OONJKBLOEIO.FJLPDJOIEAI);
		}
	}

	[CompilerGenerated]
	private sealed class LPJCPCAMOIH
	{
		public Action<long> onItemClick;

		public GIHFNBDILEJ slotData;

		public Func<AIKPJLGPDMI, string> getDoubleClickHint;

		public AIKPJLGPDMI displaySlot;

		public LPJCPCAMOIH()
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

		internal void DNPBONDDEAG()
		{
			onItemClick?.Invoke(slotData.KMKJGJPBKMG.FJLPDJOIEAI);
		}

		internal string FOJDICANJIN()
		{
			return getDoubleClickHint?.Invoke(displaySlot);
		}
	}

	[CompilerGenerated]
	private sealed class IHBOMFMFLOC
	{
		public Action<long> onItemClick;

		public AIKPJLGPDMI slotData;

		public Func<AIKPJLGPDMI, string> getDoubleClickHint;

		internal string PEJNDBLKLCB()
		{
			return getDoubleClickHint?.Invoke(slotData);
		}

		internal void LGFNIONJFGB()
		{
			onItemClick?.Invoke(slotData.HLBEMDFFEFE.FJLPDJOIEAI);
		}

		public IHBOMFMFLOC()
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
	private sealed class JFLPGPHDFEC
	{
		public Action<long> onItemClick;

		public AIKPJLGPDMI slotData;

		public Func<AIKPJLGPDMI, string> getDoubleClickHint;

		public JFLPGPHDFEC()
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

		internal string DAGNPGGICHN()
		{
			return getDoubleClickHint?.Invoke(slotData);
		}

		internal void DNMGOFOGELB()
		{
			onItemClick?.Invoke(slotData.HLBEMDFFEFE.FJLPDJOIEAI);
		}
	}

	[CompilerGenerated]
	private sealed class OEFGBEAGNDA
	{
		public bool isLockMode;

		public Action<int> onSlotToggle;

		internal void MHBMODPNFAL(int _, BOIMMELAFPE itemView)
		{
			if (itemView != null)
			{
				if (isLockMode)
				{
					itemView.GKLJBHHAEKH(onSlotToggle);
				}
				else
				{
					itemView.LCAJFNMDJPI();
				}
			}
		}

		public OEFGBEAGNDA()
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
	private sealed class FPIPDNDFAMG
	{
		public DIEHIGIJJBF _003C_003E4__this;

		public bool show;

		public FPIPDNDFAMG()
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

		internal void LCFEDLOHNPE(int index, CALLGFMODLG weaponView)
		{
			RectTransform rectTransform = _003C_003E4__this.GDPDFIOMCHD.HKOLEDHACAG(index);
			if (rectTransform != null)
			{
				OOJHJOOEOGN.DEJGIFDFBOM(rectTransform, show, JIKPIJPINNL: false, OKOFJJMGFKA: true);
			}
		}
	}

	[CompilerGenerated]
	private sealed class LBKBBMNLEDB : IEnumerable<object>, IEnumerable, IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public DIEHIGIJJBF _003C_003E4__this;

		private EFCOCGGDIFI _003Cproxy_003E5__2;

		private int _003CquickSlotCount_003E5__3;

		private NBEHPOIHCPA _003CmobileBox_003E5__4;

		private int _003Ci_003E5__5;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between I4 and Unknown
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (*(int*)(nint)/*Error near IL_0003: Stack underflow*/ > (int)/*Error near IL_0003: ldloc 1 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				//IL_0004: Invalid comparison between I4 and Unknown
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if (*(int*)(nint)/*Error near IL_0003: Stack underflow*/ > (int)/*Error near IL_0003: ldloc 1 (out-of-bounds)*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}
		}

		[DebuggerHidden]
		public LBKBBMNLEDB(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = _003C_003E1__state;
			DIEHIGIJJBF dIEHIGIJJBF = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				if (dIEHIGIJJBF.KJNGMJGILHH == null)
				{
					return false;
				}
				dIEHIGIJJBF.HJJIIMDCFLE.GEGFIMKCJML();
				dIEHIGIJJBF.KJNGMJGILHH.PNIJEOPHBEE();
				dIEHIGIJJBF.GDPDFIOMCHD.GDHEMANNCMC();
				_003Cproxy_003E5__2 = JCFBEKBMEJI.AFHDFIAFOOI;
				_003CquickSlotCount_003E5__3 = ((_003Cproxy_003E5__2 != null) ? _003Cproxy_003E5__2.BFGKPJFFPDE() : null)?.Count ?? 0;
				_003CmobileBox_003E5__4 = new NBEHPOIHCPA(dIEHIGIJJBF.KJNGMJGILHH.JBJILGPFMHJ());
				dIEHIGIJJBF.LFOLAHAOLLG(AEMMAGNNCEO.QuickBar, _003CmobileBox_003E5__4.IIOABMACGMK as RectTransform);
				_003CmobileBox_003E5__4.OGGCIBGBFGL(EBKIANCIKLJ.GMBACJEEACH(2002005));
				NBEHPOIHCPA.HACMGHNIMIE(_003CmobileBox_003E5__4.BCFJFCFJDNP, AEMMAGNNCEO.QuickBar);
				_003CmobileBox_003E5__4.KAJIADBBMCL.PNIJEOPHBEE();
				_003C_003E2__current = null;
				_003C_003E1__state = 1;
				return true;
			case 1:
				_003C_003E1__state = -1;
				_003Ci_003E5__5 = 0;
				break;
			case 2:
				_003C_003E1__state = -1;
				_003Ci_003E5__5++;
				break;
			}
			if (_003Ci_003E5__5 < _003CquickSlotCount_003E5__3)
			{
				List<HIHIFAFGBPG> list = _003Cproxy_003E5__2.BFGKPJFFPDE();
				if (_003Ci_003E5__5 < list.Count)
				{
					Transform transform = _003CmobileBox_003E5__4.KAJIADBBMCL.JBJILGPFMHJ();
					BOIMMELAFPE bOIMMELAFPE = new BOIMMELAFPE(transform, dIEHIGIJJBF.BPKIHJBDBLK);
					dIEHIGIJJBF.GDPDFIOMCHD.PBONPOFBGNA(transform as RectTransform, bOIMMELAFPE);
					dIEHIGIJJBF.JDAJCDDNEIM(bOIMMELAFPE, _003Ci_003E5__5, list);
					_003C_003E2__current = null;
					_003C_003E1__state = 2;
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

		[DebuggerHidden]
		IEnumerator<object> IEnumerable<object>.GetEnumerator()
		{
			LBKBBMNLEDB result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new LBKBBMNLEDB(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			return result;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<object>)this).GetEnumerator();
		}
	}

	[CompilerGenerated]
	private sealed class FAGJBDODNHB
	{
		public DIEHIGIJJBF _003C_003E4__this;

		public HIHIFAFGBPG displayItemData;

		public BOIMMELAFPE useItem;

		internal void APDCOICGIFI()
		{
			_003C_003E4__this.AFMAMOKHDAP(displayItemData, useItem);
		}

		public FAGJBDODNHB()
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
	private sealed class FNKDAABINFH
	{
		public DIEHIGIJJBF _003C_003E4__this;

		public HIHIFAFGBPG itemData;

		public RectTransform sourceRect;

		public FNKDAABINFH()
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

		internal void GAOFDHHCHCO()
		{
			_003C_003E4__this.BPKIHJBDBLK.NHIALCOCIDK(AEMMAGNNCEO.QuickBar, itemData.JFDBEBMJNEE);
		}

		internal void GIENPMHFNBA()
		{
			_003C_003E4__this.BPKIHJBDBLK.JFCKMCMPJAO(itemData, AEMMAGNNCEO.QuickBar, sourceRect, OOJHJOOEOGN.HLJCNGGINLH(itemData), itemData.JFDBEBMJNEE);
		}
	}

	[CompilerGenerated]
	private sealed class DAHFODLJEMP
	{
		public DIEHIGIJJBF _003C_003E4__this;

		public int waitedFrames;

		internal void IJMKPFKOFBF(object _)
		{
			_003C_003E4__this.IPMGGBGDAGA(waitedFrames + 1);
		}

		public DAHFODLJEMP()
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
	private sealed class FMBIKJPHCMI
	{
		public DIEHIGIJJBF _003C_003E4__this;

		public Animator animator;

		internal void OBGMIENCDKF(GameObject _)
		{
			_003C_003E4__this.EIKPHIILGHD();
		}

		internal void NAECBEADKOG(object o)
		{
			if (!_003C_003E4__this.IOBHEDHELIB && animator != null)
			{
				animator.SetBool(DKLDMOIJKBG, _003C_003E4__this.FDIIEIFKBLE);
			}
		}

		public FMBIKJPHCMI()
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
	private sealed class JAOHMJAEJEE
	{
		public Func<EKOFJMJNECE, bool> canEquip;

		internal void IHBKMEAFCHK(int _, CALLGFMODLG itemView)
		{
			itemView?.DKMCGKDGOOG(canEquip);
		}

		public JAOHMJAEJEE()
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

	private readonly Dictionary<AEMMAGNNCEO, RectTransform> AOOBPJCOKNJ = new Dictionary<AEMMAGNNCEO, RectTransform>();

	private readonly Dictionary<AEMMAGNNCEO, AKOADMOFGIE> DBIOHAALDKH = new Dictionary<AEMMAGNNCEO, AKOADMOFGIE>();

	private Action<AEMMAGNNCEO> OGCMIMMMCHI;

	private static readonly AEMMAGNNCEO[] KLKLNFECOGA = new AEMMAGNNCEO[4]
	{
		AEMMAGNNCEO.Weapon,
		AEMMAGNNCEO.Equipment,
		AEMMAGNNCEO.SafeBox,
		AEMMAGNNCEO.MainBag
	};

	private AKOADMOFGIE OELLMJPNCNG;

	private ScrollListChild AELNFFINKIM;

	private GFButton CHIOAHFDEEF;

	private Transform AMLEBFKHOGE;

	private readonly Image[] DFOMPDGIJBO = new Image[2];

	private readonly Text[] IKNKKCOGAJH = new Text[2];

	private readonly List<uint> KNKHDEKJMHH = new List<uint>(2);

	private ScrollListChild ILNCAOBOMMN;

	private CAGFEEEHBJD KFFMDEPFMEI;

	private readonly Dictionary<uint, int> MFHLCMLBPDC = new Dictionary<uint, int>();

	private readonly List<uint> JAMLCELDGNG = new List<uint>();

	private AJKNCHEJGEA MCOMKENLHFH;

	private long CIHPINHHOEP;

	private readonly Dictionary<long, Action<bool>> JCIFKFAGPII = new Dictionary<long, Action<bool>>();

	private readonly List<Action> MNNKGDGJLNO = new List<Action>();

	private readonly HashSet<Action> LJICPCEPLCI = new HashSet<Action>();

	public Transform IIOABMACGMK;

	private LuaBindingNew EBPOFLJGDIC;

	private ScrollListChild PLDMFPDMAHN;

	private Text BKLFOGGFGHI;

	private Text KEPHFHDLNDA;

	private Text DOEJNPDHLBN;

	private ScrollListChild FCLALFBJHKO;

	private ScrollListChild FOLDIKPFFDM;

	private ScrollListChild NEPKOFKGBMC;

	private ScrollListChild KJNGMJGILHH;

	private ScrollListChild NCLAMCMBLJJ;

	private LuaBindingNew DEOKMJCOBHA;

	private LuaBindingNew FIEPGCBHBLP;

	private ScrollRect ODDKEKFADEO;

	private Button HNKCBFJHELO;

	private Button ANNJKOODAFN;

	private GFButton ONLMEOIANAL;

	private GFButton MIJKNMOOOLA;

	private GFButton HLKMGIMCGGN;

	private RectTransform FCNKGHHEAPF;

	private RectTransform NHPBMENEDIK;

	private RectTransform LFPBFLCDEOO;

	private RectTransform JPHHCOGNKBE;

	private RectTransform AKADCBOMIOM;

	private RectTransform KCIMILPGFHK;

	private Image AHEELECDBEJ;

	private Image HEAEMDLBCBL;

	private Image IPNNJMJKKAF;

	private GFButton JMBLAGOCDFF;

	private Animator GEEBJNFMCFA;

	private readonly OIKIAMOFEGO AJHFEHONPLM = new OIKIAMOFEGO();

	private IFKGKJIPCAB DFDFAAGGJOK;

	private ScrollListChild FPLHKCGCFIG;

	private readonly NIEADHFGDHD BAAMNDBMMDG = new NIEADHFGDHD();

	[CompilerGenerated]
	private int ILBOBEIGNHC__BackingField;

	[CompilerGenerated]
	private bool PDFLPHDNPNF__BackingField;

	private Action ODBEFIHJCOM;

	private DDGEIGEFDFF DNIIAFFDPDG;

	private bool PAGHLECGAOH;

	private Action<int> POGJCKPLDBN;

	private Func<int, bool> OKPEDLOOBGK;

	private readonly global::EFNCAHNIPPE<int> HJJIIMDCFLE;

	private const float CKIEIDOFFBO = 120f;

	private const float KNFLFPMEKLJ = 4f;

	private const float CPIDPPDNDAI = 30f;

	private const float CDLLMPNJCPP = 80f;

	private const float KENFPDOBEDE = 0.75f;

	private const float AHHCOILOJKN = 0.999f;

	private RectTransform BBNLIFKGNCP;

	private RectTransform FANPGDOKMBP;

	private readonly Vector3[] NMPCMGNDPAC = new Vector3[4];

	private readonly Vector3[] HCCCDCNPDBL = new Vector3[4];

	private ScrollRect AGDIJAJCHCI;

	private EFGLAHABMAJ JKMKOFCOIKN;

	private float LIEJHOEGLDJ;

	private float CKHIBCPAJDD = -999f;

	private bool CLKGDOPPHGA;

	private bool DMLKBKLOGNL;

	private AEMMAGNNCEO KEJEAFNHOOH;

	private int ACFENBJINAP = -1;

	private MEIPFEEBMBE ABLPJLBECAC = MEIPFEEBMBE.None;

	private float LBLEMMJKAHO;

	private bool OMMBCAFMEAI;

	private bool IOMNFLBHFDN;

	private const int PMBLKHABJKL = 30;

	private Dictionary<int, HIHIFAFGBPG> FKOPFNOPAEG;

	private readonly HashSet<int> KNHCMCAMBKF = new HashSet<int>();

	private bool FHMNKJDHNOF;

	private bool OEHHLFNMPHF;

	private GMCEFOHOHIM DIFNFLKDBLB;

	private bool FDIIEIFKBLE;

	private NPIGDAIBGEJ CGMBOFCGAED;

	private readonly Dictionary<LoopGridViewItem, BOIMMELAFPE> HCEDJINPMPM = new Dictionary<LoopGridViewItem, BOIMMELAFPE>();

	private OANGPOCOPMD NFJCEFIOPNO;

	private Func<EKOFJMJNECE, bool> EAJPAIFJPBK;

	private static readonly int DKLDMOIJKBG = Animator.StringToHash("Bool");

	private NFLGCFOPDNM OOMHCLBONAF;

	private bool DKJJIPDKHBF;

	private readonly KBCKCDHGNGL GDPDFIOMCHD = new KBCKCDHGNGL();

	private JJDOKEJBKHO BPKIHJBDBLK;

	private Action<long> FNPHJJHKION;

	private Func<AIKPJLGPDMI, string> DHKEFJCBLCK;

	private bool IOBHEDHELIB;

	private DMKADGNKAHF BIAMLNPGPEJ;

	private global::OCKAAAOJGID<NOIBENINIII> PHCCKFOGLAB;

	private global::CPFGEBAMIBM<uint, uint> HDAMBMANBBI;

	private NBEHPOIHCPA PHLMBIBILIK;

	internal bool EOFDEJDGBAG
	{
		get
		{
			OIKIAMOFEGO aJHFEHONPLM = AJHFEHONPLM;
			if (aJHFEHONPLM == null || !aJHFEHONPLM.PLAMJBKKFGJ)
			{
				return BAAMNDBMMDG?.PLAMJBKKFGJ ?? false;
			}
			return true;
		}
	}

	internal int GLKKPPJKAHL
	{
		[CompilerGenerated]
		get
		{
			return ILBOBEIGNHC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			ILBOBEIGNHC__BackingField = value;
		}
	}

	internal bool BHKNEMPIAEH
	{
		[CompilerGenerated]
		get
		{
			return PDFLPHDNPNF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PDFLPHDNPNF__BackingField = value;
		}
	}

	internal bool KNHEHGGCIGE => FDIIEIFKBLE;

	private bool JBBAMPCPHMC
	{
		get
		{
			//IL_0001: Invalid comparison between Unknown and I4
			if ((int)/*Error near IL_0003: Stack underflow*/ <= 4)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000a: Stack underflow*/ <= /*Error near IL_000a: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_000c: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_000e: Stack underflow*/ != /*Error near IL_000e: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	private ScrollListChild PHFGPBMNNOP
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xE9*/;
		}
	}

	private ScrollListChild AKFGLIFMDFK => PLDMFPDMAHN;

	private unsafe Button HNJFDBHHKMH
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldloc 4 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(double*)(nint)/*Error near IL_0007: Stack underflow*/;
			/*Error near IL_0007: ldarg 3 (out-of-bounds)*/;
			/*Error near IL_0008: Unknown opcode: 0xF7*/;
		}
	}

	private Button AAHAANEIKNK => HNKCBFJHELO;

	private RectTransform PGLKGCGLHDG => FCNKGHHEAPF;

	private RectTransform ABMOLMCBHAP => NHPBMENEDIK;

	private RectTransform JGFFDKELGJP => KCIMILPGFHK;

	private ScrollListChild PFIDKJNJKBD
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xE9*/;
		}
	}

	private ScrollListChild ONJHGMOGOOA
	{
		get
		{
			if (OOMHCLBONAF == null)
			{
				return PLDMFPDMAHN;
			}
			return OOMHCLBONAF.IFDNLPAILNI;
		}
	}

	private unsafe Button PJIMOAHDGFD
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0002: ldloc 4 (out-of-bounds)*/)
			{
				/*Error: Invalid branch target*/;
			}
			_ = *(double*)(nint)/*Error near IL_0007: Stack underflow*/;
			/*Error near IL_0007: ldarg 3 (out-of-bounds)*/;
			/*Error near IL_0008: Unknown opcode: 0xF7*/;
		}
	}

	private Button FHEGDDCIBHL
	{
		get
		{
			if (JBBAMPCPHMC)
			{
				if (OOMHCLBONAF == null)
				{
					return HNKCBFJHELO;
				}
				return OOMHCLBONAF.FMLIJDMDNDB;
			}
			return BPKIHJBDBLK?.FMBBAMHDODP();
		}
	}

	private RectTransform LABDFLABEPB
	{
		get
		{
			if (OOMHCLBONAF == null)
			{
				return FCNKGHHEAPF;
			}
			return OOMHCLBONAF.NOEEHHFOODP;
		}
	}

	private RectTransform OEGAFCMJAFE
	{
		get
		{
			if (OOMHCLBONAF == null)
			{
				return NHPBMENEDIK;
			}
			return OOMHCLBONAF.LBABENNACGB;
		}
	}

	private RectTransform JFIIDPIOOGH
	{
		get
		{
			if (OOMHCLBONAF == null)
			{
				return KCIMILPGFHK;
			}
			return OOMHCLBONAF.HKONNGKGFMM;
		}
	}

	public void JCNGJHMOBBE(bool LNNJAJPDCIK)
	{
		AFALDMJNJAN();
		GOFAKKBKCCF();
		GNOBKPMLIDC();
		DKJJIPDKHBF = LNNJAJPDCIK;
		AGDIJAJCHCI = null;
		CABPHAOMNBD();
	}

	private void CABFAEFNFJI(Transform IIHMKDNGOAA)
	{
		IIOABMACGMK = IIHMKDNGOAA;
		EBPOFLJGDIC = IIHMKDNGOAA.GetComponent<LuaBindingNew>();
		PLDMFPDMAHN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mContent_Backpack");
		BKLFOGGFGHI = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_ValueNum");
		KEPHFHDLNDA = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_Weight");
		FCLALFBJHKO = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mContent_Weapon");
		FOLDIKPFFDM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mContent_Equipment");
		NEPKOFKGBMC = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mContent_SafeBox");
		NCLAMCMBLJJ = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mContent_BagZoneType");
		KJNGMJGILHH = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mContent_QuickSlot");
		DEOKMJCOBHA = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_EquipBox");
		FIEPGCBHBLP = EBPOFLJGDIC.GMBACJEEACH<LuaBindingNew>("mBind_Bag");
		ODDKEKFADEO = EBPOFLJGDIC.GMBACJEEACH<ScrollRect>("mScrollRect_GrpList");
		HNKCBFJHELO = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_Sort");
		ANNJKOODAFN = EBPOFLJGDIC.GMBACJEEACH<Button>("mBtn_All");
		ONLMEOIANAL = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Weight");
		MIJKNMOOOLA = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_LoadNum");
		HLKMGIMCGGN = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_SelTip");
		FCNKGHHEAPF = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mMainBagScrollBar_Top");
		NHPBMENEDIK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mMainBagScrollBar_Bottom");
		LFPBFLCDEOO = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mQuickZoneScrollBar_Top");
		JPHHCOGNKBE = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mQuickZoneScrollBar_Bottom");
		AKADCBOMIOM = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_OpenTempBagLock");
		KCIMILPGFHK = EBPOFLJGDIC.GMBACJEEACH<RectTransform>("mTrans_GrpRefreshTip");
		DOEJNPDHLBN = EBPOFLJGDIC.GMBACJEEACH<Text>("mText_BagTitle");
		AHEELECDBEJ = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_WeightImgIcon");
		HEAEMDLBCBL = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_EquipTitle");
		IPNNJMJKKAF = EBPOFLJGDIC.GMBACJEEACH<Image>("mImg_BagTitle");
		JMBLAGOCDFF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_PartExchange");
		GEEBJNFMCFA = EBPOFLJGDIC.GMBACJEEACH<Animator>("mAnimator_PartExchange");
	}

	private void JCKCCAPBFHE(IFMPPNOEGIK CHKEMPKIOCP, int MFKPKHGPOCK)
	{
		if (GDPDFIOMCHD.JCKCCAPBFHE(CHKEMPKIOCP, MFKPKHGPOCK, out var JNKBNOEMECF))
		{
			if (CIHPINHHOEP == JNKBNOEMECF && JCIFKFAGPII.TryGetValue(JNKBNOEMECF, out var value))
			{
				value(obj: false);
				CIHPINHHOEP = 0L;
			}
			JCIFKFAGPII.Remove(JNKBNOEMECF);
		}
	}

	private void BJFLLOOKIBP()
	{
		AELNFFINKIM = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_Currency");
		CHIOAHFDEEF = EBPOFLJGDIC.GMBACJEEACH<GFButton>("mBtn_Currency");
		if (!(AELNFFINKIM == null) && !(CHIOAHFDEEF == null))
		{
			AMLEBFKHOGE = AELNFFINKIM.GHHMGPGKEBD();
			LuaBindingNew component = AMLEBFKHOGE.GetComponent<LuaBindingNew>();
			DFOMPDGIJBO[0] = component.GMBACJEEACH<Image>("mImg_ImgIcon");
			IKNKKCOGAJH[0] = component.GMBACJEEACH<Text>("mText_Num");
			DFOMPDGIJBO[1] = component.GMBACJEEACH<Image>("mImg_Icon");
			IKNKKCOGAJH[1] = component.GMBACJEEACH<Text>("mText_Num_1");
			AMLEBFKHOGE.PLEEIGGKEIJ<GMCEFOHOHIM.MEDFOPLFOPL>().NPDMGKJOMDO(AELNFFINKIM.gameObject, CHIOAHFDEEF.transform as RectTransform);
			AELNFFINKIM.KJKHOEOBEPE(JLDANEKNAAH: false);
			CHIOAHFDEEF.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: true);
			MHCKECCEIAH.DCCGIKDBLPO(CHIOAHFDEEF).onClick = (GameObject NAPOICNDPCB) =>
			{
				KELIEDPLDCG();
			};
		}
	}

	public RectTransform JFEOLNMNBJH(AEMMAGNNCEO NAALIKDNMLM)
	{
		RectTransform rectTransform = PHJICCOOLGM(NAALIKDNMLM);
		if (NAALIKDNMLM == AEMMAGNNCEO.QuickBar)
		{
			rectTransform = PDEOJDGHFJG();
		}
		if (rectTransform == null)
		{
			return null;
		}
		return rectTransform;
	}

	private bool LACKACMJAAH()
	{
		ScrollListChild scrollListChild = ONJHGMOGOOA;
		if (scrollListChild != null && FPLHKCGCFIG == scrollListChild && scrollListChild != FCLALFBJHKO && scrollListChild != FOLDIKPFFDM && scrollListChild != PFIDKJNJKBD && scrollListChild != KJNGMJGILHH)
		{
			return HAGEJMDAHEN();
		}
		return false;
	}

	public void LNAKGKKPKJJ(EKOFJMJNECE IEELGIJIDAL, Func<EKOFJMJNECE, HIHIFAFGBPG, bool> JIKPIJPINNL)
	{
		OEDKEPNACOK CS_0024_003C_003E8__locals8 = new OEDKEPNACOK();
		CS_0024_003C_003E8__locals8.canDrop = JIKPIJPINNL;
		CS_0024_003C_003E8__locals8.target = IEELGIJIDAL;
		if (CS_0024_003C_003E8__locals8.canDrop == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals8.proxy = JCFBEKBMEJI.AFHDFIAFOOI;
		if (CS_0024_003C_003E8__locals8.proxy == null)
		{
			return;
		}
		GDPDFIOMCHD.BGNONMLCNDK((int slotIndex, BOIMMELAFPE itemView) =>
		{
			if (CS_0024_003C_003E8__locals8.proxy.IOLDNOPABJF(slotIndex, out var OEDJAIAEONJ) && OEDJAIAEONJ.AFFJPPPMDLD && CS_0024_003C_003E8__locals8.canDrop(CS_0024_003C_003E8__locals8.target, OEDJAIAEONJ))
			{
				itemView?.MFCJPDELFJN();
			}
		});
	}

	private void LLEFHAICBMK(RectTransform PELLKEJMBKO)
	{
		ScrollRect scrollRect = IAENNAKIAAM();
		RectTransform rectTransform = ((scrollRect != null) ? (scrollRect.viewport ?? (scrollRect.transform as RectTransform)) : null);
		if (!(scrollRect == null) && !(rectTransform == null) && !(scrollRect.content == null))
		{
			Canvas.ForceUpdateCanvases();
			Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(rectTransform, PELLKEJMBKO);
			Vector2 anchoredPosition = scrollRect.content.anchoredPosition;
			anchoredPosition.y += rectTransform.rect.yMax - bounds.max.y;
			scrollRect.StopMovement();
			scrollRect.content.anchoredPosition = anchoredPosition;
			scrollRect.verticalNormalizedPosition = Mathf.Clamp01(scrollRect.verticalNormalizedPosition);
			scrollRect.velocity = Vector2.zero;
		}
	}

	public bool MDPFJFKBLFM(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out int MFKPKHGPOCK, out BOIMMELAFPE IIAFALNHEHI)
	{
		return GDPDFIOMCHD.MDPFJFKBLFM(HOCCILHDMBC, PKONBMECNDM, out MFKPKHGPOCK, out IIAFALNHEHI);
	}

	private void NOLIHMNAFPM()
	{
		FDIIEIFKBLE = !FDIIEIFKBLE;
		Animator component = MIJKNMOOOLA.GetComponent<Animator>();
		if (component != null)
		{
			component.SetBool(DKLDMOIJKBG, FDIIEIFKBLE);
		}
		AIKGCFFFCIP();
		BPKIHJBDBLK?.AKLJAKCOFEJ(FDIIEIFKBLE);
	}

	public void GKHCMHEPIKF(bool IKMKPKJLMMA)
	{
		DNIIAFFDPDG?.AGHHMENBCAK(IKMKPKJLMMA);
		MGEGPKNCMED(IKMKPKJLMMA);
		BPKIHJBDBLK.FMBBAMHDODP().KJKHOEOBEPE(!IKMKPKJLMMA && !JBBAMPCPHMC);
		Animator component = PJIMOAHDGFD.GetComponent<Animator>();
		if (component != null)
		{
			component.SetBool(DKLDMOIJKBG, IKMKPKJLMMA);
		}
	}

	internal void IPCKPAHGACE()
	{
		HJJIIMDCFLE?.GEGFIMKCJML();
	}

	private void JEAOJBGNBCC(int BGDOLMNJGOA, CALLGFMODLG CHGGFNEIDLG)
	{
		if (BGDOLMNJGOA >= 0 && CHGGFNEIDLG != null)
		{
			GDPDFIOMCHD.IJMJEPBFBKE(BGDOLMNJGOA, CHGGFNEIDLG);
		}
	}

	private void CHCPPCHNGPN()
	{
		ScrollRect scrollRect = IAENNAKIAAM();
		if (!(scrollRect == null))
		{
			scrollRect.onValueChanged.RemoveListener(PAECDFJFLBN);
			scrollRect.onValueChanged.AddListener(PAECDFJFLBN);
			JMOAMCNHCPO(scrollRect);
		}
	}

	public RectTransform PDEOJDGHFJG()
	{
		if (KJNGMJGILHH == null || KJNGMJGILHH.transform.childCount == 0)
		{
			return null;
		}
		Transform transform = KJNGMJGILHH.transform.GetChild(0).Find("GrpList");
		if (!(transform != null))
		{
			return null;
		}
		return transform as RectTransform;
	}

	private void AAEJEOADLGM(int MFKPKHGPOCK, long JNKBNOEMECF)
	{
		GDPDFIOMCHD.LHKBJEFNPKG(IFMPPNOEGIK.Equipment, MFKPKHGPOCK, JNKBNOEMECF);
	}

	private void KPHLHKEAMME()
	{
		if (EJOGGPDKGBB(out var NAALIKDNMLM))
		{
			MFBCCJDPCDG(NAALIKDNMLM);
		}
	}

	private void CEBLJDMEMJJ()
	{
		BHFJEOOGDDK.CFJHOLLCAJI.MODICEEOPPK(CFJHOLLCAJI);
		BHFJEOOGDDK.PEMFMLEEJDL.MODICEEOPPK(NMAFHNDFFCM);
		BHFJEOOGDDK.CDJMABNCJGJ.MODICEEOPPK(BIMKLCIAKKH);
		EAJPAIFJPBK = null;
	}

	private void CFOPGAIDILI(ScrollRect DGDEAALIDFK, PointerEventData IKDKPBFGCLO)
	{
		bool flag = GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC;
		JFIIDPIOOGH.KJKHOEOBEPE(!flag);
		CLKGDOPPHGA = PBFGNJDMFOF(IKDKPBFGCLO.pressPosition, IKDKPBFGCLO.pressEventCamera);
		LIEJHOEGLDJ = IKDKPBFGCLO.position.y;
	}

	private void GNALEJKIMIG(int JFDBEBMJNEE, BOIMMELAFPE MPAEEPBKAFK)
	{
		if (GDPDFIOMCHD.MFCFFKDFFIG(JFDBEBMJNEE, out var IIAFALNHEHI) && IIAFALNHEHI == MPAEEPBKAFK)
		{
			if (GDPDFIOMCHD.JCKCCAPBFHE(IFMPPNOEGIK.Backpack, JFDBEBMJNEE, out var JNKBNOEMECF) && JCIFKFAGPII.TryGetValue(JNKBNOEMECF, out var value) && value == new Action<bool>(MPAEEPBKAFK.KAEKFEPMOGF))
			{
				JCIFKFAGPII.Remove(JNKBNOEMECF);
			}
			GDPDFIOMCHD.NNDCPLAINIF(JFDBEBMJNEE);
		}
	}

	private void MMBGDLHELBE(int JFDBEBMJNEE, BOIMMELAFPE MPAEEPBKAFK)
	{
		MPAEEPBKAFK.KAEKFEPMOGF(MPAEEPBKAFK.JPCDKDEOKMG.AFFJPPPMDLD && MPAEEPBKAFK.JPCDKDEOKMG.FJLPDJOIEAI == CIHPINHHOEP);
		if (PAGHLECGAOH)
		{
			MPAEEPBKAFK.GKLJBHHAEKH(POGJCKPLDBN);
			if (OKPEDLOOBGK != null)
			{
				MPAEEPBKAFK.MLPMPGNHFFC(OKPEDLOOBGK(JFDBEBMJNEE));
			}
		}
		else
		{
			MPAEEPBKAFK.LCAJFNMDJPI();
		}
	}

	private RectTransform PHJICCOOLGM(AEMMAGNNCEO NAALIKDNMLM)
	{
		if (AOOBPJCOKNJ.TryGetValue(NAALIKDNMLM, out var value) && value != null)
		{
			return value;
		}
		return null;
	}

	private void CFJGHNHOALL(IFKGKJIPCAB ODMHDILCKCJ, int MFKPKHGPOCK)
	{
		if (GDPDFIOMCHD.MOIGNEOHJBE(MFKPKHGPOCK, out var IIAFALNHEHI) && GDPDFIOMCHD.ANGFKLMLJFN(MFKPKHGPOCK, out var LDOGLMFLAAN) && MFKPKHGPOCK < ODMHDILCKCJ.HJNCMEELAJD.Count)
		{
			JCKCCAPBFHE(IFMPPNOEGIK.Equipment, MFKPKHGPOCK);
			IKBAOBNGHFA(MFKPKHGPOCK, IIAFALNHEHI, LDOGLMFLAAN, ODMHDILCKCJ.HJNCMEELAJD.get_Item(MFKPKHGPOCK), FNPHJJHKION, DHKEFJCBLCK);
		}
	}

	private static bool OEOPPGDBGHD(RectTransform AJCPPGBMDJO, Vector2 HOCCILHDMBC, Camera PKONBMECNDM)
	{
		if (AJCPPGBMDJO != null && AJCPPGBMDJO.gameObject.activeInHierarchy)
		{
			return RectTransformUtility.RectangleContainsScreenPoint(AJCPPGBMDJO, HOCCILHDMBC, PKONBMECNDM);
		}
		return false;
	}

	private static void AKPCEMGBEIB(AKOADMOFGIE IDNFGKIAMCP, bool IDJOLHPECMD)
	{
		Transform transform = IDNFGKIAMCP.IIOABMACGMK.Find("Root/Trans_SelTip");
		if (!(transform == null))
		{
			if (IDJOLHPECMD)
			{
				transform.GetComponent<UIContainer>()?.BAELAHFIHKD();
			}
			OOJHJOOEOGN.DEJGIFDFBOM(transform, IDJOLHPECMD, IDJOLHPECMD, OKOFJJMGFKA: false, PBKIFHNHAEO: true);
			transform.KJKHOEOBEPE(IDJOLHPECMD);
		}
	}

	private void BBNIOAHHPCD(LoopGridViewItem OIAPNLFMIFI)
	{
		HCEDJINPMPM.Add(OIAPNLFMIFI, new BOIMMELAFPE(OIAPNLFMIFI.transform, BPKIHJBDBLK));
	}

	public void DIAINGKHHFN()
	{
		if (CIHPINHHOEP > 0 && JCIFKFAGPII.TryGetValue(CIHPINHHOEP, out var value))
		{
			value(obj: false);
		}
		CIHPINHHOEP = 0L;
		DIFNFLKDBLB?.AGHHMENBCAK(IDJOLHPECMD: false);
	}

	public void EOJFJHNFGMC(bool IKMKPKJLMMA, Action<int> CNBKAEBIAHE, Func<int, bool> LCGKENNBIEA = null)
	{
		OEFGBEAGNDA CS_0024_003C_003E8__locals6 = new OEFGBEAGNDA();
		CS_0024_003C_003E8__locals6.isLockMode = IKMKPKJLMMA;
		CS_0024_003C_003E8__locals6.onSlotToggle = CNBKAEBIAHE;
		PAGHLECGAOH = CS_0024_003C_003E8__locals6.isLockMode;
		POGJCKPLDBN = CS_0024_003C_003E8__locals6.onSlotToggle;
		OKPEDLOOBGK = LCGKENNBIEA;
		GDPDFIOMCHD.BGNONMLCNDK((int _, BOIMMELAFPE itemView) =>
		{
			if (itemView != null)
			{
				if (CS_0024_003C_003E8__locals6.isLockMode)
				{
					itemView.GKLJBHHAEKH(CS_0024_003C_003E8__locals6.onSlotToggle);
				}
				else
				{
					itemView.LCAJFNMDJPI();
				}
			}
		});
	}

	private void NMAFHNDFFCM()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0003: Stack underflow*// /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Read out of bounds.*/;
	}

	public void DCIALPAMCIM(Func<EKOFJMJNECE, bool> IFNENENLBFL)
	{
		BLFKFDFMMGI CS_0024_003C_003E8__locals5 = new BLFKFDFMMGI();
		CS_0024_003C_003E8__locals5.canEquip = IFNENENLBFL;
		DKMCGKDGOOG(CS_0024_003C_003E8__locals5.canEquip);
		GDPDFIOMCHD.FIOBNLFBPJE((int _, BOIMMELAFPE itemView) =>
		{
			if (itemView != null && !itemView.JPCDKDEOKMG.AFFJPPPMDLD)
			{
				itemView.CIAALIDINMA(CS_0024_003C_003E8__locals5.canEquip);
			}
		});
		GDPDFIOMCHD.JGBOKIKKINM((int _, CALLGFMODLG itemView) =>
		{
			itemView?.DCIALPAMCIM(CS_0024_003C_003E8__locals5.canEquip);
		});
		GDPDFIOMCHD.BGNONMLCNDK((int _, BOIMMELAFPE itemView) =>
		{
			itemView?.CIAALIDINMA(CS_0024_003C_003E8__locals5.canEquip);
		});
	}

	private void OCILMNIIEGJ()
	{
		MCOMKENLHFH?.CMDIPCEEPHO();
		MCOMKENLHFH = null;
		ILNCAOBOMMN?.PNIJEOPHBEE();
	}

	private void CKFILMGMFIG(BOIMMELAFPE IIAFALNHEHI, RectTransform LDOGLMFLAAN, AIKPJLGPDMI JPJGJLAFKGL, Action<long> NPAAKADGJPE, int PIBCNGAJDDH, Func<AIKPJLGPDMI, string> NOJAHLPAGPH)
	{
		JFLPGPHDFEC CS_0024_003C_003E8__locals17 = new JFLPGPHDFEC();
		CS_0024_003C_003E8__locals17.onItemClick = NPAAKADGJPE;
		CS_0024_003C_003E8__locals17.slotData = JPJGJLAFKGL;
		CS_0024_003C_003E8__locals17.getDoubleClickHint = NOJAHLPAGPH;
		if ((object)LDOGLMFLAAN != null)
		{
			LDOGLMFLAAN.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		MFIJKPABAKO(PIBCNGAJDDH, LDOGLMFLAAN);
		CJBEIIGDDLE(PIBCNGAJDDH, IIAFALNHEHI);
		if (CS_0024_003C_003E8__locals17.slotData == null || !CS_0024_003C_003E8__locals17.slotData.HLBEMDFFEFE.AFFJPPPMDLD)
		{
			NHKGPAGCBFJ(PIBCNGAJDDH, 0L);
			HIHIFAFGBPG dMLAAAJAFLL = CS_0024_003C_003E8__locals17.slotData?.HLBEMDFFEFE ?? HIHIFAFGBPG.KCACOICILOO;
			if (CS_0024_003C_003E8__locals17.slotData != null)
			{
				dMLAAAJAFLL.MDGMOALONOI = CS_0024_003C_003E8__locals17.slotData.OCPCPAPOHFG;
			}
			IIAFALNHEHI.FKMGFPCGHDA(dMLAAAJAFLL, null, AEMMAGNNCEO.SafeBox, null, PIBCNGAJDDH);
			HEBLKPDMGBE(IIAFALNHEHI, new EKOFJMJNECE
			{
				ENADOCEEBKN = AEMMAGNNCEO.SafeBox,
				DMPHBCMIKDG = PIBCNGAJDDH
			});
		}
		else
		{
			IIAFALNHEHI.FKMGFPCGHDA(CS_0024_003C_003E8__locals17.slotData.HLBEMDFFEFE, () =>
			{
				CS_0024_003C_003E8__locals17.onItemClick?.Invoke(CS_0024_003C_003E8__locals17.slotData.HLBEMDFFEFE.FJLPDJOIEAI);
			}, AEMMAGNNCEO.SafeBox, CS_0024_003C_003E8__locals17.getDoubleClickHint?.Invoke(CS_0024_003C_003E8__locals17.slotData), PIBCNGAJDDH, MEIPFEEBMBE.None, -1, () => CS_0024_003C_003E8__locals17.getDoubleClickHint?.Invoke(CS_0024_003C_003E8__locals17.slotData));
			IIAFALNHEHI.KAEKFEPMOGF(ECACABAAFDJ: false);
			GCOJHFFFLHJ(CS_0024_003C_003E8__locals17.slotData.HLBEMDFFEFE.FJLPDJOIEAI, IIAFALNHEHI.KAEKFEPMOGF, IIAFALNHEHI.MHEEICBDOEE);
			NHKGPAGCBFJ(PIBCNGAJDDH, CS_0024_003C_003E8__locals17.slotData.HLBEMDFFEFE.FJLPDJOIEAI);
		}
	}

	public void ADOBLGFACEE(IFKGKJIPCAB ODMHDILCKCJ)
	{
		if (ODMHDILCKCJ != null && !(ONJHGMOGOOA == null))
		{
			if (!AJHFEHONPLM.PLAMJBKKFGJ && CGMBOFCGAED != null && FPLHKCGCFIG == ONJHGMOGOOA && HAGEJMDAHEN())
			{
				HONNNFMMIED();
				DFDFAAGGJOK = ODMHDILCKCJ;
				CGMBOFCGAED.BFIMKEGFBBE(ODMHDILCKCJ.EDCLJKGNOLE.Count);
				CGMBOFCGAED.COLDJCAAFOG();
				CGMBOFCGAED.LHJOGKCFBBF();
				KLNHFJGDOKM();
			}
			else if (AJHFEHONPLM.PLAMJBKKFGJ || !LACKACMJAAH())
			{
				PPNMHNBGABP(ODMHDILCKCJ, FNPHJJHKION, DHKEFJCBLCK);
			}
			else
			{
				DFDFAAGGJOK = ODMHDILCKCJ;
				HONNNFMMIED();
				DNBPOEDKFIK();
				MKCPGELBAPG(ONJHGMOGOOA, ODMHDILCKCJ.EDCLJKGNOLE, FNPHJJHKION, DHKEFJCBLCK, GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC);
			}
		}
	}

	[IteratorStateMachine(typeof(LBKBBMNLEDB))]
	private IEnumerable<object> NONBCGJLANG()
	{
		//yield-return decompiler failed: Could not find currentField
		return new LBKBBMNLEDB(-2)
		{
			_003C_003E4__this = this
		};
	}

	private void PKNNCNIEHKD(DMKADGNKAHF DCIAPEFGHDL)
	{
		if (BIAMLNPGPEJ != DCIAPEFGHDL)
		{
			BIAMLNPGPEJ?.MODICEEOPPK(6001, MCFGEFJKGAK);
			BIAMLNPGPEJ?.MODICEEOPPK(6010, MCFGEFJKGAK);
			BIAMLNPGPEJ?.MODICEEOPPK(6011, MCFGEFJKGAK);
			BIAMLNPGPEJ?.MODICEEOPPK(6012, MCFGEFJKGAK);
			BIAMLNPGPEJ?.MODICEEOPPK(6013, MCFGEFJKGAK);
			BIAMLNPGPEJ = DCIAPEFGHDL;
			BIAMLNPGPEJ?.BKLNOBHICGJ(6001, MCFGEFJKGAK);
			BIAMLNPGPEJ?.BKLNOBHICGJ(6010, MCFGEFJKGAK);
			BIAMLNPGPEJ?.BKLNOBHICGJ(6011, MCFGEFJKGAK);
			BIAMLNPGPEJ?.BKLNOBHICGJ(6012, MCFGEFJKGAK);
			BIAMLNPGPEJ?.BKLNOBHICGJ(6013, MCFGEFJKGAK);
		}
	}

	public void MHEEICBDOEE()
	{
		IOBHEDHELIB = true;
		KOMJDEPNFFP();
		if (KFFMDEPFMEI != null)
		{
			KFFMDEPFMEI.DMHBIJDDLPH -= LKLJPGEGIHF;
			KFFMDEPFMEI = null;
		}
		OCILMNIIEGJ();
		MFHLCMLBPDC.Clear();
		JAMLCELDGNG.Clear();
		HJJIIMDCFLE.GEGFIMKCJML();
		CEBLJDMEMJJ();
		BLEMPOOCAAA();
		GNOBKPMLIDC();
		BHFJEOOGDDK.PEMFMLEEJDL.MODICEEOPPK(MEFHCFNLNOG);
		BHFJEOOGDDK.BFBIGBECFIO.MODICEEOPPK(GGCCOKLBNIN);
		BHFJEOOGDDK.GAANNDBMILB.MODICEEOPPK(ALKBFEFPAMP);
		BHFJEOOGDDK.PEMFMLEEJDL.MODICEEOPPK(MKDJFBHKKOP);
		PHCCKFOGLAB?.MODICEEOPPK(ENDBIAIPFAC);
		HDAMBMANBBI?.MODICEEOPPK(EGMBAMLJNLP);
		PHCCKFOGLAB = null;
		HDAMBMANBBI = null;
		PKNNCNIEHKD(null);
		FKDKNLEHBHM();
		AFALDMJNJAN();
		GOFAKKBKCCF();
		foreach (KeyValuePair<AEMMAGNNCEO, AKOADMOFGIE> item in DBIOHAALDKH)
		{
			item.Value?.MHEEICBDOEE();
		}
		DBIOHAALDKH.Clear();
		OGCMIMMMCHI = null;
		DIFNFLKDBLB?.MHEEICBDOEE();
		DIFNFLKDBLB = null;
		if (CHIOAHFDEEF != null)
		{
			MHCKECCEIAH.DCCGIKDBLPO(CHIOAHFDEEF).onClick = null;
		}
		AELNFFINKIM.KJKHOEOBEPE(JLDANEKNAAH: false);
		AELNFFINKIM?.PNIJEOPHBEE();
		AMLEBFKHOGE = null;
		Array.Clear(DFOMPDGIJBO, 0, DFOMPDGIJBO.Length);
		Array.Clear(IKNKKCOGAJH, 0, IKNKKCOGAJH.Length);
		KNKHDEKJMHH.Clear();
		DNIIAFFDPDG?.MHEEICBDOEE();
		DNIIAFFDPDG = null;
		OELLMJPNCNG = null;
		for (int i = 0; i < MNNKGDGJLNO.Count; i++)
		{
			MNNKGDGJLNO.get_Item(i)?.Invoke();
		}
		JCIFKFAGPII.Clear();
		MNNKGDGJLNO.Clear();
		GDPDFIOMCHD.NIJCKENBIHJ();
		AOOBPJCOKNJ.Clear();
		CIHPINHHOEP = 0L;
	}

	private float MOLIAOCKINA()
	{
		if (GameRoot.Instance.AdapterPlatform != JNPNBDMGFKB.JEJPLLIPMBJ.PC)
		{
			return 30f;
		}
		return 120f;
	}

	internal void DDGKMADGFKA(int BGDOLMNJGOA, LCBANOFJPJE KMGKMBGJOCK)
	{
		if (GDPDFIOMCHD.PPEJKHKCMMF(BGDOLMNJGOA, out var IIAFALNHEHI))
		{
			IIAFALNHEHI?.DDGKMADGFKA(KMGKMBGJOCK);
		}
	}

	private void KMHKJBGHCLM(int MFKPKHGPOCK, long JNKBNOEMECF)
	{
		GDPDFIOMCHD.LHKBJEFNPKG(IFMPPNOEGIK.Weapon, MFKPKHGPOCK, JNKBNOEMECF);
	}

	private ScrollRect IAENNAKIAAM()
	{
		if (AGDIJAJCHCI == null && ONJHGMOGOOA != null)
		{
			AGDIJAJCHCI = ONJHGMOGOOA.GetComponentInParent<ScrollRect>();
		}
		return AGDIJAJCHCI;
	}

	public bool PBFGNJDMFOF(Vector2 HOCCILHDMBC, Camera PKONBMECNDM)
	{
		return OEOPPGDBGHD(OBIGHCDCNDF(), HOCCILHDMBC, PKONBMECNDM);
	}

	private void HPGGOMOLEPJ()
	{
		BLEMPOOCAAA();
		KOMJDEPNFFP();
		DIAINGKHHFN();
		PEJAJKOFOFP();
		KLBOFPIFBOO();
		GDPDFIOMCHD.NIJCKENBIHJ();
		AOOBPJCOKNJ.Clear();
		JCIFKFAGPII.Clear();
		MNNKGDGJLNO.Clear();
		LJICPCEPLCI.Clear();
	}

	private POEKHHPIFHJ KCOBLPMDAFG(int MFKPKHGPOCK)
	{
		return POEKHHPIFHJ.CKJLBPBMKCJ(GDPDFIOMCHD.NJEFPJIDCBJ(MFKPKHGPOCK));
	}

	private static void HKHMJAMDJMF(ScrollRect DGDEAALIDFK)
	{
		if (!(DGDEAALIDFK == null) && !(DGDEAALIDFK.content == null))
		{
			DGDEAALIDFK.StopMovement();
			DGDEAALIDFK.verticalNormalizedPosition = 1f;
		}
	}

	private void HEBLKPDMGBE(BOIMMELAFPE IIAFALNHEHI, EKOFJMJNECE IEELGIJIDAL)
	{
		Action<EKOFJMJNECE> fAPMMFAGJFE = ((BPKIHJBDBLK != null) ? new Action<EKOFJMJNECE>(BPKIHJBDBLK.CPMFFJBHONB) : null);
		Func<EKOFJMJNECE, bool> iFNENENLBFL = ((BPKIHJBDBLK != null) ? new Func<EKOFJMJNECE, bool>(BPKIHJBDBLK.GFBEEHOFBJP) : null);
		Func<EKOFJMJNECE, bool> cBKHODCDPLM = ((BPKIHJBDBLK != null) ? new Func<EKOFJMJNECE, bool>(BPKIHJBDBLK.MGPJGHFCIDJ) : null);
		IIAFALNHEHI?.MIPJAAHFLBB(IEELGIJIDAL, fAPMMFAGJFE, iFNENENLBFL, cBKHODCDPLM);
	}

	[IteratorStateMachine(typeof(KNGCCJPBBBE))]
	private IEnumerable<object> LNIDDGMLKJG(bool ONCHHGICJAE)
	{
		//yield-return decompiler failed: Could not find currentField
		return new KNGCCJPBBBE(-2)
		{
			_003C_003E4__this = this,
			_003C_003E3__isPc = ONCHHGICJAE
		};
	}

	private void IJALCIOEEKG(BOIMMELAFPE IIAFALNHEHI, Transform OPAMKIIHLCD, AIKPJLGPDMI JPJGJLAFKGL, Action<long> NPAAKADGJPE, int ALOLNEOAJHD, int PIBCNGAJDDH, Func<AIKPJLGPDMI, string> NOJAHLPAGPH)
	{
		IHBOMFMFLOC CS_0024_003C_003E8__locals20 = new IHBOMFMFLOC();
		CS_0024_003C_003E8__locals20.onItemClick = NPAAKADGJPE;
		CS_0024_003C_003E8__locals20.slotData = JPJGJLAFKGL;
		CS_0024_003C_003E8__locals20.getDoubleClickHint = NOJAHLPAGPH;
		KAKCDKFGJHE(ALOLNEOAJHD, OPAMKIIHLCD as RectTransform, CS_0024_003C_003E8__locals20.slotData != null && CS_0024_003C_003E8__locals20.slotData.HLBEMDFFEFE.AFFJPPPMDLD);
		MFIJKPABAKO(PIBCNGAJDDH, OPAMKIIHLCD as RectTransform);
		if (CS_0024_003C_003E8__locals20.slotData == null || !CS_0024_003C_003E8__locals20.slotData.HLBEMDFFEFE.AFFJPPPMDLD)
		{
			NBIFANLPPDA(ALOLNEOAJHD, 0L);
			NHKGPAGCBFJ(PIBCNGAJDDH, 0L);
			HIHIFAFGBPG dMLAAAJAFLL = CS_0024_003C_003E8__locals20.slotData?.HLBEMDFFEFE ?? HIHIFAFGBPG.KCACOICILOO;
			if (CS_0024_003C_003E8__locals20.slotData != null)
			{
				dMLAAAJAFLL.MDGMOALONOI = CS_0024_003C_003E8__locals20.slotData.OCPCPAPOHFG;
			}
			IIAFALNHEHI.FKMGFPCGHDA(dMLAAAJAFLL, null, (ALOLNEOAJHD >= 0) ? AEMMAGNNCEO.MainBag : AEMMAGNNCEO.SafeBox, null, (ALOLNEOAJHD >= 0) ? ALOLNEOAJHD : PIBCNGAJDDH);
			if (ALOLNEOAJHD >= 0)
			{
				HEBLKPDMGBE(IIAFALNHEHI, new EKOFJMJNECE
				{
					ENADOCEEBKN = AEMMAGNNCEO.MainBag,
					DMPHBCMIKDG = ALOLNEOAJHD
				});
			}
			EGBPNADFKGC(ALOLNEOAJHD, PIBCNGAJDDH, IIAFALNHEHI);
			OPAMKIIHLCD.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		else
		{
			IIAFALNHEHI.FKMGFPCGHDA(CS_0024_003C_003E8__locals20.slotData.HLBEMDFFEFE, () =>
			{
				CS_0024_003C_003E8__locals20.onItemClick?.Invoke(CS_0024_003C_003E8__locals20.slotData.HLBEMDFFEFE.FJLPDJOIEAI);
			}, (ALOLNEOAJHD >= 0) ? AEMMAGNNCEO.MainBag : AEMMAGNNCEO.SafeBox, CS_0024_003C_003E8__locals20.getDoubleClickHint?.Invoke(CS_0024_003C_003E8__locals20.slotData), (ALOLNEOAJHD >= 0) ? ALOLNEOAJHD : PIBCNGAJDDH, MEIPFEEBMBE.None, -1, () => CS_0024_003C_003E8__locals20.getDoubleClickHint?.Invoke(CS_0024_003C_003E8__locals20.slotData));
			IIAFALNHEHI.KAEKFEPMOGF(ECACABAAFDJ: false);
			GCOJHFFFLHJ(CS_0024_003C_003E8__locals20.slotData.HLBEMDFFEFE.FJLPDJOIEAI, IIAFALNHEHI.KAEKFEPMOGF, IIAFALNHEHI.MHEEICBDOEE);
			NBIFANLPPDA(ALOLNEOAJHD, CS_0024_003C_003E8__locals20.slotData.HLBEMDFFEFE.FJLPDJOIEAI);
			NHKGPAGCBFJ(PIBCNGAJDDH, CS_0024_003C_003E8__locals20.slotData.HLBEMDFFEFE.FJLPDJOIEAI);
			EGBPNADFKGC(ALOLNEOAJHD, PIBCNGAJDDH, IIAFALNHEHI);
		}
	}

	private void NBIFANLPPDA(int MFKPKHGPOCK, long JNKBNOEMECF)
	{
		GDPDFIOMCHD.LHKBJEFNPKG(IFMPPNOEGIK.Backpack, MFKPKHGPOCK, JNKBNOEMECF);
	}

	private void FKDKNLEHBHM()
	{
		FKOPFNOPAEG = null;
		KNHCMCAMBKF.Clear();
		FHMNKJDHNOF = false;
		OEHHLFNMPHF = false;
	}

	private float EKKDEDFPGJN(AEMMAGNNCEO NAALIKDNMLM, float ABKNEFAEJGC)
	{
		RectTransform rectTransform = PHJICCOOLGM(NAALIKDNMLM);
		if (!(ABKNEFAEJGC > 0f) || !(rectTransform != null) || !rectTransform.gameObject.activeInHierarchy || !DBIOHAALDKH.ContainsKey(NAALIKDNMLM))
		{
			return 0f;
		}
		return Mathf.Max(0f, rectTransform.rect.height) / ABKNEFAEJGC;
	}

	private static bool CAKPJCJJGCO(ScrollRect DGDEAALIDFK, out bool HLLOAHAOEPA)
	{
		HLLOAHAOEPA = false;
		if (DGDEAALIDFK == null)
		{
			return false;
		}
		if (GOIIFCGMELG(DGDEAALIDFK))
		{
			HLLOAHAOEPA = true;
			return true;
		}
		if (DGDEAALIDFK.vertical && DGDEAALIDFK.content != null)
		{
			return DGDEAALIDFK.verticalNormalizedPosition <= 0.0009999871f;
		}
		return false;
	}

	private void KAKCDKFGJHE(int ALOLNEOAJHD, RectTransform LDOGLMFLAAN, bool NPECBLOCCCB)
	{
		if (ALOLNEOAJHD >= 0 && !(LDOGLMFLAAN == null))
		{
			GDPDFIOMCHD.KAKCDKFGJHE(ALOLNEOAJHD, LDOGLMFLAAN, NPECBLOCCCB, null);
		}
	}

	private void KOMJDEPNFFP()
	{
		if (CGMBOFCGAED != null)
		{
			CGMBOFCGAED.Dispose();
			CGMBOFCGAED = null;
			HCEDJINPMPM.Clear();
		}
	}

	[CompilerGenerated]
	private void NKKECAMLPLK()
	{
		ODBEFIHJCOM?.Invoke();
	}

	private void OHGDGBBFCBD()
	{
		HKHMJAMDJMF(ODDKEKFADEO);
		ScrollRect scrollRect = IAENNAKIAAM();
		if (scrollRect != ODDKEKFADEO)
		{
			HKHMJAMDJMF(scrollRect);
		}
	}

	private static bool PIGKKGKMGLP(MBIMBJGPBPH KAAFGNGLFGL)
	{
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0007: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Invalid calli metadata token*/;
	}

	private void GBCIHFANPOF(AEMMAGNNCEO NAALIKDNMLM, int MFKPKHGPOCK, MEIPFEEBMBE ABPIIJDOEPO)
	{
		DMLKBKLOGNL = true;
		KEJEAFNHOOH = NAALIKDNMLM;
		ACFENBJINAP = MFKPKHGPOCK;
		ABLPJLBECAC = ABPIIJDOEPO;
	}

	private void MFBCCJDPCDG(AEMMAGNNCEO NAALIKDNMLM)
	{
		if (DBIOHAALDKH.TryGetValue(NAALIKDNMLM, out var value))
		{
			if (OELLMJPNCNG == value)
			{
				value.OCJHPGDFPFE(GFDABLKFBKG: true);
				return;
			}
			OELLMJPNCNG?.OCJHPGDFPFE(GFDABLKFBKG: false);
			OELLMJPNCNG = value;
			value.OCJHPGDFPFE(GFDABLKFBKG: true);
		}
	}

	private void JODEEAICPNO(int BGDOLMNJGOA, CALLGFMODLG IIAFALNHEHI)
	{
		IIAFALNHEHI?.FDCFJGFDDIL(FDIIEIFKBLE);
		IIAFALNHEHI?.LDGMHEHILEM(NFJCEFIOPNO);
		GDPDFIOMCHD.IJMJEPBFBKE(BGDOLMNJGOA, IIAFALNHEHI);
	}

	public bool NFBKFMBCIDK(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out int MFKPKHGPOCK, out BOIMMELAFPE IIAFALNHEHI)
	{
		NCMJKAKEEPL();
		MFKPKHGPOCK = -1;
		IIAFALNHEHI = null;
		if (PBFGNJDMFOF(HOCCILHDMBC, PKONBMECNDM))
		{
			return GDPDFIOMCHD.NFBKFMBCIDK(HOCCILHDMBC, PKONBMECNDM, out MFKPKHGPOCK, out IIAFALNHEHI);
		}
		return false;
	}

	[IteratorStateMachine(typeof(GEOHMACIMHP))]
	private IEnumerable<object> GPKMEAMNMLB(Action<long> NPAAKADGJPE)
	{
		//yield-return decompiler failed: Could not find currentField
		return new GEOHMACIMHP(-2)
		{
			_003C_003E4__this = this,
			_003C_003E3__onItemClick = NPAAKADGJPE
		};
	}

	private void LLMGILIDDAB()
	{
		if (DMLKBKLOGNL)
		{
			AEMMAGNNCEO kEJEAFNHOOH = KEJEAFNHOOH;
			int aCFENBJINAP = ACFENBJINAP;
			MEIPFEEBMBE aBLPJLBECAC = ABLPJLBECAC;
			GNOBKPMLIDC();
			Canvas.ForceUpdateCanvases();
			CPCLEJNLKOE(kEJEAFNHOOH, aCFENBJINAP, aBLPJLBECAC);
		}
	}

	public void EKNJHBGDJPL(NFLGCFOPDNM IMJEPJKHLDA)
	{
		AFALDMJNJAN();
		GOFAKKBKCCF();
		GNOBKPMLIDC();
		OOMHCLBONAF = IMJEPJKHLDA;
		AGDIJAJCHCI = null;
		CABPHAOMNBD();
	}

	private void GGCCOKLBNIN()
	{
		if (AJHFEHONPLM.PLAMJBKKFGJ)
		{
			return;
		}
		IADFNCNJIAC();
		HJJIIMDCFLE.GEGFIMKCJML();
		List<HIHIFAFGBPG> list = JCFBEKBMEJI.AFHDFIAFOOI?.BFGKPJFFPDE();
		int num = list?.Count ?? 0;
		if (GDPDFIOMCHD.BKNHLMNJNBH() != num)
		{
			CAFLCOKDJJJ();
			return;
		}
		for (int i = 0; i < num; i++)
		{
			if (GDPDFIOMCHD.NFMAEKGOEBD(i) == null)
			{
				CAFLCOKDJJJ();
				return;
			}
		}
		for (int j = 0; j < num; j++)
		{
			JDAJCDDNEIM(GDPDFIOMCHD.NFMAEKGOEBD(j), j, list);
		}
	}

	private bool ANBHDDLFPIO()
	{
		if (FCLALFBJHKO != null && FOLDIKPFFDM != null && PFIDKJNJKBD != null)
		{
			return ONJHGMOGOOA != null;
		}
		return false;
	}

	internal bool OIFJJJIPCEG(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out int BGDOLMNJGOA, out LCBANOFJPJE KMGKMBGJOCK, out HIHIFAFGBPG OEDJAIAEONJ)
	{
		OEDJAIAEONJ = HIHIFAFGBPG.KCACOICILOO;
		if (NFJCEFIOPNO != OANGPOCOPMD.Plugins || !GDPDFIOMCHD.BMKBHDANLFI(HOCCILHDMBC, PKONBMECNDM, out BGDOLMNJGOA, out KMGKMBGJOCK))
		{
			BGDOLMNJGOA = -1;
			KMGKMBGJOCK = LCBANOFJPJE.None;
			return false;
		}
		OEDJAIAEONJ = (GDPDFIOMCHD.PPEJKHKCMMF(BGDOLMNJGOA, out var IIAFALNHEHI) ? IIAFALNHEHI.NGKCPAJKHFD(KMGKMBGJOCK) : HIHIFAFGBPG.KCACOICILOO);
		return OEDJAIAEONJ.AFFJPPPMDLD;
	}

	private void EIKPHIILGHD()
	{
		bool flag = !DIFNFLKDBLB.IIOABMACGMK.gameObject.activeSelf;
		DIFNFLKDBLB.AGHHMENBCAK(flag);
		if (flag)
		{
			DIFNFLKDBLB.IPPHGLHMOEI();
		}
	}

	public bool LINHKDCPMAD(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out EKOFJMJNECE IEELGIJIDAL)
	{
		return GDPDFIOMCHD.LINHKDCPMAD(HOCCILHDMBC, PKONBMECNDM, out IEELGIJIDAL);
	}

	public void DIDPOCALJDD()
	{
		IAENNAKIAAM()?.StopMovement();
		LABDFLABEPB.KJKHOEOBEPE(JLDANEKNAAH: false);
		OEGAFCMJAFE.KJKHOEOBEPE(JLDANEKNAAH: false);
		LFPBFLCDEOO.KJKHOEOBEPE(JLDANEKNAAH: false);
		JPHHCOGNKBE.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void EAILCOPHICA(Image HJANMMINPGN, Text EFAOABPGIJN, int JFDBEBMJNEE, IReadOnlyDictionary<uint, int> KOPIEFHPHKJ)
	{
		bool flag = JFDBEBMJNEE < JAMLCELDGNG.Count;
		EFAOABPGIJN.transform.parent.KJKHOEOBEPE(flag);
		if (flag)
		{
			uint num = JAMLCELDGNG.get_Item(JFDBEBMJNEE);
			KOPIEFHPHKJ.TryGetValue(num, out var value);
			MFHLCMLBPDC.TryGetValue(num, out var value2);
			long num2 = (long)value - (long)value2;
			HJANMMINPGN.NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(num));
			HJANMMINPGN.color = Color.white;
			EFAOABPGIJN.IADCEMBKBHK(num2.ToString("+0;-0;0", CultureInfo.InvariantCulture));
		}
	}

	public void INBFJOHLBPG(Func<EKOFJMJNECE, bool> IFNENENLBFL)
	{
		IAAJNGBCPPO CS_0024_003C_003E8__locals2 = new IAAJNGBCPPO();
		CS_0024_003C_003E8__locals2.canEquip = IFNENENLBFL;
		GDPDFIOMCHD.FIOBNLFBPJE((int _, BOIMMELAFPE itemView) =>
		{
			if (itemView != null && itemView.JPCDKDEOKMG.AFFJPPPMDLD)
			{
				itemView.CIAALIDINMA(CS_0024_003C_003E8__locals2.canEquip);
			}
		});
	}

	private void MCFGEFJKGAK(int JOCLPKEJGPM, int NHLLDNKMFMG)
	{
		JDPJBAMFMCN();
		AFDDNIDNAIM();
	}

	private void AIKGCFFFCIP()
	{
		GDPDFIOMCHD.FIOBNLFBPJE((int NAPOICNDPCB, BOIMMELAFPE IIAFALNHEHI) =>
		{
			IIAFALNHEHI?.FDCFJGFDDIL(FDIIEIFKBLE);
		});
		GDPDFIOMCHD.BGNONMLCNDK((int NAPOICNDPCB, BOIMMELAFPE IIAFALNHEHI) =>
		{
			IIAFALNHEHI?.FDCFJGFDDIL(FDIIEIFKBLE);
		});
		GDPDFIOMCHD.HLOOGFCAHPA((int NAPOICNDPCB, BOIMMELAFPE IIAFALNHEHI) =>
		{
			IIAFALNHEHI?.FDCFJGFDDIL(FDIIEIFKBLE);
		});
		GDPDFIOMCHD.JGBOKIKKINM((int NAPOICNDPCB, CALLGFMODLG IIAFALNHEHI) =>
		{
			IIAFALNHEHI?.FDCFJGFDDIL(FDIIEIFKBLE);
		});
		int num = GDPDFIOMCHD.BKNHLMNJNBH();
		for (int num2 = 0; num2 < num; num2++)
		{
			GDPDFIOMCHD.NFMAEKGOEBD(num2)?.FDCFJGFDDIL(FDIIEIFKBLE);
		}
	}

	private void LIPPPFJFGGJ(AEMMAGNNCEO NAALIKDNMLM)
	{
		CLJGGGBJNDI CS_0024_003C_003E8__locals6 = new CLJGGGBJNDI();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.zoneType = NAALIKDNMLM;
		Transform transform = NCLAMCMBLJJ.JBJILGPFMHJ();
		if (!(transform == null))
		{
			transform.localScale = Vector3.one;
			AKOADMOFGIE aKOADMOFGIE = new AKOADMOFGIE(transform);
			aKOADMOFGIE.AGBIEHDPONB(CS_0024_003C_003E8__locals6.zoneType, (uint _) =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.BNODMCPCKDL(CS_0024_003C_003E8__locals6.zoneType);
			});
			aKOADMOFGIE.AGHHMENBCAK(IDJOLHPECMD: true);
			aKOADMOFGIE.GJAAJCJAKJJ(FGHPJNKLJLD: false);
			aKOADMOFGIE.LFCAADDDMCI(GAELCNFLJGA: false);
			aKOADMOFGIE.OCJHPGDFPFE(GFDABLKFBKG: false);
			AKPCEMGBEIB(aKOADMOFGIE, IDJOLHPECMD: false);
			DBIOHAALDKH.set_Item(CS_0024_003C_003E8__locals6.zoneType, aKOADMOFGIE);
		}
	}

	internal void BPMOIHNOLAL(HIHIFAFGBPG OEDJAIAEONJ)
	{
		if (FHDGMBCHIII(OEDJAIAEONJ, out var GDOKHMHOCKH))
		{
			KAPMMLHCEPA(GDOKHMHOCKH);
		}
	}

	public void KHECHAOBCDK(EKOFJMJNECE IEELGIJIDAL, Func<EKOFJMJNECE, HIHIFAFGBPG, bool> JIKPIJPINNL)
	{
		GMDIHEPKJLJ CS_0024_003C_003E8__locals8 = new GMDIHEPKJLJ();
		CS_0024_003C_003E8__locals8.canDrop = JIKPIJPINNL;
		CS_0024_003C_003E8__locals8.target = IEELGIJIDAL;
		if (CS_0024_003C_003E8__locals8.canDrop == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals8.proxy = JCFBEKBMEJI.AFHDFIAFOOI;
		if (CS_0024_003C_003E8__locals8.proxy == null)
		{
			return;
		}
		GDPDFIOMCHD.HLOOGFCAHPA((int slotIndex, BOIMMELAFPE itemView) =>
		{
			if (CS_0024_003C_003E8__locals8.proxy.MHOOOHNFEFG(slotIndex, out var OEDJAIAEONJ) && OEDJAIAEONJ.AFFJPPPMDLD && CS_0024_003C_003E8__locals8.canDrop(CS_0024_003C_003E8__locals8.target, OEDJAIAEONJ))
			{
				itemView?.MFCJPDELFJN();
			}
		});
	}

	private void GCLFICBKEOK(IFKGKJIPCAB ODMHDILCKCJ, int MFKPKHGPOCK, MEIPFEEBMBE ABPIIJDOEPO = MEIPFEEBMBE.None)
	{
		if (GDPDFIOMCHD.PPEJKHKCMMF(MFKPKHGPOCK, out var IIAFALNHEHI) && MFKPKHGPOCK < ODMHDILCKCJ.FJHJBJLCIOC.Count)
		{
			if (ABPIIJDOEPO != MEIPFEEBMBE.None && ABPIIJDOEPO != MEIPFEEBMBE.GunWeapon)
			{
				IIAFALNHEHI.DBDGKNHMFKH(ODMHDILCKCJ.FJHJBJLCIOC.get_Item(MFKPKHGPOCK), ABPIIJDOEPO);
				return;
			}
			JCKCCAPBFHE(IFMPPNOEGIK.Weapon, MFKPKHGPOCK);
			CJGHGJGLCCA(IIAFALNHEHI, IIAFALNHEHI.EDICDGJFIHB(), ODMHDILCKCJ.FJHJBJLCIOC.get_Item(MFKPKHGPOCK), FNPHJJHKION);
		}
	}

	private void JMOAMCNHCPO(ScrollRect DGDEAALIDFK)
	{
		if (!(DGDEAALIDFK == null))
		{
			if (JKMKOFCOIKN != null && !JKMKOFCOIKN.IJIIDJOFAKL(this))
			{
				JKMKOFCOIKN = null;
			}
			EFGLAHABMAJ eFGLAHABMAJ = DGDEAALIDFK.GetComponent<EFGLAHABMAJ>();
			if (eFGLAHABMAJ == null)
			{
				eFGLAHABMAJ = DGDEAALIDFK.gameObject.AddComponent<EFGLAHABMAJ>();
			}
			eFGLAHABMAJ.DNGOOEBKGBL(this, DGDEAALIDFK);
			JKMKOFCOIKN = eFGLAHABMAJ;
		}
	}

	internal POEKHHPIFHJ MADFBHELHDH(EKOFJMJNECE IEELGIJIDAL)
	{
		return POEKHHPIFHJ.AFJFBDFDAPO(GDPDFIOMCHD.HKOLEDHACAG(IEELGIJIDAL.DMPHBCMIKDG));
	}

	private void CFIKHGOEMDD(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		BOIMMELAFPE bOIMMELAFPE = HCEDJINPMPM.get_Item(OIAPNLFMIFI);
		IJALCIOEEKG(bOIMMELAFPE, OIAPNLFMIFI.transform, DFDFAAGGJOK.EDCLJKGNOLE.get_Item(JFDBEBMJNEE), FNPHJJHKION, JFDBEBMJNEE, -1, DHKEFJCBLCK);
		MMBGDLHELBE(JFDBEBMJNEE, bOIMMELAFPE);
	}

	public void IMABLDCFPDE(Action<AEMMAGNNCEO> FAPMMFAGJFE)
	{
		if (FAPMMFAGJFE != null)
		{
			OGCMIMMMCHI = FAPMMFAGJFE;
		}
		if (NCLAMCMBLJJ == null || !DKJJIPDKHBF)
		{
			NCLAMCMBLJJ.KJKHOEOBEPE(JLDANEKNAAH: false);
			return;
		}
		NCLAMCMBLJJ.PNIJEOPHBEE();
		LIPPPFJFGGJ(AEMMAGNNCEO.Weapon);
		LIPPPFJFGGJ(AEMMAGNNCEO.Equipment);
		LIPPPFJFGGJ(AEMMAGNNCEO.SafeBox);
		LIPPPFJFGGJ(AEMMAGNNCEO.MainBag);
	}

	internal void ILNAILFKDNI()
	{
		AELNFFINKIM.KJKHOEOBEPE(JLDANEKNAAH: false);
		OCILMNIIEGJ();
	}

	private void GNOBKPMLIDC()
	{
		DMLKBKLOGNL = false;
		KEJEAFNHOOH = AEMMAGNNCEO.None;
		ACFENBJINAP = -1;
		ABLPJLBECAC = MEIPFEEBMBE.None;
	}

	private void HFHCPLDMENM()
	{
		ILNCAOBOMMN = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_AddCurrencyTip");
		KFFMDEPFMEI = JCFBEKBMEJI.AFHDFIAFOOI?.NGBHMAFOEHA;
		if (KFFMDEPFMEI != null)
		{
			KFFMDEPFMEI.DMHBIJDDLPH += LKLJPGEGIHF;
		}
	}

	public void HMPKOFNLKDF()
	{
		if (NCLAMCMBLJJ == null)
		{
			return;
		}
		foreach (KeyValuePair<AEMMAGNNCEO, AKOADMOFGIE> item in DBIOHAALDKH)
		{
			item.Value.AGHHMENBCAK(IDJOLHPECMD: true);
			item.Value.OCJHPGDFPFE(GFDABLKFBKG: false);
			item.Value.GJAAJCJAKJJ(FGHPJNKLJLD: false);
			item.Value.LFCAADDDMCI(GAELCNFLJGA: false);
		}
		NCLAMCMBLJJ.KJKHOEOBEPE(DBIOHAALDKH.Count > 0);
		KPHLHKEAMME();
	}

	private void IPMGGBGDAGA(int AGKMMFLFEFP)
	{
		DAHFODLJEMP CS_0024_003C_003E8__locals5 = new DAHFODLJEMP();
		CS_0024_003C_003E8__locals5._003C_003E4__this = this;
		CS_0024_003C_003E8__locals5.waitedFrames = AGKMMFLFEFP;
		if (IOBHEDHELIB || FKOPFNOPAEG == null)
		{
			FKDKNLEHBHM();
			return;
		}
		IFKGKJIPCAB iFKGKJIPCAB = JCFBEKBMEJI.AFHDFIAFOOI?.NIPCPBBNHPI();
		if (iFKGKJIPCAB == null)
		{
			FKDKNLEHBHM();
			return;
		}
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < iFKGKJIPCAB.EDCLJKGNOLE.Count; i++)
		{
			HIHIFAFGBPG hLBEMDFFEFE = iFKGKJIPCAB.EDCLJKGNOLE.get_Item(i).HLBEMDFFEFE;
			FKOPFNOPAEG.TryGetValue(i, out var value);
			if (hLBEMDFFEFE.AFFJPPPMDLD && !BOCDOFLIAII.DIAIKLGGMJI(value, hLBEMDFFEFE) && !KNHCMCAMBKF.Contains(i))
			{
				flag = true;
				if (!GDPDFIOMCHD.MFCFFKDFFIG(i, out var IIAFALNHEHI) || IIAFALNHEHI == null)
				{
					flag2 |= CGMBOFCGAED == null;
					continue;
				}
				IIAFALNHEHI.MFCJPDELFJN();
				KNHCMCAMBKF.Add(i);
			}
		}
		if ((!flag | flag2) && CS_0024_003C_003E8__locals5.waitedFrames < 30)
		{
			Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object _) =>
			{
				CS_0024_003C_003E8__locals5._003C_003E4__this.IPMGGBGDAGA(CS_0024_003C_003E8__locals5.waitedFrames + 1);
			});
		}
		else
		{
			FKDKNLEHBHM();
		}
	}

	public bool OLJGMMKAAOM(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out EKOFJMJNECE IEELGIJIDAL)
	{
		return GDPDFIOMCHD.OLJGMMKAAOM(HOCCILHDMBC, PKONBMECNDM, out IEELGIJIDAL);
	}

	private HIHIFAFGBPG MEHPJMBDJJD(List<HIHIFAFGBPG> NDAFBMPLFMF, int MFKPKHGPOCK)
	{
		if (NDAFBMPLFMF == null || MFKPKHGPOCK < 0 || MFKPKHGPOCK >= NDAFBMPLFMF.Count)
		{
			return HIHIFAFGBPG.KCACOICILOO;
		}
		return NDAFBMPLFMF.get_Item(MFKPKHGPOCK);
	}

	public long FLFAKGOAOLI()
	{
		return CIHPINHHOEP;
	}

	private void AFDDNIDNAIM()
	{
		EFCOCGGDIFI eFCOCGGDIFI = JCFBEKBMEJI.AFHDFIAFOOI;
		if (eFCOCGGDIFI != null)
		{
			BKLFOGGFGHI.IADCEMBKBHK(eFCOCGGDIFI.CCKCCFCAHAN().ToString(CultureInfo.InvariantCulture));
		}
	}

	public void JIHELODOIIP(Action PDNPNFMIGFH, Action FFEFOLFDGBN, Action GIGPFOJDCLM, bool GMKDNANOIEK)
	{
		ODBEFIHJCOM = PDNPNFMIGFH;
		DKJJIPDKHBF = GMKDNANOIEK;
		ScrollListChild scrollListChild = BPKIHJBDBLK?.OMJGJEDOJBC();
		if (scrollListChild != null)
		{
			DNIIAFFDPDG = new DDGEIGEFDFF(scrollListChild.GHHMGPGKEBD(), FFEFOLFDGBN, GIGPFOJDCLM);
			DNIIAFFDPDG.AGHHMENBCAK(IDJOLHPECMD: false);
		}
	}

	private void AKJEGMBDAFO(AEMMAGNNCEO NAALIKDNMLM)
	{
		APNOFPELJIE CS_0024_003C_003E8__locals6 = new APNOFPELJIE();
		CS_0024_003C_003E8__locals6._003C_003E4__this = this;
		CS_0024_003C_003E8__locals6.zoneType = NAALIKDNMLM;
		RectTransform rectTransform = PHJICCOOLGM(CS_0024_003C_003E8__locals6.zoneType);
		if (rectTransform == null)
		{
			return;
		}
		if (GameRoot.Instance.AdapterPlatform != JNPNBDMGFKB.JEJPLLIPMBJ.PC)
		{
			ScrollRect scrollRect = IAENNAKIAAM();
			if (scrollRect == null || scrollRect.content == null)
			{
				return;
			}
			Canvas.ForceUpdateCanvases();
			if (scrollRect.content.rect.height <= 0f)
			{
				return;
			}
			float num = 0f;
			AEMMAGNNCEO[] kLKLNFECOGA = KLKLNFECOGA;
			foreach (AEMMAGNNCEO aEMMAGNNCEO in kLKLNFECOGA)
			{
				float num2 = EKKDEDFPGJN(aEMMAGNNCEO, scrollRect.content.rect.height);
				if (!(num2 <= 0f))
				{
					if (aEMMAGNNCEO == CS_0024_003C_003E8__locals6.zoneType)
					{
						num = aEMMAGNNCEO switch
						{
							AEMMAGNNCEO.MainBag => 1f, 
							AEMMAGNNCEO.Weapon => 0f, 
							_ => num + num2 * 0.5f, 
						};
						scrollRect.StopMovement();
						scrollRect.verticalNormalizedPosition = 1f - Mathf.Clamp01(num);
						break;
					}
					num += num2;
				}
			}
		}
		else
		{
			LLEFHAICBMK(rectTransform);
			Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(2, (object _) =>
			{
				CS_0024_003C_003E8__locals6._003C_003E4__this.MFBCCJDPCDG(CS_0024_003C_003E8__locals6.zoneType);
			});
		}
	}

	private bool EJOGGPDKGBB(out AEMMAGNNCEO NAALIKDNMLM)
	{
		NAALIKDNMLM = AEMMAGNNCEO.None;
		ScrollRect scrollRect = IAENNAKIAAM();
		RectTransform rectTransform = ((scrollRect != null) ? (scrollRect.viewport ?? (scrollRect.transform as RectTransform)) : null);
		if (rectTransform == null)
		{
			return false;
		}
		if (GameRoot.Instance.AdapterPlatform != JNPNBDMGFKB.JEJPLLIPMBJ.PC)
		{
			if (scrollRect.content == null || scrollRect.content.rect.height <= 0f)
			{
				return false;
			}
			float num = (GOIIFCGMELG(scrollRect) ? 0f : Mathf.Clamp01(1f - scrollRect.verticalNormalizedPosition));
			AEMMAGNNCEO[] kLKLNFECOGA = KLKLNFECOGA;
			foreach (AEMMAGNNCEO aEMMAGNNCEO in kLKLNFECOGA)
			{
				float num2 = EKKDEDFPGJN(aEMMAGNNCEO, scrollRect.content.rect.height);
				if (!(num2 <= 0f))
				{
					NAALIKDNMLM = aEMMAGNNCEO;
					if (num <= num2)
					{
						return true;
					}
					num -= num2;
				}
			}
			return NAALIKDNMLM != AEMMAGNNCEO.None;
		}
		if (CAKPJCJJGCO(scrollRect, out var HLLOAHAOEPA))
		{
			return KGBIAPOADKI(rectTransform, HLLOAHAOEPA, out NAALIKDNMLM);
		}
		return JNIDJFFNGMF(out NAALIKDNMLM);
	}

	[CompilerGenerated]
	private void CCBLFNFHGPI(PJDONNPMDHF MOBLHFOFOGI)
	{
		if (MOBLHFOFOGI.MKFKIGOPDGB != NDMOAIAPAIC.SyncApplied)
		{
			if (MOBLHFOFOGI.KOLKCOJPDDG)
			{
				FKDKNLEHBHM();
			}
		}
		else
		{
			FHMNKJDHNOF = true;
			OEHHLFNMPHF = true;
			HLCKGNLLANM();
		}
	}

	private void FBBOCJKIOHB(ScrollListChild KGNMBIOBCLO, List<AIKPJLGPDMI> HONDMKDLIFG, int MFKPKHGPOCK, Action<long> NPAAKADGJPE, Func<AIKPJLGPDMI, string> NOJAHLPAGPH)
	{
		if (!(KGNMBIOBCLO == null) && HONDMKDLIFG != null && MFKPKHGPOCK >= 0 && MFKPKHGPOCK < HONDMKDLIFG.Count)
		{
			Transform transform = KGNMBIOBCLO.JBJILGPFMHJ();
			BOIMMELAFPE iIAFALNHEHI = new BOIMMELAFPE(transform, BPKIHJBDBLK);
			IJALCIOEEKG(iIAFALNHEHI, transform, HONDMKDLIFG.get_Item(MFKPKHGPOCK), NPAAKADGJPE, MFKPKHGPOCK, -1, NOJAHLPAGPH);
		}
	}

	private void MKDJFBHKKOP()
	{
		for (int i = 0; i < GDPDFIOMCHD.BKNHLMNJNBH(); i++)
		{
			GDPDFIOMCHD.NFMAEKGOEBD(i)?.EMBIJILMICA();
		}
	}

	private void NHKGPAGCBFJ(int MFKPKHGPOCK, long JNKBNOEMECF)
	{
		GDPDFIOMCHD.LHKBJEFNPKG(IFMPPNOEGIK.SafeBox, MFKPKHGPOCK, JNKBNOEMECF);
	}

	public int BKNHLMNJNBH()
	{
		return GDPDFIOMCHD.BKNHLMNJNBH();
	}

	private void HEDAJAMOPCM(RectTransform OLMDOLGNCOL, RectTransform KFDHPCJLIPL, bool CEHPAIFMFEJ)
	{
		if (!(OLMDOLGNCOL == null))
		{
			Vector3 position = KFDHPCJLIPL.InverseTransformPoint(OLMDOLGNCOL.position);
			OLMDOLGNCOL.GetWorldCorners(HCCCDCNPDBL);
			float num = (CEHPAIFMFEJ ? float.MinValue : float.MaxValue);
			for (int i = 0; i < HCCCDCNPDBL.Length; i++)
			{
				float y = KFDHPCJLIPL.InverseTransformPoint(HCCCDCNPDBL[i]).y;
				num = (CEHPAIFMFEJ ? Mathf.Max(num, y) : Mathf.Min(num, y));
			}
			float num2 = (CEHPAIFMFEJ ? (KFDHPCJLIPL.rect.yMax - 4f) : (KFDHPCJLIPL.rect.yMin + 4f));
			position.y += num2 - num;
			OLMDOLGNCOL.position = KFDHPCJLIPL.TransformPoint(position);
		}
	}

	private bool HAGEJMDAHEN()
	{
		if (EIDHNLHFLGG(AEMMAGNNCEO.Weapon, FCLALFBJHKO) && EIDHNLHFLGG(AEMMAGNNCEO.Equipment, FOLDIKPFFDM) && EIDHNLHFLGG(AEMMAGNNCEO.SafeBox, PFIDKJNJKBD))
		{
			return EIDHNLHFLGG(AEMMAGNNCEO.MainBag, ONJHGMOGOOA);
		}
		return false;
	}

	private void AFMAMOKHDAP(HIHIFAFGBPG OEDJAIAEONJ, BOIMMELAFPE IIAFALNHEHI)
	{
		FNKDAABINFH CS_0024_003C_003E8__locals13 = new FNKDAABINFH();
		CS_0024_003C_003E8__locals13._003C_003E4__this = this;
		CS_0024_003C_003E8__locals13.itemData = OEDJAIAEONJ;
		if (!CS_0024_003C_003E8__locals13.itemData.AFFJPPPMDLD || BPKIHJBDBLK == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals13.sourceRect = IIAFALNHEHI?.BEKIMFBOCOE();
		if (!(CS_0024_003C_003E8__locals13.sourceRect == null))
		{
			HJJIIMDCFLE.CPPGAKEPPLI(CS_0024_003C_003E8__locals13.itemData.JFDBEBMJNEE, null, () =>
			{
				CS_0024_003C_003E8__locals13._003C_003E4__this.BPKIHJBDBLK.JFCKMCMPJAO(CS_0024_003C_003E8__locals13.itemData, AEMMAGNNCEO.QuickBar, CS_0024_003C_003E8__locals13.sourceRect, OOJHJOOEOGN.HLJCNGGINLH(CS_0024_003C_003E8__locals13.itemData), CS_0024_003C_003E8__locals13.itemData.JFDBEBMJNEE);
			}, () =>
			{
				CS_0024_003C_003E8__locals13._003C_003E4__this.BPKIHJBDBLK.NHIALCOCIDK(AEMMAGNNCEO.QuickBar, CS_0024_003C_003E8__locals13.itemData.JFDBEBMJNEE);
			});
		}
	}

	private void HPDFFMJDJHN(RectTransform AJCPPGBMDJO)
	{
		if (!(AJCPPGBMDJO == null))
		{
			AJCPPGBMDJO.sizeDelta = new Vector2(0f, MOLIAOCKINA());
		}
	}

	private void PAECDFJFLBN(Vector2 NAPOICNDPCB)
	{
		NCMJKAKEEPL();
		GOHBMINLOHP();
		KPHLHKEAMME();
	}

	private void MIGMCJDEHHH()
	{
		LuaBindingNew eBPOFLJGDIC = EBPOFLJGDIC;
		if ((object)eBPOFLJGDIC != null)
		{
			eBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpTopTab").KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		LuaBindingNew eBPOFLJGDIC2 = EBPOFLJGDIC;
		if ((object)eBPOFLJGDIC2 != null)
		{
			eBPOFLJGDIC2.GMBACJEEACH<ScrollListChild>("mScrollListChild_GrpspecialWeapon").KJKHOEOBEPE(JLDANEKNAAH: false);
		}
		JMBLAGOCDFF?.ABKMCKCGHPF(ABCPCMJCKAL);
		BHFJEOOGDDK.CFJHOLLCAJI.BKLNOBHICGJ(CFJHOLLCAJI);
		BHFJEOOGDDK.PEMFMLEEJDL.BKLNOBHICGJ(NMAFHNDFFCM);
		BHFJEOOGDDK.CDJMABNCJGJ.BKLNOBHICGJ(BIMKLCIAKKH);
		ONKKLLMGLGA();
	}

	private bool EIDHNLHFLGG(AEMMAGNNCEO NAALIKDNMLM, ScrollListChild KGNMBIOBCLO)
	{
		if (KGNMBIOBCLO == null || !AOOBPJCOKNJ.TryGetValue(NAALIKDNMLM, out var value) || value == null)
		{
			return false;
		}
		foreach (KeyValuePair<AEMMAGNNCEO, RectTransform> item in AOOBPJCOKNJ)
		{
			if (item.Key != NAALIKDNMLM && item.Value == value)
			{
				return false;
			}
		}
		if (value == KGNMBIOBCLO.transform)
		{
			return true;
		}
		if (value.gameObject.activeSelf && value.parent == KGNMBIOBCLO.transform)
		{
			if (KGNMBIOBCLO.usePool)
			{
				return KGNMBIOBCLO.PGCCFJPCIPJ().Contains(value);
			}
			return true;
		}
		return false;
	}

	private void MKCPGELBAPG(ScrollListChild KGNMBIOBCLO, List<AIKPJLGPDMI> HONDMKDLIFG, Action<long> NPAAKADGJPE, Func<AIKPJLGPDMI, string> NOJAHLPAGPH, bool ONCHHGICJAE)
	{
		PLDMFPDMAHN.transform.parent.KJKHOEOBEPE(DKJJIPDKHBF || !ONCHHGICJAE);
		ScrollListChild kGNMBIOBCLO = (ONCHHGICJAE ? KGNMBIOBCLO : GHLECCDMGKC(KGNMBIOBCLO));
		if (ONCHHGICJAE)
		{
			LFOLAHAOLLG(AEMMAGNNCEO.MainBag, KGNMBIOBCLO.transform as RectTransform);
		}
		KNDIEJIBMPE(kGNMBIOBCLO);
		KLNHFJGDOKM();
	}

	private void AKGOEHEAHIC(Action HCCFHBCHIKG)
	{
		if (HCCFHBCHIKG != null && LJICPCEPLCI.Add(HCCFHBCHIKG))
		{
			MNNKGDGJLNO.Add(HCCFHBCHIKG);
		}
	}

	private RectTransform OOBBIJGLKKI(AEMMAGNNCEO NAALIKDNMLM)
	{
		return JFEOLNMNBJH(NAALIKDNMLM);
	}

	private void ENDBIAIPFAC(NOIBENINIII LHNLBNABPBD)
	{
		PKNNCNIEHKD(LHNLBNABPBD?.MFIOGNJJLCB);
		if (LHNLBNABPBD != null)
		{
			MCFGEFJKGAK(0, 0);
		}
	}

	public void AGLNLDEJMJC(long JNKBNOEMECF)
	{
		DIAINGKHHFN();
		CIHPINHHOEP = JNKBNOEMECF;
		if (JCIFKFAGPII.TryGetValue(JNKBNOEMECF, out var value))
		{
			value(obj: true);
			CIHPINHHOEP = JNKBNOEMECF;
		}
	}

	public RectTransform PDEOJDGHFJG(int JHEDMNCMIJJ)
	{
		if (JHEDMNCMIJJ < 0 || !GDPDFIOMCHD.CFCMJPCPBHB(JHEDMNCMIJJ, out var LDOGLMFLAAN))
		{
			return null;
		}
		return LDOGLMFLAAN;
	}

	private void IKBAOBNGHFA(int MFKPKHGPOCK, BOIMMELAFPE IIAFALNHEHI, Transform OPAMKIIHLCD, GIHFNBDILEJ JPJGJLAFKGL, Action<long> NPAAKADGJPE, Func<AIKPJLGPDMI, string> NOJAHLPAGPH)
	{
		LPJCPCAMOIH CS_0024_003C_003E8__locals18 = new LPJCPCAMOIH();
		CS_0024_003C_003E8__locals18.onItemClick = NPAAKADGJPE;
		CS_0024_003C_003E8__locals18.slotData = JPJGJLAFKGL;
		CS_0024_003C_003E8__locals18.getDoubleClickHint = NOJAHLPAGPH;
		int num = (int)(CS_0024_003C_003E8__locals18.slotData?.MHKODMDMAPH ?? ELEOLIBIJJL.Helmet);
		ICMCBIFLDLA(num, OPAMKIIHLCD as RectTransform);
		CNFMNLPIAAD(num, IIAFALNHEHI);
		if (CS_0024_003C_003E8__locals18.slotData == null || !CS_0024_003C_003E8__locals18.slotData.KMKJGJPBKMG.AFFJPPPMDLD)
		{
			AAEJEOADLGM(num, 0L);
			IIAFALNHEHI.FKMGFPCGHDA(default, null, AEMMAGNNCEO.Equipment, null, -1, MEIPFEEBMBE.None, MFKPKHGPOCK);
			HEBLKPDMGBE(IIAFALNHEHI, new EKOFJMJNECE
			{
				ENADOCEEBKN = AEMMAGNNCEO.Equipment,
				DMPHBCMIKDG = num
			});
			OPAMKIIHLCD.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
			return;
		}
		CS_0024_003C_003E8__locals18.displaySlot = new AIKPJLGPDMI
		{
			GAGKJCMBJHJ = IFMPPNOEGIK.Equipment,
			CKBCDPFIMLH = CS_0024_003C_003E8__locals18.slotData.CKBCDPFIMLH,
			HLBEMDFFEFE = CS_0024_003C_003E8__locals18.slotData.KMKJGJPBKMG
		};
		IIAFALNHEHI.FKMGFPCGHDA(CS_0024_003C_003E8__locals18.slotData.KMKJGJPBKMG, () =>
		{
			CS_0024_003C_003E8__locals18.onItemClick?.Invoke(CS_0024_003C_003E8__locals18.slotData.KMKJGJPBKMG.FJLPDJOIEAI);
		}, AEMMAGNNCEO.Equipment, CS_0024_003C_003E8__locals18.getDoubleClickHint?.Invoke(CS_0024_003C_003E8__locals18.displaySlot), num, MEIPFEEBMBE.None, MFKPKHGPOCK, () => CS_0024_003C_003E8__locals18.getDoubleClickHint?.Invoke(CS_0024_003C_003E8__locals18.displaySlot));
		IIAFALNHEHI.COIKPDOHPFH(new EKOFJMJNECE
		{
			ENADOCEEBKN = AEMMAGNNCEO.Equipment,
			DMPHBCMIKDG = num
		}, (BPKIHJBDBLK != null) ? new Func<EKOFJMJNECE, bool>(BPKIHJBDBLK.MGPJGHFCIDJ) : null);
		IIAFALNHEHI.KAEKFEPMOGF(ECACABAAFDJ: false);
		GCOJHFFFLHJ(CS_0024_003C_003E8__locals18.slotData.KMKJGJPBKMG.FJLPDJOIEAI, IIAFALNHEHI.KAEKFEPMOGF, IIAFALNHEHI.MHEEICBDOEE);
		AAEJEOADLGM(num, CS_0024_003C_003E8__locals18.slotData.KMKJGJPBKMG.FJLPDJOIEAI);
	}

	private void HMIIGHLIDID(IReadOnlyDictionary<uint, int> KOPIEFHPHKJ)
	{
		OCMEHCHHJLG CS_0024_003C_003E8__locals10 = new OCMEHCHHJLG();
		CS_0024_003C_003E8__locals10._003C_003E4__this = this;
		OCILMNIIEGJ();
		if (ILNCAOBOMMN == null)
		{
			return;
		}
		JAMLCELDGNG.Sort();
		ILNCAOBOMMN.KJKHOEOBEPE(JLDANEKNAAH: true);
		CS_0024_003C_003E8__locals10.animators = new List<Animator>();
		float num = 0f;
		CS_0024_003C_003E8__locals10.fadeOutDuration = 0f;
		for (int i = 0; i < JAMLCELDGNG.Count; i += 2)
		{
			Transform transform = ILNCAOBOMMN.JBJILGPFMHJ();
			LuaBindingNew component = transform.GetComponent<LuaBindingNew>();
			EAILCOPHICA(component.GMBACJEEACH<Image>("mImg_ImgIcon"), component.GMBACJEEACH<Text>("mText_Num"), i, KOPIEFHPHKJ);
			EAILCOPHICA(component.GMBACJEEACH<Image>("mImg_Item"), component.GMBACJEEACH<Text>("mText_Num_1"), i + 1, KOPIEFHPHKJ);
			Animator componentInChildren = transform.GetComponentInChildren<Animator>(includeInactive: true);
			if (componentInChildren == null)
			{
				continue;
			}
			componentInChildren.updateMode = AnimatorUpdateMode.UnscaledTime;
			componentInChildren.Rebind();
			componentInChildren.Update(0f);
			CS_0024_003C_003E8__locals10.animators.Add(componentInChildren);
			AnimationClip[] animationClips = componentInChildren.runtimeAnimatorController.animationClips;
			foreach (AnimationClip animationClip in animationClips)
			{
				if (animationClip.name.EndsWith("_FadeIn", StringComparison.Ordinal))
				{
					num = Mathf.Max(num, animationClip.length);
				}
				else if (animationClip.name.EndsWith("_FadeOut", StringComparison.Ordinal))
				{
					CS_0024_003C_003E8__locals10.fadeOutDuration = Mathf.Max(CS_0024_003C_003E8__locals10.fadeOutDuration, animationClip.length);
				}
			}
		}
		MCOMKENLHFH = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(num, (object _) =>
		{
			foreach (Animator item in CS_0024_003C_003E8__locals10.animators)
			{
				if (item != null)
				{
					item.SetTrigger("FadeOut");
				}
			}
			CS_0024_003C_003E8__locals10._003C_003E4__this.MCOMKENLHFH = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(CS_0024_003C_003E8__locals10.fadeOutDuration, (object __) =>
			{
				CS_0024_003C_003E8__locals10._003C_003E4__this.OCILMNIIEGJ();
			});
		});
	}

	private void NLJPJDNEFDF(int JFDBEBMJNEE, LoopGridViewItem OIAPNLFMIFI)
	{
		BOIMMELAFPE bOIMMELAFPE = HCEDJINPMPM.get_Item(OIAPNLFMIFI);
		GNALEJKIMIG(JFDBEBMJNEE, bOIMMELAFPE);
		bOIMMELAFPE.BPPAJJNPBNH();
	}

	private void CNFMNLPIAAD(int DHGKLLDBDEA, BOIMMELAFPE IIAFALNHEHI)
	{
		IIAFALNHEHI?.FDCFJGFDDIL(FDIIEIFKBLE);
		GDPDFIOMCHD.ICMCBIFLDLA(DHGKLLDBDEA, IIAFALNHEHI?.IIOABMACGMK as RectTransform, IIAFALNHEHI);
	}

	internal bool OBIJDOMJOEK()
	{
		if (!BHKNEMPIAEH || IIOABMACGMK == null || !IIOABMACGMK.gameObject.activeInHierarchy || (BPKIHJBDBLK != null && !BPKIHJBDBLK.FHPKCCCJPNL))
		{
			return false;
		}
		GDPDFIOMCHD.JGBOKIKKINM((int _, CALLGFMODLG itemView) =>
		{
			itemView?.JLBGIEBFIEI();
		});
		return true;
	}

	private Dictionary<int, HIHIFAFGBPG> CGCDGANIMNB()
	{
		Dictionary<int, HIHIFAFGBPG> dictionary = new Dictionary<int, HIHIFAFGBPG>();
		IFKGKJIPCAB iFKGKJIPCAB = JCFBEKBMEJI.AFHDFIAFOOI?.NIPCPBBNHPI();
		if (iFKGKJIPCAB == null)
		{
			return dictionary;
		}
		for (int i = 0; i < iFKGKJIPCAB.EDCLJKGNOLE.Count; i++)
		{
			dictionary.set_Item(i, iFKGKJIPCAB.EDCLJKGNOLE.get_Item(i).HLBEMDFFEFE);
		}
		return dictionary;
	}

	public void MIEPLLCLKCL(AEMMAGNNCEO NAALIKDNMLM, int MFKPKHGPOCK, MEIPFEEBMBE ABPIIJDOEPO = MEIPFEEBMBE.None)
	{
		GDPDFIOMCHD.MIEPLLCLKCL(NAALIKDNMLM, MFKPKHGPOCK, ABPIIJDOEPO);
	}

	private bool JNIDJFFNGMF(out AEMMAGNNCEO NAALIKDNMLM)
	{
		NAALIKDNMLM = AEMMAGNNCEO.None;
		ScrollRect scrollRect = IAENNAKIAAM();
		RectTransform rectTransform = ((scrollRect != null) ? (scrollRect.viewport ?? (scrollRect.transform as RectTransform)) : null);
		if (rectTransform == null)
		{
			return false;
		}
		float PONGMDBBGNG = float.MaxValue;
		NOGOLBBGJND(AEMMAGNNCEO.Weapon, rectTransform, ref PONGMDBBGNG, ref NAALIKDNMLM);
		NOGOLBBGJND(AEMMAGNNCEO.Equipment, rectTransform, ref PONGMDBBGNG, ref NAALIKDNMLM);
		NOGOLBBGJND(AEMMAGNNCEO.SafeBox, rectTransform, ref PONGMDBBGNG, ref NAALIKDNMLM);
		NOGOLBBGJND(AEMMAGNNCEO.MainBag, rectTransform, ref PONGMDBBGNG, ref NAALIKDNMLM);
		return NAALIKDNMLM != AEMMAGNNCEO.None;
	}

	private void JDAJCDDNEIM(BOIMMELAFPE HFICFLBNNFB, int MFKPKHGPOCK, List<HIHIFAFGBPG> NDAFBMPLFMF)
	{
		GIHMJNDECFO(HFICFLBNNFB, MEHPJMBDJJD(NDAFBMPLFMF, MFKPKHGPOCK), MFKPKHGPOCK);
	}

	private bool GOHBMINLOHP()
	{
		ScrollRect scrollRect = IAENNAKIAAM();
		RectTransform rectTransform = ((scrollRect != null) ? (scrollRect.viewport ?? (scrollRect.transform as RectTransform)) : null);
		if (scrollRect == null || !scrollRect.vertical || scrollRect.content == null || rectTransform == null)
		{
			LABDFLABEPB.KJKHOEOBEPE(JLDANEKNAAH: false);
			OEGAFCMJAFE.KJKHOEOBEPE(JLDANEKNAAH: false);
			return false;
		}
		scrollRect.content.GetWorldCorners(NMPCMGNDPAC);
		float num = float.MaxValue;
		float num2 = float.MinValue;
		for (int i = 0; i < NMPCMGNDPAC.Length; i++)
		{
			float y = rectTransform.InverseTransformPoint(NMPCMGNDPAC[i]).y;
			num = Mathf.Min(num, y);
			num2 = Mathf.Max(num2, y);
		}
		if (num2 - num <= rectTransform.rect.height + 1f)
		{
			LABDFLABEPB.KJKHOEOBEPE(JLDANEKNAAH: false);
			OEGAFCMJAFE.KJKHOEOBEPE(JLDANEKNAAH: false);
			return false;
		}
		HEDAJAMOPCM(LABDFLABEPB, rectTransform, CEHPAIFMFEJ: true);
		HEDAJAMOPCM(OEGAFCMJAFE, rectTransform, CEHPAIFMFEJ: false);
		return true;
	}

	public bool ECLPPOHDPEJ(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out int MFKPKHGPOCK, out MEIPFEEBMBE ABPIIJDOEPO, out HIHIFAFGBPG OEDJAIAEONJ)
	{
		return GDPDFIOMCHD.ECLPPOHDPEJ(HOCCILHDMBC, PKONBMECNDM, out MFKPKHGPOCK, out ABPIIJDOEPO, out OEDJAIAEONJ);
	}

	private void MBNPDEMDGLL()
	{
		AKADCBOMIOM.KJKHOEOBEPE(DKJJIPDKHBF);
		Button button = PJIMOAHDGFD;
		if (button != null && ODBEFIHJCOM != null)
		{
			button.ABKMCKCGHPF(() =>
			{
				ODBEFIHJCOM?.Invoke();
			});
		}
	}

	private void MEFHCFNLNOG()
	{
		if (FKOPFNOPAEG != null)
		{
			OEHHLFNMPHF = true;
			HLCKGNLLANM();
		}
	}

	public bool DDODOEDNJNH(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out int JHEDMNCMIJJ)
	{
		if (KJNGMJGILHH == null)
		{
			JHEDMNCMIJJ = -1;
			return false;
		}
		return GDPDFIOMCHD.DDODOEDNJNH(HOCCILHDMBC, PKONBMECNDM, out JHEDMNCMIJJ);
	}

	internal void LDAPGKFIGML(KMFPCHDNGGL EKKHGACDHMG, bool DMABCFMOFHP)
	{
		DFGAMKPDAPI(EKKHGACDHMG, GDOHPHAFIEO: false);
		if (DMABCFMOFHP && PIGKKGKMGLP(EKKHGACDHMG.HPJHGCMDJAB))
		{
			KAPMMLHCEPA(OANGPOCOPMD.Plugins);
		}
	}

	private void OHMCPEFKEFP()
	{
		if (BBNLIFKGNCP != null)
		{
			UnityEngine.Object.Destroy(BBNLIFKGNCP.gameObject);
			BBNLIFKGNCP = null;
		}
		if (FANPGDOKMBP != null)
		{
			UnityEngine.Object.Destroy(FANPGDOKMBP.gameObject);
			FANPGDOKMBP = null;
		}
	}

	private void EALFHFOEMEB()
	{
		int num = JCFBEKBMEJI.AFHDFIAFOOI.BHDEDKNPCAJ();
		int num2 = JCFBEKBMEJI.AFHDFIAFOOI.JFFHBNEOPHK();
		DOEJNPDHLBN.IADCEMBKBHK(EBKIANCIKLJ.GMBACJEEACH(2002006) + $"({num}/{num2}) ");
		PHLMBIBILIK?.OGGCIBGBFGL(EBKIANCIKLJ.GMBACJEEACH(2002006) + $"({num}/{num2}) ");
		NBEHPOIHCPA.HACMGHNIMIE(PHLMBIBILIK?.BCFJFCFJDNP, AEMMAGNNCEO.MainBag);
		NBEHPOIHCPA.HACMGHNIMIE(IPNNJMJKKAF, AEMMAGNNCEO.MainBag);
	}

	[CompilerGenerated]
	private void PMNBOKNPPMM(int MFKPKHGPOCK, BOIMMELAFPE IIAFALNHEHI)
	{
		JCKCCAPBFHE(IFMPPNOEGIK.Backpack, MFKPKHGPOCK);
		if (IIAFALNHEHI != null)
		{
			Action action = IIAFALNHEHI.MHEEICBDOEE;
			MNNKGDGJLNO.Remove(action);
			LJICPCEPLCI.Remove(action);
			action();
		}
	}

	private void LKLJPGEGIHF(GLMABCPIIJK FBEPNMGECPC)
	{
		if (!IOBHEDHELIB)
		{
			if (FBEPNMGECPC.MAAHNFPPCKM == DIFLEPJDLGM.FullSnapshot || FBEPNMGECPC.MAAHNFPPCKM == DIFLEPJDLGM.Reset)
			{
				OCILMNIIEGJ();
			}
			if (AELNFFINKIM != null && AELNFFINKIM.gameObject.activeSelf)
			{
				OAJBCNAACJP();
			}
		}
	}

	private static bool FHDGMBCHIII(HIHIFAFGBPG OEDJAIAEONJ, out OANGPOCOPMD GDOKHMHOCKH)
	{
		GDOKHMHOCKH = OANGPOCOPMD.Parts;
		OIJFLKHENML oIJFLKHENML = (OEDJAIAEONJ.AFFJPPPMDLD ? HOMJKCMHFCE.OMFPOKKFHHO(OEDJAIAEONJ.KOKKEMABOMA) : null);
		if (oIJFLKHENML == null)
		{
			return false;
		}
		if (oIJFLKHENML.PAPJDGEPNMB == 306)
		{
			return true;
		}
		if (oIJFLKHENML.PAPJDGEPNMB == 318)
		{
			GDOKHMHOCKH = OANGPOCOPMD.Plugins;
			return true;
		}
		return false;
	}

	public void PPNMHNBGABP(IFKGKJIPCAB ODMHDILCKCJ, Action<long> NPAAKADGJPE, Func<AIKPJLGPDMI, string> NOJAHLPAGPH)
	{
		if (!ANBHDDLFPIO())
		{
			ICGIBJMKKJL.HCACLDKOOCC("[UIDarKov_MainBag] 主背包分区容器绑定不完整，无法显示主背包布局");
			return;
		}
		if (ODMHDILCKCJ == null)
		{
			ICGIBJMKKJL.HCACLDKOOCC("[UIDarKov_MainBag] layoutData为空，无法显示主背包布局");
			return;
		}
		BHKNEMPIAEH = false;
		HONNNFMMIED();
		HPGGOMOLEPJ();
		DFDFAAGGJOK = ODMHDILCKCJ;
		FPLHKCGCFIG = ONJHGMOGOOA;
		FNPHJJHKION = NPAAKADGJPE;
		DHKEFJCBLCK = NOJAHLPAGPH;
		bool flag = GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC;
		HNKCBFJHELO.KJKHOEOBEPE(flag);
		JFIIDPIOOGH.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (ANNJKOODAFN != null)
		{
			ANNJKOODAFN.transform.parent.KJKHOEOBEPE(JLDANEKNAAH: false);
			ANNJKOODAFN.transform.parent.parent.KJKHOEOBEPE(flag);
		}
		DIFNFLKDBLB?.AGHHMENBCAK(IDJOLHPECMD: false);
		EALFHFOEMEB();
		AJHFEHONPLM.GHOLMHKJBOP(LNIDDGMLKJG(flag).GetEnumerator(), KABICINOLAM, 8, EDJPBNDMOEA);
	}

	internal void DFGAMKPDAPI(KMFPCHDNGGL EKKHGACDHMG, bool GDOHPHAFIEO)
	{
		if (!GDOHPHAFIEO && PIGKKGKMGLP(EKKHGACDHMG.HPJHGCMDJAB))
		{
			ONKKLLMGLGA();
		}
	}

	private void KLBOFPIFBOO()
	{
		DFCJFDOIAPM(FCLALFBJHKO);
		DFCJFDOIAPM(FOLDIKPFFDM);
		DFCJFDOIAPM(PFIDKJNJKBD);
		if (FPLHKCGCFIG != ONJHGMOGOOA)
		{
			DFCJFDOIAPM(FPLHKCGCFIG);
		}
		DFCJFDOIAPM(ONJHGMOGOOA);
		DFCJFDOIAPM(KJNGMJGILHH);
	}

	private void BIMKLCIAKKH()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0003: Stack underflow*// /*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Read out of bounds.*/;
	}

	private void PEJAJKOFOFP()
	{
		for (int i = 0; i < MNNKGDGJLNO.Count; i++)
		{
			MNNKGDGJLNO.get_Item(i)?.Invoke();
		}
	}

	internal void JDDLCCBHGPB()
	{
		if (IOMNFLBHFDN && !EOFDEJDGBAG && !(IIOABMACGMK == null) && IIOABMACGMK.gameObject.activeInHierarchy)
		{
			Vector3 lossyScale = IIOABMACGMK.lossyScale;
			if (lossyScale.x != 0f && lossyScale.y != 0f)
			{
				Canvas.ForceUpdateCanvases();
				JFOPFAHCENP(CLEGGOCEKEE: false);
				IOMNFLBHFDN = false;
				OMMBCAFMEAI = false;
				OHGDGBBFCBD();
				LLMGILIDDAB();
			}
		}
	}

	private void FNDGIHEJDON()
	{
		FMBIKJPHCMI CS_0024_003C_003E8__locals9 = new FMBIKJPHCMI();
		CS_0024_003C_003E8__locals9._003C_003E4__this = this;
		ScrollListChild scrollListChild = EBPOFLJGDIC.GMBACJEEACH<ScrollListChild>("mScrollListChild_LoadTip");
		DIFNFLKDBLB = new GMCEFOHOHIM(scrollListChild.GHHMGPGKEBD());
		DIFNFLKDBLB.AGHHMENBCAK(IDJOLHPECMD: false);
		MHCKECCEIAH.DCCGIKDBLPO(ONLMEOIANAL).onClick = (GameObject _) =>
		{
			CS_0024_003C_003E8__locals9._003C_003E4__this.EIKPHIILGHD();
		};
		CS_0024_003C_003E8__locals9.animator = MIJKNMOOOLA.GetComponent<Animator>();
		if (!(CS_0024_003C_003E8__locals9.animator != null))
		{
			return;
		}
		CS_0024_003C_003E8__locals9.animator.keepAnimatorControllerStateOnDisable = true;
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(2, (object o) =>
		{
			if (!CS_0024_003C_003E8__locals9._003C_003E4__this.IOBHEDHELIB && CS_0024_003C_003E8__locals9.animator != null)
			{
				CS_0024_003C_003E8__locals9.animator.SetBool(DKLDMOIJKBG, CS_0024_003C_003E8__locals9._003C_003E4__this.FDIIEIFKBLE);
			}
		});
	}

	private void GCOJHFFFLHJ(long JNKBNOEMECF, Action<bool> GGCLJEADALM, Action HCCFHBCHIKG)
	{
		if (JNKBNOEMECF > 0 && GGCLJEADALM != null)
		{
			JCIFKFAGPII.set_Item(JNKBNOEMECF, GGCLJEADALM);
			AKGOEHEAHIC(HCCFHBCHIKG);
		}
	}

	private NKFNJHMAFCE CLEHGJDBOBG(IOKBEPFEKPN JPJGJLAFKGL)
	{
		HIHIFAFGBPG oONJKBLOEIO = JPJGJLAFKGL.OONJKBLOEIO;
		oONJKBLOEIO.JFDBEBMJNEE = JPJGJLAFKGL.DMPHBCMIKDG;
		NKFNJHMAFCE nKFNJHMAFCE = new NKFNJHMAFCE(new EEMEEGIEHAE(oONJKBLOEIO));
		nKFNJHMAFCE.DDCBOGKMFCA((uint)oONJKBLOEIO.LLHOLOLDGHL);
		nKFNJHMAFCE.KCGOKMCECIM((uint)oONJKBLOEIO.JJDBINEHHEK);
		nKFNJHMAFCE.MKBEJILNLBO(EECEEHJEBJL.Scope, JPJGJLAFKGL.GGJMGDNHFGC);
		nKFNJHMAFCE.MKBEJILNLBO(EECEEHJEBJL.Magazine, JPJGJLAFKGL.IGIHFMLNDGM);
		nKFNJHMAFCE.MKBEJILNLBO(EECEEHJEBJL.Muzzle, JPJGJLAFKGL.MLJADCEOKJB);
		nKFNJHMAFCE.MKBEJILNLBO(EECEEHJEBJL.Stock, JPJGJLAFKGL.FIKPIBNOABE);
		nKFNJHMAFCE.AMGPLAGDMFG(JPJGJLAFKGL.IJGIEEEELKA);
		return nKFNJHMAFCE;
	}

	[IteratorStateMachine(typeof(LLCGGAEECDE))]
	private IEnumerable<object> LNHFDEMDJDC(Action<long> NPAAKADGJPE, Func<AIKPJLGPDMI, string> NOJAHLPAGPH, bool ONCHHGICJAE = true)
	{
		//yield-return decompiler failed: Could not find currentField
		return new LLCGGAEECDE(-2)
		{
			_003C_003E4__this = this,
			_003C_003E3__onItemClick = NPAAKADGJPE,
			_003C_003E3__getDoubleClickHint = NOJAHLPAGPH,
			_003C_003E3__isPc = ONCHHGICJAE
		};
	}

	private void CJGHGJGLCCA(CALLGFMODLG CHGGFNEIDLG, Transform OPAMKIIHLCD, IOKBEPFEKPN JPJGJLAFKGL, Action<long> NPAAKADGJPE)
	{
		LKLFJBNNOOL CS_0024_003C_003E8__locals11 = new LKLFJBNNOOL();
		CS_0024_003C_003E8__locals11.onItemClick = NPAAKADGJPE;
		CS_0024_003C_003E8__locals11.slotData = JPJGJLAFKGL;
		CHGGFNEIDLG.EACPHHMNBPF(IADFNCNJIAC);
		OPAMKIIHLCD.gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
		JEAOJBGNBCC(CS_0024_003C_003E8__locals11.slotData?.DMPHBCMIKDG ?? (-1), CHGGFNEIDLG);
		JODEEAICPNO(CS_0024_003C_003E8__locals11.slotData?.DMPHBCMIKDG ?? (-1), CHGGFNEIDLG);
		if (CS_0024_003C_003E8__locals11.slotData == null)
		{
			CHGGFNEIDLG.CNKLBGJDCPN();
			return;
		}
		CHGGFNEIDLG.HGPHAOJIIHC(CLEHGJDBOBG(CS_0024_003C_003E8__locals11.slotData), CS_0024_003C_003E8__locals11.slotData, () =>
		{
			CS_0024_003C_003E8__locals11.onItemClick?.Invoke(CS_0024_003C_003E8__locals11.slotData.OONJKBLOEIO.FJLPDJOIEAI);
		});
		Func<EKOFJMJNECE, bool> iFNENENLBFL = ((BPKIHJBDBLK != null) ? new Func<EKOFJMJNECE, bool>(BPKIHJBDBLK.GFBEEHOFBJP) : null);
		CHGGFNEIDLG.DCIALPAMCIM(iFNENENLBFL);
		AKGOEHEAHIC(CHGGFNEIDLG.MHEEICBDOEE);
		KMHKJBGHCLM(CS_0024_003C_003E8__locals11.slotData.DMPHBCMIKDG, CS_0024_003C_003E8__locals11.slotData.OONJKBLOEIO.FJLPDJOIEAI);
	}

	private void CFJHOLLCAJI(int BGDOLMNJGOA, LCBANOFJPJE KMGKMBGJOCK)
	{
		if (GDPDFIOMCHD.PPEJKHKCMMF(BGDOLMNJGOA, out var IIAFALNHEHI) && NFJCEFIOPNO == OANGPOCOPMD.Plugins)
		{
			IIAFALNHEHI?.KIACPOMGFDI();
		}
	}

	private void JFOPFAHCENP(bool CLEGGOCEKEE = true)
	{
		ScrollRect scrollRect = IAENNAKIAAM();
		if (scrollRect == null || scrollRect.content == null || GameRoot.Instance.AdapterPlatform != JNPNBDMGFKB.JEJPLLIPMBJ.PC)
		{
			return;
		}
		RectTransform rectTransform = ((scrollRect.viewport != null) ? scrollRect.viewport : (scrollRect.transform as RectTransform));
		if (!(rectTransform == null))
		{
			if (CLEGGOCEKEE)
			{
				Canvas.ForceUpdateCanvases();
			}
			if (scrollRect.content.rect.height > rectTransform.rect.height + 1f)
			{
				scrollRect.vertical = true;
				return;
			}
			scrollRect.StopMovement();
			scrollRect.vertical = false;
			scrollRect.verticalNormalizedPosition = 1f;
		}
	}

	[IteratorStateMachine(typeof(NPBPEODFNNE))]
	private IEnumerable<object> FNAGOHBBCNK(Action<long> NPAAKADGJPE, Func<AIKPJLGPDMI, string> NOJAHLPAGPH)
	{
		//yield-return decompiler failed: Could not find currentField
		return new NPBPEODFNNE(-2)
		{
			_003C_003E4__this = this,
			_003C_003E3__onItemClick = NPAAKADGJPE,
			_003C_003E3__getDoubleClickHint = NOJAHLPAGPH
		};
	}

	private void NDNDKJEGKHG(bool IDJOLHPECMD)
	{
		FPIPDNDFAMG CS_0024_003C_003E8__locals4 = new FPIPDNDFAMG();
		CS_0024_003C_003E8__locals4._003C_003E4__this = this;
		CS_0024_003C_003E8__locals4.show = IDJOLHPECMD;
		GDPDFIOMCHD.JGBOKIKKINM((int index, CALLGFMODLG weaponView) =>
		{
			RectTransform rectTransform = CS_0024_003C_003E8__locals4._003C_003E4__this.GDPDFIOMCHD.HKOLEDHACAG(index);
			if (rectTransform != null)
			{
				OOJHJOOEOGN.DEJGIFDFBOM(rectTransform, CS_0024_003C_003E8__locals4.show, JIKPIJPINNL: false, OKOFJJMGFKA: true);
			}
		});
	}

	public RectTransform KCPLLGHGLJI(int MFKPKHGPOCK)
	{
		if (!GDPDFIOMCHD.MGHPKFMKKHJ(MFKPKHGPOCK, out var LDOGLMFLAAN))
		{
			return null;
		}
		return LDOGLMFLAAN;
	}

	public DIEHIGIJJBF(Transform IIHMKDNGOAA, JJDOKEJBKHO NENGOOHEDMN = null)
	{
		HJJIIMDCFLE = new global::EFNCAHNIPPE<int>(() => FNKNLBNHOAO.HGOOFJBILMJ.DoubleClickInterval);
		CABFAEFNFJI(IIHMKDNGOAA);
		CIODBFHACPH();
		BPKIHJBDBLK = NENGOOHEDMN;
		MIGMCJDEHHH();
		FNDGIHEJDON();
		BJFLLOOKIBP();
		HFHCPLDMENM();
		DGKMAOBCIHO();
		AFDDNIDNAIM();
		JDPJBAMFMCN();
		BHFJEOOGDDK.PEMFMLEEJDL.BKLNOBHICGJ(MEFHCFNLNOG);
		BHFJEOOGDDK.BFBIGBECFIO.BKLNOBHICGJ(GGCCOKLBNIN);
		BHFJEOOGDDK.GAANNDBMILB.BKLNOBHICGJ(ALKBFEFPAMP);
		BHFJEOOGDDK.PEMFMLEEJDL.BKLNOBHICGJ(MKDJFBHKKOP);
		JFABFEJBJPE();
		CHCPPCHNGPN();
		CABPHAOMNBD();
		BPKIHJBDBLK.FMBBAMHDODP().KJKHOEOBEPE(!JBBAMPCPHMC);
	}

	public RectTransform OJEDKJFGPBB(int MFKPKHGPOCK)
	{
		if (!GDPDFIOMCHD.LNJNDMDFPCM(MFKPKHGPOCK, out var LDOGLMFLAAN))
		{
			return null;
		}
		return LDOGLMFLAAN;
	}

	private void JKCHKFEBJPI(IFKGKJIPCAB ODMHDILCKCJ, int MFKPKHGPOCK)
	{
		if (GDPDFIOMCHD.MFCFFKDFFIG(MFKPKHGPOCK, out var IIAFALNHEHI) && GDPDFIOMCHD.LNJNDMDFPCM(MFKPKHGPOCK, out var LDOGLMFLAAN) && MFKPKHGPOCK < ODMHDILCKCJ.EDCLJKGNOLE.Count)
		{
			if (CGMBOFCGAED != null)
			{
				GNALEJKIMIG(MFKPKHGPOCK, IIAFALNHEHI);
			}
			else
			{
				JCKCCAPBFHE(IFMPPNOEGIK.Backpack, MFKPKHGPOCK);
			}
			IJALCIOEEKG(IIAFALNHEHI, LDOGLMFLAAN, ODMHDILCKCJ.EDCLJKGNOLE.get_Item(MFKPKHGPOCK), FNPHJJHKION, MFKPKHGPOCK, -1, DHKEFJCBLCK);
			MMBGDLHELBE(MFKPKHGPOCK, IIAFALNHEHI);
			GLKKPPJKAHL++;
		}
	}

	private void NOGOLBBGJND(AEMMAGNNCEO NAALIKDNMLM, RectTransform KFDHPCJLIPL, ref float PONGMDBBGNG, ref AEMMAGNNCEO MLHDGCBAHBM)
	{
		RectTransform rectTransform = PHJICCOOLGM(NAALIKDNMLM);
		if (rectTransform == null || !rectTransform.gameObject.activeInHierarchy || !DBIOHAALDKH.ContainsKey(NAALIKDNMLM))
		{
			return;
		}
		Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(KFDHPCJLIPL, rectTransform);
		float y = KFDHPCJLIPL.rect.center.y;
		if (!(y < bounds.min.y) && !(y > bounds.max.y))
		{
			float num = Mathf.Abs(bounds.size.x * bounds.size.y);
			if (!(num >= PONGMDBBGNG))
			{
				PONGMDBBGNG = num;
				MLHDGCBAHBM = NAALIKDNMLM;
			}
		}
	}

	private void BOMPJAINGKB()
	{
		EFCOCGGDIFI eFCOCGGDIFI = JCFBEKBMEJI.AFHDFIAFOOI;
		if (eFCOCGGDIFI != null && FKOPFNOPAEG == null)
		{
			FKOPFNOPAEG = CGCDGANIMNB();
			KNHCMCAMBKF.Clear();
			FHMNKJDHNOF = false;
			OEHHLFNMPHF = false;
			if (!eFCOCGGDIFI.ABLNCMAMDPL((PJDONNPMDHF MOBLHFOFOGI) =>
			{
				if (MOBLHFOFOGI.MKFKIGOPDGB != NDMOAIAPAIC.SyncApplied)
				{
					if (MOBLHFOFOGI.KOLKCOJPDDG)
					{
						FKDKNLEHBHM();
					}
				}
				else
				{
					FHMNKJDHNOF = true;
					OEHHLFNMPHF = true;
					HLCKGNLLANM();
				}
			}))
			{
				FKDKNLEHBHM();
			}
		}
	}

	private void EGBPNADFKGC(int ALOLNEOAJHD, int PIBCNGAJDDH, BOIMMELAFPE IIAFALNHEHI)
	{
		IIAFALNHEHI?.FDCFJGFDDIL(FDIIEIFKBLE);
		if (ALOLNEOAJHD >= 0 && IIAFALNHEHI != null)
		{
			GDPDFIOMCHD.KAKCDKFGJHE(ALOLNEOAJHD, IIAFALNHEHI.IIOABMACGMK as RectTransform, IIAFALNHEHI.JPCDKDEOKMG.AFFJPPPMDLD, IIAFALNHEHI);
		}
		if (PIBCNGAJDDH >= 0 && IIAFALNHEHI != null)
		{
			GDPDFIOMCHD.MFIJKPABAKO(PIBCNGAJDDH, IIAFALNHEHI.IIOABMACGMK as RectTransform, IIAFALNHEHI);
		}
	}

	public bool JBKKLNNALGK(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out int MFKPKHGPOCK)
	{
		return GDPDFIOMCHD.JBKKLNNALGK(HOCCILHDMBC, PKONBMECNDM, out MFKPKHGPOCK);
	}

	private void ALKBFEFPAMP(IFMPPNOEGIK CHKEMPKIOCP, int NAPOICNDPCB, MEIPFEEBMBE FIAHIOAONHF)
	{
		if (CHKEMPKIOCP == IFMPPNOEGIK.Backpack)
		{
			MKDJFBHKKOP();
		}
	}

	private void IADFNCNJIAC()
	{
		GDPDFIOMCHD.BGNONMLCNDK((int _, BOIMMELAFPE itemView) =>
		{
			itemView?.LLMCDPLNNEI();
		});
	}

	private void DDFIKNBNFFL()
	{
		if (OMMBCAFMEAI)
		{
			OMMBCAFMEAI = false;
			ScrollRect scrollRect = IAENNAKIAAM();
			if (!(scrollRect == null) && !(scrollRect.content == null))
			{
				Vector2 anchoredPosition = scrollRect.content.anchoredPosition;
				anchoredPosition.y = LBLEMMJKAHO;
				scrollRect.content.anchoredPosition = anchoredPosition;
				scrollRect.verticalNormalizedPosition = Mathf.Clamp01(scrollRect.verticalNormalizedPosition);
			}
		}
	}

	internal RectTransform OBLOAPLPLBD(int MFKPKHGPOCK)
	{
		if (!GDPDFIOMCHD.PPEJKHKCMMF(MFKPKHGPOCK, out var IIAFALNHEHI))
		{
			return null;
		}
		return IIAFALNHEHI.MLLMKILPMKC();
	}

	private void DGKMAOBCIHO()
	{
		MIJKNMOOOLA?.ABKMCKCGHPF(NOLIHMNAFPM);
	}

	internal void CAFPBEEJOHE()
	{
		if (!IOBHEDHELIB && IIOABMACGMK.gameObject.activeInHierarchy && !(ILNCAOBOMMN == null))
		{
			EFCOCGGDIFI eFCOCGGDIFI = JCFBEKBMEJI.AFHDFIAFOOI;
			if (eFCOCGGDIFI != null && eFCOCGGDIFI.MHAPFACFKMH(MFHLCMLBPDC))
			{
				JAMLCELDGNG.Clear();
				JAMLCELDGNG.AddRange(MFHLCMLBPDC.Keys);
				HMIIGHLIDID(eFCOCGGDIFI.LBFMANLHOPN());
			}
		}
	}

	private void GAANNDBMILB(IFMPPNOEGIK NAPOICNDPCB, int FIAHIOAONHF, MEIPFEEBMBE HGNKJFPNAJG)
	{
		if (FKOPFNOPAEG != null)
		{
			OEHHLFNMPHF = true;
			HLCKGNLLANM();
		}
		if (JCFBEKBMEJI.AFHDFIAFOOI != null)
		{
			JDPJBAMFMCN();
			AFDDNIDNAIM();
		}
		EALFHFOEMEB();
	}

	internal void ONKKLLMGLGA()
	{
		GEEBJNFMCFA?.SetBool(DKLDMOIJKBG, NFJCEFIOPNO == OANGPOCOPMD.Plugins);
		JMBLAGOCDFF.KJKHOEOBEPE(JLDANEKNAAH: true);
		GDPDFIOMCHD.JGBOKIKKINM((int NAPOICNDPCB, CALLGFMODLG IIAFALNHEHI) =>
		{
			IIAFALNHEHI?.LDGMHEHILEM(NFJCEFIOPNO);
			if (NFJCEFIOPNO == OANGPOCOPMD.Plugins)
			{
				IIAFALNHEHI?.DKMCGKDGOOG(EAJPAIFJPBK);
			}
		});
	}

	public RectTransform MOEGJBHIMMG(int MFKPKHGPOCK)
	{
		if (!GDPDFIOMCHD.ANGFKLMLJFN(MFKPKHGPOCK, out var LDOGLMFLAAN))
		{
			return null;
		}
		return LDOGLMFLAAN;
	}

	public bool ILOBBLFCHLC(float MAFGBGEHLBJ, float ILCNIJGKBGA)
	{
		ScrollRect scrollRect = IAENNAKIAAM();
		if (!GOHBMINLOHP())
		{
			return false;
		}
		float num = NCEEKHKAMOD.BNKKMLIHEDO(scrollRect, ILCNIJGKBGA);
		float num2 = Mathf.Clamp01(scrollRect.verticalNormalizedPosition + MAFGBGEHLBJ * num);
		if (Mathf.Approximately(num2, scrollRect.verticalNormalizedPosition))
		{
			DIDPOCALJDD();
			return false;
		}
		LABDFLABEPB.parent.KJKHOEOBEPE(MAFGBGEHLBJ > 0f && num2 < 1f);
		LABDFLABEPB.KJKHOEOBEPE(MAFGBGEHLBJ > 0f && num2 < 1f);
		OEGAFCMJAFE.parent.KJKHOEOBEPE(MAFGBGEHLBJ < 0f && num2 > 0f);
		OEGAFCMJAFE.KJKHOEOBEPE(MAFGBGEHLBJ < 0f && num2 > 0f);
		scrollRect.StopMovement();
		scrollRect.verticalNormalizedPosition = num2;
		NCMJKAKEEPL();
		GOHBMINLOHP();
		return true;
	}

	private static bool GOIIFCGMELG(ScrollRect DGDEAALIDFK)
	{
		if (DGDEAALIDFK == null)
		{
			return false;
		}
		if (!DGDEAALIDFK.vertical || DGDEAALIDFK.content == null)
		{
			return true;
		}
		RectTransform rectTransform = ((DGDEAALIDFK.viewport != null) ? DGDEAALIDFK.viewport : (DGDEAALIDFK.transform as RectTransform));
		if (rectTransform != null && DGDEAALIDFK.content.rect.height <= rectTransform.rect.height)
		{
			return true;
		}
		return DGDEAALIDFK.verticalNormalizedPosition >= 0.999f;
	}

	private void ICMCBIFLDLA(int DHGKLLDBDEA, RectTransform LDOGLMFLAAN)
	{
		if (DHGKLLDBDEA >= 0 && !(LDOGLMFLAAN == null))
		{
			GDPDFIOMCHD.ICMCBIFLDLA(DHGKLLDBDEA, LDOGLMFLAAN);
		}
	}

	private void OAJBCNAACJP()
	{
		if (AMLEBFKHOGE == null)
		{
			return;
		}
		RepeatedField<uint> collection = LKPKEOCIFAI.PBKDJDIEMAG.AMOMIJAJODK;
		IReadOnlyDictionary<uint, int> readOnlyDictionary = JCFBEKBMEJI.AFHDFIAFOOI?.LBFMANLHOPN();
		KNKHDEKJMHH.Clear();
		if (readOnlyDictionary != null)
		{
			KNKHDEKJMHH.AddRange(collection);
			KNKHDEKJMHH.Sort();
		}
		for (int i = 0; i < KNKHDEKJMHH.Count; i++)
		{
			uint num = KNKHDEKJMHH.get_Item(i);
			if (readOnlyDictionary != null)
			{
				readOnlyDictionary.TryGetValue(num, out var value);
				IKNKKCOGAJH[i].IADCEMBKBHK(value.ToString(CultureInfo.InvariantCulture));
			}
			else
			{
				IKNKKCOGAJH[i].IADCEMBKBHK(0.ToString());
			}
			DFOMPDGIJBO[i].NOKAKOLECDM(APCFNMEIDEM.NKNPPPJIJLH(num));
		}
	}

	private void LFOLAHAOLLG(AEMMAGNNCEO NAALIKDNMLM, RectTransform AJCPPGBMDJO)
	{
		if (NAALIKDNMLM != AEMMAGNNCEO.None && !(AJCPPGBMDJO == null))
		{
			AOOBPJCOKNJ.set_Item(NAALIKDNMLM, AJCPPGBMDJO);
		}
	}

	[CompilerGenerated]
	private void HFMLAFJBHNG()
	{
		GLKKPPJKAHL++;
	}

	public void CPCLEJNLKOE(AEMMAGNNCEO NAALIKDNMLM, int MFKPKHGPOCK, MEIPFEEBMBE ABPIIJDOEPO = MEIPFEEBMBE.None)
	{
		if (JBBAMPCPHMC && (NAALIKDNMLM == AEMMAGNNCEO.Weapon || NAALIKDNMLM == AEMMAGNNCEO.Equipment))
		{
			return;
		}
		if (AJHFEHONPLM.PLAMJBKKFGJ || (NAALIKDNMLM == AEMMAGNNCEO.MainBag && BAAMNDBMMDG.PLAMJBKKFGJ))
		{
			GBCIHFANPOF(NAALIKDNMLM, MFKPKHGPOCK, ABPIIJDOEPO);
			return;
		}
		if (NAALIKDNMLM == AEMMAGNNCEO.MainBag && MFKPKHGPOCK >= 0 && CGMBOFCGAED != null)
		{
			CGMBOFCGAED.HBCPCMCHKAA(MFKPKHGPOCK);
			return;
		}
		RectTransform rectTransform = DBHGCABOIJK(NAALIKDNMLM, MFKPKHGPOCK);
		if (!(rectTransform == null))
		{
			PJMDDNGHKFH(rectTransform);
		}
	}

	private void KELIEDPLDCG()
	{
		bool flag = !AELNFFINKIM.gameObject.activeSelf;
		if (flag)
		{
			OAJBCNAACJP();
		}
		AELNFFINKIM.KJKHOEOBEPE(flag);
	}

	public bool IIDCPPPKBMP(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out EKOFJMJNECE IEELGIJIDAL)
	{
		return GDPDFIOMCHD.IIDCPPPKBMP(HOCCILHDMBC, PKONBMECNDM, out IEELGIJIDAL);
	}

	private void MFIJKPABAKO(int PIBCNGAJDDH, RectTransform LDOGLMFLAAN)
	{
		if (PIBCNGAJDDH >= 0 && !(LDOGLMFLAAN == null))
		{
			GDPDFIOMCHD.MFIJKPABAKO(PIBCNGAJDDH, LDOGLMFLAAN);
		}
	}

	public BOIMMELAFPE NFMAEKGOEBD(int JHEDMNCMIJJ)
	{
		if (KJNGMJGILHH == null)
		{
			return null;
		}
		return GDPDFIOMCHD.NFMAEKGOEBD(JHEDMNCMIJJ);
	}

	public void FFJAJPKCFAC()
	{
		GDPDFIOMCHD.FIOBNLFBPJE((int _, BOIMMELAFPE itemView) =>
		{
			itemView?.BPPEIBCAAJH();
		});
		GDPDFIOMCHD.BGNONMLCNDK((int _, BOIMMELAFPE itemView) =>
		{
			itemView?.BPPEIBCAAJH();
		});
		GDPDFIOMCHD.HLOOGFCAHPA((int _, BOIMMELAFPE itemView) =>
		{
			itemView?.BPPEIBCAAJH();
		});
		GDPDFIOMCHD.JGBOKIKKINM((int _, CALLGFMODLG itemView) =>
		{
			itemView?.FFJAJPKCFAC();
		});
		int num = GDPDFIOMCHD.BKNHLMNJNBH();
		for (int num2 = 0; num2 < num; num2++)
		{
			GDPDFIOMCHD.NFMAEKGOEBD(num2)?.BPPEIBCAAJH();
		}
	}

	private void OMBIEJMKOHB(LoopGridViewItem OIAPNLFMIFI)
	{
		Action action = HCEDJINPMPM.get_Item(OIAPNLFMIFI).MHEEICBDOEE;
		MNNKGDGJLNO.Remove(action);
		LJICPCEPLCI.Remove(action);
		action();
	}

	public void DLEHFIMONOH(int MFKPKHGPOCK, bool PAMLOCKKBED)
	{
		if (GDPDFIOMCHD.MFCFFKDFFIG(MFKPKHGPOCK, out var IIAFALNHEHI))
		{
			IIAFALNHEHI?.MLPMPGNHFFC(PAMLOCKKBED);
		}
	}

	private RectTransform DBHGCABOIJK(AEMMAGNNCEO NAALIKDNMLM, int MFKPKHGPOCK)
	{
		switch (NAALIKDNMLM)
		{
		case AEMMAGNNCEO.Weapon:
			if (MFKPKHGPOCK < 0)
			{
				return PHJICCOOLGM(AEMMAGNNCEO.Weapon);
			}
			return KCPLLGHGLJI(MFKPKHGPOCK);
		case AEMMAGNNCEO.Equipment:
			if (MFKPKHGPOCK < 0)
			{
				return PHJICCOOLGM(AEMMAGNNCEO.Equipment);
			}
			return MOEGJBHIMMG(MFKPKHGPOCK);
		case AEMMAGNNCEO.SafeBox:
			if (MFKPKHGPOCK < 0)
			{
				return PHJICCOOLGM(AEMMAGNNCEO.SafeBox);
			}
			return JOFJBLCEMAO(MFKPKHGPOCK);
		case AEMMAGNNCEO.MainBag:
			if (MFKPKHGPOCK < 0)
			{
				return PHJICCOOLGM(AEMMAGNNCEO.MainBag);
			}
			return OJEDKJFGPBB(MFKPKHGPOCK);
		default:
			return null;
		}
	}

	public bool EDHNDKKDMFN(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out int MFKPKHGPOCK)
	{
		NCMJKAKEEPL();
		MFKPKHGPOCK = -1;
		if (PBFGNJDMFOF(HOCCILHDMBC, PKONBMECNDM))
		{
			return GDPDFIOMCHD.EDHNDKKDMFN(HOCCILHDMBC, PKONBMECNDM, out MFKPKHGPOCK);
		}
		return false;
	}

	private bool KGBIAPOADKI(RectTransform KFDHPCJLIPL, bool HLLOAHAOEPA, out AEMMAGNNCEO NAALIKDNMLM)
	{
		NAALIKDNMLM = AEMMAGNNCEO.None;
		float JLMEDJIJEHE = 0f;
		LFEJBHJLINJ(AEMMAGNNCEO.Weapon, KFDHPCJLIPL, HLLOAHAOEPA, ref JLMEDJIJEHE, ref NAALIKDNMLM);
		LFEJBHJLINJ(AEMMAGNNCEO.Equipment, KFDHPCJLIPL, HLLOAHAOEPA, ref JLMEDJIJEHE, ref NAALIKDNMLM);
		LFEJBHJLINJ(AEMMAGNNCEO.SafeBox, KFDHPCJLIPL, HLLOAHAOEPA, ref JLMEDJIJEHE, ref NAALIKDNMLM);
		LFEJBHJLINJ(AEMMAGNNCEO.MainBag, KFDHPCJLIPL, HLLOAHAOEPA, ref JLMEDJIJEHE, ref NAALIKDNMLM);
		return NAALIKDNMLM != AEMMAGNNCEO.None;
	}

	internal bool LLCCPDILOPN(int BGDOLMNJGOA, Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out MEIPFEEBMBE KMGKMBGJOCK)
	{
		KMGKMBGJOCK = MEIPFEEBMBE.None;
		if (NFJCEFIOPNO != OANGPOCOPMD.Parts || !GDPDFIOMCHD.PPEJKHKCMMF(BGDOLMNJGOA, out var IIAFALNHEHI) || IIAFALNHEHI == null)
		{
			return false;
		}
		for (int i = 0; i < 4; i++)
		{
			if (IGINMIAALNL(IIAFALNHEHI.EMEDGKLFNMC(i), HOCCILHDMBC, PKONBMECNDM))
			{
				return PABELFHAFMA.CJLECFGGPBF(i, out KMGKMBGJOCK);
			}
		}
		return false;
	}

	private void CABPHAOMNBD()
	{
		Button button = FHEGDDCIBHL;
		if (button != null)
		{
			button.KJKHOEOBEPE(JLDANEKNAAH: true);
			button.ABKMCKCGHPF(BOMPJAINGKB);
		}
	}

	private void JDPJBAMFMCN()
	{
		if (DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK?.AGKLHECLKBL?.MFIOGNJJLCB != null)
		{
			EFCOCGGDIFI eFCOCGGDIFI = JCFBEKBMEJI.AFHDFIAFOOI;
			if (eFCOCGGDIFI != null)
			{
				float num = eFCOCGGDIFI.FDCDBJIEFIC();
				float num2 = eFCOCGGDIFI.KIGKBFACHDD();
				KDGEDELEBBG kDGEDELEBBG = HOJPBNKMMHA.HEOEBJJNEKH((num2 > 0f) ? (num / num2) : 0f);
				KEPHFHDLNDA.text = $"<color=#{kDGEDELEBBG.DEEOIDMIMBD}>{num:F1}</color>/{num2:F1}";
				Color color = BJELBPNBMGF.JPDCCPKBBJJ(kDGEDELEBBG.DEEOIDMIMBD);
				AHEELECDBEJ.color = color;
				DIFNFLKDBLB?.IPPHGLHMOEI();
			}
		}
	}

	[CompilerGenerated]
	private void GIGKAGBMOPE(GameObject NAPOICNDPCB)
	{
		KELIEDPLDCG();
	}

	public void NGMOEKLEGFA(IFKGKJIPCAB ODMHDILCKCJ, IFMPPNOEGIK CHKEMPKIOCP, int MFKPKHGPOCK, MEIPFEEBMBE ABPIIJDOEPO = MEIPFEEBMBE.None)
	{
		if (ODMHDILCKCJ == null || MFKPKHGPOCK < 0)
		{
			return;
		}
		if (EOFDEJDGBAG && !HILBGFIANPN(ODMHDILCKCJ))
		{
			PPNMHNBGABP(ODMHDILCKCJ, FNPHJJHKION, DHKEFJCBLCK);
			return;
		}
		DFDFAAGGJOK = ODMHDILCKCJ;
		switch (CHKEMPKIOCP)
		{
		case IFMPPNOEGIK.Weapon:
			GCLFICBKEOK(ODMHDILCKCJ, MFKPKHGPOCK, ABPIIJDOEPO);
			break;
		case IFMPPNOEGIK.Equipment:
			CFJGHNHOALL(ODMHDILCKCJ, MFKPKHGPOCK);
			break;
		case IFMPPNOEGIK.SafeBox:
			HPACHEDPOAA(ODMHDILCKCJ, MFKPKHGPOCK);
			break;
		case IFMPPNOEGIK.Backpack:
			JKCHKFEBJPI(ODMHDILCKCJ, MFKPKHGPOCK);
			break;
		}
	}

	private void MGEGPKNCMED(bool IDJOLHPECMD)
	{
		NDNDKJEGKHG(IDJOLHPECMD);
		POLKNHHHACB(AEMMAGNNCEO.Equipment, IDJOLHPECMD);
		POLKNHHHACB(AEMMAGNNCEO.SafeBox, IDJOLHPECMD);
		POLKNHHHACB(AEMMAGNNCEO.QuickBar, IDJOLHPECMD);
		(BPKIHJBDBLK as ADJIAMLDHGO).BCLKHLEAGAM(IDJOLHPECMD);
	}

	private void HONNNFMMIED()
	{
		OMMBCAFMEAI = false;
		ScrollRect scrollRect = IAENNAKIAAM();
		if (!(scrollRect == null) && !(scrollRect.content == null))
		{
			LBLEMMJKAHO = scrollRect.content.anchoredPosition.y;
			OMMBCAFMEAI = true;
		}
	}

	private bool KABICINOLAM()
	{
		if (!IOBHEDHELIB)
		{
			return IIOABMACGMK != null;
		}
		return false;
	}

	private void IJFBINLFPAK(ScrollRect DGDEAALIDFK, PointerEventData IKDKPBFGCLO)
	{
		if (!IJPEEECFKNA(DGDEAALIDFK))
		{
			LIEJHOEGLDJ = IKDKPBFGCLO.position.y;
		}
		else if (!GOIIFCGMELG(DGDEAALIDFK))
		{
			LIEJHOEGLDJ = IKDKPBFGCLO.position.y;
		}
		else if (LIEJHOEGLDJ - IKDKPBFGCLO.position.y < 0f)
		{
			LIEJHOEGLDJ = IKDKPBFGCLO.position.y;
		}
	}

	public bool HDEENPNIAEN(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out int MFKPKHGPOCK, out BOIMMELAFPE IIAFALNHEHI)
	{
		return GDPDFIOMCHD.HDEENPNIAEN(HOCCILHDMBC, PKONBMECNDM, out MFKPKHGPOCK, out IIAFALNHEHI);
	}

	public bool DBKMJNDHONM(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out int MFKPKHGPOCK)
	{
		NCMJKAKEEPL();
		MFKPKHGPOCK = -1;
		if (PBFGNJDMFOF(HOCCILHDMBC, PKONBMECNDM))
		{
			return GDPDFIOMCHD.DBKMJNDHONM(HOCCILHDMBC, PKONBMECNDM, out MFKPKHGPOCK);
		}
		return false;
	}

	private void CAFLCOKDJJJ()
	{
		foreach (object item in NONBCGJLANG())
		{
			_ = item;
		}
	}

	private void BNODMCPCKDL(AEMMAGNNCEO NAALIKDNMLM)
	{
		MFBCCJDPCDG(NAALIKDNMLM);
		OGCMIMMMCHI?.Invoke(NAALIKDNMLM);
		AKJEGMBDAFO(NAALIKDNMLM);
	}

	public bool LNFCHEPOCDE(Vector2 HOCCILHDMBC, Camera PKONBMECNDM)
	{
		return IGINMIAALNL((FCLALFBJHKO != null) ? (FCLALFBJHKO.transform as RectTransform) : null, HOCCILHDMBC, PKONBMECNDM);
	}

	public void MBIIKLEKIHE(List<KJHHMBMIIHC> LFOIKJJKIII)
	{
		if (NCLAMCMBLJJ == null)
		{
			return;
		}
		if (DBIOHAALDKH.Count == 0)
		{
			IMABLDCFPDE(null);
		}
		for (int i = 0; i < LFOIKJJKIII.Count; i++)
		{
			if (DBIOHAALDKH.TryGetValue(LFOIKJJKIII.get_Item(i).ENADOCEEBKN, out var value))
			{
				value.AGHHMENBCAK(IDJOLHPECMD: true);
				value.OCJHPGDFPFE(GFDABLKFBKG: false);
				value.GJAAJCJAKJJ(LFOIKJJKIII.get_Item(i).LPCOIPPACDF);
				value.LFCAADDDMCI(LFOIKJJKIII.get_Item(i).LPCOIPPACDF);
			}
		}
		NCLAMCMBLJJ.KJKHOEOBEPE(DKJJIPDKHBF);
		KPHLHKEAMME();
	}

	private void PJMDDNGHKFH(RectTransform PELLKEJMBKO)
	{
		NCGOPKDBLGJ.CGIOBPOKJAL((PELLKEJMBKO != null) ? PELLKEJMBKO.GetComponentInParent<ScrollRect>() : null, PELLKEJMBKO);
	}

	public void IJFMMIGCMCN(int GMMGMICFCFM, int HGBFLAPDKOG)
	{
	}

	private void ABCPCMJCKAL()
	{
		KAPMMLHCEPA((NFJCEFIOPNO == OANGPOCOPMD.Parts) ? OANGPOCOPMD.Plugins : OANGPOCOPMD.Parts);
	}

	internal void KAPMMLHCEPA(OANGPOCOPMD GDOKHMHOCKH)
	{
		NFJCEFIOPNO = GDOKHMHOCKH;
		ONKKLLMGLGA();
	}

	public POEKHHPIFHJ LDBAHJLPNHA(EKOFJMJNECE IEELGIJIDAL)
	{
		POEKHHPIFHJ result = POEKHHPIFHJ.GBAGCEGMLIF;
		switch (IEELGIJIDAL.ENADOCEEBKN)
		{
		case AEMMAGNNCEO.MainBag:
			result = FBOMBEONFEL(IEELGIJIDAL.DMPHBCMIKDG);
			break;
		case AEMMAGNNCEO.SafeBox:
			result = KCOBLPMDAFG(IEELGIJIDAL.DMPHBCMIKDG);
			break;
		case AEMMAGNNCEO.Equipment:
			result = EIMBMKDHGDE(IEELGIJIDAL.DMPHBCMIKDG);
			break;
		case AEMMAGNNCEO.Weapon:
			result = JFEHFFLGGAF(IEELGIJIDAL);
			break;
		}
		bool flag = GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC;
		if (!result.AFFJPPPMDLD && !flag)
		{
			result = POEKHHPIFHJ.AFJFBDFDAPO(OOBBIJGLKKI(IEELGIJIDAL.ENADOCEEBKN));
		}
		return result;
	}

	internal void JFABFEJBJPE()
	{
		PMNDGJJMIOH pMNDGJJMIOH = DMAIBPDOCDD.NCNAIGCOEIB?.GFNAAIIAOCK;
		global::OCKAAAOJGID<NOIBENINIII> oCKAAAOJGID = pMNDGJJMIOH?.JFCDJJLOEBD;
		if (PHCCKFOGLAB != oCKAAAOJGID)
		{
			PHCCKFOGLAB?.MODICEEOPPK(ENDBIAIPFAC);
			PHCCKFOGLAB = oCKAAAOJGID;
			PHCCKFOGLAB?.BKLNOBHICGJ(ENDBIAIPFAC);
		}
		global::CPFGEBAMIBM<uint, uint> cPFGEBAMIBM = pMNDGJJMIOH?.OOAMFGHCGLH?.BMHOHLKEOAF;
		if (HDAMBMANBBI != cPFGEBAMIBM)
		{
			HDAMBMANBBI?.MODICEEOPPK(EGMBAMLJNLP);
			HDAMBMANBBI = cPFGEBAMIBM;
			HDAMBMANBBI?.BKLNOBHICGJ(EGMBAMLJNLP);
		}
		PKNNCNIEHKD(pMNDGJJMIOH?.AGKLHECLKBL?.MFIOGNJJLCB);
	}

	private void KLNHFJGDOKM()
	{
		Canvas.ForceUpdateCanvases();
		CHCPPCHNGPN();
		DDFIKNBNFFL();
		JFOPFAHCENP();
		JDDLCCBHGPB();
		if (!IOMNFLBHFDN)
		{
			LLMGILIDDAB();
		}
		KPHLHKEAMME();
		EALFHFOEMEB();
		NCMJKAKEEPL(BLIBIKINDEL: true);
	}

	private bool IJPEEECFKNA(ScrollRect DGDEAALIDFK)
	{
		if (DGDEAALIDFK != null && DGDEAALIDFK == AGDIJAJCHCI && CLKGDOPPHGA && GameRoot.Instance.AdapterPlatform != JNPNBDMGFKB.JEJPLLIPMBJ.PC)
		{
			return Time.unscaledTime - CKHIBCPAJDD >= 0.75f;
		}
		return false;
	}

	[CompilerGenerated]
	private void ABLCENBMPPB(int NAPOICNDPCB, CALLGFMODLG IIAFALNHEHI)
	{
		IIAFALNHEHI?.FDCFJGFDDIL(FDIIEIFKBLE);
	}

	private void DFCJFDOIAPM(ScrollListChild KGNMBIOBCLO)
	{
		KGNMBIOBCLO?.PNIJEOPHBEE();
	}

	internal void NPDJBGDADBE()
	{
		GNOBKPMLIDC();
		OMMBCAFMEAI = false;
		IOMNFLBHFDN = true;
		JDDLCCBHGPB();
	}

	internal bool EDKMEKDLOFJ(Vector2 HOCCILHDMBC, Camera PKONBMECNDM, out EKOFJMJNECE IEELGIJIDAL)
	{
		IEELGIJIDAL = EKOFJMJNECE.GBAGCEGMLIF;
		if (NFJCEFIOPNO != OANGPOCOPMD.Plugins || !LINHKDCPMAD(HOCCILHDMBC, PKONBMECNDM, out var IEELGIJIDAL2))
		{
			return false;
		}
		IEELGIJIDAL = new EKOFJMJNECE
		{
			ENADOCEEBKN = AEMMAGNNCEO.WeaponPlugin,
			DMPHBCMIKDG = IEELGIJIDAL2.DMPHBCMIKDG,
			MKFFCONPOEJ = LCBANOFJPJE.None
		};
		return true;
	}

	public RectTransform DLFEICJBLEO()
	{
		CIODBFHACPH();
		return BBNLIFKGNCP;
	}

	private void KNDIEJIBMPE(ScrollListChild KGNMBIOBCLO)
	{
		Canvas.ForceUpdateCanvases();
		CGMBOFCGAED = new NPIGDAIBGEJ(KGNMBIOBCLO, BBNIOAHHPCD, CFIKHGOEMDD, NLJPJDNEFDF, OMBIEJMKOHB);
		CGMBOFCGAED.GOHLJIEEFKF = () =>
		{
			GLKKPPJKAHL++;
		};
		CGMBOFCGAED.BFIMKEGFBBE(DFDFAAGGJOK.EDCLJKGNOLE.Count);
		CGMBOFCGAED.COLDJCAAFOG(BLIBIKINDEL: true);
	}

	internal void DKMCGKDGOOG(Func<EKOFJMJNECE, bool> IFNENENLBFL)
	{
		JAOHMJAEJEE CS_0024_003C_003E8__locals3 = new JAOHMJAEJEE();
		CS_0024_003C_003E8__locals3.canEquip = IFNENENLBFL;
		EAJPAIFJPBK = CS_0024_003C_003E8__locals3.canEquip;
		if (NFJCEFIOPNO == OANGPOCOPMD.Plugins)
		{
			GDPDFIOMCHD.JGBOKIKKINM((int _, CALLGFMODLG itemView) =>
			{
				itemView?.DKMCGKDGOOG(CS_0024_003C_003E8__locals3.canEquip);
			});
		}
	}

	[CompilerGenerated]
	private void FAJINHEELPE(int NAPOICNDPCB, CALLGFMODLG IIAFALNHEHI)
	{
		IIAFALNHEHI?.LDGMHEHILEM(NFJCEFIOPNO);
		if (NFJCEFIOPNO == OANGPOCOPMD.Plugins)
		{
			IIAFALNHEHI?.DKMCGKDGOOG(EAJPAIFJPBK);
		}
	}

	[CompilerGenerated]
	private void JAMBLIKOPDN(int NAPOICNDPCB, BOIMMELAFPE IIAFALNHEHI)
	{
		IIAFALNHEHI?.FDCFJGFDDIL(FDIIEIFKBLE);
	}

	public bool BJFIHEFCHNB(IFKGKJIPCAB ODMHDILCKCJ)
	{
		if (ODMHDILCKCJ != null && FPLHKCGCFIG == ONJHGMOGOOA)
		{
			if (!EOFDEJDGBAG)
			{
				if (GDPDFIOMCHD.FDOOFANPGCM(ODMHDILCKCJ.FJHJBJLCIOC.Count, ODMHDILCKCJ.HJNCMEELAJD.Count, ODMHDILCKCJ.OGMLKCMLGDM.Count, ODMHDILCKCJ.EDCLJKGNOLE.Count, CGMBOFCGAED != null) && (CGMBOFCGAED == null || CGMBOFCGAED.PLOJGEPEHHL == ODMHDILCKCJ.EDCLJKGNOLE.Count))
				{
					return HAGEJMDAHEN();
				}
				return false;
			}
			return HILBGFIANPN(ODMHDILCKCJ);
		}
		return false;
	}

	private bool HILBGFIANPN(IFKGKJIPCAB AFCNNBHAJKO)
	{
		if (AFCNNBHAJKO != null && DFDFAAGGJOK != null && AFCNNBHAJKO.FJHJBJLCIOC.Count == DFDFAAGGJOK.FJHJBJLCIOC.Count && AFCNNBHAJKO.HJNCMEELAJD.Count == DFDFAAGGJOK.HJNCMEELAJD.Count && AFCNNBHAJKO.OGMLKCMLGDM.Count == DFDFAAGGJOK.OGMLKCMLGDM.Count)
		{
			return AFCNNBHAJKO.EDCLJKGNOLE.Count == DFDFAAGGJOK.EDCLJKGNOLE.Count;
		}
		return false;
	}

	private void GOFAKKBKCCF()
	{
		if (JKMKOFCOIKN != null)
		{
			JKMKOFCOIKN.BJDOOBMGAJD(this);
			JKMKOFCOIKN = null;
		}
		CLKGDOPPHGA = false;
	}

	private void IIGPKGLOHEN(ScrollRect DGDEAALIDFK, PointerEventData IKDKPBFGCLO)
	{
		JFIIDPIOOGH.KJKHOEOBEPE(JLDANEKNAAH: false);
		if (IJPEEECFKNA(DGDEAALIDFK) && GOIIFCGMELG(DGDEAALIDFK) && LIEJHOEGLDJ - IKDKPBFGCLO.position.y >= 80f)
		{
			CKHIBCPAJDD = Time.unscaledTime;
			BOMPJAINGKB();
		}
		CLKGDOPPHGA = false;
	}

	[CompilerGenerated]
	private void LBGCNLNAGON(int NAPOICNDPCB, BOIMMELAFPE IIAFALNHEHI)
	{
		IIAFALNHEHI?.FDCFJGFDDIL(FDIIEIFKBLE);
	}

	public RectTransform BEKIMFBOCOE(long JNKBNOEMECF)
	{
		if (CGMBOFCGAED != null && JNKBNOEMECF > 0 && DFDFAAGGJOK != null)
		{
			for (int i = 0; i < DFDFAAGGJOK.EDCLJKGNOLE.Count; i++)
			{
				if (DFDFAAGGJOK.EDCLJKGNOLE.get_Item(i).HLBEMDFFEFE.FJLPDJOIEAI == JNKBNOEMECF)
				{
					return CGMBOFCGAED.MCDNNIMBPLL(i);
				}
			}
		}
		return GDPDFIOMCHD.BEKIMFBOCOE(JNKBNOEMECF);
	}

	private RectTransform GAPLKCIACAJ(string IDCDGIOHPGO, RectTransform JPLJOEOEMIP, bool CEHPAIFMFEJ)
	{
		GameObject gameObject = new GameObject(IDCDGIOHPGO, typeof(RectTransform), typeof(CanvasGroup));
		gameObject.transform.SetParent(JPLJOEOEMIP, worldPositionStays: false);
		RectTransform component = gameObject.GetComponent<RectTransform>();
		component.anchorMin = (CEHPAIFMFEJ ? new Vector2(0f, 1f) : new Vector2(0f, 0f));
		component.anchorMax = (CEHPAIFMFEJ ? new Vector2(1f, 1f) : new Vector2(1f, 0f));
		component.pivot = (CEHPAIFMFEJ ? new Vector2(0.5f, 1f) : new Vector2(0.5f, 0f));
		HPDFFMJDJHN(component);
		component.anchoredPosition = Vector2.zero;
		CanvasGroup component2 = gameObject.GetComponent<CanvasGroup>();
		component2.blocksRaycasts = false;
		component2.interactable = false;
		return component;
	}

	private void GIHMJNDECFO(BOIMMELAFPE HFICFLBNNFB, HIHIFAFGBPG OEDJAIAEONJ, int MFKPKHGPOCK)
	{
		FAGJBDODNHB CS_0024_003C_003E8__locals15 = new FAGJBDODNHB();
		CS_0024_003C_003E8__locals15._003C_003E4__this = this;
		CS_0024_003C_003E8__locals15.useItem = HFICFLBNNFB;
		if (CS_0024_003C_003E8__locals15.useItem != null)
		{
			CS_0024_003C_003E8__locals15.displayItemData = OEDJAIAEONJ;
			if (CS_0024_003C_003E8__locals15.displayItemData.AFFJPPPMDLD)
			{
				CS_0024_003C_003E8__locals15.displayItemData.JFDBEBMJNEE = MFKPKHGPOCK;
			}
			Action gLJMANKBFFB = (CS_0024_003C_003E8__locals15.displayItemData.AFFJPPPMDLD ? ((Action)(() =>
			{
				CS_0024_003C_003E8__locals15._003C_003E4__this.AFMAMOKHDAP(CS_0024_003C_003E8__locals15.displayItemData, CS_0024_003C_003E8__locals15.useItem);
			})) : null);
			CS_0024_003C_003E8__locals15.useItem.FDCFJGFDDIL(FDIIEIFKBLE);
			CS_0024_003C_003E8__locals15.useItem.FKMGFPCGHDA(CS_0024_003C_003E8__locals15.displayItemData, gLJMANKBFFB, AEMMAGNNCEO.QuickBar, null, MFKPKHGPOCK);
			if (!CS_0024_003C_003E8__locals15.displayItemData.AFFJPPPMDLD)
			{
				HEBLKPDMGBE(CS_0024_003C_003E8__locals15.useItem, new EKOFJMJNECE
				{
					ENADOCEEBKN = AEMMAGNNCEO.QuickBar,
					DMPHBCMIKDG = MFKPKHGPOCK
				});
			}
		}
	}

	private POEKHHPIFHJ FBOMBEONFEL(int MFKPKHGPOCK)
	{
		return POEKHHPIFHJ.CKJLBPBMKCJ(GDPDFIOMCHD.OJGHCLAHIFE(MFKPKHGPOCK));
	}

	private void CJBEIIGDDLE(int PIBCNGAJDDH, BOIMMELAFPE IIAFALNHEHI)
	{
		IIAFALNHEHI?.FDCFJGFDDIL(FDIIEIFKBLE);
		GDPDFIOMCHD.MFIJKPABAKO(PIBCNGAJDDH, IIAFALNHEHI?.IIOABMACGMK as RectTransform, IIAFALNHEHI);
	}

	private void BLEMPOOCAAA()
	{
		GLKKPPJKAHL++;
		AJHFEHONPLM.FLKHFKCODLD();
		BAAMNDBMMDG.FLKHFKCODLD();
	}

	private void LFEJBHJLINJ(AEMMAGNNCEO NAALIKDNMLM, RectTransform KFDHPCJLIPL, bool HLLOAHAOEPA, ref float JLMEDJIJEHE, ref AEMMAGNNCEO FCBLGCBKPGO)
	{
		RectTransform rectTransform = PHJICCOOLGM(NAALIKDNMLM);
		if (!(rectTransform == null) && rectTransform.gameObject.activeInHierarchy && DBIOHAALDKH.ContainsKey(NAALIKDNMLM))
		{
			Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(KFDHPCJLIPL, rectTransform);
			float num = (HLLOAHAOEPA ? bounds.max.y : bounds.min.y);
			if (FCBLGCBKPGO == AEMMAGNNCEO.None || !(HLLOAHAOEPA ? (num <= JLMEDJIJEHE) : (num >= JLMEDJIJEHE)))
			{
				JLMEDJIJEHE = num;
				FCBLGCBKPGO = NAALIKDNMLM;
			}
		}
	}

	private void HLCKGNLLANM()
	{
		if (FHMNKJDHNOF && OEHHLFNMPHF && FKOPFNOPAEG != null)
		{
			Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object NAPOICNDPCB) =>
			{
				IPMGGBGDAGA(0);
			});
		}
	}

	private void AFALDMJNJAN()
	{
		AGDIJAJCHCI?.onValueChanged.RemoveListener(PAECDFJFLBN);
	}

	private void EDJPBNDMOEA()
	{
		GGCCOKLBNIN();
		KLNHFJGDOKM();
		BHKNEMPIAEH = true;
	}

	public void BFFOECOCEIA()
	{
		GAANNDBMILB(IFMPPNOEGIK.Backpack, 0, MEIPFEEBMBE.None);
		if (AELNFFINKIM != null && AELNFFINKIM.gameObject.activeSelf)
		{
			OAJBCNAACJP();
		}
	}

	private RectTransform OBIGHCDCNDF()
	{
		ScrollRect scrollRect = IAENNAKIAAM();
		if (scrollRect != null)
		{
			if (!(scrollRect.viewport != null))
			{
				return scrollRect.transform as RectTransform;
			}
			return scrollRect.viewport;
		}
		return JLKHEDEEAIK();
	}

	public void ODHDIODBDCL(List<AEMMAGNNCEO> MMJDKIMAJHA)
	{
		foreach (KeyValuePair<AEMMAGNNCEO, AKOADMOFGIE> item in DBIOHAALDKH)
		{
			bool iDJOLHPECMD = (item.Key == AEMMAGNNCEO.Weapon || item.Key == AEMMAGNNCEO.Equipment || item.Key == AEMMAGNNCEO.QuickBar) && (MMJDKIMAJHA.Contains(item.Key) || (item.Key == AEMMAGNNCEO.Weapon && MMJDKIMAJHA.Contains(AEMMAGNNCEO.WeaponPlugin)));
			AKPCEMGBEIB(item.Value, iDJOLHPECMD);
		}
	}

	public RectTransform JLKHEDEEAIK()
	{
		if (ONJHGMOGOOA != null)
		{
			return ONJHGMOGOOA.transform as RectTransform;
		}
		return IIOABMACGMK as RectTransform;
	}

	internal POEKHHPIFHJ PCDAFINCNCL(EKOFJMJNECE IEELGIJIDAL)
	{
		if (!GDPDFIOMCHD.PPEJKHKCMMF(IEELGIJIDAL.DMPHBCMIKDG, out var IIAFALNHEHI))
		{
			return POEKHHPIFHJ.GBAGCEGMLIF;
		}
		return IIAFALNHEHI.KNLBLICGNNO(IEELGIJIDAL);
	}

	private void EGMBAMLJNLP(uint EKDNOLCIICJ, uint EJJGBEOMEAN)
	{
		JFABFEJBJPE();
		MCFGEFJKGAK(0, 0);
	}

	private ScrollListChild GHLECCDMGKC(ScrollListChild KGNMBIOBCLO)
	{
		if (KGNMBIOBCLO == null)
		{
			return null;
		}
		Transform transform = KGNMBIOBCLO.JBJILGPFMHJ();
		transform.SetAsLastSibling();
		PHLMBIBILIK = new NBEHPOIHCPA(transform);
		EALFHFOEMEB();
		bool flag = GameRoot.Instance.AdapterPlatform == JNPNBDMGFKB.JEJPLLIPMBJ.PC;
		PHLMBIBILIK?.LPKBFFKFOMN(!flag);
		MBNPDEMDGLL();
		LFOLAHAOLLG(AEMMAGNNCEO.MainBag, PHLMBIBILIK.IIOABMACGMK as RectTransform);
		PHLMBIBILIK.KAJIADBBMCL.PNIJEOPHBEE();
		return PHLMBIBILIK.KAJIADBBMCL;
	}

	private POEKHHPIFHJ EIMBMKDHGDE(int MFKPKHGPOCK)
	{
		return POEKHHPIFHJ.CKJLBPBMKCJ(GDPDFIOMCHD.DALEJJJNPMG(MFKPKHGPOCK));
	}

	private void POLKNHHHACB(AEMMAGNNCEO NAALIKDNMLM, bool IDJOLHPECMD)
	{
		LDBAHJLPNHA(new EKOFJMJNECE
		{
			ENADOCEEBKN = NAALIKDNMLM,
			DMPHBCMIKDG = -1
		}).KHHAIAPMDAF(IDJOLHPECMD, JIKPIJPINNL: false, OKOFJJMGFKA: true);
	}

	public RectTransform FFJHBFLDLOD()
	{
		CIODBFHACPH();
		return FANPGDOKMBP;
	}

	private void DNBPOEDKFIK()
	{
		BLEMPOOCAAA();
		KOMJDEPNFFP();
		GDPDFIOMCHD.BGNONMLCNDK((int MFKPKHGPOCK, BOIMMELAFPE IIAFALNHEHI) =>
		{
			JCKCCAPBFHE(IFMPPNOEGIK.Backpack, MFKPKHGPOCK);
			if (IIAFALNHEHI != null)
			{
				Action action = IIAFALNHEHI.MHEEICBDOEE;
				MNNKGDGJLNO.Remove(action);
				LJICPCEPLCI.Remove(action);
				action();
			}
		});
		GDPDFIOMCHD.DJPBAINEFPH();
		AOOBPJCOKNJ.Remove(AEMMAGNNCEO.MainBag);
		DFCJFDOIAPM(ONJHGMOGOOA);
	}

	private POEKHHPIFHJ JFEHFFLGGAF(EKOFJMJNECE IEELGIJIDAL)
	{
		return POEKHHPIFHJ.AFJFBDFDAPO(GDPDFIOMCHD.HKOLEDHACAG(IEELGIJIDAL));
	}

	[CompilerGenerated]
	private void IMNJDCIEJPI(int NAPOICNDPCB, BOIMMELAFPE IIAFALNHEHI)
	{
		IIAFALNHEHI?.FDCFJGFDDIL(FDIIEIFKBLE);
	}

	internal void NCMJKAKEEPL(bool BLIBIKINDEL = false)
	{
		CGMBOFCGAED?.COLDJCAAFOG(BLIBIKINDEL);
	}

	private bool IGINMIAALNL(RectTransform PELLKEJMBKO, Vector2 HOCCILHDMBC, Camera PKONBMECNDM)
	{
		if (PELLKEJMBKO != null && PELLKEJMBKO.gameObject.activeInHierarchy)
		{
			return RectTransformUtility.RectangleContainsScreenPoint(PELLKEJMBKO, HOCCILHDMBC, PKONBMECNDM);
		}
		return false;
	}

	[CompilerGenerated]
	private void LNJNPNICOLD(object NAPOICNDPCB)
	{
		IPMGGBGDAGA(0);
	}

	public RectTransform JOFJBLCEMAO(int MFKPKHGPOCK)
	{
		if (!GDPDFIOMCHD.LPOPAKNDFOI(MFKPKHGPOCK, out var LDOGLMFLAAN))
		{
			return null;
		}
		return LDOGLMFLAAN;
	}

	private void HPACHEDPOAA(IFKGKJIPCAB ODMHDILCKCJ, int MFKPKHGPOCK)
	{
		if (GDPDFIOMCHD.LGLOCKPAFKL(MFKPKHGPOCK, out var IIAFALNHEHI) && GDPDFIOMCHD.LPOPAKNDFOI(MFKPKHGPOCK, out var LDOGLMFLAAN) && MFKPKHGPOCK < ODMHDILCKCJ.OGMLKCMLGDM.Count)
		{
			JCKCCAPBFHE(IFMPPNOEGIK.SafeBox, MFKPKHGPOCK);
			CKFILMGMFIG(IIAFALNHEHI, LDOGLMFLAAN, ODMHDILCKCJ.OGMLKCMLGDM.get_Item(MFKPKHGPOCK), FNPHJJHKION, MFKPKHGPOCK, DHKEFJCBLCK);
		}
	}

	public void AGHHMENBCAK(bool IDJOLHPECMD)
	{
		if (!IDJOLHPECMD)
		{
			IOMNFLBHFDN = false;
			BLEMPOOCAAA();
			OCILMNIIEGJ();
		}
		IIOABMACGMK.gameObject.JMHGAPHAOEO(IDJOLHPECMD);
	}

	private void CIODBFHACPH()
	{
		GOHBMINLOHP();
		RectTransform rectTransform = OBIGHCDCNDF();
		if (!(rectTransform == null))
		{
			if (BBNLIFKGNCP != null && FANPGDOKMBP != null && BBNLIFKGNCP.parent == rectTransform && FANPGDOKMBP.parent == rectTransform)
			{
				HPDFFMJDJHN(BBNLIFKGNCP);
				HPDFFMJDJHN(FANPGDOKMBP);
				return;
			}
			OHMCPEFKEFP();
			BBNLIFKGNCP = GAPLKCIACAJ("BackpackAutoScrollTop", rectTransform, CEHPAIFMFEJ: true);
			FANPGDOKMBP = GAPLKCIACAJ("BackpackAutoScrollBottom", rectTransform, CEHPAIFMFEJ: false);
			LABDFLABEPB.KJKHOEOBEPE(JLDANEKNAAH: false);
			OEGAFCMJAFE.KJKHOEOBEPE(JLDANEKNAAH: false);
		}
	}
}
