using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using GF2.BattleRecorder;
using Google.Protobuf;
using Google.Protobuf.Reflection;

public sealed class ADOIHFJCKCD : IMessage<ADOIHFJCKCD>, IMessage, IEquatable<ADOIHFJCKCD>, IDeepCloneable<ADOIHFJCKCD>, IBufferMessage
{
	private static readonly MessageParser<ADOIHFJCKCD> MMNJJHHIGGP = new MessageParser<ADOIHFJCKCD>(() => new ADOIHFJCKCD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CBAJKBNLJGH = 1;

	private long GOAJGHEMLFI;

	public const int MILGDNHCGIJ = 2;

	private long IIKMMKAMPLC;

	public const int BGLBDMIOMDN = 3;

	private uint HNPKPAJPOFK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<ADOIHFJCKCD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BattleCommandReflection.Descriptor.MessageTypes.get_Item(10);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long GGCNAAFDMME
	{
		get
		{
			return GOAJGHEMLFI;
		}
		set
		{
			GOAJGHEMLFI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long EBNONNBFFJN
	{
		get
		{
			return IIKMMKAMPLC;
		}
		set
		{
			IIKMMKAMPLC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HDFOBHCJJOI
	{
		get
		{
			return HNPKPAJPOFK;
		}
		set
		{
			HNPKPAJPOFK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (GGCNAAFDMME != 0L)
		{
			num ^= GGCNAAFDMME.GetHashCode();
		}
		if (EBNONNBFFJN != 0L)
		{
			num ^= EBNONNBFFJN.GetHashCode();
		}
		if (HDFOBHCJJOI != 0)
		{
			num ^= HDFOBHCJJOI.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ADOIHFJCKCD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ADOIHFJCKCD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (GGCNAAFDMME != FAGMGGJEEDO.GGCNAAFDMME)
		{
			return false;
		}
		if (EBNONNBFFJN != FAGMGGJEEDO.EBNONNBFFJN)
		{
			return false;
		}
		if (HDFOBHCJJOI != FAGMGGJEEDO.HDFOBHCJJOI)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ADOIHFJCKCD()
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ADOIHFJCKCD Clone()
	{
		return new ADOIHFJCKCD(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ADOIHFJCKCD(ADOIHFJCKCD FAGMGGJEEDO)
		: this()
	{
		GOAJGHEMLFI = FAGMGGJEEDO.GOAJGHEMLFI;
		IIKMMKAMPLC = FAGMGGJEEDO.IIKMMKAMPLC;
		HNPKPAJPOFK = FAGMGGJEEDO.HNPKPAJPOFK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (GGCNAAFDMME != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteInt64(GGCNAAFDMME);
		}
		if (EBNONNBFFJN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteInt64(EBNONNBFFJN);
		}
		if (HDFOBHCJJOI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HDFOBHCJJOI);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
				GGCNAAFDMME = NJLELAOLJLP.ReadInt64();
				break;
			case 16u:
				EBNONNBFFJN = NJLELAOLJLP.ReadInt64();
				break;
			case 24u:
				HDFOBHCJJOI = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (GGCNAAFDMME != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(GGCNAAFDMME);
		}
		if (EBNONNBFFJN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(EBNONNBFFJN);
		}
		if (HDFOBHCJJOI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HDFOBHCJJOI);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ADOIHFJCKCD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.GGCNAAFDMME != 0L)
			{
				GGCNAAFDMME = FAGMGGJEEDO.GGCNAAFDMME;
			}
			if (FAGMGGJEEDO.EBNONNBFFJN != 0L)
			{
				EBNONNBFFJN = FAGMGGJEEDO.EBNONNBFFJN;
			}
			if (FAGMGGJEEDO.HDFOBHCJJOI != 0)
			{
				HDFOBHCJJOI = FAGMGGJEEDO.HDFOBHCJJOI;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
