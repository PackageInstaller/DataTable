using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Framework.Model;
using LogEngine;
using UI._3DModel.FacilityBarrack;
using UnityEngine;

public class KCENHOEGADB : PAKFDMOIIFN
{
	[CompilerGenerated]
	private sealed class NMIALOKBMNK
	{
		public GameObject effect;

		public NMIALOKBMNK()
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

		internal void LDDGEBCAJDC(object o)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(effect);
		}
	}

	private GameObject LGOIFCPHGNC;

	public uint EFGNEKBGPIA;

	public static string OFLGBMBBNOO = "Effect_sum/Other/EFF_Command_Character_Switch";

	private RuntimeAnimatorController CLMKLEDIBCO;

	private Animator LKBBDLNLGKD;

	[CompilerGenerated]
	private void CMKBHFGNMDG(string LJOKKHADJFE, Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		if (!(BPNAMLNEDMJ != null))
		{
			return;
		}
		base.LJOKKHADJFE = LJOKKHADJFE;
		LLJMDMEOLKJ = BPNAMLNEDMJ as GameObject;
		LLJMDMEOLKJ = LLJMDMEOLKJ;
		KBEBLHEANKM.CKHENGIOEJI(LLJMDMEOLKJ.transform, KBEBLHEANKM.HFBHJCMDEBI);
		JBBIPFANPKH?.Invoke(this);
		PJBCOFBLBLL();
		ALKPHMHCNPG();
		LKBBDLNLGKD = LLJMDMEOLKJ.GetComponent<Animator>();
		if (LKBBDLNLGKD != null)
		{
			HBNAENDIDKG hBNAENDIDKG = HOMJKCMHFCE.NMLFEMACNPN(GHOANJEJADK);
			CLMKLEDIBCO = Singleton<JIHMNDGPNMF>.Instance.IFCJHMEBKND(hBNAENDIDKG.OIHEGFCFBPG);
			if (CLMKLEDIBCO != null)
			{
				LKBBDLNLGKD.runtimeAnimatorController = CLMKLEDIBCO;
			}
		}
	}

	private void OJKBDANOAGH()
	{
		if (LGOIFCPHGNC == null || LLJMDMEOLKJ == null)
		{
			return;
		}
		HBNAENDIDKG hBNAENDIDKG = HOMJKCMHFCE.NMLFEMACNPN(GHOANJEJADK);
		AGOJPOMBPDK aGOJPOMBPDK = (AGOJPOMBPDK)hBNAENDIDKG.FMBAAGGNHHN;
		LODCustomGroup component = LLJMDMEOLKJ.GetComponent<LODCustomGroup>();
		if (hBNAENDIDKG.JLDINKFOIDK == 2)
		{
			List<Renderer> list = CMHOPOPCEID.ENLBOFHCEDO(LLJMDMEOLKJ, LGOIFCPHGNC, KAEODKBHCMG: false);
			if (component != null)
			{
				component.MLMEEEDKBPA(DEGIKJNDPNE: true);
			}
			if (list != null)
			{
				foreach (Renderer item in list)
				{
					OCPKOJOMJJE.IBHLNCGFODE(item.gameObject, KBEBLHEANKM.HFBHJCMDEBI, DEGIKJNDPNE: true);
				}
			}
		}
		else
		{
			FMNOBCJOIOC = LLJMDMEOLKJ.GetComponent<ModelLgpBehaviour>();
			if (aGOJPOMBPDK == AGOJPOMBPDK.eLeft)
			{
				Transform transform = FMNOBCJOIOC.EDMBEPIGOKE(PIMILFHPNJI.LeftHandNode);
				if (transform != null)
				{
					LGOIFCPHGNC.transform.parent = transform;
					LGOIFCPHGNC.transform.localPosition = Vector3.zero;
					LGOIFCPHGNC.transform.localRotation = Quaternion.identity;
				}
				else
				{
					LoggerHelper.Error("错误的父节点！");
				}
			}
			if (aGOJPOMBPDK == AGOJPOMBPDK.eRight)
			{
				Transform transform2 = FMNOBCJOIOC.EDMBEPIGOKE(PIMILFHPNJI.RightHandNode);
				if (transform2 != null)
				{
					LGOIFCPHGNC.transform.parent = transform2;
					LGOIFCPHGNC.transform.localPosition = Vector3.zero;
					LGOIFCPHGNC.transform.localRotation = Quaternion.identity;
				}
				else
				{
					LoggerHelper.Error("错误的父节点！");
				}
			}
		}
		if (null != component)
		{
			component.FMIGCLBEFLP(0, BOGLNCMNGGG: false);
			component.FOILKELLMPC(0);
		}
		LKBBDLNLGKD?.Rebind();
	}

	private void PJBCOFBLBLL()
	{
		if (!BFANDOFGJBP)
		{
			return;
		}
		PCODPEIDJAH pCODPEIDJAH = HOMJKCMHFCE.JCJLGIDCOMG(GHOANJEJADK);
		EJNIMGOPKGL dataById = LKPKEOCIFAI.DGINJBPBGEM.GetDataById(pCODPEIDJAH.GNENGMCHKGN);
		Singleton<JIHMNDGPNMF>.Instance.CIALDILCLKN(dataById.GCHBLPNDOLC, (string LJOKKHADJFE, Object BPNAMLNEDMJ, object LCHDHKPOFMB) =>
		{
			if (BPNAMLNEDMJ != null)
			{
				base.LJOKKHADJFE = LJOKKHADJFE;
				LGOIFCPHGNC = BPNAMLNEDMJ as GameObject;
			}
			OJKBDANOAGH();
		});
	}

	public override void GHHMGPGKEBD()
	{
		base.GHHMGPGKEBD();
		Singleton<JIHMNDGPNMF>.Instance.EOHFFFHFAKI(HOMJKCMHFCE.NMLFEMACNPN(EFGNEKBGPIA).OIHEGFCFBPG, (string LJOKKHADJFE, Object BPNAMLNEDMJ, object LCHDHKPOFMB) =>
		{
			if (BPNAMLNEDMJ != null)
			{
				base.LJOKKHADJFE = LJOKKHADJFE;
				LLJMDMEOLKJ = BPNAMLNEDMJ as GameObject;
				LLJMDMEOLKJ = LLJMDMEOLKJ;
				KBEBLHEANKM.CKHENGIOEJI(LLJMDMEOLKJ.transform, KBEBLHEANKM.HFBHJCMDEBI);
				JBBIPFANPKH?.Invoke(this);
				PJBCOFBLBLL();
				ALKPHMHCNPG();
				LKBBDLNLGKD = LLJMDMEOLKJ.GetComponent<Animator>();
				if (LKBBDLNLGKD != null)
				{
					HBNAENDIDKG hBNAENDIDKG = HOMJKCMHFCE.NMLFEMACNPN(GHOANJEJADK);
					CLMKLEDIBCO = Singleton<JIHMNDGPNMF>.Instance.IFCJHMEBKND(hBNAENDIDKG.OIHEGFCFBPG);
					if (CLMKLEDIBCO != null)
					{
						LKBBDLNLGKD.runtimeAnimatorController = CLMKLEDIBCO;
					}
				}
			}
		});
	}

	public override void BGEOHDGJPOC()
	{
		base.BGEOHDGJPOC();
		if (LGOIFCPHGNC != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(LGOIFCPHGNC);
		}
		if (CLMKLEDIBCO != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(CLMKLEDIBCO);
		}
	}

	public void ALKPHMHCNPG()
	{
		DLMNIFLOHFI(LLJMDMEOLKJ);
	}

	private void DLMNIFLOHFI(GameObject POBDJENGCIB, string LJOKKHADJFE = null)
	{
		NMIALOKBMNK CS_0024_003C_003E8__locals4 = new NMIALOKBMNK();
		if (null == POBDJENGCIB)
		{
			return;
		}
		if (LJOKKHADJFE == null)
		{
			LJOKKHADJFE = OFLGBMBBNOO;
		}
		CS_0024_003C_003E8__locals4.effect = Singleton<JIHMNDGPNMF>.Instance.IDOCLMMMDFD(LJOKKHADJFE);
		if (!(null == CS_0024_003C_003E8__locals4.effect))
		{
			Transform transform = null;
			ModelBonesGroup component = POBDJENGCIB.gameObject.GetComponent<ModelBonesGroup>();
			if (null != component)
			{
				transform = component.Root;
			}
			if (null == transform)
			{
				transform = POBDJENGCIB.transform.Find("Bip001");
			}
			CS_0024_003C_003E8__locals4.effect.transform.position = transform.position;
			Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(1f, (object o) =>
			{
				Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(CS_0024_003C_003E8__locals4.effect);
			});
		}
	}

	[CompilerGenerated]
	private void HBHDKAGKDAO(string LJOKKHADJFE, Object BPNAMLNEDMJ, object LCHDHKPOFMB)
	{
		if (BPNAMLNEDMJ != null)
		{
			base.LJOKKHADJFE = LJOKKHADJFE;
			LGOIFCPHGNC = BPNAMLNEDMJ as GameObject;
		}
		OJKBDANOAGH();
	}
}
