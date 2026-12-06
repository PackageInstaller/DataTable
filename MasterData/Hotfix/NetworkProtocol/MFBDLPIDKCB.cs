using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class MFBDLPIDKCB : IMessage<MFBDLPIDKCB>, IMessage, IEquatable<MFBDLPIDKCB>, IDeepCloneable<MFBDLPIDKCB>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class BMHLIJBCCMI
	{
		public enum OICEEEKBKDA
		{
			[OriginalName("Source_None")]
			None,
			[OriginalName("Source_Opening")]
			Opening,
			[OriginalName("Source_Precious")]
			Precious,
			[OriginalName("Source_Chip")]
			Chip,
			[OriginalName("Source_Event")]
			Event,
			[OriginalName("Source_Talent")]
			Talent,
			[OriginalName("Source_SectEffect")]
			SectEffect,
			[OriginalName("Source_SectCrossEffect")]
			SectCrossEffect,
			[OriginalName("Source_SectMasterEffect")]
			SectMasterEffect
		}
	}

	private static readonly MessageParser<MFBDLPIDKCB> MMNJJHHIGGP = new MessageParser<MFBDLPIDKCB>(() => new MFBDLPIDKCB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FKLKIJGCJOL = 1;

	private uint HODGPJMHFCG;

	public const int LJIPBDDHBKI = 2;

	private uint DGLCAPLJLKA;

	public const int CGNBMELDHEK = 3;

	private static readonly FieldCodec<GKHGFNBHCCH> OMLLLHKHAAC = FieldCodec.ForMessage(26u, GKHGFNBHCCH.IDHIIDONIOL);

	private readonly RepeatedField<GKHGFNBHCCH> HODICAJGOBB = new RepeatedField<GKHGFNBHCCH>();

	public const int FBMELGGHDHA = 4;

	private uint FLFOEKPLICD;

	public const int GNGJHIOOIKL = 5;

	private BMHLIJBCCMI.OICEEEKBKDA AJLMEDMOIBH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<MFBDLPIDKCB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(35);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BDLBLCAEKGM
	{
		get
		{
			return HODGPJMHFCG;
		}
		set
		{
			HODGPJMHFCG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FLEJAHLLJLE
	{
		get
		{
			return DGLCAPLJLKA;
		}
		set
		{
			DGLCAPLJLKA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<GKHGFNBHCCH> MLDHJPCHLNJ => HODICAJGOBB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PLOJGEPEHHL
	{
		get
		{
			return FLFOEKPLICD;
		}
		set
		{
			FLFOEKPLICD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BMHLIJBCCMI.OICEEEKBKDA FOGGPDJOKBP
	{
		get
		{
			return AJLMEDMOIBH;
		}
		set
		{
			AJLMEDMOIBH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BDLBLCAEKGM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BDLBLCAEKGM);
		}
		if (FLEJAHLLJLE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FLEJAHLLJLE);
		}
		num += HODICAJGOBB.CalculateSize(OMLLLHKHAAC);
		if (PLOJGEPEHHL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PLOJGEPEHHL);
		}
		if (FOGGPDJOKBP != BMHLIJBCCMI.OICEEEKBKDA.None)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FOGGPDJOKBP);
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
		if (BDLBLCAEKGM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BDLBLCAEKGM);
		}
		if (FLEJAHLLJLE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(FLEJAHLLJLE);
		}
		HODICAJGOBB.WriteTo(ref PIDKCNDGKEF, OMLLLHKHAAC);
		if (PLOJGEPEHHL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(PLOJGEPEHHL);
		}
		if (FOGGPDJOKBP != BMHLIJBCCMI.OICEEEKBKDA.None)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteEnum((int)FOGGPDJOKBP);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MFBDLPIDKCB Clone()
	{
		return new MFBDLPIDKCB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MFBDLPIDKCB()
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
				BDLBLCAEKGM = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				FLEJAHLLJLE = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				HODICAJGOBB.AddEntriesFrom(ref NJLELAOLJLP, OMLLLHKHAAC);
				break;
			case 32u:
				PLOJGEPEHHL = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				FOGGPDJOKBP = (BMHLIJBCCMI.OICEEEKBKDA)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MFBDLPIDKCB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MFBDLPIDKCB(MFBDLPIDKCB FAGMGGJEEDO)
		: this()
	{
		HODGPJMHFCG = FAGMGGJEEDO.HODGPJMHFCG;
		DGLCAPLJLKA = FAGMGGJEEDO.DGLCAPLJLKA;
		HODICAJGOBB = FAGMGGJEEDO.HODICAJGOBB.Clone();
		FLFOEKPLICD = FAGMGGJEEDO.FLFOEKPLICD;
		AJLMEDMOIBH = FAGMGGJEEDO.AJLMEDMOIBH;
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
	public override int GetHashCode()
	{
		int num = 1;
		if (BDLBLCAEKGM != 0)
		{
			num ^= BDLBLCAEKGM.GetHashCode();
		}
		if (FLEJAHLLJLE != 0)
		{
			num ^= FLEJAHLLJLE.GetHashCode();
		}
		num ^= HODICAJGOBB.GetHashCode();
		if (PLOJGEPEHHL != 0)
		{
			num ^= PLOJGEPEHHL.GetHashCode();
		}
		if (FOGGPDJOKBP != BMHLIJBCCMI.OICEEEKBKDA.None)
		{
			num ^= FOGGPDJOKBP.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(MFBDLPIDKCB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BDLBLCAEKGM != 0)
			{
				BDLBLCAEKGM = FAGMGGJEEDO.BDLBLCAEKGM;
			}
			if (FAGMGGJEEDO.FLEJAHLLJLE != 0)
			{
				FLEJAHLLJLE = FAGMGGJEEDO.FLEJAHLLJLE;
			}
			HODICAJGOBB.Add(FAGMGGJEEDO.HODICAJGOBB);
			if (FAGMGGJEEDO.PLOJGEPEHHL != 0)
			{
				PLOJGEPEHHL = FAGMGGJEEDO.PLOJGEPEHHL;
			}
			if (FAGMGGJEEDO.FOGGPDJOKBP != BMHLIJBCCMI.OICEEEKBKDA.None)
			{
				FOGGPDJOKBP = FAGMGGJEEDO.FOGGPDJOKBP;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(MFBDLPIDKCB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BDLBLCAEKGM != FAGMGGJEEDO.BDLBLCAEKGM)
		{
			return false;
		}
		if (FLEJAHLLJLE != FAGMGGJEEDO.FLEJAHLLJLE)
		{
			return false;
		}
		if (!HODICAJGOBB.Equals(FAGMGGJEEDO.HODICAJGOBB))
		{
			return false;
		}
		if (PLOJGEPEHHL != FAGMGGJEEDO.PLOJGEPEHHL)
		{
			return false;
		}
		if (FOGGPDJOKBP != FAGMGGJEEDO.FOGGPDJOKBP)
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
}
