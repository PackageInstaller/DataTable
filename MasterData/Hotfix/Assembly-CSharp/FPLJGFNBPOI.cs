using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Google.Protobuf;

public class FPLJGFNBPOI : NJEHENANDJI
{
	public int LJPNCCEGCNN = -1000001;

	public List<IMessage> GOEMIKGAKPM = new List<IMessage>();

	[CompilerGenerated]
	private ushort DNHMKOPIBDC__BackingField;

	public static int NGLEMGIDJMF => typeof(FPLJGFNBPOI).GetHashCode();

	public override int BJHIGAPDGBP
	{
		get
		{
			_ = 3;
			/*Error near IL_0001: ldarg 1 (out-of-bounds)*/;
			/*Error near IL_0002: Unknown opcode: 0xB0*/;
		}
	}

	public ushort JDIBHADACCL
	{
		[CompilerGenerated]
		get
		{
			return DNHMKOPIBDC__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			DNHMKOPIBDC__BackingField = value;
		}
	}

	public void PBILDFFHPAC(ushort EOEOODJGNGC, int FKIIPJDABHC)
	{
		JDIBHADACCL = EOEOODJGNGC;
		LJPNCCEGCNN = FKIIPJDABHC;
	}

	public void GJHBENFIHGD(IMessage IHIJNGMLPPK)
	{
		GOEMIKGAKPM.Add(IHIJNGMLPPK);
	}

	public override void Clear()
	{
		base.Clear();
		GOEMIKGAKPM.Clear();
		JDIBHADACCL = 0;
		LJPNCCEGCNN = 0;
	}

	public void PBILDFFHPAC(ushort EOEOODJGNGC)
	{
		JDIBHADACCL = EOEOODJGNGC;
		LJPNCCEGCNN = -1000001;
		foreach (IMessage item in GOEMIKGAKPM)
		{
			if (item is AAFJFPCGFGF aAFJFPCGFGF)
			{
				LJPNCCEGCNN = aAFJFPCGFGF.IBHNLJJEAMN;
				break;
			}
		}
	}
}
