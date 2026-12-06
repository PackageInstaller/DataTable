using System.Threading.Tasks;
using CommonFrameWork;
using Google.Protobuf;
using LogEngine;

public sealed class MPEALCCNBDI<TRes, TReq> : TaskCompletionSource<global::NBJLOGKMIIH<TRes>> where TRes : IMessage where TReq : IMessage<TReq>, DJNHOCIIBMF
{
	private AJKNCHEJGEA ILBNNHMLDAB;

	private float CBJMBGJMGIC;

	private bool CAONMHFOAIP;

	private void CFGJPNICHCK()
	{
		ILBNNHMLDAB?.OFCHJEBIIKP();
		ILBNNHMLDAB = Singleton<GIFAMAJJIJH>.Instance.JGLPFCOJFHL(CBJMBGJMGIC, CMHOFBFGILH);
	}

	private void MHEEICBDOEE()
	{
		ILBNNHMLDAB?.OFCHJEBIIKP();
	}

	private async void IMNJBJHMEPB(TReq KDGDMMJAFJI)
	{
		(TRes, OOBABDMOAKP) tuple = await BNDGGPJEFLA.OGFHOPDKPGI<TRes, TReq>(KDGDMMJAFJI);
		MPNPPIOIKNI(tuple.Item1, tuple.Item2);
	}

	public void ENPGCOLHLNF(global::NBJLOGKMIIH<TRes> PLDNADKNAIA)
	{
		if (!CAONMHFOAIP)
		{
			MHEEICBDOEE();
			SetResult(PLDNADKNAIA);
			CAONMHFOAIP = true;
		}
	}

	public MPEALCCNBDI(float CBJMBGJMGIC = 5f)
	{
		this.CBJMBGJMGIC = CBJMBGJMGIC;
	}

	private void CMHOFBFGILH(object IMBDBDFDNLH)
	{
		ENPGCOLHLNF(global::NBJLOGKMIIH<TRes>.KGAONJPHPMN());
	}

	public static global::MPEALCCNBDI<TRes, TReq> HKLHANAMGJN(float CBJMBGJMGIC = 5f)
	{
		return new global::MPEALCCNBDI<TRes, TReq>(CBJMBGJMGIC);
	}

	public Task<global::NBJLOGKMIIH<TRes>> MOBAJJAEEKK(TReq KDGDMMJAFJI)
	{
		CFGJPNICHCK();
		IMNJBJHMEPB(KDGDMMJAFJI);
		return Task;
	}

	private void MPNPPIOIKNI(TRes DCAPJGFNDFA, OOBABDMOAKP CLPIBAHMDDP)
	{
		if (DCAPJGFNDFA == null || CLPIBAHMDDP != OOBABDMOAKP.Success)
		{
			LoggerHelper.Error(string.Format("[RPC诊断] DarKov通道收包异常 期望={0} res={1} code={2}", typeof(TRes).Name, (DCAPJGFNDFA == null) ? "null" : "非空", CLPIBAHMDDP));
		}
		ENPGCOLHLNF(global::NBJLOGKMIIH<TRes>.ONNHICLFOJH(DCAPJGFNDFA, CLPIBAHMDDP));
	}
}
