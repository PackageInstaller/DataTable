using System;
using CommonFrameWork;
using Google.Protobuf;

public class OIGHNONBDDE<T> : global::FMJFPGHPHGL<T, AFKDMDMGOAJ> where T : IMessage, new()
{
	protected override Action<AFKDMDMGOAJ, Action<T>> DPAMEBHAGGO => Singleton<OLOPEGPBALI>.Instance.LAJFHCIHOJL;

	protected override Action<AFKDMDMGOAJ, Action<T>> CJNPPIHCOJN => Singleton<OLOPEGPBALI>.Instance.GGBAEPMBPOH;

	public static global::OIGHNONBDDE<T> HKLHANAMGJN(AFKDMDMGOAJ JLPJEIKAPBO, float CBJMBGJMGIC = 5f)
	{
		return new global::OIGHNONBDDE<T>(JLPJEIKAPBO, CBJMBGJMGIC);
	}

	public OIGHNONBDDE(AFKDMDMGOAJ JLPJEIKAPBO, float CBJMBGJMGIC = 5f)
		: base(JLPJEIKAPBO, CBJMBGJMGIC)
	{
	}
}
