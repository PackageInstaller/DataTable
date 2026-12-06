using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class FDEMHHCKPBN : NMLFELCLBME
{
	private Text DCLHIBHKHKB;

	private RectTransform HCCCMKBBEIF;

	private Animator EOBHELMIIEL;

	private Image CKGMOEGALKN;

	[CompilerGenerated]
	private uint LEEMPJNJNPO__BackingField;

	[CompilerGenerated]
	private List<KBNGIGGAEGA> FGKFAJHGAEH__BackingField;

	public uint LKOFFGEAJNJ
	{
		[CompilerGenerated]
		get
		{
			return LEEMPJNJNPO__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			LEEMPJNJNPO__BackingField = value;
		}
	}

	public List<KBNGIGGAEGA> CNDPJHFKPMO
	{
		[CompilerGenerated]
		get
		{
			return FGKFAJHGAEH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FGKFAJHGAEH__BackingField = value;
		}
	}

	protected override void IBFLLHDMMKE()
	{
		Object.Destroy(OCJJGAOBAFC.gameObject);
	}

	public override void OOBMAFNFHCM()
	{
		KBNGIGGAEGA kBNGIGGAEGA = CNDPJHFKPMO.get_Item(0);
		DCLHIBHKHKB.text = kBNGIGGAEGA.BDIIAODMIIM.EFBNCCHMFCE;
		MAIFJPCNBGP();
		CKGMOEGALKN.gameObject.BOCNBCKMHOI(LKOFFGEAJNJ == 1);
	}

	public unsafe override void LJIFGCCBABD(bool NGADOECMJMP)
	{
		//IL_0005: Expected I8, but got I4
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		*(long*)(nint)/*Error near IL_0005: Stack underflow*/ = 80L;
		if ((int)/*Error near IL_0006: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0007: Stack underflow*/ < /*Error near IL_0007: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0007: Read out of bounds.*/;
	}

	public void MAIFJPCNBGP()
	{
		foreach (KBNGIGGAEGA item in CNDPJHFKPMO)
		{
			bool flag = Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityMainTask, item.IHCHOJFOAAJ);
			bool flag2 = Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityMainTask, item.IHCHOJFOAAJ);
			if (!(!flag | flag2))
			{
				HCCCMKBBEIF.gameObject.BOCNBCKMHOI(ECACABAAFDJ: true);
				return;
			}
		}
		HCCCMKBBEIF.gameObject.BOCNBCKMHOI(ECACABAAFDJ: false);
	}

	public bool IAGAECGAJEH()
	{
		foreach (KBNGIGGAEGA item in CNDPJHFKPMO)
		{
			bool flag = Singleton<JIOGEJPBIEP>.Instance.PJJEOBAKIAN(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityMainTask, item.IHCHOJFOAAJ);
			if (!Singleton<JIOGEJPBIEP>.Instance.PFFEHNLGLAG(JMJIHBDNBHF.OOABBEOAMIP.ECDGNHPHMDP.ActivityMainTask, item.IHCHOJFOAAJ) & flag)
			{
				return true;
			}
		}
		return false;
	}

	public FDEMHHCKPBN(RectTransform IIHMKDNGOAA)
		: base(IIHMKDNGOAA)
	{
		LuaBindingNew component = IIHMKDNGOAA.gameObject.GetComponent<LuaBindingNew>();
		DCLHIBHKHKB = component.GMBACJEEACH<Text>("mText_Name");
		HCCCMKBBEIF = component.GMBACJEEACH<RectTransform>("mObj_RedPoint");
		EOBHELMIIEL = component.GMBACJEEACH<Animator>("mAnimator");
		CKGMOEGALKN = component.GMBACJEEACH<Image>("mImage_Icon");
	}

	public void PKBKGFGNFBL(KeyValuePair<uint, List<KBNGIGGAEGA>> BKFGKEJGOOM)
	{
		LKOFFGEAJNJ = BKFGKEJGOOM.Key;
		CNDPJHFKPMO = BKFGKEJGOOM.Value;
	}
}
