using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class ODGNFHIPOIE : IMessage<ODGNFHIPOIE>, IMessage, IEquatable<ODGNFHIPOIE>, IDeepCloneable<ODGNFHIPOIE>, IBufferMessage, DJNHOCIIBMF
{
	public enum PONNKKFBOLN
	{
		None = 0,
		LobbyButtGameFinish = 2,
		LobbyFitnessGameFinish = 3
	}

	private static readonly MessageParser<ODGNFHIPOIE> MMNJJHHIGGP = new MessageParser<ODGNFHIPOIE>(() => new ODGNFHIPOIE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MBKDANLEPDK = 1;

	private DAECCEJLGBO GCMIOPOCHGH;

	public const int CJJOKCLCOJP = 2;

	public const int ICAAHHMBKLE = 3;

	private object LNKCDGOHMNB;

	private PONNKKFBOLN LFLKDBJBKEG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ODGNFHIPOIE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyGameReflection.Descriptor.MessageTypes.get_Item(4);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DAECCEJLGBO NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CDDAFNMPFNI HAGPFOPJKKJ
	{
		get
		{
			if (LFLKDBJBKEG != PONNKKFBOLN.LobbyButtGameFinish)
			{
				return null;
			}
			return (CDDAFNMPFNI)LNKCDGOHMNB;
		}
		set
		{
			LNKCDGOHMNB = value;
			LFLKDBJBKEG = ((value != null) ? PONNKKFBOLN.LobbyButtGameFinish : PONNKKFBOLN.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KHILGANIIMC DCFBJEFBAKH
	{
		get
		{
			if (LFLKDBJBKEG != PONNKKFBOLN.LobbyFitnessGameFinish)
			{
				return null;
			}
			return (KHILGANIIMC)LNKCDGOHMNB;
		}
		set
		{
			LNKCDGOHMNB = value;
			LFLKDBJBKEG = ((value != null) ? PONNKKFBOLN.LobbyFitnessGameFinish : PONNKKFBOLN.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PONNKKFBOLN JMHNNIEGMCL => LFLKDBJBKEG;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NLCEOGLCJCH != DAECCEJLGBO.None)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
		}
		if (LFLKDBJBKEG == PONNKKFBOLN.LobbyButtGameFinish)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(HAGPFOPJKKJ);
		}
		if (LFLKDBJBKEG == PONNKKFBOLN.LobbyFitnessGameFinish)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(DCFBJEFBAKH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ODGNFHIPOIE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ODGNFHIPOIE Clone()
	{
		return new ODGNFHIPOIE(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 8u:
				NLCEOGLCJCH = (DAECCEJLGBO)NJLELAOLJLP.ReadEnum();
				break;
			case 18u:
			{
				CDDAFNMPFNI cDDAFNMPFNI = new CDDAFNMPFNI();
				if (LFLKDBJBKEG == PONNKKFBOLN.LobbyButtGameFinish)
				{
					cDDAFNMPFNI.MergeFrom(HAGPFOPJKKJ);
				}
				NJLELAOLJLP.ReadMessage(cDDAFNMPFNI);
				HAGPFOPJKKJ = cDDAFNMPFNI;
				break;
			}
			case 26u:
			{
				KHILGANIIMC kHILGANIIMC = new KHILGANIIMC();
				if (LFLKDBJBKEG == PONNKKFBOLN.LobbyFitnessGameFinish)
				{
					kHILGANIIMC.MergeFrom(DCFBJEFBAKH);
				}
				NJLELAOLJLP.ReadMessage(kHILGANIIMC);
				DCFBJEFBAKH = kHILGANIIMC;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NLCEOGLCJCH != DAECCEJLGBO.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NLCEOGLCJCH);
		}
		if (LFLKDBJBKEG == PONNKKFBOLN.LobbyButtGameFinish)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HAGPFOPJKKJ);
		}
		if (LFLKDBJBKEG == PONNKKFBOLN.LobbyFitnessGameFinish)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DCFBJEFBAKH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ODGNFHIPOIE()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void BIEOAMAFJHO()
	{
		LFLKDBJBKEG = PONNKKFBOLN.None;
		LNKCDGOHMNB = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ODGNFHIPOIE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!object.Equals(HAGPFOPJKKJ, FAGMGGJEEDO.HAGPFOPJKKJ))
		{
			return false;
		}
		if (!object.Equals(DCFBJEFBAKH, FAGMGGJEEDO.DCFBJEFBAKH))
		{
			return false;
		}
		if (JMHNNIEGMCL != FAGMGGJEEDO.JMHNNIEGMCL)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ODGNFHIPOIE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != DAECCEJLGBO.None)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		switch (FAGMGGJEEDO.JMHNNIEGMCL)
		{
		case PONNKKFBOLN.LobbyButtGameFinish:
			if (HAGPFOPJKKJ == null)
			{
				HAGPFOPJKKJ = new CDDAFNMPFNI();
			}
			HAGPFOPJKKJ.MergeFrom(FAGMGGJEEDO.HAGPFOPJKKJ);
			break;
		case PONNKKFBOLN.LobbyFitnessGameFinish:
			if (DCFBJEFBAKH == null)
			{
				DCFBJEFBAKH = new KHILGANIIMC();
			}
			DCFBJEFBAKH.MergeFrom(FAGMGGJEEDO.DCFBJEFBAKH);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ODGNFHIPOIE(ODGNFHIPOIE FAGMGGJEEDO)
		: this()
	{
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		switch (FAGMGGJEEDO.JMHNNIEGMCL)
		{
		case PONNKKFBOLN.LobbyButtGameFinish:
			HAGPFOPJKKJ = FAGMGGJEEDO.HAGPFOPJKKJ.Clone();
			break;
		case PONNKKFBOLN.LobbyFitnessGameFinish:
			DCFBJEFBAKH = FAGMGGJEEDO.DCFBJEFBAKH.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 29704u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (NLCEOGLCJCH != DAECCEJLGBO.None)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (LFLKDBJBKEG == PONNKKFBOLN.LobbyButtGameFinish)
		{
			num ^= HAGPFOPJKKJ.GetHashCode();
		}
		if (LFLKDBJBKEG == PONNKKFBOLN.LobbyFitnessGameFinish)
		{
			num ^= DCFBJEFBAKH.GetHashCode();
		}
		num ^= (int)LFLKDBJBKEG;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
