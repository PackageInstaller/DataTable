using System;
using Azur.Gameplay;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI.Util;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellHarvestItem : UIModule
{
	protected const string CELL_ITEM = "cellItem";

	protected const string GO_NORMAL = "goNormal";

	protected const string GO_GLOD = "goGlod";

	protected UIBindingBinderWrap<CellBasicItem> m_cellItem;

	protected GameObjectBinderWrapBool m_goNormal;

	protected GameObjectBinderWrapBool m_goGlod;

	protected const string SAOGLOW = "saoglow";

	protected const string CANVAS = "canvas";

	protected const string ANIMATION = "animation";

	protected const string ROOT = "root";

	protected ParticleSystem m_saoglow;

	protected CanvasGroup m_canvas;

	protected LAnimation m_animation;

	protected RectTransform m_root;

	private TimerComponent m_timer;

	private CellBasicItemParams _storedParams;

	public int index;

	private bool _storedIsStart;

	private Action m_onShowComplete;

	public override void BindComponent()
	{
		base.BindComponent();
		m_saoglow = bind.GetComponent<ParticleSystem>("saoglow");
		m_canvas = bind.GetComponent<CanvasGroup>("canvas");
		m_animation = bind.GetComponent<LAnimation>("animation");
		m_root = bind.GetComponent<RectTransform>("root");
		m_cellItem = new UIBindingBinderWrap<CellBasicItem>("cellItem", bind, this);
		m_goNormal = new GameObjectBinderWrapBool("goNormal", bind);
		m_goGlod = new GameObjectBinderWrapBool("goGlod", bind);
	}

	public override void UnBindComponent()
	{
		base.UnBindComponent();
		m_cellItem.Dispose();
	}

	public override void Created()
	{
		m_timer = AddComponent<TimerComponent>();
	}

	public override void OnClose()
	{
		base.OnClose();
		m_timer.ClearTimer();
		SetShow(show: true, withAnimation: false);
	}

	public override void OnHide()
	{
		base.OnHide();
		m_goGlod.Value = false;
		m_goNormal.Value = false;
	}

	public void SetShow(bool show, bool withAnimation = true)
	{
		if (show)
		{
			if (withAnimation)
			{
				m_animation.playAnimation = "anim_homelevel_item_show";
				GameAudioManager.PlaySound("Play_SFX_System_UI_MyHome_Box_Full_Item");
				return;
			}
			m_animation.playAnimation = "anim_homelevel_item_show";
			foreach (object item in m_animation.Animation)
			{
				if (item is AnimationState { weight: >0f } animationState)
				{
					animationState.enabled = true;
					float length = animationState.length;
					animationState.time = length;
				}
			}
			m_animation.Animation.Sample();
			m_animation.Animation.Stop();
		}
		else
		{
			m_animation.playAnimation = "anim_homelevel_item_hide";
		}
	}

	public void DelaySetDataContent(CellBasicItemParams param, int index, bool isStart, float delay)
	{
		_storedIsStart = isStart;
		_storedParams = param;
		this.index = index;
		m_timer.ClearTimer();
		m_timer.AddTimerOnce(DelayCallback, delay);
	}

	private void DelayCallback(float dt)
	{
		SetShow(show: true);
		SetDataContent(_storedParams, index, _storedIsStart);
		m_onShowComplete?.Invoke();
	}

	public void SetDataContent(CellBasicItemParams param, int index, bool isStart)
	{
		ItemManager.ItemConfigData itemConfig = AzurWorld.ItemMgr.getItemConfig(param.itemType, param.itemId);
		param.noReddot = true;
		m_cellItem.Value.SetDataContent(param, index);
		if (isStart)
		{
			FXUtil.SetItemFxNodeByQuality(new ItemFXNodeParams
			{
				Particle = m_saoglow,
				Quality = itemConfig.quality,
				BindGoGlod = m_goGlod,
				BindGoNormal = m_goNormal
			});
		}
		else
		{
			m_goGlod.Value = false;
			m_goNormal.Value = false;
			m_canvas.alpha = 1f;
		}
	}

	public void SetOnShowComplete(Action callback)
	{
		m_onShowComplete = callback;
	}
}
