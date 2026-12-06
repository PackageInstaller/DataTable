using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

[Obsolete]
public sealed class JPEDFOIMGAC : IMessage<JPEDFOIMGAC>, IMessage, IEquatable<JPEDFOIMGAC>, IDeepCloneable<JPEDFOIMGAC>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class AAHCEENNALK
	{
		[Obsolete]
		public sealed class KKAOMIIBDDH : IMessage<KKAOMIIBDDH>, IMessage, IEquatable<KKAOMIIBDDH>, IDeepCloneable<KKAOMIIBDDH>, IBufferMessage
		{
			private static readonly MessageParser<KKAOMIIBDDH> MMNJJHHIGGP = new MessageParser<KKAOMIIBDDH>(() => new KKAOMIIBDDH());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int GEHFPCCFMDA = 1;

			private static readonly FieldCodec<IOIPMMCFMGI> JGOIFDCPMIG = FieldCodec.ForMessage(10u, IOIPMMCFMGI.IDHIIDONIOL);

			private readonly RepeatedField<IOIPMMCFMGI> AIKOIMODFAK = new RepeatedField<IOIPMMCFMGI>();

			public const int NPKLAHMNFOC = 2;

			private uint AACEEMADAMI;

			public const int LNGMAJGMMEA = 3;

			private uint CJMNLKIMPBB;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<KKAOMIIBDDH> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => JPEDFOIMGAC.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[Obsolete]
			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<IOIPMMCFMGI> GAKDNPIEELC => AIKOIMODFAK;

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
			public void MergeFrom(KKAOMIIBDDH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					AIKOIMODFAK.Add(FAGMGGJEEDO.AIKOIMODFAK);
					if (FAGMGGJEEDO.JKENOPCEFFC != 0)
					{
						JKENOPCEFFC = FAGMGGJEEDO.JKENOPCEFFC;
					}
					if (FAGMGGJEEDO.OANIEAIJBCB != 0)
					{
						OANIEAIJBCB = FAGMGGJEEDO.OANIEAIJBCB;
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KKAOMIIBDDH Clone()
			{
				return new KKAOMIIBDDH(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KKAOMIIBDDH(KKAOMIIBDDH FAGMGGJEEDO)
				: this()
			{
				AIKOIMODFAK = FAGMGGJEEDO.AIKOIMODFAK.Clone();
				AACEEMADAMI = FAGMGGJEEDO.AACEEMADAMI;
				CJMNLKIMPBB = FAGMGGJEEDO.CJMNLKIMPBB;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(KKAOMIIBDDH FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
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
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as KKAOMIIBDDH);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= AIKOIMODFAK.GetHashCode();
				if (JKENOPCEFFC != 0)
				{
					num ^= JKENOPCEFFC.GetHashCode();
				}
				if (OANIEAIJBCB != 0)
				{
					num ^= OANIEAIJBCB.GetHashCode();
				}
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

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KKAOMIIBDDH()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += AIKOIMODFAK.CalculateSize(JGOIFDCPMIG);
				if (JKENOPCEFFC != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(JKENOPCEFFC);
				}
				if (OANIEAIJBCB != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(OANIEAIJBCB);
				}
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
						AIKOIMODFAK.AddEntriesFrom(ref NJLELAOLJLP, JGOIFDCPMIG);
						break;
					case 16u:
						JKENOPCEFFC = NJLELAOLJLP.ReadUInt32();
						break;
					case 24u:
						OANIEAIJBCB = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				AIKOIMODFAK.WriteTo(ref PIDKCNDGKEF, JGOIFDCPMIG);
				if (JKENOPCEFFC != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(JKENOPCEFFC);
				}
				if (OANIEAIJBCB != 0)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt32(OANIEAIJBCB);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}
		}
	}

	private static readonly MessageParser<JPEDFOIMGAC> MMNJJHHIGGP = new MessageParser<JPEDFOIMGAC>(() => new JPEDFOIMGAC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int DCMLIOBIKCJ = 2;

	private static readonly FieldCodec<uint> DCFLJICJFKB = FieldCodec.ForUInt32(18u);

	private readonly RepeatedField<uint> DBFCAMCCBEN = new RepeatedField<uint>();

	public const int ACCEILJAJAG = 4;

	private uint FFJMHOEGADF;

	public const int KHOOGHMJCLP = 10;

	private AAHCEENNALK.KKAOMIIBDDH EKLKMJIAOCI;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<JPEDFOIMGAC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => UavReflection.Descriptor.MessageTypes.get_Item(1);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<uint> MFCALKHLCBA => DBFCAMCCBEN;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint LEHNFJEANMJ
	{
		get
		{
			return FFJMHOEGADF;
		}
		set
		{
			FFJMHOEGADF = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	[Obsolete]
	public AAHCEENNALK.KKAOMIIBDDH JPDMBBLKAOK
	{
		get
		{
			return EKLKMJIAOCI;
		}
		set
		{
			EKLKMJIAOCI = value;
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
	public void MergeFrom(JPEDFOIMGAC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		DBFCAMCCBEN.Add(FAGMGGJEEDO.DBFCAMCCBEN);
		if (FAGMGGJEEDO.LEHNFJEANMJ != 0)
		{
			LEHNFJEANMJ = FAGMGGJEEDO.LEHNFJEANMJ;
		}
		if (FAGMGGJEEDO.EKLKMJIAOCI != null)
		{
			if (EKLKMJIAOCI == null)
			{
				JPDMBBLKAOK = new AAHCEENNALK.KKAOMIIBDDH();
			}
			JPDMBBLKAOK.MergeFrom(FAGMGGJEEDO.JPDMBBLKAOK);
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JPEDFOIMGAC Clone()
	{
		return new JPEDFOIMGAC(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= DBFCAMCCBEN.GetHashCode();
		if (LEHNFJEANMJ != 0)
		{
			num ^= LEHNFJEANMJ.GetHashCode();
		}
		if (EKLKMJIAOCI != null)
		{
			num ^= JPDMBBLKAOK.GetHashCode();
		}
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JPEDFOIMGAC);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public JPEDFOIMGAC(JPEDFOIMGAC FAGMGGJEEDO)
		: this()
	{
		DBFCAMCCBEN = FAGMGGJEEDO.DBFCAMCCBEN.Clone();
		FFJMHOEGADF = FAGMGGJEEDO.FFJMHOEGADF;
		EKLKMJIAOCI = ((FAGMGGJEEDO.EKLKMJIAOCI != null) ? FAGMGGJEEDO.EKLKMJIAOCI.Clone() : null);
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
			case 16u:
			case 18u:
				DBFCAMCCBEN.AddEntriesFrom(ref NJLELAOLJLP, DCFLJICJFKB);
				break;
			case 32u:
				LEHNFJEANMJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 82u:
				if (EKLKMJIAOCI == null)
				{
					JPDMBBLKAOK = new AAHCEENNALK.KKAOMIIBDDH();
				}
				NJLELAOLJLP.ReadMessage(JPDMBBLKAOK);
				break;
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public JPEDFOIMGAC()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += DBFCAMCCBEN.CalculateSize(DCFLJICJFKB);
		if (LEHNFJEANMJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(LEHNFJEANMJ);
		}
		if (EKLKMJIAOCI != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(JPDMBBLKAOK);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(JPEDFOIMGAC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!DBFCAMCCBEN.Equals(FAGMGGJEEDO.DBFCAMCCBEN))
		{
			return false;
		}
		if (LEHNFJEANMJ != FAGMGGJEEDO.LEHNFJEANMJ)
		{
			return false;
		}
		if (!object.Equals(JPDMBBLKAOK, FAGMGGJEEDO.JPDMBBLKAOK))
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
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		DBFCAMCCBEN.WriteTo(ref PIDKCNDGKEF, DCFLJICJFKB);
		if (LEHNFJEANMJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(32);
			PIDKCNDGKEF.WriteUInt32(LEHNFJEANMJ);
		}
		if (EKLKMJIAOCI != null)
		{
			PIDKCNDGKEF.WriteRawTag(82);
			PIDKCNDGKEF.WriteMessage(JPDMBBLKAOK);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}
}
