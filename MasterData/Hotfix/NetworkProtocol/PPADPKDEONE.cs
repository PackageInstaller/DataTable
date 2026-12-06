using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class PPADPKDEONE : IMessage<PPADPKDEONE>, IMessage, IEquatable<PPADPKDEONE>, IDeepCloneable<PPADPKDEONE>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<PPADPKDEONE> MMNJJHHIGGP = new MessageParser<PPADPKDEONE>(() => new PPADPKDEONE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HFNEDOLDPOE = 1;

	private OOKAFHJKHIG JCJCNHJNLHA;

	public const int INANFGCDKMP = 2;

	private static readonly FieldCodec<ALDBIFAFCBA> CBEODEDJLIA = FieldCodec.ForMessage(18u, ALDBIFAFCBA.IDHIIDONIOL);

	private readonly RepeatedField<ALDBIFAFCBA> HOPJPFCAPPA = new RepeatedField<ALDBIFAFCBA>();

	public const int CLCNCIJILLL = 3;

	private static readonly FieldCodec<uint> JAHDEKGOLIA = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> JAHCAJPGKKC = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PPADPKDEONE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SystemReflection.Descriptor.MessageTypes.get_Item(39);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OOKAFHJKHIG BJHCINKIEBB
	{
		get
		{
			return JCJCNHJNLHA;
		}
		set
		{
			JCJCNHJNLHA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ALDBIFAFCBA> NNJELAHPNIH => HOPJPFCAPPA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> CGEIPFNNNGC => JAHCAJPGKKC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PPADPKDEONE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHCINKIEBB != FAGMGGJEEDO.BJHCINKIEBB)
		{
			return false;
		}
		if (!HOPJPFCAPPA.Equals(FAGMGGJEEDO.HOPJPFCAPPA))
		{
			return false;
		}
		if (!JAHCAJPGKKC.Equals(FAGMGGJEEDO.JAHCAJPGKKC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHCINKIEBB != OOKAFHJKHIG.None)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteEnum((int)BJHCINKIEBB);
		}
		HOPJPFCAPPA.WriteTo(ref PIDKCNDGKEF, CBEODEDJLIA);
		JAHCAJPGKKC.WriteTo(ref PIDKCNDGKEF, JAHDEKGOLIA);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PPADPKDEONE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHCINKIEBB != OOKAFHJKHIG.None)
			{
				BJHCINKIEBB = FAGMGGJEEDO.BJHCINKIEBB;
			}
			HOPJPFCAPPA.Add(FAGMGGJEEDO.HOPJPFCAPPA);
			JAHCAJPGKKC.Add(FAGMGGJEEDO.JAHCAJPGKKC);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
	public PPADPKDEONE(PPADPKDEONE FAGMGGJEEDO)
		: this()
	{
		JCJCNHJNLHA = FAGMGGJEEDO.JCJCNHJNLHA;
		HOPJPFCAPPA = FAGMGGJEEDO.HOPJPFCAPPA.Clone();
		JAHCAJPGKKC = FAGMGGJEEDO.JAHCAJPGKKC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHCINKIEBB != OOKAFHJKHIG.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)BJHCINKIEBB);
		}
		num += HOPJPFCAPPA.CalculateSize(CBEODEDJLIA);
		num += JAHCAJPGKKC.CalculateSize(JAHDEKGOLIA);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 10472u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PPADPKDEONE()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHCINKIEBB != OOKAFHJKHIG.None)
		{
			num ^= BJHCINKIEBB.GetHashCode();
		}
		num ^= HOPJPFCAPPA.GetHashCode();
		num ^= JAHCAJPGKKC.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PPADPKDEONE Clone()
	{
		return new PPADPKDEONE(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PPADPKDEONE);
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
				BJHCINKIEBB = (OOKAFHJKHIG)NJLELAOLJLP.ReadEnum();
				break;
			case 18u:
				HOPJPFCAPPA.AddEntriesFrom(ref NJLELAOLJLP, CBEODEDJLIA);
				break;
			case 24u:
			case 26u:
				JAHCAJPGKKC.AddEntriesFrom(ref NJLELAOLJLP, JAHDEKGOLIA);
				break;
			}
		}
	}
}
