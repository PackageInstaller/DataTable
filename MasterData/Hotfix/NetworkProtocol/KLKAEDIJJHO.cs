using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KLKAEDIJJHO : IMessage<KLKAEDIJJHO>, IMessage, IEquatable<KLKAEDIJJHO>, IDeepCloneable<KLKAEDIJJHO>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class ODKOAFFGHMC
	{
		public enum INMIMOIPCHE
		{
			[OriginalName("None")]
			None,
			[OriginalName("SlgSkill")]
			SlgSkill,
			[OriginalName("DzBuff")]
			DzBuff
		}

		public sealed class OFIHFDJMFGE : IMessage<OFIHFDJMFGE>, IMessage, IEquatable<OFIHFDJMFGE>, IDeepCloneable<OFIHFDJMFGE>, IBufferMessage
		{
			private static readonly MessageParser<OFIHFDJMFGE> MMNJJHHIGGP = new MessageParser<OFIHFDJMFGE>(() => new OFIHFDJMFGE());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int OCGHPKAEPFL = 2;

			private int AADOIBGMNHK;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<OFIHFDJMFGE> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => KLKAEDIJJHO.AJBGJDMNCDO.NestedTypes.get_Item(0);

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
			public int DNKINNAGKKE
			{
				get
				{
					return AADOIBGMNHK;
				}
				set
				{
					AADOIBGMNHK = value;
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
				if (DNKINNAGKKE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt32(DNKINNAGKKE);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(OFIHFDJMFGE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					if (FAGMGGJEEDO.DNKINNAGKKE != 0)
					{
						DNKINNAGKKE = FAGMGGJEEDO.DNKINNAGKKE;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OFIHFDJMFGE()
			{
				if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
				{
					/*Error: Invalid branch target*/;
				}
				if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
				{
					/*Error: Invalid branch target*/;
				}
				_ = 4;
				/*Error: End of method reached without returning.*/;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as OFIHFDJMFGE);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public OFIHFDJMFGE(OFIHFDJMFGE FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				AADOIBGMNHK = FAGMGGJEEDO.AADOIBGMNHK;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public OFIHFDJMFGE Clone()
			{
				return new OFIHFDJMFGE(this);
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
				if (DNKINNAGKKE != 0)
				{
					num ^= DNKINNAGKKE.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(OFIHFDJMFGE FAGMGGJEEDO)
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
				if (DNKINNAGKKE != FAGMGGJEEDO.DNKINNAGKKE)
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
				if (DNKINNAGKKE != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(DNKINNAGKKE);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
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
					case 8u:
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						DNKINNAGKKE = NJLELAOLJLP.ReadInt32();
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<KLKAEDIJJHO> MMNJJHHIGGP = new MessageParser<KLKAEDIJJHO>(() => new KLKAEDIJJHO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private ulong NAJBBPEDLOM;

	public const int DCPNIIOJOCH = 2;

	private uint APNMEOPBCKI;

	public const int IEDKFAIIGKH = 5;

	private bool LNJJPEFOBKE;

	public const int GCMBLDBBEOK = 3;

	private ODKOAFFGHMC.OFIHFDJMFGE BJJPKLMEBNM;

	public const int MPGEFGMHHNC = 4;

	private static readonly FieldCodec<ODKOAFFGHMC.OFIHFDJMFGE> IKEANDBDBDF = FieldCodec.ForMessage(34u, ODKOAFFGHMC.OFIHFDJMFGE.IDHIIDONIOL);

	private readonly RepeatedField<ODKOAFFGHMC.OFIHFDJMFGE> JAJMMJFKIME = new RepeatedField<ODKOAFFGHMC.OFIHFDJMFGE>();

	public const int KFIJLJJIPEB = 6;

	private uint KJKNPOJFOLO;

	public const int DCDAKEPKDCK = 7;

	private uint ELJNBFPIOIC;

	public const int GLOOKIMDFFD = 8;

	private uint BDOKJNHPAPO;

	public const int EDLEBJMKMNN = 9;

	private uint DJBDMNKDIMO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KLKAEDIJJHO> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneSystemReflection.Descriptor.MessageTypes.get_Item(26);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong BJHIGAPDGBP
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
	public uint MCGAGLHLLPG
	{
		get
		{
			return APNMEOPBCKI;
		}
		set
		{
			APNMEOPBCKI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool AEKKIFDNCHB
	{
		get
		{
			return LNJJPEFOBKE;
		}
		set
		{
			LNJJPEFOBKE = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ODKOAFFGHMC.OFIHFDJMFGE LAFACBHMNLE
	{
		get
		{
			return BJJPKLMEBNM;
		}
		set
		{
			BJJPKLMEBNM = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<ODKOAFFGHMC.OFIHFDJMFGE> EOKPMGMDBOD => JAJMMJFKIME;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MFGEMKCAMEP
	{
		get
		{
			return KJKNPOJFOLO;
		}
		set
		{
			KJKNPOJFOLO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint IIMDPODCHLB
	{
		get
		{
			return ELJNBFPIOIC;
		}
		set
		{
			ELJNBFPIOIC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DCMHLPFKDCA
	{
		get
		{
			return BDOKJNHPAPO;
		}
		set
		{
			BDOKJNHPAPO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BPFKEFLPGAN
	{
		get
		{
			return DJBDMNKDIMO;
		}
		set
		{
			DJBDMNKDIMO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(KLKAEDIJJHO FAGMGGJEEDO)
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
		if (MCGAGLHLLPG != FAGMGGJEEDO.MCGAGLHLLPG)
		{
			return false;
		}
		if (AEKKIFDNCHB != FAGMGGJEEDO.AEKKIFDNCHB)
		{
			return false;
		}
		if (!object.Equals(LAFACBHMNLE, FAGMGGJEEDO.LAFACBHMNLE))
		{
			return false;
		}
		if (!JAJMMJFKIME.Equals(FAGMGGJEEDO.JAJMMJFKIME))
		{
			return false;
		}
		if (MFGEMKCAMEP != FAGMGGJEEDO.MFGEMKCAMEP)
		{
			return false;
		}
		if (IIMDPODCHLB != FAGMGGJEEDO.IIMDPODCHLB)
		{
			return false;
		}
		if (DCMHLPFKDCA != FAGMGGJEEDO.DCMHLPFKDCA)
		{
			return false;
		}
		if (BPFKEFLPGAN != FAGMGGJEEDO.BPFKEFLPGAN)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KLKAEDIJJHO);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KLKAEDIJJHO(KLKAEDIJJHO FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		APNMEOPBCKI = FAGMGGJEEDO.APNMEOPBCKI;
		LNJJPEFOBKE = FAGMGGJEEDO.LNJJPEFOBKE;
		BJJPKLMEBNM = ((FAGMGGJEEDO.BJJPKLMEBNM != null) ? FAGMGGJEEDO.BJJPKLMEBNM.Clone() : null);
		JAJMMJFKIME = FAGMGGJEEDO.JAJMMJFKIME.Clone();
		KJKNPOJFOLO = FAGMGGJEEDO.KJKNPOJFOLO;
		ELJNBFPIOIC = FAGMGGJEEDO.ELJNBFPIOIC;
		BDOKJNHPAPO = FAGMGGJEEDO.BDOKJNHPAPO;
		DJBDMNKDIMO = FAGMGGJEEDO.DJBDMNKDIMO;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 8u:
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt64();
				break;
			case 16u:
				MCGAGLHLLPG = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (BJJPKLMEBNM == null)
				{
					LAFACBHMNLE = new ODKOAFFGHMC.OFIHFDJMFGE();
				}
				NJLELAOLJLP.ReadMessage(LAFACBHMNLE);
				break;
			case 34u:
				JAJMMJFKIME.AddEntriesFrom(ref NJLELAOLJLP, IKEANDBDBDF);
				break;
			case 40u:
				AEKKIFDNCHB = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
				MFGEMKCAMEP = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				IIMDPODCHLB = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				DCMHLPFKDCA = NJLELAOLJLP.ReadUInt32();
				break;
			case 72u:
				BPFKEFLPGAN = NJLELAOLJLP.ReadUInt32();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(KLKAEDIJJHO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.MCGAGLHLLPG != 0)
		{
			MCGAGLHLLPG = FAGMGGJEEDO.MCGAGLHLLPG;
		}
		if (FAGMGGJEEDO.AEKKIFDNCHB)
		{
			AEKKIFDNCHB = FAGMGGJEEDO.AEKKIFDNCHB;
		}
		if (FAGMGGJEEDO.BJJPKLMEBNM != null)
		{
			if (BJJPKLMEBNM == null)
			{
				LAFACBHMNLE = new ODKOAFFGHMC.OFIHFDJMFGE();
			}
			LAFACBHMNLE.MergeFrom(FAGMGGJEEDO.LAFACBHMNLE);
		}
		JAJMMJFKIME.Add(FAGMGGJEEDO.JAJMMJFKIME);
		if (FAGMGGJEEDO.MFGEMKCAMEP != 0)
		{
			MFGEMKCAMEP = FAGMGGJEEDO.MFGEMKCAMEP;
		}
		if (FAGMGGJEEDO.IIMDPODCHLB != 0)
		{
			IIMDPODCHLB = FAGMGGJEEDO.IIMDPODCHLB;
		}
		if (FAGMGGJEEDO.DCMHLPFKDCA != 0)
		{
			DCMHLPFKDCA = FAGMGGJEEDO.DCMHLPFKDCA;
		}
		if (FAGMGGJEEDO.BPFKEFLPGAN != 0)
		{
			BPFKEFLPGAN = FAGMGGJEEDO.BPFKEFLPGAN;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0L)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (MCGAGLHLLPG != 0)
		{
			num ^= MCGAGLHLLPG.GetHashCode();
		}
		if (AEKKIFDNCHB)
		{
			num ^= AEKKIFDNCHB.GetHashCode();
		}
		if (BJJPKLMEBNM != null)
		{
			num ^= LAFACBHMNLE.GetHashCode();
		}
		num ^= JAJMMJFKIME.GetHashCode();
		if (MFGEMKCAMEP != 0)
		{
			num ^= MFGEMKCAMEP.GetHashCode();
		}
		if (IIMDPODCHLB != 0)
		{
			num ^= IIMDPODCHLB.GetHashCode();
		}
		if (DCMHLPFKDCA != 0)
		{
			num ^= DCMHLPFKDCA.GetHashCode();
		}
		if (BPFKEFLPGAN != 0)
		{
			num ^= BPFKEFLPGAN.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(BJHIGAPDGBP);
		}
		if (MCGAGLHLLPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(MCGAGLHLLPG);
		}
		if (BJJPKLMEBNM != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(LAFACBHMNLE);
		}
		JAJMMJFKIME.WriteTo(ref PIDKCNDGKEF, IKEANDBDBDF);
		if (AEKKIFDNCHB)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(AEKKIFDNCHB);
		}
		if (MFGEMKCAMEP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(MFGEMKCAMEP);
		}
		if (IIMDPODCHLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(IIMDPODCHLB);
		}
		if (DCMHLPFKDCA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteUInt32(DCMHLPFKDCA);
		}
		if (BPFKEFLPGAN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(BPFKEFLPGAN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(BJHIGAPDGBP);
		}
		if (MCGAGLHLLPG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCGAGLHLLPG);
		}
		if (AEKKIFDNCHB)
		{
			num += 2;
		}
		if (BJJPKLMEBNM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LAFACBHMNLE);
		}
		num += JAJMMJFKIME.CalculateSize(IKEANDBDBDF);
		if (MFGEMKCAMEP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MFGEMKCAMEP);
		}
		if (IIMDPODCHLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IIMDPODCHLB);
		}
		if (DCMHLPFKDCA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DCMHLPFKDCA);
		}
		if (BPFKEFLPGAN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BPFKEFLPGAN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KLKAEDIJJHO()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KLKAEDIJJHO Clone()
	{
		return new KLKAEDIJJHO(this);
	}
}
