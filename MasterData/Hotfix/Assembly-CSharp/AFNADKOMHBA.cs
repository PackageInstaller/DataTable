using System.Threading.Tasks;
using CommonFrameWork;
using UnityEngine;

public class AFNADKOMHBA<T> : TaskCompletionSource<T> where T : Object
{
	public AFNADKOMHBA()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Invalid branch target*/;
	}

	private void IJJMHNIAMIN(string LJOKKHADJFE, Object PDPDNNHGBML, object KADMGCKFHND)
	{
		TrySetResult((T)PDPDNNHGBML);
	}

	public static global::AFNADKOMHBA<T> HKLHANAMGJN()
	{
		return new global::AFNADKOMHBA<T>();
	}

	public Task<T> HOHODDAMJKK(string BEDLNMOFOIA)
	{
		Singleton<AHLDGDCHIPA>.Instance.GAJCAICABIB<T>(BEDLNMOFOIA, IJJMHNIAMIN);
		return Task;
	}

	public Task<T> LGMHJJHIJIC(string BEDLNMOFOIA)
	{
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(BEDLNMOFOIA, IJJMHNIAMIN);
		return Task;
	}
}
