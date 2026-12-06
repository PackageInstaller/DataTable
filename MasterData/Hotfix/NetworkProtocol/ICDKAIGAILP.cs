using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

[Obsolete]
public sealed class ICDKAIGAILP : IMessage<ICDKAIGAILP>, IMessage, IEquatable<ICDKAIGAILP>, IDeepCloneable<ICDKAIGAILP>, IBufferMessage, DJNHOCIIBMF
{
	private static readonly MessageParser<ICDKAIGAILP> MMNJJHHIGGP = new MessageParser<ICDKAIGAILP>(() => new ICDKAIGAILP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OGFNOKEKDIH = 2;

	private ANPEJKABBJA GDNGFBCAKMM;

	public const int LJCNCCECICA = 3;

	private static readonly MapField<uint, long>.Codec DALINNJAJPK = new MapField<uint, long>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt64(16u, 0L), 26u);

	private readonly MapField<uint, long> LEJNBOEHJKK = new MapField<uint, long>();

	public const int CKMNLFFDDCK = 4;

	private static readonly FieldCodec<uint> EKLGKPBNHAP = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> GPJILCIPOGN = new RepeatedField<uint>();

	public const int BMHLOFDJGAD = 5;

	private static readonly MapField<uint, long>.Codec NKDJKLBFNKD = new MapField<uint, long>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt64(16u, 0L), 42u);

	private readonly MapField<uint, long> ENNJPBOLDEB = new MapField<uint, long>();

	public const int HFFHBHBHFBE = 6;

	private static readonly MapField<uint, NGIGNMFJIPO>.Codec CACOBHBHKDK = new MapField<uint, NGIGNMFJIPO>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, NGIGNMFJIPO.IDHIIDONIOL), 50u);

	private readonly MapField<uint, NGIGNMFJIPO> LNHMGMMECPI = new MapField<uint, NGIGNMFJIPO>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<ICDKAIGAILP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(3);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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
	public ANPEJKABBJA HHBIILALFBA
	{
		get
		{
			return GDNGFBCAKMM;
		}
		set
		{
			GDNGFBCAKMM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, long> LNOMCIBJAMI => LEJNBOEHJKK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> EFGBCOKGEMD => GPJILCIPOGN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, long> ONAHILOCLMM => ENNJPBOLDEB;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, NGIGNMFJIPO> FGPDEGDPAOK => LNHMGMMECPI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ICDKAIGAILP Clone()
	{
		return new ICDKAIGAILP(this);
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
			case 18u:
				if (GDNGFBCAKMM == null)
				{
					HHBIILALFBA = new ANPEJKABBJA();
				}
				NJLELAOLJLP.ReadMessage(HHBIILALFBA);
				break;
			case 26u:
				LEJNBOEHJKK.AddEntriesFrom(ref NJLELAOLJLP, DALINNJAJPK);
				break;
			case 32u:
			case 34u:
				GPJILCIPOGN.AddEntriesFrom(ref NJLELAOLJLP, EKLGKPBNHAP);
				break;
			case 42u:
				ENNJPBOLDEB.AddEntriesFrom(ref NJLELAOLJLP, NKDJKLBFNKD);
				break;
			case 50u:
				LNHMGMMECPI.AddEntriesFrom(ref NJLELAOLJLP, CACOBHBHKDK);
				break;
			}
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
	public ICDKAIGAILP()
	{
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
		if (GDNGFBCAKMM != null)
		{
			num ^= HHBIILALFBA.GetHashCode();
		}
		num ^= LNOMCIBJAMI.GetHashCode();
		num ^= GPJILCIPOGN.GetHashCode();
		num ^= ONAHILOCLMM.GetHashCode();
		num ^= FGPDEGDPAOK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(ICDKAIGAILP FAGMGGJEEDO)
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
		if (!object.Equals(HHBIILALFBA, FAGMGGJEEDO.HHBIILALFBA))
		{
			return false;
		}
		if (!LNOMCIBJAMI.Equals(FAGMGGJEEDO.LNOMCIBJAMI))
		{
			return false;
		}
		if (!GPJILCIPOGN.Equals(FAGMGGJEEDO.GPJILCIPOGN))
		{
			return false;
		}
		if (!ONAHILOCLMM.Equals(FAGMGGJEEDO.ONAHILOCLMM))
		{
			return false;
		}
		if (!FGPDEGDPAOK.Equals(FAGMGGJEEDO.FGPDEGDPAOK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (GDNGFBCAKMM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HHBIILALFBA);
		}
		num += LEJNBOEHJKK.CalculateSize(DALINNJAJPK);
		num += GPJILCIPOGN.CalculateSize(EKLGKPBNHAP);
		num += ENNJPBOLDEB.CalculateSize(NKDJKLBFNKD);
		num += LNHMGMMECPI.CalculateSize(CACOBHBHKDK);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 29003u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(ICDKAIGAILP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.GDNGFBCAKMM != null)
		{
			if (GDNGFBCAKMM == null)
			{
				HHBIILALFBA = new ANPEJKABBJA();
			}
			HHBIILALFBA.MergeFrom(FAGMGGJEEDO.HHBIILALFBA);
		}
		LEJNBOEHJKK.Add(FAGMGGJEEDO.LEJNBOEHJKK);
		GPJILCIPOGN.Add(FAGMGGJEEDO.GPJILCIPOGN);
		ENNJPBOLDEB.Add(FAGMGGJEEDO.ENNJPBOLDEB);
		LNHMGMMECPI.Add(FAGMGGJEEDO.LNHMGMMECPI);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ICDKAIGAILP(ICDKAIGAILP FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		GDNGFBCAKMM = ((FAGMGGJEEDO.GDNGFBCAKMM != null) ? FAGMGGJEEDO.GDNGFBCAKMM.Clone() : null);
		LEJNBOEHJKK = FAGMGGJEEDO.LEJNBOEHJKK.Clone();
		GPJILCIPOGN = FAGMGGJEEDO.GPJILCIPOGN.Clone();
		ENNJPBOLDEB = FAGMGGJEEDO.ENNJPBOLDEB.Clone();
		LNHMGMMECPI = FAGMGGJEEDO.LNHMGMMECPI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (GDNGFBCAKMM != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(HHBIILALFBA);
		}
		LEJNBOEHJKK.WriteTo(ref PIDKCNDGKEF, DALINNJAJPK);
		GPJILCIPOGN.WriteTo(ref PIDKCNDGKEF, EKLGKPBNHAP);
		ENNJPBOLDEB.WriteTo(ref PIDKCNDGKEF, NKDJKLBFNKD);
		LNHMGMMECPI.WriteTo(ref PIDKCNDGKEF, CACOBHBHKDK);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ICDKAIGAILP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
