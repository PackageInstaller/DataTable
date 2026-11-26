using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class PopperPartyWildBoarBossUnit : PoperPartyCircleMoveUnit
{
	private ParamReader m_ParamReader = new ParamReader();

	protected int m_StrikeEffectId;

	protected override void OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		base.OnWorldInstanceCreated(worldInstance);
		if (worldInstance is WorldEntity worldEntity)
		{
			m_Entity = worldEntity;
			m_GameStartTime = AzurWorld.popperPartyMgr.GetGameStartTime();
			m_entityHandle = worldEntity.BindHandle;
			string worldmapPositionAndRadius = GetWorldmapPositionAndRadius(worldEntity);
			string text = TDGameTable.QueryString(ConstType.POPPERPARTY_WILDBOARBOSS_PARAM, worldmapPositionAndRadius);
			m_ParamReader.SetStr(text);
			float x = m_ParamReader.ReadFloat();
			float y = m_ParamReader.ReadFloat();
			float z = m_ParamReader.ReadFloat();
			m_CircleCenter = new Vector3(x, y, z);
			m_CircleRadius = m_ParamReader.ReadFloat();
			OnUpdate(0f);
			PlayEffectOnUnit();
		}
	}

	protected void PlayEffectOnUnit()
	{
		string packName = "pre_500231_party_strike";
		MediaPackOption option = default;
		option.Reset();
		option.packName = packName;
		option.entity = m_entityHandle;
		option.duration = 999999f;
		option.posOffset = Vector3.zero + new Vector3(0f, 1f, 0f);
		option.bindType = EEffectBindType.Local;
		option.bindTarget = EEffectBindTarget.Self;
		m_StrikeEffectId = MediaPackUtility.MediaPackPlay(option);
	}

	protected override void OnDispose(VarList varlist = null)
	{
		if (m_StrikeEffectId > 0 && m_entityHandle != null && m_entityHandle.IsValid())
		{
			MediaPackUtility.MediaPackRemove(m_entityHandle, m_StrikeEffectId);
			m_StrikeEffectId = 0;
		}
		base.OnDispose(varlist);
	}
}
