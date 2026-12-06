using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class IJEMNMAAECG : IMessage<IJEMNMAAECG>, IMessage, IEquatable<IJEMNMAAECG>, IDeepCloneable<IJEMNMAAECG>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class PAODPBGIJHF
	{
		public enum ELBJKHKLMON
		{
			[OriginalName("StartPoint")]
			StartPoint,
			[OriginalName("NormalPoint")]
			NormalPoint,
			[OriginalName("Waypoint")]
			Waypoint,
			[OriginalName("EndPoint")]
			EndPoint,
			[OriginalName("StopPoint")]
			StopPoint
		}

		public sealed class EPGLAMONNCE : IMessage<EPGLAMONNCE>, IMessage, IEquatable<EPGLAMONNCE>, IDeepCloneable<EPGLAMONNCE>, IBufferMessage
		{
			private static readonly MessageParser<EPGLAMONNCE> MMNJJHHIGGP = new MessageParser<EPGLAMONNCE>(() => new EPGLAMONNCE());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int DOCHGJODDMI = 1;

			private int NLFIFIOECCD;

			public const int FAMHFNNDFIP = 2;

			private int JFOIOOKHKJF;

			public const int LPPNKIMBNHB = 3;

			private int NMMHJLFEBGL;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<EPGLAMONNCE> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => IJEMNMAAECG.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int BDFDDDMNJBL
			{
				get
				{
					return NLFIFIOECCD;
				}
				set
				{
					NLFIFIOECCD = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int BOMFNOBHNJA
			{
				get
				{
					return JFOIOOKHKJF;
				}
				set
				{
					JFOIOOKHKJF = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int AOHJHBNOAIM
			{
				get
				{
					return NMMHJLFEBGL;
				}
				set
				{
					NMMHJLFEBGL = value;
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
				if (BDFDDDMNJBL != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteInt32(BDFDDDMNJBL);
				}
				if (BOMFNOBHNJA != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteInt32(BOMFNOBHNJA);
				}
				if (AOHJHBNOAIM != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteInt32(AOHJHBNOAIM);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EPGLAMONNCE(EPGLAMONNCE FAGMGGJEEDO)
				: this()
			{
				NLFIFIOECCD = FAGMGGJEEDO.NLFIFIOECCD;
				JFOIOOKHKJF = FAGMGGJEEDO.JFOIOOKHKJF;
				NMMHJLFEBGL = FAGMGGJEEDO.NMMHJLFEBGL;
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
						BDFDDDMNJBL = NJLELAOLJLP.ReadInt32();
						break;
					case 16u:
						BOMFNOBHNJA = NJLELAOLJLP.ReadInt32();
						break;
					case 24u:
						AOHJHBNOAIM = NJLELAOLJLP.ReadInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(EPGLAMONNCE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (BDFDDDMNJBL != FAGMGGJEEDO.BDFDDDMNJBL)
				{
					return false;
				}
				if (BOMFNOBHNJA != FAGMGGJEEDO.BOMFNOBHNJA)
				{
					return false;
				}
				if (AOHJHBNOAIM != FAGMGGJEEDO.AOHJHBNOAIM)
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
			public override int GetHashCode()
			{
				int num = 1;
				if (BDFDDDMNJBL != 0)
				{
					num ^= BDFDDDMNJBL.GetHashCode();
				}
				if (BOMFNOBHNJA != 0)
				{
					num ^= BOMFNOBHNJA.GetHashCode();
				}
				if (AOHJHBNOAIM != 0)
				{
					num ^= AOHJHBNOAIM.GetHashCode();
				}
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
				if (BDFDDDMNJBL != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(BDFDDDMNJBL);
				}
				if (BOMFNOBHNJA != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(BOMFNOBHNJA);
				}
				if (AOHJHBNOAIM != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(AOHJHBNOAIM);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EPGLAMONNCE()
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
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as EPGLAMONNCE);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(EPGLAMONNCE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BDFDDDMNJBL != 0)
					{
						BDFDDDMNJBL = FAGMGGJEEDO.BDFDDDMNJBL;
					}
					if (FAGMGGJEEDO.BOMFNOBHNJA != 0)
					{
						BOMFNOBHNJA = FAGMGGJEEDO.BOMFNOBHNJA;
					}
					if (FAGMGGJEEDO.AOHJHBNOAIM != 0)
					{
						AOHJHBNOAIM = FAGMGGJEEDO.AOHJHBNOAIM;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EPGLAMONNCE Clone()
			{
				return new EPGLAMONNCE(this);
			}
		}

		public sealed class FGMOCDJJDHA : IMessage<FGMOCDJJDHA>, IMessage, IEquatable<FGMOCDJJDHA>, IDeepCloneable<FGMOCDJJDHA>, IBufferMessage
		{
			private static readonly MessageParser<FGMOCDJJDHA> MMNJJHHIGGP = new MessageParser<FGMOCDJJDHA>(() => new FGMOCDJJDHA());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int MIEOHHEGMIH = 1;

			private uint NAJBBPEDLOM;

			public const int CDMMNGCDEAG = 2;

			private bool EJPGHDIKIKP;

			public const int IPIPMJNPKJK = 3;

			private static readonly FieldCodec<uint> GCEKHDAEBOL = FieldCodec.ForUInt32(26u);

			private readonly RepeatedField<uint> JLBHGKDENAJ = new RepeatedField<uint>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<FGMOCDJJDHA> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => IJEMNMAAECG.AJBGJDMNCDO.NestedTypes.get_Item(1);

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
			public bool OHKEOBEGEHA
			{
				get
				{
					return EJPGHDIKIKP;
				}
				set
				{
					EJPGHDIKIKP = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> ECCNLHCDFEH => JLBHGKDENAJ;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(FGMOCDJJDHA FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
					{
						BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
					}
					if (FAGMGGJEEDO.OHKEOBEGEHA)
					{
						OHKEOBEGEHA = FAGMGGJEEDO.OHKEOBEGEHA;
					}
					JLBHGKDENAJ.Add(FAGMGGJEEDO.JLBHGKDENAJ);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public FGMOCDJJDHA(FGMOCDJJDHA FAGMGGJEEDO)
				: this()
			{
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				EJPGHDIKIKP = FAGMGGJEEDO.EJPGHDIKIKP;
				JLBHGKDENAJ = FAGMGGJEEDO.JLBHGKDENAJ.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as FGMOCDJJDHA);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FGMOCDJJDHA Clone()
			{
				return new FGMOCDJJDHA(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FGMOCDJJDHA()
			{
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
				if (BJHIGAPDGBP != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(BJHIGAPDGBP);
				}
				if (OHKEOBEGEHA)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteBool(OHKEOBEGEHA);
				}
				JLBHGKDENAJ.WriteTo(ref PIDKCNDGKEF, GCEKHDAEBOL);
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
				if (BJHIGAPDGBP != 0)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
				}
				if (OHKEOBEGEHA)
				{
					num ^= OHKEOBEGEHA.GetHashCode();
				}
				num ^= JLBHGKDENAJ.GetHashCode();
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
				return JsonFormatter.ToDiagnosticString(this);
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
				if (BJHIGAPDGBP != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BJHIGAPDGBP);
				}
				if (OHKEOBEGEHA)
				{
					num += 2;
				}
				num += JLBHGKDENAJ.CalculateSize(GCEKHDAEBOL);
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
						OHKEOBEGEHA = NJLELAOLJLP.ReadBool();
						break;
					case 24u:
					case 26u:
						JLBHGKDENAJ.AddEntriesFrom(ref NJLELAOLJLP, GCEKHDAEBOL);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(FGMOCDJJDHA FAGMGGJEEDO)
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
				if (OHKEOBEGEHA != FAGMGGJEEDO.OHKEOBEGEHA)
				{
					return false;
				}
				if (!JLBHGKDENAJ.Equals(FAGMGGJEEDO.JLBHGKDENAJ))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}
	}

	private static readonly MessageParser<IJEMNMAAECG> MMNJJHHIGGP = new MessageParser<IJEMNMAAECG>(() => new IJEMNMAAECG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int MIEOHHEGMIH = 1;

	private uint NAJBBPEDLOM;

	public const int BDCHKBEELKJ = 2;

	private bool BANADICKAFH;

	public const int MBKDANLEPDK = 3;

	private PAODPBGIJHF.ELBJKHKLMON GCMIOPOCHGH;

	public const int LDEDPMCNDGJ = 4;

	private PAODPBGIJHF.EPGLAMONNCE CKOGDKBLCGM;

	public const int NDKNNFPJCGP = 5;

	private static readonly FieldCodec<PAODPBGIJHF.FGMOCDJJDHA> IAOAFFGHPJC = FieldCodec.ForMessage(42u, PAODPBGIJHF.FGMOCDJJDHA.IDHIIDONIOL);

	private readonly RepeatedField<PAODPBGIJHF.FGMOCDJJDHA> JPHGHMGHKJC = new RepeatedField<PAODPBGIJHF.FGMOCDJJDHA>();

	public const int IDKKIPIBJKJ = 6;

	private static readonly FieldCodec<PAODPBGIJHF.FGMOCDJJDHA> GEHBJBKMKAA = FieldCodec.ForMessage(50u, PAODPBGIJHF.FGMOCDJJDHA.IDHIIDONIOL);

	private readonly RepeatedField<PAODPBGIJHF.FGMOCDJJDHA> GMMDFBAGNGC = new RepeatedField<PAODPBGIJHF.FGMOCDJJDHA>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<IJEMNMAAECG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkZoneReflection.Descriptor.MessageTypes.get_Item(42);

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
	public bool NKFLBLPGBGH
	{
		get
		{
			return BANADICKAFH;
		}
		set
		{
			BANADICKAFH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PAODPBGIJHF.ELBJKHKLMON NLCEOGLCJCH
	{
		get
		{
			return GCMIOPOCHGH;
		}
		set
		{
			GCMIOPOCHGH = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PAODPBGIJHF.EPGLAMONNCE BEGGJMADLDC
	{
		get
		{
			return CKOGDKBLCGM;
		}
		set
		{
			CKOGDKBLCGM = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PAODPBGIJHF.FGMOCDJJDHA> HIHNBFEPBGL => JPHGHMGHKJC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<PAODPBGIJHF.FGMOCDJJDHA> NPIHHDIACMF => GMMDFBAGNGC;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (BJHIGAPDGBP != 0)
		{
			num ^= BJHIGAPDGBP.GetHashCode();
		}
		if (NKFLBLPGBGH)
		{
			num ^= NKFLBLPGBGH.GetHashCode();
		}
		if (NLCEOGLCJCH != PAODPBGIJHF.ELBJKHKLMON.StartPoint)
		{
			num ^= NLCEOGLCJCH.GetHashCode();
		}
		if (CKOGDKBLCGM != null)
		{
			num ^= BEGGJMADLDC.GetHashCode();
		}
		num ^= JPHGHMGHKJC.GetHashCode();
		num ^= GMMDFBAGNGC.GetHashCode();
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
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as IJEMNMAAECG);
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
		if (NKFLBLPGBGH)
		{
			num += 2;
		}
		if (NLCEOGLCJCH != PAODPBGIJHF.ELBJKHKLMON.StartPoint)
		{
			num += 1 + CodedOutputStream.ComputeEnumSize((int)NLCEOGLCJCH);
		}
		if (CKOGDKBLCGM != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(BEGGJMADLDC);
		}
		num += JPHGHMGHKJC.CalculateSize(IAOAFFGHPJC);
		num += GMMDFBAGNGC.CalculateSize(GEHBJBKMKAA);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public IJEMNMAAECG(IJEMNMAAECG FAGMGGJEEDO)
		: this()
	{
		NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
		BANADICKAFH = FAGMGGJEEDO.BANADICKAFH;
		GCMIOPOCHGH = FAGMGGJEEDO.GCMIOPOCHGH;
		CKOGDKBLCGM = ((FAGMGGJEEDO.CKOGDKBLCGM != null) ? FAGMGGJEEDO.CKOGDKBLCGM.Clone() : null);
		JPHGHMGHKJC = FAGMGGJEEDO.JPHGHMGHKJC.Clone();
		GMMDFBAGNGC = FAGMGGJEEDO.GMMDFBAGNGC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(IJEMNMAAECG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.BJHIGAPDGBP != 0)
		{
			BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
		}
		if (FAGMGGJEEDO.NKFLBLPGBGH)
		{
			NKFLBLPGBGH = FAGMGGJEEDO.NKFLBLPGBGH;
		}
		if (FAGMGGJEEDO.NLCEOGLCJCH != PAODPBGIJHF.ELBJKHKLMON.StartPoint)
		{
			NLCEOGLCJCH = FAGMGGJEEDO.NLCEOGLCJCH;
		}
		if (FAGMGGJEEDO.CKOGDKBLCGM != null)
		{
			if (CKOGDKBLCGM == null)
			{
				BEGGJMADLDC = new PAODPBGIJHF.EPGLAMONNCE();
			}
			BEGGJMADLDC.MergeFrom(FAGMGGJEEDO.BEGGJMADLDC);
		}
		JPHGHMGHKJC.Add(FAGMGGJEEDO.JPHGHMGHKJC);
		GMMDFBAGNGC.Add(FAGMGGJEEDO.GMMDFBAGNGC);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(IJEMNMAAECG FAGMGGJEEDO)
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
		if (NKFLBLPGBGH != FAGMGGJEEDO.NKFLBLPGBGH)
		{
			return false;
		}
		if (NLCEOGLCJCH != FAGMGGJEEDO.NLCEOGLCJCH)
		{
			return false;
		}
		if (!object.Equals(BEGGJMADLDC, FAGMGGJEEDO.BEGGJMADLDC))
		{
			return false;
		}
		if (!JPHGHMGHKJC.Equals(FAGMGGJEEDO.JPHGHMGHKJC))
		{
			return false;
		}
		if (!GMMDFBAGNGC.Equals(FAGMGGJEEDO.GMMDFBAGNGC))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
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
		if (NKFLBLPGBGH)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteBool(NKFLBLPGBGH);
		}
		if (NLCEOGLCJCH != PAODPBGIJHF.ELBJKHKLMON.StartPoint)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteEnum((int)NLCEOGLCJCH);
		}
		if (CKOGDKBLCGM != null)
		{
			PIDKCNDGKEF.WriteRawTag(34);
			PIDKCNDGKEF.WriteMessage(BEGGJMADLDC);
		}
		JPHGHMGHKJC.WriteTo(ref PIDKCNDGKEF, IAOAFFGHPJC);
		GMMDFBAGNGC.WriteTo(ref PIDKCNDGKEF, GEHBJBKMKAA);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IJEMNMAAECG Clone()
	{
		return new IJEMNMAAECG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public IJEMNMAAECG()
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
				NKFLBLPGBGH = NJLELAOLJLP.ReadBool();
				break;
			case 24u:
				NLCEOGLCJCH = (PAODPBGIJHF.ELBJKHKLMON)NJLELAOLJLP.ReadEnum();
				break;
			case 34u:
				if (CKOGDKBLCGM == null)
				{
					BEGGJMADLDC = new PAODPBGIJHF.EPGLAMONNCE();
				}
				NJLELAOLJLP.ReadMessage(BEGGJMADLDC);
				break;
			case 42u:
				JPHGHMGHKJC.AddEntriesFrom(ref NJLELAOLJLP, IAOAFFGHPJC);
				break;
			case 50u:
				GMMDFBAGNGC.AddEntriesFrom(ref NJLELAOLJLP, GEHBJBKMKAA);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}
}
