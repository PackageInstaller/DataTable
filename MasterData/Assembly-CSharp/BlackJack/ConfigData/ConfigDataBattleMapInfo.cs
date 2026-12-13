using System;
using System.Collections.Generic;
using System.Diagnostics;
using BlackJack.ProjectU.Common;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using UnityEngine;

namespace BlackJack.ConfigData;

[Serializable]
public sealed class ConfigDataBattleMapInfo : IMessage<ConfigDataBattleMapInfo>, IMessage, IEquatable<ConfigDataBattleMapInfo>, IDeepCloneable<ConfigDataBattleMapInfo>
{
	private static readonly MessageParser<ConfigDataBattleMapInfo> _parser = new MessageParser<ConfigDataBattleMapInfo>(() => new ConfigDataBattleMapInfo());

	private UnknownFieldSet _unknownFields;

	public const int IDFieldNumber = 2;

	private int ID_;

	public const int WidthFieldNumber = 3;

	private int Width_;

	public const int HeightFieldNumber = 4;

	private int Height_;

	public const int AttackPosXFieldNumber = 5;

	private float AttackPosX_;

	public const int AttackPosYFieldNumber = 6;

	private float AttackPosY_;

	public const int LockBattleAngelsFieldNumber = 7;

	private static readonly FieldCodec<int> _repeated_LockBattleAngels_codec = FieldCodec.ForInt32(58u);

	private RepeatedField<int> LockBattleAngels_ = CommonFields.DefaultInts;

	public const int GridsFieldNumber = 8;

	private static readonly FieldCodec<BattleGridInfo> _repeated_Grids_codec = FieldCodec.ForMessage(66u, BattleGridInfo.Parser);

	private RepeatedField<BattleGridInfo> Grids_ = CommonFields.DefaultBattleGridInfos;

	private readonly Dictionary<int, List<int>> m_battleMapDirSetDic = new Dictionary<int, List<int>>
	{
		{
			3053301,
			new List<int> { 0, 90, 180, 270 }
		},
		{
			3023201,
			new List<int> { 0, 90, 180, 270 }
		},
		{
			3053302,
			new List<int> { 0, 90, 180, 270 }
		},
		{
			3112201,
			new List<int> { 0, 90, 180, 270 }
		}
	};

	[DebuggerNonUserCode]
	public static MessageParser<ConfigDataBattleMapInfo> Parser => _parser;

	[DebuggerNonUserCode]
	public static MessageDescriptor Descriptor => ConfigDataBattleMapInfoReflection.Descriptor.MessageTypes.get_Item(0);

	[DebuggerNonUserCode]
	MessageDescriptor IMessage.Descriptor => Descriptor;

	[DebuggerNonUserCode]
	public int ID
	{
		get
		{
			return ID_;
		}
		set
		{
			ID_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Width
	{
		get
		{
			return Width_;
		}
		set
		{
			Width_ = value;
		}
	}

	[DebuggerNonUserCode]
	public int Height
	{
		get
		{
			return Height_;
		}
		set
		{
			Height_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float AttackPosX
	{
		get
		{
			return AttackPosX_;
		}
		set
		{
			AttackPosX_ = value;
		}
	}

	[DebuggerNonUserCode]
	public float AttackPosY
	{
		get
		{
			return AttackPosY_;
		}
		set
		{
			AttackPosY_ = value;
		}
	}

	[DebuggerNonUserCode]
	public RepeatedField<int> LockBattleAngels => LockBattleAngels_;

	[DebuggerNonUserCode]
	public RepeatedField<BattleGridInfo> Grids => Grids_;

	public BattleGridInfo GetGridInfo(int _1, int _1)
	{
		if (_1 >= 0 && _1 < Width && _1 >= 0 && _1 < Height)
		{
			return Grids.get_Item(_1 + _1 * Width);
		}
		return null;
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleMapInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleMapInfo(ConfigDataBattleMapInfo _1)
		: this()
	{
		ID_ = _1.ID_;
		Width_ = _1.Width_;
		Height_ = _1.Height_;
		AttackPosX_ = _1.AttackPosX_;
		AttackPosY_ = _1.AttackPosY_;
		LockBattleAngels_ = _1.LockBattleAngels_.Clone();
		Grids_ = _1.Grids_.Clone();
		_unknownFields = UnknownFieldSet.Clone(_1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleMapInfo Clone()
	{
		return new ConfigDataBattleMapInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object _1)
	{
		return Equals(_1 as ConfigDataBattleMapInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleMapInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1 == this)
		{
			return true;
		}
		if (ID != _1.ID)
		{
			return false;
		}
		if (Width != _1.Width)
		{
			return false;
		}
		if (Height != _1.Height)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(AttackPosX, _1.AttackPosX))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(AttackPosY, _1.AttackPosY))
		{
			return false;
		}
		if (!LockBattleAngels_.Equals(_1.LockBattleAngels_))
		{
			return false;
		}
		if (!Grids_.Equals(_1.Grids_))
		{
			return false;
		}
		return object.Equals(_unknownFields, _1._unknownFields);
	}

	[DebuggerNonUserCode]
	public override int GetHashCode()
	{
		int num = 1;
		if (ID != 0)
		{
			num ^= ID.GetHashCode();
		}
		if (Width != 0)
		{
			num ^= Width.GetHashCode();
		}
		if (Height != 0)
		{
			num ^= Height.GetHashCode();
		}
		if (AttackPosX != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(AttackPosX);
		}
		if (AttackPosY != 0f)
		{
			num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(AttackPosY);
		}
		num ^= LockBattleAngels_.GetHashCode();
		num ^= Grids_.GetHashCode();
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
		if (ID != 0)
		{
			_1.WriteRawTag(16);
			_1.WriteInt32(ID);
		}
		if (Width != 0)
		{
			_1.WriteRawTag(24);
			_1.WriteInt32(Width);
		}
		if (Height != 0)
		{
			_1.WriteRawTag(32);
			_1.WriteInt32(Height);
		}
		if (AttackPosX != 0f)
		{
			_1.WriteRawTag(45);
			_1.WriteFloat(AttackPosX);
		}
		if (AttackPosY != 0f)
		{
			_1.WriteRawTag(53);
			_1.WriteFloat(AttackPosY);
		}
		LockBattleAngels_.WriteTo(_1, _repeated_LockBattleAngels_codec);
		Grids_.WriteTo(_1, _repeated_Grids_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(_1);
		}
	}

	[DebuggerNonUserCode]
	public int CalculateSize()
	{
		int num = 0;
		if (ID != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(ID);
		}
		if (Width != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Width);
		}
		if (Height != 0)
		{
			num += 1 + CodedOutputStream.ComputeInt32Size(Height);
		}
		if (AttackPosX != 0f)
		{
			num += 5;
		}
		if (AttackPosY != 0f)
		{
			num += 5;
		}
		num += LockBattleAngels_.CalculateSize(_repeated_LockBattleAngels_codec);
		num += Grids_.CalculateSize(_repeated_Grids_codec);
		if (_unknownFields != null)
		{
			num += _unknownFields.CalculateSize();
		}
		return num;
	}

	[DebuggerNonUserCode]
	public void MergeFrom(ConfigDataBattleMapInfo _1)
	{
		if (_1 == null)
		{
			return;
		}
		if (_1.ID != 0)
		{
			ID = _1.ID;
		}
		if (_1.Width != 0)
		{
			Width = _1.Width;
		}
		if (_1.Height != 0)
		{
			Height = _1.Height;
		}
		if (_1.AttackPosX != 0f)
		{
			AttackPosX = _1.AttackPosX;
		}
		if (_1.AttackPosY != 0f)
		{
			AttackPosY = _1.AttackPosY;
		}
		if (LockBattleAngels_ == CommonFields.DefaultInts)
		{
			LockBattleAngels_ = CommonFields.TempInts;
			LockBattleAngels_.Add(_1.LockBattleAngels_);
			if (LockBattleAngels_.Count != 0)
			{
				CommonFields.TempInts = new RepeatedField<int>();
			}
			else
			{
				LockBattleAngels_ = CommonFields.DefaultInts;
			}
		}
		else
		{
			LockBattleAngels_.Add(_1.LockBattleAngels_);
		}
		if (Grids_ == CommonFields.DefaultBattleGridInfos)
		{
			Grids_ = CommonFields.TempBattleGridInfos;
			Grids_.Add(_1.Grids_);
			if (Grids_.Count != 0)
			{
				CommonFields.TempBattleGridInfos = new RepeatedField<BattleGridInfo>();
			}
			else
			{
				Grids_ = CommonFields.DefaultBattleGridInfos;
			}
		}
		else
		{
			Grids_.Add(_1.Grids_);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, _1._unknownFields);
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
			case 16u:
				ID = _1.ReadInt32();
				break;
			case 24u:
				Width = _1.ReadInt32();
				break;
			case 32u:
				Height = _1.ReadInt32();
				break;
			case 45u:
				AttackPosX = _1.ReadFloat();
				break;
			case 53u:
				AttackPosY = _1.ReadFloat();
				break;
			case 56u:
			case 58u:
				if (LockBattleAngels_ == CommonFields.DefaultInts)
				{
					LockBattleAngels_ = CommonFields.TempInts;
					LockBattleAngels_.AddEntriesFrom(_1, _repeated_LockBattleAngels_codec);
					if (LockBattleAngels_.Count != 0)
					{
						CommonFields.TempInts = new RepeatedField<int>();
					}
					else
					{
						LockBattleAngels_ = CommonFields.DefaultInts;
					}
				}
				else
				{
					LockBattleAngels_.AddEntriesFrom(_1, _repeated_LockBattleAngels_codec);
				}
				break;
			case 66u:
				if (Grids_ == CommonFields.DefaultBattleGridInfos)
				{
					Grids_ = CommonFields.TempBattleGridInfos;
					Grids_.AddEntriesFrom(_1, _repeated_Grids_codec);
					if (Grids_.Count != 0)
					{
						CommonFields.TempBattleGridInfos = new RepeatedField<BattleGridInfo>();
					}
					else
					{
						Grids_ = CommonFields.DefaultBattleGridInfos;
					}
				}
				else
				{
					Grids_.AddEntriesFrom(_1, _repeated_Grids_codec);
				}
				break;
			}
		}
	}

	public BattleGridInfo GetGridFollowPos(Vector3 _1)
	{
		if (Grids == null)
		{
			return null;
		}
		foreach (BattleGridInfo grid in Grids)
		{
			if (CheckPosInGrid(grid, _1))
			{
				return grid;
			}
		}
		return null;
	}

	public Vector3 GetPosFollowGrid(int _1, int _1)
	{
		return GetPosFollowGrid2D(new Grid2D(_1, _1));
	}

	public Grid2D GetPosFollowGrid(Grid2D _1, Vector3 _1, float _1)
	{
		float f = Mathf.Atan2(_1.z, _1.x);
		Vector3 posFollowGrid2D = GetPosFollowGrid2D(_1);
		float f2 = posFollowGrid2D.x + Mathf.Cos(f) * _1;
		float f3 = posFollowGrid2D.z + Mathf.Sin(f) * _1;
		return new Grid2D(Mathf.RoundToInt(f2), Mathf.RoundToInt(f3));
	}

	public Vector3 GetPosFollowGrid2D(Grid2D _1)
	{
		float x = _1.m_x;
		float z = _1.m_y;
		float y = 0f;
		BattleGridInfo gridInfo = GetGridInfo(_1.m_x, _1.m_y);
		if (gridInfo != null)
		{
			y = GetGridRealHeight(gridInfo);
		}
		return new Vector3(x, y, z);
	}

	public Vector3 GetPosFollowGrid(BattleGridInfo _1)
	{
		float x = _1.X;
		float z = _1.Y;
		float gridRealHeight = GetGridRealHeight(_1);
		return new Vector3(x, gridRealHeight, z);
	}

	public float GetBestBattleDir(Vector3 _1)
	{
		float result = 0f;
		if (LockBattleAngels.Count > 0)
		{
			float num = Mathf.Atan2(_1.z, _1.x) * 57.29578f;
			float num2 = (num + 360f) % 360f;
			float num3 = float.MaxValue;
			foreach (int lockBattleAngel in LockBattleAngels)
			{
				if (num3 > Mathf.Abs(num2 - (float)lockBattleAngel))
				{
					num3 = Mathf.Abs(num2 - (float)lockBattleAngel);
					result = (float)lockBattleAngel - num;
				}
				if (num3 > Mathf.Abs(num2 - (float)lockBattleAngel - 360f))
				{
					num3 = Mathf.Abs(num2 - (float)lockBattleAngel - 360f);
					result = (float)lockBattleAngel - num;
				}
			}
		}
		return result;
	}

	private bool CheckPosInGrid(BattleGridInfo _1, Vector3 _1)
	{
		float num = _1.X;
		float num2 = _1.Y;
		if (_1.x > num - 0.5f && _1.x < num + 0.5f && _1.z > num2 - 0.5f && _1.z < num2 + 0.5f)
		{
			return true;
		}
		return false;
	}

	private float GetGridRealHeight(BattleGridInfo _1)
	{
		return 0f;
	}

	public Vector3 GetBattleGridOffsetValue(Grid2D _1)
	{
		return new Vector3(AttackPosX, 0f, AttackPosY);
	}
}
