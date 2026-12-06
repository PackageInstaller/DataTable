using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class ANNAPGIJJFJ : IMessage<ANNAPGIJJFJ>, IMessage, IEquatable<ANNAPGIJJFJ>, IDeepCloneable<ANNAPGIJJFJ>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<ANNAPGIJJFJ> MMNJJHHIGGP = new MessageParser<ANNAPGIJJFJ>(() => new ANNAPGIJJFJ());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KAFBDLMJLLN = 1;

	private uint ABGJEOEKIEF;

	public const int BMPBIGCHANH = 2;

	private static readonly FieldCodec<uint> DBNHJGGCGOL = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> JAIDNFCDFBB = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<ANNAPGIJJFJ> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(23);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CCHBCDFCMOL
	{
		get
		{
			return ABGJEOEKIEF;
		}
		set
		{
			ABGJEOEKIEF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> EEOBAGKFGJN => JAIDNFCDFBB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(ANNAPGIJJFJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CCHBCDFCMOL != 0)
			{
				CCHBCDFCMOL = FAGMGGJEEDO.CCHBCDFCMOL;
			}
			JAIDNFCDFBB.Add(FAGMGGJEEDO.JAIDNFCDFBB);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ANNAPGIJJFJ()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ANNAPGIJJFJ(ANNAPGIJJFJ FAGMGGJEEDO)
		: this()
	{
		ABGJEOEKIEF = FAGMGGJEEDO.ABGJEOEKIEF;
		JAIDNFCDFBB = FAGMGGJEEDO.JAIDNFCDFBB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (CCHBCDFCMOL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CCHBCDFCMOL);
		}
		JAIDNFCDFBB.WriteTo(ref PIDKCNDGKEF, DBNHJGGCGOL);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 11847u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CCHBCDFCMOL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CCHBCDFCMOL);
		}
		num += JAIDNFCDFBB.CalculateSize(DBNHJGGCGOL);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ANNAPGIJJFJ);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ANNAPGIJJFJ FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CCHBCDFCMOL != FAGMGGJEEDO.CCHBCDFCMOL)
		{
			return false;
		}
		if (!JAIDNFCDFBB.Equals(FAGMGGJEEDO.JAIDNFCDFBB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ANNAPGIJJFJ Clone()
	{
		return new ANNAPGIJJFJ(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CCHBCDFCMOL != 0)
		{
			num ^= CCHBCDFCMOL.GetHashCode();
		}
		num ^= JAIDNFCDFBB.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
				CCHBCDFCMOL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				JAIDNFCDFBB.AddEntriesFrom(ref NJLELAOLJLP, DBNHJGGCGOL);
				break;
			}
		}
	}
}
