using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KBDGBJNMAJK : IMessage<KBDGBJNMAJK>, IMessage, IEquatable<KBDGBJNMAJK>, IDeepCloneable<KBDGBJNMAJK>, IBufferMessage
{
	private static readonly MessageParser<KBDGBJNMAJK> MMNJJHHIGGP = new MessageParser<KBDGBJNMAJK>(() => new KBDGBJNMAJK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FNEKBPPEKPG = 1;

	private uint KCBKDKKLJIJ;

	public const int BEGBIBBGONB = 2;

	private uint EDOODLPMFIC;

	public const int FGAICNFMCHL = 3;

	private uint PGDJMBLHNHI;

	public const int CMBGPNMCGCK = 4;

	private static readonly MapField<uint, uint>.Codec PGCPOIAMBMF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 34u);

	private readonly MapField<uint, uint> NPFFFBFLNNH = new MapField<uint, uint>();

	public const int MMNJAHBFIDO = 5;

	private static readonly MapField<uint, uint>.Codec FMNMHOKPDLC = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 42u);

	private readonly MapField<uint, uint> AMGAKCPFECH = new MapField<uint, uint>();

	public const int LAHBFPDFNLG = 6;

	private uint GICBGLAGNHH;

	public const int LGANJMLFDEG = 7;

	private InheritProperty NHFHMNNECCP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KBDGBJNMAJK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(21);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OINLJGAIAHL
	{
		get
		{
			return KCBKDKKLJIJ;
		}
		set
		{
			KCBKDKKLJIJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BKIMPDNOGJI
	{
		get
		{
			return EDOODLPMFIC;
		}
		set
		{
			EDOODLPMFIC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint HDGBJAJLIML
	{
		get
		{
			return PGDJMBLHNHI;
		}
		set
		{
			PGDJMBLHNHI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, uint> JAOCCBIECPE => NPFFFBFLNNH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> LONGJJJDFBG => AMGAKCPFECH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MEHLOCPAOJN
	{
		get
		{
			return GICBGLAGNHH;
		}
		set
		{
			GICBGLAGNHH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public InheritProperty EEBDPKHMIID
	{
		get
		{
			return NHFHMNNECCP;
		}
		set
		{
			NHFHMNNECCP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KBDGBJNMAJK Clone()
	{
		return new KBDGBJNMAJK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OINLJGAIAHL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OINLJGAIAHL);
		}
		if (BKIMPDNOGJI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(BKIMPDNOGJI);
		}
		if (HDGBJAJLIML != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(HDGBJAJLIML);
		}
		NPFFFBFLNNH.WriteTo(ref PIDKCNDGKEF, PGCPOIAMBMF);
		AMGAKCPFECH.WriteTo(ref PIDKCNDGKEF, FMNMHOKPDLC);
		if (MEHLOCPAOJN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(MEHLOCPAOJN);
		}
		if (NHFHMNNECCP != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(EEBDPKHMIID);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KBDGBJNMAJK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.OINLJGAIAHL != 0)
		{
			OINLJGAIAHL = FAGMGGJEEDO.OINLJGAIAHL;
		}
		if (FAGMGGJEEDO.BKIMPDNOGJI != 0)
		{
			BKIMPDNOGJI = FAGMGGJEEDO.BKIMPDNOGJI;
		}
		if (FAGMGGJEEDO.HDGBJAJLIML != 0)
		{
			HDGBJAJLIML = FAGMGGJEEDO.HDGBJAJLIML;
		}
		NPFFFBFLNNH.Add(FAGMGGJEEDO.NPFFFBFLNNH);
		AMGAKCPFECH.Add(FAGMGGJEEDO.AMGAKCPFECH);
		if (FAGMGGJEEDO.MEHLOCPAOJN != 0)
		{
			MEHLOCPAOJN = FAGMGGJEEDO.MEHLOCPAOJN;
		}
		if (FAGMGGJEEDO.NHFHMNNECCP != null)
		{
			if (NHFHMNNECCP == null)
			{
				EEBDPKHMIID = new InheritProperty();
			}
			EEBDPKHMIID.MergeFrom(FAGMGGJEEDO.EEBDPKHMIID);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OINLJGAIAHL != 0)
		{
			num ^= OINLJGAIAHL.GetHashCode();
		}
		if (BKIMPDNOGJI != 0)
		{
			num ^= BKIMPDNOGJI.GetHashCode();
		}
		if (HDGBJAJLIML != 0)
		{
			num ^= HDGBJAJLIML.GetHashCode();
		}
		num ^= JAOCCBIECPE.GetHashCode();
		num ^= LONGJJJDFBG.GetHashCode();
		if (MEHLOCPAOJN != 0)
		{
			num ^= MEHLOCPAOJN.GetHashCode();
		}
		if (NHFHMNNECCP != null)
		{
			num ^= EEBDPKHMIID.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(KBDGBJNMAJK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OINLJGAIAHL != FAGMGGJEEDO.OINLJGAIAHL)
		{
			return false;
		}
		if (BKIMPDNOGJI != FAGMGGJEEDO.BKIMPDNOGJI)
		{
			return false;
		}
		if (HDGBJAJLIML != FAGMGGJEEDO.HDGBJAJLIML)
		{
			return false;
		}
		if (!JAOCCBIECPE.Equals(FAGMGGJEEDO.JAOCCBIECPE))
		{
			return false;
		}
		if (!LONGJJJDFBG.Equals(FAGMGGJEEDO.LONGJJJDFBG))
		{
			return false;
		}
		if (MEHLOCPAOJN != FAGMGGJEEDO.MEHLOCPAOJN)
		{
			return false;
		}
		if (!object.Equals(EEBDPKHMIID, FAGMGGJEEDO.EEBDPKHMIID))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KBDGBJNMAJK(KBDGBJNMAJK FAGMGGJEEDO)
		: this()
	{
		KCBKDKKLJIJ = FAGMGGJEEDO.KCBKDKKLJIJ;
		EDOODLPMFIC = FAGMGGJEEDO.EDOODLPMFIC;
		PGDJMBLHNHI = FAGMGGJEEDO.PGDJMBLHNHI;
		NPFFFBFLNNH = FAGMGGJEEDO.NPFFFBFLNNH.Clone();
		AMGAKCPFECH = FAGMGGJEEDO.AMGAKCPFECH.Clone();
		GICBGLAGNHH = FAGMGGJEEDO.GICBGLAGNHH;
		NHFHMNNECCP = ((FAGMGGJEEDO.NHFHMNNECCP != null) ? FAGMGGJEEDO.NHFHMNNECCP.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (OINLJGAIAHL != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OINLJGAIAHL);
		}
		if (BKIMPDNOGJI != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BKIMPDNOGJI);
		}
		if (HDGBJAJLIML != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HDGBJAJLIML);
		}
		num += NPFFFBFLNNH.CalculateSize(PGCPOIAMBMF);
		num += AMGAKCPFECH.CalculateSize(FMNMHOKPDLC);
		if (MEHLOCPAOJN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MEHLOCPAOJN);
		}
		if (NHFHMNNECCP != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EEBDPKHMIID);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				OINLJGAIAHL = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				BKIMPDNOGJI = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				HDGBJAJLIML = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				NPFFFBFLNNH.AddEntriesFrom(ref NJLELAOLJLP, PGCPOIAMBMF);
				break;
			case 42u:
				AMGAKCPFECH.AddEntriesFrom(ref NJLELAOLJLP, FMNMHOKPDLC);
				break;
			case 48u:
				MEHLOCPAOJN = NJLELAOLJLP.ReadUInt32();
				break;
			case 58u:
				if (NHFHMNNECCP == null)
				{
					EEBDPKHMIID = new InheritProperty();
				}
				NJLELAOLJLP.ReadMessage(EEBDPKHMIID);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KBDGBJNMAJK);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KBDGBJNMAJK()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
}
