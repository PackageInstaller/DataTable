using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MFJHJKGPONG : FNJFJGIKAEC, IMessage<MFJHJKGPONG>, IMessage, IEquatable<MFJHJKGPONG>, IDeepCloneable<MFJHJKGPONG>
{
	private static readonly MessageParser<MFJHJKGPONG> MMNJJHHIGGP = new MessageParser<MFJHJKGPONG>(() => new MFJHJKGPONG());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CILIMEJFIJD = 2;

	private uint GLIELKLMPMO;

	public const int DDDIBKOKHKK = 3;

	private JPKBLHJDOAI CBEDEOEGADN;

	public const int BHPFJFFPECJ = 4;

	private static readonly FieldCodec<uint> MCDIKALDJOO = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> PKMBFANCHGJ = new RepeatedField<uint>();

	[DebuggerNonUserCode]
	public static MessageParser<MFJHJKGPONG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneRepositoryTagReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint EJINJNLEOFD
	{
		get
		{
			return GLIELKLMPMO;
		}
		set
		{
			GLIELKLMPMO = value;
		}
	}

	[DebuggerNonUserCode]
	public JPKBLHJDOAI GOLAOIABNFD
	{
		get
		{
			return CBEDEOEGADN;
		}
		set
		{
			CBEDEOEGADN = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> OLDFGCILFKA => PKMBFANCHGJ;

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint CKGCAOMHEGM => EJINJNLEOFD;

	public JPKBLHJDOAI FGEANDDHBBM => GOLAOIABNFD;

	public RepeatedField<uint> PFGLOFAEPCB => OLDFGCILFKA;

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (EJINJNLEOFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EJINJNLEOFD);
		}
		if (CBEDEOEGADN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GOLAOIABNFD);
		}
		return num + PKMBFANCHGJ.CalculateSize(MCDIKALDJOO);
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
				EJINJNLEOFD = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (CBEDEOEGADN == null)
				{
					CBEDEOEGADN = new JPKBLHJDOAI();
				}
				NJLELAOLJLP.ReadMessage(CBEDEOEGADN);
				break;
			case 32u:
			case 34u:
				PKMBFANCHGJ.AddEntriesFrom(NJLELAOLJLP, MCDIKALDJOO);
				break;
			}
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
		if (EJINJNLEOFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(EJINJNLEOFD);
		}
		if (CBEDEOEGADN != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(GOLAOIABNFD);
		}
		PKMBFANCHGJ.WriteTo(PIDKCNDGKEF, MCDIKALDJOO);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MFJHJKGPONG);
	}

	[DebuggerNonUserCode]
	public bool Equals(MFJHJKGPONG FAGMGGJEEDO)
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
		if (EJINJNLEOFD != FAGMGGJEEDO.EJINJNLEOFD)
		{
			return false;
		}
		if (!object.Equals(GOLAOIABNFD, FAGMGGJEEDO.GOLAOIABNFD))
		{
			return false;
		}
		if (!PKMBFANCHGJ.Equals(FAGMGGJEEDO.PKMBFANCHGJ))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public MFJHJKGPONG()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (EJINJNLEOFD != 0)
		{
			num ^= EJINJNLEOFD.GetHashCode();
		}
		if (CBEDEOEGADN != null)
		{
			num ^= GOLAOIABNFD.GetHashCode();
		}
		return num ^ PKMBFANCHGJ.GetHashCode();
	}

	[DebuggerNonUserCode]
	public MFJHJKGPONG Clone()
	{
		return new MFJHJKGPONG(this);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MFJHJKGPONG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.EJINJNLEOFD != 0)
		{
			EJINJNLEOFD = FAGMGGJEEDO.EJINJNLEOFD;
		}
		if (FAGMGGJEEDO.CBEDEOEGADN != null)
		{
			if (CBEDEOEGADN == null)
			{
				CBEDEOEGADN = new JPKBLHJDOAI();
			}
			GOLAOIABNFD.MergeFrom(FAGMGGJEEDO.GOLAOIABNFD);
		}
		PKMBFANCHGJ.Add(FAGMGGJEEDO.PKMBFANCHGJ);
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public MFJHJKGPONG(MFJHJKGPONG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GLIELKLMPMO = FAGMGGJEEDO.GLIELKLMPMO;
		GOLAOIABNFD = ((FAGMGGJEEDO.CBEDEOEGADN != null) ? FAGMGGJEEDO.GOLAOIABNFD.Clone() : null);
		PKMBFANCHGJ = FAGMGGJEEDO.PKMBFANCHGJ.Clone();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
