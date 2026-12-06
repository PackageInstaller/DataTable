using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class FPOGOGFMOFP : IMessage<FPOGOGFMOFP>, IMessage, IEquatable<FPOGOGFMOFP>, IDeepCloneable<FPOGOGFMOFP>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class DNLFMLFKEKH
	{
		[Obsolete]
		public sealed class PCPJDJLMCGK : IMessage<PCPJDJLMCGK>, IMessage, IEquatable<PCPJDJLMCGK>, IDeepCloneable<PCPJDJLMCGK>, IBufferMessage
		{
			private static readonly MessageParser<PCPJDJLMCGK> MMNJJHHIGGP = new MessageParser<PCPJDJLMCGK>(() => new PCPJDJLMCGK());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int DCPNIIOJOCH = 1;

			private uint APNMEOPBCKI;

			public const int GGKFBHKANLA = 2;

			private uint ANIGEPFCIAD;

			public const int OHFIOGIAFCG = 3;

			private uint HMEGJJHHANN;

			public const int OCKGNFDNJHP = 4;

			private uint KMEPBMOJCCM;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<PCPJDJLMCGK> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => FPOGOGFMOFP.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint LPBDKLADNIF
			{
				get
				{
					return HMEGJJHHANN;
				}
				set
				{
					HMEGJJHHANN = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint JGHOMMNALCB
			{
				get
				{
					return KMEPBMOJCCM;
				}
				set
				{
					KMEPBMOJCCM = value;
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
			public PCPJDJLMCGK Clone()
			{
				return new PCPJDJLMCGK(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(PCPJDJLMCGK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.MCGAGLHLLPG != 0)
					{
						MCGAGLHLLPG = FAGMGGJEEDO.MCGAGLHLLPG;
					}
					if (FAGMGGJEEDO.CBLHHMLLKCE != 0)
					{
						CBLHHMLLKCE = FAGMGGJEEDO.CBLHHMLLKCE;
					}
					if (FAGMGGJEEDO.LPBDKLADNIF != 0)
					{
						LPBDKLADNIF = FAGMGGJEEDO.LPBDKLADNIF;
					}
					if (FAGMGGJEEDO.JGHOMMNALCB != 0)
					{
						JGHOMMNALCB = FAGMGGJEEDO.JGHOMMNALCB;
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(PCPJDJLMCGK FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (MCGAGLHLLPG != FAGMGGJEEDO.MCGAGLHLLPG)
				{
					return false;
				}
				if (CBLHHMLLKCE != FAGMGGJEEDO.CBLHHMLLKCE)
				{
					return false;
				}
				if (LPBDKLADNIF != FAGMGGJEEDO.LPBDKLADNIF)
				{
					return false;
				}
				if (JGHOMMNALCB != FAGMGGJEEDO.JGHOMMNALCB)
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
			public PCPJDJLMCGK()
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
				if (MCGAGLHLLPG != 0)
				{
					num ^= MCGAGLHLLPG.GetHashCode();
				}
				if (CBLHHMLLKCE != 0)
				{
					num ^= CBLHHMLLKCE.GetHashCode();
				}
				if (LPBDKLADNIF != 0)
				{
					num ^= LPBDKLADNIF.GetHashCode();
				}
				if (JGHOMMNALCB != 0)
				{
					num ^= JGHOMMNALCB.GetHashCode();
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
				if (MCGAGLHLLPG != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(MCGAGLHLLPG);
				}
				if (CBLHHMLLKCE != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(CBLHHMLLKCE);
				}
				if (LPBDKLADNIF != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(LPBDKLADNIF);
				}
				if (JGHOMMNALCB != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(JGHOMMNALCB);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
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
						MCGAGLHLLPG = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						CBLHHMLLKCE = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						LPBDKLADNIF = NJLELAOLJLP.ReadUInt32();
						break;
					case 32u:
						JGHOMMNALCB = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as PCPJDJLMCGK);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public PCPJDJLMCGK(PCPJDJLMCGK FAGMGGJEEDO)
				: this()
			{
				APNMEOPBCKI = FAGMGGJEEDO.APNMEOPBCKI;
				ANIGEPFCIAD = FAGMGGJEEDO.ANIGEPFCIAD;
				HMEGJJHHANN = FAGMGGJEEDO.HMEGJJHHANN;
				KMEPBMOJCCM = FAGMGGJEEDO.KMEPBMOJCCM;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (MCGAGLHLLPG != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(MCGAGLHLLPG);
				}
				if (CBLHHMLLKCE != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(CBLHHMLLKCE);
				}
				if (LPBDKLADNIF != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(LPBDKLADNIF);
				}
				if (JGHOMMNALCB != 0)
				{
					PIDKCNDGKEF.WriteRawTag(32);
					PIDKCNDGKEF.WriteUInt32(JGHOMMNALCB);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}
		}
	}

	private static readonly MessageParser<FPOGOGFMOFP> MMNJJHHIGGP = new MessageParser<FPOGOGFMOFP>(() => new FPOGOGFMOFP());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int HKLELLBJJIJ = 2;

	private Property EFNPLDPDBEL;

	public const int GEHFPCCFMDA = 3;

	private static readonly FieldCodec<DNLFMLFKEKH.PCPJDJLMCGK> JGOIFDCPMIG = FieldCodec.ForMessage(26u, DNLFMLFKEKH.PCPJDJLMCGK.IDHIIDONIOL);

	private readonly RepeatedField<DNLFMLFKEKH.PCPJDJLMCGK> AIKOIMODFAK = new RepeatedField<DNLFMLFKEKH.PCPJDJLMCGK>();

	public const int NPKLAHMNFOC = 4;

	private uint AACEEMADAMI;

	public const int LNGMAJGMMEA = 5;

	private uint CJMNLKIMPBB;

	public const int DBFDPJMFONN = 6;

	private LFDNCDBCDAB FLFLKJJNAEH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<FPOGOGFMOFP> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => BattleReflection.Descriptor.MessageTypes.get_Item(15);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public Property OPPJLAANDMD
	{
		get
		{
			return EFNPLDPDBEL;
		}
		set
		{
			EFNPLDPDBEL = value;
		}
	}

	[Obsolete]
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<DNLFMLFKEKH.PCPJDJLMCGK> GAKDNPIEELC => AIKOIMODFAK;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint JKENOPCEFFC
	{
		get
		{
			return AACEEMADAMI;
		}
		set
		{
			AACEEMADAMI = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint OANIEAIJBCB
	{
		get
		{
			return CJMNLKIMPBB;
		}
		set
		{
			CJMNLKIMPBB = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LFDNCDBCDAB FIBJGOPMPBK
	{
		get
		{
			return FLFLKJJNAEH;
		}
		set
		{
			FLFLKJJNAEH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (EFNPLDPDBEL != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(OPPJLAANDMD);
		}
		num += AIKOIMODFAK.CalculateSize(JGOIFDCPMIG);
		if (JKENOPCEFFC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(JKENOPCEFFC);
		}
		if (OANIEAIJBCB != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OANIEAIJBCB);
		}
		if (FLFLKJJNAEH != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(FIBJGOPMPBK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
	public void MergeFrom(FPOGOGFMOFP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.EFNPLDPDBEL != null)
		{
			if (EFNPLDPDBEL == null)
			{
				OPPJLAANDMD = new Property();
			}
			OPPJLAANDMD.MergeFrom(FAGMGGJEEDO.OPPJLAANDMD);
		}
		AIKOIMODFAK.Add(FAGMGGJEEDO.AIKOIMODFAK);
		if (FAGMGGJEEDO.JKENOPCEFFC != 0)
		{
			JKENOPCEFFC = FAGMGGJEEDO.JKENOPCEFFC;
		}
		if (FAGMGGJEEDO.OANIEAIJBCB != 0)
		{
			OANIEAIJBCB = FAGMGGJEEDO.OANIEAIJBCB;
		}
		if (FAGMGGJEEDO.FLFLKJJNAEH != null)
		{
			if (FLFLKJJNAEH == null)
			{
				FIBJGOPMPBK = new LFDNCDBCDAB();
			}
			FIBJGOPMPBK.MergeFrom(FAGMGGJEEDO.FIBJGOPMPBK);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FPOGOGFMOFP()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FPOGOGFMOFP Clone()
	{
		return new FPOGOGFMOFP(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (EFNPLDPDBEL != null)
		{
			PIDKCNDGKEF.WriteRawTag(18);
			PIDKCNDGKEF.WriteMessage(OPPJLAANDMD);
		}
		AIKOIMODFAK.WriteTo(ref PIDKCNDGKEF, JGOIFDCPMIG);
		if (JKENOPCEFFC != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(JKENOPCEFFC);
		}
		if (OANIEAIJBCB != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OANIEAIJBCB);
		}
		if (FLFLKJJNAEH != null)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(FIBJGOPMPBK);
		}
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
			switch (num)
			{
			default:
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
				break;
			case 18u:
				if (EFNPLDPDBEL == null)
				{
					OPPJLAANDMD = new Property();
				}
				NJLELAOLJLP.ReadMessage(OPPJLAANDMD);
				break;
			case 26u:
				AIKOIMODFAK.AddEntriesFrom(ref NJLELAOLJLP, JGOIFDCPMIG);
				break;
			case 32u:
				JKENOPCEFFC = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				OANIEAIJBCB = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
				if (FLFLKJJNAEH == null)
				{
					FIBJGOPMPBK = new LFDNCDBCDAB();
				}
				NJLELAOLJLP.ReadMessage(FIBJGOPMPBK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(FPOGOGFMOFP FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!object.Equals(OPPJLAANDMD, FAGMGGJEEDO.OPPJLAANDMD))
		{
			return false;
		}
		if (!AIKOIMODFAK.Equals(FAGMGGJEEDO.AIKOIMODFAK))
		{
			return false;
		}
		if (JKENOPCEFFC != FAGMGGJEEDO.JKENOPCEFFC)
		{
			return false;
		}
		if (OANIEAIJBCB != FAGMGGJEEDO.OANIEAIJBCB)
		{
			return false;
		}
		if (!object.Equals(FIBJGOPMPBK, FAGMGGJEEDO.FIBJGOPMPBK))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as FPOGOGFMOFP);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (EFNPLDPDBEL != null)
		{
			num ^= OPPJLAANDMD.GetHashCode();
		}
		num ^= AIKOIMODFAK.GetHashCode();
		if (JKENOPCEFFC != 0)
		{
			num ^= JKENOPCEFFC.GetHashCode();
		}
		if (OANIEAIJBCB != 0)
		{
			num ^= OANIEAIJBCB.GetHashCode();
		}
		if (FLFLKJJNAEH != null)
		{
			num ^= FIBJGOPMPBK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public FPOGOGFMOFP(FPOGOGFMOFP FAGMGGJEEDO)
		: this()
	{
		EFNPLDPDBEL = ((FAGMGGJEEDO.EFNPLDPDBEL != null) ? FAGMGGJEEDO.EFNPLDPDBEL.Clone() : null);
		AIKOIMODFAK = FAGMGGJEEDO.AIKOIMODFAK.Clone();
		AACEEMADAMI = FAGMGGJEEDO.AACEEMADAMI;
		CJMNLKIMPBB = FAGMGGJEEDO.CJMNLKIMPBB;
		FLFLKJJNAEH = ((FAGMGGJEEDO.FLFLKJJNAEH != null) ? FAGMGGJEEDO.FLFLKJJNAEH.Clone() : null);
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}
}
