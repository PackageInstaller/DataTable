using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class HHHPHCBGMNI : IMessage<HHHPHCBGMNI>, IMessage, IEquatable<HHHPHCBGMNI>, IDeepCloneable<HHHPHCBGMNI>, IBufferMessage, DJNHOCIIBMF
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class LPBPJFACCNF
	{
		public sealed class FLGNAPMMNLG : IMessage<FLGNAPMMNLG>, IMessage, IEquatable<FLGNAPMMNLG>, IDeepCloneable<FLGNAPMMNLG>, IBufferMessage
		{
			private static readonly MessageParser<FLGNAPMMNLG> MMNJJHHIGGP = new MessageParser<FLGNAPMMNLG>(() => new FLGNAPMMNLG());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LPDMKABEHLJ = 1;

			private uint PPEKMLDDNND;

			public const int LNEFCNIKHOF = 2;

			private uint EKILIILMAJL;

			public const int PKMOPLNBKPP = 3;

			private uint MEMPEBPBHGO;

			public const int EBDDKFGKPGM = 4;

			private uint DDPEHDPNLLM;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<FLGNAPMMNLG> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => HHHPHCBGMNI.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint DJJLILLNKDF
			{
				get
				{
					return EKILIILMAJL;
				}
				set
				{
					EKILIILMAJL = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint NBJEJPIKNFM
			{
				get
				{
					return MEMPEBPBHGO;
				}
				set
				{
					MEMPEBPBHGO = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint FCAIELCBINH
			{
				get
				{
					return DDPEHDPNLLM;
				}
				set
				{
					DDPEHDPNLLM = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(FLGNAPMMNLG FAGMGGJEEDO)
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
				if (DJJLILLNKDF != FAGMGGJEEDO.DJJLILLNKDF)
				{
					return false;
				}
				if (NBJEJPIKNFM != FAGMGGJEEDO.NBJEJPIKNFM)
				{
					return false;
				}
				if (FCAIELCBINH != FAGMGGJEEDO.FCAIELCBINH)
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
				if (OMPKIALFHKL != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OMPKIALFHKL);
				}
				if (DJJLILLNKDF != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(DJJLILLNKDF);
				}
				if (NBJEJPIKNFM != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(NBJEJPIKNFM);
				}
				if (FCAIELCBINH != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(FCAIELCBINH);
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
						OMPKIALFHKL = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						DJJLILLNKDF = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						NBJEJPIKNFM = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						FCAIELCBINH = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FLGNAPMMNLG Clone()
			{
				return new FLGNAPMMNLG(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(FLGNAPMMNLG FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.OMPKIALFHKL != 0)
					{
						OMPKIALFHKL = FAGMGGJEEDO.OMPKIALFHKL;
					}
					if (FAGMGGJEEDO.DJJLILLNKDF != 0)
					{
						DJJLILLNKDF = FAGMGGJEEDO.DJJLILLNKDF;
					}
					if (FAGMGGJEEDO.NBJEJPIKNFM != 0)
					{
						NBJEJPIKNFM = FAGMGGJEEDO.NBJEJPIKNFM;
					}
					if (FAGMGGJEEDO.FCAIELCBINH != 0)
					{
						FCAIELCBINH = FAGMGGJEEDO.FCAIELCBINH;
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
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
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
				if (DJJLILLNKDF != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(DJJLILLNKDF);
				}
				if (NBJEJPIKNFM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(NBJEJPIKNFM);
				}
				if (FCAIELCBINH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(FCAIELCBINH);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public FLGNAPMMNLG()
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
			public FLGNAPMMNLG(FLGNAPMMNLG FAGMGGJEEDO)
				: this()
			{
				PPEKMLDDNND = FAGMGGJEEDO.PPEKMLDDNND;
				EKILIILMAJL = FAGMGGJEEDO.EKILIILMAJL;
				MEMPEBPBHGO = FAGMGGJEEDO.MEMPEBPBHGO;
				DDPEHDPNLLM = FAGMGGJEEDO.DDPEHDPNLLM;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
				if (DJJLILLNKDF != 0)
				{
					num ^= DJJLILLNKDF.GetHashCode();
				}
				if (NBJEJPIKNFM != 0)
				{
					num ^= NBJEJPIKNFM.GetHashCode();
				}
				if (FCAIELCBINH != 0)
				{
					num ^= FCAIELCBINH.GetHashCode();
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
				return Equals(FAGMGGJEEDO as FLGNAPMMNLG);
			}
		}
	}

	private static readonly MessageParser<HHHPHCBGMNI> MMNJJHHIGGP = new MessageParser<HHHPHCBGMNI>(() => new HHHPHCBGMNI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int POGAANBALDK = 1;

	private static readonly FieldCodec<LPBPJFACCNF.FLGNAPMMNLG> AEIABPGEJJO = FieldCodec.ForMessage(10u, LPBPJFACCNF.FLGNAPMMNLG.IDHIIDONIOL);

	private readonly RepeatedField<LPBPJFACCNF.FLGNAPMMNLG> EKIICIPLDOK = new RepeatedField<LPBPJFACCNF.FLGNAPMMNLG>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<HHHPHCBGMNI> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyReflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<LPBPJFACCNF.FLGNAPMMNLG> PFHOELLBLBF => EKIICIPLDOK;

	public uint KGGCAEPMFHB()
	{
		return 29164u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(HHHPHCBGMNI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			EKIICIPLDOK.Add(FAGMGGJEEDO.EKIICIPLDOK);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public HHHPHCBGMNI(HHHPHCBGMNI FAGMGGJEEDO)
		: this()
	{
		EKIICIPLDOK = FAGMGGJEEDO.EKIICIPLDOK.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as HHHPHCBGMNI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HHHPHCBGMNI Clone()
	{
		return new HHHPHCBGMNI(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public HHHPHCBGMNI()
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
	public override int GetHashCode()
	{
		int num = 1;
		num ^= EKIICIPLDOK.GetHashCode();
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
		EKIICIPLDOK.WriteTo(ref PIDKCNDGKEF, AEIABPGEJJO);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(HHHPHCBGMNI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!EKIICIPLDOK.Equals(FAGMGGJEEDO.EKIICIPLDOK))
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
		num += EKIICIPLDOK.CalculateSize(AEIABPGEJJO);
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
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				EKIICIPLDOK.AddEntriesFrom(ref NJLELAOLJLP, AEIABPGEJJO);
			}
		}
	}
}
