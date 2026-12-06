using UnityEngine;

public class JDCPNAIDNIJ : JIIDFEPFEID
{
	private Transform HGMAHLODPOA;

	public bool KECJMKKCOHG;

	public float IPAOLFCEGBI;

	public PBAMHJACCDI COMKBFNLMBJ;

	private void CEDGMMGKKFF()
	{
		DNJBEJGCEKM dNJBEJGCEKM = new DNJBEJGCEKM(1110007u, null);
		if (HGMAHLODPOA != null)
		{
			dNJBEJGCEKM.LDLOOKIHCMO("CameraFollow", HGMAHLODPOA);
		}
		else
		{
			ICGIBJMKKJL.HCACLDKOOCC("[B_LOG] 攻击表演. 攻击者表现层丢失");
		}
		if (KECJMKKCOHG)
		{
			dNJBEJGCEKM.LDLOOKIHCMO("CameraDistance", IPAOLFCEGBI);
		}
		dNJBEJGCEKM.LOICCCNFFCA();
	}

	protected override void MHEEICBDOEE()
	{
	}

	protected override void HEDCNIKFCDC()
	{
		switch (COMKBFNLMBJ)
		{
		case PBAMHJACCDI.MoveToAttack:
			HGMAHLODPOA = HPEIKBOCHAI.MFNJDMDKFLP.DIMLPEDMIBI.FMFKPIGFEJD;
			break;
		case PBAMHJACCDI.MoveToDefend:
			HGMAHLODPOA = HPEIKBOCHAI.CJFMKBOELMI.DIMLPEDMIBI.FMFKPIGFEJD;
			break;
		}
		if (HGMAHLODPOA != null)
		{
			DNJBEJGCEKM dNJBEJGCEKM = new DNJBEJGCEKM(1110005u, null);
			dNJBEJGCEKM.LDLOOKIHCMO("AttackAttacker", HGMAHLODPOA);
			dNJBEJGCEKM.LOICCCNFFCA();
		}
		CEDGMMGKKFF();
	}

	public JDCPNAIDNIJ()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0004: Stack underflow*/ <= /*Error near IL_0004: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ >= /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}
}
