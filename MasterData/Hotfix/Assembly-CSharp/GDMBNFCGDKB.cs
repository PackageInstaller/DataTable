using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AVG3D.Common;
using AVG3DSystem;
using CommonFrameWork;
using Lobby.World;
using UnityEngine;

public class GDMBNFCGDKB : MHBKGGJEDMD
{
	[CompilerGenerated]
	private sealed class HMFDJPMHKPM
	{
		public PGHHLLCJJJH partyData;

		public Action _003C_003E9__2;

		internal void LEFKIKICFAB()
		{
			if (partyData.KFONHAGKEMM != 0)
			{
				MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.HCGAAHFKMGH = true;
				Singleton<ELCLECKEIGP>.Instance.LLNIFLLHDHH(partyData.IHCHOJFOAAJ);
			}
		}

		internal void BCIPKFAJJNE()
		{
			if (AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.IBLHFEPPAHI.MetaData != null)
			{
				AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.IBLHFEPPAHI.MetaData.JAGIHOMJNHF(() =>
				{
					if (partyData.KFONHAGKEMM != 0)
					{
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.HCGAAHFKMGH = true;
						Singleton<ELCLECKEIGP>.Instance.LLNIFLLHDHH(partyData.IHCHOJFOAAJ);
					}
				});
			}
			AVG3DMainSystem.IMEHFOJFKKB.ALDDGIOOJEO();
		}

		public HMFDJPMHKPM()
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

	private AVG3DCommand_ExternalOptions APMMOBMAACP;

	public List<AVG3DCommand_Selection.AVG3DSelectionData> KIBAJBJAOOC = new List<AVG3DCommand_Selection.AVG3DSelectionData>();

	private List<BIMHIAPDNGO.CGOOJLLCNAG> GEHPJCNDICA = new List<BIMHIAPDNGO.CGOOJLLCNAG>();

	private AVG3DCommand_Selection.DGEEGGHFGMI NHMGDCAIBCG = AVG3DCommand_Selection.DGEEGGHFGMI.SideOption;

	private int MJLOJFKOEED = -1;

	public override void HCNACLAIJAB(AVG3DEngine KABEFJGNOMD)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 99;
		/*Error near IL_0004: Read out of bounds.*/;
	}

	public override bool KOKDAPHLDLA(AVG3DEngine KABEFJGNOMD)
	{
		if (base.KOKDAPHLDLA(KABEFJGNOMD))
		{
			return true;
		}
		if (!KABEFJGNOMD.BAECKMHJHKB.KMBPEBMHKDL.NKJEJJMOLDA && KABEFJGNOMD.BAECKMHJHKB.KMBPEBMHKDL.CGCMCHPJEMK && MJLOJFKOEED != KABEFJGNOMD.BAECKMHJHKB.KMBPEBMHKDL.MJLOJFKOEED)
		{
			MJLOJFKOEED = KABEFJGNOMD.BAECKMHJHKB.KMBPEBMHKDL.MJLOJFKOEED;
			KABEFJGNOMD.BAECKMHJHKB.OJAGMAGBNPK();
			return true;
		}
		if (!KABEFJGNOMD.BAECKMHJHKB.KMBPEBMHKDL.CGCMCHPJEMK)
		{
			MJLOJFKOEED = -1;
		}
		return !KABEFJGNOMD.BAECKMHJHKB.KMBPEBMHKDL.NKJEJJMOLDA;
	}

	public override void IOBOFNIBBHM(DCHOHJHIGOA JPOCADNPBHI)
	{
	}

	public override void OIABGGFHNCL()
	{
		base.OIABGGFHNCL();
	}

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
		if (KABEFJGNOMD.IBLHFEPPAHI.MetaData == null)
		{
			return;
		}
		AKBMAMGKBOL(KABEFJGNOMD);
		GEHPJCNDICA = KABEFJGNOMD.IBLHFEPPAHI.MetaData.PHOIJBLDBPC;
		if (GEHPJCNDICA.Count == 0)
		{
			return;
		}
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		foreach (AVG3DCommand_Selection.AVG3DSelectionData item in KIBAJBJAOOC)
		{
			dictionary.set_Item(item.optionIndex, NHHAILKKDGO.GHANPBPAOJN(item.avgContentId, item.avgContentText));
		}
		KABEFJGNOMD.IBLHFEPPAHI.MetaData.CDIEPHMJOCM(dictionary);
		KABEFJGNOMD.BAECKMHJHKB.KMBPEBMHKDL.HJLNLEADINB(HCLCAPMABPE: true);
		HEKHEAHDAFN.DKNAPGFFHBI.BDBOFIBPHPH(HEKHEAHDAFN.IBLHFEPPAHI.MetaData.NPFFJOHJHOD, HEKHEAHDAFN.IBLHFEPPAHI.MetaData.MDOBHPAOEME);
		if (KABEFJGNOMD.DKNAPGFFHBI.IMFMKLGPHBM > 0 && NHMGDCAIBCG == AVG3DCommand_Selection.DGEEGGHFGMI.SideOption)
		{
			KABEFJGNOMD.AKFBPHIKGDJ.OKJPIALLPEA();
			KABEFJGNOMD.CAEHMHJDEHC.PHKNECEDHDE();
			KABEFJGNOMD.DKNAPGFFHBI.FJCKNDEFDKB(AVG3DSelectionManager.LHPPDBPLIOO.SideOption);
		}
		KABEFJGNOMD.BOMPOBOAJCD();
		KABEFJGNOMD.AKCBLNDDJFG();
	}

	private void AKBMAMGKBOL(AVG3DEngine KABEFJGNOMD)
	{
		if (KABEFJGNOMD.IBLHFEPPAHI.MetaData.PHOIJBLDBPC.Count != 0 || KABEFJGNOMD.IBLHFEPPAHI.MetaData.NAHEPDAHGII == null)
		{
			return;
		}
		HMFDJPMHKPM CS_0024_003C_003E8__locals4 = new HMFDJPMHKPM();
		CS_0024_003C_003E8__locals4.partyData = KABEFJGNOMD.IBLHFEPPAHI.MetaData.NAHEPDAHGII;
		List<BIMHIAPDNGO.CGOOJLLCNAG> list = new List<BIMHIAPDNGO.CGOOJLLCNAG>();
		AGHCPJJAOJM dataById = LKPKEOCIFAI.CCIAMLCDBAA.GetDataById(511L);
		Sprite iFECOKPIPNB = null;
		if (dataById != null)
		{
			iFECOKPIPNB = APCFNMEIDEM.PLFANNNABBO(string.Format(dataById.KGEGBMIBGFD, CS_0024_003C_003E8__locals4.partyData.DJHKCIMONGH));
		}
		string gKLHMFMBJBG = "";
		if (KABEFJGNOMD.IBLHFEPPAHI.MetaData.KAALFCONENL != null)
		{
			gKLHMFMBJBG = JPKBLHJDOAI.MEKONCAOKFG(KABEFJGNOMD.IBLHFEPPAHI.MetaData.KAALFCONENL.MOLMKCBPIAH);
		}
		list.Add(new BIMHIAPDNGO.CGOOJLLCNAG(gKLHMFMBJBG, () =>
		{
			if (AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.IBLHFEPPAHI.MetaData != null)
			{
				AVG3DMainSystem.IMEHFOJFKKB.AFCNKFAELJK.IBLHFEPPAHI.MetaData.JAGIHOMJNHF(() =>
				{
					if (CS_0024_003C_003E8__locals4.partyData.KFONHAGKEMM != 0)
					{
						MonoSingleton<LobbyHelper>.IMEHFOJFKKB.EventManager.HCGAAHFKMGH = true;
						Singleton<ELCLECKEIGP>.Instance.LLNIFLLHDHH(CS_0024_003C_003E8__locals4.partyData.IHCHOJFOAAJ);
					}
				});
			}
			AVG3DMainSystem.IMEHFOJFKKB.ALDDGIOOJEO();
		}, iFECOKPIPNB, 1u));
		list.Add(new BIMHIAPDNGO.CGOOJLLCNAG("", () =>
		{
			/*Error near IL_0002: Invalid metadata token*/;
		}, null, 2u));
		KABEFJGNOMD.IBLHFEPPAHI.MetaData.MANDJJAKHKB(0u, list);
	}

	public override bool PIPFPHLHFGG()
	{
		//IL_0002: Unsupported input type for neg.
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0004: Expected Obj, but got Unknown
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0003: Read out of bounds.*/;
	}

	public GDMBNFCGDKB(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			APMMOBMAACP = KILDIENPFIK as AVG3DCommand_ExternalOptions;
			KIBAJBJAOOC = APMMOBMAACP.selections;
		}
	}
}
