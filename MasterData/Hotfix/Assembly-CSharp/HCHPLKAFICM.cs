using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class HCHPLKAFICM : JEMOHMDKCNI
{
	public enum GAMKLEMCMBG
	{
		Assembly = 1,
		Whole
	}

	[CompilerGenerated]
	private GAMKLEMCMBG KGOAPCGGKHA__BackingField;

	private const string FAHADPFCJEM = "Parent";

	private const string MBIOHOLPGPI = "Children";

	private Transform EONKOAJIKLH;

	private Transform OKKBAACJJGP;

	private List<KIEPBCEDBIC> AGKFKENCFPF = new List<KIEPBCEDBIC>();

	public GAMKLEMCMBG MJFFCHJMBKF
	{
		[CompilerGenerated]
		get
		{
			return KGOAPCGGKHA__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KGOAPCGGKHA__BackingField = value;
		}
	}

	public override Vector3 KEDKDBNFCJF
	{
		get
		{
			if (!(OKKBAACJJGP != null))
			{
				return Vector3.forward;
			}
			return OKKBAACJJGP.forward;
		}
		set
		{
			if (OKKBAACJJGP != null)
			{
				OKKBAACJJGP.forward = value;
			}
			KAHCJIJEAMD = value;
		}
	}

	public Vector3 KAHCJIJEAMD
	{
		get
		{
			if (!(EONKOAJIKLH != null))
			{
				return Vector3.forward;
			}
			return EONKOAJIKLH.forward;
		}
		set
		{
			if (EONKOAJIKLH != null)
			{
				EONKOAJIKLH.forward = value;
			}
		}
	}

	public Vector3 OIMEGPGIPKD
	{
		get
		{
			if (!(CGALHNDBCOK != null) || !(OKKBAACJJGP != null))
			{
				return Vector3.zero;
			}
			return CGALHNDBCOK.localPosition + OKKBAACJJGP.localPosition;
		}
	}

	public override Vector3 BMPKMJAHGJB
	{
		get
		{
			if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((int)/*Error near IL_0007: Stack underflow*/ != 0)
			{
				/*Error: Invalid branch target*/;
			}
			_ = 3;
			/*Error near IL_0008: Unknown opcode: 0xC1*/;
		}
		set
		{
			if (CGALHNDBCOK != null)
			{
				CGALHNDBCOK.localPosition = value;
			}
			OKKBAACJJGP.localPosition = Vector3.zero;
			EONKOAJIKLH.localPosition = Vector3.zero;
		}
	}

	public Transform OCEOAEEJFOE => EONKOAJIKLH;

	public Transform GCEFOKEEOLO => OKKBAACJJGP;

	public List<KIEPBCEDBIC> OGOPPAIMJID => AGKFKENCFPF;

	public override bool OGBAHCALEMB
	{
		get
		{
			return NHEHCKPBAGN;
		}
		set
		{
			if (value == NHEHCKPBAGN)
			{
				return;
			}
			NHEHCKPBAGN = value;
			if (NHEHCKPBAGN)
			{
				PPLFOJFOEFD.GBJJDCJBILI = true;
				if (FGHIOHCPJCF is JLHMKBPLDGB jLHMKBPLDGB && CIENNEBFEHB.IOFEFLCDKNN != 10)
				{
					foreach (GIINKEMJOJA item in jLHMKBPLDGB.BONNJGHCNBD)
					{
						if (item is OAPGPFCGHPA oAPGPFCGHPA)
						{
							oAPGPFCGHPA.BOJFGPGNBNC.PPLFOJFOEFD.GBJJDCJBILI = true;
						}
					}
				}
				CGALHNDBCOK.gameObject.SetActive(value: false);
				return;
			}
			CGALHNDBCOK.gameObject.SetActive(value: true);
			if (FGHIOHCPJCF is JLHMKBPLDGB jLHMKBPLDGB2 && CIENNEBFEHB.IOFEFLCDKNN != 10)
			{
				foreach (GIINKEMJOJA item2 in jLHMKBPLDGB2.BONNJGHCNBD)
				{
					if (item2 is OAPGPFCGHPA oAPGPFCGHPA2)
					{
						oAPGPFCGHPA2.BOJFGPGNBNC.PPLFOJFOEFD.GBJJDCJBILI = false;
					}
				}
			}
			PPLFOJFOEFD.GBJJDCJBILI = false;
		}
	}

	public void DNOKEFJFPGD(CKHHAGIJBNH FMMAKAFCODO, KLFLCLAAAAC PAPJDGEPNMB)
	{
		GameObject gameObject = EHNKLLOKPBM(new OHMJJOBIMHE(FMMAKAFCODO, 0u, null), PAPJDGEPNMB);
		if (gameObject == null)
		{
			return;
		}
		gameObject.SetActive(value: true);
		DNOKEFJFPGD(FMMAKAFCODO, PAPJDGEPNMB, gameObject);
		MJFFCHJMBKF = (GAMKLEMCMBG)FMMAKAFCODO.NKFCKCIHLJD;
		EONKOAJIKLH = CGALHNDBCOK.Find("Children");
		OKKBAACJJGP = CGALHNDBCOK.Find("Parent");
		EONKOAJIKLH.localPosition = Vector3.zero;
		OKKBAACJJGP.localPosition = Vector3.zero;
		if (!(FGHIOHCPJCF is JLHMKBPLDGB jLHMKBPLDGB))
		{
			return;
		}
		foreach (GIINKEMJOJA item in jLHMKBPLDGB.BONNJGHCNBD)
		{
			JHMIMLKHPKI dataById = LKPKEOCIFAI.JBGGGIEDFMJ.GetDataById(item.DEGJLAGLPCD.IDOMIMABNKL);
			Transform transform = CGALHNDBCOK.Find(dataById.NNLMOOIELCL);
			if (transform == null)
			{
				Debug.LogError($"子部件创建失败！当前模型{FNBPEMFDKOM.name}找不到对应的子部件节点:ModelChildConfigData id = {dataById.BJHIGAPDGBP}, ChildModel = {dataById.NNLMOOIELCL}", FNBPEMFDKOM);
				continue;
			}
			KIEPBCEDBIC kIEPBCEDBIC = new KIEPBCEDBIC(this, item.GPNEDNDNELJ, item.DEGJLAGLPCD.IDOMIMABNKL);
			kIEPBCEDBIC.DNOKEFJFPGD(dataById, transform.gameObject, PAPJDGEPNMB);
			AGKFKENCFPF.Add(kIEPBCEDBIC);
			Singleton<OGNDAJIEOHA>.Instance.DKOAFMOOAJI.DMNHMEGEPBE(item as OAPGPFCGHPA, kIEPBCEDBIC);
		}
	}

	protected override void IKOCNDLCPEB(Transform BBLMDLANAKJ, bool EHPOKFBPGMB, out KIOINEHAAON IINKOPCEIEO)
	{
		JPEBBLBBPFD jPEBBLBBPFD = JPEBBLBBPFD.HKLKNDGMIDF(BBLMDLANAKJ.gameObject, KLFLCLAAAAC, FGHIOHCPJCF.HPMLIOLJFFH, MultiMeshMaterialSwitcher.AMIAAFKDOOL.Combat);
		jPEBBLBBPFD.JDILFIPPPDL(FGHIOHCPJCF);
		IINKOPCEIEO = KIOINEHAAON.MPENGAFKFIL(jPEBBLBBPFD);
	}

	public override void IBHLNCGFODE(int MOOIAKONNFG)
	{
		base.IBHLNCGFODE(MOOIAKONNFG);
		for (int i = 0; i < AGKFKENCFPF.Count; i++)
		{
			AGKFKENCFPF.get_Item(i).IBHLNCGFODE(MOOIAKONNFG);
		}
	}

	public override void Update()
	{
		base.Update();
		for (int i = 0; i < AGKFKENCFPF.Count; i++)
		{
			AGKFKENCFPF.get_Item(i).Update();
		}
	}

	public HCHPLKAFICM(FOLIEOFGDCF AJCECMHHPDG)
		: base(AJCECMHHPDG)
	{
	}

	public void OIGDLHJBNDE(uint LDFJDCILJAC)
	{
		JHMIMLKHPKI dataById = LKPKEOCIFAI.JBGGGIEDFMJ.GetDataById(LDFJDCILJAC);
		Transform transform = CGALHNDBCOK.Find(dataById.NNLMOOIELCL);
		if (!(transform == null))
		{
			KIEPBCEDBIC kIEPBCEDBIC = new KIEPBCEDBIC(this, 0L, LDFJDCILJAC);
			kIEPBCEDBIC.DNOKEFJFPGD(dataById, transform.gameObject, KLFLCLAAAAC.eEnemy);
			AGKFKENCFPF.Add(kIEPBCEDBIC);
		}
	}

	protected override Transform NLEJCFPPLII()
	{
		Transform transform = CGALHNDBCOK.Find("Parent");
		if (transform == null)
		{
			Debug.LogError(string.Format("多部件模型{0}找不到主体模型的{1}节点,暂时用根节点兼容处理！", FNBPEMFDKOM, "Parent"));
			return transform;
		}
		return transform;
	}

	public ENCNFDNCNNN JFCMPOADBDB(long CJJKMPMJOGB)
	{
		for (int i = 0; i < AGKFKENCFPF.Count; i++)
		{
			if (AGKFKENCFPF.get_Item(i).LPPNHNIELOA == CJJKMPMJOGB)
			{
				return AGKFKENCFPF.get_Item(i);
			}
		}
		return null;
	}

	public ENCNFDNCNNN DCAENJJHFDA(long IHCHOJFOAAJ)
	{
		for (int i = 0; i < AGKFKENCFPF.Count; i++)
		{
			if (AGKFKENCFPF.get_Item(i).GPNEDNDNELJ == IHCHOJFOAAJ)
			{
				return AGKFKENCFPF.get_Item(i);
			}
		}
		return null;
	}
}
