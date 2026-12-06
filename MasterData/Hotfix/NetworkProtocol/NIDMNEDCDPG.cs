using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using ProtoObject;

public sealed class NIDMNEDCDPG : IMessage<NIDMNEDCDPG>, IMessage, IEquatable<NIDMNEDCDPG>, IDeepCloneable<NIDMNEDCDPG>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class FNFFCOIACNP
	{
		public sealed class FAKJHDOAEPO : IMessage<FAKJHDOAEPO>, IMessage, IEquatable<FAKJHDOAEPO>, IDeepCloneable<FAKJHDOAEPO>, IBufferMessage
		{
			private static readonly MessageParser<FAKJHDOAEPO> MMNJJHHIGGP = new MessageParser<FAKJHDOAEPO>(() => new FAKJHDOAEPO());

			private UnknownFieldSet KJKHBLOGOJI;

			public const int KEGGPJLAGNJ = 1;

			private static readonly FieldCodec<uint> DDKCOEOONJH = FieldCodec.ForUInt32(10u);

			private readonly RepeatedField<uint> ONLKLGKEOJO = new RepeatedField<uint>();

			public const int NPEDAOOKFKG = 2;

			private uint DCJMBCCLLFK;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<FAKJHDOAEPO> IDHIIDONIOL => MMNJJHHIGGP;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor AJBGJDMNCDO => NIDMNEDCDPG.AJBGJDMNCDO.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public RepeatedField<uint> HKIJPPHJGGG => ONLKLGKEOJO;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint EGCOAJNHLFH
			{
				get
				{
					return DCJMBCCLLFK;
				}
				set
				{
					DCJMBCCLLFK = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
			{
				ONLKLGKEOJO.WriteTo(ref PIDKCNDGKEF, DDKCOEOONJH);
				if (EGCOAJNHLFH != 0)
				{
					PIDKCNDGKEF.WriteRawTag(16);
					PIDKCNDGKEF.WriteUInt32(EGCOAJNHLFH);
				}
				if (KJKHBLOGOJI != null)
				{
					KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
					case 10u:
						ONLKLGKEOJO.AddEntriesFrom(ref NJLELAOLJLP, DDKCOEOONJH);
						break;
					case 16u:
						EGCOAJNHLFH = NJLELAOLJLP.ReadUInt32();
						break;
					}
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(FAKJHDOAEPO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO != null)
				{
					ONLKLGKEOJO.Add(FAGMGGJEEDO.ONLKLGKEOJO);
					if (FAGMGGJEEDO.EGCOAJNHLFH != 0)
					{
						EGCOAJNHLFH = FAGMGGJEEDO.EGCOAJNHLFH;
					}
					KJKHBLOGOJI = UnknownFieldSet.MergeFrom(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FAKJHDOAEPO Clone()
			{
				return new FAKJHDOAEPO(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void WriteTo(CodedOutputStream PIDKCNDGKEF)
			{
				PIDKCNDGKEF.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FAKJHDOAEPO(FAKJHDOAEPO FAGMGGJEEDO)
				: this()
			{
				ONLKLGKEOJO = FAGMGGJEEDO.ONLKLGKEOJO.Clone();
				DCJMBCCLLFK = FAGMGGJEEDO.DCJMBCCLLFK;
				KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream NJLELAOLJLP)
			{
				NJLELAOLJLP.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				num ^= ONLKLGKEOJO.GetHashCode();
				if (EGCOAJNHLFH != 0)
				{
					num ^= EGCOAJNHLFH.GetHashCode();
				}
				if (KJKHBLOGOJI != null)
				{
					num ^= KJKHBLOGOJI.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object FAGMGGJEEDO)
			{
				return Equals(FAGMGGJEEDO as FAKJHDOAEPO);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public int CalculateSize()
			{
				int num = 0;
				num += ONLKLGKEOJO.CalculateSize(DDKCOEOONJH);
				if (EGCOAJNHLFH != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(EGCOAJNHLFH);
				}
				if (KJKHBLOGOJI != null)
				{
					num += KJKHBLOGOJI.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(FAKJHDOAEPO FAGMGGJEEDO)
			{
				if (FAGMGGJEEDO == null)
				{
					return false;
				}
				if (FAGMGGJEEDO == this)
				{
					return true;
				}
				if (!ONLKLGKEOJO.Equals(FAGMGGJEEDO.ONLKLGKEOJO))
				{
					return false;
				}
				if (EGCOAJNHLFH != FAGMGGJEEDO.EGCOAJNHLFH)
				{
					return false;
				}
				return object.Equals(KJKHBLOGOJI, FAGMGGJEEDO.KJKHBLOGOJI);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public FAKJHDOAEPO()
			{
			}
		}
	}

	private static readonly MessageParser<NIDMNEDCDPG> MMNJJHHIGGP = new MessageParser<NIDMNEDCDPG>(() => new NIDMNEDCDPG());

	private UnknownFieldSet KJKHBLOGOJI;

	public const int OPOMIMPFNHI = 1;

	private uint CPMEEIPPOEH;

	public const int LHCMFEMIGNB = 2;

	private static readonly MapField<uint, FNFFCOIACNP.FAKJHDOAEPO>.Codec NHDFOHFEBGM = new MapField<uint, FNFFCOIACNP.FAKJHDOAEPO>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForMessage(18u, FNFFCOIACNP.FAKJHDOAEPO.IDHIIDONIOL), 18u);

	private readonly MapField<uint, FNFFCOIACNP.FAKJHDOAEPO> IMIPCFGNKMC = new MapField<uint, FNFFCOIACNP.FAKJHDOAEPO>();

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public static MessageParser<NIDMNEDCDPG> IDHIIDONIOL => MMNJJHHIGGP;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GunReflection.Descriptor.MessageTypes.get_Item(11);

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MOLPHLKCLKJ
	{
		get
		{
			return CPMEEIPPOEH;
		}
		set
		{
			CPMEEIPPOEH = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public MapField<uint, FNFFCOIACNP.FAKJHDOAEPO> DGFGGHDBILM => IMIPCFGNKMC;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext PIDKCNDGKEF)
	{
		if (MOLPHLKCLKJ != 0)
		{
			PIDKCNDGKEF.WriteRawTag(8);
			PIDKCNDGKEF.WriteUInt32(MOLPHLKCLKJ);
		}
		IMIPCFGNKMC.WriteTo(ref PIDKCNDGKEF, NHDFOHFEBGM);
		if (KJKHBLOGOJI != null)
		{
			KJKHBLOGOJI.WriteTo(ref PIDKCNDGKEF);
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
	public NIDMNEDCDPG()
	{
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as NIDMNEDCDPG);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NIDMNEDCDPG Clone()
	{
		return new NIDMNEDCDPG(this);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public NIDMNEDCDPG(NIDMNEDCDPG FAGMGGJEEDO)
		: this()
	{
		CPMEEIPPOEH = FAGMGGJEEDO.CPMEEIPPOEH;
		IMIPCFGNKMC = FAGMGGJEEDO.IMIPCFGNKMC.Clone();
		KJKHBLOGOJI = UnknownFieldSet.Clone(FAGMGGJEEDO.KJKHBLOGOJI);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (MOLPHLKCLKJ != 0)
		{
			num ^= MOLPHLKCLKJ.GetHashCode();
		}
		num ^= DGFGGHDBILM.GetHashCode();
		if (KJKHBLOGOJI != null)
		{
			num ^= KJKHBLOGOJI.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void MergeFrom(NIDMNEDCDPG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			if (FAGMGGJEEDO.MOLPHLKCLKJ != 0)
			{
				MOLPHLKCLKJ = FAGMGGJEEDO.MOLPHLKCLKJ;
			}
			IMIPCFGNKMC.Add(FAGMGGJEEDO.IMIPCFGNKMC);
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
				MOLPHLKCLKJ = NJLELAOLJLP.ReadUInt32();
				break;
			case 18u:
				IMIPCFGNKMC.AddEntriesFrom(ref NJLELAOLJLP, NHDFOHFEBGM);
				break;
			}
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(NIDMNEDCDPG FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (MOLPHLKCLKJ != FAGMGGJEEDO.MOLPHLKCLKJ)
		{
			return false;
		}
		if (!DGFGGHDBILM.Equals(FAGMGGJEEDO.DGFGGHDBILM))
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
		if (MOLPHLKCLKJ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MOLPHLKCLKJ);
		}
		num += IMIPCFGNKMC.CalculateSize(NHDFOHFEBGM);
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
}
