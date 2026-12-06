using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class DAPOMGMJBBA : IMessage<DAPOMGMJBBA>, IMessage, IEquatable<DAPOMGMJBBA>, IDeepCloneable<DAPOMGMJBBA>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class PDEOCJAHAOK
	{
		public sealed class KGBKFMDOFCC : IMessage<KGBKFMDOFCC>, IMessage, IEquatable<KGBKFMDOFCC>, IDeepCloneable<KGBKFMDOFCC>, IBufferMessage
		{
			private static readonly MessageParser<KGBKFMDOFCC> MMNJJHHIGGP = new MessageParser<KGBKFMDOFCC>(() => new KGBKFMDOFCC());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int BFPKALDKDCN = 1;

			private static readonly MapField<uint, uint>.Codec EGGCBOMLOGK = new MapField<uint, uint>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForUInt32(16u, 0u), 10u);

			private readonly MapField<uint, uint> CGLMMBAAIGL = new MapField<uint, uint>();

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<KGBKFMDOFCC> IDHIIDONIOL => MMNJJHHIGGP;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor AJBGJDMNCDO => DAPOMGMJBBA.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public MapField<uint, uint> DOAODKCFNLN => CGLMMBAAIGL;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KGBKFMDOFCC()
			{
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= DOAODKCFNLN.GetHashCode();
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
				return Equals(FAGMGGJEEDO as KGBKFMDOFCC);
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
				num += CGLMMBAAIGL.CalculateSize(EGGCBOMLOGK);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(KGBKFMDOFCC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!DOAODKCFNLN.Equals(FAGMGGJEEDO.DOAODKCFNLN))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KGBKFMDOFCC(KGBKFMDOFCC FAGMGGJEEDO)
				: this()
			{
				CGLMMBAAIGL = FAGMGGJEEDO.CGLMMBAAIGL.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
						CGLMMBAAIGL.AddEntriesFrom(ref NJLELAOLJLP, EGGCBOMLOGK);
					}
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public KGBKFMDOFCC Clone()
			{
				return new KGBKFMDOFCC(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				CGLMMBAAIGL.WriteTo(ref PIDKCNDGKEF, EGGCBOMLOGK);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(KGBKFMDOFCC FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					CGLMMBAAIGL.Add(FAGMGGJEEDO.CGLMMBAAIGL);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}
		}
	}

	private static readonly MessageParser<DAPOMGMJBBA> MMNJJHHIGGP = new MessageParser<DAPOMGMJBBA>(() => new DAPOMGMJBBA());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int AGNPGPHKLIE = 2;

	private static readonly MapField<uint, PDEOCJAHAOK.KGBKFMDOFCC>.Codec PEACOKGJPPJ = new MapField<uint, PDEOCJAHAOK.KGBKFMDOFCC>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, PDEOCJAHAOK.KGBKFMDOFCC.IDHIIDONIOL), 18u);

	private readonly MapField<uint, PDEOCJAHAOK.KGBKFMDOFCC> IMBJECEMFPI = new MapField<uint, PDEOCJAHAOK.KGBKFMDOFCC>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<DAPOMGMJBBA> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovSeasonReflection.Descriptor.MessageTypes.get_Item(5);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, PDEOCJAHAOK.KGBKFMDOFCC> OLDCFFCHHMK => IMBJECEMFPI;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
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
		return Equals(FAGMGGJEEDO as DAPOMGMJBBA);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += IMBJECEMFPI.CalculateSize(PEACOKGJPPJ);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= OLDCFFCHHMK.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(DAPOMGMJBBA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!OLDCFFCHHMK.Equals(FAGMGGJEEDO.OLDCFFCHHMK))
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
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		IMBJECEMFPI.WriteTo(ref PIDKCNDGKEF, PEACOKGJPPJ);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DAPOMGMJBBA FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			IMBJECEMFPI.Add(FAGMGGJEEDO.IMBJECEMFPI);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DAPOMGMJBBA Clone()
	{
		return new DAPOMGMJBBA(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DAPOMGMJBBA()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DAPOMGMJBBA(DAPOMGMJBBA FAGMGGJEEDO)
		: this()
	{
		IMBJECEMFPI = FAGMGGJEEDO.IMBJECEMFPI.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 18)
			{
				KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
			}
			else
			{
				IMBJECEMFPI.AddEntriesFrom(ref NJLELAOLJLP, PEACOKGJPPJ);
			}
		}
	}
}
