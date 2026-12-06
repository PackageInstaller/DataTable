using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class PIBAIAOBBIK : global::AHAAAPDFHHJ<DMEPODCFMMF>
{
	[CompilerGenerated]
	private sealed class ODPKPLAODBK : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public ENCNFDNCNNN model;

		public PIBAIAOBBIK _003C_003E4__this;

		public HCMEGELGGDA role;

		public float targetHeight;

		private float _003CstartHeight_003E5__2;

		private float _003Celapsed_003E5__3;

		private int _003Cframe_003E5__4;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				return (object)/*Error near IL_0003: Stack underflow*/;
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
				return (object)/*Error near IL_0003: Stack underflow*/;
			}
		}

		[DebuggerHidden]
		public ODPKPLAODBK(int _003C_003E1__state)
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
			PIBAIAOBBIK pIBAIAOBBIK = _003C_003E4__this;
			switch (num)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003CstartHeight_003E5__2 = model.BMPKMJAHGJB.y;
				_003Celapsed_003E5__3 = 0f;
				_003Cframe_003E5__4 = 0;
				break;
			case 1:
				_003C_003E1__state = -1;
				break;
			}
			while (_003Celapsed_003E5__3 < 1f)
			{
				if (pIBAIAOBBIK.PEIMNEINELE.DKOAFMOOAJI.EPNMLFLMPJF(pIBAIAOBBIK.IAMNDCLKDIB.IEBJBCIMBDM) != role || role.JILALONNJLE != model || model.JLJJLHALGAD == null)
				{
					return false;
				}
				if (++_003Cframe_003E5__4 > 180)
				{
					NKPCJIMOOLG.HCACLDKOOCC($"Frozen fall timeout, force finish. roleId={pIBAIAOBBIK.IAMNDCLKDIB.IEBJBCIMBDM}");
					Vector3 iMBDBDFDNLH = model.BMPKMJAHGJB;
					iMBDBDFDNLH.y = targetHeight;
					model.BMPKMJAHGJB = iMBDBDFDNLH;
					return false;
				}
				_003Celapsed_003E5__3 += Time.deltaTime * Mathf.Max(0f, role.EELCGOKKNAE);
				Vector3 iMBDBDFDNLH2 = model.BMPKMJAHGJB;
				iMBDBDFDNLH2.y = Mathf.SmoothStep(_003CstartHeight_003E5__2, targetHeight, _003Celapsed_003E5__3 / 1f);
				model.BMPKMJAHGJB = iMBDBDFDNLH2;
				if (_003Celapsed_003E5__3 < 1f)
				{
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

	private List<DCDGFNLILCJ> BLPDDCJLJIN = new List<DCDGFNLILCJ>();

	private const float IPFNKMHJHFJ = 1f;

	private const int NHBCMOIMBFL = 180;

	private PJBHFIBBAGC LIHIKIOCIHC;

	public override void GCOIBHGFMOC()
	{
		LIHIKIOCIHC?.OFCHJEBIIKP();
		LIHIKIOCIHC = null;
		BLPDDCJLJIN.Clear();
		base.GCOIBHGFMOC();
	}

	public PIBAIAOBBIK(MLGCBFDMNPA LBAGFFMFJLC)
		: base(LBAGFFMFJLC)
	{
		BLPDDCJLJIN.Clear();
	}

	protected override void HPEMFOAJBLD()
	{
		HCMEGELGGDA hCMEGELGGDA = PEIMNEINELE.DKOAFMOOAJI.EPNMLFLMPJF(IAMNDCLKDIB.IEBJBCIMBDM);
		if (hCMEGELGGDA == null)
		{
			LCJPHCHEHGO();
			return;
		}
		IKLOPGBMBPM.CLHOPEEANAK(IAMNDCLKDIB.BHHDFGNPJGE, HFFAIFCMHBP: false);
		if (hCMEGELGGDA.EJCBMNDMHIE)
		{
			NCNLJOAEJGK nCNLJOAEJGK = PEIMNEINELE.JINMJKMEGOE.ICELANLPIMM(IAMNDCLKDIB.BHHDFGNPJGE).EFNOKNLJFLE(IAMNDCLKDIB.BHHDFGNPJGE);
			if (nCNLJOAEJGK != null)
			{
				hCMEGELGGDA.DIFFLAMCCHH(nCNLJOAEJGK);
				hCMEGELGGDA.BEPDNMEENHG(nCNLJOAEJGK);
				ENCNFDNCNNN eNCNFDNCNNN = hCMEGELGGDA.JILALONNJLE;
				if (eNCNFDNCNNN != null && eNCNFDNCNNN.JLJJLHALGAD != null)
				{
					float y = nCNLJOAEJGK.DNDDFBCEICN.y;
					if (!Mathf.Approximately(eNCNFDNCNNN.BMPKMJAHGJB.y, y))
					{
						LIHIKIOCIHC = new PJBHFIBBAGC(LNOPFCGCEIM(hCMEGELGGDA, eNCNFDNCNNN, y));
						return;
					}
				}
			}
			LCJPHCHEHGO();
		}
		else
		{
			BLPDDCJLJIN.Add(hCMEGELGGDA.NGLKJKDLFGO(IAMNDCLKDIB.BHHDFGNPJGE, IAMNDCLKDIB.IEBJBCIMBDM));
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		if (LIHIKIOCIHC != null && LIHIKIOCIHC.Update())
		{
			return;
		}
		LIHIKIOCIHC = null;
		foreach (DCDGFNLILCJ item in BLPDDCJLJIN)
		{
			if (!item.EJDNGDNKGOK())
			{
				return;
			}
		}
		BLPDDCJLJIN.Clear();
		LCJPHCHEHGO();
	}

	private void LCJPHCHEHGO()
	{
		Singleton<BACPBJAAMDE>.Instance.JFPODIIIECH();
		KIKIGOOBEJP();
	}

	[IteratorStateMachine(typeof(ODPKPLAODBK))]
	private IEnumerator LNOPFCGCEIM(HCMEGELGGDA IOJPEFJHEJM, ENCNFDNCNNN FPGEFLMBLHH, float DFMNOEMKJHK)
	{
		//yield-return decompiler failed: Could not find currentField
		return new ODPKPLAODBK(0)
		{
			_003C_003E4__this = this,
			role = IOJPEFJHEJM,
			model = FPGEFLMBLHH,
			targetHeight = DFMNOEMKJHK
		};
	}
}
