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

	public BattleGridInfo GetGridInfo(int p1, int p2)
	{
		if (p1 >= 0 && p1 < Width && p2 >= 0 && p2 < Height)
		{
			return Grids.get_Item(p1 + p2 * Width);
		}
		return null;
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleMapInfo()
	{
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleMapInfo(ConfigDataBattleMapInfo p1)
		: this()
	{
		ID_ = p1.ID_;
		Width_ = p1.Width_;
		Height_ = p1.Height_;
		AttackPosX_ = p1.AttackPosX_;
		AttackPosY_ = p1.AttackPosY_;
		LockBattleAngels_ = p1.LockBattleAngels_.Clone();
		Grids_ = p1.Grids_.Clone();
		_unknownFields = UnknownFieldSet.Clone(p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public ConfigDataBattleMapInfo Clone()
	{
		return new ConfigDataBattleMapInfo(this);
	}

	[DebuggerNonUserCode]
	public override bool Equals(object p1)
	{
		return Equals(p1 as ConfigDataBattleMapInfo);
	}

	[DebuggerNonUserCode]
	public bool Equals(ConfigDataBattleMapInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1 == this)
		{
			return true;
		}
		if (ID != p1.ID)
		{
			return false;
		}
		if (Width != p1.Width)
		{
			return false;
		}
		if (Height != p1.Height)
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(AttackPosX, p1.AttackPosX))
		{
			return false;
		}
		if (!ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(AttackPosY, p1.AttackPosY))
		{
			return false;
		}
		if (!LockBattleAngels_.Equals(p1.LockBattleAngels_))
		{
			return false;
		}
		if (!Grids_.Equals(p1.Grids_))
		{
			return false;
		}
		return object.Equals(_unknownFields, p1._unknownFields);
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
	public void WriteTo(CodedOutputStream p1)
	{
		if (ID != 0)
		{
			p1.WriteRawTag(16);
			p1.WriteInt32(ID);
		}
		if (Width != 0)
		{
			p1.WriteRawTag(24);
			p1.WriteInt32(Width);
		}
		if (Height != 0)
		{
			p1.WriteRawTag(32);
			p1.WriteInt32(Height);
		}
		if (AttackPosX != 0f)
		{
			p1.WriteRawTag(45);
			p1.WriteFloat(AttackPosX);
		}
		if (AttackPosY != 0f)
		{
			p1.WriteRawTag(53);
			p1.WriteFloat(AttackPosY);
		}
		LockBattleAngels_.WriteTo(p1, _repeated_LockBattleAngels_codec);
		Grids_.WriteTo(p1, _repeated_Grids_codec);
		if (_unknownFields != null)
		{
			_unknownFields.WriteTo(p1);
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
	public void MergeFrom(ConfigDataBattleMapInfo p1)
	{
		if (p1 == null)
		{
			return;
		}
		if (p1.ID != 0)
		{
			ID = p1.ID;
		}
		if (p1.Width != 0)
		{
			Width = p1.Width;
		}
		if (p1.Height != 0)
		{
			Height = p1.Height;
		}
		if (p1.AttackPosX != 0f)
		{
			AttackPosX = p1.AttackPosX;
		}
		if (p1.AttackPosY != 0f)
		{
			AttackPosY = p1.AttackPosY;
		}
		if (LockBattleAngels_ == CommonFields.DefaultInts)
		{
			LockBattleAngels_ = CommonFields.TempInts;
			LockBattleAngels_.Add(p1.LockBattleAngels_);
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
			LockBattleAngels_.Add(p1.LockBattleAngels_);
		}
		if (Grids_ == CommonFields.DefaultBattleGridInfos)
		{
			Grids_ = CommonFields.TempBattleGridInfos;
			Grids_.Add(p1.Grids_);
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
			Grids_.Add(p1.Grids_);
		}
		_unknownFields = UnknownFieldSet.MergeFrom(_unknownFields, p1._unknownFields);
	}

	[DebuggerNonUserCode]
	public void MergeFrom(CodedInputStream p1)
	{
		uint num;
		while ((num = p1.ReadTag()) != 0)
		{
			switch (num)
			{
			default:
				_unknownFields = UnknownFieldSet.MergeFieldFrom(_unknownFields, p1);
				break;
			case 16u:
				ID = p1.ReadInt32();
				break;
			case 24u:
				Width = p1.ReadInt32();
				break;
			case 32u:
				Height = p1.ReadInt32();
				break;
			case 45u:
				AttackPosX = p1.ReadFloat();
				break;
			case 53u:
				AttackPosY = p1.ReadFloat();
				break;
			case 56u:
			case 58u:
				if (LockBattleAngels_ == CommonFields.DefaultInts)
				{
					LockBattleAngels_ = CommonFields.TempInts;
					LockBattleAngels_.AddEntriesFrom(p1, _repeated_LockBattleAngels_codec);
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
					LockBattleAngels_.AddEntriesFrom(p1, _repeated_LockBattleAngels_codec);
				}
				break;
			case 66u:
				if (Grids_ == CommonFields.DefaultBattleGridInfos)
				{
					Grids_ = CommonFields.TempBattleGridInfos;
					Grids_.AddEntriesFrom(p1, _repeated_Grids_codec);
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
					Grids_.AddEntriesFrom(p1, _repeated_Grids_codec);
				}
				break;
			}
		}
	}

	public BattleGridInfo GetGridFollowPos(Vector3 p1)
	{
		if (Grids == null)
		{
			return null;
		}
		foreach (BattleGridInfo grid in Grids)
		{
			if (CheckPosInGrid(grid, p1))
			{
				return grid;
			}
		}
		return null;
	}

	public Vector3 GetPosFollowGrid(int p1, int p2)
	{
		return GetPosFollowGrid2D(new Grid2D(p1, p2));
	}

	public Grid2D GetPosFollowGrid(Grid2D p1, Vector3 p2, float p3)
	{
		float f = Mathf.Atan2(p2.z, p2.x);
		Vector3 posFollowGrid2D = GetPosFollowGrid2D(p1);
		float f2 = posFollowGrid2D.x + Mathf.Cos(f) * p3;
		float f3 = posFollowGrid2D.z + Mathf.Sin(f) * p3;
		return new Grid2D(Mathf.RoundToInt(f2), Mathf.RoundToInt(f3));
	}

	public Vector3 GetPosFollowGrid2D(Grid2D p1)
	{
		float x = p1.m_x;
		float z = p1.m_y;
		float y = 0f;
		BattleGridInfo gridInfo = GetGridInfo(p1.m_x, p1.m_y);
		if (gridInfo != null)
		{
			y = GetGridRealHeight(gridInfo);
		}
		return new Vector3(x, y, z);
	}

	public Vector3 GetPosFollowGrid(BattleGridInfo p1)
	{
		float x = p1.X;
		float z = p1.Y;
		float gridRealHeight = GetGridRealHeight(p1);
		return new Vector3(x, gridRealHeight, z);
	}

	public float GetBestBattleDir(Vector3 p1)
	{
		float result = 0f;
		if (LockBattleAngels.Count > 0)
		{
			float num = Mathf.Atan2(p1.z, p1.x) * 57.29578f;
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

	private bool CheckPosInGrid(BattleGridInfo p1, Vector3 p2)
	{
		float num = p1.X;
		float num2 = p1.Y;
		if (p2.x > num - 0.5f && p2.x < num + 0.5f && p2.z > num2 - 0.5f && p2.z < num2 + 0.5f)
		{
			return true;
		}
		return false;
	}

	private float GetGridRealHeight(BattleGridInfo p1)
	{
		return 0f;
	}

	public Vector3 GetBattleGridOffsetValue(Grid2D p1)
	{
		return new Vector3(AttackPosX, 0f, AttackPosY);
	}
}
