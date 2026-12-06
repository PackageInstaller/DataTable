using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class KPKPBBCGINL : IMessage<KPKPBBCGINL>, IMessage, IEquatable<KPKPBBCGINL>, IDeepCloneable<KPKPBBCGINL>, IBufferMessage
{
	private static readonly MessageParser<KPKPBBCGINL> MMNJJHHIGGP = new MessageParser<KPKPBBCGINL>(() => new KPKPBBCGINL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PDCKALFOFBB = 1;

	private static readonly MapField<uint, bool>.Codec EFCPKPDKOFN = new MapField<uint, bool>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBool(16u, defaultValue: false), 10u);

	private readonly MapField<uint, bool> BKKMLHOEOIJ = new MapField<uint, bool>();

	public const int EPFLCIGMHCI = 2;

	private static readonly MapField<uint, uint>.Codec LJJOMGKHNJI = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> FNLCPFINDFP = new MapField<uint, uint>();

	public const int HJBHFBOMFNI = 3;

	private static readonly FieldCodec<uint> KFJNFONAPLM = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> JENAPFMPPPP = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KPKPBBCGINL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SimCombatReflection.Descriptor.MessageTypes.get_Item(19);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, bool> AFMEPJCNMBN => BKKMLHOEOIJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> KCHOIAEHLHO => FNLCPFINDFP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> OOGENGEINNM => JENAPFMPPPP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		BKKMLHOEOIJ.WriteTo(ref PIDKCNDGKEF, EFCPKPDKOFN);
		FNLCPFINDFP.WriteTo(ref PIDKCNDGKEF, LJJOMGKHNJI);
		JENAPFMPPPP.WriteTo(ref PIDKCNDGKEF, KFJNFONAPLM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KPKPBBCGINL Clone()
	{
		return new KPKPBBCGINL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KPKPBBCGINL(KPKPBBCGINL FAGMGGJEEDO)
		: this()
	{
		BKKMLHOEOIJ = FAGMGGJEEDO.BKKMLHOEOIJ.Clone();
		FNLCPFINDFP = FAGMGGJEEDO.FNLCPFINDFP.Clone();
		JENAPFMPPPP = FAGMGGJEEDO.JENAPFMPPPP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KPKPBBCGINL()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KPKPBBCGINL);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KPKPBBCGINL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			BKKMLHOEOIJ.Add(FAGMGGJEEDO.BKKMLHOEOIJ);
			FNLCPFINDFP.Add(FAGMGGJEEDO.FNLCPFINDFP);
			JENAPFMPPPP.Add(FAGMGGJEEDO.JENAPFMPPPP);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= AFMEPJCNMBN.GetHashCode();
		num ^= KCHOIAEHLHO.GetHashCode();
		num ^= JENAPFMPPPP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(KPKPBBCGINL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!AFMEPJCNMBN.Equals(FAGMGGJEEDO.AFMEPJCNMBN))
		{
			return false;
		}
		if (!KCHOIAEHLHO.Equals(FAGMGGJEEDO.KCHOIAEHLHO))
		{
			return false;
		}
		if (!JENAPFMPPPP.Equals(FAGMGGJEEDO.JENAPFMPPPP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				BKKMLHOEOIJ.AddEntriesFrom(ref NJLELAOLJLP, EFCPKPDKOFN);
				break;
			case 18u:
				FNLCPFINDFP.AddEntriesFrom(ref NJLELAOLJLP, LJJOMGKHNJI);
				break;
			case 24u:
			case 26u:
				JENAPFMPPPP.AddEntriesFrom(ref NJLELAOLJLP, KFJNFONAPLM);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += BKKMLHOEOIJ.CalculateSize(EFCPKPDKOFN);
		num += FNLCPFINDFP.CalculateSize(LJJOMGKHNJI);
		num += JENAPFMPPPP.CalculateSize(KFJNFONAPLM);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
