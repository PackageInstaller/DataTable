using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Lens.Gameplay.Modules.Azur;
using UnityEngine.Events;

namespace Lens.Gameplay.UI.Scenario;

public class ModuleScenarioCurrencyShow : UIModule
{
	protected const string BTN_TIP = "btn_tip";

	protected const string TXT_CURRENT = "txt_current";

	protected const string IMG_ITEM = "img_item";

	protected LButtonBinderWrap<UnityAction> m_btnTip;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCurrent;

	protected LImageBinderWrap<string> m_imgItem;

	private const float CURRENCY_TWEEN_DURATION = 2f;

	private TweenerCore<int, int, NoOptions> _currencyTween;

	private int _bookId;

	public override void BindComponent()
	{
		base.BindComponent();
		m_btnTip = new LButtonBinderWrap<UnityAction>("btn_tip", bind);
		m_txtCurrent = new LTextMeshProUGUIBinderWrap<string>("txt_current", bind);
		m_imgItem = new LImageBinderWrap<string>("img_item", bind);
	}

	public override void Created()
	{
		m_btnTip.Add = OnTipClick;
		Init();
	}

	public void SetBookId(int bookId)
	{
		_bookId = bookId;
		Init();
	}

	public override void Destroy()
	{
		KillCurrencyTween();
		base.Destroy();
	}

	public void SetShow(bool change)
	{
		if (!change)
		{
			KillCurrencyTween();
			m_txtCurrent.Value = AzurWorld.scenarioManager.RuntimeData.Currency.ToString();
		}
		else
		{
			SetChange(AzurWorld.scenarioManager.RuntimeData.CurrencyChanged);
		}
	}

	public void SetChange(int change)
	{
		KillCurrencyTween();
		int currentChange = 0;
		int targetChange = change;
		m_txtCurrent.Value = FormatChange(currentChange);
		_currencyTween = DOTween.To(() => currentChange, (int value) =>
		{
			currentChange = value;
			m_txtCurrent.Value = FormatChange(currentChange);
		}, targetChange, 2f);
		_currencyTween.SetEase(Ease.OutCubic);
		_currencyTween.OnComplete(() =>
		{
			m_txtCurrent.Value = FormatChange(targetChange);
			_currencyTween = null;
		});
	}

	private void Init()
	{
		int activityId = ((_bookId > 0) ? AzurWorld.scenarioManager.GlobalData.CurSelectionID : AzurWorld.scenarioManager.RuntimeData.ActivityID);
		int num = ((_bookId > 0) ? AzurWorld.scenarioManager.GlobalData.GetEndBookData(activityId, _bookId).Currency : AzurWorld.scenarioManager.RuntimeData.Currency);
		m_txtCurrent.Value = num.ToString();
		TDCurrency data = TDBaseTable<TDCurrencyTable, TDCurrency, int>.GetData(AzurWorld.scenarioManager.GlobalData.CurrencyId);
		if (!(data == null) && data.iconSmall != null && data.iconSmall.Length != 0)
		{
			m_imgItem.Value = data.iconSmall[0];
		}
	}

	private void KillCurrencyTween()
	{
		if (_currencyTween != null)
		{
			if (_currencyTween.IsActive())
			{
				_currencyTween.Kill();
			}
			_currencyTween = null;
		}
	}

	private string FormatChange(int change)
	{
		if (change <= 0)
		{
			return change.ToString();
		}
		return $"+{change}";
	}

	private void OnTipClick()
	{
	}
}
