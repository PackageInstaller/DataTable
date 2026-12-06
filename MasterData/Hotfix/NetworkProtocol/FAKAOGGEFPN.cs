using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FAKAOGGEFPN : IMessage<FAKAOGGEFPN>, IMessage, IEquatable<FAKAOGGEFPN>, IDeepCloneable<FAKAOGGEFPN>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class CGIHJFDIONO
	{
		public sealed class GMOMDMKIGBE : IMessage<GMOMDMKIGBE>, IMessage, IEquatable<GMOMDMKIGBE>, IDeepCloneable<GMOMDMKIGBE>, IBufferMessage
		{
			private static readonly MessageParser<GMOMDMKIGBE> MMNJJHHIGGP = new MessageParser<GMOMDMKIGBE>(() => new GMOMDMKIGBE());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int JMJKDDKHCMD = 1;

			private bool IKJAOIBIMEG;

			public const int PLLCHPNEMBG = 2;

			private long HCGLGGAJMLE;

			public const int MAIBCKJFMMJ = 3;

			private long EBFKAOFMEGP;

			public const int EBBLIJEEIFJ = 4;

			private long IJKMDINCNPC;

			public const int MKFFGPOBIEN = 5;

			private ulong LNEPGNIMODP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<GMOMDMKIGBE> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => FAKAOGGEFPN.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool BPGJCDADCCG
			{
				get
				{
					return IKJAOIBIMEG;
				}
				set
				{
					IKJAOIBIMEG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long GFHAIGNPKOP
			{
				get
				{
					return HCGLGGAJMLE;
				}
				set
				{
					HCGLGGAJMLE = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public long BMMHNGOILAN
			{
				get
				{
					return EBFKAOFMEGP;
				}
				set
				{
					EBFKAOFMEGP = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public long ANDJACMMGPP
			{
				get
				{
					return IJKMDINCNPC;
				}
				set
				{
					IJKMDINCNPC = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ulong INKIPKFGMIG
			{
				get
				{
					return LNEPGNIMODP;
				}
				set
				{
					LNEPGNIMODP = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (BPGJCDADCCG)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteBool(BPGJCDADCCG);
				}
				if (GFHAIGNPKOP != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt64(GFHAIGNPKOP);
				}
				if (BMMHNGOILAN != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteInt64(BMMHNGOILAN);
				}
				if (ANDJACMMGPP != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteInt64(ANDJACMMGPP);
				}
				if (INKIPKFGMIG != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteUInt64(INKIPKFGMIG);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(GMOMDMKIGBE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (BPGJCDADCCG != FAGMGGJEEDO.BPGJCDADCCG)
				{
					return false;
				}
				if (GFHAIGNPKOP != FAGMGGJEEDO.GFHAIGNPKOP)
				{
					return false;
				}
				if (BMMHNGOILAN != FAGMGGJEEDO.BMMHNGOILAN)
				{
					return false;
				}
				if (ANDJACMMGPP != FAGMGGJEEDO.ANDJACMMGPP)
				{
					return false;
				}
				if (INKIPKFGMIG != FAGMGGJEEDO.INKIPKFGMIG)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (BPGJCDADCCG)
				{
					num ^= BPGJCDADCCG.GetHashCode();
				}
				if (GFHAIGNPKOP != 0L)
				{
					num ^= GFHAIGNPKOP.GetHashCode();
				}
				if (BMMHNGOILAN != 0L)
				{
					num ^= BMMHNGOILAN.GetHashCode();
				}
				if (ANDJACMMGPP != 0L)
				{
					num ^= ANDJACMMGPP.GetHashCode();
				}
				if (INKIPKFGMIG != 0L)
				{
					num ^= INKIPKFGMIG.GetHashCode();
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GMOMDMKIGBE()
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
						BPGJCDADCCG = NJLELAOLJLP.ReadBool();
						break;
					case 16u:
						GFHAIGNPKOP = NJLELAOLJLP.ReadInt64();
						break;
					case 24u:
						BMMHNGOILAN = NJLELAOLJLP.ReadInt64();
						break;
					case 32u:
						ANDJACMMGPP = NJLELAOLJLP.ReadInt64();
						break;
					case 40u:
						INKIPKFGMIG = NJLELAOLJLP.ReadUInt64();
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
			public GMOMDMKIGBE(GMOMDMKIGBE FAGMGGJEEDO)
				: this()
			{
				IKJAOIBIMEG = FAGMGGJEEDO.IKJAOIBIMEG;
				HCGLGGAJMLE = FAGMGGJEEDO.HCGLGGAJMLE;
				EBFKAOFMEGP = FAGMGGJEEDO.EBFKAOFMEGP;
				IJKMDINCNPC = FAGMGGJEEDO.IJKMDINCNPC;
				LNEPGNIMODP = FAGMGGJEEDO.LNEPGNIMODP;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as GMOMDMKIGBE);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (BPGJCDADCCG)
				{
					num += 2;
				}
				if (GFHAIGNPKOP != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(GFHAIGNPKOP);
				}
				if (BMMHNGOILAN != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(BMMHNGOILAN);
				}
				if (ANDJACMMGPP != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(ANDJACMMGPP);
				}
				if (INKIPKFGMIG != 0L)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(INKIPKFGMIG);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GMOMDMKIGBE Clone()
			{
				return new GMOMDMKIGBE(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(GMOMDMKIGBE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BPGJCDADCCG)
					{
						BPGJCDADCCG = FAGMGGJEEDO.BPGJCDADCCG;
					}
					if (FAGMGGJEEDO.GFHAIGNPKOP != 0L)
					{
						GFHAIGNPKOP = FAGMGGJEEDO.GFHAIGNPKOP;
					}
					if (FAGMGGJEEDO.BMMHNGOILAN != 0L)
					{
						BMMHNGOILAN = FAGMGGJEEDO.BMMHNGOILAN;
					}
					if (FAGMGGJEEDO.ANDJACMMGPP != 0L)
					{
						ANDJACMMGPP = FAGMGGJEEDO.ANDJACMMGPP;
					}
					if (FAGMGGJEEDO.INKIPKFGMIG != 0L)
					{
						INKIPKFGMIG = FAGMGGJEEDO.INKIPKFGMIG;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}
		}

		public sealed class NNPIDKNCADO : IMessage<NNPIDKNCADO>, IMessage, IEquatable<NNPIDKNCADO>, IDeepCloneable<NNPIDKNCADO>, IBufferMessage
		{
			private static readonly MessageParser<NNPIDKNCADO> MMNJJHHIGGP = new MessageParser<NNPIDKNCADO>(() => new NNPIDKNCADO());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int ODJNHEJDCKI = 1;

			private bool OHHOKIJEJMO;

			public const int ANMHDHEOICH = 2;

			private uint LACDDELCCFI;

			public const int JCDDAOLDEOO = 3;

			private uint HLLEFLKHOFF;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<NNPIDKNCADO> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => FAKAOGGEFPN.AJBGJDMNCDO.NestedTypes.get_Item(2);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool OEEANKAJDLH
			{
				get
				{
					return OHHOKIJEJMO;
				}
				set
				{
					OHHOKIJEJMO = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint PHFCPKNENHD
			{
				get
				{
					return LACDDELCCFI;
				}
				set
				{
					LACDDELCCFI = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint CEMLMEJLBMA
			{
				get
				{
					return HLLEFLKHOFF;
				}
				set
				{
					HLLEFLKHOFF = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NNPIDKNCADO(NNPIDKNCADO FAGMGGJEEDO)
				: this()
			{
				OHHOKIJEJMO = FAGMGGJEEDO.OHHOKIJEJMO;
				LACDDELCCFI = FAGMGGJEEDO.LACDDELCCFI;
				HLLEFLKHOFF = FAGMGGJEEDO.HLLEFLKHOFF;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(NNPIDKNCADO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (OEEANKAJDLH != FAGMGGJEEDO.OEEANKAJDLH)
				{
					return false;
				}
				if (PHFCPKNENHD != FAGMGGJEEDO.PHFCPKNENHD)
				{
					return false;
				}
				if (CEMLMEJLBMA != FAGMGGJEEDO.CEMLMEJLBMA)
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
				if (OEEANKAJDLH)
				{
					num ^= OEEANKAJDLH.GetHashCode();
				}
				if (PHFCPKNENHD != 0)
				{
					num ^= PHFCPKNENHD.GetHashCode();
				}
				if (CEMLMEJLBMA != 0)
				{
					num ^= CEMLMEJLBMA.GetHashCode();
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
				if (OEEANKAJDLH)
				{
					num += 2;
				}
				if (PHFCPKNENHD != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PHFCPKNENHD);
				}
				if (CEMLMEJLBMA != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CEMLMEJLBMA);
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
				return Equals(FAGMGGJEEDO as NNPIDKNCADO);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NNPIDKNCADO Clone()
			{
				return new NNPIDKNCADO(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(NNPIDKNCADO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.OEEANKAJDLH)
					{
						OEEANKAJDLH = FAGMGGJEEDO.OEEANKAJDLH;
					}
					if (FAGMGGJEEDO.PHFCPKNENHD != 0)
					{
						PHFCPKNENHD = FAGMGGJEEDO.PHFCPKNENHD;
					}
					if (FAGMGGJEEDO.CEMLMEJLBMA != 0)
					{
						CEMLMEJLBMA = FAGMGGJEEDO.CEMLMEJLBMA;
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
					case 8u:
						OEEANKAJDLH = NJLELAOLJLP.ReadBool();
						break;
					case 16u:
						PHFCPKNENHD = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						CEMLMEJLBMA = NJLELAOLJLP.ReadUInt32();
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
			public NNPIDKNCADO()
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
				if (OEEANKAJDLH)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteBool(OEEANKAJDLH);
				}
				if (PHFCPKNENHD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(PHFCPKNENHD);
				}
				if (CEMLMEJLBMA != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(CEMLMEJLBMA);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}
		}

		public sealed class BCMCNDKBOEL : IMessage<BCMCNDKBOEL>, IMessage, IEquatable<BCMCNDKBOEL>, IDeepCloneable<BCMCNDKBOEL>, IBufferMessage
		{
			private static readonly MessageParser<BCMCNDKBOEL> MMNJJHHIGGP = new MessageParser<BCMCNDKBOEL>(() => new BCMCNDKBOEL());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int NOMLOFEHAPB = 1;

			private uint FHNHJIAGHHC;

			public const int NBLEOLBNFKJ = 2;

			private uint BALMBFGHHHK;

			public const int MFDLKKFLCIB = 3;

			private static readonly FieldCodec<BHFEGAHLDOK> IPDHKJCIGAM = FieldCodec.ForMessage(26u, BHFEGAHLDOK.IDHIIDONIOL);

			private readonly RepeatedField<BHFEGAHLDOK> EPPOOOPBGLI = new RepeatedField<BHFEGAHLDOK>();

			public const int BKIOHBADPJH = 4;

			private uint HHCEGEODDCL;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<BCMCNDKBOEL> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => FAKAOGGEFPN.AJBGJDMNCDO.NestedTypes.get_Item(3);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint HOHEFNPLCLH
			{
				get
				{
					return FHNHJIAGHHC;
				}
				set
				{
					FHNHJIAGHHC = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint PPELAJBDGDG
			{
				get
				{
					return BALMBFGHHHK;
				}
				set
				{
					BALMBFGHHHK = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<BHFEGAHLDOK> JDHPLLHFJOB => EPPOOOPBGLI;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint ABNCCEFKMDP
			{
				get
				{
					return HHCEGEODDCL;
				}
				set
				{
					HHCEGEODDCL = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (HOHEFNPLCLH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(HOHEFNPLCLH);
				}
				if (PPELAJBDGDG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(PPELAJBDGDG);
				}
				EPPOOOPBGLI.WriteTo(ref PIDKCNDGKEF, IPDHKJCIGAM);
				if (ABNCCEFKMDP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(ABNCCEFKMDP);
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
				if (HOHEFNPLCLH != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(HOHEFNPLCLH);
				}
				if (PPELAJBDGDG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PPELAJBDGDG);
				}
				num += EPPOOOPBGLI.CalculateSize(IPDHKJCIGAM);
				if (ABNCCEFKMDP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(ABNCCEFKMDP);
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
				return Equals(FAGMGGJEEDO as BCMCNDKBOEL);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (HOHEFNPLCLH != 0)
				{
					num ^= HOHEFNPLCLH.GetHashCode();
				}
				if (PPELAJBDGDG != 0)
				{
					num ^= PPELAJBDGDG.GetHashCode();
				}
				num ^= EPPOOOPBGLI.GetHashCode();
				if (ABNCCEFKMDP != 0)
				{
					num ^= ABNCCEFKMDP.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(BCMCNDKBOEL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.HOHEFNPLCLH != 0)
					{
						HOHEFNPLCLH = FAGMGGJEEDO.HOHEFNPLCLH;
					}
					if (FAGMGGJEEDO.PPELAJBDGDG != 0)
					{
						PPELAJBDGDG = FAGMGGJEEDO.PPELAJBDGDG;
					}
					EPPOOOPBGLI.Add(FAGMGGJEEDO.EPPOOOPBGLI);
					if (FAGMGGJEEDO.ABNCCEFKMDP != 0)
					{
						ABNCCEFKMDP = FAGMGGJEEDO.ABNCCEFKMDP;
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
						HOHEFNPLCLH = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						PPELAJBDGDG = NJLELAOLJLP.ReadUInt32();
						break;
					case 26u:
						EPPOOOPBGLI.AddEntriesFrom(ref NJLELAOLJLP, IPDHKJCIGAM);
						break;
					case 32u:
						ABNCCEFKMDP = NJLELAOLJLP.ReadUInt32();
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BCMCNDKBOEL Clone()
			{
				return new BCMCNDKBOEL(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BCMCNDKBOEL()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(BCMCNDKBOEL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (HOHEFNPLCLH != FAGMGGJEEDO.HOHEFNPLCLH)
				{
					return false;
				}
				if (PPELAJBDGDG != FAGMGGJEEDO.PPELAJBDGDG)
				{
					return false;
				}
				if (!EPPOOOPBGLI.Equals(FAGMGGJEEDO.EPPOOOPBGLI))
				{
					return false;
				}
				if (ABNCCEFKMDP != FAGMGGJEEDO.ABNCCEFKMDP)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BCMCNDKBOEL(BCMCNDKBOEL FAGMGGJEEDO)
				: this()
			{
				FHNHJIAGHHC = FAGMGGJEEDO.FHNHJIAGHHC;
				BALMBFGHHHK = FAGMGGJEEDO.BALMBFGHHHK;
				EPPOOOPBGLI = FAGMGGJEEDO.EPPOOOPBGLI.Clone();
				HHCEGEODDCL = FAGMGGJEEDO.HHCEGEODDCL;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}

		public sealed class BHFEGAHLDOK : IMessage<BHFEGAHLDOK>, IMessage, IEquatable<BHFEGAHLDOK>, IDeepCloneable<BHFEGAHLDOK>, IBufferMessage
		{
			private static readonly MessageParser<BHFEGAHLDOK> MMNJJHHIGGP = new MessageParser<BHFEGAHLDOK>(() => new BHFEGAHLDOK());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GPMKOKAJJAF = 1;

			private uint PMGEPHONLGK;

			public const int NBLEOLBNFKJ = 2;

			private uint BALMBFGHHHK;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<BHFEGAHLDOK> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => FAKAOGGEFPN.AJBGJDMNCDO.NestedTypes.get_Item(4);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint HFNNJAGIJCD
			{
				get
				{
					return PMGEPHONLGK;
				}
				set
				{
					PMGEPHONLGK = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint PPELAJBDGDG
			{
				get
				{
					return BALMBFGHHHK;
				}
				set
				{
					BALMBFGHHHK = value;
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
						HFNNJAGIJCD = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						PPELAJBDGDG = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BHFEGAHLDOK Clone()
			{
				return new BHFEGAHLDOK(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (HFNNJAGIJCD != 0)
				{
					num ^= HFNNJAGIJCD.GetHashCode();
				}
				if (PPELAJBDGDG != 0)
				{
					num ^= PPELAJBDGDG.GetHashCode();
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BHFEGAHLDOK(BHFEGAHLDOK FAGMGGJEEDO)
				: this()
			{
				PMGEPHONLGK = FAGMGGJEEDO.PMGEPHONLGK;
				BALMBFGHHHK = FAGMGGJEEDO.BALMBFGHHHK;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (HFNNJAGIJCD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(HFNNJAGIJCD);
				}
				if (PPELAJBDGDG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(PPELAJBDGDG);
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
				return Equals(FAGMGGJEEDO as BHFEGAHLDOK);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public BHFEGAHLDOK()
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
			public bool Equals(BHFEGAHLDOK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (HFNNJAGIJCD != FAGMGGJEEDO.HFNNJAGIJCD)
				{
					return false;
				}
				if (PPELAJBDGDG != FAGMGGJEEDO.PPELAJBDGDG)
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (HFNNJAGIJCD != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(HFNNJAGIJCD);
				}
				if (PPELAJBDGDG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PPELAJBDGDG);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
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
			public void MergeFrom(BHFEGAHLDOK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.HFNNJAGIJCD != 0)
					{
						HFNNJAGIJCD = FAGMGGJEEDO.HFNNJAGIJCD;
					}
					if (FAGMGGJEEDO.PPELAJBDGDG != 0)
					{
						PPELAJBDGDG = FAGMGGJEEDO.PPELAJBDGDG;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}
		}

		public sealed class NBMFGBNKIOB : IMessage<NBMFGBNKIOB>, IMessage, IEquatable<NBMFGBNKIOB>, IDeepCloneable<NBMFGBNKIOB>, IBufferMessage
		{
			private static readonly MessageParser<NBMFGBNKIOB> MMNJJHHIGGP = new MessageParser<NBMFGBNKIOB>(() => new NBMFGBNKIOB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MGFBHAMEFGN = 1;

			private uint JFNCNLLOBAA;

			public const int JCDDAOLDEOO = 2;

			private uint HLLEFLKHOFF;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<NBMFGBNKIOB> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => FAKAOGGEFPN.AJBGJDMNCDO.NestedTypes.get_Item(5);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint LMCKFHOGJDO
			{
				get
				{
					return JFNCNLLOBAA;
				}
				set
				{
					JFNCNLLOBAA = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint CEMLMEJLBMA
			{
				get
				{
					return HLLEFLKHOFF;
				}
				set
				{
					HLLEFLKHOFF = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NBMFGBNKIOB()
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
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public NBMFGBNKIOB Clone()
			{
				return new NBMFGBNKIOB(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(NBMFGBNKIOB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.LMCKFHOGJDO != 0)
					{
						LMCKFHOGJDO = FAGMGGJEEDO.LMCKFHOGJDO;
					}
					if (FAGMGGJEEDO.CEMLMEJLBMA != 0)
					{
						CEMLMEJLBMA = FAGMGGJEEDO.CEMLMEJLBMA;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NBMFGBNKIOB(NBMFGBNKIOB FAGMGGJEEDO)
				: this()
			{
				JFNCNLLOBAA = FAGMGGJEEDO.JFNCNLLOBAA;
				HLLEFLKHOFF = FAGMGGJEEDO.HLLEFLKHOFF;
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
						LMCKFHOGJDO = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						CEMLMEJLBMA = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (LMCKFHOGJDO != 0)
				{
					num ^= LMCKFHOGJDO.GetHashCode();
				}
				if (CEMLMEJLBMA != 0)
				{
					num ^= CEMLMEJLBMA.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(NBMFGBNKIOB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (LMCKFHOGJDO != FAGMGGJEEDO.LMCKFHOGJDO)
				{
					return false;
				}
				if (CEMLMEJLBMA != FAGMGGJEEDO.CEMLMEJLBMA)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (LMCKFHOGJDO != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(LMCKFHOGJDO);
				}
				if (CEMLMEJLBMA != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(CEMLMEJLBMA);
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
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as NBMFGBNKIOB);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (LMCKFHOGJDO != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(LMCKFHOGJDO);
				}
				if (CEMLMEJLBMA != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CEMLMEJLBMA);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}

		public sealed class JGCJKKBPNEB : IMessage<JGCJKKBPNEB>, IMessage, IEquatable<JGCJKKBPNEB>, IDeepCloneable<JGCJKKBPNEB>, IBufferMessage
		{
			private static readonly MessageParser<JGCJKKBPNEB> MMNJJHHIGGP = new MessageParser<JGCJKKBPNEB>(() => new JGCJKKBPNEB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int PGDICCPJIMO = 1;

			private uint LEEGEFDPOFE;

			public const int ANMHDHEOICH = 4;

			private uint LACDDELCCFI;

			public const int CFIKHIBCKCI = 5;

			private uint LOJNGGLGEEC;

			public const int LKBJKNEPEKJ = 6;

			private uint FAGPFKDPJNN;

			public const int KEPCCHMKGBI = 7;

			private uint DENKCINPCBE;

			public const int KLAOKACMMFK = 8;

			private long FCOFHIKBPGD;

			public const int DNCEKDFPNIO = 9;

			private bool DHFCALPCFIO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<JGCJKKBPNEB> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => FAKAOGGEFPN.AJBGJDMNCDO.NestedTypes.get_Item(6);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint KPHCPDGPJBC
			{
				get
				{
					return LEEGEFDPOFE;
				}
				set
				{
					LEEGEFDPOFE = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint PHFCPKNENHD
			{
				get
				{
					return LACDDELCCFI;
				}
				set
				{
					LACDDELCCFI = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint NAEJIDJEDKH
			{
				get
				{
					return LOJNGGLGEEC;
				}
				set
				{
					LOJNGGLGEEC = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint JHKAPJMIBFK
			{
				get
				{
					return FAGPFKDPJNN;
				}
				set
				{
					FAGPFKDPJNN = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint BDCJPCCFAEL
			{
				get
				{
					return DENKCINPCBE;
				}
				set
				{
					DENKCINPCBE = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long LHHNLIMKJJO
			{
				get
				{
					return FCOFHIKBPGD;
				}
				set
				{
					FCOFHIKBPGD = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool KFMAPGBEBPE
			{
				get
				{
					return DHFCALPCFIO;
				}
				set
				{
					DHFCALPCFIO = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JGCJKKBPNEB()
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
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(JGCJKKBPNEB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (KPHCPDGPJBC != FAGMGGJEEDO.KPHCPDGPJBC)
				{
					return false;
				}
				if (PHFCPKNENHD != FAGMGGJEEDO.PHFCPKNENHD)
				{
					return false;
				}
				if (NAEJIDJEDKH != FAGMGGJEEDO.NAEJIDJEDKH)
				{
					return false;
				}
				if (JHKAPJMIBFK != FAGMGGJEEDO.JHKAPJMIBFK)
				{
					return false;
				}
				if (BDCJPCCFAEL != FAGMGGJEEDO.BDCJPCCFAEL)
				{
					return false;
				}
				if (LHHNLIMKJJO != FAGMGGJEEDO.LHHNLIMKJJO)
				{
					return false;
				}
				if (KFMAPGBEBPE != FAGMGGJEEDO.KFMAPGBEBPE)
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
						KPHCPDGPJBC = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						PHFCPKNENHD = NJLELAOLJLP.ReadUInt32();
						break;
					case 40u:
						NAEJIDJEDKH = NJLELAOLJLP.ReadUInt32();
						break;
					case 48u:
						JHKAPJMIBFK = NJLELAOLJLP.ReadUInt32();
						break;
					case 56u:
						BDCJPCCFAEL = NJLELAOLJLP.ReadUInt32();
						break;
					case 64u:
						LHHNLIMKJJO = NJLELAOLJLP.ReadInt64();
						break;
					case 72u:
						KFMAPGBEBPE = NJLELAOLJLP.ReadBool();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JGCJKKBPNEB(JGCJKKBPNEB FAGMGGJEEDO)
				: this()
			{
				LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
				LACDDELCCFI = FAGMGGJEEDO.LACDDELCCFI;
				LOJNGGLGEEC = FAGMGGJEEDO.LOJNGGLGEEC;
				FAGPFKDPJNN = FAGMGGJEEDO.FAGPFKDPJNN;
				DENKCINPCBE = FAGMGGJEEDO.DENKCINPCBE;
				FCOFHIKBPGD = FAGMGGJEEDO.FCOFHIKBPGD;
				DHFCALPCFIO = FAGMGGJEEDO.DHFCALPCFIO;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public JGCJKKBPNEB Clone()
			{
				return new JGCJKKBPNEB(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(JGCJKKBPNEB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.KPHCPDGPJBC != 0)
					{
						KPHCPDGPJBC = FAGMGGJEEDO.KPHCPDGPJBC;
					}
					if (FAGMGGJEEDO.PHFCPKNENHD != 0)
					{
						PHFCPKNENHD = FAGMGGJEEDO.PHFCPKNENHD;
					}
					if (FAGMGGJEEDO.NAEJIDJEDKH != 0)
					{
						NAEJIDJEDKH = FAGMGGJEEDO.NAEJIDJEDKH;
					}
					if (FAGMGGJEEDO.JHKAPJMIBFK != 0)
					{
						JHKAPJMIBFK = FAGMGGJEEDO.JHKAPJMIBFK;
					}
					if (FAGMGGJEEDO.BDCJPCCFAEL != 0)
					{
						BDCJPCCFAEL = FAGMGGJEEDO.BDCJPCCFAEL;
					}
					if (FAGMGGJEEDO.LHHNLIMKJJO != 0L)
					{
						LHHNLIMKJJO = FAGMGGJEEDO.LHHNLIMKJJO;
					}
					if (FAGMGGJEEDO.KFMAPGBEBPE)
					{
						KFMAPGBEBPE = FAGMGGJEEDO.KFMAPGBEBPE;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as JGCJKKBPNEB);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (KPHCPDGPJBC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(KPHCPDGPJBC);
				}
				if (PHFCPKNENHD != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(PHFCPKNENHD);
				}
				if (NAEJIDJEDKH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(40);
					PIDKCNDGKEF.WriteUInt32(NAEJIDJEDKH);
				}
				if (JHKAPJMIBFK != 0)
				{
					PIDKCNDGKEF.WriteRawTag(48);
					PIDKCNDGKEF.WriteUInt32(JHKAPJMIBFK);
				}
				if (BDCJPCCFAEL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(56);
					PIDKCNDGKEF.WriteUInt32(BDCJPCCFAEL);
				}
				if (LHHNLIMKJJO != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(64);
					PIDKCNDGKEF.WriteInt64(LHHNLIMKJJO);
				}
				if (KFMAPGBEBPE)
				{
					PIDKCNDGKEF.WriteRawTag(72);
					PIDKCNDGKEF.WriteBool(KFMAPGBEBPE);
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
			public override int GetHashCode()
			{
				int num = 1;
				if (KPHCPDGPJBC != 0)
				{
					num ^= KPHCPDGPJBC.GetHashCode();
				}
				if (PHFCPKNENHD != 0)
				{
					num ^= PHFCPKNENHD.GetHashCode();
				}
				if (NAEJIDJEDKH != 0)
				{
					num ^= NAEJIDJEDKH.GetHashCode();
				}
				if (JHKAPJMIBFK != 0)
				{
					num ^= JHKAPJMIBFK.GetHashCode();
				}
				if (BDCJPCCFAEL != 0)
				{
					num ^= BDCJPCCFAEL.GetHashCode();
				}
				if (LHHNLIMKJJO != 0L)
				{
					num ^= LHHNLIMKJJO.GetHashCode();
				}
				if (KFMAPGBEBPE)
				{
					num ^= KFMAPGBEBPE.GetHashCode();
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
				if (KPHCPDGPJBC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(KPHCPDGPJBC);
				}
				if (PHFCPKNENHD != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(PHFCPKNENHD);
				}
				if (NAEJIDJEDKH != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NAEJIDJEDKH);
				}
				if (JHKAPJMIBFK != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(JHKAPJMIBFK);
				}
				if (BDCJPCCFAEL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BDCJPCCFAEL);
				}
				if (LHHNLIMKJJO != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(LHHNLIMKJJO);
				}
				if (KFMAPGBEBPE)
				{
					num += 2;
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}
	}

	private static readonly MessageParser<FAKAOGGEFPN> MMNJJHHIGGP = new MessageParser<FAKAOGGEFPN>(() => new FAKAOGGEFPN());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PAIMCPPOHAI = 1;

	private ulong BCMPLBCHPBF;

	public const int GGOECJMOCLC = 2;

	private string BIEBIKNGKIC = "";

	public const int GGKFBHKANLA = 3;

	private uint ANIGEPFCIAD;

	public const int MGOBGABJPAH = 4;

	private uint ECDFHGINCPC;

	public const int MFOCKEJGLFC = 5;

	private CKAPHICAFCE KPEDFJNNPMP;

	public const int PDBJCJIGNLL = 6;

	private uint IOGLJAOFNBN;

	public const int HOKBCGJMFMC = 7;

	private uint FDEDHAHMGNB;

	public const int NFLKMCACCLK = 21;

	private uint FDEFIHDMAPD;

	public const int DAJEEGALDED = 8;

	private string LJMKDNHDDED = "";

	public const int GLDLOIKAKME = 27;

	private int AFDCNNPFHOJ;

	public const int DDDIBKOKHKK = 15;

	private uint CBEDEOEGADN;

	public const int JAJJCINJNCP = 16;

	private uint GJIJIGLLDCD;

	public const int GFPAJCMKPLB = 17;

	private uint KBFLOKFMMLH;

	public const int BMJPLGNGPMN = 18;

	private uint AHIFLEDNPJD;

	public const int NOKGACDCDIC = 19;

	private long PKENAIGFAGH;

	public const int NDAGJNOJBIP = 20;

	private uint KAELIFKAJMK;

	public const int ILDECFKNAHA = 26;

	private static readonly MapField<uint, KDPAGOKLCAH>.Codec DKAGKHJIEOA = new MapField<uint, KDPAGOKLCAH>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, KDPAGOKLCAH.IDHIIDONIOL), 210u);

	private readonly MapField<uint, KDPAGOKLCAH> BNBOELCLBEA = new MapField<uint, KDPAGOKLCAH>();

	public const int PNOFBLHLOIM = 10;

	private CGIHJFDIONO.GMOMDMKIGBE ENGLNJNNAOJ;

	public const int BGIKCIHCOPD = 11;

	private CEAEFDODDFO JFIKOFBIAGO;

	public const int NPLDAGIPMHO = 12;

	private ulong LOGJHFKHMBL;

	public const int JIJDHILBPED = 13;

	private string KACOBEENLJN = "";

	public const int DPHNKNJOLON = 14;

	private long EHIIJHAMPFG;

	public const int HBJDODLMJEP = 31;

	private uint EGEMCDDCDGF;

	public const int NHHMNELOPOO = 32;

	private uint OGHLPADGNJF;

	public const int GEMLPODCGCP = 33;

	private bool ADHHPMAFMHD;

	public const int MPKLIPGPJNL = 34;

	private CGIHJFDIONO.NNPIDKNCADO EOJGJHGJIKL;

	public const int GHONMABMPJO = 45;

	private string PLHCBHLMBGC = "";

	public const int GHIFMDKICNB = 47;

	private uint NEBEOEIEGAI;

	public const int JLBKCOHFEKF = 22;

	private static readonly FieldCodec<uint> EFDNMLHEJHO = FieldCodec.ForUInt32(178u);

	private readonly RepeatedField<uint> ICFOCNCBPBH = new RepeatedField<uint>();

	public const int OCALKPADMGM = 23;

	private static readonly FieldCodec<uint> PHNKFKPCMON = FieldCodec.ForUInt32(186u);

	private readonly RepeatedField<uint> IPHOCPGDOPJ = new RepeatedField<uint>();

	public const int MMEKAKCOGLE = 28;

	private static readonly FieldCodec<GANMEJNIFLK> LKCCPOAKNGK = FieldCodec.ForMessage(226u, GANMEJNIFLK.IDHIIDONIOL);

	private readonly RepeatedField<GANMEJNIFLK> ABNFFFFGIND = new RepeatedField<GANMEJNIFLK>();

	public const int DAFHBEMCFMG = 29;

	private static readonly FieldCodec<JNGHCLDEGDI> EEHNFBMAMPM = FieldCodec.ForMessage(234u, JNGHCLDEGDI.IDHIIDONIOL);

	private readonly RepeatedField<JNGHCLDEGDI> GPDFIMFKKCF = new RepeatedField<JNGHCLDEGDI>();

	public const int CJOJHFPHPHH = 30;

	private static readonly FieldCodec<CGIHJFDIONO.BCMCNDKBOEL> IEMBPFCPDDE = FieldCodec.ForMessage(242u, CGIHJFDIONO.BCMCNDKBOEL.IDHIIDONIOL);

	private readonly RepeatedField<CGIHJFDIONO.BCMCNDKBOEL> MJCLEFJOLEL = new RepeatedField<CGIHJFDIONO.BCMCNDKBOEL>();

	public const int FNODKMEILHA = 35;

	private OMEIPACPCFA NMCEODOLEKK;

	public const int AMHJFFCPNHF = 37;

	private static readonly FieldCodec<bool> LOBDDDLJFAM = FieldCodec.ForBool(298u);

	private readonly RepeatedField<bool> MDHNFICCNFH = new RepeatedField<bool>();

	public const int FGMFOCIJMOH = 38;

	private uint AEFHCHKMDPG;

	public const int CENHIOECADO = 36;

	private LMINNHHJCFP MOPGFKLHCDD;

	public const int LLICLAILAHN = 46;

	private BIFIEAONFAC BCKODGIFJMJ;

	public const int OHJHMBJAFGB = 49;

	private PJPMDHKFKGI FHDGNBIDMDL;

	public const int ONDDPBEGMJG = 39;

	private MOKFJOKFICG AJBLGKOEBBP;

	public const int GOFPMEGJICM = 40;

	private CGIHJFDIONO.NBMFGBNKIOB PNGJBBMNFMM;

	public const int BDKIHMLHKEC = 41;

	private KJAGEFMHOCB PCMGEFGMLKJ;

	public const int EALCJLKPLGP = 42;

	private uint AICCKDLFKCJ;

	public const int AFOGOGFNHIP = 43;

	private uint DBOFIAMBOEK;

	public const int LJIOILGGOFN = 44;

	private CGIHJFDIONO.JGCJKKBPNEB CHMHBPPOKDF;

	public const int EJNPEMGKBIJ = 50;

	private uint CDHCINDKHFE;

	public const int NIJCICBAOEB = 51;

	private bool NJGADHHBJPC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FAKAOGGEFPN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => UserReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong EEKPIJAHOFK
	{
		get
		{
			return BCMPLBCHPBF;
		}
		set
		{
			BCMPLBCHPBF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string MOLMKCBPIAH
	{
		get
		{
			return BIEBIKNGKIC;
		}
		set
		{
			BIEBIKNGKIC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CBLHHMLLKCE
	{
		get
		{
			return ANIGEPFCIAD;
		}
		set
		{
			ANIGEPFCIAD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LDGIGHCJCIM
	{
		get
		{
			return ECDFHGINCPC;
		}
		set
		{
			ECDFHGINCPC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CKAPHICAFCE FNECFFMCLPM
	{
		get
		{
			return KPEDFJNNPMP;
		}
		set
		{
			KPEDFJNNPMP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GIEEFIHLPFK
	{
		get
		{
			return IOGLJAOFNBN;
		}
		set
		{
			IOGLJAOFNBN = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GDCAAELMKBE
	{
		get
		{
			return FDEDHAHMGNB;
		}
		set
		{
			FDEDHAHMGNB = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint KAPPEHLAOFG
	{
		get
		{
			return FDEFIHDMAPD;
		}
		set
		{
			FDEFIHDMAPD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string PNLCKGNMCCD
	{
		get
		{
			return LJMKDNHDDED;
		}
		set
		{
			LJMKDNHDDED = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CBLDDIOLOLI
	{
		get
		{
			return AFDCNNPFHOJ;
		}
		set
		{
			AFDCNNPFHOJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GOLAOIABNFD
	{
		get
		{
			return CBEDEOEGADN;
		}
		set
		{
			CBEDEOEGADN = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint CKENMDODMMH
	{
		get
		{
			return GJIJIGLLDCD;
		}
		set
		{
			GJIJIGLLDCD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GFFKNBBOIJD
	{
		get
		{
			return KBFLOKFMMLH;
		}
		set
		{
			KBFLOKFMMLH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FGJPGIPPLJM
	{
		get
		{
			return AHIFLEDNPJD;
		}
		set
		{
			AHIFLEDNPJD = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public long GOGMHCNMBBP
	{
		get
		{
			return PKENAIGFAGH;
		}
		set
		{
			PKENAIGFAGH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint NGFNEAKACDG
	{
		get
		{
			return KAELIFKAJMK;
		}
		set
		{
			KAELIFKAJMK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, KDPAGOKLCAH> GAOMIEAAKID => BNBOELCLBEA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CGIHJFDIONO.GMOMDMKIGBE OFCHBADIANN
	{
		get
		{
			return ENGLNJNNAOJ;
		}
		set
		{
			ENGLNJNNAOJ = value;
		}
	}

	[DebuggerNonUserCode]
	[Obsolete]
	[GeneratedCode("protoc", null)]
	public CEAEFDODDFO PEBACIPDIIG
	{
		get
		{
			return JFIKOFBIAGO;
		}
		set
		{
			JFIKOFBIAGO = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ulong JKGLMHDDPKA
	{
		get
		{
			return LOGJHFKHMBL;
		}
		set
		{
			LOGJHFKHMBL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public string EIADDNIJOLC
	{
		get
		{
			return KACOBEENLJN;
		}
		set
		{
			KACOBEENLJN = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public long KNECGADMFEM
	{
		get
		{
			return EHIIJHAMPFG;
		}
		set
		{
			EHIIJHAMPFG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CFLCPMOBKKJ
	{
		get
		{
			return EGEMCDDCDGF;
		}
		set
		{
			EGEMCDDCDGF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint LOABHGHJKHG
	{
		get
		{
			return OGHLPADGNJF;
		}
		set
		{
			OGHLPADGNJF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool KKAJFOJECPK
	{
		get
		{
			return ADHHPMAFMHD;
		}
		set
		{
			ADHHPMAFMHD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CGIHJFDIONO.NNPIDKNCADO ACGDJJFPCCH
	{
		get
		{
			return EOJGJHGJIKL;
		}
		set
		{
			EOJGJHGJIKL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public string AEHFGJIIJBL
	{
		get
		{
			return PLHCBHLMBGC;
		}
		set
		{
			PLHCBHLMBGC = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint FHIJJKLFAHG
	{
		get
		{
			return NEBEOEIEGAI;
		}
		set
		{
			NEBEOEIEGAI = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> IJDGGJOLAAM => ICFOCNCBPBH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> AFNFAGEHPKM => IPHOCPGDOPJ;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<GANMEJNIFLK> GIEFPOOBOPL => ABNFFFFGIND;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<JNGHCLDEGDI> EAIDKDPDABO => GPDFIMFKKCF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<CGIHJFDIONO.BCMCNDKBOEL> FHGJBNACENE => MJCLEFJOLEL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OMEIPACPCFA JODEHDHNCBK
	{
		get
		{
			return NMCEODOLEKK;
		}
		set
		{
			NMCEODOLEKK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<bool> IKDGAAMDIDM => MDHNFICCNFH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint PEBHDDLFGAL
	{
		get
		{
			return AEFHCHKMDPG;
		}
		set
		{
			AEFHCHKMDPG = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LMINNHHJCFP ABMPPHLKAPF
	{
		get
		{
			return MOPGFKLHCDD;
		}
		set
		{
			MOPGFKLHCDD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BIFIEAONFAC KMKOGENJMGK
	{
		get
		{
			return BCKODGIFJMJ;
		}
		set
		{
			BCKODGIFJMJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PJPMDHKFKGI NMNAIFAFCNK
	{
		get
		{
			return FHDGNBIDMDL;
		}
		set
		{
			FHDGNBIDMDL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MOKFJOKFICG KMBKBHEANKH
	{
		get
		{
			return AJBLGKOEBBP;
		}
		set
		{
			AJBLGKOEBBP = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CGIHJFDIONO.NBMFGBNKIOB FFHPLHJBIJE
	{
		get
		{
			return PNGJBBMNFMM;
		}
		set
		{
			PNGJBBMNFMM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KJAGEFMHOCB OHBIJGLHDIG
	{
		get
		{
			return PCMGEFGMLKJ;
		}
		set
		{
			PCMGEFGMLKJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LGCGKHFJGIK
	{
		get
		{
			return AICCKDLFKCJ;
		}
		set
		{
			AICCKDLFKCJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	[Obsolete]
	public uint CLANNJBLOCO
	{
		get
		{
			return DBOFIAMBOEK;
		}
		set
		{
			DBOFIAMBOEK = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public CGIHJFDIONO.JGCJKKBPNEB KKNPGKGLPOJ
	{
		get
		{
			return CHMHBPPOKDF;
		}
		set
		{
			CHMHBPPOKDF = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint EKJELDGNEGF
	{
		get
		{
			return CDHCINDKHFE;
		}
		set
		{
			CDHCINDKHFE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool LHLMJBHDLLJ
	{
		get
		{
			return NJGADHHBJPC;
		}
		set
		{
			NJGADHHBJPC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FAKAOGGEFPN Clone()
	{
		return new FAKAOGGEFPN(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FAKAOGGEFPN);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (EEKPIJAHOFK != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(EEKPIJAHOFK);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(MOLMKCBPIAH);
		}
		if (CBLHHMLLKCE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
		}
		if (LDGIGHCJCIM != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LDGIGHCJCIM);
		}
		if (FNECFFMCLPM != CKAPHICAFCE.Male)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)FNECFFMCLPM);
		}
		if (GIEEFIHLPFK != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GIEEFIHLPFK);
		}
		if (GDCAAELMKBE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GDCAAELMKBE);
		}
		if (KAPPEHLAOFG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(KAPPEHLAOFG);
		}
		if (PNLCKGNMCCD.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(PNLCKGNMCCD);
		}
		if (CBLDDIOLOLI != 0)
		{
			num += 2 + CodedOutputStream.ComputeInt32Size(CBLDDIOLOLI);
		}
		if (GOLAOIABNFD != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GOLAOIABNFD);
		}
		if (CKENMDODMMH != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(CKENMDODMMH);
		}
		if (GFFKNBBOIJD != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(GFFKNBBOIJD);
		}
		if (FGJPGIPPLJM != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(FGJPGIPPLJM);
		}
		if (GOGMHCNMBBP != 0L)
		{
			num += 2 + CodedOutputStream.ComputeInt64Size(GOGMHCNMBBP);
		}
		if (NGFNEAKACDG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(NGFNEAKACDG);
		}
		num += BNBOELCLBEA.CalculateSize(DKAGKHJIEOA);
		if (ENGLNJNNAOJ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OFCHBADIANN);
		}
		if (JFIKOFBIAGO != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PEBACIPDIIG);
		}
		if (JKGLMHDDPKA != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(JKGLMHDDPKA);
		}
		if (EIADDNIJOLC.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeStringSize(EIADDNIJOLC);
		}
		if (KNECGADMFEM != 0L)
		{
			num += 1 + CodedOutputStream.ComputeInt64Size(KNECGADMFEM);
		}
		if (CFLCPMOBKKJ != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(CFLCPMOBKKJ);
		}
		if (LOABHGHJKHG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LOABHGHJKHG);
		}
		if (KKAJFOJECPK)
		{
			num += 3;
		}
		if (EOJGJHGJIKL != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(ACGDJJFPCCH);
		}
		if (AEHFGJIIJBL.Length != 0)
		{
			num += 2 + CodedOutputStream.ComputeStringSize(AEHFGJIIJBL);
		}
		if (FHIJJKLFAHG != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(FHIJJKLFAHG);
		}
		num += ICFOCNCBPBH.CalculateSize(EFDNMLHEJHO);
		num += IPHOCPGDOPJ.CalculateSize(PHNKFKPCMON);
		num += ABNFFFFGIND.CalculateSize(LKCCPOAKNGK);
		num += GPDFIMFKKCF.CalculateSize(EEHNFBMAMPM);
		num += MJCLEFJOLEL.CalculateSize(IEMBPFCPDDE);
		if (JODEHDHNCBK != OMEIPACPCFA.None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)JODEHDHNCBK);
		}
		num += MDHNFICCNFH.CalculateSize(LOBDDDLJFAM);
		if (PEBHDDLFGAL != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(PEBHDDLFGAL);
		}
		if (MOPGFKLHCDD != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(ABMPPHLKAPF);
		}
		if (BCKODGIFJMJ != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KMKOGENJMGK);
		}
		if (FHDGNBIDMDL != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(NMNAIFAFCNK);
		}
		if (AJBLGKOEBBP != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KMBKBHEANKH);
		}
		if (PNGJBBMNFMM != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(FFHPLHJBIJE);
		}
		if (OHBIJGLHDIG != KJAGEFMHOCB.None)
		{
			num += 2 + CodedOutputStream.ComputeEnumSize((int)OHBIJGLHDIG);
		}
		if (LGCGKHFJGIK != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(LGCGKHFJGIK);
		}
		if (CLANNJBLOCO != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(CLANNJBLOCO);
		}
		if (CHMHBPPOKDF != null)
		{
			num += 2 + CodedOutputStream.ComputeMessageSize(KKNPGKGLPOJ);
		}
		if (EKJELDGNEGF != 0)
		{
			num += 2 + CodedOutputStream.ComputeUInt32Size(EKJELDGNEGF);
		}
		if (LHLMJBHDLLJ)
		{
			num += 3;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(FAKAOGGEFPN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EEKPIJAHOFK != 0L)
		{
			EEKPIJAHOFK = FAGMGGJEEDO.EEKPIJAHOFK;
		}
		if (FAGMGGJEEDO.MOLMKCBPIAH.Length != 0)
		{
			MOLMKCBPIAH = FAGMGGJEEDO.MOLMKCBPIAH;
		}
		if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
		{
			CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
		}
		if (FAGMGGJEEDO.LDGIGHCJCIM != 0)
		{
			LDGIGHCJCIM = FAGMGGJEEDO.LDGIGHCJCIM;
		}
		if (FAGMGGJEEDO.FNECFFMCLPM != CKAPHICAFCE.Male)
		{
			FNECFFMCLPM = FAGMGGJEEDO.FNECFFMCLPM;
		}
		if (FAGMGGJEEDO.GIEEFIHLPFK != 0)
		{
			GIEEFIHLPFK = FAGMGGJEEDO.GIEEFIHLPFK;
		}
		if (FAGMGGJEEDO.GDCAAELMKBE != 0)
		{
			GDCAAELMKBE = FAGMGGJEEDO.GDCAAELMKBE;
		}
		if (FAGMGGJEEDO.KAPPEHLAOFG != 0)
		{
			KAPPEHLAOFG = FAGMGGJEEDO.KAPPEHLAOFG;
		}
		if (FAGMGGJEEDO.PNLCKGNMCCD.Length != 0)
		{
			PNLCKGNMCCD = FAGMGGJEEDO.PNLCKGNMCCD;
		}
		if (FAGMGGJEEDO.CBLDDIOLOLI != 0)
		{
			CBLDDIOLOLI = FAGMGGJEEDO.CBLDDIOLOLI;
		}
		if (FAGMGGJEEDO.GOLAOIABNFD != 0)
		{
			GOLAOIABNFD = FAGMGGJEEDO.GOLAOIABNFD;
		}
		if (FAGMGGJEEDO.CKENMDODMMH != 0)
		{
			CKENMDODMMH = FAGMGGJEEDO.CKENMDODMMH;
		}
		if (FAGMGGJEEDO.GFFKNBBOIJD != 0)
		{
			GFFKNBBOIJD = FAGMGGJEEDO.GFFKNBBOIJD;
		}
		if (FAGMGGJEEDO.FGJPGIPPLJM != 0)
		{
			FGJPGIPPLJM = FAGMGGJEEDO.FGJPGIPPLJM;
		}
		if (FAGMGGJEEDO.GOGMHCNMBBP != 0L)
		{
			GOGMHCNMBBP = FAGMGGJEEDO.GOGMHCNMBBP;
		}
		if (FAGMGGJEEDO.NGFNEAKACDG != 0)
		{
			NGFNEAKACDG = FAGMGGJEEDO.NGFNEAKACDG;
		}
		BNBOELCLBEA.Add(FAGMGGJEEDO.BNBOELCLBEA);
		if (FAGMGGJEEDO.ENGLNJNNAOJ != null)
		{
			if (ENGLNJNNAOJ == null)
			{
				OFCHBADIANN = new CGIHJFDIONO.GMOMDMKIGBE();
			}
			OFCHBADIANN.MergeFrom(FAGMGGJEEDO.OFCHBADIANN);
		}
		if (FAGMGGJEEDO.JFIKOFBIAGO != null)
		{
			if (JFIKOFBIAGO == null)
			{
				PEBACIPDIIG = new CEAEFDODDFO();
			}
			PEBACIPDIIG.MergeFrom(FAGMGGJEEDO.PEBACIPDIIG);
		}
		if (FAGMGGJEEDO.JKGLMHDDPKA != 0L)
		{
			JKGLMHDDPKA = FAGMGGJEEDO.JKGLMHDDPKA;
		}
		if (FAGMGGJEEDO.EIADDNIJOLC.Length != 0)
		{
			EIADDNIJOLC = FAGMGGJEEDO.EIADDNIJOLC;
		}
		if (FAGMGGJEEDO.KNECGADMFEM != 0L)
		{
			KNECGADMFEM = FAGMGGJEEDO.KNECGADMFEM;
		}
		if (FAGMGGJEEDO.CFLCPMOBKKJ != 0)
		{
			CFLCPMOBKKJ = FAGMGGJEEDO.CFLCPMOBKKJ;
		}
		if (FAGMGGJEEDO.LOABHGHJKHG != 0)
		{
			LOABHGHJKHG = FAGMGGJEEDO.LOABHGHJKHG;
		}
		if (FAGMGGJEEDO.KKAJFOJECPK)
		{
			KKAJFOJECPK = FAGMGGJEEDO.KKAJFOJECPK;
		}
		if (FAGMGGJEEDO.EOJGJHGJIKL != null)
		{
			if (EOJGJHGJIKL == null)
			{
				ACGDJJFPCCH = new CGIHJFDIONO.NNPIDKNCADO();
			}
			ACGDJJFPCCH.MergeFrom(FAGMGGJEEDO.ACGDJJFPCCH);
		}
		if (FAGMGGJEEDO.AEHFGJIIJBL.Length != 0)
		{
			AEHFGJIIJBL = FAGMGGJEEDO.AEHFGJIIJBL;
		}
		if (FAGMGGJEEDO.FHIJJKLFAHG != 0)
		{
			FHIJJKLFAHG = FAGMGGJEEDO.FHIJJKLFAHG;
		}
		ICFOCNCBPBH.Add(FAGMGGJEEDO.ICFOCNCBPBH);
		IPHOCPGDOPJ.Add(FAGMGGJEEDO.IPHOCPGDOPJ);
		ABNFFFFGIND.Add(FAGMGGJEEDO.ABNFFFFGIND);
		GPDFIMFKKCF.Add(FAGMGGJEEDO.GPDFIMFKKCF);
		MJCLEFJOLEL.Add(FAGMGGJEEDO.MJCLEFJOLEL);
		if (FAGMGGJEEDO.JODEHDHNCBK != OMEIPACPCFA.None)
		{
			JODEHDHNCBK = FAGMGGJEEDO.JODEHDHNCBK;
		}
		MDHNFICCNFH.Add(FAGMGGJEEDO.MDHNFICCNFH);
		if (FAGMGGJEEDO.PEBHDDLFGAL != 0)
		{
			PEBHDDLFGAL = FAGMGGJEEDO.PEBHDDLFGAL;
		}
		if (FAGMGGJEEDO.MOPGFKLHCDD != null)
		{
			if (MOPGFKLHCDD == null)
			{
				ABMPPHLKAPF = new LMINNHHJCFP();
			}
			ABMPPHLKAPF.MergeFrom(FAGMGGJEEDO.ABMPPHLKAPF);
		}
		if (FAGMGGJEEDO.BCKODGIFJMJ != null)
		{
			if (BCKODGIFJMJ == null)
			{
				KMKOGENJMGK = new BIFIEAONFAC();
			}
			KMKOGENJMGK.MergeFrom(FAGMGGJEEDO.KMKOGENJMGK);
		}
		if (FAGMGGJEEDO.FHDGNBIDMDL != null)
		{
			if (FHDGNBIDMDL == null)
			{
				NMNAIFAFCNK = new PJPMDHKFKGI();
			}
			NMNAIFAFCNK.MergeFrom(FAGMGGJEEDO.NMNAIFAFCNK);
		}
		if (FAGMGGJEEDO.AJBLGKOEBBP != null)
		{
			if (AJBLGKOEBBP == null)
			{
				KMBKBHEANKH = new MOKFJOKFICG();
			}
			KMBKBHEANKH.MergeFrom(FAGMGGJEEDO.KMBKBHEANKH);
		}
		if (FAGMGGJEEDO.PNGJBBMNFMM != null)
		{
			if (PNGJBBMNFMM == null)
			{
				FFHPLHJBIJE = new CGIHJFDIONO.NBMFGBNKIOB();
			}
			FFHPLHJBIJE.MergeFrom(FAGMGGJEEDO.FFHPLHJBIJE);
		}
		if (FAGMGGJEEDO.OHBIJGLHDIG != KJAGEFMHOCB.None)
		{
			OHBIJGLHDIG = FAGMGGJEEDO.OHBIJGLHDIG;
		}
		if (FAGMGGJEEDO.LGCGKHFJGIK != 0)
		{
			LGCGKHFJGIK = FAGMGGJEEDO.LGCGKHFJGIK;
		}
		if (FAGMGGJEEDO.CLANNJBLOCO != 0)
		{
			CLANNJBLOCO = FAGMGGJEEDO.CLANNJBLOCO;
		}
		if (FAGMGGJEEDO.CHMHBPPOKDF != null)
		{
			if (CHMHBPPOKDF == null)
			{
				KKNPGKGLPOJ = new CGIHJFDIONO.JGCJKKBPNEB();
			}
			KKNPGKGLPOJ.MergeFrom(FAGMGGJEEDO.KKNPGKGLPOJ);
		}
		if (FAGMGGJEEDO.EKJELDGNEGF != 0)
		{
			EKJELDGNEGF = FAGMGGJEEDO.EKJELDGNEGF;
		}
		if (FAGMGGJEEDO.LHLMJBHDLLJ)
		{
			LHLMJBHDLLJ = FAGMGGJEEDO.LHLMJBHDLLJ;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FAKAOGGEFPN()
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
				EEKPIJAHOFK = NJLELAOLJLP.ReadUInt64();
				break;
			case 18u:
				MOLMKCBPIAH = NJLELAOLJLP.ReadString();
				break;
			case 24u:
				CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				LDGIGHCJCIM = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				FNECFFMCLPM = (CKAPHICAFCE)NJLELAOLJLP.ReadEnum();
				break;
			case 48u:
				GIEEFIHLPFK = NJLELAOLJLP.ReadUInt32();
				break;
			case 56u:
				GDCAAELMKBE = NJLELAOLJLP.ReadUInt32();
				break;
			case 66u:
				PNLCKGNMCCD = NJLELAOLJLP.ReadString();
				break;
			case 82u:
				if (ENGLNJNNAOJ == null)
				{
					OFCHBADIANN = new CGIHJFDIONO.GMOMDMKIGBE();
				}
				NJLELAOLJLP.ReadMessage(OFCHBADIANN);
				break;
			case 90u:
				if (JFIKOFBIAGO == null)
				{
					PEBACIPDIIG = new CEAEFDODDFO();
				}
				NJLELAOLJLP.ReadMessage(PEBACIPDIIG);
				break;
			case 96u:
				JKGLMHDDPKA = NJLELAOLJLP.ReadUInt64();
				break;
			case 106u:
				EIADDNIJOLC = NJLELAOLJLP.ReadString();
				break;
			case 112u:
				KNECGADMFEM = NJLELAOLJLP.ReadInt64();
				break;
			case 120u:
				GOLAOIABNFD = NJLELAOLJLP.ReadUInt32();
				break;
			case 128u:
				CKENMDODMMH = NJLELAOLJLP.ReadUInt32();
				break;
			case 136u:
				GFFKNBBOIJD = NJLELAOLJLP.ReadUInt32();
				break;
			case 144u:
				FGJPGIPPLJM = NJLELAOLJLP.ReadUInt32();
				break;
			case 152u:
				GOGMHCNMBBP = NJLELAOLJLP.ReadInt64();
				break;
			case 160u:
				NGFNEAKACDG = NJLELAOLJLP.ReadUInt32();
				break;
			case 168u:
				KAPPEHLAOFG = NJLELAOLJLP.ReadUInt32();
				break;
			case 176u:
			case 178u:
				ICFOCNCBPBH.AddEntriesFrom(ref NJLELAOLJLP, EFDNMLHEJHO);
				break;
			case 184u:
			case 186u:
				IPHOCPGDOPJ.AddEntriesFrom(ref NJLELAOLJLP, PHNKFKPCMON);
				break;
			case 210u:
				BNBOELCLBEA.AddEntriesFrom(ref NJLELAOLJLP, DKAGKHJIEOA);
				break;
			case 216u:
				CBLDDIOLOLI = NJLELAOLJLP.ReadInt32();
				break;
			case 226u:
				ABNFFFFGIND.AddEntriesFrom(ref NJLELAOLJLP, LKCCPOAKNGK);
				break;
			case 234u:
				GPDFIMFKKCF.AddEntriesFrom(ref NJLELAOLJLP, EEHNFBMAMPM);
				break;
			case 242u:
				MJCLEFJOLEL.AddEntriesFrom(ref NJLELAOLJLP, IEMBPFCPDDE);
				break;
			case 248u:
				CFLCPMOBKKJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 256u:
				LOABHGHJKHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 264u:
				KKAJFOJECPK = NJLELAOLJLP.ReadBool();
				break;
			case 274u:
				if (EOJGJHGJIKL == null)
				{
					ACGDJJFPCCH = new CGIHJFDIONO.NNPIDKNCADO();
				}
				NJLELAOLJLP.ReadMessage(ACGDJJFPCCH);
				break;
			case 280u:
				JODEHDHNCBK = (OMEIPACPCFA)NJLELAOLJLP.ReadEnum();
				break;
			case 290u:
				if (MOPGFKLHCDD == null)
				{
					ABMPPHLKAPF = new LMINNHHJCFP();
				}
				NJLELAOLJLP.ReadMessage(ABMPPHLKAPF);
				break;
			case 296u:
			case 298u:
				MDHNFICCNFH.AddEntriesFrom(ref NJLELAOLJLP, LOBDDDLJFAM);
				break;
			case 304u:
				PEBHDDLFGAL = NJLELAOLJLP.ReadUInt32();
				break;
			case 314u:
				if (AJBLGKOEBBP == null)
				{
					KMBKBHEANKH = new MOKFJOKFICG();
				}
				NJLELAOLJLP.ReadMessage(KMBKBHEANKH);
				break;
			case 322u:
				if (PNGJBBMNFMM == null)
				{
					FFHPLHJBIJE = new CGIHJFDIONO.NBMFGBNKIOB();
				}
				NJLELAOLJLP.ReadMessage(FFHPLHJBIJE);
				break;
			case 328u:
				OHBIJGLHDIG = (KJAGEFMHOCB)NJLELAOLJLP.ReadEnum();
				break;
			case 336u:
				LGCGKHFJGIK = NJLELAOLJLP.ReadUInt32();
				break;
			case 344u:
				CLANNJBLOCO = NJLELAOLJLP.ReadUInt32();
				break;
			case 354u:
				if (CHMHBPPOKDF == null)
				{
					KKNPGKGLPOJ = new CGIHJFDIONO.JGCJKKBPNEB();
				}
				NJLELAOLJLP.ReadMessage(KKNPGKGLPOJ);
				break;
			case 362u:
				AEHFGJIIJBL = NJLELAOLJLP.ReadString();
				break;
			case 370u:
				if (BCKODGIFJMJ == null)
				{
					KMKOGENJMGK = new BIFIEAONFAC();
				}
				NJLELAOLJLP.ReadMessage(KMKOGENJMGK);
				break;
			case 376u:
				FHIJJKLFAHG = NJLELAOLJLP.ReadUInt32();
				break;
			case 394u:
				if (FHDGNBIDMDL == null)
				{
					NMNAIFAFCNK = new PJPMDHKFKGI();
				}
				NJLELAOLJLP.ReadMessage(NMNAIFAFCNK);
				break;
			case 400u:
				EKJELDGNEGF = NJLELAOLJLP.ReadUInt32();
				break;
			case 408u:
				LHLMJBHDLLJ = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (EEKPIJAHOFK != 0L)
		{
			num ^= EEKPIJAHOFK.GetHashCode();
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			num ^= MOLMKCBPIAH.GetHashCode();
		}
		if (CBLHHMLLKCE != 0)
		{
			num ^= CBLHHMLLKCE.GetHashCode();
		}
		if (LDGIGHCJCIM != 0)
		{
			num ^= LDGIGHCJCIM.GetHashCode();
		}
		if (FNECFFMCLPM != CKAPHICAFCE.Male)
		{
			num ^= FNECFFMCLPM.GetHashCode();
		}
		if (GIEEFIHLPFK != 0)
		{
			num ^= GIEEFIHLPFK.GetHashCode();
		}
		if (GDCAAELMKBE != 0)
		{
			num ^= GDCAAELMKBE.GetHashCode();
		}
		if (KAPPEHLAOFG != 0)
		{
			num ^= KAPPEHLAOFG.GetHashCode();
		}
		if (PNLCKGNMCCD.Length != 0)
		{
			num ^= PNLCKGNMCCD.GetHashCode();
		}
		if (CBLDDIOLOLI != 0)
		{
			num ^= CBLDDIOLOLI.GetHashCode();
		}
		if (GOLAOIABNFD != 0)
		{
			num ^= GOLAOIABNFD.GetHashCode();
		}
		if (CKENMDODMMH != 0)
		{
			num ^= CKENMDODMMH.GetHashCode();
		}
		if (GFFKNBBOIJD != 0)
		{
			num ^= GFFKNBBOIJD.GetHashCode();
		}
		if (FGJPGIPPLJM != 0)
		{
			num ^= FGJPGIPPLJM.GetHashCode();
		}
		if (GOGMHCNMBBP != 0L)
		{
			num ^= GOGMHCNMBBP.GetHashCode();
		}
		if (NGFNEAKACDG != 0)
		{
			num ^= NGFNEAKACDG.GetHashCode();
		}
		num ^= GAOMIEAAKID.GetHashCode();
		if (ENGLNJNNAOJ != null)
		{
			num ^= OFCHBADIANN.GetHashCode();
		}
		if (JFIKOFBIAGO != null)
		{
			num ^= PEBACIPDIIG.GetHashCode();
		}
		if (JKGLMHDDPKA != 0L)
		{
			num ^= JKGLMHDDPKA.GetHashCode();
		}
		if (EIADDNIJOLC.Length != 0)
		{
			num ^= EIADDNIJOLC.GetHashCode();
		}
		if (KNECGADMFEM != 0L)
		{
			num ^= KNECGADMFEM.GetHashCode();
		}
		if (CFLCPMOBKKJ != 0)
		{
			num ^= CFLCPMOBKKJ.GetHashCode();
		}
		if (LOABHGHJKHG != 0)
		{
			num ^= LOABHGHJKHG.GetHashCode();
		}
		if (KKAJFOJECPK)
		{
			num ^= KKAJFOJECPK.GetHashCode();
		}
		if (EOJGJHGJIKL != null)
		{
			num ^= ACGDJJFPCCH.GetHashCode();
		}
		if (AEHFGJIIJBL.Length != 0)
		{
			num ^= AEHFGJIIJBL.GetHashCode();
		}
		if (FHIJJKLFAHG != 0)
		{
			num ^= FHIJJKLFAHG.GetHashCode();
		}
		num ^= ICFOCNCBPBH.GetHashCode();
		num ^= IPHOCPGDOPJ.GetHashCode();
		num ^= ABNFFFFGIND.GetHashCode();
		num ^= GPDFIMFKKCF.GetHashCode();
		num ^= MJCLEFJOLEL.GetHashCode();
		if (JODEHDHNCBK != OMEIPACPCFA.None)
		{
			num ^= JODEHDHNCBK.GetHashCode();
		}
		num ^= MDHNFICCNFH.GetHashCode();
		if (PEBHDDLFGAL != 0)
		{
			num ^= PEBHDDLFGAL.GetHashCode();
		}
		if (MOPGFKLHCDD != null)
		{
			num ^= ABMPPHLKAPF.GetHashCode();
		}
		if (BCKODGIFJMJ != null)
		{
			num ^= KMKOGENJMGK.GetHashCode();
		}
		if (FHDGNBIDMDL != null)
		{
			num ^= NMNAIFAFCNK.GetHashCode();
		}
		if (AJBLGKOEBBP != null)
		{
			num ^= KMBKBHEANKH.GetHashCode();
		}
		if (PNGJBBMNFMM != null)
		{
			num ^= FFHPLHJBIJE.GetHashCode();
		}
		if (OHBIJGLHDIG != KJAGEFMHOCB.None)
		{
			num ^= OHBIJGLHDIG.GetHashCode();
		}
		if (LGCGKHFJGIK != 0)
		{
			num ^= LGCGKHFJGIK.GetHashCode();
		}
		if (CLANNJBLOCO != 0)
		{
			num ^= CLANNJBLOCO.GetHashCode();
		}
		if (CHMHBPPOKDF != null)
		{
			num ^= KKNPGKGLPOJ.GetHashCode();
		}
		if (EKJELDGNEGF != 0)
		{
			num ^= EKJELDGNEGF.GetHashCode();
		}
		if (LHLMJBHDLLJ)
		{
			num ^= LHLMJBHDLLJ.GetHashCode();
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
		if (EEKPIJAHOFK != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(EEKPIJAHOFK);
		}
		if (MOLMKCBPIAH.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteString(MOLMKCBPIAH);
		}
		if (CBLHHMLLKCE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
		}
		if (LDGIGHCJCIM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LDGIGHCJCIM);
		}
		if (FNECFFMCLPM != CKAPHICAFCE.Male)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteEnum((int)FNECFFMCLPM);
		}
		if (GIEEFIHLPFK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(GIEEFIHLPFK);
		}
		if (GDCAAELMKBE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(56);
			PIDKCNDGKEF.WriteUInt32(GDCAAELMKBE);
		}
		if (PNLCKGNMCCD.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(66);
			PIDKCNDGKEF.WriteString(PNLCKGNMCCD);
		}
		if (ENGLNJNNAOJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(OFCHBADIANN);
		}
		if (JFIKOFBIAGO != null)
		{
			PIDKCNDGKEF.WriteRawTag(90);
			PIDKCNDGKEF.WriteMessage(PEBACIPDIIG);
		}
		if (JKGLMHDDPKA != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(96);
			PIDKCNDGKEF.WriteUInt64(JKGLMHDDPKA);
		}
		if (EIADDNIJOLC.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(106);
			PIDKCNDGKEF.WriteString(EIADDNIJOLC);
		}
		if (KNECGADMFEM != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(112);
			PIDKCNDGKEF.WriteInt64(KNECGADMFEM);
		}
		if (GOLAOIABNFD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(120);
			PIDKCNDGKEF.WriteUInt32(GOLAOIABNFD);
		}
		if (CKENMDODMMH != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 1);
			PIDKCNDGKEF.WriteUInt32(CKENMDODMMH);
		}
		if (GFFKNBBOIJD != 0)
		{
			PIDKCNDGKEF.WriteRawTag(136, 1);
			PIDKCNDGKEF.WriteUInt32(GFFKNBBOIJD);
		}
		if (FGJPGIPPLJM != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 1);
			PIDKCNDGKEF.WriteUInt32(FGJPGIPPLJM);
		}
		if (GOGMHCNMBBP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(152, 1);
			PIDKCNDGKEF.WriteInt64(GOGMHCNMBBP);
		}
		if (NGFNEAKACDG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(160, 1);
			PIDKCNDGKEF.WriteUInt32(NGFNEAKACDG);
		}
		if (KAPPEHLAOFG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(168, 1);
			PIDKCNDGKEF.WriteUInt32(KAPPEHLAOFG);
		}
		ICFOCNCBPBH.WriteTo(ref PIDKCNDGKEF, EFDNMLHEJHO);
		IPHOCPGDOPJ.WriteTo(ref PIDKCNDGKEF, PHNKFKPCMON);
		BNBOELCLBEA.WriteTo(ref PIDKCNDGKEF, DKAGKHJIEOA);
		if (CBLDDIOLOLI != 0)
		{
			PIDKCNDGKEF.WriteRawTag(216, 1);
			PIDKCNDGKEF.WriteInt32(CBLDDIOLOLI);
		}
		ABNFFFFGIND.WriteTo(ref PIDKCNDGKEF, LKCCPOAKNGK);
		GPDFIMFKKCF.WriteTo(ref PIDKCNDGKEF, EEHNFBMAMPM);
		MJCLEFJOLEL.WriteTo(ref PIDKCNDGKEF, IEMBPFCPDDE);
		if (CFLCPMOBKKJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(248, 1);
			PIDKCNDGKEF.WriteUInt32(CFLCPMOBKKJ);
		}
		if (LOABHGHJKHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(128, 2);
			PIDKCNDGKEF.WriteUInt32(LOABHGHJKHG);
		}
		if (KKAJFOJECPK)
		{
			PIDKCNDGKEF.WriteRawTag(136, 2);
			PIDKCNDGKEF.WriteBool(KKAJFOJECPK);
		}
		if (EOJGJHGJIKL != null)
		{
			PIDKCNDGKEF.WriteRawTag(146, 2);
			PIDKCNDGKEF.WriteMessage(ACGDJJFPCCH);
		}
		if (JODEHDHNCBK != OMEIPACPCFA.None)
		{
			PIDKCNDGKEF.WriteRawTag(152, 2);
			PIDKCNDGKEF.WriteEnum((int)JODEHDHNCBK);
		}
		if (MOPGFKLHCDD != null)
		{
			PIDKCNDGKEF.WriteRawTag(162, 2);
			PIDKCNDGKEF.WriteMessage(ABMPPHLKAPF);
		}
		MDHNFICCNFH.WriteTo(ref PIDKCNDGKEF, LOBDDDLJFAM);
		if (PEBHDDLFGAL != 0)
		{
			PIDKCNDGKEF.WriteRawTag(176, 2);
			PIDKCNDGKEF.WriteUInt32(PEBHDDLFGAL);
		}
		if (AJBLGKOEBBP != null)
		{
			PIDKCNDGKEF.WriteRawTag(186, 2);
			PIDKCNDGKEF.WriteMessage(KMBKBHEANKH);
		}
		if (PNGJBBMNFMM != null)
		{
			PIDKCNDGKEF.WriteRawTag(194, 2);
			PIDKCNDGKEF.WriteMessage(FFHPLHJBIJE);
		}
		if (OHBIJGLHDIG != KJAGEFMHOCB.None)
		{
			PIDKCNDGKEF.WriteRawTag(200, 2);
			PIDKCNDGKEF.WriteEnum((int)OHBIJGLHDIG);
		}
		if (LGCGKHFJGIK != 0)
		{
			PIDKCNDGKEF.WriteRawTag(208, 2);
			PIDKCNDGKEF.WriteUInt32(LGCGKHFJGIK);
		}
		if (CLANNJBLOCO != 0)
		{
			PIDKCNDGKEF.WriteRawTag(216, 2);
			PIDKCNDGKEF.WriteUInt32(CLANNJBLOCO);
		}
		if (CHMHBPPOKDF != null)
		{
			PIDKCNDGKEF.WriteRawTag(226, 2);
			PIDKCNDGKEF.WriteMessage(KKNPGKGLPOJ);
		}
		if (AEHFGJIIJBL.Length != 0)
		{
			PIDKCNDGKEF.WriteRawTag(234, 2);
			PIDKCNDGKEF.WriteString(AEHFGJIIJBL);
		}
		if (BCKODGIFJMJ != null)
		{
			PIDKCNDGKEF.WriteRawTag(242, 2);
			PIDKCNDGKEF.WriteMessage(KMKOGENJMGK);
		}
		if (FHIJJKLFAHG != 0)
		{
			PIDKCNDGKEF.WriteRawTag(248, 2);
			PIDKCNDGKEF.WriteUInt32(FHIJJKLFAHG);
		}
		if (FHDGNBIDMDL != null)
		{
			PIDKCNDGKEF.WriteRawTag(138, 3);
			PIDKCNDGKEF.WriteMessage(NMNAIFAFCNK);
		}
		if (EKJELDGNEGF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(144, 3);
			PIDKCNDGKEF.WriteUInt32(EKJELDGNEGF);
		}
		if (LHLMJBHDLLJ)
		{
			PIDKCNDGKEF.WriteRawTag(152, 3);
			PIDKCNDGKEF.WriteBool(LHLMJBHDLLJ);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public FAKAOGGEFPN(FAKAOGGEFPN FAGMGGJEEDO)
		: this()
	{
		BCMPLBCHPBF = FAGMGGJEEDO.BCMPLBCHPBF;
		BIEBIKNGKIC = FAGMGGJEEDO.BIEBIKNGKIC;
		ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
		ECDFHGINCPC = FAGMGGJEEDO.ECDFHGINCPC;
		KPEDFJNNPMP = FAGMGGJEEDO.KPEDFJNNPMP;
		IOGLJAOFNBN = FAGMGGJEEDO.IOGLJAOFNBN;
		FDEDHAHMGNB = FAGMGGJEEDO.FDEDHAHMGNB;
		FDEFIHDMAPD = FAGMGGJEEDO.FDEFIHDMAPD;
		LJMKDNHDDED = FAGMGGJEEDO.LJMKDNHDDED;
		AFDCNNPFHOJ = FAGMGGJEEDO.AFDCNNPFHOJ;
		CBEDEOEGADN = FAGMGGJEEDO.CBEDEOEGADN;
		GJIJIGLLDCD = FAGMGGJEEDO.GJIJIGLLDCD;
		KBFLOKFMMLH = FAGMGGJEEDO.KBFLOKFMMLH;
		AHIFLEDNPJD = FAGMGGJEEDO.AHIFLEDNPJD;
		PKENAIGFAGH = FAGMGGJEEDO.PKENAIGFAGH;
		KAELIFKAJMK = FAGMGGJEEDO.KAELIFKAJMK;
		BNBOELCLBEA = FAGMGGJEEDO.BNBOELCLBEA.Clone();
		ENGLNJNNAOJ = ((FAGMGGJEEDO.ENGLNJNNAOJ != null) ? FAGMGGJEEDO.ENGLNJNNAOJ.Clone() : null);
		JFIKOFBIAGO = ((FAGMGGJEEDO.JFIKOFBIAGO != null) ? FAGMGGJEEDO.JFIKOFBIAGO.Clone() : null);
		LOGJHFKHMBL = FAGMGGJEEDO.LOGJHFKHMBL;
		KACOBEENLJN = FAGMGGJEEDO.KACOBEENLJN;
		EHIIJHAMPFG = FAGMGGJEEDO.EHIIJHAMPFG;
		EGEMCDDCDGF = FAGMGGJEEDO.EGEMCDDCDGF;
		OGHLPADGNJF = FAGMGGJEEDO.OGHLPADGNJF;
		ADHHPMAFMHD = FAGMGGJEEDO.ADHHPMAFMHD;
		EOJGJHGJIKL = ((FAGMGGJEEDO.EOJGJHGJIKL != null) ? FAGMGGJEEDO.EOJGJHGJIKL.Clone() : null);
		PLHCBHLMBGC = FAGMGGJEEDO.PLHCBHLMBGC;
		NEBEOEIEGAI = FAGMGGJEEDO.NEBEOEIEGAI;
		ICFOCNCBPBH = FAGMGGJEEDO.ICFOCNCBPBH.Clone();
		IPHOCPGDOPJ = FAGMGGJEEDO.IPHOCPGDOPJ.Clone();
		ABNFFFFGIND = FAGMGGJEEDO.ABNFFFFGIND.Clone();
		GPDFIMFKKCF = FAGMGGJEEDO.GPDFIMFKKCF.Clone();
		MJCLEFJOLEL = FAGMGGJEEDO.MJCLEFJOLEL.Clone();
		NMCEODOLEKK = FAGMGGJEEDO.NMCEODOLEKK;
		MDHNFICCNFH = FAGMGGJEEDO.MDHNFICCNFH.Clone();
		AEFHCHKMDPG = FAGMGGJEEDO.AEFHCHKMDPG;
		MOPGFKLHCDD = ((FAGMGGJEEDO.MOPGFKLHCDD != null) ? FAGMGGJEEDO.MOPGFKLHCDD.Clone() : null);
		BCKODGIFJMJ = ((FAGMGGJEEDO.BCKODGIFJMJ != null) ? FAGMGGJEEDO.BCKODGIFJMJ.Clone() : null);
		FHDGNBIDMDL = ((FAGMGGJEEDO.FHDGNBIDMDL != null) ? FAGMGGJEEDO.FHDGNBIDMDL.Clone() : null);
		AJBLGKOEBBP = ((FAGMGGJEEDO.AJBLGKOEBBP != null) ? FAGMGGJEEDO.AJBLGKOEBBP.Clone() : null);
		PNGJBBMNFMM = ((FAGMGGJEEDO.PNGJBBMNFMM != null) ? FAGMGGJEEDO.PNGJBBMNFMM.Clone() : null);
		PCMGEFGMLKJ = FAGMGGJEEDO.PCMGEFGMLKJ;
		AICCKDLFKCJ = FAGMGGJEEDO.AICCKDLFKCJ;
		DBOFIAMBOEK = FAGMGGJEEDO.DBOFIAMBOEK;
		CHMHBPPOKDF = ((FAGMGGJEEDO.CHMHBPPOKDF != null) ? FAGMGGJEEDO.CHMHBPPOKDF.Clone() : null);
		CDHCINDKHFE = FAGMGGJEEDO.CDHCINDKHFE;
		NJGADHHBJPC = FAGMGGJEEDO.NJGADHHBJPC;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FAKAOGGEFPN FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (EEKPIJAHOFK != FAGMGGJEEDO.EEKPIJAHOFK)
		{
			return false;
		}
		if (MOLMKCBPIAH != FAGMGGJEEDO.MOLMKCBPIAH)
		{
			return false;
		}
		if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
		{
			return false;
		}
		if (LDGIGHCJCIM != FAGMGGJEEDO.LDGIGHCJCIM)
		{
			return false;
		}
		if (FNECFFMCLPM != FAGMGGJEEDO.FNECFFMCLPM)
		{
			return false;
		}
		if (GIEEFIHLPFK != FAGMGGJEEDO.GIEEFIHLPFK)
		{
			return false;
		}
		if (GDCAAELMKBE != FAGMGGJEEDO.GDCAAELMKBE)
		{
			return false;
		}
		if (KAPPEHLAOFG != FAGMGGJEEDO.KAPPEHLAOFG)
		{
			return false;
		}
		if (PNLCKGNMCCD != FAGMGGJEEDO.PNLCKGNMCCD)
		{
			return false;
		}
		if (CBLDDIOLOLI != FAGMGGJEEDO.CBLDDIOLOLI)
		{
			return false;
		}
		if (GOLAOIABNFD != FAGMGGJEEDO.GOLAOIABNFD)
		{
			return false;
		}
		if (CKENMDODMMH != FAGMGGJEEDO.CKENMDODMMH)
		{
			return false;
		}
		if (GFFKNBBOIJD != FAGMGGJEEDO.GFFKNBBOIJD)
		{
			return false;
		}
		if (FGJPGIPPLJM != FAGMGGJEEDO.FGJPGIPPLJM)
		{
			return false;
		}
		if (GOGMHCNMBBP != FAGMGGJEEDO.GOGMHCNMBBP)
		{
			return false;
		}
		if (NGFNEAKACDG != FAGMGGJEEDO.NGFNEAKACDG)
		{
			return false;
		}
		if (!GAOMIEAAKID.Equals(FAGMGGJEEDO.GAOMIEAAKID))
		{
			return false;
		}
		if (!object.Equals(OFCHBADIANN, FAGMGGJEEDO.OFCHBADIANN))
		{
			return false;
		}
		if (!object.Equals(PEBACIPDIIG, FAGMGGJEEDO.PEBACIPDIIG))
		{
			return false;
		}
		if (JKGLMHDDPKA != FAGMGGJEEDO.JKGLMHDDPKA)
		{
			return false;
		}
		if (EIADDNIJOLC != FAGMGGJEEDO.EIADDNIJOLC)
		{
			return false;
		}
		if (KNECGADMFEM != FAGMGGJEEDO.KNECGADMFEM)
		{
			return false;
		}
		if (CFLCPMOBKKJ != FAGMGGJEEDO.CFLCPMOBKKJ)
		{
			return false;
		}
		if (LOABHGHJKHG != FAGMGGJEEDO.LOABHGHJKHG)
		{
			return false;
		}
		if (KKAJFOJECPK != FAGMGGJEEDO.KKAJFOJECPK)
		{
			return false;
		}
		if (!object.Equals(ACGDJJFPCCH, FAGMGGJEEDO.ACGDJJFPCCH))
		{
			return false;
		}
		if (AEHFGJIIJBL != FAGMGGJEEDO.AEHFGJIIJBL)
		{
			return false;
		}
		if (FHIJJKLFAHG != FAGMGGJEEDO.FHIJJKLFAHG)
		{
			return false;
		}
		if (!ICFOCNCBPBH.Equals(FAGMGGJEEDO.ICFOCNCBPBH))
		{
			return false;
		}
		if (!IPHOCPGDOPJ.Equals(FAGMGGJEEDO.IPHOCPGDOPJ))
		{
			return false;
		}
		if (!ABNFFFFGIND.Equals(FAGMGGJEEDO.ABNFFFFGIND))
		{
			return false;
		}
		if (!GPDFIMFKKCF.Equals(FAGMGGJEEDO.GPDFIMFKKCF))
		{
			return false;
		}
		if (!MJCLEFJOLEL.Equals(FAGMGGJEEDO.MJCLEFJOLEL))
		{
			return false;
		}
		if (JODEHDHNCBK != FAGMGGJEEDO.JODEHDHNCBK)
		{
			return false;
		}
		if (!MDHNFICCNFH.Equals(FAGMGGJEEDO.MDHNFICCNFH))
		{
			return false;
		}
		if (PEBHDDLFGAL != FAGMGGJEEDO.PEBHDDLFGAL)
		{
			return false;
		}
		if (!object.Equals(ABMPPHLKAPF, FAGMGGJEEDO.ABMPPHLKAPF))
		{
			return false;
		}
		if (!object.Equals(KMKOGENJMGK, FAGMGGJEEDO.KMKOGENJMGK))
		{
			return false;
		}
		if (!object.Equals(NMNAIFAFCNK, FAGMGGJEEDO.NMNAIFAFCNK))
		{
			return false;
		}
		if (!object.Equals(KMBKBHEANKH, FAGMGGJEEDO.KMBKBHEANKH))
		{
			return false;
		}
		if (!object.Equals(FFHPLHJBIJE, FAGMGGJEEDO.FFHPLHJBIJE))
		{
			return false;
		}
		if (OHBIJGLHDIG != FAGMGGJEEDO.OHBIJGLHDIG)
		{
			return false;
		}
		if (LGCGKHFJGIK != FAGMGGJEEDO.LGCGKHFJGIK)
		{
			return false;
		}
		if (CLANNJBLOCO != FAGMGGJEEDO.CLANNJBLOCO)
		{
			return false;
		}
		if (!object.Equals(KKNPGKGLPOJ, FAGMGGJEEDO.KKNPGKGLPOJ))
		{
			return false;
		}
		if (EKJELDGNEGF != FAGMGGJEEDO.EKJELDGNEGF)
		{
			return false;
		}
		if (LHLMJBHDLLJ != FAGMGGJEEDO.LHLMJBHDLLJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
