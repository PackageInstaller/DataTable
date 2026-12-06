using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BDHHFMIINPF : global::LINLNMOMNGG<FMIKJCHLNDK>, IMessage<BDHHFMIINPF>, IMessage, IEquatable<BDHHFMIINPF>, IDeepCloneable<BDHHFMIINPF>
{
	private static readonly MessageParser<BDHHFMIINPF> MMNJJHHIGGP = new MessageParser<BDHHFMIINPF>(() => new BDHHFMIINPF());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<FMIKJCHLNDK> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, FMIKJCHLNDK.IDHIIDONIOL);

	private readonly RepeatedField<FMIKJCHLNDK> LOMMLHFDEBO = new RepeatedField<FMIKJCHLNDK>();

	[DebuggerNonUserCode]
	public static MessageParser<BDHHFMIINPF> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => LobbyPlantAccelerateReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<FMIKJCHLNDK> MDOEPDEILIN => LOMMLHFDEBO;

	public override RepeatedField<FMIKJCHLNDK> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BDHHFMIINPF FAGMGGJEEDO)
	{
		if (FAGMGGJEEDO != null)
		{
			LOMMLHFDEBO.Add(FAGMGGJEEDO.LOMMLHFDEBO);
		}
	}

	[DebuggerNonUserCode]
	public BDHHFMIINPF(BDHHFMIINPF FAGMGGJEEDO)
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
	public BDHHFMIINPF()
	{
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		return 1 ^ LOMMLHFDEBO.GetHashCode();
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	public bool Equals(BDHHFMIINPF FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BDHHFMIINPF);
	}

	[DebuggerNonUserCode]
	public BDHHFMIINPF Clone()
	{
		return new BDHHFMIINPF(this);
	}
}
