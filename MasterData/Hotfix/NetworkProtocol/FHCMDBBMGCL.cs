using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class FHCMDBBMGCL : IMessage<FHCMDBBMGCL>, IMessage, IEquatable<FHCMDBBMGCL>, IDeepCloneable<FHCMDBBMGCL>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<FHCMDBBMGCL> MMNJJHHIGGP = new MessageParser<FHCMDBBMGCL>(() => new FHCMDBBMGCL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int ACKJICCBIIE = 1;

	private uint AAKBLGINDPN;

	public const int EDEPKCKJCJC = 2;

	private static readonly FieldCodec<uint> HCHCJNCPIOD = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> CJHLLCFFFDP = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FHCMDBBMGCL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SupportTeamReflection.Descriptor.MessageTypes.get_Item(27);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OIICIOBFDIN
	{
		get
		{
			return AAKBLGINDPN;
		}
		set
		{
			AAKBLGINDPN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> AILLJFKNAEJ => CJHLLCFFFDP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FHCMDBBMGCL(FHCMDBBMGCL FAGMGGJEEDO)
		: this()
	{
		AAKBLGINDPN = FAGMGGJEEDO.AAKBLGINDPN;
		CJHLLCFFFDP = FAGMGGJEEDO.CJHLLCFFFDP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OIICIOBFDIN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OIICIOBFDIN);
		}
		CJHLLCFFFDP.WriteTo(ref PIDKCNDGKEF, HCHCJNCPIOD);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FHCMDBBMGCL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OIICIOBFDIN != 0)
			{
				OIICIOBFDIN = FAGMGGJEEDO.OIICIOBFDIN;
			}
			CJHLLCFFFDP.Add(FAGMGGJEEDO.CJHLLCFFFDP);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 22067u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FHCMDBBMGCL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OIICIOBFDIN != FAGMGGJEEDO.OIICIOBFDIN)
		{
			return false;
		}
		if (!CJHLLCFFFDP.Equals(FAGMGGJEEDO.CJHLLCFFFDP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OIICIOBFDIN != 0)
		{
			num ^= OIICIOBFDIN.GetHashCode();
		}
		num ^= CJHLLCFFFDP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public int CalculateSize()
	{
		int num = 0;
		if (OIICIOBFDIN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OIICIOBFDIN);
		}
		num += CJHLLCFFFDP.CalculateSize(HCHCJNCPIOD);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FHCMDBBMGCL()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FHCMDBBMGCL Clone()
	{
		return new FHCMDBBMGCL(this);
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
				OIICIOBFDIN = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				CJHLLCFFFDP.AddEntriesFrom(ref NJLELAOLJLP, HCHCJNCPIOD);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FHCMDBBMGCL);
	}
}
