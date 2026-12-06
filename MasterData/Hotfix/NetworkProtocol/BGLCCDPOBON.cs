using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class BGLCCDPOBON : IMessage<BGLCCDPOBON>, IMessage, IEquatable<BGLCCDPOBON>, IDeepCloneable<BGLCCDPOBON>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<BGLCCDPOBON> MMNJJHHIGGP = new MessageParser<BGLCCDPOBON>(() => new BGLCCDPOBON());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KFJHCKNIHOK = 1;

	private static readonly MapField<uint, uint>.Codec CEADEBMNANE = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

	private readonly MapField<uint, uint> KGIGPABCNIL = new MapField<uint, uint>();

	public const int FBBPAMJBJIK = 2;

	private static readonly MapField<uint, uint>.Codec ODCOOJJPKAP = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

	private readonly MapField<uint, uint> GKEKCKNFGMG = new MapField<uint, uint>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BGLCCDPOBON> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => PracticeBossReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> NNNILBJNMKB => KGIGPABCNIL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> PAJOGBPAADF => GKEKCKNFGMG;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BGLCCDPOBON()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(BGLCCDPOBON FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!NNNILBJNMKB.Equals(FAGMGGJEEDO.NNNILBJNMKB))
		{
			return false;
		}
		if (!PAJOGBPAADF.Equals(FAGMGGJEEDO.PAJOGBPAADF))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= NNNILBJNMKB.GetHashCode();
		num ^= PAJOGBPAADF.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BGLCCDPOBON(BGLCCDPOBON FAGMGGJEEDO)
		: this()
	{
		KGIGPABCNIL = FAGMGGJEEDO.KGIGPABCNIL.Clone();
		GKEKCKNFGMG = FAGMGGJEEDO.GKEKCKNFGMG.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BGLCCDPOBON FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			KGIGPABCNIL.Add(FAGMGGJEEDO.KGIGPABCNIL);
			GKEKCKNFGMG.Add(FAGMGGJEEDO.GKEKCKNFGMG);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BGLCCDPOBON);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BGLCCDPOBON Clone()
	{
		return new BGLCCDPOBON(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 23305u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		KGIGPABCNIL.WriteTo(ref PIDKCNDGKEF, CEADEBMNANE);
		GKEKCKNFGMG.WriteTo(ref PIDKCNDGKEF, ODCOOJJPKAP);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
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
			case 10u:
				KGIGPABCNIL.AddEntriesFrom(ref NJLELAOLJLP, CEADEBMNANE);
				break;
			case 18u:
				GKEKCKNFGMG.AddEntriesFrom(ref NJLELAOLJLP, ODCOOJJPKAP);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += KGIGPABCNIL.CalculateSize(CEADEBMNANE);
		num += GKEKCKNFGMG.CalculateSize(ODCOOJJPKAP);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
}
