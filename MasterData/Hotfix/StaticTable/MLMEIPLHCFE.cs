using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MLMEIPLHCFE : FNJFJGIKAEC, IMessage<MLMEIPLHCFE>, IMessage, IEquatable<MLMEIPLHCFE>, IDeepCloneable<MLMEIPLHCFE>
{
	private static readonly MessageParser<MLMEIPLHCFE> MMNJJHHIGGP = new MessageParser<MLMEIPLHCFE>(() => new MLMEIPLHCFE());

	public const int AIILPMAIHJC = 1;

	private uint LKGNADLMBDA;

	public const int MINENHPEAEA = 2;

	private uint CBJCEKMGAIJ;

	public const int OBIJNEEFBCA = 3;

	private uint JOOMKMPGJND;

	public const int IOKLCEFMAFD = 4;

	private JPKBLHJDOAI JHBOFHDKODI;

	public const int LPDMKABEHLJ = 5;

	private static readonly FieldCodec<uint> MNAIPCFIFFB = FieldCodec.ForUInt32(42u);

	private readonly RepeatedField<uint> PPEKMLDDNND = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<MLMEIPLHCFE> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => EventStageReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint IDKCAJBPGAD
	{
		get
		{
			return LKGNADLMBDA;
		}
		set
		{
			LKGNADLMBDA = value;
		}
	}

	[DebuggerNonUserCode]
	public uint HADLJHNHFNC
	{
		get
		{
			return CBJCEKMGAIJ;
		}
		set
		{
			CBJCEKMGAIJ = value;
		}
	}

	[DebuggerNonUserCode]
	public uint EAFGFACGJOP
	{
		get
		{
			return JOOMKMPGJND;
		}
		set
		{
			JOOMKMPGJND = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GIJKEOCDPIN
	{
		get
		{
			return JHBOFHDKODI;
		}
		set
		{
			JHBOFHDKODI = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OMPKIALFHKL => PPEKMLDDNND;

	public uint NDPDLEEFKFJ => IDKCAJBPGAD;

	public uint FCOKPLKDGLF => HADLJHNHFNC;

	public uint AONOBFFFPFK => EAFGFACGJOP;

	public JPKBLHJDOAI KCJJMBEELJA => GIJKEOCDPIN;

	public RepeatedField<uint> KOPEKKOAHAD => OMPKIALFHKL;

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (IDKCAJBPGAD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(IDKCAJBPGAD);
		}
		if (HADLJHNHFNC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(HADLJHNHFNC);
		}
		if (EAFGFACGJOP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(EAFGFACGJOP);
		}
		if (JHBOFHDKODI != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(GIJKEOCDPIN);
		}
		PPEKMLDDNND.WriteTo(PIDKCNDGKEF, MNAIPCFIFFB);
	}

	[DebuggerNonUserCode]
	public MLMEIPLHCFE Clone()
	{
		return new MLMEIPLHCFE(this);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MLMEIPLHCFE);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				NJLELAOLJLP.SkipLastField();
				break;
			case 8u:
				IDKCAJBPGAD = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				HADLJHNHFNC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				EAFGFACGJOP = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (JHBOFHDKODI == null)
				{
					JHBOFHDKODI = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(JHBOFHDKODI);
				break;
			case 40u:
			case 42u:
				PPEKMLDDNND.AddEntriesFrom(NJLELAOLJLP, MNAIPCFIFFB);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (IDKCAJBPGAD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IDKCAJBPGAD);
		}
		if (HADLJHNHFNC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HADLJHNHFNC);
		}
		if (EAFGFACGJOP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EAFGFACGJOP);
		}
		if (JHBOFHDKODI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GIJKEOCDPIN);
		}
		return num + PPEKMLDDNND.CalculateSize(MNAIPCFIFFB);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (IDKCAJBPGAD != 0)
		{
			num ^= IDKCAJBPGAD.GetHashCode();
		}
		if (HADLJHNHFNC != 0)
		{
			num ^= HADLJHNHFNC.GetHashCode();
		}
		if (EAFGFACGJOP != 0)
		{
			num ^= EAFGFACGJOP.GetHashCode();
		}
		if (JHBOFHDKODI != null)
		{
			num ^= GIJKEOCDPIN.GetHashCode();
		}
		return num ^ PPEKMLDDNND.GetHashCode();
	}

	public override long GetID()
	{
		return IDKCAJBPGAD;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MLMEIPLHCFE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.IDKCAJBPGAD != 0)
		{
			IDKCAJBPGAD = FAGMGGJEEDO.IDKCAJBPGAD;
		}
		if (FAGMGGJEEDO.HADLJHNHFNC != 0)
		{
			HADLJHNHFNC = FAGMGGJEEDO.HADLJHNHFNC;
		}
		if (FAGMGGJEEDO.EAFGFACGJOP != 0)
		{
			EAFGFACGJOP = FAGMGGJEEDO.EAFGFACGJOP;
		}
		if (FAGMGGJEEDO.JHBOFHDKODI != null)
		{
			if (JHBOFHDKODI == null)
			{
				JHBOFHDKODI = new JPKBLHJDOAI();
			}
			GIJKEOCDPIN.MergeFrom(FAGMGGJEEDO.GIJKEOCDPIN);
		}
		PPEKMLDDNND.Add(FAGMGGJEEDO.PPEKMLDDNND);
	}

	[DebuggerNonUserCode]
	public MLMEIPLHCFE()
	{
	}

	[DebuggerNonUserCode]
	public MLMEIPLHCFE(MLMEIPLHCFE FAGMGGJEEDO)
		: this()
	{
		LKGNADLMBDA = FAGMGGJEEDO.LKGNADLMBDA;
		CBJCEKMGAIJ = FAGMGGJEEDO.CBJCEKMGAIJ;
		JOOMKMPGJND = FAGMGGJEEDO.JOOMKMPGJND;
		GIJKEOCDPIN = ((FAGMGGJEEDO.JHBOFHDKODI != null) ? FAGMGGJEEDO.GIJKEOCDPIN.Clone() : null);
		PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(MLMEIPLHCFE FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (IDKCAJBPGAD != FAGMGGJEEDO.IDKCAJBPGAD)
		{
			return false;
		}
		if (HADLJHNHFNC != FAGMGGJEEDO.HADLJHNHFNC)
		{
			return false;
		}
		if (EAFGFACGJOP != FAGMGGJEEDO.EAFGFACGJOP)
		{
			return false;
		}
		if (!object.Equals(GIJKEOCDPIN, FAGMGGJEEDO.GIJKEOCDPIN))
		{
			return false;
		}
		if (!PPEKMLDDNND.Equals(FAGMGGJEEDO.PPEKMLDDNND))
		{
			return false;
		}
		return true;
	}
}
