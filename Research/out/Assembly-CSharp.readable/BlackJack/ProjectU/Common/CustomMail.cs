using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CustomMail : Mail
{
	[CompilerGenerated]
	private uint _0024EkA;

	[CompilerGenerated]
	private uint _0024fkA;

	[CompilerGenerated]
	private bool _0024FkA;

	[CompilerGenerated]
	private string _0024gkA;

	[CompilerGenerated]
	private string _0024GkA;

	[CompilerGenerated]
	private GameFunctionType _0024hkA;

	public List<ItemInfo> Attachments = new List<ItemInfo>();

	public uint ExpiredTime
	{
		[CompilerGenerated]
		get
		{
			return _0024EkA;
		}
		[CompilerGenerated]
		set
		{
			_0024EkA = value;
		}
	}

	public uint ReadExpiredTime
	{
		[CompilerGenerated]
		get
		{
			return _0024fkA;
		}
		[CompilerGenerated]
		set
		{
			_0024fkA = value;
		}
	}

	public bool GotDeleted
	{
		[CompilerGenerated]
		get
		{
			return _0024FkA;
		}
		[CompilerGenerated]
		set
		{
			_0024FkA = value;
		}
	}

	public string Title
	{
		[CompilerGenerated]
		get
		{
			return _0024gkA;
		}
		[CompilerGenerated]
		set
		{
			_0024gkA = value;
		}
	}

	public string Content
	{
		[CompilerGenerated]
		get
		{
			return _0024GkA;
		}
		[CompilerGenerated]
		set
		{
			_0024GkA = value;
		}
	}

	public GameFunctionType JumpFuncType
	{
		[CompilerGenerated]
		get
		{
			return _0024hkA;
		}
		[CompilerGenerated]
		set
		{
			_0024hkA = value;
		}
	}

	public CustomMail()
	{
		MailType = MailType.MailType_Custom;
		SendTime = DateTime.Now;
		JumpFuncType = GameFunctionType.GameFunctionType_None;
	}

	protected CustomMail(CustomMail p1)
	{
		MailType = p1.MailType;
		InstanceId = p1.InstanceId;
		Status = p1.Status;
		Title = p1.Title;
		Content = p1.Content;
		Attachments.AddRange(p1.Attachments);
		SendTime = p1.SendTime;
		ReadTime = p1.ReadTime;
		ExpiredTime = p1.ExpiredTime;
		ReadExpiredTime = p1.ReadExpiredTime;
		GotDeleted = p1.GotDeleted;
		TargetTypeId = p1.TargetTypeId;
		JumpFuncType = p1.JumpFuncType;
	}

	public CustomMail(TemplateMail p1, ItemInfo p2)
	{
		MailType = MailType.MailType_Custom;
		InstanceId = p1.InstanceId;
		Status = p1.Status;
		Title = p1._0024tId();
		Content = p1._0024UId();
		SendTime = p1.SendTime;
		ReadTime = p1.ReadTime;
		ExpiredTime = p1.Config.ExpiredTime;
		ReadExpiredTime = p1.Config.ReadExpiredTime;
		GotDeleted = p1.Config.GotDeleted;
		TargetTypeId = p1.TargetTypeId;
		JumpFuncType = p1.Config.JumpFuncType;
		if (p1._0024SId())
		{
			Attachments.AddRange(p1._0024uId());
		}
		if (p2 != null)
		{
			Attachments.Add(p2);
		}
	}

	public CustomMail(TemplateMail p1, List<ItemInfo> p2)
	{
		MailType = MailType.MailType_Custom;
		InstanceId = p1.InstanceId;
		Status = p1.Status;
		Title = p1._0024tId();
		Content = p1._0024UId();
		SendTime = p1.SendTime;
		ReadTime = p1.ReadTime;
		ExpiredTime = p1.Config.ExpiredTime;
		ReadExpiredTime = p1.Config.ReadExpiredTime;
		GotDeleted = p1.Config.GotDeleted;
		TargetTypeId = p1.TargetTypeId;
		JumpFuncType = p1.Config.JumpFuncType;
		if (p1._0024SId())
		{
			Attachments.AddRange(p1._0024uId());
		}
		if (p2 != null)
		{
			Attachments.AddRange(p2);
		}
	}

	public override bool _0024SId()
	{
		if (Attachments != null)
		{
			return Attachments.Count > 0;
		}
		return false;
	}

	public override List<ItemInfo> _0024uId()
	{
		if (Attachments.Count > 0)
		{
			return Attachments;
		}
		return null;
	}

	public override string _0024UId()
	{
		return Content;
	}

	public override bool _0024vId()
	{
		return GotDeleted;
	}

	public override int _0024VId()
	{
		return 0;
	}

	public override GameFunctionType _0024wId()
	{
		return JumpFuncType;
	}

	public override Mail _0024WId()
	{
		CustomMail customMail = new CustomMail();
		customMail.MailType = MailType;
		customMail.InstanceId = InstanceId;
		customMail.Status = Status;
		customMail.Title = Title;
		customMail.Content = Content;
		customMail.Attachments.AddRange(Attachments);
		customMail.SendTime = SendTime;
		customMail.ReadTime = ReadTime;
		customMail.ExpiredTime = ExpiredTime;
		customMail.ReadExpiredTime = ReadExpiredTime;
		customMail.GotDeleted = GotDeleted;
		customMail.TargetTypeId = TargetTypeId;
		customMail.JumpFuncType = JumpFuncType;
		customMail._0024UJb(_0024vJb());
		return customMail;
	}

	public override string _0024tId()
	{
		return Title;
	}

	public override TimeSpan _0024TId(DateTime p1)
	{
		return _0024TJb(p1, ExpiredTime, ReadExpiredTime, GotDeleted);
	}
}
