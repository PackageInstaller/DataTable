using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class NDIAHGNDNBE : IMessage<NDIAHGNDNBE>, IMessage, IEquatable<NDIAHGNDNBE>, IDeepCloneable<NDIAHGNDNBE>, IBufferMessage
{
	private static readonly MessageParser<NDIAHGNDNBE> MMNJJHHIGGP = new MessageParser<NDIAHGNDNBE>(() => new NDIAHGNDNBE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int JNPNMBGKFJN = 1;

	private uint DPBBGHBEMJK;

	public const int FIJMLINFOHO = 2;

	private static readonly FieldCodec<OBDLAEOIKNA> KNGGFBHFCJE = FieldCodec.ForMessage(18u, OBDLAEOIKNA.IDHIIDONIOL);

	private readonly RepeatedField<OBDLAEOIKNA> JAIJJGDDBJE = new RepeatedField<OBDLAEOIKNA>();

	public const int DLCADGNNFNI = 3;

	private OGJDNGBPBMA LFMFJDNKANB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NDIAHGNDNBE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ELACEEOADHM.AJBGJDMNCDO.MessageTypes.get_Item(24);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KHFGJJGDMFH
	{
		get
		{
			return DPBBGHBEMJK;
		}
		set
		{
			DPBBGHBEMJK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OBDLAEOIKNA> BCBNJCJBFKE => JAIJJGDDBJE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OGJDNGBPBMA BKFFJILPAON
	{
		get
		{
			return LFMFJDNKANB;
		}
		set
		{
			LFMFJDNKANB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NDIAHGNDNBE Clone()
	{
		return new NDIAHGNDNBE(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (KHFGJJGDMFH != 0)
		{
			num ^= KHFGJJGDMFH.GetHashCode();
		}
		num ^= JAIJJGDDBJE.GetHashCode();
		if (LFMFJDNKANB != null)
		{
			num ^= BKFFJILPAON.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
	public int CalculateSize()
	{
		int num = 0;
		if (KHFGJJGDMFH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KHFGJJGDMFH);
		}
		num += JAIJJGDDBJE.CalculateSize(KNGGFBHFCJE);
		if (LFMFJDNKANB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BKFFJILPAON);
		}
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
		if (KHFGJJGDMFH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KHFGJJGDMFH);
		}
		JAIJJGDDBJE.WriteTo(ref PIDKCNDGKEF, KNGGFBHFCJE);
		if (LFMFJDNKANB != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(BKFFJILPAON);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NDIAHGNDNBE()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NDIAHGNDNBE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.KHFGJJGDMFH != 0)
		{
			KHFGJJGDMFH = FAGMGGJEEDO.KHFGJJGDMFH;
		}
		JAIJJGDDBJE.Add(FAGMGGJEEDO.JAIJJGDDBJE);
		if (FAGMGGJEEDO.LFMFJDNKANB != null)
		{
			if (LFMFJDNKANB == null)
			{
				BKFFJILPAON = new OGJDNGBPBMA();
			}
			BKFFJILPAON.MergeFrom(FAGMGGJEEDO.BKFFJILPAON);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NDIAHGNDNBE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KHFGJJGDMFH != FAGMGGJEEDO.KHFGJJGDMFH)
		{
			return false;
		}
		if (!JAIJJGDDBJE.Equals(FAGMGGJEEDO.JAIJJGDDBJE))
		{
			return false;
		}
		if (!object.Equals(BKFFJILPAON, FAGMGGJEEDO.BKFFJILPAON))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NDIAHGNDNBE(NDIAHGNDNBE FAGMGGJEEDO)
		: this()
	{
		DPBBGHBEMJK = FAGMGGJEEDO.DPBBGHBEMJK;
		JAIJJGDDBJE = FAGMGGJEEDO.JAIJJGDDBJE.Clone();
		LFMFJDNKANB = ((FAGMGGJEEDO.LFMFJDNKANB != null) ? FAGMGGJEEDO.LFMFJDNKANB.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				KHFGJJGDMFH = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				JAIJJGDDBJE.AddEntriesFrom(ref NJLELAOLJLP, KNGGFBHFCJE);
				break;
			case 26u:
				if (LFMFJDNKANB == null)
				{
					BKFFJILPAON = new OGJDNGBPBMA();
				}
				NJLELAOLJLP.ReadMessage(BKFFJILPAON);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NDIAHGNDNBE);
	}
}
