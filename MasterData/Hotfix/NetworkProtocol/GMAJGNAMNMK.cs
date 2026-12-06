using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class GMAJGNAMNMK : IMessage<GMAJGNAMNMK>, IMessage, IEquatable<GMAJGNAMNMK>, IDeepCloneable<GMAJGNAMNMK>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<GMAJGNAMNMK> MMNJJHHIGGP = new MessageParser<GMAJGNAMNMK>(() => new GMAJGNAMNMK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JKNGKMLHHJC = 1;

	private static readonly FieldCodec<MKHECBNKFHP> NCAKCEDPMDG = FieldCodec.ForMessage(10u, MKHECBNKFHP.IDHIIDONIOL);

	private readonly RepeatedField<MKHECBNKFHP> IEHIGGJDGAB = new RepeatedField<MKHECBNKFHP>();

	public const int MOJMODMPPFH = 2;

	private GHHBCGMLIEG.AGAFOIKBOLA.MLLDMFCHKFB CKPCIEKGHCE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GMAJGNAMNMK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(124);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<MKHECBNKFHP> GJPPMAPDKKF => IEHIGGJDGAB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GHHBCGMLIEG.AGAFOIKBOLA.MLLDMFCHKFB NJGEIMDBCCB
	{
		get
		{
			return CKPCIEKGHCE;
		}
		set
		{
			CKPCIEKGHCE = value;
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 20024u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GMAJGNAMNMK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GMAJGNAMNMK Clone()
	{
		return new GMAJGNAMNMK(this);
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
			case 10u:
				IEHIGGJDGAB.AddEntriesFrom(ref NJLELAOLJLP, NCAKCEDPMDG);
				break;
			case 16u:
				NJGEIMDBCCB = (GHHBCGMLIEG.AGAFOIKBOLA.MLLDMFCHKFB)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += IEHIGGJDGAB.CalculateSize(NCAKCEDPMDG);
		if (NJGEIMDBCCB != GHHBCGMLIEG.AGAFOIKBOLA.MLLDMFCHKFB.Success)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NJGEIMDBCCB);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		IEHIGGJDGAB.WriteTo(ref PIDKCNDGKEF, NCAKCEDPMDG);
		if (NJGEIMDBCCB != GHHBCGMLIEG.AGAFOIKBOLA.MLLDMFCHKFB.Success)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteEnum((int)NJGEIMDBCCB);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GMAJGNAMNMK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!IEHIGGJDGAB.Equals(FAGMGGJEEDO.IEHIGGJDGAB))
		{
			return false;
		}
		if (NJGEIMDBCCB != FAGMGGJEEDO.NJGEIMDBCCB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GMAJGNAMNMK()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GMAJGNAMNMK(GMAJGNAMNMK FAGMGGJEEDO)
		: this()
	{
		IEHIGGJDGAB = FAGMGGJEEDO.IEHIGGJDGAB.Clone();
		CKPCIEKGHCE = FAGMGGJEEDO.CKPCIEKGHCE;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GMAJGNAMNMK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			IEHIGGJDGAB.Add(FAGMGGJEEDO.IEHIGGJDGAB);
			if (FAGMGGJEEDO.NJGEIMDBCCB != GHHBCGMLIEG.AGAFOIKBOLA.MLLDMFCHKFB.Success)
			{
				NJGEIMDBCCB = FAGMGGJEEDO.NJGEIMDBCCB;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= IEHIGGJDGAB.GetHashCode();
		if (NJGEIMDBCCB != GHHBCGMLIEG.AGAFOIKBOLA.MLLDMFCHKFB.Success)
		{
			num ^= NJGEIMDBCCB.GetHashCode();
		}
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
}
