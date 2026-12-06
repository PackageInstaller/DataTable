using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KOBJNAILKJI : IMessage<KOBJNAILKJI>, IMessage, IEquatable<KOBJNAILKJI>, IDeepCloneable<KOBJNAILKJI>, IBufferMessage
{
	public enum BDEGDABHMIL
	{
		None,
		SpawnGunGroup,
		EndPlayerTurn,
		MoveGunGroup,
		FastCombat,
		AbandonCombat,
		Collect,
		SelectEventOption,
		PredictEnemyNextPosition,
		ManualSupply,
		TakeBack,
		TakeBackPreview,
		TakeBackList,
		TeleportGunGroup
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class CNEHAIIDBEM
	{
		public sealed class NOJELGOCMGO : IMessage<NOJELGOCMGO>, IMessage, IEquatable<NOJELGOCMGO>, IDeepCloneable<NOJELGOCMGO>, IBufferMessage
		{
			private static readonly MessageParser<NOJELGOCMGO> MMNJJHHIGGP = new MessageParser<NOJELGOCMGO>(() => new NOJELGOCMGO());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LKPBJFDBGIJ = 1;

			private static readonly FieldCodec<uint> CDJAKNNAJPL = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> BBNALJPIKLN = new RepeatedField<uint>();

			public const int EHNAKONEFOC = 2;

			private uint OKPBJOFNPLG;

			public const int AGKACFFOMEG = 3;

			private uint INNCKILGHPN;

			public const int HGLGDPIJDJB = 4;

			private static readonly FieldCodec<uint> NGAMCLJIMMO = FieldCodec.ForUInt32(34u);

			private readonly RepeatedField<uint> HJFKOOGGDDF = new RepeatedField<uint>();

			public const int HDGEJIKBAFB = 5;

			private uint BOHEOLMNBFB;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<NOJELGOCMGO> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => KOBJNAILKJI.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> NNLNCDFHMCM => BBNALJPIKLN;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint OMLLHNECHED
			{
				get
				{
					return OKPBJOFNPLG;
				}
				set
				{
					OKPBJOFNPLG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint BOFNDDFNGMD
			{
				get
				{
					return INNCKILGHPN;
				}
				set
				{
					INNCKILGHPN = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> PDABLJBHNEP => HJFKOOGGDDF;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint MHJJDFIJHEK
			{
				get
				{
					return BOHEOLMNBFB;
				}
				set
				{
					BOHEOLMNBFB = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(NOJELGOCMGO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!BBNALJPIKLN.Equals(FAGMGGJEEDO.BBNALJPIKLN))
				{
					return false;
				}
				if (OMLLHNECHED != FAGMGGJEEDO.OMLLHNECHED)
				{
					return false;
				}
				if (BOFNDDFNGMD != FAGMGGJEEDO.BOFNDDFNGMD)
				{
					return false;
				}
				if (!HJFKOOGGDDF.Equals(FAGMGGJEEDO.HJFKOOGGDDF))
				{
					return false;
				}
				if (MHJJDFIJHEK != FAGMGGJEEDO.MHJJDFIJHEK)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				BBNALJPIKLN.WriteTo(ref PIDKCNDGKEF, CDJAKNNAJPL);
				if (OMLLHNECHED != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(OMLLHNECHED);
				}
				if (BOFNDDFNGMD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(BOFNDDFNGMD);
				}
				HJFKOOGGDDF.WriteTo(ref PIDKCNDGKEF, NGAMCLJIMMO);
				if (MHJJDFIJHEK != 0)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteUInt32(MHJJDFIJHEK);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NOJELGOCMGO()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NOJELGOCMGO Clone()
			{
				return new NOJELGOCMGO(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += BBNALJPIKLN.CalculateSize(CDJAKNNAJPL);
				if (OMLLHNECHED != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OMLLHNECHED);
				}
				if (BOFNDDFNGMD != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BOFNDDFNGMD);
				}
				num += HJFKOOGGDDF.CalculateSize(NGAMCLJIMMO);
				if (MHJJDFIJHEK != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(MHJJDFIJHEK);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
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
			public override int GetHashCode()
			{
				int num = 1;
				num ^= BBNALJPIKLN.GetHashCode();
				if (OMLLHNECHED != 0)
				{
					num ^= OMLLHNECHED.GetHashCode();
				}
				if (BOFNDDFNGMD != 0)
				{
					num ^= BOFNDDFNGMD.GetHashCode();
				}
				num ^= HJFKOOGGDDF.GetHashCode();
				if (MHJJDFIJHEK != 0)
				{
					num ^= MHJJDFIJHEK.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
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
						BBNALJPIKLN.AddEntriesFrom(ref NJLELAOLJLP, CDJAKNNAJPL);
						break;
					case 16u:
						OMLLHNECHED = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						BOFNDDFNGMD = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
					case 34u:
						HJFKOOGGDDF.AddEntriesFrom(ref NJLELAOLJLP, NGAMCLJIMMO);
						break;
					case 40u:
						MHJJDFIJHEK = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(NOJELGOCMGO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					BBNALJPIKLN.Add(FAGMGGJEEDO.BBNALJPIKLN);
					if (FAGMGGJEEDO.OMLLHNECHED != 0)
					{
						OMLLHNECHED = FAGMGGJEEDO.OMLLHNECHED;
					}
					if (FAGMGGJEEDO.BOFNDDFNGMD != 0)
					{
						BOFNDDFNGMD = FAGMGGJEEDO.BOFNDDFNGMD;
					}
					HJFKOOGGDDF.Add(FAGMGGJEEDO.HJFKOOGGDDF);
					if (FAGMGGJEEDO.MHJJDFIJHEK != 0)
					{
						MHJJDFIJHEK = FAGMGGJEEDO.MHJJDFIJHEK;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as NOJELGOCMGO);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NOJELGOCMGO(NOJELGOCMGO FAGMGGJEEDO)
				: this()
			{
				BBNALJPIKLN = FAGMGGJEEDO.BBNALJPIKLN.Clone();
				OKPBJOFNPLG = FAGMGGJEEDO.OKPBJOFNPLG;
				INNCKILGHPN = FAGMGGJEEDO.INNCKILGHPN;
				HJFKOOGGDDF = FAGMGGJEEDO.HJFKOOGGDDF.Clone();
				BOHEOLMNBFB = FAGMGGJEEDO.BOHEOLMNBFB;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class LCEGMHONOCK : IMessage<LCEGMHONOCK>, IMessage, IEquatable<LCEGMHONOCK>, IDeepCloneable<LCEGMHONOCK>, IBufferMessage
		{
			private static readonly MessageParser<LCEGMHONOCK> MMNJJHHIGGP = new MessageParser<LCEGMHONOCK>(() => new LCEGMHONOCK());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int ANNEFAIDGHG = 1;

			private uint NNMLMDPGMGK;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<LCEGMHONOCK> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => KOBJNAILKJI.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint OKEJKLPHHEM
			{
				get
				{
					return NNMLMDPGMGK;
				}
				set
				{
					NNMLMDPGMGK = value;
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
						OKEJKLPHHEM = NJLELAOLJLP.ReadUInt32();
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (OKEJKLPHHEM != 0)
				{
					num ^= OKEJKLPHHEM.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LCEGMHONOCK()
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
			public LCEGMHONOCK Clone()
			{
				return new LCEGMHONOCK(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LCEGMHONOCK(LCEGMHONOCK FAGMGGJEEDO)
				: this()
			{
				NNMLMDPGMGK = FAGMGGJEEDO.NNMLMDPGMGK;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as LCEGMHONOCK);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(LCEGMHONOCK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.OKEJKLPHHEM != 0)
					{
						OKEJKLPHHEM = FAGMGGJEEDO.OKEJKLPHHEM;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (OKEJKLPHHEM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(OKEJKLPHHEM);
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
				if (OKEJKLPHHEM != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OKEJKLPHHEM);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(LCEGMHONOCK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (OKEJKLPHHEM != FAGMGGJEEDO.OKEJKLPHHEM)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class LDINIPLPFJK : IMessage<LDINIPLPFJK>, IMessage, IEquatable<LDINIPLPFJK>, IDeepCloneable<LDINIPLPFJK>, IBufferMessage
		{
			private static readonly MessageParser<LDINIPLPFJK> MMNJJHHIGGP = new MessageParser<LDINIPLPFJK>(() => new LDINIPLPFJK());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int BLPBFDOMCMP = 1;

			private uint OEAFLAPGOGN;

			public const int PBHEIAHKNJD = 2;

			private static readonly FieldCodec<uint> EAHLFKDCPIH = FieldCodec.ForUInt32(18u);

			private readonly RepeatedField<uint> GNLIAMDGJOG = new RepeatedField<uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<LDINIPLPFJK> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => KOBJNAILKJI.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint NLCNMFGLMJJ
			{
				get
				{
					return OEAFLAPGOGN;
				}
				set
				{
					OEAFLAPGOGN = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> LPKNPCOLKDJ => GNLIAMDGJOG;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(LDINIPLPFJK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (NLCNMFGLMJJ != FAGMGGJEEDO.NLCNMFGLMJJ)
				{
					return false;
				}
				if (!GNLIAMDGJOG.Equals(FAGMGGJEEDO.GNLIAMDGJOG))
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
					case 8u:
						NLCNMFGLMJJ = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
					case 18u:
						GNLIAMDGJOG.AddEntriesFrom(ref NJLELAOLJLP, EAHLFKDCPIH);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(LDINIPLPFJK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.NLCNMFGLMJJ != 0)
					{
						NLCNMFGLMJJ = FAGMGGJEEDO.NLCNMFGLMJJ;
					}
					GNLIAMDGJOG.Add(FAGMGGJEEDO.GNLIAMDGJOG);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as LDINIPLPFJK);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LDINIPLPFJK()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public LDINIPLPFJK(LDINIPLPFJK FAGMGGJEEDO)
				: this()
			{
				OEAFLAPGOGN = FAGMGGJEEDO.OEAFLAPGOGN;
				GNLIAMDGJOG = FAGMGGJEEDO.GNLIAMDGJOG.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (NLCNMFGLMJJ != 0)
				{
					num ^= NLCNMFGLMJJ.GetHashCode();
				}
				num ^= GNLIAMDGJOG.GetHashCode();
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public LDINIPLPFJK Clone()
			{
				return new LDINIPLPFJK(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (NLCNMFGLMJJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(NLCNMFGLMJJ);
				}
				GNLIAMDGJOG.WriteTo(ref PIDKCNDGKEF, EAHLFKDCPIH);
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
				if (NLCNMFGLMJJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NLCNMFGLMJJ);
				}
				num += GNLIAMDGJOG.CalculateSize(EAHLFKDCPIH);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}

		public sealed class JBMICGPFAFL : IMessage<JBMICGPFAFL>, IMessage, IEquatable<JBMICGPFAFL>, IDeepCloneable<JBMICGPFAFL>, IBufferMessage
		{
			private static readonly MessageParser<JBMICGPFAFL> MMNJJHHIGGP = new MessageParser<JBMICGPFAFL>(() => new JBMICGPFAFL());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int BLPBFDOMCMP = 1;

			private uint OEAFLAPGOGN;

			public const int OBKLCNDHEBC = 2;

			private uint AFDAKIJFIGB;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<JBMICGPFAFL> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => KOBJNAILKJI.AJBGJDMNCDO.NestedTypes.get_Item(3);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint NLCNMFGLMJJ
			{
				get
				{
					return OEAFLAPGOGN;
				}
				set
				{
					OEAFLAPGOGN = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint JMMBCAFFMFE
			{
				get
				{
					return AFDAKIJFIGB;
				}
				set
				{
					AFDAKIJFIGB = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JBMICGPFAFL()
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(JBMICGPFAFL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.NLCNMFGLMJJ != 0)
					{
						NLCNMFGLMJJ = FAGMGGJEEDO.NLCNMFGLMJJ;
					}
					if (FAGMGGJEEDO.JMMBCAFFMFE != 0)
					{
						JMMBCAFFMFE = FAGMGGJEEDO.JMMBCAFFMFE;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(JBMICGPFAFL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (NLCNMFGLMJJ != FAGMGGJEEDO.NLCNMFGLMJJ)
				{
					return false;
				}
				if (JMMBCAFFMFE != FAGMGGJEEDO.JMMBCAFFMFE)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JBMICGPFAFL(JBMICGPFAFL FAGMGGJEEDO)
				: this()
			{
				OEAFLAPGOGN = FAGMGGJEEDO.OEAFLAPGOGN;
				AFDAKIJFIGB = FAGMGGJEEDO.AFDAKIJFIGB;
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
						NLCNMFGLMJJ = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						JMMBCAFFMFE = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (NLCNMFGLMJJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(NLCNMFGLMJJ);
				}
				if (JMMBCAFFMFE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(JMMBCAFFMFE);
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
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as JBMICGPFAFL);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (NLCNMFGLMJJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NLCNMFGLMJJ);
				}
				if (JMMBCAFFMFE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(JMMBCAFFMFE);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JBMICGPFAFL Clone()
			{
				return new JBMICGPFAFL(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (NLCNMFGLMJJ != 0)
				{
					num ^= NLCNMFGLMJJ.GetHashCode();
				}
				if (JMMBCAFFMFE != 0)
				{
					num ^= JMMBCAFFMFE.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}
		}

		public sealed class IJFEADLMJOC : IMessage<IJFEADLMJOC>, IMessage, IEquatable<IJFEADLMJOC>, IDeepCloneable<IJFEADLMJOC>, IBufferMessage
		{
			private static readonly MessageParser<IJFEADLMJOC> MMNJJHHIGGP = new MessageParser<IJFEADLMJOC>(() => new IJFEADLMJOC());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int BLPBFDOMCMP = 1;

			private uint OEAFLAPGOGN;

			public const int OBKLCNDHEBC = 2;

			private uint AFDAKIJFIGB;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<IJFEADLMJOC> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => KOBJNAILKJI.AJBGJDMNCDO.NestedTypes.get_Item(4);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint NLCNMFGLMJJ
			{
				get
				{
					return OEAFLAPGOGN;
				}
				set
				{
					OEAFLAPGOGN = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint JMMBCAFFMFE
			{
				get
				{
					return AFDAKIJFIGB;
				}
				set
				{
					AFDAKIJFIGB = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IJFEADLMJOC Clone()
			{
				return new IJFEADLMJOC(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (NLCNMFGLMJJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(NLCNMFGLMJJ);
				}
				if (JMMBCAFFMFE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(JMMBCAFFMFE);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(IJFEADLMJOC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (NLCNMFGLMJJ != FAGMGGJEEDO.NLCNMFGLMJJ)
				{
					return false;
				}
				if (JMMBCAFFMFE != FAGMGGJEEDO.JMMBCAFFMFE)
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
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(IJFEADLMJOC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.NLCNMFGLMJJ != 0)
					{
						NLCNMFGLMJJ = FAGMGGJEEDO.NLCNMFGLMJJ;
					}
					if (FAGMGGJEEDO.JMMBCAFFMFE != 0)
					{
						JMMBCAFFMFE = FAGMGGJEEDO.JMMBCAFFMFE;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as IJFEADLMJOC);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (NLCNMFGLMJJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NLCNMFGLMJJ);
				}
				if (JMMBCAFFMFE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(JMMBCAFFMFE);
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
				if (NLCNMFGLMJJ != 0)
				{
					num ^= NLCNMFGLMJJ.GetHashCode();
				}
				if (JMMBCAFFMFE != 0)
				{
					num ^= JMMBCAFFMFE.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IJFEADLMJOC()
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
			public IJFEADLMJOC(IJFEADLMJOC FAGMGGJEEDO)
				: this()
			{
				OEAFLAPGOGN = FAGMGGJEEDO.OEAFLAPGOGN;
				AFDAKIJFIGB = FAGMGGJEEDO.AFDAKIJFIGB;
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
						NLCNMFGLMJJ = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						JMMBCAFFMFE = NJLELAOLJLP.ReadUInt32();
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
		}

		public sealed class PLKPKLJKEKC : IMessage<PLKPKLJKEKC>, IMessage, IEquatable<PLKPKLJKEKC>, IDeepCloneable<PLKPKLJKEKC>, IBufferMessage
		{
			private static readonly MessageParser<PLKPKLJKEKC> MMNJJHHIGGP = new MessageParser<PLKPKLJKEKC>(() => new PLKPKLJKEKC());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int BLPBFDOMCMP = 1;

			private uint OEAFLAPGOGN;

			public const int EHNAKONEFOC = 2;

			private uint OKPBJOFNPLG;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<PLKPKLJKEKC> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => KOBJNAILKJI.AJBGJDMNCDO.NestedTypes.get_Item(5);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint NLCNMFGLMJJ
			{
				get
				{
					return OEAFLAPGOGN;
				}
				set
				{
					OEAFLAPGOGN = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint OMLLHNECHED
			{
				get
				{
					return OKPBJOFNPLG;
				}
				set
				{
					OKPBJOFNPLG = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public PLKPKLJKEKC(PLKPKLJKEKC FAGMGGJEEDO)
				: this()
			{
				OEAFLAPGOGN = FAGMGGJEEDO.OEAFLAPGOGN;
				OKPBJOFNPLG = FAGMGGJEEDO.OKPBJOFNPLG;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(PLKPKLJKEKC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (NLCNMFGLMJJ != FAGMGGJEEDO.NLCNMFGLMJJ)
				{
					return false;
				}
				if (OMLLHNECHED != FAGMGGJEEDO.OMLLHNECHED)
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (NLCNMFGLMJJ != 0)
				{
					num ^= NLCNMFGLMJJ.GetHashCode();
				}
				if (OMLLHNECHED != 0)
				{
					num ^= OMLLHNECHED.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PLKPKLJKEKC()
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
			public int CalculateSize()
			{
				int num = 0;
				if (NLCNMFGLMJJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NLCNMFGLMJJ);
				}
				if (OMLLHNECHED != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OMLLHNECHED);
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
						NLCNMFGLMJJ = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						OMLLHNECHED = NJLELAOLJLP.ReadUInt32();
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (NLCNMFGLMJJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(NLCNMFGLMJJ);
				}
				if (OMLLHNECHED != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(OMLLHNECHED);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public PLKPKLJKEKC Clone()
			{
				return new PLKPKLJKEKC(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(PLKPKLJKEKC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.NLCNMFGLMJJ != 0)
					{
						NLCNMFGLMJJ = FAGMGGJEEDO.NLCNMFGLMJJ;
					}
					if (FAGMGGJEEDO.OMLLHNECHED != 0)
					{
						OMLLHNECHED = FAGMGGJEEDO.OMLLHNECHED;
					}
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as PLKPKLJKEKC);
			}
		}

		public sealed class NKKAJJMBMNL : IMessage<NKKAJJMBMNL>, IMessage, IEquatable<NKKAJJMBMNL>, IDeepCloneable<NKKAJJMBMNL>, IBufferMessage
		{
			private static readonly MessageParser<NKKAJJMBMNL> MMNJJHHIGGP = new MessageParser<NKKAJJMBMNL>(() => new NKKAJJMBMNL());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int EHNAKONEFOC = 1;

			private uint OKPBJOFNPLG;

			public const int GBDHDCOKKAH = 2;

			private uint HCOJDKJBFPP;

			public const int GIMIGMCKJIG = 3;

			private uint BALMKAOKOCF;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<NKKAJJMBMNL> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => KOBJNAILKJI.AJBGJDMNCDO.NestedTypes.get_Item(6);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint OMLLHNECHED
			{
				get
				{
					return OKPBJOFNPLG;
				}
				set
				{
					OKPBJOFNPLG = value;
				}
			}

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
			public uint CBJOFFMMNJP
			{
				get
				{
					return BALMKAOKOCF;
				}
				set
				{
					BALMKAOKOCF = value;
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
			public NKKAJJMBMNL()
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
			public int CalculateSize()
			{
				int num = 0;
				if (OMLLHNECHED != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OMLLHNECHED);
				}
				if (EGMMPPMFOHG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(EGMMPPMFOHG);
				}
				if (CBJOFFMMNJP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CBJOFFMMNJP);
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
						OMLLHNECHED = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						EGMMPPMFOHG = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						CBJOFFMMNJP = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NKKAJJMBMNL(NKKAJJMBMNL FAGMGGJEEDO)
				: this()
			{
				OKPBJOFNPLG = FAGMGGJEEDO.OKPBJOFNPLG;
				HCOJDKJBFPP = FAGMGGJEEDO.HCOJDKJBFPP;
				BALMKAOKOCF = FAGMGGJEEDO.BALMKAOKOCF;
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as NKKAJJMBMNL);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (OMLLHNECHED != 0)
				{
					num ^= OMLLHNECHED.GetHashCode();
				}
				if (EGMMPPMFOHG != 0)
				{
					num ^= EGMMPPMFOHG.GetHashCode();
				}
				if (CBJOFFMMNJP != 0)
				{
					num ^= CBJOFFMMNJP.GetHashCode();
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
				if (OMLLHNECHED != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(OMLLHNECHED);
				}
				if (EGMMPPMFOHG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(EGMMPPMFOHG);
				}
				if (CBJOFFMMNJP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(CBJOFFMMNJP);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NKKAJJMBMNL Clone()
			{
				return new NKKAJJMBMNL(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(NKKAJJMBMNL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.OMLLHNECHED != 0)
					{
						OMLLHNECHED = FAGMGGJEEDO.OMLLHNECHED;
					}
					if (FAGMGGJEEDO.EGMMPPMFOHG != 0)
					{
						EGMMPPMFOHG = FAGMGGJEEDO.EGMMPPMFOHG;
					}
					if (FAGMGGJEEDO.CBJOFFMMNJP != 0)
					{
						CBJOFFMMNJP = FAGMGGJEEDO.CBJOFFMMNJP;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(NKKAJJMBMNL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (OMLLHNECHED != FAGMGGJEEDO.OMLLHNECHED)
				{
					return false;
				}
				if (EGMMPPMFOHG != FAGMGGJEEDO.EGMMPPMFOHG)
				{
					return false;
				}
				if (CBJOFFMMNJP != FAGMGGJEEDO.CBJOFFMMNJP)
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
		}

		public sealed class KFHIABGOJFF : IMessage<KFHIABGOJFF>, IMessage, IEquatable<KFHIABGOJFF>, IDeepCloneable<KFHIABGOJFF>, IBufferMessage
		{
			private static readonly MessageParser<KFHIABGOJFF> MMNJJHHIGGP = new MessageParser<KFHIABGOJFF>(() => new KFHIABGOJFF());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OBKLCNDHEBC = 1;

			private uint AFDAKIJFIGB;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<KFHIABGOJFF> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => KOBJNAILKJI.AJBGJDMNCDO.NestedTypes.get_Item(7);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint JMMBCAFFMFE
			{
				get
				{
					return AFDAKIJFIGB;
				}
				set
				{
					AFDAKIJFIGB = value;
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
			public int CalculateSize()
			{
				int num = 0;
				if (JMMBCAFFMFE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(JMMBCAFFMFE);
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
					if (num != 8)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						JMMBCAFFMFE = NJLELAOLJLP.ReadUInt32();
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KFHIABGOJFF(KFHIABGOJFF FAGMGGJEEDO)
				: this()
			{
				AFDAKIJFIGB = FAGMGGJEEDO.AFDAKIJFIGB;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (JMMBCAFFMFE != 0)
				{
					num ^= JMMBCAFFMFE.GetHashCode();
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
				return Equals(FAGMGGJEEDO as KFHIABGOJFF);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KFHIABGOJFF()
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
				if (JMMBCAFFMFE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(JMMBCAFFMFE);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(KFHIABGOJFF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (JMMBCAFFMFE != FAGMGGJEEDO.JMMBCAFFMFE)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(KFHIABGOJFF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.JMMBCAFFMFE != 0)
					{
						JMMBCAFFMFE = FAGMGGJEEDO.JMMBCAFFMFE;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KFHIABGOJFF Clone()
			{
				return new KFHIABGOJFF(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}
		}

		public sealed class BJODNCGJCAC : IMessage<BJODNCGJCAC>, IMessage, IEquatable<BJODNCGJCAC>, IDeepCloneable<BJODNCGJCAC>, IBufferMessage
		{
			private static readonly MessageParser<BJODNCGJCAC> MMNJJHHIGGP = new MessageParser<BJODNCGJCAC>(() => new BJODNCGJCAC());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int BLPBFDOMCMP = 1;

			private uint OEAFLAPGOGN;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<BJODNCGJCAC> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => KOBJNAILKJI.AJBGJDMNCDO.NestedTypes.get_Item(8);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint NLCNMFGLMJJ
			{
				get
				{
					return OEAFLAPGOGN;
				}
				set
				{
					OEAFLAPGOGN = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(BJODNCGJCAC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.NLCNMFGLMJJ != 0)
					{
						NLCNMFGLMJJ = FAGMGGJEEDO.NLCNMFGLMJJ;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as BJODNCGJCAC);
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
				if (NLCNMFGLMJJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(NLCNMFGLMJJ);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BJODNCGJCAC(BJODNCGJCAC FAGMGGJEEDO)
				: this()
			{
				OEAFLAPGOGN = FAGMGGJEEDO.OEAFLAPGOGN;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (NLCNMFGLMJJ != 0)
				{
					num ^= NLCNMFGLMJJ.GetHashCode();
				}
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BJODNCGJCAC()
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
					if (num != 8)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						NLCNMFGLMJJ = NJLELAOLJLP.ReadUInt32();
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BJODNCGJCAC Clone()
			{
				return new BJODNCGJCAC(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (NLCNMFGLMJJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NLCNMFGLMJJ);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(BJODNCGJCAC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (NLCNMFGLMJJ != FAGMGGJEEDO.NLCNMFGLMJJ)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class MKGGMKJEFKN : IMessage<MKGGMKJEFKN>, IMessage, IEquatable<MKGGMKJEFKN>, IDeepCloneable<MKGGMKJEFKN>, IBufferMessage
		{
			private static readonly MessageParser<MKGGMKJEFKN> MMNJJHHIGGP = new MessageParser<MKGGMKJEFKN>(() => new MKGGMKJEFKN());

			private UnknownFieldSet KJKHBLOGOJI;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<MKGGMKJEFKN> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => KOBJNAILKJI.AJBGJDMNCDO.NestedTypes.get_Item(9);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(MKGGMKJEFKN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(MKGGMKJEFKN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as MKGGMKJEFKN);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MKGGMKJEFKN()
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MKGGMKJEFKN(MKGGMKJEFKN FAGMGGJEEDO)
				: this()
			{
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MKGGMKJEFKN Clone()
			{
				return new MKGGMKJEFKN(this);
			}
		}

		public sealed class MANIDJFOKEN : IMessage<MANIDJFOKEN>, IMessage, IEquatable<MANIDJFOKEN>, IDeepCloneable<MANIDJFOKEN>, IBufferMessage
		{
			private static readonly MessageParser<MANIDJFOKEN> MMNJJHHIGGP = new MessageParser<MANIDJFOKEN>(() => new MANIDJFOKEN());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int ANNEFAIDGHG = 1;

			private uint NNMLMDPGMGK;

			public const int EOFDLEILCIM = 2;

			private ALHJGPGADJP CLHJJJPFKMC;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<MANIDJFOKEN> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => KOBJNAILKJI.AJBGJDMNCDO.NestedTypes.get_Item(10);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint OKEJKLPHHEM
			{
				get
				{
					return NNMLMDPGMGK;
				}
				set
				{
					NNMLMDPGMGK = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ALHJGPGADJP GPOBKFJFIDK
			{
				get
				{
					return CLHJJJPFKMC;
				}
				set
				{
					CLHJJJPFKMC = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MANIDJFOKEN Clone()
			{
				return new MANIDJFOKEN(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (OKEJKLPHHEM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(OKEJKLPHHEM);
				}
				if (GPOBKFJFIDK != ALHJGPGADJP.None)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteEnum((int)GPOBKFJFIDK);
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
			public MANIDJFOKEN()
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
						OKEJKLPHHEM = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						GPOBKFJFIDK = (ALHJGPGADJP)NJLELAOLJLP.ReadEnum();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as MANIDJFOKEN);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(MANIDJFOKEN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.OKEJKLPHHEM != 0)
					{
						OKEJKLPHHEM = FAGMGGJEEDO.OKEJKLPHHEM;
					}
					if (FAGMGGJEEDO.GPOBKFJFIDK != ALHJGPGADJP.None)
					{
						GPOBKFJFIDK = FAGMGGJEEDO.GPOBKFJFIDK;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MANIDJFOKEN(MANIDJFOKEN FAGMGGJEEDO)
				: this()
			{
				NNMLMDPGMGK = FAGMGGJEEDO.NNMLMDPGMGK;
				CLHJJJPFKMC = FAGMGGJEEDO.CLHJJJPFKMC;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(MANIDJFOKEN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (OKEJKLPHHEM != FAGMGGJEEDO.OKEJKLPHHEM)
				{
					return false;
				}
				if (GPOBKFJFIDK != FAGMGGJEEDO.GPOBKFJFIDK)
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
				if (OKEJKLPHHEM != 0)
				{
					num ^= OKEJKLPHHEM.GetHashCode();
				}
				if (GPOBKFJFIDK != ALHJGPGADJP.None)
				{
					num ^= GPOBKFJFIDK.GetHashCode();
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
				if (OKEJKLPHHEM != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OKEJKLPHHEM);
				}
				if (GPOBKFJFIDK != ALHJGPGADJP.None)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)GPOBKFJFIDK);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}

		public sealed class GBPNHENMFKG : IMessage<GBPNHENMFKG>, IMessage, IEquatable<GBPNHENMFKG>, IDeepCloneable<GBPNHENMFKG>, IBufferMessage
		{
			private static readonly MessageParser<GBPNHENMFKG> MMNJJHHIGGP = new MessageParser<GBPNHENMFKG>(() => new GBPNHENMFKG());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int ANNEFAIDGHG = 1;

			private uint NNMLMDPGMGK;

			public const int EOFDLEILCIM = 2;

			private ALHJGPGADJP CLHJJJPFKMC;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<GBPNHENMFKG> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => KOBJNAILKJI.AJBGJDMNCDO.NestedTypes.get_Item(11);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint OKEJKLPHHEM
			{
				get
				{
					return NNMLMDPGMGK;
				}
				set
				{
					NNMLMDPGMGK = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ALHJGPGADJP GPOBKFJFIDK
			{
				get
				{
					return CLHJJJPFKMC;
				}
				set
				{
					CLHJJJPFKMC = value;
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
						OKEJKLPHHEM = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						GPOBKFJFIDK = (ALHJGPGADJP)NJLELAOLJLP.ReadEnum();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(GBPNHENMFKG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.OKEJKLPHHEM != 0)
					{
						OKEJKLPHHEM = FAGMGGJEEDO.OKEJKLPHHEM;
					}
					if (FAGMGGJEEDO.GPOBKFJFIDK != ALHJGPGADJP.None)
					{
						GPOBKFJFIDK = FAGMGGJEEDO.GPOBKFJFIDK;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GBPNHENMFKG Clone()
			{
				return new GBPNHENMFKG(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as GBPNHENMFKG);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (OKEJKLPHHEM != 0)
				{
					num ^= OKEJKLPHHEM.GetHashCode();
				}
				if (GPOBKFJFIDK != ALHJGPGADJP.None)
				{
					num ^= GPOBKFJFIDK.GetHashCode();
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
			public int CalculateSize()
			{
				int num = 0;
				if (OKEJKLPHHEM != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OKEJKLPHHEM);
				}
				if (GPOBKFJFIDK != ALHJGPGADJP.None)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)GPOBKFJFIDK);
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
			public bool Equals(GBPNHENMFKG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (OKEJKLPHHEM != FAGMGGJEEDO.OKEJKLPHHEM)
				{
					return false;
				}
				if (GPOBKFJFIDK != FAGMGGJEEDO.GPOBKFJFIDK)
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GBPNHENMFKG()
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (OKEJKLPHHEM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(OKEJKLPHHEM);
				}
				if (GPOBKFJFIDK != ALHJGPGADJP.None)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteEnum((int)GPOBKFJFIDK);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GBPNHENMFKG(GBPNHENMFKG FAGMGGJEEDO)
				: this()
			{
				NNMLMDPGMGK = FAGMGGJEEDO.NNMLMDPGMGK;
				CLHJJJPFKMC = FAGMGGJEEDO.CLHJJJPFKMC;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class CDBKIPFLHAH : IMessage<CDBKIPFLHAH>, IMessage, IEquatable<CDBKIPFLHAH>, IDeepCloneable<CDBKIPFLHAH>, IBufferMessage
		{
			private static readonly MessageParser<CDBKIPFLHAH> MMNJJHHIGGP = new MessageParser<CDBKIPFLHAH>(() => new CDBKIPFLHAH());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int BLPBFDOMCMP = 1;

			private uint OEAFLAPGOGN;

			public const int PKNGGEPFDNN = 2;

			private uint LBEDOJFIFAC;

			public const int HBEIBAENBDH = 3;

			private CNNEOBGEOII PCJAACOCFJG;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<CDBKIPFLHAH> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => KOBJNAILKJI.AJBGJDMNCDO.NestedTypes.get_Item(12);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint NLCNMFGLMJJ
			{
				get
				{
					return OEAFLAPGOGN;
				}
				set
				{
					OEAFLAPGOGN = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint NLBDNIPGPJP
			{
				get
				{
					return LBEDOJFIFAC;
				}
				set
				{
					LBEDOJFIFAC = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public CNNEOBGEOII MCJDAHDAOGN
			{
				get
				{
					return PCJAACOCFJG;
				}
				set
				{
					PCJAACOCFJG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (NLCNMFGLMJJ != 0)
				{
					num ^= NLCNMFGLMJJ.GetHashCode();
				}
				if (NLBDNIPGPJP != 0)
				{
					num ^= NLBDNIPGPJP.GetHashCode();
				}
				if (MCJDAHDAOGN != CNNEOBGEOII.None)
				{
					num ^= MCJDAHDAOGN.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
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
						NLCNMFGLMJJ = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						NLBDNIPGPJP = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						MCJDAHDAOGN = (CNNEOBGEOII)NJLELAOLJLP.ReadEnum();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CDBKIPFLHAH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.NLCNMFGLMJJ != 0)
					{
						NLCNMFGLMJJ = FAGMGGJEEDO.NLCNMFGLMJJ;
					}
					if (FAGMGGJEEDO.NLBDNIPGPJP != 0)
					{
						NLBDNIPGPJP = FAGMGGJEEDO.NLBDNIPGPJP;
					}
					if (FAGMGGJEEDO.MCJDAHDAOGN != CNNEOBGEOII.None)
					{
						MCJDAHDAOGN = FAGMGGJEEDO.MCJDAHDAOGN;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CDBKIPFLHAH Clone()
			{
				return new CDBKIPFLHAH(this);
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
			public int CalculateSize()
			{
				int num = 0;
				if (NLCNMFGLMJJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NLCNMFGLMJJ);
				}
				if (NLBDNIPGPJP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NLBDNIPGPJP);
				}
				if (MCJDAHDAOGN != CNNEOBGEOII.None)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)MCJDAHDAOGN);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public CDBKIPFLHAH(CDBKIPFLHAH FAGMGGJEEDO)
				: this()
			{
				OEAFLAPGOGN = FAGMGGJEEDO.OEAFLAPGOGN;
				LBEDOJFIFAC = FAGMGGJEEDO.LBEDOJFIFAC;
				PCJAACOCFJG = FAGMGGJEEDO.PCJAACOCFJG;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as CDBKIPFLHAH);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CDBKIPFLHAH()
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (NLCNMFGLMJJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(NLCNMFGLMJJ);
				}
				if (NLBDNIPGPJP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(NLBDNIPGPJP);
				}
				if (MCJDAHDAOGN != CNNEOBGEOII.None)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteEnum((int)MCJDAHDAOGN);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(CDBKIPFLHAH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (NLCNMFGLMJJ != FAGMGGJEEDO.NLCNMFGLMJJ)
				{
					return false;
				}
				if (NLBDNIPGPJP != FAGMGGJEEDO.NLBDNIPGPJP)
				{
					return false;
				}
				if (MCJDAHDAOGN != FAGMGGJEEDO.MCJDAHDAOGN)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}
		}
	}

	private static readonly MessageParser<KOBJNAILKJI> MMNJJHHIGGP = new MessageParser<KOBJNAILKJI>(() => new KOBJNAILKJI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int EOFHLJLEAKP = 1;

	public const int CMENLAMBOIC = 2;

	public const int FPDNEPNILPL = 3;

	public const int HICGPJGOFNC = 4;

	public const int FFBKGCFFHCB = 5;

	public const int KPBDCCAFBKB = 6;

	public const int CNMPMNIDEPA = 7;

	public const int POOKEMLKFIN = 8;

	public const int GPEIPKMDAPF = 9;

	public const int HGHDIDIFEJP = 10;

	public const int BBAFHDPEHEB = 11;

	public const int HCADKAHBDOG = 12;

	public const int IMMAHKCGFAA = 13;

	private object ADCPJPLDBEE;

	private BDEGDABHMIL FMJKOJJGBMA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KOBJNAILKJI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(11);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CNEHAIIDBEM.NOJELGOCMGO KELKPILANLN
	{
		get
		{
			if (FMJKOJJGBMA != BDEGDABHMIL.SpawnGunGroup)
			{
				return null;
			}
			return (CNEHAIIDBEM.NOJELGOCMGO)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BDEGDABHMIL.SpawnGunGroup : BDEGDABHMIL.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CNEHAIIDBEM.LCEGMHONOCK BJFKCOPLAFM
	{
		get
		{
			if (FMJKOJJGBMA != BDEGDABHMIL.EndPlayerTurn)
			{
				return null;
			}
			return (CNEHAIIDBEM.LCEGMHONOCK)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BDEGDABHMIL.EndPlayerTurn : BDEGDABHMIL.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CNEHAIIDBEM.LDINIPLPFJK MMFNALEAMFB
	{
		get
		{
			if (FMJKOJJGBMA != BDEGDABHMIL.MoveGunGroup)
			{
				return null;
			}
			return (CNEHAIIDBEM.LDINIPLPFJK)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BDEGDABHMIL.MoveGunGroup : BDEGDABHMIL.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CNEHAIIDBEM.JBMICGPFAFL ICGPFBHIBNB
	{
		get
		{
			if (FMJKOJJGBMA != BDEGDABHMIL.FastCombat)
			{
				return null;
			}
			return (CNEHAIIDBEM.JBMICGPFAFL)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BDEGDABHMIL.FastCombat : BDEGDABHMIL.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CNEHAIIDBEM.IJFEADLMJOC OFHDEGPBFBG
	{
		get
		{
			if (FMJKOJJGBMA != BDEGDABHMIL.AbandonCombat)
			{
				return null;
			}
			return (CNEHAIIDBEM.IJFEADLMJOC)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BDEGDABHMIL.AbandonCombat : BDEGDABHMIL.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CNEHAIIDBEM.PLKPKLJKEKC FDJBNFOCFGA
	{
		get
		{
			if (FMJKOJJGBMA != BDEGDABHMIL.Collect)
			{
				return null;
			}
			return (CNEHAIIDBEM.PLKPKLJKEKC)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BDEGDABHMIL.Collect : BDEGDABHMIL.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CNEHAIIDBEM.NKKAJJMBMNL LCDLOFIHCCE
	{
		get
		{
			if (FMJKOJJGBMA != BDEGDABHMIL.SelectEventOption)
			{
				return null;
			}
			return (CNEHAIIDBEM.NKKAJJMBMNL)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BDEGDABHMIL.SelectEventOption : BDEGDABHMIL.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CNEHAIIDBEM.KFHIABGOJFF FJALPLOAEKF
	{
		get
		{
			if (FMJKOJJGBMA != BDEGDABHMIL.PredictEnemyNextPosition)
			{
				return null;
			}
			return (CNEHAIIDBEM.KFHIABGOJFF)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BDEGDABHMIL.PredictEnemyNextPosition : BDEGDABHMIL.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CNEHAIIDBEM.BJODNCGJCAC MOIAANJHBFL
	{
		get
		{
			if (FMJKOJJGBMA != BDEGDABHMIL.ManualSupply)
			{
				return null;
			}
			return (CNEHAIIDBEM.BJODNCGJCAC)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BDEGDABHMIL.ManualSupply : BDEGDABHMIL.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CNEHAIIDBEM.MANIDJFOKEN EGGJPPAFILG
	{
		get
		{
			if (FMJKOJJGBMA != BDEGDABHMIL.TakeBack)
			{
				return null;
			}
			return (CNEHAIIDBEM.MANIDJFOKEN)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BDEGDABHMIL.TakeBack : BDEGDABHMIL.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CNEHAIIDBEM.GBPNHENMFKG AICNEFPEGDD
	{
		get
		{
			if (FMJKOJJGBMA != BDEGDABHMIL.TakeBackPreview)
			{
				return null;
			}
			return (CNEHAIIDBEM.GBPNHENMFKG)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BDEGDABHMIL.TakeBackPreview : BDEGDABHMIL.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CNEHAIIDBEM.MKGGMKJEFKN CDKEMMMPMCH
	{
		get
		{
			if (FMJKOJJGBMA != BDEGDABHMIL.TakeBackList)
			{
				return null;
			}
			return (CNEHAIIDBEM.MKGGMKJEFKN)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BDEGDABHMIL.TakeBackList : BDEGDABHMIL.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CNEHAIIDBEM.CDBKIPFLHAH IKEANPDDJMK
	{
		get
		{
			if (FMJKOJJGBMA != BDEGDABHMIL.TeleportGunGroup)
			{
				return null;
			}
			return (CNEHAIIDBEM.CDBKIPFLHAH)ADCPJPLDBEE;
		}
		set
		{
			ADCPJPLDBEE = value;
			FMJKOJJGBMA = ((value != null) ? BDEGDABHMIL.TeleportGunGroup : BDEGDABHMIL.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BDEGDABHMIL OCBKOKIHDOB => FMJKOJJGBMA;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void IDIJPEEMDAB()
	{
		FMJKOJJGBMA = BDEGDABHMIL.None;
		ADCPJPLDBEE = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (FMJKOJJGBMA == BDEGDABHMIL.SpawnGunGroup)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(KELKPILANLN);
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.EndPlayerTurn)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BJFKCOPLAFM);
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.MoveGunGroup)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MMFNALEAMFB);
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.FastCombat)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(ICGPFBHIBNB);
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.AbandonCombat)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OFHDEGPBFBG);
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.Collect)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FDJBNFOCFGA);
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.SelectEventOption)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(LCDLOFIHCCE);
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.PredictEnemyNextPosition)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FJALPLOAEKF);
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.ManualSupply)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MOIAANJHBFL);
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.TakeBack)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(EGGJPPAFILG);
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.TakeBackPreview)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AICNEFPEGDD);
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.TakeBackList)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(CDKEMMMPMCH);
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.TeleportGunGroup)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(IKEANPDDJMK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KOBJNAILKJI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(KELKPILANLN, FAGMGGJEEDO.KELKPILANLN))
		{
			return false;
		}
		if (!object.Equals(BJFKCOPLAFM, FAGMGGJEEDO.BJFKCOPLAFM))
		{
			return false;
		}
		if (!object.Equals(MMFNALEAMFB, FAGMGGJEEDO.MMFNALEAMFB))
		{
			return false;
		}
		if (!object.Equals(ICGPFBHIBNB, FAGMGGJEEDO.ICGPFBHIBNB))
		{
			return false;
		}
		if (!object.Equals(OFHDEGPBFBG, FAGMGGJEEDO.OFHDEGPBFBG))
		{
			return false;
		}
		if (!object.Equals(FDJBNFOCFGA, FAGMGGJEEDO.FDJBNFOCFGA))
		{
			return false;
		}
		if (!object.Equals(LCDLOFIHCCE, FAGMGGJEEDO.LCDLOFIHCCE))
		{
			return false;
		}
		if (!object.Equals(FJALPLOAEKF, FAGMGGJEEDO.FJALPLOAEKF))
		{
			return false;
		}
		if (!object.Equals(MOIAANJHBFL, FAGMGGJEEDO.MOIAANJHBFL))
		{
			return false;
		}
		if (!object.Equals(EGGJPPAFILG, FAGMGGJEEDO.EGGJPPAFILG))
		{
			return false;
		}
		if (!object.Equals(AICNEFPEGDD, FAGMGGJEEDO.AICNEFPEGDD))
		{
			return false;
		}
		if (!object.Equals(CDKEMMMPMCH, FAGMGGJEEDO.CDKEMMMPMCH))
		{
			return false;
		}
		if (!object.Equals(IKEANPDDJMK, FAGMGGJEEDO.IKEANPDDJMK))
		{
			return false;
		}
		if (OCBKOKIHDOB != FAGMGGJEEDO.OCBKOKIHDOB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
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
				CNEHAIIDBEM.NOJELGOCMGO nOJELGOCMGO = new CNEHAIIDBEM.NOJELGOCMGO();
				if (FMJKOJJGBMA == BDEGDABHMIL.SpawnGunGroup)
				{
					nOJELGOCMGO.MergeFrom(KELKPILANLN);
				}
				NJLELAOLJLP.ReadMessage(nOJELGOCMGO);
				KELKPILANLN = nOJELGOCMGO;
				break;
			}
			case 18u:
			{
				CNEHAIIDBEM.LCEGMHONOCK lCEGMHONOCK = new CNEHAIIDBEM.LCEGMHONOCK();
				if (FMJKOJJGBMA == BDEGDABHMIL.EndPlayerTurn)
				{
					lCEGMHONOCK.MergeFrom(BJFKCOPLAFM);
				}
				NJLELAOLJLP.ReadMessage(lCEGMHONOCK);
				BJFKCOPLAFM = lCEGMHONOCK;
				break;
			}
			case 26u:
			{
				CNEHAIIDBEM.LDINIPLPFJK lDINIPLPFJK = new CNEHAIIDBEM.LDINIPLPFJK();
				if (FMJKOJJGBMA == BDEGDABHMIL.MoveGunGroup)
				{
					lDINIPLPFJK.MergeFrom(MMFNALEAMFB);
				}
				NJLELAOLJLP.ReadMessage(lDINIPLPFJK);
				MMFNALEAMFB = lDINIPLPFJK;
				break;
			}
			case 34u:
			{
				CNEHAIIDBEM.JBMICGPFAFL jBMICGPFAFL = new CNEHAIIDBEM.JBMICGPFAFL();
				if (FMJKOJJGBMA == BDEGDABHMIL.FastCombat)
				{
					jBMICGPFAFL.MergeFrom(ICGPFBHIBNB);
				}
				NJLELAOLJLP.ReadMessage(jBMICGPFAFL);
				ICGPFBHIBNB = jBMICGPFAFL;
				break;
			}
			case 42u:
			{
				CNEHAIIDBEM.IJFEADLMJOC iJFEADLMJOC = new CNEHAIIDBEM.IJFEADLMJOC();
				if (FMJKOJJGBMA == BDEGDABHMIL.AbandonCombat)
				{
					iJFEADLMJOC.MergeFrom(OFHDEGPBFBG);
				}
				NJLELAOLJLP.ReadMessage(iJFEADLMJOC);
				OFHDEGPBFBG = iJFEADLMJOC;
				break;
			}
			case 50u:
			{
				CNEHAIIDBEM.PLKPKLJKEKC pLKPKLJKEKC = new CNEHAIIDBEM.PLKPKLJKEKC();
				if (FMJKOJJGBMA == BDEGDABHMIL.Collect)
				{
					pLKPKLJKEKC.MergeFrom(FDJBNFOCFGA);
				}
				NJLELAOLJLP.ReadMessage(pLKPKLJKEKC);
				FDJBNFOCFGA = pLKPKLJKEKC;
				break;
			}
			case 58u:
			{
				CNEHAIIDBEM.NKKAJJMBMNL nKKAJJMBMNL = new CNEHAIIDBEM.NKKAJJMBMNL();
				if (FMJKOJJGBMA == BDEGDABHMIL.SelectEventOption)
				{
					nKKAJJMBMNL.MergeFrom(LCDLOFIHCCE);
				}
				NJLELAOLJLP.ReadMessage(nKKAJJMBMNL);
				LCDLOFIHCCE = nKKAJJMBMNL;
				break;
			}
			case 66u:
			{
				CNEHAIIDBEM.KFHIABGOJFF kFHIABGOJFF = new CNEHAIIDBEM.KFHIABGOJFF();
				if (FMJKOJJGBMA == BDEGDABHMIL.PredictEnemyNextPosition)
				{
					kFHIABGOJFF.MergeFrom(FJALPLOAEKF);
				}
				NJLELAOLJLP.ReadMessage(kFHIABGOJFF);
				FJALPLOAEKF = kFHIABGOJFF;
				break;
			}
			case 74u:
			{
				CNEHAIIDBEM.BJODNCGJCAC bJODNCGJCAC = new CNEHAIIDBEM.BJODNCGJCAC();
				if (FMJKOJJGBMA == BDEGDABHMIL.ManualSupply)
				{
					bJODNCGJCAC.MergeFrom(MOIAANJHBFL);
				}
				NJLELAOLJLP.ReadMessage(bJODNCGJCAC);
				MOIAANJHBFL = bJODNCGJCAC;
				break;
			}
			case 82u:
			{
				CNEHAIIDBEM.MANIDJFOKEN mANIDJFOKEN = new CNEHAIIDBEM.MANIDJFOKEN();
				if (FMJKOJJGBMA == BDEGDABHMIL.TakeBack)
				{
					mANIDJFOKEN.MergeFrom(EGGJPPAFILG);
				}
				NJLELAOLJLP.ReadMessage(mANIDJFOKEN);
				EGGJPPAFILG = mANIDJFOKEN;
				break;
			}
			case 90u:
			{
				CNEHAIIDBEM.GBPNHENMFKG gBPNHENMFKG = new CNEHAIIDBEM.GBPNHENMFKG();
				if (FMJKOJJGBMA == BDEGDABHMIL.TakeBackPreview)
				{
					gBPNHENMFKG.MergeFrom(AICNEFPEGDD);
				}
				NJLELAOLJLP.ReadMessage(gBPNHENMFKG);
				AICNEFPEGDD = gBPNHENMFKG;
				break;
			}
			case 98u:
			{
				CNEHAIIDBEM.MKGGMKJEFKN mKGGMKJEFKN = new CNEHAIIDBEM.MKGGMKJEFKN();
				if (FMJKOJJGBMA == BDEGDABHMIL.TakeBackList)
				{
					mKGGMKJEFKN.MergeFrom(CDKEMMMPMCH);
				}
				NJLELAOLJLP.ReadMessage(mKGGMKJEFKN);
				CDKEMMMPMCH = mKGGMKJEFKN;
				break;
			}
			case 106u:
			{
				CNEHAIIDBEM.CDBKIPFLHAH cDBKIPFLHAH = new CNEHAIIDBEM.CDBKIPFLHAH();
				if (FMJKOJJGBMA == BDEGDABHMIL.TeleportGunGroup)
				{
					cDBKIPFLHAH.MergeFrom(IKEANPDDJMK);
				}
				NJLELAOLJLP.ReadMessage(cDBKIPFLHAH);
				IKEANPDDJMK = cDBKIPFLHAH;
				break;
			}
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KOBJNAILKJI(KOBJNAILKJI FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case BDEGDABHMIL.SpawnGunGroup:
			KELKPILANLN = FAGMGGJEEDO.KELKPILANLN.Clone();
			break;
		case BDEGDABHMIL.EndPlayerTurn:
			BJFKCOPLAFM = FAGMGGJEEDO.BJFKCOPLAFM.Clone();
			break;
		case BDEGDABHMIL.MoveGunGroup:
			MMFNALEAMFB = FAGMGGJEEDO.MMFNALEAMFB.Clone();
			break;
		case BDEGDABHMIL.FastCombat:
			ICGPFBHIBNB = FAGMGGJEEDO.ICGPFBHIBNB.Clone();
			break;
		case BDEGDABHMIL.AbandonCombat:
			OFHDEGPBFBG = FAGMGGJEEDO.OFHDEGPBFBG.Clone();
			break;
		case BDEGDABHMIL.Collect:
			FDJBNFOCFGA = FAGMGGJEEDO.FDJBNFOCFGA.Clone();
			break;
		case BDEGDABHMIL.SelectEventOption:
			LCDLOFIHCCE = FAGMGGJEEDO.LCDLOFIHCCE.Clone();
			break;
		case BDEGDABHMIL.PredictEnemyNextPosition:
			FJALPLOAEKF = FAGMGGJEEDO.FJALPLOAEKF.Clone();
			break;
		case BDEGDABHMIL.ManualSupply:
			MOIAANJHBFL = FAGMGGJEEDO.MOIAANJHBFL.Clone();
			break;
		case BDEGDABHMIL.TakeBack:
			EGGJPPAFILG = FAGMGGJEEDO.EGGJPPAFILG.Clone();
			break;
		case BDEGDABHMIL.TakeBackPreview:
			AICNEFPEGDD = FAGMGGJEEDO.AICNEFPEGDD.Clone();
			break;
		case BDEGDABHMIL.TakeBackList:
			CDKEMMMPMCH = FAGMGGJEEDO.CDKEMMMPMCH.Clone();
			break;
		case BDEGDABHMIL.TeleportGunGroup:
			IKEANPDDJMK = FAGMGGJEEDO.IKEANPDDJMK.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KOBJNAILKJI Clone()
	{
		return new KOBJNAILKJI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (FMJKOJJGBMA == BDEGDABHMIL.SpawnGunGroup)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(KELKPILANLN);
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.EndPlayerTurn)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(BJFKCOPLAFM);
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.MoveGunGroup)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(MMFNALEAMFB);
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.FastCombat)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(ICGPFBHIBNB);
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.AbandonCombat)
		{
			PIDKCNDGKEF.WriteRawTag(42);
			PIDKCNDGKEF.WriteMessage(OFHDEGPBFBG);
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.Collect)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(FDJBNFOCFGA);
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.SelectEventOption)
		{
			PIDKCNDGKEF.WriteRawTag(58);
			PIDKCNDGKEF.WriteMessage(LCDLOFIHCCE);
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.PredictEnemyNextPosition)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteMessage(FJALPLOAEKF);
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.ManualSupply)
		{
			PIDKCNDGKEF.WriteRawTag(74);
			PIDKCNDGKEF.WriteMessage(MOIAANJHBFL);
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.TakeBack)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(EGGJPPAFILG);
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.TakeBackPreview)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(AICNEFPEGDD);
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.TakeBackList)
		{
			PIDKCNDGKEF.WriteRawTag(98);
			PIDKCNDGKEF.WriteMessage(CDKEMMMPMCH);
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.TeleportGunGroup)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteMessage(IKEANPDDJMK);
		}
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
		if (FMJKOJJGBMA == BDEGDABHMIL.SpawnGunGroup)
		{
			num ^= KELKPILANLN.GetHashCode();
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.EndPlayerTurn)
		{
			num ^= BJFKCOPLAFM.GetHashCode();
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.MoveGunGroup)
		{
			num ^= MMFNALEAMFB.GetHashCode();
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.FastCombat)
		{
			num ^= ICGPFBHIBNB.GetHashCode();
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.AbandonCombat)
		{
			num ^= OFHDEGPBFBG.GetHashCode();
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.Collect)
		{
			num ^= FDJBNFOCFGA.GetHashCode();
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.SelectEventOption)
		{
			num ^= LCDLOFIHCCE.GetHashCode();
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.PredictEnemyNextPosition)
		{
			num ^= FJALPLOAEKF.GetHashCode();
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.ManualSupply)
		{
			num ^= MOIAANJHBFL.GetHashCode();
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.TakeBack)
		{
			num ^= EGGJPPAFILG.GetHashCode();
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.TakeBackPreview)
		{
			num ^= AICNEFPEGDD.GetHashCode();
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.TakeBackList)
		{
			num ^= CDKEMMMPMCH.GetHashCode();
		}
		if (FMJKOJJGBMA == BDEGDABHMIL.TeleportGunGroup)
		{
			num ^= IKEANPDDJMK.GetHashCode();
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KOBJNAILKJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KOBJNAILKJI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		switch (FAGMGGJEEDO.OCBKOKIHDOB)
		{
		case BDEGDABHMIL.SpawnGunGroup:
			if (KELKPILANLN == null)
			{
				KELKPILANLN = new CNEHAIIDBEM.NOJELGOCMGO();
			}
			KELKPILANLN.MergeFrom(FAGMGGJEEDO.KELKPILANLN);
			break;
		case BDEGDABHMIL.EndPlayerTurn:
			if (BJFKCOPLAFM == null)
			{
				BJFKCOPLAFM = new CNEHAIIDBEM.LCEGMHONOCK();
			}
			BJFKCOPLAFM.MergeFrom(FAGMGGJEEDO.BJFKCOPLAFM);
			break;
		case BDEGDABHMIL.MoveGunGroup:
			if (MMFNALEAMFB == null)
			{
				MMFNALEAMFB = new CNEHAIIDBEM.LDINIPLPFJK();
			}
			MMFNALEAMFB.MergeFrom(FAGMGGJEEDO.MMFNALEAMFB);
			break;
		case BDEGDABHMIL.FastCombat:
			if (ICGPFBHIBNB == null)
			{
				ICGPFBHIBNB = new CNEHAIIDBEM.JBMICGPFAFL();
			}
			ICGPFBHIBNB.MergeFrom(FAGMGGJEEDO.ICGPFBHIBNB);
			break;
		case BDEGDABHMIL.AbandonCombat:
			if (OFHDEGPBFBG == null)
			{
				OFHDEGPBFBG = new CNEHAIIDBEM.IJFEADLMJOC();
			}
			OFHDEGPBFBG.MergeFrom(FAGMGGJEEDO.OFHDEGPBFBG);
			break;
		case BDEGDABHMIL.Collect:
			if (FDJBNFOCFGA == null)
			{
				FDJBNFOCFGA = new CNEHAIIDBEM.PLKPKLJKEKC();
			}
			FDJBNFOCFGA.MergeFrom(FAGMGGJEEDO.FDJBNFOCFGA);
			break;
		case BDEGDABHMIL.SelectEventOption:
			if (LCDLOFIHCCE == null)
			{
				LCDLOFIHCCE = new CNEHAIIDBEM.NKKAJJMBMNL();
			}
			LCDLOFIHCCE.MergeFrom(FAGMGGJEEDO.LCDLOFIHCCE);
			break;
		case BDEGDABHMIL.PredictEnemyNextPosition:
			if (FJALPLOAEKF == null)
			{
				FJALPLOAEKF = new CNEHAIIDBEM.KFHIABGOJFF();
			}
			FJALPLOAEKF.MergeFrom(FAGMGGJEEDO.FJALPLOAEKF);
			break;
		case BDEGDABHMIL.ManualSupply:
			if (MOIAANJHBFL == null)
			{
				MOIAANJHBFL = new CNEHAIIDBEM.BJODNCGJCAC();
			}
			MOIAANJHBFL.MergeFrom(FAGMGGJEEDO.MOIAANJHBFL);
			break;
		case BDEGDABHMIL.TakeBack:
			if (EGGJPPAFILG == null)
			{
				EGGJPPAFILG = new CNEHAIIDBEM.MANIDJFOKEN();
			}
			EGGJPPAFILG.MergeFrom(FAGMGGJEEDO.EGGJPPAFILG);
			break;
		case BDEGDABHMIL.TakeBackPreview:
			if (AICNEFPEGDD == null)
			{
				AICNEFPEGDD = new CNEHAIIDBEM.GBPNHENMFKG();
			}
			AICNEFPEGDD.MergeFrom(FAGMGGJEEDO.AICNEFPEGDD);
			break;
		case BDEGDABHMIL.TakeBackList:
			if (CDKEMMMPMCH == null)
			{
				CDKEMMMPMCH = new CNEHAIIDBEM.MKGGMKJEFKN();
			}
			CDKEMMMPMCH.MergeFrom(FAGMGGJEEDO.CDKEMMMPMCH);
			break;
		case BDEGDABHMIL.TeleportGunGroup:
			if (IKEANPDDJMK == null)
			{
				IKEANPDDJMK = new CNEHAIIDBEM.CDBKIPFLHAH();
			}
			IKEANPDDJMK.MergeFrom(FAGMGGJEEDO.IKEANPDDJMK);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KOBJNAILKJI()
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
}
