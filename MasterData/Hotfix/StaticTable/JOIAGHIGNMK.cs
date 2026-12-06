using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class JOIAGHIGNMK : global::LINLNMOMNGG<IMDCFPIGEAC>, IMessage<JOIAGHIGNMK>, IMessage, IEquatable<JOIAGHIGNMK>, IDeepCloneable<JOIAGHIGNMK>
{
	private static readonly MessageParser<JOIAGHIGNMK> MMNJJHHIGGP = new MessageParser<JOIAGHIGNMK>(() => new JOIAGHIGNMK());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<IMDCFPIGEAC> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, IMDCFPIGEAC.IDHIIDONIOL);

	private readonly RepeatedField<IMDCFPIGEAC> LOMMLHFDEBO = new RepeatedField<IMDCFPIGEAC>();

	[DebuggerNonUserCode]
	public static MessageParser<JOIAGHIGNMK> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneMinimapV2Reflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<IMDCFPIGEAC> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public JOIAGHIGNMK Clone()
	{
		return new JOIAGHIGNMK(this);
	}

	public override RepeatedField<IMDCFPIGEAC> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public JOIAGHIGNMK(JOIAGHIGNMK FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public bool Equals(JOIAGHIGNMK FAGMGGJEEDO)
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
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as JOIAGHIGNMK);
	}

	[DebuggerNonUserCode]
	public JOIAGHIGNMK()
	{
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public void MergeFrom(JOIAGHIGNMK FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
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
}
