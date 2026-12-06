using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class AFNBOIGJCNA : IMessage<AFNBOIGJCNA>, IMessage, IEquatable<AFNBOIGJCNA>, IDeepCloneable<AFNBOIGJCNA>, IBufferMessage, DJNHOCIIBMF
{
	public enum NIEILIDCEJD
	{
		None = 0,
		CardFlip = 6
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class ENBHJBMBDGE
	{
		public sealed class MBGPFFLJPBB : IMessage<MBGPFFLJPBB>, IMessage, IEquatable<MBGPFFLJPBB>, IDeepCloneable<MBGPFFLJPBB>, IBufferMessage
		{
			private static readonly MessageParser<MBGPFFLJPBB> MMNJJHHIGGP = new MessageParser<MBGPFFLJPBB>(() => new MBGPFFLJPBB());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OGAPKMBIPOM = 1;

			private uint CKAJPHFPLLA;

			public const int OHDLDDKACKN = 2;

			private uint OHEKKFEFIIN;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<MBGPFFLJPBB> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => AFNBOIGJCNA.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint DNGKFEIIPPF
			{
				get
				{
					return CKAJPHFPLLA;
				}
				set
				{
					CKAJPHFPLLA = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint KMJFHKHIHJC
			{
				get
				{
					return OHEKKFEFIIN;
				}
				set
				{
					OHEKKFEFIIN = value;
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
						DNGKFEIIPPF = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						KMJFHKHIHJC = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				if (DNGKFEIIPPF != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(DNGKFEIIPPF);
				}
				if (KMJFHKHIHJC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(KMJFHKHIHJC);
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
				return Equals(FAGMGGJEEDO as MBGPFFLJPBB);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MBGPFFLJPBB Clone()
			{
				return new MBGPFFLJPBB(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MBGPFFLJPBB(MBGPFFLJPBB FAGMGGJEEDO)
				: this()
			{
				CKAJPHFPLLA = FAGMGGJEEDO.CKAJPHFPLLA;
				OHEKKFEFIIN = FAGMGGJEEDO.OHEKKFEFIIN;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(MBGPFFLJPBB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (DNGKFEIIPPF != FAGMGGJEEDO.DNGKFEIIPPF)
				{
					return false;
				}
				if (KMJFHKHIHJC != FAGMGGJEEDO.KMJFHKHIHJC)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MBGPFFLJPBB()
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
				if (DNGKFEIIPPF != 0)
				{
					num ^= DNGKFEIIPPF.GetHashCode();
				}
				if (KMJFHKHIHJC != 0)
				{
					num ^= KMJFHKHIHJC.GetHashCode();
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
				if (DNGKFEIIPPF != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(DNGKFEIIPPF);
				}
				if (KMJFHKHIHJC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(KMJFHKHIHJC);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(MBGPFFLJPBB FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.DNGKFEIIPPF != 0)
					{
						DNGKFEIIPPF = FAGMGGJEEDO.DNGKFEIIPPF;
					}
					if (FAGMGGJEEDO.KMJFHKHIHJC != 0)
					{
						KMJFHKHIHJC = FAGMGGJEEDO.KMJFHKHIHJC;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}
		}
	}

	private static readonly MessageParser<AFNBOIGJCNA> MMNJJHHIGGP = new MessageParser<AFNBOIGJCNA>(() => new AFNBOIGJCNA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int PGDICCPJIMO = 1;

	private uint LEEGEFDPOFE;

	public const int LKMFBFFEDAK = 3;

	private uint JIBLHLBHOCC;

	public const int JHNFLJGMLJN = 4;

	private uint OCCELBOOKHD;

	public const int LGJGEALGIBK = 5;

	private uint JCGGNJMJEHE;

	public const int EIJDCLCEACI = 6;

	private object IPBAMDFKMMK;

	private NIEILIDCEJD MGHIEIPIEPH;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<AFNBOIGJCNA> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(144);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint GICFPAGICGE
	{
		get
		{
			return JIBLHLBHOCC;
		}
		set
		{
			JIBLHLBHOCC = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint FHGFCABIMMN
	{
		get
		{
			return OCCELBOOKHD;
		}
		set
		{
			OCCELBOOKHD = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint OOPCDMFNNIE
	{
		get
		{
			return JCGGNJMJEHE;
		}
		set
		{
			JCGGNJMJEHE = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ENBHJBMBDGE.MBGPFFLJPBB DDOLBPDKLFN
	{
		get
		{
			if (MGHIEIPIEPH != NIEILIDCEJD.CardFlip)
			{
				return null;
			}
			return (ENBHJBMBDGE.MBGPFFLJPBB)IPBAMDFKMMK;
		}
		set
		{
			IPBAMDFKMMK = value;
			MGHIEIPIEPH = ((value != null) ? NIEILIDCEJD.CardFlip : NIEILIDCEJD.None);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NIEILIDCEJD IEFGLJHAPNI => MGHIEIPIEPH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AFNBOIGJCNA Clone()
	{
		return new AFNBOIGJCNA(this);
	}

	public uint KGGCAEPMFHB()
	{
		return 22326u;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(AFNBOIGJCNA FAGMGGJEEDO)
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
		if (GICFPAGICGE != FAGMGGJEEDO.GICFPAGICGE)
		{
			return false;
		}
		if (FHGFCABIMMN != FAGMGGJEEDO.FHGFCABIMMN)
		{
			return false;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (!object.Equals(DDOLBPDKLFN, FAGMGGJEEDO.DDOLBPDKLFN))
		{
			return false;
		}
		if (IEFGLJHAPNI != FAGMGGJEEDO.IEFGLJHAPNI)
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
		if (KPHCPDGPJBC != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(KPHCPDGPJBC);
		}
		if (GICFPAGICGE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(GICFPAGICGE);
		}
		if (FHGFCABIMMN != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(FHGFCABIMMN);
		}
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		if (MGHIEIPIEPH == NIEILIDCEJD.CardFlip)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DDOLBPDKLFN);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(AFNBOIGJCNA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		if (FAGMGGJEEDO.KPHCPDGPJBC != 0)
		{
			KPHCPDGPJBC = FAGMGGJEEDO.KPHCPDGPJBC;
		}
		if (FAGMGGJEEDO.GICFPAGICGE != 0)
		{
			GICFPAGICGE = FAGMGGJEEDO.GICFPAGICGE;
		}
		if (FAGMGGJEEDO.FHGFCABIMMN != 0)
		{
			FHGFCABIMMN = FAGMGGJEEDO.FHGFCABIMMN;
		}
		if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
		{
			OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
		}
		NIEILIDCEJD nIEILIDCEJD = FAGMGGJEEDO.IEFGLJHAPNI;
		if (nIEILIDCEJD == NIEILIDCEJD.CardFlip)
		{
			if (DDOLBPDKLFN == null)
			{
				DDOLBPDKLFN = new ENBHJBMBDGE.MBGPFFLJPBB();
			}
			DDOLBPDKLFN.MergeFrom(FAGMGGJEEDO.DDOLBPDKLFN);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AFNBOIGJCNA()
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void AKOKLCPIBAD()
	{
		MGHIEIPIEPH = NIEILIDCEJD.None;
		IPBAMDFKMMK = null;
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
		if (GICFPAGICGE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteUInt32(GICFPAGICGE);
		}
		if (FHGFCABIMMN != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(FHGFCABIMMN);
		}
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(40);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		if (MGHIEIPIEPH == NIEILIDCEJD.CardFlip)
		{
			PIDKCNDGKEF.WriteRawTag(50);
			PIDKCNDGKEF.WriteMessage(DDOLBPDKLFN);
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
		return string.Empty;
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
		if (GICFPAGICGE != 0)
		{
			num ^= GICFPAGICGE.GetHashCode();
		}
		if (FHGFCABIMMN != 0)
		{
			num ^= FHGFCABIMMN.GetHashCode();
		}
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		if (MGHIEIPIEPH == NIEILIDCEJD.CardFlip)
		{
			num ^= DDOLBPDKLFN.GetHashCode();
		}
		num ^= (int)MGHIEIPIEPH;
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
		return Equals(FAGMGGJEEDO as AFNBOIGJCNA);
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
				KPHCPDGPJBC = NJLELAOLJLP.ReadUInt32();
				break;
			case 24u:
				GICFPAGICGE = NJLELAOLJLP.ReadUInt32();
				break;
			case 32u:
				FHGFCABIMMN = NJLELAOLJLP.ReadUInt32();
				break;
			case 40u:
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 50u:
			{
				ENBHJBMBDGE.MBGPFFLJPBB mBGPFFLJPBB = new ENBHJBMBDGE.MBGPFFLJPBB();
				if (MGHIEIPIEPH == NIEILIDCEJD.CardFlip)
				{
					mBGPFFLJPBB.MergeFrom(DDOLBPDKLFN);
				}
				NJLELAOLJLP.ReadMessage(mBGPFFLJPBB);
				DDOLBPDKLFN = mBGPFFLJPBB;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public AFNBOIGJCNA(AFNBOIGJCNA FAGMGGJEEDO)
		: this()
	{
		LEEGEFDPOFE = FAGMGGJEEDO.LEEGEFDPOFE;
		JIBLHLBHOCC = FAGMGGJEEDO.JIBLHLBHOCC;
		OCCELBOOKHD = FAGMGGJEEDO.OCCELBOOKHD;
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		NIEILIDCEJD nIEILIDCEJD = FAGMGGJEEDO.IEFGLJHAPNI;
		if (nIEILIDCEJD == NIEILIDCEJD.CardFlip)
		{
			DDOLBPDKLFN = FAGMGGJEEDO.DDOLBPDKLFN.Clone();
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}
}
