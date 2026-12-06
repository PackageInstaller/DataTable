using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IKNNCJCEMKE : IMessage<IKNNCJCEMKE>, IMessage, IEquatable<IKNNCJCEMKE>, IDeepCloneable<IKNNCJCEMKE>, IBufferMessage
{
	private static readonly MessageParser<IKNNCJCEMKE> MMNJJHHIGGP = new MessageParser<IKNNCJCEMKE>(() => new IKNNCJCEMKE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KJNLEEGBJLM = 3;

	private uint LMNEAMGKFPJ;

	public const int CBEGCCGOLPF = 1;

	private uint GNHEPEEAGIA;

	public const int GEONDMGMIOK = 2;

	private static readonly FieldCodec<HJLJFPGFOCL> DHLLLMJIMMF = FieldCodec.ForMessage(18u, HJLJFPGFOCL.IDHIIDONIOL);

	private readonly RepeatedField<HJLJFPGFOCL> LCAGEDJBDMO = new RepeatedField<HJLJFPGFOCL>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<IKNNCJCEMKE> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint AIDKDOPDFBH
	{
		get
		{
			return LMNEAMGKFPJ;
		}
		set
		{
			LMNEAMGKFPJ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PCPHINAHBFJ
	{
		get
		{
			return GNHEPEEAGIA;
		}
		set
		{
			GNHEPEEAGIA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<HJLJFPGFOCL> NBGJBKAKGMN => LCAGEDJBDMO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IKNNCJCEMKE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (AIDKDOPDFBH != FAGMGGJEEDO.AIDKDOPDFBH)
		{
			return false;
		}
		if (PCPHINAHBFJ != FAGMGGJEEDO.PCPHINAHBFJ)
		{
			return false;
		}
		if (!LCAGEDJBDMO.Equals(FAGMGGJEEDO.LCAGEDJBDMO))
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
		if (AIDKDOPDFBH != 0)
		{
			num ^= AIDKDOPDFBH.GetHashCode();
		}
		if (PCPHINAHBFJ != 0)
		{
			num ^= PCPHINAHBFJ.GetHashCode();
		}
		num ^= LCAGEDJBDMO.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PCPHINAHBFJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(PCPHINAHBFJ);
		}
		LCAGEDJBDMO.WriteTo(ref PIDKCNDGKEF, DHLLLMJIMMF);
		if (AIDKDOPDFBH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(AIDKDOPDFBH);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IKNNCJCEMKE()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(IKNNCJCEMKE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.AIDKDOPDFBH != 0)
			{
				AIDKDOPDFBH = FAGMGGJEEDO.AIDKDOPDFBH;
			}
			if (FAGMGGJEEDO.PCPHINAHBFJ != 0)
			{
				PCPHINAHBFJ = FAGMGGJEEDO.PCPHINAHBFJ;
			}
			LCAGEDJBDMO.Add(FAGMGGJEEDO.LCAGEDJBDMO);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (AIDKDOPDFBH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(AIDKDOPDFBH);
		}
		if (PCPHINAHBFJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PCPHINAHBFJ);
		}
		num += LCAGEDJBDMO.CalculateSize(DHLLLMJIMMF);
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
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IKNNCJCEMKE Clone()
	{
		return new IKNNCJCEMKE(this);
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
				PCPHINAHBFJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				LCAGEDJBDMO.AddEntriesFrom(ref NJLELAOLJLP, DHLLLMJIMMF);
				break;
			case 24u:
				AIDKDOPDFBH = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IKNNCJCEMKE);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IKNNCJCEMKE(IKNNCJCEMKE FAGMGGJEEDO)
		: this()
	{
		LMNEAMGKFPJ = FAGMGGJEEDO.LMNEAMGKFPJ;
		GNHEPEEAGIA = FAGMGGJEEDO.GNHEPEEAGIA;
		LCAGEDJBDMO = FAGMGGJEEDO.LCAGEDJBDMO.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
