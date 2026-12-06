using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NGJIHOEIPBC : IMessage<NGJIHOEIPBC>, IMessage, IEquatable<NGJIHOEIPBC>, IDeepCloneable<NGJIHOEIPBC>, IBufferMessage
{
	public enum OJGMALFMECI
	{
		None,
		Nested,
		Rectangle,
		Circle,
		Hvrectangle
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class IHCICMNJGCH
	{
		public sealed class EJBEDJFGBKP : IMessage<EJBEDJFGBKP>, IMessage, IEquatable<EJBEDJFGBKP>, IDeepCloneable<EJBEDJFGBKP>, IBufferMessage
		{
			private static readonly MessageParser<EJBEDJFGBKP> MMNJJHHIGGP = new MessageParser<EJBEDJFGBKP>(() => new EJBEDJFGBKP());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int AHPCCAMPION = 1;

			private static readonly FieldCodec<DNABMEAOEPB.FDJAJEHJMLO.KJBJOPJLNPI> JCJEFEPJDDF = FieldCodec.ForMessage(10u, DNABMEAOEPB.FDJAJEHJMLO.KJBJOPJLNPI.IDHIIDONIOL);

			private readonly RepeatedField<DNABMEAOEPB.FDJAJEHJMLO.KJBJOPJLNPI> FGKHLDKKLJL = new RepeatedField<DNABMEAOEPB.FDJAJEHJMLO.KJBJOPJLNPI>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<EJBEDJFGBKP> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => NGJIHOEIPBC.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<DNABMEAOEPB.FDJAJEHJMLO.KJBJOPJLNPI> IJKEAFKNBND => FGKHLDKKLJL;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as EJBEDJFGBKP);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(EJBEDJFGBKP FAGMGGJEEDO)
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
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				FGKHLDKKLJL.WriteTo(ref PIDKCNDGKEF, JCJEFEPJDDF);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EJBEDJFGBKP Clone()
			{
				return new EJBEDJFGBKP(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= FGKHLDKKLJL.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(EJBEDJFGBKP FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					FGKHLDKKLJL.Add(FAGMGGJEEDO.FGKHLDKKLJL);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += FGKHLDKKLJL.CalculateSize(JCJEFEPJDDF);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EJBEDJFGBKP()
			{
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
					if (num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						FGKHLDKKLJL.AddEntriesFrom(ref NJLELAOLJLP, JCJEFEPJDDF);
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EJBEDJFGBKP(EJBEDJFGBKP FAGMGGJEEDO)
				: this()
			{
				FGKHLDKKLJL = FAGMGGJEEDO.FGKHLDKKLJL.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}
		}

		public sealed class FBKMJLHMPDB : IMessage<FBKMJLHMPDB>, IMessage, IEquatable<FBKMJLHMPDB>, IDeepCloneable<FBKMJLHMPDB>, IBufferMessage
		{
			private static readonly MessageParser<FBKMJLHMPDB> MMNJJHHIGGP = new MessageParser<FBKMJLHMPDB>(() => new FBKMJLHMPDB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int FCGNMKCOIKC = 1;

			private DNABMEAOEPB.FDJAJEHJMLO.KJBJOPJLNPI JAHGABBDBPB;

			public const int NBLEJMMENOL = 2;

			private uint DOEFOENBMFN;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<FBKMJLHMPDB> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => NGJIHOEIPBC.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DNABMEAOEPB.FDJAJEHJMLO.KJBJOPJLNPI LLNFIDOBHCG
			{
				get
				{
					return JAHGABBDBPB;
				}
				set
				{
					JAHGABBDBPB = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint FLPNMCCGPMN
			{
				get
				{
					return DOEFOENBMFN;
				}
				set
				{
					DOEFOENBMFN = value;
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
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (JAHGABBDBPB != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(LLNFIDOBHCG);
				}
				if (FLPNMCCGPMN != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(FLPNMCCGPMN);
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
					case 10u:
						if (JAHGABBDBPB == null)
						{
							LLNFIDOBHCG = new DNABMEAOEPB.FDJAJEHJMLO.KJBJOPJLNPI();
						}
						NJLELAOLJLP.ReadMessage(LLNFIDOBHCG);
						break;
					case 16u:
						FLPNMCCGPMN = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FBKMJLHMPDB(FBKMJLHMPDB FAGMGGJEEDO)
				: this()
			{
				JAHGABBDBPB = ((FAGMGGJEEDO.JAHGABBDBPB != null) ? FAGMGGJEEDO.JAHGABBDBPB.Clone() : null);
				DOEFOENBMFN = FAGMGGJEEDO.DOEFOENBMFN;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public FBKMJLHMPDB()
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
			public bool Equals(FBKMJLHMPDB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(LLNFIDOBHCG, FAGMGGJEEDO.LLNFIDOBHCG))
				{
					return false;
				}
				if (FLPNMCCGPMN != FAGMGGJEEDO.FLPNMCCGPMN)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(FBKMJLHMPDB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.JAHGABBDBPB != null)
				{
					if (JAHGABBDBPB == null)
					{
						LLNFIDOBHCG = new DNABMEAOEPB.FDJAJEHJMLO.KJBJOPJLNPI();
					}
					LLNFIDOBHCG.MergeFrom(FAGMGGJEEDO.LLNFIDOBHCG);
				}
				if (FAGMGGJEEDO.FLPNMCCGPMN != 0)
				{
					FLPNMCCGPMN = FAGMGGJEEDO.FLPNMCCGPMN;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as FBKMJLHMPDB);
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
				if (JAHGABBDBPB != null)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteMessage(LLNFIDOBHCG);
				}
				if (FLPNMCCGPMN != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(FLPNMCCGPMN);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public FBKMJLHMPDB Clone()
			{
				return new FBKMJLHMPDB(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (JAHGABBDBPB != null)
				{
					num ^= LLNFIDOBHCG.GetHashCode();
				}
				if (FLPNMCCGPMN != 0)
				{
					num ^= FLPNMCCGPMN.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}
		}

		public sealed class LLNKPJCGCLJ : IMessage<LLNKPJCGCLJ>, IMessage, IEquatable<LLNKPJCGCLJ>, IDeepCloneable<LLNKPJCGCLJ>, IBufferMessage
		{
			private static readonly MessageParser<LLNKPJCGCLJ> MMNJJHHIGGP = new MessageParser<LLNKPJCGCLJ>(() => new LLNKPJCGCLJ());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int EGPNIDEDLBA = 1;

			private static readonly FieldCodec<NGJIHOEIPBC> CLNAHNCEFKL = FieldCodec.ForMessage(10u, NGJIHOEIPBC.IDHIIDONIOL);

			private readonly RepeatedField<NGJIHOEIPBC> ABHDLHDOEAD = new RepeatedField<NGJIHOEIPBC>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<LLNKPJCGCLJ> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => NGJIHOEIPBC.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<NGJIHOEIPBC> LJAKGIDAJHP => ABHDLHDOEAD;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LLNKPJCGCLJ(LLNKPJCGCLJ FAGMGGJEEDO)
				: this()
			{
				ABHDLHDOEAD = FAGMGGJEEDO.ABHDLHDOEAD.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as LLNKPJCGCLJ);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				ABHDLHDOEAD.WriteTo(ref PIDKCNDGKEF, CLNAHNCEFKL);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= ABHDLHDOEAD.GetHashCode();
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
				num += ABHDLHDOEAD.CalculateSize(CLNAHNCEFKL);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(LLNKPJCGCLJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!ABHDLHDOEAD.Equals(FAGMGGJEEDO.ABHDLHDOEAD))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
						ABHDLHDOEAD.AddEntriesFrom(ref NJLELAOLJLP, CLNAHNCEFKL);
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LLNKPJCGCLJ Clone()
			{
				return new LLNKPJCGCLJ(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LLNKPJCGCLJ()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(LLNKPJCGCLJ FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					ABHDLHDOEAD.Add(FAGMGGJEEDO.ABHDLHDOEAD);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}
		}

		public sealed class IHGNHPFPOPC : IMessage<IHGNHPFPOPC>, IMessage, IEquatable<IHGNHPFPOPC>, IDeepCloneable<IHGNHPFPOPC>, IBufferMessage
		{
			private static readonly MessageParser<IHGNHPFPOPC> MMNJJHHIGGP = new MessageParser<IHGNHPFPOPC>(() => new IHGNHPFPOPC());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OCFCGFNGIIP = 1;

			private DNABMEAOEPB.FDJAJEHJMLO.KJBJOPJLNPI DCIMMNBJDJH;

			public const int DPHBKKNKBJK = 2;

			private DNABMEAOEPB.FDJAJEHJMLO.KJBJOPJLNPI KGJHAKPOGFC;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<IHGNHPFPOPC> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => NGJIHOEIPBC.AJBGJDMNCDO.NestedTypes.get_Item(3);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DNABMEAOEPB.FDJAJEHJMLO.KJBJOPJLNPI LMLBBBHHOEK
			{
				get
				{
					return DCIMMNBJDJH;
				}
				set
				{
					DCIMMNBJDJH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DNABMEAOEPB.FDJAJEHJMLO.KJBJOPJLNPI GEIPIMDHHKL
			{
				get
				{
					return KGJHAKPOGFC;
				}
				set
				{
					KGJHAKPOGFC = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IHGNHPFPOPC()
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as IHGNHPFPOPC);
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
					switch (num)
					{
					default:
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
						break;
					case 10u:
						if (DCIMMNBJDJH == null)
						{
							LMLBBBHHOEK = new DNABMEAOEPB.FDJAJEHJMLO.KJBJOPJLNPI();
						}
						NJLELAOLJLP.ReadMessage(LMLBBBHHOEK);
						break;
					case 18u:
						if (KGJHAKPOGFC == null)
						{
							GEIPIMDHHKL = new DNABMEAOEPB.FDJAJEHJMLO.KJBJOPJLNPI();
						}
						NJLELAOLJLP.ReadMessage(GEIPIMDHHKL);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(IHGNHPFPOPC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.DCIMMNBJDJH != null)
				{
					if (DCIMMNBJDJH == null)
					{
						LMLBBBHHOEK = new DNABMEAOEPB.FDJAJEHJMLO.KJBJOPJLNPI();
					}
					LMLBBBHHOEK.MergeFrom(FAGMGGJEEDO.LMLBBBHHOEK);
				}
				if (FAGMGGJEEDO.KGJHAKPOGFC != null)
				{
					if (KGJHAKPOGFC == null)
					{
						GEIPIMDHHKL = new DNABMEAOEPB.FDJAJEHJMLO.KJBJOPJLNPI();
					}
					GEIPIMDHHKL.MergeFrom(FAGMGGJEEDO.GEIPIMDHHKL);
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (DCIMMNBJDJH != null)
				{
					num ^= LMLBBBHHOEK.GetHashCode();
				}
				if (KGJHAKPOGFC != null)
				{
					num ^= GEIPIMDHHKL.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IHGNHPFPOPC Clone()
			{
				return new IHGNHPFPOPC(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IHGNHPFPOPC(IHGNHPFPOPC FAGMGGJEEDO)
				: this()
			{
				DCIMMNBJDJH = ((FAGMGGJEEDO.DCIMMNBJDJH != null) ? FAGMGGJEEDO.DCIMMNBJDJH.Clone() : null);
				KGJHAKPOGFC = ((FAGMGGJEEDO.KGJHAKPOGFC != null) ? FAGMGGJEEDO.KGJHAKPOGFC.Clone() : null);
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (DCIMMNBJDJH != null)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteMessage(LMLBBBHHOEK);
				}
				if (KGJHAKPOGFC != null)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(GEIPIMDHHKL);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (DCIMMNBJDJH != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(LMLBBBHHOEK);
				}
				if (KGJHAKPOGFC != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(GEIPIMDHHKL);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(IHGNHPFPOPC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(LMLBBBHHOEK, FAGMGGJEEDO.LMLBBBHHOEK))
				{
					return false;
				}
				if (!object.Equals(GEIPIMDHHKL, FAGMGGJEEDO.GEIPIMDHHKL))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}
	}

	private static readonly MessageParser<NGJIHOEIPBC> MMNJJHHIGGP = new MessageParser<NGJIHOEIPBC>(() => new NGJIHOEIPBC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int NCDGFLIHJNK = 1;

	public const int MJKPMEGGGGD = 2;

	public const int KPIBKDHLEIA = 3;

	public const int IPFPFJANNNC = 4;

	private object PENPNMBMIPM;

	private OJGMALFMECI IJKAAHGDKPO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<NGJIHOEIPBC> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(2);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IHCICMNJGCH.LLNKPJCGCLJ FEDAHENEMCC
	{
		get
		{
			if (IJKAAHGDKPO != OJGMALFMECI.Nested)
			{
				return null;
			}
			return (IHCICMNJGCH.LLNKPJCGCLJ)PENPNMBMIPM;
		}
		set
		{
			PENPNMBMIPM = value;
			IJKAAHGDKPO = ((value != null) ? OJGMALFMECI.Nested : OJGMALFMECI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IHCICMNJGCH.EJBEDJFGBKP IBIJJPHGOBE
	{
		get
		{
			if (IJKAAHGDKPO != OJGMALFMECI.Rectangle)
			{
				return null;
			}
			return (IHCICMNJGCH.EJBEDJFGBKP)PENPNMBMIPM;
		}
		set
		{
			PENPNMBMIPM = value;
			IJKAAHGDKPO = ((value != null) ? OJGMALFMECI.Rectangle : OJGMALFMECI.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IHCICMNJGCH.FBKMJLHMPDB PKLGACBDJPG
	{
		get
		{
			if (IJKAAHGDKPO != OJGMALFMECI.Circle)
			{
				return null;
			}
			return (IHCICMNJGCH.FBKMJLHMPDB)PENPNMBMIPM;
		}
		set
		{
			PENPNMBMIPM = value;
			IJKAAHGDKPO = ((value != null) ? OJGMALFMECI.Circle : OJGMALFMECI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IHCICMNJGCH.IHGNHPFPOPC BKGKIAPCJAH
	{
		get
		{
			if (IJKAAHGDKPO != OJGMALFMECI.Hvrectangle)
			{
				return null;
			}
			return (IHCICMNJGCH.IHGNHPFPOPC)PENPNMBMIPM;
		}
		set
		{
			PENPNMBMIPM = value;
			IJKAAHGDKPO = ((value != null) ? OJGMALFMECI.Hvrectangle : OJGMALFMECI.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OJGMALFMECI MFMOEEIGPLD => IJKAAHGDKPO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NGJIHOEIPBC);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void LDLJIPEJLKN()
	{
		IJKAAHGDKPO = OJGMALFMECI.None;
		PENPNMBMIPM = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NGJIHOEIPBC(NGJIHOEIPBC FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.MFMOEEIGPLD)
		{
		case OJGMALFMECI.Nested:
			FEDAHENEMCC = FAGMGGJEEDO.FEDAHENEMCC.Clone();
			break;
		case OJGMALFMECI.Rectangle:
			IBIJJPHGOBE = FAGMGGJEEDO.IBIJJPHGOBE.Clone();
			break;
		case OJGMALFMECI.Circle:
			PKLGACBDJPG = FAGMGGJEEDO.PKLGACBDJPG.Clone();
			break;
		case OJGMALFMECI.Hvrectangle:
			BKGKIAPCJAH = FAGMGGJEEDO.BKGKIAPCJAH.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NGJIHOEIPBC()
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (IJKAAHGDKPO == OJGMALFMECI.Nested)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(FEDAHENEMCC);
		}
		if (IJKAAHGDKPO == OJGMALFMECI.Rectangle)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(IBIJJPHGOBE);
		}
		if (IJKAAHGDKPO == OJGMALFMECI.Circle)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(PKLGACBDJPG);
		}
		if (IJKAAHGDKPO == OJGMALFMECI.Hvrectangle)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(BKGKIAPCJAH);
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
		if (IJKAAHGDKPO == OJGMALFMECI.Nested)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FEDAHENEMCC);
		}
		if (IJKAAHGDKPO == OJGMALFMECI.Rectangle)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IBIJJPHGOBE);
		}
		if (IJKAAHGDKPO == OJGMALFMECI.Circle)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PKLGACBDJPG);
		}
		if (IJKAAHGDKPO == OJGMALFMECI.Hvrectangle)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BKGKIAPCJAH);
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
		if (IJKAAHGDKPO == OJGMALFMECI.Nested)
		{
			num ^= FEDAHENEMCC.GetHashCode();
		}
		if (IJKAAHGDKPO == OJGMALFMECI.Rectangle)
		{
			num ^= IBIJJPHGOBE.GetHashCode();
		}
		if (IJKAAHGDKPO == OJGMALFMECI.Circle)
		{
			num ^= PKLGACBDJPG.GetHashCode();
		}
		if (IJKAAHGDKPO == OJGMALFMECI.Hvrectangle)
		{
			num ^= BKGKIAPCJAH.GetHashCode();
		}
		num ^= (int)IJKAAHGDKPO;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(NGJIHOEIPBC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(FEDAHENEMCC, FAGMGGJEEDO.FEDAHENEMCC))
		{
			return false;
		}
		if (!object.Equals(IBIJJPHGOBE, FAGMGGJEEDO.IBIJJPHGOBE))
		{
			return false;
		}
		if (!object.Equals(PKLGACBDJPG, FAGMGGJEEDO.PKLGACBDJPG))
		{
			return false;
		}
		if (!object.Equals(BKGKIAPCJAH, FAGMGGJEEDO.BKGKIAPCJAH))
		{
			return false;
		}
		if (MFMOEEIGPLD != FAGMGGJEEDO.MFMOEEIGPLD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			{
				IHCICMNJGCH.LLNKPJCGCLJ lLNKPJCGCLJ = new IHCICMNJGCH.LLNKPJCGCLJ();
				if (IJKAAHGDKPO == OJGMALFMECI.Nested)
				{
					lLNKPJCGCLJ.MergeFrom(FEDAHENEMCC);
				}
				NJLELAOLJLP.ReadMessage(lLNKPJCGCLJ);
				FEDAHENEMCC = lLNKPJCGCLJ;
				break;
			}
			case 18u:
			{
				IHCICMNJGCH.EJBEDJFGBKP eJBEDJFGBKP = new IHCICMNJGCH.EJBEDJFGBKP();
				if (IJKAAHGDKPO == OJGMALFMECI.Rectangle)
				{
					eJBEDJFGBKP.MergeFrom(IBIJJPHGOBE);
				}
				NJLELAOLJLP.ReadMessage(eJBEDJFGBKP);
				IBIJJPHGOBE = eJBEDJFGBKP;
				break;
			}
			case 26u:
			{
				IHCICMNJGCH.FBKMJLHMPDB fBKMJLHMPDB = new IHCICMNJGCH.FBKMJLHMPDB();
				if (IJKAAHGDKPO == OJGMALFMECI.Circle)
				{
					fBKMJLHMPDB.MergeFrom(PKLGACBDJPG);
				}
				NJLELAOLJLP.ReadMessage(fBKMJLHMPDB);
				PKLGACBDJPG = fBKMJLHMPDB;
				break;
			}
			case 34u:
			{
				IHCICMNJGCH.IHGNHPFPOPC iHGNHPFPOPC = new IHCICMNJGCH.IHGNHPFPOPC();
				if (IJKAAHGDKPO == OJGMALFMECI.Hvrectangle)
				{
					iHGNHPFPOPC.MergeFrom(BKGKIAPCJAH);
				}
				NJLELAOLJLP.ReadMessage(iHGNHPFPOPC);
				BKGKIAPCJAH = iHGNHPFPOPC;
				break;
			}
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
	public void MergeFrom(NGJIHOEIPBC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		switch (FAGMGGJEEDO.MFMOEEIGPLD)
		{
		case OJGMALFMECI.Nested:
			if (FEDAHENEMCC == null)
			{
				FEDAHENEMCC = new IHCICMNJGCH.LLNKPJCGCLJ();
			}
			FEDAHENEMCC.MergeFrom(FAGMGGJEEDO.FEDAHENEMCC);
			break;
		case OJGMALFMECI.Rectangle:
			if (IBIJJPHGOBE == null)
			{
				IBIJJPHGOBE = new IHCICMNJGCH.EJBEDJFGBKP();
			}
			IBIJJPHGOBE.MergeFrom(FAGMGGJEEDO.IBIJJPHGOBE);
			break;
		case OJGMALFMECI.Circle:
			if (PKLGACBDJPG == null)
			{
				PKLGACBDJPG = new IHCICMNJGCH.FBKMJLHMPDB();
			}
			PKLGACBDJPG.MergeFrom(FAGMGGJEEDO.PKLGACBDJPG);
			break;
		case OJGMALFMECI.Hvrectangle:
			if (BKGKIAPCJAH == null)
			{
				BKGKIAPCJAH = new IHCICMNJGCH.IHGNHPFPOPC();
			}
			BKGKIAPCJAH.MergeFrom(FAGMGGJEEDO.BKGKIAPCJAH);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NGJIHOEIPBC Clone()
	{
		return new NGJIHOEIPBC(this);
	}
}
