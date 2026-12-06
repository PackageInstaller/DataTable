using System.Threading.Tasks;
using CommonFrameWork;
using Google.Protobuf;

public sealed class MLMAOBNHPNF<TRes, TReq> : TaskCompletionSource<global::NBJLOGKMIIH<TRes>> where TRes : IMessage where TReq : IMessage<TReq>, DJNHOCIIBMF
{
	private AJKNCHEJGEA ILBNNHMLDAB;

	private float CBJMBGJMGIC = 15f;

	private bool CAONMHFOAIP;

	private async void IMNJBJHMEPB(TReq KDGDMMJAFJI, FPDPCLKGMJF DPHKIJKNJMH = FPDPCLKGMJF.Auto)
	{
		(TRes, OOBABDMOAKP) tuple = await KDGDMMJAFJI.OGFHOPDKPGI<TRes, TReq>(DPHKIJKNJMH);
		MPNPPIOIKNI(tuple.Item1, tuple.Item2);
	}

	private void MHEEICBDOEE()
	{
		ILBNNHMLDAB?.OFCHJEBIIKP();
	}

	public MLMAOBNHPNF(float CBJMBGJMGIC = 5f)
	{
		this.CBJMBGJMGIC = CBJMBGJMGIC;
	}

	private void CFGJPNICHCK()
	{
		ILBNNHMLDAB?.OFCHJEBIIKP();
		ILBNNHMLDAB = Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(CBJMBGJMGIC, CMHOFBFGILH);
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

	public static global::MLMAOBNHPNF<TRes, TReq> HKLHANAMGJN(float CBJMBGJMGIC = 5f)
	{
		return new global::MLMAOBNHPNF<TRes, TReq>(CBJMBGJMGIC);
	}

	private void CMHOFBFGILH(object IMBDBDFDNLH)
	{
		ENPGCOLHLNF(global::NBJLOGKMIIH<TRes>.KGAONJPHPMN());
	}

	private void MPNPPIOIKNI(TRes DCAPJGFNDFA, OOBABDMOAKP CLPIBAHMDDP)
	{
		ENPGCOLHLNF(global::NBJLOGKMIIH<TRes>.ONNHICLFOJH(DCAPJGFNDFA, CLPIBAHMDDP));
	}

	public Task<global::NBJLOGKMIIH<TRes>> MOBAJJAEEKK(TReq KDGDMMJAFJI, FPDPCLKGMJF DPHKIJKNJMH = FPDPCLKGMJF.Auto)
	{
		CFGJPNICHCK();
		IMNJBJHMEPB(KDGDMMJAFJI, DPHKIJKNJMH);
		return Task;
	}
}
