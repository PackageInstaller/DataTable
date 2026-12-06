using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BPFEHBLMNJH : IMessage<BPFEHBLMNJH>, IMessage, IEquatable<BPFEHBLMNJH>, IDeepCloneable<BPFEHBLMNJH>
{
	private static readonly MessageParser<BPFEHBLMNJH> MMNJJHHIGGP = new MessageParser<BPFEHBLMNJH>(() =>
	{
		if (/*Error near IL_0005: Stack underflow*/ > /*Error near IL_0005: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0005: Read out of bounds.*/;
	});

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GOBJMDBJLFH = 1;

	private uint MLPCAFJGDCJ;

	public const int LLIAIEIDDJO = 2;

	private bool LMFJKKOOCLD;

	public const int OCKGNFDNJHP = 3;

	private static readonly MapField<uint, DOMBIOPCGLK>.Codec NMKEJOGBEBC = new MapField<uint, DOMBIOPCGLK>.Codec(FieldCodec.ForUInt32(8u), FieldCodec.ForMessage(18u, DOMBIOPCGLK.IDHIIDONIOL), 26u);

	private readonly MapField<uint, DOMBIOPCGLK> KMEPBMOJCCM = new MapField<uint, DOMBIOPCGLK>();

	[DebuggerNonUserCode]
	public static MessageParser<BPFEHBLMNJH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => OAIIPANMBDP.AJBGJDMNCDO.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public uint CBMMNJHIOLH
	{
		get
		{
			return MLPCAFJGDCJ;
		}
		set
		{
			MLPCAFJGDCJ = value;
		}
	}

	[DebuggerNonUserCode]
	public bool LCICHOOBALJ
	{
		get
		{
			return LMFJKKOOCLD;
		}
		set
		{
			LMFJKKOOCLD = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<uint, DOMBIOPCGLK> JGHOMMNALCB => KMEPBMOJCCM;

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (CBMMNJHIOLH != 0)
		{
			num ^= CBMMNJHIOLH.GetHashCode();
		}
		if (LCICHOOBALJ)
		{
			num ^= LCICHOOBALJ.GetHashCode();
		}
		num ^= JGHOMMNALCB.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BPFEHBLMNJH);
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (CBMMNJHIOLH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBMMNJHIOLH);
		}
		if (LCICHOOBALJ)
		{
			num += 2;
		}
		num += KMEPBMOJCCM.CalculateSize(NMKEJOGBEBC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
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
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, NJLELAOLJLP);
				break;
			case 8u:
				CBMMNJHIOLH = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				LCICHOOBALJ = NJLELAOLJLP.ReadBool();
				break;
			case 26u:
				KMEPBMOJCCM.AddEntriesFrom(NJLELAOLJLP, NMKEJOGBEBC);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (CBMMNJHIOLH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(CBMMNJHIOLH);
		}
		if (LCICHOOBALJ)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(LCICHOOBALJ);
		}
		KMEPBMOJCCM.WriteTo(PIDKCNDGKEF, NMKEJOGBEBC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	public BPFEHBLMNJH(BPFEHBLMNJH FAGMGGJEEDO)
		: this()
	{
		MLPCAFJGDCJ = FAGMGGJEEDO.MLPCAFJGDCJ;
		LMFJKKOOCLD = FAGMGGJEEDO.LMFJKKOOCLD;
		KMEPBMOJCCM = FAGMGGJEEDO.KMEPBMOJCCM.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BPFEHBLMNJH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.CBMMNJHIOLH != 0)
			{
				CBMMNJHIOLH = FAGMGGJEEDO.CBMMNJHIOLH;
			}
			if (FAGMGGJEEDO.LCICHOOBALJ)
			{
				LCICHOOBALJ = FAGMGGJEEDO.LCICHOOBALJ;
			}
			KMEPBMOJCCM.Add(FAGMGGJEEDO.KMEPBMOJCCM);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public BPFEHBLMNJH Clone()
	{
		return new BPFEHBLMNJH(this);
	}

	[DebuggerNonUserCode]
	public BPFEHBLMNJH()
	{
	}

	[DebuggerNonUserCode]
	public bool Equals(BPFEHBLMNJH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (CBMMNJHIOLH != FAGMGGJEEDO.CBMMNJHIOLH)
		{
			return false;
		}
		if (LCICHOOBALJ != FAGMGGJEEDO.LCICHOOBALJ)
		{
			return false;
		}
		if (!JGHOMMNALCB.Equals(FAGMGGJEEDO.JGHOMMNALCB))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
