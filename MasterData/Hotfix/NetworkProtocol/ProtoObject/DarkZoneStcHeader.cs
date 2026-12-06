using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;

namespace ProtoObject;

public sealed class DarkZoneStcHeader : IMessage<DarkZoneStcHeader>, IMessage, IEquatable<DarkZoneStcHeader>, IDeepCloneable<DarkZoneStcHeader>, IBufferMessage
{
	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static class Types
	{
		public sealed class Index : IMessage<Index>, IMessage, IEquatable<Index>, IDeepCloneable<Index>, IBufferMessage
		{
			private static readonly MessageParser<Index> _parser = new MessageParser<Index>(() => new Index());

			private UnknownFieldSet _unknownFields;

			public const int BeginOffsetFieldNumber = 1;

			private uint beginOffset_;

			public const int LengthFieldNumber = 2;

			private uint length_;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<Index> Parser => _parser;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageDescriptor Descriptor => DarkZoneStcHeader.Descriptor.NestedTypes.get_Item(0);

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public uint BeginOffset
			{
				get
				{
					return beginOffset_;
				}
				set
				{
					beginOffset_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public uint Length
			{
				get
				{
					return length_;
				}
				set
				{
					length_ = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public Index()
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
			public Index(Index other)
				: this()
			{
				beginOffset_ = other.beginOffset_;
				length_ = other.length_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public Index Clone()
			{
				return new Index(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override bool Equals(object other)
			{
				return Equals(other as Index);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public bool Equals(Index other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (BeginOffset != other.BeginOffset)
				{
					return false;
				}
				if (Length != other.Length)
				{
					return false;
				}
				return object.Equals(_unknownFields, other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override int GetHashCode()
			{
				int num = 1;
				if (BeginOffset != 0)
				{
					num ^= BeginOffset.GetHashCode();
				}
				if (Length != 0)
				{
					num ^= Length.GetHashCode();
				}
				if (_unknownFields != null)
				{
					num ^= _unknownFields.GetHashCode();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream output)
			{
				output.WriteRawMessage(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			void IBufferMessage.InternalWriteTo(ref WriteContext output)
			{
				if (BeginOffset != 0)
				{
					output.WriteRawTag(8);
					output.WriteUInt32(BeginOffset);
				}
				if (Length != 0)
				{
					output.WriteRawTag(16);
					output.WriteUInt32(Length);
				}
				if (_unknownFields != null)
				{
					_unknownFields.WriteTo(ref output);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (BeginOffset != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(BeginOffset);
				}
				if (Length != 0)
				{
					num += 1 + CodedOutputStream.ComputeUInt32Size(Length);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(Index other)
			{
				if (other != null)
				{
					if (other.BeginOffset != 0)
					{
						BeginOffset = other.BeginOffset;
					}
					if (other.Length != 0)
					{
						Length = other.Length;
					}
					_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(CodedInputStream input)
			{
				input.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalMergeFrom(ref ParseContext input)
			{
				uint num;
				while ((num = input.ReadTag()) != 0)
				{
					switch (num)
					{
					default:
						_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
						break;
					case 8u:
						BeginOffset = input.ReadUInt32();
						break;
					case 16u:
						Length = input.ReadUInt32();
						break;
					}
				}
			}
		}

		public sealed class SlgArea : IMessage<SlgArea>, IMessage, IEquatable<SlgArea>, IDeepCloneable<SlgArea>, IBufferMessage
		{
			private static readonly MessageParser<SlgArea> _parser = new MessageParser<SlgArea>(() => new SlgArea());

			private UnknownFieldSet _unknownFields;

			public const int XminFieldNumber = 1;

			private int xmin_;

			public const int YminFieldNumber = 2;

			private int ymin_;

			public const int XmaxFieldNumber = 3;

			private int xmax_;

			public const int YmaxFieldNumber = 4;

			private int ymax_;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public static MessageParser<SlgArea> Parser => _parser;

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public static MessageDescriptor Descriptor => DarkZoneStcHeader.Descriptor.NestedTypes.get_Item(1);

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			MessageDescriptor IMessage.Descriptor => Descriptor;

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int Xmin
			{
				get
				{
					return xmin_;
				}
				set
				{
					xmin_ = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int Ymin
			{
				get
				{
					return ymin_;
				}
				set
				{
					ymin_ = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int Xmax
			{
				get
				{
					return xmax_;
				}
				set
				{
					xmax_ = value;
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int Ymax
			{
				get
				{
					return ymax_;
				}
				set
				{
					ymax_ = value;
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public SlgArea()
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
			public SlgArea(SlgArea other)
				: this()
			{
				xmin_ = other.xmin_;
				ymin_ = other.ymin_;
				xmax_ = other.xmax_;
				ymax_ = other.ymax_;
				_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public SlgArea Clone()
			{
				return new SlgArea(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override bool Equals(object other)
			{
				return Equals(other as SlgArea);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public bool Equals(SlgArea other)
			{
				if (other == null)
				{
					return false;
				}
				if (other == this)
				{
					return true;
				}
				if (Xmin != other.Xmin)
				{
					return false;
				}
				if (Ymin != other.Ymin)
				{
					return false;
				}
				if (Xmax != other.Xmax)
				{
					return false;
				}
				if (Ymax != other.Ymax)
				{
					return false;
				}
				return object.Equals(_unknownFields, other._unknownFields);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override int GetHashCode()
			{
				int num = 1;
				if (Xmin != 0)
				{
					num ^= Xmin.GetHashCode();
				}
				if (Ymin != 0)
				{
					num ^= Ymin.GetHashCode();
				}
				if (Xmax != 0)
				{
					num ^= Xmax.GetHashCode();
				}
				if (Ymax != 0)
				{
					num ^= Ymax.GetHashCode();
				}
				if (_unknownFields != null)
				{
					num ^= _unknownFields.GetHashCode();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public override string ToString()
			{
				return JsonFormatter.ToDiagnosticString(this);
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void WriteTo(CodedOutputStream output)
			{
				output.WriteRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalWriteTo(ref WriteContext output)
			{
				if (Xmin != 0)
				{
					output.WriteRawTag(8);
					output.WriteInt32(Xmin);
				}
				if (Ymin != 0)
				{
					output.WriteRawTag(16);
					output.WriteInt32(Ymin);
				}
				if (Xmax != 0)
				{
					output.WriteRawTag(24);
					output.WriteInt32(Xmax);
				}
				if (Ymax != 0)
				{
					output.WriteRawTag(32);
					output.WriteInt32(Ymax);
				}
				if (_unknownFields != null)
				{
					_unknownFields.WriteTo(ref output);
				}
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public int CalculateSize()
			{
				int num = 0;
				if (Xmin != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(Xmin);
				}
				if (Ymin != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(Ymin);
				}
				if (Xmax != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(Xmax);
				}
				if (Ymax != 0)
				{
					num += 1 + CodedOutputStream.ComputeInt32Size(Ymax);
				}
				if (_unknownFields != null)
				{
					num += _unknownFields.CalculateSize();
				}
				return num;
			}

			[GeneratedCode("protoc", null)]
			[DebuggerNonUserCode]
			public void MergeFrom(SlgArea other)
			{
				if (other != null)
				{
					if (other.Xmin != 0)
					{
						Xmin = other.Xmin;
					}
					if (other.Ymin != 0)
					{
						Ymin = other.Ymin;
					}
					if (other.Xmax != 0)
					{
						Xmax = other.Xmax;
					}
					if (other.Ymax != 0)
					{
						Ymax = other.Ymax;
					}
					_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
				}
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			public void MergeFrom(CodedInputStream input)
			{
				input.ReadRawMessage(this);
			}

			[DebuggerNonUserCode]
			[GeneratedCode("protoc", null)]
			void IBufferMessage.InternalMergeFrom(ref ParseContext input)
			{
				uint num;
				while ((num = input.ReadTag()) != 0)
				{
					switch (num)
					{
					default:
						_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
						break;
					case 8u:
						Xmin = input.ReadInt32();
						break;
					case 16u:
						Ymin = input.ReadInt32();
						break;
					case 24u:
						Xmax = input.ReadInt32();
						break;
					case 32u:
						Ymax = input.ReadInt32();
						break;
					}
				}
			}
		}
	}

	private static readonly MessageParser<DarkZoneStcHeader> _parser = new MessageParser<DarkZoneStcHeader>(() => new DarkZoneStcHeader());

	private UnknownFieldSet _unknownFields;

	public const int DistanceFieldNumber = 1;

	private uint distance_;

	public const int IndexFieldNumber = 2;

	private static readonly FieldCodec<Types.Index> _repeated_index_codec = FieldCodec.ForMessage(18u, Types.Index.Parser);

	private readonly RepeatedField<Types.Index> index_ = new RepeatedField<Types.Index>();

	public const int MaxXFieldNumber = 3;

	private uint maxX_;

	public const int MaxZFieldNumber = 4;

	private uint maxZ_;

	public const int MapCenterFieldNumber = 5;

	private DNABMEAOEPB.FDJAJEHJMLO.KJBJOPJLNPI mapCenter_;

	public const int DarkZoneFieldNumber = 10;

	private DNABMEAOEPB darkZone_;

	public const int GridDataFieldNumber = 11;

	private ByteString gridData_ = ByteString.Empty;

	public const int SlgAreaFieldNumber = 12;

	private Types.SlgArea slgArea_;

	public const int RectsFieldNumber = 13;

	private CNFDHCLMPPL rects_;

	public const int GridsDataFieldNumber = 14;

	private static readonly MapField<uint, ByteString>.Codec _map_gridsData_codec = new MapField<uint, ByteString>.Codec(FieldCodec.ForUInt32(8u, 0u), FieldCodec.ForBytes(18u, ByteString.Empty), 114u);

	private readonly MapField<uint, ByteString> gridsData_ = new MapField<uint, ByteString>();

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageParser<DarkZoneStcHeader> Parser => _parser;

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => DarkZoneReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint Distance
	{
		get
		{
			return distance_;
		}
		set
		{
			distance_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public RepeatedField<Types.Index> Index => index_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public uint MaxX
	{
		get
		{
			return maxX_;
		}
		set
		{
			maxX_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public uint MaxZ
	{
		get
		{
			return maxZ_;
		}
		set
		{
			maxZ_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DNABMEAOEPB.FDJAJEHJMLO.KJBJOPJLNPI MapCenter
	{
		get
		{
			return mapCenter_;
		}
		set
		{
			mapCenter_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DNABMEAOEPB DarkZone
	{
		get
		{
			return darkZone_;
		}
		set
		{
			darkZone_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public ByteString GridData
	{
		get
		{
			return gridData_;
		}
		set
		{
			gridData_ = ProtoPreconditions.CheckNotNull(value, "value");
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public Types.SlgArea SlgArea
	{
		get
		{
			return slgArea_;
		}
		set
		{
			slgArea_ = value;
		}
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public CNFDHCLMPPL Rects
	{
		get
		{
			return rects_;
		}
		set
		{
			rects_ = value;
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public MapField<uint, ByteString> GridsData => gridsData_;

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DarkZoneStcHeader()
	{
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public DarkZoneStcHeader(DarkZoneStcHeader other)
		: this()
	{
		distance_ = other.distance_;
		index_ = other.index_.Clone();
		maxX_ = other.maxX_;
		maxZ_ = other.maxZ_;
		mapCenter_ = ((other.mapCenter_ != null) ? other.mapCenter_.Clone() : null);
		darkZone_ = ((other.darkZone_ != null) ? other.darkZone_.Clone() : null);
		gridData_ = other.gridData_;
		slgArea_ = ((other.slgArea_ != null) ? other.slgArea_.Clone() : null);
		rects_ = ((other.rects_ != null) ? other.rects_.Clone() : null);
		gridsData_ = other.gridsData_.Clone();
		_unknownFields = UnknownFieldSet.Clone(other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public DarkZoneStcHeader Clone()
	{
		return new DarkZoneStcHeader(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public override bool Equals(object other)
	{
		return Equals(other as DarkZoneStcHeader);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public bool Equals(DarkZoneStcHeader other)
	{
		if (other == null)
		{
			return false;
		}
		if (other == this)
		{
			return true;
		}
		if (Distance != other.Distance)
		{
			return false;
		}
		if (!index_.Equals(other.index_))
		{
			return false;
		}
		if (MaxX != other.MaxX)
		{
			return false;
		}
		if (MaxZ != other.MaxZ)
		{
			return false;
		}
		if (!object.Equals(MapCenter, other.MapCenter))
		{
			return false;
		}
		if (!object.Equals(DarkZone, other.DarkZone))
		{
			return false;
		}
		if (GridData != other.GridData)
		{
			return false;
		}
		if (!object.Equals(SlgArea, other.SlgArea))
		{
			return false;
		}
		if (!object.Equals(Rects, other.Rects))
		{
			return false;
		}
		if (!GridsData.Equals(other.GridsData))
		{
			return false;
		}
		return object.Equals(_unknownFields, other._unknownFields);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override int GetHashCode()
	{
		int num = 1;
		if (Distance != 0)
		{
			num ^= Distance.GetHashCode();
		}
		num ^= index_.GetHashCode();
		if (MaxX != 0)
		{
			num ^= MaxX.GetHashCode();
		}
		if (MaxZ != 0)
		{
			num ^= MaxZ.GetHashCode();
		}
		if (mapCenter_ != null)
		{
			num ^= MapCenter.GetHashCode();
		}
		if (darkZone_ != null)
		{
			num ^= DarkZone.GetHashCode();
		}
		if (GridData.Length != 0)
		{
			num ^= GridData.GetHashCode();
		}
		if (slgArea_ != null)
		{
			num ^= SlgArea.GetHashCode();
		}
		if (rects_ != null)
		{
			num ^= Rects.GetHashCode();
		}
		num ^= GridsData.GetHashCode();
		if (_unknownFields != null)
		{
			num ^= _unknownFields.GetHashCode();
		}
		return num;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public override string ToString()
	{
		return string.Empty;
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public void WriteTo(CodedOutputStream output)
	{
		output.WriteRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalWriteTo(ref WriteContext output)
	{
		if (Distance != 0)
		{
			output.WriteRawTag(8);
			output.WriteUInt32(Distance);
		}
		index_.WriteTo(ref output, _repeated_index_codec);
		if (MaxX != 0)
		{
			output.WriteRawTag(24);
			output.WriteUInt32(MaxX);
		}
		if (MaxZ != 0)
		{
			output.WriteRawTag(32);
			output.WriteUInt32(MaxZ);
		}
		if (mapCenter_ != null)
		{
			output.WriteRawTag(42);
			output.WriteMessage(MapCenter);
		}
		if (darkZone_ != null)
		{
			output.WriteRawTag(82);
			output.WriteMessage(DarkZone);
		}
		if (GridData.Length != 0)
		{
			output.WriteRawTag(90);
			output.WriteBytes(GridData);
		}
		if (slgArea_ != null)
		{
			output.WriteRawTag(98);
			output.WriteMessage(SlgArea);
		}
		if (rects_ != null)
		{
			output.WriteRawTag(106);
			output.WriteMessage(Rects);
		}
		gridsData_.WriteTo(ref output, _map_gridsData_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(ref output);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("protoc", null)]
	public int CalculateSize()
	{
		int num = 0;
		if (Distance != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(Distance);
		}
		num += index_.CalculateSize(_repeated_index_codec);
		if (MaxX != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MaxX);
		}
		if (MaxZ != 0)
		{
			num += 1 + CodedOutputStream.ComputeUInt32Size(MaxZ);
		}
		if (mapCenter_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(MapCenter);
		}
		if (darkZone_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(DarkZone);
		}
		if (GridData.Length != 0)
		{
			num += 1 + CodedOutputStream.ComputeBytesSize(GridData);
		}
		if (slgArea_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(SlgArea);
		}
		if (rects_ != null)
		{
			num += 1 + CodedOutputStream.ComputeMessageSize(Rects);
		}
		num += gridsData_.CalculateSize(_map_gridsData_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(DarkZoneStcHeader other)
	{
		if (other == null)
		{
			return;
		}
		if (other.Distance != 0)
		{
			Distance = other.Distance;
		}
		index_.Add(other.index_);
		if (other.MaxX != 0)
		{
			MaxX = other.MaxX;
		}
		if (other.MaxZ != 0)
		{
			MaxZ = other.MaxZ;
		}
		if (other.mapCenter_ != null)
		{
			if (mapCenter_ == null)
			{
				MapCenter = new DNABMEAOEPB.FDJAJEHJMLO.KJBJOPJLNPI();
			}
			MapCenter.MergeFrom(other.MapCenter);
		}
		if (other.darkZone_ != null)
		{
			if (darkZone_ == null)
			{
				DarkZone = new DNABMEAOEPB();
			}
			DarkZone.MergeFrom(other.DarkZone);
		}
		if (other.GridData.Length != 0)
		{
			GridData = other.GridData;
		}
		if (other.slgArea_ != null)
		{
			if (slgArea_ == null)
			{
				SlgArea = new Types.SlgArea();
			}
			SlgArea.MergeFrom(other.SlgArea);
		}
		if (other.rects_ != null)
		{
			if (rects_ == null)
			{
				Rects = new CNFDHCLMPPL();
			}
			Rects.MergeFrom(other.Rects);
		}
		gridsData_.Add(other.gridsData_);
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, other._unknownFields);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream input)
	{
		input.ReadRawMessage(this);
	}

	[GeneratedCode("protoc", null)]
	[DebuggerNonUserCode]
	void IBufferMessage.InternalMergeFrom(ref ParseContext input)
	{
		uint num;
		while ((num = input.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, ref input);
				break;
			case 8u:
				Distance = input.ReadUInt32();
				break;
			case 18u:
				index_.AddEntriesFrom(ref input, _repeated_index_codec);
				break;
			case 24u:
				MaxX = input.ReadUInt32();
				break;
			case 32u:
				MaxZ = input.ReadUInt32();
				break;
			case 42u:
				if (mapCenter_ == null)
				{
					MapCenter = new DNABMEAOEPB.FDJAJEHJMLO.KJBJOPJLNPI();
				}
				input.ReadMessage(MapCenter);
				break;
			case 82u:
				if (darkZone_ == null)
				{
					DarkZone = new DNABMEAOEPB();
				}
				input.ReadMessage(DarkZone);
				break;
			case 90u:
				GridData = input.ReadBytes();
				break;
			case 98u:
				if (slgArea_ == null)
				{
					SlgArea = new Types.SlgArea();
				}
				input.ReadMessage(SlgArea);
				break;
			case 106u:
				if (rects_ == null)
				{
					Rects = new CNFDHCLMPPL();
				}
				input.ReadMessage(Rects);
				break;
			case 114u:
				gridsData_.AddEntriesFrom(ref input, _map_gridsData_codec);
				break;
			}
		}
	}
}
