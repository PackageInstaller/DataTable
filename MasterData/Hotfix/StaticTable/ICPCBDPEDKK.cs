using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class ICPCBDPEDKK : FNJFJGIKAEC, IMessage<ICPCBDPEDKK>, IMessage, IEquatable<ICPCBDPEDKK>, IDeepCloneable<ICPCBDPEDKK>
{
	private static readonly MessageParser<ICPCBDPEDKK> MMNJJHHIGGP = new MessageParser<ICPCBDPEDKK>(() => new ICPCBDPEDKK());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GMIJBHMMJPH = 2;

	private uint JCBGFDPAJJD;

	public const int ADPDJHAPKEB = 3;

	private uint OCFEFLMNFDH;

	public const int GLMAHHCCKHC = 4;

	private static readonly FieldCodec<uint> PGDJHKCKKDK = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> DEICOOCKEOF = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<ICPCBDPEDKK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => TalentKeyCopyableCostCsReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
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
	public uint DLNMMODBIIJ
	{
		get
		{
			return JCBGFDPAJJD;
		}
		set
		{
			JCBGFDPAJJD = value;
		}
	}

	[DebuggerNonUserCode]
	public uint BBIPLPPPFFN
	{
		get
		{
			return OCFEFLMNFDH;
		}
		set
		{
			OCFEFLMNFDH = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> PLLMBAHLEJE => DEICOOCKEOF;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint INBEPFFJIJG => DLNMMODBIIJ;

	public uint OIAPNLFMIFI => BBIPLPPPFFN;

	public RepeatedField<uint> OGIGEEMGELC => PLLMBAHLEJE;

	[DebuggerNonUserCode]
	public void MergeFrom(ICPCBDPEDKK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.DLNMMODBIIJ != 0)
			{
				DLNMMODBIIJ = FAGMGGJEEDO.DLNMMODBIIJ;
			}
			if (FAGMGGJEEDO.BBIPLPPPFFN != 0)
			{
				BBIPLPPPFFN = FAGMGGJEEDO.BBIPLPPPFFN;
			}
			DEICOOCKEOF.Add(FAGMGGJEEDO.DEICOOCKEOF);
		}
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (DLNMMODBIIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(DLNMMODBIIJ);
		}
		if (BBIPLPPPFFN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(BBIPLPPPFFN);
		}
		DEICOOCKEOF.WriteTo(PIDKCNDGKEF, PGDJHKCKKDK);
	}

	[DebuggerNonUserCode]
	public ICPCBDPEDKK Clone()
	{
		return new ICPCBDPEDKK(this);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				DLNMMODBIIJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				BBIPLPPPFFN = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
			case 34u:
				DEICOOCKEOF.AddEntriesFrom(NJLELAOLJLP, PGDJHKCKKDK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (DLNMMODBIIJ != 0)
		{
			num ^= DLNMMODBIIJ.GetHashCode();
		}
		if (BBIPLPPPFFN != 0)
		{
			num ^= BBIPLPPPFFN.GetHashCode();
		}
		return num ^ DEICOOCKEOF.GetHashCode();
	}

	[DebuggerNonUserCode]
	public ICPCBDPEDKK()
	{
	}

	[DebuggerNonUserCode]
	public ICPCBDPEDKK(ICPCBDPEDKK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		JCBGFDPAJJD = FAGMGGJEEDO.JCBGFDPAJJD;
		OCFEFLMNFDH = FAGMGGJEEDO.OCFEFLMNFDH;
		DEICOOCKEOF = FAGMGGJEEDO.DEICOOCKEOF.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(ICPCBDPEDKK FAGMGGJEEDO)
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
		if (DLNMMODBIIJ != FAGMGGJEEDO.DLNMMODBIIJ)
		{
			return false;
		}
		if (BBIPLPPPFFN != FAGMGGJEEDO.BBIPLPPPFFN)
		{
			return false;
		}
		if (!DEICOOCKEOF.Equals(FAGMGGJEEDO.DEICOOCKEOF))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ICPCBDPEDKK);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (DLNMMODBIIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DLNMMODBIIJ);
		}
		if (BBIPLPPPFFN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BBIPLPPPFFN);
		}
		return num + DEICOOCKEOF.CalculateSize(PGDJHKCKKDK);
	}
}
