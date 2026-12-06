using System.Runtime.CompilerServices;
using CommonFrameWork;
using GF2.Message;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OGILAKNLHCC : NELFCKKNDPD
{
	[CompilerGenerated]
	private sealed class PIJBLDHMBBO
	{
		public int value;

		public PIJBLDHMBBO()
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

		internal void GKANHKLPAMM(object ui)
		{
			AGAKLCLLJEN.AJCJJBBPHFH(ui as Animator, "Switch", value);
		}
	}

	private ScrollListChild FPAKBCINLEF;

	private Text JAEEMNNEDDN;

	private Text PICEKNEELPJ;

	private Text FEEDMKODPGJ;

	private Animator IIELBLPBLKC;

	private uint DHIALHLNLFH;

	private uint DONIJOKCEHD;

	private uint JIIPEPEMJPO;

	private bool DMIAIBFLMEG;

	public override void FALCDMCOLAO(bool KOIOGLNOFPH)
	{
		if (DMIAIBFLMEG)
		{
			Singleton<MessageSystemEx>.Instance.RemoveListener(1000029u, DPPEINCOBPA);
		}
	}

	private void DPPEINCOBPA(DNJBEJGCEKM DKMPBDOFJNA)
	{
		PIJBLDHMBBO CS_0024_003C_003E8__locals3 = new PIJBLDHMBBO();
		if (!DMIAIBFLMEG)
		{
			ICGIBJMKKJL.HCACLDKOOCC("预期外的情况..");
		}
		KILFIHGDDBN dataById = LKPKEOCIFAI.BIPOFGCFIAK.GetDataById(JIIPEPEMJPO);
		PICDFLDFDMD dataById2 = LKPKEOCIFAI.BHEKPJEDLOH.GetDataById(DHIALHLNLFH);
		AGAKLCLLJEN.MEGBENKDIPG(JAEEMNNEDDN, $"{dataById?.LOFOELMBDBM.EFBNCCHMFCE}-{dataById2?.LOFOELMBDBM.EFBNCCHMFCE}");
		BNLIPFPJANI dataById3 = LKPKEOCIFAI.EMDHGGNKHGL.GetDataById(DHIALHLNLFH);
		int iPHIGCPAMGO = GPBOAEFNIBK.EBKGCAEHMPK(dataById3?.HGFDJICAFFG ?? 0);
		AGAKLCLLJEN.MEGBENKDIPG(PICEKNEELPJ, HOMJKCMHFCE.OEFJKLGKDEC(iPHIGCPAMGO));
		int iPHIGCPAMGO2 = GPBOAEFNIBK.GKJKHCBHOKI(dataById3?.HIIFCEKBCJM ?? 0);
		AGAKLCLLJEN.MEGBENKDIPG(FEEDMKODPGJ, HOMJKCMHFCE.OEFJKLGKDEC(iPHIGCPAMGO2));
		CS_0024_003C_003E8__locals3.value = 0;
		if (dataById3 != null)
		{
			CS_0024_003C_003E8__locals3.value = ((dataById3.HGFDJICAFFG == 3) ? 1 : ((dataById3.HGFDJICAFFG <= 3) ? 2 : 0));
		}
		AGAKLCLLJEN.FPNPPHIPMGF(FPAKBCINLEF, ECACABAAFDJ: true);
		Singleton<GIFAMAJJIJH>.Instance.EAAAMKGNDAB(1, (object ui) =>
		{
			AGAKLCLLJEN.AJCJJBBPHFH(ui as Animator, "Switch", CS_0024_003C_003E8__locals3.value);
		}, IIELBLPBLKC);
		float num = 2f;
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(num, (object ui) =>
		{
			AGAKLCLLJEN.CIAEDPEJOJI(ui as Animator, "FadeOut");
		}, IIELBLPBLKC);
		Singleton<GIFAMAJJIJH>.Instance.IGEEDENCGJL(num + 0.3f, (object ui) =>
		{
			AGAKLCLLJEN.FPNPPHIPMGF(ui as GameObject, ECACABAAFDJ: false);
		}, FPAKBCINLEF.gameObject);
	}

	public OGILAKNLHCC()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0003: Stack underflow*/<< (int)/*Error near IL_0003: Stack underflow*/;
		/*Error near IL_0003: Unknown opcode: 0xEB*/;
	}

	public override void KHKKOIACPJF(ODBPJMAPHKG DMLAAAJAFLL)
	{
		if (DMLAAAJAFLL is EMIFBKGBNHI.AOFMLEIKJIB aOFMLEIKJIB && aOFMLEIKJIB.BLBAOLKJKLI.OJAABOLCFIE == NODFEJPDEFA.DzEthnic)
		{
			DMIAIBFLMEG = true;
			DONIJOKCEHD = aOFMLEIKJIB.BLBAOLKJKLI.NIGNAOPNOIE;
			DHIALHLNLFH = aOFMLEIKJIB.BLBAOLKJKLI.OBABGIKACIM;
			JIIPEPEMJPO = aOFMLEIKJIB.BLBAOLKJKLI.BJJDGJBHGNC;
			LuaBindingNew component = FPAKBCINLEF.JBJILGPFMHJ().GetComponent<LuaBindingNew>();
			component.DEEGNNPPAOH<Text>("mText_MapName", out JAEEMNNEDDN);
			component.DEEGNNPPAOH<Text>("mText_ResourceLevel", out PICEKNEELPJ);
			component.DEEGNNPPAOH<Text>("mText_EnemyLevel", out FEEDMKODPGJ);
			component.DEEGNNPPAOH<Animator>("mAni_Root", out IIELBLPBLKC);
			Singleton<MessageSystemEx>.Instance.AddListener(1000029u, DPPEINCOBPA);
			AGAKLCLLJEN.FPNPPHIPMGF(FPAKBCINLEF, ECACABAAFDJ: true);
			AGAKLCLLJEN.FPNPPHIPMGF(FPAKBCINLEF, ECACABAAFDJ: false);
		}
	}

	public override void GDCNKNLNPAN(LuaBindingNew JFECKPKINIC)
	{
		JFECKPKINIC.DEEGNNPPAOH<ScrollListChild>("mChild_EthnicMapInfoRoot", out FPAKBCINLEF);
	}
}
