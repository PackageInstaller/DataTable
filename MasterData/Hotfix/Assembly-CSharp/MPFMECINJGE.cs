using System.Collections.Generic;
using AVG3D.Common;
using AVG3DSystem;
using LogEngine;

public class MPFMECINJGE : MHBKGGJEDMD
{
	public AVG3DCommand_TimelineItemVisible APHNHCEDEAE;

	public AVG3DCommand_TimelineItemVisible.NMAPDBDJHGH ICAFAIMCAIH;

	public List<string> DHHPECGHCEO = new List<string>();

	public List<string> EBOPJOKOCIO = new List<string>();

	public MPFMECINJGE(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			APHNHCEDEAE = KILDIENPFIK as AVG3DCommand_TimelineItemVisible;
			DHHPECGHCEO = APHNHCEDEAE.showItemNames;
			EBOPJOKOCIO = APHNHCEDEAE.hideItemNames;
			ICAFAIMCAIH = APHNHCEDEAE.applyMode;
		}
	}

	public override void EKELMLFAEFL(AVG3DEngine KABEFJGNOMD)
	{
		base.EKELMLFAEFL(KABEFJGNOMD);
	}

	public override void IOBOFNIBBHM(DCHOHJHIGOA JPOCADNPBHI)
	{
		JPOCADNPBHI.GPIMOJNBOGG(this);
	}

	public override bool KOKDAPHLDLA(AVG3DEngine KABEFJGNOMD)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0004: Stack underflow*/^ 5;
		/*Error near IL_0004: Not a type handle*/;
	}

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
		if (KABEFJGNOMD.IBLHFEPPAHI.MetaData == null)
		{
			LoggerHelper.Error("[AVG3D] AVG3DCommandTimelineItemVisible engine.DataManager.MetaData == null.");
			return;
		}
		bool num = ICAFAIMCAIH == AVG3DCommand_TimelineItemVisible.NMAPDBDJHGH.Set || ICAFAIMCAIH == AVG3DCommand_TimelineItemVisible.NMAPDBDJHGH.SetAndApplyImmediately;
		bool flag = ICAFAIMCAIH == AVG3DCommand_TimelineItemVisible.NMAPDBDJHGH.ApplyImmediately || ICAFAIMCAIH == AVG3DCommand_TimelineItemVisible.NMAPDBDJHGH.SetAndApplyImmediately;
		if (num)
		{
			KABEFJGNOMD.IBLHFEPPAHI.MetaData.BFPJPBOBCBI();
			KABEFJGNOMD.IBLHFEPPAHI.MetaData.JAJKGFLFOEI(DHHPECGHCEO, EBOPJOKOCIO);
		}
		KABEFJGNOMD.IBLHFEPPAHI.MetaData.DPGNAPGGBAG(flag);
		if (flag)
		{
			KABEFJGNOMD.MIAELJHKMCK.FNJADAHHACA();
		}
	}

	public override void FANBMNGPLKC(AVG3DEngine KABEFJGNOMD)
	{
		base.FANBMNGPLKC(KABEFJGNOMD);
	}
}
