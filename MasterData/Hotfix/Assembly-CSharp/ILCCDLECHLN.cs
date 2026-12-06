using DarkSpace;
using UnityEngine;

public class ILCCDLECHLN : OCFOJOHFIGM
{
	private Transform HPAFCLOADNP;

	public override string GDFKCANJPHO => "DzAttackGodState";

	public override JFMFIBLOPCJ NEEEBMNANPD
	{
		get
		{
			/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
		}
	}

	private bool OGILDJLLLEA(object KLEKEKBHFIK, object KADMGCKFHND)
	{
		DNJBEJGCEKM dNJBEJGCEKM = (DNJBEJGCEKM)KADMGCKFHND;
		Transform nMJPJJGPDDL = dNJBEJGCEKM.JOKJKBCBJAG("CameraFollow") as Transform;
		if (dNJBEJGCEKM.JOKJKBCBJAG("CameraDistance") != null)
		{
			float cameraDistance = (float)dNJBEJGCEKM.JOKJKBCBJAG("CameraDistance");
			PPAGDOHCAHF().m_CameraDistance = cameraDistance;
		}
		MBLPKENIAKM(nMJPJJGPDDL);
		return true;
	}

	private bool EHFHOIMIDMI(object KLEKEKBHFIK, object KADMGCKFHND)
	{
		if (FHBJGJDPGIG.FKKJFMHNPKI != null)
		{
			GameObject gameObject = Object.Instantiate(FHBJGJDPGIG.FKKJFMHNPKI);
			gameObject.transform.SetParent(FHBJGJDPGIG.IDIFDAKBCOE.transform);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.SetActive(value: true);
		}
		return true;
	}

	private bool DGCOFDNPJML(object KLEKEKBHFIK, object KADMGCKFHND)
	{
		GameObject mNCGEGOLCPO = MNCGEGOLCPO;
		float cameraDistance = (float)((DNJBEJGCEKM)KADMGCKFHND).JOKJKBCBJAG("CameraDistance");
		PPAGDOHCAHF().m_CameraDistance = cameraDistance;
		if (mNCGEGOLCPO != null)
		{
			MKPIHHGMKLH(mNCGEGOLCPO);
		}
		return true;
	}

	protected override void BACOJANLEIE()
	{
		base.BACOJANLEIE();
		NIMAJCCANDJ(1110006u, BJJNFFDJHGI);
		NIMAJCCANDJ(1110009u, EHFHOIMIDMI);
		NIMAJCCANDJ(1110007u, OGILDJLLLEA);
		NIMAJCCANDJ(1110008u, DGCOFDNPJML);
		NIMAJCCANDJ(1000062u, FOILFIGDNKA);
	}

	protected override void MADNNPCIJGL(object LCHDHKPOFMB = null)
	{
		base.MADNNPCIJGL(LCHDHKPOFMB);
		DNJBEJGCEKM dNJBEJGCEKM = (DNJBEJGCEKM)LCHDHKPOFMB;
		HPAFCLOADNP.SetParent((Transform)dNJBEJGCEKM.JOKJKBCBJAG("AttackAttacker"));
		if (MNCGEGOLCPO != null)
		{
			CameraShootHelper component = MNCGEGOLCPO.GetComponent<CameraShootHelper>();
			if (component != null)
			{
				component.isSameHeight = true;
				component.outCoverState = BCAIJOKJOAN.kStand;
				component.MPCNKJNKGOL();
			}
		}
		MBLPKENIAKM(HPAFCLOADNP);
		BNNGFBOANFK(0.3f);
	}

	private bool BJJNFFDJHGI(object KLEKEKBHFIK, object KADMGCKFHND)
	{
		//IL_0005: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0007: Stack underflow*/ != 15)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: ldloca 38 (out-of-bounds)*/;
		/*Error near IL_0009: Read out of bounds.*/;
	}

	protected override void OJJAEOOHCKB()
	{
		BNNGFBOANFK(1f);
		base.OJJAEOOHCKB();
	}

	protected override void FFCKIDCPOGO()
	{
		base.FFCKIDCPOGO();
		HPAFCLOADNP = INEMMMDIKIL.JOJECJKDEOF(DarkGameRoot.Ins.OtherRoot, "DzAttackCameraAttackerTrans").transform;
		POKNMPLHGLK(1110006u, BJJNFFDJHGI);
		POKNMPLHGLK(1110009u, EHFHOIMIDMI);
		POKNMPLHGLK(1110007u, OGILDJLLLEA);
		POKNMPLHGLK(1110008u, DGCOFDNPJML);
		POKNMPLHGLK(1000062u, FOILFIGDNKA);
	}

	private bool FOILFIGDNKA(object KLEKEKBHFIK, object KADMGCKFHND)
	{
		//IL_0005: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0007: Stack underflow*/ != 15)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: ldloca 38 (out-of-bounds)*/;
		/*Error near IL_0009: Read out of bounds.*/;
	}
}
