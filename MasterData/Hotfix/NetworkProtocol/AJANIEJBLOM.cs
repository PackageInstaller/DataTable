using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class AJANIEJBLOM : IMessage<AJANIEJBLOM>, IMessage, IEquatable<AJANIEJBLOM>, IDeepCloneable<AJANIEJBLOM>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<AJANIEJBLOM> MMNJJHHIGGP = new MessageParser<AJANIEJBLOM>(() => new AJANIEJBLOM());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NCKPANIHKDI = 1;

	private static readonly MapField<uint, JDENBPILABA>.Codec COIAJCGEAOB = new MapField<uint, JDENBPILABA>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JDENBPILABA.IDHIIDONIOL), 10u);

	private readonly MapField<uint, JDENBPILABA> LCJGLAOONNC = new MapField<uint, JDENBPILABA>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<AJANIEJBLOM> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(92);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, JDENBPILABA> LJBOEJAMFPH => LCJGLAOONNC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(AJANIEJBLOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LJBOEJAMFPH.Equals(FAGMGGJEEDO.LJBOEJAMFPH))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += LCJGLAOONNC.CalculateSize(COIAJCGEAOB);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= LJBOEJAMFPH.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AJANIEJBLOM(AJANIEJBLOM FAGMGGJEEDO)
		: this()
	{
		LCJGLAOONNC = FAGMGGJEEDO.LCJGLAOONNC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	public uint KGGCAEPMFHB()
	{
		return 20082u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		LCJGLAOONNC.WriteTo(ref PIDKCNDGKEF, COIAJCGEAOB);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AJANIEJBLOM Clone()
	{
		return new AJANIEJBLOM(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AJANIEJBLOM()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AJANIEJBLOM);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(AJANIEJBLOM FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LCJGLAOONNC.Add(FAGMGGJEEDO.LCJGLAOONNC);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				LCJGLAOONNC.AddEntriesFrom(ref NJLELAOLJLP, COIAJCGEAOB);
			}
		}
	}
}
