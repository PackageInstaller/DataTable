using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace IWanna;

public class IWannaPortalBlackboard : IWannaBlackboardBase
{
	public int portalID = -1;

	public OCELDMPGJOK portalType;

	[JDIMOFDFJIA]
	public string style;

	public SpriteRenderer renderer;

	public IWannaEffect InEffect;

	public IWannaEffect OutEffect;

	public IWannaPortalActor ONDBCJJFEKK
	{
		get
		{
			if (DLGMNJPKGNJ.TryGetValue(portalID, out var value))
			{
				return value.HEOOJPLCFJB;
			}
			return null;
		}
	}

	public IWannaPortalActor ICILKFPLBAL
	{
		get
		{
			if (DLGMNJPKGNJ.TryGetValue(portalID, out var value))
			{
				return value.BLAKAMDOOPG;
			}
			return null;
		}
	}

	protected unsafe Dictionary<int, CEIEPIKOOPF> DLGMNJPKGNJ
	{
		get
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			*(ushort*)(nint)/*Error near IL_0003: Stack underflow*/ = checked((ushort)(*unchecked((uint*)(nint)/*Error near IL_0001: Stack underflow*/)));
			if (/*Error near IL_0005: Stack underflow*/ <= /*Error near IL_0005: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			switch (((ushort[])/*Error near IL_0007: Stack underflow*/)[/*Error near IL_0006: Stack underflow*/ - /*Error near IL_0006: Stack underflow*/])
			{
			default:
				/*Error: End of method reached without returning.*/;
			case 0:
				/*Error: Invalid branch target*/;
			case 1:
				/*Error: Invalid branch target*/;
			case 2:
				/*Error: Invalid branch target*/;
			}
		}
	}

	public override void OHKDJFJFJNC(IDictionary<string, string> DMLAAAJAFLL, bool KAKPGKPKHFL = false)
	{
		base.OHKDJFJFJNC(DMLAAAJAFLL, KAKPGKPKHFL);
		string value = string.Empty;
		if (DMLAAAJAFLL.TryGetValue("portalID", out value))
		{
			portalID = Convert.ToInt32(value);
		}
		if (DMLAAAJAFLL.TryGetValue("portalType", out value))
		{
			portalType = (OCELDMPGJOK)Convert.ToInt32(value);
		}
		if (DMLAAAJAFLL.TryGetValue("style", out value))
		{
			style = value;
		}
	}

	public override void HOGNPFPLAKF(StringBuilder MKBCPAMGEJG)
	{
		base.HOGNPFPLAKF(MKBCPAMGEJG);
		MKBCPAMGEJG.Append($"portalID:{portalID},");
		MKBCPAMGEJG.Append($"portalType:{(int)portalType},");
		MKBCPAMGEJG.Append("style:" + style + ",");
	}
}
