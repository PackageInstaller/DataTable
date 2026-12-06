using System.Net.Sockets;
using System.Threading;

public class PPJLGCELKKJ
{
	private Thread NMKJPDOGMEE;

	private bool MIHACMKLJDD;

	private object HKLAFLGFJND;

	private NetworkStream GLMMNBOABOJ;

	protected NetworkStream DOLEJHAGPHH => GLMMNBOABOJ;

	public void Start()
	{
		NMKJPDOGMEE.Start(this);
	}

	protected virtual void DILFPGIMHLH()
	{
	}

	public void DMGJGNEMODA()
	{
		NMKJPDOGMEE.Join();
	}

	public void GIAKJGIEOLC()
	{
		lock (HKLAFLGFJND)
		{
			MIHACMKLJDD = true;
		}
	}

	public PPJLGCELKKJ(NetworkStream MLJAAIOBKGA)
	{
		GLMMNBOABOJ = MLJAAIOBKGA;
		NMKJPDOGMEE = new Thread(HOGOFKLIFPH);
		MIHACMKLJDD = false;
		HKLAFLGFJND = new object();
	}

	protected static void HOGOFKLIFPH(object BPNAMLNEDMJ)
	{
		((PPJLGCELKKJ)BPNAMLNEDMJ).DILFPGIMHLH();
	}

	protected bool PABMKPNONGL()
	{
		lock (HKLAFLGFJND)
		{
			return MIHACMKLJDD;
		}
	}
}
