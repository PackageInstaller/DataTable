using AK.Wwise;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI;

public abstract class ModuleScenarioTipBar_RestResultBase<TExtraModule> : UIModule, IScenarioTipBarRestResultModule where TExtraModule : UIModule
{
	private float _oldStamina;

	private float _nowStamina;

	private float _maxStamina;

	private TweenerCore<int, int, NoOptions> _staminaTween;

	protected virtual TExtraModule ExtraModule => null;

	protected abstract ref LImageBinderWrapFloat ImgStaminaFill();

	protected abstract ref LTextMeshProUGUIBinderWrap<string> TxtDesc();

	protected abstract ref LTextMeshProUGUIBinderWrap<string> TxtAddNum();

	public override void Created()
	{
		TExtraModule extraModule = ExtraModule;
		if (extraModule != null)
		{
			InitializeExtraModule(extraModule);
		}
	}

	protected virtual void InitializeExtraModule(TExtraModule extraModule)
	{
	}

	public override void OnClose()
	{
		base.OnClose();
		DOTween.Kill(_staminaTween);
	}

	public void InitData(int oldStamina)
	{
		InitData(oldStamina, AzurWorld.scenarioManager.RuntimeData.Currency - AzurWorld.scenarioManager.RuntimeData.CurrencyChanged);
	}

	public void InitData(int oldStamina, int oldCurrency)
	{
		_oldStamina = oldStamina;
		_nowStamina = AzurWorld.scenarioManager.RuntimeData.Stamina;
		_maxStamina = AzurWorld.scenarioManager.RuntimeData.StaminaMax;
		RefreshDescription();
		StaminaFillTween();
		RefreshExtraModule(AzurWorld.scenarioManager.RuntimeData.Currency - oldCurrency);
	}

	protected virtual void RefreshExtraModule(int currencyChange)
	{
	}

	protected virtual void RefreshDescription()
	{
		TxtDesc().Value = TDWordsTable.Get("ui_cul_101010_rest");
	}

	private void OnHitAreaClick()
	{
	}

	private void StaminaFillTween()
	{
		float maxStamina = _maxStamina;
		int tweenValue = (int)_oldStamina;
		_staminaTween = DOTween.To(() => tweenValue, (int x) =>
		{
			tweenValue = x;
			ImgStaminaFill().Value = (float)x / maxStamina;
			TxtAddNum().Value = ((float)x - _oldStamina).ToString();
		}, (int)_nowStamina, 2f);
		AudioManager.Play("Play_SFX_System_UI_Cul_101010_Training_Iips");
	}
}
