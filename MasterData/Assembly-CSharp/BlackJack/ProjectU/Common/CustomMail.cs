using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CustomMail : Mail
{
	[CompilerGenerated]
	private uint _0024JJA;

	[CompilerGenerated]
	private uint _0024kJA;

	[CompilerGenerated]
	private bool _0024KJA;

	[CompilerGenerated]
	private string _0024lJA;

	[CompilerGenerated]
	private string _0024LJA;

	[CompilerGenerated]
	private GameFunctionType _0024mJA;

	public List<ItemInfo> Attachments = new List<ItemInfo>();

	public uint ExpiredTime
	{
		[CompilerGenerated]
		get
		{
			return _0024JJA;
		}
		[CompilerGenerated]
		set
		{
			_0024JJA = value;
		}
	}

	public uint ReadExpiredTime
	{
		[CompilerGenerated]
		get
		{
			return _0024kJA;
		}
		[CompilerGenerated]
		set
		{
			_0024kJA = value;
		}
	}

	public bool GotDeleted
	{
		[CompilerGenerated]
		get
		{
			return _0024KJA;
		}
		[CompilerGenerated]
		set
		{
			_0024KJA = value;
		}
	}

	public string Title
	{
		[CompilerGenerated]
		get
		{
			return _0024lJA;
		}
		[CompilerGenerated]
		set
		{
			_0024lJA = value;
		}
	}

	public string Content
	{
		[CompilerGenerated]
		get
		{
			return _0024LJA;
		}
		[CompilerGenerated]
		set
		{
			_0024LJA = value;
		}
	}

	public GameFunctionType JumpFuncType
	{
		[CompilerGenerated]
		get
		{
			return _0024mJA;
		}
		[CompilerGenerated]
		set
		{
			_0024mJA = value;
		}
	}

	public CustomMail()
	{
		MailType = MailType.MailType_Custom;
		SendTime = DateTime.Now;
		JumpFuncType = GameFunctionType.GameFunctionType_None;
	}

	protected CustomMail(CustomMail _1)
	{
		MailType = _1.MailType;
		InstanceId = _1.InstanceId;
		Status = _1.Status;
		Title = _1.Title;
		Content = _1.Content;
		Attachments.AddRange(_1.Attachments);
		SendTime = _1.SendTime;
		ReadTime = _1.ReadTime;
		ExpiredTime = _1.ExpiredTime;
		ReadExpiredTime = _1.ReadExpiredTime;
		GotDeleted = _1.GotDeleted;
		TargetTypeId = _1.TargetTypeId;
		JumpFuncType = _1.JumpFuncType;
	}

	public CustomMail(TemplateMail _1, ItemInfo _1)
	{
		MailType = MailType.MailType_Custom;
		InstanceId = _1.InstanceId;
		Status = _1.Status;
		Title = _1._0024pdd();
		Content = _1._0024Qdd();
		SendTime = _1.SendTime;
		ReadTime = _1.ReadTime;
		ExpiredTime = _1.Config.ExpiredTime;
		ReadExpiredTime = _1.Config.ReadExpiredTime;
		GotDeleted = _1.Config.GotDeleted;
		TargetTypeId = _1.TargetTypeId;
		JumpFuncType = _1.Config.JumpFuncType;
		if (_1._0024Odd())
		{
			Attachments.AddRange(_1._0024qdd());
		}
		if (_1 != null)
		{
			Attachments.Add(_1);
		}
	}

	public CustomMail(TemplateMail _1, List<ItemInfo> _1)
	{
		MailType = MailType.MailType_Custom;
		InstanceId = _1.InstanceId;
		Status = _1.Status;
		Title = _1._0024pdd();
		Content = _1._0024Qdd();
		SendTime = _1.SendTime;
		ReadTime = _1.ReadTime;
		ExpiredTime = _1.Config.ExpiredTime;
		ReadExpiredTime = _1.Config.ReadExpiredTime;
		GotDeleted = _1.Config.GotDeleted;
		TargetTypeId = _1.TargetTypeId;
		JumpFuncType = _1.Config.JumpFuncType;
		if (_1._0024Odd())
		{
			Attachments.AddRange(_1._0024qdd());
		}
		if (_1 != null)
		{
			Attachments.AddRange(_1);
		}
	}

	public override bool _0024Odd()
	{
		if (Attachments != null)
		{
			return Attachments.Count > 0;
		}
		return false;
	}

	public override List<ItemInfo> _0024qdd()
	{
		if (Attachments.Count > 0)
		{
			return Attachments;
		}
		return null;
	}

	public override string _0024Qdd()
	{
		return Content;
	}

	public override bool _0024rdd()
	{
		return GotDeleted;
	}

	public override int _0024Rdd()
	{
		return 0;
	}

	public override GameFunctionType _0024sdd()
	{
		return JumpFuncType;
	}

	public override Mail _0024Sdd()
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
		customMail._0024mjb(_0024Mjb());
		return customMail;
	}

	public override string _0024pdd()
	{
		return Title;
	}

	public override TimeSpan _0024Pdd(DateTime _1)
	{
		return _0024ljb(_1, ExpiredTime, ReadExpiredTime, GotDeleted);
	}
}
