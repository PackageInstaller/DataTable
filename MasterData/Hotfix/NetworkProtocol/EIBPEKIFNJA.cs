using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class EIBPEKIFNJA : IMessage<EIBPEKIFNJA>, IMessage, IEquatable<EIBPEKIFNJA>, IDeepCloneable<EIBPEKIFNJA>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class HKEIHLIGKGA
	{
		public sealed class ACGLKHCNDOG : IMessage<ACGLKHCNDOG>, IMessage, IEquatable<ACGLKHCNDOG>, IDeepCloneable<ACGLKHCNDOG>, IBufferMessage
		{
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static class HANDJGOPKPN
			{
				public enum FPEKJFBGNLH
				{
					[OriginalName("Points")]
					Points,
					[OriginalName("Instruction")]
					Instruction,
					[OriginalName("Buff")]
					Buff,
					[OriginalName("Item")]
					Item
				}

				public sealed class PCNPBDJHALE : IMessage<PCNPBDJHALE>, IMessage, IEquatable<PCNPBDJHALE>, IDeepCloneable<PCNPBDJHALE>, IBufferMessage
				{
					private static readonly MessageParser<PCNPBDJHALE> MMNJJHHIGGP = new MessageParser<PCNPBDJHALE>(() => new PCNPBDJHALE());

					private UnknownFieldSet KJKHBLOGOJI;

					public const int MBKDANLEPDK = 1;

					private FPEKJFBGNLH GCMIOPOCHGH;

					public const int ADPDJHAPKEB = 2;

					private CKNBAEMJBAB OCFEFLMNFDH;

					public const int OIMEDAIIGBC = 3;

					private bool DGHIABGMADP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageParser<PCNPBDJHALE> IDHIIDONIOL => MMNJJHHIGGP;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public static MessageDescriptor AJBGJDMNCDO => ACGLKHCNDOG.AJBGJDMNCDO.NestedTypes.get_Item(0);

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public FPEKJFBGNLH NLCEOGLCJCH
					{
						get
						{
							return GCMIOPOCHGH;
						}
						set
						{
							GCMIOPOCHGH = value;
						}
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public CKNBAEMJBAB BBIPLPPPFFN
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
					[GeneratedCode("protoc", null)]
					public bool FODBJDFHHJC
					{
						get
						{
							return DGHIABGMADP;
						}
						set
						{
							DGHIABGMADP = value;
						}
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public void MergeFrom(PCNPBDJHALE FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return;
						}
						if (FAGMGGJEEDO.NLCEOGLCJCH != FPEKJFBGNLH.Points)
						{
							NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
						}
						if (FAGMGGJEEDO.OCFEFLMNFDH != null)
						{
							if (OCFEFLMNFDH == null)
							{
								BBIPLPPPFFN = new CKNBAEMJBAB();
							}
							BBIPLPPPFFN.MergeFrom(FAGMGGJEEDO.BBIPLPPPFFN);
						}
						if (FAGMGGJEEDO.FODBJDFHHJC)
						{
							FODBJDFHHJC = FAGMGGJEEDO.FODBJDFHHJC;
						}
						KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public PCNPBDJHALE Clone()
					{
						return new PCNPBDJHALE(this);
					}

					[DebuggerNonUserCode]
					[GeneratedCode("protoc", null)]
					public PCNPBDJHALE(PCNPBDJHALE FAGMGGJEEDO)
						: this()
					{
						GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
						OCFEFLMNFDH = ((FAGMGGJEEDO.OCFEFLMNFDH != null) ? FAGMGGJEEDO.OCFEFLMNFDH.Clone() : null);
						DGHIABGMADP = FAGMGGJEEDO.DGHIABGMADP;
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
					public override bool Equals(object FAGMGGJEEDO)
					{
						return Equals(FAGMGGJEEDO as PCNPBDJHALE);
					}

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
					{
						if (NLCEOGLCJCH != FPEKJFBGNLH.Points)
						{
							PIDKCNDGKEF.WriteRawTag(8);
							PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
						}
						if (OCFEFLMNFDH != null)
						{
							PIDKCNDGKEF.WriteRawTag(18);
							PIDKCNDGKEF.WriteMessage(BBIPLPPPFFN);
						}
						if (FODBJDFHHJC)
						{
							PIDKCNDGKEF.WriteRawTag(24);
							PIDKCNDGKEF.WriteBool(FODBJDFHHJC);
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
						if (NLCEOGLCJCH != FPEKJFBGNLH.Points)
						{
							num += 1 + CodedOutputStream.ComputeEnumSize((int)NLCEOGLCJCH);
						}
						if (OCFEFLMNFDH != null)
						{
							num += 1 + CodedOutputStream.ComputeMessageSize(BBIPLPPPFFN);
						}
						if (FODBJDFHHJC)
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
					public override int GetHashCode()
					{
						int num = 1;
						if (NLCEOGLCJCH != FPEKJFBGNLH.Points)
						{
							num ^= NLCEOGLCJCH.GetHashCode();
						}
						if (OCFEFLMNFDH != null)
						{
							num ^= BBIPLPPPFFN.GetHashCode();
						}
						if (FODBJDFHHJC)
						{
							num ^= FODBJDFHHJC.GetHashCode();
						}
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
							case 8u:
								NLCEOGLCJCH = (FPEKJFBGNLH)NJLELAOLJLP.ReadEnum();
								break;
							case 18u:
								if (OCFEFLMNFDH == null)
								{
									BBIPLPPPFFN = new CKNBAEMJBAB();
								}
								NJLELAOLJLP.ReadMessage(BBIPLPPPFFN);
								break;
							case 24u:
								FODBJDFHHJC = NJLELAOLJLP.ReadBool();
								break;
							}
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
					public bool Equals(PCNPBDJHALE FAGMGGJEEDO)
					{
						if (FAGMGGJEEDO == null)
						{
							return false;
						}
						if (FAGMGGJEEDO == this)
						{
							return true;
						}
						if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
						{
							return false;
						}
						if (!object.Equals(BBIPLPPPFFN, FAGMGGJEEDO.BBIPLPPPFFN))
						{
							return false;
						}
						if (FODBJDFHHJC != FAGMGGJEEDO.FODBJDFHHJC)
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

					[GeneratedCode("protoc", null)]
					[DebuggerNonUserCode]
					public PCNPBDJHALE()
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

			private static readonly MessageParser<ACGLKHCNDOG> MMNJJHHIGGP = new MessageParser<ACGLKHCNDOG>(() => new ACGLKHCNDOG());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OKMLHDAHKMB = 1;

			private static readonly FieldCodec<HANDJGOPKPN.PCNPBDJHALE> LPNPPHKNEAC = FieldCodec.ForMessage(10u, HANDJGOPKPN.PCNPBDJHALE.IDHIIDONIOL);

			private readonly RepeatedField<HANDJGOPKPN.PCNPBDJHALE> NGCHFKAFNBN = new RepeatedField<HANDJGOPKPN.PCNPBDJHALE>();

			public const int FJHOBCBJFDM = 2;

			private uint KPPALACPNME;

			public const int HOACFIIJANL = 3;

			private JAPMAPEHALB IFDIDKAAOJG;

			public const int MIEOHHEGMIH = 4;

			private uint NAJBBPEDLOM;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<ACGLKHCNDOG> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => EIBPEKIFNJA.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<HANDJGOPKPN.PCNPBDJHALE> CDLGLPAMBLK => NGCHFKAFNBN;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint KFICCLLADJH
			{
				get
				{
					return KPPALACPNME;
				}
				set
				{
					KPPALACPNME = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JAPMAPEHALB MAAHNFPPCKM
			{
				get
				{
					return IFDIDKAAOJG;
				}
				set
				{
					IFDIDKAAOJG = value;
				}
			}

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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ACGLKHCNDOG()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(ACGLKHCNDOG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!NGCHFKAFNBN.Equals(FAGMGGJEEDO.NGCHFKAFNBN))
				{
					return false;
				}
				if (KFICCLLADJH != FAGMGGJEEDO.KFICCLLADJH)
				{
					return false;
				}
				if (MAAHNFPPCKM != FAGMGGJEEDO.MAAHNFPPCKM)
				{
					return false;
				}
				if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ACGLKHCNDOG Clone()
			{
				return new ACGLKHCNDOG(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ACGLKHCNDOG(ACGLKHCNDOG FAGMGGJEEDO)
				: this()
			{
				NGCHFKAFNBN = FAGMGGJEEDO.NGCHFKAFNBN.Clone();
				KPPALACPNME = FAGMGGJEEDO.KPPALACPNME;
				IFDIDKAAOJG = FAGMGGJEEDO.IFDIDKAAOJG;
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				NGCHFKAFNBN.WriteTo(ref PIDKCNDGKEF, LPNPPHKNEAC);
				if (KFICCLLADJH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(KFICCLLADJH);
				}
				if (MAAHNFPPCKM != JAPMAPEHALB.EventRewardRandom)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteEnum((int)MAAHNFPPCKM);
				}
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as ACGLKHCNDOG);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= NGCHFKAFNBN.GetHashCode();
				if (KFICCLLADJH != 0)
				{
					num ^= KFICCLLADJH.GetHashCode();
				}
				if (MAAHNFPPCKM != JAPMAPEHALB.EventRewardRandom)
				{
					num ^= MAAHNFPPCKM.GetHashCode();
				}
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(ACGLKHCNDOG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					NGCHFKAFNBN.Add(FAGMGGJEEDO.NGCHFKAFNBN);
					if (FAGMGGJEEDO.KFICCLLADJH != 0)
					{
						KFICCLLADJH = FAGMGGJEEDO.KFICCLLADJH;
					}
					if (FAGMGGJEEDO.MAAHNFPPCKM != JAPMAPEHALB.EventRewardRandom)
					{
						MAAHNFPPCKM = FAGMGGJEEDO.MAAHNFPPCKM;
					}
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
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
			public int CalculateSize()
			{
				int num = 0;
				num += NGCHFKAFNBN.CalculateSize(LPNPPHKNEAC);
				if (KFICCLLADJH != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(KFICCLLADJH);
				}
				if (MAAHNFPPCKM != JAPMAPEHALB.EventRewardRandom)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)MAAHNFPPCKM);
				}
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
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
					case 10u:
						NGCHFKAFNBN.AddEntriesFrom(ref NJLELAOLJLP, LPNPPHKNEAC);
						break;
					case 16u:
						KFICCLLADJH = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						MAAHNFPPCKM = (JAPMAPEHALB)NJLELAOLJLP.ReadEnum();
						break;
					case 32u:
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<EIBPEKIFNJA> MMNJJHHIGGP = new MessageParser<EIBPEKIFNJA>(() => new EIBPEKIFNJA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EOJIPICKMEE = 1;

	private static readonly FieldCodec<HKEIHLIGKGA.ACGLKHCNDOG> HCBHBFNPBIM = FieldCodec.ForMessage(10u, HKEIHLIGKGA.ACGLKHCNDOG.IDHIIDONIOL);

	private readonly RepeatedField<HKEIHLIGKGA.ACGLKHCNDOG> GFLILDLJPPE = new RepeatedField<HKEIHLIGKGA.ACGLKHCNDOG>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<EIBPEKIFNJA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(29);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<HKEIHLIGKGA.ACGLKHCNDOG> MFGAAFLECKK => GFLILDLJPPE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += GFLILDLJPPE.CalculateSize(HCBHBFNPBIM);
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
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				GFLILDLJPPE.AddEntriesFrom(ref NJLELAOLJLP, HCBHBFNPBIM);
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EIBPEKIFNJA()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EIBPEKIFNJA(EIBPEKIFNJA FAGMGGJEEDO)
		: this()
	{
		GFLILDLJPPE = FAGMGGJEEDO.GFLILDLJPPE.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= GFLILDLJPPE.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(EIBPEKIFNJA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			GFLILDLJPPE.Add(FAGMGGJEEDO.GFLILDLJPPE);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		GFLILDLJPPE.WriteTo(ref PIDKCNDGKEF, HCBHBFNPBIM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(EIBPEKIFNJA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!GFLILDLJPPE.Equals(FAGMGGJEEDO.GFLILDLJPPE))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public EIBPEKIFNJA Clone()
	{
		return new EIBPEKIFNJA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as EIBPEKIFNJA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
