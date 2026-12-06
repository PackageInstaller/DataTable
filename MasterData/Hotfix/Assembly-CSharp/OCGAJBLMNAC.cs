using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using FireLineOut.Logic;
using Google.Protobuf.Collections;
using UnityEngine;

public class OCGAJBLMNAC : JMKLFMHKNJN, JGJBDCBPIIK
{
	[CompilerGenerated]
	private MAILIGGMICF CMGNKAOBFLO__BackingField;

	[CompilerGenerated]
	private uint KKDJOKDOBFC__BackingField;

	public bool GHJAMLFPGLG = true;

	[CompilerGenerated]
	private bool OKDGBPCJMLJ__BackingField;

	public bool KIFADHFNBBN;

	public bool AJKNLFGKEND = true;

	private int OGAOCIAJOPG;

	private int BGMPPKLLICO;

	private string JJHPAKODFKD;

	private List<GFSpine> ICJPJCKAPAE = new List<GFSpine>();

	private float BLMEMPNIAGL;

	private bool AHHNAEFIKCL = true;

	private float[] JGLFCHKJAON;

	private EMBKIAGLPHN FPFBLNPBBPA;

	private Transform DGADINIGKFA;

	private Dictionary<int, FLOCollisionMono> GHMKKHCFPHM = new Dictionary<int, FLOCollisionMono>();

	private HashSet<int> MLOCEEMPBBB = new HashSet<int>();

	private int GKELJFNDBBN;

	private bool JOBBNMKLOJP;

	private int NKDPFIFHBNI;

	private int AMHGDDBEPGD;

	private string DDHPAPAIBEJ;

	private string IJEPHOJIIKE;

	private float DNFPLPJENID = LKPKEOCIFAI.FMPFNFEDJJM.AFAFJLFCGKK;

	private float FHJPDKACCGM = 0.3f;

	private float ILKPOOHKJAF;

	private float JIPLDNADKFE;

	private int DFDAPJAMEBN;

	private ParticleSystem[] DBMDGJHMKDM;

	private EffectFade NPAACAJMDKC;

	private Transform OALCBMJCDLI;

	public MAILIGGMICF DMEHFDOCICP
	{
		[CompilerGenerated]
		get
		{
			return CMGNKAOBFLO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			CMGNKAOBFLO__BackingField = value;
		}
	}

	public override JNJPLOALDLK AFBJKPILLPH
	{
		get
		{
			/*Error: Invalid branch target*/;
		}
	}

	public override string MLKAKGIKFBM => JJHPAKODFKD;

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

	public bool HDMLNBCKHLJ
	{
		[CompilerGenerated]
		get
		{
			return OKDGBPCJMLJ__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			OKDGBPCJMLJ__BackingField = value;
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

	public string FHCFNGLAHCK
	{
		get
		{
			return IJEPHOJIIKE;
		}
		set
		{
			IJEPHOJIIKE = value;
		}
	}

	public int HMBAKBEENCO
	{
		get
		{
			return OGAOCIAJOPG;
		}
		set
		{
			OGAOCIAJOPG = value;
			CFINGFGIEFA();
		}
	}

	public void OKLKJLAPMGP(float PBJNMIALFIJ, float AOBPMBEANDC)
	{
		if (JIPLDNADKFE >= FHJPDKACCGM)
		{
			for (int i = 0; i < ICJPJCKAPAE.Count; i++)
			{
				ICJPJCKAPAE.get_Item(i).JPFIFHHICAB(DFDAPJAMEBN % 2);
			}
			DFDAPJAMEBN++;
			JIPLDNADKFE = 0f;
		}
		ILKPOOHKJAF += PBJNMIALFIJ;
		JIPLDNADKFE += PBJNMIALFIJ;
		if (ILKPOOHKJAF >= DNFPLPJENID)
		{
			KPDPONOBBEM(NECKPKCEBJM: false);
		}
	}

	public override void AOKANODNFBN(LKLMENKHLFH OLLFOONEOBL, HOFJKJCOKHO LDAAMIJPECN, float IMBDBDFDNLH, bool KNHDHCFMOGN = false)
	{
		base.AOKANODNFBN(OLLFOONEOBL, LDAAMIJPECN, IMBDBDFDNLH, KNHDHCFMOGN);
		DHPJKIPIGDD(OLLFOONEOBL);
	}

	public void LCMJOBLNKKN(int IHCHOJFOAAJ)
	{
		AMHGDDBEPGD = IHCHOJFOAAJ;
	}

	public void KPDPONOBBEM(bool NECKPKCEBJM)
	{
		HDMLNBCKHLJ = NECKPKCEBJM;
		ILKPOOHKJAF = 0f;
		JIPLDNADKFE = 0f;
		DFDAPJAMEBN = 0;
		if (NECKPKCEBJM)
		{
			TickManager.IMEHFOJFKKB.DKPIJOFJJNI(this);
			return;
		}
		TickManager.IMEHFOJFKKB.BJNEOJNPEPI(this);
		for (int i = 0; i < ICJPJCKAPAE.Count; i++)
		{
			ICJPJCKAPAE.get_Item(i).JPFIFHHICAB(1f);
		}
	}

	public void DFFLAEFMIME()
	{
		GameObject gameObject = HLOFELBABKB.CMNNCJIBLDG(this, BPNNLCHMIKG.Friend.ToString(), MLMFPGBHAHP.PickUpDrop, POFAOJJKLIJ.Circle, OPODKNHGLMD(LKLMENKHLFH.Collect_Radius), NKDPFIFHBNI);
		gameObject.transform.parent = NPOBPNMFFBB;
		gameObject.transform.localPosition = Vector3.zero;
		GHMKKHCFPHM.Add(NKDPFIFHBNI, gameObject.GetComponent<FLOCollisionMono>());
	}

	private void JMLCDBFKAKL()
	{
		JGLFCHKJAON = new float[29];
		for (int i = 0; i < 29; i++)
		{
			JGLFCHKJAON[i] = OPODKNHGLMD((LKLMENKHLFH)i);
		}
	}

	public void FJFLLBHPONJ(Transform NOAOOAEGFGF)
	{
		DGADINIGKFA = NOAOOAEGFGF;
	}

	public void IAABIIFHFCN(Transform FOGODEFHIGN)
	{
		FOGODEFHIGN.SetParent(NPOBPNMFFBB);
		FOGODEFHIGN.localPosition = Vector3.zero;
		FOGODEFHIGN.localRotation = Quaternion.identity;
		FOGODEFHIGN.localScale = Vector3.one;
		if (NPAACAJMDKC == null)
		{
			NPAACAJMDKC = FOGODEFHIGN.GGIKAPJFCNL<EffectFade>();
		}
		NPAACAJMDKC.KJKHOEOBEPE(JLDANEKNAAH: false);
	}

	private void DHPJKIPIGDD(LKLMENKHLFH OLLFOONEOBL)
	{
		switch (OLLFOONEOBL)
		{
		case LKLMENKHLFH.Attack_Speed:
			AHHNAEFIKCL = true;
			break;
		case LKLMENKHLFH.Collect_Radius:
		{
			if (GHMKKHCFPHM.TryGetValue(NKDPFIFHBNI, out var value))
			{
				value.ELCCPFJHCDN(OPODKNHGLMD(LKLMENKHLFH.Collect_Radius));
			}
			break;
		}
		case LKLMENKHLFH.Scale:
		{
			float iMBDBDFDNLH = OPODKNHGLMD(OLLFOONEOBL);
			FPFBLNPBBPA.OCIPEFDNGOB = iMBDBDFDNLH;
			break;
		}
		case LKLMENKHLFH.Shoot_Range:
			Singleton<LLDABKLNGOM>.Instance.PPBOFMPEBEC().FJFLLBHPONJ();
			break;
		}
	}

	public void BJCLEJHAHDB(int INBEPFFJIJG = 1)
	{
		GKELJFNDBBN += INBEPFFJIJG;
	}

	public void EFEMCFBCEFD(PGGPCMNGCNA GHPPLLDMHCB)
	{
		if (FPFBLNPBBPA != null)
		{
			FPFBLNPBBPA.BBBIONCOGJJ(GHPPLLDMHCB.HJPJCHFCFBJ, GHPPLLDMHCB.JHHHDCHKCDI, GHPPLLDMHCB.KLBABPAJKHI);
		}
	}

	public override void MPCNKJNKGOL(uint IKINDMLGBGA)
	{
		JPHEIIICDCO = Singleton<OMJKCNPMLBH>.Instance.IJFNLFGNOCC();
		GDJOFPBCPPH();
		DMEHFDOCICP = LKPKEOCIFAI.AOPHEMDDPPC.GetDataById(IKINDMLGBGA);
		CDODILIPJKH(LKLMENKHLFH.HpMax, DMEHFDOCICP.FNLEFMLEHNK);
		CDODILIPJKH(LKLMENKHLFH.Attack, DMEHFDOCICP.LJIJACOOENG);
		CDODILIPJKH(LKLMENKHLFH.Speed, DMEHFDOCICP.BJINKGJJLAK);
		CDODILIPJKH(LKLMENKHLFH.Attack_Speed, (float)DMEHFDOCICP.DNNIHIDNPEO);
		CDODILIPJKH(LKLMENKHLFH.Bullet_Speed, (float)DMEHFDOCICP.LIOHHNLEKFF);
		CDODILIPJKH(LKLMENKHLFH.Bullet_Diffusion_Angle, (float)DMEHFDOCICP.FOMGNMNPEPI);
		CDODILIPJKH(LKLMENKHLFH.Bullet_Number, DMEHFDOCICP.CMHKANENNEE);
		CDODILIPJKH(LKLMENKHLFH.Shoot_Range, DMEHFDOCICP.IMHBNKDKDFL);
		CDODILIPJKH(LKLMENKHLFH.Bullet_Size, (float)DMEHFDOCICP.JGEOOKPEFDN);
		CDODILIPJKH(LKLMENKHLFH.Repel_Size, (float)DMEHFDOCICP.OFEDGGAGLHO);
		CDODILIPJKH(LKLMENKHLFH.Bullet_Collision, DMEHFDOCICP.PAADNBGEJIA);
		CDODILIPJKH(LKLMENKHLFH.Crit, DMEHFDOCICP.EJCFMPEIFAA);
		CDODILIPJKH(LKLMENKHLFH.Crit_mult, DMEHFDOCICP.KFLAFEFHCME);
		CDODILIPJKH(LKLMENKHLFH.Shield_Hpmax, DMEHFDOCICP.OPMIPBAOOJK);
		CDODILIPJKH(LKLMENKHLFH.Scale, (float)DMEHFDOCICP.OJCMHBFMPAM);
		CDODILIPJKH(LKLMENKHLFH.Collect_Radius, (float)DMEHFDOCICP.KPPGLAMGCJD);
		CDODILIPJKH(LKLMENKHLFH.Hit_Damage_Fix, DMEHFDOCICP.BLMMGEDAGOC);
		CDODILIPJKH(LKLMENKHLFH.Hit_Damage_Percent, DMEHFDOCICP.PCKNCOGGFLJ);
		CDODILIPJKH(LKLMENKHLFH.Buff_Damage_Percent, OMMJIBKJKGE.NCICPHJKGAL);
		CDODILIPJKH(LKLMENKHLFH.Weapon_Effects_Damage_Fix, OMMJIBKJKGE.KHBOGGPDDEH);
		CDODILIPJKH(LKLMENKHLFH.GetScore_mult, 1f);
		RepeatedField<uint> repeatedField = Singleton<OMJKCNPMLBH>.Instance.DNDNKIGPCDN;
		Dictionary<LKLMENKHLFH, float> dictionary = new Dictionary<LKLMENKHLFH, float>();
		for (int i = 0; i < repeatedField.Count; i++)
		{
			GDDMMOAOICO dataById = LKPKEOCIFAI.IOFOIHGGGKN.GetDataById(repeatedField[i]);
			if (dataById.NJAPFKJDJBP != 0)
			{
				float num = OPODKNHGLMD((LKLMENKHLFH)dataById.NJAPFKJDJBP);
				if (LKPKEOCIFAI.MKBDJHHJPPC.GetDataById(dataById.NJAPFKJDJBP).DAMAFFHJCHG)
				{
					num = HLOFELBABKB.AHGKEBEIDGH(num);
				}
				float num2 = 0f;
				num2 = ((dataById.GCPGNOGBHHP == 0) ? ((float)dataById.PAPHDENDAHC) : ((num + (float)dataById.PAPHDENDAHC) * HLOFELBABKB.HCLHNOJNOJK(dataById.GCPGNOGBHHP)));
				if (dictionary.TryGetValue((LKLMENKHLFH)dataById.NJAPFKJDJBP, out var value))
				{
					dictionary.set_Item((LKLMENKHLFH)dataById.NJAPFKJDJBP, value + num2);
				}
				else
				{
					dictionary.Add((LKLMENKHLFH)dataById.NJAPFKJDJBP, num2);
				}
			}
		}
		foreach (KeyValuePair<LKLMENKHLFH, float> item in dictionary)
		{
			PEFGBFCCCDI(item.Key, item.Value);
		}
		JMLCDBFKAKL();
		JJHPAKODFKD = DMEHFDOCICP.PEJHJCMIFHL;
		HPGFOIMBOID(OPODKNHGLMD(LKLMENKHLFH.HpMax));
		MLMPJDHJPDC(0f);
		DDHPAPAIBEJ = DMEHFDOCICP.CAGGMFGJFLJ;
		IJEPHOJIIKE = DMEHFDOCICP.FHCFNGLAHCK;
		OGAOCIAJOPG = 0;
		CFINGFGIEFA();
		if (Singleton<LLDABKLNGOM>.Instance.AHKDAIECCMM != null)
		{
			Singleton<LLDABKLNGOM>.Instance.AHKDAIECCMM.JEACNGMKKCL(BJGCMDALLIH(), CBIOPCCOCMM());
		}
		LNNLPNAHFGH = false;
		LCMJOBLNKKN(DMEHFDOCICP.IFBIBGFEIEG);
	}

	public override void BMLDEGDCGMI(float CJEEBPIAIHK)
	{
		base.BMLDEGDCGMI(CJEEBPIAIHK);
		if (CJEEBPIAIHK > 0f)
		{
			HLOFELBABKB.MOCIFMCAHLK(NBCKPKBLDHA.GetShieldHp, this, this);
		}
		HLOFELBABKB.MOCIFMCAHLK(NBCKPKBLDHA.HpHasChange, this, this);
		MLKOGLOMDBP = -1;
		IBNMGALKKCO = 0;
	}

	public void HOMHBOLJLLM(int JDIOPLGDMBD)
	{
		if (JDIOPLGDMBD != 0)
		{
			MLOCEEMPBBB.Add(JDIOPLGDMBD);
		}
	}

	public int LGMLDNHIIOP()
	{
		return BGMPPKLLICO;
	}

	public bool BOCIBPCCGNN()
	{
		return JOBBNMKLOJP;
	}

	public void DFDKFBFCOPG(GameObject BPNAMLNEDMJ)
	{
		ICJPJCKAPAE.Add(BPNAMLNEDMJ.GetComponent<GFSpine>());
	}

	public float PLLHGJFHFHO(LKLMENKHLFH PAPJDGEPNMB)
	{
		if (JGLFCHKJAON == null)
		{
			return OPODKNHGLMD(PAPJDGEPNMB);
		}
		return JGLFCHKJAON[(int)PAPJDGEPNMB];
	}

	public override void IEPOHNAOPPK(float CJEEBPIAIHK)
	{
		base.IEPOHNAOPPK(CJEEBPIAIHK);
		Singleton<LLDABKLNGOM>.Instance.AHKDAIECCMM.JEACNGMKKCL(BJGCMDALLIH(), CBIOPCCOCMM());
		HLOFELBABKB.MOCIFMCAHLK(NBCKPKBLDHA.HpHasChange, this, this);
		MLKOGLOMDBP = -1;
		IBNMGALKKCO = 0;
	}

	public override void AHPPCKAIMPI(Transform PPJGFEAOAKE)
	{
		base.AHPPCKAIMPI(PPJGFEAOAKE);
		DFFLAEFMIME();
	}

	public Vector3 NEOPJCLNDPC()
	{
		if (OALCBMJCDLI == null)
		{
			OALCBMJCDLI = NPOBPNMFFBB.Find("Effect/Bomb_Point");
		}
		if (OALCBMJCDLI != null)
		{
			return OALCBMJCDLI.position;
		}
		return Vector3.zero;
	}

	public void PMMAOGAAIMH(GameObject AJOEDLEKLDE)
	{
		DBMDGJHMKDM = AJOEDLEKLDE.GetComponentsInChildren<ParticleSystem>();
	}

	public override void GGMBBFPLMHH()
	{
		base.GGMBBFPLMHH();
		DMEHFDOCICP = null;
		AHHNAEFIKCL = true;
		JGLFCHKJAON = null;
		HDMLNBCKHLJ = false;
		GHMKKHCFPHM.Clear();
		ICJPJCKAPAE.Clear();
		GHJAMLFPGLG = true;
		AJKNLFGKEND = true;
		HMBAKBEENCO = 0;
		BGMPPKLLICO = 0;
	}

	public Transform MLOEFKCIOIA()
	{
		return DGADINIGKFA;
	}

	public void FNIBIGFMLEK()
	{
		if (DBMDGJHMKDM != null)
		{
			for (int i = 0; i < DBMDGJHMKDM.Length; i++)
			{
				DBMDGJHMKDM[i].Simulate(0f);
				DBMDGJHMKDM[i].Play();
			}
		}
	}

	private void IBOPBJNGNCP()
	{
		BLMEMPNIAGL = 1f / OPODKNHGLMD(LKLMENKHLFH.Attack_Speed);
	}

	public int PKJHANHHAPN()
	{
		return GKELJFNDBBN;
	}

	private void CFINGFGIEFA()
	{
		BGMPPKLLICO = 0;
		if (OGAOCIAJOPG > 0)
		{
			JMINGAJMBJK dataById = LKPKEOCIFAI.LAFFDIAKNKF.GetDataById(OGAOCIAJOPG, ignoreEmpty: true);
			if (dataById != null)
			{
				BGMPPKLLICO = dataById.PINHJONICOA;
			}
		}
	}

	public void NCBKILMKJKA(int LCHEENAAGGA)
	{
		if (LCHEENAAGGA != 0)
		{
			ENGFPOPDPIL dataById = LKPKEOCIFAI.LHMCPIMJKGG.GetDataById(LCHEENAAGGA);
			for (int i = 0; i < dataById.BJHIGAPDGBP.Count; i++)
			{
				HOMHBOLJLLM(dataById.BJHIGAPDGBP[i]);
			}
		}
	}

	public override void IGCMJPNGHLO(LKLMENKHLFH OLLFOONEOBL, HOFJKJCOKHO LDAAMIJPECN, float IMBDBDFDNLH, bool KNHDHCFMOGN = false)
	{
		base.IGCMJPNGHLO(OLLFOONEOBL, LDAAMIJPECN, IMBDBDFDNLH, KNHDHCFMOGN);
		DHPJKIPIGDD(OLLFOONEOBL);
	}

	public float DHKILABMCKI()
	{
		if (AHHNAEFIKCL)
		{
			IBOPBJNGNCP();
			AHHNAEFIKCL = false;
		}
		return BLMEMPNIAGL;
	}

	public void GFFLHCKBFDE()
	{
		if (AMHGDDBEPGD > 0)
		{
			CGBMGEDJEOK.GIHGGCIHBLK(AMHGDDBEPGD, NPOBPNMFFBB.gameObject);
		}
	}

	public void FKDCICCNLKE()
	{
		if (NPAACAJMDKC != null)
		{
			NPAACAJMDKC.IHNPDDCHHHN();
			NPAACAJMDKC.KJKHOEOBEPE(JLDANEKNAAH: true);
			CGBMGEDJEOK.GIHGGCIHBLK(1020450, NPOBPNMFFBB.gameObject);
		}
	}

	public HashSet<int> NHHEFFJIEGN()
	{
		return MLOCEEMPBBB;
	}

	public void EIHOIEHCLJF(string CHLDNALBNJM, Camera NBKOHMKKJII, Transform ODFJOMAILPE, Transform NOAOOAEGFGF)
	{
		Transform oDFJOMAILPE = ODFJOMAILPE.Find("Player_Spine");
		FPFBLNPBBPA = new ILGPGPAIAAB(this, ICJPJCKAPAE, NBKOHMKKJII, oDFJOMAILPE, NOAOOAEGFGF);
	}

	public void MPIGHGAAMEC(bool KPAGNDNEIEI)
	{
		JOBBNMKLOJP = KPAGNDNEIEI;
	}
}
