namespace RootMotion.FinalIK;

public abstract class IK : SolverManager
{
	protected override void PEDJIJHHONO()
	{
		if (!DHGJKKAFHDN().initiated)
		{
			MDOINGLALGO();
		}
		if (DHGJKKAFHDN().initiated)
		{
			DHGJKKAFHDN().Update();
		}
	}

	protected abstract void NBIJGMAGKOP();

	protected abstract void IAJOOEPBCPK();

	public abstract IKSolver DHGJKKAFHDN();

	protected override void MDOINGLALGO()
	{
		if (!DHGJKKAFHDN().initiated)
		{
			DHGJKKAFHDN().DIJEBFFMCGA(transform);
		}
	}

	protected override void KGADBPEOJDC()
	{
		if (DHGJKKAFHDN().initiated)
		{
			DHGJKKAFHDN().KGADBPEOJDC();
		}
	}
}
