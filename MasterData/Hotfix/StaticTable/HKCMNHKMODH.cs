using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class HKCMNHKMODH : FNJFJGIKAEC, IMessage<HKCMNHKMODH>, IMessage, IEquatable<HKCMNHKMODH>, IDeepCloneable<HKCMNHKMODH>
{
	private static readonly MessageParser<HKCMNHKMODH> MMNJJHHIGGP = new MessageParser<HKCMNHKMODH>(() => new HKCMNHKMODH());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BPBMDKKIOGI = 2;

	private string KPDECIFLAIF = "";

	public const int GGOECJMOCLC = 3;

	private JPKBLHJDOAI BIEBIKNGKIC;

	public const int LMCKPKHFNHA = 4;

	private static readonly FieldCodec<uint> FAIGHFBOAME = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> OCPCBPOGIEK = new RepeatedField<uint>();

	public const int GMIJBHMMJPH = 5;

	private uint JCBGFDPAJJD;

	[DebuggerNonUserCode]
	public static MessageParser<HKCMNHKMODH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ChapterAvgReflection.Descriptor.MessageTypes.get_Item(0);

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
	public string ELBLBLEOAMO
	{
		get
		{
			return KPDECIFLAIF;
		}
		set
		{
			KPDECIFLAIF = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> GMEBEJJFBAI => OCPCBPOGIEK;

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

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public string PGNDMJFOAJE => ELBLBLEOAMO;

	public JPKBLHJDOAI LOFOELMBDBM => MOLMKCBPIAH;

	public RepeatedField<uint> GILKJABBCCK => GMEBEJJFBAI;

	public uint INBEPFFJIJG => DLNMMODBIIJ;

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HKCMNHKMODH);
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
			case 18u:
				ELBLBLEOAMO = NJLELAOLJLP.ReadString();
				break;
			case 26u:
				if (BIEBIKNGKIC == null)
				{
					BIEBIKNGKIC = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(BIEBIKNGKIC);
				break;
			case 32u:
			case 34u:
				OCPCBPOGIEK.AddEntriesFrom(NJLELAOLJLP, FAIGHFBOAME);
				break;
			case 40u:
				DLNMMODBIIJ = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (ELBLBLEOAMO.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(ELBLBLEOAMO);
		}
		if (BIEBIKNGKIC != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MOLMKCBPIAH);
		}
		OCPCBPOGIEK.WriteTo(PIDKCNDGKEF, FAIGHFBOAME);
		if (DLNMMODBIIJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(DLNMMODBIIJ);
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
		if (ELBLBLEOAMO.Length != 0)
		{
			num ^= ELBLBLEOAMO.GetHashCode();
		}
		if (BIEBIKNGKIC != null)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		num ^= OCPCBPOGIEK.GetHashCode();
		if (DLNMMODBIIJ != 0)
		{
			num ^= DLNMMODBIIJ.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(HKCMNHKMODH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.ELBLBLEOAMO.Length != 0)
		{
			ELBLBLEOAMO = FAGMGGJEEDO.ELBLBLEOAMO;
		}
		if (FAGMGGJEEDO.BIEBIKNGKIC != null)
		{
			if (BIEBIKNGKIC == null)
			{
				BIEBIKNGKIC = new JPKBLHJDOAI();
			}
			MOLMKCBPIAH.MergeFrom(FAGMGGJEEDO.MOLMKCBPIAH);
		}
		OCPCBPOGIEK.Add(FAGMGGJEEDO.OCPCBPOGIEK);
		if (FAGMGGJEEDO.DLNMMODBIIJ != 0)
		{
			DLNMMODBIIJ = FAGMGGJEEDO.DLNMMODBIIJ;
		}
	}

	[DebuggerNonUserCode]
	public HKCMNHKMODH(HKCMNHKMODH FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		KPDECIFLAIF = FAGMGGJEEDO.KPDECIFLAIF;
		MOLMKCBPIAH = ((FAGMGGJEEDO.BIEBIKNGKIC != null) ? FAGMGGJEEDO.MOLMKCBPIAH.Clone() : null);
		OCPCBPOGIEK = FAGMGGJEEDO.OCPCBPOGIEK.Clone();
		JCBGFDPAJJD = FAGMGGJEEDO.JCBGFDPAJJD;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public HKCMNHKMODH Clone()
	{
		return new HKCMNHKMODH(this);
	}

	[DebuggerNonUserCode]
	public bool Equals(HKCMNHKMODH FAGMGGJEEDO)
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
		if (ELBLBLEOAMO != FAGMGGJEEDO.ELBLBLEOAMO)
		{
			return false;
		}
		if (!object.Equals(MOLMKCBPIAH, FAGMGGJEEDO.MOLMKCBPIAH))
		{
			return false;
		}
		if (!OCPCBPOGIEK.Equals(FAGMGGJEEDO.OCPCBPOGIEK))
		{
			return false;
		}
		if (DLNMMODBIIJ != FAGMGGJEEDO.DLNMMODBIIJ)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public HKCMNHKMODH()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (ELBLBLEOAMO.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(ELBLBLEOAMO);
		}
		if (BIEBIKNGKIC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOLMKCBPIAH);
		}
		num += OCPCBPOGIEK.CalculateSize(FAIGHFBOAME);
		if (DLNMMODBIIJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DLNMMODBIIJ);
		}
		return num;
	}
}
