using System;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using Cysharp.Threading.Tasks;
using UnityEngine;
using XLua;

namespace Lens.Gameplay.UI;

public class ModelVehicleModel : ModuleMallCommonModel
{
	public override void OnShow()
	{
		base.OnShow();
		if (m_isHide)
		{
			m_isHide = false;
			m_IsCameraLeft = true;
			m_initFlag = true;
			UIManager.OpenCutin(1, 10);
			ChangeBg(m_bgId);
			ChangeVehicleModel(m_vehivleCfg.id, 0, isFlash: false, needPlayFx: false);
			EnableTouch();
		}
	}

	public override void InitScene(TDVehicle vehicleCfg, HeroClothingInfos inInfo, Action callback = null, int bgId = 1, int specialColor = 0, bool isFlash = false)
	{
		loader = AddComponent<LoadComponent>();
		m_vehivleCfg = vehicleCfg;
		info = inInfo;
		UISceneManager.SetSceneVisible();
		m_callback = callback;
		isFirstOpen = true;
		m_IsCameraLeft = true;
		ChangeBg(bgId);
		ChangeVehicleModel(m_vehivleCfg.id, specialColor, isFlash, needPlayFx: false);
		EnableTouch();
		InitGamepad();
		EnableGamepad();
	}

	public void ChangeVehicleModel(int vehicleId = 200181, int specialColor = 0, bool isFlash = false, bool needPlayFx = true)
	{
		if (vehicleId > 0)
		{
			isNeedPlayFx = needPlayFx;
			LoadVehicle(vehicleId, specialColor, isFlash).Forget();
		}
	}

	private async UniTask LoadVehicle(int vehicleId, int specialColor = 0, bool isFlash = false)
	{
		m_unitId = TDBaseTable<TDVehicleTable, TDVehicle, int>.GetData(vehicleId).unitId;
		string modelPath = TDUnitTable.GetModelPath(m_unitId);
		PrefabManager.Instance.InstantiateAsync(modelPath, EAssetOperationModule.UI, (uint id, GameObject obj) =>
		{
			OnVehicleModelLoaded(id, obj);
		}, null, AssetLoadPriority.GetPriority("UI_Page_NonConfig"));
	}

	private void OnVehicleModelLoaded(uint instanceId, GameObject go)
	{
		if (!(go == null))
		{
			if (m_CharGo != null)
			{
				UnityEngine.Object.Destroy(m_CharGo);
			}
			m_CharGo = go;
			TrySetup();
		}
	}

	protected override void SetUpVehicle()
	{
		m_CharGo.transform.SetParent(modelRoot);
		Vector3 localPosition = Vector3.zero;
		if (m_vehivleCfg.shopunitPositionGet.Count > 2)
		{
			localPosition = new Vector3(m_vehivleCfg.shopunitPositionGet.get_Item(0), m_vehivleCfg.shopunitPositionGet.get_Item(1), m_vehivleCfg.shopunitPositionGet.get_Item(2));
		}
		m_CharGo.transform.localPosition = localPosition;
		Quaternion localRotation = Quaternion.identity;
		if (m_vehivleCfg.shopunitRotationGet.Count > 2)
		{
			localRotation = Quaternion.Euler(m_vehivleCfg.shopunitRotationGet.get_Item(0), m_vehivleCfg.shopunitRotationGet.get_Item(1), m_vehivleCfg.shopunitRotationGet.get_Item(2));
		}
		m_CharGo.transform.localRotation = localRotation;
		Vector3 localScale = Vector3.one;
		if (m_vehivleCfg.shopunitScale > 0)
		{
			localScale = Vector3.one * m_vehivleCfg.shopunitScale / 10000f;
		}
		m_CharGo.transform.localScale = localScale;
		m_entity = UIManager.luaMiddleware.CreatePreviewNpcEntity(m_unitId, m_CharGo);
		PlayAction();
	}

	protected override void PlayAction()
	{
		string a = "Idle";
		m_entity.Get<LuaFunction>("play").Action(m_entity, a);
	}
}
