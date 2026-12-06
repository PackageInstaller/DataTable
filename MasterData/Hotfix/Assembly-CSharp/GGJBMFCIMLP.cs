using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using FogOfWarRenderer;
using UnityEngine;

public class GGJBMFCIMLP : IMHOCDOPHBO
{
	private int FKBMLHACCDD;

	private bool LJNNHOHOFEA;

	private bool IANNFHLKKHM;

	private KDFOCPPHMCG MAENPDHKJKM;

	[CompilerGenerated]
	private GameObject BAHAMGDEMFC__BackingField;

	[CompilerGenerated]
	private GameObject HGIFNBCFPHD__BackingField;

	private const int INPIEHHKMAM = 20;

	private const int BKKOEMMKCJF = 40;

	private const int KBABGMFPIAB = 60;

	private const int CJPGEKGAICM = 90;

	private int DIDBIBDEBCA;

	private float BKAHDCCPEHL;

	private const float HIAHDOHAHNB = 2.5f;

	private float JJEMABBOLKM;

	public KDFOCPPHMCG JANEEJEEGJI => MAENPDHKJKM;

	public GameObject AEJGELHKGGJ
	{
		[CompilerGenerated]
		get
		{
			return BAHAMGDEMFC__BackingField;
		}
		[CompilerGenerated]
		set
		{
			BAHAMGDEMFC__BackingField = value;
		}
	}

	public GameObject HKCAIJAJLAK
	{
		[CompilerGenerated]
		get
		{
			return HGIFNBCFPHD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HGIFNBCFPHD__BackingField = value;
		}
	}

	protected override void MHEEICBDOEE()
	{
		base.MHEEICBDOEE();
		DebugCenter.Instance.MLOELOEPCIB(1f);
		FAACJNEEKPB.EJEGKPANDLI(Math.Max(JJEMABBOLKM, 15f));
		Singleton<CKLDCNIBFAG>.Instance.GCOIBHGFMOC();
		Singleton<JPEAOPCAEDK>.Instance.GCOIBHGFMOC();
		Singleton<MFIJGMLDAOH>.Instance.GCOIBHGFMOC();
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(HKCAIJAJLAK);
		HKCAIJAJLAK = null;
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(AEJGELHKGGJ);
		AEJGELHKGGJ = null;
		Singleton<HNODGCDADKL>.Instance.HIEEPMPIBJD();
	}

	private void BKEDNEKOCBJ(float KBAGFBEEOLP)
	{
		FOWRenderer fOWRenderer = Singleton<JPEAOPCAEDK>.Instance.CBPEJIMOLJK.AddComponent<FOWRenderer>();
		fOWRenderer.terrainSize = new Vector2(KBAGFBEEOLP, KBAGFBEEOLP);
		fOWRenderer.unitsPerPoint = 1f;
		fOWRenderer.terrainOriginPos = Vector2.zero;
		fOWRenderer.maskTexSize = new Vector2Int(50, 50);
		fOWRenderer.miniMapTexSize = new Vector2Int(100, 100);
		fOWRenderer.fullMapTexSize = new Vector2Int(256, 256);
	}

	public override int CNPBKPOBKKB()
	{
		switch (FKBMLHACCDD)
		{
		case 0:
			AFPFFJBFNPA();
			return 20;
		case 1:
			PJCBAGHJFBK();
			return 40;
		case 2:
			COBCLBDBPDN();
			FKBMLHACCDD++;
			return 60;
		case 3:
		{
			int num2 = Singleton<KMLMIFNHHKP>.Instance.EIAGMLEEDNA();
			if (num2 >= 100)
			{
				FKBMLHACCDD++;
				DIDBIBDEBCA = 90;
				BKAHDCCPEHL = Time.time;
				return DIDBIBDEBCA;
			}
			return 60 + 30 * num2 / 100;
		}
		case 4:
		{
			float num = Time.time - BKAHDCCPEHL;
			if (num >= 2.5f)
			{
				return 100;
			}
			return (int)Mathf.Lerp(DIDBIBDEBCA, 99f, num / 2.5f);
		}
		default:
			return 100;
		}
	}

	public override void EAFKOLJEMLL()
	{
		base.EAFKOLJEMLL();
		JJEMABBOLKM = FAACJNEEKPB.FGPAGJDCKDG();
		FAACJNEEKPB.EJEGKPANDLI(50f);
	}

	public GGJBMFCIMLP()
	{
		//IL_0004: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0006: Stack underflow*/ < -108)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	private void AFPFFJBFNPA()
	{
		if (!LJNNHOHOFEA)
		{
			LJNNHOHOFEA = true;
			Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(KNEIEALBCIK.HEGOGHPPDHM, EEGJJBNPJNB);
		}
	}

	protected override void LKOLLIOIEBI()
	{
		base.LKOLLIOIEBI();
		Singleton<CKLDCNIBFAG>.Instance.Update();
		Singleton<JPEAOPCAEDK>.Instance.Update();
		if (Singleton<JPEAOPCAEDK>.Instance.JKLDDACAEPH)
		{
			IKAFBMANIOD();
		}
	}

	private void PJCBAGHJFBK()
	{
		if (!IANNFHLKKHM)
		{
			IANNFHLKKHM = true;
			Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(KNEIEALBCIK.ACHMNNGBNFM, KMIEJFLFDNF);
		}
	}

	private void EEGJJBNPJNB(string AJHOHMNKFJH, UnityEngine.Object MHKAFCPGLBK, object KBPOAHCNKOE)
	{
		AEJGELHKGGJ = MHKAFCPGLBK as GameObject;
		AEJGELHKGGJ.transform.SetParent(Singleton<JPEAOPCAEDK>.Instance.CBPEJIMOLJK.transform, worldPositionStays: false);
		Singleton<JPEAOPCAEDK>.Instance.MAONKJNJICK = AEJGELHKGGJ.GetComponentInChildren<UI3DCameraUpdate>().GetComponent<Camera>();
		FKBMLHACCDD++;
	}

	private void KMIEJFLFDNF(string AJHOHMNKFJH, UnityEngine.Object MHKAFCPGLBK, object KBPOAHCNKOE)
	{
		HKCAIJAJLAK = MHKAFCPGLBK as GameObject;
		HKCAIJAJLAK.transform.SetParent(Singleton<JPEAOPCAEDK>.Instance.MAONKJNJICK.transform);
		HKCAIJAJLAK.KJKHOEOBEPE(JLDANEKNAAH: false);
		FKBMLHACCDD++;
	}

	private void IKAFBMANIOD()
	{
	}

	public override void OGOCLLGKOKB()
	{
		base.OGOCLLGKOKB();
		Singleton<JPEAOPCAEDK>.Instance.EKKAIMGCOGE();
		Singleton<KOOODOBOGBA>.Instance.CFPLPPJHHFG(NMBFAHLNFFF: true);
	}

	protected override void GDFIIIIBNKO()
	{
		base.GDFIIIIBNKO();
		FKBMLHACCDD = 0;
		LJNNHOHOFEA = false;
		MAENPDHKJKM = DMLAAAJAFLL as KDFOCPPHMCG;
		Singleton<JPEAOPCAEDK>.Instance.LPGHBBNLIFA();
		float num = 70f;
		Vector2 kBAGFBEEOLP = new Vector2(num, num);
		Vector2 pKGPKIHABDN = new Vector2(-20f, -20f);
		BKEDNEKOCBJ(num);
		FOWRenderer.IMEHFOJFKKB.PGIDNOOALED(kBAGFBEEOLP, pKGPKIHABDN, null);
		FOWRenderer.IMEHFOJFKKB.fogColor = new Color(0f, 0f, 0f, 0.8f);
		FOWRenderer.IMEHFOJFKKB.fadeInOutTime = 3f;
		Singleton<JPEAOPCAEDK>.Instance.DAFOBJKFBJG(IMBDBDFDNLH: false);
	}

	private void COBCLBDBPDN()
	{
		Singleton<CKLDCNIBFAG>.Instance.GHLHNJJLAJM(MAENPDHKJKM, Singleton<HNODGCDADKL>.Instance);
		Singleton<KOOODOBOGBA>.Instance.MOEEIJKEIHH(LODPNJFOIBN.UIActivityTourMainPanel);
	}
}
