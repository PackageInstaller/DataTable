using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Google.Protobuf;

public abstract class CKDBPNGOEDK
{
	private bool DLPCHCIPPHI;

	private CancellationTokenSource FGLCPIKICMK;

	private GAONMHOIAJJ CALAGKJPPDG;

	[CompilerGenerated]
	private AKOHCGHMNLA OPMHKOOAIGF__BackingField;

	protected ACKKGDBNILK NHIMADMIKGI;

	[CompilerGenerated]
	private int MKCNBGIKMCA__BackingField;

	protected AKOHCGHMNLA LBAGFFMFJLC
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

	protected abstract void IAEAODFINFO();

	private void DGIHJOCHHPA()
	{
		FAHBAIGEDHJ();
	}

	protected async Task<(TRes, ADACNNHIHMJ)> CNOMHCCAMCC<TRes>(AFKDMDMGOAJ ANOIBDDJJNP, float CBJMBGJMGIC = 15f) where TRes : IMessage, new()
	{
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
		{
			ICGIBJMKKJL.JDBICMFCDPD("WaitMainMessage type = {0} waitTime = {1} unique {2}", typeof(TRes), CBJMBGJMGIC, HCJPPENCLFB);
		}
		if (CAKFBLEFPIG())
		{
			return (default, ADACNNHIHMJ.Break);
		}
		(TRes, ADACNNHIHMJ) result = await global::OIGHNONBDDE<TRes>.HKLHANAMGJN(ANOIBDDJJNP, CBJMBGJMGIC).MOBAJJAEEKK();
		if (CAKFBLEFPIG())
		{
			return (default, ADACNNHIHMJ.Break);
		}
		if (result.Item2 != ADACNNHIHMJ.Success || IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
		{
			ICGIBJMKKJL.JDBICMFCDPD("WaitMainMessage type = {0} result = {1} unique {2}", typeof(TRes), result.Item2, HCJPPENCLFB);
		}
		return result;
	}

	protected CKDBPNGOEDK()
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
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
		{
			ICGIBJMKKJL.JDBICMFCDPD("SendCmdRpc _msg{0}  wait Time {1}  wait{2} unique {3}", typeof(TReq), CBJMBGJMGIC, typeof(TRes), HCJPPENCLFB);
		}
		if (CAKFBLEFPIG())
		{
			return global::NBJLOGKMIIH<TRes>.KPLHPLHKIMB();
		}
		global::NBJLOGKMIIH<TRes> result = ((DPHKIJKNJMH != FPDPCLKGMJF.DarkZone) ? (await global::MLMAOBNHPNF<TRes, TReq>.HKLHANAMGJN(CBJMBGJMGIC).MOBAJJAEEKK(OJONEPKHCFD, DPHKIJKNJMH)) : (await global::MPEALCCNBDI<TRes, TReq>.HKLHANAMGJN(CBJMBGJMGIC).MOBAJJAEEKK(OJONEPKHCFD)));
		if (CAKFBLEFPIG())
		{
			return global::NBJLOGKMIIH<TRes>.KPLHPLHKIMB();
		}
		if (result.PLDNADKNAIA != ADACNNHIHMJ.Success || IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
		{
			ICGIBJMKKJL.JDBICMFCDPD("SendCmdRpc _msg{0}  waitResult {1} unique {2} ", typeof(TRes), result.PLDNADKNAIA, HCJPPENCLFB);
		}
		return result;
	}

	public Task<(AKOHCGHMNLA, JIOHDAJHPIN)> DJDHCBOKDCK(AKOHCGHMNLA LBAGFFMFJLC, ACKKGDBNILK NHIMADMIKGI)
	{
		this.LBAGFFMFJLC = LBAGFFMFJLC;
		CALAGKJPPDG = GAONMHOIAJJ.HKLHANAMGJN();
		HCJPPENCLFB = NHIMADMIKGI?.HCJPPENCLFB ?? 0;
		this.NHIMADMIKGI = NHIMADMIKGI;
		OALDFGABMCP();
		IAEAODFINFO();
		return CALAGKJPPDG.Task;
	}

	protected async Task<(TRes, ADACNNHIHMJ)> LHECAAGFDDA<TRes>(AFKDMDMGOAJ ANOIBDDJJNP, float CBJMBGJMGIC = 15f) where TRes : IMessage, new()
	{
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
		{
			ICGIBJMKKJL.JDBICMFCDPD("WaitDzMessage type = {0} waitTime = {1} unique {2}", typeof(TRes), CBJMBGJMGIC, HCJPPENCLFB);
		}
		if (CAKFBLEFPIG())
		{
			return (default, ADACNNHIHMJ.Break);
		}
		(TRes, ADACNNHIHMJ) result = await global::JLGPLDFBPHO<TRes>.HKLHANAMGJN(ANOIBDDJJNP, CBJMBGJMGIC).MOBAJJAEEKK();
		if (CAKFBLEFPIG())
		{
			return (default, ADACNNHIHMJ.Break);
		}
		if (result.Item2 != ADACNNHIHMJ.Success || IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
		{
			ICGIBJMKKJL.JDBICMFCDPD("WaitDzMessage type = {0} result = {1} unique {2}", typeof(TRes), result.Item2, HCJPPENCLFB);
		}
		return result;
	}

	protected async Task<(DNJBEJGCEKM, ADACNNHIHMJ)> GMJDLPCGECB(uint LPFKPPMABPD, float CBJMBGJMGIC = 15f)
	{
		if (IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
		{
			ICGIBJMKKJL.JDBICMFCDPD("WaitDzClientMessage type = {0} waitTime = {1} unique {2}", LPFKPPMABPD, CBJMBGJMGIC, HCJPPENCLFB);
		}
		if (CAKFBLEFPIG())
		{
			return (null, ADACNNHIHMJ.Break);
		}
		(DNJBEJGCEKM, ADACNNHIHMJ) result = await GBMIOFMKBHM.HKLHANAMGJN(LPFKPPMABPD, CBJMBGJMGIC).MOBAJJAEEKK();
		if (CAKFBLEFPIG())
		{
			return (null, ADACNNHIHMJ.Break);
		}
		if (result.Item2 != ADACNNHIHMJ.Success || IAFIIOHONGP.FMHDOCKNKHF(PHKAHFNPBKO.Match))
		{
			ICGIBJMKKJL.JDBICMFCDPD("WaitDzClientMessage type = {0} result = {1} unique {2}", LPFKPPMABPD, result.Item2, HCJPPENCLFB);
		}
		return result;
	}

	protected virtual void GDFIIIIBNKO()
	{
	}

	private void OALDFGABMCP()
	{
		GDFIIIIBNKO();
	}

	protected void KJFBKFFEHOJ(JIOHDAJHPIN PLDNADKNAIA)
	{
		DGIHJOCHHPA();
		if (NHIMADMIKGI.FMPHAGONONG || !NHIMADMIKGI.HNHLPNAPJBI())
		{
			CALAGKJPPDG.ENPGCOLHLNF(LBAGFFMFJLC, JIOHDAJHPIN.Break);
		}
		else
		{
			CALAGKJPPDG.ENPGCOLHLNF(LBAGFFMFJLC, PLDNADKNAIA);
		}
	}

	protected virtual void FAHBAIGEDHJ()
	{
	}
}
