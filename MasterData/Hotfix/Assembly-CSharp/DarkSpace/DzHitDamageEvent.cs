using System;
using CommonFrameWork;
using GF2.Data;
using GF2.Message;
using UnityEngine;

namespace DarkSpace;

[Serializable]
public class DzHitDamageEvent
{
	[SerializeField]
	private LIDNPNCLCJI _skillEventType;

	public float DamagePercent { get; set; }

	public BDMBBEEBBJP Attacker { get; set; }

	public BDMBBEEBBJP Receiver { get; set; }

	private void ANPJEHLHHAO(BDMBBEEBBJP DFJAEEODCFH)
	{
		DFJAEEODCFH.DIMLPEDMIBI.DABMFHCKJLB<NMHIMGJJDFL>()?.DCKJFOOFMOF();
	}

	public DzHitDamageEvent()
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

	private void FMDNPOFOAAN(BDMBBEEBBJP PLJIMODMACH)
	{
		if (PLJIMODMACH.PDCEKHJIOLE())
		{
			int num = (int)((float)PLJIMODMACH.FLFNLCDFADB(DevelopProperty.MaxHp) * DamagePercent / 100f);
			Singleton<MessageSystemEx>.Instance.SendMessage(1000004u, PLJIMODMACH, num);
		}
	}

	private void JLHIHPCCPAD(BDMBBEEBBJP PLJIMODMACH)
	{
		PLJIMODMACH.MOMHFPHDGEO?.BHMFPGBDHBB();
		ANPJEHLHHAO(PLJIMODMACH);
	}
}
