using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class BHBDPGPHOPD : IMessage<BHBDPGPHOPD>, IMessage, IEquatable<BHBDPGPHOPD>, IDeepCloneable<BHBDPGPHOPD>, IBufferMessage, DJNHOCIIBMF
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class NEKKNGJMOFE
	{
		public sealed class EJFKIFFBMFH : IMessage<EJFKIFFBMFH>, IMessage, IEquatable<EJFKIFFBMFH>, IDeepCloneable<EJFKIFFBMFH>, IBufferMessage
		{
			private static readonly MessageParser<EJFKIFFBMFH> MMNJJHHIGGP = new MessageParser<EJFKIFFBMFH>(() => new EJFKIFFBMFH());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int AACMHBKCNPM = 1;

			private static readonly MapField<uint, uint>.Codec GMNOLDLCCGN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

			private readonly MapField<uint, uint> IIIKIBNAAOF = new MapField<uint, uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<EJFKIFFBMFH> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => BHBDPGPHOPD.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MapField<uint, uint> NEJLHJBCNNK => IIIKIBNAAOF;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EJFKIFFBMFH(EJFKIFFBMFH FAGMGGJEEDO)
				: this()
			{
				IIIKIBNAAOF = FAGMGGJEEDO.IIIKIBNAAOF.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= NEJLHJBCNNK.GetHashCode();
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				IIIKIBNAAOF.WriteTo(ref PIDKCNDGKEF, GMNOLDLCCGN);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(EJFKIFFBMFH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!NEJLHJBCNNK.Equals(FAGMGGJEEDO.NEJLHJBCNNK))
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
				num += IIIKIBNAAOF.CalculateSize(GMNOLDLCCGN);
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
				return Equals(FAGMGGJEEDO as EJFKIFFBMFH);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public EJFKIFFBMFH()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(EJFKIFFBMFH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					IIIKIBNAAOF.Add(FAGMGGJEEDO.IIIKIBNAAOF);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public EJFKIFFBMFH Clone()
			{
				return new EJFKIFFBMFH(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
					if (num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						IIIKIBNAAOF.AddEntriesFrom(ref NJLELAOLJLP, GMNOLDLCCGN);
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}
		}
	}

	private static readonly MessageParser<BHBDPGPHOPD> MMNJJHHIGGP = new MessageParser<BHBDPGPHOPD>(() => new BHBDPGPHOPD());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FEEMCEBBCFH = 1;

	private static readonly MapField<uint, NEKKNGJMOFE.EJFKIFFBMFH>.Codec DNAEEDCKIDB = new MapField<uint, NEKKNGJMOFE.EJFKIFFBMFH>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, NEKKNGJMOFE.EJFKIFFBMFH.IDHIIDONIOL), 10u);

	private readonly MapField<uint, NEKKNGJMOFE.EJFKIFFBMFH> KHGCFIOPGNH = new MapField<uint, NEKKNGJMOFE.EJFKIFFBMFH>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<BHBDPGPHOPD> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarReflection.Descriptor.MessageTypes.get_Item(6);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, NEKKNGJMOFE.EJFKIFFBMFH> PHNLLEAGIDP => KHGCFIOPGNH;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BHBDPGPHOPD(BHBDPGPHOPD FAGMGGJEEDO)
		: this()
	{
		KHGCFIOPGNH = FAGMGGJEEDO.KHGCFIOPGNH.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(BHBDPGPHOPD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!PHNLLEAGIDP.Equals(FAGMGGJEEDO.PHNLLEAGIDP))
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
		num += KHGCFIOPGNH.CalculateSize(DNAEEDCKIDB);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BHBDPGPHOPD);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= PHNLLEAGIDP.GetHashCode();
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

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public BHBDPGPHOPD()
	{
	}

	public uint KGGCAEPMFHB()
	{
		return 22088u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(BHBDPGPHOPD FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			KHGCFIOPGNH.Add(FAGMGGJEEDO.KHGCFIOPGNH);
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
			if (num != 10)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				KHGCFIOPGNH.AddEntriesFrom(ref NJLELAOLJLP, DNAEEDCKIDB);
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
	public BHBDPGPHOPD Clone()
	{
		return new BHBDPGPHOPD(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		KHGCFIOPGNH.WriteTo(ref PIDKCNDGKEF, DNAEEDCKIDB);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
