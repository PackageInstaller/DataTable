using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class CLMHBFJCHPH : IMessage<CLMHBFJCHPH>, IMessage, IEquatable<CLMHBFJCHPH>, IDeepCloneable<CLMHBFJCHPH>, IBufferMessage, DJNHOCIIBMF
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class BKKMHJKDGPG
	{
		public sealed class ODAKJEIPEDE : IMessage<ODAKJEIPEDE>, IMessage, IEquatable<ODAKJEIPEDE>, IDeepCloneable<ODAKJEIPEDE>, IBufferMessage
		{
			private static readonly MessageParser<ODAKJEIPEDE> MMNJJHHIGGP = new MessageParser<ODAKJEIPEDE>(() => new ODAKJEIPEDE());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int EBFJIKCJFOD = 2;

			private uint JPKHHBEPBNO;

			public const int ALLFMMKEGPC = 3;

			private long OLGJPOIBPMM;

			public const int PGMKJJLIDKN = 4;

			private long NCMKPEIOGBH;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<ODAKJEIPEDE> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => CLMHBFJCHPH.AJBGJDMNCDO.NestedTypes.get_Item(0);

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
			public uint GAGFDKCIFKI
			{
				get
				{
					return JPKHHBEPBNO;
				}
				set
				{
					JPKHHBEPBNO = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long INGKKACELNO
			{
				get
				{
					return OLGJPOIBPMM;
				}
				set
				{
					OLGJPOIBPMM = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long ONICPOLHFEP
			{
				get
				{
					return NCMKPEIOGBH;
				}
				set
				{
					NCMKPEIOGBH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ODAKJEIPEDE(ODAKJEIPEDE FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				JPKHHBEPBNO = FAGMGGJEEDO.JPKHHBEPBNO;
				OLGJPOIBPMM = FAGMGGJEEDO.OLGJPOIBPMM;
				NCMKPEIOGBH = FAGMGGJEEDO.NCMKPEIOGBH;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (GAGFDKCIFKI != 0)
				{
					num ^= GAGFDKCIFKI.GetHashCode();
				}
				if (INGKKACELNO != 0L)
				{
					num ^= INGKKACELNO.GetHashCode();
				}
				if (ONICPOLHFEP != 0L)
				{
					num ^= ONICPOLHFEP.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
				}
				if (GAGFDKCIFKI != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(GAGFDKCIFKI);
				}
				if (INGKKACELNO != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(INGKKACELNO);
				}
				if (ONICPOLHFEP != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(ONICPOLHFEP);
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
						GAGFDKCIFKI = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						INGKKACELNO = NJLELAOLJLP.ReadInt64();
						break;
					case 32u:
						ONICPOLHFEP = NJLELAOLJLP.ReadInt64();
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(ODAKJEIPEDE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					if (FAGMGGJEEDO.GAGFDKCIFKI != 0)
					{
						GAGFDKCIFKI = FAGMGGJEEDO.GAGFDKCIFKI;
					}
					if (FAGMGGJEEDO.INGKKACELNO != 0L)
					{
						INGKKACELNO = FAGMGGJEEDO.INGKKACELNO;
					}
					if (FAGMGGJEEDO.ONICPOLHFEP != 0L)
					{
						ONICPOLHFEP = FAGMGGJEEDO.ONICPOLHFEP;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(ODAKJEIPEDE FAGMGGJEEDO)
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
				if (GAGFDKCIFKI != FAGMGGJEEDO.GAGFDKCIFKI)
				{
					return false;
				}
				if (INGKKACELNO != FAGMGGJEEDO.INGKKACELNO)
				{
					return false;
				}
				if (ONICPOLHFEP != FAGMGGJEEDO.ONICPOLHFEP)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (GAGFDKCIFKI != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(GAGFDKCIFKI);
				}
				if (INGKKACELNO != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteInt64(INGKKACELNO);
				}
				if (ONICPOLHFEP != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteInt64(ONICPOLHFEP);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as ODAKJEIPEDE);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ODAKJEIPEDE Clone()
			{
				return new ODAKJEIPEDE(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ODAKJEIPEDE()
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
		}
	}

	private static readonly MessageParser<CLMHBFJCHPH> MMNJJHHIGGP = new MessageParser<CLMHBFJCHPH>(() => new CLMHBFJCHPH());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NGFJFJBKIEE = 1;

	private static readonly FieldCodec<uint> ABEIPOGBEFD = FieldCodec.ForUInt32(10u);

	private readonly RepeatedField<uint> FAFPEDKBFJB = new RepeatedField<uint>();

	public const int NKJMEADJGBI = 2;

	private static readonly FieldCodec<BKKMHJKDGPG.ODAKJEIPEDE> FFDGGADHAIL = FieldCodec.ForMessage(18u, BKKMHJKDGPG.ODAKJEIPEDE.IDHIIDONIOL);

	private readonly RepeatedField<BKKMHJKDGPG.ODAKJEIPEDE> GKDAAEHKNDA = new RepeatedField<BKKMHJKDGPG.ODAKJEIPEDE>();

	public const int CNBDLGDAEPA = 3;

	private bool HKOJMJHEFHM;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<CLMHBFJCHPH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => SystemReflection.Descriptor.MessageTypes.get_Item(86);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> HLDHDAEBLLE => FAFPEDKBFJB;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<BKKMHJKDGPG.ODAKJEIPEDE> AANNPDJKDCL => GKDAAEHKNDA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool GDHOGOBBAPD
	{
		get
		{
			return HKOJMJHEFHM;
		}
		set
		{
			HKOJMJHEFHM = value;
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		FAFPEDKBFJB.WriteTo(ref PIDKCNDGKEF, ABEIPOGBEFD);
		GKDAAEHKNDA.WriteTo(ref PIDKCNDGKEF, FFDGGADHAIL);
		if (GDHOGOBBAPD)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(GDHOGOBBAPD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CLMHBFJCHPH()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CLMHBFJCHPH(CLMHBFJCHPH FAGMGGJEEDO)
		: this()
	{
		FAFPEDKBFJB = FAGMGGJEEDO.FAFPEDKBFJB.Clone();
		GKDAAEHKNDA = FAGMGGJEEDO.GKDAAEHKNDA.Clone();
		HKOJMJHEFHM = FAGMGGJEEDO.HKOJMJHEFHM;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= FAFPEDKBFJB.GetHashCode();
		num ^= GKDAAEHKNDA.GetHashCode();
		if (GDHOGOBBAPD)
		{
			num ^= GDHOGOBBAPD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CLMHBFJCHPH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			FAFPEDKBFJB.Add(FAGMGGJEEDO.FAFPEDKBFJB);
			GKDAAEHKNDA.Add(FAGMGGJEEDO.GKDAAEHKNDA);
			if (FAGMGGJEEDO.GDHOGOBBAPD)
			{
				GDHOGOBBAPD = FAGMGGJEEDO.GDHOGOBBAPD;
			}
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 10158u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += FAFPEDKBFJB.CalculateSize(ABEIPOGBEFD);
		num += GKDAAEHKNDA.CalculateSize(FFDGGADHAIL);
		if (GDHOGOBBAPD)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CLMHBFJCHPH Clone()
	{
		return new CLMHBFJCHPH(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(CLMHBFJCHPH FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!FAFPEDKBFJB.Equals(FAGMGGJEEDO.FAFPEDKBFJB))
		{
			return false;
		}
		if (!GKDAAEHKNDA.Equals(FAGMGGJEEDO.GKDAAEHKNDA))
		{
			return false;
		}
		if (GDHOGOBBAPD != FAGMGGJEEDO.GDHOGOBBAPD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CLMHBFJCHPH);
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
			case 10u:
				FAFPEDKBFJB.AddEntriesFrom(ref NJLELAOLJLP, ABEIPOGBEFD);
				break;
			case 18u:
				GKDAAEHKNDA.AddEntriesFrom(ref NJLELAOLJLP, FFDGGADHAIL);
				break;
			case 24u:
				GDHOGOBBAPD = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}
}
