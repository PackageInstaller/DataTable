using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class LCKPDPCMGEC : IMessage<LCKPDPCMGEC>, IMessage, IEquatable<LCKPDPCMGEC>, IDeepCloneable<LCKPDPCMGEC>, IBufferMessage
{
	public enum FMIKMODLPGJ
	{
		None,
		SliderValue,
		OptionId,
		ShortcutKeys
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class MHMAOJFGFPO
	{
		public sealed class MIMOAGKABLL : IMessage<MIMOAGKABLL>, IMessage, IEquatable<MIMOAGKABLL>, IDeepCloneable<MIMOAGKABLL>, IBufferMessage
		{
			private static readonly MessageParser<MIMOAGKABLL> MMNJJHHIGGP = new MessageParser<MIMOAGKABLL>(() => new MIMOAGKABLL());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int FFOIJGEGHDB = 1;

			private static readonly FieldCodec<uint> FGNPPKJKCDN = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> ALFNBHBLCEB = new RepeatedField<uint>();

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageParser<MIMOAGKABLL> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => LCKPDPCMGEC.AJBGJDMNCDO.NestedTypes.get_Item(0);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public RepeatedField<uint> NGPLBKNLJNP => ALFNBHBLCEB;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as MIMOAGKABLL);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MIMOAGKABLL Clone()
			{
				return new MIMOAGKABLL(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public MIMOAGKABLL(MIMOAGKABLL FAGMGGJEEDO)
				: this()
			{
				ALFNBHBLCEB = FAGMGGJEEDO.ALFNBHBLCEB.Clone();
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= ALFNBHBLCEB.GetHashCode();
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

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(MIMOAGKABLL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					ALFNBHBLCEB.Add(FAGMGGJEEDO.ALFNBHBLCEB);
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				ALFNBHBLCEB.WriteTo(ref PIDKCNDGKEF, FGNPPKJKCDN);
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(MIMOAGKABLL FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!ALFNBHBLCEB.Equals(FAGMGGJEEDO.ALFNBHBLCEB))
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalMergeFrom(ref ParseContext NJLELAOLJLP)
			{
				uint num;
				while ((num = NJLELAOLJLP.ReadTag()) != 0)
				{
					if (num != 8 && num != 10)
					{
						KJKHBLOGOJI = UnknownFieldSet.MergeFieldFrom(KJKHBLOGOJI, ref NJLELAOLJLP);
					}
					else
					{
						ALFNBHBLCEB.AddEntriesFrom(ref NJLELAOLJLP, FGNPPKJKCDN);
					}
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
			public MIMOAGKABLL()
			{
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += ALFNBHBLCEB.CalculateSize(FGNPPKJKCDN);
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}
		}
	}

	private static readonly MessageParser<LCKPDPCMGEC> MMNJJHHIGGP = new MessageParser<LCKPDPCMGEC>(() => new LCKPDPCMGEC());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int CGGEPHDPIMG = 1;

	public const int GIMIGMCKJIG = 2;

	public const int HOGOKLBFLEF = 3;

	private object AADOIBGMNHK;

	private FMIKMODLPGJ OCFNDDJEJFE;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<LCKPDPCMGEC> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageDescriptor AJBGJDMNCDO => DarkovDbReflection.Descriptor.MessageTypes.get_Item(46);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public float IOFPLEMOBGJ
	{
		get
		{
			if (OCFNDDJEJFE != FMIKMODLPGJ.SliderValue)
			{
				return 0f;
			}
			return (float)AADOIBGMNHK;
		}
		set
		{
			AADOIBGMNHK = value;
			OCFNDDJEJFE = FMIKMODLPGJ.SliderValue;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint CBJOFFMMNJP
	{
		get
		{
			if (OCFNDDJEJFE != FMIKMODLPGJ.OptionId)
			{
				return 0u;
			}
			return (uint)AADOIBGMNHK;
		}
		set
		{
			AADOIBGMNHK = value;
			OCFNDDJEJFE = FMIKMODLPGJ.OptionId;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MHMAOJFGFPO.MIMOAGKABLL DGIENFPNLBA
	{
		get
		{
			if (OCFNDDJEJFE != FMIKMODLPGJ.ShortcutKeys)
			{
				return null;
			}
			return (MHMAOJFGFPO.MIMOAGKABLL)AADOIBGMNHK;
		}
		set
		{
			AADOIBGMNHK = value;
			OCFNDDJEJFE = ((value != null) ? FMIKMODLPGJ.ShortcutKeys : FMIKMODLPGJ.None);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public FMIKMODLPGJ IBIIBPHPJPB => OCFNDDJEJFE;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LCKPDPCMGEC()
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
		return Equals(FAGMGGJEEDO as LCKPDPCMGEC);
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
			case 13u:
				IOFPLEMOBGJ = NJLELAOLJLP.ReadFloat();
				break;
			case 16u:
				CBJOFFMMNJP = NJLELAOLJLP.ReadUInt32();
				break;
			case 26u:
			{
				MHMAOJFGFPO.MIMOAGKABLL mIMOAGKABLL = new MHMAOJFGFPO.MIMOAGKABLL();
				if (OCFNDDJEJFE == FMIKMODLPGJ.ShortcutKeys)
				{
					mIMOAGKABLL.MergeFrom(DGIENFPNLBA);
				}
				NJLELAOLJLP.ReadMessage(mIMOAGKABLL);
				DGIENFPNLBA = mIMOAGKABLL;
				break;
			}
			}
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void CAAENNAIEPL()
	{
		OCFNDDJEJFE = FMIKMODLPGJ.None;
		AADOIBGMNHK = null;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (OCFNDDJEJFE == FMIKMODLPGJ.SliderValue)
		{
			num += 5;
		}
		if (OCFNDDJEJFE == FMIKMODLPGJ.OptionId)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(CBJOFFMMNJP);
		}
		if (OCFNDDJEJFE == FMIKMODLPGJ.ShortcutKeys)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DGIENFPNLBA);
		}
		if (KJKHBLOGOJI != null)
		{
			num += KJKHBLOGOJI.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public LCKPDPCMGEC Clone()
	{
		return new LCKPDPCMGEC(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		NJLELAOLJLP.ReadRawMessage(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public bool Equals(LCKPDPCMGEC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(IOFPLEMOBGJ, FAGMGGJEEDO.IOFPLEMOBGJ))
		{
			return false;
		}
		if (CBJOFFMMNJP != FAGMGGJEEDO.CBJOFFMMNJP)
		{
			return false;
		}
		if (!object.Equals(DGIENFPNLBA, FAGMGGJEEDO.DGIENFPNLBA))
		{
			return false;
		}
		if (IBIIBPHPJPB != FAGMGGJEEDO.IBIIBPHPJPB)
		{
			return false;
		}
		return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(LCKPDPCMGEC FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return;
		}
		switch (FAGMGGJEEDO.IBIIBPHPJPB)
		{
		case FMIKMODLPGJ.SliderValue:
			IOFPLEMOBGJ = FAGMGGJEEDO.IOFPLEMOBGJ;
			break;
		case FMIKMODLPGJ.OptionId:
			CBJOFFMMNJP = FAGMGGJEEDO.CBJOFFMMNJP;
			break;
		case FMIKMODLPGJ.ShortcutKeys:
			if (DGIENFPNLBA == null)
			{
				DGIENFPNLBA = new MHMAOJFGFPO.MIMOAGKABLL();
			}
			DGIENFPNLBA.MergeFrom(FAGMGGJEEDO.DGIENFPNLBA);
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (OCFNDDJEJFE == FMIKMODLPGJ.SliderValue)
		{
			PIDKCNDGKEF.WriteRawTag(13);
			PIDKCNDGKEF.WriteFloat(IOFPLEMOBGJ);
		}
		if (OCFNDDJEJFE == FMIKMODLPGJ.OptionId)
		{
			PIDKCNDGKEF.WriteRawTag(16);
			PIDKCNDGKEF.WriteUInt32(CBJOFFMMNJP);
		}
		if (OCFNDDJEJFE == FMIKMODLPGJ.ShortcutKeys)
		{
			PIDKCNDGKEF.WriteRawTag(26);
			PIDKCNDGKEF.WriteMessage(DGIENFPNLBA);
		}
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public LCKPDPCMGEC(LCKPDPCMGEC FAGMGGJEEDO)
		: this()
	{
		switch (FAGMGGJEEDO.IBIIBPHPJPB)
		{
		case FMIKMODLPGJ.SliderValue:
			IOFPLEMOBGJ = FAGMGGJEEDO.IOFPLEMOBGJ;
			break;
		case FMIKMODLPGJ.OptionId:
			CBJOFFMMNJP = FAGMGGJEEDO.CBJOFFMMNJP;
			break;
		case FMIKMODLPGJ.ShortcutKeys:
			DGIENFPNLBA = FAGMGGJEEDO.DGIENFPNLBA.Clone();
			break;
		}
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (OCFNDDJEJFE == FMIKMODLPGJ.SliderValue)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(IOFPLEMOBGJ);
		}
		if (OCFNDDJEJFE == FMIKMODLPGJ.OptionId)
		{
			num ^= CBJOFFMMNJP.GetHashCode();
		}
		if (OCFNDDJEJFE == FMIKMODLPGJ.ShortcutKeys)
		{
			num ^= DGIENFPNLBA.GetHashCode();
		}
		num ^= (int)OCFNDDJEJFE;
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}
}
