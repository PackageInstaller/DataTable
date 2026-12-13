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
	private MailType _0024gJA;

	[CompilerGenerated]
	private ulong _0024GJA;

	[CompilerGenerated]
	private MailTargetType _0024hJA;

	[CompilerGenerated]
	private MailStatus _0024HJA;

	[CompilerGenerated]
	private DateTime _0024iJA;

	[CompilerGenerated]
	private DateTime _0024IJA;

	private JObject _0024jJA = new JObject();

	public MailType MailType
	{
		[CompilerGenerated]
		get
		{
			return _0024gJA;
		}
		[CompilerGenerated]
		set
		{
			_0024gJA = value;
		}
	}

	public ulong InstanceId
	{
		[CompilerGenerated]
		get
		{
			return _0024GJA;
		}
		[CompilerGenerated]
		set
		{
			_0024GJA = value;
		}
	}

	public MailTargetType TargetTypeId
	{
		[CompilerGenerated]
		get
		{
			return _0024hJA;
		}
		[CompilerGenerated]
		set
		{
			_0024hJA = value;
		}
	}

	public MailStatus Status
	{
		[CompilerGenerated]
		get
		{
			return _0024HJA;
		}
		[CompilerGenerated]
		set
		{
			_0024HJA = value;
		}
	}

	public DateTime SendTime
	{
		[CompilerGenerated]
		get
		{
			return _0024iJA;
		}
		[CompilerGenerated]
		set
		{
			_0024iJA = value;
		}
	}

	public DateTime ReadTime
	{
		[CompilerGenerated]
		get
		{
			return _0024IJA;
		}
		[CompilerGenerated]
		set
		{
			_0024IJA = value;
		}
	}

	public abstract bool _0024Odd();

	public string _0024ijb()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("instanceId:{0}", InstanceId);
		stringBuilder.AppendFormat("type:{0}", (int)MailType);
		stringBuilder.AppendFormat("templateId:{0}", _0024Rdd());
		return stringBuilder.ToString();
	}

	public bool _0024Ijb()
	{
		return (Status & MailStatus.GotAttachments) != 0;
	}

	public void _0024jjb()
	{
		Status |= MailStatus.GotAttachments;
	}

	public bool _0024Jjb()
	{
		return (Status & MailStatus.MarkRead) != 0;
	}

	public void _0024kjb()
	{
		Status |= MailStatus.MarkRead;
	}

	public bool _0024Kjb(DateTime _1)
	{
		return _0024Pdd(_1).TotalSeconds <= 0.0;
	}

	public abstract string _0024pdd();

	public abstract TimeSpan _0024Pdd(DateTime _1);

	protected TimeSpan _0024ljb(DateTime _1, uint _1, uint _1, bool _1)
	{
		DateTime dateTime = SendTime.AddSeconds(_1);
		if (_0024Jjb())
		{
			dateTime = ReadTime.AddSeconds(_1);
		}
		if ((_0024Ijb() & _1) && dateTime > _1)
		{
			dateTime = _1;
		}
		return dateTime - _1;
	}

	public MailExtParamWrapper _0024Ljb()
	{
		return MailExtParamWrapper._0024Gjb(_0024jJA);
	}

	public void _0024mjb(string _1)
	{
		if (string.IsNullOrEmpty(_1))
		{
			_0024jJA = new JObject();
		}
		else
		{
			_0024jJA = JObject.Parse(_1);
		}
	}

	public string _0024Mjb()
	{
		return _0024jJA.ToString();
	}

	public abstract List<ItemInfo> _0024qdd();

	public abstract string _0024Qdd();

	public abstract bool _0024rdd();

	public abstract int _0024Rdd();

	public abstract GameFunctionType _0024sdd();

	public abstract Mail _0024Sdd();
}
