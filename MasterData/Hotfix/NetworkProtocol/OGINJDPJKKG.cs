using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoCsmsg;

public sealed class OGINJDPJKKG : IMessage<OGINJDPJKKG>, IMessage, IEquatable<OGINJDPJKKG>, IDeepCloneable<OGINJDPJKKG>, IBufferMessage, DJNHOCIIBMF
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class KPPENPGDPDN
	{
		public sealed class GAJHIJGCLKE : IMessage<GAJHIJGCLKE>, IMessage, IEquatable<GAJHIJGCLKE>, IDeepCloneable<GAJHIJGCLKE>, IBufferMessage
		{
			private static readonly MessageParser<GAJHIJGCLKE> MMNJJHHIGGP = new MessageParser<GAJHIJGCLKE>(() => new GAJHIJGCLKE());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int AACMHBKCNPM = 1;

			private static readonly MapField<uint, uint>.Codec GMNOLDLCCGN = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

			private readonly MapField<uint, uint> IIIKIBNAAOF = new MapField<uint, uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<GAJHIJGCLKE> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => OGINJDPJKKG.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MapField<uint, uint> NEJLHJBCNNK => IIIKIBNAAOF;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public GAJHIJGCLKE Clone()
			{
				return new GAJHIJGCLKE(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(GAJHIJGCLKE FAGMGGJEEDO)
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
				return Equals(FAGMGGJEEDO as GAJHIJGCLKE);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public GAJHIJGCLKE(GAJHIJGCLKE FAGMGGJEEDO)
				: this()
			{
				IIIKIBNAAOF = FAGMGGJEEDO.IIIKIBNAAOF.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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
			public GAJHIJGCLKE()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(GAJHIJGCLKE FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					IIIKIBNAAOF.Add(FAGMGGJEEDO.IIIKIBNAAOF);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}
		}
	}

	private static readonly MessageParser<OGINJDPJKKG> MMNJJHHIGGP = new MessageParser<OGINJDPJKKG>(() => new OGINJDPJKKG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FEEMCEBBCFH = 1;

	private static readonly MapField<uint, KPPENPGDPDN.GAJHIJGCLKE>.Codec DNAEEDCKIDB = new MapField<uint, KPPENPGDPDN.GAJHIJGCLKE>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, KPPENPGDPDN.GAJHIJGCLKE.IDHIIDONIOL), 10u);

	private readonly MapField<uint, KPPENPGDPDN.GAJHIJGCLKE> KHGCFIOPGNH = new MapField<uint, KPPENPGDPDN.GAJHIJGCLKE>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<OGINJDPJKKG> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => GuildWarV2Reflection.Descriptor.MessageTypes.get_Item(6);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, KPPENPGDPDN.GAJHIJGCLKE> PHNLLEAGIDP => KHGCFIOPGNH;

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
		num += KHGCFIOPGNH.CalculateSize(DNAEEDCKIDB);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public OGINJDPJKKG(OGINJDPJKKG FAGMGGJEEDO)
		: this()
	{
		KHGCFIOPGNH = FAGMGGJEEDO.KHGCFIOPGNH.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(OGINJDPJKKG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			KHGCFIOPGNH.Add(FAGMGGJEEDO.KHGCFIOPGNH);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	public uint KGGCAEPMFHB()
	{
		return 22096u;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OGINJDPJKKG Clone()
	{
		return new OGINJDPJKKG(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public OGINJDPJKKG()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(OGINJDPJKKG FAGMGGJEEDO)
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
		return Equals(FAGMGGJEEDO as OGINJDPJKKG);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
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

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}
}
