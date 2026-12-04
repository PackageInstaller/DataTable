using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public abstract class SNetHandler
{
	private readonly Dictionary<int, INetServerModule.MessageHandler> cache_messageHandler = new Dictionary<int, INetServerModule.MessageHandler>();

	private readonly Dictionary<int, Func<IReceiveMessage>> cache_requestFactory = new Dictionary<int, Func<IReceiveMessage>>();

	public virtual void Init()
	{
	}

	public virtual void Shutdown()
	{
		cache_messageHandler.Clear();
		cache_requestFactory.Clear();
	}

	protected bool Add(INetServerModule mod)
	{
		foreach (KeyValuePair<int, INetServerModule.MessageHandler> item in mod.GetModuleFunction())
		{
			cache_messageHandler.Add(item.Key, item.Value);
		}
		foreach (KeyValuePair<int, Func<IReceiveMessage>> item2 in mod.GetModuleRequest())
		{
			cache_requestFactory.Add(item2.Key, item2.Value);
		}
		return true;
	}

	public virtual IReceiveMessage NewRequest(ReceivePackage package)
	{
		int messagid = package.Header.Messagid;
		if (cache_requestFactory.TryGetValue(messagid, out var value))
		{
			IReceiveMessage receiveMessage = value();
			receiveMessage.FromPackage(package);
			return receiveMessage;
		}
		LogGame.LogWarning($"SNetHandler not find messageId = {messagid}");
		return null;
	}

	public virtual bool ProcessPackage(ISession session, IReceiveMessage messageRequest)
	{
		try
		{
			MessageResult messageResult = cache_messageHandler.get_Item(messageRequest.GetMessageId())(session, messageRequest);
			if (messageResult == null)
			{
				LogGame.LogError($"Can't return null result messageId = {messageResult.GetMessageId()}");
				return false;
			}
			if (messageResult is VoidMessageResult)
			{
				return true;
			}
			if (messageResult.GetFuture() != null)
			{
				if (messageResult.GetDelayCall() != null)
				{
					throw new Exception("not support future result set delay call");
				}
				messageResult.GetFuture().ContinueWith((Task task) =>
				{
					try
					{
						MessageResult futureResult = messageResult.GetFutureResult(task);
						if (futureResult.GetFuture() != null)
						{
							throw new Exception("not support recursion future result");
						}
						if (task.IsFaulted)
						{
							LogGame.LogException(task.Exception);
							futureResult.SetCode(10001);
						}
						else if (task.IsCanceled)
						{
							futureResult.SetCode(10001);
						}
						NetProtocolHelper.SendMessage(session, futureResult);
						futureResult.GetDelayCall()?.Invoke();
					}
					catch (Exception e2)
					{
						LogGame.LogException(e2);
						ShowLogicErrorTip();
					}
				}, TaskScheduler.FromCurrentSynchronizationContext());
			}
			else
			{
				NetProtocolHelper.SendMessage(session, messageResult);
				messageResult.GetDelayCall()?.Invoke();
			}
			return true;
		}
		catch (Exception e)
		{
			LogGame.LogException(e);
			ShowLogicErrorTip();
			return true;
		}
	}

	private void ShowLogicErrorTip()
	{
		UD_NetTip uD_NetTip = UD_NetTip.NewFromPool();
		uD_NetTip.content = TableCenter.text.Get(1000003).Text;
		uD_NetTip.cancelAction = () =>
		{
			Singleton<NetLockModule>.Instance.ClearLock();
			Singleton<GameplayAreaManager>.Instance.SwitchToMainCityDefaultRegion().Forget();
		};
		ManagerCenter.UI.ShowWindowSync<UINetTip>(uD_NetTip);
	}
}
