using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using CommonFrameWork;
using UnityEngine;

public static class BBAHHKGOAOP
{
	[CompilerGenerated]
	private sealed class LANOMEOEOOO<T> where T : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
	{
		public CancellationToken token;

		public JMONJFCHFJH gfTask;

		public LODPNJFOIBN enumUIPanel;

		public KOOODOBOGBA.OFPKOLFGBEM groupType;

		public TaskCompletionSource<T> tcs;

		public NJAHFIIIBEB.CEEEABDKJKP lambdaTaskAsync;

		internal void KGBMGELOGBH(JMONJFCHFJH task, object userDataTemp)
		{
			if (token.IsCancellationRequested)
			{
				task.OFCHJEBIIKP();
				token.ThrowIfCancellationRequested();
			}
		}

		internal void OKHOJNLFPEN()
		{
			if (token.IsCancellationRequested)
			{
				gfTask?.OFCHJEBIIKP();
				token.ThrowIfCancellationRequested();
			}
			else
			{
				T result = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<T>(enumUIPanel, groupType);
				tcs.TrySetResult(result);
			}
		}

		internal void KHACMFACFCI(JMONJFCHFJH task, object userDataTemp)
		{
			if (!token.IsCancellationRequested)
			{
				tcs.TrySetCanceled();
			}
		}

		public LANOMEOEOOO()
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

		internal void FLOPCPPDHDF()
		{
			lambdaTaskAsync.OFCHJEBIIKP();
		}
	}

	public static async Task JFLJOIEPNJP(LODPNJFOIBN GLNJNOOOMHP, KOOODOBOGBA.OFPKOLFGBEM EPCAPMFKLCA = KOOODOBOGBA.OFPKOLFGBEM.Default, CancellationToken FLJLLILPOHI = default(CancellationToken))
	{
		await Singleton<KOOODOBOGBA>.Instance.NLDOADIGHNG(GLNJNOOOMHP, EPCAPMFKLCA).LFCIBIJEMJO(FLJLLILPOHI);
	}

	public static void JFPAFKOMEHO(GameObject PJIBLJBPEAO, bool HJEDLAKFEPN)
	{
		if (!(PJIBLJBPEAO == null))
		{
			PJIBLJBPEAO.PLEEIGGKEIJ<CanvasGroup>().blocksRaycasts = HJEDLAKFEPN;
		}
	}

	public static async Task<T> IKHNFBFCFID<T>(LODPNJFOIBN GLNJNOOOMHP, KOOODOBOGBA.OFPKOLFGBEM EPCAPMFKLCA = KOOODOBOGBA.OFPKOLFGBEM.Default, object LCHDHKPOFMB = null, CancellationToken FLJLLILPOHI = default(CancellationToken)) where T : KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF
	{
		LANOMEOEOOO<T> CS_0024_003C_003E8__locals28 = new LANOMEOEOOO<T>();
		CS_0024_003C_003E8__locals28.token = FLJLLILPOHI;
		CS_0024_003C_003E8__locals28.enumUIPanel = GLNJNOOOMHP;
		CS_0024_003C_003E8__locals28.groupType = EPCAPMFKLCA;
		CS_0024_003C_003E8__locals28.token.ThrowIfCancellationRequested();
		CS_0024_003C_003E8__locals28.tcs = new TaskCompletionSource<T>();
		CS_0024_003C_003E8__locals28.gfTask = null;
		CS_0024_003C_003E8__locals28.gfTask = Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH((int)CS_0024_003C_003E8__locals28.enumUIPanel, LCHDHKPOFMB, 0u, CS_0024_003C_003E8__locals28.groupType, KOIOGLNOFPH: false, CEHPAIFMFEJ: false, null, DJENJBHGKFH: true, () =>
		{
			if (CS_0024_003C_003E8__locals28.token.IsCancellationRequested)
			{
				CS_0024_003C_003E8__locals28.gfTask?.OFCHJEBIIKP();
				CS_0024_003C_003E8__locals28.token.ThrowIfCancellationRequested();
			}
			else
			{
				T result = Singleton<KOOODOBOGBA>.Instance.AHNACJKKOOC<T>(CS_0024_003C_003E8__locals28.enumUIPanel, CS_0024_003C_003E8__locals28.groupType);
				CS_0024_003C_003E8__locals28.tcs.TrySetResult(result);
			}
		});
		if (CS_0024_003C_003E8__locals28.gfTask == null)
		{
			return null;
		}
		if ((CS_0024_003C_003E8__locals28.lambdaTaskAsync = CS_0024_003C_003E8__locals28.gfTask as NJAHFIIIBEB.CEEEABDKJKP) == null)
		{
			throw new ArgumentException("GF.AsyncTask.ITask并不是LambdaTaskAsync, 无法AsTask!");
		}
		if (!CS_0024_003C_003E8__locals28.gfTask.AFFJPPPMDLD())
		{
			return null;
		}
		CS_0024_003C_003E8__locals28.token.Register(() =>
		{
			CS_0024_003C_003E8__locals28.lambdaTaskAsync.OFCHJEBIIKP();
		});
		CS_0024_003C_003E8__locals28.lambdaTaskAsync.NGGHIBNGJOP((JMONJFCHFJH task, object userDataTemp) =>
		{
			if (CS_0024_003C_003E8__locals28.token.IsCancellationRequested)
			{
				task.OFCHJEBIIKP();
				CS_0024_003C_003E8__locals28.token.ThrowIfCancellationRequested();
			}
		});
		CS_0024_003C_003E8__locals28.lambdaTaskAsync.OPBAHKDGJKJ((JMONJFCHFJH task, object userDataTemp) =>
		{
			if (!CS_0024_003C_003E8__locals28.token.IsCancellationRequested)
			{
				CS_0024_003C_003E8__locals28.tcs.TrySetCanceled();
			}
		});
		return await CS_0024_003C_003E8__locals28.tcs.Task;
	}

	public static void GHFBIPNAGJM(KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF DOOKDDOEPED, bool NGADOECMJMP)
	{
		if (DOOKDDOEPED != null)
		{
			DOOKDDOEPED.DLODMMBEMDK(NGADOECMJMP);
			if (!(DOOKDDOEPED.MLLNNPOCEDM == null))
			{
				DOOKDDOEPED.MLLNNPOCEDM.PLEEIGGKEIJ<CanvasGroup>().interactable = NGADOECMJMP;
			}
		}
	}
}
