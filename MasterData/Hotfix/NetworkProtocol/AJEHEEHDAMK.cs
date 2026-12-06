using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class AJEHEEHDAMK : IMessage<AJEHEEHDAMK>, IMessage, IEquatable<AJEHEEHDAMK>, IDeepCloneable<AJEHEEHDAMK>, IBufferMessage
{
	private static readonly MessageParser<AJEHEEHDAMK> MMNJJHHIGGP = new MessageParser<AJEHEEHDAMK>(() => new AJEHEEHDAMK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LGGHMEGCALN = 1;

	private uint MJLALMLBKDN;

	public const int HHCEJBMCGII = 2;

	private EBEFEFHDHAB CNENAJGKAFI;

	public const int FKPNOFMHHJL = 3;

	private static readonly MapField<uint, uint>.Codec DCADGMNONNN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 26u);

	private readonly MapField<uint, uint> EBEPMCGFAAC = new MapField<uint, uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<AJEHEEHDAMK> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PvpReflection.Descriptor.MessageTypes.get_Item(30);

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> KKBOEEKNCBC => EBEPMCGFAAC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OBABGIKACIM != 0)
		{
			num ^= OBABGIKACIM.GetHashCode();
		}
		if (CNENAJGKAFI != null)
		{
			num ^= FCHJBJPJHMK.GetHashCode();
		}
		num ^= KKBOEEKNCBC.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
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
		if (CNENAJGKAFI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FCHJBJPJHMK);
		}
		num += EBEPMCGFAAC.CalculateSize(DCADGMNONNN);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AJEHEEHDAMK(AJEHEEHDAMK FAGMGGJEEDO)
		: this()
	{
		MJLALMLBKDN = FAGMGGJEEDO.MJLALMLBKDN;
		CNENAJGKAFI = ((FAGMGGJEEDO.CNENAJGKAFI != null) ? FAGMGGJEEDO.CNENAJGKAFI.Clone() : null);
		EBEPMCGFAAC = FAGMGGJEEDO.EBEPMCGFAAC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OBABGIKACIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OBABGIKACIM);
		}
		if (CNENAJGKAFI != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(FCHJBJPJHMK);
		}
		EBEPMCGFAAC.WriteTo(ref PIDKCNDGKEF, DCADGMNONNN);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(AJEHEEHDAMK FAGMGGJEEDO)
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
		if (!object.Equals(FCHJBJPJHMK, FAGMGGJEEDO.FCHJBJPJHMK))
		{
			return false;
		}
		if (!KKBOEEKNCBC.Equals(FAGMGGJEEDO.KKBOEEKNCBC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public AJEHEEHDAMK Clone()
	{
		return new AJEHEEHDAMK(this);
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
				OBABGIKACIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				if (CNENAJGKAFI == null)
				{
					FCHJBJPJHMK = new EBEFEFHDHAB();
				}
				NJLELAOLJLP.ReadMessage(FCHJBJPJHMK);
				break;
			case 26u:
				EBEPMCGFAAC.AddEntriesFrom(ref NJLELAOLJLP, DCADGMNONNN);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AJEHEEHDAMK()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AJEHEEHDAMK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OBABGIKACIM != 0)
		{
			OBABGIKACIM = FAGMGGJEEDO.OBABGIKACIM;
		}
		if (FAGMGGJEEDO.CNENAJGKAFI != null)
		{
			if (CNENAJGKAFI == null)
			{
				FCHJBJPJHMK = new EBEFEFHDHAB();
			}
			FCHJBJPJHMK.MergeFrom(FAGMGGJEEDO.FCHJBJPJHMK);
		}
		EBEPMCGFAAC.Add(FAGMGGJEEDO.EBEPMCGFAAC);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as AJEHEEHDAMK);
	}
}
