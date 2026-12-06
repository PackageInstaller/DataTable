using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FJMFBIAHIAA : IMessage<FJMFBIAHIAA>, IMessage, IEquatable<FJMFBIAHIAA>, IDeepCloneable<FJMFBIAHIAA>, IBufferMessage
{
	private static readonly MessageParser<FJMFBIAHIAA> MMNJJHHIGGP = new MessageParser<FJMFBIAHIAA>(() => new FJMFBIAHIAA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int IJEHBCABCIH = 1;

	private static readonly FieldCodec<uint> HIJIGAFBPAA = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> CCELNBDLOCC = new RepeatedField<uint>();

	public const int DPLJNNLDFPE = 2;

	private uint MHHCIDFNKEA;

	public const int FJPAHNKCEKM = 3;

	private uint LNIPIJOHDJB;

	public const int POOKPONFOHE = 4;

	private uint LIBNDAHLCFD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FJMFBIAHIAA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovStageReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> FLIDBOPDCLF => CCELNBDLOCC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OAHPPJHDPHK
	{
		get
		{
			return MHHCIDFNKEA;
		}
		set
		{
			MHHCIDFNKEA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KMBNHIOOGNH
	{
		get
		{
			return LNIPIJOHDJB;
		}
		set
		{
			LNIPIJOHDJB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HGACCPNPPFC
	{
		get
		{
			return LIBNDAHLCFD;
		}
		set
		{
			LIBNDAHLCFD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FJMFBIAHIAA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CCELNBDLOCC.GetHashCode();
		if (OAHPPJHDPHK != 0)
		{
			num ^= OAHPPJHDPHK.GetHashCode();
		}
		if (KMBNHIOOGNH != 0)
		{
			num ^= KMBNHIOOGNH.GetHashCode();
		}
		if (HGACCPNPPFC != 0)
		{
			num ^= HGACCPNPPFC.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FJMFBIAHIAA(FJMFBIAHIAA FAGMGGJEEDO)
		: this()
	{
		CCELNBDLOCC = FAGMGGJEEDO.CCELNBDLOCC.Clone();
		MHHCIDFNKEA = FAGMGGJEEDO.MHHCIDFNKEA;
		LNIPIJOHDJB = FAGMGGJEEDO.LNIPIJOHDJB;
		LIBNDAHLCFD = FAGMGGJEEDO.LIBNDAHLCFD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += CCELNBDLOCC.CalculateSize(HIJIGAFBPAA);
		if (OAHPPJHDPHK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OAHPPJHDPHK);
		}
		if (KMBNHIOOGNH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KMBNHIOOGNH);
		}
		if (HGACCPNPPFC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HGACCPNPPFC);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
			case 10u:
				CCELNBDLOCC.AddEntriesFrom(ref NJLELAOLJLP, HIJIGAFBPAA);
				break;
			case 16u:
				OAHPPJHDPHK = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				KMBNHIOOGNH = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				HGACCPNPPFC = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FJMFBIAHIAA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			CCELNBDLOCC.Add(FAGMGGJEEDO.CCELNBDLOCC);
			if (FAGMGGJEEDO.OAHPPJHDPHK != 0)
			{
				OAHPPJHDPHK = FAGMGGJEEDO.OAHPPJHDPHK;
			}
			if (FAGMGGJEEDO.KMBNHIOOGNH != 0)
			{
				KMBNHIOOGNH = FAGMGGJEEDO.KMBNHIOOGNH;
			}
			if (FAGMGGJEEDO.HGACCPNPPFC != 0)
			{
				HGACCPNPPFC = FAGMGGJEEDO.HGACCPNPPFC;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CCELNBDLOCC.WriteTo(ref PIDKCNDGKEF, HIJIGAFBPAA);
		if (OAHPPJHDPHK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(OAHPPJHDPHK);
		}
		if (KMBNHIOOGNH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(KMBNHIOOGNH);
		}
		if (HGACCPNPPFC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(HGACCPNPPFC);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(FJMFBIAHIAA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!CCELNBDLOCC.Equals(FAGMGGJEEDO.CCELNBDLOCC))
		{
			return false;
		}
		if (OAHPPJHDPHK != FAGMGGJEEDO.OAHPPJHDPHK)
		{
			return false;
		}
		if (KMBNHIOOGNH != FAGMGGJEEDO.KMBNHIOOGNH)
		{
			return false;
		}
		if (HGACCPNPPFC != FAGMGGJEEDO.HGACCPNPPFC)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FJMFBIAHIAA Clone()
	{
		return new FJMFBIAHIAA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FJMFBIAHIAA()
	{
	}
}
