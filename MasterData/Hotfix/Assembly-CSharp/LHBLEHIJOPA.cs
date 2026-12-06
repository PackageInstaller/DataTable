using System.IO;
using System.Threading;

public class LHBLEHIJOPA : JCOLJOKIMOK
{
	private CancellationTokenSource DHMIKGOMCNN;

	private string KBILGOKHGNM;

	private readonly string IJPCFAJHONE = "Version_Ex1.bin";

	private CDBNACFAIOK NJKOELJKOJL;

	private void LPJKODEMDFM(object BPHHALPPCME)
	{
		if (!((CancellationToken)BPHHALPPCME).IsCancellationRequested)
		{
			DDDLCOPCDDI dDDLCOPCDDI = new DDDLCOPCDDI();
			dDDLCOPCDDI.MPCNKJNKGOL(KBILGOKHGNM, IJPCFAJHONE);
			NJKOELJKOJL.IEABPMICAFK(dDDLCOPCDDI);
			NJGKICPJIHN = true;
		}
	}

	public override void Start()
	{
		NJGKICPJIHN = false;
		KBILGOKHGNM = Path.Combine(FFHMEDHDOCG.AFCJHBHEIOE(), FFHMEDHDOCG.MKPLGHLIBOA).TrimEnd('/');
		DHMIKGOMCNN = new CancellationTokenSource();
		ThreadPool.QueueUserWorkItem(LPJKODEMDFM, DHMIKGOMCNN.Token);
	}

	public override void GCOIBHGFMOC()
	{
		if (DHMIKGOMCNN != null)
		{
			DHMIKGOMCNN.Cancel();
			DHMIKGOMCNN = null;
		}
	}

	public LHBLEHIJOPA(CDBNACFAIOK DFMAEDJANGP)
	{
		NJKOELJKOJL = DFMAEDJANGP;
	}
}
