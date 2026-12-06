using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnityEngine;

public class MBKIJMJLBMO
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct NOHIGDFEDPB : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskVoidMethodBuilder _003C_003Et__builder;

		public int newCount;

		public int oldCount;

		public MBKIJMJLBMO _003C_003E4__this;

		public bool needAnim;

		public CancellationToken token;

		private int _003Ci_003E5__2;

		private UniTask.Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			MBKIJMJLBMO mBKIJMJLBMO = _003C_003E4__this;
			try
			{
				UniTask.Awaiter awaiter;
				if (num != 0)
				{
					if (num != 1)
					{
						if (newCount > oldCount)
						{
							_003Ci_003E5__2 = oldCount;
							goto IL_0105;
						}
						_003Ci_003E5__2 = oldCount - 1;
						goto IL_01f1;
					}
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_01d8;
				}
				awaiter = _003C_003Eu__1;
				_003C_003Eu__1 = default;
				num = (_003C_003E1__state = -1);
				goto IL_00ec;
				IL_01d8:
				awaiter.GetResult();
				goto IL_01df;
				IL_00f3:
				_003Ci_003E5__2++;
				goto IL_0105;
				IL_00ec:
				awaiter.GetResult();
				goto IL_00f3;
				IL_0105:
				if (_003Ci_003E5__2 < newCount)
				{
					FJAOONEBIHP(mBKIJMJLBMO.LMONCBPPNJA.get_Item(_003Ci_003E5__2), AONJIOIEOGI: true, needAnim);
					if (needAnim && _003Ci_003E5__2 < newCount - 1 && mBKIJMJLBMO.BLFOEJILJML.LHBHOPPFPMG > 0)
					{
						awaiter = UniTask.Delay(mBKIJMJLBMO.BLFOEJILJML.LHBHOPPFPMG, ignoreTimeScale: false, PlayerLoopTiming.Update, token).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_00ec;
					}
					goto IL_00f3;
				}
				goto end_IL_000e;
				IL_01df:
				_003Ci_003E5__2--;
				goto IL_01f1;
				IL_01f1:
				if (_003Ci_003E5__2 >= newCount)
				{
					FJAOONEBIHP(mBKIJMJLBMO.LMONCBPPNJA.get_Item(_003Ci_003E5__2), AONJIOIEOGI: false, needAnim);
					if (needAnim && _003Ci_003E5__2 > newCount && mBKIJMJLBMO.BLFOEJILJML.IOCIDCAFODD > 0)
					{
						awaiter = UniTask.Delay(mBKIJMJLBMO.BLFOEJILJML.IOCIDCAFODD, ignoreTimeScale: false, PlayerLoopTiming.Update, token).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_01d8;
					}
					goto IL_01df;
				}
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private Transform EKFNNHKNAFP;

	private NLMFOLLAHIC BLFOEJILJML;

	private GEDOJPFMCMG JMNOHPANNLL;

	private bool KJLHHLOMPCL;

	private bool AECOPIBMLCC;

	private CancellationTokenSource AOOBNJMOEMH;

	private List<OICEEAPNEFF> LMONCBPPNJA;

	private int IAKBKOCGKEE;

	private int PPPJCBDDCDO = -1;

	private FPJOLKOMCBK FKDLMOJJJNK;

	public void GCLJGBNBMGH()
	{
		if (KJLHHLOMPCL)
		{
			BHCDOLKDECO();
			int fCILLNLJEMA = ((FKDLMOJJJNK != null && !FKDLMOJJJNK.LADOMFNPHAO) ? FKDLMOJJJNK.NGPABPFGPOL : 0);
			HGJFENCKBCP(fCILLNLJEMA, CAIHPBAGPOP: false);
		}
	}

	public void KJCKAFBBLPD(KNLFOJIAFEI GJDBMFBMHBB)
	{
		if (KJLHHLOMPCL && !AECOPIBMLCC && GJDBMFBMHBB?.BDMKMMENEHD != null && GJDBMFBMHBB.BDMKMMENEHD.TryGetValue(IAKBKOCGKEE, out (long, int) value))
		{
			BHCDOLKDECO();
			int iCFIFNOMKPO = ((FKDLMOJJJNK != null && !FKDLMOJJJNK.LADOMFNPHAO) ? FKDLMOJJJNK.NGPABPFGPOL : 0);
			int item = value.Item2;
			LGCNOFBGOFN(iCFIFNOMKPO, item);
		}
	}

	public void LPGHBBNLIFA(NLMFOLLAHIC OHOBGIGFMNL, GEDOJPFMCMG IOJPEFJHEJM, Transform JBLMHILLKLD)
	{
		if (!KJLHHLOMPCL)
		{
			KOHOBFAMBJN(OHOBGIGFMNL, IOJPEFJHEJM, JBLMHILLKLD);
		}
		else if (!PHPCCOMOIIE(OHOBGIGFMNL, IOJPEFJHEJM))
		{
			NIJCKENBIHJ();
			KOHOBFAMBJN(OHOBGIGFMNL, IOJPEFJHEJM, JBLMHILLKLD);
		}
	}

	[AsyncStateMachine(typeof(NOHIGDFEDPB))]
	private UniTaskVoid IAHBCLAHGGH(int POCEMJKNCJO, int FKMJAEPOPAC, bool CAIHPBAGPOP, CancellationToken FLJLLILPOHI)
	{
		NOHIGDFEDPB stateMachine = default;
		stateMachine._003C_003E4__this = this;
		stateMachine.newCount = POCEMJKNCJO;
		stateMachine.oldCount = FKMJAEPOPAC;
		stateMachine.needAnim = CAIHPBAGPOP;
		stateMachine.token = FLJLLILPOHI;
		stateMachine._003C_003Et__builder = AsyncUniTaskVoidMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncUniTaskVoidMethodBuilder asyncUniTaskVoidMethodBuilder = stateMachine._003C_003Et__builder;
		asyncUniTaskVoidMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public void BNMIMODLHDJ()
	{
		if (!KJLHHLOMPCL || AECOPIBMLCC)
		{
			return;
		}
		AECOPIBMLCC = true;
		if (LMONCBPPNJA == null)
		{
			return;
		}
		foreach (OICEEAPNEFF item in LMONCBPPNJA)
		{
			item.FPNPPHIPMGF(ECACABAAFDJ: false);
		}
	}

	private void HGJFENCKBCP(int FCILLNLJEMA, bool CAIHPBAGPOP)
	{
		int num = Mathf.Min(FCILLNLJEMA, BLFOEJILJML.HNABDENGKDE);
		int num2 = Mathf.Max(0, PPPJCBDDCDO);
		if (num != PPPJCBDDCDO)
		{
			BLOCEPCIGFK();
			BHCDOLKDECO();
			HGOOOFNPHLP(num2);
			PPPJCBDDCDO = num;
			AOOBNJMOEMH = new CancellationTokenSource();
			IAHBCLAHGGH(num, num2, CAIHPBAGPOP, AOOBNJMOEMH.Token).Forget();
		}
	}

	private bool PHPCCOMOIIE(NLMFOLLAHIC OHOBGIGFMNL, GEDOJPFMCMG IOJPEFJHEJM)
	{
		if (BLFOEJILJML.IHCHOJFOAAJ == OHOBGIGFMNL.IHCHOJFOAAJ)
		{
			return JMNOHPANNLL == IOJPEFJHEJM;
		}
		return false;
	}

	private void BHCDOLKDECO()
	{
		if (AOOBNJMOEMH != null)
		{
			AOOBNJMOEMH.Cancel();
			AOOBNJMOEMH.Dispose();
			AOOBNJMOEMH = null;
		}
	}

	private void KOHOBFAMBJN(NLMFOLLAHIC OHOBGIGFMNL, GEDOJPFMCMG IOJPEFJHEJM, Transform JBLMHILLKLD)
	{
		BLFOEJILJML = OHOBGIGFMNL;
		JMNOHPANNLL = IOJPEFJHEJM;
		EKFNNHKNAFP = JBLMHILLKLD;
		IAKBKOCGKEE = int.Parse(OHOBGIGFMNL.MCECGOJNAPA);
		FKDLMOJJJNK = JMNOHPANNLL?.JLDFADONOKJ(IAKBKOCGKEE);
		PPPJCBDDCDO = -1;
		AECOPIBMLCC = false;
		KJLHHLOMPCL = true;
		GCLJGBNBMGH();
	}

	private void LGCNOFBGOFN(int ICFIFNOMKPO, int PKFKOOFNDCK)
	{
		BLOCEPCIGFK();
		int b = BLFOEJILJML.HNABDENGKDE;
		int b2 = Mathf.Min(PKFKOOFNDCK, b);
		int num = Mathf.Min(ICFIFNOMKPO, b);
		int num2 = Mathf.Min(num, b2);
		int num3 = Mathf.Max(num, b2);
		for (int i = 0; i < LMONCBPPNJA.Count; i++)
		{
			LMONCBPPNJA.get_Item(i).FPNPPHIPMGF(ECACABAAFDJ: true);
			if (i >= num2 && i < num3)
			{
				LMONCBPPNJA.get_Item(i).EMAMIKJJPKD();
			}
			else if (i < num)
			{
				LMONCBPPNJA.get_Item(i).LJCPCLAHIHL();
			}
			else
			{
				LMONCBPPNJA.get_Item(i).IMIJOLCPFLM();
			}
		}
		PPPJCBDDCDO = -1;
	}

	public void EEOCNHKHJNK(FPJOLKOMCBK OCHPJOOGPJG)
	{
		if (KJLHHLOMPCL && OCHPJOOGPJG?.MCECGOJNAPA == IAKBKOCGKEE)
		{
			FKDLMOJJJNK = null;
			HGJFENCKBCP(0, CAIHPBAGPOP: true);
		}
	}

	public void NIJCKENBIHJ()
	{
		if (!KJLHHLOMPCL)
		{
			return;
		}
		BHCDOLKDECO();
		if (LMONCBPPNJA != null)
		{
			foreach (OICEEAPNEFF item in LMONCBPPNJA)
			{
				UnityEngine.Object.Destroy(item.EHINKEJEODJ);
				item.NIJCKENBIHJ();
			}
			LMONCBPPNJA.Clear();
			LMONCBPPNJA = null;
		}
		BLFOEJILJML = null;
		JMNOHPANNLL = null;
		EKFNNHKNAFP = null;
		FKDLMOJJJNK = null;
		AECOPIBMLCC = false;
		KJLHHLOMPCL = false;
	}

	private void HGOOOFNPHLP(int CCFNJIAIHMB)
	{
		if (LMONCBPPNJA != null)
		{
			for (int i = 0; i < LMONCBPPNJA.Count; i++)
			{
				FJAOONEBIHP(LMONCBPPNJA.get_Item(i), i < CCFNJIAIHMB, CAIHPBAGPOP: false);
			}
		}
	}

	private void BLOCEPCIGFK()
	{
		if (LMONCBPPNJA == null)
		{
			int num = BLFOEJILJML.HNABDENGKDE;
			LMONCBPPNJA = new List<OICEEAPNEFF>(num);
			for (int i = 0; i < num; i++)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(EKFNNHKNAFP.gameObject, EKFNNHKNAFP.parent, worldPositionStays: false);
				gameObject.SetActive(value: true);
				OICEEAPNEFF oICEEAPNEFF = new OICEEAPNEFF(gameObject);
				oICEEAPNEFF.FBENHIABNON(BLFOEJILJML.BCFCHHOMIGN);
				oICEEAPNEFF.CILJCHFKLKB(BLFOEJILJML.NAKFAGCFHAK);
				LMONCBPPNJA.Add(oICEEAPNEFF);
			}
		}
	}

	public void HEHEHDDODAP(FPJOLKOMCBK OCHPJOOGPJG)
	{
		if (KJLHHLOMPCL && OCHPJOOGPJG?.MCECGOJNAPA == IAKBKOCGKEE)
		{
			FKDLMOJJJNK = OCHPJOOGPJG;
			HGJFENCKBCP(FKDLMOJJJNK.NGPABPFGPOL, CAIHPBAGPOP: true);
		}
	}

	private static void FJAOONEBIHP(OICEEAPNEFF OIAPNLFMIFI, bool AONJIOIEOGI, bool CAIHPBAGPOP)
	{
		if (AONJIOIEOGI)
		{
			if (CAIHPBAGPOP)
			{
				OIAPNLFMIFI.IPNDDIBGHHP();
			}
			else
			{
				OIAPNLFMIFI.LJCPCLAHIHL();
			}
		}
		else if (CAIHPBAGPOP)
		{
			OIAPNLFMIFI.NJPEKOOAJBM();
		}
		else
		{
			OIAPNLFMIFI.IMIJOLCPFLM();
		}
	}

	public void FJCKNDEFDKB()
	{
		if (!KJLHHLOMPCL || !AECOPIBMLCC)
		{
			return;
		}
		AECOPIBMLCC = false;
		if (LMONCBPPNJA != null)
		{
			foreach (OICEEAPNEFF item in LMONCBPPNJA)
			{
				item.FPNPPHIPMGF(ECACABAAFDJ: true);
			}
		}
		PPPJCBDDCDO = -1;
		GCLJGBNBMGH();
	}
}
