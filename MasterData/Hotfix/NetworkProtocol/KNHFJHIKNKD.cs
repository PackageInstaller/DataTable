using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class KNHFJHIKNKD : IMessage<KNHFJHIKNKD>, IMessage, IEquatable<KNHFJHIKNKD>, IDeepCloneable<KNHFJHIKNKD>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class HEAMLGBJDOG
	{
		public sealed class IPGCJABHACE : IMessage<IPGCJABHACE>, IMessage, IEquatable<IPGCJABHACE>, IDeepCloneable<IPGCJABHACE>, IBufferMessage
		{
			private static readonly MessageParser<IPGCJABHACE> MMNJJHHIGGP = new MessageParser<IPGCJABHACE>(() => new IPGCJABHACE());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GMIJBHMMJPH = 1;

			private uint JCBGFDPAJJD;

			public const int JDAAEICCDFI = 2;

			private bool JOHKIDNFCNG;

			public const int ADGNDKGMEDM = 3;

			private long OIMEGCCDMMI;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<IPGCJABHACE> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => KNHFJHIKNKD.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint DLNMMODBIIJ
			{
				get
				{
					return JCBGFDPAJJD;
				}
				set
				{
					JCBGFDPAJJD = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool FFIPOIFKPHB
			{
				get
				{
					return JOHKIDNFCNG;
				}
				set
				{
					JOHKIDNFCNG = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public long GEEAMAIHJJE
			{
				get
				{
					return OIMEGCCDMMI;
				}
				set
				{
					OIMEGCCDMMI = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as IPGCJABHACE);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IPGCJABHACE(IPGCJABHACE FAGMGGJEEDO)
				: this()
			{
				JCBGFDPAJJD = FAGMGGJEEDO.JCBGFDPAJJD;
				JOHKIDNFCNG = FAGMGGJEEDO.JOHKIDNFCNG;
				OIMEGCCDMMI = FAGMGGJEEDO.OIMEGCCDMMI;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(IPGCJABHACE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					if (FAGMGGJEEDO.DLNMMODBIIJ != 0)
					{
						DLNMMODBIIJ = FAGMGGJEEDO.DLNMMODBIIJ;
					}
					if (FAGMGGJEEDO.FFIPOIFKPHB)
					{
						FFIPOIFKPHB = FAGMGGJEEDO.FFIPOIFKPHB;
					}
					if (FAGMGGJEEDO.GEEAMAIHJJE != 0L)
					{
						GEEAMAIHJJE = FAGMGGJEEDO.GEEAMAIHJJE;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public IPGCJABHACE Clone()
			{
				return new IPGCJABHACE(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(IPGCJABHACE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (DLNMMODBIIJ != FAGMGGJEEDO.DLNMMODBIIJ)
				{
					return false;
				}
				if (FFIPOIFKPHB != FAGMGGJEEDO.FFIPOIFKPHB)
				{
					return false;
				}
				if (GEEAMAIHJJE != FAGMGGJEEDO.GEEAMAIHJJE)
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
				if (DLNMMODBIIJ != 0)
				{
					num ^= DLNMMODBIIJ.GetHashCode();
				}
				if (FFIPOIFKPHB)
				{
					num ^= FFIPOIFKPHB.GetHashCode();
				}
				if (GEEAMAIHJJE != 0L)
				{
					num ^= GEEAMAIHJJE.GetHashCode();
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
				if (DLNMMODBIIJ != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(DLNMMODBIIJ);
				}
				if (FFIPOIFKPHB)
				{
					num += 2;
				}
				if (GEEAMAIHJJE != 0L)
				{
					num += 1 + CodedOutputStream.ComputeInt64Size(GEEAMAIHJJE);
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public IPGCJABHACE()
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
						DLNMMODBIIJ = NJLELAOLJLP.ReadUInt32();
						break;
					case 16u:
						FFIPOIFKPHB = NJLELAOLJLP.ReadBool();
						break;
					case 24u:
						GEEAMAIHJJE = NJLELAOLJLP.ReadInt64();
						break;
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				if (DLNMMODBIIJ != 0)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteUInt32(DLNMMODBIIJ);
				}
				if (FFIPOIFKPHB)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteBool(FFIPOIFKPHB);
				}
				if (GEEAMAIHJJE != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteInt64(GEEAMAIHJJE);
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}
		}
	}

	private static readonly MessageParser<KNHFJHIKNKD> MMNJJHHIGGP = new MessageParser<KNHFJHIKNKD>(() => new KNHFJHIKNKD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int LGJGEALGIBK = 1;

	private uint JCGGNJMJEHE;

	public const int BLPLAKFCNCO = 2;

	private static readonly MapField<uint, HEAMLGBJDOG.IPGCJABHACE>.Codec BIJHLGEELCB = new MapField<uint, HEAMLGBJDOG.IPGCJABHACE>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, HEAMLGBJDOG.IPGCJABHACE.IDHIIDONIOL), 18u);

	private readonly MapField<uint, HEAMLGBJDOG.IPGCJABHACE> KLAGOBCNFDL = new MapField<uint, HEAMLGBJDOG.IPGCJABHACE>();

	public const int FFGIHIFFNOJ = 3;

	private bool GDIKNNCCEIL;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<KNHFJHIKNKD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => ActivityReflection.Descriptor.MessageTypes.get_Item(9);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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
	public MapField<uint, HEAMLGBJDOG.IPGCJABHACE> EGBEIKFJMBO => KLAGOBCNFDL;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool NNIKAOEECJD
	{
		get
		{
			return GDIKNNCCEIL;
		}
		set
		{
			GDIKNNCCEIL = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OOPCDMFNNIE != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(OOPCDMFNNIE);
		}
		KLAGOBCNFDL.WriteTo(ref PIDKCNDGKEF, BIJHLGEELCB);
		if (NNIKAOEECJD)
		{
			PIDKCNDGKEF.WriteRawTag(24);
			PIDKCNDGKEF.WriteBool(NNIKAOEECJD);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KNHFJHIKNKD Clone()
	{
		return new KNHFJHIKNKD(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(KNHFJHIKNKD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (OOPCDMFNNIE != FAGMGGJEEDO.OOPCDMFNNIE)
		{
			return false;
		}
		if (!EGBEIKFJMBO.Equals(FAGMGGJEEDO.EGBEIKFJMBO))
		{
			return false;
		}
		if (NNIKAOEECJD != FAGMGGJEEDO.NNIKAOEECJD)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OOPCDMFNNIE != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(OOPCDMFNNIE);
		}
		num += KLAGOBCNFDL.CalculateSize(BIJHLGEELCB);
		if (NNIKAOEECJD)
		{
			num += 2;
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (OOPCDMFNNIE != 0)
		{
			num ^= OOPCDMFNNIE.GetHashCode();
		}
		num ^= EGBEIKFJMBO.GetHashCode();
		if (NNIKAOEECJD)
		{
			num ^= NNIKAOEECJD.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(KNHFJHIKNKD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.OOPCDMFNNIE != 0)
			{
				OOPCDMFNNIE = FAGMGGJEEDO.OOPCDMFNNIE;
			}
			KLAGOBCNFDL.Add(FAGMGGJEEDO.KLAGOBCNFDL);
			if (FAGMGGJEEDO.NNIKAOEECJD)
			{
				NNIKAOEECJD = FAGMGGJEEDO.NNIKAOEECJD;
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
				OOPCDMFNNIE = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				KLAGOBCNFDL.AddEntriesFrom(ref NJLELAOLJLP, BIJHLGEELCB);
				break;
			case 24u:
				NNIKAOEECJD = NJLELAOLJLP.ReadBool();
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public KNHFJHIKNKD()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public KNHFJHIKNKD(KNHFJHIKNKD FAGMGGJEEDO)
		: this()
	{
		JCGGNJMJEHE = FAGMGGJEEDO.JCGGNJMJEHE;
		KLAGOBCNFDL = FAGMGGJEEDO.KLAGOBCNFDL.Clone();
		GDIKNNCCEIL = FAGMGGJEEDO.GDIKNNCCEIL;
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as KNHFJHIKNKD);
	}
}
