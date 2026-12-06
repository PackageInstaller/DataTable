using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GFGHHIANIGG : IMessage<GFGHHIANIGG>, IMessage, IEquatable<GFGHHIANIGG>, IDeepCloneable<GFGHHIANIGG>, IBufferMessage
{
	private static readonly MessageParser<GFGHHIANIGG> MMNJJHHIGGP = new MessageParser<GFGHHIANIGG>(() => new GFGHHIANIGG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int BAMMLPEEBMM = 1;

	private static readonly MapField<ulong, MNMMEGENCKD>.Codec MAAAMEECOJD = new MapField<ulong, MNMMEGENCKD>.Codec(FieldCodec.ForUInt64(8u, 0uL), FieldCodec.ForMessage(18u, MNMMEGENCKD.IDHIIDONIOL), 10u);

	private readonly MapField<ulong, MNMMEGENCKD> IPGBDGGIDJP = new MapField<ulong, MNMMEGENCKD>();

	public const int OKMLHDAHKMB = 2;

	private static readonly MapField<uint, bool>.Codec JEHNMJICHEL = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 18u);

	private readonly MapField<uint, bool> NGCHFKAFNBN = new MapField<uint, bool>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<GFGHHIANIGG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneSystemReflection.Descriptor.MessageTypes.get_Item(34);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<ulong, MNMMEGENCKD> JHMIBOOBGDB => IPGBDGGIDJP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> CDLGLPAMBLK => NGCHFKAFNBN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GFGHHIANIGG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += IPGBDGGIDJP.CalculateSize(MAAAMEECOJD);
		num += NGCHFKAFNBN.CalculateSize(JEHNMJICHEL);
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
		IPGBDGGIDJP.WriteTo(ref PIDKCNDGKEF, MAAAMEECOJD);
		NGCHFKAFNBN.WriteTo(ref PIDKCNDGKEF, JEHNMJICHEL);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GFGHHIANIGG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			IPGBDGGIDJP.Add(FAGMGGJEEDO.IPGBDGGIDJP);
			NGCHFKAFNBN.Add(FAGMGGJEEDO.NGCHFKAFNBN);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GFGHHIANIGG);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= JHMIBOOBGDB.GetHashCode();
		num ^= CDLGLPAMBLK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GFGHHIANIGG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!JHMIBOOBGDB.Equals(FAGMGGJEEDO.JHMIBOOBGDB))
		{
			return false;
		}
		if (!CDLGLPAMBLK.Equals(FAGMGGJEEDO.CDLGLPAMBLK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GFGHHIANIGG(GFGHHIANIGG FAGMGGJEEDO)
		: this()
	{
		IPGBDGGIDJP = FAGMGGJEEDO.IPGBDGGIDJP.Clone();
		NGCHFKAFNBN = FAGMGGJEEDO.NGCHFKAFNBN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				IPGBDGGIDJP.AddEntriesFrom(ref NJLELAOLJLP, MAAAMEECOJD);
				break;
			case 18u:
				NGCHFKAFNBN.AddEntriesFrom(ref NJLELAOLJLP, JEHNMJICHEL);
				break;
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GFGHHIANIGG Clone()
	{
		return new GFGHHIANIGG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
