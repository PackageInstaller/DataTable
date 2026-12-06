using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.FixedMath;
using GF2.Message;
using LogEngine;
using UnityEngine;

public class JMJLMEHAFKL : FMABEJIKOKB, KJKCOMAABEA, GEPNBLDKMLJ
{
	[CompilerGenerated]
	private sealed class BDOLCEPNJBA
	{
		public JMJLMEHAFKL _003C_003E4__this;

		public int moveTargetX;

		public int moveTargetY;

		public LKLOCECGHBK targetCover;

		internal void JBHFGDFGBME(bool secceed, Vector3 pos, Vector3 forward)
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(110083u, FPBFKNMHPJF.HJDOGMMOIGF.NJPHIOHJBJJ);
			if (secceed)
			{
				float num = BADMHDJFNBB.EAPLGEOICCM(forward);
				_003C_003E4__this.GIHKAGKCKEL.EDIEEOPCNLN(pos.NAJNDDHEMOP());
				_003C_003E4__this.GIHKAGKCKEL?.ILGJJCCMJOB.JANPNHLNOEB((int)num, GDPBKBOIBCL.LocalControl);
				DMAIBPDOCDD.GHHPFGOKCEM.OAEHGLJBDPB(moveTargetX, moveTargetY);
				targetCover?.MLOGMAKDOEA(BBIDFCCAKMM: false, NMBFAHLNFFF: false);
			}
			_003C_003E4__this.BDAOBKMKADB = false;
		}

		public BDOLCEPNJBA()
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
	}

	private bool BDAOBKMKADB;

	private GLIINMBDFHA ONNELPALJIH;

	private int JBIJIODHOMA;

	private int JHENNFEIDGJ;

	private GDOBBJFBBFN ECJONNBGPLJ = new GDOBBJFBBFN();

	private float NIGOMCKIIJB;

	private Vector3 NAOPAKKNOGP = Vector3.zero;

	private uint KHMBLPGDAAK;

	private uint DMHGDMDDEJC;

	private uint HAPLNJLFOKI;

	public void NBMMLNLABLA(LKLOCECGHBK LDMEHLDPJIB)
	{
		BDOLCEPNJBA CS_0024_003C_003E8__locals18 = new BDOLCEPNJBA();
		CS_0024_003C_003E8__locals18._003C_003E4__this = this;
		CS_0024_003C_003E8__locals18.targetCover = LDMEHLDPJIB;
		if (CS_0024_003C_003E8__locals18.targetCover == null)
		{
			LoggerHelper.Error("null == targetCover 此处做安全返回");
			return;
		}
		if (!CS_0024_003C_003E8__locals18.targetCover.FDNLACGMBJE(DMAIBPDOCDD.JOFCDBFLMNO.NLFNBAOCONH, DMAIBPDOCDD.JOFCDBFLMNO.BONJLMMGMMJ, out ONNELPALJIH))
		{
			LoggerHelper.Error($"创建掩体表现 数据失败 isDynamic = {CS_0024_003C_003E8__locals18.targetCover.MIKILPPDFAO}  cfgID =  {CS_0024_003C_003E8__locals18.targetCover.KHPAMGIMEOG}");
			return;
		}
		GIHKAGKCKEL.ILGJJCCMJOB?.JANDNEPHMMB(Vector3.zero);
		GIHKAGKCKEL.KGEIICEKNJL.FIEFAFDEMOK();
		BDAOBKMKADB = true;
		CS_0024_003C_003E8__locals18.moveTargetX = CS_0024_003C_003E8__locals18.targetCover.GFDIOAFKKNF.FABHKIENPEK;
		CS_0024_003C_003E8__locals18.moveTargetY = CS_0024_003C_003E8__locals18.targetCover.GFDIOAFKKNF.FLEKCGFLJIA;
		JBIJIODHOMA = CS_0024_003C_003E8__locals18.moveTargetX;
		JHENNFEIDGJ = CS_0024_003C_003E8__locals18.moveTargetY;
		GIHKAGKCKEL.KFBECIBMOEF.AHGCLCBPJIC();
		GIHKAGKCKEL.KFBECIBMOEF.LBLJLJPFHBO.PMGDPILBKOB(new BLLPNLJNLAG(GIHKAGKCKEL.KFBECIBMOEF, ONNELPALJIH, DMAIBPDOCDD.JOFCDBFLMNO.NLFNBAOCONH, ECJONNBGPLJ, DMAIBPDOCDD.JOFCDBFLMNO.BONJLMMGMMJ, (bool secceed, Vector3 pos, Vector3 forward) =>
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(110083u, FPBFKNMHPJF.HJDOGMMOIGF.NJPHIOHJBJJ);
			if (secceed)
			{
				float num = BADMHDJFNBB.EAPLGEOICCM(forward);
				CS_0024_003C_003E8__locals18._003C_003E4__this.GIHKAGKCKEL.EDIEEOPCNLN(pos.NAJNDDHEMOP());
				CS_0024_003C_003E8__locals18._003C_003E4__this.GIHKAGKCKEL?.ILGJJCCMJOB.JANPNHLNOEB((int)num, GDPBKBOIBCL.LocalControl);
				DMAIBPDOCDD.GHHPFGOKCEM.OAEHGLJBDPB(CS_0024_003C_003E8__locals18.moveTargetX, CS_0024_003C_003E8__locals18.moveTargetY);
				CS_0024_003C_003E8__locals18.targetCover?.MLOGMAKDOEA(BBIDFCCAKMM: false, NMBFAHLNFFF: false);
			}
			CS_0024_003C_003E8__locals18._003C_003E4__this.BDAOBKMKADB = false;
		}));
	}

	public override void Destroy()
	{
	}

	public JMJLMEHAFKL(BDMBBEEBBJP LHNLBNABPBD)
		: base(LHNLBNABPBD)
	{
	}

	public void OAECJNBJADG()
	{
		if (!ACLMJIBMBNA())
		{
			Singleton<MessageSystemEx>.Instance.SendMessage(1000094u, null);
			FODKEFCAGEE();
		}
	}

	public bool OHFLNFKACHP()
	{
		if (!GIHKAGKCKEL.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Undercover))
		{
			return false;
		}
		return true;
	}

	public override void Init()
	{
	}

	private void MONNEIDLECH(LKLOCECGHBK BFIGOBNMNJN)
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1000092u, BFIGOBNMNJN);
	}

	public void CMDJEBEJEFH(bool GDNJEEPOOGJ)
	{
		MONNEIDLECH(null);
		ONNELPALJIH = null;
		GIHKAGKCKEL.KFBECIBMOEF.LBLJLJPFHBO.PMGDPILBKOB(new NLKEKFMAGPE(GIHKAGKCKEL.KFBECIBMOEF));
	}

	public bool ACLMJIBMBNA()
	{
		if (BDAOBKMKADB)
		{
			return true;
		}
		return false;
	}

	public bool EPHGADOKOGH(out GLIINMBDFHA FGKOBABLIJG)
	{
		if (!GIHKAGKCKEL.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Undercover))
		{
			FGKOBABLIJG = null;
			return false;
		}
		FGKOBABLIJG = ONNELPALJIH;
		return ONNELPALJIH != null;
	}

	public void IGEAGIOJDGK()
	{
		if (GIHKAGKCKEL.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Undercover))
		{
			HDBAKFBGOAF(GDNJEEPOOGJ: true);
		}
		else
		{
			LPGLBPCHABG();
		}
	}

	private void FODKEFCAGEE()
	{
		Singleton<MessageSystemEx>.Instance.SendMessage(1000088u, null);
	}

	public void HDBAKFBGOAF(bool GDNJEEPOOGJ)
	{
		if (!ACLMJIBMBNA() && GIHKAGKCKEL.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Undercover))
		{
			if (GIHKAGKCKEL.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Moving))
			{
				BADMHDJFNBB.NJDAHKKCOKB.MIPEMLNGIOO.FLOCMEHBKCJ();
			}
			BADMHDJFNBB.NJDAHKKCOKB.MIPEMLNGIOO.GMECPPPCFPK(GDNJEEPOOGJ);
			BADMHDJFNBB.NJDAHKKCOKB.MIPEMLNGIOO.AOENIADPBDK();
		}
	}

	public void GMLIDEGFIOM(fix64 PHLIBECGKMO, fix64 FFABEPFMOEI)
	{
		if (CDADPMIGJMO() && !ACLMJIBMBNA() && !GIHKAGKCKEL.MNBPAODDDJG.FOBPJKHOMBP && !GIHKAGKCKEL.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Battling) && !GIHKAGKCKEL.LJLGPNJMHOH.EGGGHJBPPBC(CKKFCMOLEHN.Undercover) && BADMHDJFNBB.NJDAHKKCOKB.BLMJNLLLNMN.PAEIADKPPKB())
		{
			fixV3 fixV4 = GIHKAGKCKEL.COAJIAIFHLN.DGABPKALEIJ;
			int num = fixV4.x.MOKLNBFLMFP();
			int num2 = fixV4.z.MOKLNBFLMFP();
			if (num != JBIJIODHOMA || num2 != JHENNFEIDGJ)
			{
				DMAIBPDOCDD.GHHPFGOKCEM.HFJBPBBKACI(num, num2);
				JBIJIODHOMA = num;
				JHENNFEIDGJ = num2;
			}
			DMAIBPDOCDD.GHHPFGOKCEM.OAEHGLJBDPB(num, num2, FGGMCAFECBI: false);
			LKLOCECGHBK NFAFCIDKFLG = null;
			if (DMAIBPDOCDD.GHHPFGOKCEM.KEJJKAMDLHG(GIHKAGKCKEL.COAJIAIFHLN.NNIKPDKALCI, GIHKAGKCKEL.COAJIAIFHLN.NLNIOFKGBOH.DABFGEAIMIC(), ref NFAFCIDKFLG))
			{
				MONNEIDLECH(NFAFCIDKFLG);
			}
			else
			{
				MONNEIDLECH(null);
			}
		}
	}

	public void LPGLBPCHABG()
	{
		if (!ACLMJIBMBNA())
		{
			LKLOCECGHBK lKLOCECGHBK = DMAIBPDOCDD.GHHPFGOKCEM.ECFLHPGAJCJ();
			if (lKLOCECGHBK != null && lKLOCECGHBK.PONNAEOGHMO())
			{
				BADMHDJFNBB.NJDAHKKCOKB.MIPEMLNGIOO.LAPKAJPMMBF(lKLOCECGHBK);
			}
		}
	}

	public unsafe void ANNAMAKHFOD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xE2*/;
	}

	public unsafe void ECEHICEBJCD(ref ENCGPDILLCN BLBAOLKJKLI)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = *(int*)(nint)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xE2*/;
	}

	private bool CDADPMIGJMO()
	{
		Vector3 vector = NAOPAKKNOGP - GIHKAGKCKEL.COAJIAIFHLN.NNIKPDKALCI;
		if ((0u | ((NIGOMCKIIJB - Time.timeSinceLevelLoad <= 0f) ? 1u : 0u) | ((vector.x * vector.x + vector.z * vector.z + vector.y * vector.y > 0.01f) ? 1u : 0u) | ((GIHKAGKCKEL.BFNMHCFDELN != KHMBLPGDAAK) ? 1u : 0u)) == 0)
		{
			return false;
		}
		NAOPAKKNOGP = GIHKAGKCKEL.COAJIAIFHLN.NNIKPDKALCI;
		KHMBLPGDAAK = GIHKAGKCKEL.BFNMHCFDELN;
		NIGOMCKIIJB = Time.timeSinceLevelLoad + 0.5f;
		return true;
	}
}
