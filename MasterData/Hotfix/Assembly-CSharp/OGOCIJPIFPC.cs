using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using CommonFrameWork;
using GF2.Message;
using Google.Protobuf;
using Sirenix.Utilities;

public static class OGOCIJPIFPC
{
	[CompilerGenerated]
	private sealed class OIHBEFNDFKN<TResult, TRequest> where TResult : class, IMessage where TRequest : IMessage<TRequest>, DJNHOCIIBMF
	{
		public global::EDJMHAOGPIK<TResult> tcs;

		public CancellationToken token;

		internal void BPENMEGBFAI()
		{
			tcs.DCAPJGFNDFA.TrySetCanceled(token);
		}

		public OIHBEFNDFKN()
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

	private static readonly HashSet<IOPDAMIOGEC> EDNJOMNCJMM = new HashSet<IOPDAMIOGEC>();

	public static void HIEEPMPIBJD()
	{
		//IL_0003: Invalid comparison between I4 and Unknown
		if (3 != (int)/*Error near IL_0001: ldloc 46 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Read out of bounds.*/;
	}

	public static void AOLIBMFIGEL()
	{
		Singleton<MessageSystemEx>.Instance.RemoveListener(1152u, FGIGFEIJEMG);
	}

	public static async Task<(TResult, OOBABDMOAKP)> DJADACEHMKP<TResult, TRequest>(TRequest IHIJNGMLPPK, CancellationToken FLJLLILPOHI) where TResult : class, IMessage where TRequest : IMessage<TRequest>, DJNHOCIIBMF
	{
		global::GCIKIDGGLHL<TResult> gCIKIDGGLHL = await JCFDFAPAGLN<TResult, TRequest>(IHIJNGMLPPK, FLJLLILPOHI);
		return (gCIKIDGGLHL.KMJFHKHIHJC, gCIKIDGGLHL.KFBBKDNAHNC);
	}

	private static void FGIGFEIJEMG(DNJBEJGCEKM DKMPBDOFJNA)
	{
		//IL_0003: Invalid comparison between I4 and Unknown
		if (3 != (int)/*Error near IL_0001: ldloc 46 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Read out of bounds.*/;
	}

	public static async Task<(TResult, OOBABDMOAKP)> DJADACEHMKP<TResult, TRequest>(TRequest IHIJNGMLPPK) where TResult : class, IMessage where TRequest : IMessage<TRequest>, DJNHOCIIBMF
	{
		return await DJADACEHMKP<TResult, TRequest>(IHIJNGMLPPK, CancellationToken.None);
	}

	public static async Task<(DAABGJAHEON, OOBABDMOAKP)> KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP JDHFDOCGBMJ, IEnumerable<uint> AIMGGLMIDCB, CancellationToken FLJLLILPOHI)
	{
		EJIAJELHDEC eJIAJELHDEC = new EJIAJELHDEC();
		eJIAJELHDEC.BJJDGJBHGNC.AddRange(AIMGGLMIDCB);
		eJIAJELHDEC.NLCEOGLCJCH = JDHFDOCGBMJ;
		return await DJADACEHMKP<DAABGJAHEON, EJIAJELHDEC>(eJIAJELHDEC, FLJLLILPOHI);
	}

	private static void EPNNGLCBIIO()
	{
		HashSet<IOPDAMIOGEC> hashSet = new HashSet<IOPDAMIOGEC>();
		hashSet.AddRange(EDNJOMNCJMM);
		foreach (IOPDAMIOGEC item in hashSet)
		{
			item.JKBEFNANLKD(null, OOBABDMOAKP.Failed);
		}
		EDNJOMNCJMM.Clear();
	}

	public static async Task<global::GCIKIDGGLHL<TResult>> JCFDFAPAGLN<TResult, TRequest>(TRequest IHIJNGMLPPK, CancellationToken FLJLLILPOHI) where TResult : class, IMessage where TRequest : IMessage<TRequest>, DJNHOCIIBMF
	{
		OIHBEFNDFKN<TResult, TRequest> CS_0024_003C_003E8__locals10 = new OIHBEFNDFKN<TResult, TRequest>();
		CS_0024_003C_003E8__locals10.token = FLJLLILPOHI;
		CS_0024_003C_003E8__locals10.tcs = new global::EDJMHAOGPIK<TResult>();
		EDNJOMNCJMM.Add(CS_0024_003C_003E8__locals10.tcs);
		try
		{
			CS_0024_003C_003E8__locals10.token.ThrowIfCancellationRequested();
			CS_0024_003C_003E8__locals10.token.Register(() =>
			{
				CS_0024_003C_003E8__locals10.tcs.DCAPJGFNDFA.TrySetCanceled(CS_0024_003C_003E8__locals10.token);
			});
			BFCJMANMJJF bFCJMANMJJF = await Singleton<OLOPEGPBALI>.Instance.DJADACEHMKP(IHIJNGMLPPK, OLOPEGPBALI.JIIHPOBAENM.Main, CS_0024_003C_003E8__locals10.tcs);
			CS_0024_003C_003E8__locals10.token.ThrowIfCancellationRequested();
			global::GCIKIDGGLHL<TResult> result = default;
			result.KJFBKFFEHOJ(bFCJMANMJJF.FDGEILFLDCM as TResult, PGNDNMGNGJG.Success, bFCJMANMJJF.FKIIPJDABHC);
			return result;
		}
		catch (OperationCanceledException dKMPBDOFJNA)
		{
			EMKPGLBFOED.HCACLDKOOCC("[Net - Cancel]", dKMPBDOFJNA);
			return global::GCIKIDGGLHL<TResult>.LGJOIDCGPBD;
		}
		catch (Exception dKMPBDOFJNA2)
		{
			EMKPGLBFOED.HCACLDKOOCC("[Net - Exception]", dKMPBDOFJNA2);
			return global::GCIKIDGGLHL<TResult>.LLFJMLPFJHK;
		}
		finally
		{
			EDNJOMNCJMM.Remove(CS_0024_003C_003E8__locals10.tcs);
		}
	}

	public static void CLOLOIGJNFF()
	{
		Singleton<MessageSystemEx>.Instance.AddGlobalListener(1152u, FGIGFEIJEMG);
	}

	public static async Task<(DAABGJAHEON, OOBABDMOAKP)> KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP JDHFDOCGBMJ, IEnumerable<uint> AIMGGLMIDCB)
	{
		return await KJPKCHKOFOC(JDHFDOCGBMJ, AIMGGLMIDCB, CancellationToken.None);
	}

	public static async Task<(DAABGJAHEON, OOBABDMOAKP)> KJPKCHKOFOC(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP JDHFDOCGBMJ, uint HDBFGMFFHOE, CancellationToken FLJLLILPOHI)
	{
		return await DJADACEHMKP<DAABGJAHEON, EJIAJELHDEC>(new EJIAJELHDEC
		{
			BJJDGJBHGNC = { HDBFGMFFHOE },
			NLCEOGLCJCH = JDHFDOCGBMJ
		}, FLJLLILPOHI);
	}

	public static async Task<global::GCIKIDGGLHL<TResult>> JCFDFAPAGLN<TResult, TRequest>(TRequest IHIJNGMLPPK) where TResult : class, IMessage where TRequest : IMessage<TRequest>, DJNHOCIIBMF
	{
		return await JCFDFAPAGLN<TResult, TRequest>(IHIJNGMLPPK, CancellationToken.None);
	}
}
