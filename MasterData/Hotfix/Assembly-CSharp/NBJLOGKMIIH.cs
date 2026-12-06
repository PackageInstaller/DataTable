using Google.Protobuf;

public struct NBJLOGKMIIH<TRes> where TRes : IMessage
{
	public ADACNNHIHMJ PLDNADKNAIA;

	public TRes DCAPJGFNDFA;

	public OOBABDMOAKP CLPIBAHMDDP;

	public static global::NBJLOGKMIIH<TRes> KPLHPLHKIMB()
	{
		return new global::NBJLOGKMIIH<TRes>
		{
			PLDNADKNAIA = ADACNNHIHMJ.Failed,
			DCAPJGFNDFA = default,
			CLPIBAHMDDP = OOBABDMOAKP.Failed
		};
	}

	public bool MBMAABPMKGO()
	{
		if (CLPIBAHMDDP == OOBABDMOAKP.Success)
		{
			return PLDNADKNAIA == ADACNNHIHMJ.Success;
		}
		return false;
	}

	public static global::NBJLOGKMIIH<TRes> KGAONJPHPMN()
	{
		return new global::NBJLOGKMIIH<TRes>
		{
			PLDNADKNAIA = ADACNNHIHMJ.TimeOut,
			DCAPJGFNDFA = default,
			CLPIBAHMDDP = OOBABDMOAKP.Failed
		};
	}

	public static global::NBJLOGKMIIH<TRes> ONNHICLFOJH(TRes DCAPJGFNDFA, OOBABDMOAKP CLPIBAHMDDP)
	{
		return new global::NBJLOGKMIIH<TRes>
		{
			PLDNADKNAIA = ADACNNHIHMJ.Success,
			DCAPJGFNDFA = DCAPJGFNDFA,
			CLPIBAHMDDP = CLPIBAHMDDP
		};
	}
}
