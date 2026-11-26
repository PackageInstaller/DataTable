using System;
using System.IO;
using Lens.Framework.Managers;
using Lens.Framework.Utility;
using UnityEngine;

namespace Azur.Gameplay.Core.Net;

public sealed class StatisticalPlugin : NetPluginBase
{
	private string fileFullName;

	private string filePath;

	private FileStream fs;

	private BinaryWriter bw;

	public override ENetPluginType PluginType => ENetPluginType.Statistical;

	public override void Initialize(IChannel channel)
	{
		base.Initialize(channel);
		if (PlayerPrefsUtility.GetInt("NetStatistical", -1, forceNoEncrypt: true) == 1)
		{
			filePath = Application.dataPath + "/../NetData/";
			if (!Directory.Exists(filePath))
			{
				Directory.CreateDirectory(filePath);
			}
			fileFullName = filePath + Channel.Name + "_NetStatistical.txt";
			if (File.Exists(fileFullName))
			{
				File.Delete(fileFullName);
			}
			fs = new FileStream(fileFullName, FileMode.OpenOrCreate);
			bw = new BinaryWriter(fs);
		}
	}

	private void OnSend(INetMsg msg, byte[] bytes, int startIndex, int len)
	{
		if (!(msg is NetMsgData { msgId: 503 }))
		{
			bw.Write(bytes, startIndex, len);
		}
	}

	public override void AfterCreateSocket()
	{
		base.AfterCreateSocket();
		if (bw != null && Channel.Socket != null)
		{
			BaseSocket socket = Channel.Socket;
			socket.sendedHandler = (Action<INetMsg, byte[], int, int>)Delegate.Combine(socket.sendedHandler, new Action<INetMsg, byte[], int, int>(OnSend));
		}
	}

	public override void BeforeDisposeSocket()
	{
		base.BeforeDisposeSocket();
		if (Channel.Socket != null)
		{
			BaseSocket socket = Channel.Socket;
			socket.sendedHandler = (Action<INetMsg, byte[], int, int>)Delegate.Remove(socket.sendedHandler, new Action<INetMsg, byte[], int, int>(OnSend));
		}
	}

	public override void Dispose()
	{
		base.Dispose();
		fs?.Flush();
		bw?.Close();
		fs?.Close();
	}
}
