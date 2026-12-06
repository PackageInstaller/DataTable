using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class ABAIDPCHJDJ
{
	public enum IGPHNBGIHAL
	{
		Text,
		TextMeshPro
	}

	public class ICIMCONEAKL
	{
		public string AHAPJDKOEGM;

		public string AGBKEMFHLGB;

		public string AGHEFOEJHIA;

		public string CHNOMLPNCMC;

		public string OEANIOELFDE;

		public bool KILFFBEDJAC(IGPHNBGIHAL PAPJDGEPNMB, string FFEGMLGELLA, out string LJOKKHADJFE)
		{
			string text = string.Empty;
			switch (PAPJDGEPNMB)
			{
			case IGPHNBGIHAL.Text:
				text = OEANIOELFDE;
				if (!string.IsNullOrEmpty(AGBKEMFHLGB))
				{
					FFEGMLGELLA = AGBKEMFHLGB;
				}
				break;
			case IGPHNBGIHAL.TextMeshPro:
				FFEGMLGELLA = AHAPJDKOEGM;
				text = AGHEFOEJHIA;
				break;
			}
			if (string.IsNullOrEmpty(FFEGMLGELLA))
			{
				LJOKKHADJFE = null;
				return false;
			}
			LJOKKHADJFE = "Assets/_UI/Fonts/" + FFEGMLGELLA + CHNOMLPNCMC + "." + text;
			return true;
		}

		public ICIMCONEAKL()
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

	public bool PJPFOHOGEGG;

	private ICIMCONEAKL IHEKPAAKIAH = new ICIMCONEAKL
	{
		AGBKEMFHLGB = "ArtSP",
		AHAPJDKOEGM = "ArtSP SDF",
		AGHEFOEJHIA = "asset",
		OEANIOELFDE = "OTF",
		CHNOMLPNCMC = "SP"
	};

	private Dictionary<DMKMMCGGAKC, ICIMCONEAKL> CGJHLHMCABN = new Dictionary<DMKMMCGGAKC, ICIMCONEAKL> { 
	{
		DMKMMCGGAKC.JA_JP,
		new ICIMCONEAKL
		{
			AHAPJDKOEGM = "NOTOSANSHANS-MEDIUM SDF Static",
			AGHEFOEJHIA = "asset",
			OEANIOELFDE = "ttf",
			CHNOMLPNCMC = "_JP"
		}
	} };

	[CompilerGenerated]
	private bool INLDAPOIDGG__BackingField;

	public DMKMMCGGAKC ELPPGBNJNGN
	{
		get
		{
			if (null == GameRoot.Instance)
			{
				return DMKMMCGGAKC.CN;
			}
			return GameRoot.Instance.LanguageType;
		}
	}

	public bool BMFPGDGBFFM
	{
		[CompilerGenerated]
		get
		{
			return INLDAPOIDGG__BackingField;
		}
		[CompilerGenerated]
		set
		{
			INLDAPOIDGG__BackingField = value;
		}
	}

	public bool AGHHHKJLHOB(string FFEGMLGELLA)
	{
		if (FFEGMLGELLA == null)
		{
			return true;
		}
		if (!FCINAFGKPBI(out var OBNMBOEEIEP))
		{
			return true;
		}
		return FFEGMLGELLA.Contains(OBNMBOEEIEP.CHNOMLPNCMC);
	}

	public bool FCINAFGKPBI(out ICIMCONEAKL OBNMBOEEIEP)
	{
		if (PJPFOHOGEGG)
		{
			OBNMBOEEIEP = IHEKPAAKIAH;
			return true;
		}
		return CGJHLHMCABN.TryGetValue(ELPPGBNJNGN, out OBNMBOEEIEP);
	}
}
