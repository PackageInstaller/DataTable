using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class ECMKCIGGPDL : IMessage<ECMKCIGGPDL>, IMessage, IEquatable<ECMKCIGGPDL>, IDeepCloneable<ECMKCIGGPDL>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class LJFFIHDMEGE
	{
		public sealed class DCDFAHMHFGB : IMessage<DCDFAHMHFGB>, IMessage, IEquatable<DCDFAHMHFGB>, IDeepCloneable<DCDFAHMHFGB>, IBufferMessage
		{
			private static readonly MessageParser<DCDFAHMHFGB> MMNJJHHIGGP = new MessageParser<DCDFAHMHFGB>(() => new DCDFAHMHFGB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int LOPHDPGKELC = 1;

			private EEPOMNDIFLL NEOAFFKAGNG;

			public const int FDELAJOIECE = 2;

			private NNLLOONEAJN BFPNPOCNICF;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<DCDFAHMHFGB> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => ECMKCIGGPDL.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EEPOMNDIFLL GNFCOGGNDKE
			{
				get
				{
					return NEOAFFKAGNG;
				}
				set
				{
					NEOAFFKAGNG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public NNLLOONEAJN FFAHJOPCPBL
			{
				get
				{
					return BFPNPOCNICF;
				}
				set
				{
					BFPNPOCNICF = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DCDFAHMHFGB()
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
				if (NEOAFFKAGNG != null)
				{
					num ^= GNFCOGGNDKE.GetHashCode();
				}
				if (BFPNPOCNICF != null)
				{
					num ^= FFAHJOPCPBL.GetHashCode();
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
				if (NEOAFFKAGNG != null)
				{
					PIDKCNDGKEF.WriteRawTag(10);
					PIDKCNDGKEF.WriteMessage(GNFCOGGNDKE);
				}
				if (BFPNPOCNICF != null)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(FFAHJOPCPBL);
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as DCDFAHMHFGB);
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
						if (NEOAFFKAGNG == null)
						{
							GNFCOGGNDKE = new EEPOMNDIFLL();
						}
						NJLELAOLJLP.ReadMessage(GNFCOGGNDKE);
						break;
					case 18u:
						if (BFPNPOCNICF == null)
						{
							FFAHJOPCPBL = new NNLLOONEAJN();
						}
						NJLELAOLJLP.ReadMessage(FFAHJOPCPBL);
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(DCDFAHMHFGB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!object.Equals(GNFCOGGNDKE, FAGMGGJEEDO.GNFCOGGNDKE))
				{
					return false;
				}
				if (!object.Equals(FFAHJOPCPBL, FAGMGGJEEDO.FFAHJOPCPBL))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DCDFAHMHFGB Clone()
			{
				return new DCDFAHMHFGB(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (NEOAFFKAGNG != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(GNFCOGGNDKE);
				}
				if (BFPNPOCNICF != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(FFAHJOPCPBL);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(DCDFAHMHFGB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.NEOAFFKAGNG != null)
				{
					if (NEOAFFKAGNG == null)
					{
						GNFCOGGNDKE = new EEPOMNDIFLL();
					}
					GNFCOGGNDKE.MergeFrom(FAGMGGJEEDO.GNFCOGGNDKE);
				}
				if (FAGMGGJEEDO.BFPNPOCNICF != null)
				{
					if (BFPNPOCNICF == null)
					{
						FFAHJOPCPBL = new NNLLOONEAJN();
					}
					FFAHJOPCPBL.MergeFrom(FAGMGGJEEDO.FFAHJOPCPBL);
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public DCDFAHMHFGB(DCDFAHMHFGB FAGMGGJEEDO)
				: this()
			{
				NEOAFFKAGNG = ((FAGMGGJEEDO.NEOAFFKAGNG != null) ? FAGMGGJEEDO.NEOAFFKAGNG.Clone() : null);
				BFPNPOCNICF = ((FAGMGGJEEDO.BFPNPOCNICF != null) ? FAGMGGJEEDO.BFPNPOCNICF.Clone() : null);
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}
		}
	}

	private static readonly MessageParser<ECMKCIGGPDL> MMNJJHHIGGP = new MessageParser<ECMKCIGGPDL>(() => new ECMKCIGGPDL());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LOPHDPGKELC = 1;

	private EEPOMNDIFLL NEOAFFKAGNG;

	public const int FDELAJOIECE = 2;

	private NNLLOONEAJN BFPNPOCNICF;

	public const int AGCCHIPPHDN = 3;

	private static readonly MapField<uint, LJFFIHDMEGE.DCDFAHMHFGB>.Codec HJPFPCDKODL = new MapField<uint, LJFFIHDMEGE.DCDFAHMHFGB>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, LJFFIHDMEGE.DCDFAHMHFGB.IDHIIDONIOL), 26u);

	private readonly MapField<uint, LJFFIHDMEGE.DCDFAHMHFGB> PDKHHFCKHPP = new MapField<uint, LJFFIHDMEGE.DCDFAHMHFGB>();

	public const int KPHOBIDAOGG = 4;

	private static readonly MapField<uint, LGPLLANDFDL>.Codec EJKBIBIPLBI = new MapField<uint, LGPLLANDFDL>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, LGPLLANDFDL.IDHIIDONIOL), 34u);

	private readonly MapField<uint, LGPLLANDFDL> IHFMGMBOJME = new MapField<uint, LGPLLANDFDL>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<ECMKCIGGPDL> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DbBaseReflection.Descriptor.MessageTypes.get_Item(33);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public EEPOMNDIFLL GNFCOGGNDKE
	{
		get
		{
			return NEOAFFKAGNG;
		}
		set
		{
			NEOAFFKAGNG = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public NNLLOONEAJN FFAHJOPCPBL
	{
		get
		{
			return BFPNPOCNICF;
		}
		set
		{
			BFPNPOCNICF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, LJFFIHDMEGE.DCDFAHMHFGB> HKLHFMDMOFI => PDKHHFCKHPP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, LGPLLANDFDL> AKPMAPIHLMD => IHFMGMBOJME;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (NEOAFFKAGNG != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(GNFCOGGNDKE);
		}
		if (BFPNPOCNICF != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FFAHJOPCPBL);
		}
		num += PDKHHFCKHPP.CalculateSize(HJPFPCDKODL);
		num += IHFMGMBOJME.CalculateSize(EJKBIBIPLBI);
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
				if (NEOAFFKAGNG == null)
				{
					GNFCOGGNDKE = new EEPOMNDIFLL();
				}
				NJLELAOLJLP.ReadMessage(GNFCOGGNDKE);
				break;
			case 18u:
				if (BFPNPOCNICF == null)
				{
					FFAHJOPCPBL = new NNLLOONEAJN();
				}
				NJLELAOLJLP.ReadMessage(FFAHJOPCPBL);
				break;
			case 26u:
				PDKHHFCKHPP.AddEntriesFrom(ref NJLELAOLJLP, HJPFPCDKODL);
				break;
			case 34u:
				IHFMGMBOJME.AddEntriesFrom(ref NJLELAOLJLP, EJKBIBIPLBI);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ECMKCIGGPDL()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ECMKCIGGPDL(ECMKCIGGPDL FAGMGGJEEDO)
		: this()
	{
		NEOAFFKAGNG = ((FAGMGGJEEDO.NEOAFFKAGNG != null) ? FAGMGGJEEDO.NEOAFFKAGNG.Clone() : null);
		BFPNPOCNICF = ((FAGMGGJEEDO.BFPNPOCNICF != null) ? FAGMGGJEEDO.BFPNPOCNICF.Clone() : null);
		PDKHHFCKHPP = FAGMGGJEEDO.PDKHHFCKHPP.Clone();
		IHFMGMBOJME = FAGMGGJEEDO.IHFMGMBOJME.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (NEOAFFKAGNG != null)
		{
			PIDKCNDGKEF.WriteRawTag(10);
			PIDKCNDGKEF.WriteMessage(GNFCOGGNDKE);
		}
		if (BFPNPOCNICF != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(FFAHJOPCPBL);
		}
		PDKHHFCKHPP.WriteTo(ref PIDKCNDGKEF, HJPFPCDKODL);
		IHFMGMBOJME.WriteTo(ref PIDKCNDGKEF, EJKBIBIPLBI);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public ECMKCIGGPDL Clone()
	{
		return new ECMKCIGGPDL(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(ECMKCIGGPDL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(GNFCOGGNDKE, FAGMGGJEEDO.GNFCOGGNDKE))
		{
			return false;
		}
		if (!object.Equals(FFAHJOPCPBL, FAGMGGJEEDO.FFAHJOPCPBL))
		{
			return false;
		}
		if (!HKLHFMDMOFI.Equals(FAGMGGJEEDO.HKLHFMDMOFI))
		{
			return false;
		}
		if (!AKPMAPIHLMD.Equals(FAGMGGJEEDO.AKPMAPIHLMD))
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
		if (NEOAFFKAGNG != null)
		{
			num ^= GNFCOGGNDKE.GetHashCode();
		}
		if (BFPNPOCNICF != null)
		{
			num ^= FFAHJOPCPBL.GetHashCode();
		}
		num ^= HKLHFMDMOFI.GetHashCode();
		num ^= AKPMAPIHLMD.GetHashCode();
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(ECMKCIGGPDL FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.NEOAFFKAGNG != null)
		{
			if (NEOAFFKAGNG == null)
			{
				GNFCOGGNDKE = new EEPOMNDIFLL();
			}
			GNFCOGGNDKE.MergeFrom(FAGMGGJEEDO.GNFCOGGNDKE);
		}
		if (FAGMGGJEEDO.BFPNPOCNICF != null)
		{
			if (BFPNPOCNICF == null)
			{
				FFAHJOPCPBL = new NNLLOONEAJN();
			}
			FFAHJOPCPBL.MergeFrom(FAGMGGJEEDO.FFAHJOPCPBL);
		}
		PDKHHFCKHPP.Add(FAGMGGJEEDO.PDKHHFCKHPP);
		IHFMGMBOJME.Add(FAGMGGJEEDO.IHFMGMBOJME);
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as ECMKCIGGPDL);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
