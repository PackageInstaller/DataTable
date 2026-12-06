using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class DPBNLONMJDK : IMessage<DPBNLONMJDK>, IMessage, IEquatable<DPBNLONMJDK>, IDeepCloneable<DPBNLONMJDK>, IBufferMessage
{
	private static readonly MessageParser<DPBNLONMJDK> MMNJJHHIGGP = new MessageParser<DPBNLONMJDK>(() => new DPBNLONMJDK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LPDMKABEHLJ = 1;

	private uint PPEKMLDDNND;

	public const int HKDPNFBHDHM = 3;

	private static readonly FieldCodec<uint> CMCHEIIIDBN = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> FIAAHCODAFM = new RepeatedField<uint>();

	public const int JOGGFLHAMPA = 2;

	private static readonly FieldCodec<ulong> IMAJACHHPFC = FieldCodec.ForUInt64(18u);

	private readonly RepeatedField<ulong> AKNKIHGKDAE = new RepeatedField<ulong>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DPBNLONMJDK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GunReflection.Descriptor.MessageTypes.get_Item(31);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> OFAHKFLBKLL => FIAAHCODAFM;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<ulong> MFPHAANMIBB => AKNKIHGKDAE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DPBNLONMJDK);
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
		num ^= FIAAHCODAFM.GetHashCode();
		num ^= AKNKIHGKDAE.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
				OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				AKNKIHGKDAE.AddEntriesFrom(ref NJLELAOLJLP, IMAJACHHPFC);
				break;
			case 24u:
			case 26u:
				FIAAHCODAFM.AddEntriesFrom(ref NJLELAOLJLP, CMCHEIIIDBN);
				break;
			}
		}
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
		AKNKIHGKDAE.WriteTo(ref PIDKCNDGKEF, IMAJACHHPFC);
		FIAAHCODAFM.WriteTo(ref PIDKCNDGKEF, CMCHEIIIDBN);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DPBNLONMJDK FAGMGGJEEDO)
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
		if (!FIAAHCODAFM.Equals(FAGMGGJEEDO.FIAAHCODAFM))
		{
			return false;
		}
		if (!AKNKIHGKDAE.Equals(FAGMGGJEEDO.AKNKIHGKDAE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DPBNLONMJDK Clone()
	{
		return new DPBNLONMJDK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DPBNLONMJDK()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(DPBNLONMJDK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OMPKIALFHKL != 0)
			{
				OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
			}
			FIAAHCODAFM.Add(FAGMGGJEEDO.FIAAHCODAFM);
			AKNKIHGKDAE.Add(FAGMGGJEEDO.AKNKIHGKDAE);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DPBNLONMJDK(DPBNLONMJDK FAGMGGJEEDO)
		: this()
	{
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
		FIAAHCODAFM = FAGMGGJEEDO.FIAAHCODAFM.Clone();
		AKNKIHGKDAE = FAGMGGJEEDO.AKNKIHGKDAE.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		num += FIAAHCODAFM.CalculateSize(CMCHEIIIDBN);
		num += AKNKIHGKDAE.CalculateSize(IMAJACHHPFC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}
}
