using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using CSnap.Client;
using CSnap.Setting;
using Google.Protobuf.Collections;
using ProtoObject;
using cfg.common;

namespace Model;

public class MailData
{
	public ulong mailId;

	public int category;

	public long creatTime;

	public long expiredTime;

	public List<RewardData> rewardList = new List<RewardData>();

	public bool isCollect;

	public bool isRead;

	public E_Mail_Attach_Stat attachStatus;

	public Mail mailConfig;

	public MapField<string, string> multilingualTitle;

	public MapField<string, string> multilingualContent;

	public MapField<string, string> multilingualSign;

	private string title;

	private string senderName;

	private string content;

	private string[] titleArgs;

	private string[] contentArgs;

	public int carouselId;

	public int order;

	private MailContentParam contentParam;

	public MailData(ulong mailId)
	{
		this.mailId = mailId;
		category = -1;
		creatTime = -1L;
	}

	public MailData(MailDetail proto, int order)
	{
		mailId = proto.MailId;
		category = proto.Category;
		creatTime = proto.Info.Created;
		expiredTime = proto.ExpiredTm;
		this.order = order;
		isCollect = proto.IsCollect;
		isRead = proto.IsRead;
		attachStatus = (E_Mail_Attach_Stat)proto.AttachStatus;
		bool isGet = attachStatus == E_Mail_Attach_Stat.Completed;
		rewardList.Clear();
		rewardList.AddRange(ItemUtils.SCItemMap2RewardDataList(proto.Att.Data, isGet));
		rewardList.AddRange(ItemUtils.SCItemMap2RewardDataList(proto.Att.Extra, isGet));
		uint code = proto.Info.Code;
		if (code != 0)
		{
			mailConfig = PbConfigManager.GetTables().TbMail.Get((int)code);
			if (mailConfig == null)
			{
				return;
			}
			titleArgs = new List<string>(proto.Info.TitleParams).ToArray();
			contentArgs = new List<string>(proto.Info.ContentParams).ToArray();
		}
		title = proto.Info.Title;
		content = proto.Info.Content;
		contentParam = proto.ContentParam;
		senderName = proto.Info.SenderName;
		carouselId = proto.Info.CarouselId;
		multilingualTitle = proto.Info.MultilingualTitle;
		multilingualContent = proto.Info.MultilingualContent;
		multilingualSign = proto.Info.MultilingualSign;
	}

	public string GetSenderName()
	{
		if (mailConfig != null)
		{
			LocalizationManager.Instance.TryGetLanguage((ulong)mailConfig.Sender, out var value);
			senderName = value;
		}
		else if (multilingualSign.ContainsKey(RuntimeSetting<LocalizationSetting>.inst.languageSelectType))
		{
			senderName = multilingualSign.get_Item(RuntimeSetting<LocalizationSetting>.inst.languageSelectType);
		}
		return senderName;
	}

	public string GetMailTitle()
	{
		if (mailConfig != null)
		{
			LocalizationManager.Instance.TryGetLanguage((ulong)mailConfig.Title, out var value);
			switch (contentParam.ContentParamType)
			{
			case 2:
			{
				ModelActivity model = ModelFacade4Lobby.GetModel<ModelActivity>();
				if (model != null)
				{
					ActivityTable actTableInfo = model.GetActTableInfo(contentParam.CfgId);
					if (actTableInfo != null)
					{
						LocalizationManager.Instance.TryGetLanguage((ulong)actTableInfo.TitleId, out var value3);
						title = string.Format(value, value3);
					}
				}
				break;
			}
			case 3:
			{
				LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(contentParam.CfgId);
				if (lotteryTable != null)
				{
					LocalizationManager.Instance.TryGetLanguage((ulong)lotteryTable.Tittle, out var value2);
					title = string.Format(value, value2);
				}
				break;
			}
			default:
			{
				string format = value;
				object[] args = titleArgs;
				title = string.Format(format, args);
				break;
			}
			}
		}
		else if (multilingualTitle.ContainsKey(RuntimeSetting<LocalizationSetting>.inst.languageSelectType))
		{
			title = multilingualTitle.get_Item(RuntimeSetting<LocalizationSetting>.inst.languageSelectType);
		}
		return title;
	}

	public string GetMailContent(bool stripOuterLink = true)
	{
		if (mailConfig != null)
		{
			LocalizationManager.Instance.TryGetLanguage((ulong)mailConfig.Content, out var value);
			try
			{
				if (contentArgs.Length != 0)
				{
					string format = value;
					object[] args = contentArgs;
					content = string.Format(format, args);
				}
				else
				{
					content = value;
				}
				switch (contentParam.ContentParamType)
				{
				case 1:
				{
					string text = "";
					if (mailConfig.ExtraContent == 0)
					{
						break;
					}
					LocalizationManager.Instance.TryGetLanguage((ulong)mailConfig.ExtraContent, out var value3);
					if (string.IsNullOrEmpty(value3))
					{
						break;
					}
					ModelItem model = ModelFacade4All.GetModel<ModelItem>();
					for (int i = 0; i < contentParam.ItemList.Count; i++)
					{
						MailContentItemExpiredParam mailContentItemExpiredParam = contentParam.ItemList.get_Item(i);
						string itemNameAndCount = model.GetItemNameAndCount(mailContentItemExpiredParam.ItemId, mailContentItemExpiredParam.ItemCount);
						string text2 = "";
						foreach (KeyValuePair<int, int> transItem in mailContentItemExpiredParam.TransItems)
						{
							text2 = text2 + " " + model.GetItemNameAndCount(transItem.Key, transItem.Value);
						}
						string text3 = string.Format(value3, itemNameAndCount, text2);
						text += text3;
						content += text;
					}
					break;
				}
				case 2:
				{
					ModelActivity model2 = ModelFacade4Lobby.GetModel<ModelActivity>();
					if (model2 != null)
					{
						ActivityTable actTableInfo = model2.GetActTableInfo(contentParam.CfgId);
						if (actTableInfo != null)
						{
							LocalizationManager.Instance.TryGetLanguage((ulong)actTableInfo.TitleId, out var value4);
							content = string.Format(content, value4);
						}
					}
					break;
				}
				case 3:
				{
					LotteryTable lotteryTable = PbConfigManager.GetTables().TbLotteryTable.Get(contentParam.CfgId);
					if (lotteryTable != null)
					{
						LocalizationManager.Instance.TryGetLanguage((ulong)lotteryTable.Tittle, out var value2);
						content = string.Format(content, value2);
					}
					break;
				}
				}
			}
			catch (FormatException)
			{
				content = "";
			}
		}
		else if (multilingualContent.ContainsKey(RuntimeSetting<LocalizationSetting>.inst.languageSelectType))
		{
			content = multilingualContent.get_Item(RuntimeSetting<LocalizationSetting>.inst.languageSelectType);
		}
		if (stripOuterLink)
		{
			content = Regex.Replace(content, "<outlink=\\d+>", "");
		}
		return content;
	}

	public string GetMailLink()
	{
		string text = "";
		text = GetMailContent(stripOuterLink: false);
		(string, E_Mail_LinkType) tuple = ExtractLinks(text);
		var (text2, _) = tuple;
		if (string.IsNullOrEmpty(text2))
		{
			return null;
		}
		if (tuple.Item2 == E_Mail_LinkType.Questionaire)
		{
			text2 = $"{text2}{ModelFacade4All.GetModel<ModelPlayer>().RoleId.ToString()}-{mailId}";
		}
		return text2;
	}

	private string GetMultiLingualKey()
	{
		return ModelFacade4All.GetModel<ModelLogin>().LocalIpCountryCode.ToLower() switch
		{
			"cn" => "zh_cn", 
			"ru" => "ru", 
			"en" => "en", 
			_ => "en", 
		};
	}

	private (string, E_Mail_LinkType) ExtractLinks(string text)
	{
		string pattern = "<link=\"(.*?)\">(.*?)</link>";
		MatchCollection matchCollection = Regex.Matches(text, pattern);
		MatchCollection matchCollection2 = Regex.Matches(text, "<outlink=(\\d+)>");
		int item = 0;
		foreach (Match item2 in matchCollection2)
		{
			item = int.Parse(item2.Groups.get_Item(1).Value);
		}
		IEnumerator enumerator = matchCollection.GetEnumerator();
		try
		{
			if (enumerator.MoveNext())
			{
				return (((Match)enumerator.Current).Groups.get_Item(1).Value, (E_Mail_LinkType)item);
			}
		}
		finally
		{
			IDisposable disposable = enumerator as IDisposable;
			if (disposable != null)
			{
				disposable.Dispose();
			}
		}
		return ("", (E_Mail_LinkType)item);
	}

	public bool IsVIPMail()
	{
		if (mailConfig != null)
		{
			if (mailConfig.Id != 29)
			{
				return mailConfig.Id == 30;
			}
			return true;
		}
		return false;
	}

	public void NavigateTo()
	{
		if (IsVIPMail())
		{
			NavigateController.Instance.DoActivityNavigateByNavId(34);
		}
	}
}
