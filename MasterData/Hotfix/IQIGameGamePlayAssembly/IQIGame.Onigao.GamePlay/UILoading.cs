using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class UILoading : UIEntityWindow
{
	protected class UIB_UILoading
	{
		public ExImage imageProgress { get; protected set; }

		public ExText text { get; protected set; }

		public ExRawImage defaultBg { get; protected set; }

		public ExRawImage customBg { get; protected set; }

		public virtual void InitBinding(ObjectBinding __binding)
		{
			__binding.TryGetVariableValue<ExImage>("imageProgress", out var value);
			imageProgress = value;
			__binding.TryGetVariableValue<ExText>("text", out var value2);
			text = value2;
			__binding.TryGetVariableValue<ExRawImage>("defaultBg", out var value3);
			defaultBg = value3;
			__binding.TryGetVariableValue<ExRawImage>("customBg", out var value4);
			customBg = value4;
		}
	}

	private static UICreateConfig _createConfig = new UICreateConfig
	{
		prefabName = "UILoading",
		layer = EUILayer.Loading,
		businessType = 2,
		permanent = true
	};

	private ResLoader _bgResLoader;

	public override IUICreateConfig createConfig => _createConfig;

	protected UIB_UILoading ui { get; set; }

	protected override void BeforeInit()
	{
		ui = new UIB_UILoading();
		ui.InitBinding(csObjBind);
	}

	protected override void OnInit()
	{
	}

	protected override void OnShow(UIBaseData data)
	{
		UD_Loading uD_Loading = data as UD_Loading;
		bool flag = string.IsNullOrEmpty(uD_Loading?.customBgPath);
		ui.defaultBg.gameObject.SetActive(flag);
		ui.customBg.gameObject.SetActive(!flag);
		if (!flag)
		{
			LoadBg(uD_Loading.customBgPath).Forget();
		}
	}

	private async UniTaskVoid LoadBg(string bgPath)
	{
		ui.customBg.color = Color.black;
		if (_bgResLoader == null)
		{
			_bgResLoader = ResLoader.Create();
		}
		Texture2D texture = await _bgResLoader.LoadABAssetAwait<Texture2D>(bgPath);
		if (_bgResLoader != null)
		{
			ui.customBg.texture = texture;
			ui.customBg.color = Color.white;
		}
	}

	protected override void OnHide()
	{
		ui.customBg.texture = null;
		if (_bgResLoader != null)
		{
			ResLoader bgResLoader = _bgResLoader;
			_bgResLoader = null;
			bgResLoader.Put2Pool();
		}
	}

	public void UpdateLoadingProgress(float ratio)
	{
		ui.imageProgress.fillAmount = ratio;
	}

	protected override void OnDispose()
	{
	}
}
