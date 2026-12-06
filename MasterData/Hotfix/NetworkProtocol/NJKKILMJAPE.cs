using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NJKKILMJAPE : IMessage<NJKKILMJAPE>, IMessage, IEquatable<NJKKILMJAPE>, IDeepCloneable<NJKKILMJAPE>, IBufferMessage
{
	private static readonly MessageParser<NJKKILMJAPE> MMNJJHHIGGP = new MessageParser<NJKKILMJAPE>(() => new NJKKILMJAPE());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int NCGJNOMBACB = 2;

	private static readonly FieldCodec<uint> PLHBBLFDCGL = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> PJCEPDGOEDN = new RepeatedField<uint>();

	public const int OKMLHDAHKMB = 3;

	private static readonly FieldCodec<uint> LPNPPHKNEAC = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> NGCHFKAFNBN = new RepeatedField<uint>();

	public const int DKAMLGPCAON = 4;

	private bool DFOPBLMJJKN;

	public const int IEEDHAHDIKG = 5;

	private uint DIAEJEFBMPF;

	public const int FPJPBILJMGN = 6;

	private static readonly MapField<uint, uint>.Codec OHDNMFFFHLJ = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 50u);

	private readonly MapField<uint, uint> NOGIOJEPJNP = new MapField<uint, uint>();

	public const int GCNOCNCLOEP = 7;

	private bool GIHJPGBPEJK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NJKKILMJAPE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(1);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint BJHIGAPDGBP
	{
		get
		{
			return NAJBBPEDLOM;
		}
		set
		{
			NAJBBPEDLOM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> OHPIEKPACMG => PJCEPDGOEDN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> CDLGLPAMBLK => NGCHFKAFNBN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool HGOLLIJAOMA
	{
		get
		{
			return DFOPBLMJJKN;
		}
		set
		{
			DFOPBLMJJKN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint DILFPGIMHLH
	{
		get
		{
			return DIAEJEFBMPF;
		}
		set
		{
			DIAEJEFBMPF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, uint> GLLGHDMAFMM => NOGIOJEPJNP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool ALEJOOIMHCO
	{
		get
		{
			return GIHJPGBPEJK;
		}
		set
		{
			GIHJPGBPEJK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		PJCEPDGOEDN.WriteTo(ref PIDKCNDGKEF, PLHBBLFDCGL);
		NGCHFKAFNBN.WriteTo(ref PIDKCNDGKEF, LPNPPHKNEAC);
		if (HGOLLIJAOMA)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteBool(HGOLLIJAOMA);
		}
		if (DILFPGIMHLH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DILFPGIMHLH);
		}
		NOGIOJEPJNP.WriteTo(ref PIDKCNDGKEF, OHDNMFFFHLJ);
		if (ALEJOOIMHCO)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteBool(ALEJOOIMHCO);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(NJKKILMJAPE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			PJCEPDGOEDN.Add(FAGMGGJEEDO.PJCEPDGOEDN);
			NGCHFKAFNBN.Add(FAGMGGJEEDO.NGCHFKAFNBN);
			if (FAGMGGJEEDO.HGOLLIJAOMA)
			{
				HGOLLIJAOMA = FAGMGGJEEDO.HGOLLIJAOMA;
			}
			if (FAGMGGJEEDO.DILFPGIMHLH != 0)
			{
				DILFPGIMHLH = FAGMGGJEEDO.DILFPGIMHLH;
			}
			NOGIOJEPJNP.Add(FAGMGGJEEDO.NOGIOJEPJNP);
			if (FAGMGGJEEDO.ALEJOOIMHCO)
			{
				ALEJOOIMHCO = FAGMGGJEEDO.ALEJOOIMHCO;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		num ^= PJCEPDGOEDN.GetHashCode();
		num ^= NGCHFKAFNBN.GetHashCode();
		if (HGOLLIJAOMA)
		{
			num ^= HGOLLIJAOMA.GetHashCode();
		}
		if (DILFPGIMHLH != 0)
		{
			num ^= DILFPGIMHLH.GetHashCode();
		}
		num ^= GLLGHDMAFMM.GetHashCode();
		if (ALEJOOIMHCO)
		{
			num ^= ALEJOOIMHCO.GetHashCode();
		}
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
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		num += PJCEPDGOEDN.CalculateSize(PLHBBLFDCGL);
		num += NGCHFKAFNBN.CalculateSize(LPNPPHKNEAC);
		if (HGOLLIJAOMA)
		{
			num += 2;
		}
		if (DILFPGIMHLH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DILFPGIMHLH);
		}
		num += NOGIOJEPJNP.CalculateSize(OHDNMFFFHLJ);
		if (ALEJOOIMHCO)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
			case 18u:
				PJCEPDGOEDN.AddEntriesFrom(ref NJLELAOLJLP, PLHBBLFDCGL);
				break;
			case 24u:
			case 26u:
				NGCHFKAFNBN.AddEntriesFrom(ref NJLELAOLJLP, LPNPPHKNEAC);
				break;
			case 32u:
				HGOLLIJAOMA = NJLELAOLJLP.ReadBool();
				break;
			case 40u:
				DILFPGIMHLH = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				NOGIOJEPJNP.AddEntriesFrom(ref NJLELAOLJLP, OHDNMFFFHLJ);
				break;
			case 56u:
				ALEJOOIMHCO = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NJKKILMJAPE(NJKKILMJAPE FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PJCEPDGOEDN = FAGMGGJEEDO.PJCEPDGOEDN.Clone();
		NGCHFKAFNBN = FAGMGGJEEDO.NGCHFKAFNBN.Clone();
		DFOPBLMJJKN = FAGMGGJEEDO.DFOPBLMJJKN;
		DIAEJEFBMPF = FAGMGGJEEDO.DIAEJEFBMPF;
		NOGIOJEPJNP = FAGMGGJEEDO.NOGIOJEPJNP.Clone();
		GIHJPGBPEJK = FAGMGGJEEDO.GIHJPGBPEJK;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NJKKILMJAPE Clone()
	{
		return new NJKKILMJAPE(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NJKKILMJAPE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
		{
			return false;
		}
		if (!PJCEPDGOEDN.Equals(FAGMGGJEEDO.PJCEPDGOEDN))
		{
			return false;
		}
		if (!NGCHFKAFNBN.Equals(FAGMGGJEEDO.NGCHFKAFNBN))
		{
			return false;
		}
		if (HGOLLIJAOMA != FAGMGGJEEDO.HGOLLIJAOMA)
		{
			return false;
		}
		if (DILFPGIMHLH != FAGMGGJEEDO.DILFPGIMHLH)
		{
			return false;
		}
		if (!GLLGHDMAFMM.Equals(FAGMGGJEEDO.GLLGHDMAFMM))
		{
			return false;
		}
		if (ALEJOOIMHCO != FAGMGGJEEDO.ALEJOOIMHCO)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NJKKILMJAPE()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NJKKILMJAPE);
	}
}
