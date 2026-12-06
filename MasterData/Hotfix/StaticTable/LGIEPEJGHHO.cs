using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class LGIEPEJGHHO : global::LINLNMOMNGG<GMABEGALFID>, IMessage<LGIEPEJGHHO>, IMessage, IEquatable<LGIEPEJGHHO>, IDeepCloneable<LGIEPEJGHHO>
{
	private static readonly MessageParser<LGIEPEJGHHO> MMNJJHHIGGP = new MessageParser<LGIEPEJGHHO>(() => new LGIEPEJGHHO());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<GMABEGALFID> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, GMABEGALFID.IDHIIDONIOL);

	private readonly RepeatedField<GMABEGALFID> LOMMLHFDEBO = new RepeatedField<GMABEGALFID>();

	[DebuggerNonUserCode]
	public static MessageParser<LGIEPEJGHHO> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPlantDevelopReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<GMABEGALFID> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public LGIEPEJGHHO(LGIEPEJGHHO FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public bool Equals(LGIEPEJGHHO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO == null)
		{
			return false;
		}
		if (FAGMGGJEEDO == this)
		{
			return true;
		}
		if (!LOMMLHFDEBO.Equals(FAGMGGJEEDO.LOMMLHFDEBO))
		{
			return false;
		}
		return true;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public LGIEPEJGHHO()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(LGIEPEJGHHO FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream NJLELAOLJLP)
	{
		uint num;
		while ((num = NJLELAOLJLP.ReadTag()) != 0)
		{
			if (num != 10)
			{
				NJLELAOLJLP.SkipLastField();
			}
			else
			{
				LOMMLHFDEBO.AddEntriesFrom(NJLELAOLJLP, IKCNIGOHBDJ);
			}
		}
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as LGIEPEJGHHO);
	}

	[DebuggerNonUserCode]
	public LGIEPEJGHHO Clone()
	{
		return new LGIEPEJGHHO(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	public override RepeatedField<GMABEGALFID> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}
}
