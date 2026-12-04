#define LOG_PUBLISH
using System;
using System.Reflection;
using System.Runtime.InteropServices;
using CSnap.Core;

namespace CustomGamePlay;

public static class BattleKeyInfoBaseOutputAnalysis<T> where T : BattleKeyInfoBase
{
	private static int _packetSize;

	private static int _totalCount;

	private static int _totalLen;

	private static uint _currentFrame;

	private static int _currentFrameCount;

	private static uint _maxFrame;

	private static int _maxCountOneFrame;

	public static int PacketSize
	{
		get
		{
			if (_packetSize > 0)
			{
				return _packetSize;
			}
			_packetSize = CalcValueTypeFieldSizeUntilBase(typeof(T), typeof(BattleKeyInfoBase));
			_packetSize += Marshal.SizeOf(typeof(int));
			return _packetSize;
		}
	}

	public static int TotalCount => _totalCount;

	public static int TotalLen => _totalLen;

	public static uint MaxFrame => _maxFrame;

	public static int MaxCountOneFrame => _maxCountOneFrame;

	public static int MaxLenOneFrame => _maxCountOneFrame * PacketSize;

	public static void AddCount(uint commandFrame)
	{
		_totalCount++;
		_totalLen += PacketSize;
		if (commandFrame != _currentFrame)
		{
			_currentFrame = commandFrame;
			_currentFrameCount = 0;
		}
		_currentFrameCount++;
		if (_currentFrameCount > _maxCountOneFrame)
		{
			_maxFrame = _currentFrame;
			_maxCountOneFrame = _currentFrameCount;
		}
	}

	public static string GetPacketSummary()
	{
		return $"[{typeof(T).Name}] {PacketSize}, {TotalCount}, {TotalLen}, {MaxCountOneFrame}, {MaxLenOneFrame}, {MaxFrame}";
	}

	public static string GetPacketSummaryTitle()
	{
		return "[BattleKeyInfoNotifyName] PacketSize, TotalCount, TotalLen, MaxCountOneFrame, MaxLenOneFrame, MaxFrame";
	}

	public static int CalcValueTypeFieldSizeUntilBase(Type type, Type stopBaseType)
	{
		if (type == null)
		{
			return 0;
		}
		if (stopBaseType == null)
		{
			return 0;
		}
		int num = 0;
		Type type2 = type;
		while (type2 != null && type2 != stopBaseType && type2 != typeof(object))
		{
			FieldInfo[] fields = type2.GetFields(BindingFlags.Instance | BindingFlags.Public);
			foreach (FieldInfo fieldInfo in fields)
			{
				if (!fieldInfo.IsStatic)
				{
					Type fieldType = fieldInfo.FieldType;
					if (fieldType.IsValueType)
					{
						num += GetValueTypeSize(fieldType);
					}
				}
			}
			type2 = type2.BaseType;
		}
		return num;
	}

	private static int GetValueTypeSize(Type valueType)
	{
		if (!valueType.IsValueType)
		{
			Log.Error($"Not valueType {valueType}");
			return 0;
		}
		if (valueType.IsEnum)
		{
			return Marshal.SizeOf(Enum.GetUnderlyingType(valueType));
		}
		_ = valueType.IsPrimitive;
		return Marshal.SizeOf(valueType);
	}
}
