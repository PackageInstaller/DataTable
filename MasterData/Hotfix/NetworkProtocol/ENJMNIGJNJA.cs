using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class ENJMNIGJNJA : IMessage<ENJMNIGJNJA>, IMessage, IEquatable<ENJMNIGJNJA>, IDeepCloneable<ENJMNIGJNJA>, IBufferMessage
{
	public enum HAIGFMFNMOE
	{
		None = 0,
		Move = 10,
		Skill = 11,
		Wait = 12,
		Instrument = 13,
		TacticSkill = 14
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class NDONJNACGIM
	{
		public sealed class NNOEMJAGEAD : IMessage<NNOEMJAGEAD>, IMessage, IEquatable<NNOEMJAGEAD>, IDeepCloneable<NNOEMJAGEAD>, IBufferMessage
		{
			private static readonly MessageParser<NNOEMJAGEAD> MMNJJHHIGGP = new MessageParser<NNOEMJAGEAD>(() => new NNOEMJAGEAD());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int AHPCCAMPION = 1;

			private static readonly FieldCodec<uint> JCJEFEPJDDF = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> FGKHLDKKLJL = new RepeatedField<uint>();

			public const int CKOACMIIKPH = 2;

			private bool MCGAKMCOOKC;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<NNOEMJAGEAD> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => ENJMNIGJNJA.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> IJKEAFKNBND => FGKHLDKKLJL;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool BOMMAKIIBMN
			{
				get
				{
					return MCGAKMCOOKC;
				}
				set
				{
					MCGAKMCOOKC = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(NNOEMJAGEAD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					FGKHLDKKLJL.Add(FAGMGGJEEDO.FGKHLDKKLJL);
					if (FAGMGGJEEDO.BOMMAKIIBMN)
					{
						BOMMAKIIBMN = FAGMGGJEEDO.BOMMAKIIBMN;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as NNOEMJAGEAD);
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
						FGKHLDKKLJL.AddEntriesFrom(ref NJLELAOLJLP, JCJEFEPJDDF);
						break;
					case 16u:
						BOMMAKIIBMN = NJLELAOLJLP.ReadBool();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(NNOEMJAGEAD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!FGKHLDKKLJL.Equals(FAGMGGJEEDO.FGKHLDKKLJL))
				{
					return false;
				}
				if (BOMMAKIIBMN != FAGMGGJEEDO.BOMMAKIIBMN)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NNOEMJAGEAD Clone()
			{
				return new NNOEMJAGEAD(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				FGKHLDKKLJL.WriteTo(ref PIDKCNDGKEF, JCJEFEPJDDF);
				if (BOMMAKIIBMN)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteBool(BOMMAKIIBMN);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				num += FGKHLDKKLJL.CalculateSize(JCJEFEPJDDF);
				if (BOMMAKIIBMN)
				{
					num += 2;
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NNOEMJAGEAD()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NNOEMJAGEAD(NNOEMJAGEAD FAGMGGJEEDO)
				: this()
			{
				FGKHLDKKLJL = FAGMGGJEEDO.FGKHLDKKLJL.Clone();
				MCGAKMCOOKC = FAGMGGJEEDO.MCGAKMCOOKC;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= FGKHLDKKLJL.GetHashCode();
				if (BOMMAKIIBMN)
				{
					num ^= BOMMAKIIBMN.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}
		}

		public sealed class DFPFBEACOCI : IMessage<DFPFBEACOCI>, IMessage, IEquatable<DFPFBEACOCI>, IDeepCloneable<DFPFBEACOCI>, IBufferMessage
		{
			private static readonly MessageParser<DFPFBEACOCI> MMNJJHHIGGP = new MessageParser<DFPFBEACOCI>(() => new DFPFBEACOCI());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int BEGBLHENJHM = 1;

			private uint LOFIGDBOIND;

			public const int EBKJLBMOODF = 2;

			private uint DOHNLJANNAO;

			public const int IEIJGCJBGHP = 3;

			private uint CGDAIKACFLJ;

			public const int FDKBNJHHMIN = 4;

			private bool EPOGKBBGDCE;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<DFPFBEACOCI> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => ENJMNIGJNJA.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint AEBGIGLHENM
			{
				get
				{
					return LOFIGDBOIND;
				}
				set
				{
					LOFIGDBOIND = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint CJOGAIEOLHK
			{
				get
				{
					return DOHNLJANNAO;
				}
				set
				{
					DOHNLJANNAO = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint EJBNOFHGDHB
			{
				get
				{
					return CGDAIKACFLJ;
				}
				set
				{
					CGDAIKACFLJ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool OGPJLNPPGOC
			{
				get
				{
					return EPOGKBBGDCE;
				}
				set
				{
					EPOGKBBGDCE = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DFPFBEACOCI(DFPFBEACOCI FAGMGGJEEDO)
				: this()
			{
				LOFIGDBOIND = FAGMGGJEEDO.LOFIGDBOIND;
				DOHNLJANNAO = FAGMGGJEEDO.DOHNLJANNAO;
				CGDAIKACFLJ = FAGMGGJEEDO.CGDAIKACFLJ;
				EPOGKBBGDCE = FAGMGGJEEDO.EPOGKBBGDCE;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DFPFBEACOCI()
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
			public void MergeFrom(DFPFBEACOCI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.AEBGIGLHENM != 0)
					{
						AEBGIGLHENM = FAGMGGJEEDO.AEBGIGLHENM;
					}
					if (FAGMGGJEEDO.CJOGAIEOLHK != 0)
					{
						CJOGAIEOLHK = FAGMGGJEEDO.CJOGAIEOLHK;
					}
					if (FAGMGGJEEDO.EJBNOFHGDHB != 0)
					{
						EJBNOFHGDHB = FAGMGGJEEDO.EJBNOFHGDHB;
					}
					if (FAGMGGJEEDO.OGPJLNPPGOC)
					{
						OGPJLNPPGOC = FAGMGGJEEDO.OGPJLNPPGOC;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (AEBGIGLHENM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(AEBGIGLHENM);
				}
				if (CJOGAIEOLHK != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(CJOGAIEOLHK);
				}
				if (EJBNOFHGDHB != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(EJBNOFHGDHB);
				}
				if (OGPJLNPPGOC)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteBool(OGPJLNPPGOC);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DFPFBEACOCI Clone()
			{
				return new DFPFBEACOCI(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (AEBGIGLHENM != 0)
				{
					num ^= AEBGIGLHENM.GetHashCode();
				}
				if (CJOGAIEOLHK != 0)
				{
					num ^= CJOGAIEOLHK.GetHashCode();
				}
				if (EJBNOFHGDHB != 0)
				{
					num ^= EJBNOFHGDHB.GetHashCode();
				}
				if (OGPJLNPPGOC)
				{
					num ^= OGPJLNPPGOC.GetHashCode();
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
						AEBGIGLHENM = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						CJOGAIEOLHK = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						EJBNOFHGDHB = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						OGPJLNPPGOC = NJLELAOLJLP.ReadBool();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as DFPFBEACOCI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(DFPFBEACOCI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (AEBGIGLHENM != FAGMGGJEEDO.AEBGIGLHENM)
				{
					return false;
				}
				if (CJOGAIEOLHK != FAGMGGJEEDO.CJOGAIEOLHK)
				{
					return false;
				}
				if (EJBNOFHGDHB != FAGMGGJEEDO.EJBNOFHGDHB)
				{
					return false;
				}
				if (OGPJLNPPGOC != FAGMGGJEEDO.OGPJLNPPGOC)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (AEBGIGLHENM != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(AEBGIGLHENM);
				}
				if (CJOGAIEOLHK != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CJOGAIEOLHK);
				}
				if (EJBNOFHGDHB != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(EJBNOFHGDHB);
				}
				if (OGPJLNPPGOC)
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
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}
		}

		public sealed class NKKKOIMGKFM : IMessage<NKKKOIMGKFM>, IMessage, IEquatable<NKKKOIMGKFM>, IDeepCloneable<NKKKOIMGKFM>, IBufferMessage
		{
			private static readonly MessageParser<NKKKOIMGKFM> MMNJJHHIGGP = new MessageParser<NKKKOIMGKFM>(() => new NKKKOIMGKFM());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int IFDGBIKAIDP = 1;

			private uint ECGNGHNHPJI;

			public const int DKGGOABLFLE = 2;

			private uint AEBKIIGJKNM;

			public const int HOFEIGJJBHE = 3;

			private static readonly FieldCodec<DFPFBEACOCI> ONJGKLGKAOI = FieldCodec.ForMessage(26u, DFPFBEACOCI.IDHIIDONIOL);

			private readonly RepeatedField<DFPFBEACOCI> HELJGCENGLP = new RepeatedField<DFPFBEACOCI>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<NKKKOIMGKFM> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => ENJMNIGJNJA.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint BOEJKPDMCBH
			{
				get
				{
					return ECGNGHNHPJI;
				}
				set
				{
					ECGNGHNHPJI = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint IBEPJOMFLOO
			{
				get
				{
					return AEBKIIGJKNM;
				}
				set
				{
					AEBKIIGJKNM = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<DFPFBEACOCI> CPKAEMIMMKK => HELJGCENGLP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as NKKKOIMGKFM);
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
						BOEJKPDMCBH = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						IBEPJOMFLOO = NJLELAOLJLP.ReadUInt32();
						break;
					case 26u:
						HELJGCENGLP.AddEntriesFrom(ref NJLELAOLJLP, ONJGKLGKAOI);
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (BOEJKPDMCBH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BOEJKPDMCBH);
				}
				if (IBEPJOMFLOO != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(IBEPJOMFLOO);
				}
				HELJGCENGLP.WriteTo(ref PIDKCNDGKEF, ONJGKLGKAOI);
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
				if (BOEJKPDMCBH != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BOEJKPDMCBH);
				}
				if (IBEPJOMFLOO != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(IBEPJOMFLOO);
				}
				num += HELJGCENGLP.CalculateSize(ONJGKLGKAOI);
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
				if (BOEJKPDMCBH != 0)
				{
					num ^= BOEJKPDMCBH.GetHashCode();
				}
				if (IBEPJOMFLOO != 0)
				{
					num ^= IBEPJOMFLOO.GetHashCode();
				}
				num ^= HELJGCENGLP.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NKKKOIMGKFM()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NKKKOIMGKFM Clone()
			{
				return new NKKKOIMGKFM(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(NKKKOIMGKFM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BOEJKPDMCBH != 0)
					{
						BOEJKPDMCBH = FAGMGGJEEDO.BOEJKPDMCBH;
					}
					if (FAGMGGJEEDO.IBEPJOMFLOO != 0)
					{
						IBEPJOMFLOO = FAGMGGJEEDO.IBEPJOMFLOO;
					}
					HELJGCENGLP.Add(FAGMGGJEEDO.HELJGCENGLP);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(NKKKOIMGKFM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (BOEJKPDMCBH != FAGMGGJEEDO.BOEJKPDMCBH)
				{
					return false;
				}
				if (IBEPJOMFLOO != FAGMGGJEEDO.IBEPJOMFLOO)
				{
					return false;
				}
				if (!HELJGCENGLP.Equals(FAGMGGJEEDO.HELJGCENGLP))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NKKKOIMGKFM(NKKKOIMGKFM FAGMGGJEEDO)
				: this()
			{
				ECGNGHNHPJI = FAGMGGJEEDO.ECGNGHNHPJI;
				AEBKIIGJKNM = FAGMGGJEEDO.AEBKIIGJKNM;
				HELJGCENGLP = FAGMGGJEEDO.HELJGCENGLP.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class JKJNKDODPMP : IMessage<JKJNKDODPMP>, IMessage, IEquatable<JKJNKDODPMP>, IDeepCloneable<JKJNKDODPMP>, IBufferMessage
		{
			private static readonly MessageParser<JKJNKDODPMP> MMNJJHHIGGP = new MessageParser<JKJNKDODPMP>(() => new JKJNKDODPMP());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int AHPCCAMPION = 1;

			private static readonly FieldCodec<uint> JCJEFEPJDDF = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> FGKHLDKKLJL = new RepeatedField<uint>();

			public const int CKOACMIIKPH = 2;

			private bool MCGAKMCOOKC;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<JKJNKDODPMP> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => ENJMNIGJNJA.AJBGJDMNCDO.NestedTypes.get_Item(3);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> IJKEAFKNBND => FGKHLDKKLJL;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool BOMMAKIIBMN
			{
				get
				{
					return MCGAKMCOOKC;
				}
				set
				{
					MCGAKMCOOKC = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(JKJNKDODPMP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					FGKHLDKKLJL.Add(FAGMGGJEEDO.FGKHLDKKLJL);
					if (FAGMGGJEEDO.BOMMAKIIBMN)
					{
						BOMMAKIIBMN = FAGMGGJEEDO.BOMMAKIIBMN;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as JKJNKDODPMP);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += FGKHLDKKLJL.CalculateSize(JCJEFEPJDDF);
				if (BOMMAKIIBMN)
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
			public bool Equals(JKJNKDODPMP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!FGKHLDKKLJL.Equals(FAGMGGJEEDO.FGKHLDKKLJL))
				{
					return false;
				}
				if (BOMMAKIIBMN != FAGMGGJEEDO.BOMMAKIIBMN)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JKJNKDODPMP(JKJNKDODPMP FAGMGGJEEDO)
				: this()
			{
				FGKHLDKKLJL = FAGMGGJEEDO.FGKHLDKKLJL.Clone();
				MCGAKMCOOKC = FAGMGGJEEDO.MCGAKMCOOKC;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JKJNKDODPMP Clone()
			{
				return new JKJNKDODPMP(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= FGKHLDKKLJL.GetHashCode();
				if (BOMMAKIIBMN)
				{
					num ^= BOMMAKIIBMN.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JKJNKDODPMP()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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
					case 10u:
						FGKHLDKKLJL.AddEntriesFrom(ref NJLELAOLJLP, JCJEFEPJDDF);
						break;
					case 16u:
						BOMMAKIIBMN = NJLELAOLJLP.ReadBool();
						break;
					}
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				FGKHLDKKLJL.WriteTo(ref PIDKCNDGKEF, JCJEFEPJDDF);
				if (BOMMAKIIBMN)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteBool(BOMMAKIIBMN);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}
		}

		public sealed class JPBLEEHNJFN : IMessage<JPBLEEHNJFN>, IMessage, IEquatable<JPBLEEHNJFN>, IDeepCloneable<JPBLEEHNJFN>, IBufferMessage
		{
			private static readonly MessageParser<JPBLEEHNJFN> MMNJJHHIGGP = new MessageParser<JPBLEEHNJFN>(() => new JPBLEEHNJFN());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MHIJDJMPONF = 1;

			private uint IFHLJEEAMDJ;

			public const int NLLABGPLBNL = 2;

			private bool KCEGEDHHDCB;

			public const int KADCGLJENGD = 3;

			private uint KDBAKJFEEOB;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<JPBLEEHNJFN> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => ENJMNIGJNJA.AJBGJDMNCDO.NestedTypes.get_Item(4);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint ECPMGCIJAPF
			{
				get
				{
					return IFHLJEEAMDJ;
				}
				set
				{
					IFHLJEEAMDJ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool EFNHPKGFDGL
			{
				get
				{
					return KCEGEDHHDCB;
				}
				set
				{
					KCEGEDHHDCB = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint AMNFAKLMILB
			{
				get
				{
					return KDBAKJFEEOB;
				}
				set
				{
					KDBAKJFEEOB = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (ECPMGCIJAPF != 0)
				{
					num ^= ECPMGCIJAPF.GetHashCode();
				}
				if (EFNHPKGFDGL)
				{
					num ^= EFNHPKGFDGL.GetHashCode();
				}
				if (AMNFAKLMILB != 0)
				{
					num ^= AMNFAKLMILB.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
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
			public void MergeFrom(JPBLEEHNJFN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.ECPMGCIJAPF != 0)
					{
						ECPMGCIJAPF = FAGMGGJEEDO.ECPMGCIJAPF;
					}
					if (FAGMGGJEEDO.EFNHPKGFDGL)
					{
						EFNHPKGFDGL = FAGMGGJEEDO.EFNHPKGFDGL;
					}
					if (FAGMGGJEEDO.AMNFAKLMILB != 0)
					{
						AMNFAKLMILB = FAGMGGJEEDO.AMNFAKLMILB;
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
			public JPBLEEHNJFN(JPBLEEHNJFN FAGMGGJEEDO)
				: this()
			{
				IFHLJEEAMDJ = FAGMGGJEEDO.IFHLJEEAMDJ;
				KCEGEDHHDCB = FAGMGGJEEDO.KCEGEDHHDCB;
				KDBAKJFEEOB = FAGMGGJEEDO.KDBAKJFEEOB;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JPBLEEHNJFN Clone()
			{
				return new JPBLEEHNJFN(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(JPBLEEHNJFN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (ECPMGCIJAPF != FAGMGGJEEDO.ECPMGCIJAPF)
				{
					return false;
				}
				if (EFNHPKGFDGL != FAGMGGJEEDO.EFNHPKGFDGL)
				{
					return false;
				}
				if (AMNFAKLMILB != FAGMGGJEEDO.AMNFAKLMILB)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as JPBLEEHNJFN);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (ECPMGCIJAPF != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(ECPMGCIJAPF);
				}
				if (EFNHPKGFDGL)
				{
					num += 2;
				}
				if (AMNFAKLMILB != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(AMNFAKLMILB);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JPBLEEHNJFN()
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (ECPMGCIJAPF != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(ECPMGCIJAPF);
				}
				if (EFNHPKGFDGL)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteBool(EFNHPKGFDGL);
				}
				if (AMNFAKLMILB != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(AMNFAKLMILB);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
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
						ECPMGCIJAPF = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						EFNHPKGFDGL = NJLELAOLJLP.ReadBool();
						break;
					case 24u:
						AMNFAKLMILB = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}
		}

		public sealed class NFCGKNHMFON : IMessage<NFCGKNHMFON>, IMessage, IEquatable<NFCGKNHMFON>, IDeepCloneable<NFCGKNHMFON>, IBufferMessage
		{
			private static readonly MessageParser<NFCGKNHMFON> MMNJJHHIGGP = new MessageParser<NFCGKNHMFON>(() => new NFCGKNHMFON());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OHFIOGIAFCG = 1;

			private uint HMEGJJHHANN;

			public const int PEFOLPFNALF = 2;

			private uint OEMCAICEKMF;

			public const int MNDKGPGFEIH = 3;

			private static readonly FieldCodec<NKKKOIMGKFM> FHCBNHAPLGH = FieldCodec.ForMessage(26u, NKKKOIMGKFM.IDHIIDONIOL);

			private readonly RepeatedField<NKKKOIMGKFM> CJAABEBGPPB = new RepeatedField<NKKKOIMGKFM>();

			public const int JJJLHNALDHP = 4;

			private uint PDOCIHHEMPF;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<NFCGKNHMFON> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => ENJMNIGJNJA.AJBGJDMNCDO.NestedTypes.get_Item(5);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint LPBDKLADNIF
			{
				get
				{
					return HMEGJJHHANN;
				}
				set
				{
					HMEGJJHHANN = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint DODKFAKBALF
			{
				get
				{
					return OEMCAICEKMF;
				}
				set
				{
					OEMCAICEKMF = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<NKKKOIMGKFM> IBMDJBHLJBM => CJAABEBGPPB;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint MNKMFFOAJKA
			{
				get
				{
					return PDOCIHHEMPF;
				}
				set
				{
					PDOCIHHEMPF = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(NFCGKNHMFON FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.LPBDKLADNIF != 0)
					{
						LPBDKLADNIF = FAGMGGJEEDO.LPBDKLADNIF;
					}
					if (FAGMGGJEEDO.DODKFAKBALF != 0)
					{
						DODKFAKBALF = FAGMGGJEEDO.DODKFAKBALF;
					}
					CJAABEBGPPB.Add(FAGMGGJEEDO.CJAABEBGPPB);
					if (FAGMGGJEEDO.MNKMFFOAJKA != 0)
					{
						MNKMFFOAJKA = FAGMGGJEEDO.MNKMFFOAJKA;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(NFCGKNHMFON FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (LPBDKLADNIF != FAGMGGJEEDO.LPBDKLADNIF)
				{
					return false;
				}
				if (DODKFAKBALF != FAGMGGJEEDO.DODKFAKBALF)
				{
					return false;
				}
				if (!CJAABEBGPPB.Equals(FAGMGGJEEDO.CJAABEBGPPB))
				{
					return false;
				}
				if (MNKMFFOAJKA != FAGMGGJEEDO.MNKMFFOAJKA)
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
			public NFCGKNHMFON()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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
						LPBDKLADNIF = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						DODKFAKBALF = NJLELAOLJLP.ReadUInt32();
						break;
					case 26u:
						CJAABEBGPPB.AddEntriesFrom(ref NJLELAOLJLP, FHCBNHAPLGH);
						break;
					case 32u:
						MNKMFFOAJKA = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (LPBDKLADNIF != 0)
				{
					num ^= LPBDKLADNIF.GetHashCode();
				}
				if (DODKFAKBALF != 0)
				{
					num ^= DODKFAKBALF.GetHashCode();
				}
				num ^= CJAABEBGPPB.GetHashCode();
				if (MNKMFFOAJKA != 0)
				{
					num ^= MNKMFFOAJKA.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (LPBDKLADNIF != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(LPBDKLADNIF);
				}
				if (DODKFAKBALF != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(DODKFAKBALF);
				}
				num += CJAABEBGPPB.CalculateSize(FHCBNHAPLGH);
				if (MNKMFFOAJKA != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(MNKMFFOAJKA);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NFCGKNHMFON Clone()
			{
				return new NFCGKNHMFON(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NFCGKNHMFON(NFCGKNHMFON FAGMGGJEEDO)
				: this()
			{
				HMEGJJHHANN = FAGMGGJEEDO.HMEGJJHHANN;
				OEMCAICEKMF = FAGMGGJEEDO.OEMCAICEKMF;
				CJAABEBGPPB = FAGMGGJEEDO.CJAABEBGPPB.Clone();
				PDOCIHHEMPF = FAGMGGJEEDO.PDOCIHHEMPF;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (LPBDKLADNIF != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(LPBDKLADNIF);
				}
				if (DODKFAKBALF != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(DODKFAKBALF);
				}
				CJAABEBGPPB.WriteTo(ref PIDKCNDGKEF, FHCBNHAPLGH);
				if (MNKMFFOAJKA != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(MNKMFFOAJKA);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as NFCGKNHMFON);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}
		}
	}

	private static readonly MessageParser<ENJMNIGJNJA> MMNJJHHIGGP = new MessageParser<ENJMNIGJNJA>(() => new ENJMNIGJNJA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int GIMCMGBDADO = 2;

	private CJHEBIFPAIF NAJGFJAGDGJ;

	public const int BHPKEFCGCLK = 10;

	public const int LKLGFFBMGNN = 11;

	public const int NEDLMANDALA = 12;

	public const int JPCGCEBGHMO = 13;

	public const int ECNEGEGODOE = 14;

	private object HGGBCBMHKGE;

	private HAIGFMFNMOE ALPCAKGLDBH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<ENJMNIGJNJA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(25);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public CJHEBIFPAIF BEILDEGLDFI
	{
		get
		{
			return NAJGFJAGDGJ;
		}
		set
		{
			NAJGFJAGDGJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NDONJNACGIM.NNOEMJAGEAD FEEJPOONKEC
	{
		get
		{
			if (ALPCAKGLDBH != HAIGFMFNMOE.Move)
			{
				return null;
			}
			return (NDONJNACGIM.NNOEMJAGEAD)HGGBCBMHKGE;
		}
		set
		{
			HGGBCBMHKGE = value;
			ALPCAKGLDBH = ((value != null) ? HAIGFMFNMOE.Move : HAIGFMFNMOE.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NDONJNACGIM.NKKKOIMGKFM AMOOGBFOCCJ
	{
		get
		{
			if (ALPCAKGLDBH != HAIGFMFNMOE.Skill)
			{
				return null;
			}
			return (NDONJNACGIM.NKKKOIMGKFM)HGGBCBMHKGE;
		}
		set
		{
			HGGBCBMHKGE = value;
			ALPCAKGLDBH = ((value != null) ? HAIGFMFNMOE.Skill : HAIGFMFNMOE.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NDONJNACGIM.JKJNKDODPMP KOKDAPHLDLA
	{
		get
		{
			if (ALPCAKGLDBH != HAIGFMFNMOE.Wait)
			{
				return null;
			}
			return (NDONJNACGIM.JKJNKDODPMP)HGGBCBMHKGE;
		}
		set
		{
			HGGBCBMHKGE = value;
			ALPCAKGLDBH = ((value != null) ? HAIGFMFNMOE.Wait : HAIGFMFNMOE.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NDONJNACGIM.JPBLEEHNJFN PBFEMLDKLEP
	{
		get
		{
			if (ALPCAKGLDBH != HAIGFMFNMOE.Instrument)
			{
				return null;
			}
			return (NDONJNACGIM.JPBLEEHNJFN)HGGBCBMHKGE;
		}
		set
		{
			HGGBCBMHKGE = value;
			ALPCAKGLDBH = ((value != null) ? HAIGFMFNMOE.Instrument : HAIGFMFNMOE.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NDONJNACGIM.NFCGKNHMFON NDMHHIMPBNJ
	{
		get
		{
			if (ALPCAKGLDBH != HAIGFMFNMOE.TacticSkill)
			{
				return null;
			}
			return (NDONJNACGIM.NFCGKNHMFON)HGGBCBMHKGE;
		}
		set
		{
			HGGBCBMHKGE = value;
			ALPCAKGLDBH = ((value != null) ? HAIGFMFNMOE.TacticSkill : HAIGFMFNMOE.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HAIGFMFNMOE MLMAOABPAKA => ALPCAKGLDBH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ENJMNIGJNJA()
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (BJHIGAPDGBP != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
		}
		if (NAJGFJAGDGJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BEILDEGLDFI);
		}
		if (ALPCAKGLDBH == HAIGFMFNMOE.Move)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FEEJPOONKEC);
		}
		if (ALPCAKGLDBH == HAIGFMFNMOE.Skill)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AMOOGBFOCCJ);
		}
		if (ALPCAKGLDBH == HAIGFMFNMOE.Wait)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KOKDAPHLDLA);
		}
		if (ALPCAKGLDBH == HAIGFMFNMOE.Instrument)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PBFEMLDKLEP);
		}
		if (ALPCAKGLDBH == HAIGFMFNMOE.TacticSkill)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NDMHHIMPBNJ);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (NAJGFJAGDGJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(BEILDEGLDFI);
		}
		if (ALPCAKGLDBH == HAIGFMFNMOE.Move)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(FEEJPOONKEC);
		}
		if (ALPCAKGLDBH == HAIGFMFNMOE.Skill)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(AMOOGBFOCCJ);
		}
		if (ALPCAKGLDBH == HAIGFMFNMOE.Wait)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(KOKDAPHLDLA);
		}
		if (ALPCAKGLDBH == HAIGFMFNMOE.Instrument)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(PBFEMLDKLEP);
		}
		if (ALPCAKGLDBH == HAIGFMFNMOE.TacticSkill)
		{
			PIDKCNDGKEF.WriteRawTag(114);
			PIDKCNDGKEF.WriteMessage(NDMHHIMPBNJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(ENJMNIGJNJA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NAJGFJAGDGJ != null)
		{
			if (NAJGFJAGDGJ == null)
			{
				BEILDEGLDFI = new CJHEBIFPAIF();
			}
			BEILDEGLDFI.MergeFrom(FAGMGGJEEDO.BEILDEGLDFI);
		}
		switch (FAGMGGJEEDO.MLMAOABPAKA)
		{
		case HAIGFMFNMOE.Move:
			if (FEEJPOONKEC == null)
			{
				FEEJPOONKEC = new NDONJNACGIM.NNOEMJAGEAD();
			}
			FEEJPOONKEC.MergeFrom(FAGMGGJEEDO.FEEJPOONKEC);
			break;
		case HAIGFMFNMOE.Skill:
			if (AMOOGBFOCCJ == null)
			{
				AMOOGBFOCCJ = new NDONJNACGIM.NKKKOIMGKFM();
			}
			AMOOGBFOCCJ.MergeFrom(FAGMGGJEEDO.AMOOGBFOCCJ);
			break;
		case HAIGFMFNMOE.Wait:
			if (KOKDAPHLDLA == null)
			{
				KOKDAPHLDLA = new NDONJNACGIM.JKJNKDODPMP();
			}
			KOKDAPHLDLA.MergeFrom(FAGMGGJEEDO.KOKDAPHLDLA);
			break;
		case HAIGFMFNMOE.Instrument:
			if (PBFEMLDKLEP == null)
			{
				PBFEMLDKLEP = new NDONJNACGIM.JPBLEEHNJFN();
			}
			PBFEMLDKLEP.MergeFrom(FAGMGGJEEDO.PBFEMLDKLEP);
			break;
		case HAIGFMFNMOE.TacticSkill:
			if (NDMHHIMPBNJ == null)
			{
				NDMHHIMPBNJ = new NDONJNACGIM.NFCGKNHMFON();
			}
			NDMHHIMPBNJ.MergeFrom(FAGMGGJEEDO.NDMHHIMPBNJ);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ENJMNIGJNJA Clone()
	{
		return new ENJMNIGJNJA(this);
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
			case 18u:
				if (NAJGFJAGDGJ == null)
				{
					BEILDEGLDFI = new CJHEBIFPAIF();
				}
				NJLELAOLJLP.ReadMessage(BEILDEGLDFI);
				break;
			case 82u:
			{
				NDONJNACGIM.NNOEMJAGEAD nNOEMJAGEAD = new NDONJNACGIM.NNOEMJAGEAD();
				if (ALPCAKGLDBH == HAIGFMFNMOE.Move)
				{
					nNOEMJAGEAD.MergeFrom(FEEJPOONKEC);
				}
				NJLELAOLJLP.ReadMessage(nNOEMJAGEAD);
				FEEJPOONKEC = nNOEMJAGEAD;
				break;
			}
			case 90u:
			{
				NDONJNACGIM.NKKKOIMGKFM nKKKOIMGKFM = new NDONJNACGIM.NKKKOIMGKFM();
				if (ALPCAKGLDBH == HAIGFMFNMOE.Skill)
				{
					nKKKOIMGKFM.MergeFrom(AMOOGBFOCCJ);
				}
				NJLELAOLJLP.ReadMessage(nKKKOIMGKFM);
				AMOOGBFOCCJ = nKKKOIMGKFM;
				break;
			}
			case 98u:
			{
				NDONJNACGIM.JKJNKDODPMP jKJNKDODPMP = new NDONJNACGIM.JKJNKDODPMP();
				if (ALPCAKGLDBH == HAIGFMFNMOE.Wait)
				{
					jKJNKDODPMP.MergeFrom(KOKDAPHLDLA);
				}
				NJLELAOLJLP.ReadMessage(jKJNKDODPMP);
				KOKDAPHLDLA = jKJNKDODPMP;
				break;
			}
			case 106u:
			{
				NDONJNACGIM.JPBLEEHNJFN jPBLEEHNJFN = new NDONJNACGIM.JPBLEEHNJFN();
				if (ALPCAKGLDBH == HAIGFMFNMOE.Instrument)
				{
					jPBLEEHNJFN.MergeFrom(PBFEMLDKLEP);
				}
				NJLELAOLJLP.ReadMessage(jPBLEEHNJFN);
				PBFEMLDKLEP = jPBLEEHNJFN;
				break;
			}
			case 114u:
			{
				NDONJNACGIM.NFCGKNHMFON nFCGKNHMFON = new NDONJNACGIM.NFCGKNHMFON();
				if (ALPCAKGLDBH == HAIGFMFNMOE.TacticSkill)
				{
					nFCGKNHMFON.MergeFrom(NDMHHIMPBNJ);
				}
				NJLELAOLJLP.ReadMessage(nFCGKNHMFON);
				NDMHHIMPBNJ = nFCGKNHMFON;
				break;
			}
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ENJMNIGJNJA(ENJMNIGJNJA FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		NAJGFJAGDGJ = ((FAGMGGJEEDO.NAJGFJAGDGJ != null) ? FAGMGGJEEDO.NAJGFJAGDGJ.Clone() : null);
		switch (FAGMGGJEEDO.MLMAOABPAKA)
		{
		case HAIGFMFNMOE.Move:
			FEEJPOONKEC = FAGMGGJEEDO.FEEJPOONKEC.Clone();
			break;
		case HAIGFMFNMOE.Skill:
			AMOOGBFOCCJ = FAGMGGJEEDO.AMOOGBFOCCJ.Clone();
			break;
		case HAIGFMFNMOE.Wait:
			KOKDAPHLDLA = FAGMGGJEEDO.KOKDAPHLDLA.Clone();
			break;
		case HAIGFMFNMOE.Instrument:
			PBFEMLDKLEP = FAGMGGJEEDO.PBFEMLDKLEP.Clone();
			break;
		case HAIGFMFNMOE.TacticSkill:
			NDMHHIMPBNJ = FAGMGGJEEDO.NDMHHIMPBNJ.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ENJMNIGJNJA);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void PINEPMFBLAL()
	{
		ALPCAKGLDBH = HAIGFMFNMOE.None;
		HGGBCBMHKGE = null;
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
		if (NAJGFJAGDGJ != null)
		{
			num ^= BEILDEGLDFI.GetHashCode();
		}
		if (ALPCAKGLDBH == HAIGFMFNMOE.Move)
		{
			num ^= FEEJPOONKEC.GetHashCode();
		}
		if (ALPCAKGLDBH == HAIGFMFNMOE.Skill)
		{
			num ^= AMOOGBFOCCJ.GetHashCode();
		}
		if (ALPCAKGLDBH == HAIGFMFNMOE.Wait)
		{
			num ^= KOKDAPHLDLA.GetHashCode();
		}
		if (ALPCAKGLDBH == HAIGFMFNMOE.Instrument)
		{
			num ^= PBFEMLDKLEP.GetHashCode();
		}
		if (ALPCAKGLDBH == HAIGFMFNMOE.TacticSkill)
		{
			num ^= NDMHHIMPBNJ.GetHashCode();
		}
		num ^= (int)ALPCAKGLDBH;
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(ENJMNIGJNJA FAGMGGJEEDO)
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
		if (!object.Equals(BEILDEGLDFI, FAGMGGJEEDO.BEILDEGLDFI))
		{
			return false;
		}
		if (!object.Equals(FEEJPOONKEC, FAGMGGJEEDO.FEEJPOONKEC))
		{
			return false;
		}
		if (!object.Equals(AMOOGBFOCCJ, FAGMGGJEEDO.AMOOGBFOCCJ))
		{
			return false;
		}
		if (!object.Equals(KOKDAPHLDLA, FAGMGGJEEDO.KOKDAPHLDLA))
		{
			return false;
		}
		if (!object.Equals(PBFEMLDKLEP, FAGMGGJEEDO.PBFEMLDKLEP))
		{
			return false;
		}
		if (!object.Equals(NDMHHIMPBNJ, FAGMGGJEEDO.NDMHHIMPBNJ))
		{
			return false;
		}
		if (MLMAOABPAKA != FAGMGGJEEDO.MLMAOABPAKA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
