using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class ENEJONPGABA : IMessage<ENEJONPGABA>, IMessage, IEquatable<ENEJONPGABA>, IDeepCloneable<ENEJONPGABA>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class DAIPJJAJCCM
	{
		public enum HOMFLCFAOPB
		{
			[OriginalName("None")]
			None,
			[OriginalName("Rank_Normal")]
			RankNormal,
			[OriginalName("Rank_FullCombo")]
			RankFullCombo,
			[OriginalName("Rank_AllPerfect")]
			RankAllPerfect
		}

		public sealed class LBAHKDHADOM : IMessage<LBAHKDHADOM>, IMessage, IEquatable<LBAHKDHADOM>, IDeepCloneable<LBAHKDHADOM>, IBufferMessage
		{
			private static readonly MessageParser<LBAHKDHADOM> MMNJJHHIGGP = new MessageParser<LBAHKDHADOM>(() => new LBAHKDHADOM());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LEBGMIDHPCK = 1;

			private bool KJDAGIOCGEO;

			public const int IIKELDLOOFM = 2;

			private bool IHHBEMMENOH;

			public const int LEPEBGPPIHA = 4;

			private uint PHGIBNINHOG;

			public const int JHNFLJGMLJN = 5;

			private uint OCCELBOOKHD;

			public const int EAJAAJCJIPE = 6;

			private uint JAGCAKOHMGF;

			public const int MIFFBILCDDE = 7;

			private uint IAHMDEBMCGO;

			public const int JDAAEICCDFI = 8;

			private HOMFLCFAOPB JOHKIDNFCNG;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<LBAHKDHADOM> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => ENEJONPGABA.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool DEKFDKHELHK
			{
				get
				{
					return KJDAGIOCGEO;
				}
				set
				{
					KJDAGIOCGEO = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool IDHNKHMOEHN
			{
				get
				{
					return IHHBEMMENOH;
				}
				set
				{
					IHHBEMMENOH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint JPHBINHCMEL
			{
				get
				{
					return PHGIBNINHOG;
				}
				set
				{
					PHGIBNINHOG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint FHGFCABIMMN
			{
				get
				{
					return OCCELBOOKHD;
				}
				set
				{
					OCCELBOOKHD = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint BMEIDPOBFAE
			{
				get
				{
					return JAGCAKOHMGF;
				}
				set
				{
					JAGCAKOHMGF = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint OAOIPMFIBMJ
			{
				get
				{
					return IAHMDEBMCGO;
				}
				set
				{
					IAHMDEBMCGO = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public HOMFLCFAOPB FFIPOIFKPHB
			{
				get
				{
					return JOHKIDNFCNG;
				}
				set
				{
					JOHKIDNFCNG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (DEKFDKHELHK)
				{
					num ^= DEKFDKHELHK.GetHashCode();
				}
				if (IDHNKHMOEHN)
				{
					num ^= IDHNKHMOEHN.GetHashCode();
				}
				if (JPHBINHCMEL != 0)
				{
					num ^= JPHBINHCMEL.GetHashCode();
				}
				if (FHGFCABIMMN != 0)
				{
					num ^= FHGFCABIMMN.GetHashCode();
				}
				if (BMEIDPOBFAE != 0)
				{
					num ^= BMEIDPOBFAE.GetHashCode();
				}
				if (OAOIPMFIBMJ != 0)
				{
					num ^= OAOIPMFIBMJ.GetHashCode();
				}
				if (FFIPOIFKPHB != HOMFLCFAOPB.None)
				{
					num ^= FFIPOIFKPHB.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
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
						DEKFDKHELHK = NJLELAOLJLP.ReadBool();
						break;
					case 16u:
						IDHNKHMOEHN = NJLELAOLJLP.ReadBool();
						break;
					case 32u:
						JPHBINHCMEL = NJLELAOLJLP.ReadUInt32();
						break;
					case 40u:
						FHGFCABIMMN = NJLELAOLJLP.ReadUInt32();
						break;
					case 48u:
						BMEIDPOBFAE = NJLELAOLJLP.ReadUInt32();
						break;
					case 56u:
						OAOIPMFIBMJ = NJLELAOLJLP.ReadUInt32();
						break;
					case 64u:
						FFIPOIFKPHB = (HOMFLCFAOPB)NJLELAOLJLP.ReadEnum();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as LBAHKDHADOM);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LBAHKDHADOM Clone()
			{
				return new LBAHKDHADOM(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LBAHKDHADOM()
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
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(LBAHKDHADOM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (DEKFDKHELHK != FAGMGGJEEDO.DEKFDKHELHK)
				{
					return false;
				}
				if (IDHNKHMOEHN != FAGMGGJEEDO.IDHNKHMOEHN)
				{
					return false;
				}
				if (JPHBINHCMEL != FAGMGGJEEDO.JPHBINHCMEL)
				{
					return false;
				}
				if (FHGFCABIMMN != FAGMGGJEEDO.FHGFCABIMMN)
				{
					return false;
				}
				if (BMEIDPOBFAE != FAGMGGJEEDO.BMEIDPOBFAE)
				{
					return false;
				}
				if (OAOIPMFIBMJ != FAGMGGJEEDO.OAOIPMFIBMJ)
				{
					return false;
				}
				if (FFIPOIFKPHB != FAGMGGJEEDO.FFIPOIFKPHB)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(LBAHKDHADOM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.DEKFDKHELHK)
					{
						DEKFDKHELHK = FAGMGGJEEDO.DEKFDKHELHK;
					}
					if (FAGMGGJEEDO.IDHNKHMOEHN)
					{
						IDHNKHMOEHN = FAGMGGJEEDO.IDHNKHMOEHN;
					}
					if (FAGMGGJEEDO.JPHBINHCMEL != 0)
					{
						JPHBINHCMEL = FAGMGGJEEDO.JPHBINHCMEL;
					}
					if (FAGMGGJEEDO.FHGFCABIMMN != 0)
					{
						FHGFCABIMMN = FAGMGGJEEDO.FHGFCABIMMN;
					}
					if (FAGMGGJEEDO.BMEIDPOBFAE != 0)
					{
						BMEIDPOBFAE = FAGMGGJEEDO.BMEIDPOBFAE;
					}
					if (FAGMGGJEEDO.OAOIPMFIBMJ != 0)
					{
						OAOIPMFIBMJ = FAGMGGJEEDO.OAOIPMFIBMJ;
					}
					if (FAGMGGJEEDO.FFIPOIFKPHB != HOMFLCFAOPB.None)
					{
						FFIPOIFKPHB = FAGMGGJEEDO.FFIPOIFKPHB;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LBAHKDHADOM(LBAHKDHADOM FAGMGGJEEDO)
				: this()
			{
				KJDAGIOCGEO = FAGMGGJEEDO.KJDAGIOCGEO;
				IHHBEMMENOH = FAGMGGJEEDO.IHHBEMMENOH;
				PHGIBNINHOG = FAGMGGJEEDO.PHGIBNINHOG;
				OCCELBOOKHD = FAGMGGJEEDO.OCCELBOOKHD;
				JAGCAKOHMGF = FAGMGGJEEDO.JAGCAKOHMGF;
				IAHMDEBMCGO = FAGMGGJEEDO.IAHMDEBMCGO;
				JOHKIDNFCNG = FAGMGGJEEDO.JOHKIDNFCNG;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (DEKFDKHELHK)
				{
					num += 2;
				}
				if (IDHNKHMOEHN)
				{
					num += 2;
				}
				if (JPHBINHCMEL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(JPHBINHCMEL);
				}
				if (FHGFCABIMMN != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(FHGFCABIMMN);
				}
				if (BMEIDPOBFAE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BMEIDPOBFAE);
				}
				if (OAOIPMFIBMJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OAOIPMFIBMJ);
				}
				if (FFIPOIFKPHB != HOMFLCFAOPB.None)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)FFIPOIFKPHB);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (DEKFDKHELHK)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteBool(DEKFDKHELHK);
				}
				if (IDHNKHMOEHN)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteBool(IDHNKHMOEHN);
				}
				if (JPHBINHCMEL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(JPHBINHCMEL);
				}
				if (FHGFCABIMMN != 0)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteUInt32(FHGFCABIMMN);
				}
				if (BMEIDPOBFAE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(48);
					PIDKCNDGKEF.WriteUInt32(BMEIDPOBFAE);
				}
				if (OAOIPMFIBMJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(56);
					PIDKCNDGKEF.WriteUInt32(OAOIPMFIBMJ);
				}
				if (FFIPOIFKPHB != HOMFLCFAOPB.None)
				{
					PIDKCNDGKEF.WriteRawTag(64);
					PIDKCNDGKEF.WriteEnum((int)FFIPOIFKPHB);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}
		}
	}

	private static readonly MessageParser<ENEJONPGABA> MMNJJHHIGGP = new MessageParser<ENEJONPGABA>(() => new ENEJONPGABA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int GMHIEDPKOLI = 1;

	private static readonly MapField<uint, DAIPJJAJCCM.LBAHKDHADOM>.Codec EAHHHEENIIJ = new MapField<uint, DAIPJJAJCCM.LBAHKDHADOM>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, DAIPJJAJCCM.LBAHKDHADOM.IDHIIDONIOL), 10u);

	private readonly MapField<uint, DAIPJJAJCCM.LBAHKDHADOM> FEENMAJJHJJ = new MapField<uint, DAIPJJAJCCM.LBAHKDHADOM>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<ENEJONPGABA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MinigameReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, DAIPJJAJCCM.LBAHKDHADOM> HPOFMLPILJM => FEENMAJJHJJ;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ENEJONPGABA(ENEJONPGABA FAGMGGJEEDO)
		: this()
	{
		FEENMAJJHJJ = FAGMGGJEEDO.FEENMAJJHJJ.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(ENEJONPGABA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!HPOFMLPILJM.Equals(FAGMGGJEEDO.HPOFMLPILJM))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ENEJONPGABA Clone()
	{
		return new ENEJONPGABA(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ENEJONPGABA()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		FEENMAJJHJJ.WriteTo(ref PIDKCNDGKEF, EAHHHEENIIJ);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		num += FEENMAJJHJJ.CalculateSize(EAHHHEENIIJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= HPOFMLPILJM.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ENEJONPGABA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			FEENMAJJHJJ.Add(FAGMGGJEEDO.FEENMAJJHJJ);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ENEJONPGABA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				FEENMAJJHJJ.AddEntriesFrom(ref NJLELAOLJLP, EAHHHEENIIJ);
			}
		}
	}
}
