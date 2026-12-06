using Framework.Helper;
using GameLogic.GameModules.CombatModule;
using GameLogic.GameModules.MessageModule;

namespace GameLogic.Model;

public class CombatModel : IDataModel
{
	private uint[] _teammates = new uint[2];

	private uint _master;

	private int _masterTrait = -1;

	private int _bossTrait = -1;

	private DCombater _current;

	public DCombater Current => _current;

	public uint Master => _master;

	public uint[] TeamMates => _teammates;

	public int MasterTrait
	{
		get
		{
			return _masterTrait;
		}
		set
		{
			_masterTrait = value;
		}
	}

	public int BossTrait
	{
		get
		{
			return _bossTrait;
		}
		set
		{
			_bossTrait = value;
		}
	}

	public void Reset()
	{
	}

	public void Dispose()
	{
		_current = null;
		ClearManualList();
	}

	public void RefreshManualList()
	{
		DCombatTeam manualCombatTeam = Singleton<DCombatManager>.Get().GetManualCombatTeam();
		if (manualCombatTeam == null)
		{
			return;
		}
		for (int i = 0; i < _teammates.Length; i++)
		{
			_teammates[i] = 0u;
		}
		for (int j = 0; j < manualCombatTeam.BindTeam.Count; j++)
		{
			DCombater combaterInQueue = manualCombatTeam.GetCombaterInQueue(j);
			if (combaterInQueue == null)
			{
				continue;
			}
			uint remoteSerial = combaterInQueue.BindChar.RemoteSerial;
			if (combaterInQueue.InManual)
			{
				_master = remoteSerial;
				continue;
			}
			for (int k = 0; k < _teammates.Length; k++)
			{
				if (Singleton<DCombatManager>.Get().GetCombater(_teammates[k]) == null)
				{
					_teammates[k] = remoteSerial;
					break;
				}
			}
		}
	}

	public void SwitchManualList()
	{
		DCombater manualCombater = Singleton<DCombatManager>.Get().GetManualCombater();
		if (manualCombater == null)
		{
			return;
		}
		for (int i = 0; i < _teammates.Length; i++)
		{
			if (manualCombater.BindChar.RemoteSerial == _teammates[i])
			{
				uint master = _teammates[i];
				_teammates[i] = _master;
				_master = master;
				break;
			}
		}
	}

	public void RefreshEnemy(DCombater _enemy)
	{
		_current = _enemy;
	}

	public void ClearManualList()
	{
		for (int i = 0; i < _teammates.Length; i++)
		{
			_teammates[i] = 0u;
		}
	}
}
