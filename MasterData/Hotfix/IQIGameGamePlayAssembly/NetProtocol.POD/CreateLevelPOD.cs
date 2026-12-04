using System;
using System.Collections.Generic;
using System.Text;
using IQIGame.Onigao.Framework;

namespace NetProtocol.POD;

public class CreateLevelPOD : IPOD
{
	public static readonly Func<CreateLevelPOD> FACTORY = () => new CreateLevelPOD();

	public static Func<CreateLevelPOD> DynamicFactory = FACTORY;

	public bool isLocal;

	public long id;

	public int randomSeed;

	public int cid;

	public long hostPlayerId;

	private List<long> m_allPlayers;

	public object saveData;

	public static Action<object, SOutputStream> Serial_saveData;

	public static Func<SInputStream, object> UnSerial_saveData;

	private List<int> m_droppedEntityMCid;

	public int regionCid;

	private List<long> m_preallocatedId;

	public List<long> allPlayers
	{
		get
		{
			if (m_allPlayers == null)
			{
				m_allPlayers = new List<long>();
			}
			return m_allPlayers;
		}
		private set
		{
			m_allPlayers = value;
		}
	}

	public List<long> unsafe_allPlayers
	{
		get
		{
			return m_allPlayers;
		}
		set
		{
			m_allPlayers = value;
		}
	}

	public List<int> droppedEntityMCid
	{
		get
		{
			if (m_droppedEntityMCid == null)
			{
				m_droppedEntityMCid = new List<int>();
			}
			return m_droppedEntityMCid;
		}
		private set
		{
			m_droppedEntityMCid = value;
		}
	}

	public List<int> unsafe_droppedEntityMCid
	{
		get
		{
			return m_droppedEntityMCid;
		}
		set
		{
			m_droppedEntityMCid = value;
		}
	}

	public List<long> preallocatedId
	{
		get
		{
			if (m_preallocatedId == null)
			{
				m_preallocatedId = new List<long>();
			}
			return m_preallocatedId;
		}
		private set
		{
			m_preallocatedId = value;
		}
	}

	public List<long> unsafe_preallocatedId
	{
		get
		{
			return m_preallocatedId;
		}
		set
		{
			m_preallocatedId = value;
		}
	}

	public CreateLevelPOD()
	{
	}

	public CreateLevelPOD(bool isLocal, long id, int randomSeed, int cid, long hostPlayerId, List<long> allPlayers, object saveData, List<int> droppedEntityMCid, int regionCid, List<long> preallocatedId)
	{
		this.isLocal = isLocal;
		this.id = id;
		this.randomSeed = randomSeed;
		this.cid = cid;
		this.hostPlayerId = hostPlayerId;
		m_allPlayers = allPlayers;
		this.saveData = saveData;
		m_droppedEntityMCid = droppedEntityMCid;
		this.regionCid = regionCid;
		m_preallocatedId = preallocatedId;
	}

	public void Serial(SOutputStream _out)
	{
		_out.Write_boolean(isLocal);
		_out.Write_long(id);
		_out.Write_int(randomSeed);
		_out.Write_int(cid);
		_out.Write_long(hostPlayerId);
		_out.Write_list_long(m_allPlayers);
		Serial_saveData(saveData, _out);
		_out.Write_list_int(m_droppedEntityMCid);
		_out.Write_int(regionCid);
		_out.Write_list_long(m_preallocatedId);
	}

	public void UnSerial(SInputStream _in)
	{
		if (!_in.HasRemaining())
		{
			return;
		}
		isLocal = _in.Read_boolean();
		if (!_in.HasRemaining())
		{
			return;
		}
		id = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		randomSeed = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		cid = _in.Read_int();
		if (!_in.HasRemaining())
		{
			return;
		}
		hostPlayerId = _in.Read_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		m_allPlayers = _in.Read_list_long();
		if (!_in.HasRemaining())
		{
			return;
		}
		saveData = UnSerial_saveData(_in);
		if (!_in.HasRemaining())
		{
			return;
		}
		m_droppedEntityMCid = _in.Read_list_int();
		if (_in.HasRemaining())
		{
			regionCid = _in.Read_int();
			if (_in.HasRemaining())
			{
				m_preallocatedId = _in.Read_list_long();
			}
		}
	}

	public CreateLevelPOD Clone()
	{
		CreateLevelPOD createLevelPOD = DynamicFactory();
		createLevelPOD.isLocal = isLocal;
		createLevelPOD.id = id;
		createLevelPOD.randomSeed = randomSeed;
		createLevelPOD.cid = cid;
		createLevelPOD.hostPlayerId = hostPlayerId;
		if (m_allPlayers != null)
		{
			createLevelPOD.m_allPlayers = new List<long>(m_allPlayers);
		}
		createLevelPOD.saveData = saveData;
		if (m_droppedEntityMCid != null)
		{
			createLevelPOD.m_droppedEntityMCid = new List<int>(m_droppedEntityMCid);
		}
		createLevelPOD.regionCid = regionCid;
		if (m_preallocatedId != null)
		{
			createLevelPOD.m_preallocatedId = new List<long>(m_preallocatedId);
		}
		return createLevelPOD;
	}

	public void Clear()
	{
		isLocal = false;
		id = 0L;
		randomSeed = 0;
		cid = 0;
		hostPlayerId = 0L;
		m_allPlayers = null;
		saveData = null;
		m_droppedEntityMCid = null;
		regionCid = 0;
		m_preallocatedId = null;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CreateLevelPOD [");
		stringBuilder.Append("isLocal=");
		stringBuilder.Append(isLocal);
		stringBuilder.Append(", id=");
		stringBuilder.Append(id);
		stringBuilder.Append(", randomSeed=");
		stringBuilder.Append(randomSeed);
		stringBuilder.Append(", cid=");
		stringBuilder.Append(cid);
		stringBuilder.Append(", hostPlayerId=");
		stringBuilder.Append(hostPlayerId);
		stringBuilder.Append(", allPlayers=");
		stringBuilder.Append(ListExtensions.ToString(m_allPlayers));
		stringBuilder.Append(", saveData=");
		stringBuilder.Append(saveData);
		stringBuilder.Append(", droppedEntityMCid=");
		stringBuilder.Append(ListExtensions.ToString(m_droppedEntityMCid));
		stringBuilder.Append(", regionCid=");
		stringBuilder.Append(regionCid);
		stringBuilder.Append(", preallocatedId=");
		stringBuilder.Append(ListExtensions.ToString(m_preallocatedId));
		stringBuilder.Append("]");
		return stringBuilder.ToString();
	}
}
