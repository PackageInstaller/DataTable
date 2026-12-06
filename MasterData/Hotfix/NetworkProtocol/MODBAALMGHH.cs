using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MODBAALMGHH : IMessage<MODBAALMGHH>, IMessage, IEquatable<MODBAALMGHH>, IDeepCloneable<MODBAALMGHH>, IBufferMessage
{
	private static readonly MessageParser<MODBAALMGHH> MMNJJHHIGGP = new MessageParser<MODBAALMGHH>(() => new MODBAALMGHH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LGGHMEGCALN = 1;

	private uint MJLALMLBKDN;

	public const int EEIBCFJKIFN = 2;

	private static readonly FieldCodec<uint> GHHEGMNHIHB = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> PEFCILIEBHM = new RepeatedField<uint>();

	public const int HHCEJBMCGII = 3;

	private EBEFEFHDHAB CNENAJGKAFI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MODBAALMGHH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(29);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OBABGIKACIM
	{
		get
		{
			return MJLALMLBKDN;
		}
		set
		{
			MJLALMLBKDN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> LNOCPGDDNMC => PEFCILIEBHM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EBEFEFHDHAB FCHJBJPJHMK
	{
		get
		{
			return CNENAJGKAFI;
		}
		set
		{
			CNENAJGKAFI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		num ^= PEFCILIEBHM.GetHashCode();
		if (CNENAJGKAFI != null)
		{
			num ^= FCHJBJPJHMK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(MODBAALMGHH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OBABGIKACIM != 0)
		{
			OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
		}
		PEFCILIEBHM.Add(FAGMGGJEEDO.PEFCILIEBHM);
		if (FAGMGGJEEDO.CNENAJGKAFI != null)
		{
			if (CNENAJGKAFI == null)
			{
				FCHJBJPJHMK = new EBEFEFHDHAB();
			}
			FCHJBJPJHMK.MergeFrom(FAGMGGJEEDO.FCHJBJPJHMK);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MODBAALMGHH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OBABGIKACIM != FAGMGGJEEDO.OBABGIKACIM)
		{
			return false;
		}
		if (!PEFCILIEBHM.Equals(FAGMGGJEEDO.PEFCILIEBHM))
		{
			return false;
		}
		if (!object.Equals(FCHJBJPJHMK, FAGMGGJEEDO.FCHJBJPJHMK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MODBAALMGHH(MODBAALMGHH FAGMGGJEEDO)
		: this()
	{
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		PEFCILIEBHM = FAGMGGJEEDO.PEFCILIEBHM.Clone();
		CNENAJGKAFI = ((FAGMGGJEEDO.CNENAJGKAFI != null) ? FAGMGGJEEDO.CNENAJGKAFI.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MODBAALMGHH()
	{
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
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				PEFCILIEBHM.AddEntriesFrom(ref NJLELAOLJLP, GHHEGMNHIHB);
				break;
			case 26u:
				if (CNENAJGKAFI == null)
				{
					FCHJBJPJHMK = new EBEFEFHDHAB();
				}
				NJLELAOLJLP.ReadMessage(FCHJBJPJHMK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OBABGIKACIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OBABGIKACIM);
		}
		num += PEFCILIEBHM.CalculateSize(GHHEGMNHIHB);
		if (CNENAJGKAFI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FCHJBJPJHMK);
		}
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
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		PEFCILIEBHM.WriteTo(ref PIDKCNDGKEF, GHHEGMNHIHB);
		if (CNENAJGKAFI != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(FCHJBJPJHMK);
		}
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MODBAALMGHH);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MODBAALMGHH Clone()
	{
		return new MODBAALMGHH(this);
	}
}
