using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CommonFrameWork;
using UnityEngine;

public static class DKHODDEONKL
{
	[CompilerGenerated]
	private sealed class BDAILGFJFLF<T> where T : Object
	{
		public TaskCompletionSource<T> tcs;

		internal void INONIGCCPAG(string pathTemp, Object unitObj, object userData)
		{
			tcs.TrySetResult(unitObj as T);
		}

		public BDAILGFJFLF()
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

	public static void DODMDJHCCPB(GameObject PJIBLJBPEAO)
	{
		_ = 4;
		/*Error near IL_0001: Unknown opcode: 0xEF*/;
	}

	public static GameObject GHHMGPGKEBD(string LJOKKHADJFE, Transform NMMILDIJDLE, bool DEOFNMNBAKN = false)
	{
		return Singleton<AHLDGDCHIPA>.Instance.OFAKLPKEPBD(LJOKKHADJFE, NMMILDIJDLE, DEOFNMNBAKN);
	}

	public static async Task<T> GAJCAICABIB<T>(string LJOKKHADJFE) where T : Object
	{
		BDAILGFJFLF<T> CS_0024_003C_003E8__locals3 = new BDAILGFJFLF<T>();
		CS_0024_003C_003E8__locals3.tcs = new TaskCompletionSource<T>();
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<T>(LJOKKHADJFE, (string pathTemp, Object unitObj, object userData) =>
		{
			CS_0024_003C_003E8__locals3.tcs.TrySetResult(unitObj as T);
		});
		return await CS_0024_003C_003E8__locals3.tcs.Task;
	}

	public static T EOOJPPCBNLE<T>(string LJOKKHADJFE) where T : Object
	{
		return Singleton<AHLDGDCHIPA>.Instance.EOOJPPCBNLE<T>(LJOKKHADJFE);
	}

	public static void DEAGFOOGAHP(Object BPNAMLNEDMJ)
	{
		Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(BPNAMLNEDMJ);
	}
}
