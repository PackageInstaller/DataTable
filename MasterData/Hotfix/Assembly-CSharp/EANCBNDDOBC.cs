using System.Collections.Generic;
using System.Runtime.CompilerServices;
using AVG3D.Common;
using AVG3DSystem;
using CommonFrameWork;

public class EANCBNDDOBC : MHBKGGJEDMD
{
	public static readonly string ECJPNHKLFGG = "{}";

	private string JOHINCHGHBJ;

	private AVG3DCommand_Text FODAJDKIILM;

	[CompilerGenerated]
	private DCHOHJHIGOA EPHPHNDFEDE__BackingField;

	[CompilerGenerated]
	private string JLAMLIKNJBB__BackingField;

	[CompilerGenerated]
	private List<string> AEHPMODCKNB__BackingField = new List<string>();

	[CompilerGenerated]
	private string KCFHGOJABHK__BackingField;

	[CompilerGenerated]
	private List<string> PDHPABLGAMG__BackingField = new List<string>();

	[CompilerGenerated]
	private float FOIBMDEBGCN__BackingField;

	[CompilerGenerated]
	private JDLDAFBAMGN HEPJJOHHNPF__BackingField;

	[CompilerGenerated]
	private bool DNOEIDFFNBO__BackingField;

	public AVG3DUguiManager.LAKABAJICPP NHBGBMMLOGE;

	private DCHOHJHIGOA PJFPPHFPEHB
	{
		[CompilerGenerated]
		get
		{
			return EPHPHNDFEDE__BackingField;
		}
		[CompilerGenerated]
		set
		{
			EPHPHNDFEDE__BackingField = value;
		}
	}

	public string KGFLFNHIFGJ
	{
		[CompilerGenerated]
		get
		{
			return JLAMLIKNJBB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			JLAMLIKNJBB__BackingField = value;
		}
	}

	public List<string> HGGJLBJOPII
	{
		[CompilerGenerated]
		get
		{
			return AEHPMODCKNB__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			AEHPMODCKNB__BackingField = value;
		}
	}

	public string ODABMLGKIBL
	{
		[CompilerGenerated]
		get
		{
			return KCFHGOJABHK__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KCFHGOJABHK__BackingField = value;
		}
	}

	public List<string> PMODPKLLDCA
	{
		[CompilerGenerated]
		get
		{
			return PDHPABLGAMG__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			PDHPABLGAMG__BackingField = value;
		}
	}

	public string CBNIIGINBJG
	{
		get
		{
			if (HGGJLBJOPII.Count <= 0)
			{
				return "";
			}
			return HGGJLBJOPII.get_Item(0);
		}
	}

	public string EMGFEMFJGCG
	{
		get
		{
			if (PMODPKLLDCA.Count <= 0)
			{
				return "";
			}
			return PMODPKLLDCA.get_Item(0);
		}
	}

	public float OLNEDDOIPIF
	{
		[CompilerGenerated]
		get
		{
			return FOIBMDEBGCN__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FOIBMDEBGCN__BackingField = value;
		}
	}

	public JDLDAFBAMGN POLHFIHFEGP
	{
		[CompilerGenerated]
		get
		{
			return HEPJJOHHNPF__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			HEPJJOHHNPF__BackingField = value;
		}
	}

	public bool FODBJDFHHJC
	{
		[CompilerGenerated]
		get
		{
			return DNOEIDFFNBO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DNOEIDFFNBO__BackingField = value;
		}
	}

	private void LPFHCCGGBCE()
	{
		ODABMLGKIBL = NHHAILKKDGO.GHANPBPAOJN(FODAJDKIILM.avgContentId, FODAJDKIILM.text);
		if (!string.IsNullOrEmpty(ODABMLGKIBL))
		{
			if (Singleton<AccountNetCmdHandler>.Instance.IsLogin())
			{
				ODABMLGKIBL = ODABMLGKIBL.Replace(ECJPNHKLFGG, Singleton<AccountNetCmdHandler>.Instance.GetName());
			}
			else
			{
				ODABMLGKIBL = ODABMLGKIBL.Replace(ECJPNHKLFGG, LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(AdvEngineController.CommanderHintID).EIMFKKINHMG.EFBNCCHMFCE);
			}
		}
	}

	public override bool KOKDAPHLDLA(AVG3DEngine KABEFJGNOMD)
	{
		if (base.KOKDAPHLDLA(KABEFJGNOMD))
		{
			return true;
		}
		if (KABEFJGNOMD.AKFBPHIKGDJ.LOBBBCCNBKF)
		{
			if (KABEFJGNOMD.IBLHFEPPAHI.OJHAKNGPOEN)
			{
				return KABEFJGNOMD.HFHHKHIGFJG.LMKFINDJGCA;
			}
			if (!KABEFJGNOMD.EEIOAOJHJIA.HKILHFBIHCB(HGGJLBJOPII))
			{
				return KABEFJGNOMD.HFHHKHIGFJG.LMKFINDJGCA;
			}
			return true;
		}
		return KABEFJGNOMD.HFHHKHIGFJG.LMKFINDJGCA;
	}

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
		if (!KABEFJGNOMD.IBLHFEPPAHI.OJHAKNGPOEN)
		{
			KABEFJGNOMD.EEIOAOJHJIA.IKBOJEHNEGJ();
			if (FODAJDKIILM != null && !FODAJDKIILM.IsMergeCommand)
			{
				for (int i = 0; i < HGGJLBJOPII.Count; i++)
				{
					string dCILFHENEEI = HGGJLBJOPII.get_Item(i);
					string jLJHBKBMGJD = ((i < PMODPKLLDCA.Count) ? PMODPKLLDCA.get_Item(i) : "");
					KABEFJGNOMD.EEIOAOJHJIA.BDMJNEDNEBM(dCILFHENEEI, jLJHBKBMGJD, null);
				}
			}
		}
		else if (FODAJDKIILM != null && !FODAJDKIILM.IsMergeCommand)
		{
			for (int j = 0; j < HGGJLBJOPII.Count; j++)
			{
				string text = HGGJLBJOPII.get_Item(j);
				string text2 = ((j < PMODPKLLDCA.Count) ? PMODPKLLDCA.get_Item(j) : "");
				if (text != "" && text2 != "")
				{
					KABEFJGNOMD.EEIOAOJHJIA.BDMJNEDNEBM(text, text2, null);
				}
			}
		}
		KABEFJGNOMD.HFHHKHIGFJG.LHBFPKGGNHA(this);
	}

	private void CHAEFPGPOON()
	{
		List<string> list = new List<string>();
		List<string> list2 = new List<string>();
		if (FODAJDKIILM.voiceIdList != null && FODAJDKIILM.voiceIdList.Count > 0)
		{
			list.AddRange(FODAJDKIILM.voiceIdList);
		}
		else if (!string.IsNullOrEmpty(FODAJDKIILM.voiceId))
		{
			list.Add(FODAJDKIILM.voiceId);
		}
		if (FODAJDKIILM.femaleVoiceIdList != null && FODAJDKIILM.femaleVoiceIdList.Count > 0)
		{
			list2.AddRange(FODAJDKIILM.femaleVoiceIdList);
		}
		else if (!string.IsNullOrEmpty(FODAJDKIILM.femaleVoiceId))
		{
			list2.Add(FODAJDKIILM.femaleVoiceId);
		}
		foreach (string item2 in (Singleton<AccountNetCmdHandler>.Instance.IsLogin() && Singleton<AccountNetCmdHandler>.Instance.CLPGOAKMEDD == 1 && list2.Count > 0) ? list2 : list)
		{
			if (JGEJNDODHIP.FNGCCMMKDEK(item2))
			{
				PMODPKLLDCA.Add("");
				continue;
			}
			IAOHMINEFJH dataById = LKPKEOCIFAI.LJFPCGBLKPD.GetDataById(item2.BGEHJPHGIKO(), ignoreEmpty: true);
			if (dataById == null)
			{
				PMODPKLLDCA.Add(item2);
				continue;
			}
			string item = item2;
			if (GameRoot.Instance.LanguageType == DMKMMCGGAKC.CN)
			{
				item = dataById.ILOAPLDIDNI;
			}
			else if (GameRoot.Instance.LanguageType == DMKMMCGGAKC.JA_JP)
			{
				item = dataById.KFPILMLNGCL;
			}
			else if (GameRoot.Instance.LanguageType == DMKMMCGGAKC.EN_US)
			{
				item = dataById.OADPAGFMHNP;
			}
			else if (GameRoot.Instance.LanguageType == DMKMMCGGAKC.KO_KR)
			{
				item = dataById.OJPIKFJHAPN;
			}
			PMODPKLLDCA.Add(item);
		}
	}

	public EANCBNDDOBC(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			FODBJDFHHJC = true;
			FODAJDKIILM = KILDIENPFIK as AVG3DCommand_Text;
			if (FODAJDKIILM.speakerCharacterList != null && FODAJDKIILM.speakerCharacterList.Count > 0)
			{
				HGGJLBJOPII.AddRange(FODAJDKIILM.speakerCharacterList);
			}
			else if (!string.IsNullOrEmpty(FODAJDKIILM.speakerCharacter))
			{
				HGGJLBJOPII.Add(FODAJDKIILM.speakerCharacter);
			}
			KGFLFNHIFGJ = NHHAILKKDGO.GHANPBPAOJN(FODAJDKIILM.speakerNameId, FODAJDKIILM.speakerName);
			if (KGFLFNHIFGJ == "{}" && Singleton<AccountNetCmdHandler>.Instance.IsLogin())
			{
				KGFLFNHIFGJ = Singleton<AccountNetCmdHandler>.Instance.GetName();
			}
			LPFHCCGGBCE();
			CHAEFPGPOON();
		}
		else
		{
			FODBJDFHHJC = false;
		}
		POLHFIHFEGP = JDLDAFBAMGN.InputBrPage;
		OLNEDDOIPIF = 0.3f;
	}

	public override void IOBOFNIBBHM(DCHOHJHIGOA JPOCADNPBHI)
	{
		PJFPPHFPEHB = JPOCADNPBHI;
		PJFPPHFPEHB.OJFJACNBIDD(this);
	}
}
