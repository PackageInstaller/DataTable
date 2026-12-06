using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class JOINEEFKECC : IMessage<JOINEEFKECC>, IMessage, IEquatable<JOINEEFKECC>, IDeepCloneable<JOINEEFKECC>, IBufferMessage
{
	public enum GGEEBLJIJJN
	{
		None,
		Guns,
		Chips,
		Precious,
		Items,
		Buff,
		Battle,
		Event,
		Upgrade
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class OIAGIPBPLIG
	{
		public sealed class BDIFMMHDLOO : IMessage<BDIFMMHDLOO>, IMessage, IEquatable<BDIFMMHDLOO>, IDeepCloneable<BDIFMMHDLOO>, IBufferMessage
		{
			private static readonly MessageParser<BDIFMMHDLOO> MMNJJHHIGGP = new MessageParser<BDIFMMHDLOO>(() => new BDIFMMHDLOO());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OLFJFEPIEDJ = 1;

			private static readonly FieldCodec<FBGCLIOMHED> KMHKJILKGAG = FieldCodec.ForMessage(10u, FBGCLIOMHED.IDHIIDONIOL);

			private readonly RepeatedField<FBGCLIOMHED> ACJEFEGGNED = new RepeatedField<FBGCLIOMHED>();

			public const int HOHNPMEEPCI = 2;

			private uint LLHICHBEACF;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<BDIFMMHDLOO> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => JOINEEFKECC.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<FBGCLIOMHED> AIHNOHMJAKL => ACJEFEGGNED;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint PAFCOOAMNJC
			{
				get
				{
					return LLHICHBEACF;
				}
				set
				{
					LLHICHBEACF = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= ACJEFEGGNED.GetHashCode();
				if (PAFCOOAMNJC != 0)
				{
					num ^= PAFCOOAMNJC.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				ACJEFEGGNED.WriteTo(ref PIDKCNDGKEF, KMHKJILKGAG);
				if (PAFCOOAMNJC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(PAFCOOAMNJC);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BDIFMMHDLOO()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(BDIFMMHDLOO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!ACJEFEGGNED.Equals(FAGMGGJEEDO.ACJEFEGGNED))
				{
					return false;
				}
				if (PAFCOOAMNJC != FAGMGGJEEDO.PAFCOOAMNJC)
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
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BDIFMMHDLOO(BDIFMMHDLOO FAGMGGJEEDO)
				: this()
			{
				ACJEFEGGNED = FAGMGGJEEDO.ACJEFEGGNED.Clone();
				LLHICHBEACF = FAGMGGJEEDO.LLHICHBEACF;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as BDIFMMHDLOO);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(BDIFMMHDLOO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					ACJEFEGGNED.Add(FAGMGGJEEDO.ACJEFEGGNED);
					if (FAGMGGJEEDO.PAFCOOAMNJC != 0)
					{
						PAFCOOAMNJC = FAGMGGJEEDO.PAFCOOAMNJC;
					}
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
					switch (num)
					{
					default:
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
						break;
					case 10u:
						ACJEFEGGNED.AddEntriesFrom(ref NJLELAOLJLP, KMHKJILKGAG);
						break;
					case 16u:
						PAFCOOAMNJC = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BDIFMMHDLOO Clone()
			{
				return new BDIFMMHDLOO(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += ACJEFEGGNED.CalculateSize(KMHKJILKGAG);
				if (PAFCOOAMNJC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PAFCOOAMNJC);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}

		public sealed class EGMGDDJOEJB : IMessage<EGMGDDJOEJB>, IMessage, IEquatable<EGMGDDJOEJB>, IDeepCloneable<EGMGDDJOEJB>, IBufferMessage
		{
			private static readonly MessageParser<EGMGDDJOEJB> MMNJJHHIGGP = new MessageParser<EGMGDDJOEJB>(() => new EGMGDDJOEJB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int PJCKKIAFHJC = 1;

			private static readonly FieldCodec<uint> EEFOJMCKGGO = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> MDCFLNAMNAK = new RepeatedField<uint>();

			public const int HOHNPMEEPCI = 2;

			private uint LLHICHBEACF;

			public const int AMDJDNMCBDJ = 3;

			private uint PMBCIJGCFAH;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<EGMGDDJOEJB> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JOINEEFKECC.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> HGCFJCOPOND => MDCFLNAMNAK;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint PAFCOOAMNJC
			{
				get
				{
					return LLHICHBEACF;
				}
				set
				{
					LLHICHBEACF = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint GFNLJFPHGHP
			{
				get
				{
					return PMBCIJGCFAH;
				}
				set
				{
					PMBCIJGCFAH = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as EGMGDDJOEJB);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= MDCFLNAMNAK.GetHashCode();
				if (PAFCOOAMNJC != 0)
				{
					num ^= PAFCOOAMNJC.GetHashCode();
				}
				if (GFNLJFPHGHP != 0)
				{
					num ^= GFNLJFPHGHP.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(EGMGDDJOEJB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!MDCFLNAMNAK.Equals(FAGMGGJEEDO.MDCFLNAMNAK))
				{
					return false;
				}
				if (PAFCOOAMNJC != FAGMGGJEEDO.PAFCOOAMNJC)
				{
					return false;
				}
				if (GFNLJFPHGHP != FAGMGGJEEDO.GFNLJFPHGHP)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				MDCFLNAMNAK.WriteTo(ref PIDKCNDGKEF, EEFOJMCKGGO);
				if (PAFCOOAMNJC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(PAFCOOAMNJC);
				}
				if (GFNLJFPHGHP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(GFNLJFPHGHP);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EGMGDDJOEJB Clone()
			{
				return new EGMGDDJOEJB(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += MDCFLNAMNAK.CalculateSize(EEFOJMCKGGO);
				if (PAFCOOAMNJC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PAFCOOAMNJC);
				}
				if (GFNLJFPHGHP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(GFNLJFPHGHP);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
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
						MDCFLNAMNAK.AddEntriesFrom(ref NJLELAOLJLP, EEFOJMCKGGO);
						break;
					case 16u:
						PAFCOOAMNJC = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						GFNLJFPHGHP = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(EGMGDDJOEJB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					MDCFLNAMNAK.Add(FAGMGGJEEDO.MDCFLNAMNAK);
					if (FAGMGGJEEDO.PAFCOOAMNJC != 0)
					{
						PAFCOOAMNJC = FAGMGGJEEDO.PAFCOOAMNJC;
					}
					if (FAGMGGJEEDO.GFNLJFPHGHP != 0)
					{
						GFNLJFPHGHP = FAGMGGJEEDO.GFNLJFPHGHP;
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
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EGMGDDJOEJB()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EGMGDDJOEJB(EGMGDDJOEJB FAGMGGJEEDO)
				: this()
			{
				MDCFLNAMNAK = FAGMGGJEEDO.MDCFLNAMNAK.Clone();
				LLHICHBEACF = FAGMGGJEEDO.LLHICHBEACF;
				PMBCIJGCFAH = FAGMGGJEEDO.PMBCIJGCFAH;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class ONLDENGKLMK : IMessage<ONLDENGKLMK>, IMessage, IEquatable<ONLDENGKLMK>, IDeepCloneable<ONLDENGKLMK>, IBufferMessage
		{
			private static readonly MessageParser<ONLDENGKLMK> MMNJJHHIGGP = new MessageParser<ONLDENGKLMK>(() => new ONLDENGKLMK());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int HNEOOKPKFCH = 1;

			private static readonly FieldCodec<uint> IPKKEPKIOJD = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> BNEFOEIFOCH = new RepeatedField<uint>();

			public const int HOHNPMEEPCI = 2;

			private uint LLHICHBEACF;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<ONLDENGKLMK> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => JOINEEFKECC.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> DFGMDPABJHD => BNEFOEIFOCH;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint PAFCOOAMNJC
			{
				get
				{
					return LLHICHBEACF;
				}
				set
				{
					LLHICHBEACF = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += BNEFOEIFOCH.CalculateSize(IPKKEPKIOJD);
				if (PAFCOOAMNJC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PAFCOOAMNJC);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(ONLDENGKLMK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!BNEFOEIFOCH.Equals(FAGMGGJEEDO.BNEFOEIFOCH))
				{
					return false;
				}
				if (PAFCOOAMNJC != FAGMGGJEEDO.PAFCOOAMNJC)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(ONLDENGKLMK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					BNEFOEIFOCH.Add(FAGMGGJEEDO.BNEFOEIFOCH);
					if (FAGMGGJEEDO.PAFCOOAMNJC != 0)
					{
						PAFCOOAMNJC = FAGMGGJEEDO.PAFCOOAMNJC;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				BNEFOEIFOCH.WriteTo(ref PIDKCNDGKEF, IPKKEPKIOJD);
				if (PAFCOOAMNJC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(PAFCOOAMNJC);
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
						BNEFOEIFOCH.AddEntriesFrom(ref NJLELAOLJLP, IPKKEPKIOJD);
						break;
					case 16u:
						PAFCOOAMNJC = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ONLDENGKLMK(ONLDENGKLMK FAGMGGJEEDO)
				: this()
			{
				BNEFOEIFOCH = FAGMGGJEEDO.BNEFOEIFOCH.Clone();
				LLHICHBEACF = FAGMGGJEEDO.LLHICHBEACF;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ONLDENGKLMK()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as ONLDENGKLMK);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ONLDENGKLMK Clone()
			{
				return new ONLDENGKLMK(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= BNEFOEIFOCH.GetHashCode();
				if (PAFCOOAMNJC != 0)
				{
					num ^= PAFCOOAMNJC.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}
		}

		public sealed class JCMPOJIAAIB : IMessage<JCMPOJIAAIB>, IMessage, IEquatable<JCMPOJIAAIB>, IDeepCloneable<JCMPOJIAAIB>, IBufferMessage
		{
			private static readonly MessageParser<JCMPOJIAAIB> MMNJJHHIGGP = new MessageParser<JCMPOJIAAIB>(() => new JCMPOJIAAIB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int FGLJNCELMCG = 1;

			private static readonly FieldCodec<uint> HFOKKIOGGGG = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> COHCGBNJLNA = new RepeatedField<uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<JCMPOJIAAIB> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => JOINEEFKECC.AJBGJDMNCDO.NestedTypes.get_Item(3);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> APCDOKMCMFL => COHCGBNJLNA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					if (num != 8 && num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						COHCGBNJLNA.AddEntriesFrom(ref NJLELAOLJLP, HFOKKIOGGGG);
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JCMPOJIAAIB Clone()
			{
				return new JCMPOJIAAIB(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += COHCGBNJLNA.CalculateSize(HFOKKIOGGGG);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				COHCGBNJLNA.WriteTo(ref PIDKCNDGKEF, HFOKKIOGGGG);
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
			public bool Equals(JCMPOJIAAIB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!COHCGBNJLNA.Equals(FAGMGGJEEDO.COHCGBNJLNA))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(JCMPOJIAAIB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					COHCGBNJLNA.Add(FAGMGGJEEDO.COHCGBNJLNA);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as JCMPOJIAAIB);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JCMPOJIAAIB(JCMPOJIAAIB FAGMGGJEEDO)
				: this()
			{
				COHCGBNJLNA = FAGMGGJEEDO.COHCGBNJLNA.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JCMPOJIAAIB()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= COHCGBNJLNA.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}
		}

		public sealed class IPJGEONILMG : IMessage<IPJGEONILMG>, IMessage, IEquatable<IPJGEONILMG>, IDeepCloneable<IPJGEONILMG>, IBufferMessage
		{
			private static readonly MessageParser<IPJGEONILMG> MMNJJHHIGGP = new MessageParser<IPJGEONILMG>(() => new IPJGEONILMG());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int CBDOLPMDMBL = 1;

			private static readonly FieldCodec<uint> IAFPABLIJAL = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> FDMGNBGPNKB = new RepeatedField<uint>();

			public const int HOHNPMEEPCI = 2;

			private uint LLHICHBEACF;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<IPJGEONILMG> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JOINEEFKECC.AJBGJDMNCDO.NestedTypes.get_Item(4);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> LNACJKKBFCK => FDMGNBGPNKB;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint PAFCOOAMNJC
			{
				get
				{
					return LLHICHBEACF;
				}
				set
				{
					LLHICHBEACF = value;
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
			public IPJGEONILMG Clone()
			{
				return new IPJGEONILMG(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as IPJGEONILMG);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(IPJGEONILMG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					FDMGNBGPNKB.Add(FAGMGGJEEDO.FDMGNBGPNKB);
					if (FAGMGGJEEDO.PAFCOOAMNJC != 0)
					{
						PAFCOOAMNJC = FAGMGGJEEDO.PAFCOOAMNJC;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= FDMGNBGPNKB.GetHashCode();
				if (PAFCOOAMNJC != 0)
				{
					num ^= PAFCOOAMNJC.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(IPJGEONILMG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!FDMGNBGPNKB.Equals(FAGMGGJEEDO.FDMGNBGPNKB))
				{
					return false;
				}
				if (PAFCOOAMNJC != FAGMGGJEEDO.PAFCOOAMNJC)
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
			public IPJGEONILMG(IPJGEONILMG FAGMGGJEEDO)
				: this()
			{
				FDMGNBGPNKB = FAGMGGJEEDO.FDMGNBGPNKB.Clone();
				LLHICHBEACF = FAGMGGJEEDO.LLHICHBEACF;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				FDMGNBGPNKB.WriteTo(ref PIDKCNDGKEF, IAFPABLIJAL);
				if (PAFCOOAMNJC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(PAFCOOAMNJC);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IPJGEONILMG()
			{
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
						FDMGNBGPNKB.AddEntriesFrom(ref NJLELAOLJLP, IAFPABLIJAL);
						break;
					case 16u:
						PAFCOOAMNJC = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += FDMGNBGPNKB.CalculateSize(IAFPABLIJAL);
				if (PAFCOOAMNJC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PAFCOOAMNJC);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}

		public sealed class DGGHMPGCPKN : IMessage<DGGHMPGCPKN>, IMessage, IEquatable<DGGHMPGCPKN>, IDeepCloneable<DGGHMPGCPKN>, IBufferMessage
		{
			private static readonly MessageParser<DGGHMPGCPKN> MMNJJHHIGGP = new MessageParser<DGGHMPGCPKN>(() => new DGGHMPGCPKN());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int ABAFNKLDHBA = 1;

			private uint NOINJAEKDNP;

			public const int KCNEOGDJKJE = 2;

			private static readonly MapField<uint, uint>.Codec OLGJEEJJBGF = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 18u);

			private readonly MapField<uint, uint> GLCAGNMIGMP = new MapField<uint, uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<DGGHMPGCPKN> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JOINEEFKECC.AJBGJDMNCDO.NestedTypes.get_Item(5);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint LIHAIAPLGMA
			{
				get
				{
					return NOINJAEKDNP;
				}
				set
				{
					NOINJAEKDNP = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, uint> POHPPHJJAOK => GLCAGNMIGMP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(DGGHMPGCPKN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (LIHAIAPLGMA != FAGMGGJEEDO.LIHAIAPLGMA)
				{
					return false;
				}
				if (!POHPPHJJAOK.Equals(FAGMGGJEEDO.POHPPHJJAOK))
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
				if (LIHAIAPLGMA != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(LIHAIAPLGMA);
				}
				num += GLCAGNMIGMP.CalculateSize(OLGJEEJJBGF);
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
						LIHAIAPLGMA = NJLELAOLJLP.ReadUInt32();
						break;
					case 18u:
						GLCAGNMIGMP.AddEntriesFrom(ref NJLELAOLJLP, OLGJEEJJBGF);
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (LIHAIAPLGMA != 0)
				{
					num ^= LIHAIAPLGMA.GetHashCode();
				}
				num ^= POHPPHJJAOK.GetHashCode();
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DGGHMPGCPKN Clone()
			{
				return new DGGHMPGCPKN(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DGGHMPGCPKN()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (LIHAIAPLGMA != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(LIHAIAPLGMA);
				}
				GLCAGNMIGMP.WriteTo(ref PIDKCNDGKEF, OLGJEEJJBGF);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(DGGHMPGCPKN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.LIHAIAPLGMA != 0)
					{
						LIHAIAPLGMA = FAGMGGJEEDO.LIHAIAPLGMA;
					}
					GLCAGNMIGMP.Add(FAGMGGJEEDO.GLCAGNMIGMP);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DGGHMPGCPKN(DGGHMPGCPKN FAGMGGJEEDO)
				: this()
			{
				NOINJAEKDNP = FAGMGGJEEDO.NOINJAEKDNP;
				GLCAGNMIGMP = FAGMGGJEEDO.GLCAGNMIGMP.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as DGGHMPGCPKN);
			}
		}

		public sealed class ECLPPLPPJOG : IMessage<ECLPPLPPJOG>, IMessage, IEquatable<ECLPPLPPJOG>, IDeepCloneable<ECLPPLPPJOG>, IBufferMessage
		{
			private static readonly MessageParser<ECLPPLPPJOG> MMNJJHHIGGP = new MessageParser<ECLPPLPPJOG>(() => new ECLPPLPPJOG());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int KEOIKNKOFNC = 1;

			private uint FNPMLEMHJGL;

			public const int OPFLGFINMOB = 2;

			private bool ACFLEDIEAEG;

			public const int PANKHMOOLDF = 3;

			private bool BLCBEGMPCHA;

			public const int DGOBBDEGENA = 4;

			private bool NANJPINOMEK;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<ECLPPLPPJOG> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => JOINEEFKECC.AJBGJDMNCDO.NestedTypes.get_Item(6);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint IEPCHPLIGJL
			{
				get
				{
					return FNPMLEMHJGL;
				}
				set
				{
					FNPMLEMHJGL = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool JKPOJKJHLAM
			{
				get
				{
					return ACFLEDIEAEG;
				}
				set
				{
					ACFLEDIEAEG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool GKEMKIKHKPO
			{
				get
				{
					return BLCBEGMPCHA;
				}
				set
				{
					BLCBEGMPCHA = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool FKHKJLLHDAL
			{
				get
				{
					return NANJPINOMEK;
				}
				set
				{
					NANJPINOMEK = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(ECLPPLPPJOG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (IEPCHPLIGJL != FAGMGGJEEDO.IEPCHPLIGJL)
				{
					return false;
				}
				if (JKPOJKJHLAM != FAGMGGJEEDO.JKPOJKJHLAM)
				{
					return false;
				}
				if (GKEMKIKHKPO != FAGMGGJEEDO.GKEMKIKHKPO)
				{
					return false;
				}
				if (FKHKJLLHDAL != FAGMGGJEEDO.FKHKJLLHDAL)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ECLPPLPPJOG Clone()
			{
				return new ECLPPLPPJOG(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (IEPCHPLIGJL != 0)
				{
					num ^= IEPCHPLIGJL.GetHashCode();
				}
				if (JKPOJKJHLAM)
				{
					num ^= JKPOJKJHLAM.GetHashCode();
				}
				if (GKEMKIKHKPO)
				{
					num ^= GKEMKIKHKPO.GetHashCode();
				}
				if (FKHKJLLHDAL)
				{
					num ^= FKHKJLLHDAL.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (IEPCHPLIGJL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(IEPCHPLIGJL);
				}
				if (JKPOJKJHLAM)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteBool(JKPOJKJHLAM);
				}
				if (GKEMKIKHKPO)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteBool(GKEMKIKHKPO);
				}
				if (FKHKJLLHDAL)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteBool(FKHKJLLHDAL);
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
						IEPCHPLIGJL = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						JKPOJKJHLAM = NJLELAOLJLP.ReadBool();
						break;
					case 24u:
						GKEMKIKHKPO = NJLELAOLJLP.ReadBool();
						break;
					case 32u:
						FKHKJLLHDAL = NJLELAOLJLP.ReadBool();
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
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ECLPPLPPJOG(ECLPPLPPJOG FAGMGGJEEDO)
				: this()
			{
				FNPMLEMHJGL = FAGMGGJEEDO.FNPMLEMHJGL;
				ACFLEDIEAEG = FAGMGGJEEDO.ACFLEDIEAEG;
				BLCBEGMPCHA = FAGMGGJEEDO.BLCBEGMPCHA;
				NANJPINOMEK = FAGMGGJEEDO.NANJPINOMEK;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (IEPCHPLIGJL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(IEPCHPLIGJL);
				}
				if (JKPOJKJHLAM)
				{
					num += 2;
				}
				if (GKEMKIKHKPO)
				{
					num += 2;
				}
				if (FKHKJLLHDAL)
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
			public void MergeFrom(ECLPPLPPJOG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.IEPCHPLIGJL != 0)
					{
						IEPCHPLIGJL = FAGMGGJEEDO.IEPCHPLIGJL;
					}
					if (FAGMGGJEEDO.JKPOJKJHLAM)
					{
						JKPOJKJHLAM = FAGMGGJEEDO.JKPOJKJHLAM;
					}
					if (FAGMGGJEEDO.GKEMKIKHKPO)
					{
						GKEMKIKHKPO = FAGMGGJEEDO.GKEMKIKHKPO;
					}
					if (FAGMGGJEEDO.FKHKJLLHDAL)
					{
						FKHKJLLHDAL = FAGMGGJEEDO.FKHKJLLHDAL;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ECLPPLPPJOG()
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as ECLPPLPPJOG);
			}
		}

		public sealed class DEIAMEIKGLH : IMessage<DEIAMEIKGLH>, IMessage, IEquatable<DEIAMEIKGLH>, IDeepCloneable<DEIAMEIKGLH>, IBufferMessage
		{
			private static readonly MessageParser<DEIAMEIKGLH> MMNJJHHIGGP = new MessageParser<DEIAMEIKGLH>(() => new DEIAMEIKGLH());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GBDHDCOKKAH = 1;

			private uint HCOJDKJBFPP;

			public const int NHJDKFINDCD = 2;

			private static readonly FieldCodec<uint> ILLKNLOCILA = FieldCodec.ForUInt32(18u);

			private readonly RepeatedField<uint> OCMJKBFJFMF = new RepeatedField<uint>();

			public const int CIHDJPOEAEL = 3;

			private bool MMBJGPEKMKG;

			public const int LAAINIFBLJG = 4;

			private bool LIGEFJNHDGA;

			public const int HPLOKHOMPMP = 5;

			private DEIAMEIKGLH NFMHNLCFLPD;

			public const int OJALBAOPBPP = 6;

			private bool BIPKNIPCBIG;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<DEIAMEIKGLH> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JOINEEFKECC.AJBGJDMNCDO.NestedTypes.get_Item(7);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint EGMMPPMFOHG
			{
				get
				{
					return HCOJDKJBFPP;
				}
				set
				{
					HCOJDKJBFPP = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> FHLHKEINJIN => OCMJKBFJFMF;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool CHBHOPHEGHL
			{
				get
				{
					return MMBJGPEKMKG;
				}
				set
				{
					MMBJGPEKMKG = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool ALLHIIJICGC
			{
				get
				{
					return LIGEFJNHDGA;
				}
				set
				{
					LIGEFJNHDGA = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DEIAMEIKGLH MBGKEEIAPJK
			{
				get
				{
					return NFMHNLCFLPD;
				}
				set
				{
					NFMHNLCFLPD = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool CFCMIJEIGMF
			{
				get
				{
					return BIPKNIPCBIG;
				}
				set
				{
					BIPKNIPCBIG = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (EGMMPPMFOHG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(EGMMPPMFOHG);
				}
				OCMJKBFJFMF.WriteTo(ref PIDKCNDGKEF, ILLKNLOCILA);
				if (CHBHOPHEGHL)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteBool(CHBHOPHEGHL);
				}
				if (ALLHIIJICGC)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteBool(ALLHIIJICGC);
				}
				if (NFMHNLCFLPD != null)
				{
					PIDKCNDGKEF.WriteRawTag(42);
					PIDKCNDGKEF.WriteMessage(MBGKEEIAPJK);
				}
				if (CFCMIJEIGMF)
				{
					PIDKCNDGKEF.WriteRawTag(48);
					PIDKCNDGKEF.WriteBool(CFCMIJEIGMF);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (EGMMPPMFOHG != 0)
				{
					num ^= EGMMPPMFOHG.GetHashCode();
				}
				num ^= OCMJKBFJFMF.GetHashCode();
				if (CHBHOPHEGHL)
				{
					num ^= CHBHOPHEGHL.GetHashCode();
				}
				if (ALLHIIJICGC)
				{
					num ^= ALLHIIJICGC.GetHashCode();
				}
				if (NFMHNLCFLPD != null)
				{
					num ^= MBGKEEIAPJK.GetHashCode();
				}
				if (CFCMIJEIGMF)
				{
					num ^= CFCMIJEIGMF.GetHashCode();
				}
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(DEIAMEIKGLH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (EGMMPPMFOHG != FAGMGGJEEDO.EGMMPPMFOHG)
				{
					return false;
				}
				if (!OCMJKBFJFMF.Equals(FAGMGGJEEDO.OCMJKBFJFMF))
				{
					return false;
				}
				if (CHBHOPHEGHL != FAGMGGJEEDO.CHBHOPHEGHL)
				{
					return false;
				}
				if (ALLHIIJICGC != FAGMGGJEEDO.ALLHIIJICGC)
				{
					return false;
				}
				if (!object.Equals(MBGKEEIAPJK, FAGMGGJEEDO.MBGKEEIAPJK))
				{
					return false;
				}
				if (CFCMIJEIGMF != FAGMGGJEEDO.CFCMIJEIGMF)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(DEIAMEIKGLH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.EGMMPPMFOHG != 0)
				{
					EGMMPPMFOHG = FAGMGGJEEDO.EGMMPPMFOHG;
				}
				OCMJKBFJFMF.Add(FAGMGGJEEDO.OCMJKBFJFMF);
				if (FAGMGGJEEDO.CHBHOPHEGHL)
				{
					CHBHOPHEGHL = FAGMGGJEEDO.CHBHOPHEGHL;
				}
				if (FAGMGGJEEDO.ALLHIIJICGC)
				{
					ALLHIIJICGC = FAGMGGJEEDO.ALLHIIJICGC;
				}
				if (FAGMGGJEEDO.NFMHNLCFLPD != null)
				{
					if (NFMHNLCFLPD == null)
					{
						MBGKEEIAPJK = new DEIAMEIKGLH();
					}
					MBGKEEIAPJK.MergeFrom(FAGMGGJEEDO.MBGKEEIAPJK);
				}
				if (FAGMGGJEEDO.CFCMIJEIGMF)
				{
					CFCMIJEIGMF = FAGMGGJEEDO.CFCMIJEIGMF;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DEIAMEIKGLH(DEIAMEIKGLH FAGMGGJEEDO)
				: this()
			{
				HCOJDKJBFPP = FAGMGGJEEDO.HCOJDKJBFPP;
				OCMJKBFJFMF = FAGMGGJEEDO.OCMJKBFJFMF.Clone();
				MMBJGPEKMKG = FAGMGGJEEDO.MMBJGPEKMKG;
				LIGEFJNHDGA = FAGMGGJEEDO.LIGEFJNHDGA;
				NFMHNLCFLPD = ((FAGMGGJEEDO.NFMHNLCFLPD != null) ? FAGMGGJEEDO.NFMHNLCFLPD.Clone() : null);
				BIPKNIPCBIG = FAGMGGJEEDO.BIPKNIPCBIG;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
						EGMMPPMFOHG = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
					case 18u:
						OCMJKBFJFMF.AddEntriesFrom(ref NJLELAOLJLP, ILLKNLOCILA);
						break;
					case 24u:
						CHBHOPHEGHL = NJLELAOLJLP.ReadBool();
						break;
					case 32u:
						ALLHIIJICGC = NJLELAOLJLP.ReadBool();
						break;
					case 42u:
						if (NFMHNLCFLPD == null)
						{
							MBGKEEIAPJK = new DEIAMEIKGLH();
						}
						NJLELAOLJLP.ReadMessage(MBGKEEIAPJK);
						break;
					case 48u:
						CFCMIJEIGMF = NJLELAOLJLP.ReadBool();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DEIAMEIKGLH()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (EGMMPPMFOHG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(EGMMPPMFOHG);
				}
				num += OCMJKBFJFMF.CalculateSize(ILLKNLOCILA);
				if (CHBHOPHEGHL)
				{
					num += 2;
				}
				if (ALLHIIJICGC)
				{
					num += 2;
				}
				if (NFMHNLCFLPD != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(MBGKEEIAPJK);
				}
				if (CFCMIJEIGMF)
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
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DEIAMEIKGLH Clone()
			{
				return new DEIAMEIKGLH(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as DEIAMEIKGLH);
			}
		}

		public sealed class MEAPPBIDLGI : IMessage<MEAPPBIDLGI>, IMessage, IEquatable<MEAPPBIDLGI>, IDeepCloneable<MEAPPBIDLGI>, IBufferMessage
		{
			private static readonly MessageParser<MEAPPBIDLGI> MMNJJHHIGGP = new MessageParser<MEAPPBIDLGI>(() => new MEAPPBIDLGI());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OIOIAIJKDPD = 1;

			private uint PBIAOLFIJOP;

			public const int DMBLANODMLL = 2;

			private uint AKOBLLEIPPI;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<MEAPPBIDLGI> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JOINEEFKECC.AJBGJDMNCDO.NestedTypes.get_Item(8);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint HFECNFHCGGM
			{
				get
				{
					return PBIAOLFIJOP;
				}
				set
				{
					PBIAOLFIJOP = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint MBDABOECGJH
			{
				get
				{
					return AKOBLLEIPPI;
				}
				set
				{
					AKOBLLEIPPI = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (HFECNFHCGGM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(HFECNFHCGGM);
				}
				if (MBDABOECGJH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(MBDABOECGJH);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MEAPPBIDLGI()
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
			public void MergeFrom(MEAPPBIDLGI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.HFECNFHCGGM != 0)
					{
						HFECNFHCGGM = FAGMGGJEEDO.HFECNFHCGGM;
					}
					if (FAGMGGJEEDO.MBDABOECGJH != 0)
					{
						MBDABOECGJH = FAGMGGJEEDO.MBDABOECGJH;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MEAPPBIDLGI Clone()
			{
				return new MEAPPBIDLGI(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MEAPPBIDLGI(MEAPPBIDLGI FAGMGGJEEDO)
				: this()
			{
				PBIAOLFIJOP = FAGMGGJEEDO.PBIAOLFIJOP;
				AKOBLLEIPPI = FAGMGGJEEDO.AKOBLLEIPPI;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (HFECNFHCGGM != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(HFECNFHCGGM);
				}
				if (MBDABOECGJH != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(MBDABOECGJH);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as MEAPPBIDLGI);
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
						HFECNFHCGGM = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						MBDABOECGJH = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (HFECNFHCGGM != 0)
				{
					num ^= HFECNFHCGGM.GetHashCode();
				}
				if (MBDABOECGJH != 0)
				{
					num ^= MBDABOECGJH.GetHashCode();
				}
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
			public bool Equals(MEAPPBIDLGI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (HFECNFHCGGM != FAGMGGJEEDO.HFECNFHCGGM)
				{
					return false;
				}
				if (MBDABOECGJH != FAGMGGJEEDO.MBDABOECGJH)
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
		}
	}

	private static readonly MessageParser<JOINEEFKECC> MMNJJHHIGGP = new MessageParser<JOINEEFKECC>(() => new JOINEEFKECC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LKPBJFDBGIJ = 1;

	public const int GOMKDOADGLI = 2;

	public const int BEDLFONJJDG = 3;

	public const int AGNPGPHKLIE = 4;

	public const int AFDLJKJACPF = 5;

	public const int AIBDEODLPIP = 6;

	public const int GBMPNJEKFEA = 7;

	public const int CHGAPDBIDNJ = 8;

	public const int BJGMBKNHGMA = 9;

	private uint DPGBOBOLFMH;

	public const int DOMMDMCHAJF = 10;

	private bool KGHJCPCHFIB;

	private object BPBFDECJNGD;

	private GGEEBLJIJJN FMOBMMGKNCF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<JOINEEFKECC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => RougeReflection.Descriptor.MessageTypes.get_Item(37);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OIAGIPBPLIG.BDIFMMHDLOO NNLNCDFHMCM
	{
		get
		{
			if (FMOBMMGKNCF != GGEEBLJIJJN.Guns)
			{
				return null;
			}
			return (OIAGIPBPLIG.BDIFMMHDLOO)BPBFDECJNGD;
		}
		set
		{
			BPBFDECJNGD = value;
			FMOBMMGKNCF = ((value != null) ? GGEEBLJIJJN.Guns : GGEEBLJIJJN.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OIAGIPBPLIG.EGMGDDJOEJB BOGGAAAKMCA
	{
		get
		{
			if (FMOBMMGKNCF != GGEEBLJIJJN.Chips)
			{
				return null;
			}
			return (OIAGIPBPLIG.EGMGDDJOEJB)BPBFDECJNGD;
		}
		set
		{
			BPBFDECJNGD = value;
			FMOBMMGKNCF = ((value != null) ? GGEEBLJIJJN.Chips : GGEEBLJIJJN.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OIAGIPBPLIG.ONLDENGKLMK GDGDELMJCPI
	{
		get
		{
			if (FMOBMMGKNCF != GGEEBLJIJJN.Precious)
			{
				return null;
			}
			return (OIAGIPBPLIG.ONLDENGKLMK)BPBFDECJNGD;
		}
		set
		{
			BPBFDECJNGD = value;
			FMOBMMGKNCF = ((value != null) ? GGEEBLJIJJN.Precious : GGEEBLJIJJN.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OIAGIPBPLIG.JCMPOJIAAIB OLDCFFCHHMK
	{
		get
		{
			if (FMOBMMGKNCF != GGEEBLJIJJN.Items)
			{
				return null;
			}
			return (OIAGIPBPLIG.JCMPOJIAAIB)BPBFDECJNGD;
		}
		set
		{
			BPBFDECJNGD = value;
			FMOBMMGKNCF = ((value != null) ? GGEEBLJIJJN.Items : GGEEBLJIJJN.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OIAGIPBPLIG.IPJGEONILMG JECALPKCGAH
	{
		get
		{
			if (FMOBMMGKNCF != GGEEBLJIJJN.Buff)
			{
				return null;
			}
			return (OIAGIPBPLIG.IPJGEONILMG)BPBFDECJNGD;
		}
		set
		{
			BPBFDECJNGD = value;
			FMOBMMGKNCF = ((value != null) ? GGEEBLJIJJN.Buff : GGEEBLJIJJN.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OIAGIPBPLIG.ECLPPLPPJOG HJCHLNLOBIE
	{
		get
		{
			if (FMOBMMGKNCF != GGEEBLJIJJN.Battle)
			{
				return null;
			}
			return (OIAGIPBPLIG.ECLPPLPPJOG)BPBFDECJNGD;
		}
		set
		{
			BPBFDECJNGD = value;
			FMOBMMGKNCF = ((value != null) ? GGEEBLJIJJN.Battle : GGEEBLJIJJN.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OIAGIPBPLIG.DEIAMEIKGLH CGIENHDBKFE
	{
		get
		{
			if (FMOBMMGKNCF != GGEEBLJIJJN.Event)
			{
				return null;
			}
			return (OIAGIPBPLIG.DEIAMEIKGLH)BPBFDECJNGD;
		}
		set
		{
			BPBFDECJNGD = value;
			FMOBMMGKNCF = ((value != null) ? GGEEBLJIJJN.Event : GGEEBLJIJJN.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OIAGIPBPLIG.DGGHMPGCPKN CKAMNIGDBJH
	{
		get
		{
			if (FMOBMMGKNCF != GGEEBLJIJJN.Upgrade)
			{
				return null;
			}
			return (OIAGIPBPLIG.DGGHMPGCPKN)BPBFDECJNGD;
		}
		set
		{
			BPBFDECJNGD = value;
			FMOBMMGKNCF = ((value != null) ? GGEEBLJIJJN.Upgrade : GGEEBLJIJJN.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FGGEABAEABB
	{
		get
		{
			return DPGBOBOLFMH;
		}
		set
		{
			DPGBOBOLFMH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool FANJKNIMFGI
	{
		get
		{
			return KGHJCPCHFIB;
		}
		set
		{
			KGHJCPCHFIB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public GGEEBLJIJJN HDPCLHELLKA => FMOBMMGKNCF;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JOINEEFKECC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(NNLNCDFHMCM, FAGMGGJEEDO.NNLNCDFHMCM))
		{
			return false;
		}
		if (!object.Equals(BOGGAAAKMCA, FAGMGGJEEDO.BOGGAAAKMCA))
		{
			return false;
		}
		if (!object.Equals(GDGDELMJCPI, FAGMGGJEEDO.GDGDELMJCPI))
		{
			return false;
		}
		if (!object.Equals(OLDCFFCHHMK, FAGMGGJEEDO.OLDCFFCHHMK))
		{
			return false;
		}
		if (!object.Equals(JECALPKCGAH, FAGMGGJEEDO.JECALPKCGAH))
		{
			return false;
		}
		if (!object.Equals(HJCHLNLOBIE, FAGMGGJEEDO.HJCHLNLOBIE))
		{
			return false;
		}
		if (!object.Equals(CGIENHDBKFE, FAGMGGJEEDO.CGIENHDBKFE))
		{
			return false;
		}
		if (!object.Equals(CKAMNIGDBJH, FAGMGGJEEDO.CKAMNIGDBJH))
		{
			return false;
		}
		if (FGGEABAEABB != FAGMGGJEEDO.FGGEABAEABB)
		{
			return false;
		}
		if (FANJKNIMFGI != FAGMGGJEEDO.FANJKNIMFGI)
		{
			return false;
		}
		if (HDPCLHELLKA != FAGMGGJEEDO.HDPCLHELLKA)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JOINEEFKECC Clone()
	{
		return new JOINEEFKECC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FMOBMMGKNCF == GGEEBLJIJJN.Guns)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(NNLNCDFHMCM);
		}
		if (FMOBMMGKNCF == GGEEBLJIJJN.Chips)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(BOGGAAAKMCA);
		}
		if (FMOBMMGKNCF == GGEEBLJIJJN.Precious)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(GDGDELMJCPI);
		}
		if (FMOBMMGKNCF == GGEEBLJIJJN.Items)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(OLDCFFCHHMK);
		}
		if (FMOBMMGKNCF == GGEEBLJIJJN.Buff)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(JECALPKCGAH);
		}
		if (FMOBMMGKNCF == GGEEBLJIJJN.Battle)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(HJCHLNLOBIE);
		}
		if (FMOBMMGKNCF == GGEEBLJIJJN.Event)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(CGIENHDBKFE);
		}
		if (FMOBMMGKNCF == GGEEBLJIJJN.Upgrade)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(CKAMNIGDBJH);
		}
		if (FGGEABAEABB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(72);
			PIDKCNDGKEF.WriteUInt32(FGGEABAEABB);
		}
		if (FANJKNIMFGI)
		{
			PIDKCNDGKEF.WriteRawTag(80);
			PIDKCNDGKEF.WriteBool(FANJKNIMFGI);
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
		return Equals(FAGMGGJEEDO as JOINEEFKECC);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
			case 10u:
			{
				OIAGIPBPLIG.BDIFMMHDLOO bDIFMMHDLOO = new OIAGIPBPLIG.BDIFMMHDLOO();
				if (FMOBMMGKNCF == GGEEBLJIJJN.Guns)
				{
					bDIFMMHDLOO.MergeFrom(NNLNCDFHMCM);
				}
				NJLELAOLJLP.ReadMessage(bDIFMMHDLOO);
				NNLNCDFHMCM = bDIFMMHDLOO;
				break;
			}
			case 18u:
			{
				OIAGIPBPLIG.EGMGDDJOEJB eGMGDDJOEJB = new OIAGIPBPLIG.EGMGDDJOEJB();
				if (FMOBMMGKNCF == GGEEBLJIJJN.Chips)
				{
					eGMGDDJOEJB.MergeFrom(BOGGAAAKMCA);
				}
				NJLELAOLJLP.ReadMessage(eGMGDDJOEJB);
				BOGGAAAKMCA = eGMGDDJOEJB;
				break;
			}
			case 26u:
			{
				OIAGIPBPLIG.ONLDENGKLMK oNLDENGKLMK = new OIAGIPBPLIG.ONLDENGKLMK();
				if (FMOBMMGKNCF == GGEEBLJIJJN.Precious)
				{
					oNLDENGKLMK.MergeFrom(GDGDELMJCPI);
				}
				NJLELAOLJLP.ReadMessage(oNLDENGKLMK);
				GDGDELMJCPI = oNLDENGKLMK;
				break;
			}
			case 34u:
			{
				OIAGIPBPLIG.JCMPOJIAAIB jCMPOJIAAIB = new OIAGIPBPLIG.JCMPOJIAAIB();
				if (FMOBMMGKNCF == GGEEBLJIJJN.Items)
				{
					jCMPOJIAAIB.MergeFrom(OLDCFFCHHMK);
				}
				NJLELAOLJLP.ReadMessage(jCMPOJIAAIB);
				OLDCFFCHHMK = jCMPOJIAAIB;
				break;
			}
			case 42u:
			{
				OIAGIPBPLIG.IPJGEONILMG iPJGEONILMG = new OIAGIPBPLIG.IPJGEONILMG();
				if (FMOBMMGKNCF == GGEEBLJIJJN.Buff)
				{
					iPJGEONILMG.MergeFrom(JECALPKCGAH);
				}
				NJLELAOLJLP.ReadMessage(iPJGEONILMG);
				JECALPKCGAH = iPJGEONILMG;
				break;
			}
			case 50u:
			{
				OIAGIPBPLIG.ECLPPLPPJOG eCLPPLPPJOG = new OIAGIPBPLIG.ECLPPLPPJOG();
				if (FMOBMMGKNCF == GGEEBLJIJJN.Battle)
				{
					eCLPPLPPJOG.MergeFrom(HJCHLNLOBIE);
				}
				NJLELAOLJLP.ReadMessage(eCLPPLPPJOG);
				HJCHLNLOBIE = eCLPPLPPJOG;
				break;
			}
			case 58u:
			{
				OIAGIPBPLIG.DEIAMEIKGLH dEIAMEIKGLH = new OIAGIPBPLIG.DEIAMEIKGLH();
				if (FMOBMMGKNCF == GGEEBLJIJJN.Event)
				{
					dEIAMEIKGLH.MergeFrom(CGIENHDBKFE);
				}
				NJLELAOLJLP.ReadMessage(dEIAMEIKGLH);
				CGIENHDBKFE = dEIAMEIKGLH;
				break;
			}
			case 66u:
			{
				OIAGIPBPLIG.DGGHMPGCPKN dGGHMPGCPKN = new OIAGIPBPLIG.DGGHMPGCPKN();
				if (FMOBMMGKNCF == GGEEBLJIJJN.Upgrade)
				{
					dGGHMPGCPKN.MergeFrom(CKAMNIGDBJH);
				}
				NJLELAOLJLP.ReadMessage(dGGHMPGCPKN);
				CKAMNIGDBJH = dGGHMPGCPKN;
				break;
			}
			case 72u:
				FGGEABAEABB = NJLELAOLJLP.ReadUInt32();
				break;
			case 80u:
				FANJKNIMFGI = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FMOBMMGKNCF == GGEEBLJIJJN.Guns)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(NNLNCDFHMCM);
		}
		if (FMOBMMGKNCF == GGEEBLJIJJN.Chips)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BOGGAAAKMCA);
		}
		if (FMOBMMGKNCF == GGEEBLJIJJN.Precious)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GDGDELMJCPI);
		}
		if (FMOBMMGKNCF == GGEEBLJIJJN.Items)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OLDCFFCHHMK);
		}
		if (FMOBMMGKNCF == GGEEBLJIJJN.Buff)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JECALPKCGAH);
		}
		if (FMOBMMGKNCF == GGEEBLJIJJN.Battle)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HJCHLNLOBIE);
		}
		if (FMOBMMGKNCF == GGEEBLJIJJN.Event)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CGIENHDBKFE);
		}
		if (FMOBMMGKNCF == GGEEBLJIJJN.Upgrade)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CKAMNIGDBJH);
		}
		if (FGGEABAEABB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FGGEABAEABB);
		}
		if (FANJKNIMFGI)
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
	public JOINEEFKECC()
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
	public void MOBFPBGCLOJ()
	{
		FMOBMMGKNCF = GGEEBLJIJJN.None;
		BPBFDECJNGD = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(JOINEEFKECC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.FGGEABAEABB != 0)
		{
			FGGEABAEABB = FAGMGGJEEDO.FGGEABAEABB;
		}
		if (FAGMGGJEEDO.FANJKNIMFGI)
		{
			FANJKNIMFGI = FAGMGGJEEDO.FANJKNIMFGI;
		}
		switch (FAGMGGJEEDO.HDPCLHELLKA)
		{
		case GGEEBLJIJJN.Guns:
			if (NNLNCDFHMCM == null)
			{
				NNLNCDFHMCM = new OIAGIPBPLIG.BDIFMMHDLOO();
			}
			NNLNCDFHMCM.MergeFrom(FAGMGGJEEDO.NNLNCDFHMCM);
			break;
		case GGEEBLJIJJN.Chips:
			if (BOGGAAAKMCA == null)
			{
				BOGGAAAKMCA = new OIAGIPBPLIG.EGMGDDJOEJB();
			}
			BOGGAAAKMCA.MergeFrom(FAGMGGJEEDO.BOGGAAAKMCA);
			break;
		case GGEEBLJIJJN.Precious:
			if (GDGDELMJCPI == null)
			{
				GDGDELMJCPI = new OIAGIPBPLIG.ONLDENGKLMK();
			}
			GDGDELMJCPI.MergeFrom(FAGMGGJEEDO.GDGDELMJCPI);
			break;
		case GGEEBLJIJJN.Items:
			if (OLDCFFCHHMK == null)
			{
				OLDCFFCHHMK = new OIAGIPBPLIG.JCMPOJIAAIB();
			}
			OLDCFFCHHMK.MergeFrom(FAGMGGJEEDO.OLDCFFCHHMK);
			break;
		case GGEEBLJIJJN.Buff:
			if (JECALPKCGAH == null)
			{
				JECALPKCGAH = new OIAGIPBPLIG.IPJGEONILMG();
			}
			JECALPKCGAH.MergeFrom(FAGMGGJEEDO.JECALPKCGAH);
			break;
		case GGEEBLJIJJN.Battle:
			if (HJCHLNLOBIE == null)
			{
				HJCHLNLOBIE = new OIAGIPBPLIG.ECLPPLPPJOG();
			}
			HJCHLNLOBIE.MergeFrom(FAGMGGJEEDO.HJCHLNLOBIE);
			break;
		case GGEEBLJIJJN.Event:
			if (CGIENHDBKFE == null)
			{
				CGIENHDBKFE = new OIAGIPBPLIG.DEIAMEIKGLH();
			}
			CGIENHDBKFE.MergeFrom(FAGMGGJEEDO.CGIENHDBKFE);
			break;
		case GGEEBLJIJJN.Upgrade:
			if (CKAMNIGDBJH == null)
			{
				CKAMNIGDBJH = new OIAGIPBPLIG.DGGHMPGCPKN();
			}
			CKAMNIGDBJH.MergeFrom(FAGMGGJEEDO.CKAMNIGDBJH);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (FMOBMMGKNCF == GGEEBLJIJJN.Guns)
		{
			num ^= NNLNCDFHMCM.GetHashCode();
		}
		if (FMOBMMGKNCF == GGEEBLJIJJN.Chips)
		{
			num ^= BOGGAAAKMCA.GetHashCode();
		}
		if (FMOBMMGKNCF == GGEEBLJIJJN.Precious)
		{
			num ^= GDGDELMJCPI.GetHashCode();
		}
		if (FMOBMMGKNCF == GGEEBLJIJJN.Items)
		{
			num ^= OLDCFFCHHMK.GetHashCode();
		}
		if (FMOBMMGKNCF == GGEEBLJIJJN.Buff)
		{
			num ^= JECALPKCGAH.GetHashCode();
		}
		if (FMOBMMGKNCF == GGEEBLJIJJN.Battle)
		{
			num ^= HJCHLNLOBIE.GetHashCode();
		}
		if (FMOBMMGKNCF == GGEEBLJIJJN.Event)
		{
			num ^= CGIENHDBKFE.GetHashCode();
		}
		if (FMOBMMGKNCF == GGEEBLJIJJN.Upgrade)
		{
			num ^= CKAMNIGDBJH.GetHashCode();
		}
		if (FGGEABAEABB != 0)
		{
			num ^= FGGEABAEABB.GetHashCode();
		}
		if (FANJKNIMFGI)
		{
			num ^= FANJKNIMFGI.GetHashCode();
		}
		num ^= (int)FMOBMMGKNCF;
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JOINEEFKECC(JOINEEFKECC FAGMGGJEEDO)
		: this()
	{
		DPGBOBOLFMH = FAGMGGJEEDO.DPGBOBOLFMH;
		KGHJCPCHFIB = FAGMGGJEEDO.KGHJCPCHFIB;
		switch (FAGMGGJEEDO.HDPCLHELLKA)
		{
		case GGEEBLJIJJN.Guns:
			NNLNCDFHMCM = FAGMGGJEEDO.NNLNCDFHMCM.Clone();
			break;
		case GGEEBLJIJJN.Chips:
			BOGGAAAKMCA = FAGMGGJEEDO.BOGGAAAKMCA.Clone();
			break;
		case GGEEBLJIJJN.Precious:
			GDGDELMJCPI = FAGMGGJEEDO.GDGDELMJCPI.Clone();
			break;
		case GGEEBLJIJJN.Items:
			OLDCFFCHHMK = FAGMGGJEEDO.OLDCFFCHHMK.Clone();
			break;
		case GGEEBLJIJJN.Buff:
			JECALPKCGAH = FAGMGGJEEDO.JECALPKCGAH.Clone();
			break;
		case GGEEBLJIJJN.Battle:
			HJCHLNLOBIE = FAGMGGJEEDO.HJCHLNLOBIE.Clone();
			break;
		case GGEEBLJIJJN.Event:
			CGIENHDBKFE = FAGMGGJEEDO.CGIENHDBKFE.Clone();
			break;
		case GGEEBLJIJJN.Upgrade:
			CKAMNIGDBJH = FAGMGGJEEDO.CKAMNIGDBJH.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
