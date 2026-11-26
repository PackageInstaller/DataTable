using System;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModelPetFashionModel : ModuleMallCommonModel
{
	public override void OnShow()
	{
		base.OnShow();
		if (m_isInit && m_isHide)
		{
			m_isHide = false;
			m_IsCameraLeft = true;
			UISceneManager.SetSceneVisible();
			m_initFlag = true;
			UIManager.OpenCutin(1, 10);
			m_IsOpenCutin = true;
			ChangeBg(m_bgId);
			ChangePetModel(m_skinCfg.id, 0, isFlash: false, needPlayFx: false);
			EnableTouch();
		}
	}

	public override void InitScene(TDPetSkin skinCfg, HeroClothingInfos inInfo, Action callback = null, int bgId = 1, int specialColor = 0, bool isFlash = false)
	{
		loader = AddComponent<LoadComponent>();
		m_skinCfg = skinCfg;
		info = inInfo;
		UISceneManager.SetSceneVisible();
		m_callback = callback;
		isFirstOpen = true;
		m_IsCameraLeft = true;
		ChangeBg(bgId);
		ChangePetModel(m_skinCfg.id, specialColor, isFlash, needPlayFx: false);
		EnableTouch();
		InitGamepad();
		EnableGamepad();
		m_isInit = true;
		m_IsOpenCutin = true;
	}

	public new void ChangePetModel(int skinId = 200181, int specialColor = 0, bool isFlash = false, bool needPlayFx = true)
	{
		if (skinId > 0)
		{
			isNeedPlayFx = needPlayFx;
			LoadCharacter(skinId, specialColor, isFlash).Forget();
		}
	}

	private async UniTask LoadCharacter(int skinId, int specialColor = 0, bool isFlash = false)
	{
		TDPetSkin data = TDBaseTable<TDPetSkinTable, TDPetSkin, int>.GetData(skinId);
		TDPet data2 = TDBaseTable<TDPetTable, TDPet, int>.GetData(data.kiboId);
		m_unitId = data2.unitId;
		if (!data.isNormal && data2.petskin > 0)
		{
			TDPet data3 = TDBaseTable<TDPetTable, TDPet, int>.GetData(data2.petskin, showErrorTips: false);
			if (data3.rowOffset != 0)
			{
				m_unitId = data3.unitId;
			}
		}
		AzurWorld.petMgr.LoadPetSkinObj(skinId, OnKiboModelLoaded, specialColor, isFlash);
	}

	private void OnKiboModelLoaded(uint instanceId, GameObject go)
	{
		if (!(go == null))
		{
			if (m_CharGo != null)
			{
				UnityEngine.Object.Destroy(m_CharGo);
			}
			m_CharGo = go;
			isModelChange = true;
			TrySetup();
		}
	}

	protected override void SetUpPet()
	{
		m_CharGo.transform.SetParent(modelRoot);
		Vector3 localPosition = Vector3.zero;
		if (m_skinCfg.unitPositionGet.Count > 2)
		{
			localPosition = new Vector3(m_skinCfg.unitPositionGet.get_Item(0), m_skinCfg.unitPositionGet.get_Item(1), m_skinCfg.unitPositionGet.get_Item(2));
		}
		m_CharGo.transform.localPosition = localPosition;
		Quaternion localRotation = Quaternion.identity;
		if (m_skinCfg.unitRotationGet.Count > 2)
		{
			localRotation = Quaternion.Euler(m_skinCfg.unitRotationGet.get_Item(0), m_skinCfg.unitRotationGet.get_Item(1), m_skinCfg.unitRotationGet.get_Item(2));
		}
		m_CharGo.transform.localRotation = localRotation;
		Vector3 localScale = Vector3.one;
		if (m_skinCfg.unitScale > 0)
		{
			localScale = Vector3.one * m_skinCfg.unitScale / 10000f;
		}
		m_CharGo.transform.localScale = localScale;
		if (isModelChange)
		{
			ModelControl component = m_CharGo.GetComponent<ModelControl>();
			if (component != null)
			{
				BiologyAvatar biologyAvatar = component.GetComponentByType(typeof(BiologyAvatar)) as BiologyAvatar;
				if (biologyAvatar != null)
				{
					biologyAvatar.isSync = true;
				}
			}
			isModelChange = false;
		}
		m_entity = UIManager.luaMiddleware.CreatePreviewNpcEntity(m_unitId, m_CharGo);
		m_entity.Get<LuaFunction>("ChangeSkinPlayableAnimatorByAnimatorSuffix").Action(m_entity, m_skinCfg.animatorSuffix);
		PlayAction();
	}

	protected override void PlayAction()
	{
		string a = "Idle";
		m_entity.Get<LuaFunction>("play").Action(m_entity, a);
	}
}
