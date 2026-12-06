using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class PKKDMCCJEBI : IMessage<PKKDMCCJEBI>, IMessage, IEquatable<PKKDMCCJEBI>, IDeepCloneable<PKKDMCCJEBI>, IBufferMessage
{
	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static class NJOCIECLHFD
	{
		public enum DOEGKACLPGP
		{
			[OriginalName("Add")]
			Add,
			[OriginalName("Remove")]
			Remove,
			[OriginalName("Update")]
			Update
		}

		public sealed class BILCDPDAENN : IMessage<BILCDPDAENN>, IMessage, IEquatable<BILCDPDAENN>, IDeepCloneable<BILCDPDAENN>, IBufferMessage
		{
			private static readonly MessageParser<BILCDPDAENN> MMNJJHHIGGP = new MessageParser<BILCDPDAENN>(() => new BILCDPDAENN());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int OPGLOHMMIII = 1;

			private DOEGKACLPGP PCOKJCMEKPM;

			public const int AFDLJKJACPF = 2;

			private KDIKNDHONGM ENKHHFMNEDH;

			public const int MIEOHHEGMIH = 3;

			private ulong NAJBBPEDLOM;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<BILCDPDAENN> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => PKKDMCCJEBI.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public DOEGKACLPGP BDECDKOIEJO
			{
				get
				{
					return PCOKJCMEKPM;
				}
				set
				{
					PCOKJCMEKPM = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public KDIKNDHONGM JECALPKCGAH
			{
				get
				{
					return ENKHHFMNEDH;
				}
				set
				{
					ENKHHFMNEDH = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public ulong BJHIGAPDGBP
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
			public override int GetHashCode()
			{
				int num = 1;
				if (BDECDKOIEJO != DOEGKACLPGP.Add)
				{
					num ^= BDECDKOIEJO.GetHashCode();
				}
				if (ENKHHFMNEDH != null)
				{
					num ^= JECALPKCGAH.GetHashCode();
				}
				if (BJHIGAPDGBP != 0L)
				{
					num ^= BJHIGAPDGBP.GetHashCode();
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
				if (BDECDKOIEJO != DOEGKACLPGP.Add)
				{
					PIDKCNDGKEF.WriteRawTag(8);
					PIDKCNDGKEF.WriteEnum((int)BDECDKOIEJO);
				}
				if (ENKHHFMNEDH != null)
				{
					PIDKCNDGKEF.WriteRawTag(18);
					PIDKCNDGKEF.WriteMessage(JECALPKCGAH);
				}
				if (BJHIGAPDGBP != 0L)
				{
					PIDKCNDGKEF.WriteRawTag(24);
					PIDKCNDGKEF.WriteUInt64(BJHIGAPDGBP);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BILCDPDAENN(BILCDPDAENN FAGMGGJEEDO)
				: this()
			{
				PCOKJCMEKPM = FAGMGGJEEDO.PCOKJCMEKPM;
				ENKHHFMNEDH = ((FAGMGGJEEDO.ENKHHFMNEDH != null) ? FAGMGGJEEDO.ENKHHFMNEDH.Clone() : null);
				NAJBBPEDLOM = FAGMGGJEEDO.NAJBBPEDLOM;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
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
						BDECDKOIEJO = (DOEGKACLPGP)NJLELAOLJLP.ReadEnum();
						break;
					case 18u:
						if (ENKHHFMNEDH == null)
						{
							JECALPKCGAH = new KDIKNDHONGM();
						}
						NJLELAOLJLP.ReadMessage(JECALPKCGAH);
						break;
					case 24u:
						BJHIGAPDGBP = NJLELAOLJLP.ReadUInt64();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(BILCDPDAENN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return;
				}
				if (FAGMGGJEEDO.BDECDKOIEJO != DOEGKACLPGP.Add)
				{
					BDECDKOIEJO = FAGMGGJEEDO.BDECDKOIEJO;
				}
				if (FAGMGGJEEDO.ENKHHFMNEDH != null)
				{
					if (ENKHHFMNEDH == null)
					{
						JECALPKCGAH = new KDIKNDHONGM();
					}
					JECALPKCGAH.MergeFrom(FAGMGGJEEDO.JECALPKCGAH);
				}
				if (FAGMGGJEEDO.BJHIGAPDGBP != 0L)
				{
					BJHIGAPDGBP = FAGMGGJEEDO.BJHIGAPDGBP;
				}
				KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as BILCDPDAENN);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (BDECDKOIEJO != DOEGKACLPGP.Add)
				{
					num += 1 + CodedOutputStream.ComputeEnumSize((int)BDECDKOIEJO);
				}
				if (ENKHHFMNEDH != null)
				{
					num += 1 + CodedOutputStream.ComputeMessageSize(JECALPKCGAH);
				}
				if (BJHIGAPDGBP != 0L)
				{
					num += 1 + CodedOutputStream.ComputeUInt64Size(BJHIGAPDGBP);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public BILCDPDAENN()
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
			public BILCDPDAENN Clone()
			{
				return new BILCDPDAENN(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(BILCDPDAENN FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (BDECDKOIEJO != FAGMGGJEEDO.BDECDKOIEJO)
				{
					return false;
				}
				if (!object.Equals(JECALPKCGAH, FAGMGGJEEDO.JECALPKCGAH))
				{
					return false;
				}
				if (BJHIGAPDGBP != FAGMGGJEEDO.BJHIGAPDGBP)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}
		}
	}

	private static readonly MessageParser<PKKDMCCJEBI> MMNJJHHIGGP = new MessageParser<PKKDMCCJEBI>(() => new PKKDMCCJEBI());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int FACIPGPJABM = 1;

	private static readonly FieldCodec<NJOCIECLHFD.BILCDPDAENN> IFMLICHIELC = FieldCodec.ForMessage(10u, NJOCIECLHFD.BILCDPDAENN.IDHIIDONIOL);

	private readonly RepeatedField<NJOCIECLHFD.BILCDPDAENN> CHEKJLJNODP = new RepeatedField<NJOCIECLHFD.BILCDPDAENN>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<PKKDMCCJEBI> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => MonopolyReflection.Descriptor.MessageTypes.get_Item(36);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<NJOCIECLHFD.BILCDPDAENN> KIOODIGHIOJ => CHEKJLJNODP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PKKDMCCJEBI()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		num += CHEKJLJNODP.CalculateSize(IFMLICHIELC);
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		CHEKJLJNODP.WriteTo(ref PIDKCNDGKEF, IFMLICHIELC);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		num ^= CHEKJLJNODP.GetHashCode();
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
				CHEKJLJNODP.AddEntriesFrom(ref NJLELAOLJLP, IFMLICHIELC);
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public PKKDMCCJEBI Clone()
	{
		return new PKKDMCCJEBI(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		PIDKCNDGKEF.WriteRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(PKKDMCCJEBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!CHEKJLJNODP.Equals(FAGMGGJEEDO.CHEKJLJNODP))
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public PKKDMCCJEBI(PKKDMCCJEBI FAGMGGJEEDO)
		: this()
	{
		CHEKJLJNODP = FAGMGGJEEDO.CHEKJLJNODP.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as PKKDMCCJEBI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(PKKDMCCJEBI FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			CHEKJLJNODP.Add(FAGMGGJEEDO.CHEKJLJNODP);
			KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
		}
	}
}
