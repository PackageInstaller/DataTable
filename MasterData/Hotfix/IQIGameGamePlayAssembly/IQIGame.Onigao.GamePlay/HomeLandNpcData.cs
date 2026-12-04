using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Logic;
using NetProtocol.POD;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class HomeLandNpcData : IReusableClass, IPODFactory
{
	public int id;

	public int cid;

	public HomeLandNpcState state;

	public HomeLandInteractType workType;

	public Vector2Int position;

	public int floor;

	public int power;

	public int satiety;

	public int happiness;

	public uint MaxStore => 20u;

	public void OnReset()
	{
		id = 0;
		cid = 0;
		state = HomeLandNpcState.Normal;
		workType = HomeLandInteractType.None;
		position = Vector2Int.zero;
		floor = 0;
		power = 0;
		satiety = 0;
		happiness = 0;
	}

	public void CopyFrom(HomeLandNpcData source)
	{
		id = source.id;
		cid = source.cid;
		state = source.state;
		workType = source.workType;
		position = source.position;
		floor = source.floor;
		power = source.power;
		satiety = source.satiety;
		happiness = source.happiness;
	}

	public HomeLandNpcData CreateCopy(bool usePool)
	{
		HomeLandNpcData homeLandNpcData = (usePool ? ClassPool<HomeLandNpcData>.Get() : new HomeLandNpcData());
		homeLandNpcData.CopyFrom(this);
		return homeLandNpcData;
	}

	public IPOD GeneratePOD()
	{
		return new HomeNPCPOD
		{
			id = id,
			cid = cid,
			floor = floor,
			mood = power
		};
	}
}
