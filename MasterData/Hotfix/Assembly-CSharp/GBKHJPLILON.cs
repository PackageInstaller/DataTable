using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class GBKHJPLILON : JMKLFMHKNJN
{
	[CompilerGenerated]
	private JPODAEMLIHE MCPFGMECDDA__BackingField;

	[CompilerGenerated]
	private uint KKDJOKDOBFC__BackingField;

	[CompilerGenerated]
	private GFSpine CIPDDBEHPDL__BackingField;

	[CompilerGenerated]
	private float PJJDMPPHBLH__BackingField;

	[CompilerGenerated]
	private Rigidbody BDDOFCIBIDB__BackingField;

	[CompilerGenerated]
	private CapsuleCollider KOCGNAFHNLK__BackingField;

	[CompilerGenerated]
	private bool CCDCHFGEKGL__BackingField;

	private string JJHPAKODFKD;

	private Action ADEOOHOGAKN;

	private EffectFade IJEPHOJIIKE;

	private NFMHDNEAOKM JAKJCHHBHND;

	private string DDHPAPAIBEJ;

	private bool[] LNPIGKMEKDA = new bool[6];

	private float HNAKEMGHHEE;

	private float OAAIIDGAFOJ;

	private GALOEHMJODI EBHJEPEOAMD;

	private int JNOPGHPCEHA = 10;

	private float IMGNICHKCMK;

	private float ABCELBBDBBO = 0.5f;

	private int PLCOKIKPGAL;

	private JMKLFMHKNJN BCEGPLJENON;

	public JPODAEMLIHE DHBLNIGEOCI
	{
		[CompilerGenerated]
		get
		{
			return MCPFGMECDDA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			MCPFGMECDDA__BackingField = value;
		}
	}

	public uint JPHEIIICDCO
	{
		[CompilerGenerated]
		get
		{
			return KKDJOKDOBFC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KKDJOKDOBFC__BackingField = value;
		}
	}

	public override JNJPLOALDLK AFBJKPILLPH
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public override string MLKAKGIKFBM => JJHPAKODFKD;

	public GFSpine JIECPJFOILE
	{
		[CompilerGenerated]
		get
		{
			return CIPDDBEHPDL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CIPDDBEHPDL__BackingField = value;
		}
	}

	public float EMMCGCDJMGK
	{
		[CompilerGenerated]
		get
		{
			return PJJDMPPHBLH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PJJDMPPHBLH__BackingField = value;
		}
	}

	public Rigidbody FAPNIPODGDB
	{
		[CompilerGenerated]
		get
		{
			return BDDOFCIBIDB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			BDDOFCIBIDB__BackingField = value;
		}
	}

	public CapsuleCollider NIBNOIDMJOB
	{
		[CompilerGenerated]
		get
		{
			return KOCGNAFHNLK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KOCGNAFHNLK__BackingField = value;
		}
	}

	public bool IPJIOIMGPKO
	{
		[CompilerGenerated]
		get
		{
			return CCDCHFGEKGL__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CCDCHFGEKGL__BackingField = value;
		}
	}

	public string CAGGMFGJFLJ
	{
		get
		{
			return DDHPAPAIBEJ;
		}
		set
		{
			DDHPAPAIBEJ = value;
		}
	}

	public override void GGMBBFPLMHH()
	{
		GDDCEHMPPNC();
		base.GGMBBFPLMHH();
		JPHEIIICDCO = 0u;
		DHBLNIGEOCI = null;
		BCEGPLJENON = null;
		EBHJEPEOAMD = null;
		NPOBPNMFFBB = null;
		ADEOOHOGAKN = null;
		for (int i = 0; i < LNPIGKMEKDA.Length; i++)
		{
			LNPIGKMEKDA[i] = false;
		}
		IPJIOIMGPKO = false;
		FAPNIPODGDB.mass = JNOPGHPCEHA;
		FAPNIPODGDB.isKinematic = false;
		IMGNICHKCMK = 0f;
	}

	public void NOPJFMNKHJD()
	{
		EMMCGCDJMGK = JNOPGHPCEHA;
		EDIMGDDAHEA();
	}

	public void DHBMJMFFEKP()
	{
		EBHJEPEOAMD?.OBOONDNMPED(AOGLOPIJFAP.Die);
	}

	private void EDIMGDDAHEA()
	{
		float num = KPHLGPELAPL(GGDJECMCEJC: false);
		if (num > 0f)
		{
			EMMCGCDJMGK = (float)JNOPGHPCEHA / num;
		}
		else
		{
			EMMCGCDJMGK = float.MaxValue;
		}
		if (FAPNIPODGDB != null)
		{
			FAPNIPODGDB.mass = EMMCGCDJMGK;
		}
	}

	private void GDDCEHMPPNC()
	{
		PLCOKIKPGAL = 0;
	}

	public override void HHDHEEPJKHB()
	{
		ADEOOHOGAKN?.Invoke();
		FAPNIPODGDB.mass = JNOPGHPCEHA;
		Transform transform = NPOBPNMFFBB;
		MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
		transform.GetComponentInChildren<Renderer>().GetPropertyBlock(materialPropertyBlock);
		ColorUtility.TryParseHtmlString("#FFFFFF", out var color);
		materialPropertyBlock.SetColor("_MainColor", color);
		transform.GetComponentInChildren<Renderer>().SetPropertyBlock(materialPropertyBlock);
		if (DHBLNIGEOCI != null)
		{
			MPCNKJNKGOL(DHBLNIGEOCI.BJHIGAPDGBP);
		}
		if (JAKJCHHBHND != null)
		{
			Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().DBFCMEMBCKD(JAKJCHHBHND);
		}
		IJEPHOJIIKE = null;
		JAKJCHHBHND = null;
		GDDCEHMPPNC();
		base.HHDHEEPJKHB();
	}

	private void DHPJKIPIGDD(LKLMENKHLFH OLLFOONEOBL)
	{
		if (OLLFOONEOBL == LKLMENKHLFH.Speed || OLLFOONEOBL == LKLMENKHLFH.Outview_Speed)
		{
			EDIMGDDAHEA();
		}
	}

	public GALOEHMJODI GLLNEGLPANG()
	{
		return EBHJEPEOAMD;
	}

	public void CDPLKDCPBLG(Action LOKBNOPNJOO)
	{
		ADEOOHOGAKN = LOKBNOPNJOO;
	}

	public void KCLCCFBGDPJ(bool NECKPKCEBJM)
	{
		NIBNOIDMJOB.isTrigger = NECKPKCEBJM;
	}

	public float KPHLGPELAPL(bool GGDJECMCEJC)
	{
		if (GGDJECMCEJC && EMMCGCDJMGK == float.MaxValue)
		{
			return 0f;
		}
		float num = 0.01f;
		if (NPOBPNMFFBB == null)
		{
			return OPODKNHGLMD(LKLMENKHLFH.Speed);
		}
		Vector3 vector = Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().INFLLHBPEHE().WorldToViewportPoint(NPOBPNMFFBB.position);
		if (vector.x > 0f && vector.x < 1f && vector.y > 0f && vector.y < 1f)
		{
			return OPODKNHGLMD(LKLMENKHLFH.Speed);
		}
		return OPODKNHGLMD(LKLMENKHLFH.Outview_Speed);
	}

	public JMKLFMHKNJN BGCIFBDOKMH()
	{
		return BCEGPLJENON;
	}

	public void FBCFIPGBMFJ(OCGAJBLMNAC JIDGGLIOCOH)
	{
		if (!(NPOBPNMFFBB == null))
		{
			int num = JIDGGLIOCOH?.LGMLDNHIIOP() ?? 0;
			if (num <= 0)
			{
				num = DHBLNIGEOCI.DDJGNNHAJGC;
			}
			if (num > 0)
			{
				CGBMGEDJEOK.GIHGGCIHBLK(num, NPOBPNMFFBB.gameObject);
				PLCOKIKPGAL = num;
			}
		}
	}

	public AOGLOPIJFAP NAMKJOPHMLN()
	{
		return EBHJEPEOAMD.NAMKJOPHMLN();
	}

	public override void MPCNKJNKGOL(uint IHCHOJFOAAJ)
	{
		JPHEIIICDCO = Singleton<OMJKCNPMLBH>.Instance.IJFNLFGNOCC();
		GDJOFPBCPPH();
		DHBLNIGEOCI = LKPKEOCIFAI.BJJHKPBDEIA.GetDataById(IHCHOJFOAAJ);
		JJHPAKODFKD = DHBLNIGEOCI.PEJHJCMIFHL;
		CDODILIPJKH(LKLMENKHLFH.HpMax, DHBLNIGEOCI.BOLNHJPCGLC);
		CDODILIPJKH(LKLMENKHLFH.Speed, DHBLNIGEOCI.JENMMJFKBCO);
		CDODILIPJKH(LKLMENKHLFH.Outview_Speed, DHBLNIGEOCI.JAOFICJEFJP);
		CDODILIPJKH(LKLMENKHLFH.Behit_Damage, DHBLNIGEOCI.ABCCBAINAMK);
		CDODILIPJKH(LKLMENKHLFH.Bullet_Number, Mathf.Max((int)DHBLNIGEOCI.MNJFEGCIAFF, 1));
		CDODILIPJKH(LKLMENKHLFH.Bullet_Diffusion_Angle, (float)DHBLNIGEOCI.ADIGPBOOPGC);
		CDODILIPJKH(LKLMENKHLFH.Bullet_Size, (float)DHBLNIGEOCI.JGEOOKPEFDN);
		CDODILIPJKH(LKLMENKHLFH.Shoot_Range, DHBLNIGEOCI.LIOHHNLEKFF);
		CDODILIPJKH(LKLMENKHLFH.Bullet_Speed, (float)DHBLNIGEOCI.IMHBNKDKDFL);
		CDODILIPJKH(LKLMENKHLFH.Attack, 1f);
		CDODILIPJKH(LKLMENKHLFH.Repel_Resist, (float)DHBLNIGEOCI.JMIBOPMHLDL);
		OCGAJBLMNAC oCGAJBLMNAC = Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().FLAEIHHNCPF;
		if (oCGAJBLMNAC != null)
		{
			float iMBDBDFDNLH = (float)DHBLNIGEOCI.BOLNHJPCGLC * oCGAJBLMNAC.OPODKNHGLMD(LKLMENKHLFH.All_Moster_Hp);
			PEFGBFCCCDI(LKLMENKHLFH.HpMax, iMBDBDFDNLH);
			float iMBDBDFDNLH2 = (float)DHBLNIGEOCI.JENMMJFKBCO * oCGAJBLMNAC.OPODKNHGLMD(LKLMENKHLFH.All_Moster_Speed);
			PEFGBFCCCDI(LKLMENKHLFH.Speed, iMBDBDFDNLH2);
		}
		HPGFOIMBOID(OPODKNHGLMD(LKLMENKHLFH.HpMax));
		DDHPAPAIBEJ = DHBLNIGEOCI.CAGGMFGJFLJ;
		HNAKEMGHHEE = DHBLNIGEOCI.JENMMJFKBCO;
		OAAIIDGAFOJ = DHBLNIGEOCI.JAOFICJEFJP;
	}

	public override void AOKANODNFBN(LKLMENKHLFH OLLFOONEOBL, HOFJKJCOKHO LDAAMIJPECN, float IMBDBDFDNLH, bool KNHDHCFMOGN = false)
	{
		base.AOKANODNFBN(OLLFOONEOBL, LDAAMIJPECN, IMBDBDFDNLH, KNHDHCFMOGN);
		DHPJKIPIGDD(OLLFOONEOBL);
	}

	public void FCLDMJHKEPK(JMKLFMHKNJN HLENOEFFOKD)
	{
		BCEGPLJENON = HLENOEFFOKD;
	}

	public void POADHODGPFC(ALOICNOIAHL PKNEICJENNJ, bool JADBCDLKNMM, bool KJGLHFNLAGN = true)
	{
		LNPIGKMEKDA[(int)PKNEICJENNJ] = JADBCDLKNMM;
		bool hMGDPNIFNOI = false;
		for (int i = 0; i < LNPIGKMEKDA.Length; i++)
		{
			if (LNPIGKMEKDA[i])
			{
				hMGDPNIFNOI = true;
				break;
			}
		}
		EBHJEPEOAMD?.POADHODGPFC(hMGDPNIFNOI, KJGLHFNLAGN);
	}

	public Vector3 LNBFEFKHIBI()
	{
		if (NIBNOIDMJOB != null)
		{
			return NPOBPNMFFBB.TransformPoint(NIBNOIDMJOB.center);
		}
		return NPOBPNMFFBB.position;
	}

	public override void AHPPCKAIMPI(Transform PPJGFEAOAKE)
	{
		base.AHPPCKAIMPI(PPJGFEAOAKE);
		JIECPJFOILE = NPOBPNMFFBB.GetComponentInChildren<GFSpine>();
		EBHJEPEOAMD = new GALOEHMJODI(this);
		EBHJEPEOAMD.OBOONDNMPED(AOGLOPIJFAP.Move);
		FAPNIPODGDB = PPJGFEAOAKE.GetComponent<Rigidbody>();
		NIBNOIDMJOB = PPJGFEAOAKE.GetComponent<CapsuleCollider>();
		FAPNIPODGDB.mass = JNOPGHPCEHA;
		FAPNIPODGDB.drag = 100f;
		FAPNIPODGDB.angularDrag = 100f;
		FAPNIPODGDB.isKinematic = false;
		if (NIBNOIDMJOB.material == null)
		{
			PhysicMaterial physicMaterial = new PhysicMaterial();
			physicMaterial.dynamicFriction = 0f;
			physicMaterial.staticFriction = 0f;
			physicMaterial.bounciness = 0f;
			NIBNOIDMJOB.material = physicMaterial;
		}
		EDIMGDDAHEA();
	}

	public void KIJDOIBGLBN(float PBJNMIALFIJ, float AOBPMBEANDC)
	{
		EBHJEPEOAMD?.KIJDOIBGLBN(PBJNMIALFIJ, AOBPMBEANDC);
		if (DHBLNIGEOCI.IAGEKMPOBCL)
		{
			Vector3 vector = Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().INFLLHBPEHE().WorldToViewportPoint(NPOBPNMFFBB.position);
			if (vector.x > 0f && vector.x < 1f && vector.y > 0f && vector.y < 1f)
			{
				IPJIOIMGPKO = false;
			}
			else
			{
				IPJIOIMGPKO = true;
			}
		}
		if (JAKJCHHBHND != null && JAKJCHHBHND.OEHBJHOIKDN != null)
		{
			IMGNICHKCMK += PBJNMIALFIJ;
			if (IMGNICHKCMK >= ABCELBBDBBO)
			{
				Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().DBFCMEMBCKD(JAKJCHHBHND);
				JAKJCHHBHND = null;
			}
		}
	}

	public void NIAFGEAHGDC(OCGAJBLMNAC JIDGGLIOCOH)
	{
		if (LNNLPNAHFGH)
		{
			return;
		}
		if (JIDGGLIOCOH == null)
		{
			return;
		}
		NFMHDNEAOKM nFMHDNEAOKM = Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().GNKNFDENNNK(JIDGGLIOCOH.FHCFNGLAHCK);
		Transform transform = nFMHDNEAOKM.OEHBJHOIKDN;
		if (transform == null)
		{
			return;
		}
		if (JAKJCHHBHND != null)
		{
			Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().DBFCMEMBCKD(JAKJCHHBHND);
		}
		IMGNICHKCMK = 0f;
		JAKJCHHBHND = nFMHDNEAOKM;
		IJEPHOJIIKE = transform.GGIKAPJFCNL<EffectFade>();
		IJEPHOJIIKE.FFCMNMGOOHN(OMMJIBKJKGE.MAJOPFONAAI);
		if (!(IJEPHOJIIKE == null))
		{
			Transform transform2 = IJEPHOJIIKE.transform;
			transform2.position = NPOBPNMFFBB.position;
			if (JIDGGLIOCOH.HMBAKBEENCO > 0)
			{
				float num = HLOFELBABKB.LFJCBBNFKIB(LKPKEOCIFAI.LAFFDIAKNKF.GetDataById(JIDGGLIOCOH.HMBAKBEENCO).NLEPJEHDPIN, new List<JMKLFMHKNJN> { this }, this);
				int num2 = ((NPOBPNMFFBB.localScale.x >= 0f) ? 1 : (-1));
				int num3 = ((NPOBPNMFFBB.localScale.y >= 0f) ? 1 : (-1));
				int num4 = ((NPOBPNMFFBB.localScale.z >= 0f) ? 1 : (-1));
				transform2.localScale = new Vector3((float)num2 * num, (float)num3 * num, (float)num4 * num);
			}
			else
			{
				transform2.localScale = NPOBPNMFFBB.localScale;
			}
			Vector3 vector = ((JIDGGLIOCOH.NPOBPNMFFBB != null) ? JIDGGLIOCOH.NPOBPNMFFBB.position : NPOBPNMFFBB.position);
			IJEPHOJIIKE.transform.right = IJEPHOJIIKE.transform.position - vector;
			IJEPHOJIIKE.IHNPDDCHHHN();
			IJEPHOJIIKE.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	public void CKPIDOKBKDO()
	{
		EMMCGCDJMGK = float.MaxValue;
		FAPNIPODGDB.mass = EMMCGCDJMGK;
	}

	public Transform PNHLAFBKDFL()
	{
		return NPOBPNMFFBB;
	}

	public override void IGCMJPNGHLO(LKLMENKHLFH OLLFOONEOBL, HOFJKJCOKHO LDAAMIJPECN, float IMBDBDFDNLH, bool KNHDHCFMOGN = false)
	{
		base.IGCMJPNGHLO(OLLFOONEOBL, LDAAMIJPECN, IMBDBDFDNLH, KNHDHCFMOGN);
		DHPJKIPIGDD(OLLFOONEOBL);
	}
}
