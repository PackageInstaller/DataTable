using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class FDOKMGFJNPA : IMessage<FDOKMGFJNPA>, IMessage, IEquatable<FDOKMGFJNPA>, IDeepCloneable<FDOKMGFJNPA>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<FDOKMGFJNPA> MMNJJHHIGGP = new MessageParser<FDOKMGFJNPA>(() => new FDOKMGFJNPA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KNPLGCJIAMO = 1;

	private uint FNBDIEJNGMI;

	public const int ILAOPHKIGHF = 2;

	private uint BNIKBKNGJNJ;

	public const int EDLCFOCAEHO = 3;

	private GEBLENMLOMJ MINNGEINNPG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FDOKMGFJNPA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(37);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IDCDOBMGOKG
	{
		get
		{
			return FNBDIEJNGMI;
		}
		set
		{
			FNBDIEJNGMI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PMKJECNDEND
	{
		get
		{
			return BNIKBKNGJNJ;
		}
		set
		{
			BNIKBKNGJNJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GEBLENMLOMJ AJJLDPAFKFH
	{
		get
		{
			return MINNGEINNPG;
		}
		set
		{
			MINNGEINNPG = value;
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
				IDCDOBMGOKG = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				PMKJECNDEND = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (MINNGEINNPG == null)
				{
					AJJLDPAFKFH = new GEBLENMLOMJ();
				}
				NJLELAOLJLP.ReadMessage(AJJLDPAFKFH);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FDOKMGFJNPA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IDCDOBMGOKG != FAGMGGJEEDO.IDCDOBMGOKG)
		{
			return false;
		}
		if (PMKJECNDEND != FAGMGGJEEDO.PMKJECNDEND)
		{
			return false;
		}
		if (!object.Equals(AJJLDPAFKFH, FAGMGGJEEDO.AJJLDPAFKFH))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FDOKMGFJNPA(FDOKMGFJNPA FAGMGGJEEDO)
		: this()
	{
		FNBDIEJNGMI = FAGMGGJEEDO.FNBDIEJNGMI;
		BNIKBKNGJNJ = FAGMGGJEEDO.BNIKBKNGJNJ;
		MINNGEINNPG = ((FAGMGGJEEDO.MINNGEINNPG != null) ? FAGMGGJEEDO.MINNGEINNPG.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FDOKMGFJNPA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IDCDOBMGOKG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDCDOBMGOKG);
		}
		if (PMKJECNDEND != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PMKJECNDEND);
		}
		if (MINNGEINNPG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AJJLDPAFKFH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FDOKMGFJNPA()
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
	public void MergeFrom(FDOKMGFJNPA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IDCDOBMGOKG != 0)
		{
			IDCDOBMGOKG = FAGMGGJEEDO.IDCDOBMGOKG;
		}
		if (FAGMGGJEEDO.PMKJECNDEND != 0)
		{
			PMKJECNDEND = FAGMGGJEEDO.PMKJECNDEND;
		}
		if (FAGMGGJEEDO.MINNGEINNPG != null)
		{
			if (MINNGEINNPG == null)
			{
				AJJLDPAFKFH = new GEBLENMLOMJ();
			}
			AJJLDPAFKFH.MergeFrom(FAGMGGJEEDO.AJJLDPAFKFH);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 29474u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FDOKMGFJNPA Clone()
	{
		return new FDOKMGFJNPA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (IDCDOBMGOKG != 0)
		{
			num ^= IDCDOBMGOKG.GetHashCode();
		}
		if (PMKJECNDEND != 0)
		{
			num ^= PMKJECNDEND.GetHashCode();
		}
		if (MINNGEINNPG != null)
		{
			num ^= AJJLDPAFKFH.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IDCDOBMGOKG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IDCDOBMGOKG);
		}
		if (PMKJECNDEND != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(PMKJECNDEND);
		}
		if (MINNGEINNPG != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(AJJLDPAFKFH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
