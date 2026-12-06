using System;
using System.Diagnostics;
using GF2.Data;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

public sealed class BCOMFDPNLPN : global::LINLNMOMNGG<MAJNEOBAKIG>, IMessage<BCOMFDPNLPN>, IMessage, IEquatable<BCOMFDPNLPN>, IDeepCloneable<BCOMFDPNLPN>
{
	private static readonly MessageParser<BCOMFDPNLPN> MMNJJHHIGGP = new MessageParser<BCOMFDPNLPN>(() => new BCOMFDPNLPN());

	public const int DLBKJPPCCOB = 1;

	private static readonly FieldCodec<MAJNEOBAKIG> IKCNIGOHBDJ = FieldCodec.ForMessage(10u, MAJNEOBAKIG.IDHIIDONIOL);

	private readonly RepeatedField<MAJNEOBAKIG> LOMMLHFDEBO = new RepeatedField<MAJNEOBAKIG>();

	[DebuggerNonUserCode]
	public static MessageParser<BCOMFDPNLPN> IDHIIDONIOL => MMNJJHHIGGP;

	[DebuggerNonUserCode]
	public static MessageDescriptor AJBGJDMNCDO => DarkzoneMapRoomTypeReflection.Descriptor.MessageTypes.get_Item(1);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.BGGABFNADFN => AJBGJDMNCDO;

	[DebuggerNonUserCode]
	public RepeatedField<MAJNEOBAKIG> MDOEPDEILIN => LOMMLHFDEBO;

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
	public BCOMFDPNLPN()
	{
	}

	[DebuggerNonUserCode]
	public void MergeFrom(BCOMFDPNLPN FAGMGGJEEDO)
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
	public int CalculateSize()
	{
		return 0 + LOMMLHFDEBO.CalculateSize(IKCNIGOHBDJ);
	}

	[DebuggerNonUserCode]
	public BCOMFDPNLPN Clone()
	{
		return new BCOMFDPNLPN(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object FAGMGGJEEDO)
	{
		return Equals(FAGMGGJEEDO as BCOMFDPNLPN);
	}

	[DebuggerNonUserCode]
	public bool Equals(BCOMFDPNLPN FAGMGGJEEDO)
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
	public BCOMFDPNLPN(BCOMFDPNLPN FAGMGGJEEDO)
		: this()
	{
		LOMMLHFDEBO = FAGMGGJEEDO.LOMMLHFDEBO.Clone();
	}

	public override RepeatedField<MAJNEOBAKIG> GHMPEKMPECH()
	{
		return MDOEPDEILIN;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return string.Empty;
	}
}
