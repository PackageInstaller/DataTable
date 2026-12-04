using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;
using NetProtocol.Enum;

namespace NetProtocol.POD;

public class QuestPOD : IPOD
{
	public static readonly Func<QuestPOD> FACTORY = () => new QuestPOD();

	public static Func<QuestPOD> DynamicFactory = FACTORY;

	public long id;

	public int cid;

	public int progress;

	public long createTime;

	public QuestStatus status;

	public int parentCid;

	private Dictionary<int, int> m_childStatusMap;

	public int rewardPhase;

	public Dictionary<int, int> childStatusMap
	{
		get
		{
			if (m_childStatusMap == null)
			{
				m_childStatusMap = new Dictionary<int, int>();
			}
			return m_childStatusMap;
		}
		private set
		{
			m_childStatusMap = value;
		}
	}

	public Dictionary<int, int> unsafe_childStatusMap
	{
		get
		{
			return m_childStatusMap;
		}
		set
		{
			m_childStatusMap = value;
		}
	}

	public QuestPOD()
	{
	}

	public QuestPOD(long id, int cid, int progress, long createTime, QuestStatus status, int parentCid, Dictionary<int, int> childStatusMap, int rewardPhase)
	{
		this.id = id;
		this.cid = cid;
		this.progress = progress;
		this.createTime = createTime;
		this.status = status;
		this.parentCid = parentCid;
		m_childStatusMap = childStatusMap;
		this.rewardPhase = rewardPhase;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_long(id);
		_out.Write_int(cid);
		_out.Write_int(progress);
		_out.Write_long(createTime);
		_out.Write_byte((sbyte)status);
		_out.Write_int(parentCid);
		_out.Write_map_int_int(m_childStatusMap);
		_out.Write_int(rewardPhase);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		id = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		cid = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		progress = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		createTime = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		status = (QuestStatus)_in.Read_byte();
		if (!_in.HasRemaining())
		{
			return;
		}
		parentCid = _in.Read_int();
		if (_in.HasRemaining())
		{
			m_childStatusMap = _in.Read_map_int_int();
			if (_in.HasRemaining())
			{
				rewardPhase = _in.Read_int();
			}
		}
	}

	public QuestPOD Clone()
	{
		QuestPOD questPOD = DynamicFactory();
		questPOD.id = id;
		questPOD.cid = cid;
		questPOD.progress = progress;
		questPOD.createTime = createTime;
		questPOD.status = status;
		questPOD.parentCid = parentCid;
		if (m_childStatusMap != null)
		{
			questPOD.m_childStatusMap = new Dictionary<int, int>(m_childStatusMap);
		}
		questPOD.rewardPhase = rewardPhase;
		return questPOD;
	}

	public void Clear()
	{
		id = 0L;
		cid = 0;
		progress = 0;
		createTime = 0L;
		status = QuestStatus.Accepted;
		parentCid = 0;
		m_childStatusMap = null;
		rewardPhase = 0;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("QuestPOD [");
		stringBuilder.Append("id=");
		stringBuilder.Append(id);
		stringBuilder.Append(", cid=");
		stringBuilder.Append(cid);
		stringBuilder.Append(", progress=");
		stringBuilder.Append(progress);
		stringBuilder.Append(", createTime=");
		stringBuilder.Append(createTime);
		stringBuilder.Append(", status=");
		stringBuilder.Append(status);
		stringBuilder.Append(", parentCid=");
		stringBuilder.Append(parentCid);
		stringBuilder.Append(", childStatusMap=");
		stringBuilder.Append(DictionaryExtensions.ToString(m_childStatusMap));
		stringBuilder.Append(", rewardPhase=");
		stringBuilder.Append(rewardPhase);
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
