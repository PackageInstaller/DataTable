using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class HHBLIEAEAEO : IMessage<HHBLIEAEAEO>, IMessage, IEquatable<HHBLIEAEAEO>, IDeepCloneable<HHBLIEAEAEO>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<HHBLIEAEAEO> MMNJJHHIGGP = new MessageParser<HHBLIEAEAEO>(() => new HHBLIEAEAEO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DEBCFIAELGI = 1;

	private static readonly FieldCodec<uint> BCIDGMGOALG = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> MHIGHMAIAMA = new RepeatedField<uint>();

	public const int ONAMGNBNECB = 2;

	private static readonly FieldCodec<uint> PMEFIKKFHCK = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> NACPEDHHHMO = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<HHBLIEAEAEO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(34);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> MOOFNPKNHHK => MHIGHMAIAMA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> DIKOPEHJJJN => NACPEDHHHMO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HHBLIEAEAEO Clone()
	{
		return new HHBLIEAEAEO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HHBLIEAEAEO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
			case 10u:
				MHIGHMAIAMA.AddEntriesFrom(ref NJLELAOLJLP, BCIDGMGOALG);
				break;
			case 16u:
			case 18u:
				NACPEDHHHMO.AddEntriesFrom(ref NJLELAOLJLP, PMEFIKKFHCK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		MHIGHMAIAMA.WriteTo(ref PIDKCNDGKEF, BCIDGMGOALG);
		NACPEDHHHMO.WriteTo(ref PIDKCNDGKEF, PMEFIKKFHCK);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(HHBLIEAEAEO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			MHIGHMAIAMA.Add(FAGMGGJEEDO.MHIGHMAIAMA);
			NACPEDHHHMO.Add(FAGMGGJEEDO.NACPEDHHHMO);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 12584u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HHBLIEAEAEO()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HHBLIEAEAEO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!MHIGHMAIAMA.Equals(FAGMGGJEEDO.MHIGHMAIAMA))
		{
			return false;
		}
		if (!NACPEDHHHMO.Equals(FAGMGGJEEDO.NACPEDHHHMO))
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
		num ^= MHIGHMAIAMA.GetHashCode();
		num ^= NACPEDHHHMO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HHBLIEAEAEO(HHBLIEAEAEO FAGMGGJEEDO)
		: this()
	{
		MHIGHMAIAMA = FAGMGGJEEDO.MHIGHMAIAMA.Clone();
		NACPEDHHHMO = FAGMGGJEEDO.NACPEDHHHMO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += MHIGHMAIAMA.CalculateSize(BCIDGMGOALG);
		num += NACPEDHHHMO.CalculateSize(PMEFIKKFHCK);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
