using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace CustomGamePlay.MessageService;

[Obfuscation]
[Obsolete]
public class EventMessage : IEnumerable<KeyValuePair<string, object>>, IEnumerable
{
	private Dictionary<string, object> dicDatas;

	[Obfuscation]
	public uint ID { get; private set; }

	[Obfuscation]
	public object Sender { get; private set; }

	[Obfuscation]
	public object Content { get; set; }

	[Obfuscation]
	public object this[string key]
	{
		get
		{
			if (dicDatas == null || !dicDatas.ContainsKey(key))
			{
				return null;
			}
			return dicDatas[key];
		}
		set
		{
			if (key.Equals("Sender"))
			{
				Sender = value;
				return;
			}
			if (dicDatas == null)
			{
				dicDatas = new Dictionary<string, object>();
			}
			if (dicDatas.ContainsKey(key))
			{
				dicDatas[key] = value;
			}
			else
			{
				dicDatas.Add(key, value);
			}
		}
	}

	public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
	{
		if (dicDatas == null)
		{
			yield break;
		}
		foreach (KeyValuePair<string, object> dicData in dicDatas)
		{
			yield return dicData;
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return dicDatas.GetEnumerator();
	}

	public EventMessage(uint id, object sender)
	{
		ID = id;
		Sender = sender;
		Content = null;
	}

	public EventMessage(uint id, object sender, object content)
	{
		ID = id;
		Sender = sender;
		Content = content;
	}

	public EventMessage(uint id, object sender, object content, params object[] _dicParams)
	{
		ID = id;
		Sender = sender;
		Content = content;
		if (_dicParams.Length == 0 || !(_dicParams[0].GetType() == typeof(Dictionary<string, object>)))
		{
			return;
		}
		for (int i = 0; i < _dicParams.Length; i++)
		{
			foreach (KeyValuePair<string, object> item in _dicParams[i] as Dictionary<string, object>)
			{
				this[item.Key] = item.Value;
			}
		}
	}

	public EventMessage(EventMessage message)
	{
		ID = message.ID;
		Sender = message.Sender;
		Content = message.Content;
		foreach (KeyValuePair<string, object> dicData in message.dicDatas)
		{
			this[dicData.Key] = dicData.Value;
		}
	}

	public static EventMessage Create(uint id, EventMessage message)
	{
		EventMessage eventMessage = new EventMessage(id, message.Sender, message.Content);
		foreach (KeyValuePair<string, object> dicData in message.dicDatas)
		{
			eventMessage[dicData.Key] = dicData.Value;
		}
		return eventMessage;
	}

	public void Add(string key, object value)
	{
		this[key] = value;
	}

	public void Remove(string key)
	{
		if (dicDatas != null && dicDatas.ContainsKey(key))
		{
			dicDatas.Remove(key);
		}
	}

	public void Reset(object sender, object content)
	{
		Sender = sender;
		Content = content;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ID:");
		stringBuilder.Append(ID);
		if (Sender != null)
		{
			stringBuilder.Append(" Sender: ");
			stringBuilder.Append(Sender);
		}
		if (Content != null)
		{
			stringBuilder.Append(" Content: ");
			stringBuilder.Append(Content);
		}
		if (dicDatas != null && dicDatas.Count > 0)
		{
			foreach (KeyValuePair<string, object> dicData in dicDatas)
			{
				stringBuilder.Append(' ');
				stringBuilder.Append(dicData.Key);
				stringBuilder.Append(": ");
				stringBuilder.Append(dicData.Value ?? string.Empty);
			}
		}
		return stringBuilder.ToString();
	}
}
