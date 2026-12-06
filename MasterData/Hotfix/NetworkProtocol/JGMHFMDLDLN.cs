using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class JGMHFMDLDLN : IMessage<JGMHFMDLDLN>, IMessage, IEquatable<JGMHFMDLDLN>, IDeepCloneable<JGMHFMDLDLN>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<JGMHFMDLDLN> MMNJJHHIGGP = new MessageParser<JGMHFMDLDLN>(() => new JGMHFMDLDLN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HLOCJIAHDMP = 2;

	private static readonly FieldCodec<uint> JKPOMLHNLCH = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> HCIHKIKJJFC = new RepeatedField<uint>();

	public const int KDLEGKHBKCC = 3;

	private ADMOHHHBPKL CDHJMOAOBLJ;

	public const int FDNIGIKMLNA = 4;

	private static readonly FieldCodec<uint> BBOBHLPNKNI = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> KCECDDFFBKL = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JGMHFMDLDLN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => TutorialReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> FPDIIHPFOOC => HCIHKIKJJFC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ADMOHHHBPKL IADFPNDOMEK
	{
		get
		{
			return CDHJMOAOBLJ;
		}
		set
		{
			CDHJMOAOBLJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> EMPLGDKMAEJ => KCECDDFFBKL;

	public uint KGGCAEPMFHB()
	{
		return 11402u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(JGMHFMDLDLN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			HCIHKIKJJFC.Add(FAGMGGJEEDO.HCIHKIKJJFC);
			if (FAGMGGJEEDO.IADFPNDOMEK != ADMOHHHBPKL.System)
			{
				IADFPNDOMEK = FAGMGGJEEDO.IADFPNDOMEK;
			}
			KCECDDFFBKL.Add(FAGMGGJEEDO.KCECDDFFBKL);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JGMHFMDLDLN()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JGMHFMDLDLN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JGMHFMDLDLN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!HCIHKIKJJFC.Equals(FAGMGGJEEDO.HCIHKIKJJFC))
		{
			return false;
		}
		if (IADFPNDOMEK != FAGMGGJEEDO.IADFPNDOMEK)
		{
			return false;
		}
		if (!KCECDDFFBKL.Equals(FAGMGGJEEDO.KCECDDFFBKL))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= HCIHKIKJJFC.GetHashCode();
		if (IADFPNDOMEK != ADMOHHHBPKL.System)
		{
			num ^= IADFPNDOMEK.GetHashCode();
		}
		num ^= KCECDDFFBKL.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
			case 16u:
			case 18u:
				HCIHKIKJJFC.AddEntriesFrom(ref NJLELAOLJLP, JKPOMLHNLCH);
				break;
			case 24u:
				IADFPNDOMEK = (ADMOHHHBPKL)NJLELAOLJLP.ReadEnum();
				break;
			case 32u:
			case 34u:
				KCECDDFFBKL.AddEntriesFrom(ref NJLELAOLJLP, BBOBHLPNKNI);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += HCIHKIKJJFC.CalculateSize(JKPOMLHNLCH);
		if (IADFPNDOMEK != ADMOHHHBPKL.System)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)IADFPNDOMEK);
		}
		num += KCECDDFFBKL.CalculateSize(BBOBHLPNKNI);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		HCIHKIKJJFC.WriteTo(ref PIDKCNDGKEF, JKPOMLHNLCH);
		if (IADFPNDOMEK != ADMOHHHBPKL.System)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)IADFPNDOMEK);
		}
		KCECDDFFBKL.WriteTo(ref PIDKCNDGKEF, BBOBHLPNKNI);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JGMHFMDLDLN Clone()
	{
		return new JGMHFMDLDLN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JGMHFMDLDLN(JGMHFMDLDLN FAGMGGJEEDO)
		: this()
	{
		HCIHKIKJJFC = FAGMGGJEEDO.HCIHKIKJJFC.Clone();
		CDHJMOAOBLJ = FAGMGGJEEDO.CDHJMOAOBLJ;
		KCECDDFFBKL = FAGMGGJEEDO.KCECDDFFBKL.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
