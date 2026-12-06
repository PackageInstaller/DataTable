using UnityEngine;

public class EKPNAOEFING
{
	public enum PEEMNEMIEHK
	{
		Bool,
		Float,
		Int,
		String
	}

	public enum AABMOFGOPFD
	{
		Default,
		System,
		Const
	}

	private string JJHIEGJDPCP;

	private PEEMNEMIEHK PAPJDGEPNMB;

	private bool GJNGNNLLMJP;

	private float PNCCNNBDCBN;

	private int KPPHBFKJPKM;

	private string KLBMEOMAFIA;

	private AABMOFGOPFD CJCKPHIPEGA;

	public string OMLJOLDNBOE => JJHIEGJDPCP;

	public PEEMNEMIEHK NLCEOGLCJCH => PAPJDGEPNMB;

	public object OKGDADKEBFL
	{
		get
		{
			return FJKDHFICEAC();
		}
		set
		{
			INFOGBEMBLB(value);
		}
	}

	public bool FHFMMCHILHP
	{
		get
		{
			if (NLCEOGLCJCH != PEEMNEMIEHK.Bool)
			{
				Debug.LogErrorFormat("Parameter [{0}] is not Bool type. This type is {1} ", OMLJOLDNBOE, NLCEOGLCJCH);
				return false;
			}
			return GJNGNNLLMJP;
		}
		set
		{
			if (NLCEOGLCJCH != PEEMNEMIEHK.Bool)
			{
				Debug.LogErrorFormat("Parameter [{0}] is not Bool type. This type is {1} ", OMLJOLDNBOE, NLCEOGLCJCH);
			}
			else
			{
				GJNGNNLLMJP = value;
			}
		}
	}

	public float EJGKDHBPJHO
	{
		get
		{
			if (NLCEOGLCJCH != PEEMNEMIEHK.Float)
			{
				Debug.LogErrorFormat("Parameter [{0}] is not Float type. This type is {1} ", OMLJOLDNBOE, NLCEOGLCJCH);
				return 0f;
			}
			return PNCCNNBDCBN;
		}
		set
		{
			if (NLCEOGLCJCH != PEEMNEMIEHK.Float)
			{
				Debug.LogErrorFormat("Parameter [{0}] is not Float type. This type is {1} ", OMLJOLDNBOE, NLCEOGLCJCH);
			}
			else
			{
				PNCCNNBDCBN = value;
			}
		}
	}

	public int MPLIAOHHMHE
	{
		get
		{
			if (NLCEOGLCJCH != PEEMNEMIEHK.Int)
			{
				Debug.LogErrorFormat("Parameter [{0}] is not Int type. This type is {1} ", OMLJOLDNBOE, NLCEOGLCJCH);
				return 0;
			}
			return KPPHBFKJPKM;
		}
		set
		{
			if (NLCEOGLCJCH != PEEMNEMIEHK.Int)
			{
				Debug.LogErrorFormat("Parameter [{0}] is not Int type. This type is {1} ", OMLJOLDNBOE, NLCEOGLCJCH);
			}
			else
			{
				KPPHBFKJPKM = value;
			}
		}
	}

	public string FEGBNMBHLLI
	{
		get
		{
			if (NLCEOGLCJCH != PEEMNEMIEHK.String)
			{
				Debug.LogErrorFormat("Parameter [{0}] is not String type. This type is {1} ", OMLJOLDNBOE, NLCEOGLCJCH);
				return "";
			}
			return KLBMEOMAFIA;
		}
		set
		{
			if (NLCEOGLCJCH != PEEMNEMIEHK.String)
			{
				Debug.LogErrorFormat("Parameter [{0}] is not String type. This type is {1} ", OMLJOLDNBOE, NLCEOGLCJCH);
			}
			else
			{
				KLBMEOMAFIA = value;
			}
		}
	}

	public AABMOFGOPFD HBPGGGBHOPK => CJCKPHIPEGA;

	public string BBBGCIGNIBI
	{
		get
		{
			switch (NLCEOGLCJCH)
			{
			case PEEMNEMIEHK.Bool:
				return GJNGNNLLMJP.ToString();
			case PEEMNEMIEHK.Float:
				return JOEMPAMKFGD.MIBGLJDIGGD(PNCCNNBDCBN);
			case PEEMNEMIEHK.Int:
				return KPPHBFKJPKM.ToString();
			case PEEMNEMIEHK.String:
				return KLBMEOMAFIA.ToString();
			default:
				Debug.LogErrorFormat("Unknown Type {0}", NLCEOGLCJCH);
				return KLBMEOMAFIA.ToString();
			}
		}
	}

	public void DIIELFEDCEA(string OFODDCPEGKJ)
	{
		JHDJOBHPNPK(OFODDCPEGKJ);
	}

	public EKPNAOEFING()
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

	private void JHDJOBHPNPK(string DLNICHMNGNJ)
	{
		switch (NLCEOGLCJCH)
		{
		case PEEMNEMIEHK.Bool:
			GJNGNNLLMJP = bool.Parse(DLNICHMNGNJ);
			break;
		case PEEMNEMIEHK.Float:
			PNCCNNBDCBN = JOEMPAMKFGD.KAOOCODJHOK(DLNICHMNGNJ);
			break;
		case PEEMNEMIEHK.Int:
			KPPHBFKJPKM = int.Parse(DLNICHMNGNJ);
			break;
		case PEEMNEMIEHK.String:
			KLBMEOMAFIA = DLNICHMNGNJ;
			break;
		default:
			Debug.LogErrorFormat("Unknown Type {0}", NLCEOGLCJCH);
			break;
		}
	}

	public void EBOGANOJBLI(EKPNAOEFING IKFIGPANENK)
	{
		if (JJHIEGJDPCP != IKFIGPANENK.OMLJOLDNBOE)
		{
			Debug.LogError(IKFIGPANENK.JJHIEGJDPCP + "is different name of Saved param");
		}
		if (PAPJDGEPNMB != IKFIGPANENK.PAPJDGEPNMB)
		{
			Debug.LogError(string.Concat(IKFIGPANENK.PAPJDGEPNMB, "is different type of Saved param"));
		}
		if (CJCKPHIPEGA != IKFIGPANENK.CJCKPHIPEGA)
		{
			Debug.LogError(string.Concat(IKFIGPANENK.CJCKPHIPEGA, "is different fileType of Saved param"));
		}
		CFNAOEAFCEB(IKFIGPANENK);
	}

	public void CFNAOEAFCEB(EKPNAOEFING IKFIGPANENK)
	{
		JJHIEGJDPCP = IKFIGPANENK.OMLJOLDNBOE;
		PAPJDGEPNMB = IKFIGPANENK.PAPJDGEPNMB;
		CJCKPHIPEGA = IKFIGPANENK.CJCKPHIPEGA;
		switch (NLCEOGLCJCH)
		{
		case PEEMNEMIEHK.Bool:
			GJNGNNLLMJP = IKFIGPANENK.GJNGNNLLMJP;
			break;
		case PEEMNEMIEHK.Float:
			PNCCNNBDCBN = IKFIGPANENK.PNCCNNBDCBN;
			break;
		case PEEMNEMIEHK.Int:
			KPPHBFKJPKM = IKFIGPANENK.KPPHBFKJPKM;
			break;
		case PEEMNEMIEHK.String:
			KLBMEOMAFIA = IKFIGPANENK.KLBMEOMAFIA;
			break;
		}
	}

	public bool FOAONKGEGFK(EKPNAOEFING IKFIGPANENK, string IMBDBDFDNLH)
	{
		JJHIEGJDPCP = IKFIGPANENK.OMLJOLDNBOE;
		PAPJDGEPNMB = IKFIGPANENK.NLCEOGLCJCH;
		CJCKPHIPEGA = IKFIGPANENK.HBPGGGBHOPK;
		try
		{
			JHDJOBHPNPK(IMBDBDFDNLH);
			return true;
		}
		catch
		{
			return false;
		}
	}

	public bool FOAONKGEGFK(string LOFOELMBDBM, string PAPJDGEPNMB, string CJCKPHIPEGA)
	{
		JJHIEGJDPCP = LOFOELMBDBM;
		if (!LFELJMBGHAL.DFBJCBBBLIN<PEEMNEMIEHK>(PAPJDGEPNMB, out this.PAPJDGEPNMB))
		{
			Debug.LogError(PAPJDGEPNMB + " is not ParamType");
			return false;
		}
		if (string.IsNullOrEmpty(CJCKPHIPEGA))
		{
			this.CJCKPHIPEGA = AABMOFGOPFD.Default;
		}
		else if (!LFELJMBGHAL.DFBJCBBBLIN<AABMOFGOPFD>(CJCKPHIPEGA, out this.CJCKPHIPEGA))
		{
			Debug.LogError(CJCKPHIPEGA + " is not FileType");
			return false;
		}
		return true;
	}

	private void INFOGBEMBLB(object IMBDBDFDNLH)
	{
		switch (NLCEOGLCJCH)
		{
		case PEEMNEMIEHK.Bool:
			GJNGNNLLMJP = (bool)IMBDBDFDNLH;
			break;
		case PEEMNEMIEHK.Float:
			PNCCNNBDCBN = HFELEIAOOFC.PEJFEFKAJNC(IMBDBDFDNLH);
			break;
		case PEEMNEMIEHK.Int:
			KPPHBFKJPKM = HFELEIAOOFC.BGEHJPHGIKO(IMBDBDFDNLH);
			break;
		case PEEMNEMIEHK.String:
			KLBMEOMAFIA = (string)IMBDBDFDNLH;
			break;
		default:
			Debug.LogErrorFormat("Unknown Type {0}", NLCEOGLCJCH);
			break;
		}
	}

	private object FJKDHFICEAC()
	{
		switch (NLCEOGLCJCH)
		{
		case PEEMNEMIEHK.Bool:
			return GJNGNNLLMJP;
		case PEEMNEMIEHK.Float:
			return PNCCNNBDCBN;
		case PEEMNEMIEHK.Int:
			return KPPHBFKJPKM;
		case PEEMNEMIEHK.String:
			return KLBMEOMAFIA;
		default:
			Debug.LogErrorFormat("Unknown Type {0}", NLCEOGLCJCH);
			return KLBMEOMAFIA;
		}
	}

	public bool FOAONKGEGFK(GPHNGNDLJBD MBGNAOPMGKG)
	{
		string text = KAODDDFDFKN.HILPMNCFCDD<string>(MBGNAOPMGKG, MINCEENPJJJ.Label);
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		JJHIEGJDPCP = text;
		PAPJDGEPNMB = KAODDDFDFKN.HILPMNCFCDD<PEEMNEMIEHK>(MBGNAOPMGKG, MINCEENPJJJ.Type);
		CJCKPHIPEGA = KAODDDFDFKN.FOCEDAMJHHB(MBGNAOPMGKG, MINCEENPJJJ.FileType, AABMOFGOPFD.Default);
		try
		{
			string dLNICHMNGNJ = KAODDDFDFKN.FOCEDAMJHHB(MBGNAOPMGKG, MINCEENPJJJ.Value, "");
			JHDJOBHPNPK(dLNICHMNGNJ);
			return true;
		}
		catch
		{
			return false;
		}
	}
}
