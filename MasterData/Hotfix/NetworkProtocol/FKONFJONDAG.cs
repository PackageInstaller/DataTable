using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FKONFJONDAG : IMessage<FKONFJONDAG>, IMessage, IEquatable<FKONFJONDAG>, IDeepCloneable<FKONFJONDAG>, IBufferMessage
{
	private static readonly MessageParser<FKONFJONDAG> MMNJJHHIGGP = new MessageParser<FKONFJONDAG>(() => new FKONFJONDAG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HKOINCPLLJP = 1;

	private static readonly MapField<uint, CDNGBNKOLOJ>.Codec JPBCEMGPJBE = new MapField<uint, CDNGBNKOLOJ>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, CDNGBNKOLOJ.IDHIIDONIOL), 10u);

	private readonly MapField<uint, CDNGBNKOLOJ> DEMOLBPOKOP = new MapField<uint, CDNGBNKOLOJ>();

	public const int PNOBFNCAJLP = 2;

	private static readonly MapField<uint, uint>.Codec ACHNNBHNMEJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> DPOKGKCCIBO = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FKONFJONDAG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(15);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, CDNGBNKOLOJ> LGHHGAKGICG => DEMOLBPOKOP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> DLIPECKLEFK => DPOKGKCCIBO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FKONFJONDAG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FKONFJONDAG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += DEMOLBPOKOP.CalculateSize(JPBCEMGPJBE);
		num += DPOKGKCCIBO.CalculateSize(ACHNNBHNMEJ);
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
		DEMOLBPOKOP.WriteTo(ref PIDKCNDGKEF, JPBCEMGPJBE);
		DPOKGKCCIBO.WriteTo(ref PIDKCNDGKEF, ACHNNBHNMEJ);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FKONFJONDAG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LGHHGAKGICG.Equals(FAGMGGJEEDO.LGHHGAKGICG))
		{
			return false;
		}
		if (!DLIPECKLEFK.Equals(FAGMGGJEEDO.DLIPECKLEFK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(FKONFJONDAG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			DEMOLBPOKOP.Add(FAGMGGJEEDO.DEMOLBPOKOP);
			DPOKGKCCIBO.Add(FAGMGGJEEDO.DPOKGKCCIBO);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= LGHHGAKGICG.GetHashCode();
		num ^= DLIPECKLEFK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 10u:
				DEMOLBPOKOP.AddEntriesFrom(ref NJLELAOLJLP, JPBCEMGPJBE);
				break;
			case 18u:
				DPOKGKCCIBO.AddEntriesFrom(ref NJLELAOLJLP, ACHNNBHNMEJ);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FKONFJONDAG Clone()
	{
		return new FKONFJONDAG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FKONFJONDAG(FKONFJONDAG FAGMGGJEEDO)
		: this()
	{
		DEMOLBPOKOP = FAGMGGJEEDO.DEMOLBPOKOP.Clone();
		DPOKGKCCIBO = FAGMGGJEEDO.DPOKGKCCIBO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
