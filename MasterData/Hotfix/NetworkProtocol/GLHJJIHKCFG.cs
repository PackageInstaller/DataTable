using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class GLHJJIHKCFG : IMessage<GLHJJIHKCFG>, IMessage, IEquatable<GLHJJIHKCFG>, IDeepCloneable<GLHJJIHKCFG>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class CEFLHKFIHKG
	{
		public sealed class KLENPDGGFEO : IMessage<KLENPDGGFEO>, IMessage, IEquatable<KLENPDGGFEO>, IDeepCloneable<KLENPDGGFEO>, IBufferMessage
		{
			public enum APIIJGOHNOB
			{
				None = 0,
				AddWeapon = 2,
				CurWeaponUuid = 3
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static class BGJHKECNACC
			{
				public sealed class APAKPDEPHOB : IMessage<APAKPDEPHOB>, IMessage, IEquatable<APAKPDEPHOB>, IDeepCloneable<APAKPDEPHOB>, IBufferMessage
				{
					private static readonly MessageParser<APAKPDEPHOB> MMNJJHHIGGP = new MessageParser<APAKPDEPHOB>(() => new APAKPDEPHOB());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int KABCJDMEANE = 1;

					private static readonly FieldCodec<NJEDNGHNLKB> CKDFNGMAMCA = FieldCodec.ForMessage(10u, NJEDNGHNLKB.IDHIIDONIOL);

					private readonly RepeatedField<NJEDNGHNLKB> MNKFNLNMKAD = new RepeatedField<NJEDNGHNLKB>();

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageParser<APAKPDEPHOB> IDHIIDONIOL => MMNJJHHIGGP;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public static MessageDescriptor AJBGJDMNCDO => KLENPDGGFEO.AJBGJDMNCDO.NestedTypes.get_Item(0);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public RepeatedField<NJEDNGHNLKB> ACIDBBLGGGK => MNKFNLNMKAD;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void MergeFrom(APAKPDEPHOB FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO != null)
						{
							MNKFNLNMKAD.Add(FAGMGGJEEDO.MNKFNLNMKAD);
							KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
						}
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
								MNKFNLNMKAD.AddEntriesFrom(ref NJLELAOLJLP, CKDFNGMAMCA);
							}
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public override int GetHashCode()
					{
						int num = 1;
						num ^= MNKFNLNMKAD.GetHashCode();
						if (KJKHBLOGOJI != null)
						{
							num ^= KJKHBLOGOJI.GetHashCode();
						}
						return num;
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public APAKPDEPHOB Clone()
					{
						return new APAKPDEPHOB(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(CodedInputStream NJLELAOLJLP)
					{
						NJLELAOLJLP.ReadRawMessage(this);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public int CalculateSize()
					{
						int num = 0;
						num += MNKFNLNMKAD.CalculateSize(CKDFNGMAMCA);
						if (KJKHBLOGOJI != null)
						{
							num += KJKHBLOGOJI.CalculateSize();
						}
						return num;
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public APAKPDEPHOB(APAKPDEPHOB FAGMGGJEEDO)
						: this()
					{
						MNKFNLNMKAD = FAGMGGJEEDO.MNKFNLNMKAD.Clone();
						KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						MNKFNLNMKAD.WriteTo(ref PIDKCNDGKEF, CKDFNGMAMCA);
						if (KJKHBLOGOJI != null)
						{
							KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public APAKPDEPHOB()
					{
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as APAKPDEPHOB);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public void WriteTo(CodedOutputStream PIDKCNDGKEF)
					{
						PIDKCNDGKEF.WriteRawMessage(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public override string ToString()
					{
						return JsonFormatter.ToDiagnosticString(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public bool Equals(APAKPDEPHOB FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (!MNKFNLNMKAD.Equals(FAGMGGJEEDO.MNKFNLNMKAD))
						{
							return false;
						}
						return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}
				}
			}

			private static readonly MessageParser<KLENPDGGFEO> MMNJJHHIGGP = new MessageParser<KLENPDGGFEO>(() => new KLENPDGGFEO());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int NLKEGKICAOJ = 2;

			public const int PMODMDAHBHG = 3;

			private object ADCPJPLDBEE;

			private APIIJGOHNOB FMJKOJJGBMA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<KLENPDGGFEO> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => GLHJJIHKCFG.AJBGJDMNCDO.NestedTypes.get_Item(0);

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
			public BGJHKECNACC.APAKPDEPHOB PJBCOFBLBLL
			{
				get
				{
					if (FMJKOJJGBMA != APIIJGOHNOB.AddWeapon)
					{
						return null;
					}
					return (BGJHKECNACC.APAKPDEPHOB)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? APIIJGOHNOB.AddWeapon : APIIJGOHNOB.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ulong AEAECEAGPED
			{
				get
				{
					if (FMJKOJJGBMA != APIIJGOHNOB.CurWeaponUuid)
					{
						return 0uL;
					}
					return (ulong)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = APIIJGOHNOB.CurWeaponUuid;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public APIIJGOHNOB OCBKOKIHDOB => FMJKOJJGBMA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(KLENPDGGFEO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
				{
					BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
				}
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case APIIJGOHNOB.AddWeapon:
					if (PJBCOFBLBLL == null)
					{
						PJBCOFBLBLL = new BGJHKECNACC.APAKPDEPHOB();
					}
					PJBCOFBLBLL.MergeFrom(FAGMGGJEEDO.PJBCOFBLBLL);
					break;
				case APIIJGOHNOB.CurWeaponUuid:
					AEAECEAGPED = FAGMGGJEEDO.AEAECEAGPED;
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as KLENPDGGFEO);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KLENPDGGFEO()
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
					{
						BGJHKECNACC.APAKPDEPHOB aPAKPDEPHOB = new BGJHKECNACC.APAKPDEPHOB();
						if (FMJKOJJGBMA == APIIJGOHNOB.AddWeapon)
						{
							aPAKPDEPHOB.MergeFrom(PJBCOFBLBLL);
						}
						NJLELAOLJLP.ReadMessage(aPAKPDEPHOB);
						PJBCOFBLBLL = aPAKPDEPHOB;
						break;
					}
					case 24u:
						AEAECEAGPED = NJLELAOLJLP.ReadUInt64();
						break;
					}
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
				if (FMJKOJJGBMA == APIIJGOHNOB.AddWeapon)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(PJBCOFBLBLL);
				}
				if (FMJKOJJGBMA == APIIJGOHNOB.CurWeaponUuid)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt64(AEAECEAGPED);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(KLENPDGGFEO FAGMGGJEEDO)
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
				if (!object.Equals(PJBCOFBLBLL, FAGMGGJEEDO.PJBCOFBLBLL))
				{
					return false;
				}
				if (AEAECEAGPED != FAGMGGJEEDO.AEAECEAGPED)
				{
					return false;
				}
				if (OCBKOKIHDOB != FAGMGGJEEDO.OCBKOKIHDOB)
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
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
				if (FMJKOJJGBMA == APIIJGOHNOB.AddWeapon)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(PJBCOFBLBLL);
				}
				if (FMJKOJJGBMA == APIIJGOHNOB.CurWeaponUuid)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(AEAECEAGPED);
				}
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
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (FMJKOJJGBMA == APIIJGOHNOB.AddWeapon)
				{
					num ^= PJBCOFBLBLL.GetHashCode();
				}
				if (FMJKOJJGBMA == APIIJGOHNOB.CurWeaponUuid)
				{
					num ^= AEAECEAGPED.GetHashCode();
				}
				num ^= (int)FMJKOJJGBMA;
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void IDIJPEEMDAB()
			{
				FMJKOJJGBMA = APIIJGOHNOB.None;
				ADCPJPLDBEE = null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KLENPDGGFEO(KLENPDGGFEO FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case APIIJGOHNOB.AddWeapon:
					PJBCOFBLBLL = FAGMGGJEEDO.PJBCOFBLBLL.Clone();
					break;
				case APIIJGOHNOB.CurWeaponUuid:
					AEAECEAGPED = FAGMGGJEEDO.AEAECEAGPED;
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KLENPDGGFEO Clone()
			{
				return new KLENPDGGFEO(this);
			}
		}
	}

	private static readonly MessageParser<GLHJJIHKCFG> MMNJJHHIGGP = new MessageParser<GLHJJIHKCFG>(() => new GLHJJIHKCFG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int KABCJDMEANE = 3;

	private static readonly FieldCodec<NJEDNGHNLKB> CKDFNGMAMCA = FieldCodec.ForMessage(26u, NJEDNGHNLKB.IDHIIDONIOL);

	private readonly RepeatedField<NJEDNGHNLKB> MNKFNLNMKAD = new RepeatedField<NJEDNGHNLKB>();

	public const int MMJIGHEBBJM = 5;

	private uint GHLPFFMGECG;

	public const int BDGGDCNFBAA = 6;

	private uint GJMCACDIKGO;

	public const int BEHPBBFNDMO = 7;

	private uint LKELOPHJIEH;

	public const int KHNKGAIBBEF = 8;

	private static readonly FieldCodec<NJEDNGHNLKB> EKCMHFFEMKL = FieldCodec.ForMessage(66u, NJEDNGHNLKB.IDHIIDONIOL);

	private readonly RepeatedField<NJEDNGHNLKB> FPAFEEAPIID = new RepeatedField<NJEDNGHNLKB>();

	public const int FFDGBFNLDNE = 9;

	private NJEDNGHNLKB DBEBALPKLMK;

	public const int GLKNBLFDBHN = 10;

	private uint EMLMDCBNOKI;

	public const int PMODMDAHBHG = 11;

	private ulong HEDAMPKKDDC;

	public const int FIGKIDEPDDF = 12;

	private uint IAIAMEOOPAP;

	public const int ALODHOIHHLN = 13;

	private uint NJPKMOIPKNI;

	public const int FAJCPONILCO = 14;

	private uint AGIOGBBMIPL;

	public const int LDKCIJIOFJM = 15;

	private MMPNBIDKICL NKBCIEPHBBN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<GLHJJIHKCFG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(44);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<NJEDNGHNLKB> ACIDBBLGGGK => MNKFNLNMKAD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LMDNLBCMGBO
	{
		get
		{
			return GHLPFFMGECG;
		}
		set
		{
			GHLPFFMGECG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint HJAMBANEMFE
	{
		get
		{
			return GJMCACDIKGO;
		}
		set
		{
			GJMCACDIKGO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint GEHDGIPELJC
	{
		get
		{
			return LKELOPHJIEH;
		}
		set
		{
			LKELOPHJIEH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<NJEDNGHNLKB> PPBLDKLONID => FPAFEEAPIID;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NJEDNGHNLKB OKPIFHHGFAN
	{
		get
		{
			return DBEBALPKLMK;
		}
		set
		{
			DBEBALPKLMK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint PHLPGAHHLCH
	{
		get
		{
			return EMLMDCBNOKI;
		}
		set
		{
			EMLMDCBNOKI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong AEAECEAGPED
	{
		get
		{
			return HEDAMPKKDDC;
		}
		set
		{
			HEDAMPKKDDC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CNOHFKPNGPH
	{
		get
		{
			return IAIAMEOOPAP;
		}
		set
		{
			IAIAMEOOPAP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MGHHIKEPMBM
	{
		get
		{
			return NJPKMOIPKNI;
		}
		set
		{
			NJPKMOIPKNI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CMNLKANEFNO
	{
		get
		{
			return AGIOGBBMIPL;
		}
		set
		{
			AGIOGBBMIPL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MMPNBIDKICL DOEIPOANGPK
	{
		get
		{
			return NKBCIEPHBBN;
		}
		set
		{
			NKBCIEPHBBN = value;
		}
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
		num ^= MNKFNLNMKAD.GetHashCode();
		if (LMDNLBCMGBO != 0)
		{
			num ^= LMDNLBCMGBO.GetHashCode();
		}
		if (HJAMBANEMFE != 0)
		{
			num ^= HJAMBANEMFE.GetHashCode();
		}
		if (GEHDGIPELJC != 0)
		{
			num ^= GEHDGIPELJC.GetHashCode();
		}
		num ^= FPAFEEAPIID.GetHashCode();
		if (DBEBALPKLMK != null)
		{
			num ^= OKPIFHHGFAN.GetHashCode();
		}
		if (PHLPGAHHLCH != 0)
		{
			num ^= PHLPGAHHLCH.GetHashCode();
		}
		if (AEAECEAGPED != 0L)
		{
			num ^= AEAECEAGPED.GetHashCode();
		}
		if (CNOHFKPNGPH != 0)
		{
			num ^= CNOHFKPNGPH.GetHashCode();
		}
		if (MGHHIKEPMBM != 0)
		{
			num ^= MGHHIKEPMBM.GetHashCode();
		}
		if (CMNLKANEFNO != 0)
		{
			num ^= CMNLKANEFNO.GetHashCode();
		}
		if (DOEIPOANGPK != MMPNBIDKICL.March)
		{
			num ^= DOEIPOANGPK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as GLHJJIHKCFG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(GLHJJIHKCFG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		MNKFNLNMKAD.Add(FAGMGGJEEDO.MNKFNLNMKAD);
		if (FAGMGGJEEDO.LMDNLBCMGBO != 0)
		{
			LMDNLBCMGBO = FAGMGGJEEDO.LMDNLBCMGBO;
		}
		if (FAGMGGJEEDO.HJAMBANEMFE != 0)
		{
			HJAMBANEMFE = FAGMGGJEEDO.HJAMBANEMFE;
		}
		if (FAGMGGJEEDO.GEHDGIPELJC != 0)
		{
			GEHDGIPELJC = FAGMGGJEEDO.GEHDGIPELJC;
		}
		FPAFEEAPIID.Add(FAGMGGJEEDO.FPAFEEAPIID);
		if (FAGMGGJEEDO.DBEBALPKLMK != null)
		{
			if (DBEBALPKLMK == null)
			{
				OKPIFHHGFAN = new NJEDNGHNLKB();
			}
			OKPIFHHGFAN.MergeFrom(FAGMGGJEEDO.OKPIFHHGFAN);
		}
		if (FAGMGGJEEDO.PHLPGAHHLCH != 0)
		{
			PHLPGAHHLCH = FAGMGGJEEDO.PHLPGAHHLCH;
		}
		if (FAGMGGJEEDO.AEAECEAGPED != 0L)
		{
			AEAECEAGPED = FAGMGGJEEDO.AEAECEAGPED;
		}
		if (FAGMGGJEEDO.CNOHFKPNGPH != 0)
		{
			CNOHFKPNGPH = FAGMGGJEEDO.CNOHFKPNGPH;
		}
		if (FAGMGGJEEDO.MGHHIKEPMBM != 0)
		{
			MGHHIKEPMBM = FAGMGGJEEDO.MGHHIKEPMBM;
		}
		if (FAGMGGJEEDO.CMNLKANEFNO != 0)
		{
			CMNLKANEFNO = FAGMGGJEEDO.CMNLKANEFNO;
		}
		if (FAGMGGJEEDO.DOEIPOANGPK != MMPNBIDKICL.March)
		{
			DOEIPOANGPK = FAGMGGJEEDO.DOEIPOANGPK;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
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
			case 26u:
				MNKFNLNMKAD.AddEntriesFrom(ref NJLELAOLJLP, CKDFNGMAMCA);
				break;
			case 40u:
				LMDNLBCMGBO = NJLELAOLJLP.ReadUInt32();
				break;
			case 48u:
				HJAMBANEMFE = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				GEHDGIPELJC = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				FPAFEEAPIID.AddEntriesFrom(ref NJLELAOLJLP, EKCMHFFEMKL);
				break;
			case 74u:
				if (DBEBALPKLMK == null)
				{
					OKPIFHHGFAN = new NJEDNGHNLKB();
				}
				NJLELAOLJLP.ReadMessage(OKPIFHHGFAN);
				break;
			case 80u:
				PHLPGAHHLCH = NJLELAOLJLP.ReadUInt32();
				break;
			case 88u:
				AEAECEAGPED = NJLELAOLJLP.ReadUInt64();
				break;
			case 96u:
				CNOHFKPNGPH = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
				MGHHIKEPMBM = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				CMNLKANEFNO = NJLELAOLJLP.ReadUInt32();
				break;
			case 120u:
				DOEIPOANGPK = (MMPNBIDKICL)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GLHJJIHKCFG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GLHJJIHKCFG(GLHJJIHKCFG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MNKFNLNMKAD = FAGMGGJEEDO.MNKFNLNMKAD.Clone();
		GHLPFFMGECG = FAGMGGJEEDO.GHLPFFMGECG;
		GJMCACDIKGO = FAGMGGJEEDO.GJMCACDIKGO;
		LKELOPHJIEH = FAGMGGJEEDO.LKELOPHJIEH;
		FPAFEEAPIID = FAGMGGJEEDO.FPAFEEAPIID.Clone();
		DBEBALPKLMK = ((FAGMGGJEEDO.DBEBALPKLMK != null) ? FAGMGGJEEDO.DBEBALPKLMK.Clone() : null);
		EMLMDCBNOKI = FAGMGGJEEDO.EMLMDCBNOKI;
		HEDAMPKKDDC = FAGMGGJEEDO.HEDAMPKKDDC;
		IAIAMEOOPAP = FAGMGGJEEDO.IAIAMEOOPAP;
		NJPKMOIPKNI = FAGMGGJEEDO.NJPKMOIPKNI;
		AGIOGBBMIPL = FAGMGGJEEDO.AGIOGBBMIPL;
		NKBCIEPHBBN = FAGMGGJEEDO.NKBCIEPHBBN;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(GLHJJIHKCFG FAGMGGJEEDO)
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
		if (!MNKFNLNMKAD.Equals(FAGMGGJEEDO.MNKFNLNMKAD))
		{
			return false;
		}
		if (LMDNLBCMGBO != FAGMGGJEEDO.LMDNLBCMGBO)
		{
			return false;
		}
		if (HJAMBANEMFE != FAGMGGJEEDO.HJAMBANEMFE)
		{
			return false;
		}
		if (GEHDGIPELJC != FAGMGGJEEDO.GEHDGIPELJC)
		{
			return false;
		}
		if (!FPAFEEAPIID.Equals(FAGMGGJEEDO.FPAFEEAPIID))
		{
			return false;
		}
		if (!object.Equals(OKPIFHHGFAN, FAGMGGJEEDO.OKPIFHHGFAN))
		{
			return false;
		}
		if (PHLPGAHHLCH != FAGMGGJEEDO.PHLPGAHHLCH)
		{
			return false;
		}
		if (AEAECEAGPED != FAGMGGJEEDO.AEAECEAGPED)
		{
			return false;
		}
		if (CNOHFKPNGPH != FAGMGGJEEDO.CNOHFKPNGPH)
		{
			return false;
		}
		if (MGHHIKEPMBM != FAGMGGJEEDO.MGHHIKEPMBM)
		{
			return false;
		}
		if (CMNLKANEFNO != FAGMGGJEEDO.CMNLKANEFNO)
		{
			return false;
		}
		if (DOEIPOANGPK != FAGMGGJEEDO.DOEIPOANGPK)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
		MNKFNLNMKAD.WriteTo(ref PIDKCNDGKEF, CKDFNGMAMCA);
		if (LMDNLBCMGBO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(LMDNLBCMGBO);
		}
		if (HJAMBANEMFE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(HJAMBANEMFE);
		}
		if (GEHDGIPELJC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(GEHDGIPELJC);
		}
		FPAFEEAPIID.WriteTo(ref PIDKCNDGKEF, EKCMHFFEMKL);
		if (DBEBALPKLMK != null)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(OKPIFHHGFAN);
		}
		if (PHLPGAHHLCH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteUInt32(PHLPGAHHLCH);
		}
		if (AEAECEAGPED != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(88);
			PIDKCNDGKEF.WriteUInt64(AEAECEAGPED);
		}
		if (CNOHFKPNGPH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(CNOHFKPNGPH);
		}
		if (MGHHIKEPMBM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(MGHHIKEPMBM);
		}
		if (CMNLKANEFNO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteUInt32(CMNLKANEFNO);
		}
		if (DOEIPOANGPK != MMPNBIDKICL.March)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteEnum((int)DOEIPOANGPK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
		num += MNKFNLNMKAD.CalculateSize(CKDFNGMAMCA);
		if (LMDNLBCMGBO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LMDNLBCMGBO);
		}
		if (HJAMBANEMFE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(HJAMBANEMFE);
		}
		if (GEHDGIPELJC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GEHDGIPELJC);
		}
		num += FPAFEEAPIID.CalculateSize(EKCMHFFEMKL);
		if (DBEBALPKLMK != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OKPIFHHGFAN);
		}
		if (PHLPGAHHLCH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(PHLPGAHHLCH);
		}
		if (AEAECEAGPED != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(AEAECEAGPED);
		}
		if (CNOHFKPNGPH != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CNOHFKPNGPH);
		}
		if (MGHHIKEPMBM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MGHHIKEPMBM);
		}
		if (CMNLKANEFNO != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CMNLKANEFNO);
		}
		if (DOEIPOANGPK != MMPNBIDKICL.March)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)DOEIPOANGPK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public GLHJJIHKCFG Clone()
	{
		return new GLHJJIHKCFG(this);
	}
}
