using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CSnap.Core;
using CSnap.Math;

namespace CustomGamePlay;

public class CoinScoreDataAnalysis
{
	private Dictionary<uint, Dictionary<uint, uint>> m_TeamExpTimeRecord = new Dictionary<uint, Dictionary<uint, uint>>();

	private Dictionary<uint, Dictionary<EExpObtainChannel, uint>> m_TeamExpWayRecord = new Dictionary<uint, Dictionary<EExpObtainChannel, uint>>();

	private Dictionary<uint, Dictionary<uint, uint>> m_PlayerCoinTimeRecord = new Dictionary<uint, Dictionary<uint, uint>>();

	private Dictionary<uint, Dictionary<EEnterBackPackWay, uint>> m_PlayerCoinWayRecord = new Dictionary<uint, Dictionary<EEnterBackPackWay, uint>>();

	private Dictionary<uint, uint> m_TeamCoinTotalObtain = new Dictionary<uint, uint>();

	public void Reset()
	{
		m_TeamExpTimeRecord?.Clear();
		m_TeamExpWayRecord?.Clear();
		m_PlayerCoinTimeRecord?.Clear();
		m_PlayerCoinWayRecord?.Clear();
	}

	public string GetTeamExpObtainRecord(World world, uint groupId, string separatorMidStr = ":", string separatorAddStr = ",")
	{
		StringBuilder stringBuilder = new StringBuilder();
		uint num = (uint)math.ceil(world.CommandFrameTime / 60f);
		m_TeamExpTimeRecord.TryGetValue(groupId, out Dictionary<uint, uint> value);
		for (uint num2 = 1u; num2 <= num; num2++)
		{
			if (stringBuilder.Length > 0)
			{
				stringBuilder.Append(separatorAddStr);
			}
			stringBuilder.Append(num2);
			stringBuilder.Append(separatorMidStr);
			if (value != null && value.TryGetValue(num2, out var value2))
			{
				stringBuilder.Append(value2);
			}
			else
			{
				stringBuilder.Append(0);
			}
		}
		return stringBuilder.ToString();
	}

	public string GetTeamExpObtainWayInfo(World world, uint groupId, string separatorAddStr = ",")
	{
		if (!m_TeamExpWayRecord.TryGetValue(groupId, out Dictionary<EExpObtainChannel, uint> value))
		{
			return string.Empty;
		}
		uint num = (uint)value.Where((KeyValuePair<EExpObtainChannel, uint> kvp) => kvp.Key != EExpObtainChannel.None && kvp.Key != EExpObtainChannel.Count).Sum((KeyValuePair<EExpObtainChannel, uint> kvp) => kvp.Value);
		List<float> list = new List<float>();
		foreach (EExpObtainChannel value2 in Enum.GetValues(typeof(EExpObtainChannel)))
		{
			if (value2 != EExpObtainChannel.None && value2 != EExpObtainChannel.Count)
			{
				float item = (value.ContainsKey(value2) ? RoundDownToFourDecimals((float)value[value2] / (float)num) : 0f);
				list.Add(item);
			}
		}
		float num2 = list.Sum();
		if (num2 < 1f)
		{
			list[list.IndexOf(list.Max())] += 1f - num2;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append($"{num}:");
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			if (num3 > 0)
			{
				stringBuilder.Append(separatorAddStr);
			}
			stringBuilder.Append(list[num3].ToString("0.0000"));
		}
		return stringBuilder.ToString();
	}

	public void AddExpObtainRecord(World world, uint groupId, EExpObtainChannel channel, uint num)
	{
		uint key = (uint)math.ceil(world.CommandFrameTime / 60f);
		if (!m_TeamExpTimeRecord.TryGetValue(groupId, out Dictionary<uint, uint> value))
		{
			value = new Dictionary<uint, uint>();
			m_TeamExpTimeRecord.Add(groupId, value);
		}
		if (value.ContainsKey(key))
		{
			value[key] += num;
		}
		else
		{
			value.Add(key, num);
		}
		if (!m_TeamExpWayRecord.TryGetValue(groupId, out Dictionary<EExpObtainChannel, uint> value2))
		{
			value2 = new Dictionary<EExpObtainChannel, uint>();
			m_TeamExpWayRecord.Add(groupId, value2);
		}
		if (value2.ContainsKey(channel))
		{
			value2[channel] += num;
		}
		else
		{
			value2.Add(channel, num);
		}
	}

	public string GetPlayerCoinObtainRecord(World world, uint playerId, string separatorMidStr = ":", string separatorAddStr = ",")
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (m_PlayerCoinTimeRecord.TryGetValue(playerId, out Dictionary<uint, uint> value))
		{
			foreach (KeyValuePair<uint, uint> item in value)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(separatorAddStr);
				}
				stringBuilder.Append(item.Key);
				stringBuilder.Append(separatorMidStr);
				stringBuilder.Append(item.Value);
			}
		}
		return stringBuilder.ToString();
	}

	public uint GetTeamCoinObtainTotal(World world, uint groupId)
	{
		if (m_TeamCoinTotalObtain.TryGetValue(groupId, out var value))
		{
			return value;
		}
		return 0u;
	}

	private float RoundDownToFourDecimals(float number)
	{
		return (float)System.Math.Floor(number * 10000f) / 10000f;
	}

	public uint GetPlayerTotalCoinObtain(World world, uint playerId)
	{
		if (!m_PlayerCoinWayRecord.TryGetValue(playerId, out Dictionary<EEnterBackPackWay, uint> value))
		{
			return 0u;
		}
		uint num = 0u;
		foreach (KeyValuePair<EEnterBackPackWay, uint> item in value)
		{
			num += item.Value;
		}
		return num;
	}

	public string GetPlayerCoinObtainWayInfo(World world, uint playerId, string separatorAddStr = ",")
	{
		if (!m_PlayerCoinWayRecord.TryGetValue(playerId, out Dictionary<EEnterBackPackWay, uint> value))
		{
			return string.Empty;
		}
		uint num = (uint)value.Where((KeyValuePair<EEnterBackPackWay, uint> kvp) => kvp.Key != EEnterBackPackWay.None && kvp.Key != EEnterBackPackWay.Count).Sum((KeyValuePair<EEnterBackPackWay, uint> kvp) => kvp.Value);
		List<float> list = new List<float>();
		foreach (EEnterBackPackWay value2 in Enum.GetValues(typeof(EEnterBackPackWay)))
		{
			if (value2 != EEnterBackPackWay.None && value2 != EEnterBackPackWay.Count)
			{
				float item = (value.ContainsKey(value2) ? RoundDownToFourDecimals((float)value[value2] * 1f / (float)num) : 0f);
				list.Add(item);
			}
		}
		float num2 = list.Sum();
		if (num2 < 1f)
		{
			list[list.IndexOf(list.Max())] += 1f - num2;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append($"{num}:");
		for (int num3 = 0; num3 < list.Count; num3++)
		{
			if (num3 > 0)
			{
				stringBuilder.Append(separatorAddStr);
			}
			stringBuilder.Append(list[num3].ToString("0.0000"));
		}
		return stringBuilder.ToString();
	}

	public void AddCoinObtainRecord(World world, uint playId, EEnterBackPackWay channel, uint num)
	{
		uint teamGroupId = TeamUtils.GetTeamGroupId(world, playId);
		if (m_TeamCoinTotalObtain.ContainsKey(teamGroupId))
		{
			m_TeamCoinTotalObtain[teamGroupId] += num;
		}
		else
		{
			m_TeamCoinTotalObtain.Add(teamGroupId, num);
		}
		uint key = (uint)math.ceil(world.CommandFrameTime / 60f);
		if (!m_PlayerCoinTimeRecord.TryGetValue(playId, out Dictionary<uint, uint> value))
		{
			value = new Dictionary<uint, uint>();
			m_PlayerCoinTimeRecord.Add(playId, value);
		}
		if (value.ContainsKey(key))
		{
			value[key] += num;
		}
		else
		{
			value.Add(key, num);
		}
		if (!m_PlayerCoinWayRecord.TryGetValue(playId, out Dictionary<EEnterBackPackWay, uint> value2))
		{
			value2 = new Dictionary<EEnterBackPackWay, uint>();
			m_PlayerCoinWayRecord.Add(playId, value2);
		}
		if (value2.ContainsKey(channel))
		{
			value2[channel] += num;
		}
		else
		{
			value2.Add(channel, num);
		}
	}
}
