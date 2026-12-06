using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KFBHDPPAPPF : IMessage<KFBHDPPAPPF>, IMessage, IEquatable<KFBHDPPAPPF>, IDeepCloneable<KFBHDPPAPPF>, IBufferMessage
{
	private static readonly MessageParser<KFBHDPPAPPF> MMNJJHHIGGP = new MessageParser<KFBHDPPAPPF>(() => new KFBHDPPAPPF());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int DAIHCMFKFIO = 2;

	private uint EIANHKOHGHH;

	public const int DOBONPOHPKE = 3;

	private long OLGEKMIJDJJ;

	public const int HPGEMLICBKA = 4;

	private long PHFOHHDLABG;

	public const int OKMLHDAHKMB = 5;

	private static readonly MapField<uint, uint>.Codec JEHNMJICHEL = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 42u);

	private readonly MapField<uint, uint> NGCHFKAFNBN = new MapField<uint, uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<KFBHDPPAPPF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneSystemReflection.Descriptor.MessageTypes.get_Item(5);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OMPKIALFHKL
	{
		get
		{
			return PPEKMLDDNND;
		}
		set
		{
			PPEKMLDDNND = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint NAKPBDEJJHN
	{
		get
		{
			return EIANHKOHGHH;
		}
		set
		{
			EIANHKOHGHH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long OLFFCCHBKAN
	{
		get
		{
			return OLGEKMIJDJJ;
		}
		set
		{
			OLGEKMIJDJJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public long IAPGEFJKMMO
	{
		get
		{
			return PHFOHHDLABG;
		}
		set
		{
			PHFOHHDLABG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> CDLGLPAMBLK => NGCHFKAFNBN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KFBHDPPAPPF);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KFBHDPPAPPF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			if (FAGMGGJEEDO.NAKPBDEJJHN != 0)
			{
				NAKPBDEJJHN = FAGMGGJEEDO.NAKPBDEJJHN;
			}
			if (FAGMGGJEEDO.OLFFCCHBKAN != 0L)
			{
				OLFFCCHBKAN = FAGMGGJEEDO.OLFFCCHBKAN;
			}
			if (FAGMGGJEEDO.IAPGEFJKMMO != 0L)
			{
				IAPGEFJKMMO = FAGMGGJEEDO.IAPGEFJKMMO;
			}
			NGCHFKAFNBN.Add(FAGMGGJEEDO.NGCHFKAFNBN);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KFBHDPPAPPF Clone()
	{
		return new KFBHDPPAPPF(this);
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				NAKPBDEJJHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				OLFFCCHBKAN = NJLELAOLJLP.ReadInt64();
				break;
			case 32u:
				IAPGEFJKMMO = NJLELAOLJLP.ReadInt64();
				break;
			case 42u:
				NGCHFKAFNBN.AddEntriesFrom(ref NJLELAOLJLP, JEHNMJICHEL);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KFBHDPPAPPF(KFBHDPPAPPF FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		EIANHKOHGHH = FAGMGGJEEDO.EIANHKOHGHH;
		OLGEKMIJDJJ = FAGMGGJEEDO.OLGEKMIJDJJ;
		PHFOHHDLABG = FAGMGGJEEDO.PHFOHHDLABG;
		NGCHFKAFNBN = FAGMGGJEEDO.NGCHFKAFNBN.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OMPKIALFHKL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
		}
		if (NAKPBDEJJHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(NAKPBDEJJHN);
		}
		if (OLFFCCHBKAN != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteInt64(OLFFCCHBKAN);
		}
		if (IAPGEFJKMMO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteInt64(IAPGEFJKMMO);
		}
		NGCHFKAFNBN.WriteTo(ref PIDKCNDGKEF, JEHNMJICHEL);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(KFBHDPPAPPF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
		{
			return false;
		}
		if (NAKPBDEJJHN != FAGMGGJEEDO.NAKPBDEJJHN)
		{
			return false;
		}
		if (OLFFCCHBKAN != FAGMGGJEEDO.OLFFCCHBKAN)
		{
			return false;
		}
		if (IAPGEFJKMMO != FAGMGGJEEDO.IAPGEFJKMMO)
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
	public KFBHDPPAPPF()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OMPKIALFHKL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
		}
		if (NAKPBDEJJHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(NAKPBDEJJHN);
		}
		if (OLFFCCHBKAN != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(OLFFCCHBKAN);
		}
		if (IAPGEFJKMMO != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(IAPGEFJKMMO);
		}
		num += NGCHFKAFNBN.CalculateSize(JEHNMJICHEL);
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
		if (OMPKIALFHKL != 0)
		{
			num ^= OMPKIALFHKL.GetHashCode();
		}
		if (NAKPBDEJJHN != 0)
		{
			num ^= NAKPBDEJJHN.GetHashCode();
		}
		if (OLFFCCHBKAN != 0L)
		{
			num ^= OLFFCCHBKAN.GetHashCode();
		}
		if (IAPGEFJKMMO != 0L)
		{
			num ^= IAPGEFJKMMO.GetHashCode();
		}
		num ^= CDLGLPAMBLK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
