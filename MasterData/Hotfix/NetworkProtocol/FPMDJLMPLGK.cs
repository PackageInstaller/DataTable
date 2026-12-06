using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class FPMDJLMPLGK : IMessage<FPMDJLMPLGK>, IMessage, IEquatable<FPMDJLMPLGK>, IDeepCloneable<FPMDJLMPLGK>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<FPMDJLMPLGK> MMNJJHHIGGP = new MessageParser<FPMDJLMPLGK>(() => new FPMDJLMPLGK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PGDICCPJIMO = 1;

	private uint LEEGEFDPOFE;

	public const int PMPGGLHHOIF = 2;

	private uint HOEMIFPMPDI;

	public const int ECJGJNJIDIN = 3;

	private string ADNBGFLDDON = "";

	public const int EGBJCDFMHGB = 4;

	private DKBLEJMPCPE PNILCIBEBOB;

	public const int ILEKMAOLNAO = 5;

	private uint APLNJEKHIMI;

	public const int OHJHINHCADI = 6;

	private bool FMJKHLAICBD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FPMDJLMPLGK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(156);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint KPHCPDGPJBC
	{
		get
		{
			return LEEGEFDPOFE;
		}
		set
		{
			LEEGEFDPOFE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JHKHAEHOJHN
	{
		get
		{
			return HOEMIFPMPDI;
		}
		set
		{
			HOEMIFPMPDI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string NGNIICJHAGL
	{
		get
		{
			return ADNBGFLDDON;
		}
		set
		{
			ADNBGFLDDON = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DKBLEJMPCPE NHEALLGIAOD
	{
		get
		{
			return PNILCIBEBOB;
		}
		set
		{
			PNILCIBEBOB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DMLJAMJDABL
	{
		get
		{
			return APLNJEKHIMI;
		}
		set
		{
			APLNJEKHIMI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool MLGJHHCLGFF
	{
		get
		{
			return FMJKHLAICBD;
		}
		set
		{
			FMJKHLAICBD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (KPHCPDGPJBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPHCPDGPJBC);
		}
		if (JHKHAEHOJHN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JHKHAEHOJHN);
		}
		if (NGNIICJHAGL.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(NGNIICJHAGL);
		}
		if (PNILCIBEBOB != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NHEALLGIAOD);
		}
		if (DMLJAMJDABL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DMLJAMJDABL);
		}
		if (MLGJHHCLGFF)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FPMDJLMPLGK()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FPMDJLMPLGK Clone()
	{
		return new FPMDJLMPLGK(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(FPMDJLMPLGK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.KPHCPDGPJBC != 0)
		{
			KPHCPDGPJBC = FAGMGGJEEDO.KPHCPDGPJBC;
		}
		if (FAGMGGJEEDO.JHKHAEHOJHN != 0)
		{
			JHKHAEHOJHN = FAGMGGJEEDO.JHKHAEHOJHN;
		}
		if (FAGMGGJEEDO.NGNIICJHAGL.Length != 0)
		{
			NGNIICJHAGL = FAGMGGJEEDO.NGNIICJHAGL;
		}
		if (FAGMGGJEEDO.PNILCIBEBOB != null)
		{
			if (PNILCIBEBOB == null)
			{
				NHEALLGIAOD = new DKBLEJMPCPE();
			}
			NHEALLGIAOD.MergeFrom(FAGMGGJEEDO.NHEALLGIAOD);
		}
		if (FAGMGGJEEDO.DMLJAMJDABL != 0)
		{
			DMLJAMJDABL = FAGMGGJEEDO.DMLJAMJDABL;
		}
		if (FAGMGGJEEDO.MLGJHHCLGFF)
		{
			MLGJHHCLGFF = FAGMGGJEEDO.MLGJHHCLGFF;
		}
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (KPHCPDGPJBC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(KPHCPDGPJBC);
		}
		if (JHKHAEHOJHN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(JHKHAEHOJHN);
		}
		if (NGNIICJHAGL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteString(NGNIICJHAGL);
		}
		if (PNILCIBEBOB != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(NHEALLGIAOD);
		}
		if (DMLJAMJDABL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DMLJAMJDABL);
		}
		if (MLGJHHCLGFF)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteBool(MLGJHHCLGFF);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FPMDJLMPLGK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (KPHCPDGPJBC != FAGMGGJEEDO.KPHCPDGPJBC)
		{
			return false;
		}
		if (JHKHAEHOJHN != FAGMGGJEEDO.JHKHAEHOJHN)
		{
			return false;
		}
		if (NGNIICJHAGL != FAGMGGJEEDO.NGNIICJHAGL)
		{
			return false;
		}
		if (!object.Equals(NHEALLGIAOD, FAGMGGJEEDO.NHEALLGIAOD))
		{
			return false;
		}
		if (DMLJAMJDABL != FAGMGGJEEDO.DMLJAMJDABL)
		{
			return false;
		}
		if (MLGJHHCLGFF != FAGMGGJEEDO.MLGJHHCLGFF)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FPMDJLMPLGK);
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
		if (KPHCPDGPJBC != 0)
		{
			num ^= KPHCPDGPJBC.GetHashCode();
		}
		if (JHKHAEHOJHN != 0)
		{
			num ^= JHKHAEHOJHN.GetHashCode();
		}
		if (NGNIICJHAGL.Length != 0)
		{
			num ^= NGNIICJHAGL.GetHashCode();
		}
		if (PNILCIBEBOB != null)
		{
			num ^= NHEALLGIAOD.GetHashCode();
		}
		if (DMLJAMJDABL != 0)
		{
			num ^= DMLJAMJDABL.GetHashCode();
		}
		if (MLGJHHCLGFF)
		{
			num ^= MLGJHHCLGFF.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	public uint KGGCAEPMFHB()
	{
		return 10855u;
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
				KPHCPDGPJBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				JHKHAEHOJHN = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				NGNIICJHAGL = NJLELAOLJLP.ReadString();
				break;
			case 34u:
				if (PNILCIBEBOB == null)
				{
					NHEALLGIAOD = new DKBLEJMPCPE();
				}
				NJLELAOLJLP.ReadMessage(NHEALLGIAOD);
				break;
			case 40u:
				DMLJAMJDABL = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				MLGJHHCLGFF = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FPMDJLMPLGK(FPMDJLMPLGK FAGMGGJEEDO)
		: this()
	{
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
		HOEMIFPMPDI = FAGMGGJEEDO.HOEMIFPMPDI;
		ADNBGFLDDON = FAGMGGJEEDO.ADNBGFLDDON;
		PNILCIBEBOB = ((FAGMGGJEEDO.PNILCIBEBOB != null) ? FAGMGGJEEDO.PNILCIBEBOB.Clone() : null);
		APLNJEKHIMI = FAGMGGJEEDO.APLNJEKHIMI;
		FMJKHLAICBD = FAGMGGJEEDO.FMJKHLAICBD;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
