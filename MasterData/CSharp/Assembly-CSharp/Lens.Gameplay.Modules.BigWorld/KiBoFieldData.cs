using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoFieldData : AliveData, IGetFsmPath
{
	public EntityManager.CreateKiBoFieldData createKiBoFieldData;

	public EventListHandler<KiBoSummonRecoder> OnKiBoSummonHandler = new EventListHandler<KiBoSummonRecoder>();

	private List<KiBoSummonRecoder> _kiBoSummonRecoders = new List<KiBoSummonRecoder>();

	public EntityHandle bluePlayer;

	public EntityHandle redPlayer;

	public EntityHandle redBaseTower;

	public EntityHandle blueBaseTower;

	public KiBoPVEProperty kiBoPveProperty = new KiBoPVEProperty();

	private int kiboNpcEntityId;

	public int AOIVisibleRange { get; set; } = -1;

	public int AOIEnemyInvisibleDist { get; set; } = -1;

	public EBattleFieldState battleFieldState { get; private set; }

	public override void Init(int entityId)
	{
		battleFieldState = EBattleFieldState.None;
		base.Init(entityId);
		kiBoPveProperty.Initialize(this);
		EventAdapter<EBattleEvents>.instance.Listen(EBattleEvents.KiBoSummon, OnKiBoSummon);
	}

	public void SetKiBoNpcEntityId(int entityId)
	{
		kiboNpcEntityId = entityId;
	}

	public EntityManager.KiBoBattleMode GetKiBoBattleMode()
	{
		return createKiBoFieldData.mode;
	}

	private void OnKiBoSummon(EBattleEvents id, VarList args)
	{
		KiBoSummonRecoder kiBoSummonRecoder = new KiBoSummonRecoder
		{
			campType = (ECampType)args.GetInt(0),
			petId = args.GetInt(1),
			timeStamp = TimeManager.globalTime
		};
		_kiBoSummonRecoders.Add(kiBoSummonRecoder);
		OnKiBoSummonHandler.Invoke(kiBoSummonRecoder);
	}

	public bool GetKiBoSummonCount(ECampType campType, int count, int kiboConfigId, out float outTime)
	{
		outTime = 0f;
		int num = 0;
		for (int i = 0; i < _kiBoSummonRecoders.Count; i++)
		{
			if (campType == _kiBoSummonRecoders.get_Item(i).campType && (kiboConfigId == 0 || kiboConfigId == _kiBoSummonRecoders.get_Item(i).petId))
			{
				num++;
				if (num == count)
				{
					outTime = _kiBoSummonRecoders.get_Item(i).timeStamp;
					return true;
				}
			}
		}
		return false;
	}

	public void SetFieldState(EBattleFieldState state)
	{
		battleFieldState = state;
	}

	public EBattleFieldState GetFieldState()
	{
		return battleFieldState;
	}

	public override void OnReset()
	{
		kiBoPveProperty.OnReset();
		battleFieldState = EBattleFieldState.None;
		_kiBoSummonRecoders.Clear();
		EventAdapter<EBattleEvents>.instance.Cancel(EBattleEvents.KiBoSummon, OnKiBoSummon);
		AOIVisibleRange = -1;
		AOIEnemyInvisibleDist = -1;
		if (kiboNpcEntityId != 0)
		{
			EntityManager.RemoveEntityWithEntityId(kiboNpcEntityId);
			kiboNpcEntityId = 0;
		}
		createKiBoFieldData = default;
		OnKiBoSummonHandler?.Clear();
		bluePlayer = null;
		redPlayer = null;
		redBaseTower = null;
		blueBaseTower = null;
		base.OnReset();
	}

	public string GetFsmPath()
	{
		return createKiBoFieldData.path;
	}
}
