using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using Google.Protobuf.WellKnownTypes;
using ProtoObject;

public sealed class DGJLFHADLFC : IMessage<DGJLFHADLFC>, IMessage, IEquatable<DGJLFHADLFC>, IDeepCloneable<DGJLFHADLFC>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class CAIPNONDJJK
	{
		public enum FCJINJDAIAP
		{
			[OriginalName("Default")]
			Default,
			[OriginalName("AirDrop")]
			AirDrop
		}

		public enum LGFJHHKMPJE
		{
			[OriginalName("NormalUse")]
			NormalUse,
			[OriginalName("RiseUse")]
			RiseUse
		}

		public sealed class AFNJLIIOGOB : IMessage<AFNJLIIOGOB>, IMessage, IEquatable<AFNJLIIOGOB>, IDeepCloneable<AFNJLIIOGOB>, IBufferMessage
		{
			private static readonly MessageParser<AFNJLIIOGOB> MMNJJHHIGGP = new MessageParser<AFNJLIIOGOB>(() => new AFNJLIIOGOB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MHBCJCDMILE = 1;

			private Timestamp FFOCPNMKKDD;

			public const int BFOADEMHKPJ = 2;

			private int ONOGJCGIHEM;

			public const int AHPCCAMPION = 3;

			private static readonly FieldCodec<FCBAIIPIBMH> JCJEFEPJDDF = FieldCodec.ForMessage(26u, FCBAIIPIBMH.IDHIIDONIOL);

			private readonly RepeatedField<FCBAIIPIBMH> FGKHLDKKLJL = new RepeatedField<FCBAIIPIBMH>();

			public const int EJOKPOGLHOE = 4;

			private Timestamp AKEIIHNAOKB;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<AFNJLIIOGOB> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => DGJLFHADLFC.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Timestamp KPCIPFDDLGH
			{
				get
				{
					return FFOCPNMKKDD;
				}
				set
				{
					FFOCPNMKKDD = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int PDBOBPKFEDM
			{
				get
				{
					return ONOGJCGIHEM;
				}
				set
				{
					ONOGJCGIHEM = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<FCBAIIPIBMH> IJKEAFKNBND => FGKHLDKKLJL;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public Timestamp CINGKCFMPDI
			{
				get
				{
					return AKEIIHNAOKB;
				}
				set
				{
					AKEIIHNAOKB = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(AFNJLIIOGOB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(KPCIPFDDLGH, FAGMGGJEEDO.KPCIPFDDLGH))
				{
					return false;
				}
				if (PDBOBPKFEDM != FAGMGGJEEDO.PDBOBPKFEDM)
				{
					return false;
				}
				if (!FGKHLDKKLJL.Equals(FAGMGGJEEDO.FGKHLDKKLJL))
				{
					return false;
				}
				if (!object.Equals(CINGKCFMPDI, FAGMGGJEEDO.CINGKCFMPDI))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AFNJLIIOGOB Clone()
			{
				return new AFNJLIIOGOB(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (FFOCPNMKKDD != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(KPCIPFDDLGH);
				}
				if (PDBOBPKFEDM != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(PDBOBPKFEDM);
				}
				num += FGKHLDKKLJL.CalculateSize(JCJEFEPJDDF);
				if (AKEIIHNAOKB != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(CINGKCFMPDI);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AFNJLIIOGOB(AFNJLIIOGOB FAGMGGJEEDO)
				: this()
			{
				FFOCPNMKKDD = ((FAGMGGJEEDO.FFOCPNMKKDD != null) ? FAGMGGJEEDO.FFOCPNMKKDD.Clone() : null);
				ONOGJCGIHEM = FAGMGGJEEDO.ONOGJCGIHEM;
				FGKHLDKKLJL = FAGMGGJEEDO.FGKHLDKKLJL.Clone();
				AKEIIHNAOKB = ((FAGMGGJEEDO.AKEIIHNAOKB != null) ? FAGMGGJEEDO.AKEIIHNAOKB.Clone() : null);
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(AFNJLIIOGOB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.FFOCPNMKKDD != null)
				{
					if (FFOCPNMKKDD == null)
					{
						KPCIPFDDLGH = new Timestamp();
					}
					KPCIPFDDLGH.MergeFrom(FAGMGGJEEDO.KPCIPFDDLGH);
				}
				if (FAGMGGJEEDO.PDBOBPKFEDM != 0)
				{
					PDBOBPKFEDM = FAGMGGJEEDO.PDBOBPKFEDM;
				}
				FGKHLDKKLJL.Add(FAGMGGJEEDO.FGKHLDKKLJL);
				if (FAGMGGJEEDO.AKEIIHNAOKB != null)
				{
					if (AKEIIHNAOKB == null)
					{
						CINGKCFMPDI = new Timestamp();
					}
					CINGKCFMPDI.MergeFrom(FAGMGGJEEDO.CINGKCFMPDI);
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
					case 10u:
						if (FFOCPNMKKDD == null)
						{
							KPCIPFDDLGH = new Timestamp();
						}
						NJLELAOLJLP.ReadMessage(KPCIPFDDLGH);
						break;
					case 16u:
						PDBOBPKFEDM = NJLELAOLJLP.ReadInt32();
						break;
					case 26u:
						FGKHLDKKLJL.AddEntriesFrom(ref NJLELAOLJLP, JCJEFEPJDDF);
						break;
					case 34u:
						if (AKEIIHNAOKB == null)
						{
							CINGKCFMPDI = new Timestamp();
						}
						NJLELAOLJLP.ReadMessage(CINGKCFMPDI);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AFNJLIIOGOB()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (FFOCPNMKKDD != null)
				{
					num ^= KPCIPFDDLGH.GetHashCode();
				}
				if (PDBOBPKFEDM != 0)
				{
					num ^= PDBOBPKFEDM.GetHashCode();
				}
				num ^= FGKHLDKKLJL.GetHashCode();
				if (AKEIIHNAOKB != null)
				{
					num ^= CINGKCFMPDI.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as AFNJLIIOGOB);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (FFOCPNMKKDD != null)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteMessage(KPCIPFDDLGH);
				}
				if (PDBOBPKFEDM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt32(PDBOBPKFEDM);
				}
				FGKHLDKKLJL.WriteTo(ref PIDKCNDGKEF, JCJEFEPJDDF);
				if (AKEIIHNAOKB != null)
				{
					PIDKCNDGKEF.WriteRawTag(34);
					PIDKCNDGKEF.WriteMessage(CINGKCFMPDI);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}
		}

		public sealed class IHJDOILKHHE : IMessage<IHJDOILKHHE>, IMessage, IEquatable<IHJDOILKHHE>, IDeepCloneable<IHJDOILKHHE>, IBufferMessage
		{
			private static readonly MessageParser<IHJDOILKHHE> MMNJJHHIGGP = new MessageParser<IHJDOILKHHE>(() => new IHJDOILKHHE());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int HMEBEFEAGEI = 1;

			private int KJOOKKOFCPA;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<IHJDOILKHHE> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => DGJLFHADLFC.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int LHGGJCBBHBA
			{
				get
				{
					return KJOOKKOFCPA;
				}
				set
				{
					KJOOKKOFCPA = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(IHJDOILKHHE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.LHGGJCBBHBA != 0)
					{
						LHGGJCBBHBA = FAGMGGJEEDO.LHGGJCBBHBA;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(IHJDOILKHHE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (LHGGJCBBHBA != FAGMGGJEEDO.LHGGJCBBHBA)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IHJDOILKHHE Clone()
			{
				return new IHJDOILKHHE(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (LHGGJCBBHBA != 0)
				{
					num ^= LHGGJCBBHBA.GetHashCode();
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
				if (LHGGJCBBHBA != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteInt32(LHGGJCBBHBA);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IHJDOILKHHE(IHJDOILKHHE FAGMGGJEEDO)
				: this()
			{
				KJOOKKOFCPA = FAGMGGJEEDO.KJOOKKOFCPA;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (LHGGJCBBHBA != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(LHGGJCBBHBA);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as IHJDOILKHHE);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
			void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					if (num != 8)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						LHGGJCBBHBA = NJLELAOLJLP.ReadInt32();
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IHJDOILKHHE()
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

		public sealed class JDJAAECOMOB : IMessage<JDJAAECOMOB>, IMessage, IEquatable<JDJAAECOMOB>, IDeepCloneable<JDJAAECOMOB>, IBufferMessage
		{
			private static readonly MessageParser<JDJAAECOMOB> MMNJJHHIGGP = new MessageParser<JDJAAECOMOB>(() => new JDJAAECOMOB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int EJOKPOGLHOE = 1;

			private Timestamp AKEIIHNAOKB;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<JDJAAECOMOB> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => DGJLFHADLFC.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public Timestamp CINGKCFMPDI
			{
				get
				{
					return AKEIIHNAOKB;
				}
				set
				{
					AKEIIHNAOKB = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (AKEIIHNAOKB != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(CINGKCFMPDI);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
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
			public JDJAAECOMOB Clone()
			{
				return new JDJAAECOMOB(this);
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
						continue;
					}
					if (AKEIIHNAOKB == null)
					{
						CINGKCFMPDI = new Timestamp();
					}
					NJLELAOLJLP.ReadMessage(CINGKCFMPDI);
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
			public JDJAAECOMOB(JDJAAECOMOB FAGMGGJEEDO)
				: this()
			{
				AKEIIHNAOKB = ((FAGMGGJEEDO.AKEIIHNAOKB != null) ? FAGMGGJEEDO.AKEIIHNAOKB.Clone() : null);
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(JDJAAECOMOB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(CINGKCFMPDI, FAGMGGJEEDO.CINGKCFMPDI))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (AKEIIHNAOKB != null)
				{
					num ^= CINGKCFMPDI.GetHashCode();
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
			public void MergeFrom(JDJAAECOMOB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.AKEIIHNAOKB != null)
				{
					if (AKEIIHNAOKB == null)
					{
						CINGKCFMPDI = new Timestamp();
					}
					CINGKCFMPDI.MergeFrom(FAGMGGJEEDO.CINGKCFMPDI);
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as JDJAAECOMOB);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JDJAAECOMOB()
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
				if (AKEIIHNAOKB != null)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteMessage(CINGKCFMPDI);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}
		}

		public sealed class PNOCILDLJCE : IMessage<PNOCILDLJCE>, IMessage, IEquatable<PNOCILDLJCE>, IDeepCloneable<PNOCILDLJCE>, IBufferMessage
		{
			private static readonly MessageParser<PNOCILDLJCE> MMNJJHHIGGP = new MessageParser<PNOCILDLJCE>(() => new PNOCILDLJCE());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int AJGKCNBDPAG = 1;

			private uint FAEKLPIIKPB;

			public const int GPAHCEKJFDJ = 2;

			private uint KNKIHEFAGNA;

			public const int BIIOLOCIKDM = 3;

			private uint EJDFHPAMAHM;

			public const int GKGDNFDEENO = 4;

			private uint IAMGMGCNADN;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<PNOCILDLJCE> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => DGJLFHADLFC.AJBGJDMNCDO.NestedTypes.get_Item(3);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint IGHHLIHLHKH
			{
				get
				{
					return FAEKLPIIKPB;
				}
				set
				{
					FAEKLPIIKPB = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint PCILPNCKCPP
			{
				get
				{
					return KNKIHEFAGNA;
				}
				set
				{
					KNKIHEFAGNA = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint LNCJGHKOCKC
			{
				get
				{
					return EJDFHPAMAHM;
				}
				set
				{
					EJDFHPAMAHM = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint OCEIGDEEDEI
			{
				get
				{
					return IAMGMGCNADN;
				}
				set
				{
					IAMGMGCNADN = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as PNOCILDLJCE);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PNOCILDLJCE()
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
			public override int GetHashCode()
			{
				int num = 1;
				if (IGHHLIHLHKH != 0)
				{
					num ^= IGHHLIHLHKH.GetHashCode();
				}
				if (PCILPNCKCPP != 0)
				{
					num ^= PCILPNCKCPP.GetHashCode();
				}
				if (LNCJGHKOCKC != 0)
				{
					num ^= LNCJGHKOCKC.GetHashCode();
				}
				if (OCEIGDEEDEI != 0)
				{
					num ^= OCEIGDEEDEI.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(PNOCILDLJCE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (IGHHLIHLHKH != FAGMGGJEEDO.IGHHLIHLHKH)
				{
					return false;
				}
				if (PCILPNCKCPP != FAGMGGJEEDO.PCILPNCKCPP)
				{
					return false;
				}
				if (LNCJGHKOCKC != FAGMGGJEEDO.LNCJGHKOCKC)
				{
					return false;
				}
				if (OCEIGDEEDEI != FAGMGGJEEDO.OCEIGDEEDEI)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(PNOCILDLJCE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.IGHHLIHLHKH != 0)
					{
						IGHHLIHLHKH = FAGMGGJEEDO.IGHHLIHLHKH;
					}
					if (FAGMGGJEEDO.PCILPNCKCPP != 0)
					{
						PCILPNCKCPP = FAGMGGJEEDO.PCILPNCKCPP;
					}
					if (FAGMGGJEEDO.LNCJGHKOCKC != 0)
					{
						LNCJGHKOCKC = FAGMGGJEEDO.LNCJGHKOCKC;
					}
					if (FAGMGGJEEDO.OCEIGDEEDEI != 0)
					{
						OCEIGDEEDEI = FAGMGGJEEDO.OCEIGDEEDEI;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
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
						IGHHLIHLHKH = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						PCILPNCKCPP = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						LNCJGHKOCKC = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						OCEIGDEEDEI = NJLELAOLJLP.ReadUInt32();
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
			public int CalculateSize()
			{
				int num = 0;
				if (IGHHLIHLHKH != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(IGHHLIHLHKH);
				}
				if (PCILPNCKCPP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PCILPNCKCPP);
				}
				if (LNCJGHKOCKC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(LNCJGHKOCKC);
				}
				if (OCEIGDEEDEI != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OCEIGDEEDEI);
				}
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
				if (IGHHLIHLHKH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(IGHHLIHLHKH);
				}
				if (PCILPNCKCPP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(PCILPNCKCPP);
				}
				if (LNCJGHKOCKC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(LNCJGHKOCKC);
				}
				if (OCEIGDEEDEI != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(OCEIGDEEDEI);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PNOCILDLJCE Clone()
			{
				return new PNOCILDLJCE(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PNOCILDLJCE(PNOCILDLJCE FAGMGGJEEDO)
				: this()
			{
				FAEKLPIIKPB = FAGMGGJEEDO.FAEKLPIIKPB;
				KNKIHEFAGNA = FAGMGGJEEDO.KNKIHEFAGNA;
				EJDFHPAMAHM = FAGMGGJEEDO.EJDFHPAMAHM;
				IAMGMGCNADN = FAGMGGJEEDO.IAMGMGCNADN;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class CIANBMJLAEJ : IMessage<CIANBMJLAEJ>, IMessage, IEquatable<CIANBMJLAEJ>, IDeepCloneable<CIANBMJLAEJ>, IBufferMessage
		{
			public enum KPJMOPILJPF
			{
				None,
				Flash,
				Door,
				Floor,
				Box
			}

			private static readonly MessageParser<CIANBMJLAEJ> MMNJJHHIGGP = new MessageParser<CIANBMJLAEJ>(() => new CIANBMJLAEJ());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int NMALMMKKFKN = 1;

			public const int JLHBEAPOFIL = 2;

			public const int EFLBKAHDBEI = 3;

			public const int AIINEOEONPC = 4;

			private object ADCPJPLDBEE;

			private KPJMOPILJPF FMJKOJJGBMA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<CIANBMJLAEJ> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => DGJLFHADLFC.AJBGJDMNCDO.NestedTypes.get_Item(4);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AFNJLIIOGOB COGJKBMOLFA
			{
				get
				{
					if (FMJKOJJGBMA != KPJMOPILJPF.Flash)
					{
						return null;
					}
					return (AFNJLIIOGOB)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? KPJMOPILJPF.Flash : KPJMOPILJPF.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IHJDOILKHHE KOFMCJNAFIL
			{
				get
				{
					if (FMJKOJJGBMA != KPJMOPILJPF.Door)
					{
						return null;
					}
					return (IHJDOILKHHE)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? KPJMOPILJPF.Door : KPJMOPILJPF.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JDJAAECOMOB MLFAJAPNCIG
			{
				get
				{
					if (FMJKOJJGBMA != KPJMOPILJPF.Floor)
					{
						return null;
					}
					return (JDJAAECOMOB)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? KPJMOPILJPF.Floor : KPJMOPILJPF.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public PNOCILDLJCE MOAOKKHEJPD
			{
				get
				{
					if (FMJKOJJGBMA != KPJMOPILJPF.Box)
					{
						return null;
					}
					return (PNOCILDLJCE)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? KPJMOPILJPF.Box : KPJMOPILJPF.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KPJMOPILJPF OCBKOKIHDOB => FMJKOJJGBMA;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (FMJKOJJGBMA == KPJMOPILJPF.Flash)
				{
					num ^= COGJKBMOLFA.GetHashCode();
				}
				if (FMJKOJJGBMA == KPJMOPILJPF.Door)
				{
					num ^= KOFMCJNAFIL.GetHashCode();
				}
				if (FMJKOJJGBMA == KPJMOPILJPF.Floor)
				{
					num ^= MLFAJAPNCIG.GetHashCode();
				}
				if (FMJKOJJGBMA == KPJMOPILJPF.Box)
				{
					num ^= MOAOKKHEJPD.GetHashCode();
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
			public CIANBMJLAEJ()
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
			public bool Equals(CIANBMJLAEJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(COGJKBMOLFA, FAGMGGJEEDO.COGJKBMOLFA))
				{
					return false;
				}
				if (!object.Equals(KOFMCJNAFIL, FAGMGGJEEDO.KOFMCJNAFIL))
				{
					return false;
				}
				if (!object.Equals(MLFAJAPNCIG, FAGMGGJEEDO.MLFAJAPNCIG))
				{
					return false;
				}
				if (!object.Equals(MOAOKKHEJPD, FAGMGGJEEDO.MOAOKKHEJPD))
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
			public CIANBMJLAEJ Clone()
			{
				return new CIANBMJLAEJ(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public CIANBMJLAEJ(CIANBMJLAEJ FAGMGGJEEDO)
				: this()
			{
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case KPJMOPILJPF.Flash:
					COGJKBMOLFA = FAGMGGJEEDO.COGJKBMOLFA.Clone();
					break;
				case KPJMOPILJPF.Door:
					KOFMCJNAFIL = FAGMGGJEEDO.KOFMCJNAFIL.Clone();
					break;
				case KPJMOPILJPF.Floor:
					MLFAJAPNCIG = FAGMGGJEEDO.MLFAJAPNCIG.Clone();
					break;
				case KPJMOPILJPF.Box:
					MOAOKKHEJPD = FAGMGGJEEDO.MOAOKKHEJPD.Clone();
					break;
				}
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
					{
						AFNJLIIOGOB aFNJLIIOGOB = new AFNJLIIOGOB();
						if (FMJKOJJGBMA == KPJMOPILJPF.Flash)
						{
							aFNJLIIOGOB.MergeFrom(COGJKBMOLFA);
						}
						NJLELAOLJLP.ReadMessage(aFNJLIIOGOB);
						COGJKBMOLFA = aFNJLIIOGOB;
						break;
					}
					case 18u:
					{
						IHJDOILKHHE iHJDOILKHHE = new IHJDOILKHHE();
						if (FMJKOJJGBMA == KPJMOPILJPF.Door)
						{
							iHJDOILKHHE.MergeFrom(KOFMCJNAFIL);
						}
						NJLELAOLJLP.ReadMessage(iHJDOILKHHE);
						KOFMCJNAFIL = iHJDOILKHHE;
						break;
					}
					case 26u:
					{
						JDJAAECOMOB jDJAAECOMOB = new JDJAAECOMOB();
						if (FMJKOJJGBMA == KPJMOPILJPF.Floor)
						{
							jDJAAECOMOB.MergeFrom(MLFAJAPNCIG);
						}
						NJLELAOLJLP.ReadMessage(jDJAAECOMOB);
						MLFAJAPNCIG = jDJAAECOMOB;
						break;
					}
					case 34u:
					{
						PNOCILDLJCE pNOCILDLJCE = new PNOCILDLJCE();
						if (FMJKOJJGBMA == KPJMOPILJPF.Box)
						{
							pNOCILDLJCE.MergeFrom(MOAOKKHEJPD);
						}
						NJLELAOLJLP.ReadMessage(pNOCILDLJCE);
						MOAOKKHEJPD = pNOCILDLJCE;
						break;
					}
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CIANBMJLAEJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case KPJMOPILJPF.Flash:
					if (COGJKBMOLFA == null)
					{
						COGJKBMOLFA = new AFNJLIIOGOB();
					}
					COGJKBMOLFA.MergeFrom(FAGMGGJEEDO.COGJKBMOLFA);
					break;
				case KPJMOPILJPF.Door:
					if (KOFMCJNAFIL == null)
					{
						KOFMCJNAFIL = new IHJDOILKHHE();
					}
					KOFMCJNAFIL.MergeFrom(FAGMGGJEEDO.KOFMCJNAFIL);
					break;
				case KPJMOPILJPF.Floor:
					if (MLFAJAPNCIG == null)
					{
						MLFAJAPNCIG = new JDJAAECOMOB();
					}
					MLFAJAPNCIG.MergeFrom(FAGMGGJEEDO.MLFAJAPNCIG);
					break;
				case KPJMOPILJPF.Box:
					if (MOAOKKHEJPD == null)
					{
						MOAOKKHEJPD = new PNOCILDLJCE();
					}
					MOAOKKHEJPD.MergeFrom(FAGMGGJEEDO.MOAOKKHEJPD);
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as CIANBMJLAEJ);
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
				if (FMJKOJJGBMA == KPJMOPILJPF.Flash)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteMessage(COGJKBMOLFA);
				}
				if (FMJKOJJGBMA == KPJMOPILJPF.Door)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(KOFMCJNAFIL);
				}
				if (FMJKOJJGBMA == KPJMOPILJPF.Floor)
				{
					PIDKCNDGKEF.WriteRawTag(26);
					PIDKCNDGKEF.WriteMessage(MLFAJAPNCIG);
				}
				if (FMJKOJJGBMA == KPJMOPILJPF.Box)
				{
					PIDKCNDGKEF.WriteRawTag(34);
					PIDKCNDGKEF.WriteMessage(MOAOKKHEJPD);
				}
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
				if (FMJKOJJGBMA == KPJMOPILJPF.Flash)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(COGJKBMOLFA);
				}
				if (FMJKOJJGBMA == KPJMOPILJPF.Door)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(KOFMCJNAFIL);
				}
				if (FMJKOJJGBMA == KPJMOPILJPF.Floor)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(MLFAJAPNCIG);
				}
				if (FMJKOJJGBMA == KPJMOPILJPF.Box)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(MOAOKKHEJPD);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void IDIJPEEMDAB()
			{
				FMJKOJJGBMA = KPJMOPILJPF.None;
				ADCPJPLDBEE = null;
			}
		}

		public sealed class FAADKBIGABD : IMessage<FAADKBIGABD>, IMessage, IEquatable<FAADKBIGABD>, IDeepCloneable<FAADKBIGABD>, IBufferMessage
		{
			public enum MODNJOKDFIF
			{
				None = 0,
				State = 2,
				Bag = 3,
				Open = 5,
				UseNum = 7,
				OpFail = 8,
				CurState = 9,
				Path = 10,
				Move = 11,
				Record = 13,
				IsCovered = 14,
				ActiveState = 15,
				HpValue = 16,
				Picked = 17
			}

			private static readonly MessageParser<FAADKBIGABD> MMNJJHHIGGP = new MessageParser<FAADKBIGABD>(() => new FAADKBIGABD());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int LHJBCCHLLHB = 2;

			public const int JMCJEGIBDFJ = 3;

			public const int ANCKBDDLBAH = 5;

			public const int PLDNDOBKLIH = 7;

			public const int MNCJEPFHIEJ = 8;

			public const int EIPJGGOKFMA = 9;

			public const int PBHEIAHKNJD = 10;

			public const int BHPKEFCGCLK = 11;

			public const int NHODKBLNIAB = 13;

			public const int JNBEKBBFHOE = 14;

			public const int GKCFJJAIGMC = 15;

			public const int DAOBDKGJKDC = 16;

			public const int PFIAECPBHFG = 17;

			public const int IHILEHLCADF = 4;

			private AKBDGCIIOLM.ELAFALNFGHH.HIFEKDKIKGD AALNFNGBMLP;

			private object ADCPJPLDBEE;

			private MODNJOKDFIF FMJKOJJGBMA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<FAADKBIGABD> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => DGJLFHADLFC.AJBGJDMNCDO.NestedTypes.get_Item(5);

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
			public uint BFNMHCFDELN
			{
				get
				{
					if (FMJKOJJGBMA != MODNJOKDFIF.State)
					{
						return 0u;
					}
					return (uint)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = MODNJOKDFIF.State;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public AAOGAKBJMDP HOHEIBLEKPC
			{
				get
				{
					if (FMJKOJJGBMA != MODNJOKDFIF.Bag)
					{
						return null;
					}
					return (AAOGAKBJMDP)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? MODNJOKDFIF.Bag : MODNJOKDFIF.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool PGGIPMNNIKI
			{
				get
				{
					if (FMJKOJJGBMA != MODNJOKDFIF.Open)
					{
						return false;
					}
					return (bool)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = MODNJOKDFIF.Open;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint JKPNGGMJEHG
			{
				get
				{
					if (FMJKOJJGBMA != MODNJOKDFIF.UseNum)
					{
						return 0u;
					}
					return (uint)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = MODNJOKDFIF.UseNum;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool IBAPECIBKBK
			{
				get
				{
					if (FMJKOJJGBMA != MODNJOKDFIF.OpFail)
					{
						return false;
					}
					return (bool)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = MODNJOKDFIF.OpFail;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KFGGBNMINDH HBFAEFCEEGG
			{
				get
				{
					if (FMJKOJJGBMA != MODNJOKDFIF.CurState)
					{
						return null;
					}
					return (KFGGBNMINDH)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? MODNJOKDFIF.CurState : MODNJOKDFIF.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PGIDJFMDDPH.IBFLKBGCOKM.NGBCHKKAIEI.NKKDPEJJCNC.ODAKNOAEGID LPKNPCOLKDJ
			{
				get
				{
					if (FMJKOJJGBMA != MODNJOKDFIF.Path)
					{
						return null;
					}
					return (PGIDJFMDDPH.IBFLKBGCOKM.NGBCHKKAIEI.NKKDPEJJCNC.ODAKNOAEGID)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? MODNJOKDFIF.Path : MODNJOKDFIF.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PGIDJFMDDPH.IBFLKBGCOKM.IMHMOIGOLNC.JHGLPNECNIF.OAGJKOKMBNE FEEJPOONKEC
			{
				get
				{
					if (FMJKOJJGBMA != MODNJOKDFIF.Move)
					{
						return null;
					}
					return (PGIDJFMDDPH.IBFLKBGCOKM.IMHMOIGOLNC.JHGLPNECNIF.OAGJKOKMBNE)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? MODNJOKDFIF.Move : MODNJOKDFIF.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HHCDLJJMOBM CFAGEAGKLIM
			{
				get
				{
					if (FMJKOJJGBMA != MODNJOKDFIF.Record)
					{
						return null;
					}
					return (HHCDLJJMOBM)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? MODNJOKDFIF.Record : MODNJOKDFIF.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool KICKGBKOBGA
			{
				get
				{
					if (FMJKOJJGBMA != MODNJOKDFIF.IsCovered)
					{
						return false;
					}
					return (bool)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = MODNJOKDFIF.IsCovered;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint CDDHONHLOCA
			{
				get
				{
					if (FMJKOJJGBMA != MODNJOKDFIF.ActiveState)
					{
						return 0u;
					}
					return (uint)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = MODNJOKDFIF.ActiveState;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int KFICICHOBKH
			{
				get
				{
					if (FMJKOJJGBMA != MODNJOKDFIF.HpValue)
					{
						return 0;
					}
					return (int)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = MODNJOKDFIF.HpValue;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GJCMJDEOPKH KBGLJBKGIBB
			{
				get
				{
					if (FMJKOJJGBMA != MODNJOKDFIF.Picked)
					{
						return null;
					}
					return (GJCMJDEOPKH)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? MODNJOKDFIF.Picked : MODNJOKDFIF.None);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public AKBDGCIIOLM.ELAFALNFGHH.HIFEKDKIKGD FKDGELDHGHP
			{
				get
				{
					return AALNFNGBMLP;
				}
				set
				{
					AALNFNGBMLP = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MODNJOKDFIF OCBKOKIHDOB => FMJKOJJGBMA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.State)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BFNMHCFDELN);
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.Bag)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(HOHEIBLEKPC);
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.Open)
				{
					num += 2;
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.UseNum)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(JKPNGGMJEHG);
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.OpFail)
				{
					num += 2;
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.CurState)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(HBFAEFCEEGG);
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.Path)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(LPKNPCOLKDJ);
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.Move)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(FEEJPOONKEC);
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.Record)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(CFAGEAGKLIM);
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.IsCovered)
				{
					num += 2;
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.ActiveState)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CDDHONHLOCA);
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.HpValue)
				{
					num += 2 + CodedOutputStream.ComputeInt32Size(KFICICHOBKH);
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.Picked)
				{
					num += 2 + CodedOutputStream.ComputeMessageSize(KBGLJBKGIBB);
				}
				if (FKDGELDHGHP != AKBDGCIIOLM.ELAFALNFGHH.HIFEKDKIKGD.Normal)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)FKDGELDHGHP);
				}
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
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.State)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(BFNMHCFDELN);
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.Bag)
				{
					PIDKCNDGKEF.WriteRawTag(26);
					PIDKCNDGKEF.WriteMessage(HOHEIBLEKPC);
				}
				if (FKDGELDHGHP != AKBDGCIIOLM.ELAFALNFGHH.HIFEKDKIKGD.Normal)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteEnum((int)FKDGELDHGHP);
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.Open)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteBool(PGGIPMNNIKI);
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.UseNum)
				{
					PIDKCNDGKEF.WriteRawTag(56);
					PIDKCNDGKEF.WriteUInt32(JKPNGGMJEHG);
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.OpFail)
				{
					PIDKCNDGKEF.WriteRawTag(64);
					PIDKCNDGKEF.WriteBool(IBAPECIBKBK);
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.CurState)
				{
					PIDKCNDGKEF.WriteRawTag(74);
					PIDKCNDGKEF.WriteMessage(HBFAEFCEEGG);
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.Path)
				{
					PIDKCNDGKEF.WriteRawTag(82);
					PIDKCNDGKEF.WriteMessage(LPKNPCOLKDJ);
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.Move)
				{
					PIDKCNDGKEF.WriteRawTag(90);
					PIDKCNDGKEF.WriteMessage(FEEJPOONKEC);
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.Record)
				{
					PIDKCNDGKEF.WriteRawTag(106);
					PIDKCNDGKEF.WriteMessage(CFAGEAGKLIM);
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.IsCovered)
				{
					PIDKCNDGKEF.WriteRawTag(112);
					PIDKCNDGKEF.WriteBool(KICKGBKOBGA);
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.ActiveState)
				{
					PIDKCNDGKEF.WriteRawTag(120);
					PIDKCNDGKEF.WriteUInt32(CDDHONHLOCA);
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.HpValue)
				{
					PIDKCNDGKEF.WriteRawTag(128, 1);
					PIDKCNDGKEF.WriteInt32(KFICICHOBKH);
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.Picked)
				{
					PIDKCNDGKEF.WriteRawTag(138, 1);
					PIDKCNDGKEF.WriteMessage(KBGLJBKGIBB);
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
				return Equals(FAGMGGJEEDO as FAADKBIGABD);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(FAADKBIGABD FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
				{
					BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
				}
				if (FAGMGGJEEDO.FKDGELDHGHP != AKBDGCIIOLM.ELAFALNFGHH.HIFEKDKIKGD.Normal)
				{
					FKDGELDHGHP = FAGMGGJEEDO.FKDGELDHGHP;
				}
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case MODNJOKDFIF.State:
					BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
					break;
				case MODNJOKDFIF.Bag:
					if (HOHEIBLEKPC == null)
					{
						HOHEIBLEKPC = new AAOGAKBJMDP();
					}
					HOHEIBLEKPC.MergeFrom(FAGMGGJEEDO.HOHEIBLEKPC);
					break;
				case MODNJOKDFIF.Open:
					PGGIPMNNIKI = FAGMGGJEEDO.PGGIPMNNIKI;
					break;
				case MODNJOKDFIF.UseNum:
					JKPNGGMJEHG = FAGMGGJEEDO.JKPNGGMJEHG;
					break;
				case MODNJOKDFIF.OpFail:
					IBAPECIBKBK = FAGMGGJEEDO.IBAPECIBKBK;
					break;
				case MODNJOKDFIF.CurState:
					if (HBFAEFCEEGG == null)
					{
						HBFAEFCEEGG = new KFGGBNMINDH();
					}
					HBFAEFCEEGG.MergeFrom(FAGMGGJEEDO.HBFAEFCEEGG);
					break;
				case MODNJOKDFIF.Path:
					if (LPKNPCOLKDJ == null)
					{
						LPKNPCOLKDJ = new PGIDJFMDDPH.IBFLKBGCOKM.NGBCHKKAIEI.NKKDPEJJCNC.ODAKNOAEGID();
					}
					LPKNPCOLKDJ.MergeFrom(FAGMGGJEEDO.LPKNPCOLKDJ);
					break;
				case MODNJOKDFIF.Move:
					if (FEEJPOONKEC == null)
					{
						FEEJPOONKEC = new PGIDJFMDDPH.IBFLKBGCOKM.IMHMOIGOLNC.JHGLPNECNIF.OAGJKOKMBNE();
					}
					FEEJPOONKEC.MergeFrom(FAGMGGJEEDO.FEEJPOONKEC);
					break;
				case MODNJOKDFIF.Record:
					if (CFAGEAGKLIM == null)
					{
						CFAGEAGKLIM = new HHCDLJJMOBM();
					}
					CFAGEAGKLIM.MergeFrom(FAGMGGJEEDO.CFAGEAGKLIM);
					break;
				case MODNJOKDFIF.IsCovered:
					KICKGBKOBGA = FAGMGGJEEDO.KICKGBKOBGA;
					break;
				case MODNJOKDFIF.ActiveState:
					CDDHONHLOCA = FAGMGGJEEDO.CDDHONHLOCA;
					break;
				case MODNJOKDFIF.HpValue:
					KFICICHOBKH = FAGMGGJEEDO.KFICICHOBKH;
					break;
				case MODNJOKDFIF.Picked:
					if (KBGLJBKGIBB == null)
					{
						KBGLJBKGIBB = new GJCMJDEOPKH();
					}
					KBGLJBKGIBB.MergeFrom(FAGMGGJEEDO.KBGLJBKGIBB);
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
					case 16u:
						BFNMHCFDELN = NJLELAOLJLP.ReadUInt32();
						break;
					case 26u:
					{
						AAOGAKBJMDP aAOGAKBJMDP = new AAOGAKBJMDP();
						if (FMJKOJJGBMA == MODNJOKDFIF.Bag)
						{
							aAOGAKBJMDP.MergeFrom(HOHEIBLEKPC);
						}
						NJLELAOLJLP.ReadMessage(aAOGAKBJMDP);
						HOHEIBLEKPC = aAOGAKBJMDP;
						break;
					}
					case 32u:
						FKDGELDHGHP = (AKBDGCIIOLM.ELAFALNFGHH.HIFEKDKIKGD)NJLELAOLJLP.ReadEnum();
						break;
					case 40u:
						PGGIPMNNIKI = NJLELAOLJLP.ReadBool();
						break;
					case 56u:
						JKPNGGMJEHG = NJLELAOLJLP.ReadUInt32();
						break;
					case 64u:
						IBAPECIBKBK = NJLELAOLJLP.ReadBool();
						break;
					case 74u:
					{
						KFGGBNMINDH kFGGBNMINDH = new KFGGBNMINDH();
						if (FMJKOJJGBMA == MODNJOKDFIF.CurState)
						{
							kFGGBNMINDH.MergeFrom(HBFAEFCEEGG);
						}
						NJLELAOLJLP.ReadMessage(kFGGBNMINDH);
						HBFAEFCEEGG = kFGGBNMINDH;
						break;
					}
					case 82u:
					{
						PGIDJFMDDPH.IBFLKBGCOKM.NGBCHKKAIEI.NKKDPEJJCNC.ODAKNOAEGID oDAKNOAEGID = new PGIDJFMDDPH.IBFLKBGCOKM.NGBCHKKAIEI.NKKDPEJJCNC.ODAKNOAEGID();
						if (FMJKOJJGBMA == MODNJOKDFIF.Path)
						{
							oDAKNOAEGID.MergeFrom(LPKNPCOLKDJ);
						}
						NJLELAOLJLP.ReadMessage(oDAKNOAEGID);
						LPKNPCOLKDJ = oDAKNOAEGID;
						break;
					}
					case 90u:
					{
						PGIDJFMDDPH.IBFLKBGCOKM.IMHMOIGOLNC.JHGLPNECNIF.OAGJKOKMBNE oAGJKOKMBNE = new PGIDJFMDDPH.IBFLKBGCOKM.IMHMOIGOLNC.JHGLPNECNIF.OAGJKOKMBNE();
						if (FMJKOJJGBMA == MODNJOKDFIF.Move)
						{
							oAGJKOKMBNE.MergeFrom(FEEJPOONKEC);
						}
						NJLELAOLJLP.ReadMessage(oAGJKOKMBNE);
						FEEJPOONKEC = oAGJKOKMBNE;
						break;
					}
					case 106u:
					{
						HHCDLJJMOBM hHCDLJJMOBM = new HHCDLJJMOBM();
						if (FMJKOJJGBMA == MODNJOKDFIF.Record)
						{
							hHCDLJJMOBM.MergeFrom(CFAGEAGKLIM);
						}
						NJLELAOLJLP.ReadMessage(hHCDLJJMOBM);
						CFAGEAGKLIM = hHCDLJJMOBM;
						break;
					}
					case 112u:
						KICKGBKOBGA = NJLELAOLJLP.ReadBool();
						break;
					case 120u:
						CDDHONHLOCA = NJLELAOLJLP.ReadUInt32();
						break;
					case 128u:
						KFICICHOBKH = NJLELAOLJLP.ReadInt32();
						break;
					case 138u:
					{
						GJCMJDEOPKH gJCMJDEOPKH = new GJCMJDEOPKH();
						if (FMJKOJJGBMA == MODNJOKDFIF.Picked)
						{
							gJCMJDEOPKH.MergeFrom(KBGLJBKGIBB);
						}
						NJLELAOLJLP.ReadMessage(gJCMJDEOPKH);
						KBGLJBKGIBB = gJCMJDEOPKH;
						break;
					}
					}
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
			public FAADKBIGABD(FAADKBIGABD FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				AALNFNGBMLP = FAGMGGJEEDO.AALNFNGBMLP;
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case MODNJOKDFIF.State:
					BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
					break;
				case MODNJOKDFIF.Bag:
					HOHEIBLEKPC = FAGMGGJEEDO.HOHEIBLEKPC.Clone();
					break;
				case MODNJOKDFIF.Open:
					PGGIPMNNIKI = FAGMGGJEEDO.PGGIPMNNIKI;
					break;
				case MODNJOKDFIF.UseNum:
					JKPNGGMJEHG = FAGMGGJEEDO.JKPNGGMJEHG;
					break;
				case MODNJOKDFIF.OpFail:
					IBAPECIBKBK = FAGMGGJEEDO.IBAPECIBKBK;
					break;
				case MODNJOKDFIF.CurState:
					HBFAEFCEEGG = FAGMGGJEEDO.HBFAEFCEEGG.Clone();
					break;
				case MODNJOKDFIF.Path:
					LPKNPCOLKDJ = FAGMGGJEEDO.LPKNPCOLKDJ.Clone();
					break;
				case MODNJOKDFIF.Move:
					FEEJPOONKEC = FAGMGGJEEDO.FEEJPOONKEC.Clone();
					break;
				case MODNJOKDFIF.Record:
					CFAGEAGKLIM = FAGMGGJEEDO.CFAGEAGKLIM.Clone();
					break;
				case MODNJOKDFIF.IsCovered:
					KICKGBKOBGA = FAGMGGJEEDO.KICKGBKOBGA;
					break;
				case MODNJOKDFIF.ActiveState:
					CDDHONHLOCA = FAGMGGJEEDO.CDDHONHLOCA;
					break;
				case MODNJOKDFIF.HpValue:
					KFICICHOBKH = FAGMGGJEEDO.KFICICHOBKH;
					break;
				case MODNJOKDFIF.Picked:
					KBGLJBKGIBB = FAGMGGJEEDO.KBGLJBKGIBB.Clone();
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (FMJKOJJGBMA == MODNJOKDFIF.State)
				{
					num ^= BFNMHCFDELN.GetHashCode();
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.Bag)
				{
					num ^= HOHEIBLEKPC.GetHashCode();
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.Open)
				{
					num ^= PGGIPMNNIKI.GetHashCode();
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.UseNum)
				{
					num ^= JKPNGGMJEHG.GetHashCode();
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.OpFail)
				{
					num ^= IBAPECIBKBK.GetHashCode();
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.CurState)
				{
					num ^= HBFAEFCEEGG.GetHashCode();
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.Path)
				{
					num ^= LPKNPCOLKDJ.GetHashCode();
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.Move)
				{
					num ^= FEEJPOONKEC.GetHashCode();
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.Record)
				{
					num ^= CFAGEAGKLIM.GetHashCode();
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.IsCovered)
				{
					num ^= KICKGBKOBGA.GetHashCode();
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.ActiveState)
				{
					num ^= CDDHONHLOCA.GetHashCode();
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.HpValue)
				{
					num ^= KFICICHOBKH.GetHashCode();
				}
				if (FMJKOJJGBMA == MODNJOKDFIF.Picked)
				{
					num ^= KBGLJBKGIBB.GetHashCode();
				}
				if (FKDGELDHGHP != AKBDGCIIOLM.ELAFALNFGHH.HIFEKDKIKGD.Normal)
				{
					num ^= FKDGELDHGHP.GetHashCode();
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
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public FAADKBIGABD()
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
			public bool Equals(FAADKBIGABD FAGMGGJEEDO)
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
				if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
				{
					return false;
				}
				if (!object.Equals(HOHEIBLEKPC, FAGMGGJEEDO.HOHEIBLEKPC))
				{
					return false;
				}
				if (PGGIPMNNIKI != FAGMGGJEEDO.PGGIPMNNIKI)
				{
					return false;
				}
				if (JKPNGGMJEHG != FAGMGGJEEDO.JKPNGGMJEHG)
				{
					return false;
				}
				if (IBAPECIBKBK != FAGMGGJEEDO.IBAPECIBKBK)
				{
					return false;
				}
				if (!object.Equals(HBFAEFCEEGG, FAGMGGJEEDO.HBFAEFCEEGG))
				{
					return false;
				}
				if (!object.Equals(LPKNPCOLKDJ, FAGMGGJEEDO.LPKNPCOLKDJ))
				{
					return false;
				}
				if (!object.Equals(FEEJPOONKEC, FAGMGGJEEDO.FEEJPOONKEC))
				{
					return false;
				}
				if (!object.Equals(CFAGEAGKLIM, FAGMGGJEEDO.CFAGEAGKLIM))
				{
					return false;
				}
				if (KICKGBKOBGA != FAGMGGJEEDO.KICKGBKOBGA)
				{
					return false;
				}
				if (CDDHONHLOCA != FAGMGGJEEDO.CDDHONHLOCA)
				{
					return false;
				}
				if (KFICICHOBKH != FAGMGGJEEDO.KFICICHOBKH)
				{
					return false;
				}
				if (!object.Equals(KBGLJBKGIBB, FAGMGGJEEDO.KBGLJBKGIBB))
				{
					return false;
				}
				if (FKDGELDHGHP != FAGMGGJEEDO.FKDGELDHGHP)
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
			public FAADKBIGABD Clone()
			{
				return new FAADKBIGABD(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void IDIJPEEMDAB()
			{
				FMJKOJJGBMA = MODNJOKDFIF.None;
				ADCPJPLDBEE = null;
			}
		}

		public sealed class HHCDLJJMOBM : IMessage<HHCDLJJMOBM>, IMessage, IEquatable<HHCDLJJMOBM>, IDeepCloneable<HHCDLJJMOBM>, IBufferMessage
		{
			private static readonly MessageParser<HHCDLJJMOBM> MMNJJHHIGGP = new MessageParser<HHCDLJJMOBM>(() => new HHCDLJJMOBM());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int HOACFIIJANL = 2;

			private LGFJHHKMPJE IFDIDKAAOJG;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<HHCDLJJMOBM> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => DGJLFHADLFC.AJBGJDMNCDO.NestedTypes.get_Item(6);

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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LGFJHHKMPJE MAAHNFPPCKM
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
			public int CalculateSize()
			{
				int num = 0;
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
				}
				if (MAAHNFPPCKM != LGFJHHKMPJE.NormalUse)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)MAAHNFPPCKM);
				}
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
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				if (MAAHNFPPCKM != LGFJHHKMPJE.NormalUse)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteEnum((int)MAAHNFPPCKM);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(HHCDLJJMOBM FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					if (FAGMGGJEEDO.MAAHNFPPCKM != LGFJHHKMPJE.NormalUse)
					{
						MAAHNFPPCKM = FAGMGGJEEDO.MAAHNFPPCKM;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HHCDLJJMOBM()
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
			public bool Equals(HHCDLJJMOBM FAGMGGJEEDO)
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
				if (MAAHNFPPCKM != FAGMGGJEEDO.MAAHNFPPCKM)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as HHCDLJJMOBM);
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
					case 16u:
						MAAHNFPPCKM = (LGFJHHKMPJE)NJLELAOLJLP.ReadEnum();
						break;
					}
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
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HHCDLJJMOBM Clone()
			{
				return new HHCDLJJMOBM(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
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
				if (MAAHNFPPCKM != LGFJHHKMPJE.NormalUse)
				{
					num ^= MAAHNFPPCKM.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HHCDLJJMOBM(HHCDLJJMOBM FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				IFDIDKAAOJG = FAGMGGJEEDO.IFDIDKAAOJG;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}
	}

	private static readonly MessageParser<DGJLFHADLFC> MMNJJHHIGGP = new MessageParser<DGJLFHADLFC>(() => new DGJLFHADLFC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int CEHAOGLFJDN = 2;

	private uint MPOHJKFBFEE;

	public const int DCPNIIOJOCH = 3;

	private uint APNMEOPBCKI;

	public const int NCINFPFKICI = 4;

	private FCBAIIPIBMH JIOBJNKOKNA;

	public const int LHJBCCHLLHB = 5;

	private uint OABFILPBLDD;

	public const int JMCJEGIBDFJ = 6;

	private AAOGAKBJMDP ENNAGGKPKNC;

	public const int PLDNDOBKLIH = 7;

	private uint GLNEBCHAPFN;

	public const int HOACFIIJANL = 8;

	private CAIPNONDJJK.FCJINJDAIAP IFDIDKAAOJG;

	public const int MHBAPIDAGOP = 10;

	private static readonly FieldCodec<CAIPNONDJJK.HHCDLJJMOBM> JHEGJFMEAIN = FieldCodec.ForMessage(82u, CAIPNONDJJK.HHCDLJJMOBM.IDHIIDONIOL);

	private readonly RepeatedField<CAIPNONDJJK.HHCDLJJMOBM> HAPANKBDEEO = new RepeatedField<CAIPNONDJJK.HHCDLJJMOBM>();

	public const int OKHDBKBKNDK = 11;

	private static readonly FieldCodec<uint> GLCFKMKBEDJ = FieldCodec.ForUInt32(90u);

	private readonly RepeatedField<uint> NNKLAPJGJBI = new RepeatedField<uint>();

	public const int JNBEKBBFHOE = 12;

	private bool NICHKKCJIBG;

	public const int GKCFJJAIGMC = 13;

	private uint IJNDNFBGDHI;

	public const int DAOBDKGJKDC = 14;

	private int NKGBAPPIAJP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DGJLFHADLFC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(27);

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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EJKEKIMBJLB
	{
		get
		{
			return MPOHJKFBFEE;
		}
		set
		{
			MPOHJKFBFEE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FCBAIIPIBMH BMPKMJAHGJB
	{
		get
		{
			return JIOBJNKOKNA;
		}
		set
		{
			JIOBJNKOKNA = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint BFNMHCFDELN
	{
		get
		{
			return OABFILPBLDD;
		}
		set
		{
			OABFILPBLDD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AAOGAKBJMDP HOHEIBLEKPC
	{
		get
		{
			return ENNAGGKPKNC;
		}
		set
		{
			ENNAGGKPKNC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint JKPNGGMJEHG
	{
		get
		{
			return GLNEBCHAPFN;
		}
		set
		{
			GLNEBCHAPFN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CAIPNONDJJK.FCJINJDAIAP MAAHNFPPCKM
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
	public RepeatedField<CAIPNONDJJK.HHCDLJJMOBM> DCHKKNHDMEA => HAPANKBDEEO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> NJOBDCOHGKD => NNKLAPJGJBI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool KICKGBKOBGA
	{
		get
		{
			return NICHKKCJIBG;
		}
		set
		{
			NICHKKCJIBG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CDDHONHLOCA
	{
		get
		{
			return IJNDNFBGDHI;
		}
		set
		{
			IJNDNFBGDHI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int KFICICHOBKH
	{
		get
		{
			return NKGBAPPIAJP;
		}
		set
		{
			NKGBAPPIAJP = value;
		}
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
		if (EJKEKIMBJLB != 0)
		{
			num ^= EJKEKIMBJLB.GetHashCode();
		}
		if (MCGAGLHLLPG != 0)
		{
			num ^= MCGAGLHLLPG.GetHashCode();
		}
		if (JIOBJNKOKNA != null)
		{
			num ^= BMPKMJAHGJB.GetHashCode();
		}
		if (BFNMHCFDELN != 0)
		{
			num ^= BFNMHCFDELN.GetHashCode();
		}
		if (ENNAGGKPKNC != null)
		{
			num ^= HOHEIBLEKPC.GetHashCode();
		}
		if (JKPNGGMJEHG != 0)
		{
			num ^= JKPNGGMJEHG.GetHashCode();
		}
		if (MAAHNFPPCKM != CAIPNONDJJK.FCJINJDAIAP.Default)
		{
			num ^= MAAHNFPPCKM.GetHashCode();
		}
		num ^= HAPANKBDEEO.GetHashCode();
		num ^= NNKLAPJGJBI.GetHashCode();
		if (KICKGBKOBGA)
		{
			num ^= KICKGBKOBGA.GetHashCode();
		}
		if (CDDHONHLOCA != 0)
		{
			num ^= CDDHONHLOCA.GetHashCode();
		}
		if (KFICICHOBKH != 0)
		{
			num ^= KFICICHOBKH.GetHashCode();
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
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (EJKEKIMBJLB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(EJKEKIMBJLB);
		}
		if (MCGAGLHLLPG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(MCGAGLHLLPG);
		}
		if (JIOBJNKOKNA != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(BMPKMJAHGJB);
		}
		if (BFNMHCFDELN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(BFNMHCFDELN);
		}
		if (ENNAGGKPKNC != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(HOHEIBLEKPC);
		}
		if (JKPNGGMJEHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(JKPNGGMJEHG);
		}
		if (MAAHNFPPCKM != CAIPNONDJJK.FCJINJDAIAP.Default)
		{
			PIDKCNDGKEF.WriteRawTag(64);
			PIDKCNDGKEF.WriteEnum((int)MAAHNFPPCKM);
		}
		HAPANKBDEEO.WriteTo(ref PIDKCNDGKEF, JHEGJFMEAIN);
		NNKLAPJGJBI.WriteTo(ref PIDKCNDGKEF, GLCFKMKBEDJ);
		if (KICKGBKOBGA)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteBool(KICKGBKOBGA);
		}
		if (CDDHONHLOCA != 0)
		{
			PIDKCNDGKEF.WriteRawTag(104);
			PIDKCNDGKEF.WriteUInt32(CDDHONHLOCA);
		}
		if (KFICICHOBKH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteInt32(KFICICHOBKH);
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
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DGJLFHADLFC(DGJLFHADLFC FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		MPOHJKFBFEE = FAGMGGJEEDO.MPOHJKFBFEE;
		APNMEOPBCKI = FAGMGGJEEDO.APNMEOPBCKI;
		JIOBJNKOKNA = ((FAGMGGJEEDO.JIOBJNKOKNA != null) ? FAGMGGJEEDO.JIOBJNKOKNA.Clone() : null);
		OABFILPBLDD = FAGMGGJEEDO.OABFILPBLDD;
		ENNAGGKPKNC = ((FAGMGGJEEDO.ENNAGGKPKNC != null) ? FAGMGGJEEDO.ENNAGGKPKNC.Clone() : null);
		GLNEBCHAPFN = FAGMGGJEEDO.GLNEBCHAPFN;
		IFDIDKAAOJG = FAGMGGJEEDO.IFDIDKAAOJG;
		HAPANKBDEEO = FAGMGGJEEDO.HAPANKBDEEO.Clone();
		NNKLAPJGJBI = FAGMGGJEEDO.NNKLAPJGJBI.Clone();
		NICHKKCJIBG = FAGMGGJEEDO.NICHKKCJIBG;
		IJNDNFBGDHI = FAGMGGJEEDO.IJNDNFBGDHI;
		NKGBAPPIAJP = FAGMGGJEEDO.NKGBAPPIAJP;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (EJKEKIMBJLB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(EJKEKIMBJLB);
		}
		if (MCGAGLHLLPG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MCGAGLHLLPG);
		}
		if (JIOBJNKOKNA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BMPKMJAHGJB);
		}
		if (BFNMHCFDELN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(BFNMHCFDELN);
		}
		if (ENNAGGKPKNC != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(HOHEIBLEKPC);
		}
		if (JKPNGGMJEHG != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JKPNGGMJEHG);
		}
		if (MAAHNFPPCKM != CAIPNONDJJK.FCJINJDAIAP.Default)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)MAAHNFPPCKM);
		}
		num += HAPANKBDEEO.CalculateSize(JHEGJFMEAIN);
		num += NNKLAPJGJBI.CalculateSize(GLCFKMKBEDJ);
		if (KICKGBKOBGA)
		{
			num += 2;
		}
		if (CDDHONHLOCA != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CDDHONHLOCA);
		}
		if (KFICICHOBKH != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(KFICICHOBKH);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DGJLFHADLFC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.EJKEKIMBJLB != 0)
		{
			EJKEKIMBJLB = FAGMGGJEEDO.EJKEKIMBJLB;
		}
		if (FAGMGGJEEDO.MCGAGLHLLPG != 0)
		{
			MCGAGLHLLPG = FAGMGGJEEDO.MCGAGLHLLPG;
		}
		if (FAGMGGJEEDO.JIOBJNKOKNA != null)
		{
			if (JIOBJNKOKNA == null)
			{
				BMPKMJAHGJB = new FCBAIIPIBMH();
			}
			BMPKMJAHGJB.MergeFrom(FAGMGGJEEDO.BMPKMJAHGJB);
		}
		if (FAGMGGJEEDO.BFNMHCFDELN != 0)
		{
			BFNMHCFDELN = FAGMGGJEEDO.BFNMHCFDELN;
		}
		if (FAGMGGJEEDO.ENNAGGKPKNC != null)
		{
			if (ENNAGGKPKNC == null)
			{
				HOHEIBLEKPC = new AAOGAKBJMDP();
			}
			HOHEIBLEKPC.MergeFrom(FAGMGGJEEDO.HOHEIBLEKPC);
		}
		if (FAGMGGJEEDO.JKPNGGMJEHG != 0)
		{
			JKPNGGMJEHG = FAGMGGJEEDO.JKPNGGMJEHG;
		}
		if (FAGMGGJEEDO.MAAHNFPPCKM != CAIPNONDJJK.FCJINJDAIAP.Default)
		{
			MAAHNFPPCKM = FAGMGGJEEDO.MAAHNFPPCKM;
		}
		HAPANKBDEEO.Add(FAGMGGJEEDO.HAPANKBDEEO);
		NNKLAPJGJBI.Add(FAGMGGJEEDO.NNKLAPJGJBI);
		if (FAGMGGJEEDO.KICKGBKOBGA)
		{
			KICKGBKOBGA = FAGMGGJEEDO.KICKGBKOBGA;
		}
		if (FAGMGGJEEDO.CDDHONHLOCA != 0)
		{
			CDDHONHLOCA = FAGMGGJEEDO.CDDHONHLOCA;
		}
		if (FAGMGGJEEDO.KFICICHOBKH != 0)
		{
			KFICICHOBKH = FAGMGGJEEDO.KFICICHOBKH;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DGJLFHADLFC FAGMGGJEEDO)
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
		if (EJKEKIMBJLB != FAGMGGJEEDO.EJKEKIMBJLB)
		{
			return false;
		}
		if (MCGAGLHLLPG != FAGMGGJEEDO.MCGAGLHLLPG)
		{
			return false;
		}
		if (!object.Equals(BMPKMJAHGJB, FAGMGGJEEDO.BMPKMJAHGJB))
		{
			return false;
		}
		if (BFNMHCFDELN != FAGMGGJEEDO.BFNMHCFDELN)
		{
			return false;
		}
		if (!object.Equals(HOHEIBLEKPC, FAGMGGJEEDO.HOHEIBLEKPC))
		{
			return false;
		}
		if (JKPNGGMJEHG != FAGMGGJEEDO.JKPNGGMJEHG)
		{
			return false;
		}
		if (MAAHNFPPCKM != FAGMGGJEEDO.MAAHNFPPCKM)
		{
			return false;
		}
		if (!HAPANKBDEEO.Equals(FAGMGGJEEDO.HAPANKBDEEO))
		{
			return false;
		}
		if (!NNKLAPJGJBI.Equals(FAGMGGJEEDO.NNKLAPJGJBI))
		{
			return false;
		}
		if (KICKGBKOBGA != FAGMGGJEEDO.KICKGBKOBGA)
		{
			return false;
		}
		if (CDDHONHLOCA != FAGMGGJEEDO.CDDHONHLOCA)
		{
			return false;
		}
		if (KFICICHOBKH != FAGMGGJEEDO.KFICICHOBKH)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DGJLFHADLFC()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as DGJLFHADLFC);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DGJLFHADLFC Clone()
	{
		return new DGJLFHADLFC(this);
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
				EJKEKIMBJLB = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				MCGAGLHLLPG = NJLELAOLJLP.ReadUInt32();
				break;
			case 34u:
				if (JIOBJNKOKNA == null)
				{
					BMPKMJAHGJB = new FCBAIIPIBMH();
				}
				NJLELAOLJLP.ReadMessage(BMPKMJAHGJB);
				break;
			case 40u:
				BFNMHCFDELN = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				if (ENNAGGKPKNC == null)
				{
					HOHEIBLEKPC = new AAOGAKBJMDP();
				}
				NJLELAOLJLP.ReadMessage(HOHEIBLEKPC);
				break;
			case 56u:
				JKPNGGMJEHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 64u:
				MAAHNFPPCKM = (CAIPNONDJJK.FCJINJDAIAP)NJLELAOLJLP.ReadEnum();
				break;
			case 82u:
				HAPANKBDEEO.AddEntriesFrom(ref NJLELAOLJLP, JHEGJFMEAIN);
				break;
			case 88u:
			case 90u:
				NNKLAPJGJBI.AddEntriesFrom(ref NJLELAOLJLP, GLCFKMKBEDJ);
				break;
			case 96u:
				KICKGBKOBGA = NJLELAOLJLP.ReadBool();
				break;
			case 104u:
				CDDHONHLOCA = NJLELAOLJLP.ReadUInt32();
				break;
			case 112u:
				KFICICHOBKH = NJLELAOLJLP.ReadInt32();
				break;
			}
		}
	}
}
