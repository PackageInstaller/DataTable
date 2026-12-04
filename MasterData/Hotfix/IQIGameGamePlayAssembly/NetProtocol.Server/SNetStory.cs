using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Onigao.GamePlay;
using NetProtocol.POD;

namespace NetProtocol.Server;

public interface SNetStory : INetServerModule
{
	public class StoryEndResult : MessageResult
	{
		private List<ItemShowPOD> showItems;

		public StoryEndResult(Task<StoryEndResult> future)
			: base(future)
		{
		}

		public StoryEndResult(int code)
			: base(code)
		{
		}

		public new StoryEndResult SetDelayCall(Action delayCall)
		{
			base.SetDelayCall(delayCall);
			return this;
		}

		internal StoryEndResult(int code, List<ItemShowPOD> showItems)
		{
			base.code = code;
			this.showItems = ((showItems == null) ? null : new List<ItemShowPOD>(showItems));
		}

		public override MessageResult GetFutureResult(Task task)
		{
			return ((Task<StoryEndResult>)task).Result;
		}

		public override int GetMessageId()
		{
			return 3403;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 3403;
			sendPackage.StartWrite();
			SOutputStream outputStream = sendPackage.OutputStream;
			outputStream.Write_int(code);
			outputStream.Write_list_pod(showItems);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Story.SC_storyEndResult { ");
			stringBuilder.Append("code=");
			stringBuilder.Append(code);
			stringBuilder.Append(", showItems=");
			stringBuilder.Append(ListExtensions.ToString(showItems));
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	public class NotifyStartStory : MessageNotify
	{
		private StoryPOD story;

		public NotifyStartStory(StoryPOD story)
		{
			this.story = story;
		}

		public override int GetMessageId()
		{
			return 3404;
		}

		public override SendPackage ToPackage()
		{
			SendPackage sendPackage = NetProtocolHelper.GetSendPackage();
			sendPackage.Header.Messagid = 3404;
			sendPackage.StartWrite();
			sendPackage.OutputStream.Write_pod(story);
			return sendPackage;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Story.SC_notifyStartStory { ");
			stringBuilder.Append("story=");
			stringBuilder.Append(story);
			stringBuilder.Append(" }");
			return stringBuilder.ToString();
		}
	}

	private class StoryEndRequest : IReceiveMessage, IMessage
	{
		internal int storyCid;

		internal List<int> selectionIndexes;

		public void FromPackage(ReceivePackage package)
		{
			SInputStream inputStream = package.InputStream;
			storyCid = (inputStream.HasRemaining() ? inputStream.Read_int() : 0);
			selectionIndexes = (inputStream.HasRemaining() ? inputStream.Read_list_int() : null);
		}

		public int GetMessageId()
		{
			return 3402;
		}

		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Story.storyEnd");
			stringBuilder.Append(", storyCid=");
			stringBuilder.Append(storyCid);
			stringBuilder.Append(", selectionIndexes=");
			stringBuilder.Append(ListExtensions.ToString(selectionIndexes));
			return stringBuilder.ToString();
		}
	}

	Dictionary<int, MessageHandler> INetServerModule.GetModuleFunction()
	{
		return new Dictionary<int, MessageHandler> { 
		{
			3402,
			(ISession session, IReceiveMessage data) =>
			{
				StoryEndRequest storyEndRequest = (StoryEndRequest)data;
				return CS_storyEnd(session, storyEndRequest.storyCid, storyEndRequest.selectionIndexes);
			}
		} };
	}

	Dictionary<int, Func<IReceiveMessage>> INetServerModule.GetModuleRequest()
	{
		return new Dictionary<int, Func<IReceiveMessage>> { 
		{
			3402,
			() => new StoryEndRequest()
		} };
	}

	protected StoryEndResult CS_storyEnd(ISession session, int storyCid, List<int> selectionIndexes);

	StoryEndResult SC_storyEndResult(Task<StoryEndResult> future)
	{
		return new StoryEndResult(future);
	}

	StoryEndResult SC_storyEndResult(int code, List<ItemShowPOD> showItems)
	{
		return new StoryEndResult(code, showItems);
	}

	StoryEndResult SC_storyEndResult(int code)
	{
		return new StoryEndResult(code);
	}

	bool SC_notifyStartStory(ISession session, StoryPOD story)
	{
		return NetProtocolHelper.SendMessage(session, new NotifyStartStory(story));
	}

	void SC_notifyStartStory_Broadcast(List<ISession> sessions, StoryPOD story)
	{
		NetProtocolHelper.BroadcastMessage(sessions, new NotifyStartStory(story));
	}
}
