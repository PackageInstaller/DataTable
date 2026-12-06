using Framework.Data;
using Framework.Helper;
using GameLogic.Data;
using GameLogic.Helper;
using UnityEngine;

namespace GameLogic.UI;

public class UIComponent_exploreReward : UIComponentBase
{
	private static readonly Vector3 POS_START = new Vector3(-378f, 0f, 0f);

	private static readonly Vector3 POS_MOVE = new Vector3(0f, 0f, 0f);

	public UIWidget uiWidget;

	public UI2DSprite uiSprite_reward;

	public UILabel uiLabel_count;

	public bool Faded { get; private set; }

	public override void Reset()
	{
		uiSprite_reward.sprite2D = null;
		uiLabel_count.text = string.Empty;
		Faded = false;
	}

	public void RefreshData(VecInt2 reward)
	{
		GameData_Item data = Singleton<DataHub>.Get().GetData<GameData_Item>(reward.x);
		if (data != null)
		{
			uiSprite_reward.sprite2D = MonoSingleton<UIAtlasMgr>.Get().Item.GetSprite(data.icon);
			uiLabel_count.text = $"x{reward.y}";
			uiWidget.alpha = 0f;
			uiWidget.transform.localPosition = POS_START;
		}
	}

	public void Play()
	{
		uiWidget.alpha = 1f;
		TweenPosition tweenPosition = TweenPosition.Begin(uiWidget.gameObject, 0.2f, POS_MOVE);
		tweenPosition.method = UITweener.Method.EaseOut;
		tweenPosition.SetOnFinished(() =>
		{
			Fade();
		});
	}

	private void Fade()
	{
		if (!(uiWidget != null))
		{
			return;
		}
		TweenAlpha tweenAlpha = TweenAlpha.Begin(uiWidget.gameObject, 2f, 0f);
		tweenAlpha.method = UITweener.Method.EaseIn;
		tweenAlpha.SetOnFinished(() =>
		{
			if (!(gameObject == null))
			{
				Faded = true;
			}
		});
	}
}
