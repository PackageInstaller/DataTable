using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class MNKMDOPEECK : IMessage<MNKMDOPEECK>, IMessage, IEquatable<MNKMDOPEECK>, IDeepCloneable<MNKMDOPEECK>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<MNKMDOPEECK> MMNJJHHIGGP = new MessageParser<MNKMDOPEECK>(() => new MNKMDOPEECK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MLHNPMKKCGL = 1;

	private bool HOCOELALJCN;

	public const int GOBMJIAIIHE = 2;

	private ILPCPGIGEDM HPIAPCHABKF;

	public const int OOHOCNOFPLP = 3;

	private JFODBBADNMB FPGOOIIDMAK;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MNKMDOPEECK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ControlFightReflection.Descriptor.MessageTypes.get_Item(8);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool GKAJGGPDEPI
	{
		get
		{
			return HOCOELALJCN;
		}
		set
		{
			HOCOELALJCN = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ILPCPGIGEDM HCNBMBCLDMO
	{
		get
		{
			return HPIAPCHABKF;
		}
		set
		{
			HPIAPCHABKF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JFODBBADNMB JJGHENLFGGN
	{
		get
		{
			return FPGOOIIDMAK;
		}
		set
		{
			FPGOOIIDMAK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
				GKAJGGPDEPI = NJLELAOLJLP.ReadBool();
				break;
			case 18u:
				if (HPIAPCHABKF == null)
				{
					HCNBMBCLDMO = new ILPCPGIGEDM();
				}
				NJLELAOLJLP.ReadMessage(HCNBMBCLDMO);
				break;
			case 26u:
				if (FPGOOIIDMAK == null)
				{
					JJGHENLFGGN = new JFODBBADNMB();
				}
				NJLELAOLJLP.ReadMessage(JJGHENLFGGN);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GKAJGGPDEPI)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteBool(GKAJGGPDEPI);
		}
		if (HPIAPCHABKF != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(HCNBMBCLDMO);
		}
		if (FPGOOIIDMAK != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(JJGHENLFGGN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GKAJGGPDEPI)
		{
			num += 2;
		}
		if (HPIAPCHABKF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HCNBMBCLDMO);
		}
		if (FPGOOIIDMAK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JJGHENLFGGN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MNKMDOPEECK Clone()
	{
		return new MNKMDOPEECK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (GKAJGGPDEPI)
		{
			num ^= GKAJGGPDEPI.GetHashCode();
		}
		if (HPIAPCHABKF != null)
		{
			num ^= HCNBMBCLDMO.GetHashCode();
		}
		if (FPGOOIIDMAK != null)
		{
			num ^= JJGHENLFGGN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MNKMDOPEECK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GKAJGGPDEPI != FAGMGGJEEDO.GKAJGGPDEPI)
		{
			return false;
		}
		if (!object.Equals(HCNBMBCLDMO, FAGMGGJEEDO.HCNBMBCLDMO))
		{
			return false;
		}
		if (!object.Equals(JJGHENLFGGN, FAGMGGJEEDO.JJGHENLFGGN))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MNKMDOPEECK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.GKAJGGPDEPI)
		{
			GKAJGGPDEPI = FAGMGGJEEDO.GKAJGGPDEPI;
		}
		if (FAGMGGJEEDO.HPIAPCHABKF != null)
		{
			if (HPIAPCHABKF == null)
			{
				HCNBMBCLDMO = new ILPCPGIGEDM();
			}
			HCNBMBCLDMO.MergeFrom(FAGMGGJEEDO.HCNBMBCLDMO);
		}
		if (FAGMGGJEEDO.FPGOOIIDMAK != null)
		{
			if (FPGOOIIDMAK == null)
			{
				JJGHENLFGGN = new JFODBBADNMB();
			}
			JJGHENLFGGN.MergeFrom(FAGMGGJEEDO.JJGHENLFGGN);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MNKMDOPEECK(MNKMDOPEECK FAGMGGJEEDO)
		: this()
	{
		HOCOELALJCN = FAGMGGJEEDO.HOCOELALJCN;
		HPIAPCHABKF = ((FAGMGGJEEDO.HPIAPCHABKF != null) ? FAGMGGJEEDO.HPIAPCHABKF.Clone() : null);
		FPGOOIIDMAK = ((FAGMGGJEEDO.FPGOOIIDMAK != null) ? FAGMGGJEEDO.FPGOOIIDMAK.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 21210u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MNKMDOPEECK()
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MNKMDOPEECK);
	}
}
