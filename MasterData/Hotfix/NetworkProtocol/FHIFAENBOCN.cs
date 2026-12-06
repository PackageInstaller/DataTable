using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FHIFAENBOCN : IMessage<FHIFAENBOCN>, IMessage, IEquatable<FHIFAENBOCN>, IDeepCloneable<FHIFAENBOCN>, IBufferMessage
{
	private static readonly MessageParser<FHIFAENBOCN> MMNJJHHIGGP = new MessageParser<FHIFAENBOCN>(() => new FHIFAENBOCN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NCKPANIHKDI = 1;

	private static readonly MapField<uint, JDENBPILABA>.Codec COIAJCGEAOB = new MapField<uint, JDENBPILABA>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, JDENBPILABA.IDHIIDONIOL), 10u);

	private readonly MapField<uint, JDENBPILABA> LCJGLAOONNC = new MapField<uint, JDENBPILABA>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FHIFAENBOCN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(22);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, JDENBPILABA> LJBOEJAMFPH => LCJGLAOONNC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		LCJGLAOONNC.WriteTo(ref PIDKCNDGKEF, COIAJCGEAOB);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FHIFAENBOCN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FHIFAENBOCN Clone()
	{
		return new FHIFAENBOCN(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FHIFAENBOCN FAGMGGJEEDO)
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
	public FHIFAENBOCN()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
		num ^= LJBOEJAMFPH.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FHIFAENBOCN(FHIFAENBOCN FAGMGGJEEDO)
		: this()
	{
		LCJGLAOONNC = FAGMGGJEEDO.LCJGLAOONNC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FHIFAENBOCN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LCJGLAOONNC.Add(FAGMGGJEEDO.LCJGLAOONNC);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
