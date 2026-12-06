using System.Collections.Generic;
using FogOfWarRenderer;
using UnityEngine;

public class KBNLHIMGJDG : PFBMJGNNMAN
{
	public enum PCJBIJPGNNK
	{
		valid,
		invalid
	}

	public enum GMCPFILEKLL
	{
		none,
		mini,
		scene
	}

	private FogOfWarExplorer KMIBGCDCJFM;

	private Dictionary<BDMBBEEBBJP, bool> EKAOBAGFKIC = new Dictionary<BDMBBEEBBJP, bool>();

	private Dictionary<BDMBBEEBBJP, bool> IBBBNDMLBAN = new Dictionary<BDMBBEEBBJP, bool>();

	private Dictionary<BDMBBEEBBJP, bool> MEGMDAJHDMO = new Dictionary<BDMBBEEBBJP, bool>();

	private Vector3 BKKLOKJPNKP;

	private Vector3 POCAOPDKGNO;

	private Vector3 AFEANGCIHIP;

	public PCJBIJPGNNK JOGOBOEPGBF;

	public GMCPFILEKLL MJCBMBJKGBA;

	public bool HKIAAEDONCG;

	private float FMDDONDECMJ = 16.5f;

	private List<BDMBBEEBBJP> KDFOGIDFGJM = new List<BDMBBEEBBJP>();

	public bool PNKIMNOFAOD(BDMBBEEBBJP FOKCCMBPPMC)
	{
		if (IBBBNDMLBAN.ContainsKey(FOKCCMBPPMC))
		{
			return IBBBNDMLBAN.get_Item(FOKCCMBPPMC);
		}
		return false;
	}

	public override void LKOLLIOIEBI(float PHLIBECGKMO)
	{
	}

	public override void GHPCAEGMIMN()
	{
	}

	public void AOHAPJHFNNB(FogOfWarExplorer JPECMFIFKFI)
	{
		if (JPECMFIFKFI != null)
		{
			KMIBGCDCJFM = JPECMFIFKFI;
		}
	}

	private void PDNFCHDDDBL(DNJBEJGCEKM DKMPBDOFJNA)
	{
		BDMBBEEBBJP oIAPNLFMIFI = DKMPBDOFJNA.PGLIFEADPLM as BDMBBEEBBJP;
		JHPEFFKCANO(oIAPNLFMIFI);
	}

	public void HKGCAEFPJEF(Vector3 AFEANGCIHIP)
	{
		this.AFEANGCIHIP = AFEANGCIHIP;
		LKOLLIOIEBI(0.01f);
	}

	public void KMDAKDAHPKJ(float GMEHEHENMOF)
	{
		if (KMIBGCDCJFM != null)
		{
			KMIBGCDCJFM.INJEPMGBMBH(GMEHEHENMOF);
		}
		else
		{
			Debug.LogError("fogofWarExplorer is  null, please check");
		}
	}

	public void KGMHJINBNED()
	{
		KMIBGCDCJFM = null;
		KDFOGIDFGJM.Clear();
		MEGMDAJHDMO.Clear();
		IBBBNDMLBAN.Clear();
		EKAOBAGFKIC.Clear();
	}

	public void PLIPIBJKGJP(BDMBBEEBBJP OIAPNLFMIFI)
	{
	}

	public Dictionary<ulong, BDMBBEEBBJP> EDLMOGAJOCA()
	{
		Dictionary<ulong, BDMBBEEBBJP> dictionary = null;
		foreach (BDMBBEEBBJP key in IBBBNDMLBAN.Keys)
		{
			if (MEGMDAJHDMO.ContainsKey(key))
			{
				if (dictionary == null)
				{
					dictionary = new Dictionary<ulong, BDMBBEEBBJP>();
				}
				dictionary.Add(key.EJNJEKKMDMC, key);
			}
		}
		return dictionary;
	}

	public void JHPEFFKCANO(BDMBBEEBBJP OIAPNLFMIFI)
	{
	}

	public override void FLEEKHBILKG()
	{
	}

	public override void NICOKPIEMHN()
	{
	}

	public bool IKGGHNHDAEP(BDMBBEEBBJP FOKCCMBPPMC)
	{
		if (MEGMDAJHDMO.ContainsKey(FOKCCMBPPMC))
		{
			return MEGMDAJHDMO.get_Item(FOKCCMBPPMC);
		}
		Debug.LogError("player not contains this dic");
		return false;
	}

	public void PBEJBIOGEIP()
	{
		JOGOBOEPGBF = ((LKPKEOCIFAI.FNDKCHDODEH.KAMLBIANPHK == 0) ? PCJBIJPGNNK.invalid : PCJBIJPGNNK.valid);
		MJCBMBJKGBA = (GMCPFILEKLL)LKPKEOCIFAI.FNDKCHDODEH.MBGDMNPIJAB;
		if (JOGOBOEPGBF == PCJBIJPGNNK.valid && (MJCBMBJKGBA == GMCPFILEKLL.none || MJCBMBJKGBA == GMCPFILEKLL.mini))
		{
			HKIAAEDONCG = true;
		}
		else
		{
			HKIAAEDONCG = false;
		}
	}
}
