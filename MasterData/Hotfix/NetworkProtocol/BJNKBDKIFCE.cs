using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class BJNKBDKIFCE : IMessage<BJNKBDKIFCE>, IMessage, IEquatable<BJNKBDKIFCE>, IDeepCloneable<BJNKBDKIFCE>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<BJNKBDKIFCE> MMNJJHHIGGP = new MessageParser<BJNKBDKIFCE>(() => new BJNKBDKIFCE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PGDICCPJIMO = 1;

	private uint LEEGEFDPOFE;

	public const int ECIEKJGNKJC = 2;

	private uint PLBKMBPGKKC;

	public const int LNKMEFAJMGG = 3;

	private static readonly FieldCodec<uint> ADGFMPHOPCB = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> CFECHJBPPKP = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<BJNKBDKIFCE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(195);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public uint FKCGMDOLMEF
	{
		get
		{
			return PLBKMBPGKKC;
		}
		set
		{
			PLBKMBPGKKC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> IHHDDDEGOLG => CFECHJBPPKP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BJNKBDKIFCE FAGMGGJEEDO)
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
		if (FKCGMDOLMEF != FAGMGGJEEDO.FKCGMDOLMEF)
		{
			return false;
		}
		if (!CFECHJBPPKP.Equals(FAGMGGJEEDO.CFECHJBPPKP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (FKCGMDOLMEF != 0)
		{
			num ^= FKCGMDOLMEF.GetHashCode();
		}
		num ^= CFECHJBPPKP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BJNKBDKIFCE()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BJNKBDKIFCE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (KPHCPDGPJBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPHCPDGPJBC);
		}
		if (FKCGMDOLMEF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FKCGMDOLMEF);
		}
		num += CFECHJBPPKP.CalculateSize(ADGFMPHOPCB);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BJNKBDKIFCE Clone()
	{
		return new BJNKBDKIFCE(this);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BJNKBDKIFCE(BJNKBDKIFCE FAGMGGJEEDO)
		: this()
	{
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
		PLBKMBPGKKC = FAGMGGJEEDO.PLBKMBPGKKC;
		CFECHJBPPKP = FAGMGGJEEDO.CFECHJBPPKP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				KPHCPDGPJBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				FKCGMDOLMEF = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				CFECHJBPPKP.AddEntriesFrom(ref NJLELAOLJLP, ADGFMPHOPCB);
				break;
			}
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 12643u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KPHCPDGPJBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KPHCPDGPJBC);
		}
		if (FKCGMDOLMEF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FKCGMDOLMEF);
		}
		CFECHJBPPKP.WriteTo(ref PIDKCNDGKEF, ADGFMPHOPCB);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(BJNKBDKIFCE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.KPHCPDGPJBC != 0)
			{
				KPHCPDGPJBC = FAGMGGJEEDO.KPHCPDGPJBC;
			}
			if (FAGMGGJEEDO.FKCGMDOLMEF != 0)
			{
				FKCGMDOLMEF = FAGMGGJEEDO.FKCGMDOLMEF;
			}
			CFECHJBPPKP.Add(FAGMGGJEEDO.CFECHJBPPKP);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
