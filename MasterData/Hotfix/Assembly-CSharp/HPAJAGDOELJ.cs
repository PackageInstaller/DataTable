using System.Collections.Generic;
using AVG3D.Common;
using AVG3DSystem;
using CommonFrameWork;

public class HPAJAGDOELJ : MHBKGGJEDMD
{
	private AVG3DCommand_UserInputSelection IIOPECGNACE;

	public List<AVG3DCommand_UserInputSelection.AVG3DUserInputData> LNOJMGLOPCF = new List<AVG3DCommand_UserInputSelection.AVG3DUserInputData>();

	public List<AVG3DCommand_Selection.AVG3DSelectionData> KIBAJBJAOOC = new List<AVG3DCommand_Selection.AVG3DSelectionData>();

	public bool LCOKJFBHBNL;

	public bool BBMHGKBPPKG;

	public string KDFPNPBLNAM;

	public bool JLIIOMOMILE;

	public bool BLNODFBHILD;

	public override bool KOKDAPHLDLA(AVG3DEngine KABEFJGNOMD)
	{
		if (base.KOKDAPHLDLA(KABEFJGNOMD))
		{
			return true;
		}
		if (!LCOKJFBHBNL)
		{
			if (!JLIIOMOMILE)
			{
				if (KABEFJGNOMD.DKNAPGFFHBI.IMFMKLGPHBM > 0)
				{
					KABEFJGNOMD.DKNAPGFFHBI.FJCKNDEFDKB(AVG3DSelectionManager.LHPPDBPLIOO.Interactive);
					LCOKJFBHBNL = true;
				}
			}
			else
			{
				if (!KABEFJGNOMD.MIAELJHKMCK.DHIDOAEJPMI())
				{
					return true;
				}
				if ((!BLNODFBHILD || KABEFJGNOMD.MIAELJHKMCK.EGAEOECFBBK(KDFPNPBLNAM)) && KABEFJGNOMD.DKNAPGFFHBI.IMFMKLGPHBM > 0)
				{
					KABEFJGNOMD.DKNAPGFFHBI.FJCKNDEFDKB(AVG3DSelectionManager.LHPPDBPLIOO.Interactive);
					LCOKJFBHBNL = true;
				}
			}
		}
		if (!LCOKJFBHBNL)
		{
			return true;
		}
		if (!KABEFJGNOMD.BAECKMHJHKB.KMBPEBMHKDL.NKJEJJMOLDA)
		{
			return true;
		}
		return false;
	}

	public HPAJAGDOELJ(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			IIOPECGNACE = KILDIENPFIK as AVG3DCommand_UserInputSelection;
			LNOJMGLOPCF = IIOPECGNACE.userInputDataList;
			KIBAJBJAOOC = IIOPECGNACE.selections;
			BBMHGKBPPKG = IIOPECGNACE.needRecordSelection;
			KDFPNPBLNAM = IIOPECGNACE.lastTimelineName;
			JLIIOMOMILE = IIOPECGNACE.lastTimelineLoop;
			BLNODFBHILD = IIOPECGNACE.waitTimelineLoop;
		}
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

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
		bool flag = false;
		for (int i = 0; i < LNOJMGLOPCF.Count; i++)
		{
			AVG3DCommand_UserInputSelection.AVG3DUserInputData aVG3DUserInputData = LNOJMGLOPCF.get_Item(i);
			AVG3DCommand_Selection.AVG3DSelectionData aVG3DSelectionData = KIBAJBJAOOC.get_Item(i);
			KABEFJGNOMD.DKNAPGFFHBI.CKBOKHNDKOO(new LLAJBEBEJAP.GFBJPLFIAEI(aVG3DSelectionData.optionIndex, (AVG3DSelectionManager.KPGEJGIDBGC)aVG3DUserInputData.inputType, aVG3DUserInputData.uiStyle, aVG3DSelectionData.avgContentId, aVG3DSelectionData.avgContentText, aVG3DUserInputData.nodeOffsetX, aVG3DUserInputData.nodeOffsetY, aVG3DUserInputData.modelName, aVG3DUserInputData.modelNodeName, aVG3DUserInputData.slideDirection, aVG3DUserInputData.longPressDuration, BBMHGKBPPKG, DIOCCKMPHBC: false), AVG3DSelectionManager.LHPPDBPLIOO.Interactive);
			flag = false;
		}
		if (flag)
		{
			KABEFJGNOMD.BAECKMHJHKB.KMBPEBMHKDL.HJLNLEADINB(HCLCAPMABPE: true);
			Singleton<ELCLECKEIGP>.Instance.JDNPODCNLOK(KABEFJGNOMD.BAECKMHJHKB.HPLPHLEFEFM.NCMJIKHFNFG.nextPageIds);
		}
	}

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
}
