using Azur.Gameplay;
using Azur.Gameplay.UI;
using DG.Tweening;

namespace Lens.Gameplay.UI;

[CSPage("PageScenarioBattleSuccess_Qiandai")]
public class PageScenarioBattleSuccess_Qiandai : PageScenarioBattleSuccess
{
	protected const string IMG_COIN = "img_coin";

	protected const string TXT_COIN_COUNT = "txt_coinCount";

	protected LImageBinderWrap<string> m_imgCoin;

	protected LTextMeshProUGUIBinderWrap<string> m_txtCoinCount;

	private Tween m_coinTween;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgCoin = new LImageBinderWrap<string>("img_coin", bind);
		m_txtCoinCount = new LTextMeshProUGUIBinderWrap<string>("txt_coinCount", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
	}

	public override void OnOpen()
	{
		base.OnOpen();
		UIOptions uIOptions = options;
		ScenarioBattleSuccessData data = uIOptions as ScenarioBattleSuccessData;
		if (data != null)
		{
			m_txtCoinCount.Value = "0";
			m_timer.AddTimerOnce("ScenerioUpdateCoin", (float t) =>
			{
				SetTweenCoin(data.CurrencyChanged);
			}, m_ScoureDelay);
		}
	}

	public override void OnClose()
	{
		if (m_coinTween != null && m_coinTween.IsActive())
		{
			m_coinTween.Kill();
			m_coinTween = null;
		}
		base.OnClose();
	}

	private void SetTweenCoin(int coin)
	{
		if (m_coinTween != null && m_coinTween.IsActive())
		{
			m_coinTween.Kill();
			m_coinTween = null;
		}
		int currentCoin = 0;
		m_coinTween = DOTween.To(() => currentCoin, (int value) =>
		{
			currentCoin = value;
			m_txtCoinCount.Value = currentCoin.ToString();
		}, coin, m_ScoureDuration).SetEase(Ease.InOutQuad).SetUpdate(isIndependentUpdate: true)
			.OnComplete(() =>
			{
				m_coinTween = null;
			});
	}
}
