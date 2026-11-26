using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Table;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class PoperPartyLavaArmadilloUnit : PoperPartyCircleMoveUnit
{
	protected int m_FireSpineEffectId;

	protected int m_FireGroundEffectId;

	private ParamReader m_ParamReader = new ParamReader();

	protected override void OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		base.OnWorldInstanceCreated(worldInstance);
		if (worldInstance is WorldEntity worldEntity)
		{
			m_Entity = worldEntity;
			m_GameStartTime = AzurWorld.popperPartyMgr.GetGameStartTime();
			m_entityHandle = worldEntity.BindHandle;
			string worldmapPositionAndRadius = GetWorldmapPositionAndRadius(worldEntity);
			string text = TDGameTable.QueryString(ConstType.POPPERPARTY_LAVA_ARMADILLO_CIRCLE_PARAM, worldmapPositionAndRadius);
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
		string packName = "pre_popperparty_bomb_loop_02";
		MediaPackOption option = default;
		option.Reset();
		option.packName = packName;
		option.entity = m_entityHandle;
		option.duration = 999999f;
		option.posOffset = Vector3.zero + new Vector3(0f, 1f, 0f);
		option.bindType = EEffectBindType.Local;
		option.bindTarget = EEffectBindTarget.Self;
		m_FireSpineEffectId = MediaPackUtility.MediaPackPlay(option);
	}

	protected override void OnDispose(VarList varlist = null)
	{
		if ((m_FireSpineEffectId > 0 || m_FireGroundEffectId > 0) && m_entityHandle != null && m_entityHandle.IsValid())
		{
			MediaPackUtility.MediaPackRemove(m_entityHandle, m_FireSpineEffectId);
			MediaPackUtility.MediaPackRemove(m_entityHandle, m_FireGroundEffectId);
			m_FireSpineEffectId = 0;
			m_FireGroundEffectId = 0;
		}
		base.OnDispose(varlist);
	}
}
