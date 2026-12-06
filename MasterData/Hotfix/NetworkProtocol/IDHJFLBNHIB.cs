using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class IDHJFLBNHIB : IMessage<IDHJFLBNHIB>, IMessage, IEquatable<IDHJFLBNHIB>, IDeepCloneable<IDHJFLBNHIB>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<IDHJFLBNHIB> MMNJJHHIGGP = new MessageParser<IDHJFLBNHIB>(() => new IDHJFLBNHIB());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NHODKBLNIAB = 1;

	private BNJJPIHDBEO BKIOPCGACNA;

	public const int PFLHKMKEIPJ = 2;

	private static readonly MapField<uint, BNJJPIHDBEO>.Codec IJFIHBGAGNO = new MapField<uint, BNJJPIHDBEO>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, BNJJPIHDBEO.IDHIIDONIOL), 18u);

	private readonly MapField<uint, BNJJPIHDBEO> NIHGCGJIOPB = new MapField<uint, BNJJPIHDBEO>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<IDHJFLBNHIB> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => StageReflection.Descriptor.MessageTypes.get_Item(46);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BNJJPIHDBEO CFAGEAGKLIM
	{
		get
		{
			return BKIOPCGACNA;
		}
		set
		{
			BKIOPCGACNA = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, BNJJPIHDBEO> NMDEIGADJOP => NIHGCGJIOPB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BKIOPCGACNA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CFAGEAGKLIM);
		}
		num += NIHGCGJIOPB.CalculateSize(IJFIHBGAGNO);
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
		if (BKIOPCGACNA != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(CFAGEAGKLIM);
		}
		NIHGCGJIOPB.WriteTo(ref PIDKCNDGKEF, IJFIHBGAGNO);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IDHJFLBNHIB()
	{
	}

	public uint KGGCAEPMFHB()
	{
		return 10321u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IDHJFLBNHIB Clone()
	{
		return new IDHJFLBNHIB(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BKIOPCGACNA != null)
		{
			num ^= CFAGEAGKLIM.GetHashCode();
		}
		num ^= NMDEIGADJOP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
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
			case 10u:
				if (BKIOPCGACNA == null)
				{
					CFAGEAGKLIM = new BNJJPIHDBEO();
				}
				NJLELAOLJLP.ReadMessage(CFAGEAGKLIM);
				break;
			case 18u:
				NIHGCGJIOPB.AddEntriesFrom(ref NJLELAOLJLP, IJFIHBGAGNO);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IDHJFLBNHIB);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IDHJFLBNHIB(IDHJFLBNHIB FAGMGGJEEDO)
		: this()
	{
		BKIOPCGACNA = ((FAGMGGJEEDO.BKIOPCGACNA != null) ? FAGMGGJEEDO.BKIOPCGACNA.Clone() : null);
		NIHGCGJIOPB = FAGMGGJEEDO.NIHGCGJIOPB.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IDHJFLBNHIB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(CFAGEAGKLIM, FAGMGGJEEDO.CFAGEAGKLIM))
		{
			return false;
		}
		if (!NMDEIGADJOP.Equals(FAGMGGJEEDO.NMDEIGADJOP))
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(IDHJFLBNHIB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BKIOPCGACNA != null)
		{
			if (BKIOPCGACNA == null)
			{
				CFAGEAGKLIM = new BNJJPIHDBEO();
			}
			CFAGEAGKLIM.MergeFrom(FAGMGGJEEDO.CFAGEAGKLIM);
		}
		NIHGCGJIOPB.Add(FAGMGGJEEDO.NIHGCGJIOPB);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
