using System.Collections.Generic;
using UnityEngine;

public class JHCNJGMFCCE
{
	private readonly string HDBCCHNKDNF = "State";

	private readonly string LONABHGDBDD = "DestroyState";

	private readonly Transform IKAMBKDKNOF;

	private DDILEODAMJI MOFKLNLNEFI = DDILEODAMJI.ENone;

	private BOKGBPANEEH HAFLIGBMKFD;

	private AMCEBBACCPD CDGBDMFCKKM = AMCEBBACCPD.ENone;

	private OJPIHLKEBKA EFMDNNHGDHL = OJPIHLKEBKA.BeforeChange;

	private IICGEJAGNMB JKGOIDADDLD;

	private GACHOFAEEIM JEIOPBOCLLI;

	private Animator OKFLJFIDGIM;

	public bool EFNEIDFJPMF;

	private Dictionary<OJPIHLKEBKA, Transform> BIJHKCIEJAF = new Dictionary<OJPIHLKEBKA, Transform>();

	public static int JMEOIGBOGOJ = Shader.PropertyToID("_AoeSelectColor");

	public static int FGPLPEGMPJF = Shader.PropertyToID("_AoeSelect");

	public DDILEODAMJI IFDGNHANFGI => MOFKLNLNEFI;

	public BOKGBPANEEH FECDDLPJOAJ => HAFLIGBMKFD;

	public AMCEBBACCPD BDECDKOIEJO => CDGBDMFCKKM;

	public bool GBJJDCJBILI
	{
		get
		{
			if (OKFLJFIDGIM != null)
			{
				return OKFLJFIDGIM.keepAnimatorControllerStateOnDisable;
			}
			return false;
		}
		set
		{
			if (OKFLJFIDGIM != null)
			{
				OKFLJFIDGIM.keepAnimatorControllerStateOnDisable = value;
			}
		}
	}

	public void MHEEICBDOEE()
	{
		BIJHKCIEJAF.Clear();
	}

	private void CLJJFFLOFGC()
	{
		if (OKFLJFIDGIM != null)
		{
			for (int i = 0; i < 10; i++)
			{
				OKFLJFIDGIM.Update(0.2f);
			}
		}
	}

	private void NACOJBCKAJI()
	{
		OJPIHLKEBKA eFMDNNHGDHL = OJPIHLKEBKA.BeforeChange;
		if (CDGBDMFCKKM != AMCEBBACCPD.ENone)
		{
			if (CDGBDMFCKKM == AMCEBBACCPD.EChange)
			{
				eFMDNNHGDHL = OJPIHLKEBKA.AfterChange;
			}
			else if (CDGBDMFCKKM == AMCEBBACCPD.ERestore)
			{
				eFMDNNHGDHL = OJPIHLKEBKA.BeforeChange;
			}
		}
		else
		{
			eFMDNNHGDHL = OJPIHLKEBKA.BeforeChange;
		}
		if (HAFLIGBMKFD == BOKGBPANEEH.Destruction)
		{
			eFMDNNHGDHL = OJPIHLKEBKA.AfterDestroy;
		}
		else if (CDGBDMFCKKM == AMCEBBACCPD.ENone)
		{
			eFMDNNHGDHL = OJPIHLKEBKA.BeforeChange;
		}
		EFMDNNHGDHL = eFMDNNHGDHL;
	}

	public JHCNJGMFCCE(Transform NBOCKHMNJEA)
	{
		IKAMBKDKNOF = NBOCKHMNJEA;
		OKFLJFIDGIM = IKAMBKDKNOF.GetComponentInChildren<Animator>();
	}

	public bool MDDBHGPINOH(bool CJEEBPIAIHK)
	{
		if (EFNEIDFJPMF)
		{
			if (CJEEBPIAIHK)
			{
				if ((MOFKLNLNEFI == DDILEODAMJI.EToAppear || MOFKLNLNEFI == DDILEODAMJI.EToChange) && JKGOIDADDLD != IICGEJAGNMB.Up)
				{
					JKGOIDADDLD = IICGEJAGNMB.WarningDown2Up;
				}
				else if ((MOFKLNLNEFI == DDILEODAMJI.EToDisappear || MOFKLNLNEFI == DDILEODAMJI.EToRecover) && JKGOIDADDLD != IICGEJAGNMB.Down)
				{
					JKGOIDADDLD = IICGEJAGNMB.WarningUp2Down;
				}
			}
			else if ((MOFKLNLNEFI == DDILEODAMJI.EToAppear || MOFKLNLNEFI == DDILEODAMJI.EToChange) && JKGOIDADDLD != IICGEJAGNMB.Up)
			{
				JKGOIDADDLD = IICGEJAGNMB.DownWarning;
			}
			else if ((MOFKLNLNEFI == DDILEODAMJI.EToDisappear || MOFKLNLNEFI == DDILEODAMJI.EToRecover) && JKGOIDADDLD != IICGEJAGNMB.Down)
			{
				JKGOIDADDLD = IICGEJAGNMB.UpWarning;
			}
			CHGDJBDHHMJ();
		}
		return true;
	}

	public void MGHKMFLBGGG(BOKGBPANEEH GFIIMPMOCOJ)
	{
		if (HAFLIGBMKFD != BOKGBPANEEH.Destruction)
		{
			HAFLIGBMKFD = GFIIMPMOCOJ;
			PBGDDHCCAEM();
			JGPDBMPFJEI();
		}
	}

	public void OEGDAJPLCFC()
	{
		foreach (KeyValuePair<OJPIHLKEBKA, string> item in NAGCHEHLIDE.EMJALFDNFKM)
		{
			BIJHKCIEJAF.Add(item.Key, IKAMBKDKNOF.Find(item.Value));
		}
		if (BIJHKCIEJAF.TryGetValue(OJPIHLKEBKA.DelayDestroy, out var value) && value == null)
		{
			GameObject gameObject = new GameObject("ForShow_DelayDestroy");
			gameObject.transform.SetParent(IKAMBKDKNOF);
			gameObject.transform.localPosition = Vector3.zero;
			BIJHKCIEJAF.set_Item(OJPIHLKEBKA.DelayDestroy, gameObject.transform);
		}
	}

	public void HHIKMKIMMIC(OJPIHLKEBKA OCOMGIBIFGK, bool NMBFAHLNFFF, Color DEMILDDLMBN)
	{
		foreach (KeyValuePair<OJPIHLKEBKA, Transform> item in BIJHKCIEJAF)
		{
			if (item.Value == null || (OCOMGIBIFGK & item.Key) == 0)
			{
				continue;
			}
			Renderer[] componentsInChildren = item.Value.GetComponentsInChildren<Renderer>();
			foreach (Renderer renderer in componentsInChildren)
			{
				if (renderer.material.HasProperty(FGPLPEGMPJF))
				{
					renderer.material.SetFloat(FGPLPEGMPJF, NMBFAHLNFFF ? 1 : 0);
				}
				if (renderer.material.HasProperty(JMEOIGBOGOJ))
				{
					renderer.material.SetColor(JMEOIGBOGOJ, DEMILDDLMBN);
				}
			}
		}
	}

	public void PKLLGPCCANG(OJPIHLKEBKA BCGLHHHNLDA, bool BLMBNBLLDHP = true)
	{
		foreach (KeyValuePair<OJPIHLKEBKA, Transform> item in BIJHKCIEJAF)
		{
			if (!(item.Value == null))
			{
				if ((BCGLHHHNLDA & item.Key) != 0)
				{
					item.Value.gameObject.SetActive(value: true);
				}
				else if (BLMBNBLLDHP)
				{
					item.Value.gameObject.SetActive(value: false);
				}
			}
		}
	}

	private bool LHLGAFLLKKB(DDILEODAMJI GCNEMDAADKE)
	{
		switch (GCNEMDAADKE)
		{
		case DDILEODAMJI.EToAppear:
		case DDILEODAMJI.EToChange:
			if (JKGOIDADDLD == IICGEJAGNMB.Up)
			{
				return false;
			}
			break;
		case DDILEODAMJI.EToDisappear:
		case DDILEODAMJI.EToRecover:
			if (JKGOIDADDLD == IICGEJAGNMB.Down)
			{
				return false;
			}
			break;
		}
		return true;
	}

	public bool ICBIIMHHPHG(BOKGBPANEEH GFIIMPMOCOJ, AMCEBBACCPD LDAAMIJPECN, DDILEODAMJI GANNJJGFIEN, bool JDJMLAFMMEG)
	{
		if (OKFLJFIDGIM != null)
		{
			HAFLIGBMKFD = GFIIMPMOCOJ;
			CDGBDMFCKKM = LDAAMIJPECN;
			MOFKLNLNEFI = DDILEODAMJI.ENone;
			PBGDDHCCAEM();
			if (JDJMLAFMMEG)
			{
				if (LHLGAFLLKKB(GANNJJGFIEN))
				{
					MOFKLNLNEFI = GANNJJGFIEN;
					EFNEIDFJPMF = true;
				}
				else
				{
					EFNEIDFJPMF = false;
				}
			}
			PBGDDHCCAEM();
			CHGDJBDHHMJ();
			JGPDBMPFJEI();
			CLJJFFLOFGC();
			return true;
		}
		HAFLIGBMKFD = GFIIMPMOCOJ;
		CDGBDMFCKKM = LDAAMIJPECN;
		MOFKLNLNEFI = GANNJJGFIEN;
		NACOJBCKAJI();
		PKLLGPCCANG(EFMDNNHGDHL);
		return false;
	}

	public bool KKGLFOMGIFM(DDILEODAMJI GANNJJGFIEN, bool BLMAOJBOADE)
	{
		if (LHLGAFLLKKB(GANNJJGFIEN) & BLMAOJBOADE)
		{
			MOFKLNLNEFI = GANNJJGFIEN;
			EFNEIDFJPMF = true;
			PBGDDHCCAEM();
			CHGDJBDHHMJ();
		}
		else if (!BLMAOJBOADE && EFNEIDFJPMF)
		{
			PBGDDHCCAEM();
			CHGDJBDHHMJ();
			MOFKLNLNEFI = DDILEODAMJI.ENone;
			EFNEIDFJPMF = false;
		}
		return false;
	}

	private void JGPDBMPFJEI()
	{
		if ((bool)OKFLJFIDGIM)
		{
			OKFLJFIDGIM.SetInteger(LONABHGDBDD, (int)JEIOPBOCLLI);
		}
		else
		{
			PKLLGPCCANG((JEIOPBOCLLI == GACHOFAEEIM.Destory) ? OJPIHLKEBKA.AfterDestroy : OJPIHLKEBKA.DelayDestroy);
		}
	}

	public void NCHIBBGODFO(AMCEBBACCPD LDAAMIJPECN)
	{
		CDGBDMFCKKM = LDAAMIJPECN;
		PBGDDHCCAEM();
		CHGDJBDHHMJ();
	}

	private void CHGDJBDHHMJ()
	{
		OKFLJFIDGIM?.SetInteger(HDBCCHNKDNF, (int)JKGOIDADDLD);
	}

	private void PBGDDHCCAEM()
	{
		if (CDGBDMFCKKM != AMCEBBACCPD.ENone)
		{
			if (CDGBDMFCKKM == AMCEBBACCPD.EChange)
			{
				JKGOIDADDLD = IICGEJAGNMB.Up;
			}
			else if (CDGBDMFCKKM == AMCEBBACCPD.ERestore)
			{
				JKGOIDADDLD = IICGEJAGNMB.Down;
			}
		}
		else
		{
			JKGOIDADDLD = IICGEJAGNMB.Down;
		}
		if (MOFKLNLNEFI != DDILEODAMJI.ENone)
		{
			if (EFNEIDFJPMF)
			{
				if ((MOFKLNLNEFI == DDILEODAMJI.EToAppear || MOFKLNLNEFI == DDILEODAMJI.EToChange) && JKGOIDADDLD != IICGEJAGNMB.Up)
				{
					JKGOIDADDLD = IICGEJAGNMB.DownWarning;
				}
				else if ((MOFKLNLNEFI == DDILEODAMJI.EToDisappear || MOFKLNLNEFI == DDILEODAMJI.EToRecover) && JKGOIDADDLD != IICGEJAGNMB.Down)
				{
					JKGOIDADDLD = IICGEJAGNMB.UpWarning;
				}
			}
			else if (MOFKLNLNEFI == DDILEODAMJI.EToAppear || MOFKLNLNEFI == DDILEODAMJI.EToChange)
			{
				JKGOIDADDLD = IICGEJAGNMB.Down;
			}
			else if (MOFKLNLNEFI == DDILEODAMJI.EToDisappear || MOFKLNLNEFI == DDILEODAMJI.EToRecover)
			{
				JKGOIDADDLD = IICGEJAGNMB.Up;
			}
		}
		if (HAFLIGBMKFD == BOKGBPANEEH.Destruction)
		{
			JEIOPBOCLLI = GACHOFAEEIM.Destory;
		}
		else if (HAFLIGBMKFD == BOKGBPANEEH.DelayDestruction)
		{
			JEIOPBOCLLI = GACHOFAEEIM.DelayDestory;
		}
		else
		{
			JEIOPBOCLLI = GACHOFAEEIM.None;
		}
	}
}
