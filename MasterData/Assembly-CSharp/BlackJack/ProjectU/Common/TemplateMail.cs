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
	private ConfigDataMailInfo _0024PJA;

	public ConfigDataMailInfo Config
	{
		[CompilerGenerated]
		get
		{
			return _0024PJA;
		}
		[CompilerGenerated]
		set
		{
			_0024PJA = value;
		}
	}

	public TemplateMail(int _1, List<string> _1 = null)
	{
		Config = ConfigDataLoader.Instance.GetConfigDataMailInfo(_1);
		if (Config == null)
		{
			throw new NullReferenceException("邮件模板配置表不存在 id:" + _1);
		}
		MailType = Config.MailType;
		InstanceId = 0uL;
		Status = MailStatus.Unread;
		SendTime = DateTime.Now;
		MailType = Config.MailType;
		ReadTime = DateTime.MinValue;
		TargetTypeId = MailTargetType.AllPlayer;
		if (_1 != null)
		{
			ContentParams.AddRange(_1);
		}
	}

	public override string _0024rHd()
	{
		return Config.Title;
	}

	public override TimeSpan _0024RHd(DateTime _1)
	{
		return _0024Njb(_1, Config.ExpiredTime, Config.ReadExpiredTime, Config.GotDeleted);
	}

	public override bool _0024QHd()
	{
		if (Config != null)
		{
			return Config.Attachments.Count > 0;
		}
		return false;
	}

	public override List<ItemInfo> _0024sHd()
	{
		if (Config != null && Config.Attachments.Count > 0)
		{
			return Config.Attachments;
		}
		return null;
	}

	public override string _0024SHd()
	{
		if (ContentParams != null && ContentParams.Count > 0)
		{
			return CombineStringTools.ReplaceHasParamContent(Config.Content, ContentParams);
		}
		return Config.Content;
	}

	public override bool _0024tHd()
	{
		return Config.GotDeleted;
	}

	public override int _0024THd()
	{
		return Config.ID;
	}

	public override GameFunctionType _0024uHd()
	{
		return Config.JumpFuncType;
	}

	public override Mail _0024UHd()
	{
		TemplateMail templateMail = new TemplateMail(Config.ID, ContentParams);
		templateMail.MailType = MailType;
		templateMail.InstanceId = InstanceId;
		templateMail.Status = Status;
		templateMail.SendTime = SendTime;
		templateMail.ReadTime = ReadTime;
		templateMail.TargetTypeId = TargetTypeId;
		templateMail._0024Ojb(_0024pjb());
		return templateMail;
	}
}
