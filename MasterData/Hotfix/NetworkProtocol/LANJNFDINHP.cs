using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LANJNFDINHP : IMessage<LANJNFDINHP>, IMessage, IEquatable<LANJNFDINHP>, IDeepCloneable<LANJNFDINHP>, IBufferMessage
{
	private static readonly MessageParser<LANJNFDINHP> MMNJJHHIGGP = new MessageParser<LANJNFDINHP>(() => new LANJNFDINHP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EAOCPIOAAIL = 1;

	private KIBHIIEOPFP BOMOCDMIHJH;

	public const int IGJOBBEAAFH = 2;

	private static readonly FieldCodec<MECEKLKGAAF> KJCAAHLBOII = FieldCodec.ForMessage(18u, MECEKLKGAAF.IDHIIDONIOL);

	private readonly RepeatedField<MECEKLKGAAF> LPKOHEMNNAM = new RepeatedField<MECEKLKGAAF>();

	public const int GFENPFLFDJC = 3;

	private static readonly FieldCodec<MECEKLKGAAF> NAMODDBDGNL = FieldCodec.ForMessage(26u, MECEKLKGAAF.IDHIIDONIOL);

	private readonly RepeatedField<MECEKLKGAAF> OHBEEGIMGCJ = new RepeatedField<MECEKLKGAAF>();

	public const int EGPNIDEDLBA = 4;

	private static readonly FieldCodec<FNEMCNBIPPC> CLNAHNCEFKL = FieldCodec.ForMessage(34u, FNEMCNBIPPC.IDHIIDONIOL);

	private readonly RepeatedField<FNEMCNBIPPC> ABHDLHDOEAD = new RepeatedField<FNEMCNBIPPC>();

	public const int MHMBMNDHGFL = 5;

	private static readonly FieldCodec<GNPPFEKGDCB> DDKLGDEHIAB = FieldCodec.ForMessage(42u, GNPPFEKGDCB.IDHIIDONIOL);

	private readonly RepeatedField<GNPPFEKGDCB> EACCMICNMPA = new RepeatedField<GNPPFEKGDCB>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LANJNFDINHP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(46);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KIBHIIEOPFP ECFJNJHLJDG
	{
		get
		{
			return BOMOCDMIHJH;
		}
		set
		{
			BOMOCDMIHJH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<MECEKLKGAAF> OJDLLPPNELP => LPKOHEMNNAM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<MECEKLKGAAF> PCHPGLMMEOC => OHBEEGIMGCJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<FNEMCNBIPPC> LJAKGIDAJHP => ABHDLHDOEAD;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GNPPFEKGDCB> GIKEMKAEHIB => EACCMICNMPA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LANJNFDINHP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BOMOCDMIHJH != null)
		{
			if (BOMOCDMIHJH == null)
			{
				ECFJNJHLJDG = new KIBHIIEOPFP();
			}
			ECFJNJHLJDG.MergeFrom(FAGMGGJEEDO.ECFJNJHLJDG);
		}
		LPKOHEMNNAM.Add(FAGMGGJEEDO.LPKOHEMNNAM);
		OHBEEGIMGCJ.Add(FAGMGGJEEDO.OHBEEGIMGCJ);
		ABHDLHDOEAD.Add(FAGMGGJEEDO.ABHDLHDOEAD);
		EACCMICNMPA.Add(FAGMGGJEEDO.EACCMICNMPA);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LANJNFDINHP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BOMOCDMIHJH != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(ECFJNJHLJDG);
		}
		LPKOHEMNNAM.WriteTo(ref PIDKCNDGKEF, KJCAAHLBOII);
		OHBEEGIMGCJ.WriteTo(ref PIDKCNDGKEF, NAMODDBDGNL);
		ABHDLHDOEAD.WriteTo(ref PIDKCNDGKEF, CLNAHNCEFKL);
		EACCMICNMPA.WriteTo(ref PIDKCNDGKEF, DDKLGDEHIAB);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BOMOCDMIHJH != null)
		{
			num ^= ECFJNJHLJDG.GetHashCode();
		}
		num ^= LPKOHEMNNAM.GetHashCode();
		num ^= OHBEEGIMGCJ.GetHashCode();
		num ^= ABHDLHDOEAD.GetHashCode();
		num ^= EACCMICNMPA.GetHashCode();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LANJNFDINHP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(ECFJNJHLJDG, FAGMGGJEEDO.ECFJNJHLJDG))
		{
			return false;
		}
		if (!LPKOHEMNNAM.Equals(FAGMGGJEEDO.LPKOHEMNNAM))
		{
			return false;
		}
		if (!OHBEEGIMGCJ.Equals(FAGMGGJEEDO.OHBEEGIMGCJ))
		{
			return false;
		}
		if (!ABHDLHDOEAD.Equals(FAGMGGJEEDO.ABHDLHDOEAD))
		{
			return false;
		}
		if (!EACCMICNMPA.Equals(FAGMGGJEEDO.EACCMICNMPA))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LANJNFDINHP(LANJNFDINHP FAGMGGJEEDO)
		: this()
	{
		BOMOCDMIHJH = ((FAGMGGJEEDO.BOMOCDMIHJH != null) ? FAGMGGJEEDO.BOMOCDMIHJH.Clone() : null);
		LPKOHEMNNAM = FAGMGGJEEDO.LPKOHEMNNAM.Clone();
		OHBEEGIMGCJ = FAGMGGJEEDO.OHBEEGIMGCJ.Clone();
		ABHDLHDOEAD = FAGMGGJEEDO.ABHDLHDOEAD.Clone();
		EACCMICNMPA = FAGMGGJEEDO.EACCMICNMPA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BOMOCDMIHJH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ECFJNJHLJDG);
		}
		num += LPKOHEMNNAM.CalculateSize(KJCAAHLBOII);
		num += OHBEEGIMGCJ.CalculateSize(NAMODDBDGNL);
		num += ABHDLHDOEAD.CalculateSize(CLNAHNCEFKL);
		num += EACCMICNMPA.CalculateSize(DDKLGDEHIAB);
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
	public LANJNFDINHP Clone()
	{
		return new LANJNFDINHP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LANJNFDINHP()
	{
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
			case 10u:
				if (BOMOCDMIHJH == null)
				{
					ECFJNJHLJDG = new KIBHIIEOPFP();
				}
				NJLELAOLJLP.ReadMessage(ECFJNJHLJDG);
				break;
			case 18u:
				LPKOHEMNNAM.AddEntriesFrom(ref NJLELAOLJLP, KJCAAHLBOII);
				break;
			case 26u:
				OHBEEGIMGCJ.AddEntriesFrom(ref NJLELAOLJLP, NAMODDBDGNL);
				break;
			case 34u:
				ABHDLHDOEAD.AddEntriesFrom(ref NJLELAOLJLP, CLNAHNCEFKL);
				break;
			case 42u:
				EACCMICNMPA.AddEntriesFrom(ref NJLELAOLJLP, DDKLGDEHIAB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
