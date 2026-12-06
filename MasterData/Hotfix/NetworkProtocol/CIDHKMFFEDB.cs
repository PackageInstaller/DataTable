using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class CIDHKMFFEDB : IMessage<CIDHKMFFEDB>, IMessage, IEquatable<CIDHKMFFEDB>, IDeepCloneable<CIDHKMFFEDB>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<CIDHKMFFEDB> MMNJJHHIGGP = new MessageParser<CIDHKMFFEDB>(() => new CIDHKMFFEDB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DIFAOCINHAP = 1;

	private static readonly MapField<uint, NKGEDELEBBD>.Codec JONOFCOGFGM = new MapField<uint, NKGEDELEBBD>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, NKGEDELEBBD.IDHIIDONIOL), 10u);

	private readonly MapField<uint, NKGEDELEBBD> HOJPFOHILMI = new MapField<uint, NKGEDELEBBD>();

	public const int ADIDDACGPHG = 2;

	private static readonly FieldCodec<HNAEFOMEKBH> CJDJFDFINLI = FieldCodec.ForMessage(18u, HNAEFOMEKBH.IDHIIDONIOL);

	private readonly RepeatedField<HNAEFOMEKBH> GDIPANMDHCC = new RepeatedField<HNAEFOMEKBH>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CIDHKMFFEDB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DungeonReflection.Descriptor.MessageTypes.get_Item(1);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, NKGEDELEBBD> LPIKAFGEDFC => HOJPFOHILMI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Obsolete]
	public RepeatedField<HNAEFOMEKBH> GHCPGJGFOGN => GDIPANMDHCC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= LPIKAFGEDFC.GetHashCode();
		num ^= GDIPANMDHCC.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CIDHKMFFEDB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += HOJPFOHILMI.CalculateSize(JONOFCOGFGM);
		num += GDIPANMDHCC.CalculateSize(CJDJFDFINLI);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CIDHKMFFEDB Clone()
	{
		return new CIDHKMFFEDB(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CIDHKMFFEDB()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CIDHKMFFEDB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LPIKAFGEDFC.Equals(FAGMGGJEEDO.LPIKAFGEDFC))
		{
			return false;
		}
		if (!GDIPANMDHCC.Equals(FAGMGGJEEDO.GDIPANMDHCC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		HOJPFOHILMI.WriteTo(ref PIDKCNDGKEF, JONOFCOGFGM);
		GDIPANMDHCC.WriteTo(ref PIDKCNDGKEF, CJDJFDFINLI);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CIDHKMFFEDB(CIDHKMFFEDB FAGMGGJEEDO)
		: this()
	{
		HOJPFOHILMI = FAGMGGJEEDO.HOJPFOHILMI.Clone();
		GDIPANMDHCC = FAGMGGJEEDO.GDIPANMDHCC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 22201u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CIDHKMFFEDB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			HOJPFOHILMI.Add(FAGMGGJEEDO.HOJPFOHILMI);
			GDIPANMDHCC.Add(FAGMGGJEEDO.GDIPANMDHCC);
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
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 10u:
				HOJPFOHILMI.AddEntriesFrom(ref NJLELAOLJLP, JONOFCOGFGM);
				break;
			case 18u:
				GDIPANMDHCC.AddEntriesFrom(ref NJLELAOLJLP, CJDJFDFINLI);
				break;
			}
		}
	}
}
