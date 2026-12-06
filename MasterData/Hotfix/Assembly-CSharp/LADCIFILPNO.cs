using System.Collections.Generic;
using AVG3D.Common;
using AVG3DSystem;
using LogEngine;

public class LADCIFILPNO : MHBKGGJEDMD
{
	private AVG3DCommand_Selection GPICODHJDJI;

	public List<AVG3DCommand_Selection.AVG3DSelectionData> NCFKJPMHFAM = new List<AVG3DCommand_Selection.AVG3DSelectionData>();

	public AVG3DCommand_Selection.DGEEGGHFGMI NHMGDCAIBCG;

	public string LFMNMMKHFOL;

	public string LGHPKHNHKCM;

	public bool HDBJCOFKBNA;

	public string AJHNIDCJLCG;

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

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
		if (!JGEJNDODHIP.FNGCCMMKDEK(LGHPKHNHKCM))
		{
			JGAIIGPCKLJ(KABEFJGNOMD);
		}
		foreach (AVG3DCommand_Selection.AVG3DSelectionData item in NCFKJPMHFAM)
		{
			string avgContentText = item.avgContentText;
			uint kOKKEMABOMA = 0u;
			int ePCCKONNCLD = 0;
			if (BGHAECKPGPA.FCOBIMCNKJM(avgContentText).Count != 0)
			{
				if (KABEFJGNOMD.IBLHFEPPAHI.MetaData != null && KABEFJGNOMD.IBLHFEPPAHI.MetaData.KEODIIIOKOE.Count != 0)
				{
					kOKKEMABOMA = KABEFJGNOMD.IBLHFEPPAHI.MetaData.KEODIIIOKOE.get_Item(0);
					ePCCKONNCLD = KABEFJGNOMD.IBLHFEPPAHI.MetaData.EDPGIEHGAJO.get_Item(0);
					avgContentText = string.Format(avgContentText, "");
				}
				else
				{
					LoggerHelper.Error("AVG3D AVG3DCommandSelection SelectionParam error " + avgContentText);
				}
			}
			avgContentText = NHHAILKKDGO.GHANPBPAOJN(item.avgContentId, item.avgContentText);
			if (NHMGDCAIBCG == AVG3DCommand_Selection.DGEEGGHFGMI.KeyChoice)
			{
				KABEFJGNOMD.DKNAPGFFHBI.CKBOKHNDKOO(new JCDIBFCJHKA.PAPAEAHBNMD(item.optionIndex, AVG3DSelectionManager.KPGEJGIDBGC.None, avgContentText, string.IsNullOrEmpty(LFMNMMKHFOL) ? "" : LFMNMMKHFOL), AVG3DSelectionManager.LHPPDBPLIOO.KeyChoice);
			}
			else if (NHMGDCAIBCG == AVG3DCommand_Selection.DGEEGGHFGMI.SideOption)
			{
				KABEFJGNOMD.DKNAPGFFHBI.CKBOKHNDKOO(new CAANIMCHMAK.POGHCOJHGON(item.optionIndex, AVG3DSelectionManager.KPGEJGIDBGC.None, avgContentText, kOKKEMABOMA, ePCCKONNCLD), AVG3DSelectionManager.LHPPDBPLIOO.SideOption);
			}
			else if (NHMGDCAIBCG == AVG3DCommand_Selection.DGEEGGHFGMI.CafeTalk)
			{
				KABEFJGNOMD.DKNAPGFFHBI.CKBOKHNDKOO(new GLFIPHIGALL.KHMFLDPIFCN(item.optionIndex, AVG3DSelectionManager.KPGEJGIDBGC.None, avgContentText), AVG3DSelectionManager.LHPPDBPLIOO.CafeTalk);
			}
			else
			{
				LoggerHelper.Error($"AVG3D AVG3DCommandSelection AddSelection Error SelectionType: {NHMGDCAIBCG}");
			}
		}
		if (KABEFJGNOMD.DKNAPGFFHBI.IMFMKLGPHBM > 0)
		{
			if (NHMGDCAIBCG == AVG3DCommand_Selection.DGEEGGHFGMI.KeyChoice)
			{
				KABEFJGNOMD.AKFBPHIKGDJ.OKJPIALLPEA();
				KABEFJGNOMD.DKNAPGFFHBI.FJCKNDEFDKB(AVG3DSelectionManager.LHPPDBPLIOO.KeyChoice);
			}
			else if (NHMGDCAIBCG == AVG3DCommand_Selection.DGEEGGHFGMI.SideOption)
			{
				KABEFJGNOMD.AKFBPHIKGDJ.OKJPIALLPEA();
				KABEFJGNOMD.CAEHMHJDEHC.PHKNECEDHDE();
				KABEFJGNOMD.DKNAPGFFHBI.FJCKNDEFDKB(AVG3DSelectionManager.LHPPDBPLIOO.SideOption);
			}
			else if (NHMGDCAIBCG == AVG3DCommand_Selection.DGEEGGHFGMI.CafeTalk)
			{
				KABEFJGNOMD.AKFBPHIKGDJ.OKJPIALLPEA();
				KABEFJGNOMD.CAEHMHJDEHC.PHKNECEDHDE();
				KABEFJGNOMD.DKNAPGFFHBI.FJCKNDEFDKB(AVG3DSelectionManager.LHPPDBPLIOO.CafeTalk);
			}
			else
			{
				LoggerHelper.Error($"AVG3D AVG3DCommandSelection Show Error SelectionType: {NHMGDCAIBCG}");
			}
		}
		KABEFJGNOMD.BOMPOBOAJCD();
		KABEFJGNOMD.AKCBLNDDJFG();
	}

	public LADCIFILPNO(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			GPICODHJDJI = KILDIENPFIK as AVG3DCommand_Selection;
			NCFKJPMHFAM = GPICODHJDJI.selections;
			NHMGDCAIBCG = GPICODHJDJI.selectionType;
			LFMNMMKHFOL = GPICODHJDJI.keyChoiceQuestionTextId;
			LGHPKHNHKCM = GPICODHJDJI.lastTimelineName;
			HDBJCOFKBNA = GPICODHJDJI.lastTimelineLoop;
			AJHNIDCJLCG = GPICODHJDJI.lastTimelineModelName;
		}
	}

	public override bool KOKDAPHLDLA(AVG3DEngine KABEFJGNOMD)
	{
		if (/*Error near IL_0002: Stack underflow*/ < /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0004: Not a type handle*/;
	}

	public override void IOBOFNIBBHM(DCHOHJHIGOA JPOCADNPBHI)
	{
		JPOCADNPBHI.AFGELFEPDGG(this);
	}

	public override void HCNACLAIJAB(AVG3DEngine KABEFJGNOMD)
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 99;
		/*Error near IL_0004: Read out of bounds.*/;
	}

	public override void OIABGGFHNCL()
	{
		base.OIABGGFHNCL();
	}

	public void JGAIIGPCKLJ(AVG3DEngine KABEFJGNOMD)
	{
		if (!JGEJNDODHIP.FNGCCMMKDEK(LGHPKHNHKCM) && KABEFJGNOMD.MIAELJHKMCK.AFPHECIBJDD(LGHPKHNHKCM))
		{
			KABEFJGNOMD.MIAELJHKMCK.IJKDIPFBFPP();
		}
	}
}
