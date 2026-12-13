using System;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace BlackJack.ProjectU.Protocol;

[Serializable]
public sealed class ProShareBookPictureAlbumInfo : IMessage<ProShareBookPictureAlbumInfo>, IMessage, IEquatable<ProShareBookPictureAlbumInfo>, IDeepCloneable<ProShareBookPictureAlbumInfo>
{
	private static readonly MessageParser<ProShareBookPictureAlbumInfo> _parser = new MessageParser<ProShareBookPictureAlbumInfo>(() => new ProShareBookPictureAlbumInfo());

	private UnknownFieldSet _unknownFields;

	public const int idFieldNumber = 1;

	private int id_;

	public const int UnlockedActivitysFieldNumber = 2;

	private static readonly MapField<int, bool>.Codec _map_UnlockedActivitys_codec = new MapField<int, bool>.Codec(FieldCodec.ForInt32(8u), FieldCodec.ForBool(16u), 18u);

	private readonly MapField<int, bool> UnlockedActivitys_ = new MapField<int, bool>();

	[DebuggerNonUserCode]
	public static MessageParser<ProShareBookPictureAlbumInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => CommonDefineReflection.Descriptor.MessageTypes.get_Item(388);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int id
	{
		get
		{
			return id_;
		}
		set
		{
			id_ = value;
		}
	}

	[DebuggerNonUserCode]
	public MapField<int, bool> UnlockedActivitys => UnlockedActivitys_;

	[DebuggerNonUserCode]
	public ProShareBookPictureAlbumInfo()
	{
	}

	[DebuggerNonUserCode]
	public ProShareBookPictureAlbumInfo(ProShareBookPictureAlbumInfo _1)
		: this()
	{
		id_ = _1.id_;
		UnlockedActivitys_ = _1.UnlockedActivitys_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ProShareBookPictureAlbumInfo Clone()
	{
		return new ProShareBookPictureAlbumInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ProShareBookPictureAlbumInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ProShareBookPictureAlbumInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (id != _1.id)
		{
			return false;
		}
		if (!UnlockedActivitys.Equals(_1.UnlockedActivitys))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (id != 0)
		{
			num ^= id.GetHashCode();
		}
		num ^= UnlockedActivitys.GetHashCode();
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public override string ToString()
	{
		return JsonFormatter.ToDiagnosticString(this);
	}

	[DebuggerNonUserCode]
	public void WriteTo(CodedOutputStream _1)
	{
		if (id != 0)
		{
			_1.WriteRawTag(8);
			_1.WriteInt32(id);
		}
		UnlockedActivitys_.WriteTo(_1, _map_UnlockedActivitys_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (id != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(id);
		}
		num += UnlockedActivitys_.CalculateSize(_map_UnlockedActivitys_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ProShareBookPictureAlbumInfo _1)
	{
		if (_1 != null)
		{
			if (_1.id != 0)
			{
				id = _1.id;
			}
			UnlockedActivitys_.Add(_1.UnlockedActivitys_);
			_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
		}
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream _1)
	{
		uint num;
		while ((num = _1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, _1);
				break;
			case 8u:
				id = _1.ReadInt32();
				break;
			case 18u:
				UnlockedActivitys_.AddEntriesFrom(_1, _map_UnlockedActivitys_codec);
				break;
			}
		}
	}
}
