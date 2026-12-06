using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Google.Protobuf.Collections;
using LogEngine;

public abstract class EJPIMCCPBIG
{
	public class PHLHJKBCOLF
	{
		private readonly Dictionary<OMBAEBPLJPG.BPLPGODEKHO, EJPIMCCPBIG> EHKMGFLKCJP = new Dictionary<OMBAEBPLJPG.BPLPGODEKHO, EJPIMCCPBIG>();

		public void HBADCEFODGB(EJPIMCCPBIG OIAPNLFMIFI)
		{
			if (OIAPNLFMIFI != null)
			{
				EHKMGFLKCJP.set_Item(OIAPNLFMIFI.FPKOKNHAMMA(), OIAPNLFMIFI);
			}
		}

		public void MNAJGOGIHFO(ODPJMGHFJEJ NFBGPDPNNKD, bool LDIKKALICGJ)
		{
			RepeatedField<OMBAEBPLJPG> repeatedField = NFBGPDPNNKD?.EIAINCANFIJ;
			if (repeatedField == null)
			{
				return;
			}
			EBKGDBLBDCA jDNMKPCKAOB = new EBKGDBLBDCA(NFBGPDPNNKD.LAKGGGOJHBC);
			AEPOKFJNPED.GLOFPFIMDHA(repeatedField, LDIKKALICGJ);
			foreach (KeyValuePair<OMBAEBPLJPG.BPLPGODEKHO, EJPIMCCPBIG> item in EHKMGFLKCJP)
			{
				item.Value.ODHGNDLLPNO = LDIKKALICGJ;
				item.Value.JDNDCPNFJNA();
			}
			for (int i = 0; i < repeatedField.Count; i++)
			{
				OMBAEBPLJPG oMBAEBPLJPG = repeatedField[i];
				if (oMBAEBPLJPG != null && MJGCBBHCHKM(oMBAEBPLJPG.OCBKOKIHDOB) && EHKMGFLKCJP.TryGetValue(oMBAEBPLJPG.OCBKOKIHDOB, out var value))
				{
					value.GFPPFOLGFNI(jDNMKPCKAOB, oMBAEBPLJPG, LDIKKALICGJ);
				}
			}
			for (int j = 0; j < repeatedField.Count; j++)
			{
				OMBAEBPLJPG oMBAEBPLJPG2 = repeatedField[j];
				if (oMBAEBPLJPG2 != null && !MJGCBBHCHKM(oMBAEBPLJPG2.OCBKOKIHDOB))
				{
					if (!EHKMGFLKCJP.TryGetValue(oMBAEBPLJPG2.OCBKOKIHDOB, out var value2))
					{
						AEPOKFJNPED.NPKMFBBAMFJ(oMBAEBPLJPG2.OCBKOKIHDOB);
					}
					else
					{
						value2.GFPPFOLGFNI(jDNMKPCKAOB, oMBAEBPLJPG2, LDIKKALICGJ);
					}
				}
			}
			foreach (KeyValuePair<OMBAEBPLJPG.BPLPGODEKHO, EJPIMCCPBIG> item2 in EHKMGFLKCJP)
			{
				item2.Value.JOHJGKBFNNJ();
			}
		}

		public void NIJCKENBIHJ()
		{
			EHKMGFLKCJP.Clear();
		}

		private static bool MJGCBBHCHKM(OMBAEBPLJPG.BPLPGODEKHO KGKHGBABELN)
		{
			if (KGKHGBABELN != OMBAEBPLJPG.BPLPGODEKHO.TimeFreezeState && KGKHGBABELN != OMBAEBPLJPG.BPLPGODEKHO.FreezeTime)
			{
				return KGKHGBABELN == OMBAEBPLJPG.BPLPGODEKHO.TimeFreezeTotalFrames;
			}
			return true;
		}
	}

	[CompilerGenerated]
	private bool NMPAGAIEEJL__BackingField;

	protected virtual bool KBGKGKBDINO
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	public bool ODHGNDLLPNO
	{
		[CompilerGenerated]
		get
		{
			return NMPAGAIEEJL__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NMPAGAIEEJL__BackingField = value;
		}
	}

	protected virtual void JOHJGKBFNNJ()
	{
	}

	protected EJPIMCCPBIG()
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

	private bool GFPPFOLGFNI(EBKGDBLBDCA JDNMKPCKAOB, OMBAEBPLJPG OHLLHOPBMBI, bool LDIKKALICGJ)
	{
		if (OHLLHOPBMBI == null || OHLLHOPBMBI.OCBKOKIHDOB != FPKOKNHAMMA())
		{
			return false;
		}
		try
		{
			return KBGKGKBDINO ? IAEAODFINFO(JDNMKPCKAOB, OHLLHOPBMBI, LDIKKALICGJ) : IAEAODFINFO(OHLLHOPBMBI, LDIKKALICGJ);
		}
		catch (Exception arg)
		{
			LoggerHelper.Error($"[DarKovRoomUpdate] {GetType().Name} 处理异常: {arg}");
			return false;
		}
	}

	protected virtual bool IAEAODFINFO(EBKGDBLBDCA JDNMKPCKAOB, OMBAEBPLJPG OHLLHOPBMBI, bool LDIKKALICGJ)
	{
		/*Error: Stack underflow*/;
		_ = 8;
		/*Error: End of method reached without returning.*/;
	}

	protected virtual void JDNDCPNFJNA()
	{
	}

	protected abstract bool IAEAODFINFO(OMBAEBPLJPG OHLLHOPBMBI, bool LDIKKALICGJ);

	protected abstract OMBAEBPLJPG.BPLPGODEKHO FPKOKNHAMMA();
}
