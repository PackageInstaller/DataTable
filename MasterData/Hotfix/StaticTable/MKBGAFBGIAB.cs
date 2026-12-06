using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class MKBGAFBGIAB : FNJFJGIKAEC, IMessage<MKBGAFBGIAB>, IMessage, IEquatable<MKBGAFBGIAB>, IDeepCloneable<MKBGAFBGIAB>
{
	private static readonly MessageParser<MKBGAFBGIAB> MMNJJHHIGGP = new MessageParser<MKBGAFBGIAB>(() => new MKBGAFBGIAB());

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int OAMMKNCADJE = 2;

	private uint PGOGCPKLLBN;

	public const int MBKDANLEPDK = 3;

	private static readonly FieldCodec<uint> ACDMCCKALPC = FieldCodec.ForUInt32(26u);

	private readonly RepeatedField<uint> GCMIOPOCHGH = new RepeatedField<uint>();

	public const int OCGHPKAEPFL = 4;

	private static readonly FieldCodec<int> JJKLBOGEAAA = FieldCodec.ForInt32(34u);

	private readonly RepeatedField<int> AADOIBGMNHK = new RepeatedField<int>();

	public const int GGKFBHKANLA = 5;

	private uint ANIGEPFCIAD;

	[DebuggerNonUserCode]
	public static MessageParser<MKBGAFBGIAB> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => PolarityPromoteReflection.Descriptor.MessageTypes.get_Item(0);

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
	public uint MMIHGADEBCP
	{
		get
		{
			return PGOGCPKLLBN;
		}
		set
		{
			PGOGCPKLLBN = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<uint> NLCEOGLCJCH => GCMIOPOCHGH;

	[DebuggerNonUserCode]
	public RepeatedField<int> DNKINNAGKKE => AADOIBGMNHK;

	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	public uint IHCHOJFOAAJ => BJHIGAPDGBP;

	public uint BHDAIOOLJEF => MMIHGADEBCP;

	public RepeatedField<uint> PAPJDGEPNMB => NLCEOGLCJCH;

	public RepeatedField<int> IMBDBDFDNLH => DNKINNAGKKE;

	public uint JJDBINEHHEK => CBLHHMLLKCE;

	[DebuggerNonUserCode]
	public bool Equals(MKBGAFBGIAB FAGMGGJEEDO)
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
		if (MMIHGADEBCP != FAGMGGJEEDO.MMIHGADEBCP)
		{
			return false;
		}
		if (!GCMIOPOCHGH.Equals(FAGMGGJEEDO.GCMIOPOCHGH))
		{
			return false;
		}
		if (!AADOIBGMNHK.Equals(FAGMGGJEEDO.AADOIBGMNHK))
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MMIHGADEBCP != 0)
		{
			num ^= MMIHGADEBCP.GetHashCode();
		}
		num ^= GCMIOPOCHGH.GetHashCode();
		num ^= AADOIBGMNHK.GetHashCode();
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (MMIHGADEBCP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MMIHGADEBCP);
		}
		GCMIOPOCHGH.WriteTo(PIDKCNDGKEF, ACDMCCKALPC);
		AADOIBGMNHK.WriteTo(PIDKCNDGKEF, JJKLBOGEAAA);
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (MMIHGADEBCP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MMIHGADEBCP);
		}
		num += GCMIOPOCHGH.CalculateSize(ACDMCCKALPC);
		num += AADOIBGMNHK.CalculateSize(JJKLBOGEAAA);
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		return num;
	}

	[DebuggerNonUserCode]
	public MKBGAFBGIAB(MKBGAFBGIAB FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		PGOGCPKLLBN = FAGMGGJEEDO.PGOGCPKLLBN;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH.Clone();
		AADOIBGMNHK = FAGMGGJEEDO.AADOIBGMNHK.Clone();
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(MKBGAFBGIAB FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
			{
				BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
			}
			if (FAGMGGJEEDO.MMIHGADEBCP != 0)
			{
				MMIHGADEBCP = FAGMGGJEEDO.MMIHGADEBCP;
			}
			GCMIOPOCHGH.Add(FAGMGGJEEDO.GCMIOPOCHGH);
			AADOIBGMNHK.Add(FAGMGGJEEDO.AADOIBGMNHK);
			if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
			{
				CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
			}
		}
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
				MMIHGADEBCP = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
			case 26u:
				GCMIOPOCHGH.AddEntriesFrom(NJLELAOLJLP, ACDMCCKALPC);
				break;
			case 32u:
			case 34u:
				AADOIBGMNHK.AddEntriesFrom(NJLELAOLJLP, JJKLBOGEAAA);
				break;
			case 40u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	public override long GetID()
	{
		return BJHIGAPDGBP;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public MKBGAFBGIAB Clone()
	{
		return new MKBGAFBGIAB(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as MKBGAFBGIAB);
	}

	[DebuggerNonUserCode]
	public MKBGAFBGIAB()
	{
	}
}
