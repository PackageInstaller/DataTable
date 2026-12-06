using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class CHKDMAFPIEH : global::LINLNMOMNGG<AMFFFIDGLBF>, IMessage<CHKDMAFPIEH>, IMessage, IEquatable<CHKDMAFPIEH>, IDeepCloneable<CHKDMAFPIEH>
{
	private static readonly MessageParser<CHKDMAFPIEH> MMNJJHHIGGP = new MessageParser<CHKDMAFPIEH>(() => new CHKDMAFPIEH());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<AMFFFIDGLBF> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, AMFFFIDGLBF.IDHIIDONIOL);

	private readonly RepeatedField<AMFFFIDGLBF> LOMMLHFDEBO = new RepeatedField<AMFFFIDGLBF>();

	[DebuggerNonUserCode]
	public static MessageParser<CHKDMAFPIEH> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => GuildSignReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<AMFFFIDGLBF> MDOEPDEILIN => LOMMLHFDEBO;

	[DebuggerNonUserCode]
	public CHKDMAFPIEH()
	{
	}

	public override RepeatedField<AMFFFIDGLBF> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CHKDMAFPIEH FAGMGGJEEDO)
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

	[DebuggerNonUserCode]
	public CHKDMAFPIEH Clone()
	{
		return new CHKDMAFPIEH(this);
	}

	[DebuggerNonUserCode]
	public CHKDMAFPIEH(CHKDMAFPIEH FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as CHKDMAFPIEH);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream PIDKCNDGKEF)
	{
		LOMMLHFDEBO.WriteTo(PIDKCNDGKEF, IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public bool Equals(CHKDMAFPIEH FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}
}
