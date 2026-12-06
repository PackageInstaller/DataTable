using System;
using LogEngine;

namespace GF2.Message;

public class MessageSystemEx : global::MMAJNENNFBA<MessageSystemEx>, KGKGCEPHPHG, GBGKODMIKAO
{
	private readonly KGKGCEPHPHG m_MessageSystemCoreDefault = new COPIPAHMHGP();

	private KGKGCEPHPHG m_MessageSystemCore;

	public MessageSystemEx()
	{
		m_MessageSystemCore = m_MessageSystemCoreDefault;
	}

	public void AddListener<T>(T type, AADMMJGCHJK messageEvent) where T : Enum
	{
		AddListener((uint)type.GetHashCode(), messageEvent);
	}

	public void AddListener(uint id, AADMMJGCHJK messageEvent)
	{
		m_MessageSystemCore.AddListener(id, messageEvent);
	}

	public void AddGlobalListener(uint id, AADMMJGCHJK messageEvent)
	{
		m_MessageSystemCoreDefault.AddListener(id, messageEvent);
	}

	public void RemoveListener(uint id, AADMMJGCHJK messageEvent)
	{
		m_MessageSystemCore.RemoveListener(id, messageEvent);
		m_MessageSystemCoreDefault.RemoveListener(id, messageEvent);
	}

	public void RemoveListener<T>(T type, AADMMJGCHJK messageEvent) where T : Enum
	{
		RemoveListener((uint)type.GetHashCode(), messageEvent);
	}

	public void RemoveAllListener()
	{
		m_MessageSystemCoreDefault.RemoveAllListener();
	}

	public void SendMessage(DNJBEJGCEKM message)
	{
		try
		{
			m_MessageSystemCore.SendMessage(message);
			if (m_MessageSystemCore != m_MessageSystemCoreDefault)
			{
				m_MessageSystemCoreDefault.SendMessage(message);
			}
		}
		catch (Exception message2)
		{
			LoggerHelper.Error(message2);
			SendMessage(301096u, message?.GPNEDNDNELJ ?? 0);
		}
	}

	public void SendMessage(uint id)
	{
		SendMessage(id, null);
	}

	public void SendMessage(uint id, object sender)
	{
		try
		{
			m_MessageSystemCore.SendMessage(id, sender);
			if (m_MessageSystemCore != m_MessageSystemCoreDefault)
			{
				m_MessageSystemCoreDefault.SendMessage(id, sender);
			}
		}
		catch (Exception message)
		{
			LoggerHelper.Error(message);
			SendMessage(301096u, id);
		}
	}

	public void SendMessage(uint id, object sender, object content)
	{
		try
		{
			m_MessageSystemCore.SendMessage(id, sender, content);
			if (m_MessageSystemCore != m_MessageSystemCoreDefault)
			{
				m_MessageSystemCoreDefault.SendMessage(id, sender, content);
			}
		}
		catch (Exception message)
		{
			LoggerHelper.Error(message);
			SendMessage(301096u, id);
		}
	}

	public void SendMessage(uint id, object sender, object content, params object[] dicParams)
	{
		try
		{
			m_MessageSystemCore.SendMessage(id, sender, content, dicParams);
			if (m_MessageSystemCore != m_MessageSystemCoreDefault)
			{
				m_MessageSystemCoreDefault.SendMessage(id, sender, content, dicParams);
			}
		}
		catch (Exception message)
		{
			LoggerHelper.Error(message);
			SendMessage(301096u, id);
		}
	}

	public string GetFullMessageInfo()
	{
		return m_MessageSystemCore.GetFullMessageInfo();
	}

	public void SendMessage<T>(T type, object sender, object content = null, params object[] dicParams) where T : Enum
	{
		SendMessage((uint)type.GetHashCode(), sender, content, dicParams);
	}

	public void Init(INNEPKDCCGK context)
	{
	}

	public void Release()
	{
	}
}
