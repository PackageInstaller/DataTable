using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class SimpleModelEquip : MonoBehaviour
{
	public GameObject uiObj_equip;

	public Camera uiCamera_equip;

	public Transform uiTrans_equipLight;

	public Transform uiTrans_equipEffectRoot;

	public Transform uiTrans_equipModelRoot;

	public UIModelTouchControl uiScript_modelControl;

	private CommonModel _model;

	public CommonModel Model => _model;

	public void EnableEquipRender(bool in_enable)
	{
		uiObj_equip.SetActive(in_enable);
	}

	public RenderTexture GetEquipRenderTexture()
	{
		return uiCamera_equip.targetTexture;
	}

	public void SetEquip(int in_equipModelId, string in_showAct = "")
	{
		clearModelRoot(uiTrans_equipModelRoot);
		GameData_Model data = Singleton<DataHub>.Get().GetData<GameData_Model>(in_equipModelId);
		if (data == null)
		{
			return;
		}
		GameData_ModelImage data2 = Singleton<DataHub>.Get().GetData<GameData_ModelImage>(data.modelImageCharacter);
		if (data2 == null)
		{
			return;
		}
		_model = MonoSingleton<ModelMgr>.Get().GetModel(data.resPath, ModelType.Default, playStage: true);
		if (!(_model == null))
		{
			Misc.SetParent(_model.transform, uiTrans_equipModelRoot);
			_model.EnableRootMotion = false;
			if (string.IsNullOrEmpty(in_showAct))
			{
				_model.PlayAnimation("show_01", loop: true, 0.3f);
			}
			else
			{
				_model.PlayAnimation(in_showAct, loop: false, 0.3f);
				_model.PlayAnimationQueue("show_01", loop: true, 0.3f);
			}
			_model.Show(show: true);
			Misc.SetLayer(_model.gameObject, uiTrans_equipModelRoot.gameObject.layer);
			uiCamera_equip.fieldOfView = data2.fov;
			Transform transform = _model.transform;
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
				uiTrans_equipLight.localRotation = Quaternion.Euler(new Vector3
				{
					[0] = data2.flPortraitLightX,
					[1] = data2.flPortraitLightY,
					[2] = data2.flPortraitLightZ
				});
			}
			if (uiScript_modelControl != null)
			{
				uiScript_modelControl.Reset();
			}
		}
	}

	public void SetTransform(Transform transform)
	{
		if (!(transform == null))
		{
			_model.gameObject.transform.localPosition = transform.localPosition;
			_model.gameObject.transform.localRotation = transform.localRotation;
			_model.gameObject.transform.localScale = transform.localScale;
		}
	}

	public void ZeroModelPositionXZ()
	{
		if (_model != null)
		{
			_model.transform.localPosition = new Vector3(0f, _model.transform.localPosition.y, 0f);
		}
	}

	public void PlayAnim(string in_animName)
	{
		if (_model != null)
		{
			_model.PlayAnimation(in_animName, loop: false, 0.3f);
			_model.PlayAnimationQueue("show_01", loop: true, 0.3f);
		}
	}

	public void ShowModel(bool isShow)
	{
		if (!(_model == null))
		{
			if (isShow)
			{
				Misc.SetLayer(_model.gameObject, uiTrans_equipModelRoot.gameObject.layer);
			}
			else
			{
				Misc.SetLayer(_model.gameObject, 31);
			}
			uiCamera_equip.gameObject.SetActive(isShow);
			uiTrans_equipLight.gameObject.SetActive(isShow);
		}
	}

	public void SetEffect(string in_effectname)
	{
		GLMisc.ClearUIEffect(uiTrans_equipEffectRoot);
		if (!string.IsNullOrEmpty(in_effectname))
		{
			CommonEffect commonEffect = GLMisc.PlayUIEffect(in_effectname, uiTrans_equipEffectRoot);
			if (commonEffect != null)
			{
				Misc.SetLayer(commonEffect.gameObject, uiTrans_equipEffectRoot.gameObject.layer);
			}
		}
	}

	public void Activate()
	{
		if (!(_model == null))
		{
			_model.PlayAnimation("show_01", loop: true, 0.3f);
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
		_model = null;
	}
}
