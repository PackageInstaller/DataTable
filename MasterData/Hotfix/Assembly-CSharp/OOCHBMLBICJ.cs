using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class OOCHBMLBICJ : FCIOAMHJMGM
{
	private Image JJJOEDDAKEO;

	private Text NIHEDHBBFOA;

	private ScrollListChild FAALMOIFKAC;

	public override void FCHGPGONDMM(bool KGLHBNLBMMA)
	{
		OOBMAFNFHCM();
	}

	protected override void FLIIGJBBNIH()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (ulong)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xC7*/;
		}
	}

	protected override void NIMKNBBCKNB()
	{
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		checked
		{
			_ = (byte)/*Error near IL_0003: Stack underflow*/;
			/*Error near IL_0003: Unknown opcode: 0xC7*/;
		}
	}

	public override void OOBMAFNFHCM()
	{
		base.OOBMAFNFHCM();
		FAALMOIFKAC.PNIJEOPHBEE();
		List<KIKJDCOFFCL> list = LKPKEOCIFAI.LKIOOPGAHFC.GetList();
		uint jNBGDIEACLI = Singleton<ELCLECKEIGP>.Instance.NIHEDHBBFOA;
		foreach (KIKJDCOFFCL item in list)
		{
			new MADBBENIPCD(FAALMOIFKAC.JBJILGPFMHJ()).ABAGOKIGIEJ(item.NMGLCKOGMPM, jNBGDIEACLI);
		}
		NIHEDHBBFOA.text = jNBGDIEACLI.ToString();
	}

	public OOCHBMLBICJ(RectTransform IIHMKDNGOAA, KOOODOBOGBA.CEPFGOGEGON.MCCHHLJGDBF NMMILDIJDLE = null)
		: base(IIHMKDNGOAA, NMMILDIJDLE)
	{
		LuaBindingNew componentInChildren = IIHMKDNGOAA.GetComponentInChildren<LuaBindingNew>(includeInactive: true);
		FAALMOIFKAC = componentInChildren.GMBACJEEACH<ScrollListChild>("mScrollListChild_Content");
		NIHEDHBBFOA = componentInChildren.GMBACJEEACH<Text>("mText_Lv");
		JJJOEDDAKEO = componentInChildren.GMBACJEEACH<Image>("mImg_ImgBg");
	}
}
