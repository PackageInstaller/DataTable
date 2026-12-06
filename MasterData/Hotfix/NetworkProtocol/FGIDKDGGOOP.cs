using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FGIDKDGGOOP : IMessage<FGIDKDGGOOP>, IMessage, IEquatable<FGIDKDGGOOP>, IDeepCloneable<FGIDKDGGOOP>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class OOGHBIEGHPL
	{
		public sealed class LDFEMOOPKAG : IMessage<LDFEMOOPKAG>, IMessage, IEquatable<LDFEMOOPKAG>, IDeepCloneable<LDFEMOOPKAG>, IBufferMessage
		{
			private static readonly MessageParser<LDFEMOOPKAG> MMNJJHHIGGP = new MessageParser<LDFEMOOPKAG>(() => new LDFEMOOPKAG());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LCJHIGIPOEA = 1;

			private static readonly FieldCodec<uint> HCHCJNCPIOD = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> CJHLLCFFFDP = new RepeatedField<uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<LDFEMOOPKAG> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => FGIDKDGGOOP.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> MEJHNCBBPGM => CJHLLCFFFDP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as LDFEMOOPKAG);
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
				CJHLLCFFFDP.WriteTo(ref PIDKCNDGKEF, HCHCJNCPIOD);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(LDFEMOOPKAG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					CJHLLCFFFDP.Add(FAGMGGJEEDO.CJHLLCFFFDP);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(LDFEMOOPKAG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!CJHLLCFFFDP.Equals(FAGMGGJEEDO.CJHLLCFFFDP))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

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
						CJHLLCFFFDP.AddEntriesFrom(ref NJLELAOLJLP, HCHCJNCPIOD);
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
			public LDFEMOOPKAG Clone()
			{
				return new LDFEMOOPKAG(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LDFEMOOPKAG(LDFEMOOPKAG FAGMGGJEEDO)
				: this()
			{
				CJHLLCFFFDP = FAGMGGJEEDO.CJHLLCFFFDP.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= CJHLLCFFFDP.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LDFEMOOPKAG()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += CJHLLCFFFDP.CalculateSize(HCHCJNCPIOD);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}

		public sealed class PEONBFGMBEK : IMessage<PEONBFGMBEK>, IMessage, IEquatable<PEONBFGMBEK>, IDeepCloneable<PEONBFGMBEK>, IBufferMessage
		{
			private static readonly MessageParser<PEONBFGMBEK> MMNJJHHIGGP = new MessageParser<PEONBFGMBEK>(() => new PEONBFGMBEK());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int EDEPKCKJCJC = 1;

			private static readonly MapField<uint, int>.Codec KECBBDKFHID = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt32(16u, 0), 10u);

			private readonly MapField<uint, int> CJHLLCFFFDP = new MapField<uint, int>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<PEONBFGMBEK> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => FGIDKDGGOOP.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, int> AILLJFKNAEJ => CJHLLCFFFDP;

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
			public bool Equals(PEONBFGMBEK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!AILLJFKNAEJ.Equals(FAGMGGJEEDO.AILLJFKNAEJ))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public PEONBFGMBEK Clone()
			{
				return new PEONBFGMBEK(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				num += CJHLLCFFFDP.CalculateSize(KECBBDKFHID);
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
				CJHLLCFFFDP.WriteTo(ref PIDKCNDGKEF, KECBBDKFHID);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PEONBFGMBEK()
			{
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
						CJHLLCFFFDP.AddEntriesFrom(ref NJLELAOLJLP, KECBBDKFHID);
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as PEONBFGMBEK);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= AILLJFKNAEJ.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(PEONBFGMBEK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					CJHLLCFFFDP.Add(FAGMGGJEEDO.CJHLLCFFFDP);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PEONBFGMBEK(PEONBFGMBEK FAGMGGJEEDO)
				: this()
			{
				CJHLLCFFFDP = FAGMGGJEEDO.CJHLLCFFFDP.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class JCKBBJCEPDO : IMessage<JCKBBJCEPDO>, IMessage, IEquatable<JCKBBJCEPDO>, IDeepCloneable<JCKBBJCEPDO>, IBufferMessage
		{
			private static readonly MessageParser<JCKBBJCEPDO> MMNJJHHIGGP = new MessageParser<JCKBBJCEPDO>(() => new JCKBBJCEPDO());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MNIDJMICBFD = 1;

			private static readonly MapField<uint, int>.Codec DOKAKJDCCNN = new MapField<uint, int>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForInt32(16u, 0), 10u);

			private readonly MapField<uint, int> EBGABGILDMD = new MapField<uint, int>();

			public const int EJBLJFGDNCO = 2;

			private static readonly MapField<uint, PEONBFGMBEK>.Codec ODAJCMAGBBM = new MapField<uint, PEONBFGMBEK>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, PEONBFGMBEK.IDHIIDONIOL), 18u);

			private readonly MapField<uint, PEONBFGMBEK> LAEKCNBLJAH = new MapField<uint, PEONBFGMBEK>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<JCKBBJCEPDO> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => FGIDKDGGOOP.AJBGJDMNCDO.NestedTypes.get_Item(3);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, int> KKJLHIEDDNE => EBGABGILDMD;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MapField<uint, PEONBFGMBEK> POBJLPIJPBM => LAEKCNBLJAH;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JCKBBJCEPDO()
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
			public bool Equals(JCKBBJCEPDO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!KKJLHIEDDNE.Equals(FAGMGGJEEDO.KKJLHIEDDNE))
				{
					return false;
				}
				if (!POBJLPIJPBM.Equals(FAGMGGJEEDO.POBJLPIJPBM))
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
				num += EBGABGILDMD.CalculateSize(DOKAKJDCCNN);
				num += LAEKCNBLJAH.CalculateSize(ODAJCMAGBBM);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(JCKBBJCEPDO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					EBGABGILDMD.Add(FAGMGGJEEDO.EBGABGILDMD);
					LAEKCNBLJAH.Add(FAGMGGJEEDO.LAEKCNBLJAH);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= KKJLHIEDDNE.GetHashCode();
				num ^= POBJLPIJPBM.GetHashCode();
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
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				EBGABGILDMD.WriteTo(ref PIDKCNDGKEF, DOKAKJDCCNN);
				LAEKCNBLJAH.WriteTo(ref PIDKCNDGKEF, ODAJCMAGBBM);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JCKBBJCEPDO Clone()
			{
				return new JCKBBJCEPDO(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as JCKBBJCEPDO);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JCKBBJCEPDO(JCKBBJCEPDO FAGMGGJEEDO)
				: this()
			{
				EBGABGILDMD = FAGMGGJEEDO.EBGABGILDMD.Clone();
				LAEKCNBLJAH = FAGMGGJEEDO.LAEKCNBLJAH.Clone();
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
					case 10u:
						EBGABGILDMD.AddEntriesFrom(ref NJLELAOLJLP, DOKAKJDCCNN);
						break;
					case 18u:
						LAEKCNBLJAH.AddEntriesFrom(ref NJLELAOLJLP, ODAJCMAGBBM);
						break;
					}
				}
			}
		}

		public sealed class BEHIMKFJNOJ : IMessage<BEHIMKFJNOJ>, IMessage, IEquatable<BEHIMKFJNOJ>, IDeepCloneable<BEHIMKFJNOJ>, IBufferMessage
		{
			public enum MFEABGJADNC
			{
				None,
				TimeField,
				StringField,
				MapIdsField
			}

			private static readonly MessageParser<BEHIMKFJNOJ> MMNJJHHIGGP = new MessageParser<BEHIMKFJNOJ>(() => new BEHIMKFJNOJ());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GBMAIHNCEFI = 1;

			public const int DICMFEHNJDL = 2;

			public const int KCABFMDOIEP = 3;

			private object ADCPJPLDBEE;

			private MFEABGJADNC FMJKOJJGBMA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<BEHIMKFJNOJ> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => FGIDKDGGOOP.AJBGJDMNCDO.NestedTypes.get_Item(4);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long CFFGILACDAI
			{
				get
				{
					if (FMJKOJJGBMA != MFEABGJADNC.TimeField)
					{
						return 0L;
					}
					return (long)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = MFEABGJADNC.TimeField;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public string NCEMBHFFKDC
			{
				get
				{
					if (FMJKOJJGBMA != MFEABGJADNC.StringField)
					{
						return "";
					}
					return (string)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = ProtoPreconditions.CheckNotNull(value, "value");
					FMJKOJJGBMA = MFEABGJADNC.StringField;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JCKBBJCEPDO IDEJAHKPPPK
			{
				get
				{
					if (FMJKOJJGBMA != MFEABGJADNC.MapIdsField)
					{
						return null;
					}
					return (JCKBBJCEPDO)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? MFEABGJADNC.MapIdsField : MFEABGJADNC.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MFEABGJADNC OCBKOKIHDOB => FMJKOJJGBMA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void IDIJPEEMDAB()
			{
				FMJKOJJGBMA = MFEABGJADNC.None;
				ADCPJPLDBEE = null;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(BEHIMKFJNOJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case MFEABGJADNC.TimeField:
					CFFGILACDAI = FAGMGGJEEDO.CFFGILACDAI;
					break;
				case MFEABGJADNC.StringField:
					NCEMBHFFKDC = FAGMGGJEEDO.NCEMBHFFKDC;
					break;
				case MFEABGJADNC.MapIdsField:
					if (IDEJAHKPPPK == null)
					{
						IDEJAHKPPPK = new JCKBBJCEPDO();
					}
					IDEJAHKPPPK.MergeFrom(FAGMGGJEEDO.IDEJAHKPPPK);
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (FMJKOJJGBMA == MFEABGJADNC.TimeField)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(CFFGILACDAI);
				}
				if (FMJKOJJGBMA == MFEABGJADNC.StringField)
				{
					num += 1 + CodedOutputStream.ComputeStringSize(NCEMBHFFKDC);
				}
				if (FMJKOJJGBMA == MFEABGJADNC.MapIdsField)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(IDEJAHKPPPK);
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
				if (FMJKOJJGBMA == MFEABGJADNC.TimeField)
				{
					num ^= CFFGILACDAI.GetHashCode();
				}
				if (FMJKOJJGBMA == MFEABGJADNC.StringField)
				{
					num ^= NCEMBHFFKDC.GetHashCode();
				}
				if (FMJKOJJGBMA == MFEABGJADNC.MapIdsField)
				{
					num ^= IDEJAHKPPPK.GetHashCode();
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
			public bool Equals(BEHIMKFJNOJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (CFFGILACDAI != FAGMGGJEEDO.CFFGILACDAI)
				{
					return false;
				}
				if (NCEMBHFFKDC != FAGMGGJEEDO.NCEMBHFFKDC)
				{
					return false;
				}
				if (!object.Equals(IDEJAHKPPPK, FAGMGGJEEDO.IDEJAHKPPPK))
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as BEHIMKFJNOJ);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BEHIMKFJNOJ Clone()
			{
				return new BEHIMKFJNOJ(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BEHIMKFJNOJ(BEHIMKFJNOJ FAGMGGJEEDO)
				: this()
			{
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case MFEABGJADNC.TimeField:
					CFFGILACDAI = FAGMGGJEEDO.CFFGILACDAI;
					break;
				case MFEABGJADNC.StringField:
					NCEMBHFFKDC = FAGMGGJEEDO.NCEMBHFFKDC;
					break;
				case MFEABGJADNC.MapIdsField:
					IDEJAHKPPPK = FAGMGGJEEDO.IDEJAHKPPPK.Clone();
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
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
						CFFGILACDAI = NJLELAOLJLP.ReadInt64();
						break;
					case 18u:
						NCEMBHFFKDC = NJLELAOLJLP.ReadString();
						break;
					case 26u:
					{
						JCKBBJCEPDO jCKBBJCEPDO = new JCKBBJCEPDO();
						if (FMJKOJJGBMA == MFEABGJADNC.MapIdsField)
						{
							jCKBBJCEPDO.MergeFrom(IDEJAHKPPPK);
						}
						NJLELAOLJLP.ReadMessage(jCKBBJCEPDO);
						IDEJAHKPPPK = jCKBBJCEPDO;
						break;
					}
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BEHIMKFJNOJ()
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
				if (FMJKOJJGBMA == MFEABGJADNC.TimeField)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteInt64(CFFGILACDAI);
				}
				if (FMJKOJJGBMA == MFEABGJADNC.StringField)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteString(NCEMBHFFKDC);
				}
				if (FMJKOJJGBMA == MFEABGJADNC.MapIdsField)
				{
					PIDKCNDGKEF.WriteRawTag(26);
					PIDKCNDGKEF.WriteMessage(IDEJAHKPPPK);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}
		}
	}

	private static readonly MessageParser<FGIDKDGGOOP> MMNJJHHIGGP = new MessageParser<FGIDKDGGOOP>(() => new FGIDKDGGOOP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LGEBEIHGLOH = 11;

	private static readonly FieldCodec<uint> LKLICDOBFIO = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> NDNCPANEIHA = new RepeatedField<uint>();

	public const int JIEBAHHAOCL = 12;

	private uint CKBOBFKCIOI;

	public const int BHKOJLABNEF = 13;

	private static readonly FieldCodec<uint> OFMFHLLIBPG = FieldCodec.ForUInt32(106u);

	private readonly RepeatedField<uint> PKADILMGIGE = new RepeatedField<uint>();

	public const int CGHAMLOEOEM = 7;

	private LJPPBEKAOIL PFEMFMGNDAH;

	public const int OAPKJHGDIHF = 8;

	private ENPJFMPFPJG HJEGDLEOHPN;

	public const int FICDMFOMPHF = 10;

	private static readonly FieldCodec<JMJIHBDNBHF> GLDBOELFAOH = FieldCodec.ForMessage(82u, JMJIHBDNBHF.IDHIIDONIOL);

	private readonly RepeatedField<JMJIHBDNBHF> FJMLFEMHABN = new RepeatedField<JMJIHBDNBHF>();

	public const int LOLLOGLHPOK = 16;

	private static readonly MapField<uint, MMIMHKBMJOC>.Codec OAMKAPDBPBB = new MapField<uint, MMIMHKBMJOC>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, MMIMHKBMJOC.IDHIIDONIOL), 130u);

	private readonly MapField<uint, MMIMHKBMJOC> POEAKMFBIOD = new MapField<uint, MMIMHKBMJOC>();

	public const int AAFBCLHFIOB = 17;

	private uint LELCJLNOGKP;

	public const int IBBLGFCIDEH = 18;

	private long MHIGLONHLPI;

	public const int ENJCEKBMFEF = 19;

	private static readonly MapField<uint, OOGHBIEGHPL.BEHIMKFJNOJ>.Codec OFIOAPIGKJF = new MapField<uint, OOGHBIEGHPL.BEHIMKFJNOJ>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, OOGHBIEGHPL.BEHIMKFJNOJ.IDHIIDONIOL), 154u);

	private readonly MapField<uint, OOGHBIEGHPL.BEHIMKFJNOJ> CKHIMNFGFEF = new MapField<uint, OOGHBIEGHPL.BEHIMKFJNOJ>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FGIDKDGGOOP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => QuestReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> LFNKODCDLDE => NDNCPANEIHA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint DENABBJPBLC
	{
		get
		{
			return CKBOBFKCIOI;
		}
		set
		{
			CKBOBFKCIOI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> PNCJDINIMHN => PKADILMGIGE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LJPPBEKAOIL MLCCFMPNOIN
	{
		get
		{
			return PFEMFMGNDAH;
		}
		set
		{
			PFEMFMGNDAH = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ENPJFMPFPJG EIMKAHDFEGE
	{
		get
		{
			return HJEGDLEOHPN;
		}
		set
		{
			HJEGDLEOHPN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<JMJIHBDNBHF> BMFAOGJCOKA => FJMLFEMHABN;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, MMIMHKBMJOC> OJNPFOJLCJL => POEAKMFBIOD;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JJFIFLGLMPH
	{
		get
		{
			return LELCJLNOGKP;
		}
		set
		{
			LELCJLNOGKP = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long LKFEDOIJIOO
	{
		get
		{
			return MHIGLONHLPI;
		}
		set
		{
			MHIGLONHLPI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, OOGHBIEGHPL.BEHIMKFJNOJ> ONLFKGHHELP => CKHIMNFGFEF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= NDNCPANEIHA.GetHashCode();
		if (DENABBJPBLC != 0)
		{
			num ^= DENABBJPBLC.GetHashCode();
		}
		num ^= PKADILMGIGE.GetHashCode();
		if (PFEMFMGNDAH != null)
		{
			num ^= MLCCFMPNOIN.GetHashCode();
		}
		if (HJEGDLEOHPN != null)
		{
			num ^= EIMKAHDFEGE.GetHashCode();
		}
		num ^= FJMLFEMHABN.GetHashCode();
		num ^= OJNPFOJLCJL.GetHashCode();
		if (JJFIFLGLMPH != 0)
		{
			num ^= JJFIFLGLMPH.GetHashCode();
		}
		if (LKFEDOIJIOO != 0L)
		{
			num ^= LKFEDOIJIOO.GetHashCode();
		}
		num ^= ONLFKGHHELP.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FGIDKDGGOOP()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FGIDKDGGOOP);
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
	public void MergeFrom(FGIDKDGGOOP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		NDNCPANEIHA.Add(FAGMGGJEEDO.NDNCPANEIHA);
		if (FAGMGGJEEDO.DENABBJPBLC != 0)
		{
			DENABBJPBLC = FAGMGGJEEDO.DENABBJPBLC;
		}
		PKADILMGIGE.Add(FAGMGGJEEDO.PKADILMGIGE);
		if (FAGMGGJEEDO.PFEMFMGNDAH != null)
		{
			if (PFEMFMGNDAH == null)
			{
				MLCCFMPNOIN = new LJPPBEKAOIL();
			}
			MLCCFMPNOIN.MergeFrom(FAGMGGJEEDO.MLCCFMPNOIN);
		}
		if (FAGMGGJEEDO.HJEGDLEOHPN != null)
		{
			if (HJEGDLEOHPN == null)
			{
				EIMKAHDFEGE = new ENPJFMPFPJG();
			}
			EIMKAHDFEGE.MergeFrom(FAGMGGJEEDO.EIMKAHDFEGE);
		}
		FJMLFEMHABN.Add(FAGMGGJEEDO.FJMLFEMHABN);
		POEAKMFBIOD.Add(FAGMGGJEEDO.POEAKMFBIOD);
		if (FAGMGGJEEDO.JJFIFLGLMPH != 0)
		{
			JJFIFLGLMPH = FAGMGGJEEDO.JJFIFLGLMPH;
		}
		if (FAGMGGJEEDO.LKFEDOIJIOO != 0L)
		{
			LKFEDOIJIOO = FAGMGGJEEDO.LKFEDOIJIOO;
		}
		CKHIMNFGFEF.Add(FAGMGGJEEDO.CKHIMNFGFEF);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FGIDKDGGOOP(FGIDKDGGOOP FAGMGGJEEDO)
		: this()
	{
		NDNCPANEIHA = FAGMGGJEEDO.NDNCPANEIHA.Clone();
		CKBOBFKCIOI = FAGMGGJEEDO.CKBOBFKCIOI;
		PKADILMGIGE = FAGMGGJEEDO.PKADILMGIGE.Clone();
		PFEMFMGNDAH = ((FAGMGGJEEDO.PFEMFMGNDAH != null) ? FAGMGGJEEDO.PFEMFMGNDAH.Clone() : null);
		HJEGDLEOHPN = ((FAGMGGJEEDO.HJEGDLEOHPN != null) ? FAGMGGJEEDO.HJEGDLEOHPN.Clone() : null);
		FJMLFEMHABN = FAGMGGJEEDO.FJMLFEMHABN.Clone();
		POEAKMFBIOD = FAGMGGJEEDO.POEAKMFBIOD.Clone();
		LELCJLNOGKP = FAGMGGJEEDO.LELCJLNOGKP;
		MHIGLONHLPI = FAGMGGJEEDO.MHIGLONHLPI;
		CKHIMNFGFEF = FAGMGGJEEDO.CKHIMNFGFEF.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (PFEMFMGNDAH != null)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(MLCCFMPNOIN);
		}
		if (HJEGDLEOHPN != null)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(EIMKAHDFEGE);
		}
		FJMLFEMHABN.WriteTo(ref PIDKCNDGKEF, GLDBOELFAOH);
		NDNCPANEIHA.WriteTo(ref PIDKCNDGKEF, LKLICDOBFIO);
		if (DENABBJPBLC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt32(DENABBJPBLC);
		}
		PKADILMGIGE.WriteTo(ref PIDKCNDGKEF, OFMFHLLIBPG);
		POEAKMFBIOD.WriteTo(ref PIDKCNDGKEF, OAMKAPDBPBB);
		if (JJFIFLGLMPH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(JJFIFLGLMPH);
		}
		if (LKFEDOIJIOO != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteInt64(LKFEDOIJIOO);
		}
		CKHIMNFGFEF.WriteTo(ref PIDKCNDGKEF, OFIOAPIGKJF);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FGIDKDGGOOP Clone()
	{
		return new FGIDKDGGOOP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += NDNCPANEIHA.CalculateSize(LKLICDOBFIO);
		if (DENABBJPBLC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(DENABBJPBLC);
		}
		num += PKADILMGIGE.CalculateSize(OFMFHLLIBPG);
		if (PFEMFMGNDAH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MLCCFMPNOIN);
		}
		if (HJEGDLEOHPN != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EIMKAHDFEGE);
		}
		num += FJMLFEMHABN.CalculateSize(GLDBOELFAOH);
		num += POEAKMFBIOD.CalculateSize(OAMKAPDBPBB);
		if (JJFIFLGLMPH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(JJFIFLGLMPH);
		}
		if (LKFEDOIJIOO != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(LKFEDOIJIOO);
		}
		num += CKHIMNFGFEF.CalculateSize(OFIOAPIGKJF);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FGIDKDGGOOP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!NDNCPANEIHA.Equals(FAGMGGJEEDO.NDNCPANEIHA))
		{
			return false;
		}
		if (DENABBJPBLC != FAGMGGJEEDO.DENABBJPBLC)
		{
			return false;
		}
		if (!PKADILMGIGE.Equals(FAGMGGJEEDO.PKADILMGIGE))
		{
			return false;
		}
		if (!object.Equals(MLCCFMPNOIN, FAGMGGJEEDO.MLCCFMPNOIN))
		{
			return false;
		}
		if (!object.Equals(EIMKAHDFEGE, FAGMGGJEEDO.EIMKAHDFEGE))
		{
			return false;
		}
		if (!FJMLFEMHABN.Equals(FAGMGGJEEDO.FJMLFEMHABN))
		{
			return false;
		}
		if (!OJNPFOJLCJL.Equals(FAGMGGJEEDO.OJNPFOJLCJL))
		{
			return false;
		}
		if (JJFIFLGLMPH != FAGMGGJEEDO.JJFIFLGLMPH)
		{
			return false;
		}
		if (LKFEDOIJIOO != FAGMGGJEEDO.LKFEDOIJIOO)
		{
			return false;
		}
		if (!ONLFKGHHELP.Equals(FAGMGGJEEDO.ONLFKGHHELP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			case 58u:
				if (PFEMFMGNDAH == null)
				{
					MLCCFMPNOIN = new LJPPBEKAOIL();
				}
				NJLELAOLJLP.ReadMessage(MLCCFMPNOIN);
				break;
			case 66u:
				if (HJEGDLEOHPN == null)
				{
					EIMKAHDFEGE = new ENPJFMPFPJG();
				}
				NJLELAOLJLP.ReadMessage(EIMKAHDFEGE);
				break;
			case 82u:
				FJMLFEMHABN.AddEntriesFrom(ref NJLELAOLJLP, GLDBOELFAOH);
				break;
			case 88u:
			case 90u:
				NDNCPANEIHA.AddEntriesFrom(ref NJLELAOLJLP, LKLICDOBFIO);
				break;
			case 96u:
				DENABBJPBLC = NJLELAOLJLP.ReadUInt32();
				break;
			case 104u:
			case 106u:
				PKADILMGIGE.AddEntriesFrom(ref NJLELAOLJLP, OFMFHLLIBPG);
				break;
			case 130u:
				POEAKMFBIOD.AddEntriesFrom(ref NJLELAOLJLP, OAMKAPDBPBB);
				break;
			case 136u:
				JJFIFLGLMPH = NJLELAOLJLP.ReadUInt32();
				break;
			case 144u:
				LKFEDOIJIOO = NJLELAOLJLP.ReadInt64();
				break;
			case 154u:
				CKHIMNFGFEF.AddEntriesFrom(ref NJLELAOLJLP, OFIOAPIGKJF);
				break;
			}
		}
	}
}
