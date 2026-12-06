using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using Google.Protobuf.Collections;
using Sirenix.Utilities;
using UnityEngine;

public class JAIIJHEMOBD : Singleton<JAIIJHEMOBD>
{
	[CompilerGenerated]
	private sealed class NCEMGHOCDJB
	{
		public uint entranceId;

		internal void OPPPFEIJKOB(int code)
		{
			if (code == -1000001)
			{
				KCGABDGICPG dataById = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(entranceId);
				LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById.FFLDLHLGKPA).JFGMAJNDNND.TryGetValue(23001u, out var value);
				if (value != 0)
				{
					KPBALDCGKDF lCHDHKPOFMB = new KPBALDCGKDF
					{
						OJNOJFPFELD = value,
						KDABBICNPDJ = entranceId
					};
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAuditionMainPanel, lCHDHKPOFMB);
				}
			}
		}

		public NCEMGHOCDJB()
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

	[CompilerGenerated]
	private sealed class MLIIAMHGOJG
	{
		public bool isAgain;

		public uint auditionId;

		public uint stageId;

		public uint entranceId;

		public MLIIAMHGOJG()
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

		internal void BPCBNCIDADB(int code)
		{
			if (code == -1000001 && !isAgain)
			{
				ACNOLGCPLHF lCHDHKPOFMB = new ACNOLGCPLHF
				{
					OJNOJFPFELD = auditionId,
					GICFPAGICGE = stageId,
					DFEOIGMPEBP = entranceId
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAuditionGamePanel, lCHDHKPOFMB);
			}
		}
	}

	public static Color OOMNGHLFLPB = BJELBPNBMGF.JPDCCPKBBJJ("78e4f4");

	public static Color PEMGJJNEAMH = BJELBPNBMGF.JPDCCPKBBJJ("c858f6");

	public static Color JDKIBIIPHBE = BJELBPNBMGF.JPDCCPKBBJJ("ff4252");

	public static Color KLHNMMLDFIK = BJELBPNBMGF.JPDCCPKBBJJ("ffe83c");

	public static Color BEFNLPLJIAI = BJELBPNBMGF.JPDCCPKBBJJ("635b5f");

	public static string KMEEIMEDJID = "AuditionShowPptKey";

	public static string PMHEMMIHFLA = "AuditionShowPptSpKey";

	private static int KMPPOHIPPHM = 3041;

	private static int KHGANEGMIIN = 3042;

	private Dictionary<string, GameObject> CEAPLNNJLGE = new Dictionary<string, GameObject>();

	private RepeatedField<uint> LBHHGCNEBFE = new RepeatedField<uint>();

	private List<JLLONHJGFDF> GILMGCADLKN = new List<JLLONHJGFDF>();

	public GameObject KBDKKIBILPH(string KABMNOLANPI)
	{
		if (CEAPLNNJLGE.TryGetValue(KABMNOLANPI, out var value) && value != null)
		{
			return value;
		}
		return IMGACFHKPOP(KABMNOLANPI);
	}

	public bool CCJCDDDMHML(uint LCHBIFICKIB)
	{
		KCGABDGICPG dataById = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(LCHBIFICKIB);
		LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById.FFLDLHLGKPA).BFPEBBPGAEB.TryGetValue(23001u, out var value);
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		FIIHKPPPKLA fIIHKPPPKLA = ((value == 0) ? LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById.PFINJNBFBFG) : LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(value));
		if (fIIHKPPPKLA.INGKKACELNO > num || fIIHKPPPKLA.ONICPOLHFEP < num)
		{
			return true;
		}
		return false;
	}

	public void NBKMHPGHEHE(uint KDABBICNPDJ)
	{
		NCEMGHOCDJB CS_0024_003C_003E8__locals4 = new NCEMGHOCDJB();
		CS_0024_003C_003E8__locals4.entranceId = KDABBICNPDJ;
		Singleton<CKBFIFNGCJJ>.Instance.EDEJJDHDHLP(CS_0024_003C_003E8__locals4.entranceId, 23001u, (int code) =>
		{
			if (code == -1000001)
			{
				KCGABDGICPG dataById = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(CS_0024_003C_003E8__locals4.entranceId);
				LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById.FFLDLHLGKPA).JFGMAJNDNND.TryGetValue(23001u, out var value);
				if (value != 0)
				{
					KPBALDCGKDF lCHDHKPOFMB = new KPBALDCGKDF
					{
						OJNOJFPFELD = value,
						KDABBICNPDJ = CS_0024_003C_003E8__locals4.entranceId
					};
					Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAuditionMainPanel, lCHDHKPOFMB);
				}
			}
		});
	}

	private JLLONHJGFDF DAHEKPLMPAC()
	{
		int num = UnityEngine.Random.Range(0, 100);
		if (num < 25)
		{
			return JLLONHJGFDF.Up;
		}
		if (num < 50)
		{
			return JLLONHJGFDF.Down;
		}
		if (num < 75)
		{
			return JLLONHJGFDF.Left;
		}
		return JLLONHJGFDF.Right;
	}

	public long JGMLMMPNMCD(long DJBGJECPPLA, int JMPNLFAMLOO)
	{
		return ((DateTimeOffset)DateTimeOffset.FromUnixTimeSeconds(DJBGJECPPLA).LocalDateTime.AddHours(JMPNLFAMLOO)).ToUnixTimeSeconds();
	}

	private GameObject IMGACFHKPOP(string KABMNOLANPI)
	{
		if (!CEAPLNNJLGE.TryGetValue(KABMNOLANPI, out var value) || value == null)
		{
			value = Singleton<JIHMNDGPNMF>.Instance.CHKBMBHAMEE(KABMNOLANPI);
			CEAPLNNJLGE.set_Item(KABMNOLANPI, value);
		}
		return value;
	}

	public bool JCAEJFKBEFI(uint LCHBIFICKIB)
	{
		if (CCJCDDDMHML(LCHBIFICKIB))
		{
			MNAAGFGOLPM();
			return true;
		}
		return false;
	}

	public long IMPGHCAPJFD(uint KDABBICNPDJ, uint PAPNJOHELJJ)
	{
		KCGABDGICPG dataById = LKPKEOCIFAI.JLFLFIOBJGF.GetDataById(KDABBICNPDJ);
		LKPKEOCIFAI.ACLKNDNHHOK.GetDataById(dataById.FFLDLHLGKPA).BFPEBBPGAEB.TryGetValue(23001u, out var value);
		long num = DKPKAKAEJLO.IMEHFOJFKKB.HEOMKHKAJHD();
		DNAENOMKKCH dataById2 = LKPKEOCIFAI.DANCCDPBNBH.GetDataById(PAPNJOHELJJ);
		FIIHKPPPKLA fIIHKPPPKLA = ((value == 0) ? LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(dataById.PFINJNBFBFG) : LKPKEOCIFAI.ABDEIBIAMGA.GetDataById(value));
		return JGMLMMPNMCD(fIIHKPPPKLA.INGKKACELNO, (int)dataById2.EAFGFACGJOP) - num;
	}

	public bool BFOEBIFAFKJ(uint LCHBIFICKIB)
	{
		if (Singleton<CKBFIFNGCJJ>.Instance.MFCENFDGFOI != null)
		{
			foreach (KeyValuePair<uint, ENEJONPGABA.DAIPJJAJCCM.LBAHKDHADOM> item in Singleton<CKBFIFNGCJJ>.Instance.MFCENFDGFOI.HPOFMLPILJM)
			{
				if (IMPGHCAPJFD(LCHBIFICKIB, item.Key) <= 0 && item.Value.IDHNKHMOEHN && PlayerPrefs.GetInt(string.Format(OIHFKIBAEJA.OFMMNCIMDCJ, Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK, LCHBIFICKIB, item.Key), 0) <= 0)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void FFOEFGOHJIG(uint PAPNJOHELJJ)
	{
		DNAENOMKKCH dataById = LKPKEOCIFAI.DANCCDPBNBH.GetDataById(PAPNJOHELJJ);
		IMGACFHKPOP(dataById.NGNAMNGMGKE);
		IMGACFHKPOP(dataById.FCCMDPEEAPL);
		IMGACFHKPOP(dataById.LBCGGMIOFAI);
		LBHHGCNEBFE = LKPKEOCIFAI.FMDGMJHHDDJ.GetDataById(dataById.IECJNDKOMGI)?.BJHIGAPDGBP;
		if (LBHHGCNEBFE != null)
		{
			LBHHGCNEBFE.Sort(BABNFDCHFFA);
		}
	}

	public bool LOKPMHELJCM(Action JJKNCOLEFOO = null, bool KOIOGLNOFPH = false, bool EJJGOFIFDCB = false)
	{
		if ((PlayerPrefs.GetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + (EJJGOFIFDCB ? PMHEMMIHFLA : KMEEIMEDJID), 0) == 0) | KOIOGLNOFPH)
		{
			FKICILOIMDJ.JIBCDPEOKFD(EJJGOFIFDCB ? KHGANEGMIIN : KMPPOHIPPHM, 0, 0, 0, JJKNCOLEFOO);
			PlayerPrefs.SetInt(Singleton<AccountNetCmdHandler>.Instance.EEKPIJAHOFK + (EJJGOFIFDCB ? PMHEMMIHFLA : KMEEIMEDJID), 1);
			return true;
		}
		return false;
	}

	public List<JLLONHJGFDF> HOIPCDGHNBJ(uint INBEPFFJIJG)
	{
		GILMGCADLKN.Clear();
		for (int i = 0; i < INBEPFFJIJG; i++)
		{
			JLLONHJGFDF item = DAHEKPLMPAC();
			GILMGCADLKN.Add(item);
		}
		return GILMGCADLKN;
	}

	public void MNAAGFGOLPM()
	{
		MessageBox.FJCKNDEFDKB(HOMJKCMHFCE.OEFJKLGKDEC(64), HOMJKCMHFCE.OEFJKLGKDEC(320022), null, (object d) =>
		{
			_ = 3;
			/*Error near IL_0001: Unknown opcode: 0xEC*/;
		}, KOOODOBOGBA.OFPKOLFGBEM.Default);
	}

	public RepeatedField<uint> KOJCILHGHNE()
	{
		return LBHHGCNEBFE;
	}

	private int BABNFDCHFFA(uint MDLJCPCEJCM, uint JNMGEKPDOCF)
	{
		LLGGCJLFLMN dataById = LKPKEOCIFAI.ENHNKCCOFNF.GetDataById(MDLJCPCEJCM);
		LLGGCJLFLMN dataById2 = LKPKEOCIFAI.ENHNKCCOFNF.GetDataById(JNMGEKPDOCF);
		return (int)(dataById.EJPFKIGEEMB - dataById2.EJPFKIGEEMB);
	}

	public void MMCNMBEOHBH(uint KDABBICNPDJ, uint NEMENLNAMKJ, uint PAPNJOHELJJ, bool DBLNLGLKNDP = false)
	{
		MLIIAMHGOJG CS_0024_003C_003E8__locals10 = new MLIIAMHGOJG();
		CS_0024_003C_003E8__locals10.isAgain = DBLNLGLKNDP;
		CS_0024_003C_003E8__locals10.auditionId = NEMENLNAMKJ;
		CS_0024_003C_003E8__locals10.stageId = PAPNJOHELJJ;
		CS_0024_003C_003E8__locals10.entranceId = KDABBICNPDJ;
		Singleton<CKBFIFNGCJJ>.Instance.JGJHDKEPGHE(CS_0024_003C_003E8__locals10.entranceId, 23001u, CS_0024_003C_003E8__locals10.stageId, (int code) =>
		{
			if (code == -1000001 && !CS_0024_003C_003E8__locals10.isAgain)
			{
				ACNOLGCPLHF lCHDHKPOFMB = new ACNOLGCPLHF
				{
					OJNOJFPFELD = CS_0024_003C_003E8__locals10.auditionId,
					GICFPAGICGE = CS_0024_003C_003E8__locals10.stageId,
					DFEOIGMPEBP = CS_0024_003C_003E8__locals10.entranceId
				};
				Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIAuditionGamePanel, lCHDHKPOFMB);
			}
		});
	}
}
