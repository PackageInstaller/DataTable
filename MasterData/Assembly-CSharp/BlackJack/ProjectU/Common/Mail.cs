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
	private MailType _0024bkA;

	[CompilerGenerated]
	private ulong _0024BkA;

	[CompilerGenerated]
	private MailTargetType _0024ckA;

	[CompilerGenerated]
	private MailStatus _0024CkA;

	[CompilerGenerated]
	private DateTime _0024dkA;

	[CompilerGenerated]
	private DateTime _0024DkA;

	private JObject _0024ekA = new JObject();

	public MailType MailType
	{
		[CompilerGenerated]
		get
		{
			return _0024bkA;
		}
		[CompilerGenerated]
		set
		{
			_0024bkA = value;
		}
	}

	public ulong InstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024BkA;
		}
		[CompilerGenerated]
		set
		{
			_0024BkA = value;
		}
	}

	public MailTargetType TargetTypeId
	{
		[CompilerGenerated]
		get
		{
			return _0024ckA;
		}
		[CompilerGenerated]
		set
		{
			_0024ckA = value;
		}
	}

	public MailStatus Status
	{
		[CompilerGenerated]
		get
		{
			return _0024CkA;
		}
		[CompilerGenerated]
		set
		{
			_0024CkA = value;
		}
	}

	public DateTime SendTime
	{
		[CompilerGenerated]
		get
		{
			return _0024dkA;
		}
		[CompilerGenerated]
		set
		{
			_0024dkA = value;
		}
	}

	public DateTime ReadTime
	{
		[CompilerGenerated]
		get
		{
			return _0024DkA;
		}
		[CompilerGenerated]
		set
		{
			_0024DkA = value;
		}
	}

	public abstract bool _0024SId();

	public string _0024QJb()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("instanceId:{0}", InstanceId);
		stringBuilder.AppendFormat("type:{0}", (int)MailType);
		stringBuilder.AppendFormat("templateId:{0}", _0024VId());
		return stringBuilder.ToString();
	}

	public bool _0024rJb()
	{
		return (Status & MailStatus.GotAttachments) != 0;
	}

	public void _0024RJb()
	{
		Status |= MailStatus.GotAttachments;
	}

	public bool _0024sJb()
	{
		return (Status & MailStatus.MarkRead) != 0;
	}

	public void _0024SJb()
	{
		Status |= MailStatus.MarkRead;
	}

	public bool _0024tJb(DateTime p1)
	{
		return _0024TId(p1).TotalSeconds <= 0.0;
	}

	public abstract string _0024tId();

	public abstract TimeSpan _0024TId(DateTime p1);

	protected TimeSpan _0024TJb(DateTime p1, uint p2, uint p3, bool p4)
	{
		DateTime dateTime = SendTime.AddSeconds(p2);
		if (_0024sJb())
		{
			dateTime = ReadTime.AddSeconds(p3);
		}
		if ((_0024rJb() & p4) && dateTime > p1)
		{
			dateTime = p1;
		}
		return dateTime - p1;
	}

	public MailExtParamWrapper _0024uJb()
	{
		return MailExtParamWrapper._0024pJb(_0024ekA);
	}

	public void _0024UJb(string p1)
	{
		if (string.IsNullOrEmpty(p1))
		{
			_0024ekA = new JObject();
		}
		else
		{
			_0024ekA = JObject.Parse(p1);
		}
	}

	public string _0024vJb()
	{
		return _0024ekA.ToString();
	}

	public abstract List<ItemInfo> _0024uId();

	public abstract string _0024UId();

	public abstract bool _0024vId();

	public abstract int _0024VId();

	public abstract GameFunctionType _0024wId();

	public abstract Mail _0024WId();
}
