#define LOG_PUBLISH
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CSnap.Client;
using CSnap.Core;
using CSnap.Gameplay;
using Google.Protobuf;
using Google.Protobuf.Collections;
using ProtoCsmsg;
using ProtoObject;
using cfg.client;
using cfg.common;

namespace Model;

public class ModelMail : ModelBase
{
	private Dictionary<int, int> _dicNewMailNum;

	private long attachmentClaimTime = -1L;

	private bool isSystemRecieved;

	private int cur_category;

	private ulong cur_mailId;

	private Dictionary<int, Dictionary<ulong, MailData>> _dicMailData;

	private Dictionary<ulong, MailData> _dicQuesMail;

	private int isQuesRecieved;

	public long GetAttachmentClaimTime()
	{
		return attachmentClaimTime;
	}

	public ulong GetCurMailId()
	{
		return cur_mailId;
	}

	public int GetCurCategory()
	{
		return cur_category;
	}

	public void SetCurMailId(int category, ulong id, bool shouldNotify = true)
	{
		if (shouldNotify && cur_mailId != id)
		{
			attachmentClaimTime = -1L;
			cur_mailId = id;
			Signals.Get<MailDataRefreshSignal>().Dispatch(arg1: false, category, new MailTreasureShowInfo(needShow: false, isGetAll: false));
		}
		else
		{
			cur_mailId = id;
		}
	}

	public void SetCurCategory(int category)
	{
		cur_category = category;
		if (cur_category == 0)
		{
			isSystemRecieved = false;
		}
	}

	public MailData GetMailData(int category, ulong mailId)
	{
		if (_dicMailData.ContainsKey(category) && _dicMailData.get_Item(category).ContainsKey(mailId))
		{
			return _dicMailData.get_Item(category).get_Item(mailId);
		}
		return null;
	}

	public bool CanGainReward(int category, ulong mailId = 0uL, bool showTips = false)
	{
		switch (category)
		{
		case 2:
		{
			int treasureChestEmptyNum = ModelFacade4All.GetModel<ModelTreasureChest>().GetTreasureChestEmptyNum();
			List<MailData> inputList = CollectionPool<List<MailData>, MailData>.Get();
			GetMailDataList(ref inputList, category);
			int num = 0;
			if (mailId == 0L)
			{
				foreach (MailData item in inputList)
				{
					if (item.attachStatus != E_Mail_Attach_Stat.NotGet)
					{
						continue;
					}
					num += item.rewardList.Count;
					if (num > treasureChestEmptyNum)
					{
						if (showTips)
						{
							MonoSingleton<UIViewManager>.Instance.ShowMessageTips(753uL);
						}
						CollectionPool<List<MailData>, MailData>.Release(inputList);
						return false;
					}
				}
				CollectionPool<List<MailData>, MailData>.Release(inputList);
				return true;
			}
			MailData mailData = GetMailData(category, mailId);
			bool num2 = mailData != null && mailData.attachStatus == E_Mail_Attach_Stat.NotGet && mailData.rewardList.Count <= treasureChestEmptyNum;
			if (!num2 & showTips)
			{
				MonoSingleton<UIViewManager>.Instance.ShowMessageTips(753uL);
			}
			return num2;
		}
		case 1:
			return true;
		default:
			return false;
		}
	}

	public void GetMailDataList(ref List<MailData> inputList, int catogory = 0)
	{
		inputList.Clear();
		if (catogory == 0)
		{
			catogory = cur_category;
		}
		if (_dicMailData == null || !_dicMailData.ContainsKey(catogory))
		{
			return;
		}
		foreach (MailData value in _dicMailData.get_Item(catogory).Values)
		{
			if (value.category == catogory)
			{
				inputList.Add(value);
			}
		}
	}

	public MailData GetCurMailData()
	{
		if (_dicMailData == null || !_dicMailData.ContainsKey(cur_category))
		{
			return null;
		}
		if (_dicMailData.get_Item(cur_category).ContainsKey(GetCurMailId()))
		{
			return _dicMailData.get_Item(cur_category).get_Item(GetCurMailId());
		}
		return null;
	}

	public void ClearMailDicData()
	{
		if (_dicMailData == null)
		{
			return;
		}
		foreach (Dictionary<ulong, MailData> value in _dicMailData.Values)
		{
			CollectionPool<Dictionary<ulong, MailData>, KeyValuePair<ulong, MailData>>.Release(value);
		}
		CollectionPool<Dictionary<int, Dictionary<ulong, MailData>>, KeyValuePair<int, Dictionary<ulong, MailData>>>.Release(_dicMailData);
		_dicMailData = null;
	}

	public void TryOpenMailWindow()
	{
		Req_Pull_Mail(1);
	}

	protected override void Ctor()
	{
		BindServerMessage(typeof(SC_New_Mail_Notify), On_SC_New_Mail_Notify);
		BindServerMessage(typeof(SC_Pull_Mail_Request), On_SC_Pull_Mail_Resp);
		BindServerMessage(typeof(SC_Read_Mail), On_SC_Read_Mail_Resp);
		BindServerMessage(typeof(SC_Receive_Reward), On_SC_Get_Reward_Resp);
		BindServerMessage(typeof(SC_Receive_All_Reward), On_SC_Get_All_Reward_Resp);
		BindServerMessage(typeof(SC_Delete_Mail), On_SC_Delete_Mail_Resp);
		BindServerMessage(typeof(SC_Delete_All_Mail), On_SC_Delete_All_Mail_Resp);
		BindServerMessage(typeof(SC_NotifyTip), On_SC_NotifyTip);
		_dicNewMailNum = CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Get();
		Ctor_Questionaire();
	}

	protected override void Dtor()
	{
		UnbindServerMessage(typeof(SC_New_Mail_Notify), On_SC_New_Mail_Notify);
		UnbindServerMessage(typeof(SC_Pull_Mail_Request), On_SC_Pull_Mail_Resp);
		UnbindServerMessage(typeof(SC_Read_Mail), On_SC_Read_Mail_Resp);
		UnbindServerMessage(typeof(SC_Receive_Reward), On_SC_Get_Reward_Resp);
		UnbindServerMessage(typeof(SC_Receive_All_Reward), On_SC_Get_All_Reward_Resp);
		UnbindServerMessage(typeof(SC_Delete_Mail), On_SC_Delete_Mail_Resp);
		UnbindServerMessage(typeof(SC_Delete_All_Mail), On_SC_Delete_All_Mail_Resp);
		UnbindServerMessage(typeof(SC_NotifyTip), On_SC_NotifyTip);
		if (_dicMailData != null)
		{
			foreach (Dictionary<ulong, MailData> value in _dicMailData.Values)
			{
				CollectionPool<Dictionary<ulong, MailData>, KeyValuePair<ulong, MailData>>.Release(value);
			}
			CollectionPool<Dictionary<int, Dictionary<ulong, MailData>>, KeyValuePair<int, Dictionary<ulong, MailData>>>.Release(_dicMailData);
			_dicMailData = null;
		}
		if (_dicNewMailNum != null)
		{
			CollectionPool<Dictionary<int, int>, KeyValuePair<int, int>>.Release(_dicNewMailNum);
			_dicNewMailNum = null;
		}
		Dtor_Questionaire();
	}

	protected override void OnReset()
	{
		_dicNewMailNum.Clear();
		Reset_Questionaire();
	}

	public int GetNewMailCount()
	{
		int num = 0;
		if (_dicNewMailNum == null)
		{
			return 0;
		}
		foreach (int value in _dicNewMailNum.Values)
		{
			num += value;
		}
		return num;
	}

	public void Req_Pull_Mail(int category)
	{
		CS_Pull_Mail_Request cS_Pull_Mail_Request = GenericPool<CS_Pull_Mail_Request>.Get();
		cS_Pull_Mail_Request.Category = category;
		NetManager.Instance.Send(cS_Pull_Mail_Request);
		GenericPool<CS_Pull_Mail_Request>.Release(cS_Pull_Mail_Request, collectionCheck: false);
	}

	public void Req_Collect_Mail(ulong mailId, bool isCollect)
	{
		CS_Collect_Mail cS_Collect_Mail = GenericPool<CS_Collect_Mail>.Get();
		cS_Collect_Mail.MailId = mailId;
		cS_Collect_Mail.ToCollect = isCollect;
		NetManager.Instance.Send(cS_Collect_Mail);
		GenericPool<CS_Collect_Mail>.Release(cS_Collect_Mail, collectionCheck: false);
	}

	public void Req_Read_Mail(ulong mailId)
	{
		CS_Read_Mail cS_Read_Mail = GenericPool<CS_Read_Mail>.Get();
		cS_Read_Mail.MailId = mailId;
		NetManager.Instance.Send(cS_Read_Mail);
		GenericPool<CS_Read_Mail>.Release(cS_Read_Mail, collectionCheck: false);
	}

	public void Req_Get_Reward(int category, ulong mailId)
	{
		CS_Receive_Reward cS_Receive_Reward = GenericPool<CS_Receive_Reward>.Get();
		if (CanGainReward(category, mailId, showTips: true))
		{
			cS_Receive_Reward.MailId = mailId;
			NetManager.Instance.Send(cS_Receive_Reward);
			GenericPool<CS_Receive_Reward>.Release(cS_Receive_Reward, collectionCheck: false);
		}
	}

	public void Req_Get_AllReward(int category = 0)
	{
		CS_Receive_All_Reward cS_Receive_All_Reward = GenericPool<CS_Receive_All_Reward>.Get();
		if (category == 0)
		{
			category = cur_category;
		}
		if (CanGainReward(category, 0uL, showTips: true))
		{
			cS_Receive_All_Reward.Category = category;
			NetManager.Instance.Send(cS_Receive_All_Reward);
			GenericPool<CS_Receive_All_Reward>.Release(cS_Receive_All_Reward, collectionCheck: false);
		}
	}

	public void Req_Delete_Mail(ulong mailId)
	{
		CS_Delete_Mail cS_Delete_Mail = GenericPool<CS_Delete_Mail>.Get();
		cS_Delete_Mail.MailId = mailId;
		NetManager.Instance.Send(cS_Delete_Mail);
		GenericPool<CS_Delete_Mail>.Release(cS_Delete_Mail, collectionCheck: false);
	}

	public void Req_DeleteAll_Mail(int category = 0)
	{
		CS_Delete_All_Mail cS_Delete_All_Mail = GenericPool<CS_Delete_All_Mail>.Get();
		if (category == 0)
		{
			category = cur_category;
		}
		cS_Delete_All_Mail.Category = category;
		NetManager.Instance.Send(cS_Delete_All_Mail);
		GenericPool<CS_Delete_All_Mail>.Release(cS_Delete_All_Mail, collectionCheck: false);
	}

	private void On_SC_New_Mail_Notify(IMessage iMsg)
	{
		SC_New_Mail_Notify sC_New_Mail_Notify = (SC_New_Mail_Notify)iMsg;
		int num = 0;
		foreach (KeyValuePair<int, int> item in _dicNewMailNum)
		{
			num += item.Value;
		}
		int num2 = 0;
		_dicNewMailNum.Clear();
		foreach (KeyValuePair<int, int> datum in sC_New_Mail_Notify.Data)
		{
			_dicNewMailNum.Add(datum.Key, datum.Value);
			num2 += datum.Value;
		}
		if (num2 > num)
		{
			Signals.Get<MailGetNewMail>().Dispatch();
		}
		ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.NewMailNum);
		SetQuesDataIdList(sC_New_Mail_Notify.QuestionnaireMailId);
	}

	private void On_SC_Pull_Mail_Resp(IMessage iMsg)
	{
		SC_Pull_Mail_Request sC_Pull_Mail_Request = (SC_Pull_Mail_Request)iMsg;
		if (isQuesRecieved > 0)
		{
			SetQuesDataList(sC_Pull_Mail_Request);
			return;
		}
		if (sC_Pull_Mail_Request.ErrorCode != 0)
		{
			Log.Error("SC_Pull_Mail_Request Error:{0}", sC_Pull_Mail_Request.ErrorCode);
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_Pull_Mail_Request.ErrorCode);
			return;
		}
		if (_dicMailData == null)
		{
			_dicMailData = CollectionPool<Dictionary<int, Dictionary<ulong, MailData>>, KeyValuePair<int, Dictionary<ulong, MailData>>>.Get();
		}
		if (_dicMailData.ContainsKey(sC_Pull_Mail_Request.Category))
		{
			_dicMailData.get_Item(sC_Pull_Mail_Request.Category).Clear();
		}
		else
		{
			_dicMailData.set_Item(sC_Pull_Mail_Request.Category, CollectionPool<Dictionary<ulong, MailData>, KeyValuePair<ulong, MailData>>.Get());
		}
		for (int i = 0; i < sC_Pull_Mail_Request.Data.Count; i++)
		{
			MailData mailData = new MailData(sC_Pull_Mail_Request.Data.get_Item(i), i);
			if (_dicMailData.get_Item(mailData.category) == null)
			{
				_dicMailData.set_Item(mailData.category, CollectionPool<Dictionary<ulong, MailData>, KeyValuePair<ulong, MailData>>.Get());
			}
			_dicMailData.get_Item(mailData.category).set_Item(mailData.mailId, mailData);
		}
		Signals.Get<MailDataRefreshSignal>().Dispatch(arg1: true, sC_Pull_Mail_Request.Category, new MailTreasureShowInfo(needShow: false, isGetAll: false));
		CheckOpenMailWindow(sC_Pull_Mail_Request);
	}

	private void CheckOpenMailWindow(SC_Pull_Mail_Request msg)
	{
		if (msg.Category == 1 && !MonoSingleton<UIViewManager>.Instance.IsUIScreenOpen("MailWindowController"))
		{
			isSystemRecieved = true;
		}
		if (isSystemRecieved)
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("MailWindowController");
			isSystemRecieved = false;
		}
	}

	private void On_SC_Collect_Mail_Resp(IMessage iMsg)
	{
		SC_Collect_Mail sC_Collect_Mail = (SC_Collect_Mail)iMsg;
		if (sC_Collect_Mail.ErrorCode != 0)
		{
			Log.Error("SC_Collect_Mail Error:{0}", sC_Collect_Mail.ErrorCode);
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_Collect_Mail.ErrorCode);
		}
	}

	private void On_SC_Read_Mail_Resp(IMessage iMsg)
	{
		SC_Read_Mail sC_Read_Mail = (SC_Read_Mail)iMsg;
		if (sC_Read_Mail.ErrorCode != 0)
		{
			Log.Error("SC_Read_Mail Error:{0}", sC_Read_Mail.ErrorCode);
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_Read_Mail.ErrorCode);
			return;
		}
		ulong mailId = sC_Read_Mail.MailId;
		bool flag = false;
		MailData mailData = null;
		if (_dicMailData == null)
		{
			return;
		}
		foreach (Dictionary<ulong, MailData> value in _dicMailData.Values)
		{
			if (value.ContainsKey(mailId))
			{
				value.get_Item(mailId).isRead = true;
				mailData = value.get_Item(mailId);
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			Log.Error($"mailId:{mailId} not found!");
		}
		int num = 0;
		foreach (Dictionary<ulong, MailData> value2 in _dicMailData.Values)
		{
			foreach (MailData value3 in value2.Values)
			{
				if (!value3.isRead)
				{
					num++;
				}
			}
		}
		if (_dicNewMailNum.ContainsKey(cur_category) && _dicNewMailNum.get_Item(cur_category) != num)
		{
			_dicNewMailNum.set_Item(cur_category, num);
		}
		Signals.Get<MailDataRefreshSignal>().Dispatch(arg1: false, mailData?.category ?? 0, new MailTreasureShowInfo(needShow: false, isGetAll: false));
	}

	private void On_SC_Get_Reward_Resp(IMessage iMsg)
	{
		SC_Receive_Reward sC_Receive_Reward = (SC_Receive_Reward)iMsg;
		if (sC_Receive_Reward.ErrorCode != 0)
		{
			Log.Error("SC_Receive_Reward Error:{0}", sC_Receive_Reward.ErrorCode);
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_Receive_Reward.ErrorCode);
			return;
		}
		ulong mailId = sC_Receive_Reward.MailId;
		MailData mailData = null;
		bool flag = false;
		ModelFacade4All.GetModel<ModelItem>();
		foreach (Dictionary<ulong, MailData> value2 in _dicMailData.Values)
		{
			if (!value2.ContainsKey(mailId))
			{
				continue;
			}
			value2.get_Item(mailId).attachStatus = ((value2.get_Item(mailId).attachStatus != E_Mail_Attach_Stat.None) ? E_Mail_Attach_Stat.Completed : E_Mail_Attach_Stat.None);
			value2.get_Item(mailId).isCollect = true;
			for (int i = 0; i < value2.get_Item(mailId).rewardList.Count; i++)
			{
				RewardData value = value2.get_Item(mailId).rewardList.get_Item(i);
				value.isGet = true;
				value2.get_Item(mailId).rewardList.set_Item(i, value);
				ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get((int)value.id);
				if (!flag && itemsBase.Type == 104)
				{
					flag = true;
				}
			}
			mailData = value2.get_Item(mailId);
		}
		if (mailData == null)
		{
			Log.Error($"mailId:{mailId} not found!");
		}
		attachmentClaimTime = Util.GetServerTimeStamp();
		Signals.Get<MailDataRefreshSignal>().Dispatch(arg1: false, mailData?.category ?? 0, new MailTreasureShowInfo(flag, isGetAll: false));
	}

	private void On_SC_Get_All_Reward_Resp(IMessage iMsg)
	{
		SC_Receive_All_Reward sC_Receive_All_Reward = (SC_Receive_All_Reward)iMsg;
		if (sC_Receive_All_Reward.ErrorCode != 0)
		{
			Log.Error("SC_Receive_Reward Error:{0}", sC_Receive_All_Reward.ErrorCode);
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_Receive_All_Reward.ErrorCode);
			return;
		}
		bool flag = false;
		ModelFacade4All.GetModel<ModelItem>();
		foreach (ulong mailId in sC_Receive_All_Reward.MailIds)
		{
			bool flag2 = false;
			foreach (Dictionary<ulong, MailData> value2 in _dicMailData.Values)
			{
				if (!value2.ContainsKey(mailId))
				{
					continue;
				}
				value2.get_Item(mailId).attachStatus = ((value2.get_Item(mailId).attachStatus != E_Mail_Attach_Stat.None) ? E_Mail_Attach_Stat.Completed : E_Mail_Attach_Stat.None);
				value2.get_Item(mailId).isCollect = true;
				if (!value2.get_Item(mailId).isRead)
				{
					value2.get_Item(mailId).isRead = true;
				}
				for (int i = 0; i < value2.get_Item(mailId).rewardList.Count; i++)
				{
					RewardData value = value2.get_Item(mailId).rewardList.get_Item(i);
					if (value.id != 0)
					{
						value.isGet = true;
						value2.get_Item(mailId).rewardList.set_Item(i, value);
						ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get((int)value.id);
						if (!flag && itemsBase != null && itemsBase.Type == 104)
						{
							flag = true;
						}
					}
				}
				flag2 = true;
			}
			if (!flag2)
			{
				Log.Error($"mailId:{mailId} not found!");
			}
		}
		Signals.Get<MailDataRefreshSignal>().Dispatch(arg1: false, sC_Receive_All_Reward.Category, new MailTreasureShowInfo(flag, isGetAll: true));
	}

	private void On_SC_Delete_Mail_Resp(IMessage iMsg)
	{
		SC_Delete_Mail sC_Delete_Mail = (SC_Delete_Mail)iMsg;
		if (sC_Delete_Mail.ErrorCode != 0)
		{
			Log.Error("SC_Delete_Mail Error:{0}", sC_Delete_Mail.ErrorCode);
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_Delete_Mail.ErrorCode);
			return;
		}
		ulong mailId = sC_Delete_Mail.MailId;
		bool flag = false;
		int arg = 0;
		foreach (Dictionary<ulong, MailData> value in _dicMailData.Values)
		{
			if (value.ContainsKey(mailId))
			{
				arg = value.get_Item(mailId).category;
				value.Remove(mailId);
				flag = true;
			}
		}
		if (!flag)
		{
			Log.Error($"mailId:{mailId} not found!");
		}
		Signals.Get<MailDataRefreshSignal>().Dispatch(arg1: true, arg, new MailTreasureShowInfo(needShow: false, isGetAll: false));
	}

	private void On_SC_Delete_All_Mail_Resp(IMessage iMsg)
	{
		SC_Delete_All_Mail sC_Delete_All_Mail = (SC_Delete_All_Mail)iMsg;
		if (sC_Delete_All_Mail.ErrorCode != 0)
		{
			Log.Error("SC_Delete_All_Mail Error:{0}", sC_Delete_All_Mail.ErrorCode);
			MonoSingleton<UIViewManager>.Instance.ShowErrorTips(sC_Delete_All_Mail.ErrorCode);
			return;
		}
		if (cur_category == sC_Delete_All_Mail.Category)
		{
			Req_Pull_Mail(cur_category);
		}
		Signals.Get<MailDataRefreshSignal>().Dispatch(arg1: true, sC_Delete_All_Mail.Category, new MailTreasureShowInfo(needShow: false, isGetAll: false));
	}

	private void On_SC_NotifyTip(IMessage iMsg)
	{
		SC_NotifyTip sC_NotifyTip = (SC_NotifyTip)iMsg;
		if (sC_NotifyTip.Id <= 0)
		{
			return;
		}
		TipsConfig tipsConfig = PbConfigManager.GetTables().TbTipsConfig.Get(sC_NotifyTip.Id);
		if (tipsConfig == null || sC_NotifyTip.Params == null)
		{
			return;
		}
		int num = tipsConfig.ParamType.Count;
		string[] array = new string[num];
		if (sC_NotifyTip.Id == 2007 || sC_NotifyTip.Id == 2008)
		{
			num = 2;
		}
		if (sC_NotifyTip.Params.Count < num)
		{
			return;
		}
		for (int i = 0; i < num; i++)
		{
			switch ((TIPS_PARAM_TYPE)tipsConfig.ParamType.get_Item(i))
			{
			case TIPS_PARAM_TYPE.TipsPtInt32Num:
				array[i] = IntToStringCache.ToStringCached(sC_NotifyTip.Params.get_Item(i).I32);
				break;
			case TIPS_PARAM_TYPE.TipsPtInt64Num:
				array[i] = sC_NotifyTip.Params.get_Item(i).I64.ToString();
				break;
			case TIPS_PARAM_TYPE.TipsPtItemMap:
			{
				MapField<int, long> items = sC_NotifyTip.Params.get_Item(i).Items;
				StringBuilder stringBuilder = new StringBuilder();
				foreach (KeyValuePair<int, long> item in items)
				{
					ItemsBase itemsBase = PbConfigManager.GetTables().TbItemsBase.Get(item.Key);
					if (itemsBase != null)
					{
						LocalizationManager.Instance.TryGetLanguage((ulong)itemsBase.Name, out var value);
						stringBuilder.Append(" ");
						stringBuilder.Append(value);
						stringBuilder.Append("X");
						stringBuilder.Append(item.Value);
						stringBuilder.Append(" ");
					}
				}
				array[i] = stringBuilder.ToString();
				stringBuilder.Clear();
				break;
			}
			case TIPS_PARAM_TYPE.TipsPtBehaviorLimit:
			{
				CreditBehaviorLimit creditBehaviorLimit = PbConfigManager.GetTables().TbCreditBehaviorLimit.Get(sC_NotifyTip.Params.get_Item(i).I32);
				if (creditBehaviorLimit != null)
				{
					array[i] = LocalizationManager.Instance.GetLanguage((ulong)creditBehaviorLimit.Describe);
				}
				break;
			}
			default:
				array[i] = UIUtils.ClientDisplayUserName(sC_NotifyTip.Params.get_Item(i).Str);
				break;
			}
		}
		if (tipsConfig.Content > 0)
		{
			LocalizationManager.Instance.TryGetLanguage((ulong)tipsConfig.Content.Value, out var value2);
			string format = value2;
			object[] args = array;
			string message = string.Format(format, args);
			MonoSingleton<UIViewManager>.Instance.ShowMessageTips(message);
		}
	}

	private void Ctor_Questionaire()
	{
		_dicQuesMail = CollectionPool<Dictionary<ulong, MailData>, KeyValuePair<ulong, MailData>>.Get();
	}

	private void Dtor_Questionaire()
	{
		if (_dicQuesMail != null)
		{
			CollectionPool<Dictionary<ulong, MailData>, KeyValuePair<ulong, MailData>>.Release(_dicQuesMail);
			_dicQuesMail = null;
		}
	}

	private void Reset_Questionaire()
	{
		_dicQuesMail.Clear();
	}

	public bool TryGotoQuesWebByMailId(ulong id)
	{
		if (_dicQuesMail == null)
		{
			return false;
		}
		if (!_dicQuesMail.ContainsKey(id))
		{
			return false;
		}
		MailData mailData = _dicQuesMail.get_Item(id);
		if (mailData.category == -1)
		{
			return false;
		}
		string mailLink = mailData.GetMailLink();
		if (string.IsNullOrEmpty(mailLink))
		{
			return false;
		}
		PlatformAPI.OpenWeb(mailLink);
		return true;
	}

	public bool TryGetQuesData(ulong id, out QuestionnaireData data)
	{
		data = null;
		if (_dicQuesMail == null)
		{
			return false;
		}
		if (!_dicQuesMail.ContainsKey(id))
		{
			return false;
		}
		MailData mailData = _dicQuesMail.get_Item(id);
		data = new QuestionnaireData(mailData, QuesMailHasRed(mailData.mailId));
		return true;
	}

	public void GetQuesDataList(ref List<QuestionnaireData> quesDataList)
	{
		quesDataList.Clear();
		if (_dicQuesMail == null || _dicQuesMail.Count <= 0)
		{
			return;
		}
		List<MailData> list = (from mailData2 in _dicQuesMail.Values
			where mailData2.category != -1
			orderby mailData2.creatTime
			select mailData2).ToList();
		for (int num = 0; num < list.Count; num++)
		{
			MailData mailData = list.get_Item(num);
			if (mailData.category != -1)
			{
				quesDataList.Add(new QuestionnaireData(mailData, QuesMailHasRed(mailData.mailId)));
			}
		}
	}

	private void SetQuesDataIdList(RepeatedField<ulong> quesMailIds)
	{
		if (quesMailIds.Count <= 0)
		{
			return;
		}
		bool flag = false;
		for (int i = 0; i < quesMailIds.Count; i++)
		{
			if (!_dicQuesMail.ContainsKey(quesMailIds.get_Item(i)))
			{
				flag = true;
				_dicQuesMail.set_Item(quesMailIds.get_Item(i), new MailData(quesMailIds.get_Item(i)));
			}
		}
		bool flag2 = false;
		foreach (KeyValuePair<ulong, MailData> item in _dicQuesMail.ToList())
		{
			if (!quesMailIds.Contains(item.Key))
			{
				flag2 = true;
				_dicQuesMail.Remove(item.Key);
			}
		}
		if (flag2)
		{
			Signals.Get<OnQuestionnaireChanged>().Dispatch();
		}
		if (flag)
		{
			isQuesRecieved++;
			Req_Pull_Mail(1);
		}
	}

	private void SetQuesDataList(SC_Pull_Mail_Request msg)
	{
		isQuesRecieved--;
		if (msg.ErrorCode != 0)
		{
			return;
		}
		for (int i = 0; i < msg.Data.Count; i++)
		{
			MailDetail mailDetail = msg.Data.get_Item(i);
			if (_dicQuesMail.ContainsKey(mailDetail.MailId))
			{
				MailData value = new MailData(mailDetail, i);
				_dicQuesMail.set_Item(mailDetail.MailId, value);
			}
		}
		Signals.Get<OnQuestionnaireChanged>().Dispatch();
	}

	public bool QuesMailHasRed(ulong mailId)
	{
		return false;
	}
}
