using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using BlackJack.ConfigData;
using Newtonsoft.Json.Linq;

namespace BlackJack.ProjectU.Common;

public abstract class Mail
{
	[CompilerGenerated]
	private MailType _0024jJA;

	[CompilerGenerated]
	private ulong _0024JJA;

	[CompilerGenerated]
	private MailTargetType _0024kJA;

	[CompilerGenerated]
	private MailStatus _0024KJA;

	[CompilerGenerated]
	private DateTime _0024lJA;

	[CompilerGenerated]
	private DateTime _0024LJA;

	private JObject _0024mJA = new JObject();

	public MailType MailType
	{
		[CompilerGenerated]
		get
		{
			return _0024jJA;
		}
		[CompilerGenerated]
		set
		{
			_0024jJA = value;
		}
	}

	public ulong InstanceId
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

	public MailTargetType TargetTypeId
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

	public MailStatus Status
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

	public DateTime SendTime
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

	public DateTime ReadTime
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

	public abstract bool _0024QHd();

	public string _0024Kjb()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("instanceId:{0}", InstanceId);
		stringBuilder.AppendFormat("type:{0}", (int)MailType);
		stringBuilder.AppendFormat("templateId:{0}", _0024THd());
		return stringBuilder.ToString();
	}

	public bool _0024ljb()
	{
		return (Status & MailStatus.GotAttachments) != 0;
	}

	public void _0024Ljb()
	{
		Status |= MailStatus.GotAttachments;
	}

	public bool _0024mjb()
	{
		return (Status & MailStatus.MarkRead) != 0;
	}

	public void _0024Mjb()
	{
		Status |= MailStatus.MarkRead;
	}

	public bool _0024njb(DateTime _1)
	{
		return _0024RHd(_1).TotalSeconds <= 0.0;
	}

	public abstract string _0024rHd();

	public abstract TimeSpan _0024RHd(DateTime _1);

	protected TimeSpan _0024Njb(DateTime _1, uint _1, uint _1, bool _1)
	{
		DateTime dateTime = SendTime.AddSeconds(_1);
		if (_0024mjb())
		{
			dateTime = ReadTime.AddSeconds(_1);
		}
		if ((_0024ljb() & _1) && dateTime > _1)
		{
			dateTime = _1;
		}
		return dateTime - _1;
	}

	public MailExtParamWrapper _0024ojb()
	{
		return MailExtParamWrapper._0024jjb(_0024mJA);
	}

	public void _0024Ojb(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			_0024mJA = new JObject();
		}
		else
		{
			_0024mJA = JObject.Parse(_1);
		}
	}

	public string _0024pjb()
	{
		return _0024mJA.ToString();
	}

	public abstract List<ItemInfo> _0024sHd();

	public abstract string _0024SHd();

	public abstract bool _0024tHd();

	public abstract int _0024THd();

	public abstract GameFunctionType _0024uHd();

	public abstract Mail _0024UHd();
}
