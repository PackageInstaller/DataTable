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
	private ConfigDataMailInfo _0024MJA;

	public ConfigDataMailInfo Config
	{
		[CompilerGenerated]
		get
		{
			return _0024MJA;
		}
		[CompilerGenerated]
		set
		{
			_0024MJA = value;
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

	public override string _0024pdd()
	{
		return Config.Title;
	}

	public override TimeSpan _0024Pdd(DateTime _1)
	{
		return _0024ljb(_1, Config.ExpiredTime, Config.ReadExpiredTime, Config.GotDeleted);
	}

	public override bool _0024Odd()
	{
		if (Config != null)
		{
			return Config.Attachments.Count > 0;
		}
		return false;
	}

	public override List<ItemInfo> _0024qdd()
	{
		if (Config != null && Config.Attachments.Count > 0)
		{
			return Config.Attachments;
		}
		return null;
	}

	public override string _0024Qdd()
	{
		if (ContentParams != null && ContentParams.Count > 0)
		{
			return CombineStringTools.ReplaceHasParamContent(Config.Content, ContentParams);
		}
		return Config.Content;
	}

	public override bool _0024rdd()
	{
		return Config.GotDeleted;
	}

	public override int _0024Rdd()
	{
		return Config.ID;
	}

	public override GameFunctionType _0024sdd()
	{
		return Config.JumpFuncType;
	}

	public override Mail _0024Sdd()
	{
		TemplateMail templateMail = new TemplateMail(Config.ID, ContentParams);
		templateMail.MailType = MailType;
		templateMail.InstanceId = InstanceId;
		templateMail.Status = Status;
		templateMail.SendTime = SendTime;
		templateMail.ReadTime = ReadTime;
		templateMail.TargetTypeId = TargetTypeId;
		templateMail._0024mjb(_0024Mjb());
		return templateMail;
	}
}
