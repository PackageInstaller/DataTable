using System;
using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using Framework.Resource;
using Framework.Signal;
using GameLogic.Data;
using GameLogic.GameModules.OnlineModule;
using GameLogic.GameModules.PlayerModule;
using GameLogic.Helper;
using GameLogic.UI;
using HttpProto;
using UnityEngine;

namespace GameLogic.GameModules.MessageModule;

public class ShortMessageManager : IDisposable
{
	private class MessageDataPlayer
	{
		public static readonly string MESSAGE_DATA_PREFIX_DIALOG = "[#DIALOG]";

		public static readonly string MESSAGE_DATA_PREFIX_WAIT = "[#WAIT]";

		public static readonly string MESSAGE_DATA_PREFIX_SELECT = "[#SELECT]";

		public static readonly string MESSAGE_DATA_PREFIX_SYSTEM = "[#SYSTEM]";

		public static readonly string MESSAGE_DATA_PREFIX_TRIGGER = "[#TRIGGER]";

		public static readonly string MESSAGE_DATA_PREFIX_GOTO = "[#GOTO]";

		private List<MessageData> _listMessage = new List<MessageData>();

		private Dictionary<int, List<MessageData>> _dictMessageEvent = new Dictionary<int, List<MessageData>>();

		private List<MessageOption> _listOption = new List<MessageOption>();

		private int _mIndex;

		private int _opIndex;

		private bool _play;

		private bool _skip;

		private float _timer;

		private float _startTime;

		private bool _wait;

		private bool _finish;

		private List<MessageData_Select> _selects;

		private MessageOptionType _optionType;

		private MessageData _skipData;

		public int OpIndex => _opIndex;

		public bool IsPlaying => _play;

		public MessageDataPlayer()
		{
			_play = false;
			_selects = new List<MessageData_Select>();
		}

		public void Load(string dramaName, List<ProtoData_Message_step> listStep, bool finish)
		{
			TextAsset textAsset = Singleton<AssetsManager>.Get().Load<TextAsset>(MESSAGE_TXT_PATH + dramaName);
			if (textAsset == null || string.IsNullOrEmpty(textAsset.text))
			{
				return;
			}
			int result = 0;
			string[] array = textAsset.text.Split(new string[3] { "\r", "\n", "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < array.Length; i++)
			{
				MessageData messageData = null;
				string text = array[i];
				if (text.StartsWith(MESSAGE_DATA_PREFIX_DIALOG))
				{
					messageData = JsonUtility.FromJson<MessageData_Dialog>(text.Substring(MESSAGE_DATA_PREFIX_DIALOG.Length));
					messageData.index = i;
					messageData.type = MessageDataType.Dialog;
				}
				else if (text.StartsWith(MESSAGE_DATA_PREFIX_WAIT))
				{
					messageData = JsonUtility.FromJson<MessageData_Wait>(text.Substring(MESSAGE_DATA_PREFIX_WAIT.Length));
					messageData.index = i;
					messageData.type = MessageDataType.Wait;
					MessageData_Wait obj = messageData as MessageData_Wait;
					obj.delay = 0f;
					obj.click = 0;
				}
				else if (text.StartsWith(MESSAGE_DATA_PREFIX_SELECT))
				{
					messageData = JsonUtility.FromJson<MessageData_SelectGroup>(text.Substring(MESSAGE_DATA_PREFIX_SELECT.Length));
					messageData.index = i;
					messageData.type = MessageDataType.Select;
				}
				else if (text.StartsWith(MESSAGE_DATA_PREFIX_SYSTEM))
				{
					messageData = JsonUtility.FromJson<MessageData_System>(text.Substring(MESSAGE_DATA_PREFIX_SYSTEM.Length));
					messageData.index = i;
					messageData.type = MessageDataType.System;
				}
				else if (text.StartsWith(MESSAGE_DATA_PREFIX_TRIGGER))
				{
					if (int.TryParse(text.Substring(MESSAGE_DATA_PREFIX_TRIGGER.Length), out result) && result > 0 && !_dictMessageEvent.ContainsKey(result))
					{
						_dictMessageEvent.Add(result, new List<MessageData>());
					}
				}
				else if (text.StartsWith(MESSAGE_DATA_PREFIX_GOTO))
				{
					messageData = JsonUtility.FromJson<MessageData_Goto>(text.Substring(MESSAGE_DATA_PREFIX_GOTO.Length));
					messageData.index = i;
					messageData.type = MessageDataType.Goto;
				}
				if (messageData != null)
				{
					if (result > 0 && _dictMessageEvent.ContainsKey(result))
					{
						_dictMessageEvent.get_Item(result).Add(messageData);
					}
					else
					{
						_listMessage.Add(messageData);
					}
				}
			}
			_listOption.Clear();
			if (listStep != null && listStep.Count > 0)
			{
				MessageOption[] array2 = new MessageOption[listStep.get_Item(listStep.Count - 1).id + 1];
				for (int j = 0; j < listStep.Count; j++)
				{
					if (listStep.get_Item(j) != null && listStep.get_Item(j).option != 1 && listStep.get_Item(j).id >= 0 && listStep.get_Item(j).id < array2.Length)
					{
						array2[listStep.get_Item(j).id] = new MessageOption((MessageOptionType)listStep.get_Item(j).option, listStep.get_Item(j).index);
					}
				}
				_listOption = new List<MessageOption>(array2);
			}
			_finish = finish;
		}

		public void Play()
		{
			if (!_play)
			{
				_mIndex = 0;
				_opIndex = 0;
				_play = true;
				_wait = false;
				_skip = _listOption.Count > _opIndex || _finish;
				_selects.Clear();
			}
		}

		public void Stop()
		{
			_play = false;
		}

		public void Launch(MessageOptionType type, int index)
		{
			switch (type)
			{
			case MessageOptionType.Get:
				if (_opIndex < _listOption.Count)
				{
					_listOption.set_Item(_opIndex, new MessageOption(type, index));
				}
				else
				{
					_listOption.Add(new MessageOption(type, index));
				}
				return;
			case MessageOptionType.Wait:
				if (_mIndex < _listMessage.Count && _listMessage.get_Item(_mIndex).type == MessageDataType.Wait && _wait)
				{
					if (_opIndex < _listOption.Count)
					{
						_listOption.set_Item(_opIndex, new MessageOption(type, index));
					}
					else
					{
						_listOption.Add(new MessageOption(type, index));
					}
				}
				return;
			}
			if (_mIndex < _listMessage.Count && _listMessage.get_Item(_mIndex).type == MessageDataType.Select && _wait)
			{
				if (_opIndex < _listOption.Count)
				{
					_listOption.set_Item(_opIndex, new MessageOption(type, index));
				}
				else
				{
					_listOption.Add(new MessageOption(type, index));
				}
			}
		}

		public void Update()
		{
			if (!_play || (_timer > 0f && Time.time - _startTime < _timer))
			{
				return;
			}
			_timer = 0f;
			int num = 0;
			while ((_opIndex < _listOption.Count || !_wait) && num < 100)
			{
				if (!_wait)
				{
					_skipData = null;
					_selects.Clear();
					_optionType = MessageOptionType.Null;
					if (_mIndex >= _listMessage.Count)
					{
						_play = false;
						MessageData_System messageData_System = new MessageData_System();
						messageData_System.type = MessageDataType.System;
						messageData_System.end = 1;
						messageData_System.context = string.Empty;
						messageData_System.Excute();
						Singleton<SignalManager>.Get().Find<Signal_Message_Finish>()?.Invoke();
						break;
					}
					MessageData messageData = _listMessage.get_Item(_mIndex);
					if (messageData.type == MessageDataType.Dialog)
					{
						MessageData_Dialog messageData_Dialog = (MessageData_Dialog)messageData;
						if (!_skip)
						{
							messageData_Dialog.ShowAnim = true;
							if (messageData_Dialog.self == 0)
							{
								_timer = MESSAGE_WAIT_DURATION + DEFAULT_WAIT_DELAY + MESSAGE_BUBBLE_DURATION;
							}
							else
							{
								_timer = DEFAULT_WAIT_DELAY + MESSAGE_BUBBLE_DURATION;
							}
							_startTime = Time.time;
						}
						else
						{
							messageData_Dialog.ShowAnim = false;
							_timer = 0f;
						}
						messageData_Dialog.Excute();
						if (messageData_Dialog.gift != null && messageData_Dialog.gift.reward > 0 && messageData_Dialog.gift.state == 1)
						{
							_optionType = MessageOptionType.Get;
							_selects.Add(messageData_Dialog.gift);
							_wait = true;
							_skipData = messageData_Dialog;
						}
						else
						{
							_mIndex++;
						}
						if (_timer > 0f)
						{
							break;
						}
					}
					else if (messageData.type == MessageDataType.Wait)
					{
						MessageData_Wait messageData_Wait = (MessageData_Wait)messageData;
						if (messageData_Wait.click == 0)
						{
							if (!_skip)
							{
								_timer = messageData_Wait.delay;
								_startTime = Time.time;
							}
							_mIndex++;
						}
						else
						{
							messageData_Wait.Excute();
							_optionType = MessageOptionType.Wait;
							_wait = true;
						}
						if (_timer > 0f)
						{
							break;
						}
					}
					else if (messageData.type == MessageDataType.Select)
					{
						MessageData_SelectGroup messageData_SelectGroup = (MessageData_SelectGroup)messageData;
						MessageData_Select[] array = null;
						array = ((messageData_SelectGroup.context == null || messageData_SelectGroup.context.Length == 0) ? messageData_SelectGroup.emo : messageData_SelectGroup.context);
						if (array != null)
						{
							for (int i = 0; i < array.Length; i++)
							{
								_selects.Add(array[i]);
							}
						}
						if (!_skip)
						{
							messageData_SelectGroup.Excute();
						}
						else
						{
							_skipData = messageData_SelectGroup;
						}
						_optionType = MessageOptionType.Select;
						_wait = true;
					}
					else if (messageData.type == MessageDataType.System)
					{
						((MessageData_System)messageData).Excute();
						_mIndex++;
					}
					else if (messageData.type == MessageDataType.Goto)
					{
						MessageData_Goto messageData_Goto = (MessageData_Goto)messageData;
						messageData_Goto.Excute();
						_mIndex++;
						InsertEvent(messageData_Goto.trigger, _mIndex);
					}
				}
				if (_wait && _opIndex >= _listOption.Count && !_finish)
				{
					_skip = false;
				}
				if (_wait && _optionType != MessageOptionType.Null)
				{
					if (_opIndex < _listOption.Count)
					{
						MessageOption option = _listOption.get_Item(_opIndex);
						if (option.type == _optionType)
						{
							_opIndex++;
							_mIndex++;
							_wait = false;
							if (_selects.Count == 1)
							{
								if (InsertRepeat(_selects.get_Item(0), _mIndex))
								{
									InsertEvent(_selects.get_Item(0).trigger, _mIndex + 1);
								}
								else
								{
									InsertEvent(_selects.get_Item(0).trigger, _mIndex);
								}
							}
							else if (option.index < _selects.Count)
							{
								if (InsertRepeat(_selects.get_Item(option.index), _mIndex))
								{
									InsertEvent(_selects.get_Item(option.index).trigger, _mIndex + 1);
								}
								else
								{
									InsertEvent(_selects.get_Item(option.index).trigger, _mIndex);
								}
							}
							_skip = _opIndex < _listOption.Count || _finish;
						}
						else if (!option.type.Equals(MessageOptionType.Null))
						{
							_play = false;
							_skip = false;
							_listOption.set_Item(_opIndex, new MessageOption(MessageOptionType.Null, 0));
							Delete(Singleton<ShortMessageManager>.Get().StepId, option, () =>
							{
								if (_listOption != null && _opIndex < _listOption.Count)
								{
									_skipData?.Excute();
									_play = true;
								}
							});
						}
					}
					else if (!_skip)
					{
						_skipData?.Excute();
					}
				}
				num++;
				if ((_wait && !_skip) || !_play)
				{
					break;
				}
			}
			if (num >= 100)
			{
				_play = false;
			}
		}

		public void InsertEvent(int triggerId, int index)
		{
			if (triggerId > 0 && _dictMessageEvent.ContainsKey(triggerId))
			{
				_listMessage.InsertRange(index, _dictMessageEvent.get_Item(triggerId));
			}
		}

		public bool InsertRepeat(MessageData_Select select, int index)
		{
			if (select == null || select.norepeat == 1)
			{
				return false;
			}
			bool result = false;
			MessageData_Dialog messageData_Dialog = new MessageData_Dialog();
			messageData_Dialog.self = 1;
			messageData_Dialog.portrait = "{#PLAYERPORT}";
			messageData_Dialog.name = "{#PLAYERNAME}";
			if (select.type == 1)
			{
				messageData_Dialog.emo = select.key;
				_listMessage.Insert(index, messageData_Dialog);
				result = true;
			}
			else if (select.type == 0)
			{
				messageData_Dialog.context = select.key;
				_listMessage.Insert(index, messageData_Dialog);
				result = true;
			}
			else if (select.type == 2)
			{
				if (_skipData != null && _skipData is MessageData_Dialog { gift: not null } messageData_Dialog2)
				{
					messageData_Dialog2.gift.state = 2;
				}
				messageData_Dialog.gift = new MessageData_Gift();
				messageData_Dialog.gift.state = 2;
				messageData_Dialog.gift.key = select.key;
				_listMessage.Insert(index, messageData_Dialog);
				result = true;
			}
			return result;
		}

		public void Delete(int stepId, MessageOption option, Action finish)
		{
			MessageProcess current = Singleton<ShortMessageManager>.Get().Current;
			if (current != null && current.Valid())
			{
				Singleton<ShortMessageManager>.Get().Proto_DeleteMessageStep(current.messageId, stepId, option.type, option.index, finish, null);
			}
		}

		public void CleanUp()
		{
			_listOption.Clear();
			_listMessage.Clear();
			foreach (KeyValuePair<int, List<MessageData>> item in _dictMessageEvent)
			{
				item.Value.Clear();
			}
			_dictMessageEvent.Clear();
			_selects.Clear();
			_skipData = null;
			_mIndex = 0;
			_opIndex = 0;
		}
	}

	public static readonly float MESSAGE_BUBBLE_DURATION = 0.16f;

	public static readonly float MESSAGE_WAIT_DURATION = 1.5f;

	public static readonly float DEFAULT_WAIT_DELAY = 1.2f;

	public static readonly string MESSAGE_DIALOG_KMO_BACKSLASH = "[BACKSLASH]";

	public static readonly string MESSAGE_DIALOG_KMO_COMMA = "[COMMA]";

	public static readonly string MESSAGE_DIALOG_KMO_QUOT = "[QUOT]";

	private static readonly float TIP_DETAIL_DURATION = 10f;

	private static readonly string MESSAGE_TXT_PATH = "Message/";

	private static readonly string MESSAGE_TIP_TIMER = "MessageTipTimer";

	private MessageDataPlayer _player;

	private Dictionary<int, List<MessageProcess>> _dictDailyMessageProcess;

	private List<MessageProcess> _listStoryMessageProcess;

	private List<int> _listErrorMessage;

	public MessageProcess Current { get; private set; }

	public int StepId
	{
		get
		{
			if (_player == null || !_player.IsPlaying)
			{
				return -1;
			}
			return _player.OpIndex;
		}
	}

	public bool InEditor { get; set; }

	public bool IsIdle { get; set; } = true;

	private ShortMessageManager()
	{
		_player = new MessageDataPlayer();
		_dictDailyMessageProcess = new Dictionary<int, List<MessageProcess>>();
		_listStoryMessageProcess = new List<MessageProcess>();
		_listErrorMessage = new List<int>();
		Singleton<DataHub>.Get().GetDataList(out List<GameData_CharacterSMS> dataList);
		if (dataList != null)
		{
			for (int i = 0; i < dataList.Count; i++)
			{
				if (dataList.get_Item(i).type == 1 || dataList.get_Item(i).type == 4)
				{
					MessageProcess messageProcess = new MessageProcess(dataList.get_Item(i).ID, null, finish: false);
					if (messageProcess.Valid())
					{
						_listStoryMessageProcess.Add(messageProcess);
					}
				}
			}
		}
		_listStoryMessageProcess.Sort((MessageProcess x, MessageProcess y) => x.Data.order - y.Data.order);
		Singleton<SignalManager>.Get().Subscribe<Signal_Message_CheckDetail>(CallBack_CheckMessage);
		Singleton<SignalManager>.Get().Subscribe<Signal_Message_ReadDaily>(CallBack_ReadDaily);
		Singleton<SignalManager>.Get().Subscribe<Signal_Message_ReadStory>(CallBack_ReadStory);
		Singleton<SignalManager>.Get().Subscribe<Signal_Message_LikeUpgrade>(CallBack_RequestLikeMessage);
	}

	public void Update()
	{
		CheckStoryMessageUnlock();
		_player.Update();
	}

	public void Dispose()
	{
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Message_CheckDetail>(CallBack_CheckMessage);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Message_ReadDaily>(CallBack_ReadDaily);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Message_ReadStory>(CallBack_ReadStory);
		Singleton<SignalManager>.Get().Unsubscribe<Signal_Message_LikeUpgrade>(CallBack_RequestLikeMessage);
		_player.CleanUp();
		_player = null;
		foreach (List<MessageProcess> value in _dictDailyMessageProcess.Values)
		{
			for (int i = 0; i < value.Count; i++)
			{
				value.get_Item(i).Term();
			}
			value.Clear();
		}
		_dictDailyMessageProcess.Clear();
		_dictDailyMessageProcess = null;
		for (int j = 0; j < _listStoryMessageProcess.Count; j++)
		{
			_listStoryMessageProcess.get_Item(j).Term();
		}
		_listStoryMessageProcess.Clear();
		_listStoryMessageProcess = null;
		_listErrorMessage.Clear();
		_listErrorMessage = null;
	}

	public static List<ProtoData_Message_step> ParseMessageStepProtoData(string[] proto)
	{
		List<ProtoData_Message_step> list = new List<ProtoData_Message_step>();
		if (proto != null)
		{
			for (int i = 0; i < proto.Length; i++)
			{
				if (!string.IsNullOrEmpty(proto[i]))
				{
					try
					{
						list.Add(JsonUtility.FromJson<ProtoData_Message_step>(proto[i]));
					}
					catch (Exception)
					{
					}
				}
			}
		}
		return list;
	}

	public static string GetFirstWords(string dramaName)
	{
		string result = string.Empty;
		TextAsset textAsset = Singleton<AssetsManager>.Get().Load<TextAsset>(MESSAGE_TXT_PATH + dramaName);
		if (textAsset == null || string.IsNullOrEmpty(textAsset.text))
		{
			return result;
		}
		string[] array = textAsset.text.Split(new string[3] { "\r", "\n", "\r\n" }, StringSplitOptions.RemoveEmptyEntries);
		if (array == null || string.IsNullOrEmpty(array[0]))
		{
			return result;
		}
		if (array[0].StartsWith(MessageDataPlayer.MESSAGE_DATA_PREFIX_DIALOG))
		{
			MessageData_Dialog messageData_Dialog = JsonUtility.FromJson<MessageData_Dialog>(array[0].Substring(MessageDataPlayer.MESSAGE_DATA_PREFIX_DIALOG.Length));
			if (messageData_Dialog != null)
			{
				if (messageData_Dialog.context != null)
				{
					result = messageData_Dialog.context;
				}
				else if (messageData_Dialog.pic != null)
				{
					result = "UI_Message_WordPic";
				}
				else if (messageData_Dialog.emo != null)
				{
					result = "UI_Message_WordEmo";
				}
				else if (messageData_Dialog.gift != null)
				{
					result = "UI_Message_WordGift";
				}
			}
		}
		return result;
	}

	public void Proto_GetUnfinishMessage(Action success, Action<Proto_Message_unfinishList, string> fail)
	{
		string url = Proto_Message_unfinishList.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Message_unfinishList proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				ProtoData_Message_progress[] sms_list = proto.DATA.sms_list;
				if (sms_list != null)
				{
					foreach (ProtoData_Message_progress protoData_Message_progress in sms_list)
					{
						GameData_CharacterSMS data = Singleton<DataHub>.Get().GetData<GameData_CharacterSMS>(protoData_Message_progress.id);
						if (data != null)
						{
							List<ProtoData_Message_step> progress = ParseMessageStepProtoData(protoData_Message_progress.step_list);
							if (data.type == 1)
							{
								bool flag = false;
								for (int j = 0; j < _listStoryMessageProcess.Count; j++)
								{
									if (_listStoryMessageProcess.get_Item(j).messageId == data.ID && !_listStoryMessageProcess.get_Item(j).finish)
									{
										_listStoryMessageProcess.get_Item(j).RefreshStep(progress);
										flag = true;
										break;
									}
								}
								if (!flag)
								{
									MessageProcess item = new MessageProcess(protoData_Message_progress.id, progress, finish: false);
									_listStoryMessageProcess.Add(item);
								}
							}
							else if (data.type == 2 || data.type == 3)
							{
								if (!_dictDailyMessageProcess.TryGetValue(data.from, out var value))
								{
									_dictDailyMessageProcess.Add(data.from, new List<MessageProcess>());
									value = _dictDailyMessageProcess.get_Item(data.from);
								}
								bool flag2 = false;
								for (int k = 0; k < value.Count; k++)
								{
									if (value.get_Item(k).messageId == data.ID && !value.get_Item(k).finish)
									{
										value.get_Item(k).RefreshStep(progress);
										flag2 = true;
										break;
									}
								}
								if (!flag2)
								{
									MessageProcess item2 = new MessageProcess(protoData_Message_progress.id, progress, finish: false);
									value.Add(item2);
								}
							}
							else if (data.type == 4)
							{
								bool flag3 = false;
								for (int l = 0; l < _listStoryMessageProcess.Count; l++)
								{
									if (_listStoryMessageProcess.get_Item(l).messageId == data.ID && !_listStoryMessageProcess.get_Item(l).finish)
									{
										_listStoryMessageProcess.get_Item(l).RefreshStep(progress);
										flag3 = true;
										break;
									}
								}
								if (!flag3)
								{
									if (!_dictDailyMessageProcess.TryGetValue(data.from, out var value2))
									{
										_dictDailyMessageProcess.Add(data.from, new List<MessageProcess>());
										value2 = _dictDailyMessageProcess.get_Item(data.from);
									}
									for (int m = 0; m < value2.Count; m++)
									{
										if (value2.get_Item(m).messageId == data.ID && !value2.get_Item(m).finish)
										{
											value2.get_Item(m).RefreshStep(progress);
											flag3 = true;
											break;
										}
									}
									if (!flag3)
									{
										MessageProcess item3 = new MessageProcess(protoData_Message_progress.id, progress, finish: false);
										value2.Add(item3);
									}
								}
							}
						}
					}
				}
				int[] gen_history = proto.DATA.gen_history;
				if (gen_history != null)
				{
					foreach (int num in gen_history)
					{
						GameData_CharacterSMS data2 = Singleton<DataHub>.Get().GetData<GameData_CharacterSMS>(num);
						if (data2 != null && data2.type == 1)
						{
							bool flag4 = false;
							for (int num2 = 0; num2 < _listStoryMessageProcess.Count; num2++)
							{
								if (_listStoryMessageProcess.get_Item(num2).messageId == data2.ID)
								{
									_listStoryMessageProcess.get_Item(num2).Finish();
									flag4 = true;
									break;
								}
							}
							if (!flag4)
							{
								MessageProcess item4 = new MessageProcess(num, null, finish: true);
								_listStoryMessageProcess.Add(item4);
							}
						}
					}
				}
				success?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
				fail?.Invoke(proto, errorOrText);
			}
		});
	}

	public void Proto_GetMessageHistory(Action success, Action<Proto_Message_historyList, string> fail)
	{
		string url = Proto_Message_historyList.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Message_historyList proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				ProtoData_Message_progress[] dATA = proto.DATA;
				if (dATA != null)
				{
					for (int i = 0; i < dATA.Length; i++)
					{
						GameData_CharacterSMS data = Singleton<DataHub>.Get().GetData<GameData_CharacterSMS>(dATA[i].id);
						if (data != null)
						{
							List<ProtoData_Message_step> progress = ParseMessageStepProtoData(dATA[i].step_list);
							if (data.type == 2 || data.type == 3)
							{
								if (!_dictDailyMessageProcess.TryGetValue(data.from, out var value))
								{
									_dictDailyMessageProcess.Add(data.from, new List<MessageProcess>());
									value = _dictDailyMessageProcess.get_Item(data.from);
								}
								bool flag = false;
								for (int j = 0; j < value.Count; j++)
								{
									if (value.get_Item(j).messageId == data.ID)
									{
										value.get_Item(j).RefreshStep(progress);
										value.get_Item(j).Finish();
										flag = true;
										break;
									}
								}
								if (!flag)
								{
									MessageProcess item = new MessageProcess(dATA[i].id, progress, finish: true);
									value.Add(item);
								}
							}
							else if (data.type == 4)
							{
								for (int k = 0; k < _listStoryMessageProcess.Count; k++)
								{
									if (_listStoryMessageProcess.get_Item(k).messageId == data.ID)
									{
										_listStoryMessageProcess.RemoveAt(k);
										break;
									}
								}
								if (!_dictDailyMessageProcess.TryGetValue(data.from, out var value2))
								{
									_dictDailyMessageProcess.Add(data.from, new List<MessageProcess>());
									value2 = _dictDailyMessageProcess.get_Item(data.from);
								}
								bool flag2 = false;
								for (int l = 0; l < value2.Count; l++)
								{
									if (value2.get_Item(l).messageId == data.ID)
									{
										value2.get_Item(l).RefreshStep(progress);
										value2.get_Item(l).Finish();
										flag2 = true;
										break;
									}
								}
								if (!flag2)
								{
									MessageProcess item2 = new MessageProcess(dATA[i].id, progress, finish: true);
									value2.Add(item2);
								}
							}
						}
					}
				}
				success?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
				fail?.Invoke(proto, errorOrText);
			}
		});
	}

	public void Proto_UpdateMessageStep(int messageId, int stepId, MessageOptionType option, int index, Action success, Action fail)
	{
		MessageProcess message = GetMessage(messageId);
		if (message == null || !message.Valid() || message.finish)
		{
			return;
		}
		ProtoData_Message_step step = new ProtoData_Message_step(stepId, (int)option, index);
		string url = ProtoData_Message_update.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (ProtoData_Message_update proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				if (step != null)
				{
					GameData_CharacterSMS data = Singleton<DataHub>.Get().GetData<GameData_CharacterSMS>(messageId);
					if (data != null)
					{
						if (data.type == 1)
						{
							bool flag = false;
							for (int i = 0; i < _listStoryMessageProcess.Count; i++)
							{
								if (_listStoryMessageProcess.get_Item(i).messageId == data.ID)
								{
									_listStoryMessageProcess.get_Item(i).AddStep(step);
									flag = true;
									break;
								}
							}
							if (!flag)
							{
								MessageProcess item = new MessageProcess(messageId, new List<ProtoData_Message_step> { step }, finish: false);
								_listStoryMessageProcess.Add(item);
							}
						}
						else if (data.type == 2 || data.type == 3 || data.type == 4)
						{
							if (!_dictDailyMessageProcess.TryGetValue(data.from, out var value))
							{
								_dictDailyMessageProcess.Add(data.from, new List<MessageProcess>());
								value = _dictDailyMessageProcess.get_Item(data.from);
							}
							for (int j = 0; j < value.Count; j++)
							{
								if (value.get_Item(j).messageId == data.ID)
								{
									value.get_Item(j).AddStep(step);
									break;
								}
							}
						}
					}
				}
				if (option == MessageOptionType.Check)
				{
					PushUnreadDailyMessage();
				}
				success?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
				fail?.Invoke();
			}
		}, messageId, step);
	}

	public void Proto_DeleteMessageStep(int messageId, int stepId, MessageOptionType option, int index, Action success, Action fail)
	{
		MessageProcess message = GetMessage(messageId);
		if (message == null || !message.Valid() || message.finish)
		{
			return;
		}
		ProtoData_Message_step step = new ProtoData_Message_step(stepId, (int)option, index);
		string url = ProtoData_Message_delete.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (ProtoData_Message_delete proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				if (step != null)
				{
					GameData_CharacterSMS data = Singleton<DataHub>.Get().GetData<GameData_CharacterSMS>(messageId);
					if (data != null)
					{
						List<MessageProcess> value;
						if (data.type == 1)
						{
							for (int i = 0; i < _listStoryMessageProcess.Count; i++)
							{
								if (_listStoryMessageProcess.get_Item(i).messageId == data.ID)
								{
									_listStoryMessageProcess.get_Item(i).DeleteStep(step);
									break;
								}
							}
						}
						else if ((data.type == 2 || data.type == 3 || data.type == 4) && _dictDailyMessageProcess.TryGetValue(data.from, out value))
						{
							for (int j = 0; j < value.Count; j++)
							{
								if (value.get_Item(j).messageId == data.ID)
								{
									value.get_Item(j).DeleteStep(step);
									break;
								}
							}
						}
					}
				}
				success?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
				fail?.Invoke();
			}
		}, messageId, step);
	}

	public void Proto_GetMessageGift(int id, int index, Action success, Action fail)
	{
		string url = ProtoData_Message_getGift.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (ProtoData_Message_getGift proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA);
				CommonUI.ShowRewardList(new List<ProtoData_Item>(proto.DATA));
				success?.Invoke();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
				fail?.Invoke();
			}
		}, id, index);
	}

	public void Proto_FinishMessage(int id, Action success, Action fail)
	{
		GameData_CharacterSMS data = Singleton<DataHub>.Get().GetData<GameData_CharacterSMS>(id);
		if (data == null)
		{
			return;
		}
		if (data.type == 3)
		{
			string url = Proto_Message_finishLike.GetUrl();
			Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Message_finishLike proto, string errorOrText) =>
			{
				if (proto != null && proto.RESULT == 1)
				{
					ProtoData_Message_PostLikeResult dATA = proto.DATA;
					Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(dATA.itemList);
					CommonUI.ShowRewardList(new List<ProtoData_Item>(dATA.itemList));
					GameData_CharacterSMS data2 = Singleton<DataHub>.Get().GetData<GameData_CharacterSMS>(id);
					if (data2 != null)
					{
						if (!_dictDailyMessageProcess.TryGetValue(data2.from, out var value))
						{
							_dictDailyMessageProcess.Add(data2.from, new List<MessageProcess>());
							value = _dictDailyMessageProcess.get_Item(data2.from);
						}
						for (int i = 0; i < value.Count; i++)
						{
							if (value.get_Item(i).messageId == data2.ID)
							{
								value.get_Item(i).Finish();
								break;
							}
						}
					}
					Singleton<SignalManager>.Get().Find<Signal_Flush_MessageTip_MessageFinish>()?.Invoke(id);
					success?.Invoke();
					int[] smsList = proto.DATA.smsList;
					for (int j = 0; j < smsList.Length; j++)
					{
						ProtoData_Message_progress protoData_Message_progress = new ProtoData_Message_progress
						{
							id = smsList[j]
						};
						if (Singleton<DataHub>.Get().GetData<GameData_CharacterSMS>(protoData_Message_progress.id) != null)
						{
							List<ProtoData_Message_step> progress = ParseMessageStepProtoData(protoData_Message_progress.step_list);
							if (!_dictDailyMessageProcess.TryGetValue(data2.from, out var value2))
							{
								_dictDailyMessageProcess.Add(data2.from, new List<MessageProcess>());
								value2 = _dictDailyMessageProcess.get_Item(data2.from);
							}
							bool flag = false;
							for (int k = 0; k < value2.Count; k++)
							{
								if (value2.get_Item(k).messageId == data2.ID && !value2.get_Item(k).finish)
								{
									value2.get_Item(k).RefreshStep(progress);
									flag = true;
									break;
								}
							}
							if (!flag)
							{
								MessageProcess item = new MessageProcess(protoData_Message_progress.id, progress, finish: false);
								value2.Add(item);
							}
						}
					}
					PushUnreadDailyMessage();
				}
				else
				{
					Debug.LogError("Response error: " + errorOrText);
					fail?.Invoke();
				}
			}, id);
			return;
		}
		string url2 = ProtoData_Message_finish.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url2, (ProtoData_Message_finish proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				Singleton<PlayerManager>.Get().Master.PackageSubSystem.UpdateData_numIncrease(proto.DATA);
				CommonUI.ShowRewardList(new List<ProtoData_Item>(proto.DATA));
				GameData_CharacterSMS data2 = Singleton<DataHub>.Get().GetData<GameData_CharacterSMS>(id);
				if (data2 != null)
				{
					if (data2.type == 1)
					{
						for (int i = 0; i < _listStoryMessageProcess.Count; i++)
						{
							if (_listStoryMessageProcess.get_Item(i).messageId == data2.ID)
							{
								_listStoryMessageProcess.get_Item(i).Finish();
								break;
							}
						}
					}
					else if (data2.type == 2 || data2.type == 4)
					{
						if (!_dictDailyMessageProcess.TryGetValue(data2.from, out var value))
						{
							_dictDailyMessageProcess.Add(data2.from, new List<MessageProcess>());
							value = _dictDailyMessageProcess.get_Item(data2.from);
						}
						for (int j = 0; j < value.Count; j++)
						{
							if (value.get_Item(j).messageId == data2.ID)
							{
								value.get_Item(j).Finish();
								break;
							}
						}
					}
				}
				Singleton<SignalManager>.Get().Find<Signal_Flush_MessageTip_MessageFinish>()?.Invoke(id);
				success?.Invoke();
				PushUnreadDailyMessage();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
				fail?.Invoke();
			}
		}, id);
	}

	public List<MessageProcess> GetUnreadDailyMessage()
	{
		List<MessageProcess> list = new List<MessageProcess>();
		foreach (List<MessageProcess> value in _dictDailyMessageProcess.Values)
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (!value.get_Item(i).finish)
				{
					list.Add(value.get_Item(i));
				}
			}
		}
		return list;
	}

	public Dictionary<int, List<GameData_CharacterSMS>> GetFinishDailyMessage()
	{
		Dictionary<int, List<GameData_CharacterSMS>> dictionary = new Dictionary<int, List<GameData_CharacterSMS>>();
		foreach (KeyValuePair<int, List<MessageProcess>> item in _dictDailyMessageProcess)
		{
			List<MessageProcess> value = item.Value;
			List<GameData_CharacterSMS> list = null;
			for (int i = 0; i < value.Count; i++)
			{
				if (value.get_Item(i).finish)
				{
					if (list == null)
					{
						list = new List<GameData_CharacterSMS>();
					}
					list.Add(value.get_Item(i).Data);
				}
			}
			if (list != null && list.Count > 0)
			{
				dictionary.Add(item.Key, list);
			}
		}
		return dictionary;
	}

	public void LoadMessageDataFile(MessageProcess message)
	{
		if (message != null && message.Valid())
		{
			Current = message;
			_player.CleanUp();
			string dramaName = message.Sender.res + "/" + message.Data.drama;
			_player.Load(dramaName, message.listProcess, message.finish);
		}
	}

	public void LoadMessageDataFile(string drama)
	{
		Current = null;
		_player.CleanUp();
		_player.Load(drama, null, finish: false);
	}

	public void StartPlayMessage()
	{
		_player.Play();
	}

	public void StopPlayMessage()
	{
		_player.Stop();
	}

	public void LaunchEventOption(MessageOptionType type, int index)
	{
		_player.Launch(type, index);
	}

	public MessageProcess GetMessage(int messageId)
	{
		MessageProcess messageProcess = null;
		if (_dictDailyMessageProcess != null)
		{
			foreach (List<MessageProcess> value in _dictDailyMessageProcess.Values)
			{
				for (int i = 0; i < value.Count; i++)
				{
					if (value.get_Item(i).messageId == messageId)
					{
						messageProcess = value.get_Item(i);
						break;
					}
				}
				if (messageProcess != null)
				{
					break;
				}
			}
		}
		if (messageProcess == null && _listStoryMessageProcess != null)
		{
			for (int j = 0; j < _listStoryMessageProcess.Count; j++)
			{
				if (_listStoryMessageProcess.get_Item(j).messageId == messageId)
				{
					messageProcess = _listStoryMessageProcess.get_Item(j);
					break;
				}
			}
		}
		return messageProcess;
	}

	public void PushUnreadDailyMessage()
	{
		if (_dictDailyMessageProcess == null)
		{
			return;
		}
		UI_Main um = MonoSingleton<UIMgr>.Get().GetUI<UI_Main>(Name_UI.UI_Main);
		if (um == null)
		{
			return;
		}
		List<MessageProcess> list = new List<MessageProcess>();
		foreach (List<MessageProcess> value in _dictDailyMessageProcess.Values)
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (!value.get_Item(i).finish)
				{
					list.Add(value.get_Item(i));
				}
			}
		}
		if (list.Count > 0 && um.Page != UI_Main.PageLabel.Gacha)
		{
			list.Sort((MessageProcess x, MessageProcess y) =>
			{
				if (x.check && !y.check)
				{
					return 1;
				}
				return (!x.check && y.check) ? (-1) : (x.Data.order - y.Data.order);
			});
			MessageProcess message = list.get_Item(0);
			if (message == null || message.Data == null || (message.Data.type != 2 && message.Data.type != 3 && message.Data.type != 4) || Singleton<DataHub>.Get().GetData<GameData_CharacterSMSSender>(message.Data.from) == null)
			{
				return;
			}
			MonoSingleton<UIMgr>.Get().RegisterWaitAction(WaitPipe.Main, string.Empty, WaitActionSort.Message, () =>
			{
				if (!message.check)
				{
					GameTimer.ClearOnce(MESSAGE_TIP_TIMER, ignoreAction: true);
					GameTimer.CreateOnce(MESSAGE_TIP_TIMER, TIP_DETAIL_DURATION, null, () =>
					{
						ChangeMessageState(message.messageId);
					});
				}
				if (MonoSingleton<UIMgr>.Valid() && MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UI_Main) && um.IsUIContentShow())
				{
					MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIOverlay_MessageDaily });
					Singleton<SignalManager>.Get().Find<Signal_Flush_MessageTip_NewMessage>()?.Invoke(message);
				}
			});
		}
		else if (MonoSingleton<UIMgr>.Valid() && MonoSingleton<UIMgr>.Get().IsUIOpenedOrPrepareOpen(Name_UI.UIOverlay_MessageDaily))
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_CloseUI>(new object[1] { Name_UI.UIOverlay_MessageDaily });
		}
	}

	private void CallBack_CheckMessage(int messageId)
	{
		GameTimer.ClearOnce(MESSAGE_TIP_TIMER, ignoreAction: true);
		ChangeMessageState(messageId);
		CheckMessage();
	}

	private void CallBack_ReadDaily(int messageId)
	{
		if (_dictDailyMessageProcess != null)
		{
			MessageProcess message = GetMessage(messageId);
			if (message != null)
			{
				LoadMessageDataFile(message);
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_MessageChat });
			}
		}
	}

	private void CallBack_ReadStory(MessageProcess message)
	{
		if (message != null && message.Valid())
		{
			MonoSingleton<UIMgr>.Get().RegisterWaitAction(WaitPipe.CityOnly, Name_UI.UIPop_MessageChat, WaitActionSort.Message, () =>
			{
				LoadMessageDataFile(message);
				MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_MessageChat });
			});
		}
		else
		{
			IsIdle = true;
		}
	}

	private void CallBack_RequestLikeMessage(int characterId)
	{
		int[] array = new int[1] { characterId };
		string url = Proto_Message_requestLike.GetUrl();
		Singleton<GameOnlineManager>.Get().ApiRequest(url, (Proto_Message_requestLike proto, string errorOrText) =>
		{
			if (proto != null && proto.RESULT == 1)
			{
				for (int i = 0; i < proto.DATA.Length; i++)
				{
					ProtoData_Message_progress protoData_Message_progress = new ProtoData_Message_progress
					{
						id = proto.DATA[i]
					};
					GameData_CharacterSMS data = Singleton<DataHub>.Get().GetData<GameData_CharacterSMS>(protoData_Message_progress.id);
					if (data != null)
					{
						List<ProtoData_Message_step> progress = ParseMessageStepProtoData(protoData_Message_progress.step_list);
						if (!_dictDailyMessageProcess.TryGetValue(data.from, out var value))
						{
							_dictDailyMessageProcess.Add(data.from, new List<MessageProcess>());
							value = _dictDailyMessageProcess.get_Item(data.from);
						}
						bool flag = false;
						for (int j = 0; j < value.Count; j++)
						{
							if (value.get_Item(j).messageId == data.ID && !value.get_Item(j).finish)
							{
								value.get_Item(j).RefreshStep(progress);
								flag = true;
								break;
							}
						}
						if (!flag)
						{
							MessageProcess item = new MessageProcess(protoData_Message_progress.id, progress, finish: false);
							value.Add(item);
						}
					}
				}
				PushUnreadDailyMessage();
			}
			else
			{
				Debug.LogError("Response error: " + errorOrText);
			}
		}, array);
	}

	private void ChangeMessageState(int messageId)
	{
		MessageProcess message = GetMessage(messageId);
		if (message != null && !message.check)
		{
			Proto_UpdateMessageStep(messageId, -1, MessageOptionType.Check, 1, null, null);
		}
	}

	private void CheckStoryMessageUnlock()
	{
		if (!GLMisc.InCity() || !IsIdle || _listStoryMessageProcess == null)
		{
			return;
		}
		int level = Singleton<PlayerManager>.Get().Master.Level;
		for (int num = _listStoryMessageProcess.Count - 1; num >= 0; num--)
		{
			if (!IsIdle)
			{
				break;
			}
			MessageProcess message = _listStoryMessageProcess.get_Item(num);
			if (!message.finish && !_listErrorMessage.Contains(message.messageId))
			{
				if (message.Data.type == 1)
				{
					if (message.check)
					{
						MonoSingleton<UIMgr>.Get().RegisterWaitAction(WaitPipe.CityOnly, Name_UI.UIPop_MessageStory, WaitActionSort.Message, () =>
						{
							MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_MessageStory });
							Singleton<SignalManager>.Get().Find<Signal_Flush_MessageStory_RefreshData>()?.Invoke(message);
						});
						IsIdle = false;
						break;
					}
					bool flag = Singleton<ActivityCharacterManager>.Get().GetCommonActivityData(message.Data.activityId)?.IsOpen ?? false;
					if ((message.cond.x == 1 && level >= message.cond.y) & flag)
					{
						Proto_UpdateMessageStep(message.messageId, -1, MessageOptionType.Check, 1, () =>
						{
							if (MonoSingleton<UIMgr>.Valid())
							{
								MonoSingleton<UIMgr>.Get().RegisterWaitAction(WaitPipe.CityOnly, Name_UI.UIPop_MessageStory, WaitActionSort.Message, () =>
								{
									MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_MessageStory });
									Singleton<SignalManager>.Get().Find<Signal_Flush_MessageStory_RefreshData>()?.Invoke(message);
								});
							}
						}, () =>
						{
							if (!_listErrorMessage.Contains(message.messageId))
							{
								_listErrorMessage.Add(message.messageId);
							}
							IsIdle = true;
						});
						IsIdle = false;
						break;
					}
					if ((message.cond.x == 2 && Singleton<DungeonDataManager>.Get().IsDungeonPassed(message.cond.y)) & flag)
					{
						Proto_UpdateMessageStep(message.messageId, -1, MessageOptionType.Check, 1, () =>
						{
							if (MonoSingleton<UIMgr>.Valid())
							{
								MonoSingleton<UIMgr>.Get().RegisterWaitAction(WaitPipe.CityOnly, Name_UI.UIPop_MessageStory, WaitActionSort.Message, () =>
								{
									MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_MessageStory });
									Singleton<SignalManager>.Get().Find<Signal_Flush_MessageStory_RefreshData>()?.Invoke(message);
								});
							}
						}, () =>
						{
							if (!_listErrorMessage.Contains(message.messageId))
							{
								_listErrorMessage.Add(message.messageId);
							}
							IsIdle = true;
						});
						IsIdle = false;
						break;
					}
				}
				else if (message.Data.type == 4)
				{
					bool flag2 = Singleton<ActivityCharacterManager>.Get().GetCommonActivityData(message.Data.activityId)?.IsOpen ?? false;
					bool flag3 = false;
					if ((message.cond.x == 1 && level >= message.cond.y) & flag2)
					{
						flag3 = true;
					}
					else if ((message.cond.x == 2 && Singleton<DungeonDataManager>.Get().IsDungeonPassed(message.cond.y)) & flag2)
					{
						flag3 = true;
					}
					if (flag2 & flag3)
					{
						_listStoryMessageProcess.RemoveAt(num);
						if (_dictDailyMessageProcess.TryGetValue(message.Data.from, out var value))
						{
							if (value != null)
							{
								bool flag4 = false;
								for (int num2 = 0; num2 < value.Count; num2++)
								{
									if (value.get_Item(num2) != null && value.get_Item(num2).messageId == message.messageId)
									{
										flag4 = true;
										break;
									}
								}
								if (!flag4)
								{
									value.Add(message);
								}
							}
							else
							{
								_dictDailyMessageProcess.set_Item(message.Data.from, new List<MessageProcess> { message });
							}
						}
						else
						{
							_dictDailyMessageProcess.Add(message.Data.from, new List<MessageProcess> { message });
						}
						if (!message.check)
						{
							PushUnreadDailyMessage();
						}
					}
				}
			}
		}
	}

	private void CheckMessage()
	{
		if (_dictDailyMessageProcess == null)
		{
			return;
		}
		List<MessageProcess> list = new List<MessageProcess>();
		foreach (List<MessageProcess> value in _dictDailyMessageProcess.Values)
		{
			for (int i = 0; i < value.Count; i++)
			{
				if (!value.get_Item(i).finish)
				{
					list.Add(value.get_Item(i));
				}
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		if (list.Count > 1)
		{
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_MessageNew });
			return;
		}
		MessageProcess messageProcess = list.get_Item(0);
		if (messageProcess != null)
		{
			LoadMessageDataFile(messageProcess);
			MonoSingleton<UIMgr>.Get().CmdUI<UICmd_OpenUI>(new object[1] { Name_UI.UIPop_MessageChat });
		}
	}
}
