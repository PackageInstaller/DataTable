using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UICreateRoleEffect : UIBaseWindow
{
	protected class UIB_UICreateRoleEffect
	{
		public GameObject topLeftBack { get; protected set; }

		public RectTransform effect { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<GameObject>("topLeftBack", out var value);
			topLeftBack = value;
			__binding.TryGetVariableValue<RectTransform>("effect", out var value2);
			effect = value2;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UICreateRoleEffect",
		layer = EUILayer.Normal,
		isFullScreen = true
	};

	private UIEffectEntityView effectEntity;

	private AutoResetUniTaskCompletionSource taskSource;

	public override IUICreateConfig createConfig => _createConfig;

	public UD_CreateRoleEffect uD_CreateRoleEffect => _data as UD_CreateRoleEffect;

	protected UIB_UICreateRoleEffect ui { get; set; }

	protected UIMsgDispatcher uiMsgDispatcher => _msgDispatcher as UIMsgDispatcher;

	protected override void BeforeInit()
	{
		ui = new UIB_UICreateRoleEffect();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
		InitChildNode<UIN_TopLeftBack>(ui.topLeftBack, showFollowParent: true);
	}

	protected override void OnShow(UIBaseData data)
	{
		taskSource = uD_CreateRoleEffect.taskCompletionSource;
		ShowEffect().Forget();
	}

	protected override void OnHide()
	{
		HideEffect();
		if (taskSource != null)
		{
			AutoResetUniTaskCompletionSource autoResetUniTaskCompletionSource = taskSource;
			taskSource = null;
			autoResetUniTaskCompletionSource.TrySetResult();
		}
	}

	protected override UIBaseData OnGetLeaveData()
	{
		return null;
	}

	protected override void AddUGUIListener()
	{
	}

	protected override void AddMsgListeners()
	{
	}

	protected override void OnDispose()
	{
	}

	private void HideEffect()
	{
		if (effectEntity != null)
		{
			Singleton<UIEffectManager>.Instance.HideEntity(effectEntity);
		}
		effectEntity = null;
	}

	private async UniTask ShowEffect()
	{
		Vector3 offset = new Vector3(0f, -300f, 0f);
		string effectPath = "Res/03_Prefabs/Effect/Common_Effect/FX_Scene_Interactivity01.prefab";
		effectEntity = Singleton<UIEffectManager>.Instance.CreateEntity(effectPath);
		if (await Singleton<UIEffectManager>.Instance.LoadEntity(effectEntity, ui.effect, offset) != EntityLoadState.Error)
		{
			effectEntity.gameObject.transform.localScale = new Vector3(1000f, 1000f, 1000f);
			SetLayerRecursively(effectEntity.transform, LayerMask.NameToLayer("UI"));
			Renderer[] componentsInChildren = effectEntity.gameObject.GetComponentsInChildren<Renderer>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].sortingLayerName = "Middle";
			}
		}
	}

	private void SetLayerRecursively(Transform transform, int layer)
	{
		transform.gameObject.layer = layer;
		foreach (Transform item in transform)
		{
			SetLayerRecursively(item, layer);
		}
	}
}
