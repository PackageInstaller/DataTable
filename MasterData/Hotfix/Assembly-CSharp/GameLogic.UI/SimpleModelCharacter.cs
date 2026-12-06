using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class SimpleModelCharacter : MonoBehaviour
{
	public GameObject uiObj_character;

	public Camera uiCamera_character;

	public Transform uiTrans_characterLight;

	public Transform uiTrans_characterEffectRoot;

	public Transform uiTrans_characterModelRoot;

	public UIModelTouchControl uiScript_modelControl;

	private CommonModel _model;

	public CommonModel Model => _model;

	public void EnableCharacterRender(bool in_enable)
	{
		uiObj_character.SetActive(in_enable);
	}

	public RenderTexture GetCharacterRenderTexture()
	{
		return uiCamera_character.targetTexture;
	}

	public void SetCharacter(int in_characterModelId, GameData_CharacterAwaken in_effectAwaken = null, int in_skinType = 1, EnumShowType in_showType = EnumShowType.Other, string in_showAct = "")
	{
		clearModelRoot(uiTrans_characterModelRoot);
		GameData_Model data = Singleton<DataHub>.Get().GetData<GameData_Model>(in_characterModelId);
		if (data == null)
		{
			return;
		}
		GameData_ModelImage gameData_ModelImage = null;
		gameData_ModelImage = ((in_showType != EnumShowType.SkinPreview) ? Singleton<DataHub>.Get().GetData<GameData_ModelImage>(data.modelImageCharacter) : Singleton<DataHub>.Get().GetData<GameData_ModelImage>(data.modelImageChangeAvatar));
		if (gameData_ModelImage == null)
		{
			return;
		}
		if (in_skinType == 1)
		{
			_model = MonoSingleton<ModelMgr>.Get().GetModel(data.resPath, ModelType.Show, playStage: true);
			if (_model == null)
			{
				_model = MonoSingleton<ModelMgr>.Get().GetModel(data.resPath, ModelType.Show, playStage: true);
			}
		}
		else
		{
			_model = MonoSingleton<ModelMgr>.Get().GetModel(data.resPath, ModelType.Show, playStage: true);
			if (_model == null)
			{
				_model = MonoSingleton<ModelMgr>.Get().GetModel(data.resPath, ModelType.Show, playStage: true);
			}
		}
		if (!(_model == null))
		{
			Misc.SetParent(_model.transform, uiTrans_characterModelRoot);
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
			Misc.SetLayer(_model.ListNodeNeedChangelayer, uiTrans_characterModelRoot.gameObject.layer);
			uiCamera_character.fieldOfView = gameData_ModelImage.fov;
			Transform transform = _model.transform;
			if (gameData_ModelImage != null)
			{
				float flScale = gameData_ModelImage.flScale;
				transform.localScale = new Vector3(flScale, flScale, flScale);
				Vector3 localPosition = new Vector3
				{
					[0] = gameData_ModelImage.flOffsetX,
					[1] = gameData_ModelImage.flOffsetY,
					[2] = gameData_ModelImage.flOffsetZ
				};
				transform.localPosition = localPosition;
				Vector3 euler = new Vector3
				{
					[0] = gameData_ModelImage.flRotateX,
					[1] = gameData_ModelImage.flRotateY,
					[2] = gameData_ModelImage.flRotateZ
				};
				transform.localRotation = Quaternion.Euler(euler);
				uiTrans_characterLight.localRotation = Quaternion.Euler(new Vector3
				{
					[0] = gameData_ModelImage.flPortraitLightX,
					[1] = gameData_ModelImage.flPortraitLightY,
					[2] = gameData_ModelImage.flPortraitLightZ
				});
			}
			if (uiScript_modelControl != null)
			{
				uiScript_modelControl.Reset();
			}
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
				Misc.SetLayer(_model.ListNodeNeedChangelayer, uiTrans_characterModelRoot.gameObject.layer);
			}
			else
			{
				Misc.SetLayer(_model.ListNodeNeedChangelayer, 31);
			}
			uiCamera_character.gameObject.SetActive(isShow);
			uiTrans_characterLight.gameObject.SetActive(isShow);
		}
	}

	public void SetEffect(string in_effectname)
	{
		GLMisc.ClearUIEffect(uiTrans_characterEffectRoot);
		if (!string.IsNullOrEmpty(in_effectname))
		{
			CommonEffect commonEffect = GLMisc.PlayUIEffect(in_effectname, uiTrans_characterEffectRoot);
			if (commonEffect != null)
			{
				Misc.SetLayer(commonEffect.gameObject, uiTrans_characterEffectRoot.gameObject.layer);
			}
		}
	}

	public void Activate()
	{
		if (_model != null)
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
