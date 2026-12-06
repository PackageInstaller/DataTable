using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class FCBECNFKIKO : IMessage<FCBECNFKIKO>, IMessage, IEquatable<FCBECNFKIKO>, IDeepCloneable<FCBECNFKIKO>, IBufferMessage
{
	public enum NFILLHJEKED
	{
		None = 0,
		BagInfo = 2,
		GunInfo = 3
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class JHNDFCDKFIM
	{
		public sealed class ACLNNLOAONN : IMessage<ACLNNLOAONN>, IMessage, IEquatable<ACLNNLOAONN>, IDeepCloneable<ACLNNLOAONN>, IBufferMessage
		{
			private static readonly MessageParser<ACLNNLOAONN> MMNJJHHIGGP = new MessageParser<ACLNNLOAONN>(() => new ACLNNLOAONN());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int CDMDIOLBCIF = 1;

			private uint BHGCLFCOJDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<ACLNNLOAONN> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => FCBECNFKIKO.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint DMPHBCMIKDG
			{
				get
				{
					return BHGCLFCOJDO;
				}
				set
				{
					BHGCLFCOJDO = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (DMPHBCMIKDG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(DMPHBCMIKDG);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ACLNNLOAONN Clone()
			{
				return new ACLNNLOAONN(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(ACLNNLOAONN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (DMPHBCMIKDG != FAGMGGJEEDO.DMPHBCMIKDG)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(ACLNNLOAONN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.DMPHBCMIKDG != 0)
					{
						DMPHBCMIKDG = FAGMGGJEEDO.DMPHBCMIKDG;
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ACLNNLOAONN(ACLNNLOAONN FAGMGGJEEDO)
				: this()
			{
				BHGCLFCOJDO = FAGMGGJEEDO.BHGCLFCOJDO;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
						DMPHBCMIKDG = NJLELAOLJLP.ReadUInt32();
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (DMPHBCMIKDG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(DMPHBCMIKDG);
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
				return Equals(FAGMGGJEEDO as ACLNNLOAONN);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public ACLNNLOAONN()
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
				if (DMPHBCMIKDG != 0)
				{
					num ^= DMPHBCMIKDG.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}
		}

		public sealed class HGLOEMNHMBF : IMessage<HGLOEMNHMBF>, IMessage, IEquatable<HGLOEMNHMBF>, IDeepCloneable<HGLOEMNHMBF>, IBufferMessage
		{
			private static readonly MessageParser<HGLOEMNHMBF> MMNJJHHIGGP = new MessageParser<HGLOEMNHMBF>(() => new HGLOEMNHMBF());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LPDMKABEHLJ = 1;

			private uint PPEKMLDDNND;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<HGLOEMNHMBF> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => FCBECNFKIKO.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint OMPKIALFHKL
			{
				get
				{
					return PPEKMLDDNND;
				}
				set
				{
					PPEKMLDDNND = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (OMPKIALFHKL != 0)
				{
					num ^= OMPKIALFHKL.GetHashCode();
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
				return Equals(FAGMGGJEEDO as HGLOEMNHMBF);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (OMPKIALFHKL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(OMPKIALFHKL);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(HGLOEMNHMBF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (OMPKIALFHKL != FAGMGGJEEDO.OMPKIALFHKL)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HGLOEMNHMBF()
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
						OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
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
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(HGLOEMNHMBF FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.OMPKIALFHKL != 0)
					{
						OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HGLOEMNHMBF(HGLOEMNHMBF FAGMGGJEEDO)
				: this()
			{
				PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public HGLOEMNHMBF Clone()
			{
				return new HGLOEMNHMBF(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (OMPKIALFHKL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}
	}

	private static readonly MessageParser<FCBECNFKIKO> MMNJJHHIGGP = new MessageParser<FCBECNFKIKO>(() => new FCBECNFKIKO());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int KOOAGALMHFE = 1;

	private ulong JNOPLALAKED;

	public const int LGKOLOKAINN = 4;

	private IIMIJKPMDCF BFGONOJFLOK;

	public const int KEJLAPMDMGO = 2;

	public const int POGAANBALDK = 3;

	private object BOEJMPCHMLN;

	private NFILLHJEKED PKFFKDAOADH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<FCBECNFKIKO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(52);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ulong ALPBFMIOKNP
	{
		get
		{
			return JNOPLALAKED;
		}
		set
		{
			JNOPLALAKED = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IIMIJKPMDCF JNEKBOOAMMN
	{
		get
		{
			return BFGONOJFLOK;
		}
		set
		{
			BFGONOJFLOK = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JHNDFCDKFIM.ACLNNLOAONN OKKHGPNOABG
	{
		get
		{
			if (PKFFKDAOADH != NFILLHJEKED.BagInfo)
			{
				return null;
			}
			return (JHNDFCDKFIM.ACLNNLOAONN)BOEJMPCHMLN;
		}
		set
		{
			BOEJMPCHMLN = value;
			PKFFKDAOADH = ((value != null) ? NFILLHJEKED.BagInfo : NFILLHJEKED.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JHNDFCDKFIM.HGLOEMNHMBF PFHOELLBLBF
	{
		get
		{
			if (PKFFKDAOADH != NFILLHJEKED.GunInfo)
			{
				return null;
			}
			return (JHNDFCDKFIM.HGLOEMNHMBF)BOEJMPCHMLN;
		}
		set
		{
			BOEJMPCHMLN = value;
			PKFFKDAOADH = ((value != null) ? NFILLHJEKED.GunInfo : NFILLHJEKED.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NFILLHJEKED FEMDIGHALID => PKFFKDAOADH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FCBECNFKIKO Clone()
	{
		return new FCBECNFKIKO(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(FCBECNFKIKO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.ALPBFMIOKNP != 0L)
		{
			ALPBFMIOKNP = FAGMGGJEEDO.ALPBFMIOKNP;
		}
		if (FAGMGGJEEDO.JNEKBOOAMMN != IIMIJKPMDCF.PlayerBag)
		{
			JNEKBOOAMMN = FAGMGGJEEDO.JNEKBOOAMMN;
		}
		switch (FAGMGGJEEDO.FEMDIGHALID)
		{
		case NFILLHJEKED.BagInfo:
			if (OKKHGPNOABG == null)
			{
				OKKHGPNOABG = new JHNDFCDKFIM.ACLNNLOAONN();
			}
			OKKHGPNOABG.MergeFrom(FAGMGGJEEDO.OKKHGPNOABG);
			break;
		case NFILLHJEKED.GunInfo:
			if (PFHOELLBLBF == null)
			{
				PFHOELLBLBF = new JHNDFCDKFIM.HGLOEMNHMBF();
			}
			PFHOELLBLBF.MergeFrom(FAGMGGJEEDO.PFHOELLBLBF);
			break;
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
				ALPBFMIOKNP = NJLELAOLJLP.ReadUInt64();
				break;
			case 18u:
			{
				JHNDFCDKFIM.ACLNNLOAONN aCLNNLOAONN = new JHNDFCDKFIM.ACLNNLOAONN();
				if (PKFFKDAOADH == NFILLHJEKED.BagInfo)
				{
					aCLNNLOAONN.MergeFrom(OKKHGPNOABG);
				}
				NJLELAOLJLP.ReadMessage(aCLNNLOAONN);
				OKKHGPNOABG = aCLNNLOAONN;
				break;
			}
			case 26u:
			{
				JHNDFCDKFIM.HGLOEMNHMBF hGLOEMNHMBF = new JHNDFCDKFIM.HGLOEMNHMBF();
				if (PKFFKDAOADH == NFILLHJEKED.GunInfo)
				{
					hGLOEMNHMBF.MergeFrom(PFHOELLBLBF);
				}
				NJLELAOLJLP.ReadMessage(hGLOEMNHMBF);
				PFHOELLBLBF = hGLOEMNHMBF;
				break;
			}
			case 32u:
				JNEKBOOAMMN = (IIMIJKPMDCF)NJLELAOLJLP.ReadEnum();
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FCBECNFKIKO()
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
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void GFNCHELEFBN()
	{
		PKFFKDAOADH = NFILLHJEKED.None;
		BOEJMPCHMLN = null;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FCBECNFKIKO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (ALPBFMIOKNP != FAGMGGJEEDO.ALPBFMIOKNP)
		{
			return false;
		}
		if (JNEKBOOAMMN != FAGMGGJEEDO.JNEKBOOAMMN)
		{
			return false;
		}
		if (!object.Equals(OKKHGPNOABG, FAGMGGJEEDO.OKKHGPNOABG))
		{
			return false;
		}
		if (!object.Equals(PFHOELLBLBF, FAGMGGJEEDO.PFHOELLBLBF))
		{
			return false;
		}
		if (FEMDIGHALID != FAGMGGJEEDO.FEMDIGHALID)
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
		if (ALPBFMIOKNP != 0L)
		{
			num ^= ALPBFMIOKNP.GetHashCode();
		}
		if (JNEKBOOAMMN != IIMIJKPMDCF.PlayerBag)
		{
			num ^= JNEKBOOAMMN.GetHashCode();
		}
		if (PKFFKDAOADH == NFILLHJEKED.BagInfo)
		{
			num ^= OKKHGPNOABG.GetHashCode();
		}
		if (PKFFKDAOADH == NFILLHJEKED.GunInfo)
		{
			num ^= PFHOELLBLBF.GetHashCode();
		}
		num ^= (int)PKFFKDAOADH;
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
		if (ALPBFMIOKNP != 0L)
		{
			num += 1 + CodedOutputStream.ComputeUInt64Size(ALPBFMIOKNP);
		}
		if (JNEKBOOAMMN != IIMIJKPMDCF.PlayerBag)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)JNEKBOOAMMN);
		}
		if (PKFFKDAOADH == NFILLHJEKED.BagInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OKKHGPNOABG);
		}
		if (PKFFKDAOADH == NFILLHJEKED.GunInfo)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(PFHOELLBLBF);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FCBECNFKIKO(FCBECNFKIKO FAGMGGJEEDO)
		: this()
	{
		JNOPLALAKED = FAGMGGJEEDO.JNOPLALAKED;
		BFGONOJFLOK = FAGMGGJEEDO.BFGONOJFLOK;
		switch (FAGMGGJEEDO.FEMDIGHALID)
		{
		case NFILLHJEKED.BagInfo:
			OKKHGPNOABG = FAGMGGJEEDO.OKKHGPNOABG.Clone();
			break;
		case NFILLHJEKED.GunInfo:
			PFHOELLBLBF = FAGMGGJEEDO.PFHOELLBLBF.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FCBECNFKIKO);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (ALPBFMIOKNP != 0L)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt64(ALPBFMIOKNP);
		}
		if (PKFFKDAOADH == NFILLHJEKED.BagInfo)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(OKKHGPNOABG);
		}
		if (PKFFKDAOADH == NFILLHJEKED.GunInfo)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(PFHOELLBLBF);
		}
		if (JNEKBOOAMMN != IIMIJKPMDCF.PlayerBag)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteEnum((int)JNEKBOOAMMN);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
