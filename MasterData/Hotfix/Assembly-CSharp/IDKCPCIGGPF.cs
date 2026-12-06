using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;

public abstract class IDKCPCIGGPF : KBJFLCJLIIA
{
	private enum AGHINCOMDND
	{
		kNone,
		kTarget,
		kLine
	}

	[CompilerGenerated]
	private sealed class OOCIHOGJFMD
	{
		public IDKCPCIGGPF _003C_003E4__this;

		public uint curUIIndex;

		public BHJKFCLIGPC data;

		public OOCIHOGJFMD()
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

		internal void HEINEDBLFHJ()
		{
			if (_003C_003E4__this.INEKKKBCCKI.LNIBOOHEIAD == _003C_003E4__this && Singleton<OGNDAJIEOHA>.Instance.HEIDPBLHENE.CBNFIGPGPBK == curUIIndex)
			{
				Singleton<OGNDAJIEOHA>.Instance.KGDOBEAFEIE = data;
				_003C_003E4__this.PMNFANDFBLA();
			}
			else
			{
				data.OKLAPDNFECI(IMBDBDFDNLH: false);
			}
		}

		internal void ODJCCLFIDIP()
		{
			if (_003C_003E4__this.INEKKKBCCKI.LNIBOOHEIAD != _003C_003E4__this || Singleton<OGNDAJIEOHA>.Instance.HEIDPBLHENE.CBNFIGPGPBK != curUIIndex)
			{
				data.OKLAPDNFECI(IMBDBDFDNLH: false);
			}
		}
	}

	[CompilerGenerated]
	private sealed class DGIJKNJKIBC : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public IDKCPCIGGPF _003C_003E4__this;

		public GCBPHKHPKBE displayData;

		unsafe object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}

		unsafe object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				*(_003F*)(nint)/*Error near IL_0003: Stack underflow*/ = /*Error near IL_0003: Stack underflow*/;
				/*Error near IL_0003: Read out of bounds.*/;
			}
		}

		[DebuggerHidden]
		public DGIJKNJKIBC(int _003C_003E1__state)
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
			IDKCPCIGGPF iDKCPCIGGPF = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				float num2 = (float)LKPKEOCIFAI.CAHFMCNKGKL.AEHBFIPCCEF;
				if (num2 > 0.0001f)
				{
					_003C_003E2__current = new WaitForSeconds(num2);
					_003C_003E1__state = 1;
					return true;
				}
				break;
			}
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			if (iDKCPCIGGPF.INEKKKBCCKI.LNIBOOHEIAD != iDKCPCIGGPF)
			{
				return false;
			}
			switch ((AGHINCOMDND)displayData.IDBPNOJMBBN)
			{
			case AGHINCOMDND.kTarget:
				Singleton<MessageSystemEx>.Instance.SendMessage(221032u, iDKCPCIGGPF.PIHGHGCMMEA.OHCKHPODKIN.MIBCJKCDMDG().DNDDFBCEICN, 0f);
				return false;
			case AGHINCOMDND.kLine:
			{
				NCNLJOAEJGK nCNLJOAEJGK = iDKCPCIGGPF.PIHGHGCMMEA.OHCKHPODKIN.MIBCJKCDMDG();
				NCNLJOAEJGK nCNLJOAEJGK2 = Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE.BHHDFGNPJGE;
				int num3 = ((Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE.AENAHKGIEBP > 1) ? LKPKEOCIFAI.CAHFMCNKGKL.AOFPADCKJOP : LKPKEOCIFAI.CAHFMCNKGKL.ALDCAMHHKEI);
				Vector2Int vector2Int = new Vector2Int(Math.Sign(nCNLJOAEJGK.HMAFMFPMMAA - nCNLJOAEJGK2.HMAFMFPMMAA), Math.Sign(nCNLJOAEJGK.PDJKLHDPGMC - nCNLJOAEJGK2.PDJKLHDPGMC)) * num3;
				NCNLJOAEJGK nCNLJOAEJGK3 = iDKCPCIGGPF.IMGJCKONECM.IMGJCKONECM.JINMJKMEGOE.KOABAJHAPNJ((ushort)(nCNLJOAEJGK2.HMAFMFPMMAA + vector2Int.x), (ushort)(nCNLJOAEJGK2.PDJKLHDPGMC + vector2Int.y));
				Singleton<MessageSystemEx>.Instance.SendMessage(221032u, nCNLJOAEJGK3.DNDDFBCEICN, 0f);
				return false;
			}
			default:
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

	private BHJKFCLIGPC ACIMCBJIIKM;

	protected virtual bool FBCCFGBLGEI(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB)
	{
		if (!MPOHNEOKJIM())
		{
			return false;
		}
		GEDOJPFMCMG gEDOJPFMCMG = (GEDOJPFMCMG)KLEKEKBHFIK;
		Singleton<OGNDAJIEOHA>.Instance.MPENGFBMNJI = gEDOJPFMCMG;
		if (gEDOJPFMCMG == null)
		{
			return false;
		}
		PIHGHGCMMEA.GJICFGOCPED(gEDOJPFMCMG);
		KKLFNLOPMHB pIHGHGCMMEA = PIHGHGCMMEA;
		bool flag = LKPKEOCIFAI.CAHFMCNKGKL.MFOGHPKDPPN;
		if (gEDOJPFMCMG.HPMLIOLJFFH == Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE.HPMLIOLJFFH)
		{
			GLJBMJHEEPD();
		}
		else if ((DOIAAKIFOEE.HGIFCJABNKJ == JEDDCELOEPH.JEEDBIGHHOM.Performance && PIHGHGCMMEA.FCEENHGHECC.OHJJNCNJCCN.IDICMKIKCGB == 1) & flag)
		{
			OBOONDNMPED<NFFHCJLDBBI>(pIHGHGCMMEA);
		}
		else
		{
			OBOONDNMPED<AIJNGPKJGMO>(pIHGHGCMMEA);
		}
		return true;
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		if (LCHDHKPOFMB != null)
		{
			PIHGHGCMMEA = (KKLFNLOPMHB)LCHDHKPOFMB;
		}
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
		IFHCMLINJFP(OBNOPBOOFPD.ReleaseSkill, OBNOPBOOFPD.ConfirmAndCancel, OBNOPBOOFPD.Camera);
		CLOEJBPEFGI();
		OGAHJJLDFAI.FILMOOKAFFC(Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE.GPNEDNDNELJ, 0L);
		MCIHMOIBEDH();
	}

	protected override bool NKNNCJMEECE()
	{
		HKGPJAKNMDP hKGPJAKNMDP = PIHGHGCMMEA.MPBKGMFCOOE;
		if (hKGPJAKNMDP == null)
		{
			return false;
		}
		uint num = hKGPJAKNMDP.OHJJNCNJCCN.BJHIGAPDGBP;
		GCBPHKHPKBE dataById = LKPKEOCIFAI.MJNHMBHKGIB.GetDataById(num);
		if (dataById != null)
		{
			Singleton<EAFCGEBEOOI>.Instance.IKHAPCFFJFC(IBPGCOFDGCI(dataById));
			if (NCLIFGJMABN.HMPIAHGAOHN() && dataById.IDBPNOJMBBN == 0 && PIHGHGCMMEA.CCAGLCECIOB.GOCELNDBOGE(out var LIJJOLOBPEF))
			{
				Vector3 vector = Vector3.zero;
				if (LIJJOLOBPEF.IEELGIJIDAL != null)
				{
					vector = LIJJOLOBPEF.IEELGIJIDAL.position;
				}
				else if (LIJJOLOBPEF.PLBJLNMMDCI != Vector3.zero)
				{
					vector = LIJJOLOBPEF.PLBJLNMMDCI;
				}
				if (vector != Vector3.zero)
				{
					float eOKNOOMLGOK = (float)LKPKEOCIFAI.CAHFMCNKGKL.GHJPKINJJJB[0];
					float fMPEEBGGHIL = (float)LKPKEOCIFAI.CAHFMCNKGKL.GHJPKINJJJB[1];
					if (!LAPHFPGPNCG.KJENKOOJLPO(LIJJOLOBPEF.PLBJLNMMDCI, NKKIJGDCLGA.NKAPEHMHMDB, eOKNOOMLGOK, fMPEEBGGHIL))
					{
						Singleton<MessageSystemEx>.Instance.SendMessage(221032u, vector, 0f);
					}
				}
			}
			return true;
		}
		return false;
	}

	public override void FAGHHFMMNLH(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP)
	{
		base.FAGHHFMMNLH(FFFGAJGEOLP);
		EMCLPIGLAJB(IMBDBDFDNLH: false);
		POKNMPLHGLK(5001222u, FBCCFGBLGEI);
	}

	[IteratorStateMachine(typeof(DGIJKNJKIBC))]
	private IEnumerator IBPGCOFDGCI(GCBPHKHPKBE IFMGBIGDENN)
	{
		//yield-return decompiler failed: Could not find currentField
		return new DGIJKNJKIBC(0)
		{
			_003C_003E4__this = this,
			displayData = IFMGBIGDENN
		};
	}

	protected IDKCPCIGGPF()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (checked((byte)/*Error near IL_0003: Stack underflow*/) != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	public override void FAHBAIGEDHJ(global::HNKLHDJFJJL<IMACBEIAMOK> FFFGAJGEOLP, global::LKIEDBJHDOG<IMACBEIAMOK> PPDCFMMNJGJ)
	{
		if (ACIMCBJIIKM != null)
		{
			ACIMCBJIIKM.OKLAPDNFECI(IMBDBDFDNLH: false);
			ACIMCBJIIKM = null;
		}
		if (!(PPDCFMMNJGJ is IINJNLJECNL))
		{
			Singleton<OGNDAJIEOHA>.Instance.KGDOBEAFEIE = null;
		}
		if (PPDCFMMNJGJ == null || (!(PPDCFMMNJGJ is BKGPBKFHIBE) && !(PPDCFMMNJGJ is KBEABDFFONN) && !(PPDCFMMNJGJ is IDKCPCIGGPF)))
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(101179u, null);
		}
		OGAHJJLDFAI.EJBPJGBPKNC();
		OGAHJJLDFAI.LDDOIIMINKN();
		base.FAHBAIGEDHJ(FFFGAJGEOLP, PPDCFMMNJGJ);
	}

	public virtual void PMNFANDFBLA()
	{
		BHJKFCLIGPC bHJKFCLIGPC = Singleton<OGNDAJIEOHA>.Instance.KGDOBEAFEIE;
		Singleton<MessageSystemEx>.Instance.SendMessage(101179u, null);
		OGAHJJLDFAI.BIFPJNKDOKP(PIHGHGCMMEA.FCEENHGHECC, PIHGHGCMMEA.CCAGLCECIOB, bHJKFCLIGPC);
		OGAHJJLDFAI.GHJINGEHKHC.JLDHMIIGFPD();
		OGAHJJLDFAI.GHJINGEHKHC.HLJCMGFDGNB();
		if (bHJKFCLIGPC.AENNACGJGIC == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, OJKOJNAMLGC> item in bHJKFCLIGPC.AENNACGJGIC)
		{
			Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.HCLHDBKIEJN.ENOLNNGDAMD(item.Value.HPBIDFGBDID, item.Key);
		}
		OGAHJJLDFAI.GHJINGEHKHC.AIDGEMGAEKD(bHJKFCLIGPC.AENNACGJGIC);
	}

	public virtual void CLOEJBPEFGI()
	{
		OOCIHOGJFMD CS_0024_003C_003E8__locals19 = new OOCIHOGJFMD();
		CS_0024_003C_003E8__locals19._003C_003E4__this = this;
		GEDOJPFMCMG gEDOJPFMCMG = Singleton<OGNDAJIEOHA>.Instance.JONCJHGAKLE;
		ONKINACNAPF oNKINACNAPF = PIHGHGCMMEA.DKINKIEOJPN;
		CS_0024_003C_003E8__locals19.data = new BHJKFCLIGPC(gEDOJPFMCMG.GPNEDNDNELJ, gEDOJPFMCMG.BHHDFGNPJGE.GPNEDNDNELJ, oNKINACNAPF.FCEENHGHECC);
		ACIMCBJIIKM = CS_0024_003C_003E8__locals19.data;
		if (oNKINACNAPF.CCAGLCECIOB.JOIDHDMLHHC() != null)
		{
			GEDOJPFMCMG gEDOJPFMCMG2 = oNKINACNAPF.CCAGLCECIOB.JOIDHDMLHHC() as GEDOJPFMCMG;
			KJJGJOKJEMG pAPJDGEPNMB = NLBEPDOOAID.HGMNMKINKCG(gEDOJPFMCMG2);
			CS_0024_003C_003E8__locals19.data.MLCBIPNBJLE(new HBLOAPNMMHD(gEDOJPFMCMG2.GPNEDNDNELJ, pAPJDGEPNMB));
		}
		else if (oNKINACNAPF.CCAGLCECIOB.MIBCJKCDMDG() != null)
		{
			NCNLJOAEJGK nCNLJOAEJGK = oNKINACNAPF.CCAGLCECIOB.MIBCJKCDMDG();
			CS_0024_003C_003E8__locals19.data.MLCBIPNBJLE(new HBLOAPNMMHD(nCNLJOAEJGK.GPNEDNDNELJ, KJJGJOKJEMG.eGrid));
		}
		if (oNKINACNAPF.NOEBBFMPKNK)
		{
			CS_0024_003C_003E8__locals19.data.LEDIFJGDNDG(oNKINACNAPF.IOCJINOCDKO);
		}
		if (GPOJIMEIDKF(gEDOJPFMCMG.BMIIGAFHLBN, 0L, 0L, out var PLDNADKNAIA))
		{
			CS_0024_003C_003E8__locals19.data.ONNLICIHIAD = PLDNADKNAIA;
		}
		CS_0024_003C_003E8__locals19.curUIIndex = CBNFIGPGPBK;
		CS_0024_003C_003E8__locals19.data.PPHILCJANAB(() =>
		{
			if (CS_0024_003C_003E8__locals19._003C_003E4__this.INEKKKBCCKI.LNIBOOHEIAD == CS_0024_003C_003E8__locals19._003C_003E4__this && Singleton<OGNDAJIEOHA>.Instance.HEIDPBLHENE.CBNFIGPGPBK == CS_0024_003C_003E8__locals19.curUIIndex)
			{
				Singleton<OGNDAJIEOHA>.Instance.KGDOBEAFEIE = CS_0024_003C_003E8__locals19.data;
				CS_0024_003C_003E8__locals19._003C_003E4__this.PMNFANDFBLA();
			}
			else
			{
				CS_0024_003C_003E8__locals19.data.OKLAPDNFECI(IMBDBDFDNLH: false);
			}
		}, FEFAKIPPADL: true, () =>
		{
			if (CS_0024_003C_003E8__locals19._003C_003E4__this.INEKKKBCCKI.LNIBOOHEIAD != CS_0024_003C_003E8__locals19._003C_003E4__this || Singleton<OGNDAJIEOHA>.Instance.HEIDPBLHENE.CBNFIGPGPBK != CS_0024_003C_003E8__locals19.curUIIndex)
			{
				CS_0024_003C_003E8__locals19.data.OKLAPDNFECI(IMBDBDFDNLH: false);
			}
		});
	}
}
