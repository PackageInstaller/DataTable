using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Client;

public interface CNetStory : INetClientModule
{
	public struct StoryEndResultData : IReceiveMessage, IMessage
	{
		private int? _code;

		public List<ItemShowPOD> showItems;

		public int code
		{
			get
			{
				if (_code.HasValue)
				{
					return _code.Value;
				}
				return -1;
			}
			private set
			{
				_code = value;
			}
		}

		public bool IsFail
		{
			get
			{
				if (_code.HasValue)
				{
					return _code != 0;
				}
				return false;
			}
		}

		public bool IsSuccess
		{
			get
			{
				if (_code.HasValue)
				{
					return _code == 0;
				}
				return false;
			}
		}

		public bool IsCanceled => !_code.HasValue;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			code = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			showItems = (inputStream.HasRemaining() ? inputStream.Read_list_pod(ItemShowPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 3403;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Story.storyEndResult");
			stringBuilder.Append(", code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", showItems=");
			stringBuilder.Append(ListExtensions.ToString(showItems));
			return stringBuilder.ToString();
		}
	}

	public struct NotifyStartStoryData : IReceiveMessage, IMessage
	{
		public StoryPOD story;

		public void FromPackage(ReceivePackage _package)
		{
			SInputStream inputStream = _package.InputStream;
			story = (inputStream.HasRemaining() ? inputStream.Read_pod(StoryPOD.DynamicFactory) : null);
		}

		public int GetMessageId()
		{
			return 3404;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Story.notifyStartStory");
			stringBuilder.Append(", story=");
			stringBuilder.Append(story);
			return stringBuilder.ToString();
		}
	}

	ISession GetSession();

	Dictionary<int, Package2MessageWrapper> INetClientModule.GetModuleFunction()
	{
		MessageWrapper.MessageFunction storyEndResult_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<StoryEndResultData> messageWrapper = (MessageWrapper<StoryEndResultData>)wrapper;
			SC_storyEndResult(session, ref messageWrapper.message);
			MessageWrapperPool<StoryEndResultData>.Put(messageWrapper);
		};
		MessageWrapper.MessageFunction notifyStartStory_Delegate = (ISession session, MessageWrapper wrapper) =>
		{
			MessageWrapper<NotifyStartStoryData> messageWrapper = (MessageWrapper<NotifyStartStoryData>)wrapper;
			SC_notifyStartStory(session, messageWrapper.message.story);
			MessageWrapperPool<NotifyStartStoryData>.Put(messageWrapper);
		};
		return new Dictionary<int, Package2MessageWrapper>
		{
			{
				3403,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<StoryEndResultData> messageWrapper = MessageWrapperPool<StoryEndResultData>.Get();
					messageWrapper.Init(session, storyEndResult_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			},
			{
				3404,
				(ISession session, ReceivePackage package) =>
				{
					MessageWrapper<NotifyStartStoryData> messageWrapper = MessageWrapperPool<NotifyStartStoryData>.Get();
					messageWrapper.Init(session, notifyStartStory_Delegate);
					messageWrapper.FromPackage(package);
					return messageWrapper;
				}
			}
		};
	}

	void SC_storyEndResult(ISession session, ref StoryEndResultData message)
	{
		_SC_storyEndResult(session, ref message);
	}

	void _SC_storyEndResult(ISession session, ref StoryEndResultData message)
	{
		NetProtocolHelper.endCallRequest?.Invoke(3403, message.code);
		Singleton<MsgAsyncAwaiter<StoryEndResultData>>.Instance.CompleteMsgAwait(ref message);
	}

	protected void SC_notifyStartStory(ISession session, StoryPOD story);

	UniTask<StoryEndResultData> CS_storyEnd(int storyCid, List<int> selectionIndexes)
	{
		return _CS_storyEnd(storyCid, selectionIndexes);
	}

	UniTask<StoryEndResultData> _CS_storyEnd(int storyCid, List<int> selectionIndexes)
	{
		ISession session = GetSession();
		if (session == null)
		{
			return UniTask.FromResult<StoryEndResultData>(default);
		}
		UniTask<StoryEndResultData> result = Singleton<MsgAsyncAwaiter<StoryEndResultData>>.Instance.AddMsgAwait();
		if (result.Status == UniTaskStatus.Pending)
		{
			session.SendPack(Pack_for_storyEnd(storyCid, selectionIndexes));
			NetProtocolHelper.beginCallRequest?.Invoke(3403);
		}
		return result;
	}

	static SendPackage Pack_for_storyEnd(int storyCid, List<int> selectionIndexes)
	{
		SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
		sendPackage.Header.Messagid = 3402;
		sendPackage.StartWrite();
		SOutputStream outputStream = sendPackage.OutputStream;
		outputStream.Write_int(storyCid);
		outputStream.Write_list_int(selectionIndexes);
		return sendPackage;
	}
}
