using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class CustomMail : Mail
{
	[CompilerGenerated]
	private uint _0024MJA;

	[CompilerGenerated]
	private uint _0024nJA;

	[CompilerGenerated]
	private bool _0024NJA;

	[CompilerGenerated]
	private string _0024oJA;

	[CompilerGenerated]
	private string _0024OJA;

	[CompilerGenerated]
	private GameFunctionType _0024pJA;

	public List<ItemInfo> Attachments = new List<ItemInfo>();

	public uint ExpiredTime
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

	public uint ReadExpiredTime
	{
		[CompilerGenerated]
		get
		{
			return _0024nJA;
		}
		[CompilerGenerated]
		set
		{
			_0024nJA = value;
		}
	}

	public bool GotDeleted
	{
		[CompilerGenerated]
		get
		{
			return _0024NJA;
		}
		[CompilerGenerated]
		set
		{
			_0024NJA = value;
		}
	}

	public string Title
	{
		[CompilerGenerated]
		get
		{
			return _0024oJA;
		}
		[CompilerGenerated]
		set
		{
			_0024oJA = value;
		}
	}

	public string Content
	{
		[CompilerGenerated]
		get
		{
			return _0024OJA;
		}
		[CompilerGenerated]
		set
		{
			_0024OJA = value;
		}
	}

	public GameFunctionType JumpFuncType
	{
		[CompilerGenerated]
		get
		{
			return _0024pJA;
		}
		[CompilerGenerated]
		set
		{
			_0024pJA = value;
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
		Title = _1._0024rHd();
		Content = _1._0024SHd();
		SendTime = _1.SendTime;
		ReadTime = _1.ReadTime;
		ExpiredTime = _1.Config.ExpiredTime;
		ReadExpiredTime = _1.Config.ReadExpiredTime;
		GotDeleted = _1.Config.GotDeleted;
		TargetTypeId = _1.TargetTypeId;
		JumpFuncType = _1.Config.JumpFuncType;
		if (_1._0024QHd())
		{
			Attachments.AddRange(_1._0024sHd());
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
		Title = _1._0024rHd();
		Content = _1._0024SHd();
		SendTime = _1.SendTime;
		ReadTime = _1.ReadTime;
		ExpiredTime = _1.Config.ExpiredTime;
		ReadExpiredTime = _1.Config.ReadExpiredTime;
		GotDeleted = _1.Config.GotDeleted;
		TargetTypeId = _1.TargetTypeId;
		JumpFuncType = _1.Config.JumpFuncType;
		if (_1._0024QHd())
		{
			Attachments.AddRange(_1._0024sHd());
		}
		if (_1 != null)
		{
			Attachments.AddRange(_1);
		}
	}

	public override bool _0024QHd()
	{
		if (Attachments != null)
		{
			return Attachments.Count > 0;
		}
		return false;
	}

	public override List<ItemInfo> _0024sHd()
	{
		if (Attachments.Count > 0)
		{
			return Attachments;
		}
		return null;
	}

	public override string _0024SHd()
	{
		return Content;
	}

	public override bool _0024tHd()
	{
		return GotDeleted;
	}

	public override int _0024THd()
	{
		return 0;
	}

	public override GameFunctionType _0024uHd()
	{
		return JumpFuncType;
	}

	public override Mail _0024UHd()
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
		customMail._0024Ojb(_0024pjb());
		return customMail;
	}

	public override string _0024rHd()
	{
		return Title;
	}

	public override TimeSpan _0024RHd(DateTime _1)
	{
		return _0024Njb(_1, ExpiredTime, ReadExpiredTime, GotDeleted);
	}
}
