using System.Collections.Generic;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld.KiboDuelSimulator;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld;

public class KiBoData : AliveData
{
	private string m_kiBoName;

	public TDPet config { get; private set; }

	public EntityHandle master { get; set; }

	public int specialParam { get; private set; }

	public bool flashParam { get; private set; }

	public string KiBoName
	{
		get
		{
			return m_kiBoName;
		}
		set
		{
			m_kiBoName = value;
		}
	}

	public Vector3 KiboBornPosition { get; set; }

	public Quaternion KiboBornRotation { get; set; }

	public int skinId { get; private set; }

	public int StarColorId { get; private set; }

	public void SetConfig(TDPet config)
	{
		this.config = config;
		if (config.element != null)
		{
			for (int i = 0; i < config.element.Count; i++)
			{
				elementProperty.SetElementType(config.element.get_Item(i));
			}
		}
	}

	public override void Init(int entityId)
	{
		SetIsLocalLogic(Macro.IsKiboDuelSimulator);
		base.Init(entityId);
	}

	public override void OnReset()
	{
		base.OnReset();
		specialParam = 0;
		flashParam = false;
		skinId = 0;
		StarColorId = 0;
		config = default;
		master = null;
		m_kiBoName = null;
		KiboBornPosition = Vector3.zero;
		KiboBornRotation = Quaternion.identity;
	}

	public void SetSpecialParam(int _specialParam)
	{
		specialParam = _specialParam;
	}

	public void SetFlashParam(bool flashParam)
	{
		this.flashParam = flashParam;
	}

	public void SetSkinId(int wearSkinId)
	{
		skinId = wearSkinId;
	}

	public void SetStarColorId(int starColorId)
	{
		StarColorId = starColorId;
	}

	public string GetModelPath()
	{
		return unitConfig.GetModelPath(specialParam, skinId);
	}

	public string GetControllerPath(AnimatorControllerType controllerType)
	{
		return unitConfig.GetControllerPath((int)controllerType, skinId);
	}

	public override Vector3 GetModelScale()
	{
		if ((KiboDuelAPI.IsInKiBoArena() || KiboDuelSimulatorManager.instance.kiboDuelTeam.isRing) && unitConfig != null)
		{
			List<float> kiboduelPetModelScale = unitConfig.kiboduelPetModelScale;
			if (kiboduelPetModelScale != null && kiboduelPetModelScale.Count >= 3)
			{
				return new Vector3(kiboduelPetModelScale.get_Item(0), kiboduelPetModelScale.get_Item(1), kiboduelPetModelScale.get_Item(2));
			}
		}
		return base.GetModelScale();
	}
}
