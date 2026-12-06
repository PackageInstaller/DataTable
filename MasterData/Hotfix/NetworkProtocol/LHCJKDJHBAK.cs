using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LHCJKDJHBAK : IMessage<LHCJKDJHBAK>, IMessage, IEquatable<LHCJKDJHBAK>, IDeepCloneable<LHCJKDJHBAK>, IBufferMessage
{
	public enum ENPPAJBOEFI
	{
		None = 0,
		Store = 4
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class OHJFOBBOGBH
	{
		public sealed class KGMNGDJAGJL : IMessage<KGMNGDJAGJL>, IMessage, IEquatable<KGMNGDJAGJL>, IDeepCloneable<KGMNGDJAGJL>, IBufferMessage
		{
			private static readonly MessageParser<KGMNGDJAGJL> MMNJJHHIGGP = new MessageParser<KGMNGDJAGJL>(() => new KGMNGDJAGJL());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int JJKDANJPDPL = 1;

			private HIHDKOADPBH JGEPHLNKFPF;

			public const int HOACFIIJANL = 2;

			private int IFDIDKAAOJG;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<KGMNGDJAGJL> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => LHCJKDJHBAK.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HIHDKOADPBH AOMCNIGLHCH
			{
				get
				{
					return JGEPHLNKFPF;
				}
				set
				{
					JGEPHLNKFPF = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int MAAHNFPPCKM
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
			public KGMNGDJAGJL Clone()
			{
				return new KGMNGDJAGJL(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as KGMNGDJAGJL);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (JGEPHLNKFPF != null)
				{
					num ^= AOMCNIGLHCH.GetHashCode();
				}
				if (MAAHNFPPCKM != 0)
				{
					num ^= MAAHNFPPCKM.GetHashCode();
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
			public int CalculateSize()
			{
				int num = 0;
				if (JGEPHLNKFPF != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(AOMCNIGLHCH);
				}
				if (MAAHNFPPCKM != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(MAAHNFPPCKM);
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
						if (JGEPHLNKFPF == null)
						{
							AOMCNIGLHCH = new HIHDKOADPBH();
						}
						NJLELAOLJLP.ReadMessage(AOMCNIGLHCH);
						break;
					case 16u:
						MAAHNFPPCKM = NJLELAOLJLP.ReadInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KGMNGDJAGJL(KGMNGDJAGJL FAGMGGJEEDO)
				: this()
			{
				JGEPHLNKFPF = ((FAGMGGJEEDO.JGEPHLNKFPF != null) ? FAGMGGJEEDO.JGEPHLNKFPF.Clone() : null);
				IFDIDKAAOJG = FAGMGGJEEDO.IFDIDKAAOJG;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(KGMNGDJAGJL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(AOMCNIGLHCH, FAGMGGJEEDO.AOMCNIGLHCH))
				{
					return false;
				}
				if (MAAHNFPPCKM != FAGMGGJEEDO.MAAHNFPPCKM)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(KGMNGDJAGJL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.JGEPHLNKFPF != null)
				{
					if (JGEPHLNKFPF == null)
					{
						AOMCNIGLHCH = new HIHDKOADPBH();
					}
					AOMCNIGLHCH.MergeFrom(FAGMGGJEEDO.AOMCNIGLHCH);
				}
				if (FAGMGGJEEDO.MAAHNFPPCKM != 0)
				{
					MAAHNFPPCKM = FAGMGGJEEDO.MAAHNFPPCKM;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (JGEPHLNKFPF != null)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteMessage(AOMCNIGLHCH);
				}
				if (MAAHNFPPCKM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt32(MAAHNFPPCKM);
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
			public KGMNGDJAGJL()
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

		public sealed class ECGHBMLPMBO : IMessage<ECGHBMLPMBO>, IMessage, IEquatable<ECGHBMLPMBO>, IDeepCloneable<ECGHBMLPMBO>, IBufferMessage
		{
			public enum OPFHNJCCCEP
			{
				None = 0,
				Store = 2,
				StoreUpdate = 3
			}

			private static readonly MessageParser<ECGHBMLPMBO> MMNJJHHIGGP = new MessageParser<ECGHBMLPMBO>(() => new ECGHBMLPMBO());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int JJKDANJPDPL = 2;

			public const int KNLFGBBKKFD = 3;

			private object ADCPJPLDBEE;

			private OPFHNJCCCEP FMJKOJJGBMA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<ECGHBMLPMBO> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => LHCJKDJHBAK.AJBGJDMNCDO.NestedTypes.get_Item(1);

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
			public HIHDKOADPBH AOMCNIGLHCH
			{
				get
				{
					if (FMJKOJJGBMA != OPFHNJCCCEP.Store)
					{
						return null;
					}
					return (HIHDKOADPBH)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPFHNJCCCEP.Store : OPFHNJCCCEP.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KGMNGDJAGJL NPPNMDOICKF
			{
				get
				{
					if (FMJKOJJGBMA != OPFHNJCCCEP.StoreUpdate)
					{
						return null;
					}
					return (KGMNGDJAGJL)ADCPJPLDBEE;
				}
				set
				{
					ADCPJPLDBEE = value;
					FMJKOJJGBMA = ((value != null) ? OPFHNJCCCEP.StoreUpdate : OPFHNJCCCEP.None);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public OPFHNJCCCEP OCBKOKIHDOB => FMJKOJJGBMA;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(ECGHBMLPMBO FAGMGGJEEDO)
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
				case OPFHNJCCCEP.Store:
					if (AOMCNIGLHCH == null)
					{
						AOMCNIGLHCH = new HIHDKOADPBH();
					}
					AOMCNIGLHCH.MergeFrom(FAGMGGJEEDO.AOMCNIGLHCH);
					break;
				case OPFHNJCCCEP.StoreUpdate:
					if (NPPNMDOICKF == null)
					{
						NPPNMDOICKF = new KGMNGDJAGJL();
					}
					NPPNMDOICKF.MergeFrom(FAGMGGJEEDO.NPPNMDOICKF);
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ECGHBMLPMBO(ECGHBMLPMBO FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				switch (FAGMGGJEEDO.OCBKOKIHDOB)
				{
				case OPFHNJCCCEP.Store:
					AOMCNIGLHCH = FAGMGGJEEDO.AOMCNIGLHCH.Clone();
					break;
				case OPFHNJCCCEP.StoreUpdate:
					NPPNMDOICKF = FAGMGGJEEDO.NPPNMDOICKF.Clone();
					break;
				}
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as ECGHBMLPMBO);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ECGHBMLPMBO Clone()
			{
				return new ECGHBMLPMBO(this);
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
				if (FMJKOJJGBMA == OPFHNJCCCEP.Store)
				{
					num ^= AOMCNIGLHCH.GetHashCode();
				}
				if (FMJKOJJGBMA == OPFHNJCCCEP.StoreUpdate)
				{
					num ^= NPPNMDOICKF.GetHashCode();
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
			public void IDIJPEEMDAB()
			{
				FMJKOJJGBMA = OPFHNJCCCEP.None;
				ADCPJPLDBEE = null;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ECGHBMLPMBO()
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
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
				}
				if (FMJKOJJGBMA == OPFHNJCCCEP.Store)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(AOMCNIGLHCH);
				}
				if (FMJKOJJGBMA == OPFHNJCCCEP.StoreUpdate)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(NPPNMDOICKF);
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
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
						break;
					case 18u:
					{
						HIHDKOADPBH hIHDKOADPBH = new HIHDKOADPBH();
						if (FMJKOJJGBMA == OPFHNJCCCEP.Store)
						{
							hIHDKOADPBH.MergeFrom(AOMCNIGLHCH);
						}
						NJLELAOLJLP.ReadMessage(hIHDKOADPBH);
						AOMCNIGLHCH = hIHDKOADPBH;
						break;
					}
					case 26u:
					{
						KGMNGDJAGJL kGMNGDJAGJL = new KGMNGDJAGJL();
						if (FMJKOJJGBMA == OPFHNJCCCEP.StoreUpdate)
						{
							kGMNGDJAGJL.MergeFrom(NPPNMDOICKF);
						}
						NJLELAOLJLP.ReadMessage(kGMNGDJAGJL);
						NPPNMDOICKF = kGMNGDJAGJL;
						break;
					}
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
			public bool Equals(ECGHBMLPMBO FAGMGGJEEDO)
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
				if (!object.Equals(AOMCNIGLHCH, FAGMGGJEEDO.AOMCNIGLHCH))
				{
					return false;
				}
				if (!object.Equals(NPPNMDOICKF, FAGMGGJEEDO.NPPNMDOICKF))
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
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				if (FMJKOJJGBMA == OPFHNJCCCEP.Store)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(AOMCNIGLHCH);
				}
				if (FMJKOJJGBMA == OPFHNJCCCEP.StoreUpdate)
				{
					PIDKCNDGKEF.WriteRawTag(26);
					PIDKCNDGKEF.WriteMessage(NPPNMDOICKF);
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
		}
	}

	private static readonly MessageParser<LHCJKDJHBAK> MMNJJHHIGGP = new MessageParser<LHCJKDJHBAK>(() => new LHCJKDJHBAK());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int ODIEHIADGMA = 2;

	private uint EAKBONDPAIC;

	public const int NCINFPFKICI = 3;

	private BNDOBNBJFBP JIOBJNKOKNA;

	public const int JJKDANJPDPL = 4;

	public const int KAPDIFDMEBG = 5;

	private bool HAHLOIDEINL;

	public const int PDNCFHFHLNN = 6;

	private uint KFKFPLKEGOJ;

	private object LOMMLHFDEBO;

	private ENPPAJBOEFI DGEAHCNOAON;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<LHCJKDJHBAK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(47);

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
	public uint CAPFJNDIMAF
	{
		get
		{
			return EAKBONDPAIC;
		}
		set
		{
			EAKBONDPAIC = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public BNDOBNBJFBP BMPKMJAHGJB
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HIHDKOADPBH AOMCNIGLHCH
	{
		get
		{
			if (DGEAHCNOAON != ENPPAJBOEFI.Store)
			{
				return null;
			}
			return (HIHDKOADPBH)LOMMLHFDEBO;
		}
		set
		{
			LOMMLHFDEBO = value;
			DGEAHCNOAON = ((value != null) ? ENPPAJBOEFI.Store : ENPPAJBOEFI.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool KBKONLNFHJL
	{
		get
		{
			return HAHLOIDEINL;
		}
		set
		{
			HAHLOIDEINL = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint IEEGAOKKMNE
	{
		get
		{
			return KFKFPLKEGOJ;
		}
		set
		{
			KFKFPLKEGOJ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ENPPAJBOEFI MHGAGAFGKIJ => DGEAHCNOAON;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
		if (CAPFJNDIMAF != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CAPFJNDIMAF);
		}
		if (JIOBJNKOKNA != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BMPKMJAHGJB);
		}
		if (DGEAHCNOAON == ENPPAJBOEFI.Store)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(AOMCNIGLHCH);
		}
		if (KBKONLNFHJL)
		{
			num += 2;
		}
		if (IEEGAOKKMNE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(IEEGAOKKMNE);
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
				BJHIGAPDGBP = NJLELAOLJLP.ReadUInt32();
				break;
			case 16u:
				CAPFJNDIMAF = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
				if (JIOBJNKOKNA == null)
				{
					BMPKMJAHGJB = new BNDOBNBJFBP();
				}
				NJLELAOLJLP.ReadMessage(BMPKMJAHGJB);
				break;
			case 34u:
			{
				HIHDKOADPBH hIHDKOADPBH = new HIHDKOADPBH();
				if (DGEAHCNOAON == ENPPAJBOEFI.Store)
				{
					hIHDKOADPBH.MergeFrom(AOMCNIGLHCH);
				}
				NJLELAOLJLP.ReadMessage(hIHDKOADPBH);
				AOMCNIGLHCH = hIHDKOADPBH;
				break;
			}
			case 40u:
				KBKONLNFHJL = NJLELAOLJLP.ReadBool();
				break;
			case 48u:
				IEEGAOKKMNE = NJLELAOLJLP.ReadUInt32();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LHCJKDJHBAK Clone()
	{
		return new LHCJKDJHBAK(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LHCJKDJHBAK()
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
		if (BJHIGAPDGBP != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
		}
		if (CAPFJNDIMAF != 0)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CAPFJNDIMAF);
		}
		if (JIOBJNKOKNA != null)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(BMPKMJAHGJB);
		}
		if (DGEAHCNOAON == ENPPAJBOEFI.Store)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(AOMCNIGLHCH);
		}
		if (KBKONLNFHJL)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteBool(KBKONLNFHJL);
		}
		if (IEEGAOKKMNE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(48);
			PIDKCNDGKEF.WriteUInt32(IEEGAOKKMNE);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LHCJKDJHBAK(LHCJKDJHBAK FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		EAKBONDPAIC = FAGMGGJEEDO.EAKBONDPAIC;
		JIOBJNKOKNA = ((FAGMGGJEEDO.JIOBJNKOKNA != null) ? FAGMGGJEEDO.JIOBJNKOKNA.Clone() : null);
		HAHLOIDEINL = FAGMGGJEEDO.HAHLOIDEINL;
		KFKFPLKEGOJ = FAGMGGJEEDO.KFKFPLKEGOJ;
		ENPPAJBOEFI eNPPAJBOEFI = FAGMGGJEEDO.MHGAGAFGKIJ;
		if (eNPPAJBOEFI == ENPPAJBOEFI.Store)
		{
			AOMCNIGLHCH = FAGMGGJEEDO.AOMCNIGLHCH.Clone();
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
		return Equals(FAGMGGJEEDO as LHCJKDJHBAK);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LHCJKDJHBAK FAGMGGJEEDO)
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
		if (CAPFJNDIMAF != FAGMGGJEEDO.CAPFJNDIMAF)
		{
			return false;
		}
		if (!object.Equals(BMPKMJAHGJB, FAGMGGJEEDO.BMPKMJAHGJB))
		{
			return false;
		}
		if (!object.Equals(AOMCNIGLHCH, FAGMGGJEEDO.AOMCNIGLHCH))
		{
			return false;
		}
		if (KBKONLNFHJL != FAGMGGJEEDO.KBKONLNFHJL)
		{
			return false;
		}
		if (IEEGAOKKMNE != FAGMGGJEEDO.IEEGAOKKMNE)
		{
			return false;
		}
		if (MHGAGAFGKIJ != FAGMGGJEEDO.MHGAGAFGKIJ)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void HIEEPMPIBJD()
	{
		DGEAHCNOAON = ENPPAJBOEFI.None;
		LOMMLHFDEBO = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LHCJKDJHBAK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.CAPFJNDIMAF != 0)
		{
			CAPFJNDIMAF = FAGMGGJEEDO.CAPFJNDIMAF;
		}
		if (FAGMGGJEEDO.JIOBJNKOKNA != null)
		{
			if (JIOBJNKOKNA == null)
			{
				BMPKMJAHGJB = new BNDOBNBJFBP();
			}
			BMPKMJAHGJB.MergeFrom(FAGMGGJEEDO.BMPKMJAHGJB);
		}
		if (FAGMGGJEEDO.KBKONLNFHJL)
		{
			KBKONLNFHJL = FAGMGGJEEDO.KBKONLNFHJL;
		}
		if (FAGMGGJEEDO.IEEGAOKKMNE != 0)
		{
			IEEGAOKKMNE = FAGMGGJEEDO.IEEGAOKKMNE;
		}
		ENPPAJBOEFI eNPPAJBOEFI = FAGMGGJEEDO.MHGAGAFGKIJ;
		if (eNPPAJBOEFI == ENPPAJBOEFI.Store)
		{
			if (AOMCNIGLHCH == null)
			{
				AOMCNIGLHCH = new HIHDKOADPBH();
			}
			AOMCNIGLHCH.MergeFrom(FAGMGGJEEDO.AOMCNIGLHCH);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (CAPFJNDIMAF != 0)
		{
			num ^= CAPFJNDIMAF.GetHashCode();
		}
		if (JIOBJNKOKNA != null)
		{
			num ^= BMPKMJAHGJB.GetHashCode();
		}
		if (DGEAHCNOAON == ENPPAJBOEFI.Store)
		{
			num ^= AOMCNIGLHCH.GetHashCode();
		}
		if (KBKONLNFHJL)
		{
			num ^= KBKONLNFHJL.GetHashCode();
		}
		if (IEEGAOKKMNE != 0)
		{
			num ^= IEEGAOKKMNE.GetHashCode();
		}
		num ^= (int)DGEAHCNOAON;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
