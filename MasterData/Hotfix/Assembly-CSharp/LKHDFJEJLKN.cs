using UnityEngine;

public class LKHDFJEJLKN
{
	protected bool KKJJGIDIOMJ;

	protected int BNFJNMAKFFL;

	protected LCHPLGBEKHB HHDDMLLADDO;

	protected Vector3 AMKGLNMALMM = Vector3.zero;

	protected Vector3 GMIODNOHGGO = Vector3.zero;

	protected Vector3 CNKHCHPJMHL = Vector3.zero;

	protected HCMEGELGGDA GLNAJEAAJBF;

	protected float DFNAGMIALDP;

	protected float JFNBJFAJAMM;

	protected float KBEOKPDACDL;

	protected NCEJILIKNJJ DBGCKOMHACP;

	protected bool BDAPPJECCKL()
	{
		return KBEOKPDACDL >= DFNAGMIALDP;
	}

	public virtual bool Update(float IGLCDMCNDAO)
	{
		KBEOKPDACDL += IGLCDMCNDAO;
		if (KKJJGIDIOMJ)
		{
			return false;
		}
		if (HHDDMLLADDO.DPPEDLPDOOC())
		{
			KKJJGIDIOMJ = true;
			return false;
		}
		if (!HHDDMLLADDO.MNJCDHPHIBP(GLNAJEAAJBF.EELCGOKKNAE))
		{
			return false;
		}
		return true;
	}

	public LKHDFJEJLKN(NCEJILIKNJJ CFIEIDCKLDD)
	{
		KKJJGIDIOMJ = false;
		KBEOKPDACDL = 0f;
		DBGCKOMHACP = CFIEIDCKLDD;
		GLNAJEAAJBF = CFIEIDCKLDD.CHOJAILHNIJ;
		CNKHCHPJMHL = CFIEIDCKLDD.OHILDPHIANB;
		GMIODNOHGGO = CFIEIDCKLDD.DAHFJLHPDGL;
		AMKGLNMALMM = CNKHCHPJMHL - GMIODNOHGGO;
		if (CNKHCHPJMHL.x != GMIODNOHGGO.x && CNKHCHPJMHL.z != GMIODNOHGGO.z)
		{
			GLNAJEAAJBF.AEMIODFJKKJ.KEDKDBNFCJF = new Vector3(AMKGLNMALMM.x, 0f, AMKGLNMALMM.z).normalized;
		}
		CAHHANAPPPC();
	}

	private void CAHHANAPPPC()
	{
		HHDDMLLADDO = new LCHPLGBEKHB(BNFJNMAKFFL);
	}

	public virtual bool CHBHOPHEGHL()
	{
		return KKJJGIDIOMJ;
	}
}
