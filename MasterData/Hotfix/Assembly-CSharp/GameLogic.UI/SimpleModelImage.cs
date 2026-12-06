using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class SimpleModelImage : MonoBehaviour
{
	public GameObject uiObj_core;

	public Camera uiCamera_core;

	public CommonModel uiModel_pedestal;

	public Transform uiTrans_coreLight;

	public Transform uiTrans_coreEffectRoot;

	public Transform uiTrans_coreModelRoot;

	private CommonModel _uiModel_core;

	public void Start()
	{
		if (!(uiModel_pedestal == null))
		{
			uiModel_pedestal.EnableRootMotion = false;
			uiModel_pedestal.PlayDefault(queued: false, 0f);
			uiModel_pedestal.Show(show: true);
		}
	}

	public void EnableCoreRender(bool in_enable)
	{
		uiObj_core.SetActive(in_enable);
	}

	public RenderTexture GetCoreRanderTexture()
	{
		return uiCamera_core.targetTexture;
	}

	public void SetCore(int in_coreModelId)
	{
		clearModelRoot(uiTrans_coreModelRoot);
		GameData_Model data = Singleton<DataHub>.Get().GetData<GameData_Model>(in_coreModelId);
		if (data == null)
		{
			return;
		}
		GameData_ModelImage data2 = Singleton<DataHub>.Get().GetData<GameData_ModelImage>(data.modelImageCharacter);
		if (data2 == null)
		{
			return;
		}
		CommonModel model = MonoSingleton<ModelMgr>.Get().GetModel(data.resPath, ModelType.Default, playStage: true);
		if (!(model == null))
		{
			Misc.SetParent(model.transform, uiTrans_coreModelRoot);
			model.EnableRootMotion = false;
			model.PlayAnimation("ready_show", loop: true, 0.3f);
			model.Show(show: true);
			Misc.SetLayer(model.ListNodeNeedChangelayer, uiTrans_coreModelRoot.gameObject.layer);
			uiCamera_core.fieldOfView = data2.fov;
			Transform transform = model.transform;
			if (data2 != null)
			{
				float flScale = data2.flScale;
				transform.localScale = new Vector3(flScale, flScale, flScale);
				Vector3 localPosition = new Vector3
				{
					[0] = data2.flOffsetX,
					[1] = data2.flOffsetY,
					[2] = data2.flOffsetZ
				};
				transform.localPosition = localPosition;
				Vector3 euler = new Vector3
				{
					[0] = data2.flRotateX,
					[1] = data2.flRotateY,
					[2] = data2.flRotateZ
				};
				transform.localRotation = Quaternion.Euler(euler);
				Vector3 direction = Quaternion.Euler(new Vector3
				{
					[0] = data2.flPortraitLightX,
					[1] = data2.flPortraitLightY,
					[2] = data2.flPortraitLightZ
				}) * Vector3.forward;
				Quaternion quaternion = Quaternion.LookRotation(transform.InverseTransformDirection(direction));
				uiTrans_coreLight.localRotation = transform.rotation * quaternion;
				_uiModel_core = model;
			}
		}
	}

	public void ShowModel(bool isShow)
	{
		if (uiModel_pedestal == null)
		{
			return;
		}
		if (isShow)
		{
			if (_uiModel_core != null)
			{
				Misc.SetLayer(_uiModel_core.ListNodeNeedChangelayer, uiTrans_coreModelRoot.gameObject.layer);
			}
			Misc.SetLayer(uiModel_pedestal.ListNodeNeedChangelayer, uiTrans_coreModelRoot.gameObject.layer);
		}
		else
		{
			if (_uiModel_core != null)
			{
				Misc.SetLayer(_uiModel_core.ListNodeNeedChangelayer, 31);
			}
			Misc.SetLayer(uiModel_pedestal.ListNodeNeedChangelayer, 31);
		}
	}

	public void Activate()
	{
		if (_uiModel_core != null)
		{
			_uiModel_core.PlayAnimation("ready_show", loop: true, 0.3f, 0.1f);
		}
		if (uiModel_pedestal != null)
		{
			uiModel_pedestal.PlayDefault(queued: false, 0f);
		}
	}

	public void SetCoreEffect(string in_effectname)
	{
		GLMisc.ClearUIEffect(uiTrans_coreEffectRoot);
		if (!string.IsNullOrEmpty(in_effectname))
		{
			CommonEffect commonEffect = GLMisc.PlayUIEffect(in_effectname, uiTrans_coreEffectRoot);
			if (commonEffect != null)
			{
				Misc.SetLayer(commonEffect.gameObject, uiTrans_coreEffectRoot.gameObject.layer);
			}
		}
	}

	private void clearModelRoot(Transform in_rootTrans)
	{
		if (in_rootTrans == null)
		{
			return;
		}
		CommonModel[] componentsInChildren = in_rootTrans.GetComponentsInChildren<CommonModel>();
		foreach (CommonModel commonModel in componentsInChildren)
		{
			if (commonModel != null)
			{
				MonoSingleton<ModelMgr>.Get().Terminate(commonModel);
			}
		}
	}
}
