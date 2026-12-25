using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;
using BlackJack.UtilityTools;

namespace BlackJack.ProjectU.Common;

public class TemplateMail : Mail
{
	public List<string> ContentParams = new List<string>();

	[CompilerGenerated]
	private ConfigDataMailInfo _0024HkA;

	public ConfigDataMailInfo Config
	{
		[CompilerGenerated]
		get
		{
			return _0024HkA;
		}
		[CompilerGenerated]
		set
		{
			_0024HkA = value;
		}
	}

	public TemplateMail(int p1, List<string> p2 = null)
	{
		Config = ConfigDataLoader.Instance.GetConfigDataMailInfo(p1);
		if (Config == null)
		{
			throw new NullReferenceException("邮件模板配置表不存在 id:" + p1);
		}
		MailType = Config.MailType;
		InstanceId = 0uL;
		Status = MailStatus.Unread;
		SendTime = DateTime.Now;
		MailType = Config.MailType;
		ReadTime = DateTime.MinValue;
		TargetTypeId = MailTargetType.AllPlayer;
		if (p2 != null)
		{
			ContentParams.AddRange(p2);
		}
	}

	public override string _0024tId()
	{
		return Config.Title;
	}

	public override TimeSpan _0024TId(DateTime p1)
	{
		return _0024TJb(p1, Config.ExpiredTime, Config.ReadExpiredTime, Config.GotDeleted);
	}

	public override bool _0024SId()
	{
		if (Config != null)
		{
			return Config.Attachments.Count > 0;
		}
		return false;
	}

	public override List<ItemInfo> _0024uId()
	{
		if (Config != null && Config.Attachments.Count > 0)
		{
			return Config.Attachments;
		}
		return null;
	}

	public override string _0024UId()
	{
		if (ContentParams != null && ContentParams.Count > 0)
		{
			return CombineStringTools.ReplaceHasParamContent(Config.Content, ContentParams);
		}
		return Config.Content;
	}

	public override bool _0024vId()
	{
		return Config.GotDeleted;
	}

	public override int _0024VId()
	{
		return Config.ID;
	}

	public override GameFunctionType _0024wId()
	{
		return Config.JumpFuncType;
	}

	public override Mail _0024WId()
	{
		TemplateMail templateMail = new TemplateMail(Config.ID, ContentParams);
		templateMail.MailType = MailType;
		templateMail.InstanceId = InstanceId;
		templateMail.Status = Status;
		templateMail.SendTime = SendTime;
		templateMail.ReadTime = ReadTime;
		templateMail.TargetTypeId = TargetTypeId;
		templateMail._0024UJb(_0024vJb());
		return templateMail;
	}
}
