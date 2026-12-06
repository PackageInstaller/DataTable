using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Google.Protobuf;

public abstract class GMGHLOGLJHG
{
	private KLNNDCNBIHH CALAGKJPPDG;

	[CompilerGenerated]
	private BBLAAEDENAL OPMHKOOAIGF__BackingField;

	protected IGDEADNNMJH NHIMADMIKGI;

	[CompilerGenerated]
	private int MKCNBGIKMCA__BackingField;

	protected BBLAAEDENAL LBAGFFMFJLC
	{
		[CompilerGenerated]
		get
		{
			return OPMHKOOAIGF__BackingField;
		}
		[CompilerGenerated]
		set
		{
			OPMHKOOAIGF__BackingField = value;
		}
	}

	public int HCJPPENCLFB
	{
		[CompilerGenerated]
		get
		{
			return MKCNBGIKMCA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MKCNBGIKMCA__BackingField = value;
		}
	}

	protected virtual void GDFIIIIBNKO()
	{
	}

	public bool CAKFBLEFPIG()
	{
		if (NHIMADMIKGI == null)
		{
			return true;
		}
		if (NHIMADMIKGI.HNHLPNAPJBI())
		{
			return NHIMADMIKGI.FMPHAGONONG;
		}
		return true;
	}

	private void OALDFGABMCP()
	{
		GDFIIIIBNKO();
	}

	protected abstract void IAEAODFINFO();

	protected virtual void FAHBAIGEDHJ()
	{
	}

	protected GMGHLOGLJHG()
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

	public async Task<global::NBJLOGKMIIH<TRes>> OGFHOPDKPGI<TRes, TReq>(TReq OJONEPKHCFD, FPDPCLKGMJF DPHKIJKNJMH = FPDPCLKGMJF.Auto, float CBJMBGJMGIC = 10f) where TRes : IMessage where TReq : IMessage<TReq>, DJNHOCIIBMF
	{
		ICGIBJMKKJL.JDBICMFCDPD("SendCmdRpc _msg{0}  wait Time {1}  wait{2} unique {3}", typeof(TReq), CBJMBGJMGIC, typeof(TRes), HCJPPENCLFB);
		if (CAKFBLEFPIG())
		{
			return global::NBJLOGKMIIH<TRes>.KPLHPLHKIMB();
		}
		global::NBJLOGKMIIH<TRes> result = await global::MLMAOBNHPNF<TRes, TReq>.HKLHANAMGJN(CBJMBGJMGIC).MOBAJJAEEKK(OJONEPKHCFD, DPHKIJKNJMH);
		if (CAKFBLEFPIG())
		{
			return global::NBJLOGKMIIH<TRes>.KPLHPLHKIMB();
		}
		ICGIBJMKKJL.JDBICMFCDPD("SendCmdRpc _msg{0}  waitResult {1} unique {2} ", typeof(TRes), result.PLDNADKNAIA, HCJPPENCLFB);
		return result;
	}

	protected async Task<(TRes, ADACNNHIHMJ)> CNOMHCCAMCC<TRes>(AFKDMDMGOAJ ANOIBDDJJNP, float CBJMBGJMGIC = 15f) where TRes : IMessage, new()
	{
		ICGIBJMKKJL.JDBICMFCDPD("WaitMainMessage type = {0} waitTime = {1} unique {2}", typeof(TRes), CBJMBGJMGIC, HCJPPENCLFB);
		if (CAKFBLEFPIG())
		{
			return (default, ADACNNHIHMJ.Break);
		}
		(TRes, ADACNNHIHMJ) result = await global::OIGHNONBDDE<TRes>.HKLHANAMGJN(ANOIBDDJJNP, CBJMBGJMGIC).MOBAJJAEEKK();
		if (CAKFBLEFPIG())
		{
			return (default, ADACNNHIHMJ.Break);
		}
		ICGIBJMKKJL.JDBICMFCDPD("WaitMainMessage type = {0} result = {1} unique {2}", typeof(TRes), result.Item2, HCJPPENCLFB);
		return result;
	}

	protected async Task<(DNJBEJGCEKM, ADACNNHIHMJ)> IFIDGDOMIML(uint LPFKPPMABPD, float CBJMBGJMGIC = 15f)
	{
		ICGIBJMKKJL.JDBICMFCDPD("WaitDzClientMessage type = {0} waitTime = {1} unique {2}", LPFKPPMABPD, CBJMBGJMGIC, HCJPPENCLFB);
		if (CAKFBLEFPIG())
		{
			return (null, ADACNNHIHMJ.Break);
		}
		(DNJBEJGCEKM, ADACNNHIHMJ) result = await ENDJLNFPAEE.HKLHANAMGJN(LPFKPPMABPD, CBJMBGJMGIC).MOBAJJAEEKK();
		if (CAKFBLEFPIG())
		{
			return (null, ADACNNHIHMJ.Break);
		}
		ICGIBJMKKJL.JDBICMFCDPD("WaitDzClientMessage type = {0} result = {1} unique {2}", LPFKPPMABPD, result.Item2, HCJPPENCLFB);
		return result;
	}

	private void DGIHJOCHHPA()
	{
		FAHBAIGEDHJ();
	}

	public Task<(BBLAAEDENAL, JBPOEBBEHFG)> DJDHCBOKDCK(BBLAAEDENAL LBAGFFMFJLC, IGDEADNNMJH NHIMADMIKGI)
	{
		this.LBAGFFMFJLC = LBAGFFMFJLC;
		CALAGKJPPDG = KLNNDCNBIHH.HKLHANAMGJN();
		HCJPPENCLFB = NHIMADMIKGI?.HCJPPENCLFB ?? 0;
		this.NHIMADMIKGI = NHIMADMIKGI;
		OALDFGABMCP();
		IAEAODFINFO();
		return CALAGKJPPDG.Task;
	}

	protected void KJFBKFFEHOJ(JBPOEBBEHFG PLDNADKNAIA)
	{
		DGIHJOCHHPA();
		if (NHIMADMIKGI.FMPHAGONONG || !NHIMADMIKGI.HNHLPNAPJBI())
		{
			CALAGKJPPDG.ENPGCOLHLNF(LBAGFFMFJLC, JBPOEBBEHFG.Break);
		}
		else
		{
			CALAGKJPPDG.ENPGCOLHLNF(LBAGFFMFJLC, PLDNADKNAIA);
		}
	}

	protected async Task<(TRes, ADACNNHIHMJ)> LNLCLNHFGMF<TRes>(AFKDMDMGOAJ ANOIBDDJJNP, float CBJMBGJMGIC = 15f) where TRes : IMessage, new()
	{
		ICGIBJMKKJL.JDBICMFCDPD("WaitDzMessage type = {0} waitTime = {1} unique {2}", typeof(TRes), CBJMBGJMGIC, HCJPPENCLFB);
		if (CAKFBLEFPIG())
		{
			return (default, ADACNNHIHMJ.Break);
		}
		(TRes, ADACNNHIHMJ) result = await global::OMJMDGHACFO<TRes>.HKLHANAMGJN(ANOIBDDJJNP, CBJMBGJMGIC).MOBAJJAEEKK();
		if (CAKFBLEFPIG())
		{
			return (default, ADACNNHIHMJ.Break);
		}
		ICGIBJMKKJL.JDBICMFCDPD("WaitDzMessage type = {0} result = {1} unique {2}", typeof(TRes), result.Item2, HCJPPENCLFB);
		return result;
	}
}
