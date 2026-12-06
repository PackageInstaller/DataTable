using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IAEGFDDPPGP : IMessage<IAEGFDDPPGP>, IMessage, IEquatable<IAEGFDDPPGP>, IDeepCloneable<IAEGFDDPPGP>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class OAHOEAJILOB
	{
		public sealed class CDLLEIKGPHI : IMessage<CDLLEIKGPHI>, IMessage, IEquatable<CDLLEIKGPHI>, IDeepCloneable<CDLLEIKGPHI>, IBufferMessage
		{
			private static readonly MessageParser<CDLLEIKGPHI> MMNJJHHIGGP = new MessageParser<CDLLEIKGPHI>(() => new CDLLEIKGPHI());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int CDMDIOLBCIF = 1;

			private uint BHGCLFCOJDO;

			public const int ADPDJHAPKEB = 2;

			private JIBNNNKHFIB OCFEFLMNFDH;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<CDLLEIKGPHI> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => IAEGFDDPPGP.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public JIBNNNKHFIB BBIPLPPPFFN
			{
				get
				{
					return OCFEFLMNFDH;
				}
				set
				{
					OCFEFLMNFDH = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CDLLEIKGPHI FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.DMPHBCMIKDG != 0)
				{
					DMPHBCMIKDG = FAGMGGJEEDO.DMPHBCMIKDG;
				}
				if (FAGMGGJEEDO.OCFEFLMNFDH != null)
				{
					if (OCFEFLMNFDH == null)
					{
						BBIPLPPPFFN = new JIBNNNKHFIB();
					}
					BBIPLPPPFFN.MergeFrom(FAGMGGJEEDO.BBIPLPPPFFN);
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
						DMPHBCMIKDG = NJLELAOLJLP.ReadUInt32();
						break;
					case 18u:
						if (OCFEFLMNFDH == null)
						{
							BBIPLPPPFFN = new JIBNNNKHFIB();
						}
						NJLELAOLJLP.ReadMessage(BBIPLPPPFFN);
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
			public int CalculateSize()
			{
				int num = 0;
				if (DMPHBCMIKDG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(DMPHBCMIKDG);
				}
				if (OCFEFLMNFDH != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(BBIPLPPPFFN);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CDLLEIKGPHI(CDLLEIKGPHI FAGMGGJEEDO)
				: this()
			{
				BHGCLFCOJDO = FAGMGGJEEDO.BHGCLFCOJDO;
				OCFEFLMNFDH = ((FAGMGGJEEDO.OCFEFLMNFDH != null) ? FAGMGGJEEDO.OCFEFLMNFDH.Clone() : null);
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as CDLLEIKGPHI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CDLLEIKGPHI Clone()
			{
				return new CDLLEIKGPHI(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public CDLLEIKGPHI()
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
				if (DMPHBCMIKDG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(DMPHBCMIKDG);
				}
				if (OCFEFLMNFDH != null)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(BBIPLPPPFFN);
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
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(CDLLEIKGPHI FAGMGGJEEDO)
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
				if (!object.Equals(BBIPLPPPFFN, FAGMGGJEEDO.BBIPLPPPFFN))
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
				if (DMPHBCMIKDG != 0)
				{
					num ^= DMPHBCMIKDG.GetHashCode();
				}
				if (OCFEFLMNFDH != null)
				{
					num ^= BBIPLPPPFFN.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}
		}
	}

	private static readonly MessageParser<IAEGFDDPPGP> MMNJJHHIGGP = new MessageParser<IAEGFDDPPGP>(() => new IAEGFDDPPGP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AGNPGPHKLIE = 1;

	private static readonly FieldCodec<OAHOEAJILOB.CDLLEIKGPHI> KOHFONKEJBK = FieldCodec.ForMessage(10u, OAHOEAJILOB.CDLLEIKGPHI.IDHIIDONIOL);

	private readonly RepeatedField<OAHOEAJILOB.CDLLEIKGPHI> IMBJECEMFPI = new RepeatedField<OAHOEAJILOB.CDLLEIKGPHI>();

	public const int BKGCAHBBPDP = 2;

	private static readonly FieldCodec<OAHOEAJILOB.CDLLEIKGPHI> GBECOCMKOLA = FieldCodec.ForMessage(18u, OAHOEAJILOB.CDLLEIKGPHI.IDHIIDONIOL);

	private readonly RepeatedField<OAHOEAJILOB.CDLLEIKGPHI> LKPIMNMOKCF = new RepeatedField<OAHOEAJILOB.CDLLEIKGPHI>();

	public const int KCHOHIOIEMK = 3;

	private static readonly FieldCodec<FCCBPBKGKCN> GACPLKPMHIN = FieldCodec.ForMessage(26u, FCCBPBKGKCN.IDHIIDONIOL);

	private readonly RepeatedField<FCCBPBKGKCN> JNGMPMPOBIA = new RepeatedField<FCCBPBKGKCN>();

	public const int DMIAPJGJEED = 4;

	private static readonly FieldCodec<uint> MCEMMDJLIPE = FieldCodec.ForUInt32(34u);

	private readonly RepeatedField<uint> HNBJJKPFMDA = new RepeatedField<uint>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<IAEGFDDPPGP> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkovReflection.Descriptor.MessageTypes.get_Item(20);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OAHOEAJILOB.CDLLEIKGPHI> OLDCFFCHHMK => IMBJECEMFPI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<OAHOEAJILOB.CDLLEIKGPHI> OKPCKGMKLHJ => LKPIMNMOKCF;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<FCCBPBKGKCN> CPNDFIDKOMJ => JNGMPMPOBIA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public RepeatedField<uint> LENNGJOLFLO => HNBJJKPFMDA;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(IAEGFDDPPGP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!IMBJECEMFPI.Equals(FAGMGGJEEDO.IMBJECEMFPI))
		{
			return false;
		}
		if (!LKPIMNMOKCF.Equals(FAGMGGJEEDO.LKPIMNMOKCF))
		{
			return false;
		}
		if (!JNGMPMPOBIA.Equals(FAGMGGJEEDO.JNGMPMPOBIA))
		{
			return false;
		}
		if (!HNBJJKPFMDA.Equals(FAGMGGJEEDO.HNBJJKPFMDA))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IAEGFDDPPGP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IAEGFDDPPGP Clone()
	{
		return new IAEGFDDPPGP(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IAEGFDDPPGP()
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
	public int CalculateSize()
	{
		int num = 0;
		num += IMBJECEMFPI.CalculateSize(KOHFONKEJBK);
		num += LKPIMNMOKCF.CalculateSize(GBECOCMKOLA);
		num += JNGMPMPOBIA.CalculateSize(GACPLKPMHIN);
		num += HNBJJKPFMDA.CalculateSize(MCEMMDJLIPE);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IAEGFDDPPGP(IAEGFDDPPGP FAGMGGJEEDO)
		: this()
	{
		IMBJECEMFPI = FAGMGGJEEDO.IMBJECEMFPI.Clone();
		LKPIMNMOKCF = FAGMGGJEEDO.LKPIMNMOKCF.Clone();
		JNGMPMPOBIA = FAGMGGJEEDO.JNGMPMPOBIA.Clone();
		HNBJJKPFMDA = FAGMGGJEEDO.HNBJJKPFMDA.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= IMBJECEMFPI.GetHashCode();
		num ^= LKPIMNMOKCF.GetHashCode();
		num ^= JNGMPMPOBIA.GetHashCode();
		num ^= HNBJJKPFMDA.GetHashCode();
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
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IAEGFDDPPGP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			IMBJECEMFPI.Add(FAGMGGJEEDO.IMBJECEMFPI);
			LKPIMNMOKCF.Add(FAGMGGJEEDO.LKPIMNMOKCF);
			JNGMPMPOBIA.Add(FAGMGGJEEDO.JNGMPMPOBIA);
			HNBJJKPFMDA.Add(FAGMGGJEEDO.HNBJJKPFMDA);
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
			case 10u:
				IMBJECEMFPI.AddEntriesFrom(ref NJLELAOLJLP, KOHFONKEJBK);
				break;
			case 18u:
				LKPIMNMOKCF.AddEntriesFrom(ref NJLELAOLJLP, GBECOCMKOLA);
				break;
			case 26u:
				JNGMPMPOBIA.AddEntriesFrom(ref NJLELAOLJLP, GACPLKPMHIN);
				break;
			case 32u:
			case 34u:
				HNBJJKPFMDA.AddEntriesFrom(ref NJLELAOLJLP, MCEMMDJLIPE);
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		IMBJECEMFPI.WriteTo(ref PIDKCNDGKEF, KOHFONKEJBK);
		LKPIMNMOKCF.WriteTo(ref PIDKCNDGKEF, GBECOCMKOLA);
		JNGMPMPOBIA.WriteTo(ref PIDKCNDGKEF, GACPLKPMHIN);
		HNBJJKPFMDA.WriteTo(ref PIDKCNDGKEF, MCEMMDJLIPE);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
