using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class ACKAEOJBBJA : AEMIODFJKKJ
{
	private InteractiveContourOutliner FLDFIHGOCCK;

	[CompilerGenerated]
	private readonly JHCNJGMFCCE KOANCHPOIAL__BackingField;

	[CompilerGenerated]
	private readonly CoverArtCtrl NDGPHLDMOOE__BackingField;

	protected bool NHEHCKPBAGN;

	private JHCNJGMFCCE KNDKEKJKNFC
	{
		[CompilerGenerated]
		get
		{
			return KOANCHPOIAL__BackingField;
		}
	}

	public CoverArtCtrl EJIHEDLBECC
	{
		[CompilerGenerated]
		get
		{
			return NDGPHLDMOOE__BackingField;
		}
	}

	public override Vector3 BMPKMJAHGJB
	{
		get
		{
			return base.BMPKMJAHGJB;
		}
		set
		{
		}
	}

	public override Vector3 KEDKDBNFCJF
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error near IL_0002: Unknown opcode: 0xCB*/;
		}
		set
		{
		}
	}

	public bool OGBAHCALEMB
	{
		get
		{
			return NHEHCKPBAGN;
		}
		set
		{
			if (value != NHEHCKPBAGN)
			{
				NHEHCKPBAGN = value;
				if (NHEHCKPBAGN)
				{
					KNDKEKJKNFC.GBJJDCJBILI = true;
					CGALHNDBCOK.gameObject.SetActive(value: false);
				}
				else
				{
					CGALHNDBCOK.gameObject.SetActive(value: true);
					KNDKEKJKNFC.GBJJDCJBILI = false;
				}
			}
		}
	}

	public void ANHDPFNBHCN(bool NMBFAHLNFFF)
	{
		FLDFIHGOCCK.enabled = NMBFAHLNFFF;
		EOEJFCFALDL(NMBFAHLNFFF);
	}

	private void EOEJFCFALDL(bool NMBFAHLNFFF)
	{
		if (NMBFAHLNFFF)
		{
			DMAIBPDOCDD.KHNJGALMAJD.NJLOFFMNKMH(GOFMHFCEKDM.Tutorial);
		}
	}

	public ACKAEOJBBJA(long IHCHOJFOAAJ, CoverArtCtrl EJIHEDLBECC)
		: base(IHCHOJFOAAJ)
	{
		NDGPHLDMOOE__BackingField = EJIHEDLBECC;
		KOANCHPOIAL__BackingField = new JHCNJGMFCCE(EJIHEDLBECC.transform);
		KNDKEKJKNFC.OEGDAJPLCFC();
		FLDFIHGOCCK = EJIHEDLBECC.transform.GetComponent<InteractiveContourOutliner>();
		if (FLDFIHGOCCK == null)
		{
			FLDFIHGOCCK = EJIHEDLBECC.transform.gameObject.AddComponent<InteractiveContourOutliner>();
		}
		FLDFIHGOCCK.enabled = false;
	}

	public void GLPHBHDAHII()
	{
		KNDKEKJKNFC.MGHKMFLBGGG(BOKGBPANEEH.DelayDestruction);
	}

	private void BAPBJPJJOPA(string OEGJLBAHNMI)
	{
		if (!string.IsNullOrEmpty(OEGJLBAHNMI))
		{
			EFHAFGNGNDK eFHAFGNGNDK = Singleton<INILNBIPACN>.Instance.KHDPGFEPIBA(OEGJLBAHNMI);
			eFHAFGNGNDK.PADJHECFOCO();
			eFHAFGNGNDK.JHBDBMCLKCK(Vector3.one);
			eFHAFGNGNDK.IKFEKJOELCN(CGALHNDBCOK.position);
		}
	}

	public void NGGJBICCDMH(bool CJEEBPIAIHK)
	{
		KNDKEKJKNFC.MDDBHGPINOH(CJEEBPIAIHK);
	}

	public void CJHCEBGNFDD(DDILEODAMJI GANNJJGFIEN, bool JMIBAFKJDJF)
	{
		KNDKEKJKNFC.KKGLFOMGIFM(GANNJJGFIEN, JMIBAFKJDJF);
	}

	public void ODFJDIDGKJB()
	{
		KNDKEKJKNFC.NCHIBBGODFO(AMCEBBACCPD.EChange);
	}

	public void JOLIBKNKANG(bool NMBFAHLNFFF, Color DEMILDDLMBN)
	{
		KNDKEKJKNFC.HHIKMKIMMIC(OJPIHLKEBKA.BeforeChange | OJPIHLKEBKA.AfterChange, NMBFAHLNFFF, DEMILDDLMBN);
	}

	public void JBGOKIKHMOD()
	{
		KNDKEKJKNFC.MGHKMFLBGGG(BOKGBPANEEH.Destruction);
		BAPBJPJJOPA(EJIHEDLBECC.DestructionPrefab);
	}

	public void FDCHEKJPFDJ(BOKGBPANEEH OJMJPMAAIFO, AMCEBBACCPD LDAAMIJPECN, DDILEODAMJI GANNJJGFIEN, bool JDJMLAFMMEG)
	{
		KNDKEKJKNFC.ICBIIMHHPHG(OJMJPMAAIFO, LDAAMIJPECN, GANNJJGFIEN, JDJMLAFMMEG);
	}

	public void IEAOCGADNNO()
	{
		KNDKEKJKNFC.NCHIBBGODFO(AMCEBBACCPD.ERestore);
	}
}
