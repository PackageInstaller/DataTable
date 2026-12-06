using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class HMCAIMNCLIM : IMessage<HMCAIMNCLIM>, IMessage, IEquatable<HMCAIMNCLIM>, IDeepCloneable<HMCAIMNCLIM>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<HMCAIMNCLIM> MMNJJHHIGGP = new MessageParser<HMCAIMNCLIM>(() => new HMCAIMNCLIM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PGDICCPJIMO = 1;

	private uint LEEGEFDPOFE;

	public const int GIMCMGBDADO = 2;

	private uint NAJGFJAGDGJ;

	public const int LJOMFPOFGAP = 3;

	private AIBBIKEOIOJ HAJDGCNJDHL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HMCAIMNCLIM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(186);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KPHCPDGPJBC
	{
		get
		{
			return LEEGEFDPOFE;
		}
		set
		{
			LEEGEFDPOFE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BEILDEGLDFI
	{
		get
		{
			return NAJGFJAGDGJ;
		}
		set
		{
			NAJGFJAGDGJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AIBBIKEOIOJ LFADKDHKKMA
	{
		get
		{
			return HAJDGCNJDHL;
		}
		set
		{
			HAJDGCNJDHL = value;
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 12637u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (KPHCPDGPJBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPHCPDGPJBC);
		}
		if (BEILDEGLDFI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BEILDEGLDFI);
		}
		if (HAJDGCNJDHL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LFADKDHKKMA);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				KPHCPDGPJBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BEILDEGLDFI = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (HAJDGCNJDHL == null)
				{
					LFADKDHKKMA = new AIBBIKEOIOJ();
				}
				NJLELAOLJLP.ReadMessage(LFADKDHKKMA);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HMCAIMNCLIM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.KPHCPDGPJBC != 0)
		{
			KPHCPDGPJBC = FAGMGGJEEDO.KPHCPDGPJBC;
		}
		if (FAGMGGJEEDO.BEILDEGLDFI != 0)
		{
			BEILDEGLDFI = FAGMGGJEEDO.BEILDEGLDFI;
		}
		if (FAGMGGJEEDO.HAJDGCNJDHL != null)
		{
			if (HAJDGCNJDHL == null)
			{
				LFADKDHKKMA = new AIBBIKEOIOJ();
			}
			LFADKDHKKMA.MergeFrom(FAGMGGJEEDO.LFADKDHKKMA);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HMCAIMNCLIM(HMCAIMNCLIM FAGMGGJEEDO)
		: this()
	{
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
		NAJGFJAGDGJ = FAGMGGJEEDO.NAJGFJAGDGJ;
		HAJDGCNJDHL = ((FAGMGGJEEDO.HAJDGCNJDHL != null) ? FAGMGGJEEDO.HAJDGCNJDHL.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public HMCAIMNCLIM Clone()
	{
		return new HMCAIMNCLIM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HMCAIMNCLIM()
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HMCAIMNCLIM);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KPHCPDGPJBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KPHCPDGPJBC);
		}
		if (BEILDEGLDFI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BEILDEGLDFI);
		}
		if (HAJDGCNJDHL != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(LFADKDHKKMA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (KPHCPDGPJBC != 0)
		{
			num ^= KPHCPDGPJBC.GetHashCode();
		}
		if (BEILDEGLDFI != 0)
		{
			num ^= BEILDEGLDFI.GetHashCode();
		}
		if (HAJDGCNJDHL != null)
		{
			num ^= LFADKDHKKMA.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HMCAIMNCLIM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KPHCPDGPJBC != FAGMGGJEEDO.KPHCPDGPJBC)
		{
			return false;
		}
		if (BEILDEGLDFI != FAGMGGJEEDO.BEILDEGLDFI)
		{
			return false;
		}
		if (!object.Equals(LFADKDHKKMA, FAGMGGJEEDO.LFADKDHKKMA))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
