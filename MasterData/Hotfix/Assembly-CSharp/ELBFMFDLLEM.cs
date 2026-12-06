using Cinemachine;
using CommonFrameWork;
using UnityEngine;

public abstract class ELBFMFDLLEM : JEDDCELOEPH.CLFPKNOMCEK
{
	private const string GEPGONNMGBP = "MoveWSkill";

	private HCMEGELGGDA CEFINEHAJDF;

	protected int MAHOGCMFOPB;

	protected override void KKKPJAHDADK()
	{
		base.KKKPJAHDADK();
		FAAEJELHCGO(CEFINEHAJDF);
	}

	protected abstract bool NIFOIDENHAG(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB);

	private void OHFGKNJEBCH(Transform[] FCCLKAPJDNH)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Invalid comparison between Unknown and I8
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Invalid comparison between Unknown and F8
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error near IL_0002: Not a type handle*/;
		}
		if (/*Error near IL_0051: Stack underflow*/ < /*Error near IL_0051: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((long)/*Error near IL_0055: Stack underflow*/ <= (long)checked((ulong)unchecked(/*Error near IL_0052: Stack underflow*/ + /*Error near IL_0052: Stack underflow*/)))
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_005a: Stack underflow*/ < /*Error near IL_005a: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_005f: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0061: Stack underflow*/ > /*Error near IL_0061: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0063: Stack underflow*/ <= /*Error near IL_0063: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_003F val = /*Error near IL_0064: Stack underflow*/% /*Error near IL_0064: Stack underflow*/;
		if ((double)/*Error near IL_0066: Stack underflow*/ <= ((double[])/*Error near IL_0065: Stack underflow*/)[val])
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0067: Stack underflow*/ != 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0069: Stack underflow*/ <= /*Error near IL_0069: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error: End of method reached without returning.*/;
	}

	protected abstract bool AJFMBHNLFKD(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB);

	public override void CKJMPBMDOBD(FLJEKFHPFPE IAGHNCKEIFD)
	{
		IAGHNCKEIFD.GEMNPCKGAIA("MoveWSkill", JEDDCELOEPH.LLNNCAOGNGA * 2);
	}

	public override void LKOLLIOIEBI(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, float LPEDLCHNPJK, float AANEOANGHGB)
	{
		base.LKOLLIOIEBI(FFFGAJGEOLP, LPEDLCHNPJK, AANEOANGHGB);
		if (CEFINEHAJDF != null)
		{
			KDBEGGHAILI(CEFINEHAJDF);
			int bJEEFAMCJLI = KBEBLHEANKM.KAELPOHMDKC();
			Vector3 vector = new Vector3((float)LKPKEOCIFAI.CAHFMCNKGKL.EANKNFAMDGB[0], (float)LKPKEOCIFAI.CAHFMCNKGKL.EANKNFAMDGB[1], (float)LKPKEOCIFAI.CAHFMCNKGKL.EANKNFAMDGB[2]);
			KAIDDJKKLGA(vector * 0.5f, bJEEFAMCJLI);
		}
	}

	public override void GDFIIIIBNKO(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object LCHDHKPOFMB = null)
	{
		DNJBEJGCEKM dNJBEJGCEKM = LCHDHKPOFMB as DNJBEJGCEKM;
		CEFINEHAJDF = dNJBEJGCEKM.PGLIFEADPLM as HCMEGELGGDA;
		NKHLABCOKNA nKHLABCOKNA = dNJBEJGCEKM.NGKDJOAJPGD as NKHLABCOKNA;
		MAHOGCMFOPB = nKHLABCOKNA.HCJPPENCLFB;
		Vector3 position = nKHLABCOKNA.JNJPFNCPPEP.BLHBGEOOKFB();
		if (nKHLABCOKNA.JNJPFNCPPEP.KALMAAAPHMK(CEFINEHAJDF.GPNEDNDNELJ))
		{
			position = Singleton<OGNDAJIEOHA>.Instance.IMGJCKONECM.JINMJKMEGOE.EFNOKNLJFLE(nKHLABCOKNA.ADAMADEHEIE).DNDDFBCEICN;
		}
		CFKGNJFCCFB(MKJAGHBNNEC("MoveWSkill", 3));
		CinemachineTransposer cinemachineComponent = AIMBMNHBDAE.GetCinemachineComponent<CinemachineTransposer>();
		if (cinemachineComponent != null)
		{
			Vector3 followOffset = DOOKJHKEONF.LBJAPELKOGO();
			cinemachineComponent.m_FollowOffset = followOffset;
		}
		Transform transform = HPNEGFGKGCA.transform.Find("CameraTarget");
		if (transform == null)
		{
			transform = new GameObject("CameraTarget").transform;
			transform.SetParent(HPNEGFGKGCA.transform);
		}
		position.y = CEFINEHAJDF.AEMIODFJKKJ.BMPKMJAHGJB.y;
		transform.position = position;
		Transform[] fCCLKAPJDNH = new Transform[2]
		{
			CEFINEHAJDF.JEMOHMDKCNI.BIMLIPCAPBJ,
			transform
		};
		OHFGKNJEBCH(fCCLKAPJDNH);
		base.GDFIIIIBNKO(FFFGAJGEOLP, LCHDHKPOFMB);
	}

	public override void FAGHHFMMNLH(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP)
	{
		base.FAGHHFMMNLH(FFFGAJGEOLP);
		POKNMPLHGLK(221025u, FKKJKBJACMK);
		POKNMPLHGLK(78u, AJFMBHNLFKD);
		POKNMPLHGLK(41u, NIFOIDENHAG);
	}

	protected abstract bool FKKJKBJACMK(global::HNKLHDJFJJL<HGIFCJABNKJ> FFFGAJGEOLP, object KLEKEKBHFIK, object LCHDHKPOFMB);
}
