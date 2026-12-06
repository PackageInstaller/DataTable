using System.Collections.Generic;
using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;

namespace GameLogic.GameModules.MessageModule;

public class MessageProcess
{
	public int messageId;

	public bool check;

	public string words;

	public bool finish;

	public VecInt2 cond = VecInt2.zero;

	public List<ProtoData_Message_step> listProcess = new List<ProtoData_Message_step>();

	private GameData_CharacterSMS _messageData;

	private GameData_CharacterSMSSender _senderData;

	public GameData_CharacterSMS Data => _messageData;

	public GameData_CharacterSMSSender Sender => _senderData;

	public MessageProcess(int messageId, List<ProtoData_Message_step> progress, bool finish)
	{
		this.messageId = messageId;
		this.finish = finish;
		RefreshStep(progress);
		_messageData = Singleton<DataHub>.Get().GetData<GameData_CharacterSMS>(messageId);
		if (_messageData != null)
		{
			_senderData = Singleton<DataHub>.Get().GetData<GameData_CharacterSMSSender>(_messageData.from);
			string dramaName = _senderData.res + "/" + _messageData.drama;
			words = ShortMessageManager.GetFirstWords(dramaName);
			string[] array = _messageData.cond.Split(';');
			if (array.Length >= 2)
			{
				int.TryParse(array[0], out cond.x);
				int.TryParse(array[1], out cond.y);
			}
		}
	}

	public bool Valid()
	{
		if (_messageData != null)
		{
			return _senderData != null;
		}
		return false;
	}

	public void RefreshStep(List<ProtoData_Message_step> progress)
	{
		listProcess.Clear();
		if (progress != null)
		{
			for (int i = 0; i < progress.Count; i++)
			{
				if (progress.get_Item(i) != null)
				{
					listProcess.Add(progress.get_Item(i));
				}
			}
			listProcess.Sort((ProtoData_Message_step x, ProtoData_Message_step y) => x.id - y.id);
		}
		check = listProcess.Count > 0;
	}

	public void AddStep(ProtoData_Message_step step)
	{
		if (step != null)
		{
			if (listProcess == null)
			{
				listProcess = new List<ProtoData_Message_step>();
			}
			listProcess.Add(step);
			listProcess.Sort((ProtoData_Message_step x, ProtoData_Message_step y) => x.id - y.id);
			check = true;
		}
	}

	public void DeleteStep(ProtoData_Message_step step)
	{
		if (step == null || listProcess == null)
		{
			return;
		}
		for (int i = 0; i < listProcess.Count; i++)
		{
			if (listProcess.get_Item(i).id == step.id)
			{
				listProcess.RemoveAt(i);
				break;
			}
		}
	}

	public void Finish()
	{
		finish = true;
	}

	public void Term()
	{
		listProcess.Clear();
		listProcess = null;
		_messageData = null;
	}
}
