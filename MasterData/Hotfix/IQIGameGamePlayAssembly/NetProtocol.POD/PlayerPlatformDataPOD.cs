using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class PlayerPlatformDataPOD : IPOD
{
	public static readonly Func<PlayerPlatformDataPOD> FACTORY = () => new PlayerPlatformDataPOD();

	public static Func<PlayerPlatformDataPOD> DynamicFactory = FACTORY;

	public string sdkName;

	private Dictionary<string, string> m_attMap;

	public string channelNo;

	public Dictionary<string, string> attMap
	{
		get
		{
			if (m_attMap == null)
			{
				m_attMap = new Dictionary<string, string>();
			}
			return m_attMap;
		}
		private set
		{
			m_attMap = value;
		}
	}

	public Dictionary<string, string> unsafe_attMap
	{
		get
		{
			return m_attMap;
		}
		set
		{
			m_attMap = value;
		}
	}

	public PlayerPlatformDataPOD()
	{
	}

	public PlayerPlatformDataPOD(string sdkName, Dictionary<string, string> attMap, string channelNo)
	{
		this.sdkName = sdkName;
		m_attMap = attMap;
		this.channelNo = channelNo;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_string(sdkName);
		_out.Write_map_string_string(m_attMap);
		_out.Write_string(channelNo);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		sdkName = _in.Read_string();
		if (_in.HasRemaining())
		{
			m_attMap = _in.Read_map_string_string();
			if (_in.HasRemaining())
			{
				channelNo = _in.Read_string();
			}
		}
	}

	public PlayerPlatformDataPOD Clone()
	{
		PlayerPlatformDataPOD playerPlatformDataPOD = DynamicFactory();
		playerPlatformDataPOD.sdkName = sdkName;
		if (m_attMap != null)
		{
			playerPlatformDataPOD.m_attMap = new Dictionary<string, string>(m_attMap);
		}
		playerPlatformDataPOD.channelNo = channelNo;
		return playerPlatformDataPOD;
	}

	public void Clear()
	{
		sdkName = null;
		m_attMap = null;
		channelNo = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlayerPlatformDataPOD [");
		stringBuilder.Append("sdkName=");
		stringBuilder.Append(sdkName);
		stringBuilder.Append(", attMap=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_attMap));
		stringBuilder.Append(", channelNo=");
		stringBuilder.Append(channelNo);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
